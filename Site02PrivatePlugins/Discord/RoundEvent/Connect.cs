using MEC;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using UnityEngine.Networking;
using static System.Net.WebRequestMethods;
using Site02.Extensions;


namespace Site02.DiscordSender.Sender
{
    public class ConnectDiscordSender
    {
        private EventHandler _plugin;
        private static Site02.Config config = Plugin.Instance.Config;


        private static string ConnectedName { get; set; }
        private static string ConnectedID { get; set; }
        private static string ConnectedIP { get; set; }
        /// <summary>
        /// 入場したプレイヤーの情報をDiscordに送信します。
        /// </summary>
        public static void SendJoinedEmbedToDiscord(Player player)
        {
            if (!config.IsEnableServerLog)
                return;

            ConnectedName = player.Nickname;
            ConnectedID = player.UserId;
            ConnectedIP = player.IPAddress;

            string webhookUrl = $"{config.ServerLogWebhookUrl}";

            Timing.RunCoroutine(SendAsync(webhookUrl));

        }

        private static IEnumerator<float> SendAsync(string webhookUrl)
        {
            Embed embedData = BuildEmbed();

            // Embed オブジェクトを JSON に変換
            string jsonPayload = JsonConvert.SerializeObject(new
            {
                embeds = new[] { embedData }
            });

            UnityWebRequest discordWWW = new UnityWebRequest(webhookUrl, "POST");
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
            discordWWW.uploadHandler = new UploadHandlerRaw(bodyRaw);
            discordWWW.SetRequestHeader("Content-Type", "application/json");

            discordWWW.SendWebRequest();

            // 進捗を待つ
            yield return ((UnityWebRequestAsyncOperation)discordWWW.SendWebRequest()).progress;

            // 送信結果を確認
            if (discordWWW.isDone)
            {
                if (discordWWW.responseCode == 200)
                {
                    Log.Info("リクエスト成功");
                }
                else
                {
                    Log.Info($"サーバーとの通信に失敗: HTTP/{discordWWW.responseCode} {discordWWW.error}");
                }
            }
            else
            {
                Log.Info("リクエスト中");
            }
        }

        private static Embed BuildEmbed()
        {
            return new Embed
            {
                title = string.Empty,
                description = $":arrow_backward: **{ConnectedName} ({ConnectedID}) が入場**",
                timestamp = DateTime.UtcNow.ToString("o"),
                color = 16734003,

                footer = new Footer
                {
                    text = $"サーバー人数: {PlayerExtension.GetRealPlayers()} | ポート: {Server.Port}"
                },
            };
        }
    }
}

