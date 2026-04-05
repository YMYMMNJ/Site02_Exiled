using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.Events.EventArgs;
using Exiled.API.Enums;
using MEC;
using PlayerHandler = Exiled.Events.Handlers.Player;
using Exiled.API.Features;
using Cassie = Exiled.API.Features.Cassie;
using Exiled.API.Features.Doors;
using Exiled.Events.EventArgs.Player;
using Player = Exiled.API.Features.Player;
using Microsoft.Win32.SafeHandles;
using System.Net;

namespace Site02.PlayerStatus
{
    public class CampTimer
    {
        public static Dictionary<Player, CampTimerData> PlayerData = new();
        public static Dictionary<Player, CoroutineHandle> CampTimerCoroutines = new();
        private static Config config = Plugin.Instance.Config;

        public static readonly HashSet<RoomType> TargetRooms = new()
        {
            RoomType.Lcz914,
            RoomType.Lcz330,
            RoomType.LczGlassBox,
            RoomType.HczArmory,
            RoomType.Hcz096,
            RoomType.Hcz106,
            RoomType.EzGateA,
            RoomType.EzGateB,
            RoomType.EzIntercom,
            RoomType.EzVent,
            RoomType.Surface
        };

        public static void AddCampTimer(Player player)
        {
            if (!config.enable_camp_timer || CampTimerCoroutines.ContainsKey(player)) return;

            if (!PlayerData.TryGetValue(player, out var data))
            {
                data = new CampTimerData();
                PlayerData[player] = data;
            }

            CampTimerCoroutines[player] = Timing.RunCoroutine(CampTimerCoroutine(player, data));
        }

        public static void LeftCampTimer(Player player)
        {
            if (player == null) return;

            PlayerData.Remove(player);

            if (CampTimerCoroutines.TryGetValue(player, out var handle))
            {
                Timing.KillCoroutines(handle);
                CampTimerCoroutines.Remove(player);
            }
        }

        public static void TimerSet(Player player, float amount)
        {
            if (!PlayerData.TryGetValue(player, out var data))
            {
                data = new CampTimerData();
                PlayerData[player] = data;
            }

            data.CampTimerCount = amount;
        }

        public static IEnumerator<float> CampTimerCoroutine(Player player, CampTimerData data)
        {
            float campTimeLimit = config.camp_time_limit;

            while (Round.InProgress)
            {
                if (Warhead.IsDetonated || player.IsDead)
                    yield break;

                var roomType = player.CurrentRoom?.Type ?? RoomType.Unknown;

                if (roomType == RoomType.Unknown)
                {
                    yield return Timing.WaitForSeconds(1f);
                }

                if (TargetRooms.Contains(roomType))
                {
                    data.CampTimerCount += (roomType is RoomType.EzGateA or RoomType.EzGateB) ? 0.5f : 1f;

                    if (data.CampTimerCount >= campTimeLimit)
                    {
                        Timing.CallDelayed(3f, () => ExecutePunishments(player, data));
                        ResetCampTimer(data);

                        foreach (var p in Player.List.Where(x => x.CurrentRoom != null && x.CurrentRoom.Type == player.CurrentRoom.Type))
                            p.EnableEffect<Scanned>(1, 5, false);
                    }
                    else
                    {
                        HandleNotifications(player, data, campTimeLimit);
                    }
                }
                else
                {
                    data.CampTimerCount = Math.Max(0f, data.CampTimerCount - 1f);
                }

                yield return Timing.WaitForSeconds(1f);
            }
        }

        public static void ResetCampTimer(CampTimerData data)
        {
            data.CampTimerCount = 0f;
            data.Notified30 = data.Notified20 = data.Notified10 = false;
        }

        public static void HandleNotifications(Player player, CampTimerData data, float campTimeLimit)
        {
            var remaining = campTimeLimit - data.CampTimerCount;

            if (remaining <= 10f && !data.Notified10)
            {
                Notify(player, data, 10);
            }
            else if (remaining <= 20f && !data.Notified20)
            {
                Notify(player, data, 20);
            }
            else if (remaining <= 30f && !data.Notified30)
            {
                Notify(player, data, 30);
            }
        }

        private static void Notify(Player player, CampTimerData data, int time)
        {
            if (player.CurrentRoom != null)
            {

                Map.PlayAmbientSound(1);
                if (!player.CurrentRoom.AreLightsOff)
                    player.CurrentRoom.TurnOffLights(0.1f);

                switch (time)
                {
                    case 10: data.Notified10 = true; break;
                    case 20: data.Notified20 = true; break;
                    case 30: data.Notified30 = true; break;
                }

            }
        }

        public static void ExecutePunishments(Player player, CampTimerData data)
        {
            if (player.CurrentRoom == null)
            {
                Log.Warn("CurrentRoom is Null");
                return;
            }
            else
            {
                var currentRoom = player.CurrentRoom?.Type ?? RoomType.Unknown;

                if (currentRoom == RoomType.Surface)
                {
                    foreach (var door in Door.List.Where(x => (x.Type is DoorType.GateA or DoorType.GateB) && !x.IsElevator && !x.IsLocked))
                    {
                        if (door != null)
                        {
                            door.IsOpen = true;
                            door.Lock(10, DoorLockType.AdminCommand);
                        }
                    }
                }
                else if (currentRoom != RoomType.Hcz079)
                {
                    foreach (var door in Door.List.Where(x => x.Room?.Type == currentRoom && !x.IsElevator && !x.IsLocked))
                    {
                        if (door != null)
                        {
                            door.IsOpen = true;
                            door.Lock(10, DoorLockType.AdminCommand);
                        }
                    }
                }

                if (player.IsHuman && !Cassie.IsSpeaking)
                {
                    Cassie.MessageTranslated(".g1 .g1 .g1 .g1 .g1 .g1 .g5", "", false, false, false);
                }

                foreach (var scp in Player.List.Where(x => x.IsScp && x.CurrentRoom?.Zone == player.CurrentRoom?.Zone && x.IsConnected))
                {
                    scp.ShowHint($"<b>{player.CurrentRoom?.Type}</b>\n<size=90%>で物音がした。</size>");
                }

                player.CurrentRoom?.TurnOffLights(10f);

                foreach (var p in Player.List.Where(x => x.CurrentRoom != null && x.CurrentRoom.Type == currentRoom))
                {
                    TimerSet(p, -50);
                }
            }
        }
        public static void ClearCampTimer()
        {
            PlayerData.Clear();
        }
    }
        
    public class CampTimerData
    {
        public float CampTimerCount { get; set; } = 0f;
        public bool Notified30 { get; set; } = false;
        public bool Notified20 { get; set; } = false;
        public bool Notified10 { get; set; } = false;
    }
}
