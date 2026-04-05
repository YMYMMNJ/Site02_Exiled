using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using PlayerRoles;
using static Site02.Plugin;

namespace Site02.PlayData
{
    public class PlayData
    {
        public static Dictionary<int, string> playerNickname = new Dictionary<int, string>();
        public static Dictionary<int, string> playeruserid = new Dictionary<int, string>();
        public static readonly Dictionary<string, PlayerData> playerDataDict = new Dictionary<string, PlayerData>();
        public static readonly Dictionary<int, float> damageDict = new Dictionary<int, float>();
        public static readonly Dictionary<string, float> PlayerDataDamageDict = new Dictionary<string, float>();
        public static List<string> cantjoinAgainList { get; set; } = new List<string>();
        public static readonly Dictionary<int, DateTime> escapeDict = new Dictionary<int, DateTime>();
        public static readonly Dictionary<int, int> killcountDict = new Dictionary<int, int>();
        public static readonly Dictionary<int, int> SCPkillcountDict = new Dictionary<int, int>();
        public static Dictionary<string, LeftInfo> LastDeadKiller = new Dictionary<string, LeftInfo>();
        public static Dictionary<string, string> Playerinfo = new Dictionary<string, string>();
        public static readonly Dictionary<string, float> PlayerFFDamageDict = new Dictionary<string, float>();
        public class PlayerData
        {
            public int Level { get; set; } = 0;
            public string SteamID { get; set; }
            public bool IsInDiscord { get; set; }
            public bool IsMuted { get; set; }
            public string IP { get; set; }
            public int EXP { get; set; }
            public int Kill { get; set; }
            public int Death { get; set; }
            public string Escaped { get; set; }
            public string MuteReason { get; set; }
            public string DiscordID { get; set; }
            public DateTime LastPlayed { get; set; }
        }

        public class LeftInfo
        {
            public DateTime DeadTime { get; set; }
            public RoleTypeId Role { get; set; }

        }
        public static string GetPlayerById(int playerId)
        {
            if (playeruserid.ContainsKey(playerId))
            {
                return playeruserid[playerId];
            }
            return null;
        }
        public static string GetPlayerName(int playerId)
        {
            if (playerNickname.ContainsKey(playerId))
            {
                return playerNickname[playerId];
            }
            return null;
        }

        public static void ResetDicts()
        {
            PlayerFFDamageDict.Clear();
            damageDict.Clear();
            killcountDict.Clear();
            SCPkillcountDict.Clear();
            escapeDict.Clear();
            playerDataDict.Clear();
            Exiled.API.Features.Warhead.Kills = 0;
            PlayerDataDamageDict.Clear();
            Playerinfo.Clear();
            cantjoinAgainList.Clear();
            playerNickname.Clear();
            playeruserid.Clear();
            LastDeadKiller.Clear();

            PlayerFFDamageDict.Add(string.Empty, 0);
            playerDataDict.Add(string.Empty, new());
            PlayerDataDamageDict.Add(string.Empty, 0);
            Playerinfo.Add(string.Empty, string.Empty);
            playerNickname.Add(-1, string.Empty);
            playeruserid.Add(-1, string.Empty);
            playeruserid.Add(-1, string.Empty);
        }
    }
}
