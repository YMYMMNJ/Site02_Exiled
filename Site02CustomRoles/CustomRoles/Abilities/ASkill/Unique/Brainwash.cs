namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using System.Linq;
using AssistUnit.API.Features;
using AssistUnit.API.Features.Actions;
using CustomItems.Configs;
using CustomPlayerEffects;
using CustomRoles.Roles;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Roles;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Handlers;
using LabApi.Features.Wrappers;
using MEC;
using Mirror;
using ProjectMER.Commands.Utility;
using Site02;
using UnityEngine;
using Player = Exiled.API.Features.Player;
using Ragdoll = Exiled.API.Features.Ragdoll;

[CustomAbility]
public class Brainwash : ActiveAbility
{
    public override string Name { get; set; } = "êÙî]";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 2f;

    public override float Cooldown { get; set; } = 40f;

    private List<CoroutineHandle> cor = new();

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }

    protected override void AbilityAdded(Player player)
    {
        base.AbilityAdded(player);
        SelectAbility(player);
    }

    protected override void UnsubscribeEvents()
    {
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
    }

    protected override void AbilityEnded(Player player)
    {
        Log.Debug($"{Name} ended.");
    }
    private float CatchDistance = 3f;
    protected override void AbilityUsed(Player player)
    {
        try
        {
            Log.Debug($"{Name} enabled for {Duration}");

            var victim = Player.List
                .Where(x => x.IsHuman && x.Role.Type != PlayerRoles.RoleTypeId.Tutorial && Vector3.Distance(x.Position, player.Position) <= CatchDistance)
                .OrderBy(x => Vector3.Distance(x.Position, player.Position))
                .FirstOrDefault();

            if (victim == null)
            {
                Timing.CallDelayed(0.1f, delegate
                {
                    player.ShowHint("É^Å[ÉQÉbÉgñ≥Çµ");
                    Timing.CallDelayed(0.5f, () => LastUsed[player] = DateTime.Now - TimeSpan.FromSeconds(Cooldown - 5));

                });
            }
            else
            {
                cor.Add(Timing.RunCoroutine(brainwash(player, victim)));
            }
        }
        catch (Exception e)
        {
            Log.Error($"{e}\n{e.StackTrace}");
        }

        base.AbilityUsed(player);
    }

    List<string> mes = new List<string>()
    {
        "óàÇ¢",
        "Ç´Ç›ÇÕéÑÇÃÇµÇ‡Ç◊Çæ",
        "ç°ì˙ÇÕÇ´Ç›ÇÃÇ†ÇΩÇÁÇµÇ¢íaê∂ì˙Çæ",
        "ã§Ç…ê≥ã`Ç",
    };

    private void AddIgnoreTarget(Player target)
    {
        if (SCP035.assists.Count > 0)
        {
            foreach (var Servant in SCP035.assists)
            {
                if (Servant != null)
                {
                    if (AssistUnitManager.TryGetAssistUnit(Servant, out var unit))
                    {
                        unit.UnitOption.IgnoreTargets.Add(target);
                    }
                }
            }
        }
    }
    private void RemoveIgnoreTarget(Player target)
    {
        if (SCP035.assists.Count > 0)
        {
            foreach (var Servant in SCP035.assists)
            {
                if (Servant != null)
                {
                    if (AssistUnitManager.TryGetAssistUnit(Servant, out var unit))
                    {
                        unit.UnitOption.IgnoreTargets.Remove(target);
                    }
                }
            }
        }
    }

    private const float PenaltyLimit = 0.3f;
    private const float BasePenalty = 0.15f;
    private const float MinChance = 10;

    private float Penalty
    {
        get
        {
            return 1 - (SCP035.assists.Count * 0.2f);
        }
    }
    private IEnumerator<float> brainwash(Player scp035, Player target)
    {
        AddIgnoreTarget(target);

        float rtdelay = 2;

        int remhp = (int)(target.MaxHealth - target.Health);

        float chancePenalty = Math.Max(PenaltyLimit, Penalty - BasePenalty);
        float chance = Math.Max(MinChance * Penalty, remhp * chancePenalty);

        DateTime endTime = DateTime.Now + TimeSpan.FromSeconds(Duration + (remhp * 0.1f));
        float RemainSecond = (endTime - DateTime.Now).Seconds;

        while (scp035.IsAlive && target.IsAlive && Vector3.Distance(scp035.Position, target.Position) < CatchDistance + 0.2f)
        {
            if (endTime < DateTime.Now)
            {
                RemoveIgnoreTarget(target);

                scp035.ShowHint("êÙî]Ç…é∏îsÇµÇΩ");
                Timing.CallDelayed(0.5f, () => LastUsed[scp035] = DateTime.Now - TimeSpan.FromSeconds(Cooldown - 10));
                yield break;
            }

            rtdelay = Math.Max(0.2f, rtdelay *= 0.8f);

            AudioClips.CreatePlayerOnly(target, "GlassBrake");
            AudioClips.CreatePlayerOnly(scp035, "GlassBrake");

            target.CurrentItem = null;
            scp035.CurrentItem = null;

            AssistUnitController.LookAt(target, scp035.Position);

            string ms = "<b>" + mes.RandomItem() + "</b>";

            scp035.EnableEffect<Ensnared>(100, rtdelay + 0.2f);
            scp035.EnableEffect<DamageReduction>(100, rtdelay + 0.2f);
            target.EnableEffect<Ensnared>(100, rtdelay + 0.2f);
            target.EnableEffect<DamageReduction>(200, rtdelay + 0.2f);

            float max = (int)target.MaxHealth;
            float rnd = UnityEngine.Random.Range(0f, max);

            bool kill = false;

            if (rtdelay > 1)
            {
                rnd = 999;
                rtdelay = 1;
            }

            if (target.IsCuffed)
            {
                chance += 4;
            }

            if (rnd < chance)
            {
                Log.Info(rnd + "<" + chance);

                if (SCP035.assists.Count >= SCP035.assistsLimit)
                {
                    ms = "<color=red><b>éÄÇÀ</b></color>";
                    target.Kill("é©äQÇµÇΩ", "");
                }
                else
                {
                    AddNPC(scp035, target);
                    target.ClearInventory();
                    target.Kill("êÙî]Ç≥ÇÍÇƒÇµÇ‹Ç¡ÇΩ", "");
                    Ragdoll.GetLast(target).Destroy();
                }

                RemoveIgnoreTarget(target);

                kill = true;
            }

            if (target != null)
            {
                target.ShowHint(ms, rtdelay);
            }

            scp035.ShowHint($"êÙî]({chance}) => <b>{rnd}</b>\nécÇËéûä‘: {(int)(endTime - DateTime.Now).TotalSeconds}s\n{ms}");

            if (kill)
                yield break;

            yield return Timing.WaitForSeconds(rtdelay);
        }
    }

    private static List<ItemType> exlootitems = new List<ItemType>()
    {
        ItemType.KeycardO5,
        ItemType.KeycardFacilityManager,
        ItemType.KeycardChaosInsurgency,
        ItemType.KeycardMTFCaptain,
        ItemType.KeycardMTFOperative,
        ItemType.KeycardMTFPrivate,
        ItemType.KeycardContainmentEngineer,
        ItemType.KeycardGuard,
        ItemType.KeycardScientist,
        ItemType.KeycardJanitor,
    };
    private AssistUnitOption op = new()
    {
        RoleType = PlayerRoles.RoleTypeId.Tutorial,
        AllowGiveItem = false,
        AllowCuff = false,
        AllowShowInfoForMaster = false,
        AllowBurstShot = false,
        IsAllowChangeNewMaster = false,

        UnitHP = 125,

        FOV = 90,
        MaxVisibleOutFOV = 10,

        SetShootCount = 3,
        ShootDamageMultiple = 0.75f,
        GunShotDelay = 0.1f,
        GunNextBurstDelay = 1.25f,
        MaxBulletSpread = 1.8f,
        MinBulletSpread = 0f,

        CurrentItem = ItemType.None,
        PlayAudio = false,
    };

    private void AddNPC(Player scp035, Player player)
    {

        op.UnitName = $"ÇµÇ‡Ç◊({player.Nickname})";
        op.Master = LabApi.Features.Wrappers.Player.Get(scp035.ReferenceHub);
        op.IsAllowedAttack = Orders.OrderInfo[scp035].IsAllowAttack;

        op.MovementSpeed = 5.2f + UnityEngine.Random.Range(0f, 0.6f);

        op.AllowLootItemsList.AddRange(exlootitems);
        op.InventoryItems.Clear();
        var app = player.Role.Type;

        foreach (var items in player.Items)
        {
            if (items != null)
            {
                op.InventoryItems.Add(items.Type);
            }
        }
        var ApiUnit = AssistUnitManager.SpawnAssistUnit(player.Position, op, true).Unit;

        Timing.CallDelayed(0.1f, delegate
        {
            var unit = Player.Get(ApiUnit);

            SCP035.App.Add(unit, app);

            SCP035.assists.Add(unit);

            Scp173Role.TurnedPlayers.Add(unit);
            Scp096Role.TurnedPlayers.Add(unit);

            Timing.CallDelayed(1, delegate
            {
                unit.ChangeAppearance(app);
            });
        });
    }
}