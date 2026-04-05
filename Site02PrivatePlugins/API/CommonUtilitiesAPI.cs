using System;
using System.Collections.Generic;
using System.ComponentModel;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using MEC;

namespace Site02.API
{
    using System.Collections.Generic;

    using Exiled.API.Features;
    using PlayerRoles;
    using Site02.Commands.SubCommands;
    using Site02.PlayerStatus;

    public static class CommonUtil
    {
        public static List<ItemType> GetStartItems(RoleTypeId role) => Plugin.Instance.eventHandler.StartItems(role);

        public static List<ItemType> GetStartItems(RoleTypeId role, Player player) => Plugin.Instance.eventHandler.StartItems(role, player);
    }
}