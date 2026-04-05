using System.Collections.Generic;
using System.Linq;
using MEC;
using Player = Exiled.API.Features.Player;
using Round = Exiled.API.Features.Round;
using static Site02.PlayerStatus.RecontTimers;
using Site02.EventHandlers.ActiveSkills.ALT;
using Site02.EventHandlers.ActiveSkills;
using PlayerRoles;
using Exiled.API.Enums;
using Exiled.API.Features.Roles;
using Exiled.Events.Handlers;

namespace Site02.Info.ClassInfo
{
    public class SCP3114Info : IExInfo
    {
        public RoleTypeId TargetRoleType { get; } = RoleTypeId.Scp3114;
        public Side TargetRoleSide { get; } = Side.None;
        public Scp3114Role scp3114;
        public string UnderTheirSkin => $"Passive: 隠した本性 | {(int)scp3114.Identity.RemainingDuration.Remaining}s |";
        public const float DisguiseDuration = 3;
        public void ReloadInfo(Player scp)
        {
            var state = SkillsManager.Get(scp);
            scp.Role.Is<Scp3114Role>(out scp3114);

            Info.BaseHint[scp] =
                $"<line-height=95%><voffset={Info.GetEM(scp)}em><align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"\n" +
                $"\n" + 
                $"{Info.ExInfoNotice[scp]}\n" +
                $"<size=70%>" +
                $"{state.AltSkillHint}\n" +
                $"{UnderTheirSkin}\n"+
                $"</size></line-height></voffset></align>";
        }
    }
}
