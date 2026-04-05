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
using Exiled.CustomItems.API.Features;

[CustomRole(RoleTypeId.ChaosConscript)]
public class Raider : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 50 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Chaos;

    public override uint Id { get; set; } = 7;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ChaosMarauder;

    public override int MaxHealth { get; set; } = 140;

    public override string Name { get; set; } = "<color=#008F1c>Chaos Insurgency Raider</color>";

    public override string Description { get; set; } =
        //$"<size=80%>CIにより生み出された兵士、\n強力な装備と圧倒的な破壊力で敵を殲滅せよ！</size><alpha=#88><size=70%>\n" +
        $"<alpha=#88><size=70%>Active: 「戦闘力上昇」\n" +
        $"短時間、与ダメージと移動速度が増加する。\n" +
        $"Passive: 「タフネス」\n" +
        $"最大HPが増加している。";
    //    $"\n<alpha=#88><size=70%>重装備</size>";
    //豊富な装備と圧倒的な破壊力で敵を殲滅するのが目標だ。

    public override string CustomInfo { get; set; } = "Chaos Insurgency Raider";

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
        (CustomAbility)(object)new IncreasedCombatPower(),
    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Shot += OnShot;
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Shot -= OnShot;
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.ChangingRole -= OnChanging;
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

    private void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (Check(ev.Player) && (int)ev.Item.Type == 14)
        {
            ev.Player.Heal(10);
        }
    }
    private void OnShot(ShotEventArgs ev)
    {
        if (Check(ev.Target))
        {
            if ((int)ev.Hitbox.HitboxType == 2)
            {
                ev.Damage *= ev.Target.MaxHealth * 0.01f;
            }
        }

    }
    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (Check(ev.Player))
        {
            if (ev.Attacker.Role.Type == RoleTypeId.Scp939)
            {
                ev.Amount *= 1.25f;
            }
            else if (ev.Attacker.Role.Type == RoleTypeId.Scp049)
            {
                ev.Amount *= 1.5f;
            }
        }
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.GunLogicer);
            player.AddItem(ItemType.GunShotgun);
            player.AddItem(ItemType.KeycardChaosInsurgency);
            player.AddItem(ItemType.Adrenaline);
            CustomItem.Get(10u).Give(player, false);
            player.AddItem(ItemType.ArmorHeavy);

            player.AddAmmo(AmmoType.Nato762, 200);
            player.AddAmmo(AmmoType.Ammo12Gauge, 72);
        });

        player.Scale = new UnityEngine.Vector3(1.12f, 1.12f, 1.12f);
        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}