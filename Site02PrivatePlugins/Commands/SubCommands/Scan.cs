using System;
using CommandSystem;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class Scan : ICommand, IUsageProvider
    {

        public string Command { get; } = "Scan";

        public string[] Aliases { get; }

        public string Description { get; } = "カメラスキャンを開始する。";

        public bool SanitizeResponse => false;

        public string[] Usage { get; } = { "" };

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Facility.CameraScan.Scan();
            response = $"Done!";
            return true;
        }
    }
}
