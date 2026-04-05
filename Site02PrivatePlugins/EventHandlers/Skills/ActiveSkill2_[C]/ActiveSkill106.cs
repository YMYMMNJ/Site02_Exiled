using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using MEC;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;



namespace Site02.EventHandlers.ActiveSkills.C
{

    internal class Active106C
    {
        private static Site02.Config config = Plugin.Instance.Config;
        private static readonly float delay = 0.2f;
        private static readonly float SinkholeCTAppliedAfterUse = 10;
        private static string AbilityState;
        public static void Activate(Player player)
        {
            var state = SkillsManager.Get(player);
            if (!state.CanUseC) return;

            if (player.Role.Is(out Scp106Role scp106))
            {
                if (scp106.Vigor < config._106_c_skill_vigor_cost * 0.01f)
                {
                    AbilityState = $"活力が{config._106_c_skill_vigor_cost}必要 |";
                    state.CSkillHint = $"Active[C]: {config._106_c_skill_name} | {state.CSkillStatus} |";
                    return;
                }

                if (scp106.IsStalking)
                    scp106.IsStalking = false;

                if (scp106.RemainingSinkholeCooldown < SinkholeCTAppliedAfterUse)
                {
                    scp106.RemainingSinkholeCooldown = config._106_c_skill_used_add_ct_for_sinkhole;
                    scp106.Vigor -= config._106_c_skill_vigor_cost * 0.01f;
                }
            }

            player.EnableEffect<MovementBoost>(5, config._106_c_skill_duration);

            var target = Player.List
                .Where(x => x.IsHuman && x.Role.Type != PlayerRoles.RoleTypeId.Tutorial &&
                            Vector3.Distance(x.Position, player.Position) <= config._106_c_skill_found_distance)
                .OrderBy(x => Vector3.Distance(x.Position, player.Position))
                .FirstOrDefault();
            
            CoolDown(config._106_c_skill_ct, player);
            ShowHint(player, config._106_c_skill_duration);
        }

        private static void ShowHint(Player player, float duration)
        {
            var state = SkillsManager.Get(player);
            float remaining = duration;

            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(HintRoutine()));
            IEnumerator<float> HintRoutine()
            {
                DateTime audioCT = DateTime.MinValue;
                while (remaining > -1 && !state.CanUseC)
                {
                    remaining -= delay;

                    var victim = Player.List
                        .Where(x => x.IsConnected && x.IsHuman && x.Role.Type != PlayerRoles.RoleTypeId.Tutorial &&
                                    !x.IsEffectActive<Invisible>() &&
                                    Vector3.Distance(x.Position, player.Position) <= config._106_c_skill_found_distance)
                        .OrderBy(x => Vector3.Distance(x.Position, player.Position))
                        .FirstOrDefault();

                    if (victim == null)
                        AbilityState = $"不明m/ {config._106_c_skill_found_distance}m, 残り{(int)remaining}s |";
                    else
                    {
                        float distance = Vector3.Distance(victim.Position, player.Position);
                        AbilityState = $"<color={victim.Role.Color.ToHex()}>{victim.Role.Type}</color>, 距離: {(int)distance}m/ {config._106_c_skill_found_distance}m, 残り{(int)remaining}s |";
                        if (audioCT < DateTime.Now)
                        {
                            audioCT = DateTime.Now + TimeSpan.FromSeconds(3.5);
                            Site02.AudioClips.CreateForPlayer(victim, "Found", 12, 12, 1.25f, false);
                        }
                    }

                    if (remaining <= 0)
                        AbilityState = "";

                    yield return Timing.WaitForSeconds(delay);
                }
            }
        }

        public static void CoolDown(float ct, Player player)
        {
            var state = SkillsManager.Get(player);
            state.CSkillCooldown = DateTime.Now + TimeSpan.FromSeconds(ct);
            state.CanUseC = false;

            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(CooldownRoutine()));

            IEnumerator<float> CooldownRoutine()
            {
                while (!state.CanUseC)
                {
                    if (state.CSkillCooldown <= DateTime.Now)
                        state.CanUseC = true;

                    SetSkillStatus(player);
                    yield return Timing.WaitForSeconds(0.5f);
                }
            }
        }

        public static void SetSkillStatus(Player player)
        {
            var state = SkillsManager.Get(player);

            state.CSkillStatus = state.CSkillCooldown > DateTime.Now
                ? $"CT {Math.Round((state.CSkillCooldown - DateTime.Now).TotalSeconds)}s"
                : "Ready!";

            state.CSkillHint = config._106_c_skill
                ? $"Active[C]: {config._106_c_skill_name} | {state.CSkillStatus} | {AbilityState}"
                : string.Empty;
        }
    }
}
