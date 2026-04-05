using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using PlayerRoles;
using static Site02.PlayData.PlayData;

namespace Site02.PlayData.Writer
{
    public class WriteDeadData
    {

        public static void Write(Player attacker, Player victim)
        {
            if (string.IsNullOrEmpty(victim.UserId))
            {
                if (victim.DoNotTrack || victim == null)
                    return;

                playerDataDict[victim.UserId].Death++;

                if (attacker == null)
                    return;

                var attackerId = attacker.Id;
                if (!LastDeadKiller.ContainsKey(victim.UserId))
                    LastDeadKiller[victim.UserId] = new LeftInfo { Role = attacker.Role, DeadTime = DateTime.Now };
                else
                {
                    LastDeadKiller[victim.UserId].Role = attacker.Role.Type;
                    LastDeadKiller[victim.UserId].DeadTime = DateTime.Now;
                }

                if (attacker.DoNotTrack)
                    return;

                playerDataDict[attacker.UserId].Kill++;
                playerDataDict[attacker.UserId].EXP += 10;
                playerDataDict[attacker.UserId].EXP += victim.Role.Type switch
                {
                    RoleTypeId.Scp049 or RoleTypeId.Scp106 or RoleTypeId.Scp096 or RoleTypeId.Scp939
                        or RoleTypeId.Scp173 or RoleTypeId.Scp3114 => 30,
                    RoleTypeId.Scp079 => 50,
                    RoleTypeId.Scp0492 => 5,
                    RoleTypeId.CustomRole when CustomRole.Get(35).Check(victim) => 20,
                    RoleTypeId.CustomRole when CustomRole.Get(36).Check(victim) => 50,
                    RoleTypeId.CustomRole when CustomRole.Get(43).Check(victim) => 60,
                    _ => 0
                };

                if (attacker.IsScp)
                {
                    if (!SCPkillcountDict.ContainsKey(attackerId)) SCPkillcountDict[attackerId] = 0;
                    SCPkillcountDict[attackerId]++;
                }
                else if (attacker.Role.Type == RoleTypeId.CustomRole)
                {
                    var dict = attacker.IsScp ? SCPkillcountDict : killcountDict;
                    if (!dict.ContainsKey(attackerId)) dict[attackerId] = 0;
                    dict[attackerId]++;
                }
            }
        }
    }
}
