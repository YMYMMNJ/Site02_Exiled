using System.Collections.Generic;
using MEC;
using Player = Exiled.Events.Handlers.Player;
using APIPlayer = Exiled.API.Features.Player;
using Exiled.API.Features.Doors;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using Exiled.API.Features;
using System;
using static Site02.RandomEvents.RandomEventChance;
using Site02.EventHandlers.ActiveSkills.C;
using Site02.Interface;
using AssistUnit.API.Extensions;


namespace Site02.RandomEvents;

public class Revised : ISite02RandomEvent
{
    private static Site02.Config config = Plugin.Instance.Config;
    public string EventName { get; set; } = "改訂されたエントリ";
    public int ID { get; set; } = 5;
    public float Chance { get; set; } = config.Revised;
    public int RequiredPlayers { get; set; } = 8;
    public List<RoleTypeId> RequiredRoles { get; set; }

    private static List<CoroutineHandle> RunnigCoroutines = new();
    
    public void Execute()
    {
        Timing.CallDelayed(0.1f, delegate
        {
            Active173C.CT = 180;
            Active173C.MaxCT /= 2f;

            if (config._173_c_skill)
                Active173C.UsableCount = 10;

            foreach (var SCPs in APIPlayer.List.Where(x => x.IsScp && x.IsConnected))
            {
                SCPs.Role.Set(RoleTypeId.Scp173, SpawnReason.ForceClass);
            }

            var guards = APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.FacilityGuard || x.Role.Type == RoleTypeId.ChaosConscript && x.IsConnected && !x.ReferenceHub.IsAssistUnit()).ToList();
            if (guards.Count > 0)
            {
                var randomGuard = guards[UnityEngine.Random.Range(0, guards.Count)];

                randomGuard.Role.Set(RoleTypeId.NtfCaptain, SpawnReason.ForceClass);
                randomGuard.Teleport(RoomType.EzGateA);

                foreach (var guard in guards.Where(x => x != randomGuard))
                {
                    guard.Role.Set(RoleTypeId.NtfSergeant, SpawnReason.ForceClass);
                    guard.Teleport(RoomType.EzGateA);
                }
            }
            foreach (var DoorGateA in Door.List.Where(x => x.Type == DoorType.GateA))
            {
                DoorGateA.IsOpen = true;
            }
            foreach (var GateAEv in Door.List.Where(x => x.Type == DoorType.ElevatorGateA))
            {
                GateAEv.Lock(200, DoorLockType.AdminCommand);
            }

            Site02.AudioClips.CreateGlobal("MTF");

            Timing.CallDelayed(1, delegate
            {
                RunnigCoroutines.Add(Timing.RunCoroutine(Spawn()));
            });
        });
    }

    private static IEnumerator<float> Spawn()
    {
        double nextRespawnTime = 90;
        int AutoNuke = 420 + UnityEngine.Random.Range(0, 120);
        DateTime NextRespawn = DateTime.Now + TimeSpan.FromSeconds(nextRespawnTime);

        while (Round.InProgress)
        {
            Site02.Info.RespawnTimer.ExInfo =
                $"\n<size=80%>SCP-173のリスポーンまで {Math.Round((NextRespawn - DateTime.Now).TotalSeconds)}秒 | " +
                $"施設の放棄決定まで {AutoNuke / 60}分</size>";

            AutoNuke -= 1;

            if (AutoNuke <= 0)
            {
                Warhead.Start(true);
            }

            if (APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.Scp173).Count() == 0 || Warhead.IsInProgress || Warhead.IsDetonated)
            {
                Site02.Info.RespawnTimer.ExInfo = $"";
                yield break;
            }

            if (NextRespawn < DateTime.Now)
            {
                NextRespawn = DateTime.Now + TimeSpan.FromSeconds(nextRespawnTime);

                foreach (APIPlayer _173 in APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.Scp173 && x.IsConnected))
                {
                    _173.Health = Math.Max(1, _173.MaxHealth * 0.9f);
                    _173.MaxHealth = Math.Max(100, _173.MaxHealth * 0.9f);
                }

                Respawn();
            }
            yield return Timing.WaitForSeconds(1);
        }
    }


    public static void Respawn()
    {
        var spec = APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.Spectator && x.IsConnected).ToList();

        choose:

        if (spec.Count == 0)
            return;

        var target = spec[UnityEngine.Random.Range(0, spec.Count)];
        if (target == null)
        {
            spec.Remove(target);
            goto choose;
        }

        target.Role.Set(RoleTypeId.Scp173);
        var rnd173 = APIPlayer.List.FirstOrDefault(x => x != target && x.Role.Type == RoleTypeId.Scp173);
        target.Position = rnd173.Position;
    }
}