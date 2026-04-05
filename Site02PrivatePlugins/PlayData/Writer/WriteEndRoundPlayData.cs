using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using PlayerRoles;
using static Site02.Plugin;
using static Site02.PlayData.PlayData;
using Exiled.API.Enums;
using Newtonsoft.Json;
using System.Net.Sockets;
using System.Net;

namespace Site02.PlayData.Writer
{
    public class EndData
    {
        public int maxKills { get; set; }
        public int maxDamagePlayerID { get; set; }
        public string maxDamagePlayer { get; set; }
        public int MaxKillerID { get; set; }
        public int maxScpkillerID { get; set; }
        public string maxKiller { get; set; }
        public string maxScpkiller { get; set; }
        public int maxScpkills { get; set; }
        public string Winteam { get; set; }
        public string formattedTime { get; set; }
        public string broadcastMessage1 { get; set; }
        public string broadcastMessage2 { get; set; }
        public string broadcastMessage3 { get; set; }
        public string broadcastMessage4 { get; set; }
        public string maxDamaget { get; set; }
        public string maxKillt { get; set; }
        public string maxScp { get; set; }
        public DateTime minTime { get; set; }
        public string minPlayer { get; set; }
        public string Escape { get; set; }
        public int Color { get; set; }
        public int minPlayerID { get; set; }
        public int seconds { get; set; }
        public int minutes { get; set; }
        public string FormattedElapsedTime { get; set; }
    }
    public class WriteEndRoundPlayData
    {
        public static EndData endData { get; private set; }
        public static void Write(LeadingTeam winTeam)
        {
            endData = new EndData();

            if (PlayerDataDamageDict != null)
            {
                foreach (var kvp in PlayerDataDamageDict)
                {
                    var player = Exiled.API.Features.Player.Get(kvp.Key);

                    if (!player.DoNotTrack)
                    {
                        int expToAdd = (int)Math.Round(Math.Abs((double)kvp.Value / 50 * 1));
                        if (expToAdd > 0)
                        {
                            if (playerDataDict.TryGetValue(kvp.Key, out var playerData))
                            {
                                playerDataDict[kvp.Key].EXP += expToAdd;
                                if (player != null && !player.IsNPC)
                                {
                                    var nickname = player.Nickname;
                                    Log.Info($"{nickname} に{expToAdd} expを与えました");
                                }
                                else
                                {
                                    Log.Warn($"不明なプレイヤーに{expToAdd} expを与えました");
                                }
                            }
                            else
                            {
                                return;
                            }
                        }
                        else
                        {
                            if (player != null && !player.IsNPC)
                            {
                                var nickname = player.Nickname;
                                Log.Warn($"{nickname}はダメージを与えていません。");
                            }
                            else
                            {
                                Log.Warn("不明なプレイヤー はダメージを与えていません。");
                            }
                        }
                    }
                }
            }

            if (damageDict != null && damageDict.Any())
            {
                var maxDamage = damageDict.Values.Max();
                endData.maxDamagePlayerID = damageDict.FirstOrDefault(x => x.Value == maxDamage).Key;

                if (GetPlayerName(endData.maxDamagePlayerID) != null)
                {
                    endData.maxDamagePlayer = GetPlayerName(endData.maxDamagePlayerID);
                    endData.broadcastMessage1 = $"<color=yellow>トップダメージ</color>: {endData.maxDamagePlayer} {maxDamage}ダメージ\n";
                    endData.maxDamaget = $"{endData.maxDamagePlayer}:{maxDamage}ダメージ";

                }
                else
                {
                    endData.broadcastMessage1 = "<color=yellow>トップダメージ</color>: なし\n";
                    endData.maxDamaget = "なし";
                }

                if (GetPlayerById(endData.maxDamagePlayerID) != null)
                {
                    string maxDamagePlayerUserId = GetPlayerById(endData.maxDamagePlayerID);
                    playerDataDict[maxDamagePlayerUserId].EXP += 50;
                    Log.Info("最大ダメージを与えたプレイヤーの経験値付与が正しく処理されました");
                }
                else
                {
                    Log.Warn("プレイヤーの取得に失敗しました");
                }
            }
            else
            {
                endData.broadcastMessage1 = "<color=yellow>トップダメージ</color>: なし\n";
                endData.maxDamaget = "なし";
            }



            if (killcountDict != null && killcountDict.Any())
            {
                endData.maxKills = killcountDict.Values.Max();
                endData.MaxKillerID = killcountDict.FirstOrDefault(x => x.Value == endData.maxKills).Key;



                if (GetPlayerName(endData.MaxKillerID) != null)
                {
                    endData.maxKiller = GetPlayerName(endData.MaxKillerID);
                    endData.broadcastMessage2 = $"<color=blue>人間トップキル</color>: {endData.maxKiller} {endData.maxKills}キル\n";
                    endData.maxKillt = $"{endData.maxKiller}:{endData.maxKills}キル";
                }
                else
                {
                    endData.broadcastMessage2 = "<color=blue>トップキル</color>: なし\n";
                    endData.maxKillt = "なし";
                }

                if (GetPlayerById(endData.MaxKillerID) != null)
                {
                    string maxKillerUserId = GetPlayerById(endData.MaxKillerID);
                    playerDataDict[maxKillerUserId].EXP += 50;
                    Log.Info("最大キル数を取得したプレイヤーの経験値付与が正しく処理されました");
                }
                else
                {
                    Log.Warn("プレイヤーの取得に失敗しました");
                }
            }
            else
            {
                endData.broadcastMessage2 = "<color=blue>トップキル</color>なし\n";
                endData.maxKillt = "なし";
            }


            if (SCPkillcountDict != null && SCPkillcountDict.Any())
            {
                endData.maxScpkills = SCPkillcountDict.Values.Max();
                endData.maxScpkillerID = SCPkillcountDict.FirstOrDefault(x => x.Value == endData.maxScpkills).Key;


                if (GetPlayerName(endData.maxScpkillerID) != null)
                {
                    endData.maxScpkiller = GetPlayerName(endData.maxScpkillerID);
                    endData.broadcastMessage3 = $"<color=red>SCPトップキル</color>: {endData.maxScpkiller} {endData.maxScpkills}キル\n";
                    endData.maxScp = $"{endData.maxScpkiller}:{endData.maxScpkills}キル";
                }
                else
                {
                    endData.broadcastMessage3 = "<color=red>SCPトップキル</color>: なし\n";
                    endData.maxScp = "なし";
                }

                if (GetPlayerById(endData.maxScpkillerID) != null)
                {
                    string maxScpkillerUserId = GetPlayerById(endData.maxScpkillerID);
                    playerDataDict[maxScpkillerUserId].EXP += 50;
                    Log.Info("最大SCPキル数を取得したプレイヤーの経験値付与が正しく処理されました");
                }
                else
                {
                    Log.Warn("プレイヤーの取得に失敗しました");
                }

            }
            else
            {
                endData.broadcastMessage3 = "<color=red>SCPトップキル</color>: なし\n";
                endData.maxScp = "なし";
            }


            if (escapeDict != null && escapeDict.Any())
            {
                endData.minTime = escapeDict.Values.Min();
                endData.minPlayerID = escapeDict.FirstOrDefault(x => x.Value == endData.minTime).Key;

                if (GetPlayerName(endData.minPlayerID) != null)
                {
                    endData.minPlayer = GetPlayerName(endData.minPlayerID);

                    var roundStartTime = Round.StartedTime;
                    var escapeTime = endData.minTime - roundStartTime;
                    endData.minutes = escapeTime.Minutes;
                    endData.seconds = escapeTime.Seconds;
                    endData.broadcastMessage4 = $"<color=green>最速脱出プレイヤー</color>: {endData.minPlayer}　{endData.minutes}分 {endData.seconds}秒\n";
                    endData.Escape = $"{endData.minPlayer}:{endData.minutes}分{endData.seconds}秒";

                }
                else
                {
                    endData.broadcastMessage4 = "<color=green>脱出者なし</color>\n";
                    endData.Escape = "なし";
                }

                if (GetPlayerById(endData.minPlayerID) != null)
                {
                    string FastestEscapeuid = GetPlayerById(endData.minPlayerID);
                    playerDataDict[FastestEscapeuid].EXP += 50;
                    Log.Info("最速脱出したプレイヤーの経験値付与が正しく処理されました");
                }
                else
                {
                    Log.Warn("プレイヤーの取得に失敗しました");
                }

            }
            else
            {
                endData.broadcastMessage4 = "<color=green>脱出者なし</color>\n";
                endData.Escape = "なし";
            }

            if (winTeam == LeadingTeam.Anomalies)
            {
                endData.Color = 16711680;
                endData.Winteam = "SCP";
            }
            else if (winTeam == LeadingTeam.FacilityForces)
            {
                endData.Color = 38143;
                endData.Winteam = "機動部隊";
            }
            else if (winTeam == LeadingTeam.ChaosInsurgency)
            {
                endData.Color = 26916;
                endData.Winteam = "カオスインサージェンシー";
            }
            else if (winTeam == LeadingTeam.Draw)
            {
                endData.Winteam = "引き分け";
                endData.Color = 10197915;
            }
            else
            {
                endData.Winteam = "不明";
                endData.Color = 128128128;
            }

            endData.FormattedElapsedTime = Round.ElapsedTime.ToString(@"mm\:ss");

            DiscordSender.Sender.RoundLog.SendEmbedToDiscord(endData);
            SendPlayerData();
        }
        private static void SendPlayerData()
        {
            // 送信先のIPアドレスとポート番号
            IPAddress remoteIPAddress = IPAddress.Parse("127.0.0.1");
            int remotePort = 60001;

            // UDPクライアントを作成
            UdpClient client = new UdpClient();

            // プラグインのPlayerDataリストを取得
            List<PlayerData> allPlayerData = GetAllPlayerDataFromPlugin();

            // データをJSON形式に変換
            string jsonData = JsonConvert.SerializeObject(allPlayerData);

            // データをバイト配列に変換
            byte[] sendBytes = Encoding.UTF8.GetBytes(jsonData);

            // データを送信
            client.Send(sendBytes, sendBytes.Length, remoteIPAddress.ToString(), remotePort);

            // UDPクライアントを閉じる
            client.Close();
            Log.Info("playerdataを送信しました。");
        }
        private static List<PlayerData> GetAllPlayerDataFromPlugin()
        {
            List<PlayerData> allPlayerData = new List<PlayerData>();

            // プラグインの辞書からすべてのプレイヤーデータを取得する
            foreach (var kvp in PlayData.playerDataDict)
            {
                allPlayerData.Add(kvp.Value);
            }

            return allPlayerData;
        }
    }
}
