using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using MEC;

namespace Site02.Customeffect
{
    public class Transparent : ICustomEffect
    {
        public int EffectID { get; } = 10;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new Dictionary<Player, DateTime>();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Mix;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.Hide;
        public string EffectStatus { get; set; } = "透過";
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
                player.EnableEffect<Poisoned>(1, 40);
                player.EnableEffect<Exhausted>(1, 120);
                player.EnableEffect<Slowness>(62, 90);
                player.EnableEffect<Hemorrhage>(1, 0);
                player.EnableEffect<Asphyxiated>(1, 20);
                player.EnableEffect<Corroding>(1, 40);
                player.EnableEffect<FogControl>(5, 1, false);
                while (Round.InProgress)
                {
                    player.EnableEffect<Invisible>(1, 0.6f);
                    player.EnableEffect<Ghostly>(1, 0.6f);

                    if (EffectManager.IsAffect(player, 9))
                    {
                        EffectManager.RemoveCustomEffect(player, 9);
                    }

                    if (AffectList[player] < DateTime.Now || !AffectList.ContainsKey(player))
                    {
                        EffectManager.RemoveCustomEffect(player, EffectID);
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(0.5f);
                }
            }
        }

    }
}
