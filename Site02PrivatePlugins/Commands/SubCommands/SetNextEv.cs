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
    public class SetNextEv : ICommand, IUsageProvider
    {
        public string Command { get; } = "setnextevent";
        public string[] Aliases { get; } = new string[] { "ev" };
        public string Description { get; } = "ランダムイベントを発生させる。";

        public string[] Usage { get; } = new string[] { "ev {EventId}" };
        public bool SanitizeResponse => false;

        private static Site02.Config config = Plugin.Instance.Config;
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            response = string.Empty;

            // 引数が足りない場合の処理
            if (arguments.Count < 1)
            {
                response = "ev {イベントId}";
                return false;
            }

            if (!int.TryParse(arguments.At(0), out int eventid))
            {
                response = "無効な引数です。";
                return false;
            }

            NextEv = eventid;

            string evname = GetEvName(eventid);

            if (Round.IsLobby)
                EvName = evname;

            ForceEvCommand = true;
            response = $"ID {eventid} | NAME [{evname}] Ready!";
            return true;
        }
    }
}



