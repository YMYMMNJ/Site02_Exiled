using System;
using CommandSystem;
using System.Linq;
using Exiled.API.Features;
using Site02.Customeffect;
using Player = Exiled.API.Features.Player;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class EnableCustomEffects : ICommand, IUsageProvider
    {
        public string Command { get; } = "customeffect";
        public string[] Aliases { get; } = new string[] { "ce" };
        public string Description { get; } = "プレイヤーにカスタムエフェクトを付与する。";
        public string[] Usage { get; } = new string[] { "ce {CustomEffectId} {duration} {intensity} {PlayerID}" };
        public bool SanitizeResponse => false;

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            response = string.Empty;

            // 引数が足りない場合の処理
            if (arguments.Count < 4)
            {
                response = "Not enough arguments";
                return false;
            }

            if (!int.TryParse(arguments.At(0), out int effectId) || !float.TryParse(arguments.At(1), out float duration) ||
                !float.TryParse(arguments.At(2), out float intensity) || string.IsNullOrEmpty(arguments.At(3)))
            {
                response = "Invalid argument.";
                return false;
            }

            var target = Player.Get(arguments.At(3));

            if (target == null)
            {
                response = "Player not found.";
                return false;
            }

            Site02.Customeffect.EffectManager.ExecuteEffects(target, duration, intensity, effectId);

            response = "エフェクトを付与しました。";
            return true;
        }
    }
}