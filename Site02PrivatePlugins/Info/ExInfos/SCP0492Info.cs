using System.Collections.Generic;
using System.Linq;
using MEC;
using Player = Exiled.API.Features.Player;
using Round = Exiled.API.Features.Round;
using static Site02.PlayerStatus.RecontTimers;
using Site02.EventHandlers.ActiveSkills.Shift;
using Site02.EventHandlers.ActiveSkills.ALT;
using Site02.EventHandlers.ActiveSkills;
using PlayerRoles;
using Exiled.API.Enums;

namespace Site02.Info.ClassInfo
{
    public class SCP0492Info : IExInfo
    {
        public RoleTypeId TargetRoleType { get; } = RoleTypeId.Scp0492;
        public Side TargetRoleSide { get; } = Side.None;

        public void ReloadInfo(Player scp) 
        {
            var state = SkillsManager.Get(scp);
            Info.BaseHint[scp] =
                $"<line-height=95%><voffset={Info.GetEM(scp)}em><align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"\n" +
                $"\n" + 
                $"{Info.ExInfoNotice[scp]}\n" +
                $"<size=70%>" +
                $"{state.ShiftSkillHint}" +
                $"</size></line-height></voffset></size>";
        }
    }
}
