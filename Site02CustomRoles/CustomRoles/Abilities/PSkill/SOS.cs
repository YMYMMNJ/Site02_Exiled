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
using PlayerRoles;
using Respawning;
using Respawning.Waves;

[CustomAbility]
public class SOS : PassiveAbility
{
    public override string Name { get; set; } = "救難信号";

    public override string Description { get; set; } =
        "自身が脱出すると次の増援到着所要時間が20%早くなる。";

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Escaping += OnEscaping;
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {

        Exiled.Events.Handlers.Player.Escaping -= OnEscaping;
        base.UnsubscribeEvents();
    }
    protected void AbilityAdded(Exiled.API.Features.Player player)
    {
        base.AbilityAdded(player);
    }
    protected void OnEscaping(EscapingEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.Player.Role.Side == Side.Mtf)
            Respawn.ForceWave(Faction.FoundationStaff, true);
        else if (ev.Player.Role.Side == Side.ChaosInsurgency)
            Respawn.ForceWave(Faction.FoundationStaff, true);
    }
}