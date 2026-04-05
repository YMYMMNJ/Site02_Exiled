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
using Exiled.API.Features.Roles;
using UnityEngine;

[CustomRole(RoleTypeId.Tutorial)]
public class SerpentHand : CustomRole, ICustomRole
{

    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Other;

    public override uint Id { get; set; } = 15;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Tutorial;

    public override int MaxHealth { get; set; } = 120;

    public override string Name { get; set; } = "<color=#F700FD>Serpent Hand</color>";

    public override string Description { get; set; } =
        $"<size=80%>蛇の手の構成員。</size>\n" +
        $"<alpha=#88><size=70%>SCPと協力し、勝利の手助けしよう。";
    //    $"\n<alpha=#88><size=70%>ダメージを受けるとバフ効果を受け取る。\n攻撃者がSCPだった場合、SCP陣営に対する与ダメージが短時間増加する。</size>";
    //ベテランの機動部隊員。収容違反したSCPオブジェクトに対して

    public override string CustomInfo { get; set; } = "Serpent Hand";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 3,
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {

    };
    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging;
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        Exiled.Events.Handlers.Player.ActivatingGenerator += OnActivatingGenerator;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.ChangingRole -= OnChanging;
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        Exiled.Events.Handlers.Player.ActivatingGenerator -= OnActivatingGenerator;
        base.UnsubscribeEvents();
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
    protected override void RoleRemoved(Exiled.API.Features.Player player)
    {
        Scp173Role.TurnedPlayers.Remove(player);
        Scp096Role.TurnedPlayers.Remove(player);
    }
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");
        // Please work

        player.ClearAmmo();
        player.ClearItems();

        Vector3 pos = new Vector3(0, 1001.5f, -40);
        player.Teleport(pos);

        Timing.CallDelayed(1, delegate
        {
            player.Teleport(new UnityEngine.Vector3(0, 1000, -40));
            player.AddItem(ItemType.GunCrossvec);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.KeycardChaosInsurgency);
            player.AddItem(ItemType.Medkit);
            player.AddItem(ItemType.Painkillers);

            player.AddAmmo(AmmoType.Nato9, 120);
        });

        Scp173Role.TurnedPlayers.Add(player);
        Scp096Role.TurnedPlayers.Add(player);

        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
    public void OnHurting(HurtingEventArgs ev)
    {
        if ((((CustomRole)this).Check(ev.Player) && (int)ev.Attacker.Role.Team == 0) || (ev.Attacker != null && ((CustomRole)this).Check(ev.Attacker) && (int)ev.Player.Role.Team == 0) || (ev.Attacker != null && ev.Attacker != ev.Player && ((CustomRole)this).Check(ev.Attacker) && (int)ev.Player.Role.Type == 14) || (((CustomRole)this).Check(ev.Player) && (int)ev.Attacker.Role.Team == 4) || (ev.Attacker != null && ((CustomRole)this).Check(ev.Attacker) && (int)ev.Player.Role.Team == 4))
        {
            ev.IsAllowed = false;
        }
    }
    private void OnActivatingGenerator(ActivatingGeneratorEventArgs ev)
    {
        if (((CustomRole)this).Check(ev.Player))
        {
            ev.IsAllowed = false;
        }
    }
}