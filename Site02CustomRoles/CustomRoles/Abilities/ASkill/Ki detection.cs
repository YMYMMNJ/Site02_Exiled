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
public class KiDetection : ActiveAbility
{
    public override string Name { get; set; } = "ãCÇÃíTím";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 8;

    public override float Cooldown { get; set; } = 30f;
    [Description("íTímíÜÇÃçdíºí‚é~éûä‘")]
    public float DetectingStopTime { get; set; } = 1.5f;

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
            player.EnableEffect<Scp1344>(1, Duration);
            player.EnableEffect<Ensnared>(1, DetectingStopTime);
            player.EnableEffect<Blindness>(50, 3);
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