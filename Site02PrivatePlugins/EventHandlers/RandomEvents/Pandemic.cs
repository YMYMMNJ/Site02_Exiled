using System.Collections.Generic;
using CustomPlayerEffects;
using MEC;
using Player = Exiled.Events.Handlers.Player;
using Cassie = Exiled.API.Features.Cassie;
using Exiled.API.Features.Doors;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using Exiled.CustomRoles.API.Features;
using Exiled.API.Extensions;
using Site02.Component;
using Exiled.API.Features;
using Site02.API;
using Site02.Info;
using ProjectMER.Features;
using LabApi.Features.Wrappers;
using Interactables.Interobjects.DoorButtons;
using Room = Exiled.API.Features.Room;
using Site02.Extensions;
using Site02.Interface;
using AssistUnit.API.Extensions;


namespace Site02.RandomEvents;

public class Pandemic : ISite02RandomEvent
{
    private static Config config = Plugin.Instance.Config;

    public string EventName { get; set; } = "パンデミック！";
    public int ID { get; set; } = 2;
    public float Chance { get; set; } = config.Pandemic;
    public int RequiredPlayers { get; set; } = 8;
    public List<RoleTypeId> RequiredRoles { get; set; }
    
    private Dictionary<Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Player, List<CoroutineHandle>>();

    string hint = "";
    float Duration = 0;
    public void Execute()
    {
        var HCZArmory = Exiled.API.Enums.RoomType.HczArmory;
        var ZombieSpawnPoint = RoomType.EzDownstairsPcs;

        if (Room.Get(ZombieSpawnPoint) == null)
            ZombieSpawnPoint = RoomType.EzIntercom;

        Timing.CallDelayed(0.1f, () =>
        {
            foreach (var door in Exiled.API.Features.Doors.Door.List.Where(x => x.Room?.Type == HCZArmory && x.IsKeycardDoor))
            {
                door.IsOpen = true;
            }
        });

        Timing.CallDelayed(0.1f, () =>
        {
            foreach (var Guard in Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.FacilityGuard && p.IsConnected && !p.ReferenceHub.IsAssistUnit()).ToList())
            {
                Timing.CallDelayed(0.1f, delegate
                {
                    Guard.Teleport(HCZArmory);
                    Guard.AddItem(ItemType.Adrenaline);
                });
            }

        });

        int movietime = 0;

        Timing.CallDelayed(0.1f, () =>
        {
            foreach (var infected in Exiled.API.Features.Player.List.Where(p => p.Role.Side == Side.Scp && p.IsConnected).ToList())
            {
                Timing.CallDelayed(0.1f, delegate
                {
                    CustomRole.Get(3).AddRole(infected);
                    infected.EnableEffect<MovementBoost>(15, 40, false);
                });
                Timing.CallDelayed(0.15f, delegate
                {
                    infected.Teleport(ZombieSpawnPoint);
                    infected.ChangeAppearance(RoleTypeId.FacilityGuard);
                });
                Timing.CallDelayed(movietime + 1f, delegate
                {
                    CustomRole.TryGet(3, out var cistm);                   
                    infected.ShowHint("<size=120%>" + cistm.Name+ "</size>"  + "\n" + cistm.Description, 28);
                });
            }
        });
        Timing.CallDelayed(0.6f, () =>
        {
            if (CustomRole.TryGet(3, out var cr))
            {
                foreach (var player in Exiled.API.Features.Player.List.Where(x => !cr.TrackedPlayers.Contains(x) || (!x.IsScp || (!x.IsTutorial && x.IsCustomSCPRole()))))
                {
                    MovieEffects.StartMovieAndSceneChange(player, new Vector3(0, 401.9f, 4), "TestRoom", new Vector3(0, 400, 0));
                    MovieEffects.CameraMove(player, new Vector3(0, 400, -4f), 0.5f, new Vector3(0, 396, -8));
                    MovieEffects.EndMovieScene(player, movietime, "TestRoom");
                }
            }
            AudioClips.CreateGlobal("Evolution", 1f);
        });
        Timing.CallDelayed(movietime + 1f, () =>
        {
            Cassie.MessageTranslated("Danger, security breach detected in SCP 0 0 8 containment chamber. Alpha warhead emergency detonation sequence will be initiated", "危険、SCP-008保管室にて異常を検知。間もなく核弾頭緊急爆発シーケンスが開始されます。");

            int SaveRoundID = Component.Component.RoundID;

            Timing.CallDelayed(20, delegate
            {
                if (SaveRoundID == Site02.Component.Component.RoundID)
                {
                    Cassie.MessageTranslated("Alpha warhead emergency detonation sequence has been stopped by unknown", translation: "不明 によって核弾頭緊急爆破シーケンスが停止されました。");
                }
            });
        });

        var room = Room.Get(RoomType.HczTestRoom);
        ProjectMER.Features.MapUtils.LoadMap("Room008");

        Timing.CallDelayed(0.2f, delegate
        {
            rechance:

            int rnd = UnityEngine.Random.Range(1, 5);
            RoomType roomType;
            Vector3 pos;
            Room room;

            if (rnd == 1)
            {
                roomType = RoomType.HczHid;
                pos = new Vector3(-4.2f, 6, -1.7f);
            }
            else if (rnd == 2)
            {
                roomType = RoomType.Hcz049;
                pos = new Vector3(5.5f, 91, -10.5f);
            }
            else if (rnd == 3)
            {
                roomType = RoomType.EzDownstairsPcs;
                pos = new Vector3(5.5f, 1, -3);
            }
            else
            {
                roomType = RoomType.HczTestRoom;
                pos = new Vector3(0.85f, 1, -5.2f);
            }
            Log.Info(roomType);
            Log.Info(pos);
            room = Room.Get(roomType);

            if (room == null)
                goto rechance;

            Exiled.CustomItems.API.Features.CustomItem.TrySpawn(22, Room.Get(roomType).Transform.TransformPoint(pos), out var _);

        });

    }
}
 