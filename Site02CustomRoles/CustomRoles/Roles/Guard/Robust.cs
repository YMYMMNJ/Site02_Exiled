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

[CustomRole(RoleTypeId.ChaosConscript)]
public class Robust : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();


    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 60;

    public StartTeam StartTeam { get; set; } = StartTeam.Guard;

    public override uint Id { get; set; } = 18;

    public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;

    public override int MaxHealth { get; set; } = 105;

    public override string Name { get; set; } = "<color=#5B6370>Keeper</color>";

    public override string Description { get; set; } =
        $"<alpha=#88><size=70%>Passive: 「追加装甲」\n" +
        $"ダメージの15%を吸収するAHPを30持つ。";

    public override string CustomInfo { get; set; } = "Facility Guard Keeper";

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

        Timing.CallDelayed(1f, delegate
        {

            player.AddItem(ItemType.GunFSP9);
            player.AddItem(ItemType.Radio);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.GrenadeFlash);
            player.AddItem(ItemType.KeycardGuard);
            player.AddItem(ItemType.Medkit);
            player.AddAmmo(AmmoType.Nato9, 60);
            player.AddAhp(30, player.MaxArtificialHealth + 30, 0, 0.15f);
        });

        player.Scale = new UnityEngine.Vector3(1.07f, 1.07f, 1.07f);
    }
}