namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Handlers;
using MEC;
using Site02.Commands.SubCommands;
using UnityEngine;

[CustomAbility]
public class RescueWorker : ActiveAbility
{
    public override string Name { get; set; } = "レスキュー隊員";

    public override string Description { get; set; } =
        "ALTを押して、自身か仲間を手当てするか切り替える。\n" +
        "仲間を手当てした際、回復量が増加する。";

    public override float Cooldown { get; set; } = 1f;
    public override float Duration { get; set; } = 9999f;

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.UsingItem += OnUsing;
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {

        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.UsingItem -= OnUsing;
        base.UnsubscribeEvents();
    }
    private List<Exiled.API.Features.Player> ActivatePlayer = new List<Exiled.API.Features.Player>();
    private Dictionary<Exiled.API.Features.Player, Exiled.API.Features.Player> HealingPairs = new Dictionary<Exiled.API.Features.Player, Exiled.API.Features.Player>();

    protected void AbilityAdded(Exiled.API.Features.Player player)
    {
        Timing.CallDelayed(3, delegate
        {
            SelectAbility(player);
        });

        base.AbilityAdded(player);
    }

    protected void OnUsing(UsingItemEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (ev.Player.CurrentItem.Type != ItemType.Medkit)
                return;

            if (ActivatePlayer.Contains(ev.Player))
            {
                var nearPlayer = Exiled.API.Features.Player.List
                    .Where(x => x != ev.Player && x.Role.Side == ev.Player.Role.Side && Vector3.Distance(x.Position, ev.Player.Position) <= 2f)
                    .OrderBy(x => Vector3.Distance(x.Position, ev.Player.Position))
                    .FirstOrDefault();

                if (nearPlayer != null)
                {
                    HealingPairs[ev.Player] = nearPlayer;
                    ev.Player.ShowHint($"<size=70%>{nearPlayer.Nickname}を手当て中...</size>");
                }
                else
                {
                    ev.Player.ShowHint($"<size=70%>対象が居ません。</size>");
                    ev.IsAllowed = false;
                }
            }
        }
    }

    protected void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (ev.Player.CurrentItem.Type != ItemType.Medkit)
                return;

            if (ActivatePlayer.Contains(ev.Player) && HealingPairs.TryGetValue(ev.Player, out var nearPlayer))
            {
                if (Vector3.Distance(nearPlayer.Position, ev.Player.Position) <= 2f)
                {
                    nearPlayer.Heal(80);
                    nearPlayer.DisableEffect<Bleeding>();
                    nearPlayer.DisableEffect<Burned>();

                    ev.Player.ShowHint($"<size=70%>{nearPlayer.Nickname}を手当てした。</size>");
                    nearPlayer.ShowHint($"<size=70%>{ev.Player.Nickname}に手当てされた</size>");
                    ev.IsAllowed = false;
                    ev.Item.Destroy();
                }
                else
                {
                    ev.Player.ShowHint($"<size=70%>対象が近くに居なければ手当てできません。</size>");
                    ev.IsAllowed = false;
                }

                HealingPairs.Remove(ev.Player); // 処理完了後に削除
            }
        }
    }


    protected override void AbilityUsed(Exiled.API.Features.Player player)
    {
        Timing.CallDelayed(0.01f, delegate
        {
            if (ActivatePlayer.Contains(player))
            {
                ActivatePlayer.Remove(player);
                player.ShowHint("<size=70%>自身を手当てする。</size>");
            }
            else
            {
                ActivatePlayer.Add(player);
                player.ShowHint("<size=70%>仲間を手当てする。</size>");
            }
        });
    }
}