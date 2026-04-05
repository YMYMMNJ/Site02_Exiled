using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using MEC;
using Site02.API.Customeffect;
using UnityEngine;

namespace Site02.Customeffect
{
    public class DeepWound : ICustomEffect
    {
        public int EffectID { get; } = 14;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new Dictionary<Player, DateTime>();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Negative;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.None;

        public string EffectStatus { get; set; } = "🗿深手";
        float reduce;
        byte slowinten = 8;

        public void Execute(Player player, double duration, float intensity)
        {
            duration = 0;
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
                float blood = Intensity[player];
                bool play = true;
                while (Round.InProgress)
                {
                    if (player.Health > 25 || !AffectList.ContainsKey(player) || AffectList[player] < DateTime.Now)
                    { 
                        EffectManager.RemoveCustomEffect(player, EffectID);
                        yield break;
                    }

                    player.PlaceBlood(player.Position);
                    if (player.GetEffectIntensity<Slowness>() <= slowinten)
                        player.EnableEffect<Slowness>(slowinten, 0.1f);

                    if (player.GetEffectIntensity<Blindness>() <= 40)
                    {
                        player.EnableEffect<Blindness>(40, 0.1f);
                    }

                    if (player.Role.Is<FpcRole>(out var fpc))
                    {
                        if (fpc.MoveState == PlayerRoles.FirstPersonControl.PlayerMovementState.Sprinting)
                        {
                            reduce = 0.25f;
                        }
                        else
                        {
                            reduce = 1;
                        }

                        blood -= reduce * Time.deltaTime;
                        Intensity[player] = (int)blood;
                    }

                    if (blood < 10 && play)
                    {
                        play = false;
                        AudioClips.CreatePlayerOnly(player, "Heartbeat", 1);
                        Timing.CallDelayed(1, delegate
                        {
                            play = true;
                        });
                    }

                    if (blood < 0)
                    {
                        player.Kill("失血死", "");
                    }

                    yield return Timing.WaitForOneFrame;
                }
            }
        }
    }
}
