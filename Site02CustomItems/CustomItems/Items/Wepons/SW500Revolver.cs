using System.Collections.Generic;
using System.ComponentModel;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using UnityEngine;
using YamlDotNet.Serialization;

namespace RailGun.Items;

[CustomItem(ItemType.GunRevolver)]
public class SW500Revolver : CustomItem
{
    public override uint Id { get; set; } = 12;
    [YamlIgnore]

    public override string Name { get; set; } = "500Magnum";

    public override string Description { get; set; } = "<alpha=#88><size=70%>威力が3倍になっている。</size>";


    public override float Weight { get; set; } = 3.25f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Shot += OnShot;
        Exiled.Events.Handlers.Player.UnloadingWeapon += OnUnload;
        Exiled.Events.Handlers.Player.ReloadingWeapon += OnReload;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Shot -= OnShot;
        Exiled.Events.Handlers.Player.UnloadingWeapon -= OnUnload;
        Exiled.Events.Handlers.Player.ReloadingWeapon -= OnReload;
        base.UnsubscribeEvents();
    }
    [Description("The amount of extra damage this weapon does, as a multiplier.")]
    protected void OnReload(ReloadingWeaponEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        ev.IsAllowed = false;
    }
    protected void OnUnload(UnloadingWeaponEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        ev.IsAllowed = false;
    }
    protected void OnShot(ShotEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        ev.Player.Position = new Vector3(ev.Player.Position.x, ev.Player.Position.y + 0.8f, ev.Player.Position.z);
    }
}