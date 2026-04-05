using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Features;
using MEC;

namespace Site02.Customeffect
{
    public class Undying : ICustomEffect
    {
        public int EffectID { get; } = 13;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new Dictionary<Player, DateTime>();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Positive;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.None;
        public string EffectStatus { get; set; } = "🗿不死";
        public void Execute(Player player, double duration, float intensity)
        {
            intensity = 1;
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
                AudioClips.CreatePlayerOnly(player, "Save2", 1.5f);

                while (Round.InProgress)
                {

                    if (!AffectList.ContainsKey(player) || AffectList[player] < DateTime.Now)
                    {
                        EffectManager.RemoveCustomEffect(player, EffectID);
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(1);
                }
            }
        }

    }
}
