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
public class SprintBurst : ActiveAbility
{
    public override string Name { get; set; } = "‘S—Í¾‘–";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 6;

    public override float Cooldown { get; set; } = 180f;
    [Description("ˆÚ“®‘¬“xã¸—Ê")]
    public byte MovementBoostIntensity { get; set; } = 25;

    [Description("”æ˜J‘±ŠÔ")]
    public float DebuffDuration { get; set; } = 60f;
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

            player.EnableEffect<Invigorated>(1, Duration);
            if (!player.IsEffectActive<CardiacArrest>())
            {
                player.EnableEffect<MovementBoost>(MovementBoostIntensity, Duration);
            }

            player.Stamina += 0.1f;
        }
        catch (Exception e)
        {
            Log.Error($"{e}\n{e.StackTrace}");
        }
    }
    protected override void AbilityEnded(Player player)
    {
        player.EnableEffect<Exhausted>(1, DebuffDuration);
        Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(player, DebuffDuration, 1, 7);
    }

    protected override void UnsubscribeEvents()
    {
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
    }

}