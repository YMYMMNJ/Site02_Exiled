using System;
using CommandSystem;
using System.Linq;
using Exiled.API.Features;
using Site02.Customeffect;
using Player = Exiled.API.Features.Player;
using Site02.RandomEvents;
using Site02.EventHandlers.ActiveSkills.ALT;
using Site02.EventHandlers.ActiveSkills;
using LabApi.Features.Wrappers;
using Exiled.CustomItems.API.Features;
using Exiled.API.Features.Pickups;
using UnityEngine;
using PlayerRoles.FirstPersonControl;
using Site02.API;
using Room = Exiled.API.Features.Room;
using Exiled.API.Enums;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    [CommandHandler(typeof(GameConsoleCommandHandler))]
    public class ReserveSoftRestart : ICommand, IUsageProvider
    {
        public string Command { get; } = "reservesoftrestart";
        public string[] Aliases { get; } = new string[] { "rsr" };
        public string Description { get; } = "ラウンド終了時、SoftRestartを実行する";
        public string[] Usage { get; } = new string[] { "rsr" };
        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            ServerHandler.rsr = !ServerHandler.rsr;

            response = "Done: " + ServerHandler.rsr;
            return true;
        }
    }
}