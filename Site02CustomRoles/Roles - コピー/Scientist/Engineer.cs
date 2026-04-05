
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
using PlayerRoles.Spectating;
using Exiled.CustomItems.API.Features;

[CustomRole(RoleTypeId.Scientist)]
public class Engineer : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 70 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Scientist;

    public override uint Id { get; set; } = 20;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scientist;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#FFFF7C>Engineer</color>";

    public override string Description { get; set; } =
        $"<alpha=#88><size=70%>" +
        $"- メンテナンス用デバイスを持って開始する。\n" +
        $"Passive:「ラバーブーツ」\n" +
        $"テスラゲート, MicroHID, Jailbirdから受けるダメージを50%軽減する。\n" +
        $"また、テスラゲートに検知されなくなる。";

    public override string CustomInfo { get; set; } = "Engineer";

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

    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging;
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        Exiled.Events.Handlers.Player.TriggeringTesla += OnTriggering;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.ChangingRole -= OnChanging;
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        Exiled.Events.Handlers.Player.TriggeringTesla -= OnTriggering;
        base.UnsubscribeEvents();
    }
    private void OnHurting(HurtingEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.DamageHandler.Type == DamageType.Tesla || ev.DamageHandler.Type == DamageType.MicroHid || ev.DamageHandler.Type == DamageType.Jailbird)
        {
            ev.Amount *= 0.5f;
        }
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
    private void OnTriggering(TriggeringTeslaEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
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
            CustomItem.Get(11U).Give(player, false);
        });
        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}