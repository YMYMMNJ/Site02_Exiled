using System;
using CommandSystem;
using System.Linq;
using Exiled.API.Features;
using Site02;
using Player = Exiled.API.Features.Player;
using static Site02.RandomEvents.RandomEventChance;


namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    [CommandHandler(typeof(GameConsoleCommandHandler))]
    public class ForcesStartEv : ICommand, IUsageProvider
    {
        public string Command { get; } = "forcestartevent";
        public string[] Aliases { get; } = new string[] { "forceev", "fev" };
        public string Description { get; } = "要求人数に満たなくてもイベントを開始させる。";

        public string[] Usage { get; } = new string[] { "fev" };
        public bool SanitizeResponse => false;

        private static Site02.Config config = Plugin.Instance.Config;
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (ForceStartEvCommand)
            {
                ForceStartEvCommand = false;
            }
            else
            {
                ForceStartEvCommand = true;
            }

            response = $"ForceStartEvent: {ForceStartEvCommand}";
            return true;
        }
    }
}



