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

[CustomAbility]
public class PharmacologyKnowledge : PassiveAbility
{
    public override string Name { get; set; } = "薬物学の知識";

    public override string Description { get; set; } =
        "医療用アイテムの効果が上昇する。";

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
        if (!Check(player))
            return;

        player.MaxArtificialHealth += 40;
        base.AbilityAdded(player);
    }
    protected void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.Item.Type == ItemType.Medkit)
        {
            ev.Player.Heal(20);
        }
        else if (ev.Item.Type == ItemType.Adrenaline)
        {
            ev.Player.ArtificialHealth = Math.Min(ev.Player.MaxArtificialHealth, ev.Player.ArtificialHealth + 10f);
        }
        else if (ev.Item.Type == ItemType.Painkillers)
        {
            ev.Player.Heal(5);
            ev.Player.EnableEffect<DamageReduction>(40, 30, true);
        }
        else if (ev.Item.Type == ItemType.SCP500)
        {
            ev.Player.EnableEffect<DamageReduction>(80, 50, false);
            Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(ev.Player, 50, 0, 2);
        }
    }
}