using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.Events.EventArgs;
using Exiled.API.Enums;
using MEC;
using PlayerHandler = Exiled.Events.Handlers.Player;
using Exiled.API.Features;
using Cassie = Exiled.API.Features.Cassie;
using Exiled.API.Features.Doors;
using Exiled.Events.EventArgs.Player;
using System.Runtime.InteropServices;
using UnityEngine.PlayerLoop;
using Site02.Customeffect;

namespace Site02.PlayerStatus
{
    public class SAN
    {
        public static Dictionary<Player, float> playerSAN = new Dictionary<Player, float>();

        private static Site02.Config config = Plugin.Instance.Config;
        public List<CoroutineHandle> sanCoroutines = new List<CoroutineHandle>();

        public static void AddSAN(Player player)
        {
            if (!playerSAN.ContainsKey(player))
            {
                playerSAN[player] = 100;
            }
        }
        public static void RemoveSAN(Player player)
        {
            if (playerSAN.ContainsKey(player))
            {
                playerSAN.Remove(player);
            }
        }
        public static void GainSAN(Player player, float Amount)
        {
            if (!playerSAN.ContainsKey(player))
                playerSAN.Add(player, Amount);

            playerSAN[player] = Math.Min(100, playerSAN[player] + Amount);
            Update(player);
        }
        public static void LoseSAN(Player player, float Amount)
        {

            if (!playerSAN.ContainsKey(player))
                playerSAN.Add(player, 100);
            playerSAN[player] = Math.Max(0, playerSAN[player] - Amount);
            Update(player);
        }

        public static void Update(Player player)
        {
            Timing.CallDelayed(0.1f, delegate
            {
                if (playerSAN[player] < 90)
                {
                    player.AddAhp(0.1f, 5, 0.05f, 0.5f, 60);
                }
                else if (playerSAN[player] < 75)
                {
                    player.Stamina += 0.01f;
                    player.AddAhp(0.25f, 10, 0.1f, 0.5f, 60);
                }
                else if (playerSAN[player] < 50)
                {
                    player.Stamina += 0.01f;
                    player.AddAhp(0.5f, 20, 0.2f, 0.5f, 60);
                }
                
                if (playerSAN[player] < 25)
                {
                    player.Stamina += 0.01f;
                    player.EnableEffect<AmnesiaVision>();
                }
                else 
                {
                    player.DisableEffect<AmnesiaVision>();
                }
                if (playerSAN[player] < 12)
                {
                    player.Stamina += 0.02f;
                    player.EnableEffect<FogControl>();
                }
                else
                {
                    player.DisableEffect<FogControl>();
                }

                if (playerSAN[player] <= 0)
                {
                    player.Stamina += 0.02f;
                    EffectManager.ExecuteEffects(player, 0, 5, 5);
                }
            });
        }
    }
}
