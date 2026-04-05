using System;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using PlayerRoles;
using Site02.EventHandlers.ActiveSkills;
using Site02.PlayerStatus;
using static Site02.PlayerStatus.RecontTimers;

namespace Site02.Info.ClassInfo
{
    public class SCP106Info : IExInfo
    {
        public RoleTypeId TargetRoleType { get; } = RoleTypeId.Scp106;
        public Side TargetRoleSide { get; } = Side.None;

        public void ReloadInfo(Player scp)
        {
            var state = SkillsManager.Get(scp);

            Info.BaseHint[scp] =
                $"<line-height=95%><voffset={Info.GetEM(scp)}em><align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"\n\n" +
                $"再収容まで\n" +
                $"<color=red>{RecontTimers.GetRemainTime()}</color>s\n" +
                $"{Info.ExInfoNotice[scp]}\n" +
                $"<size=70%>{TimeLog} {PlusOrMinusA}{(int)AddTimeAmount}s :カウント増減\n" +
                $"{PlusOrMinusB}{CountBoost} :カウント加速量\n" +
                $"</size>\n" +
                $"<size=75%>" +
                $"{state.AltSkillHint}\n" +
                $"{state.CSkillHint}\n" +
                $"</size></align>";
        }
    }

}
