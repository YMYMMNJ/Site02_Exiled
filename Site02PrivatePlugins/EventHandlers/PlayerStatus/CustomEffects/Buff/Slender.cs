using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Features;
using MEC;
using Site02.Customeffect;
using Site02.PlayerStatus;

namespace Site02.Customeffect
{
    public class Slender : ICustomEffect
    {
        public int EffectID { get; } = 12;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new Dictionary<Player, DateTime>();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Positive;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.None;
        public string EffectStatus { get; set; } = "| 細身";
        public void Execute(Player player, double duration, float intensity)
        {
            Intensity[player] = intensity;

            if (!AffectList.ContainsKey(player))
            {
                if (duration <= 0)
                {
                    AffectList.Add(player, DateTime.MaxValue);
                }
                else
                {
                    AffectList.Add(player, DateTime.Now + TimeSpan.FromSeconds(duration));
                }

                CustomEffectsCoroutines.Add(Timing.RunCoroutine(customeffect(player)));
            }
            else
            {
                AffectList[player] += TimeSpan.FromSeconds(duration);
            }

            IEnumerator<float> customeffect(Player player)
            {
                byte boost;

                var saveScale = player.Scale;
                float intenamount = 1 - Intensity[player] * 0.02f;
                var affectScale = player.Scale = new UnityEngine.Vector3(player.Scale.x * intenamount, 1, player.Scale.z * intenamount);

                while (Round.InProgress)
                {
                    boost = (byte)Math.Min(8, 2 * Intensity[player]);
                    player.Scale = affectScale;

                    if (player.GetEffectIntensity<MovementBoost>() <= boost)
                    {
                        player.EnableEffect<MovementBoost>(boost, 0.6f, false);
                    }

                    if (!AffectList.ContainsKey(player) || AffectList[player] < DateTime.Now)
                    {
                        player.Scale = saveScale;
                        EffectManager.RemoveCustomEffect(player, EffectID);
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(0.5f);
                }
            }
        }

    }
}
