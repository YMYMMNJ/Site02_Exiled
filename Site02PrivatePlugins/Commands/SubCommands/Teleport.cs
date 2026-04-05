using System;
using CommandSystem;
using System.Linq;
using Exiled.API.Features;
using Site02;
using Player = Exiled.API.Features.Player;



namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class Teleport : ICommand, IUsageProvider
    {
        public string Command { get; } = "teleport";
        public string[] Aliases { get; } = new string[] { "tp" };
        public string Description { get; } = "テレポート。";

        public string[] Usage { get; } = new string[] { "tp {x} {y} {z}" };
        public bool SanitizeResponse => false;

        private static Site02.Config config = Plugin.Instance.Config;
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!float.TryParse(arguments.At(0), out float x))
            {
                response = "無効な引数です。";
                return false;
            }

            if (!float.TryParse(arguments.At(1), out float y))
            {
                response = "無効な引数です。";
                return false;
            }

            if (!float.TryParse(arguments.At(2), out float z))
            {
                response = "無効な引数です。";
                return false;
            }

            var player = Player.Get(sender) as Player;

            player.Teleport(new UnityEngine.Vector3(x, y, z));

            response = $"TP {x}, {y}, {z}";
            return true;
        }
    }
}



