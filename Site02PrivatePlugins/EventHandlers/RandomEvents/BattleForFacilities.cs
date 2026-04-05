using CustomPlayerEffects;
using MEC;
using APIPlayer = Exiled.API.Features.Player;
using Exiled.API.Features.Doors;
using System.Linq;
using PlayerRoles;
using Exiled.API.Enums;
using Exiled.API.Features;
using System.Collections.Generic;
using Site02.Interface;

namespace Site02.RandomEvents;

public class BattleForFacilities : ISite02RandomEvent
{
    private static Site02.Config config = Plugin.Instance.Config;

    public string EventName { get; set; } = "ÉTÉCÉg02ëàíDêÌ";
    public int ID { get; set; } = 6;
    public float Chance { get; set; } = config.BattleForFacilities;
    public int RequiredPlayers { get; set; } = 8; 
    public List<RoleTypeId> RequiredRoles { get; set; }


    public void Execute()
    {
        Timing.CallDelayed(0.1f, delegate
        {
            Timing.CallDelayed(1, delegate
            {
                Site02.AudioClips.CreateGlobal("MTF");
            });

            foreach (var player in APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.ClassD && x.IsConnected))
            {
                player.Role.Set(RoleTypeId.ChaosConscript);
                player.MaxHealth = 125;
                player.Health = 125;
            }

            var guards = APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.FacilityGuard && x.IsConnected).ToList();
            if (guards.Count > 0)
            {
                var randomGuard = guards[UnityEngine.Random.Range(0, guards.Count)];
                randomGuard.Role.Set(RoleTypeId.NtfCaptain);

                foreach (var guard in guards.Where(x => x != randomGuard))
                {
                    guard.Role.Set(RoleTypeId.NtfSergeant);
                }
            }

            foreach(var door in Door.List.Where(x => x.Type == DoorType.PrisonDoor))
            {
                door.IsOpen = true;
            }
            foreach(var scientist in APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.Scientist && x.IsConnected))
            {
                scientist.Handcuff();
                scientist.Teleport(RoomType.LczClassDSpawn);
                Timing.CallDelayed(4, () =>
                {
                    scientist.RemoveHandcuffs();
                });
            }
            foreach(var SCPs in APIPlayer.List.Where(x => x.Role.Side == Side.Scp && x.IsConnected))
            {
                SCPs.EnableEffect<DamageReduction>(200, 480, false);
            }

            Respawn.GrantTokens(Faction.FoundationStaff, 1);
            Respawn.GrantTokens(Faction.FoundationEnemy, 1);

        });
    }
}