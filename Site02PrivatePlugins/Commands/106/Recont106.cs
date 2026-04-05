using System;
using CommandSystem;
using Site02.PlayerStatus;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class Recont106 : ICommand, IUsageProvider
    {

        public string Command { get; } = "Recont106";

        public string[] Aliases { get; } = { "recont", "cont106" };

        public string Description { get; } = "SCP106の再収容を行う。";

        public string[] Usage { get; } = new string[] { "sct [time]" };
        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (RecontTimers.IsCalledSequence)
            {
                response = "既に再収容シーケンスは実行済みです。";
                return false;
            }

            RecontTimers.Recont();
            response = $"Done!";
            return true;
        }
    }
}
