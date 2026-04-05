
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
using PluginAPI.Core.Zones.Light.Rooms;

[CustomRole(RoleTypeId.Scientist)]
public class FieldAgent : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();


    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 80 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Scientist;

    public override uint Id { get; set; } = 14;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scientist;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#FFFF7C>Field Agent</color>";

    public override string Description { get; set; } =
        $"<alpha=#88><size=70%>" +
        $"Passive:「救難信号」\n" +
        $"脱出成功時、自陣営の制圧率が有利だった場合次の増援到着時間を短縮する。\n" +
        $"Passive:「スニーキー・ピート」\n" +
        $"スニーク移動時、移動速度が上昇する。";

    public override string CustomInfo { get; set; } = "Field Agent";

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
        (CustomAbility)(object)new SOS(),
        (CustomAbility)(object)new SneakyPete(),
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

        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.Adrenaline);
            player.AddItem(ItemType.Painkillers);
            player.AddItem(ItemType.KeycardScientist);
            player.AddItem(ItemType.GunCOM15);
        });
        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}