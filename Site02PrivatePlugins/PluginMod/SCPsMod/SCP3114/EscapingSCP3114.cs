using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features.Roles;
using Exiled.Events.EventArgs.Player;
using MEC;
using PlayerRoles;
using Site02.Info;
using UnityEngine;

namespace Site02.PluginMod.SCPsMod.SCP3114
{
    public class EscapingSCP3114
    {
        private static RoleTypeId NewDisguiseRole;
        private const float NewDuration = 120;
        private static Vector3 NewPosition;
        private static readonly Vector3 CISpawnPoint = new Vector3(6.34f, 292, -38.8f);
        private static readonly Vector3 NTFSpawnPoint = new Vector3(127.75f, 296, -45.2f);
        
        public static void DealEscapingSCP3114(EscapingEventArgs ev, Scp3114Role scp3114)
        {
            ev.Player.RemoveHandcuffs();
            
            if (scp3114.StolenRole == RoleTypeId.ClassD)
            {
                NewDisguiseRole = RoleTypeId.NtfPrivate;
                NewPosition = NTFSpawnPoint;
            }
            else
            {
                NewDisguiseRole = RoleTypeId.ChaosConscript;
                NewPosition = CISpawnPoint;
            }

            scp3114.DisguiseStatus = PlayerRoles.PlayableScps.Scp3114.Scp3114Identity.DisguiseStatus.None;
            ev.Player.Position = new Vector3(0, 1000, 0);
            
            Timing.CallDelayed(0.75f, delegate
            {
                scp3114.StolenRole = NewDisguiseRole;
                scp3114.DisguiseStatus = PlayerRoles.PlayableScps.Scp3114.Scp3114Identity.DisguiseStatus.Active;

                ev.Player.Position = NewPosition;
                ev.Player.DropItems();
                ev.Player.GrantLoadout(NewDisguiseRole);
                ev.Player.ShowNotice("<color=yellow><size=75%>あなたは監視の目を掻い潜り、見事施設に舞い戻った。</size></color>", 10);
            });
        }
    }
}
