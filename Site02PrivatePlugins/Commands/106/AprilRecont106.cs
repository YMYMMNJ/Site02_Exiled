using System;
using CommandSystem;
using Site02.PlayerStatus;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class AprilRecont106 : ICommand, IUsageProvider
    {

        public string Command { get; } = "AprilRecont106";

        public string[] Aliases { get; } = { "aprilrecont", "arecont", "acont106" };

        public string[] Usage { get; } = new string[] { "arecont" };
        public string Description { get; } = "エイプリルフールバージョンでSCP106の再収容を行う。";

        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            RecontTimers.AprilRecont();
            response = $"Done!";
            return true;
        }
    }
}
