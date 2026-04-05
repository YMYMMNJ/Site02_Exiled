namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Roles;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[CustomAbility]
public class Bite : ActiveAbility
{
    public override string Name { get; set; } = "Šš‚Ý•t‚­";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 0f;

    public override float Cooldown { get; set; } = 16f;

    private Dictionary<Player, int> TryChance = new Dictionary<Player, int>();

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
        base.AbilityAdded(player);
        SelectAbility(player);
    }
    protected override void AbilityUsed(Player player)
    {
        var state = Site02.EventHandlers.ActiveSkills.SkillsManager.Get(player);
        state.CanUseShift = true;
        Site02.EventHandlers.ActiveSkills.Shift.Active0492Shift.Activate(player);
    }
}