using System;
using System.Collections.Generic;
using CustomPlayerEffects;
using Exiled.API.Features;
using MEC;
using Site02.EventHandlers.ActiveSkills.ALT;



namespace Site02.EventHandlers.ActiveSkills.C
{
    internal class Active173C
    {
        public static Config config = Plugin.Instance.Config;

        public static List<CoroutineHandle> RunnigCoroutines = new();

        static bool CanUse { get; set; } = true;

        public static int UsableCount { get; set; } = (config._173_c_skill_usable_count);

        public static float MaxCT = (config._173_c_skill_ct);
        public static float CT { get; set; } = 0;
        public static float Duration { get; set; } = (config._173_c_skill_duration);

        public static string CTStatus = "";
        public static string SkillHint = "";
        public static string CanUseNotice = "";
        public static string SkillName = config._173_c_skill_name;
        public static bool IsEnableCSkill { get; private set; }

        static float delay = 0.01f;

        public static void Activate(Exiled.API.Features.Player player)
        {
            if (!CanUse || UsableCount == 0)
                return;

            UsableCount -= 1;
            SetSkillStatus(player);

            player.HumeShield += 300;

            if ((bool)(!player.CurrentRoom?.AreLightsOff))
                Site02.AudioClips.CreateGlobal("Emergency1");

            Timing.CallDelayed(2, delegate
            {
                foreach (var Facility in Room.List)
                {
                    Facility.TurnOffLights(Duration);
                }

                IsEnableCSkill = true;
                player.EnableEffect<MovementBoost>(30, Duration);
                player.EnableEffect<FogControl>(1, Duration);

                Timing.CallDelayed(Duration, delegate
                {
                    EventHandler.BlinkCountInSkillBlackout = 0;
                    IsEnableCSkill = false;
                });
            });

            CoolDown(MaxCT, player);
        }

        public static void CoolDown(float ct, Player player)
        {
            CT = ct;

            if (CanUse)
            {
                CanUse = false;

                RunnigCoroutines.Add(Timing.RunCoroutine(Count()));
                IEnumerator<float> Count()
                {
                    while (CT > -1 && !CanUse)
                    {
                        if (CT <= 0)
                        {
                            Timing.CallDelayed(0.01f, delegate
                            {
                                CanUse = true;
                            });
                            yield break;
                        }

                        CT -= 1f;
                        SetSkillStatus(player);

                        if (UsableCount <= 0)
                        {
                            yield break;
                        }

                        yield return Timing.WaitForSeconds(1);
                    }
                }
            }
        }

        public static void SetSkillStatus(Player player)
        {

            if (CT > 0)
                CTStatus = $"CT {(int)CT}s";
            else if (CT <= 0)
                CTStatus = $"Ready!";

            if (UsableCount > 0)
                CanUseNotice = $"残り{UsableCount}回";

            //            if (!config.zombie_shift_skill)
            //                CTStatus[player] = "Disabled";

            SkillHint = $"Active[C]: {SkillName} | {CanUseNotice} | {CTStatus} |";

            if (UsableCount <= 0)
            {
                SkillHint = "";
            }
            if (!config._173_c_skill)
            {
                SkillHint = string.Empty;
            }
        }

        public static void Reset()
        {
            CanUse = true;
            UsableCount = config._173_c_skill_usable_count;
            MaxCT = config._173_c_skill_ct;
            CT = MaxCT;
            SkillHint = $"Active[C]: {SkillName} | {CTStatus} | {CanUseNotice} |";
        }
    }
}
