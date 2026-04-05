namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using Site02.Customeffect;
using UnityEngine;

[CustomAbility]
public class Bantage : ActiveAbility
{
    public override string Name { get; set; } = "バンテージ";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 100f;

    public override float Cooldown { get; set; } = 5000f;

    bool AllowDamageMultiple { get; set; } = false;
    bool AllowAntiInstantDeath { get; set; } = false;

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

            player.ShowHint("手当て中...");
            player.EnableEffect<Disabled>(0, 3, false);

            Timing.CallDelayed(3, delegate
            {
                player.Heal(10);
                player.DisableEffect<Hemorrhage>();
                player.DisableEffect<Bleeding>();
                player.DisableEffect<Burned>();
                Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(player, Duration, 33, 2);
            });

            RemoveAbility(player);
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