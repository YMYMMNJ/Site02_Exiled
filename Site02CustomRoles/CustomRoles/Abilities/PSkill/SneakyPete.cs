namespace CustomRoles.Abilities;

using System;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Handlers;
using MEC;

[CustomAbility]
public class SneakyPete : PassiveAbility
{
    public override string Name { get; set; } = "スニーキー・ピート";

    public override string Description { get; set; } =
        "スニーク移動時の速度が上昇する。";

    public static byte Intencity { get; set; } = 25;

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ChangingMoveState += OnChangMove;
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {

        Exiled.Events.Handlers.Player.ChangingMoveState -= OnChangMove;
        base.UnsubscribeEvents();
    }
    protected void AbilityAdded(Exiled.API.Features.Player player)
    {
        base.AbilityAdded(player);
    }
    protected void OnChangMove(ChangingMoveStateEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.NewState == PlayerRoles.FirstPersonControl.PlayerMovementState.Sneaking)
        {
            if (!ev.Player.IsEffectActive<MovementBoost>() && ev.Player.GetEffectIntensity<MovementBoost>() < Intencity)
            {
                ev.Player.EnableEffect<MovementBoost>(Intencity, 0);
            }
        }
        if (ev.NewState != PlayerRoles.FirstPersonControl.PlayerMovementState.Sneaking)
        {
            if (ev.Player.IsEffectActive<MovementBoost>() && ev.Player.GetEffectIntensity<MovementBoost>() == Intencity)
            {
                ev.Player.DisableEffect<MovementBoost>();
            }
        }
    }

}