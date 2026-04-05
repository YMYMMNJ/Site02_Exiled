using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using static Site02.PlayData.PlayData;

namespace Site02.PlayData.Writer
{
    public class WriteDamageData
    {
        public static void Write(Player Attacker, Player Player, float Amount)
        {
            if (Attacker != null && !Attacker.DoNotTrack && !string.IsNullOrEmpty(Attacker.UserId) && !string.IsNullOrEmpty(Attacker.UserId))
            {
                if (!damageDict.ContainsKey(Attacker.Id))
                {
                    damageDict.Add(Attacker.Id, Amount);
                }
                else
                {
                    damageDict[Attacker.Id] += Amount;
                }

                if (!PlayerDataDamageDict.ContainsKey(Attacker.UserId))
                {
                    PlayerDataDamageDict.Add(Attacker.UserId, Amount);
                }
                else
                {
                    PlayerDataDamageDict[Attacker.UserId] += Amount;
                }

                if (Player.Role.Side == Attacker.Role.Side && Player != Attacker)
                {
                    if (!PlayerFFDamageDict.ContainsKey(Attacker.UserId))
                    {
                        PlayerFFDamageDict.Add(Attacker.UserId, Amount);
                    }
                    else
                    {
                        PlayerFFDamageDict[Attacker.UserId] += Amount;
                    }

                    if (PlayerFFDamageDict[Attacker.UserId] > EventHandler.config.FFNoticeLimit)
                    {
                        var discordsender = new RoundEvent.ffdamage.FFDamageDiscordSender();
                        discordsender.SendDisconnectEmbedToDiscord(Attacker);

                        PlayerFFDamageDict.Remove(Attacker.UserId);
                    }
                }
            }
        }
    }
}
