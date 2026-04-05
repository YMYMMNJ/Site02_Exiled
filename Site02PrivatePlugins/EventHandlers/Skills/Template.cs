using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Roles;
using Exiled.Events.EventArgs.Player;
using Hints;
using InventorySystem.Items.Firearms.Modules;
using MEC;

namespace Site02.EventHandlers.ActiveSkills.Template
{
    internal class Active
    {
        public Plugin plugin;

        private static Site02.Config config = Plugin.Instance.Config;

        private Dictionary<Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Player, List<CoroutineHandle>>();

        public static List<CoroutineHandle> RunnigCoroutines;

        private List<CoroutineHandle> PreviousCoroutines;

        private static readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();

        public static Dictionary<Player, bool> CanUse = new Dictionary<Player, bool>();
        public static Dictionary<Player, float> CT = new Dictionary<Player, float>();
        public static Dictionary<Player, string> CTStatus = new Dictionary<Player, string>();
        public static Dictionary<Player, string> SkillHint = new Dictionary<Player, string>();

        public static float MaxCT = 32;
        public static float Duration = 10;

        public static string SkillName = "";

        static float delay = 0.01f;

        public static void Activate(Exiled.API.Features.Player player)
        {
            if (!CanUse.ContainsKey(player))
                CanUse[player] = true;

            if (!CT.ContainsKey(player))
                CT[player] = 0;

            if (!CTStatus.ContainsKey(player))
                CTStatus[player] = "";

            if (!SkillHint.ContainsKey(player))
                SkillHint[player] = $"Active[WriteUseKey]: {SkillName} | {CTStatus[player]} |";

            if (!CanUse[player])
                return;

            Timing.CallDelayed(0f, delegate { CoolDown(MaxCT, player); });
        }

        public static void CoolDown(float ct, Player player)
        {
            CT[player] = ct;
            CanUse[player] = false;

            RunnigCoroutines.Add(Timing.RunCoroutine(Count()));
            IEnumerator<float> Count()
            {
                while (CT[player] > -1 && !CanUse[player])
                {
                    if (CT[player] <= 0)
                    {
                        CanUse[player] = true;
                        yield break;
                    }

                    CT[player] -= 0.5f;
                    SetSkillStatus(player);

                    yield return Timing.WaitForSeconds(0.5f);
                }
            }
        }

        public static void SetSkillStatus(Player player = null)
        {

            if (CT[player] > 0)
                CTStatus[player] = $"CT{(int)CT[player]}s";
            if (CT[player] <= 0 || CanUse[player])
                CTStatus[player] = $"Ready!";
            
            //            if (!config.zombie_shift_skill)
            //                CTStatus[player] = "Disabled";

            SkillHint[player] = $"Active[Shift]: {SkillName} | {CTStatus[player]} |";

            //falseの時非表示にする。
            //if (!config.peanut_c_skill)
            {
                SkillHint[player] = string.Empty;
            }
        }

        public static void Reset()
        {
            CanUse.Clear();
            CT.Clear();
            CTStatus.Clear();
            SkillHint.Clear();
        }

    }
}
