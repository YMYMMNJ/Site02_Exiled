using System;
using CommandSystem;
using Exiled.API.Features;
using Site02.EventHandlers;
using YamlDotNet.Core.Tokens;


namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class SetVeryFine : ICommand, IUsageProvider
    {
        public string Command { get; } = "SetVeryFine";

        public string[] Aliases { get; } = new string[] { "svf" }; // 初期化

        public string Description { get; } = "VeryFineにかけた際に受ける効果を設定";
        public string[] Usage { get; } = new string[] { "svf [ID]" };

        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count != 1)
            {
                response = "使用法: SetVeryFine [time]";
                return false;
            }

            if (!int.TryParse(arguments.At(0), out int Value))
            {
                response = "無効な数値です。";
                return false;
            }

            _914Handler.IsUsedSetVeryFineCommand = true;
            _914Handler.randomVeryFine = Value;
            response = $"効果の値を {Value} に設定しました。";
            return true; // 正常実行を示す
        }
    }
}

