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
    public class WriteFailedEscapePD
    {
        public static void Write(Player scp106)
        {
            if (scp106.DoNotTrack) 
                return;

            playerDataDict[scp106.UserId].Kill += 1;
            playerDataDict[scp106.UserId].EXP += 10;
            if (!SCPkillcountDict.ContainsKey(scp106.Id))
            {
                SCPkillcountDict.Add(scp106.Id, 0);
            }
            else
            {
                SCPkillcountDict[scp106.Id] += 1;
            }
        }
    }
}
