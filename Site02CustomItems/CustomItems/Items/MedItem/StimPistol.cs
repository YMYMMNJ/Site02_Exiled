using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Pickups.Projectiles;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using InventorySystem.Items.Firearms.Attachments;
using InventorySystem.Items.Firearms.BasicMessages;
using LabApi.Features.Wrappers;
using MEC;
using Mirror;
using PlayerRoles;
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using Site02.API.Customeffect;
using Site02.Customeffect;
using UnityEngine;
using YamlDotNet.Serialization;
using CollisionHandler = Exiled.API.Features.Components.CollisionHandler;
using FlashbangProjectile = Exiled.API.Features.Pickups.Projectiles.FlashbangProjectile;
using Respawn = Exiled.API.Features.Respawn;
using Round = Exiled.API.Features.Round;

namespace RailGun.Items
{
    [CustomItem(ItemType.GunCOM15)]
    public class StimPistol : CustomWeapon
    {
        public override uint Id { get; set; } = 23;
        public override string Name { get; set; } = "スティムピストル";

        public override string Description { get; set; } =
            "使い捨ての拳銃。\n" +
            "特殊な弾丸を使用しているため、替えの弾が無い。\n" +
            "あまり遠くへは届かない。\n" +
            "<alpha=#88><size=65%>" +
            "16m以内のヒットした対象に、50AHP、活性化、迅速、再生を付与する。\n" +
            "リロード不可。</size>";

        public override float Weight { get; set; } = 1.5f;
        public override byte ClipSize { get; set; } = 1;
        public override bool ShouldMessageOnGban { get; } = true;
        public override float Damage { get; set; } = 0;
        public float WaveShorteningTime { get; set; } = 0.6f;

        public override AttachmentName[] Attachments { get; set; } = new[]
        {
            AttachmentName.SoundSuppressor,
            AttachmentName.StandardMagJHP,
        };
        public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
        { };

        [Description("Whether or not players will need actual frag grenades in their inventory to use as ammo. If false, the weapon's base ammo type is used instead.")]
        public bool UseFlashbang { get; set; } = true;

        [Description("The speed of grenades when they shoot out of the weapon.")]
        public float GrenadeSpeed { get; set; } = 1.5f;

        [Description("The max duration of the fuse of grenades shot from the weapon. Note, these grenades will always explode immediatly when they collide with something, but this can be used with slow-moving grenades to cause mid-air explosions.")]
        public float FuseTime { get; set; } = 1f;

        [Description("Whether or not the Grenade Launcher will consider modded frag grenades as viable grenades for reloading.")]
        public bool IgnoreModdedGrenades { get; set; } = false;

        private CustomGrenade? loadedCustomGrenade;
        private ProjectileType loadedGrenade = ProjectileType.FragGrenade;

        protected override void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.UnloadingWeapon += OnUnload;
            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.UnloadingWeapon -= OnUnload;
            base.UnsubscribeEvents();
        }
        /// <inheritdoc/>
        protected override void OnAcquired(Exiled.API.Features.Player player, Exiled.API.Features.Items.Item item, bool displayMessage)
        {
            if (!Check(item))
                return;

            item.Is(out Firearm firearm);

            firearm.ClearAttachments();
            Timing.CallDelayed(0.1f, delegate
            {
                firearm.AddAttachment(Attachments);
            });
            base.OnAcquired(player, item, displayMessage);
        }
        protected void OnUnload(UnloadingWeaponEventArgs ev)
        {
            if (Check(ev.Player.CurrentItem))
            {
                ev.IsAllowed = false;
            }
        }
        protected override void OnReloading(ReloadingWeaponEventArgs ev)
        {
            if (!Check(ev.Player.CurrentItem))
                return;

            ev.IsAllowed = false;

            if (UseFlashbang)
            {
                //ev.IsAllowed = false;

                if (!(ev.Player.CurrentItem is Firearm firearm) || firearm.MagazineAmmo >= ClipSize)
                    return;

                foreach (Exiled.API.Features.Items.Item item in ev.Player.Items.ToList())
                {
                    if (item.Type != ItemType.None)
                        continue;

                    ev.Player.DisableEffect(EffectType.Invisible);
                    // ev.Player.Connection.Send(new RequestMessage(ev.Firearm.Serial, RequestType.Reload));
                    return;
                }
            }
        }

        List<CoroutineHandle> CorList = new List<CoroutineHandle>();
        List<RoleTypeId> IgnoredRoleType = new List<RoleTypeId>() { RoleTypeId.Scp173, RoleTypeId.Scp3114};
        protected override void OnShot(ShotEventArgs ev)
        {
            if (!Check(ev.Item))
                return;

            ev.Item.Destroy();

            if (ev.Player.CurrentItem is Firearm firearm)
                firearm.MagazineAmmo -= 1;

            if (ev.Target != null && ev.Distance < 16 && !IgnoredRoleType.Contains(ev.Target.Role.Type))
            {
                ev.Target.ExecuteCustomEffect<Regeneration>(12, 60);
                ev.Target.EnableEffect<Invigorated>(12, true);
                if (ev.Target.GetEffectIntensity<MovementBoost>() < 10)
                {
                    ev.Target.EnableEffect<MovementBoost>(10, 12, true);
                }

                ev.Target.AddAhp(50, 75, 1.5f);
            }

            base.OnShot(ev);
        }
    }
}
