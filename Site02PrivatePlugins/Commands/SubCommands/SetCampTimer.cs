using System;
using CommandSystem;
using Exiled.API.Features;
using Site02.PlayerStatus;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class SetCampTimer : ICommand, IUsageProvider
    {
        public string Command { get; } = "SetCampTimer";

        public string[] Aliases { get; } = new string[] { "sct" }; // 初期化

        public string Description { get; } = "キャンプタイマーの時間を設定";
        public string[] Usage { get; } = new string[] { "sct [time]" };
        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 1)
            {
                response = "sct [time] [PlayerID]";
                return false;
            }

            if (!int.TryParse(arguments.At(0), out int timerValue))
            {
                response = "無効な数値です。";
                return false;
            }

            if (arguments.Count == 1)
            {
                Player Sender = Player.Get(sender);
                CampTimer.PlayerData[Sender].CampTimerCount = timerValue;
                response = $"キャンプタイマーの進行度を {timerValue} に設定しました";
                return true;
            }
            else
            {
                if (int.TryParse(arguments.At(1), out int ply))
                {
                    Player player = Player.Get(ply);

                    CampTimer.PlayerData[player].CampTimerCount = timerValue;
                    response = $"{player.Nickname} のキャンプタイマーの進行度を {timerValue} に設定しました。";
                    return true;
                }
                else
                {
                    response = $"不正な値";
                    return false;
                }
            }
        }
    }
}

