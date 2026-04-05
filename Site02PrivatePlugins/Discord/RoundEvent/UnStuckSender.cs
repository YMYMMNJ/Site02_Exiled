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
    public class UnStuckSender
    {
        private static Config config = Plugin.Instance.Config;
        static string webhookUrl;

        /// <summary>
        /// Unstuckコマンドを使用したプレイヤーのニックネーム。
        /// </summary>
        private static string NickName { get; set; }
        /// <summary>
        /// Unstuckコマンドを使用したプレイヤーID。
        /// </summary>
        private static string ID { get; set; }

        /// <summary>
        /// Unstuckコマンドを使用したプレイヤーの部屋。
        /// </summary>
        private static Room Room { get; set; }

        /// <summary>
        /// Unstuckコマンドを使用したプレイヤーの座標。
        /// </summary>
        private static Vector3 Position { get; set; }
        
        /// <summary>
        /// Unstuckコマンドを使用したプレイヤーの情報をDiscordに送信します。
        /// </summary>
        public static void SendUnStuckEmbedToDiscord(Player player)
        {
            if (!config.IsEnableServerLog)
                return;

            NickName = player.Nickname;
            ID = player.UserId;
            Room = player.CurrentRoom;
            Position = player.Position - new Vector3(0, 0.96f, 0);

            webhookUrl = $"{config.ServerLogWebhookUrl}";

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
                title = "UnStuckコマンドの使用を検知。",
                description = $"**使用者: {NickName}\n" +
                $"ID: {ID}\n" +
                $"使用者の部屋 {Room}\n" +
                $"使用時の座標 {Position}**",
                timestamp = DateTime.UtcNow.ToString("o"),
                color = 16776960,

                footer = new Footer
                {                 
                },
            };
        }
    }
}

