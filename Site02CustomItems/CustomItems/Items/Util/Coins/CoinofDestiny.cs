using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using MEC;
using PlayerRoles;
using UnityEngine;
using YamlDotNet.Serialization;
using static PlayerRoles.Spectating.SpectatableModuleBase;

namespace RailGun.Items;

[CustomItem(ItemType.Coin)]
public class CoinofDestiny : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 17;

    public override string Name { get; set; } = "運命のコイン";

    public override string Description { get; set; } =
        "<size=80%></size>" +
        "<alpha=#88><size=70%>" +
        "手に持っている間、致命傷をコインが受け止めてくれる。\n" +
        "効果が発動すると、コインは粉々になる。" +
        "</size>";

    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    { };

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Dying += OnDying;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Dying -= OnDying;
        base.UnsubscribeEvents();
    }

    protected override void OnAcquired(Exiled.API.Features.Player player, Exiled.API.Features.Items.Item item, bool displayMessage)
    {
        item.Scale = new Vector3(1, 2, 1);

        base.OnAcquired(player, item, displayMessage);
    }

    protected void OnDying(DyingEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        ev.IsAllowed = false;
        ev.Player.CurrentItem.Destroy();
        ev.Player.Health = 1;
        ev.Player.EnableEffect<DamageReduction>(200, 0.35f, false);
    }
}