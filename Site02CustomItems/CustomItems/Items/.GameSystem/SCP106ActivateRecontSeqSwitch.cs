using System;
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
using Exiled.API.Features.Spawn;
using Exiled.CustomItems;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using InventorySystem.Items.Radio;
using MEC;
using PlayerRoles;
using PlayerRoles.Spectating;
using Site02.Info;
using Site02.PlayerStatus;
using UnityEngine;
using YamlDotNet.Serialization;
using Log = Exiled.API.Features.Log;

namespace RailGun.Items.GameSystem;

[CustomItem(ItemType.Medkit)]
public class SCP106ActivateRecontSeqSwitch : Exiled.CustomItems.API.Features.CustomItem
{
    
    public override uint Id { get; set; } = 20001;

    public override string Name { get; set; } = "SCP-106再収用シーケンス作動スイッチ";

    public override string Description { get; set; } = 
        "<alpha=#88><size=70%>" +
        $"どうしてお前がこれを持っているんだ？" +
        "</size>";

    public override float Weight { get; set; } = 2f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.SearchingPickup += OnPickingUp;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.SearchingPickup -= OnPickingUp;
        base.UnsubscribeEvents();
    }

    string FailMessage { get; set; }

    int NeedEngaged = 1;
    int EngagedGenerator = 1;

    public void OnPickingUp(SearchingPickupEventArgs ev)
    {
        if (!Check(ev.Pickup))
            return;

        FailMessage = string.Empty;

        EngagedGenerator = Generator.List.Count(x => x.IsEngaged);

        bool isSacrificed = Site02.PlayerStatus.RecontTimers.IsSacrificed;
        bool isActivated = Site02.PlayerStatus.RecontTimers.IsCalledSequence;
        bool isAutoActivated = Site02.PlayerStatus.RecontTimers.RemainRecontTime < DateTime.Now;
        bool hasEnoughGenerators = EngagedGenerator >= NeedEngaged;
        bool AreLightsOff = ev.Player.CurrentRoom.AreLightsOff;
        bool scp106Exists = Exiled.API.Features.Player.List.Any(x => x.Role.Type == RoleTypeId.Scp106);

        if (isSacrificed && !isActivated && !isAutoActivated && hasEnoughGenerators && !AreLightsOff && scp106Exists)
        {
            ManualActivate();
        }
        else
        {
            FailMessage = BuildFailMessage(isSacrificed, isActivated, isAutoActivated,  hasEnoughGenerators, AreLightsOff, scp106Exists);
            ev.Player.ShowHint($"<color=red><size=90%>{FailMessage}</size></color>");
        }

        ev.IsAllowed = false;
    }

    private void ManualActivate()
    {
        RecontTimers.AddTime(0, "再収用シーケンスが手動で実行された。");
        RecontTimers.Recont(1);
    }

    private string BuildFailMessage(bool isSacrificed, bool isActivated, bool isAutoActivated , bool hasEnoughGenerators, bool lightsOff, bool scp106Exists)
    {
        if (isActivated || isAutoActivated)
            return "実行済み。";

        List<string> reasons = new List<string>();
        if (!isSacrificed)
            reasons.Add("誘き寄せるのに必要な人間が用意されていない。");

        if (!hasEnoughGenerators)
            reasons.Add($"非常用発電機が <b>{NeedEngaged}</b> 台以上起動していない。");

        if (lightsOff)
            reasons.Add("電力が供給されていない。");

        if (!scp106Exists)
            reasons.Add("<b>SCP-106はこの施設内に居ない。</b>");

        return string.Join("\n", reasons);
    }
}