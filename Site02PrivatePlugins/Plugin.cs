
//
//                       _oo0oo_
//                      o8888888o
//                      88" . "88
//                      (| -_- |)
//                      0\  =  /0
//                    ___/`---'\___
//                  .' \\|     |// '.
//                 / \\|||  :  |||// \
//                / _||||| -:- |||||- \
//               |   | \\\  -  /// |   |
//               | \_|  ''\---/''  |_/ |
//               \  .-\__  '-'  ___/-. /
//             ___'. .'  /--.--\  `. .'___
//          ."" '<  `.___\_<|>_/___.' >' "".
//         | | :  `- \`.;`\ _ /`;.`/ - ` : | |
//         \  \ `_.   \_ __\ /__ _/   .-` /  /
//     =====`-.____`.___ \_____/___.-`___.-'=====
//                       `=---='
//
//
//     ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
//
//               ò≈ëcï€óC         âiùŸBUG
//
//
//

using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Reflection;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.CustomRoles.Events;
using Exiled.Events.Commands.Reload;
using Exiled.Loader;
using HarmonyLib;
using hayabusaplugin.UDP;
using MEC;
using Mirror;
using Newtonsoft.Json;
using PlayerRoles;
using SCPSLAudioApi;
using Site02.ConfigObjects;
using Site02.Configs;
using Site02.EventHandlers;
using Site02.PlayerStatus;
using UnityEngine;
using static Site02.PlayData.PlayData;
using Server = Exiled.Events.Handlers.Server;

namespace Site02;

public class Plugin : Plugin<global::Site02.Config>
{
    public override string Name => "Site02PrivatePlugin";
    public override string Author => "YMYMMNJ";
    public override Version Version => new Version(4, 0, 0);
    public static Plugin Instance;
    public int RandomInt { get { return UnityEngine.Random.Range(1, 101); } }
    public float Randomfloat { get { return UnityEngine.Random.Range(0f, 100f); } }
    public System.Random Rng = new();
    // DiscordStats
    private object discordSender;
    //

    internal Harmony harmony;
    public readonly string AudioPath = Path.Combine(Paths.Plugins, "audio");
    public EventHandler eventHandler { get; set; } = null;
    public _914Handler _914handler { get; set; } = null;
    public CampTimer campTimer { get; set; } = null;
    public ServerHandler roundEvents { get; set; } = null;

    private int patchCounter;
    private UDP _udp;
    public static bool IsEnabled 
    {
        get 
        {
            return Plugin.Instance != null;
        }
    }
    public override void OnEnabled()
    {
        if (Config.Debug)
            DebugConfig();

        Instance = this;
        eventHandler = new EventHandler();
        _914handler = new _914Handler();
        campTimer = new CampTimer();
        roundEvents = new ServerHandler();

        Site02.AudioClips.LoadAudioClip();

        Startup.SetupDependencies();

        //Audio
        try
        {
            Patches.HintPatcher.Patch();

            Startup.SetupDependencies();
        }
        catch (Exception e)
        {
            Log.Error($"Error loading plugin: {e}");
        }

        MakeJson();

        /*
        // Create an instance of DiscordStats
        _stats = new Site02.ServerStats.DiscordStats(this, config);

        _stats.Start();
        */

        _udp = new UDP();
        _udp.ProcessJsonAsync();

        base.OnEnabled();
    }

    public override void OnDisabled()
    {
        eventHandler = null;
        _914handler = null;
        Instance = null;
        campTimer = null;
        roundEvents = null;

        base.OnDisabled();
    }
    public void DebugConfig()
    {
        Log.Debug("DebugEnable");

        if (Config.StartingInventories != null)
        {
            Log.Debug($"{Config.StartingInventories.Count}");
            foreach (KeyValuePair<RoleTypeId, RoleInventory> inv in Config.StartingInventories)
            {
                for (int i = 0; i < inv.Value.UsedSlots; i++)
                {
                    foreach (ItemChance chance in inv.Value[i])
                    {
                        Log.Debug($"Inventory Config: {inv.Key} - Slot{i + 1}: {chance.ItemName} ({chance.Chance})");
                    }
                }

                foreach ((ItemType type, ushort amount, string group) in inv.Value.Ammo)
                {
                    Log.Debug($"Ammo Config: {inv.Key} - {type} {amount} ({group})");
                }
            }
        }
    }
    public static PlayData.PlayData.PlayerData LoadFromSharedJson(string steamId)
    {
        string ConfigFolder = Path.Combine(Paths.Configs, "DiscordBot");

        if (!Directory.Exists(ConfigFolder))
            Directory.CreateDirectory(ConfigFolder);

        string sharedJsonFilePath = Path.Combine(ConfigFolder, "PlayerData.json");

        if (File.Exists(sharedJsonFilePath))
        {
            string jsonData = File.ReadAllText(sharedJsonFilePath);
            Dictionary<string, PlayerData> allPlayerData = JsonConvert.DeserializeObject<Dictionary<string, PlayerData>>(jsonData);
            if (allPlayerData.TryGetValue(steamId, out PlayerData playerData))
            {
                return playerData;
            }
        }
        return null;
    }
    private void MakeJson()
    {
        string ConfigFolder = Path.Combine(Paths.Configs, "DiscordBot");

        if (!Directory.Exists(ConfigFolder))
            Directory.CreateDirectory(ConfigFolder);

        string sharedJsonFilePath = Path.Combine(ConfigFolder, "PlayerData.json");
    }
}
