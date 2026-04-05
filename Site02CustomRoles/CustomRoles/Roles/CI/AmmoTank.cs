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
public class AmmoTank : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();


    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Chaos;

    public override uint Id { get; set; } = 24;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ChaosRifleman;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#008F1c>Chaos Insurgency AmmoTank</color>";

    public override string Description { get; set; } =
        $"<alpha=#88><size=70%>" +
        $"- è¨å^íeñÚî†(7.62mm)ÇéùÇ¡ÇƒäJénÇ∑ÇÈÅB\n";
       // $"Passive: [ÉwÉrÅ[ÉäÉO]\n" +
       // $"7.62mmíe, 12/70BackShotíe, 44magnumíeÇÃâÒé˚è„å¿Ç™ëùâ¡ÇµÇƒÇ¢ÇÈÅB";

    public override string CustomInfo { get; set; } = "Chaos Insurgency AmmoTank";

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

        player.ClearAmmo();
        player.ClearItems();
        
        player.SetAmmoLimit(AmmoType.Nato762, 300);
        player.SetAmmoLimit(AmmoType.Ammo12Gauge, 110);
        player.SetAmmoLimit(AmmoType.Ammo44Cal, 100);

        Timing.CallDelayed(1f, delegate
        {
            if (player.Role.Type == RoleTypeId.ChaosRifleman)
            {
                player.AddItem(ItemType.GunAK);
                player.AddItem(ItemType.ArmorCombat);

                player.AddAmmo(AmmoType.Nato762, 300);
            }
            else if (player.Role.Type == RoleTypeId.ChaosMarauder)
            {
                player.AddItem(ItemType.GunShotgun);
                player.AddItem(ItemType.GunRevolver);
                player.AddItem(ItemType.ArmorCombat);

                player.AddAmmo(AmmoType.Ammo12Gauge, 110);
                player.AddAmmo(AmmoType.Ammo44Cal, 100);
            }
            else if (player.Role.Type == RoleTypeId.ChaosRepressor || player.Role.Type == RoleTypeId.ChaosConscript)
            {
                player.AddItem(ItemType.GunLogicer);
                player.AddItem(ItemType.Adrenaline);
                player.AddItem(ItemType.ArmorHeavy);

                player.AddAmmo(AmmoType.Nato762, 300);
            }

            player.AddItem(ItemType.KeycardChaosInsurgency);
            player.AddItem(ItemType.Medkit);
            CustomItem.Get(13u).Give(player, false);
            CustomItem.Get(13u).Give(player, false);
        });
    }
}