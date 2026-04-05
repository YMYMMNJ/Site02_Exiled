using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using MEC;
using PlayerRoles;
using UnityEngine;
using YamlDotNet.Serialization;

namespace RailGun.Items;

[CustomItem(ItemType.Medkit)]
public class AmmoPack1270andMagunum : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 15;

    public override string Name { get; set; } = "小型弾薬箱(Shotshell & 44Mag)";

    public override string Description { get; set; } =
        "<size=80%>無理に詰め込まれているせいで今にも溢れ出しそうだ...</size>\n" +
        "<alpha=#88><size=70%>" +
        "Tを押して使用すると、ショットシェルと44マグナム弾が辺りに散らばる。" +
        "</size>";

    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;
    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    { };


    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.DroppingItem += OnDropping;
        Exiled.Events.Handlers.Player.UsingItem += OnUsing;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.DroppingItem -= OnDropping;
        Exiled.Events.Handlers.Player.UsingItem -= OnUsing;
        base.UnsubscribeEvents();
    }

    protected void OnUsing(UsingItemEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        ev.IsAllowed = false;
        ev.Item.Destroy();

        for (int i = 0; i < 4; i++)
        {
            Pickup.CreateAndSpawn(ItemType.Ammo12gauge, ev.Player.Position, ev.Player.Rotation);
            Pickup.CreateAndSpawn(ItemType.Ammo44cal, ev.Player.Position, ev.Player.Rotation);
        }
    }

    protected override void OnDropping(DroppingItemEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        if (ev.IsThrown)
        {
            ev.IsAllowed = false;
            ev.Item.Destroy();

            for (int i = 0; i < 4; i++)
            {
                Pickup.CreateAndSpawn(ItemType.Ammo12gauge, ev.Player.Position, ev.Player.Rotation);
                Pickup.CreateAndSpawn(ItemType.Ammo44cal, ev.Player.Position, ev.Player.Rotation);
            }
        }
    }
}