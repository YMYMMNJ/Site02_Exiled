using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using MEC;
using Mirror;
using Site02.Customeffect;
using Site02.RandomEvents;
using Player = Exiled.API.Features.Player ;

namespace Site02.API.Customeffect
{
    public static class EffectManager
    {
        public static void ExecuteCustomEffect(this Player player, double Duration, float intensity, int effectid)
        {
            Site02.Customeffect.EffectManager.ExecuteEffects(player, Duration, intensity, effectid);
        }
        public static void ExecuteCustomEffect(this Player player, double Duration, float intensity, CustomEffectType effectType)
        {
            Site02.Customeffect.EffectManager.ExecuteEffects(player, Duration, intensity, (int)effectType);
        }
        public static void ExecuteCustomEffect<T>(this Player player, double Duration, float intensity) where T : ICustomEffect
        {
            Site02.Customeffect.EffectManager.ExecuteEffects<T>(player, Duration, intensity);
        }
        public static bool IsAffectingCustomEffect(this Player player, CustomEffectType effectType)
        {
            return Site02.Customeffect.EffectManager.IsAffect(player, (int)effectType);
        }
        public static bool IsAffectingCustomEffect(this Player player, int effectID)
        {
            return Site02.Customeffect.EffectManager.IsAffect(player, effectID);
        }
        public static bool IsAffectingCustomEffect<T>(this Player player) where T : ICustomEffect
        {
            return Site02.Customeffect.EffectManager.IsAffect<T>(player);
        }
        public static float GetCustomEffectIntensity(this Player player, CustomEffectType effectType)
        {
            return Site02.Customeffect.EffectManager.GetCustomEffectIntensity(player, (int)effectType);
        }
        public static float GetCustomEffectIntensity(this Player player, int effectID)
        {
            return Site02.Customeffect.EffectManager.GetCustomEffectIntensity(player, effectID);
        }
        public static float GetCustomEffectIntensity<T>(this Player player) where T : ICustomEffect
        {
            return Site02.Customeffect.EffectManager.GetCustomEffectIntensity<T>(player);
        }
        public static List<ICustomEffect> GetAffectingCustomEffects(this Player player)
        {
            return Site02.Customeffect.EffectManager.GetAffectingCustomEffects(player);
        }
        public static void ChangeCustomEffectIntensity(this Player player, CustomEffectType effectType, float newIntensity)
        {
            Site02.Customeffect.EffectManager.ChangeCustomEffectIntensity(player, (int)effectType, newIntensity);
        }
        public static void ChangeCustomEffectIntensity(this Player player, int effectID, float newIntensity)
        {
            Site02.Customeffect.EffectManager.ChangeCustomEffectIntensity(player, effectID, newIntensity);
        }
        public static void ChangeCustomEffectIntensity<T>(this Player player, float newIntensity) where T : ICustomEffect
        {
            Site02.Customeffect.EffectManager.ChangeCustomEffectIntensity<T>(player, newIntensity);
        }
        public static void ChangeCustomEffectDuration(this Player player, CustomEffectType effectType, double newDuration)
        {
            Site02.Customeffect.EffectManager.ChangeCustomEffectDuration(player, (int)effectType, newDuration);
        }
        public static void ChangeCustomEffectDuration(this Player player, int effectID, double newDuration)
        {
            Site02.Customeffect.EffectManager.ChangeCustomEffectDuration(player, effectID, newDuration);
        }
        public static void ChangeCustomEffectDuration<T>(this Player player, double newDuration) where T : ICustomEffect
        {
            Site02.Customeffect.EffectManager.ChangeCustomEffectDuration<T>(player, newDuration);
        }
        public static void RemoveCustomEffect(this Player player, CustomEffectType effectType)
        {
            Site02.Customeffect.EffectManager.RemoveCustomEffect(player, (int)effectType);
        }
        public static void RemoveCustomEffect(this Player player, int effectID)
        {
            Site02.Customeffect.EffectManager.RemoveCustomEffect(player, effectID);
        }
        public static void RemoveCustomEffect<T>(this Player player) where T : ICustomEffect
        {
            Site02.Customeffect.EffectManager.RemoveCustomEffect<T>(player);
        }
        public static void ClearCustomEffect(this Player player)
        {
            Site02.Customeffect.EffectManager.ClearCustomEffect(player);
        }
        public static void ClearCustomEffect()
        {
            Site02.Customeffect.EffectManager.ClearCustomEffect();
        }
    };
}
namespace Site02.Customeffect
{
    public enum CustomEffectType
    {
        Craziness = 1,
        Regeneration = 2,
        Tireless = 3,
        CollapsingBody = 4,
        Paranoia = 5,
        Dopamine = 6,
        Languor = 7,
        SCP008 = 8,
        Exposed = 9,
        Transparent = 10,
        Immunity = 11,
        Slender = 12,
        Undying = 13,
        DeepWound = 14,
        Endurance = 15,
        Invincible = 16,
        Hindered = 17,
        Weakened = 18,
        Strength = 19,
        Cough = 20,
        Quiet = 21,
        NightVision = 22,
        Overload = 23,
    }

    internal class EffectManager
    {
        internal static readonly List<ICustomEffect> EffectList = new List<ICustomEffect>()
        {
            new Craziness(),
            new Regeneration(),
            new Tireless(),
            new CollapsingBody(),
            new Paranoia(),
            new Dopamine(),
            new Languor(),
            new Infection008(),
            new Exposed(),
            new Transparent(),
            new Immunity(),
            new Slender(),
            new Undying(),
            new DeepWound(),
            new Endurance(),
            new Invincible(),
            new Hindered(),
            new Weakened(),
            new Strength(),
            new InfectionCold(),
            new Quiet(),
            new NightVision(),
            new Overload(),
        };

        private static readonly Dictionary<Type, ICustomEffect> EffectDict = EffectList.ToDictionary(e => e.GetType(), e => e);

        public static void ExecuteEffects(Player player, double Duration, float intensity, int effectid)
        {
            foreach(var effect in EffectList.Where(x => x.EffectID == effectid))
            {
                if (!effect.AffectList.TryGetValue(player, out var duration) || duration != DateTime.MaxValue)
                {
                    effect.Execute(player, Duration, intensity);
                }
                else
                {
                    ChangeCustomEffectIntensity(player, effect.EffectID, intensity);
                }
            }
        }
        public static void ExecuteEffects<T>(Player player, double Duration, float intensity) where T : ICustomEffect
        {
            if (EffectDict.TryGetValue(typeof(T), out var effect))
            {
                if (!effect.AffectList.TryGetValue(player, out var duration) || duration != DateTime.MaxValue)
                {
                    effect.Execute(player, Duration, intensity);
                }
                else
                {
                    ChangeCustomEffectIntensity(player, effect.EffectID, intensity);
                }
            }
        }
        public static bool IsAffect(Player player, int effectID)
        {
            foreach (var effect in EffectList.Where(x => x.EffectID == effectID))
            {
                if (effect.AffectList.ContainsKey(player))
                {
                    return true;
                }
            }
            return false;
        }
        public static bool IsAffect<T>(Player player) where T : ICustomEffect
        {
            if (EffectDict.TryGetValue(typeof(T), out var effect))
            {
                return effect.AffectList.ContainsKey(player);
            }

            return false;
        }
        public static float GetCustomEffectIntensity(Player player, int effectID)
        {
            foreach (var effect in EffectList.Where(x => x.EffectID == effectID))
            {
                if (effect.Intensity.ContainsKey(player))
                {
                    return effect.Intensity[player];
                }

            }
            return 0;
        }
        public static float GetCustomEffectIntensity<T>(Player player) where T : ICustomEffect
        {
            if (EffectDict.TryGetValue(typeof(T), out var effect))
            {
                if (effect.Intensity.TryGetValue(player, out float intensity))
                {
                    return intensity;
                }
            }

            return 0f;
        }

        public static List<ICustomEffect> GetAffectingCustomEffects(Player player)
        {
            List<ICustomEffect> list = new List<ICustomEffect>();

            foreach (var effects in EffectList.Where(x => x.AffectList.ContainsKey(player)))
            {
                if (effects != null)
                    list.Add(effects);
            }

            return list;
        }
        public static void ChangeCustomEffectIntensity(Player player, int effectID, float newIntensity)
        {
            foreach (var effect in EffectList.Where(x => x.EffectID == effectID))
            {
                if (effect.Intensity.ContainsKey(player))
                {
                    effect.Intensity[player] = newIntensity;
                }
            }
        }
        public static void ChangeCustomEffectIntensity<T>(Player player, float newIntensity) where T : ICustomEffect
        {
            if (EffectDict.TryGetValue(typeof(T), out var effect))
            {
                effect.Intensity[player] = newIntensity;
            }
        }
        public static void ChangeCustomEffectDuration(Player player, int effectID, double newDuration)
        {
            foreach (var effect in EffectList.Where(x => x.EffectID == effectID))
            {
                if (effect.AffectList.ContainsKey(player))
                {
                    effect.AffectList[player] = DateTime.Now + TimeSpan.FromSeconds(newDuration);
                }
                else
                {
                    ExecuteEffects(player, newDuration, 0, effectID);
                }
            }
        }
        public static void ChangeCustomEffectDuration<T>(Player player, double newDuration) where T : ICustomEffect
        {
            if (EffectDict.TryGetValue(typeof(T), out var effect))
            {
                if (effect.AffectList.ContainsKey(player))
                    effect.AffectList[player] = DateTime.Now + TimeSpan.FromSeconds(newDuration);
                else
                    effect.Execute(player, newDuration, 0);
            }
        }

        public static void RemoveCustomEffect(Player player, int effectID)
        {
            foreach (var effect in EffectList.Where(x => x.EffectID == effectID))
            {
                if (effect.AffectList.ContainsKey(player))
                {
                    effect.AffectList.Remove(player);
                    effect.Intensity.Remove(player);
                }
            }
        }
        public static void RemoveCustomEffect<T>(Player player) where T : ICustomEffect
        {
            if (EffectDict.TryGetValue(typeof(T), out var effect))
            {
                effect.AffectList.Remove(player);
                effect.Intensity.Remove(player);
            }
        }
        public static void ClearCustomEffect(Player player)
        {
            foreach (var effect in EffectList)
            {
                if (effect.AffectList.ContainsKey(player))
                {
                    effect.AffectList.Remove(player);
                    effect.Intensity.Remove(player);
                }
            }
        }
        public static void ClearCustomEffect()
        {
            foreach (var effect in EffectList)
            {
                effect.AffectList.Clear();
                effect.Intensity.Clear();
            }
        }
    }
}
