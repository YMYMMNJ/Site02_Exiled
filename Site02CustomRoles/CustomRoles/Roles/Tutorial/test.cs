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
using Exiled.API.Enums;
using Exiled.Events.EventArgs.Map;
using Exiled.Loader;
using Exiled.API.Extensions;
using InventorySystem.Items.Firearms;
using System.Linq;
using Exiled.API.Features.Items;
using HarmonyLib;

[CustomRole(RoleTypeId.NtfSpecialist)]
public class AbilityTest : CustomRole, ICustomRole
{
    bool IsEnableCounter;
    int Count;


    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Other;

    public override uint Id { get; set; } = 9999;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Tutorial;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#F700FD>Ability Test</color>";

    public override string Description { get; set; } =
        $"<size=80%>SEX";
    //    $"\n<alpha=#88><size=70%>ダメージを受けるとバフ効果を受け取る。\n攻撃者がSCPだった場合、SCP陣営に対する与ダメージが短時間増加する。</size>";
    //ベテランの機動部隊員。収容違反したSCPオブジェクトに対して

    public override string CustomInfo { get; set; } = "Ability Test";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        new Bite(),
        new VoiceLineTest(),
        new QuickEvasion(),
        new CALL(),
        new ChargeAbility(),
        new IncreasedCombatPower(),
        new CounterStrike(),
        new KiDetection(),
        new Bantage(),

        new Unforgivable_NTF(),
    };
    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        base.UnsubscribeEvents();
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");
    }
}