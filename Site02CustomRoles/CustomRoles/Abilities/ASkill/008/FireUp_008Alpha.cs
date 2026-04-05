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
public class FireUpZAlpha : ActiveAbility
{
    public override string Name { get; set; } = "活性化";

    public override string Description { get; set; } =
        "一定時間移動速度が上昇する。ダメージを受けると効果が失われる。";

    public override float Duration { get; set; } = 25;

    public override float Cooldown { get; set; } = 45;
    public byte BoostAmount { get; set; } = 27;
    bool AllowDamageMultiple { get; set; } = false;

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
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
            
            player.EnableEffect<Invigorated>(1, 2);
            player.EnableEffect<MovementBoost>(BoostAmount, Duration);
            
        }
        catch (Exception e)
        {
            Log.Error($"{e}\n{e.StackTrace}");
        }
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
    }

    private void OnHurting(HurtingEventArgs ev)
    {
        if (Check(ev.Attacker))
        {
            ev.Amount *= 1.20f;
        }
        else if (Check(ev.Player))
        {
            ev.Player.DisableEffect<MovementBoost>();
            EndAbility(ev.Player);
        }
    }
}