using System;
using CommandSystem;
using Exiled.API.Features;
using Site02.PlayerStatus;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class SetRecontTimer : ICommand, IUsageProvider
    {
        public string Command { get; } = "SetRecontTimer";

        public string[] Aliases { get; } = new string[] { "srt" }; // 初期化

        public string Description { get; } = "SCP-106が再収容されるまでの時間を設定";
        public string[] Usage { get; } = { "srt [Value]" };
        public bool SanitizeResponse => false;
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Player player = Player.Get(sender);

            if (arguments.Count != 1)
            {                       
                response = "使用法: SetCampTimer [time]";
                return false;
            }

            if (!int.TryParse(arguments.At(0), out int timerValue))
            {
                response = "無効な数値です。";
                return false;
            }

            RecontTimers.RemainRecontTime = DateTime.Now + TimeSpan.FromSeconds(timerValue);
            response = $"再収用までの時間を {timerValue} に設定しました。";
            return true; // 正常実行を示す
        }
    }
}

