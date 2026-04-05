using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Enums;
using Exiled.API.Features;
using LiteNetLib;
using PlayerRoles.FirstPersonControl;
using UnityEngine;
using APIPlayer = Exiled.API.Features.Player;

namespace Site02.Extensions
{
    public static class PlayerExtension
    {
        public static bool IsCivilian(this APIPlayer player)
        {
            return player.Role.Type == PlayerRoles.RoleTypeId.ClassD || player.Role.Type == PlayerRoles.RoleTypeId.Scientist;
        }
        public static bool IsCustomRole(this APIPlayer player)
        {
            return !string.IsNullOrEmpty(player.CustomInfo);
        }
        public static bool IsCustomSCPRole(this APIPlayer player)
        {
            return !string.IsNullOrEmpty(player.CustomInfo) && player.CustomInfo.Replace(player.Nickname, string.Empty).Contains("SCP-");
        }
        public static void LookAt(this APIPlayer player, APIPlayer target)
        {
            Vector3 direction = target.Position - player.Position;
            Quaternion quat = Quaternion.LookRotation(direction, Vector3.up);
            FpcMouseLook mouseLook = ((IFpcRole)player.ReferenceHub.roleManager.CurrentRole).FpcModule.MouseLook;
            (float horizontal, float vertical) = ToClientUShorts(quat);

            float hor = horizontal;
            float ver = vertical;

            Quaternion adjustedQuat = Quaternion.Euler(0, horizontal, 0);
            player.Rotation = adjustedQuat;

            mouseLook.CurrentHorizontal = hor; mouseLook.CurrentVertical = ver;
        }
        public static (float horizontal, float vertical) ToClientUShorts(Quaternion rotation)
        {
            float fixVertical = -rotation.eulerAngles.x;

            if (fixVertical < -90f)
            {
                fixVertical += 360f;
            }
            else if (fixVertical > 270f)
            {
                fixVertical -= 360f;
            }

            float horizontal = Mathf.Clamp(rotation.eulerAngles.y, 0f, 360f);
            float vertical = Mathf.Clamp(fixVertical, -88f, 88f);

            return ((float)Math.Round(horizontal), (float)Math.Round(vertical));
        }
        public static int GetRealPlayers()
        {
            return Player.List.Where(x => !x.IsNPC).Count();
        }
    }
}
