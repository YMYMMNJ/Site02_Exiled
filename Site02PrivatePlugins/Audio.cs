using System;
using System.Collections.Generic;
using Exiled.API.Features;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace Site02
{
    public class AudioClips
    {
        private static Config config { get { return Plugin.Instance.Config; } }
        public static string DefaultAudioPath { get; set; }
        private static string AudioPath 
        { 
            get
            {
                if (Plugin.Instance == null || config == null)
                {
                    return "/home/ymymmnj/.config/EXILED/Plugins/audio/";
                }
                return config.AudioFolder;
            }
        }
        public static bool IsLoaded { get; private set; } = false;
        public static void LoadAudioClip()
        {
            Log.Info("Loading audioclips...");
            try
            {
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/Angry_Voice.ogg", "Angry_Voice");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/Regret_Voice.ogg", "Regret_Voice");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/Hurt_Voice.ogg", "Hurt_Voice");

                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/Player/Cough1.ogg", "Cough1");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/Player/Cough3.ogg", "Cough3");

                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/RandomEvents/Alarm.ogg", "Alarm");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/RandomEvents/Intro1.ogg", "Intro1");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/RandomEvents/Intro2.ogg", "Intro2");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/RandomEvents/Intro3.ogg", "Intro3");

                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/0492/ZombieShout.ogg", "ZombieShout");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/0492/ZombieBite.ogg", "ZombieBite");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/0492/ZombieVoice.ogg", "ZombieVoice");

                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/106/DoorOpenFast.ogg", "DoorOpenFast");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/106/OldmanLaugh1.ogg", "106Laugh1");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/106/OldmanLaugh2.ogg", "106Laugh2");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/106/Found.ogg", "Found");

                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/NTF/Random3.ogg", "NTFRandom3");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/NTF/Searching1.ogg", "NTFSearching1");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/NTF/Searching3.ogg", "NTFSearching3");
                AudioClipStorage.LoadClip($"{AudioPath}VoiceLines/NTF/TargetLost1.ogg", "NTFTargetLost1");

                AudioClipStorage.LoadClip($"{AudioPath}SE/457/Fire.ogg", "Fire");
                AudioClipStorage.LoadClip($"{AudioPath}SE/457/ExplosionFirework.ogg", "MiniExplosion");

                AudioClipStorage.LoadClip($"{AudioPath}SE/966/Echo1.ogg", "SCP966Echo1");
                AudioClipStorage.LoadClip($"{AudioPath}SE/966/StepSCP1.ogg", "SCPStep1");
                AudioClipStorage.LoadClip($"{AudioPath}SE/966/StepSCP2.ogg", "SCPStep2");
                AudioClipStorage.LoadClip($"{AudioPath}SE/966/StepSCP3.ogg", "SCPStep3");
                AudioClipStorage.LoadClip($"{AudioPath}SE/966/StepSCP4.ogg", "SCPStep4");

                AudioClipStorage.LoadClip($"{AudioPath}SE/Player/NTF/Step1.ogg", "NTFStep1");
                AudioClipStorage.LoadClip($"{AudioPath}SE/Player/NTF/Beep.ogg", "NTFBeep");

                AudioClipStorage.LoadClip($"{AudioPath}SE/Player/Heartbeat.ogg", "Heartbeat");
                AudioClipStorage.LoadClip($"{AudioPath}SE/Player/DBDExposed.ogg", "DBDExposed");
                AudioClipStorage.LoadClip($"{AudioPath}SE/Player/Save1.ogg", "Save1");
                AudioClipStorage.LoadClip($"{AudioPath}SE/Player/Save2.ogg", "Save2");
                AudioClipStorage.LoadClip($"{AudioPath}SE/Player/Save3.ogg", "Save3");
                AudioClipStorage.LoadClip($"{AudioPath}SE/Player/DamageTear.ogg", "TearDamage");

                AudioClipStorage.LoadClip($"{AudioPath}RecontainmentSequence/FemurBreaker.ogg", "FemurBreaker");
                AudioClipStorage.LoadClip($"{AudioPath}RecontainmentSequence/FAFB.ogg", "FAFB");
                AudioClipStorage.LoadClip($"{AudioPath}RecontainmentSequence/FAFBshort.ogg", "FAFBshort");
                AudioClipStorage.LoadClip($"{AudioPath}RecontainmentSequence/Franklin.ogg", "Franklin");
                AudioClipStorage.LoadClip($"{AudioPath}RecontainmentSequence/HIDTurret.ogg", "HIDTurret");

                AudioClipStorage.LoadClip($"{AudioPath}MTF.ogg", "MTF");
                AudioClipStorage.LoadClip($"{AudioPath}SE/Door/Button2.ogg", "Button2");
                AudioClipStorage.LoadClip($"{AudioPath}SE/EscapedSCP.ogg", "EscapedSCP");
                AudioClipStorage.LoadClip($"{AudioPath}SE/MinecraftGlassBrake.ogg", "GlassBrake");
                AudioClipStorage.LoadClip($"{AudioPath}SE/DBTBEvolution.ogg", "Evolution");
                AudioClipStorage.LoadClip($"{AudioPath}SE/ActivateNV.ogg", "ActivateNV");
                AudioClipStorage.LoadClip($"{AudioPath}SE/DeActivateNV.ogg", "DeActivateNV");
                AudioClipStorage.LoadClip($"{AudioPath}SE/pirororo.ogg", "pirororo");

                AudioClipStorage.LoadClip($"{AudioPath}Emergency/Emergency1.ogg", "Emergency1");

                IsLoaded = true;
                Log.Info("Successfully loaded!");
            }
            catch (Exception e)
            {
                Log.Error("LoadingError!");
                Log.Error($"{e}");
            }
        }
        private static void TryLoad()
        {
            if (!IsLoaded)
            {
                LoadAudioClip();
            }
        }
        public static void CreateForGameObject(GameObject gameObject, string clipname, float MinDistance = 0.5f, float MaxDistance = 15f, float vol = 1f, bool IsSpatial = true, bool loop = false)
        {
            TryLoad();
            AudioPlayer audioPlayer = AudioPlayer.CreateOrGet($"gameObject {gameObject.name}", onIntialCreation: (p) =>
            {
                p.transform.parent = gameObject.transform;

                Speaker speaker = p.GetOrAddSpeaker("GameObject", vol, IsSpatial, MinDistance, MaxDistance);

                speaker.transform.parent = gameObject.transform;

                speaker.transform.localPosition = Vector3.zero;
            });

            Speaker speaker = audioPlayer.GetOrAddSpeaker("GameObject", vol, IsSpatial, MinDistance, MaxDistance);

            speaker.MaxDistance = MaxDistance;
            audioPlayer.AddClip(clipname, vol, loop);
        }
        public static void CreateForPlayer(Player player, string clipname, float MinDistance = 12, float MaxDistance = 16f, float vol = 1f, bool IsSpatial = true, bool loop = false)
        {
            TryLoad();
            AudioPlayer audioPlayer = AudioPlayer.CreateOrGet($"Player {player.Nickname}", onIntialCreation: (p) =>
            {
                p.transform.parent = player.GameObject.transform;

                Speaker speaker = p.AddSpeaker("Player", vol, IsSpatial, MinDistance, MaxDistance);

                speaker.transform.parent = player.GameObject.transform;

                speaker.transform.localPosition = Vector3.zero;
            });

            audioPlayer.AddClip(clipname, vol, loop);
        }

        public static void CreateForPosition(Vector3 position, string clipname, float MaxDistance = 15f, float vol = 1f, bool IsSpatial = true, bool loop = false)
        {
            TryLoad();
            AudioPlayer audioPlayer = AudioPlayer.Create($"Local AudioPlayer", onIntialCreation: (p) =>
            {
                Speaker speaker = p.GetOrAddSpeaker("Local", position, vol, IsSpatial, 0.5f, MaxDistance);
            });

            audioPlayer.AddClip(clipname, vol, loop);
        }
        public static void CreateRoleOnly(RoleTypeId role, string clipname, float vol = 1f, bool loop = false)
        {
            TryLoad();
            AudioPlayer audioPlayer = AudioPlayer.CreateOrGet($"Role {role} Only AudioPlayer", condition: (hub) =>
            {
                return hub.roleManager.CurrentRole.RoleTypeId == role;
            }
            , onIntialCreation: (p) =>
            {
                Speaker speaker = p.AddSpeaker("OnlySpecificRole", vol, false, 5000, 5000);
            });

            audioPlayer.AddClip(clipname, vol, loop);
        }
        public static void CreatePlayerOnly(Player player, string clipname,  float vol = 1f, bool loop = false)
        {
            TryLoad();
            AudioPlayer audioPlayer = AudioPlayer.CreateOrGet($"Player {player.Nickname} Only AudioPlayer", condition: (hub) =>
            {
                return hub == player.ReferenceHub;
            }
            , onIntialCreation: (p) =>
            {
                Speaker speaker = p.AddSpeaker("OnlySpecificPlayer", vol, false, 5000, 5000);
            });

            audioPlayer.AddClip(clipname, vol, loop);
        }
        public static void CreateGlobal(string clipname, float vol = 1f, bool loop = false)
        {
            TryLoad();
            AudioPlayer audioPlayer = AudioPlayer.CreateOrGet($"Global AudioPlayer", onIntialCreation: (p) =>
            {
                Speaker speaker = p.AddSpeaker("Global", 1, false, 5000, 5000);
            });

            audioPlayer.AddClip(clipname, vol, loop);
        }
    }
}
