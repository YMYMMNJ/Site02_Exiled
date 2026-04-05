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
using PlayerRoles;

namespace Site02.PlayerStatus
{
    public class CalmnessLevel
    {
        public static Dictionary<Player, float> Calmness = new Dictionary<Player, float>();
        public static List<CoroutineHandle> RunningCoroutines = new List<CoroutineHandle>();

        public static void AddCalmness(Player player)
        {
            if (!Calmness.ContainsKey(player))
            {
                Calmness.Add(player, 0);
            }
            else
            {
                Calmness[player] = 0;
            }
        }
    
        public static void RemoveCalmness(Player player)
        {
            if (!Round.InProgress)
            {
                Calmness.Clear();
            }
            else if (Calmness.ContainsKey(player))
            {
                Calmness.Remove(player);
            }
        }

        public static void GainCalmness(Player player, float amount)
        {
            Calmness[player] += amount;

            if (Calmness[player] >= 100)
            {
                RunningCoroutines.Add(Timing.RunCoroutine(Terminating(player)));
            }
        }

        private static IEnumerator<float> Terminating(Player player)
        {
            byte blindlv = 0;

            RoleTypeId saverole = player.Role.Type;

            while(Round.InProgress)
            {
                blindlv += 1;
                if (player.GetEffectIntensity<Blindness>() < blindlv)
                {
                    player.EnableEffect<Blindness>(blindlv, 0);
                }
                if (player.Role.Type != saverole)
                {
                    Calmness.Remove(player);
                    yield break;
                }
                if (blindlv >= 104)
                {
                    if (player.Role.Type == PlayerRoles.RoleTypeId.Scp049)
                    {
                        Calmness.Remove(player);
                        player.Kill("鎮静剤により気絶している。", "");
                        
                        Cassie.MessageTranslated("SCP 0 4 9 successfully terminated", "SCP-049 successfully terminated");
                    }

                    yield break;
                }

                yield return Timing.WaitForSeconds(0.25f);
            }
        }
    }
}
