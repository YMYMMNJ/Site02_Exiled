using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Features;
using MEC;
using Site02.EventHandlers.ActiveSkills.ALT;
using UnityEngine;
using static Site02.PlayerStatus.RecontTimers;
using Random = UnityEngine.Random;



namespace Site02.EventHandlers.ActiveSkills.C
{
    internal class Active173C_UnUse
    {
        public Plugin plugin;

        private static Site02.Config config = Plugin.Instance.Config;

        private Dictionary<Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Player, List<CoroutineHandle>>();

        public static List<CoroutineHandle> RunnigCoroutines;

        private List<CoroutineHandle> PreviousCoroutines;

        private static readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();

        static bool CanUse { get; set; } = true;


        public static int UsableCount = (config._173_c_skill_usable_count);

        public static float MaxCT = (config._173_c_skill_ct);
        public static float CT { get; set; } = 0;
        public static float Duration = (config._173_c_skill_duration);

        public static string CTStatus = "";
        public static string SkillHint = "";
        public static string CanUseNotice = "";

        static float delay = 0.01f;

        public static void Activate(Exiled.API.Features.Player player)
        {
            if (!CanUse || UsableCount == 0)
                return;

            UsableCount -= 1;
            SetSkillStatus();

            player.HumeShield = player.HumeShieldStat.MaxValue;
            player.EnableEffect<DamageReduction>(100, config._173_c_skill_duration, false);
            player.EnableEffect<Disabled>(0, config._173_c_skill_duration, false);

            Timing.CallDelayed(0.01f, delegate
            {
                Active173ALT.CoolDown((config._173_c_skill_duration) , player);
            });
            CoolDown(MaxCT);
        }

        public static void CoolDown(float ct)
        {
            CanUse = false;
            CT = ct;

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

                    CT -= 0.5f;
                    SetSkillStatus();

                    if (UsableCount <= 0)
                    {
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(0.5f);
                }
            }
        }

        public static void SetSkillStatus()
        {

            if (CT > 0)
                CTStatus = $"CT {(int)CT}s";
            else if (CT <= 0)
                CTStatus = $"Ready!";

            if (UsableCount > 0)
                CanUseNotice = $"残り{UsableCount}回";

            //            if (!config.zombie_shift_skill)
            //                CTStatus[player] = "Disabled";

            SkillHint = $"Active[C]: {config._173_c_skill_name} | {CanUseNotice} | {CTStatus} |";
            if (UsableCount <= 0)
            {
                SkillHint = "";
            }
            if (!(config._173_c_skill))
            {
                SkillHint = string.Empty;
            }
        }

        public static void Reset()
        {
            CanUse = true;
            UsableCount = (config._173_c_skill_usable_count);
            CT = MaxCT;
            SkillHint = $"Active[C]: {config._173_c_skill_name} | {CTStatus} | {CanUseNotice} |";
        }
    }
}
