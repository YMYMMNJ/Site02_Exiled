using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Achievements.Handlers;
using CustomItems;
using CustomItems.API;
using CustomItems.Configs;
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
using PlayerRoles.Spectating;
using UnityEngine;
using YamlDotNet.Serialization;
using static PlayerRoles.Spectating.SpectatableModuleBase;

namespace RailGun.Items;

[CustomItem(ItemType.Coin)]
public class IronCoin : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 19;

    public override string Name { get; set; } = "鉄壁のコイン";

    public override string Description { get; set; } =
        "<size=80%>鉄製のコイン。少し錆びている。</size>\n" +
        "<alpha=#88><size=70%>" +
        "インベントリに存在している間、以下の効果を受け取る。\n" +
        "+ 被ダメージが15%減少。\n" +
        "- 与ダメージが20%減少。" +
        "</size>";

    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    { };

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        base.UnsubscribeEvents();
    }

    private List<Exiled.API.Features.Player> CustomCoinAffectList = new List<Exiled.API.Features.Player>();

    protected void OnHurting(HurtingEventArgs ev)
    {
        return;
        if (ev.Player.HasCustomItem(out var plycitems) && plycitems.Any(x => x.Id == Id))
        {
            ev.Amount *= 0.85f;
        }
        else if (ev.Attacker.HasCustomItem(out var atkcitems) && atkcitems.Any(x => x.Id == Id))
        {
            ev.Amount *= 0.8f;
        }
    }
}