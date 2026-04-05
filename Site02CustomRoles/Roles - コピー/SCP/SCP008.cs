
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

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp0492)]
public class SCP008 : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    public byte damageboost = 61;
    public byte slownessInt = 40;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 2 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 2;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp0492;

    public override int MaxHealth { get; set; } = 180;

    public override string Name { get; set; } = "<color=red>SCP-008</color>";

    public override string Description { get; set; } =
        $"<size=80%>SCP-008感染者の成れの果て。100%の伝染力を持つ。\n" +
        $"<alpha=#88><size=70%>受けたダメージを大幅に減少させ、加速することができる。\n" +
        $"Active: ALTを押して「活性化」</size>";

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
        (CustomAbility)(object)new ZombiePlague(),
        (CustomAbility)(object)new FireUpZ(),
    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.Shot += OnShot;
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging;

        Exiled.Events.Handlers.Scp0492.ConsumedCorpse += OnConsumed;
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
            ev.ConsumeHeal = 20;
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
                ev.Damage *= 2f;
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
                ev.Player.EnableEffect<MovementBoost>(damageboost, 0.2f, true);
            }
            else if (Check(ev.Player) && ev.Attacker is { CurrentItem: { Type: ItemType.GunShotgun }, IsHuman: true })
            {
                ev.Amount *= 0.75f;
            }
            else if (Check(ev.Player) && ev.Attacker is { CurrentItem: { Type: ItemType.GunRevolver }, IsHuman: true })
            {
                ev.Amount *= 0.75f;
            }

        }

        if (Check(ev.Attacker))
        {
            float infect = Random.Range(0.00f, 100.0f);

            ev.Amount = 10f;
            Timing.CallDelayed(0.01f, delegate
            {
                if (ev.Player.IsHuman && infect < 20 && ev.Player.TryGetEffect(EffectType.Poisoned, out StatusEffectBase poisoned))
                {
                    var pos = ev.Player.Position;
                    ev.Player.DropItems();

                    var Skin = ev.Player.Role.Type;
                    CustomRole.Get(2).AddRole(ev.Player);
                    Timing.CallDelayed(0.01f, delegate
                    {
                        ev.Player.ChangeAppearance(Skin);
                        ev.Player.Teleport(pos);
                    });
                }
            });
        }
    }


    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");
        player.EnableEffect<Slowness>(slownessInt, 0, false);
        player.EnableEffect<SilentWalk>(6, 0, false);
        player.ChangeAppearance(RoleTypeId.FacilityGuard, false);

        player.Scale = new UnityEngine.Vector3(1.03f, 1.05f, 1.03f);

        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, 0, 10f, 0f, true);
    }
}