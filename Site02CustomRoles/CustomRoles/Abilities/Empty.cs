namespace CustomRoles.Abilities;

using System;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;

[CustomAbility]
public class Empty : ActiveAbility
{
    public override string Name { get; set; } = "Empty";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 1f;

    public override float Cooldown { get; set; } = 0f;


    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }

    protected override void AbilityUsed(Player player)
    {

    }

    protected override void UnsubscribeEvents()
    {
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
    }

    protected override void AbilityEnded(Player player)
    {
        Log.Debug($"{Name} ended.");
    }
}