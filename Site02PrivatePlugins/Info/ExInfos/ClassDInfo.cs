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

namespace Site02.Info.ClassInfo
{
    public class ClassDInfo : IExInfo
    {
        public RoleTypeId TargetRoleType { get; } = RoleTypeId.ClassD;
        public Side TargetRoleSide { get; } = Side.ChaosInsurgency;

        public void ReloadInfo(Player scp)
        {
            Info.BaseHint[scp] =
                $"<line-height=95%><voffset={Info.GetEM(scp)}em>" +
                $"{Info.ExInfoNotice[scp]}" +
                $"\n" +
                $"\n" +
                $"<align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"</size></voffset></line-height></align>";
        }
    }
}
