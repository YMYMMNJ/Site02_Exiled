namespace CustomRoles.Abilities;

using System.Collections.Generic;
using System.ComponentModel;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using UnityEngine;

[CustomAbility]
public class AssaultSoldier : PassiveAbility
{
    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new ();

    public override string Name { get; set; } = "“ËŒ‚•º";

    public override string Description { get; set; } = "eŠí‚ğ‚Á‚Ä‚¢‚éŠÔAˆÚ“®‘¬“x‚ª­‚µã¸‚·‚éB";

    byte MoveInt { get; set; } = 4;

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ChangedItem += OnChangedItem;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ChangedItem += OnChangedItem;
        base.UnsubscribeEvents();
    }

    public void OnChangedItem(ChangedItemEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (!Check(ev.Player))
            return;

        if (ev.Item == null)
        {
            if (ev.Player.GetEffectIntensity<MovementBoost>() <= MoveInt)
            {
                ev.Player.DisableEffect<MovementBoost>();
            }

            return;
        }

        if (ev.Item.IsWeapon && ev.Player.GetEffectIntensity<MovementBoost>() <= MoveInt)
        {
            ev.Player.EnableEffect<MovementBoost>(MoveInt, 0, false);
        }
        else if (ev.Player.GetEffectIntensity<MovementBoost>() <= MoveInt)
        {
            ev.Player.DisableEffect<MovementBoost>();
        }
    }
}