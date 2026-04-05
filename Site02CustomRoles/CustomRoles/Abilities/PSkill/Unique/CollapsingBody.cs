namespace CustomRoles.Abilities;

using System.Collections.Generic;
using System.ComponentModel;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using PlayerRoles.Spectating;
using Site02.Customeffect;
using UnityEngine;

[CustomAbility]
public class CollapsingBody : PassiveAbility
{
    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new ();

    public override string Name { get; set; } = "•ö‰ó‚·‚é‘Ì";

    public override string Description { get; set; } = "SCP-914‚É‚æ‚é‰e‹¿‚Å‘Ì‚ª•ö‰ó‚µ‚Ä‚¢‚­...!";

    [Description("How much health to give the player.")]
    public float DamageAmount { get; set; } = 8f;

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        base.UnsubscribeEvents();
    }

    protected override void AbilityAdded(Player player)
    {
        Timing.CallDelayed(1, delegate
        {
            Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(player, 0, 0, 4);
        });
    }
}