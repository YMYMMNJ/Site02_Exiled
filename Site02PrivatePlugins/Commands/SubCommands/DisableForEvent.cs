using System;
using CommandSystem;
using System.Linq;
using Exiled.API.Features;
using Site02.Customeffect;
using Player = Exiled.API.Features.Player;
using Site02.RandomEvents;
using Site02.EventHandlers.ActiveSkills.ALT;
using Site02.EventHandlers.ActiveSkills;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class DisableForEvent : ICommand, IUsageProvider
    {
        public string Command { get; } = "DisableForEvent";
        public string[] Aliases { get; } = new string[] { "dfe" };
        public string Description { get; } = "一部行動を制限させるようにする。";
        public string[] Usage { get; } = new string[] { "" };
        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (Component.Component.DisablerForEv)
            {
                Component.Component.DisablerForEv = false;
            }
            else
            {
                Component.Component.DisablerForEv = true;
            }

            response = $"{Component.Component.DisablerForEv}";
            return true;
        }
    }
}