using MEC;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using UnityEngine.Networking;
using Exiled.API.Enums;
using Site02.Extensions;


namespace Site02.DiscordSender.Sender
{
    public class DisconnectSender
    {
        private static Config config = Plugin.Instance.Config;
        static string webhookUrl;

        private static string DisconnectID { get; set; }
        private static string DisconnectName { get; set; }
        private static string DisconnectRole { get; set; }

        private static string DisconnectIP { get; set; }
        private static bool IsScp { get; set; }
        private static int Ping { get; set; }


        /// <summary>
        /// 切断したプレイヤーの情報をDiscordに送信します。
        /// </summary>
        public static void SendDisconnectEmbedToDiscord(Player player)
        {
            if (!config.IsEnableServerLog)
                return;

            DisconnectID = player.UserId;
            DisconnectName = player.Nickname;
            if (player.IsCustomSCPRole())
                DisconnectRole = player.CustomInfo.Replace(player.Nickname + "\n", string.Empty);
            else
                DisconnectRole = player.Role.Name;
            DisconnectIP = player.IPAddress;
            IsScp = player.Role.Side == Side.Scp;
            Ping = player.Ping;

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
            if (IsScp)
            {
                if (webhookUrl != config.ScpDisconnectLogWebhookUrl)
                {
                    webhookUrl = config.ScpDisconnectLogWebhookUrl;

                    Timing.RunCoroutine(SendAsync(webhookUrl));
                }

                return new Embed
                {
                    title = "SCPロールだったプレイヤーが切断",
                    timestamp = DateTime.UtcNow.ToString("o"),
                    color = 02270,
                    description = $"{DisconnectName}:{DisconnectID}が{DisconnectRole}で切断",

                    footer = new Footer
                    {
                        text = $"IP: {DisconnectIP}・PING: {Ping}・サーバー人数: {Server.PlayerCount - 1} | ポート: {Server.Port}"
                    },
                };
            }
            else
            {
                return new Embed
                {
                    title = string.Empty,
                    description = $":arrow_forward: **{DisconnectName} が退出**",
                    timestamp = DateTime.UtcNow.ToString("o"),
                    color = 02270,

                    footer = new Footer
                    {
                        text = $"PING: {Ping}・サーバー人数: {PlayerExtension.GetRealPlayers() - 1} | ポート: {Server.Port}"
                    },
                };
            }
        }
    }
}

