using System.Collections.Generic;
using Exiled.API.Features;
using MEC;
using UnityEngine;
using Exiled.Events;
using System.Linq;
using CommandSystem.Commands.Shared;
using Site02.Interface;
using System.Xml.Linq;


namespace Site02.RandomEvents;

public class RandomEventChance
{
    private static Site02.Config config = Plugin.Instance.Config;

    public static int NextEv { get; set; } = 0;
    public static int CurrentEventID { get; set; }

    public static bool ForceEvCommand { get; set; } = false;
    public static bool ForceStartEvCommand { get; set; } = false;

    public static string EvName { get; set; } = "コレが表示されているという事は何かがおかしいという事。A";
    public static int RequestPlayers = 0;

    private static readonly List<ISite02RandomEvent> Events = new List<ISite02RandomEvent>()
    {
        new ClassD(),
        new Pandemic(),
        new Experiment(),
        new Lightout(),
        new Revised(),
        new BattleForFacilities(),
        new OperationRecontainment(),
    };

    public static void Execute()
    {
        if (ForceEvCommand)
        {
            ForceEvCommand = false;
        }

        var Players = Exiled.API.Features.Player.List.Where(p => p.IsConnected).ToList();


        foreach (var ev in Events.Where(x => x.ID == NextEv))
        {
            CurrentEventID = ev.ID;
         
            if (Players.Count >= ev.RequiredPlayers || ForceStartEvCommand)
            {
                ForceStartEvCommand = false;
                ev.Execute();
                break;
            }
            else
            {
                EvReset();
            }
        }
    }

    public static void EvChance()
    {
        CurrentEventID = 0;

        if (ForceEvCommand)
        {
            ForceEvCommand = false;
        }
        else
        {
            var shuffledEvents = Events.OrderBy(_ => UnityEngine.Random.Range(0f, 1f)).ToList();

            foreach (var ev in shuffledEvents)
            {
                float roll = UnityEngine.Random.Range(0f, 100f);
                Log.Info($"{ev.EventName} Chance: {ev.Chance * config.EvChanceMultiple} | Roll: {roll}");

                if (roll <= ev.Chance * config.EvChanceMultiple)
                {
                    NextEv = ev.ID;
                    break;
                }
                else
                {
                    EvReset();
                }

                if (NextEv != 0)
                {
                    RequestPlayers = ev.RequiredPlayers;
                }
                else
                {
                    RequestPlayers = 0;
                }
            }
        }

        EvNameSet();
        Log.Info($"NextEvent: {EvName}");
    }

    public static string EvNameSet()
    {
        string name = "コレが表示されるという事は何かがおかしいという事。B";

        if (NextEv == 0)
        {
            name = "無し";
            RequestPlayers = 0;
            return name;
        }

        foreach (var ev in Events.Where(x => x.ID == NextEv))
        {
            EvName = ev.EventName;
            RequestPlayers = ev.RequiredPlayers;
        }

        return name;
    }
    public static string GetEvName(int EventID)
    {
        string name = "コレが表示されるという事は何かがおかしいという事。B";
        
        if (NextEv == 0)
        {
            name = "無し";
            return name;
        }

        foreach (var ev in Events.Where(x => x.ID == EventID))
        {
            name = ev.EventName;
        }
        return name;
    }
    public static void EvReset()
    {
        NextEv = 0;
        RequestPlayers = 0;
        CurrentEventID = 0;
        EvName = "無し";
    }
}

