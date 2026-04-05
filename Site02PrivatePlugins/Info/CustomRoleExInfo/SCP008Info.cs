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
using CustomRoles.Roles;
using Exiled.CustomRoles.API.Features;

namespace Site02.Info
{
    public class SCP008Info : IExInfoForCustomRole
    {
        public int SCP008Amount { get; private set; } = 0;
        public int InfectingSCP008Amount { get; private set; } = 0;
        public IReadOnlyList<uint> TargetCustomRoleIDs { get; } = new List<uint>
        {
            2, 3
        };

        public void ReloadInfo(Player scp)
        {
            InfectingSCP008Amount = 0;
            SCP008Amount = 0;
            InfectingSCP008Amount = Player.List.Where(x => Customeffect.EffectManager.IsAffect(x, 8)).Count();
            foreach (uint id in TargetCustomRoleIDs) 
            {
                CustomRole.TryGet(id, out var cr);
                SCP008Amount += cr.TrackedPlayers.Count;
            }

            float em = Info.GetEM(scp, -16.5f);
            float subem = em + 8;

            Info.BaseHint[scp] =
                $"<line-height=95%>" +
                $"<voffset={em}em>" +
                $"{Info.ExInfoNotice[scp]}" +
                $"\n" +
                $"\n" +
                $"<align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"</align>" +
                $"<size=70%>" +
                $"<alpha=#88>Active[ALT]: 活性化\n" +
                $"発症者: {SCP008Amount} /  感染者: {InfectingSCP008Amount}" +
                $"</size></voffset></line-height>";
        }
    }
}
