using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Features;
using MEC;
using Site02.API;
using Site02.Extensions;

namespace Site02.PluginMod.SCPsMod
{
    public class SCPs
    {
        private class OldSpeedData
        {
            public byte Intensity;
            public float RemainingDuration;
        }
        public const byte ExBoostAmount = 10;
        private static Dictionary<Player, OldSpeedData> affectList = new();
        public static void SurfaceSCPsBuff(Player player)
        {
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(SurfaceBuffCoroutine(player)));
        }
        private static IEnumerator<float> SurfaceBuffCoroutine(Player player)
        {
            while (true)
            {
                bool 終了判定 = Round.InProgress && (player.IsScp || player.IsCustomSCPRole());

                if (!終了判定)
                {
                    affectList.Remove(player);
                    yield break;
                }

                bool IsInSurface = player.CurrentRoom != null && player.CurrentRoom.Type == Exiled.API.Enums.RoomType.Surface;

                if (IsInSurface)
                {
                    if (!affectList.ContainsKey(player))
                    {
                        OldSpeedData oldSpeedData = new();
                        var moveEffect = player.GetEffect<MovementBoost>();
                        oldSpeedData.Intensity = moveEffect.Intensity;
                        oldSpeedData.RemainingDuration = moveEffect.TimeLeft;
                        affectList.Add(player, oldSpeedData);
                    }

                    byte inten = (byte)(affectList[player].Intensity + ExBoostAmount);

                    if (player.GetEffectIntensity<MovementBoost>() <= inten)
                    {
                        player.EnableEffect<MovementBoost>(inten, 1);
                    }
                }
                else
                {
                    if (affectList.ContainsKey(player))
                    {
                        byte inten = affectList[player].Intensity;
                        float dur = affectList[player].RemainingDuration;
                        player.EnableEffect<MovementBoost>(inten, dur, false);
                        affectList.Remove(player);
                    }
                }

                yield return Timing.WaitForSeconds(0.5f);
            }
        }
    }
}
