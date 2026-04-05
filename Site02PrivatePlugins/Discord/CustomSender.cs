using MEC;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using UnityEngine.Networking;
using UnityEngine;


namespace Site02.DiscordSender.Sender
{
    public class CustomSender
    {
        private static Config config = Plugin.Instance.Config;
        static string webhookUrl;

        private static string Title { get; set; } = string.Empty;
        private static string Description { get; set; } = string.Empty;
        private static int ColorCode { get; set; } = 16776960;
        public static void SendWebhookEmbedToDiscord(string title = "", string description = "", int colorcode = 16776960)
        {
            if (!config.IsEnableServerLog)
                return;

            webhookUrl = $"{config.ServerLogWebhookUrl}";

            Title = title;
            Description = description;
            ColorCode = colorcode;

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
                title = Title,
                description = Description,
                timestamp = DateTime.UtcNow.ToString("o"),
                color = ColorCode,

                footer = new Footer
                {
                    text = string.Empty,
                },
            };
        }
    }
}

