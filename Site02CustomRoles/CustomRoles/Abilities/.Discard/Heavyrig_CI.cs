namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Roles;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;

[CustomAbility]
public class Heavyrig_CI : PassiveAbility
{
    public override string Name { get; set; } = "ƒwƒr[ƒŠƒO";

    public override string Description { get; set; } =
        "7.62mm’e, 12/70Backshot’e, 44magnum’e‚Ì‰ñûãŒÀ‚ª‘‰Á‚·‚é";

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.DroppingAmmo += OnDroppingAmmo;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.DroppingAmmo -= OnDroppingAmmo;
        base.UnsubscribeEvents();
    }

    public void OnDroppingAmmo(DroppingAmmoEventArgs ev)
    {
        if (!Check(ev.Player))
            return;
    }

    public void AbilityAdded(Player player)
    {
        player.SetAmmoLimit(AmmoType.Nato762, 300);
        player.SetAmmoLimit(AmmoType.Ammo12Gauge, 110);
        player.SetAmmoLimit(AmmoType.Ammo44Cal, 100);
    }
}
