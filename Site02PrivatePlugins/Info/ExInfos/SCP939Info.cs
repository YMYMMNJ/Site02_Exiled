using System.Collections.Generic;
using System.Linq;
using MEC;
using Player = Exiled.API.Features.Player;
using Site02.EventHandlers.ActiveSkills.ALT;
using Site02.EventHandlers.ActiveSkills;
using PlayerRoles;
using Exiled.API.Features;
using Site02.Customeffect;
using Exiled.API.Enums;

namespace Site02.Info
{
    public class SCP939Info : IExInfo
    {
        public RoleTypeId TargetRoleType { get; } = RoleTypeId.Scp939;
        public Side TargetRoleSide { get; } = Side.None;
        public void ReloadInfo(Player scp)
        {
            Info.BaseHint[scp] =
                $"<line-height=95%><voffset={Info.GetEM(scp)}em><align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"\n" +
                $"\n" +
                $"{Info.ExInfoNotice[scp]}\n" +
                $"<size=70%>" +
                $"{SkillsManager.Get(scp).AltSkillHint}" +
                $"</size></voffset></line-height></align>";
        }
    }
}
