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
using UnityEngine;
using Random = UnityEngine.Random;

[CustomRole(RoleTypeId.ChaosConscript)]
public class Hawk : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();


    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 50;

    public StartTeam StartTeam { get; set; } = StartTeam.Chaos;

    public override uint Id { get; set; } = 25;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ChaosRifleman;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#008F1c>Chaos Insurgency Hawk</color>";

    public override string Description { get; set; } =
        $"<alpha=#88><size=70%>" +
        $"- 小型弾薬箱を持って開始する。\n" +
        $"Active[ALT]:「鷹の目」\n" +
        $"一定時間、視界の霧が地上と同等に広がる。\n" +
        $"Passive:「クリティカル・ショット」\n" +
        $"稀に与ダメージが2倍になる。";

    public override string CustomInfo { get; set; } = "Chaos Insurgency Hawk";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    public override List<CustomAbility> CustomAbilities { get; set; } = new()
    {
        new HawkEye(),
    };


    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;

        base.UnsubscribeEvents();
    }

    private void OnHurting(HurtingEventArgs ev)
    {
        if (ev.Player == null || ev.Attacker == null)
            return;

        if (!Check(ev.Attacker))
        {
            if (Random.Range(0f, 100f) < 1)
            {
                ev.Amount *= 2;
                ev.Player.EnableEffect<Blindness>(0, 4);
                ev.Player.EnableEffect<Deafened>(0, 4);
                ev.Player.EnableEffect<Disabled>(0, 4);

                if (ev.Player.IsHuman)
                    ev.Player.Stamina -= 0.2f;

                ev.Attacker.ShowHitMarker(1.5f);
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
            if (player.Role.Type == RoleTypeId.ChaosRifleman)
            {
                player.AddItem(ItemType.GunAK);
                player.AddItem(ItemType.ArmorCombat);

                CustomItem.Get(13u).Give(player);

                player.AddAmmo(AmmoType.Nato762, 120);
            }
            else if (player.Role.Type == RoleTypeId.ChaosMarauder)
            {
                player.AddItem(ItemType.GunShotgun);
                player.AddItem(ItemType.GunRevolver);
                player.AddItem(ItemType.ArmorCombat);

                CustomItem.Get(15u).Give(player, false);

                player.AddAmmo(AmmoType.Ammo12Gauge, 56);
                player.AddAmmo(AmmoType.Ammo44Cal, 48);
            }
            else if (player.Role.Type == RoleTypeId.ChaosRepressor || player.Role.Type == RoleTypeId.ChaosConscript)
            {
                player.AddItem(ItemType.GunLogicer);
                player.AddItem(ItemType.Adrenaline);
                player.AddItem(ItemType.ArmorHeavy);

                CustomItem.Get(13u).Give(player);

                player.AddAmmo(AmmoType.Nato762, 200);
            }

            player.AddItem(ItemType.KeycardChaosInsurgency);
            player.AddItem(ItemType.Medkit);
        });
    }
}