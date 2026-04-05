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

namespace RailGun.Items;

[CustomItem(ItemType.Medkit)]
public class ArmorPlateKit : Exiled.CustomItems.API.Features.CustomItem
{
    
    public override uint Id { get; set; } = 9;

    public override string Name { get; set; } = "アーマープレート交換用キット";

    public override string Description { get; set; } = 
        "<alpha=#88><size=70%>" +
        $"使用後、{EfficacyPercent}%のダメージを吸収するAHPを{AhpAmount}付与される。\n" +
        "</size>";

    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    public static float AhpAmount = 30f;
    public static float Efficacy = 0.2f;

    [YamlIgnore]
    public static float EfficacyPercent = Efficacy * 100;
    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsingItemCompleted;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsingItemCompleted;
        base.UnsubscribeEvents();
    }
    protected void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (!((Exiled.CustomItems.API.Features.CustomItem)this).Check(ev.Item))
        {
            return;
        }

        ev.IsAllowed = false;
        float SaveHP = ev.Player.Health;

        if (ev.Player.ArtificialHealth < AhpAmount)
        {

            ev.Item.Destroy();
            ev.Player.AddAhp(AhpAmount, +AhpAmount, 0, Efficacy);
            Timing.CallDelayed(0.01f, delegate
            {
                ev.Player.Health = SaveHP;
            });
        }
    }
}   