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

[CustomAbility]
public class IncreasedCombatPower : ActiveAbility
{
    public override string Name { get; set; } = "戦闘力上昇";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 12;

    public override float Cooldown { get; set; } = 45f;

    [Description("与ダメ上昇量")]
    public float DamageMultiple { get; set; } = 1.1f;

    [Description("移動速度上昇量")]
    public byte MovementBoostIntensity { get; set; } = 10;

    [Description("速度低下量")]
    public byte SlownessIntensity { get; set; } = 75;

    [Description("速度低下持続時間")]
    public float SlownessDuration { get; set; } = 1.5f;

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

            player.EnableEffect<Slowness>(SlownessIntensity, SlownessDuration);
            player.EnableEffect<DamageReduction>(100, 2);
            player.EnableEffect<Invigorated>(1, SlownessDuration);
            player.EnableEffect<MovementBoost>(MovementBoostIntensity, Duration);
        }
        catch (Exception e)
        {
            Log.Error($"{e}\n{e.StackTrace}");
        }
    }

    protected override void AbilityEnded(Player player)
    {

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
            ev.Amount *= DamageMultiple;
    }
}