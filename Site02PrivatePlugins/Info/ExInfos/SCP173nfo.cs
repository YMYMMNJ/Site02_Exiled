using System;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using PlayerRoles;
using Site02.EventHandlers.ActiveSkills;
using Site02.PlayerStatus;
using static Site02.PlayerStatus.RecontTimers;

namespace Site02.Info.ClassInfo
{
    public class SCP173Info : IExInfo
    {
        public RoleTypeId TargetRoleType { get; } = RoleTypeId.Scp173;
        public Side TargetRoleSide { get; } = Side.None;
        private string CTReduceStats = string.Empty;
        private string DamageReducationAmount = string.Empty;
        private Config config = Plugin.Instance.Config;

        public void ReloadInfo(Player scp)
        {
            if (EventHandler.BlinkCTReduceRatio > 0)
            {
                CTReduceStats = $"<size=75%><color=#00ff00><b>瞬き加速: {(int)(EventHandler.BlinkCTReduceRatio)}%</color></size></b>\n";
            }
            else
            {
                CTReduceStats = string.Empty;
            }

            if (scp.Role.Is<Scp173Role>(out var scp173))
            {
                int trackAmount = scp173.ObservingPlayers.Count();
                if (trackAmount > 0)
                {
                    DamageReducationAmount =
                        $"<size=75%><color=#00ff00><b>ダメージ軽減: {Math.Min(50, trackAmount * config.scp173TrackReducation)}%</color></size></b>\n";
                }
                else
                {
                    DamageReducationAmount = string.Empty;
                }
            }

            if (!SkillsManager.PlayerSkills.TryGetValue(scp, out var skillState))
                skillState = new PlayerSkillState();


            Info.BaseHint[scp] =
                $"<line-height=95%><voffset={Info.GetEM(scp)}em><align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"{CTReduceStats}\n" +
                $"{DamageReducationAmount}\n" +
                $"\n" +
                $"{Info.ExInfoNotice[scp]}\n" +
                $"<size=70%>" +
                $"{skillState.AltSkillHint}\n" +
                $"{skillState.CSkillHint}" +
                $"</size></line-height></voffset></size>";
        }
    }
}
