using System.Collections.Generic;
using System.ComponentModel;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using UnityEngine;
using YamlDotNet.Serialization;

namespace RailGun.Items;

[CustomItem(ItemType.GunCom45)]
public class Com6666Gun : CustomWeapon
{
    public override uint Id { get; set; } = 6666;
    [YamlIgnore]

    public override string Name { get; set; } = "Com-6666";


    public override string Description { get; set; } = "怖じよ！恐れよ！かの悪魔の子はバランスを崩壊の道へと誘うのだ！\n<alpha=#88><size=70%>へっ！きたねぇ花火だ</size>";


    public override float Weight { get; set; } = 3.25f;


    public override byte ClipSize { get; set; } = byte.MaxValue;


    public override bool ShouldMessageOnGban { get; } = true;

    public override float Damage { get; set; }

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};


    [Description("The amount of extra damage this weapon does, as a multiplier.")]
    protected override void OnShot(ShotEventArgs ev)
    {
        ExplosiveGrenade val = (ExplosiveGrenade)Exiled.API.Features.Items.Item.Create((ItemType)25, (Exiled.API.Features.Player)null);
        for (int i = 0; i < 1; i++)
        {
            val.FuseTime = 0.1f;
            RaycastHit raycastHit = ev.RaycastHit;
            val.SpawnActive(((RaycastHit)(raycastHit)).point, ev.Player);
        }

        // ev.Firearm.Ammo = byte.MaxValue;
    }
}