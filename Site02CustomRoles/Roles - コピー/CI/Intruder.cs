namespace CustomRoles.Roles;

using System.Collections.Generic;
using System.ComponentModel;
using CustomPlayerEffects;
using CustomRoles.Abilities;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using Exiled.API.Features;
using PlayerStatsSystem;

using MEC;
using Exiled.Events.EventArgs.Player;
using Exiled.API.Enums;
using Exiled.API.Extensions;

[CustomRole(RoleTypeId.ChaosConscript)]
public class Intruder : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();


    public int Chance { get; set; } = 55;

    public StartTeam StartTeam { get; set; } = StartTeam.Guard;

    public override uint Id { get; set; } = 4;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ChaosConscript;

    public override int MaxHealth { get; set; } = 120;

    public override string Name { get; set; } = "<color=#008F1c>Chaos Insurgency Intruder</color>";

    public override string Description { get; set; } =
        $"<size=80%>CIの潜入工作員\nDクラス職員の脱出補助、そしてCI増援部隊との合流があなたの目的だ。</size><alpha=#88><size=70%>\n" +
        $"Passive: 「軽装歩兵」\n" +
        $"へ―ビーアーマー/コンバットアーマーを装備していない間、スタミナが少しづつ回復していく。\n" +
        $"Passive: 「追加装甲」\n" +
        $"ダメージの20%を吸収するAHPを40持っている。</size>";

    public override string CustomInfo { get; set; } = "Chaos Insurgency Intruder";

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
        (CustomAbility)(object)new ScoutMove(),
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

        if (Check(ev.Player) && ev.Attacker is { CurrentItem: { }, IsHuman: true } && ev.Attacker.CurrentItem.Type.IsWeapon(false) && ev.DamageHandler.Type != DamageType.Shotgun && ev.DamageHandler.Type != DamageType.Revolver)
        {
            ev.Amount *= 0.95f;
        }
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.Teleport(RoomType.Hcz079);

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.EnableEffect<MovementBoost>(10, 30);
            player.EnableEffect<DamageReduction>(80, 45);
            player.EnableEffect<SilentWalk>(7, 30);
            player.EnableEffect<BodyshotReduction>(2);

            player.AddItem(ItemType.GunCOM15);
            player.AddItem(ItemType.KeycardZoneManager);
            player.AddItem(ItemType.Adrenaline);
            player.AddItem(ItemType.Painkillers);
            player.AddItem(ItemType.ArmorLight);

            player.AddAmmo(AmmoType.Nato9, 60);

            player.AddAhp(40, player.MaxArtificialHealth + 40, 0, 0.2f);
        });
        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}