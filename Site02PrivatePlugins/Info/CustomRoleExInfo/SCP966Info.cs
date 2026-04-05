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
    public class SCP966Info : IExInfoForCustomRole
    {
        public IReadOnlyList<uint> TargetCustomRoleIDs { get; } = new List<uint>
        {
            12,
        };

        public void ReloadInfo(Player scp)
        {
            Info.BaseHint[scp] =
                $"<line-height=95%><voffset={Info.GetEM(scp)}em>" +
                $"{Info.ExInfoNotice[scp]}" +
                $"\n" +
                $"\n" +
                $"<align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"</align>" +
                $"<size=70%>" +
                $"<alpha=#88>Active[ALT]: 騒霊/ Active[E]: 捕食\n" +
                $"</size></voffset></line-height>";
        }
    }
}
