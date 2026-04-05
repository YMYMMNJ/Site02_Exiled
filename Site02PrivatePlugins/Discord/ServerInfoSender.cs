using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Exiled.API.Features;
using Site02.Extensions;

namespace Site02.DiscordSender
{
    public class DiscordStats
    {
        private Plugin _plugin;
        private static Site02.Config _config;
        private readonly object _playerNameLock = new object(); // プレイヤー名のロック用オブジェクト

        public DiscordStats(Plugin plugin, Config config)
        {
            _plugin = plugin;
            _config = config;
        }

        public Thread sendThread;
        private bool shouldStop = false;

        public void Start()
        {
            sendThread = new Thread(SendDataContinuously);
            sendThread.Start();
        }

        public void OnDestroy()
        {
            shouldStop = true;
            sendThread.Join();
        }

        public void SendDataContinuously()
        {
            while (!shouldStop)
            {
                try
                {
                    // 埋め込みメッセージを更新する
                    var embedData = BuildEmbedData();

                    // JSONにシリアライズ
                    string jsonData = JsonConvert.SerializeObject(embedData);

                    // UDPデータを送信
                    SendUDPData(jsonData);
                }
                catch (Exception e)
                {
                    Log.Error($"データの送信中にエラーが発生しました: {e.Message}");
                }

                // 20秒待機
                Thread.Sleep(20000);
            }
        }

        private InfoEmbed BuildEmbedData()
        {
            // Embedのタイトルを設定
            string title = "サーバーステータス";
            string description = "";

            string emoji = GetEmoji();
            string serverInfo = $"**{emoji} [ {PlayerExtension.GetRealPlayers()}/ {Server.MaxPlayerCount}] サイト02 [ {Server.Port} ]**";
            string tps = $"{Server.Tps}";
            string footer = $"Port: {Server.Port}・ServerVersion: {Server.Version}";

            string roundInfo = Round.InProgress ? "進行中" : "待機中";

            // サーバーごとの情報を構築
            string portInfo = $"{serverInfo} \nRound: {roundInfo} | TPS: {tps}";

            if (Site02.RandomEvents.RandomEventChance.EvName != null)
                portInfo += $"\nランダムイベント: **{Site02.RandomEvents.RandomEventChance.EvName}**";

            // 各サーバー情報を改行で区切って追加
            description += portInfo + "\n\n";

            return new InfoEmbed
            {
                title = title,
                timestamp = DateTime.UtcNow.ToString("o"),
                description = description,
                color = GetColor(),
                footer = new Footer
                {
                    text = footer,
                    // text = $"情報は20秒毎に更新されます",
                },
            };
        }




        private string GetEmoji()
        {
            switch (Server.PlayerCount)
            {
                case 0:
                    return "\U0001F233";
                case int n when n > 0 && n < Server.MaxPlayerCount:
                    return "\U0001F251";
                case int n when n >= Server.PlayerCount:
                    return "\U0001F235";
                default:
                    return "";
            }
        }

        private string GetColor()
        {
            switch (Server.PlayerCount)
            {
                case 0:
                    return "Green"; // 緑色
                case int n when (n > 0 && n < Server.MaxPlayerCount):
                    return "Orange"; // オレンジ色
                case int n when (n >= Server.PlayerCount):
                    return "Red"; // 赤色
                default:
                    return "default";
            }

        }


        private void SendUDPData(string jsonData)
        {
            // 送信先のIPアドレスとポート番号を設定
            IPAddress ipAddress = IPAddress.Parse("127.0.0.1"); // 送信先のIPアドレス
            int port = 60001; // 送信先のポート番号

            // UDPクライアントを作成
            UdpClient udpClient = new UdpClient();

            try
            {
                // JSONデータをバイト配列に変換して送信
                byte[] bytes = Encoding.UTF8.GetBytes(jsonData);
                udpClient.Send(bytes, bytes.Length, new IPEndPoint(ipAddress, port));

            }
            catch (Exception e)
            {
                Log.Error($"データの送信中にエラーが発生しました: {e.Message}");
            }
            finally
            {
                // UDPクライアントを閉じる
                udpClient.Close();
            }
        }
    }
    public class InfoEmbed
    {
        public string title { get; set; }
        public string timestamp { get; set; }
        public string color { get; set; }
        public string description { get; set; }
        public List<Field> fields { get; set; }
        public Footer footer { get; set; }
    }
    public class InfoField
    {
        public string name { get; set; }
        public string value { get; set; }
        public bool inline { get; set; }
    }
    public class InfoFooter
    {
        public string text { get; set; }
    }
}
