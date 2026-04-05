using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using HarmonyLib;
using MEC;
using PlayerRoles;
using Site02.Info;
using UnityEngine;
using Site02.EventHandlers.ActiveSkills;
using Site02.EventHandlers;

namespace Site02.Info
{
    public static class Info
    {
        public static Dictionary<Player, string> ExInfoNotice { get; set; } = new ();
        public static Dictionary<Player, string> EffectUI { get; set; } = new ();
        public static Dictionary<Player, DateTime> count { get; set; } = new();

        public static Dictionary<Player, string> BaseHint = new Dictionary<Player, string>();
        public static Dictionary<Player, string> AffectingEffect = new Dictionary<Player, string>();
        public static void ShowNotice(string notice, float time = 3)
        {
            foreach (var player in Player.List.Where(x => x.IsScp))
            {
                if (player == null)
                    return;

                if (!BaseHint.ContainsKey(player))
                {
                    player.ShowHint(notice, 3);
                }
                else
                {
                    ExInfoNotice[player] = notice;
                    count[player] = DateTime.Now + TimeSpan.FromSeconds(time);

                    if (count[player] >= DateTime.Now)
                    {
                        var coroutine = Timing.RunCoroutine(Count(player));
                        EventHandler.RunningCoroutines.Add(coroutine);
                    }
                }
            }

        }
        public static void ShowNotice(this LabApi.Features.Wrappers.Player player, string notice, float time = 3, bool overwriteBaseMassage = false)
        {
            if (player == null)
                return;

            if (overwriteBaseMassage)
                BaseHint[player] = notice;
            else
                ExInfoNotice[player] = notice;

            if (!BaseHint.ContainsKey(player))
            {
                BaseHint[player] = $"{ExInfoNotice[player]}";
            }

            count[player] = DateTime.Now + TimeSpan.FromSeconds(time);

            if (count[player] >= DateTime.Now)
            {
                var coroutine = Timing.RunCoroutine(Count(player));
                EventHandler.RunningCoroutines.Add(coroutine);
            }
        }
        public static void ShowNotice(this Player player, string notice, float time = 3, bool overwriteBaseMassage = false)
        {
            if (player == null)
                return;

            if (overwriteBaseMassage)
                BaseHint[player] = notice;
            else
                ExInfoNotice[player] = notice;

            if (!BaseHint.ContainsKey(player))
            {
                BaseHint[player] = $"{ExInfoNotice[player]}";
            }

            count[player] = DateTime.Now + TimeSpan.FromSeconds(time);

            if (count[player] >= DateTime.Now)
            {
                var coroutine = Timing.RunCoroutine(Count(player));
                EventHandler.RunningCoroutines.Add(coroutine);
            }
        }

        private static IEnumerator<float> Count(Player player)
        {
            while (Round.InProgress)
            {
                if (!count.ContainsKey(player) || count[player] <= DateTime.Now)
                {
                    ExInfoNotice[player] = string.Empty;
                    EventHandler.RunningCoroutines.RemoveAll(coroutine => !Timing.IsRunning(coroutine));
                    yield break;
                }

                yield return Timing.WaitForSeconds(0.5f);
            }
        }

        public const float defaultEM = -16.5f;
        public static float GetEM(Player player, float em)
        {
            if (string.IsNullOrEmpty(BaseHint[player]))
                return 0;

            int totalLines = BaseHint[player].Count(c => c == '\n');

            return em + totalLines * 1f;
        }
        public static float GetEM(Player player)
        {
            if (string.IsNullOrEmpty(BaseHint[player]))
                return defaultEM;

            int totalLines = BaseHint[player].Count(c => c == '\n');

            return defaultEM + totalLines * 1f;
        }
        public static float GetEM(string content, float em)
        {
            if (string.IsNullOrEmpty(content))
                return 0;

            int totalLines = content.Count(c => c == '\n');

            return em + totalLines * 1f;
        }

        public static void Reset()
        {
            Log.Debug("ResetInfo");

            BaseHint.Clear();
            ExInfoNotice.Clear();
            Customeffect.EffectStatusUI.EffectUI.Clear();
        }
    }
}
