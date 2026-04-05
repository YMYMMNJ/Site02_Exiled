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
public class Unforgivable_NTF : PassiveAbility
{
    public override string Name { get; set; } = "もうゆるさないぞ おまえたち";

    public override string Description { get; set; } =
        "仲間が殺されると、怒りで与ダメージと最大体力が2.3%増加する。\n最大で20トークンまでストックできるが、射撃を行うと2トークン失う。";

    private Dictionary<Player, float> AngerLv = new Dictionary<Player, float>();

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Dying += OnDying;
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        Exiled.Events.Handlers.Player.Shot += OnShot;
        Exiled.Events.Handlers.Server.EndingRound += OnEnding;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Dying -= OnDying;
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        Exiled.Events.Handlers.Player.Shot -= OnShot;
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
        }
    }

    protected override void AbilityRemoved(Player player)
    {
        if (AngerLv.ContainsKey(player))
        {
            AngerLv.Remove(player);
        }
    }

    public void OnShot(ShotEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.Player.Role.Side == Exiled.API.Enums.Side.Mtf)
        {
            foreach (var player in AngerLv.Keys)
            {
                LvDown(player, 2);
            }
        }
    }
    public void OnDying(DyingEventArgs ev)
    {
        if (ev.Player.Role.Side == Exiled.API.Enums.Side.Mtf)
        {
            foreach (var player in AngerLv.Keys)
            {
                LvUp(player, 1);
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

    public void LvUp(Player player, int amount)
    {
        if (AngerLv[player] < 20)
        {
            if (Check(player))
            {
                AngerLv[player] = Math.Min(20, AngerLv[player] + amount);
                player.MaxHealth += 2.3f * amount;
                player.Heal(2.3f * amount);
            }
        }
    }
    public void LvDown(Player player, int amount)
    {
        if (AngerLv[player] > 0)
        {
            if (Check(player))
            {
                AngerLv[player] = Math.Min(20, AngerLv[player] - amount);
                player.Health = Math.Min(1, player.Health - (2.3f * amount));
                player.MaxHealth -= 2.3f * amount;
            }
        }
    }
}
