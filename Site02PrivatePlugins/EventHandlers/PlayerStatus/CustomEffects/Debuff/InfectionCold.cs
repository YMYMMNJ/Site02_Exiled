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
using Exiled.CustomRoles.API.Features;
using Exiled.API.Extensions;
using Site02.Customeffect;
using Site02.API.Customeffect;
using UnityEngine;

namespace Site02.Customeffect
{
    public class InfectionCold : ICustomEffect
    {
        public int EffectID { get; } = 20;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public List<CoroutineHandle> CustomEffectsCoroutine { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new Dictionary<Player, DateTime>();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();

        public static Dictionary<Player, float> Infect { get; set; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Negative;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.Infection;
        public string EffectStatus { get; set; } = "風邪";
        private List<int> cough = new() { 1, 3 };

        public void Execute(Player player, double duration, float intensity)
        {
            Affect(player, intensity);
        }

        private void Affect(Player player, float intensity)
        {
            if (player.IsAffectingCustomEffect(CustomEffectType.Immunity))
                return;

            if (!Intensity.ContainsKey(player))
            {
                Infect[player] = 0;
                Intensity[player] = 0;
                AffectList[player] = DateTime.MaxValue;
                CustomEffectsCoroutine.Add(Timing.RunCoroutine(InfectProgress(player)));
            }
            else
            {
                Infect[player] += intensity;
            }

            IEnumerator<float> InfectProgress(Player evW)
            {
                bool playcough = true;
                float infectspeed = 0.8f;
                float coughCT = 20;
                float CTMultiple = 1;

                while (Round.InProgress)
                {
                    if (!AffectList.ContainsKey(player))
                    {
                        EffectManager.RemoveCustomEffect(player, EffectID);
                        Infect.Remove(player);
                        yield break;
                    }

                    if (Infect[player] > 20 * infectspeed && playcough)
                    {
                        playcough = false;

                        Cough(player);

                        CTMultiple = Math.Max(0.4f, 1 - Infect[player] * 0.01f);
                        float ct = coughCT * CTMultiple;

                        Timing.CallDelayed(ct, delegate
                        {
                            playcough = true;
                        });
                    }

                    Infect[player] += infectspeed * 1f;

                    yield return Timing.WaitForSeconds(1f);
                }

            }
        }
        public void Cough(Player player)
        {
            Site02.AudioClips.CreateForPlayer(player, $"Cough{cough.GetRandomValue()}", 16, 24);

            player.Stamina -= 0.20f;
            player.ExecuteCustomEffect<Quiet>(2, 1);
            player.EnableEffect<Disabled>(2, true);
            player.EnableEffect<Blurred>(0.1f, true);

            TryInfectious(player);
        }
        public void TryInfectious(Player Carrier)
        {
            foreach (var plys in Player.List.Where(x => x.IsHuman && x != Carrier && !x.IsAffectingCustomEffect<InfectionCold>()))
            {
                if (Vector3.Distance(Carrier.Position, plys.Position) < 8f)
                {
                    int chance = Plugin.Instance.RandomInt;
                    if (chance < 25)
                        plys.ExecuteCustomEffect<InfectionCold>(0, 1);
                }
            }
        }
    }
}
