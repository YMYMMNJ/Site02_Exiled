using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.Events.EventArgs;
using Exiled.API.Enums;
using MEC;
using Player = Exiled.API.Features.Player ;
using Exiled.API.Features;
using Cassie = Exiled.API.Features.Cassie;
using Exiled.API.Features.Doors;
using Exiled.Events.EventArgs.Player;
using System.Runtime.InteropServices;

using Site02.Customeffect;

namespace Site02.Customeffect
{
    public class CollapsingBody : ICustomEffect
    {

        public int EffectID { get; } = 4;

        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Negative;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.None;
        public string EffectStatus { get; set; } = "💔崩壊";
        public void Execute(Player player, double duration, float intensity)
        {
            intensity = 6;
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

                    player.Hurt(player, intensity, DamageType.Custom, new(""), deathText: "青い煙が体の一部から見られる。");
                    yield return Timing.WaitForSeconds(1);

                }
            }

        }
    }
}
