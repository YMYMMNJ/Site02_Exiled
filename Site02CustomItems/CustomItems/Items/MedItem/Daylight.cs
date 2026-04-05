using System;
using System.Collections.Generic;
using System.ComponentModel;
using CustomItems;
using CustomItems.API;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using MEC;
using PlayerRoles;
using UnityEngine;
using YamlDotNet.Serialization;

namespace RailGun.Items;

[CustomItem(ItemType.Adrenaline)]
public class Daylight : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 22;
    public override string Name { get; set; } = "「デイライト」";

    public override string Description { get; set; } =
        "<size=85%>2092年に起こると言われる事案に対処するために精製されたワクチン。\n" +
        "精製コストが非常に高く、量産はできないが、\n" +
        "体内の SCP-008 を死滅させ、恒久的に感染を防いでくれる。</size>\n<size=70%>" +
        "<alpha=#88>免疫力 のステータス効果を得る。</size>";
    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItem += OnUsing;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItem -= OnUsing;
        base.UnsubscribeEvents();
    }

    private void OnUsing(UsingItemEventArgs ev)
    {
        if (!Check(ev.Item))
            return;


        Timing.CallDelayed(0.7f, delegate
        {
            ev.Item.Destroy();
            Site02.API.Customeffect.EffectManager.ExecuteCustomEffect<Site02.Customeffect.Immunity>(ev.Player, 0, 1);
        });
    }

}