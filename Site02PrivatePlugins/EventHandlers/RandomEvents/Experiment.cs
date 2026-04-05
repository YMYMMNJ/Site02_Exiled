using System.Collections.Generic;
using CustomPlayerEffects;
using MEC;
using Player = Exiled.Events.Handlers.Player;
using Exiled.API.Features.Doors;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using LightContainmentZoneDecontamination;
using Exiled.API.Features.Roles;
using System.Xml.Linq;
using static Site02.Component.Component;
using Exiled.API.Features;
using static Site02.RandomEvents.RandomEventChance;
using System.IO;
using Site02.PlayerStatus;
using Exiled.API.Features.Spawn;
using Site02.Interface;
using AssistUnit.API.Extensions;


namespace Site02.RandomEvents;

public class Experiment : ISite02RandomEvent
{
    private static Config config = Plugin.Instance.Config;
    public string EventName { get; set; } = "9時21分...";
    public int ID { get; set; } = 3;
    public float Chance { get; set; } = config.Experiment;
    public int RequiredPlayers { get; set; } = 5;
    public List<RoleTypeId> RequiredRoles { get; set; } = new List<RoleTypeId>() { RoleTypeId.Scp173 };
    public void Execute()
    {        
        Timing.CallDelayed(0.1f, delegate
        {
            var Players = Exiled.API.Features.Player.List.Where(p => p.IsAlive).ToList();

            var Humans = Exiled.API.Features.Player.List.Where(p => p.IsHuman && p.Role.Type != RoleTypeId.ChaosConscript && p.IsConnected).ToList();
            var Scientist = Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.Scientist && p.IsConnected).ToList();
            var ClassD = Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.ClassD && p.IsConnected).ToList();
            var Guards = Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.FacilityGuard && p.IsConnected && !p.IsNPC).ToList();
            var OneSevenThree = Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.Scp173 && p.IsConnected).ToList();
            var AI = Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.Scp079 && p.IsConnected).ToList();
            var Bone = Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.Scp3114 && p.IsConnected).ToList();

            var Camber = Exiled.API.Enums.SpawnLocationType.Inside173Gate;
            var WaitingRoom = Room.Get(RoomType.Lcz173).Transform.TransformPoint(new Vector3(6, 12.5f, 0));

          
            if (OneSevenThree.Count == 0)
            {
                EvName = "無し";
                return;
            }

            if (Bone.Count > 0)
            {
                foreach( var b in Bone)
                {
                    b.Position = Door.Get(DoorType.Scp173NewGate).Position + Vector3.up;
                }
            }

            RecontTimers.AddTime(40, "");

            DisablerForEv = true;

            //DecontaminationController.Singleton.NetworkDecontaminationOverride = DecontaminationController.DecontaminationStatus.Disabled;
            Map.IsDecontaminationEnabled = false;


            foreach (var door in Door.List.Where(x => x.Type == DoorType.Scp173Gate || x.Type == DoorType.Scp173Connector || x.Type == DoorType.Scp173Bottom))
            {
                door.ChangeLock(DoorLockType.AdminCommand);
            }

            foreach (var humans in Humans)
            {
                humans.Teleport(WaitingRoom);
                humans.EnableEffect<DamageReduction>(100, 35);
            }
            foreach (var nards in Scientist)
            {
                nards.ClearInventory();
                Timing.CallDelayed(0.1f, delegate
                {
                    nards.AddItem(ItemType.KeycardResearchCoordinator);
                });
            }
            foreach (var orange in ClassD)
            {
                orange.ClearInventory();
                Timing.CallDelayed(0.1f, delegate
                {
                    orange.AddItem(ItemType.Coin);
                });
            }
            foreach (var onesevthre in OneSevenThree)
            {
                onesevthre.Teleport(Camber);
            }
            foreach (var ai in AI)
            {
                if (ai.Role.Is(out Scp079Role scp079))
                {
                    scp079.Energy = -100;
                }
            }

            Timing.CallDelayed(4, delegate
            {
                Site02.AudioClips.CreateGlobal("Intro1");

                foreach (var humans in Humans)
                {
                    humans.Broadcast(5, "Dクラス職員達はSCP-173収容室に入ってください。");
                }
            });

            Timing.CallDelayed(13, delegate
            {
                Site02.AudioClips.CreateGlobal("Intro3");

                foreach (var humans in Humans)
                {
                    humans.Broadcast(12, "あー...どうやらドア制御システムに問題が起こった。ドアが反応しないので、直接SCP-173収--");
                }
            });
            Timing.CallDelayed(23, delegate
            {
                foreach (var door in Door.List.Where(x => x.Type == DoorType.Scp173Connector || x.Type == DoorType.Scp173Bottom))
                {
                    door.IsOpen = true;
                }
            });
            Timing.CallDelayed(24.5f, delegate
            {
                foreach (var door in Door.List.Where(x => x.Type == DoorType.Scp173Gate))
                {
                    door.IsOpen = true;
                }
                foreach (var onesevthre in OneSevenThree)
                {
                    onesevthre.CurrentRoom.TurnOffLights(7);
                    onesevthre.EnableEffect<Slowness>(55, 7);
                }
            });
            Timing.CallDelayed(35, delegate
            {
                Site02.AudioClips.CreateGlobal("Alarm");
                Map.IsDecontaminationEnabled = true;
                DisablerForEv = false;

                foreach (var ai in AI)
                {
                    if (ai.Role.Is(out Scp079Role scp079))
                    {
                        scp079.Energy = 100;
                    }
                }
            });
        });
    }
}