using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using MEC;
using static CustomPlayerEffects.StatusEffectBase;
using Player = Exiled.API.Features.Player ;

namespace Site02.Customeffect
{
    public class EffectStatusUI
    {
        private static string negativecolor = "red";

        private static string positivecolor = "#00ff00";

        private static string mixcolor = "#ff69b4";
        private static string size = "60";

        public static Dictionary<Player, string> EffectUI { get; } = new();
        public static List<EffectType> IgnoreEffect = new()
        {
            EffectType.FogControl,
            EffectType.SoundtrackMute,
            EffectType.InsufficientLighting,
            EffectType.Scanned,

            EffectType.Traumatized,
            EffectType.SilentWalk,
            EffectType.AmnesiaItems,
            EffectType.AmnesiaVision,
            EffectType.Corroding,
            EffectType.Blinded,
            EffectType.Decontaminating,
            EffectType.SinkHole,
            EffectType.Stained,
            EffectType.Strangled,
            EffectType.Scp1344Detected,
            EffectType.PocketCorroding,

            EffectType.Fade,

            EffectType.None,
        };
        public static Dictionary<EffectType, string> EffectTranslation = new()
        {
            { EffectType.MovementBoost, "🦶迅速" },
            { EffectType.Invigorated, "⚡活性化" },
            { EffectType.Invisible, "□認識阻害" },
            { EffectType.Ghostly, "🚪透過" },
            { EffectType.Vitality, "♥生命力" },
            { EffectType.DamageReduction, "🛡️ダメージ軽減" },
            { EffectType.BodyshotReduction, "🛡胴体ダメージ軽減"},
            { EffectType.RainbowTaste, "🌈耐性"},
            { EffectType.SilentWalk, "🦶忍び足"},

            { EffectType.Slowness, "🦶鈍足" },
            { EffectType.Exhausted, "⚡疲労" },
            { EffectType.Disabled, "🦶鈍化" },
            { EffectType.Hypothermia, "❄️凍傷" },
            { EffectType.Hemorrhage, "💧出血" },
            { EffectType.Bleeding, "💧出血" },
            { EffectType.Flashed, "👁️閃光" },
            { EffectType.Blurred, "👁️眩暈" },
            { EffectType.Blinded, "👁️失明" },
            { EffectType.AmnesiaVision, "🧠健忘症"},
            { EffectType.AmnesiaItems, "🧠健忘症"},
            { EffectType.Asphyxiated, "🫧窒息" },
            { EffectType.Burned, "🔥火傷" },
            { EffectType.Traumatized, "💀恐怖"},
            { EffectType.Poisoned, "💀毒"},
            { EffectType.Deafened, "👂難聴"},
            { EffectType.Corroding, "💔腐食"},
            { EffectType.Decontaminating, "💀融解"},
            { EffectType.CardiacArrest, "💔心停止"},
            { EffectType.Concussed, "🧠脳震盪"},
        };

        public static void MakeStatusUI(Player player)
        {
            EffectUI[player] = "";

            var celist = Customeffect.EffectManager.GetAffectingCustomEffects(player);
            
            var elist = player.ActiveEffects;

            if (celist.Count > 0)
            {
                foreach (var effect in celist)
                {
                    string usecolor;
                    string duration;
                    string effectName;
                    string categoryName = string.Empty;

                    if (effect.SubCategory != CustomEffectSubCategory.Hide)
                    {
                        if (effect.Category == CustomEffectCategory.Positive)
                            usecolor = positivecolor;
                        else if (effect.Category == CustomEffectCategory.Negative)
                            usecolor = negativecolor;
                        else
                            usecolor = mixcolor;

                        duration = Math.Round((effect.AffectList[player] - DateTime.Now).TotalSeconds).ToString();

                        if (double.TryParse(duration, out var dur) && dur > 999)
                            duration = "***";

                        if (effect.SubCategory != CustomEffectSubCategory.None)
                        {
                            effectName = "(" + effect.EffectStatus + ")";

                            if (effect.SubCategory == CustomEffectSubCategory.Infection)
                                categoryName = "🦠感染";
                            else if (effect.SubCategory == CustomEffectSubCategory.Parasitic)
                                categoryName = "🕷️寄生";
                            else if (effect.SubCategory == CustomEffectSubCategory.Hex)
                                categoryName = "🎎呪術";

                            effectName = categoryName + effectName;
                        }
                        else
                            effectName = effect.EffectStatus;

                        if (player.SessionVariables.TryGetValue("ShowExInfoStatus", out object value) && !(bool)value)
                        {

                        }
                        else
                            EffectUI[player] += $"<size={size}%><color={usecolor}><b>{effectName}[{effect.Intensity[player]}] : {duration}sec</b></color></size>\n";
                    }
                }
            }

            if (elist.Count() > 0)
            {
                foreach (var effect in elist)
                {
                    string usecolor;
                    string duration;

                    EffectType eftype = effect.GetEffectType();

                    if (!IgnoreEffect.Contains(eftype))
                    {
                        if (effect.Classification.HasFlag(StatusEffectBase.EffectClassification.Positive))
                            usecolor = positivecolor;
                        else if (effect.Classification.HasFlag(StatusEffectBase.EffectClassification.Negative))
                            usecolor = negativecolor;
                        else
                            usecolor = mixcolor;

                        duration = ((int)effect.TimeLeft).ToString();

                        if (int.TryParse(duration, out var dur) && dur > 999)
                            duration = "***";

                        EffectUI[player] += $"<size={size}%><color={usecolor}><b>{GetName(eftype)}[{effect.Intensity}] : {duration}sec</b></color></size>\n";
                    }
                }
            }
        }
        public static string GetName(EffectType effectType)
        {
            return EffectTranslation.ContainsKey(effectType) ? EffectTranslation[effectType] : effectType.ToString();
        }
    }
}
