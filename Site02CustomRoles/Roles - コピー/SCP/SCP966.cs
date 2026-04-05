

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

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp0492)]
public class SCP966 : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();

    public static List<Player> CanSee = new();

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 55 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 12;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp0492;

    public override int MaxHealth { get; set; } = 800;

    public override string Name { get; set; } = "<color=red>SCP-966</color>";

    public override string Description { get; set; } =
        $"<size=80%>体は脆く動きも鈍いが、不可視の体を持つ。\n" +
        $"<alpha=#88><size=70%>\n" +
        $"Passive: 「不可視の存在」\n" +
        $"肉眼では姿が見えない。\n" +
        $"Passive: 「不眠症」\n" +
        $"近くの人間に対して、一部の行動を封じることができる。\n</size>";

    public override string CustomInfo { get; set; } = "SCP-966";



    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 10;

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {

    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.Dying += OnDying;
        Exiled.Events.Handlers.Scp0492.ConsumedCorpse += OnConsumed;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        Exiled.Events.Handlers.Player.ChangingRole -= OnChanging;
        Exiled.Events.Handlers.Player.Dying -= OnDying;
        Exiled.Events.Handlers.Scp0492.ConsumedCorpse -= OnConsumed;
        base.UnsubscribeEvents();
    }

    private void OnConsumed(ConsumedCorpseEventArgs ev)
    {
        if (Check(ev.Player))
            ev.ConsumeHeal = 80;
    }
    private void OnChanging(ChangingRoleEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (ev.Player.Role.Is(out FpcRole scp966))
            {
                scp966.IsInvisibleFor.Clear();
                CanSee.Clear();
            }

            if (CustomAbilities != null)
            {
                foreach (CustomAbility customAbility in CustomAbilities)
                {
                    customAbility.RemoveAbility(ev.Player);
                }
            }
        }
    }
    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (Check(ev.Attacker))
        {
            ev.Amount = 40f;
        }
    }
    private void OnDying(DyingEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
        Cassie.MessageTranslated("SCP 9 6 6 successfully TERMINATED", "SCP-966の無力化に成功しました。");
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");


        player.Teleport(DoorType.GR18Inner);
        foreach (var GR18 in Exiled.API.Features.Doors.BasicDoor.List.Where(x => x.Type == DoorType.GR18Gate || x.Type == DoorType.GR18Inner))
        {
            GR18.Lock(15, DoorLockType.AdminCommand);
        }

        player.EnableEffect<Slowness>(30, 0);
        player.Scale = new UnityEngine.Vector3(1.06f, 1.16f, 1.06f);

        activeHoTs[player] = Timing.RunCoroutine(Insomnia(player));
        IEnumerator<float> Insomnia(Player ev)
        {
            while (ev.Role.Type == RoleTypeId.Scp0492 && Round.InProgress)
            {
                var InvisibleTarget = Player.List.Where(p => p.IsHuman);
                foreach( var Target in InvisibleTarget)
                {
                    if (ev.Role.Is(out FpcRole scp966))
                    {
                        if (Warhead.IsDetonated)
                        {
                            scp966.IsInvisibleFor.Clear();
                            yield break;
                        }

                        if (!CanSee.Contains(Target))
                        {
                            scp966.IsInvisibleFor.Add(Target);
                        }
                        else if (CanSee.Contains(Target))
                        {
                            scp966.IsInvisibleFor.Remove(Target);
                        }
                    }
                }

                var nearhuman = Player.List.Where(p => p.IsHuman && Vector3.Distance(p.Position, ev.Position) <= 5f);
                foreach (Player humans in nearhuman)
                {
                    if (nearhuman.Count() == 0)
                        yield return Timing.WaitForSeconds(1);

                    humans.EnableEffect<AmnesiaItems>(5, false);
                    player.EnableEffect<MovementBoost>((byte)(3 * nearhuman.Count()), 1, false);
                }

                yield return Timing.WaitForSeconds(1);
            }
        }
        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, 0, 10f, 0f, true);
    }
}