using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using CentralAuth;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Core;
using Exiled.API.Features.CustomStats;
using MEC;
using Mirror;
using NetworkManagerUtils.Dummies;
using PlayerRoles;
using SCPSLAudioApi.AudioCore;
using UnityEngine;

namespace Site02.API
{
    public class NpcUtils
    {
        public class FakeConnection : NetworkConnectionToClient
        {
            private static int _idGenerator = ushort.MaxValue;
            public FakeConnection() : base(_idGenerator)
            {
            }
            public override string address { get { return "localhost"; } }

            public override void Send(ArraySegment<byte> segment, int channelId = 0)
            {
            }
            public override void Disconnect()
            {
            }
        }
        public static readonly List<Player> FakePlayers = new List<Player>();
        public static Player SpawnNPC(string name, RoleTypeId newRole, bool HideForServerList = false)
        {
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(NetworkManager.singleton.playerPrefab);
            Player npc = new Player(gameObject);

            var hub = npc.ReferenceHub;
            hub.nicknameSync.Network_myNickSync = name;
            NetworkServer.AddPlayerForConnection(new FakeConnection(), npc.GameObject);

            hub.roleManager.InitializeNewRole(newRole, RoleChangeReason.None);
            FakePlayers.Add(npc); 
            Player.Dictionary.Add(npc.GameObject, npc);
            CustomHumeShieldStat obj = new CustomHumeShieldStat
            {
                Hub = npc.ReferenceHub
            };
            hub.authManager.SyncedUserId = PlayerAuthenticationManager.DummyId;
            hub.authManager.InstanceMode = ClientInstanceMode.Dummy;

            return npc;
        }
    }
}
