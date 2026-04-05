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
using UnityEngine;
using Site02.Extensions;

namespace Site02.PlayData.Writer
{
    public class WriteEscapedFacility
    {
        private static Side RoleSide { get; set; }
        private static Player Cuffer { get; set; }
        private static bool IsPOW { get; set; }

        private static readonly Vector3 EscapePoint = new(123.86f, 987.86f, 18.62f);
        private const float EscapeRange = 30f;
        private const int EscapeAssistEXP = 10;
        private const int CufferExp = 30;
        private const int EscapeSCP = 50;
        public static void Write(Player player)
        {
            if (player is null || string.IsNullOrEmpty(player.UserId))
                return;

            if (player != null && player.IsCivilian())
            {
                IsPOW = player.IsCuffed;
                RoleSide = player.Role.Side;
                Cuffer = player.Cuffer;

                var players = Exiled.API.Features.Player.List.Where(x =>
                            (x.Role.Side == RoleSide) != IsPOW && x != Cuffer &&
                            Vector3.Distance(EscapePoint, x.Position) <= EscapeRange).ToList();

                if (players.Count > 0)
                {
                    foreach (var EscapeAssistant in players)
                    {
                        if (!EscapeAssistant.DoNotTrack)
                        {
                            GiveEXP(EscapeAssistant, EscapeAssistEXP);
                            Log.Info($"Dの拘束脱出補助{EscapeAssistant.Nickname}に10expを付与");
                        }
                    }
                }

                if (Cuffer != null)
                {
                    if (!Cuffer.DoNotTrack)
                    {
                        GiveEXP(Cuffer, CufferExp);
                        Log.Info($"プレイヤーの拘束者{Cuffer}に30expを付与");
                    }
                    Cuffer = null;
                }
                    
                var escapeeID = player.Id;
                if (player.Role.Type == RoleTypeId.ClassD)
                {
                    if (Exiled.API.Features.Player.List.Where(x =>
                            x.Role.Type == RoleTypeId.Tutorial &&
                            Vector3.Distance(new Vector3(123.86f, 987.86f, 18.62f), x.Position) <= 30).Count() >= 1)
                    {
                        playerDataDict[player.UserId].Escaped = "Serpent";
                    }
                    else
                    {
                        playerDataDict[player.UserId].Escaped = "ClassD";
                    }
                }
                else
                {
                    playerDataDict[player.UserId].Escaped = "Scientist";
                }

                Log.Info($"{playerDataDict[player.UserId].Escaped}");
                if (!escapeDict.ContainsKey(escapeeID))
                {
                    var escapeTime = DateTime.Now;

                    escapeDict.Add(escapeeID, escapeTime);
                }
            }
            else if (EventHandler.IsAllowedEscapeSCP(player))
            {
                GiveEXP(player, EscapeSCP);
                playerDataDict[player.UserId].Escaped = "SCP";
            }
        }
        private static void GiveEXP(Player player, int Amount)
        {
            if (player.DoNotTrack)
                return;

            playerDataDict[player.UserId].EXP += Amount;
        }
    }
}
