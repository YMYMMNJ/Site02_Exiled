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
public class Stubborn : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();


    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 55 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Chaos;

    public override uint Id { get; set; } = 17;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ChaosMarauder;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#008F1c>Chaos Insurgency Stubborn</color>";

    public override string Description { get; set; } =
        $"<alpha=#88><size=70%>Passive: 「追加装甲」\n" +
        $"ダメージの20%を吸収するAHPを60持つ。";


    public override string CustomInfo { get; set; } = "Chaos Insurgency Stubborn";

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

    };


    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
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

                player.AddAmmo(AmmoType.Nato762, 120);
            }
            else if (player.Role.Type == RoleTypeId.ChaosMarauder)
            {
                player.AddItem(ItemType.GunShotgun);
                player.AddItem(ItemType.GunRevolver);
                player.AddItem(ItemType.ArmorCombat);

                player.AddAmmo(AmmoType.Ammo12Gauge, 56);
                player.AddAmmo(AmmoType.Ammo44Cal, 48);
            }
            else if (player.Role.Type == RoleTypeId.ChaosRepressor || player.Role.Type == RoleTypeId.ChaosConscript)
            {
                player.AddItem(ItemType.GunLogicer);
                player.AddItem(ItemType.Adrenaline);
                player.AddItem(ItemType.ArmorHeavy);

                player.AddAmmo(AmmoType.Nato762, 200);
            }

            player.AddItem(ItemType.KeycardChaosInsurgency);
            player.AddItem(ItemType.Medkit);
            CustomItem.Get(9u).Give(player, false);
            CustomItem.Get(9u).Give(player, false);
            player.AddAhp(60, player.MaxArtificialHealth + 60, 0, 0.2f);
        });

        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}