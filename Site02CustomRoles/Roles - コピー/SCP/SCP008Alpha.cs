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

[CustomRole(RoleTypeId.Scp0492)]
public class SCP008Alpha : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, float> AngerLv = new Dictionary<Exiled.API.Features.Player, float>();

    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    public byte damageboost = 40;
    public byte slownessInt = 30;

    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Other;

    public override uint Id { get; set; } = 3;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp0492;

    public override int MaxHealth { get; set; } = 170;

    public override string Name { get; set; } = "<color=red>SCP-008-Alpha</color>";

    public override string Description { get; set; } =
        $"<size=80%>高濃度のSCP-008に感染してしまった個体。高い凶暴性と感染力を持つ。</size>\n" +
        $"<alpha=#88><size=70%>受けるダメージを大幅に減少させ、加速することができる。\n" +
        $"Active: ALTを押して「活性化」</size>";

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
    
    public float HumeLimit = 40;

    [Description("ダメージ軽減量")]
    public float ZombieSkin { get; set; } = 0.15f;

    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        (CustomAbility)(object)new ZombiePlague(),
        (CustomAbility)(object)new FireUpZAlpha(),
    };

    /// <inheritdoc/>

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.Shot += OnShot;
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging; Exiled.Events.Handlers.Scp0492.ConsumedCorpse += OnConsumed;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        Exiled.Events.Handlers.Player.Shot -= OnShot;
        Exiled.Events.Handlers.Player.ChangingRole -= OnChanging;
        Exiled.Events.Handlers.Scp0492.ConsumedCorpse -= OnConsumed;
        base.UnsubscribeEvents();
    }

    private void OnConsumed(ConsumedCorpseEventArgs ev)
    {
        if (Check(ev.Player))
        {
            ev.ConsumeHeal = 25;
            ev.Player.HumeShield += 5;
        }
    }
    private void OnChanging(ChangingRoleEventArgs ev)
    {
        if (Check(ev.Player) && CustomAbilities != null)
        {
            foreach (CustomAbility customAbility in CustomAbilities)
            {
                customAbility.RemoveAbility(ev.Player);
            }
        }
    }

    private void OnShot(ShotEventArgs ev)
    {
        if (Check(ev.Target))
        {
            if ((int)ev.Hitbox.HitboxType == 2)
            {
                ev.Damage *= 1.20f;
            }
        }

    }

    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (Check(ev.Player))
        {
            if (ev.Player.Health <= ev.Player.MaxHealth * 0.5f && MaxHealth == ev.Player.MaxHealth)
            {
                ev.Player.MaxHealth *= 0.5f;
                ev.Player.ChangeAppearance(RoleTypeId.Scp0492);
            }

            if (ev.Attacker is not { CurrentItem: { Type: ItemType.MicroHID or ItemType.ParticleDisruptor or ItemType.Jailbird or ItemType.GunShotgun or ItemType.GunRevolver }, IsHuman: false } && ev.Attacker.CurrentItem.Type.IsWeapon(false))
            {
                ev.Amount *= ZombieSkin;
                if (ev.Player.HumeShield <= 0)
                {
                    ev.Player.EnableEffect<MovementBoost>(damageboost, 0.2f, true);
                }

                if (ev.Player.HumeShield > HumeLimit)
                {
                    ev.Player.HumeShield = HumeLimit;
                }
            }
            else if (ev.Attacker is { CurrentItem: { Type: ItemType.GunShotgun }, IsHuman: true } && ev.Attacker.CurrentItem.Type.IsWeapon(false))
            {
                ev.Amount *= 0.5f;
                if (ev.Player.HumeShield < HumeLimit)
                {
                    ev.Player.HumeShield = HumeLimit - 1;
                }
            }
            else if (ev.Attacker is { CurrentItem: { Type: ItemType.GunRevolver }, IsHuman: true } && ev.Attacker.CurrentItem.Type.IsWeapon(false))
            {
                ev.Amount *= 0.6f;
                if (ev.Player.HumeShield < HumeLimit)
                {
                    ev.Player.HumeShield = HumeLimit - ev.Amount;
                }
            }
        }

        if (Check(ev.Attacker))
        {
            float infect = UnityEngine.Random.Range(0.00f, 100.0f);

            ev.Amount = 20f;
            Timing.CallDelayed(0.01f, delegate
            {
                if (ev.Player.IsHuman && infect < 25 && ev.Player.TryGetEffect(EffectType.Poisoned, out StatusEffectBase poisoned) && poisoned.Intensity > 0)
                {
                    var pos = ev.Player.Position;
                    ev.Player.DropItems();

                    var Skin = ev.Player.Role.Type;
                    CustomRole.Get(2).AddRole(ev.Player);
                    Timing.CallDelayed(0.1f, delegate
                    {
                        ev.Player.ChangeAppearance(Skin);
                        ev.Player.Teleport(pos);
                    });
                    ev.Attacker.HumeShield = Math.Min(HumeLimit, ev.Attacker.HumeShield + 30);
                }
            });
        }
    }
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");
        player.EnableEffect<Slowness>(slownessInt, 0, false);
        player.EnableEffect<SilentWalk>(6, 0, false);
        player.HumeShield = HumeLimit;

        player.Scale = new UnityEngine.Vector3(1.01f, 1.03f, 1.01f);

        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}