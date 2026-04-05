using System;
using System.Collections.Generic;
using CommandSystem;
using Exiled.API.Features;
using UnityEngine;
using YamlDotNet.Core;

namespace Site02.Commands.Console
{
    [CommandHandler(typeof(ClientCommandHandler))]
    public class UnStuck : ICommand, IUsageProvider
    {

        public string Command { get; } = "Unstuck";

        public string[] Aliases { get; }

        public string Description { get; } = "スタック解除用のコマンド。悪用厳禁";

        public bool SanitizeResponse => false;

        public string[] Usage { get; } = { "" };

        public Dictionary<Player, Vector3> PlayerPos = new Dictionary<Player, Vector3>();
        public Dictionary<Player, DateTime> LastUsed = new Dictionary<Player, DateTime>();

        int NextUseTime = 50;
        

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!Round.InProgress)
            {
                response = "試合が進行中でなければ使用できません。";
                return false;
            }

            Player player = Player.Get(sender);

            if (LastUsed.ContainsKey(player))
            {
                if (LastUsed[player] + TimeSpan.FromSeconds(NextUseTime) < DateTime.Now)
                {
                    if (PlayerPos[player] == player.CurrentRoom.Transform.InverseTransformPoint(player.Position))
                    {
                        player.Rotation = Quaternion.identity;

                        DiscordSender.Sender.UnStuckSender.SendUnStuckEmbedToDiscord(player);

                        LastUsed.Remove(player);
                        PlayerPos.Remove(player);

                        player.Teleport(player.CurrentRoom.Type);
                        response = $"Unstuckコマンドを使用しました!";
                        return true;
                    }
                    else
                    {
                        LastUsed.Remove(player);
                        PlayerPos.Remove(player);

                        response = $"最後にコマンドを使用した座標と現在の座標が違います。もう一度Unstuckコマンドを使用してください。";
                        return false;
                    }
                }
                else
                {
                    response = $"まだ一定時間経過していません。(残り: {Math.Round((LastUsed[player] + TimeSpan.FromSeconds(NextUseTime) - DateTime.Now).TotalSeconds)}秒)";
                    return false;
                }
            }

            PlayerPos[player] = player.CurrentRoom.Transform.InverseTransformPoint(player.Position);
            LastUsed[player] = DateTime.Now;

            response = $"Unstuckコマンドを使用しました。現在地から一歩も動かずに、{NextUseTime}秒後に再使用することで抜け出せます。";
            return true;
        }
    }
}
