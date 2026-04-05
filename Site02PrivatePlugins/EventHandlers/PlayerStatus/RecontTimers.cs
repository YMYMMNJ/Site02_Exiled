using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using MEC;
using PlayerRoles;
using ProjectMER.Features.Objects;
using ProjectMER.Features;
using Site02.Info;
using static Site02.Component.Component;
using Cassie = Exiled.API.Features.Cassie;
using UnityEngine;
using Random = System.Random;

namespace Site02.PlayerStatus
{
    public class RecontTimers
    {
        private static Site02.Config config = Plugin.Instance.Config;

        public static DateTime RemainRecontTime { get; set; } = DateTime.MinValue;

        public static float AddTimeAmount = 0;
        private static int BorrowTime = 0;

        public static float CountBoost { get; set; } = 0;
        public static float AdminCommand { get; set; } = 0;
        private static float DetonatedPenalty { get; set; } = 0;
        public static float Penalty { get; set; } = 0;

        public static string TimeLog = "";
        public static string PlusOrMinusA = "";
        public static string PlusOrMinusB = "";

        public static bool IsSacrificed
        {
            get { return Component.Component.IsSacrificed; }
            set { Component.Component.IsSacrificed = value; }
        }
        public static bool IsCalledSequence
        {
            get { return Component.Component.IsCalledSequence; }
            set { Component.Component.IsCalledSequence = value; }
        }

        private static float damageAmount;
        private static readonly float killDistance = 1.2f;
        private static Vector3 killPos = Vector3.zero;

        public static void DefaultRecontTimer()
        {
            TimeLog = "";
            AdminCommand = 0;
            DetonatedPenalty = 0;
            Penalty = 0;
            RemainRecontTime = DateTime.Now + TimeSpan.FromSeconds(config.Oldmen_recont_delay);
            PlusOrMinusA = "";
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(TimeCount()));
        }

        private static IEnumerator<float> TimeCount()
        {
            while (Round.InProgress)
            {
                if (RemainRecontTime < DateTime.Now)
                {
                    Recont();
                    yield break;
                }

                if (Warhead.IsDetonated)
                    DetonatedPenalty = float.Parse(config.Oldmen_detonated_penalty);

                float generatorPenalty = Generator.List.Count(x => x.IsEngaged) * float.Parse(config.Oldmen_engaged_penalty);
                CountBoost = Math.Min(1, generatorPenalty + AdminCommand + DetonatedPenalty + Penalty);
                ExInfo.CountBoost = CountBoost;

                RemainRecontTime -= TimeSpan.FromSeconds(CountBoost);
                PlusOrMinusB = CountBoost > 0 ? "+" : "";

                yield return Timing.WaitForSeconds(1 - CountBoost);
            }
        }
        public static void AddTime(float amount = 0, string reason = "不明")
        {
            RemainRecontTime += TimeSpan.FromSeconds(amount);
            AddTimeAmount = amount;
            TimeLog = reason;
            PlusOrMinusA = AddTimeAmount > 0 ? "+" : "";

            if (count <= 0)
                EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(autodelete(8)));
        }
        private static int count = 0;
        private static IEnumerator<float> autodelete(int time)
        {
            count = time;
            while (true)
            {
                count -= 1;
                if (count == 0)
                {
                    TimeLog = string.Empty;
                    yield break;
                }
                yield return Timing.WaitForSeconds(1);
            }
        }

        public static int GetRemainTime() => (int)(RemainRecontTime - DateTime.Now).TotalSeconds;

        public static void SetBorrowTime() => BorrowTime = 30;

        [Obsolete]
        public static void OverTime()
        {
            SetBorrowTime();
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(OverTimeCount()));
        }

        private static IEnumerator<float> OverTimeCount()
        {
            while (Round.InProgress && RemainRecontTime > DateTime.Now)
            {
                if (BorrowTime > 0)
                {
                    BorrowTime--;
                    foreach (var oldman in Player.List.Where(x => x.Role.Type == RoleTypeId.Scp106))
                        oldman.ShowHint($"オーバータイム突入\n再収容まで\n<color=red> {BorrowTime} </color>秒");

                    if (BorrowTime <= 0)
                    {
                        Recont();
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(1);
                }
            }
        }
        public static void StartKillZoneCoroutine()
        {
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(KillZoneCoroutine()));
        }
        private static IEnumerator<float> KillZoneCoroutine()
        {
            killPos = Room.Get(RoomType.Hcz106).Transform.TransformPoint(new Vector3(22, 0.01f, -12));
            while (Round.InProgress)
            {
                try
                {
                    var players = Player.List.Where(x => x.CurrentRoom?.Type == RoomType.Hcz106 && Vector3.Distance(killPos, x.Position) < killDistance && x.IsHuman).ToList();
                    foreach (var victim in players)
                    {
                        if (victim != null)
                        {
                            Sacrifice(victim);
                            yield break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Info(ex.Message);
                }

                yield return Timing.WaitForSeconds(0.5f);
            }

        }

        public static void Sacrifice(Player player)
        {
            IsSacrificed = true;
            Site02.AudioClips.CreateForPosition(player.Position, "DoorOpenFast", 20, 1.5f);
            Site02.AudioClips.CreateRoleOnly(RoleTypeId.Scp106, "DoorOpenFast", 1.5f);

            Timing.CallDelayed(1, () =>
            {
                foreach (var p in Player.List.Where(x => x.CurrentRoom?.Type == RoomType.Hcz106 && Vector3.Distance(killPos, x.Position) < killDistance))
                    p.Position = Room.Get(RoomType.Hcz106).Transform.TransformPoint(new Vector3(20, 0.01f, -12));
            });

            player.Kill("SCP-106の生贄となった。");

            Ragdoll.GetLast(player)?.Destroy();

            foreach (var room in Room.List.Where(x => x.Type == RoomType.Hcz106))
            {
                var spawnPoint = room.Transform.TransformPoint(21.3f, 1, -12);
                ObjectSpawner.SpawnSchematic("106ClosedSacrificeBox", spawnPoint, room.Rotation);
            }
        }

        public static void Recont(int type = 0, float damage = 0)
        {
            try
            {
                Log.Info("Start Recontainment Sequence");
                damageAmount = damage;
                var scp106List = Player.List.Where(x => x.Role.Type == RoleTypeId.Scp106).ToList();
                if (scp106List.Count == 0) return;

                int month = DateTime.Now.Month;
                int day = DateTime.Now.Day;

                switch (type)
                {
                    case 1:
                        RecontSeq();
                        break;
                    case 2:
                        RecontHID();
                        break;
                    case 3:
                        AprilRecont();
                        break;
                }

                foreach (var oldman in scp106List)
                {
                    oldman.EnableEffect<MovementBoost>(20, 60);
                    oldman.EnableEffect<DamageReduction>(100, 60);

                    if (oldman.Position.y > 280 || type == 2)
                        RecontHID();
                    else if (month == 4 && day == 1)
                        AprilRecont();
                    else
                        RecontSeq();
                }

                IsCalledSequence = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        public static void RecontSeq()
        {
            foreach (var oldman in Player.List.Where(x => x.Role.Type == RoleTypeId.Scp106))
            {
                Site02.AudioClips.CreateGlobal("FemurBreaker");
                Timing.CallDelayed(21, () => TryRecallProtocol(oldman, damageAmount));
            }
        }

        public static void RecontHID()
        {
            foreach (var door in ElevatorDoor.List.Where(x => x.Type is DoorType.ElevatorGateA or DoorType.ElevatorGateB))
                door.Lock(24, DoorLockType.AdminCommand);

            foreach (var oldman in Player.List.Where(x => x.Role.Type == RoleTypeId.Scp106))
            {
                Site02.AudioClips.CreateGlobal("Franklin");
                Timing.CallDelayed(10, () => Site02.AudioClips.CreateGlobal("HIDTurret"));
                Timing.CallDelayed(17.5f, () =>
                {
                    foreach (var player in Player.List.Where(x => x.CurrentRoom?.Zone == ZoneType.Surface))
                        player.EnableEffect<Flashed>(1, 7);
                });
                Timing.CallDelayed(24, () => TryRecallProtocol(oldman, damageAmount));
            }
        }

        public static void AprilRecont()
        {
            var scp106List = Player.List.Where(x => x.Role.Type == RoleTypeId.Scp106).ToList();
            if (scp106List.Count == 0) return;

            foreach (var oldman in scp106List)
                Timing.CallDelayed(30, () => TryRecallProtocol(oldman, damageAmount));
            Site02.AudioClips.CreateGlobal("FAFB");
        }

        private static void TryRecallProtocol(Player player, float amount)
        {
            if (amount > 0)
            {
                player.Hurt(amount, DamageType.Recontainment);
                player.MaxHealth = player.Health + 5;

                if (player.IsDead)
                    Cassie.MessageTranslated("SCP 1 0 6 contained successfully by recontainment sequence", "SCP-106 contained successfully by recontainment sequence.");
            }
            else
            {
                player.Kill(DamageType.Recontainment);
                Cassie.MessageTranslated("SCP 1 0 6 contained successfully by recontainment sequence", "SCP-106 contained successfully by recontainment sequence.");
            }
        }
    }
}
