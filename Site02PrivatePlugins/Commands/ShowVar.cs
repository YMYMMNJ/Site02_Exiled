using System;
using CommandSystem;
using Exiled.API.Features;
using Site02.EventHandlers;

namespace Site02.Commands
{
    [CommandHandler(typeof(ClientCommandHandler))]
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class RoundTimer : ICommand
    {
        public string Command { get; } = "showvar";
        public string Description { get; } = "キャンプタイマー等の変数表示";
        public string[] Aliases { get; } = new string[] { "var" };
        public string[] Usage { get; } = new string[] { "" };
        public bool SanitizeResponse => false;
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Player player = Player.Get(sender);

            if (Site02.API.RoundTimer.WhitelistPlayers.Contains(player))
            {
                Site02.API.RoundTimer.WhitelistPlayers.Remove(player);
                response = $"Remove";
                return true;
            }

            API.RoundTimer.WhitelistPlayers.Add(player);
            ServerHandler.ShowVar(player);
            response = $"Add";
            return true;

        }
    }
}
