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
using Site02.PlayerStatus;

using Site02.Customeffect;

namespace Site02.Customeffect
{
    public class Overload : ICustomEffect
    {
        public int EffectID { get; } = 23;

        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();

        public CustomEffectCategory Category { get; } = CustomEffectCategory.Negative;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.Hide;
        public string EffectStatus { get; set; } = "●過積載";
        public const float HurtAmount = 5;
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

                    float addamount = HurtAmount * ((player.MaxHealth - player.Health) * 0.01f);

                    player.Hurt(HurtAmount + addamount, "自重に耐えきれなかった。", string.Empty);

                    yield return Timing.WaitForSeconds(5);
                }
            }
        }
    }
}
