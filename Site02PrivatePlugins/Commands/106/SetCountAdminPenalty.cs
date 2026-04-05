using System;
using CommandSystem;
using Exiled.API.Features;
using Site02.PlayerStatus;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class SetCountAdminPenalty : ICommand, IUsageProvider
    {
        public string Command { get; } = "SetAdminCountPenalty";

        public string[] Aliases { get; } = new string[] { "acp" }; // 初期化

        public string Description { get; } = "SCP-106のカウント加速量を設定";

        public string[] Usage { get; } = new string[] { "acp [amount]" };
        public bool SanitizeResponse => false;
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Player player = Player.Get(sender);

            if (arguments.Count != 1)
            {
                response = "acp [amount]";
                return false;
            }

            if (!float.TryParse(arguments.At(0), out float timerValue))
            {
                response = "無効な数値です。";
                return false;
            }

            RecontTimers.AdminCommand = timerValue * 0.1f;
            response = $"加速量を {timerValue} に設定しました。";
            return true; // 正常実行を示す
        }
    }
}

