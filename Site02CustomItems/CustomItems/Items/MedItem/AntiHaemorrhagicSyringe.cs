using System;
using System.Collections.Generic;
using System.ComponentModel;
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

[CustomItem(ItemType.Adrenaline)]
public class AntiHaemorrhagicSyringe : Exiled.CustomItems.API.Features.CustomItem
{
    public float SaveAHP = 0;
    public float SaveStamina = 0;

    public override uint Id { get; set; } = 1;

    [YamlIgnore]
    public override string Name { get; set; } = "止血用注射器";

    public override string Description { get; set; } = "<size=70%><alpha=#88>" +
        "失ったHP量に応じてAHPが5秒間付与される。最大25AHPまで\n" +
        "12秒後にHPを75回復する。\n" +
        "出血状態を解除する。" +
        "</size>";
    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItem += OnUsing;
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsingItemCompleted;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItem -= OnUsing;
        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsingItemCompleted;
        base.UnsubscribeEvents();
    }

    private void OnUsing(UsingItemEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        Timing.CallDelayed(0.6f, delegate
        {
            float AddAHP = Math.Min(25, ev.Player.MaxHealth - ev.Player.Health);
            ev.Player.AddAhp(AddAHP, AddAHP + 75, 50, 0.7f, 6);
            ev.Item.Destroy();

            Timing.CallDelayed(12f, delegate
            {
                ev.Player.DisableEffect<Hemorrhage>();
                ev.Player.DisableEffect<Bleeding>();
                ev.Player.Heal(75);
            });
        });
        SaveAHP = ev.Player.ArtificialHealth;
        SaveStamina = ev.Player.Stamina;
    }

    private void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        ev.Player.DisableEffect<Invigorated>();
        ev.Player.ArtificialHealth = SaveAHP;
        ev.Player.Stamina = SaveStamina;

    }
}