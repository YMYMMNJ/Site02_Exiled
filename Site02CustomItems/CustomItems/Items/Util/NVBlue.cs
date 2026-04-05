using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CustomItems;
using CustomItems.API;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Roles;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using InventorySystem.Items.Usables;
using MEC;
using PlayerRoles;
using UnityEngine;
using YamlDotNet.Serialization;
using Player = Exiled.Events.Handlers.Player;
using APIPlayer = Exiled.API.Features.Player;
using Exiled.Events.EventArgs.Server;
using Exiled.API.Features.Toys;
using AdminToys;
using CustomRoles.Roles;
using Exiled.Events.EventArgs.Scp1344;
using ProjectMER.Features.Objects;
using PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers;
using InventorySystem.Items.Usables.Scp1344;
using UnityEngine.Assertions.Must;
using ProjectMER.Features.Extensions;
using LabApi.Features.Wrappers;
using YamlDotNet.Core.Tokens;
using Exiled.Events.EventArgs.Scp173;
using Exiled.CustomItems.API.EventArgs;
using CustomItems.Configs;
using Site02.Customeffect;
using Site02.API.Customeffect;
using NightVision = Site02.Customeffect.NightVision;

namespace RailGun.Items;

[CustomItem(ItemType.SCP1344)]
public class NVBlue : Exiled.CustomItems.API.Features.CustomItem
{
    /// <inheritdoc/>
    public override uint Id { get; set; } = 21;
    /// <inheritdoc/>
    public override string Name { get; set; } = "暗視ゴーグル (青)";

    /// <inheritdoc/>
    public override string Description { get; set; } = 
        "<size=90%>暗闇の中でもはっきりと視界を得るための装置。\n</size>" +
        "<alpha=#88><size=70%>SCP-966を視認することができる。\n" +
        "SCP-1344着用時の効果を得ることができる。\n" +
        "停電時、SCP-096/SCP-173を視認することができる。</size>";

    /// <inheritdoc/>
    public override float Weight { get; set; } = 1f;

    /// <inheritdoc/>
    public override bool ShouldMessageOnGban { get; } = true;

    /// <inheritdoc/>
    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    string NVModel = "1NightVisionBlueModel";
    string NvLight = "1NVBlueLight";
    /// <inheritdoc/>
    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Scp1344.ChangingStatus += OnChangingGoggle;
        Exiled.Events.Handlers.Scp1344.ChangedStatus += OnChangedGoggle;
        Exiled.Events.Handlers.Player.ChangingRole += OnChangingRole;
        Exiled.Events.Handlers.Player.Spawned += OnSpawned;

        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Scp1344.ChangingStatus -= OnChangingGoggle;
        Exiled.Events.Handlers.Scp1344.ChangedStatus -= OnChangedGoggle;
        Exiled.Events.Handlers.Player.ChangingRole -= OnChangingRole;
        Exiled.Events.Handlers.Player.Spawned -= OnSpawned;

        base.UnsubscribeEvents();
    }

    public Dictionary<APIPlayer, SchematicObject> lights = new();
    public List<CoroutineHandle> cor = new();
    protected void OnChangingGoggle(ChangingStatusEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        if (ev.Player == Exiled.API.Features.Server.Host)
            return;

        if (ev.Scp1344StatusNew == InventorySystem.Items.Usables.Scp1344.Scp1344Status.Activating)
        {
            if (ev.Player.IsAffectingCustomEffect<NightVision>())
            {
                ev.IsAllowed = false;
                return;
            }

            ev.Scp1344StatusNew = Scp1344Status.Stabbing;

            lights[ev.Player] = Site02.API.GlowObjects.AddPlayerDecorate(ev.Player, NvLight, false, true);
            Site02.API.GlowObjects.AddPlayerDecorateForBody(ev.Player, NVModel, true, false);
        }
        else if (ev.Scp1344StatusNew == Scp1344Status.Dropping && ev.Scp1344StatusOld == InventorySystem.Items.Usables.Scp1344.Scp1344Status.Active)
        {
            ev.Scp1344StatusNew = Scp1344Status.Idle;

            Timing.CallDelayed(0.1f, () =>
            {
                var curitem = ev.Player.CurrentItem;
                ev.Player.CurrentItem = ev.Item;
                ev.Player.CurrentItem = curitem;
            });
            Timing.CallDelayed(0.15f, () =>
            {
                ev.Player.ShowHint(string.Empty, 0.1f);
            });

            Site02.AudioClips.CreateForPlayer(ev.Player, "DeActivateNV", 6, 6, 0.5f);
            Site02.API.GlowObjects.RemovePlayerDecorate(ev.Player, NvLight);
            Site02.API.GlowObjects.RemovePlayerDecorate(ev.Player, NVModel);
            Site02.API.Customeffect.EffectManager.RemoveCustomEffect<NightVision>(ev.Player);
            ev.Player.DisableEffect<CustomPlayerEffects.Scp1344>();
            lights.Remove(ev.Player);
        }
    }

    protected void OnChangedGoggle(ChangedStatusEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        if (ev.Scp1344Status == InventorySystem.Items.Usables.Scp1344.Scp1344Status.Active)
        {
            Site02.API.Customeffect.EffectManager.ExecuteCustomEffect<NightVision>(ev.Player, 0, 1);
            Timing.CallDelayed(1f, delegate
            {
                ev.Player.DisableEffect<Blindness>();
                Site02.AudioClips.CreateForPlayer(ev.Player, "ActivateNV", 6, 6);
            });
        }
    }

    protected void OnChangingRole(ChangingRoleEventArgs ev)
    {
        if (!Check(ev.Player) || ev.Player == Exiled.API.Features.Server.Host)
            return;

        Site02.AudioClips.CreateForPlayer(ev.Player, "DeActivateNV", 6, 6, 0.5f);
        Site02.API.GlowObjects.RemovePlayerDecorate(ev.Player, NvLight);
        Site02.API.GlowObjects.RemovePlayerDecorate(ev.Player, NVModel);
        lights.Remove(ev.Player);
    }
    protected void OnSpawned(SpawnedEventArgs ev)
    {
        if (Check(ev.Player))
            return;

        if (lights.TryGetValue(ev.Player, out var light))
        {
            if (light != null)
            {
                CullingExtensions.DestroySchematic(ev.Player, light);
            }
            else
            {
                lights.Remove(ev.Player);
            }
        }
    }
}