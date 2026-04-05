namespace CustomRoles.Roles;

using System.Collections.Generic;
using System.ComponentModel;
using CustomRoles.Abilities;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;

using Exiled.Events.Handlers;
using PlayerRoles;
using Exiled.API.Features;
using PlayerStatsSystem;

using MEC;
using Exiled.Events.EventArgs.Player;
using System.Linq;

[CustomRole(RoleTypeId.ClassD)]
public class Escapist : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 80;

    public StartTeam StartTeam { get; set; } = StartTeam.ClassD;

    public override uint Id { get; set; } = 13;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ClassD;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#ff8e00>Escapist</color>";

    public override string Description { get; set; } =
        $"<alpha=#88><size=70%>" +
        $"Active[ALT]:「ステップ回避」\n" +
        $"回避を行う。スタミナが少ないと使用できない。\n" +
        $"Active[ALT]:「縄抜けの紐」\n" +
        $"拘束されている時、3回まで抜け出そうと試みれる。\n" +
        $"ゾーンを進むごとに成功確率が減少していく。\n" +
        $"<b>ALTをダブルタップでスキルを変更。</b>" +
        $"</size>";

    public override string CustomInfo { get; set; } = "Escapist";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    /// <inheritdoc/>
    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        new QuickEvasion(),
        new UnCuff(),
    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");

        Exiled.Events.Handlers.Player.RemovingHandcuffs += OnRemovingCuff;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.RemovingHandcuffs -= OnRemovingCuff;
        base.UnsubscribeEvents();
    }

    private void OnRemovingCuff(RemovingHandcuffsEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
        ev.Target.RemoveHandcuffs();
    }
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");
    }
}