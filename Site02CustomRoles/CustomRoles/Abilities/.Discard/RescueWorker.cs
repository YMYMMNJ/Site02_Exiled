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
using Site02.Commands.SubCommands;
using UnityEngine;

[CustomAbility]
public class RescueWorkerDiscard : PassiveAbility
{
    public override string Name { get; set; } = "レスキュー隊員";

    public override string Description { get; set; } =
        "応急処置キットを使用した際、近くの仲間の体力を少し回復する。";

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsingItemCompleted;
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {

        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsingItemCompleted;
        base.UnsubscribeEvents();
    }
    protected void AbilityAdded(Exiled.API.Features.Player player)
    {
        base.AbilityAdded(player);
    }
    protected void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        var NearPlayer = Exiled.API.Features.Player.List
                .Where(x => Vector3.Distance(x.Position, ev.Player.Position) <= 2f)
                .OrderBy(x => Vector3.Distance(x.Position, ev.Player.Position))
                .ToList();

        float HealAmount = Math.Max(10, 30 - 5 * NearPlayer.Count + 5);
        foreach (var x in NearPlayer)
        {
            x.Heal(HealAmount);
        }
    }
}