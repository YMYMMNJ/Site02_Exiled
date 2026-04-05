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
using Site02.Extensions;
using AssistUnit.API.Features.Actions;
using UnityEngine;

namespace Site02.Info
{
    public class SCP035Info : IExInfoForCustomRole
    {
        public IReadOnlyList<uint> TargetCustomRoleIDs { get; } = new List<uint>
        {
            33,
        };

        public void ReloadInfo(Player scp)
        {
            var unitlist = AssistUnit.API.Features.AssistUnitManager.AssistUnitsList.Where(x => x.Master == scp).ToList();
            string unitstats = "";
            int count = 0;

            if (unitlist.Count != 0)
                unitstats = "\n";

            foreach (var unit in unitlist)
            {
                count++;
                unitstats += $"しもべ{count}: ";
                int distance = (int)Vector3.Distance(unit.Unit.Position, scp.Position);
                unitstats += distance + "m; ";
                if (unit.TargetingPlayer != null)
                {
                    unitstats += "<color=yellow>交戦中</color>";
                }
                unitstats += " /";
            }

            Info.BaseHint[scp] =
                $"<line-height=95%><voffset={Info.GetEM(scp)}em>" +
                $"{Info.ExInfoNotice[scp]}" +
                $"\n" +
                $"\n" +
                $"<align=right>" +
                $"{Customeffect.EffectStatusUI.EffectUI[scp]}" +
                $"</align>" +
                $"<size=70%>" +
                $"<alpha=#88>Active[ALT]: 洗脳\n" +
                $"しもべ: {unitlist.Count}(待機中: {unitlist.Where(x => x.UnitOption.FreezePosition || x.State == AssistUnit.API.Features.AssistUnitManager.AssistUnitMode.Scouting).Count()}) / " +
                $"残りターゲット: {Player.List.Where(x => x.IsHuman && !x.IsCustomSCPRole() && !Round.IgnoredPlayers.Contains(x.ReferenceHub)).Count()} / " +
                $"選択中の命令: {Orders.GetCurrentOrder(scp)}" +
                $"{unitstats}" +
                $"</size></voffset></line-height>";
        }
    }
}
