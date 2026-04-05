using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Achievements.Handlers;
using CustomItems;
using CustomItems.API;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems;
using Exiled.CustomItems.API.EventArgs;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using MEC;
using PlayerRoles;
using UnityEngine;
using YamlDotNet.Serialization;
using static PlayerRoles.Spectating.SpectatableModuleBase;

namespace RailGun.Items;

[CustomItem(ItemType.Coin)]
public class PolishedCoin : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 20;

    public override string Name { get; set; } = "綺麗なコイン";

    public override string Description { get; set; } =
        "<size=80%>傷一つ無いコイン。</size>\n" +
        "<alpha=#88><size=70%>" +
        "インベントリに存在している間、以下の効果を受け取る。\n" +
        "+ 与ダメージが5%増加。\n" +
        "+ 被ダメージが5%減少。" +
        "</size>";

    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    { };

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ItemRemoved += OnRemoved;
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ItemRemoved -= OnRemoved;
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        base.UnsubscribeEvents();
    }

    private List<Exiled.API.Features.Player> CustomCoinAffectList = new List<Exiled.API.Features.Player>();

    protected override void OnAcquired(Exiled.API.Features.Player player, Exiled.API.Features.Items.Item item, bool displayMessage)
    {
        item.Scale = new Vector3(1, 2, 1);
        CustomCoinAffectList.Add(player);

        base.OnAcquired(player, item, displayMessage);
    }
    protected override void OnOwnerDying(OwnerDyingEventArgs ev)
    {
        UnList(ev.Player);
        base.OnOwnerDying(ev);
    }
    protected override void OnOwnerHandcuffing(OwnerHandcuffingEventArgs ev)
    {
        UnList(ev.Player);
        base.OnOwnerHandcuffing(ev);
    }
    protected override void OnOwnerChangingRole(OwnerChangingRoleEventArgs ev)
    {
        UnList(ev.Player);
        base.OnOwnerChangingRole(ev);
    }
    private void OnRemoved(ItemRemovedEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        CustomCoinAffectList.Remove(ev.Player);
    }

    private void UnList(Exiled.API.Features.Player player)
    {
        CustomCoinAffectList.Remove(player);
    }

    private void OnHurting(HurtingEventArgs ev)
    {
        return;
        if (ev.Player.HasCustomItem(out var plycitems) && plycitems.Any(x => x.Id == Id))
        {
            ev.Amount *= 0.95f;
        }
        else if (ev.Attacker.HasCustomItem(out var atkcitems) && atkcitems.Any(x => x.Id == Id))
        {
            ev.Amount *= 1.05f;
        }
    }
}