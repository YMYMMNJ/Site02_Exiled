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
public class NTFWatchdog : CustomRole, ICustomRole
{

    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 50;

    public StartTeam StartTeam { get; set; } = StartTeam.Ntf;

    public override uint Id { get; set; } = 10;

    public override RoleTypeId Role { get; set; } = RoleTypeId.NtfPrivate;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#0096FF>Nine Tailed Fox Watchdog</color>";

    public override string Description { get; set; } =
        $"<size=80%>施設の警備システムにアクセスする機器を装備している兵士。</size>\n" +
        $"<alpha=#88><size=70%>" +
        $"- セキュリティデバイスを持って開始する。";
    public override string CustomInfo { get; set; } = "Nine-Tailed Fox Watchdog";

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
        Exiled.API.Features.Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.GunCOM18);
            player.AddItem(ItemType.Medkit);
            CustomItem.Get(5U).Give(player, false);


            if (player.Role.Type == RoleTypeId.NtfCaptain || player.Role.Type == RoleTypeId.NtfSpecialist)
            {
                player.AddItem(ItemType.GunFRMG0);
                player.AddItem(ItemType.KeycardMTFCaptain);
                player.AddItem(ItemType.GrenadeHE);
                player.AddItem(ItemType.ArmorHeavy);

                player.AddAmmo(AmmoType.Nato556, 200);
                player.AddAmmo(AmmoType.Nato9, 60);
            }
            else
            {
                player.AddItem(ItemType.GunE11SR);
                player.AddItem(ItemType.KeycardMTFOperative);
                player.AddItem(ItemType.GrenadeHE);
                player.AddItem(ItemType.ArmorCombat);

                player.AddAmmo(AmmoType.Nato556, 120);
                player.AddAmmo(AmmoType.Nato9, 60);
            }
        });
    }
}