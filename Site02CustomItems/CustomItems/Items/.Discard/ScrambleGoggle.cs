using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Achievements.Handlers;
using CustomItems;
using CustomItems.API;
using CustomPlayerEffects;
using CustomRoles.Roles;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using InventorySystem.Items.Radio;
using MEC;
using PlayerRoles;
using Site02.PlayerStatus;
using UnityEngine;
using YamlDotNet.Serialization;

namespace RailGun.Items.GameSystem;

[CustomItem(ItemType.SCP1344)]
public class ScrambleGoggle : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 90021;

    public override string Name { get; set; } = "スクランブルゴーグル";
    
    public override string Description { get; set; } =
        "SCP-096の顔が人間の目に到達する前に視認できないように映像にスクランブルを掛ける目的で製作された。\n" +
        "<alpha=#88><size=70%>" +
        "" +
        "</size>";

    public override float Weight { get; set; } = 2f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    { };

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.DroppingItem += OnDropping;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.DroppingItem -= OnDropping;
        base.UnsubscribeEvents();
    }

    public List<Exiled.API.Features.Player> UserList = new List<Exiled.API.Features.Player>();

    private void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        ev.IsAllowed = false;
    }

    protected override void OnDropping(DroppingItemEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        if (UserList.Contains(ev.Player))
        {
            ev.IsAllowed = false;
        }
    }
}