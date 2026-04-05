// -----------------------------------------------------------------------
// <copyright file="SniperRifle.cs" company="Joker119">
// Copyright (c) Joker119. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace CustomItems.Items;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Cassie;
using Exiled.Events.EventArgs.Player;
using InventorySystem.Items.Usables.Scp244.Hypothermia;
using PlayerRoles;
using YamlDotNet.Serialization;

/// <inheritdoc />
[CustomItem(ItemType.ParticleDisruptor)]
public class RailGuns : CustomWeapon
{
    /// <inheritdoc/>
    public override uint Id { get; set; } = 0;

    /// <inheritdoc/>
    public override string Name { get; set; } = "3-X Molecular Disruptor<size=70%>(分子破壊装置)</size>";

    /// <inheritdoc/>
    public override string Description { get; set; } = "20██12/29に発生した事案の際に回収された異常な兵器。";

    /// <inheritdoc/>
    public override float Weight { get; set; } = 8f;

    /// <inheritdoc/>
    public override byte ClipSize { get; set; } = 1;

    /// <inheritdoc/>
    public override bool ShouldMessageOnGban { get; } = true;

    /// <inheritdoc/>
    public override float Damage { get; set; }
    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    { };

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        Exiled.Events.Handlers.Player.Shot += OnShot;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        Exiled.Events.Handlers.Player.Shot -= OnShot;
        base.UnsubscribeEvents();
    }

    [Description("The amount of extra damage this weapon does, as a multiplier.")]
    //レールガンの与ダメ
    protected override void OnShot(ShotEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        ev.Player.EnableEffect<Concussed>(1, 10, false);
        ev.Player.EnableEffect<Blindness>(1, 3, false);
        ev.Player.EnableEffect<Slowness>(40, 10, false);
        ev.Player.EnableEffect<Deafened>(1, 10, false);
        ev.Player.EnableEffect<Burned>(1, 25, false);
        ev.Player.EnableEffect<Hypothermia>(37, 10, false);
        ev.Player.Hurt(ev.Player.Health * 0.3f);

        ev.Player.EnableEffect<Concussed>(1, 10, false);
        ev.Player.EnableEffect<Blindness>(1, 3, false);
        ev.Player.EnableEffect<Disabled>(1, 20, false);
        ev.Player.EnableEffect<Deafened>(1, 16, false);
    }
    protected override void OnHurting(HurtingEventArgs ev)
    {

        if (ev.Player?.Role is null || ev.Attacker?.Role is null)
            return;

        if (!Check(ev.Attacker.CurrentItem))
            return;

        if (ev.Player.Role.Type == RoleTypeId.Scp096)
        {
            ev.Amount = ev.Player.HumeShield + ev.Player.ArtificialHealth + ev.Player.Health * 0.45f;
        }
        else if (ev.Player.Role.Type == RoleTypeId.Scp173)
        {
            ev.Amount = ev.Player.HumeShield + ev.Player.ArtificialHealth + ev.Player.Health * 0.35f;
        }
        else if (ev.Player.Role.Side == Side.Scp)
        {
            ev.Amount = ev.Player.HumeShield + ev.Player.ArtificialHealth + ev.Player.Health * 0.7f;
        }

    }
}