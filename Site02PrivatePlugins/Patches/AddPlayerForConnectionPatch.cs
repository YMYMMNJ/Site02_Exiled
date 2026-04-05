using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using HarmonyLib;
using LabApi.Features.Wrappers;
using Mirror;
using UnityEngine;

namespace Site02.Patches
{
    public class AddPlayerForConnectionPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(NetworkServer.AddPlayerForConnection))]
        public static bool OnAddPlayerForConnection(NetworkConnectionToClient conn, GameObject player)
        {
            return false;
        }
    }
}
