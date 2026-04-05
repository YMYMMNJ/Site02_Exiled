using System.Collections.Generic;
using System.Linq;

using Exiled.API.Features;
using HarmonyLib;
using InventorySystem;
using PlayerRoles;
using Site02.ConfigObjects;
using Site02.Configs;
using CommandSystem.Commands.RemoteAdmin.ServerEvent;

namespace Site02.Patches;

[HarmonyPatch(typeof(InventoryItemProvider), nameof(InventoryItemProvider.ServerGrantLoadout))]
public class ServerGrantLoadoutPatches
{
    public static EventHandler eventhandler = new EventHandler();
    private static Site02.Config config = Plugin.Instance.Config;
    public static bool ServerGrantLoadout(ReferenceHub target, PlayerRoleBase role, bool resetInventory)
    {
        var roleTypeId = role.RoleTypeId;

        if (config.StartingInventories == null || !config.StartingInventories.TryGetValue(roleTypeId, out RoleInventory startingInventories) || !Player.TryGet(target, out Player player))
            return true;

        if (resetInventory)
            player.ClearInventory();

        player.AddItem(eventhandler.StartItems(roleTypeId, player));

        if (startingInventories.Ammo != null && startingInventories.Ammo.Count > 0)
        {
            IEnumerable<StartingAmmo> startingAmmo = startingInventories.Ammo.Where(s => string.IsNullOrEmpty(s.Group) || s.Group == "none");
            if (startingAmmo.Any())
            {
                player.Ammo.Clear();
                
                foreach ((ItemType type, ushort amount, string group) in startingAmmo)
                {
                    player.Ammo.Add(type, amount);
                }
            }
        }

        return false;
    }
}
