namespace CustomRoles.Abilities;

using System;
using System.ComponentModel;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using Site02.Customeffect;

[CustomAbility]
public class HawkEye : ActiveAbility
{
    public override string Name { get; set; } = "‘é‚Ì–Ú";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 15;
    public override float Cooldown { get; set; } = 85;

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }
    protected override void AbilityAdded(Player player)
    {
        base.AbilityAdded(player);
        SelectAbility(player);
    }
    protected override void AbilityUsed(Player player)
    {
        try
        {
            Log.Debug($"{Name} enabled for {Duration}");

            player.EnableEffect<FogControl>(3, Duration);
            player.Stamina += 0.1f;
        }
        catch (Exception e)
        {
            Log.Error($"{e}\n{e.StackTrace}");
        }
    }

    protected override void UnsubscribeEvents()
    {
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
    }

}