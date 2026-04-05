namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;

[CustomAbility]
public class Unforgivable_SCP : PassiveAbility
{
    public override string Name { get; set; } = "もうゆるさないぞ おまえたち";

    public override string Description { get; set; } =
        "仲間が殺されると、与ダメージと最大体力が2.3%増加する。";

    private Dictionary<Player, float> AngerLv = new Dictionary<Player, float>();
    private Dictionary<Player, int> AbilityRole = new Dictionary<Player, int>();

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Dying += OnDying;
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        Exiled.Events.Handlers.Server.EndingRound += OnEnding;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Dying -= OnDying;
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        Exiled.Events.Handlers.Server.EndingRound -= OnEnding;
        base.UnsubscribeEvents();
    }
    protected void OnEnding(EndingRoundEventArgs ev)
    {
        AngerLv.Clear();
    }
    protected override void AbilityAdded(Player player)
    {
        if (!AngerLv.ContainsKey(player))
        {
            AngerLv[player] = 1;
            AbilityRole[player] = (int)player.Role.Side;
        }
    }

    protected override void AbilityRemoved(Player player)
    {
        if (AngerLv.ContainsKey(player))
        {
            AngerLv.Remove(player);
        }
    }

    public void OnDying(DyingEventArgs ev)
    {
        if (ev.Player.Role.Side == Exiled.API.Enums.Side.Mtf)
        {
            foreach (var player in AngerLv.Keys)
            {
                update(player);
            }
        }
    }

    public void OnHurting(HurtingEventArgs ev)
    {
        if (Check(ev.Attacker) && AngerLv.ContainsKey(ev.Attacker))
        {
            ev.Amount *= 1 + 0.023f * AngerLv[ev.Attacker];
        }
    }

    public void update(Player player)
    {
        if (AngerLv[player] < 5)
        {
            if (Check(player))
            {
                AngerLv[player] += 1;
                player.Heal(player.MaxHealth * 0.023f);
            }
        }
    }
}
