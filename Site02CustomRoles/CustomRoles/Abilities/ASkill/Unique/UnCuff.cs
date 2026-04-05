namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Roles;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[CustomAbility]
public class UnCuff : ActiveAbility
{
    public override string Name { get; set; } = "縄抜けの鍵";

    public override string Description { get; set; } =
        "拘束状態の時、解除しようと試すことができる。";

    public override float Duration { get; set; } = 0f;

    public override float Cooldown { get; set; } = 5f;

    private Dictionary<Player, int> TryChance = new Dictionary<Player, int>();

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Dying += OnDying;
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {

        Exiled.Events.Handlers.Player.Dying -= OnDying;
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
    }
    protected override void AbilityAdded(Player player)
    {
        TryChance[player] = 3;

        base.AbilityAdded(player);
        SelectAbility(player);
    }
    protected override void AbilityUsed(Player player)
    {
        if (!player.IsCuffed)
        {
            player.ShowHint("拘束されていない", 2);
            return;
        }

        player.ShowHint("開錠中...", Cooldown);

        Timing.CallDelayed(Cooldown + 1, delegate
        {
            if (!player.IsCuffed)
            {
                player.ShowHint("拘束されていない", 2);
                return;
            }

            TryChance[player] -= 1;

            float UnLockChance = UnityEngine.Random.Range(0.0f, 100.0f);
            float ZoneChance = 0;

            if (player.CurrentRoom.Zone == Exiled.API.Enums.ZoneType.LightContainment)
            {
                ZoneChance = 25;
            }
            else if (player.CurrentRoom.Zone == Exiled.API.Enums.ZoneType.HeavyContainment)
            {
                ZoneChance = 20;
            }
            else if (player.CurrentRoom.Zone == Exiled.API.Enums.ZoneType.Entrance)
            {
                ZoneChance = 15;
            }
            else if (player.CurrentRoom.Zone == Exiled.API.Enums.ZoneType.Surface)
            {
                ZoneChance = 4;
            }

            TryUnLock(player, UnLockChance, ZoneChance);

            try
            {
                Log.Debug($"{Name} enabled for {Duration}");
            }
            catch (Exception e)
            {
                Log.Error($"{e}\n{e.StackTrace}");
            }
        });
    }

    private void TryUnLock(Player player, float UnLockChance, float ZoneChance)
    {
        if (UnLockChance < ZoneChance)
        {
            UnLock(player);
        }
        else if (TryChance[player] > 0)
        {
            player.ShowHint($"失敗した。(残り{TryChance[player]}回)", 3);
        }
        else
        {
            player.ShowHint($"紙クリップが壊れた。", 3);
            TryChance.Remove(player);
            RemoveAbility(player);
        }
    }

    private void UnLock(Player player)
    {
        player.RemoveHandcuffs();
        player.ShowHint($"抜け出した！", 3);
        player.EnableEffect<MovementBoost>(15, 7);
        player.EnableEffect<DamageReduction>(50, 7);
        player.EnableEffect<Invigorated>(50, 7);
        player.Stamina += 0.2f;
        RemoveAbility(player);
    }

    private void OnDying(DyingEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (TryChance.ContainsKey(ev.Player))
        {
            TryChance.Remove(ev.Player);
        }
    }
    protected override void AbilityEnded(Player player)
    {
        Log.Debug($"{Name} ended.");
    }
}