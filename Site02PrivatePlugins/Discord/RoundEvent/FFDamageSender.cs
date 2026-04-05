using MEC;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using UnityEngine.Networking;


namespace Site02.RoundEvent.ffdamage
{
    public class FFDamageDiscordSender
    {
        private static EventHandler _plugin;
        private static EventHandler _eventHandler;
        private static Site02.Config config = Plugin.Instance.Config;
        static string webhookUrl;

        public string FFAttackerName { get; set; }
        public string FFAttackerID { get; set; }
        public string FFAttackerIP { get; set; }
        public float FFDamageAmount { get; set; }
        /// <summary>
        /// 切断したプレイヤーの情報をDiscordに送信します。
        /// </summary>
        public void SendDisconnectEmbedToDiscord(Player Attacker)
        {
            if (!config.IsEnableServerLog)
                return;

            FFAttackerName = Attacker.Nickname;
            FFAttackerID = Attacker.UserId;
            FFAttackerIP = Attacker.IPAddress;
            FFDamageAmount = PlayData.PlayData.PlayerFFDamageDict[Attacker.UserId];

            webhookUrl = $"{config.ServerLogWebhookUrl}";

            Timing.RunCoroutine(SendAsync(webhookUrl));
        }

        private IEnumerator<float> SendAsync(string webhookUrl)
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

        private Embed BuildEmbed()
        {
            return new Embed
            {
                title = "フレンドリーファイアを検知",
                description = $":arrow_forward: **{FFAttackerName}({FFAttackerID}) が、このラウンド中に合計 {FFDamageAmount} のダメージをFFによって与えました。**",
                timestamp = DateTime.UtcNow.ToString("o"),
                color = 16711680,

                footer = new Footer
                {
                    text = $"{FFAttackerIP}"
                },
            };
        }
    }
    public class Embed
    {
        public string title { get; set; }
        public string description { get; set; }
        public string timestamp { get; set; }
        public int color { get; set; }
        public List<Field> fields { get; set; }
        public Footer footer { get; set; }
    }

    public class Field
    {
        public string name { get; set; }
        public string value { get; set; }
        public bool inline { get; set; }
    }

    public class Footer
    {
        public string text { get; set; }
    }
}

