namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;

[CustomAbility]
public class Template : ActiveAbility
{
    public override string Name { get; set; } = "ñºëO";

    public override string Description { get; set; } =
        "ê‡ñæ";

    public override float Duration { get; set; } = 30f;

    public override float Cooldown { get; set; } = 30f;

    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();
    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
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
       
        }
        catch (Exception e)
        {
            Log.Error($"{e}\n{e.StackTrace}");
        }
    }

    protected override void AbilityEnded(Player player)
    {
        Log.Debug($"{Name} ended.");
    }
}