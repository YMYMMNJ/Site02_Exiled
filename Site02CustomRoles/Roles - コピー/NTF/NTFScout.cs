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
using PluginAPI.Core;

[CustomRole(RoleTypeId.NtfSpecialist)]
public class NTFScout : CustomRole, ICustomRole
{

    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 50 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Ntf;

    public override uint Id { get; set; } = 9;

    public override RoleTypeId Role { get; set; } = RoleTypeId.NtfSpecialist;

    public override int MaxHealth { get; set; } = 105;

    public override string Name { get; set; } = "<color=#0096FF>Nine Tailed Fox Scout</color>";

    public override string Description { get; set; } =
        //$"<size=80%>訓練により持久力が強化された斥候兵。</size><alpha=#88><size=70%>\n" +
        $"<alpha=#88><size=70%>" +
        $"Active[ALT]: 「ステップ回避」\n" +
        $"ステップ回避を行う。スタミナが少ないと使用できない。\n" +
        $"Passive: 「軽装歩兵」\n" +
        $"へ―ビーアーマー/コンバットアーマーを装備していない間、スタミナが少しづつ回復していく。</size>";

    public override string CustomInfo { get; set; } = "Nine-Tailed Fox Scout";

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
        (CustomAbility)(object)new QuickEvasion(),
        (CustomAbility)(object)new ScoutMove(),
    };
    protected override void SubscribeEvents()
    {
        Exiled.API.Features.Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.API.Features.Log.Debug($"{Name} unloading events.");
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
        Exiled.API.Features.Log.Debug($"{Name}: Setting Max AHP and Decay");
        // Please work

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.GunCrossvec);
            player.AddItem(ItemType.GunCOM18);
            player.AddItem(ItemType.Radio);
            player.AddItem(ItemType.GrenadeHE);
            player.AddItem(ItemType.Painkillers);
            player.AddItem(ItemType.ArmorLight);

            player.AddAmmo(AmmoType.Nato556, 40);
            player.AddAmmo(AmmoType.Nato9, 90);

            if (player.Role.Type == RoleTypeId.NtfCaptain || player.Role.Type == RoleTypeId.NtfSpecialist)
            {
                player.AddItem(ItemType.KeycardMTFCaptain);
            }
            else
            {
                player.AddItem(ItemType.KeycardMTFOperative);
            }
        });

        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}