namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;
using Site02;
using Site02.API.Customeffect;
using Site02.Customeffect;

[CustomAbility]
public class ZombiePlague : PassiveAbility
{
    public override string Name { get; set; } = "Ž€‚ÉŽŠ‚é•a";

    public override string Description { get; set; } =
        "";

    private Dictionary<Player, float> Infect = new Dictionary<Player, float>();

    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();
    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        base.UnsubscribeEvents();
    }

    public void OnHurt(HurtingEventArgs ev)
    {
        if (Check(ev.Attacker))
        {
            if (Site02.API.MovieEffects.WatchingMoviePlayers.Contains(ev.Player))
            {
                return;
            }

            float infect = UnityEngine.Random.Range(0.00f, 100.0f);

            if (infect < Math.Min(25, (ev.Player.MaxHealth - ev.Player.Health) / 2) && ev.Player.IsAffectingCustomEffect<Infection008>())
            {
                var pos = ev.Player.Position;
                ev.Player.DropItems();

                var skin = ev.Player.Role.Type;
                CustomRole.Get(2).AddRole(ev.Player);
                Timing.CallDelayed(0.1f, () =>
                {
                    ev.Player.ChangeAppearance(skin);
                    ev.Player.Teleport(pos);
                    return;
                });
            }

            if (ev.Player.IsHuman)
            {
                Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(ev.Player, 0, 2, 8);
            }
        }
    }
}
