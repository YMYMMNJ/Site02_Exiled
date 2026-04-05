using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using PlayerRoles;
using static Site02.Plugin;
using static Site02.PlayData.PlayData;

namespace Site02.PlayData.Writer
{
    public class WriteLastPlayedData
    {
        public static void Write(Player player)
        {
            if (player.DoNotTrack) 
                return;

            if (playerDataDict.TryGetValue(player.UserId, out var data))
            {
                data.LastPlayed = DateTime.Now;
            }

            if (LastDeadKiller.TryGetValue(player.UserId, out var killerInfo))
            {
                if (killerInfo.Role == RoleTypeId.Scp049 && (DateTime.Now - killerInfo.DeadTime).TotalSeconds > 20)
                {
                    cantjoinAgainList.Add(player.UserId);
                }
            }
        }
    }
}
