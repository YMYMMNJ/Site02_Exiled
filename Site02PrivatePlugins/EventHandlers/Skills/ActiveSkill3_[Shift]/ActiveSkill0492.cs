using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using InventorySystem.Items.Firearms.Modules;
using MEC;
using Site02.API;
using Site02.API.Customeffect;
using Site02.Customeffect;
using Site02.Extensions;
using UnityEngine;
using static Site02.EventHandlers.ActiveSkills.SkillsManager;

namespace Site02.EventHandlers.ActiveSkills.Shift
{
    public class Active0492Shift
    {
        private static readonly Plugin plugin = Plugin.Instance;
        private static readonly Site02.Config config = plugin.Config;

        public static readonly Dictionary<Player, Stopwatch> MoveDuration = new();
        public static List<Player> StrugglingVictims { get; private set; } = new();
        public static List<Player> StrugglingZombies { get; private set; } = new();

        private static readonly float MaxCT = config._0492_shift_skill_ct;
        private static readonly float ExCT = config._0492_shift_skill_exct;
        private static readonly float ZombieEnsnaredTime = config._0492_shift_skill_after_struggled_ensnare_duration_for_zombie;
        private static readonly float VictimEnsnaredTime = config._0492_shift_skill_after_struggled_ensnare_duration_for_victim;
        private static readonly float StruggleTime = config._0492_shift_skill_struggling_time;
        private static readonly float CanHearDistance = config._0492_shift_skill_hear_distance;
        private static readonly float MoveTime = config._0492_shift_skill_bite_duration;
        public static float MoveSpeed { get; set; } = config._0492_shift_skill_bite_speed;
        private static readonly float CatchDistance = 0.9f;
        private static readonly string SkillName = config._0492_shift_skill_name;

        private const byte BoostIntensity = 4;
        private const byte ReductionIntensity = 5;
        private static readonly float AfterSlowDebuff = ZombieEnsnaredTime + 4;

        public static void Activate(Player player)
        {
            if (!IsShiftReady(player))
                return;
            
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(Move(player)));
            CoolDown(MaxCT, player);
        }

        private static IEnumerator<float> Move(Player zombie)
        {
            Site02.AudioClips.CreateForPlayer(zombie, "ZombieShout", CanHearDistance * 0.75f, CanHearDistance);
            MoveDuration[zombie] = Stopwatch.StartNew();

            while (Round.InProgress)
            {
                if (MoveDuration[zombie].Elapsed.TotalSeconds > MoveTime)
                {
                    MoveDuration[zombie].Reset();
                    zombie.EnableEffect<Slowness>(50, 2.5f);
                    yield break;
                }

                var targetPoint = zombie.Position + zombie.Transform.forward * 2;
                zombie.Position = Vector3.MoveTowards(zombie.Position, targetPoint, MoveSpeed * Time.deltaTime);

                var victim = Player.List
                    .Where(x => x.IsHuman && x.Role.Type != PlayerRoles.RoleTypeId.Tutorial &&
                                Vector3.Distance(x.Position, zombie.Position) <= CatchDistance &&
                                !StrugglingVictims.Contains(x))
                    .OrderBy(x => Vector3.Distance(x.Position, zombie.Position))
                    .FirstOrDefault();

                if (victim != null)
                {
                    MoveDuration[zombie].Reset();
                    if (zombie.IsAlive)
                        Struggle(zombie, victim);

                    yield break;
                }

                yield return Timing.WaitForOneFrame;
            }
        }
        
        private static void Struggle(Player zombie, Player victim)
        {
            var state = Get(zombie);
            state.ShiftSkillCooldown += TimeSpan.FromSeconds(ExCT);
            StrugglingZombies.Add(zombie);
            StrugglingVictims.Add(victim);
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(StrugglingRoutine(zombie, victim)));
        }

        private static IEnumerator<float> StrugglingRoutine(Player zombie, Player victim)
        {
            victim.Emotion = PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers.EmotionPresetType.Scared;

            float effectTime = StruggleTime + 0.1f;
            victim.EnableEffect<Ensnared>(effectTime);
            zombie.EnableEffect<Ensnared>(effectTime);
            zombie.EnableEffect<DamageReduction>(100, effectTime);
            zombie.ShowHitMarker(0.5f);
            MoveDuration[zombie].Start();

            while (Round.InProgress)
            {
                victim.CurrentItem = null;
                victim.LookAt(zombie);
                zombie.LookAt(victim);

                if (Vector3.Distance(victim.Position, zombie.Position) > CatchDistance + 0.1f)
                {
                    Active0492Shift.Release(victim, zombie);
                    yield break;
                }

                if (MoveDuration[zombie].Elapsed.TotalSeconds > StruggleTime)
                {
                    MoveDuration[zombie].Stop();

                    if (!zombie.IsAlive)
                    {
                        Active0492Shift.Release(victim, zombie);
                        yield break;
                    }

                    BiteAttack(zombie, victim);
                    Struggled(zombie, victim);
                    yield break;
                }

                yield return Timing.WaitForOneFrame;
            }
        }

        public static void BiteAttack(Player zombie, Player victim)
        {
            var state = Get(zombie);
            Site02.AudioClips.CreateForPlayer(zombie, "ZombieBite", CanHearDistance * 0.75f, CanHearDistance);

            victim.ShowHint("<b>噛み付かれた！</b>", VictimEnsnaredTime);
            victim.Hurt(zombie, config._0492_shift_skill_attack_damage, Exiled.API.Enums.DamageType.Scp0492, new(""));
            victim.PlaceBlood(victim.Position);

            zombie.ShowHitMarker(1f);
            zombie.Heal(config._0492_shift_skill_heal_amount);
            zombie.AddAhp(40, 40, 4, 0.5f, VictimEnsnaredTime);
            zombie.ExecuteCustomEffect<Weakened>(ZombieEnsnaredTime + 1f, 100);
            zombie.ExecuteCustomEffect<Strength>((state.ShiftSkillCooldown - DateTime.Now).TotalSeconds, 8);
            zombie.EnableEffect<Slowness>(25, AfterSlowDebuff);

            if (zombie.GetEffectIntensity<MovementBoost>() < ReductionIntensity)
                zombie.EnableEffect<MovementBoost>(ReductionIntensity, (float)(state.ShiftSkillCooldown - DateTime.Now).TotalSeconds);

            Timing.CallDelayed(AfterSlowDebuff, () =>
            {
                float duration = (float)(state.ShiftSkillCooldown - DateTime.Now).TotalSeconds;
                if (zombie.GetEffectIntensity<MovementBoost>() < BoostIntensity)
                    zombie.EnableEffect<MovementBoost>(BoostIntensity, duration);
            });

            victim.EnableEffect<DamageReduction>(100, VictimEnsnaredTime + 1);
            victim.EnableEffect<FogControl>(5, VictimEnsnaredTime + 4);
            victim.EnableEffect<Disabled>(1, VictimEnsnaredTime + 4);
            victim.ExecuteCustomEffect<DeepWound>(1, 40);

            zombie.ShowHitMarker(1f);
        }

        public static void Struggled(Player zombie, Player victim)
        {
            zombie.EnableEffect<Ensnared>(ZombieEnsnaredTime);
            victim.EnableEffect<Ensnared>(VictimEnsnaredTime);
            MoveDuration[zombie].Start();

            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(StruggledRoutine(zombie, victim)));
        }

        private static IEnumerator<float> StruggledRoutine(Player zombie, Player victim)
        {
            while (Round.InProgress)
            {
                victim.LookAt(zombie);
                zombie.LookAt(victim);
                victim.CurrentItem = null;

                if (MoveDuration[zombie].Elapsed.TotalSeconds > VictimEnsnaredTime)
                {
                    Active0492Shift.Release(victim, zombie);
                    MoveDuration[zombie].Stop();
                    MoveDuration.Remove(zombie);
                    yield break;
                }

                yield return Timing.WaitForOneFrame;
            }
        }

        public static void CoolDown(float ct, Player player)
        {
            var state = SkillsManager.Get(player);
            state.ShiftSkillCooldown = DateTime.Now + TimeSpan.FromSeconds(ct);
            state.CanUseShift = false;
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(CoolDownRoutine(player)));
        }

        private static IEnumerator<float> CoolDownRoutine(Player player)
        {
            while (!IsShiftReady(player))
            {
                SetSkillStatus(player);

                yield return Timing.WaitForSeconds(0.5f);
            }
        }

        public static void SetSkillStatus(Player player)
        {
            var state = SkillsManager.Get(player);

            if (DateTime.Now < state.ShiftSkillCooldown)
                state.ShiftSkillStatus = $"CT {Math.Round((state.ShiftSkillCooldown - DateTime.Now).TotalSeconds)}s";
            else
                state.ShiftSkillStatus = "Ready!";

            state.ShiftSkillHint = $"Active[Shift]: {SkillName} | {state.ShiftSkillStatus} |";
            if (!config._0492_shift_skill)
                state.ShiftSkillStatus = string.Empty;
        }

        public static void Release(Player victim, Player zombie = null)
        {
            StrugglingVictims.Remove(victim);
    
            if (zombie != null)
                StrugglingZombies.Remove(zombie);
        }
    }

    public static class Extensions
    {
        public static (ushort horizontal, ushort vertical) ToClientUShorts(this Quaternion rotation)
        {
            const float ToHorizontal = ushort.MaxValue / 360f;
            const float ToVertical = ushort.MaxValue / 176f;

            float fixVertical = -rotation.eulerAngles.x;

            if (fixVertical < -90f)
                fixVertical += 360f;
            else if (fixVertical > 270f)
                fixVertical -= 360f;

            float horizontal = Mathf.Clamp(rotation.eulerAngles.y, 0f, 360f);
            float vertical = Mathf.Clamp(fixVertical, -88f, 88f) + 88f;

            return ((ushort)Math.Round(horizontal * ToHorizontal), (ushort)Math.Round(vertical * ToVertical));
        }
    }
}
