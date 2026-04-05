namespace CustomRoles.Commands.Abilities;

using System;
using CommandSystem;
using CustomRoles.Roles;
using Exiled.API.Features;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.Handlers;
using PlayerRoles;
using UnityEngine;
using Player = Exiled.API.Features.Player;

[CommandHandler(typeof(RemoteAdminCommandHandler))]
public class TestCommand : ICommand
{
    public string Command { get; } = "roletest";

    public string[] Aliases { get; } = { "rtest" };

    public string Description { get; } = "thing";

    public bool SanitizeResponse => false;

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        string[] args = arguments.Array;
        if (args == null)
        {
            response = "You need arguments.";
            return false;
        }

        Player player = Player.Get(((CommandSender)sender).SenderId);
        Log.Debug(args[1]);
        if (args[1] == "npc")
            Npc.Spawn("test", RoleTypeId.ClassD, false, (Vector3?)player.Position);

        Player target = Player.Get(args[1]);

        if (target == null)
        {
            response = "Must define a target";
            return false;
        }

        switch (args[2])
        {
            case "roles":
                response = string.Empty;
                foreach (CustomRole role in target.GetCustomRoles())
                    response += $"{role.Name}\n";
                return true;
            case "scp914a":
                CustomRole.Get(typeof(SCP914A))?.AddRole(target);
                break;
            case "scp914b":
                CustomRole.Get(typeof(SCP914B))?.AddRole(target);
                break;
            case "scp008":
                CustomRole.Get(typeof(SCP008))?.AddRole(target);
                break;
            case "scp008alpha":
                CustomRole.Get(typeof(SCP008Alpha))?.AddRole(target);
                break;
            case "intruder":
                CustomRole.Get(typeof(Intruder))?.AddRole(target);
                break;
            case "chiefresercher":
                CustomRole.Get(typeof(ChiefResearcher))?.AddRole(target);
                break;            
            case "gambler":
                CustomRole.Get(typeof(Gambler))?.AddRole(target);
                break;            
            case "raider":
                CustomRole.Get(typeof(Raider))?.AddRole(target);
                break;
            case "ntfscientist":
                CustomRole.Get(typeof(NTFScientist))?.AddRole(target);
                break;
            case "NTFScout":
                CustomRole.Get(typeof(NTFScout))?.AddRole(target);
                break;
            case "NTFWatchdog":
                CustomRole.Get(typeof(NTFWatchdog))?.AddRole(target);
                break;
            case "Assassin":
                CustomRole.Get(typeof(Assassin))?.AddRole(target);
                break;
            case "SCP966":
                CustomRole.Get(typeof(SCP966))?.AddRole(target);
                break;
            case "Escapist":
                CustomRole.Get(typeof(Escapist))?.AddRole(target);
                break;
            case "FieldAgent":
                CustomRole.Get(typeof(FieldAgent))?.AddRole(target);
                break;
            case "SerpentHand":
                CustomRole.Get(typeof(SerpentHand))?.AddRole(target);
                break;
            case "Chicken":
                CustomRole.Get(typeof(Chicken))?.AddRole(target);
                break;
            case "Stubborn":
                CustomRole.Get(typeof(Stubborn))?.AddRole(target);
                break;
            case "Keeper":
                CustomRole.Get(typeof(Robust))?.AddRole(target);
                break;
            case "SCP457":
                CustomRole.Get(typeof(SCP457))?.AddRole(target);
                break;
            case "Engineer":
                CustomRole.Get(typeof(Engineer))?.AddRole(target);
                break;
            case "Cadet":
                CustomRole.Get(typeof(Cadet))?.AddRole(target);
                break;
            case "NTFMedic":
                CustomRole.Get(typeof(NTFMedic))?.AddRole(target);
                break;
            case "Outlaw":
                CustomRole.Get(typeof(Gunman))?.AddRole(target);
                break;
            case "AmmoTank":
                CustomRole.Get(typeof(AmmoTank))?.AddRole(target);
                break;
            case "Hawk":
                CustomRole.Get(typeof(Hawk))?.AddRole(target);
                break;
            case "NTFStriker":
                CustomRole.Get(typeof(NTFPointman))?.AddRole(target);
                break;
            case "NTFCaptain":
                CustomRole.Get(typeof(NTFCaptain))?.AddRole(target);
                break;
            case "Guardroid18":
                CustomRole.Get(typeof(NTFCaptain))?.AddRole(target);
                break;
            case "Guardroid17":
                CustomRole.Get(typeof(NTFCaptain))?.AddRole(target);
                break;


            case "abilityTest":
                CustomRole.Get(typeof(AbilityTest))?.AddRole(target);
                break;
        }

        response = "Done";
        return true;
    }
}