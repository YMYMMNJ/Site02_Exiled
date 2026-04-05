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
using VoiceChat.Networking;
using VoiceChat;

[CustomRole(RoleTypeId.ChaosConscript)]
public class Gunman : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 60 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Chaos;

    public override uint Id { get; set; } = 23;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ChaosRifleman;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#008F1c>Chaos Insurgency Gunman</color>";

    public override string Description { get; set; } =
        $"<size=80%></size>" +
        $"<alpha=#88><size=70%>" +
        $"Passive:「ガンスミス」\n" +
        $"拳銃タイプの武器の威力が25%上昇している。\n" +
        $"それ以外の武器の威力が7%上昇している。" +
        $"";


    public override string CustomInfo { get; set; } = "Chaos Insurgency Gunman";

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
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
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
    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (ev.Player == null || ev.Attacker == null)
            return;

        if (Check(ev.Attacker))
        {
            if (HandGun.ContainsKey(ev.Attacker.CurrentItem.Type))
            {
                ev.Amount *= 1.25f;
            }
            else if (ev.Attacker.CurrentItem.IsWeapon)
            {
                ev.Amount *= 1.07f;
            }
        }
    }

    public static Dictionary<ItemType, float> HandGun = new Dictionary<ItemType, float>
        {
            { ItemType.GunRevolver, 0f },
            { ItemType.GunCom45, 0f },
            { ItemType.GunCOM18, 0f },
            { ItemType.GunCOM15, 0f },
        };
    public static Dictionary<ItemType, float> FullAutoGun = new Dictionary<ItemType, float>
        {
            { ItemType.GunFRMG0, 0f },
            { ItemType.GunLogicer, 0f },
            { ItemType.GunA7, 0f },
            { ItemType.GunAK, 0f },
            { ItemType.GunE11SR, 0f },
            { ItemType.GunFSP9, 0f },
            { ItemType.GunCrossvec, 0f },
        };

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.GunRevolver);
            player.AddAmmo(AmmoType.Ammo44Cal, 48);

            if (player.Role.Type == RoleTypeId.ChaosRifleman)
            {
                player.AddItem(ItemType.GunA7);
                player.AddItem(ItemType.ArmorCombat);

                player.AddAmmo(AmmoType.Nato762, 120);
            }
            else if (player.Role.Type == RoleTypeId.ChaosMarauder)
            {
                player.AddItem(ItemType.GunShotgun);
                player.AddItem(ItemType.ArmorCombat);

                player.AddAmmo(AmmoType.Ammo12Gauge, 54);
            }
            else if (player.Role.Type == RoleTypeId.ChaosRepressor || player.Role.Type == RoleTypeId.ChaosConscript)
            {
                player.AddItem(ItemType.GunLogicer);
                player.AddItem(ItemType.Adrenaline);
                player.AddItem(ItemType.ArmorHeavy);

                player.AddAmmo(AmmoType.Nato762, 200);
            }
        });

        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}