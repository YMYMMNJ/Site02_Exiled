using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Discord;
using Exiled.API.Features;

namespace Site02.Component
{
    public class ConnectionValidator
    {
        public class CheckIsAllowConnectResult
        {
            public bool IsAllow { get; set; }
            public string Cause { get; set; }
        }

        public static CheckIsAllowConnectResult CheckIsAllowConnect(Player player)
        {
            string ipAddress = player.IPAddress;
            string userId = player.UserId;

            if (EventHandler.config.IgnoredPlayer.Contains(userId))
                return new() { IsAllow = true, Cause = $"{userId}は運営陣です。接続を許可しました。" };

            if (EventHandler.config.is_use_ipchecker)
            {
                var brainResult = BrainChecker.GetIpCheckResult(ipAddress);
                if (brainResult == null)
                {
                    BrainChecker.CheckVpn(ipAddress, userId);
                    return new() { IsAllow = true, Cause = "VPNチェックを実行しました。" };
                }

                if (!brainResult.IsSecure)
                    return new() { IsAllow = false, Cause = "不審なIPまたは許可されていない国からの接続です。\nUnable to maintain connection. Suspicious IP or an unauthorized country." };
                    }
            return new() { IsAllow = true, Cause = "" };
        }
        public static CheckIsAllowConnectResult CheckIsAllowConnect(string userId, string country, string ipAddress)
        {
            if (string.IsNullOrEmpty(userId))
                return new() { IsAllow = false, Cause = "UserIDが取得できませんでした。" };

            if (userId.Contains("@northwood"))
                return new() { IsAllow = true, Cause = $"{userId}はNorthwoodのスタッフです。接続を許可しました。" };

            if (EventHandler.config.IgnoredPlayer.Contains(userId))
                return new() { IsAllow = true, Cause = $"{userId}は運営陣です。接続を許可しました。" };

            if (PlayData.PlayData.cantjoinAgainList.Contains(userId) && EventHandler.config.CantJoinAgainWork == 1)
                return new() { IsAllow = false, Cause = $"{userId}は不適切な切断のため、このラウンド中は接続できません。" };

            if (!EventHandler.config.IgnoredCountry.Contains(country))
                return new() { IsAllow = false, Cause = "許可されていない国からの接続の為、拒否されました。\nThis server has been rejected because your connection is from a country that is not allowed on this server." };

            if (string.IsNullOrEmpty(ipAddress))
                return new() { IsAllow = false, Cause = "IPアドレスが取得できませんでした。再接続してください。" };

            if (EventHandler.config.is_use_ipchecker)
            {
                var brainResult = BrainChecker.GetIpCheckResult(ipAddress);
                if (brainResult == null)
                {
                    BrainChecker.CheckVpn(ipAddress, userId);
                    return new() { IsAllow = true, Cause = "VPNチェックを実行しました。" };
                }

                if (!brainResult.IsSecure)
                    return new() { IsAllow = false, Cause = "不審なIPまたは許可されていない国からの接続です。\nUnable to maintain connection.\nSuspicious IP or an unauthorized country." };
            }

            return new() { IsAllow = true, Cause = "接続を許可しました。" };
        }
    }
}
