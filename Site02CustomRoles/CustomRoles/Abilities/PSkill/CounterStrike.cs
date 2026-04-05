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
public class CounterStrike : PassiveAbility
{
    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new ();

    public override string Name { get; set; } = "カウンターアサルト";

    public override string Description { get; set; } = "ダメージを受けると、短時間与ダメージが上昇する。";

    private Dictionary<Player, bool> IsEnableCounter = new Dictionary<Player, bool>();
    private Dictionary<Player, int> Count = new Dictionary<Player, int>();

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        base.UnsubscribeEvents();
    }

    public void OnHurting(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (ev.Player == null || ev.Attacker == null)
            return;

        if (Check(ev.Player))
        {
            if (Count[ev.Player] <= 0)
            {
                ev.Player.Stamina += 0.1f;
                IsEnableCounter[ev.Player] = true;
                Count[ev.Player] = 10;
                activeHoTs[ev.Player] = Timing.RunCoroutine(Counter(ev.Player));
            }
        }

        if (Check(ev.Attacker))
        {
            if (ev.Player.Role.Side == Side.Scp && Count[ev.Player] > 0)
            {
                ev.Amount *= 1.2f;
            }
            else if (ev.Player.Role.Side != ev.Attacker.Role.Side && Count[ev.Player] > 0)
            {
                ev.Amount *= 1.07f;
            }
        }
    }

    private IEnumerator<float> Counter(Player ev)
    {
        while (Count[ev] > 0)
        {
            if (Count[ev] > 0)
            {
                ev.Stamina += 0.01f;
                Count[ev] -= 1;
                if (ev.GetEffectIntensity<FogControl>() != 4)
                {
                    ev.EnableEffect<FogControl>(1, 1.1f, false);
                }

                if (Count[ev] <= 0)
                {
                    IsEnableCounter.Remove(ev);
                    Count.Remove(ev);
                    yield break;
                }

                yield return Timing.WaitForSeconds(1);
            }
        }
    }
}