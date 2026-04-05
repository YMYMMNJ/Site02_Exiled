using System;
using System.Collections.Generic;
using Exiled.API.Features;
using MEC;
using Player = Exiled.API.Features.Player ;

namespace Site02.Customeffect
{
    public class Languor : ICustomEffect
    {
        public int EffectID { get; } = 7;

        public List<CoroutineHandle> CustomEffectsCoroutines { get; set; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; set; } = new();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();

        public CustomEffectCategory Category { get; } = CustomEffectCategory.Negative;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.None;
        public string EffectStatus { get; set; } = "⚡疲弊";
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
                    player.Stamina -= Intensity[player] * 0.01f;
                    yield return Timing.WaitForSeconds(1);
                
                }
            }
        }
    }
}
