using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.Events.EventArgs.Player;
using MEC;
using PlayerRoles.RoleAssign;
using UnityEngine;

namespace Site02.API
{
    public class HumeHealSystem
    {
        public static Dictionary<Player, DateTime> LastHurt = new Dictionary<Player, DateTime>();
        public static List<Player> AttachedPlayers = new();
        public static List<CoroutineHandle> RunningCoroutines = new();
        private static bool IsLoaded = Plugin.Instance != null;
        public static void Attach(Player player, float DefaultHumeShield, float PersecHealAmount, float AddAmount, float HealDelay)
        {
            LastHurt[player] = DateTime.Now;
            AttachedPlayers.Add(player);
            RunningCoroutines.Add(Timing.RunCoroutine(add(player, DefaultHumeShield, PersecHealAmount, AddAmount, HealDelay)));
        }
        public static void DeAttach(Player player)
        {
            LastHurt.Remove(player);
            AttachedPlayers.Remove(player);
        }
        private static IEnumerator<float> add(Player player, float DefaultHumeShield, float PersecHealAmount, float AddAmount, float HealDelay)
        {
            player.HumeShield = DefaultHumeShield;
            player.MaxHumeShield = DefaultHumeShield;
            
            float BeforeHealth = player.Health + player.HumeShield + player.ArtificialHealth;
            float PresentHealth = BeforeHealth;
            var CurrentRole = player.Role.Type;

            while (AttachedPlayers.Contains(player) && Round.InProgress)
            {
                if (!IsLoaded)
                {
                    if (CurrentRole != player.Role.Type)
                    {
                        DeAttach(player);
                        yield break;
                    }
                    PresentHealth = player.Health + player.HumeShield + player.ArtificialHealth;

                    if (PresentHealth < BeforeHealth)
                    {
                        LastHurt[player] = DateTime.Now;
                    }

                    BeforeHealth = PresentHealth;
                }

                float perSecAmount = PersecHealAmount;

                float amount = perSecAmount;

                float hp = player.Health;
                float maxhp = player.MaxHealth;
                float ratio = hp / maxhp;

                int lost10PercentSteps = (int)((1.0f - ratio) / 0.1f);
                float exAmount = AddAmount * lost10PercentSteps;
                player.MaxHumeShield = DefaultHumeShield + exAmount;

                if (LastHurt[player] + TimeSpan.FromSeconds(HealDelay) < DateTime.Now)
                {
                    player.HumeShield = Math.Min(player.MaxHumeShield, player.HumeShield + (amount * Time.deltaTime));
                }
                yield return Timing.WaitForOneFrame;
            }
        }
    }
}