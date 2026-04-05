using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Features;
using MEC;
using Site02.API.Customeffect;

namespace Site02.Customeffect
{
    public class Immunity : ICustomEffect
    {
        public int EffectID { get; } = 11;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new Dictionary<Player, DateTime>();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Positive; 
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.None;
        public string EffectStatus { get; set; } = "❤️免疫力";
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
                    if (player.IsEffectActive<Poisoned>())
                    {
                        player.DisableEffect<Poisoned>();
                    }

                    foreach (var effect in Customeffect.EffectManager.EffectList.Where(x => x.SubCategory == CustomEffectSubCategory.Infection))
                    {
                        if (player.IsAffectingCustomEffect(effect.EffectID))
                        {
                            player.RemoveCustomEffect(effect.EffectID);
                        }
                    }

                    if (!AffectList.ContainsKey(player) || AffectList[player] < DateTime.Now)
                    {
                        EffectManager.RemoveCustomEffect(player, EffectID);
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(0.2f);
                }
            }
        }

    }
}
