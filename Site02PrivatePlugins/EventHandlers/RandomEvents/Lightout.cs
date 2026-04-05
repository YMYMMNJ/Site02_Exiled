using System.Collections.Generic;
using CustomPlayerEffects;
using MEC;
using Player = Exiled.Events.Handlers.Player;
using Exiled.API.Features.Doors;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Map;
using PlayerRoles.PlayableScps;
using System;
using Random = UnityEngine.Random;
using Site02.EventHandlers;
using Site02.Interface;
using Site02.Facility;


namespace Site02.RandomEvents;

public class Lightout : ISite02RandomEvent
{
    private static Config config = Plugin.Instance.Config;

    public string EventName { get; set; } = "消灯";
    public int ID { get; set; } = 4;
    public float Chance { get; set; } = config.Lightout;
    public int RequiredPlayers { get; set; } = 0; 
    public List<RoleTypeId> RequiredRoles { get; set; }

    private static int CoolDown = 0;

    public void Execute()
    {
        foreach (var tesla in Exiled.API.Features.TeslaGate.List)
        {
            tesla.Base.enabled = false;
        }


        EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(BlackOutDelay()));
        IEnumerator<float> BlackOutDelay()
        {
            int delay = 60;
            bool ShouldDo = false;

            while (Round.InProgress)
            {
                if (delay > 0 && !ShouldDo)
                {
                    delay -= 1;
                    if (delay == 0)
                    {
                        ShouldDo = true;
                    }

                    yield return Timing.WaitForSeconds(1);
                }

                if (ShouldDo)
                {
                    ShouldDo = false;
                    Log.Info($"LightOut mode type: {config.lightouttype}");
                    RandomEventChance.EvName = "消灯";

                    Cassie.MessageTranslated(".g1 .g1 .g1 Warning. The main power system .g4 .g3 has been .g5 stopped. Please Start .g5 the emergency generator.", "警告、主電源システムが停止しました。非常用発電機を起動してください。");
                    EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(BlackOut()));
                    yield break;
                }
            }
        }

        IEnumerator<float> BlackOut()
        {
            while (Round.InProgress)
            {
                CoolDown = 5;

                //Stop
                if (int.Parse(config.lightouttype) == 2 && Generator.List.Where(x => x.IsEngaged).Count() >= 2)
                {
                    Stop();
                    yield break;
                }
                else if (int.Parse(config.lightouttype) == 1 && Generator.List.Where(x => x.IsEngaged).Count() >= 3)
                {
                    Stop();
                    yield break;
                }

                //Type2
                if (int.Parse(config.lightouttype) == 2)
                {
                    CameraScan.ScanCoolTime = 60;
                    foreach (var tesla in Exiled.API.Features.TeslaGate.List)
                    {
                        tesla.Base.enabled = false;
                    }


                    BlackOutLcz1();
                    BlackOutHcz1();
                    BlackOutEz1();
                    yield return Timing.WaitForSeconds(CoolDown + 0.5f);
                }

                /*var InLcz = Exiled.API.Features.Player.List.Where(x => x.CurrentRoom.Zone == ZoneType.LightContainment);
                var InHcz = Exiled.API.Features.Player.List.Where(x => x.CurrentRoom.Zone == ZoneType.HeavyContainment);
                var InEz = Exiled.API.Features.Player.List.Where(x => x.CurrentRoom.Zone == ZoneType.Entrance);

                //Lcz
                if (Random.Range(0.0f, 100.0f) < 1 + InLcz.Count() / 2)
                    BlackOutLcz1();
                if (Random.Range(0.0f, 100.0f) < 1 + InLcz.Count() / 2)
                    BlackOutLcz2();
                if (Random.Range(0.0f, 100.0f) < 1 + InLcz.Count() / 2)
                    BlackOutLcz3();
                //Hcz
                if (Random.Range(0.0f, 100.0f) < -0.5f + InHcz.Count() / 2)
                    BlackOutHcz1();
                if (Random.Range(0.0f, 100.0f) < -0.5f + InHcz.Count() / 2)
                    BlackOutHcz2();
                if (Random.Range(0.0f, 100.0f) < -0.5f + InHcz.Count() / 2)
                    BlackOutHcz3();
                //Ez
                if (Random.Range(0.0f, 100.0f) < InEz.Count() - 1)
                    BlackOutEz1();
                if (Random.Range(0.0f, 100.0f) < InEz.Count() - 1)
                    BlackOutEz2();
                */

                else if (int.Parse(config.lightouttype) == 1)
                {
                    float LczChance = 20;
                    float HczChance = 18;
                    float EzChance = 16;

                    var engaged = Generator.List.Where(x => x.IsEngaged);
                    //Lcz
                    if (engaged.Count() < 1)
                    {
                        if (Random.Range(0.0f, 100.0f) < LczChance)
                            BlackOutLcz1();
                        if (Random.Range(0.0f, 100.0f) < LczChance)
                            BlackOutLcz2();
                        if (Random.Range(0.0f, 100.0f) < LczChance)
                            BlackOutLcz3();
                    }
                    //Hcz
                    if (engaged.Count() < 3)
                    {
                        if (Random.Range(0.0f, 100.0f) < HczChance)
                            BlackOutHcz1();
                        if (Random.Range(0.0f, 100.0f) < HczChance)
                            BlackOutHcz2();
                        if (Random.Range(0.0f, 100.0f) < HczChance)
                            BlackOutHcz3();
                    }
                    //Ez
                    if (engaged.Count() < 2)
                    {
                        if (Random.Range(0.0f, 100.0f) < EzChance - 1)
                            BlackOutEz1();
                        if (Random.Range(0.0f, 100.0f) < EzChance - 1)
                            BlackOutEz2();
                    }
                    CoolDown = Math.Max(CoolDown, 5);

                    yield return Timing.WaitForSeconds(CoolDown);
                }

            }
        }
    }


    //LCZ
    public static void BlackOutLcz1()
    {
        Map.TurnOffAllLights(10, ZoneType.LightContainment);
        CoolDown = Math.Max(CoolDown, 10);
    }
    public static void BlackOutLcz2()
    {
        Map.TurnOffAllLights(15, ZoneType.LightContainment);
        CoolDown = Math.Max(CoolDown, 15);
    }
    public static void BlackOutLcz3()
    {
        Map.TurnOffAllLights(20, ZoneType.LightContainment);
        CoolDown = Math.Max(CoolDown, 20);
    }
    //HCZ
    public static void BlackOutHcz1()
    {
        Map.TurnOffAllLights(10, ZoneType.HeavyContainment);
        CoolDown = Math.Max(CoolDown, 10);
    }
    public static void BlackOutHcz2()
    {
        Map.TurnOffAllLights(15, ZoneType.HeavyContainment);
        CoolDown = Math.Max(CoolDown, 15);
    }
    public static void BlackOutHcz3()
    {
        Map.TurnOffAllLights(20, ZoneType.HeavyContainment);
        CoolDown = Math.Max(CoolDown, 20);
    }
    //EZ
    public static void BlackOutEz1()
    {
        Map.TurnOffAllLights(8, ZoneType.Entrance);
        CoolDown = Math.Max(CoolDown, 10);
    }
    public static void BlackOutEz2()
    {
        Map.TurnOffAllLights(12, ZoneType.Entrance);
        CoolDown = Math.Max(CoolDown, 15);
    }
    public static void BlackOutEz3()
    {
        Map.TurnOffAllLights(16, ZoneType.Entrance);
        CoolDown = Math.Max(CoolDown, 20);
    }

    public static void Stop()
    {
        Cassie.MessageTranslated("Facility main power system is back in operational mode.", "施設の主電源システムは運用モードに戻りました。", false, false);
        foreach (var tesla in Exiled.API.Features.TeslaGate.List)
        {
            tesla.Base.enabled = true;
        }
    }
}