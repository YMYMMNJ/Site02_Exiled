using System;
using System.Collections.Generic;
using Exiled.API.Features;
using MEC;
using Player = Exiled.API.Features.Player ;

namespace Site02.Customeffect
{
    public interface ICustomEffect
    {
        public int EffectID { get; }
        public List<CoroutineHandle> CustomEffectsCoroutines { get; }
        public Dictionary<Player, DateTime> AffectList { get; }
        public Dictionary<Player, float> Intensity { get; }
        public CustomEffectCategory Category { get; }
        public CustomEffectSubCategory SubCategory { get; }
        public string EffectStatus { get; set; }
        public void Execute(Player player, double duration, float intensity);

    }
    public enum CustomEffectSubCategory
    {
        None = 0,
        Hide = 1,
        Infection = 2,
        Parasitic = 4,
        Hex = 5,
    }
    public enum CustomEffectCategory
    {
        Positive = 1,
        Negative = 2,
        Mix = 3,
    }
}
