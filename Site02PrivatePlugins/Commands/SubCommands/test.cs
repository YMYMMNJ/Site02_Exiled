using System;
using CommandSystem;
using System.Linq;
using Exiled.API.Features;
using Site02.Customeffect;
using Player = Exiled.API.Features.Player;
using Site02.RandomEvents;
using Site02.EventHandlers.ActiveSkills.ALT;
using Site02.EventHandlers.ActiveSkills;
using LabApi.Features.Wrappers;
using Exiled.CustomItems.API.Features;
using Exiled.API.Features.Pickups;
using UnityEngine;
using PlayerRoles.FirstPersonControl;
using Site02.API;
using Room = Exiled.API.Features.Room;
using Exiled.API.Enums;
using Site02.EventHandlers.ActiveSkills.C;
using Site02.EventHandlers.ActiveSkills.Shift;
using CustomPlayerEffects;
using InventorySystem.Items.Firearms.Attachments;

namespace Site02.Commands.SubCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class test : ICommand, IUsageProvider
    {
        public string Command { get; } = "test";
        public string[] Aliases { get; } = new string[] { "test" };
        public string Description { get; } = "aaa";
        public string[] Usage { get; } = new string[] { "test" };
        public bool SanitizeResponse => false;

        private AttachmentName[] attachments =
        {
                AttachmentName.FlashHider,
                AttachmentName.NightVisionSight,
                AttachmentName.LowcapMagAP,
                AttachmentName.RecoilReducingStock,
                AttachmentName.HeavyStock,
                AttachmentName.RifleBody,
                AttachmentName.ExtendedBarrel,
                AttachmentName.Foregrip,
        };

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Player Sender = Player.Get(sender) as Player;
            /*
            foreach(var player in Player.List)
            {
                MovieEffects.StartMovieAndSceneChange(player, new Vector3(0, 401.9f, 5), "EZCollapse", new Vector3(0, 400, 0));
                MovieEffects.CameraMove(player, new Vector3(0, 400, -10f), 0.6, new Vector3(0, 400, -10));
                MovieEffects.EndMovieScene(player, 6, "EZCollapse");
            }
            */
            /*
            if (float.TryParse(arguments.At(0), out float spd))
            {
                Active0492Shift.MoveSpeed = spd;
                Active0492Shift.CoolDown(0, Sender);
            }
            */

            var LabPlayer = LabApi.Features.Wrappers.Player.Get(Sender.GameObject);

            if (LabPlayer.CurrentItem is FirearmItem arm)
            {
                uint code = arm.GetCodeFromAttachmentNamesRaw(attachments);
                arm.AttachmentsCode = code;
            }

            Sender.DisableEffect<InsufficientLighting>();

            response = "done";          

            return true;
        }
    }
}