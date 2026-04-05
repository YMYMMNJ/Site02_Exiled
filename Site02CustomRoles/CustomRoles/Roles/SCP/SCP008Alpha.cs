namespace CustomRoles.Roles;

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
using System;
using Exiled.API.Enums;
using Exiled.Loader;
using Exiled.API.Extensions;
using Exiled.Events.EventArgs.Scp0492;
using Exiled.CustomRoles;
using UnityEngine.Assertions.Must;
using CameraShaking;
using UnityEngine;

[CustomRole(RoleTypeId.Scp0492)]
public class SCP008Alpha : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, float> AngerLv = new Dictionary<Exiled.API.Features.Player, float>();

    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines = new();

    public static byte damageboost = 30;
    public static byte slownessInt = 20;

    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Other;

    public override uint Id { get; set; } = 2;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp0492;

    public override int MaxHealth { get; set; } = 170;

    public override string Name { get; set; } = "<color=red>SCP-008-Alpha</color>";

    public override string Description { get; set; } =
        $"<size=80%>高濃度のSCP-008に感染してしまった個体。高い凶暴性と感染力を持つ。</size>\n" +
        $"<alpha=#88><size=70%>" +
        $"Active[ALT]:「活性化」\n" +
        $"移動速度が上昇する。\n" +
        $"ダメージを受けると、即座に効果が終了する。\n" +
        $"Passive:「死に至る病」\n" +
        $"人間に攻撃をヒットさせると感染させ、一定確率で即座にSCP-008にする。\n" +
        $"自身の姿が、感染する前のロールと同じ姿になる。\n" +
        $"Passive:「唯一の治療法」\n" +
        $"被ダメージを大きく軽減するが、ヘッドショットを受けると追加でダメージを受ける。\n" +
        $"HPが半分以下になると、最大HPが減少する。</size>";

    /// <inheritdoc/>
    public override string CustomInfo { get; set; } = "SCP-008-Alpha";

    /// <inheritdoc/>
    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
        DynamicSpawnPoints = new List<DynamicSpawnPoint>
        {
            new()
            {
                Location = SpawnLocationType.InsideNukeArmory,
            },
        },
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;
    
    public float HumeLimit = 30;

    [Description("ダメージ軽減量")]
    public float ZombieSkin { get; set; } = 0.16f;

    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        new ZombiePlague(),
        new FireUpZAlpha(),
    };

    /// <inheritdoc/>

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
        {
            ev.ConsumeHeal = 25;
        }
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

    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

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

            if (ev.Attacker is not { CurrentItem: { Type: ItemType.MicroHID or ItemType.ParticleDisruptor or ItemType.Jailbird or ItemType.GunShotgun or ItemType.GunRevolver }, IsHuman: false } && ev.Attacker.CurrentItem.Type.IsWeapon(false))
            {
                ev.Amount *= ZombieSkin;

                if (ev.Player.HumeShield > HumeLimit)
                {
                    ev.Player.HumeShield = HumeLimit;
                }
            }
            else if (ev.Attacker is { CurrentItem: { Type: ItemType.GunShotgun }, IsHuman: true } && ev.Attacker.CurrentItem.Type.IsWeapon(false))
            {
                ev.Amount *= 0.4f;
                if (ev.Player.HumeShield < HumeLimit)
                {
                    ev.Player.HumeShield = HumeLimit - 1;
                }
            }
            else if (ev.Attacker is { CurrentItem: { Type: ItemType.GunRevolver }, IsHuman: true } && ev.Attacker.CurrentItem.Type.IsWeapon(false))
            {
                ev.Amount *= 0.5f;
                if (ev.Player.HumeShield < HumeLimit)
                {
                    ev.Player.HumeShield = HumeLimit - ev.Amount;
                }
            }
            ev.Player.EnableEffect<MovementBoost>(damageboost, 0.5f, true);
        }

        if (Check(ev.Attacker))
        {
            if (Site02.API.MovieEffects.WatchingMoviePlayers.Contains(ev.Player))
            {
                ev.IsAllowed = false;
                return;
            }

            ev.Amount = 20f;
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
            player.HumeShield = HumeLimit;
        });

        player.Scale = new UnityEngine.Vector3(1.02f, 1.06f, 1.02f);
        player.SetFakeScale(new UnityEngine.Vector3(1, 1, 1), Player.List);

        Site02.API.HumeHealSystem.Attach(player, HumeLimit, 2, 0, humehealDelay);
    }
    public float humehealDelay = 15;

    protected override void RoleRemoved(Player player)
    {
        Exiled.CustomRoles.API.Features.CustomRole.TryGet(2, out var zombie);
        Exiled.CustomRoles.API.Features.CustomRole.TryGet(3, out var zombieAlpha);
        Site02.API.GlowObjects.ClearDecorate(player.GameObject);
        if (zombie.TrackedPlayers.Count + zombieAlpha.TrackedPlayers.Count == 0 && Site02.Customeffect.Infection008.Infect.Count == 0)
        {
            Cassie.MessageTranslated("all SCP 0 0 8 successfully terminated", "All SCP-008 successfully terminated");
        }
        base.RoleRemoved(player);
    }

}