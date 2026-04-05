using System;
using CommandSystem;
using Site02.PlayerStatus;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class OverTime : ICommand, IUsageProvider
    {
        public string[] Usage { get; } = { "" };
        public string Command { get; } = "OverTime";

        public string[] Aliases { get; }

        public string Description { get; } = "106のオーバータイムを発動させる。";

        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            RecontTimers.OverTime();
            response = $"Done!";
            return true;
        }
    }
}
