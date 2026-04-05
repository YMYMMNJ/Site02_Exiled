using System;
using System.Collections.Generic;
using System.ComponentModel;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using MEC;

namespace Site02.API
{
    public static class RoundTimer
    {
        public static string RoundTime { get; set; } = "Round Time";
        public static string MinuteSymbol { get; set; } = "分";
        public static string SecondSymbol { get; set; } = "秒";

        internal static CoroutineHandle Coroutine = new();
        public static List<Player> WhitelistPlayers = new List<Player>();

        private static TimeSpan _oldRoundTime = Round.ElapsedTime;
        private static bool _roundTimeChanged
        {
            get
            {
                bool roundTimeChanged = _oldRoundTime != Round.ElapsedTime;
                _oldRoundTime = Round.ElapsedTime;

                return roundTimeChanged;
            }
        }


        public static string FormatTime(TimeSpan time)
        {
            if (time.Minutes < 1)
                return $"{time.Seconds}{SecondSymbol}";
            return $"{time.Minutes}{MinuteSymbol} {time.Seconds}{SecondSymbol}";
            
        }
    }
}