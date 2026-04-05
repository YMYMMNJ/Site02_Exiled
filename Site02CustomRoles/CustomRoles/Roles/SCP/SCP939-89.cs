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
using Exiled.Loader;
using Exiled.API.Extensions;
using Site02;
using Exiled.Events.Patches.Events.Scp0492;
using Exiled.Events.EventArgs.Scp0492;
using System;
using Exiled.API.Features.Roles;
using System.Linq;
using UnityEngine;
using PlayerRoles.FirstPersonControl.Thirdperson;
using static UnityEngine.GraphicsBuffer;
using Exiled.Events.EventArgs.Map;
using Exiled.API.Structs;
using CustomItems.API;
using Exiled.CustomItems.API.Features;
using InventorySystem.Items.Firearms.Attachments;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp939)]
public class SCP93989 : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 29;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp939;

    public override int MaxHealth { get; set; } = 2700;

    public override string Name { get; set; } = "<color=red>SCP-939-89</color>";

    public override string Description { get; set; } =
        $"<size=80%>小柄な体を生かした奇襲が得意。\n" +
        $"<alpha=#88><size=70%>\n" +
        $"Passive:「小柄」\n" +
        $"体が小さくなり、足音も小さくなり、移動速度が上昇するが\n" +
        $"与ダメージが低下し、HPで受けるダメージとスタミナ消費量も上昇する。\n" +
        $"Passive:「軽装歩兵」\n" +
        $"スタミナが少しづつ回復していく。\n";

    public override string CustomInfo { get; set; } = "SCP-939-53";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 10;

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {
        new ScoutMove(),
    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.Dying += OnDying;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        Exiled.Events.Handlers.Player.Dying -= OnDying;
        base.UnsubscribeEvents();
    }

    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (Check(ev.Player) && ev.Player.HumeShield == 0)
        {
            ev.Amount *= 1.35f;
        }

        if (Check(ev.Attacker))
        {
            ev.Amount *= 0.9f;
        }
    }

    private void OnDying(DyingEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.Player.Scale = new Vector3(1, 1, 1);
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.Scale = new Vector3(0.88f, 0.88f, 0.88f);
        player.EnableEffect<MovementBoost>(10, 0);

        player.Role.Is(out FpcRole scp939);
        scp939.StaminaUsageMultiplier = 1.2f;
    }

    private IEnumerator<float> Insomnia(Player ev)
    {
        // プレイヤーに対応するFpcRoleを辞書に登録

        while (ev.Role.Type == RoleTypeId.Scp0492 && Round.InProgress)
        {
            var nearhuman = Player.List.Where(p => p.IsHuman && Vector3.Distance(p.Position, ev.Position) <= 5f);
            foreach (Player humans in nearhuman)
            {
                if (nearhuman.Count() == 0)
                    yield return Timing.WaitForSeconds(0.5f);

                humans.EnableEffect<AmnesiaItems>(5, false);
                ev.EnableEffect<MovementBoost>((byte)(3 * nearhuman.Count()), 1, false);
            }

            yield return Timing.WaitForSeconds(0.5f);
        }
    }

}