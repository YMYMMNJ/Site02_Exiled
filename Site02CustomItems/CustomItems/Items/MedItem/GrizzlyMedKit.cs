using System;
using System.Collections.Generic;
using System.ComponentModel;
using Achievements.Handlers;
using CustomItems;
using CustomItems.API;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems;
using Exiled.CustomItems.API.EventArgs;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp914;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using InventorySystem.Items.Usables;
using MEC;
using UnityEngine;
using YamlDotNet.Serialization;
using static PlayerRoles.Spectating.SpectatableModuleBase;

namespace RailGun.Items;

[CustomItem(ItemType.Medkit)]
public class GrizzlyMedKit : Exiled.CustomItems.API.Features.CustomItem
{
    public Dictionary<Exiled.API.Features.Items.Item, int> UsableAmount = new Dictionary<Exiled.API.Features.Items.Item, int>();
    public override uint Id { get; set; } = 10;

    public override string Name { get; set; } = "グリズリー応急処置キット";

    public override string Description { get; set; } = $"<size=70%>複数回使用可能な大容量の応急処置キット。</size>";
    public int usableAmount = 3;

    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    public int _914UpgradeTimes = 3;

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.UsingItem += OnUsingItem;
        Exiled.Events.Handlers.Player.ItemAdded += OnAdded;

        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.UsingItem -= OnUsingItem;
        Exiled.Events.Handlers.Player.ItemAdded -= OnAdded;
        base.UnsubscribeEvents();
    }
    protected void OnUsingItem(UsingItemEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        if (!UsableAmount.ContainsKey(ev.Item))
            UsableAmount[ev.Item] = usableAmount;

        ev.Player.EnableEffect<Slowness>(25, 3);
    }
    protected void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        if (!UsableAmount.ContainsKey(ev.Item))
            UsableAmount[ev.Item] = usableAmount;

        UsableAmount[ev.Item] -= 1;

        ev.IsAllowed = false;
        ev.Player.Heal(65);
        ev.Player.AddAhp(20, 75, 2f, 0.7f);
        ev.Player.DisableEffect<Hemorrhage>();
        ev.Player.DisableEffect<Bleeding>();

        if (UsableAmount[ev.Item] <= 0)
        {
            UsableAmount.Remove(ev.Item);
            ev.Item.Destroy();
        }
    }

    protected override void OnUpgrading(UpgradingEventArgs ev)
    {
        if (ev.KnobSetting == Scp914.Scp914KnobSetting.Fine || ev.KnobSetting == Scp914.Scp914KnobSetting.VeryFine)
        {
            ev.IsAllowed = false;
            ev.Pickup.Destroy();
            for (int i = 9; i < _914UpgradeTimes; i++)
            {
                Pickup.CreateAndSpawn(ItemType.Adrenaline, ev.Item.Position, ev.Item.Rotation, null);
            }
        }
    }
    private void OnAdded(ItemAddedEventArgs ev)
    {
        if (Check(ev.Item))
        {
            ev.Item.Scale = new Vector3(1.2f, 1.2f, 1.2f);
        }
    }
    protected override void OnDroppingItem(DroppingItemEventArgs ev)
    {
        if (Check(ev.Item))
        {
            Timing.CallDelayed(0.01f, delegate
            {
                ev.Item.Scale = new Vector3(1.2f, 1.2f, 1.2f);
            });
        }
        base.OnDroppingItem(ev);
    }
}