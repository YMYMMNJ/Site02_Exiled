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
using Exiled.API.Features.Spawn;
using Exiled.CustomItems;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using InventorySystem.Items.Radio;
using MEC;
using PlayerRoles;
using PlayerRoles.Spectating;
using Site02.Info;
using Site02.PlayerStatus;
using UnityEngine;
using YamlDotNet.Serialization;

namespace RailGun.Items.GameSystem;

[CustomItem(ItemType.Coin)]
public class AccessDenied : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 20002;

    public override string Name { get; set; } = "アクセス不許可";

    public override string Description { get; set; } =
        "<alpha=#88><size=70%>" +
        $"どうしてお前がこれを持っているんだ？" +
        "</size>";

    public override float Weight { get; set; } = 0f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    { };

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        base.UnsubscribeEvents();
    }

    string FailMessage { get; set; }

    protected override void OnPickingUp(PickingUpItemEventArgs ev)
    {
        if (!Check(ev.Pickup))
            return;

        FailMessage = "ACCESS DENIED";
        ev.Player.ShowHint($"<color=red><size=90%><b>{FailMessage}</b></size></color>");
        Site02.AudioClips.CreateForPosition(ev.Pickup.Position, "Button2", 4);

        ev.IsAllowed = false;
    }
}