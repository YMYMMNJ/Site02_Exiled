namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;

[CustomAbility]
public class Heavyrig_NTF : PassiveAbility
{
    public override string Name { get; set; } = "ƒwƒr[ƒŠƒO";

    public override string Description { get; set; } =
        "9mm’e, 5.56mm’e‚Ì‰ñûãŒÀ‚ª‘‰Á‚·‚é";

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        base.UnsubscribeEvents();
    }

    public void AbilityAdded(Player player)
    {
        player.SetAmmoLimit(Exiled.API.Enums.AmmoType.Nato556, 300);
        player.SetAmmoLimit(Exiled.API.Enums.AmmoType.Nato9, 300);
    }
}
