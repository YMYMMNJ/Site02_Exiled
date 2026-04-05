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
using UnityEngine;
using YamlDotNet.Serialization;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using Cassie = Exiled.API.Features.Cassie;
using Site02.Customeffect;
using MEC;

namespace RailGun.Items;

[CustomItem(ItemType.SCP1853)]
public class SCP008Ampoule : Exiled.CustomItems.API.Features.CustomItem
{
    public float SaveAHP;


    public override uint Id { get; set; } = 4;

    public override string Name { get; set; } = "アンプル";

    public override string Description { get; set; } = "<alpha=#88><size=70%>???</size>";

    //ラベルが掠れてよく読めない...

    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    public bool IsUsedAmpoule = false;

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsing;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsing;
        base.UnsubscribeEvents();
    }

    private void OnUsing(UsingItemCompletedEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        int SaveRoundID = Site02.Component.Component.RoundID;
        ev.Player.DisableEffect<Scp1853>();
        Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(ev.Player, 0, 20, 8);
        if (Site02.RandomEvents.RandomEventChance.NextEv != 1)
        {
            if (Exiled.API.Features.Warhead.IsInProgress)
            {
                Cassie.MessageTranslated("danger, scp 0 0 8 leak has been confirmed. ", translation: "危険、SCP-008の漏洩が確認されました。");
            }
            else
            {
                Cassie.MessageTranslated("danger, scp 0 0 8 leak has been confirmed. Alpha warhead emergency detonation sequence will be initiated.", translation: "危険、SCP-008の漏洩が確認されました。間もなく核弾頭緊急爆破シーケンスが開始されます。");

                Timing.CallDelayed(25, delegate
                {
                    if (SaveRoundID == Site02.Component.Component.RoundID)
                    {
                        if (!Exiled.API.Features.Warhead.IsInProgress && !Exiled.API.Features.Warhead.AutoDetonate)
                        {
                            Cassie.MessageTranslated("Alpha warhead emergency detonation sequence has been stopped by unknown", translation: "不明 によって核弾頭緊急爆発シーケンスが停止されました。");

                            Exiled.API.Features.Warhead.Stop();
                        }
                    }
                });
            }
        }
    }
}