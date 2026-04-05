using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using PlayerRoles;
using static Site02.Plugin;
using static Site02.PlayData.PlayData;
using PlayerRoles.PlayableScps.Scp079;

namespace Site02.PlayData.Writer
{
    public class WriteSCP079
    {
        public static void WriteGiveExp(Player player, Scp079HudTranslation reason)
        {
            if (player.DoNotTrack) 
                return;

            switch (reason)
            {
                case Scp079HudTranslation.ExpGainHidStopped:
                    //HIDを停止させたとき
                    playerDataDict[player.UserId].EXP += 10;
                    break;
                case Scp079HudTranslation.ExpGainTeammateProtection:
                    //チームメイトを保護したとき
                    playerDataDict[player.UserId].EXP += 5;
                    break;
                case Scp079HudTranslation.ExpGainTerminationAssist:
                    //終了支援をしたとき
                    playerDataDict[player.UserId].EXP += 5;
                    break;
            }
        }
        public static void WriteLvUp(Player player, int lv)
        {
            if (player.DoNotTrack)
                return;

            switch (lv)
            {
                case 2:
                    playerDataDict[player.UserId].EXP += 5;
                    break;
                case 3:
                    playerDataDict[player.UserId].EXP += 5;
                    break;
                case 4:
                    playerDataDict[player.UserId].EXP += 5;
                    break;
                case 5:
                    playerDataDict[player.UserId].EXP += 10;
                    break;
            }
        }
    }
}
