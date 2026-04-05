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
using Site02.PlayData;
using Site02.PlayData.Writer;


namespace Site02.DiscordSender.Sender
{
    public class RoundLog
    {
        public static void SendEmbedToDiscord(EndData endData)
        {
            if (!EventHandler.config.IsEnableServerLog)
                return;

            string webhookUrl = EventHandler.config.webhookUrl;

            Timing.RunCoroutine(SendAsync(webhookUrl, endData));
        }

        private static IEnumerator<float> SendAsync(string webhookUrl, EndData endData)
        {
            Embed embedData = BuildEmbed(endData);

            // Embed オブジェクトを
            //
            //
            // に変換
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

        private static Embed BuildEmbed(EndData plugin)
        {
            return new Embed
            {
                title = "ラウンドログ",
                timestamp = DateTime.UtcNow.ToString("o"),
                color = plugin.Color,
                description = $"勝利チーム:{plugin.Winteam}\r\nSCPがキルした数:{Round.KillsByScp}\r\nALPHAWARHEADで殺された人数:{Warhead.Kills}\r\nラウンド経過時間:{plugin.formattedTime}\r\n脱走したDクラス職員の人数:{Round.EscapedDClasses}人\r\n脱出した研究員の数:{Round.EscapedScientists}人",
                fields = new List<Field>
                {
                    new Field
                    {
                        name ="最高ダメージ",
                        value = $"{plugin.maxDamaget}",
                        inline = false,
                    },
                    new Field
                    {
                        name ="人間陣営キル数トップ",
                        value = $"{plugin.maxKillt}",
                        inline= false,
                    },
                    new Field
                    {
                        name = "SCP陣営キル数トップ",
                        value = $"{plugin.maxScp}",
                        inline= false,
                    },
                    new Field
                    {
                        name = "最も早く脱出したプレイヤー",
                        value = $"{plugin.Escape}",
                        inline = false,
                    },
                },
                footer = new Footer
                {
                    text = $"Port:{Server.Port} | {Server.PlayerCount}人の接続"
                },
            };
        }
    }
}

