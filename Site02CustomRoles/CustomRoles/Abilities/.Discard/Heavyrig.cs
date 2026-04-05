namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using Exiled.Events.Handlers;
using MEC;

[CustomAbility]
public class Heavyrig : PassiveAbility
{
    public override string Name { get; set; } = "ƒwƒr[ƒŠƒO";

    public override string Description { get; set; } =
        "’e–ò‚Ì‰ñûãŒÀ‚ª‘‰Á‚·‚é";

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        base.UnsubscribeEvents();
    }

    public void AbilityAdded(Exiled.API.Features.Player player)
    {

        player.SetAmmoLimit(AmmoType.Nato762, 300);
        player.SetAmmoLimit(AmmoType.Ammo12Gauge, 110);
        player.SetAmmoLimit(AmmoType.Ammo44Cal, 100);
        player.SetAmmoLimit(Exiled.API.Enums.AmmoType.Nato556, 300);
        player.SetAmmoLimit(Exiled.API.Enums.AmmoType.Nato9, 300);

    }
}
