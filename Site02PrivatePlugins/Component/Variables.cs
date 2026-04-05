using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using CommandSystem.Commands.RemoteAdmin.Decontamination;
using Exiled.API.Features;
using Exiled.Loader;
using GameCore;
using MEC;
using Respawning;
using Site02.EventHandlers;

namespace Site02.Component
{
    public class Component
    {
        public static int RoundID = 0;
        public static int EscapedClassDs;
        public static int EscapedScientists;
        public static int EscapedSCPs;
        public static bool DisablerForEv { get; set; } = false;
        public static bool IsSacrificed { get; set; } = false;
        public static bool IsCalledSequence { get; set; } = false;
        public static void VarReset()
        {
            EscapedClassDs = 0;
            EscapedScientists = 0;
            EscapedSCPs = 0;

            DisablerForEv = false;
            IsSacrificed = false;
            IsCalledSequence = false;

            Info.Info.ExInfoNotice.Clear();

            _914Handler.SCP914ModLimit.Clear();

            AllClearProxSpeaker();

            KillCoroutines();
        }
        private static void KillCoroutines()
        {
            foreach(var item in EventHandler.RunningCoroutines)
            {
                Timing.KillCoroutines(item);
            }

            EventHandler.RunningCoroutines.Clear();
        }
        private static void AllClearProxSpeaker()
        {
            foreach(var item in EventHandler.ProxChatDictionary)
            {
                item.Value.Destroy();
            }
            EventHandler.ProxChatDictionary.Clear();
        }
    }
}
