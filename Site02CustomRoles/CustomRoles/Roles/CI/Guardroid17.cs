namespace CustomRoles.Roles;

using System.Collections.Generic;
using System.ComponentModel;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using Exiled.API.Features;

using MEC;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using System.Security.Permissions;
using Exiled.Events.EventArgs.Player;
using System;
using PlayerRoles.PlayableScps.Scp173;
using Exiled.Events.Handlers;
using Player = Exiled.API.Features.Player;
using Exiled.API.Features.Roles;
using Scp173Role = Exiled.API.Features.Roles.Scp173Role;
using LabApi.Events.Arguments.Scp096Events;
using Exiled.Events.EventArgs.Scp096;
using CustomRoles.Abilities;

[CustomRole(RoleTypeId.ChaosRifleman)]
public class Guardroid17 : CustomRole, ICustomRole
{

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Chaos;

    public override uint Id { get; set; } = 32;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ChaosRifleman;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#008F1c>Guardroid17</color>";

    public override string Description { get; set; } =
        $"<alpha=#88><size=70%>" +
        $"Passive: 「人造人間」\n" +
        $"受けるダメージを20%軽減する。\n" +
        $"\n" +
        $"Passive: 「生命維持装置」\n" +
        $"体力が僅かに回復していく。";

    public override string CustomInfo { get; set; } = "Guardroid17";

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
        new TheAndroid(),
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

    protected override void RoleRemoved(Player player)
    {
        base.RoleRemoved(player);
    }
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(player, 0, -400, 2);

            player.AddItem(ItemType.GunAK);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.KeycardChaosInsurgency);
            player.AddItem(ItemType.Medkit);
            player.AddItem(ItemType.Painkillers);
            player.AddItem(ItemType.Adrenaline);
            player.AddAmmo(AmmoType.Nato762, 120);
        });
    }
}