using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using static Site02.Plugin;
using static Site02.PlayData.PlayData;

namespace Site02.PlayData
{
    public class RegistrationPlayData
    {
        public static void RegistrationPlayer(Player player)
        {
            if (player.DoNotTrack) 
                return;

            if (EventHandler.config.TrackPlayerData)
            {
                if (!playerNickname.ContainsKey(player.Id))
                {
                    playerNickname.Add(player.Id, player.Nickname);
                }

                if (!playeruserid.ContainsKey(player.Id))
                {
                    playeruserid.Add(player.Id, player.UserId);
                }

                string playerUserId = player.UserId;

                var playerdata = Plugin.LoadFromSharedJson(player.UserId);

                if (playerdata != null)
                {
                    player.DisplayNickname = $"[level:{playerdata.Level}] {player.Nickname}";
                }
                PlayerData playerData = new PlayerData
                {
                    SteamID = playerUserId,
                    IP = player.IPAddress,
                    EXP = 0,
                    Kill = 0,
                    Death = 0,
                    Escaped = "いいえ",
                    LastPlayed = DateTime.Now,
                };

                if (!playerDataDict.ContainsKey(playerUserId))
                    playerDataDict.Add(playerUserId, playerData);
            }

        }
    }
}
