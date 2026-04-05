using CustomPlayerEffects;
using MEC;
using Site02.EventHandlers.ActiveSkills;
using System.Collections.Generic;
using System;
using Exiled.API.Features;
using Site02;
using Exiled.API.Features.Roles;

namespace Site02.EventHandlers.ActiveSkills.ALT;
internal class Active173ALT
{
    private static Config config = Plugin.Instance.Config;

    public static float MaxCT = config._173_alt_skill_ct;
    public static float Duration = config._173_alt_skill_duration;
    public static string SkillName = config._173_alt_skill_name;

    public static void Activate(Player player)
    {
        var state = SkillsManager.Get(player);
        if (!state.CanUseAlt || player == null)
            return;

        player.EnableEffect<DamageReduction>(config._173_alt_skill_intensity, Duration);
        player.EnableEffect<Disabled>(1, Duration);

        if (player.Role.Is<Scp173Role>(out var scp173))
            scp173.BlinkCooldown *= 1.2f;

        CoolDown(MaxCT, player);
    }

    public static void CoolDown(float ct, Player player)
    {
        var state = SkillsManager.Get(player);
        state.AltSkillCooldown = DateTime.Now + TimeSpan.FromSeconds(ct);
        state.CanUseAlt = false;

        Site02.EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(Count()));

        IEnumerator<float> Count()
        {
            if (player == null) yield break;

            while (!state.CanUseAlt)
            {
                if (state.AltSkillCooldown <= DateTime.Now)
                    state.CanUseAlt = true;

                SetSkillStatus(player);
                yield return Timing.WaitForSeconds(0.5f);
            }
        }
    }

    public static void SetSkillStatus(Player player)
    {
        var state = SkillsManager.Get(player);

        state.AltSkillStatus = state.AltSkillCooldown > DateTime.Now
            ? $"CT {Math.Round((state.AltSkillCooldown - DateTime.Now).TotalSeconds)}s"
            : "Ready!";

        state.AltSkillName = SkillName;
        state.AltSkillHint = config._173_alt_skill
            ? $"Active[ALT]: {state.AltSkillName} | {state.AltSkillStatus} |"
            : string.Empty;
    }
}
