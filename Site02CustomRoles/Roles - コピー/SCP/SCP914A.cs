namespace CustomRoles.Roles;

using System.Collections.Generic;
using System.ComponentModel;
using CustomPlayerEffects;
using CustomRoles.Abilities;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;

using Exiled.Events.Handlers;
using PlayerRoles;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using PlayerStatsSystem;

using MEC;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp914;
using System;
using Exiled.API.Extensions;
using Exiled.Events.EventArgs.Scp0492;

[CustomRole(RoleTypeId.Scp0492)]
public class SCP914A : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Other;

    public override uint Id { get; set; } = 0;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp0492;

    public override int MaxHealth { get; set; } = 640;

    public override string Name { get; set; } = "<color=red>SCP-914-A</color>";

    public override string Description { get; set; } =
        $"<size=80%>SCP-914で人体実験を行った結果発生したオブジェクト。</size>\n" +
        $"<alpha=#88><size=70%>理性はもう崩れ去った。今度は体が崩壊していく...!</size>";

    public override string CustomInfo { get; set; } = "SCP-914-A";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 0,
    };

    [Description("")]
    public int HumeMax { get; set; } = 100;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    private readonly Dictionary<Exiled.API.Features.Player, CoroutineHandle> activeHoTs = new();
    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        (CustomAbility)(object)new CollapsingBody(),
    };
    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging; 
        Exiled.Events.Handlers.Scp0492.ConsumedCorpse += OnConsumed;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        Exiled.Events.Handlers.Player.ChangingRole -= OnChanging;
        Exiled.Events.Handlers.Scp0492.ConsumedCorpse -= OnConsumed;
        base.UnsubscribeEvents();
    }

    private void OnConsumed(ConsumedCorpseEventArgs ev)
    {
        if (Check(ev.Player))
            ev.ConsumeHeal = 240;
    }
    private void OnChanging(ChangingRoleEventArgs ev)
    {
        if (Check(ev.Player) && CustomAbilities != null)
        {
            foreach (CustomAbility customAbility in CustomAbilities)
            {
                customAbility.RemoveAbility(ev.Player);
            }
        }
    }
    private void OnHurt(HurtingEventArgs ev)
    {
        if (Check(ev.Player) && ev.Attacker is { IsHuman: true } && ev.Attacker.CurrentItem.Type.IsWeapon(false))
        {
            ev.Player.EnableEffect<DamageReduction>(50, 3);
        }
        if (Check(ev.Attacker))
        {
            ev.Amount = 20f;
            ev.Attacker.AddAhp(16, 24, 8, 1, 60, false);
        }
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {

        Log.Debug($"{Name}: Setting Max AHP and Decay");
        player.AddAhp(100, 100, 150, 1, 1);
        player.EnableEffect<MovementBoost>(20, 0, false);
        player.EnableEffect<CardiacArrest>(1, 1);
        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}