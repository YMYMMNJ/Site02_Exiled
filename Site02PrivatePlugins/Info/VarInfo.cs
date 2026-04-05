// Warning: Some assembly references could not be resolved automatically. This might lead to incorrect decompilation of some parts,
// for ex. property getter/setter access. To get optimal decompilation results, please manually add the missing references to the list of loaded assemblies.
// Site02, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// Site02.Info.VarInfo
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using Hints;
using MEC;
using Site02.API.Customeffect;
using Site02.Component;
using Site02.Customeffect;
using Site02.EventHandlers;
using Site02.Facility;
using Site02.PlayerStatus;
using Site02.RandomEvents;
using UnityEngine;

namespace Site02.Info;

public class VarInfo
{
    public static Dictionary<Player, string> BaseHint = new Dictionary<Player, string>();

    public static IEnumerator<float> DisplayRoundTime(Player player)
    {
        while (API.RoundTimer.WhitelistPlayers.Contains(player))
        {
            var sb = new StringBuilder();

            sb.AppendLine("<align=left><size=80%>")
              .AppendLine($"{API.RoundTimer.RoundTime}: {API.RoundTimer.FormatTime(Round.ElapsedTime)}")
              .AppendLine($"TPS: {Server.Tps}")
              .AppendLine($"RoundID: {Site02.Component.Component.RoundID}")
              .AppendLine($"Next Event: {RandomEventChance.NextEv}")
              .AppendLine($"Current Event: {RandomEventChance.CurrentEventID}")
              .AppendLine($"Event Command Used: {RandomEventChance.ForceEvCommand}")
              .AppendLine($"914 Very Fine Random: {_914Handler.randomVeryFine}")
              .AppendLine($"914 Fine Random: {_914Handler.randomFine}")
              .AppendLine($"106 Recont Count: {RecontTimers.GetRemainTime()}")
              .AppendLine($"Next Scan: {CameraScan.ScanCoolTime}")
              .AppendLine($"Escaped D-Class/Scientists: {Site02.Component.Component.EscapedClassDs} / {Component.Component.EscapedScientists}")
              .AppendLine($"Disable for Event: {Site02.Component.Component.DisablerForEv}");

            if (player.IsAlive)
            {
                AppendPlayerData(sb, player, "-- Player --");
            }
            else if (player.Role is SpectatorRole spectatorRole && spectatorRole.SpectatedPlayer is Player spectating)
            {
                AppendPlayerData(sb, spectating, "-- CurrentSpectatingPlayer --");
            }

            player.ShowHint(sb.ToString(), 2);
            yield return Timing.WaitForSeconds(0.1f);
        }
    }

    private static void AppendPlayerData(StringBuilder sb, Player target, string header)
    {
        if (target.Role.Is(out FpcRole role))
        {
            string localPos = "N/A";
            string camptimer = "N/A";
            string curRoom = "N/A";
            RoomType roomType = target.CurrentRoom?.Type ?? RoomType.Unknown;

            if (roomType != RoomType.Unknown)
            {
                Vector3 relativePos = target.CurrentRoom.Transform.InverseTransformPoint(target.Position) - new Vector3(0, 0.96f, 0);
                localPos = relativePos.ToString();
                curRoom = target.CurrentRoom.Type.ToString();
            }
            if (CampTimer.PlayerData.ContainsKey(target))
            {
                camptimer = CampTimer.PlayerData[target].CampTimerCount.ToString();
            }

            sb.AppendLine(header)
              .AppendLine($"CurRoom: {curRoom}")
              .AppendLine($"LocalPos: {localPos}")
              .AppendLine($"WorldPos: {target.Position}")
              .AppendLine($"Camp Timer: {camptimer}")
              .AppendLine($"MovementSpeed: {role.MovementSpeed} m/s");

            if (!target.IsNPC)
            {
                sb.AppendLine($"PING: {target.Ping} ms");
            }
            if (target.IsAffectingCustomEffect<Infection008>())
            {
                sb.AppendLine($"InfectSCP-008: {Infection008.Infect[target]}");
            }
        }
    }
}

