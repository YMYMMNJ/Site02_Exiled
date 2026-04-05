using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Achievements.Handlers;
using AdminToys;
using CustomItems;
using CustomItems.API;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Spawn;
using Exiled.API.Features.Toys;
using Exiled.CustomItems;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using InventorySystem.Items.Radio;
using MEC;
using PlayerRoles;
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using UnityEngine;
using YamlDotNet.Serialization;

namespace RailGun.Items.GameSystem;

[CustomItem(ItemType.SCP500)]
public class SCP106SacrificeSwitch : Exiled.CustomItems.API.Features.CustomItem
{
    
    public override uint Id { get; set; } = 20000;

    public override string Name { get; set; } = "SCP-106生贄スイッチ";

    public override string Description { get; set; } = 
        "<alpha=#88><size=70%>" +
        $"どうしてお前がこれを持っているんだ？" +
        "</size>";

    public override float Weight { get; set; } = 10f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        base.UnsubscribeEvents();
    }

    protected override void OnPickingUp(PickingUpItemEventArgs ev)
    {
        if (Check(ev.Pickup))
        {
            ev.IsAllowed = false;
            Site02.PlayerStatus.RecontTimers.Sacrifice(ev.Player);
        }
    }
}
