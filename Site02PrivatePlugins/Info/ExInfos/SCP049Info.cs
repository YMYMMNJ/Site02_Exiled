using System.Collections.Generic;
using System.Linq;
using MEC;
using Player = Exiled.API.Features.Player;
using Round = Exiled.API.Features.Round;
using static Site02.PlayerStatus.RecontTimers;
using Site02.EventHandlers.ActiveSkills.ALT;
using Exiled.API.Enums;
using Site02.EventHandlers.ActiveSkills;
using Site02.PlayerStatus;
using Site02.RandomEvents;
using PlayerRoles;
using System;


namespace Site02.Info.ClassInfo
{
    public class SCP049Info : IExInfo
    {
        public RoleTypeId TargetRoleType { get; } = RoleTypeId.Scp049;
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
                $"{state.AltSkillHint}";
            
            if (!PlayerStatus.CalmnessLevel.Calmness.ContainsKey(scp))
                CalmnessLevel.AddCalmness(scp);

            if (CalmnessLevel.Calmness[scp] >= 100)
            {
                Info.BaseHint[scp] += $"\n<b><color=#C000FF>沈静度:</color></b> 100% | <b>意識が遠のいていく...</b>";
            }
            else if (CalmnessLevel.Calmness[scp] > 0 || RandomEvents.RandomEventChance.CurrentEventID == 7)
            {
                Info.BaseHint[scp] += $"\n<b><color=#C000FF>沈静度:</color></b> {(int)CalmnessLevel.Calmness[scp]}%";
            }
        }
    }
}
