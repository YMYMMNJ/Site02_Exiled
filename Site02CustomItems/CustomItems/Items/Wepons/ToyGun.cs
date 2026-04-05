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
using InventorySystem.Items.Firearms.Attachments;
using InventorySystem.Items.Usables.Scp244.Hypothermia;
using PlayerRoles;
using YamlDotNet.Serialization;

/// <inheritdoc />
[CustomItem(ItemType.GunCOM15)]
public class Toygun : CustomWeapon
{
    /// <inheritdoc/>
    public override uint Id { get; set; } = 8;

    /// <inheritdoc/>
    public override string Name { get; set; } = "オモチャの銃";

    /// <inheritdoc/>
    public override string Description { get; set; } = "空気の力でプラスチック弾を発射する素晴らしい銃。";

    /// <inheritdoc/>
    public override float Weight { get; set; } = 0.25f;

    /// <inheritdoc/>
    public override byte ClipSize { get; set; } = byte.MaxValue;

    /// <inheritdoc/>
    public override bool ShouldMessageOnGban { get; } = true;

    /// <inheritdoc/>
    public override float Damage { get; set; }
    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    { };

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UnloadingWeapon += OnUnload;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UnloadingWeapon -= OnUnload;
        base.UnsubscribeEvents();
    }

    /// <inheritdoc/>
    public override AttachmentName[] Attachments { get; set; } = new[]
    {
            AttachmentName.SoundSuppressor,
            AttachmentName.None,
    };

    /// <inheritdoc/>
    [Description("The amount of extra damage this weapon does, as a multiplier.")]
    //レールガンの与ダメ

    protected void OnUnload(UnloadingWeaponEventArgs ev)
    {
        if (((CustomItem)this).Check(ev.Player.CurrentItem))
        {
            ev.IsAllowed = false;
        }
    }
    protected override void OnReloading(ReloadingWeaponEventArgs ev)
    {

        if (((CustomItem)this).Check(ev.Player.CurrentItem))
        {
            ev.IsAllowed = false;
        }

    }
    protected override void OnHurting(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null || ev.Attacker?.Role is null)
            return;

        if (!Check(ev.Attacker.CurrentItem))
            return;

        ev.Amount = 0;
        ev.Attacker.ShowHitMarker(0.5f);
        ev.Player.Hurt(ev.Attacker, ev.Player.MaxHealth * 0.00075f, DamageType.Custom, new(string.Empty), deathText: "辺りにBB弾が散らばっている。");
    }
}