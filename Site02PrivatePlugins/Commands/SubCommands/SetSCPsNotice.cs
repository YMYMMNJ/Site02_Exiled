using System;
using CommandSystem;
using Exiled.API.Features;
using Site02.Info;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class SetSCPsNotice : ICommand, IUsageProvider
    {
        public string Command { get; } = "SetSCPsNotice";

        public string[] Aliases { get; } = new string[] { "ssn" }; // 初期化

        public string Description { get; } = "SCPsNoticeの設定";
        public string[] Usage { get; } = new string[] { "ssn [info] [duration] [PlayerID (default is null)]" };
        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {

            if (string.IsNullOrEmpty(arguments.At(0)))
            {
                response = "内容が無いよう（ｗ）";
                return false;
            }

            if (!int.TryParse(arguments.At(1), out int timerValue))
            {
                response = "無効な数値です。";
                return false;
            }
            
            if (string.IsNullOrEmpty(arguments.At(2)))
            {
                Info.Info.ShowNotice(arguments.At(0), timerValue);
            }
            else
            {
                var target = Player.Get(arguments.At(2));
                if (target == null)
                {
                    response = "Player not found.";
                    return false;
                }

                target.ShowNotice(arguments.At(0), timerValue);
            }

            response = $"done!";
            return true; // 正常実行を示す
        }
    }
}

