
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

[CustomRole(RoleTypeId.Scientist)]
public class ChiefResearcher : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();


    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 80;

    public StartTeam StartTeam { get; set; } = StartTeam.Scientist;

    public override uint Id { get; set; } = 5;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scientist;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#FFFF7C>Zone Manager</color>";

    public override string Description { get; set; } =
        //$"<size=80%>軽度収用区画を監督している職員。" +
        $"<alpha=#88><size=70%>区画管理者キーカードを持っている。</size>";

    public override string CustomInfo { get; set; } = "Zone Manager";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
        DynamicSpawnPoints = new List<DynamicSpawnPoint>
        {
            new()
            {
                Location = SpawnLocationType.InsideLczCafe,
            },
        },
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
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

        player.ClearItems();

        Timing.CallDelayed(0.1f, delegate
        {
            if (player.CurrentRoom.Type == RoomType.LczCheckpointA || player.CurrentRoom.Type == RoomType.LczCheckpointB)
            {
                player.Teleport(RoomType.LczPlants);
            }
        });
        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.Adrenaline);
            player.AddItem(ItemType.Painkillers);
            player.AddItem(ItemType.KeycardZoneManager);
        });
    }
}