using System;
using System.Collections.Generic;
using Exiled.API.Features;
using MEC;
using Site02.Customeffect;
using Player = Exiled.API.Features.Player ;

namespace Site02.Customeffect
{
    public class Regeneration : ICustomEffect
    {
        public int EffectID { get; } = 2;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();

        public CustomEffectCategory Category { get; } = CustomEffectCategory.Positive;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.None;

        public string EffectStatus { get; set; } = "❤️再生";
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
                while (Round.InProgress)
                {
                    if (!AffectList.ContainsKey(player) || AffectList[player] < DateTime.Now)
                    {
                        EffectManager.RemoveCustomEffect(player, EffectID);
                        yield break;
                    }

                    player.Heal(1);
                    yield return Timing.WaitForSeconds(1f - Intensity[player] * 0.01f);
                }
            }
        }
    }
}
