using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Roles;
using Exiled.API.Features.Toys;
using Exiled.Events.EventArgs.Player;
using MEC;
using Site02.EventHandlers.ActiveSkills.Template;
using UnityEngine;
using static Site02.PlayerStatus.RecontTimers;
using Random = UnityEngine.Random;

namespace Site02.EventHandlers.ActiveSkills.ALT
{
    internal class Active106ALT
    {
        private static Site02.Config config = Plugin.Instance.Config;
        public static string SkillName { get; set; } = "笑う";

        public static void Activate(Player player)
        {
            var state = SkillsManager.Get(player);

            if (!state.CanUseAlt)
                return;

            string path = Random.Range(0, 100) < 90 ? "106Laugh1" : "106Laugh2";

            try
            {
                Site02.AudioClips.CreateForPlayer(player, path, config._106_alt_skill_hear_distance, config._106_alt_skill_hear_distance * 1.2f);
            }
            catch (Exception ex)
            {
                Log.Error($"Error: {ex}");
            }

            CoolDown(config._106_alt_skill_ct, player);
        }

        public static void CoolDown(float ct, Player player)
        {
            if (player == null)
                return;

            var state = SkillsManager.Get(player);
            state.AltSkillCooldown = DateTime.Now + TimeSpan.FromSeconds(ct);
            state.CanUseAlt = false;

            try
            {
                EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(Count()));
            }
            catch (Exception) { }

            IEnumerator<float> Count()
            {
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

            if (state.AltSkillCooldown > DateTime.Now)
                state.AltSkillStatus = $"CT {Math.Round((state.AltSkillCooldown - DateTime.Now).TotalSeconds)}s";
            if (state.AltSkillCooldown <= DateTime.Now || state.CanUseAlt)
                state.AltSkillStatus = "Ready!";

            state.AltSkillName = SkillName;
            state.AltSkillHint = config._106_alt_skill
                ? $"Active[ALT]: {state.AltSkillName} | {state.AltSkillStatus} |"
                : string.Empty;
        }
    }
}

