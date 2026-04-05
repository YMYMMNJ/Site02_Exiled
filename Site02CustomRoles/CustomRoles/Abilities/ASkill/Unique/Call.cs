namespace CustomRoles.Abilities;

using System;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using UnityEngine;

[CustomAbility]
public class CALL : ActiveAbility
{
    public override string Name { get; set; } = "CALL";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 90f;

    public override float Cooldown { get; set; } = 5000f;

    bool AllowDamageMultiple { get; set; } = false;
    bool AllowAntiInstantDeath { get; set; } = false;

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        base.SubscribeEvents();
    }
    protected override void AbilityAdded(Player player)
    {
        base.AbilityAdded(player);
        SelectAbility(player);
    }
    protected override void AbilityUsed(Player player)
    {
        try
        {
            Log.Debug($"{Name} enabled for {Duration}");
            int addahpam = 0;

            var RemainHumans = Exiled.API.Features.Player.List.Where(x => x.IsHuman).ToList();
            var RemainSideCI = Exiled.API.Features.Player.List.Where(x => x.Role.Side == Exiled.API.Enums.Side.ChaosInsurgency).ToList();
            var RemainSideFoundation = Exiled.API.Features.Player.List.Where(x => x.Role.Side == Exiled.API.Enums.Side.Mtf).ToList();
            var ReminsSideSCPs = Player.List.Where(x => x.Role.Side == Exiled.API.Enums.Side.Scp && (x.Role.Type != PlayerRoles.RoleTypeId.Scp0492 || x.CustomInfo != null));



            if (RemainHumans.Count == 1)
            {
                player.Heal(20);
                player.EnableEffect<MovementBoost>(12, Duration);
                player.EnableEffect<DamageReduction>(40, Duration, false);
                player.Stamina = 1.5f;
                addahpam += 25;
            }

            if (player.Health <= player.MaxHealth * 0.3f)
            {
                player.Heal(10);
                player.EnableEffect<DamageReduction>(60, Duration, false);
                player.Stamina += 0.25f;
                addahpam += 5;
            }

            if (RemainSideFoundation.Count >= 8)
            {
                AllowDamageMultiple = true;
                addahpam += 20;

                Timing.CallDelayed(Duration, delegate
                {
                    AllowDamageMultiple = false;
                });
            }

            var nearSCPs = Player.List.Where(p => Vector3.Distance(p.Position, player.Position) <= 30f && p.IsScp && p.Role.Type != PlayerRoles.RoleTypeId.Scp0492);
            foreach (Player humans in nearSCPs)
            {
                addahpam += nearSCPs.Count() * 6;
                player.EnableEffect<MovementBoost>((byte)(2 * nearSCPs.Count()), 7, false);
            }

            if (Warhead.IsInProgress)
            {
                player.EnableEffect<MovementBoost>(8, Duration, false);
                player.Stamina += 0.10f;
                addahpam += 10;
            }
            else if (Warhead.IsDetonated)
            {
                Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(player, 90, 1, 3);
                player.Stamina += 0.3f;
                addahpam += 20;
            }

            AllowAntiInstantDeath = true;
            Timing.CallDelayed(Duration, delegate
            {
                AllowAntiInstantDeath = false;
            });

            addahpam += ReminsSideSCPs.Count() * 2;

            player.AddAhp(addahpam, 150, 2.4f, 0.5f, 40);

            RemoveAbility(player);
        }
        catch (Exception e)
        {
            Log.Error($"{e}\n{e.StackTrace}");
        }
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
    }

    protected override void AbilityEnded(Player player)
    {
        Log.Debug($"{Name} ended.");
    }

    private void OnHurting(HurtingEventArgs ev)
    {
        if (Check(ev.Player) && AllowAntiInstantDeath)
        {
            if (ev.Attacker.Role.Type == PlayerRoles.RoleTypeId.Scp173)
            {
                ev.Amount = 75 + ev.Player.ArtificialHealth;
                ev.Player.EnableEffect<Disabled>(1, 10);
            }
            else if (ev.Attacker.Role.Type == PlayerRoles.RoleTypeId.Scp049 && ev.Player.IsEffectActive<CardiacArrest>())
            {
                ev.Amount = 24;
                ev.Player.Stamina += 0.15f;
            }
        }
        if (Check(ev.Attacker) && AllowDamageMultiple)
        {
            ev.Amount *= 1.2f;
        }
    }
}