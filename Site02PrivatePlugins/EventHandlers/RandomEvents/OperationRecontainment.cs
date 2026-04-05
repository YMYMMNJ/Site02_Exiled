using System.Collections.Generic;
using CustomPlayerEffects;
using MEC;
using APIPlayer = Exiled.API.Features.Player;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.CustomItems.API.Features;
using Interactables.Interobjects.DoorUtils;
using Site02.Interface;


namespace Site02.RandomEvents;

public class OperationRecontainment : ISite02RandomEvent
{
    private static Site02.Config config = Plugin.Instance.Config;
    public string EventName { get; set; } = "çƒé˚óeçÏêÌ";
    public int ID { get; set; } = 7;
    public float Chance { get; set; } = config.RecontainmentStrategy;
    public int RequiredPlayers { get; set; } = 5;
    public List<RoleTypeId> RequiredRoles { get; set; }

    private List<CoroutineHandle> RunnigCoroutines;

    public void Execute()
    {
        Timing.CallDelayed(1, delegate
        {
            Respawn.GrantInfluence(Faction.FoundationStaff, 12);
            PlayerStatus.RecontTimers.AddTime(60, "");
            Site02.AudioClips.CreateGlobal("MTF");
        });

        var scientists = APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.Scientist && x.IsConnected).ToList();
        if (scientists.Count > 0)
        {
            var randomGuard = scientists[UnityEngine.Random.Range(0, scientists.Count)];
            randomGuard.Role.Set(RoleTypeId.NtfCaptain);

            foreach (var scientist in scientists.Where(x => x != randomGuard))
            {
                scientist.Role.Set(RoleTypeId.NtfSergeant);
            }
        }

        foreach (var guards in APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.FacilityGuard && x.IsConnected ))
        {
            guards.MaxHealth += 25;
            guards.Health += 25;
            guards.ClearInventory();
            guards.AddItem(ItemType.GunCrossvec);
            guards.AddItem(ItemType.ArmorCombat);
            guards.AddItem(ItemType.KeycardGuard);
            guards.AddItem(ItemType.GrenadeFlash);
            guards.AddItem(ItemType.Radio);
            guards.AddItem(ItemType.Medkit);
            guards.AddItem(ItemType.Adrenaline);
            guards.AddAmmo(AmmoType.Nato9, 80);
        }

        var room049 = Room.Get(RoomType.Hcz049);

        for (int i = 0; i < 7; i++)
        {
            CustomItem.TrySpawn(10000, room049.Transform.TransformPoint(0.6f, 91f, 7.14f), out var Lavender);
        }

        CustomItem.TrySpawn(10002, room049.Transform.TransformPoint(3.33f, 91f, 7.14f), out var ContainmentBox);

        for (int i = 0; i < 2; i++)
        {
            CustomItem.TrySpawn(10001, Room.Get(RoomType.Hcz096).Transform.TransformPoint(-3.1f, 1, -0.5f), out var JuteBag);
        }


        Timing.CallDelayed(1, delegate
        {
            RunnigCoroutines.Add(Timing.RunCoroutine(SCPBuffCor()));
        });

    }

    private IEnumerator<float> SCPBuffCor()
    {
        while(Round.InProgress)
        {
            foreach(var SCPs in APIPlayer.List.Where(x => x.IsScp && x.Role.Type != RoleTypeId.Scp0492 && x.IsConnected))
            {
                if (SCPs.GetEffectIntensity<MovementBoost>() < 3)
                {
                    SCPs.EnableEffect(EffectType.MovementBoost, 3, 0);
                }
            }
            yield return Timing.WaitForSeconds(1);
        }
    }
}