using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using MEC;
using PlayerRoles;
using static Site02.Component.Component;
using Cassie = Exiled.API.Features.Cassie;
using Site02.Info;
using Site02.PlayerStatus;
using Site02.API;
using static UnityEngine.GraphicsBuffer;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using Site02.Info.ClassInfo;
using Hints;
using UnityEngine;
using Site02.Customeffect;
using Site02.Extensions;

namespace Site02.Info
{
    public static class ExInfo
    {
        public static bool IsCalledSeq = false;

        public static List<CoroutineHandle> RunnigCoroutines = new();
        private static Site02.Config config = Plugin.Instance.Config;
        public static int DefTime { get; set; } = 0;

        static int Chance40 = new System.Random().Next(1, 41);
        public static int AddTimeAmount = -1;
        static int LoseTimeAmount = -1;
        
        static int BorrowTime = -1;

        public static float CountBoost { get; set; } = 0;
        public static float AdminCommand { get; set; } = 0;
        public static float DetonatedPenalty { get; set; } = 0;
        public static float Penalty { get { return CountBoost + AdminCommand + DetonatedPenalty; } }

        public static string TimeLog = "";
        public static string PlusOrMinusA = "";
        public static string PlusOrMinusB = "";
        public static string OldmanALTSkillHint { get; set; } = "";
        public static string OldmanCSkillHint { get; set; } = "";
        public static void StartExInfoCoroutine()
        {
            if (!(config.IsShowSCPsExInfo))
                return;

            Timing.CallDelayed(1f, delegate
            {
                RunnigCoroutines.Add(Timing.RunCoroutine(TimeCount()));
            });
        }

        internal static List<IExInfoForCustomRole> CustomRoleInfoList = new List<IExInfoForCustomRole>()
        {
            new SCP914MonsterInfo(),
            new SCP008Info(),
            new SCP035Info(),
            new SCP966Info(),
        };
        internal static List<IExInfo> InfoList = new List<IExInfo>()
        {
            new SCP0492Info(),
            new SCP049Info(),
            new SCP106Info(),
            new SCP173Info(),
            new SCP939Info(),
            new SCP3114Info(),

            new ClassDInfo(),
            new ScientistInfo(),
        };
        private static IEnumerator<float> TimeCount()
        {
            while (Round.InProgress)
            {
                Info.EffectUI = Customeffect.EffectStatusUI.EffectUI;
                var players = Player.List.Where(x => x != null && x.IsConnected && x != Exiled.API.Features.Server.Host).ToList();

                foreach (var p in players)
                {
                    Customeffect.EffectStatusUI.MakeStatusUI(p);

                    InfoAPI.ReloadCustomRoleInfo(p);
                    if (InfoAPI.IsShouldShow(p) && (!p.IsCustomRole() || !p.IsScp))
                    {
                        InfoAPI.ReloadInfo(p);
                    }
                }
                
                yield return Timing.WaitForSeconds(0.1f);
            }
        }
        internal static bool ShowBaseHint = false;
        public static void ShowExInfo(Player player)
        {
            if (!EffectManager.IsAffect<Hindered>(player))
            {
                ShowBaseHint = true;
                player.ShowHint($"{Info.BaseHint[player]}");
            }
        }
    }
}
