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
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using UnityEngine;
using YamlDotNet.Serialization;
using CollisionHandler = Exiled.API.Features.Components.CollisionHandler;
using FlashbangProjectile = Exiled.API.Features.Pickups.Projectiles.FlashbangProjectile;
using Respawn = Exiled.API.Features.Respawn;
using Round = Exiled.API.Features.Round;

namespace RailGun.Items
{
    [CustomItem(ItemType.GunCOM15)]
    public class FlareGun : CustomWeapon
    {
        public override uint Id { get; set; } = 3;
        public override string Name { get; set; } = "信号拳銃";

        public override string Description { get; set; } = "使い捨ての信号拳銃。\n特殊な弾丸を使用しているため、替えの弾が無い。\n<alpha=#88><size=65%>発射された弾丸の近くに居るプレイヤーの目を眩ませ、火傷を負わせる。\n地上で空に向けて使用すると自陣営のトークンを得る。\nリロード不可。</size>";

        public override float Weight { get; set; } = 1.5f;
        public override byte ClipSize { get; set; } = 1;
        public override bool ShouldMessageOnGban { get; } = true;
        public override float Damage { get; set; }
        public float DamageMultiplier { get; set; } = 0f;
        public int AddTicketAmount { get; set; } = 9;
        public int AddTokenAmount { get; set; } = 1;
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
        readonly float destroyTime = 8;
        protected override void OnShooting(ShootingEventArgs ev)
        {
            if (!Check(ev.Item))
                return;

            ev.IsAllowed = false;

            ev.Item.Destroy();

            if (ev.Player.CurrentItem is Firearm firearm)
                firearm.MagazineAmmo -= 1;

            FlashbangProjectile projectile;
            switch (loadedGrenade)
            {
                default:
                    projectile = (FlashbangProjectile)ev.Player.ThrowGrenade(ProjectileType.Flashbang).Projectile;
                    projectile.FuseTime = destroyTime + 1;
                    /*
                    expgre = (ExplosiveGrenade)ev.Player.ThrowGrenade(ProjectileType.Flashbang);
                    expgre.FuseTime = 20;
                    
                    expgre = (ExplosiveGrenade)Exiled.API.Features.Items.Item.Create(ItemType.GrenadeFlash);
                    expgre.FuseTime = 90;
                    expgre.SpawnActive(ev.Player.Position, ev.Player);

                    expgre.Throw();
                    projectile = proj.Projectile;
                    */
                    break;
            }

            // projectile.GameObject.AddComponent<CollisionHandler>().Init(ev.Player.GameObject, projectile.Base);
            SchematicObject scm = ObjectSpawner.SpawnSchematic("1EffectFlareGunFlush", projectile.Position, new Vector3(0, 0, 0));

            Timing.CallDelayed(destroyTime, () =>
            {
                projectile.Destroy();
                scm.Destroy();
            });

            CorList.Add(Timing.RunCoroutine(Flash()));
            IEnumerator<float> Flash()
            {
                DateTime Time = DateTime.Now + TimeSpan.FromSeconds(8);
                DateTime IgnoreTime = DateTime.Now + TimeSpan.FromSeconds(1);

                while (Round.InProgress)
                {
                    if (Time < DateTime.Now)
                    {
                        projectile.Destroy();
                        scm.Destroy();
                        yield break;
                    }

                    if ((projectile.Position.y > 303.5 && ev.Player.Position.y < 300) || projectile.Position.y > 310)
                    {
                        projectile.Destroy();
                        scm.transform.position = new(scm.transform.position.x, 1015, scm.transform.position.z);
                        projectile.Position = scm.transform.position;

                        if (ev.Player.Role.Side == Side.Mtf)
                        {
                            Respawn.GrantTokens(PlayerRoles.Faction.FoundationStaff, AddTokenAmount);
                        }
                        else
                        {
                            Respawn.GrantTokens(PlayerRoles.Faction.FoundationEnemy, AddTokenAmount);
                        }

                        yield break;
                    }

                    scm.transform.position = projectile.Position;
                    var nearhuman = Exiled.API.Features.Player.List.Where(p => p.IsConnected && (p.Role.Side != ev.Player.Role.Side || ev.Player == p) && Vector3.Distance(p.Position, projectile.Position) <= 3).ToList();

                    if (IgnoreTime > DateTime.Now)
                    {
                        nearhuman.Remove(ev.Player);
                    }

                    foreach (Exiled.API.Features.Player humans in nearhuman)
                    {
                        humans.EnableEffect<Flashed>(0.5f);
                        humans.EnableEffect<Burned>(1, 8);
                    }

                    yield return Timing.WaitForSeconds(0f);
                }
            }
        }
    }
}
