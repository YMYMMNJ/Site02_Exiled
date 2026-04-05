namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Roles;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;
using PlayerRoles.FirstPersonControl;

[CustomAbility]
public class TheAndroid : PassiveAbility
{
    public override string Name { get; set; } = "êlë¢êlä‘";

    public override string Description { get; set; } =
        "";

    private Dictionary<Player, int> AbilityRole = new Dictionary<Player, int>();

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        base.UnsubscribeEvents();
    }
    protected override void AbilityAdded(Player player)
    {
        player.EnableEffect<MovementBoost>();

    }
    protected override void AbilityRemoved(Player player)
    {

    }

    public void OnHurting(HurtingEventArgs ev)
    {
        if (Check(ev.Player))
        {
            ev.Amount *= 0.8f;
        }
    }
}
