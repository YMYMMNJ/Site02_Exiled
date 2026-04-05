using System.Collections.Generic;
using System.Linq;

using Exiled.API.Features;
using HarmonyLib;
using InventorySystem;
using PlayerRoles;
using Site02.ConfigObjects;
using Site02.Configs;
using Site02;
using CommandSystem.Commands.RemoteAdmin.ServerEvent;
using PlayerRoles.PlayableScps.Scp079.Pinging;
using Respawning;
using static System.Net.Mime.MediaTypeNames;
using UnityEngine;

namespace Site02.Patches;

//初めてのパッチの跡地

[HarmonyPatch(typeof(DeadmanSwitch), nameof(DeadmanSwitch.InitiateProtocol))]
public class DeadmanSwitchInitiateProtocolPatch : HarmonyPatch
{
    //初めてではないパッチ
    public static bool Prefix()
    {
        if (Warhead.IsInProgress)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
