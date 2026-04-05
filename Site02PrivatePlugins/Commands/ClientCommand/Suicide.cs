using System;
using System.Collections.Generic;
using CommandSystem;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Interfaces;
using Site02.EventHandlers;
using UnityEngine;
using YamlDotNet.Core;

namespace Site02.Commands.Console
{
    [CommandHandler(typeof(ClientCommandHandler))]
    public class Suicide : ICommand, IUsageProvider
    {
        private const string V = "";

        public string Command { get; } = "Suicide";

        public string[] Aliases { get; }

        public string Description { get; } = "";

        public bool SanitizeResponse => false;

        public string[] Usage { get; } = { "" };

     

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!Round.InProgress)
            {
                response = "試合が進行中でなければ使用できません。";
                return false;
            }

            Player player = Player.Get(sender);

            var item = player.CurrentItem;
            if (item != null)
            {
                if (player.IsHuman && item.IsWeapon)
                {
                    player.PlayGunSound(player.CurrentItem.Type, 1);
                    item.Is(out Firearm firearm);

                    if (firearm.MagazineAmmo != 0)
                    {
                        firearm.MagazineAmmo -= 1;
                    }
                    else
                    {
                        response = "弾薬が入っていない。";
                        return false;
                    }
                }
                else
                {
                    response = "銃器を手に持っていない。";
                    return false;

                }
            }
            else
            {
                response = "銃器を手に持っていない。";
                return false;

            }

            player.PlaceBlood(player.Position);
            player.Kill("自殺");

            response = $"Suicideコマンドを使用しました。";
            return true;
        }
    }
}
