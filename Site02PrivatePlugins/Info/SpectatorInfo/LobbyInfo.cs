using System.Collections.Generic;
using System.Linq;
using System.Text;
using MEC;
using PlayerRoles;
using static Site02.Component.Component;
using Player = Exiled.API.Features.Player;
using Round = Exiled.API.Features.Round;
using static Site02.RandomEvents.RandomEventChance;
using Exiled.API.Features;
using static Site02.PlayerStatus.CampTimer;
using System;

namespace Site02.Info
{
    public class LobbyInfo
    {
        private static string requestPlayers = "0";
        public static void ShowLobbyInfo() 
        {
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(Timer()));
        }
        public static IEnumerator<float> Timer()
        {
            while (Round.IsLobby)
            {
                if (Player.List.Count > 0)
                {
                    if (ForceStartEvCommand)
                    {
                        requestPlayers = "<color=yellow>0</color>";
                    }
                    else
                    {
                        requestPlayers = RequestPlayers.ToString();
                    }

                    string BaseHint = $"<line-height=95%><voffset=-21.5em><size=60%>" +
                                    $"LobbyInfo | TPS: {Server.Tps}/ {Server.MaxTps} | NextEvent: {EvName} | RequiredPlayers: {requestPlayers} | DateTime: {DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}" +
                                    $"</voffset></size>";
                    
                    foreach (Player player in Player.List.Where(x => !API.RoundTimer.WhitelistPlayers.Contains(x)))
                    {
                        if (player.SessionVariables.TryGetValue("ShowRespawnTimer", out var showHints) && !(bool)showHints)
                        {
                            // 設定を一度もいじられてないと 多分 null の似たような状態になる。 
                        }
                        else
                        {
                            player.ShowHint($"{BaseHint}", 2);
                        }
                    }
                }
                yield return Timing.WaitForSeconds(1);
            }
        }
    }
}
