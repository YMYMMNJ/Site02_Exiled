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
    public class NightVision : ICustomEffect
    {
        public int EffectID { get; } = 22;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new Dictionary<Player, DateTime>();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Positive;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.Hide;
        public string EffectStatus { get; set; } = "👁暗視";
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
                string NVModel = "1NightVisionModel";
                string NvLight = "1NVLight";
                if (intensity == 1)
                {
                    NVModel = "1NightVisionBlueModel";
                    NvLight = "1NVBlueLight";
                }
                /*
                Site02.API.GlowObjects.AddPlayerDecorate(player, NvLight);
                Site02.API.GlowObjects.AddPlayerDecorate(player, NVModel, false, true);
                */

                while (Round.InProgress)
                {
                    player.EnableEffect(Exiled.API.Enums.EffectType.NightVision, 1.5f, false);

                    if (!AffectList.ContainsKey(player) || AffectList[player] < DateTime.Now)
                    {
                        if (intensity < 3)
                        {
                            Site02.API.GlowObjects.RemovePlayerDecorate(player, NvLight);
                            Site02.API.GlowObjects.RemovePlayerDecorate(player, NVModel);
                        }

                        EffectManager.RemoveCustomEffect(player, EffectID);
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(1);
                }
            }
        }

    }
}
