
using System.Collections.Generic;
using System.ComponentModel;
using CustomPlayerEffects;
using CustomRoles.Abilities;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using Exiled.API.Features;
using PlayerStatsSystem;

using MEC;
using Exiled.Events.EventArgs.Player;
using Exiled.API.Enums;
using Exiled.Loader;
using Exiled.API.Extensions;
using Site02;
using Exiled.Events.Patches.Events.Scp0492;
using Exiled.Events.EventArgs.Scp0492;
using System;
using UnityEngine;
using Random = UnityEngine.Random;
using System.Data.SqlTypes;
using Exiled.API.Features.Items;
using InventorySystem.Items.Firearms;
using Firearm = Exiled.API.Features.Items.Firearm;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp0492)]
public class SCP008 : CustomRole, ICustomRole
{
    public static byte damageboost = 30;
    public static byte slownessInt = 20;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 2;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp0492;

    public override int MaxHealth { get; set; } = 160;

    public override string Name { get; set; } = "<color=red>SCP-008</color>";

    public override string Description { get; set; } =
        $"<size=80%>SCP-008感染者の成れの果て。100%の伝染力を持つ。\n" +
        $"<alpha=#88><size=70%>" +
        $"Active[ALT]:「活性化」\n" +
        $"移動速度が上昇する。\n" +
        $"Passive:「死に至る病」\n" +
        $"人間に攻撃をヒットさせると感染させ、一定確率で即座にSCP-008にする。\n" +
        $"自身の姿が、感染する前のロールと同じ姿になる。\n" +
        $"Passive:「唯一の治療法」\n" +
        $"被ダメージを大きく軽減するが、ヘッドショットを受けると追加でダメージを受ける。\n" +
        $"HPが半分以下になると、最大HPが減少する。</size>";

    public override string CustomInfo { get; set; } = "SCP-008";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
        DynamicSpawnPoints = new List<DynamicSpawnPoint>
        {
            new()
            {
                Location = SpawnLocationType.InsideNukeArmory,
                Chance = 100,
            },
        },
    };

    [Description("")]
    public int HumeMax { get; set; } = 10;

    [Description("ダメージ軽減量")]
    public float ZombieSkin { get; set; } = 0.2f;

    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        new ZombiePlague(),
        new FireUpZ(),
    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.Shot += OnShot;
        Exiled.Events.Handlers.Scp0492.ConsumedCorpse += OnConsumed;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        Exiled.Events.Handlers.Player.Shot -= OnShot;
        Exiled.Events.Handlers.Scp0492.ConsumedCorpse -= OnConsumed;
        base.UnsubscribeEvents();
    }

    private void OnConsumed(ConsumedCorpseEventArgs ev)
    {
        if (Check(ev.Player))
            ev.ConsumeHeal = 20;
    }

    private void OnShot(ShotEventArgs ev)
    {
        if (Check(ev.Target))
        {
            if ((int)ev.Hitbox.HitboxType == 2)
            {
                if (!ev.Target.IsGodModeEnabled && ev.Target.Health > 1)
                {
                    ev.Target.Health = Math.Max(1, ev.Target.Health - (5 * Math.Min(1, 1 - (ev.Target.GetEffectIntensity<DamageReduction>() * 0.005f))));
                }
            }
        }
    }
    private List<ItemType> ItemTypes = new List<ItemType>();
    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player == null)
            return;

        if (Site02.API.MovieEffects.WatchingMoviePlayers.Contains(ev.Player))
        {
            ev.IsAllowed = false;
            return;
        }

        if (Check(ev.Player))
        {
            if (Site02.API.MovieEffects.WatchingMoviePlayers.Contains(ev.Player))
            {
                ev.IsAllowed = false;
                return;
            }

            if (ev.Player.Health <= ev.Player.MaxHealth * 0.5f && MaxHealth == ev.Player.MaxHealth)
            {
                ev.Player.MaxHealth *= 0.5f;
                ev.Player.ChangeAppearance(RoleTypeId.Scp0492);
            }

            if (ev.Attacker != null)
            {
                if (ev.Attacker is not { CurrentItem: { Type: ItemType.MicroHID or ItemType.ParticleDisruptor or ItemType.Jailbird or ItemType.GunShotgun or ItemType.GunRevolver }, IsHuman: false } && ev.Attacker.CurrentItem.Type.IsWeapon(false))
                {
                    ev.Amount *= ZombieSkin;
                }
                else if (Check(ev.Player) && ev.Attacker is { CurrentItem: { Type: ItemType.GunShotgun }, IsHuman: true })
                {
                    ev.Amount *= 0.75f;
                }
                else if (Check(ev.Player) && ev.Attacker is { CurrentItem: { Type: ItemType.GunRevolver }, IsHuman: true })
                {
                    ev.Amount *= 0.75f;
                }
                ev.Player.EnableEffect<MovementBoost>(damageboost, 0.4f, false);
            }
        }

        else if (Check(ev.Attacker))
        {
            if (Site02.API.MovieEffects.WatchingMoviePlayers.Contains(ev.Player))
            {
                ev.IsAllowed = false;
                return;
            }

            ev.Amount = 10f;
        }
    }


    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");
        Timing.CallDelayed(1, delegate 
        {
            player.EnableEffect<Slowness>(slownessInt, 0, false);
            player.EnableEffect<SilentWalk>(6, 0, false);
            Site02.API.GlowObjects.DecorateObject(player.GameObject);
        });

        Timing.CallDelayed(0.01f, delegate
        {
            player.ChangeAppearance(RoleTypeId.FacilityGuard, false);
        });

        player.Scale = new UnityEngine.Vector3(1.02f, 1.05f, 1.02f);

        Site02.API.HumeHealSystem.Attach(player, HumeLimit, 1, 0, humehealDelay);
    }
    public float humehealDelay = 12;
    public float HumeLimit = 20;
    protected override void RoleRemoved(Player player)
    {
        Exiled.CustomRoles.API.Features.CustomRole.TryGet(2, out var zombie);
        Exiled.CustomRoles.API.Features.CustomRole.TryGet(3, out var zombieAlpha);
        Site02.API.GlowObjects.ClearDecorate(player.GameObject);

        if (zombie.TrackedPlayers.Count + zombieAlpha.TrackedPlayers.Count < 1 && Site02.Customeffect.Infection008.Infect.Count < 1)
        {
            Cassie.MessageTranslated("all SCP 0 0 8 successfully terminated", "All SCP-008 successfully terminated");
        }

        base.RoleRemoved(player);
    }
}