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
using Exiled.CustomRoles;
using Exiled.CustomItems.API.Features;

[CustomRole(RoleTypeId.NtfSpecialist)]
public class NTFMedic : CustomRole, ICustomRole
{

    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 50;

    public StartTeam StartTeam { get; set; } = StartTeam.Ntf;

    public override uint Id { get; set; } = 22;

    public override RoleTypeId Role { get; set; } = RoleTypeId.NtfPrivate;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#0096FF>Nine Tailed Fox Medic</color>";

    public override string Description { get; set; } =
        $"<size=80%></size>" +
        $"<alpha=#88><size=70%>" +
        $"Active:「レスキュー隊員」\n" +
        $"ALTを押して、応急処置キットを使用した際に\n" +
        $"自身を回復するか仲間を回復するか切り替える。\n" +
        $"仲間を治療した際、回復量が増加する。\n" +
    //    $"Passive:「レスキュー隊員」\n" +
    //    $"応急処置キットを使用した際、半径2m以内の味方のHPを回復する。\n" +
        $"Passive:「薬物学の知識」\n" +
        $"医療系アイテムの効果が上昇する。";
    // 施設の警備システムにアクセスする機器を装備している兵士。
    public override string CustomInfo { get; set; } = "Nine-Tailed Fox Medic";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {
        new RescueWorker(),
        new PharmacologyKnowledge(),
    };
    protected override void SubscribeEvents()
    {
        Exiled.API.Features.Log.Debug($"{Name} loading events.");
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.API.Features.Log.Debug($"{Name} unloading events.");
        base.UnsubscribeEvents();
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.GrenadeHE);
            player.AddItem(ItemType.Adrenaline);
            player.AddItem(ItemType.Radio);
            CustomItem.Get(10U).Give(player, false);
            CustomItem.Get(2U).Give(player, false);

            player.AddAmmo(AmmoType.Nato9, 60);

            if (player.Role.Type == RoleTypeId.NtfCaptain || player.Role.Type == RoleTypeId.NtfSpecialist)
            {
                player.AddItem(ItemType.ArmorHeavy);
                player.AddItem(ItemType.GunFRMG0);
                player.AddItem(ItemType.KeycardMTFCaptain);


                player.AddAmmo(AmmoType.Nato556, 200);
            }
            else if (player.Role.Type == RoleTypeId.NtfSergeant)
            {
                player.AddItem(ItemType.ArmorCombat);
                player.AddItem(ItemType.GunE11SR);
                player.AddItem(ItemType.KeycardMTFOperative);

                player.AddAmmo(AmmoType.Nato556, 120);
            }
            else
            {
                player.AddItem(ItemType.ArmorCombat);
                player.AddItem(ItemType.GunCrossvec);
                player.AddItem(ItemType.KeycardMTFOperative);

                player.AddAmmo(AmmoType.Nato9, 160);
            }
        });
    }
}