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

[CustomItem(ItemType.Painkillers)]
public class StypticAgent : Exiled.CustomItems.API.Features.CustomItem
{
    public float SaveAHP;


    public override uint Id { get; set; } = 2;
    public override string Name { get; set; } = "止血剤";

    public override string Description { get; set; } = 
        "<size=70%><alpha=#88>" +
        "一定時間、我慢 のステータス効果を得る。\n" +
        "出血状態を解除する。" +
        "</size>";
    //凝固作用のある白い粉末が入ったボトル。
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


        Timing.CallDelayed(0.1f, delegate
        {
            ev.Item.Destroy(); 
            Site02.API.Customeffect.EffectManager.ExecuteCustomEffect<Site02.Customeffect.Endurance>(ev.Player, 7, 1);
            ev.Player.DisableEffect<Hemorrhage>();
            ev.Player.DisableEffect<Bleeding>();
        });
        SaveAHP = ev.Player.ArtificialHealth;
    }

    private void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        ev.Player.ArtificialHealth = SaveAHP;

        float AddAHP = Math.Min(50,  ev.Player.MaxHealth - ev.Player.Health);

        ev.Player.Stamina -= 0.1f;
        ev.Player.AddAhp(AddAHP, 75, 50, 0.7f, 5);
        Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(ev.Player, 5, 1, Site02.Customeffect.CustomEffectType.Endurance);
    }
}