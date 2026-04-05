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
    public class Infection008 : ICustomEffect
    {
        public int EffectID { get; } = 8;
        public List<CoroutineHandle> CustomEffectsCoroutines { get; } = new List<CoroutineHandle>();
        public List<CoroutineHandle> CustomEffectsCoroutine { get; } = new List<CoroutineHandle>();
        public Dictionary<Player, DateTime> AffectList { get; } = new Dictionary<Player, DateTime>();
        public Dictionary<Player, float> Intensity { get; } = new Dictionary<Player, float>();

        public static Dictionary<Player, float> Infect { get; set; } = new Dictionary<Player, float>();
        public CustomEffectCategory Category { get; } = CustomEffectCategory.Negative;
        public CustomEffectSubCategory SubCategory { get; } = CustomEffectSubCategory.Infection;
        public string EffectStatus { get; set; } = "SCP-008";
        private List<int> cough = new() { 1, 3 };
        private byte maxinten = 18;
        private float BaseInfectSpeed = 1;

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
                player.EnableEffect<Poisoned>(0, false);
                player.EnableEffect<Scanned>(10, false);
                CustomEffectsCoroutine.Add(Timing.RunCoroutine(InfectProgress(player)));
            }
            else
            {
                Infect[player] += intensity;
            }

            IEnumerator<float> InfectProgress(Player evW)
            {
                float Onset = 120;
                bool playcough = true;
                float slowinten = 0;
                float infectspeed = BaseInfectSpeed;

                while (Round.InProgress)
                {
                    bool IsInvigorated = player.IsEffectActive<Invigorated>();
                    bool IsLastStand = Player.List.Where(x => x.IsHuman && !x.IsTutorial).Count() == 1;

                    infectspeed = BaseInfectSpeed;

                    if (!AffectList.ContainsKey(player) || !player.IsEffectActive<Poisoned>())
                    {
                        EffectManager.RemoveCustomEffect(player, EffectID);
                        Infect.Remove(player);
                        yield break;
                    }

                    if (Intensity[player] != 0)
                    {
                        Infect[player] += Intensity[player];
                        Intensity[player] = 0;
                    }
                    
                    if (IsLastStand)
                    {
                        infectspeed += BaseInfectSpeed * 0.33f;
                    }

                    if (!IsInvigorated && player.GetEffectIntensity<Slowness>() <= slowinten)
                    {
                        slowinten = (int)(Infect[player] / 4);

                        player.EnableEffect<Slowness>(Math.Min(maxinten, (byte)slowinten), 0.5f, false);
                    }

                    if (Infect[player] >= Onset * 0.4f && playcough)
                    {
                        playcough = false;

                        Cough(player);

                        Timing.CallDelayed(15, delegate
                        {
                            playcough = true;
                        });
                    }

                    if (Infect[player] >= Onset * 0.75f)
                    {
                        player.EnableEffect<AmnesiaVision>(4, 3, false);
                    }

                    if (Infect[player] >= Onset * 0.9f && player.GetEffectIntensity<Blindness>() <= 60)
                    {
                        player.EnableEffect<Blindness>(60, 3);
                    }

                    if (Infect[player] >= Onset)
                    {
                        Infect.Remove(player);
                        player.DropItems();
                        var Skin = player.Role.Type;
                        Timing.CallDelayed(0.1f, delegate
                        {
                            player.ChangeAppearance(Skin);
                        });
                        CustomRole.Get(2).AddRole(player);
                        yield break;
                    }

                    Infect[player] += infectspeed * Time.deltaTime;

                    yield return Timing.WaitForOneFrame;
                }
            }
        }
        public void Cough(Player player)
        {
            Site02.AudioClips.CreateForPlayer(player, $"Cough{cough.GetRandomValue()}", 16, 24);

            float amount = player.Health * 0.05f;
            if (amount >= 1)
                player.Hurt(amount);

            player.Stamina -= 0.20f;
            player.EnableEffect<Disabled>(3, true);
            player.EnableEffect<Blurred>(1.5f, true);
        }
    }
}
