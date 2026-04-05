using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Roles;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Scp914;
using MEC;
using PlayerRoles;
using Scp914;
using Site02.API.Customeffect;
using Site02.Customeffect;
using Site02.Extensions;
using Site02.Info;
using Site02.PlayerStatus;
using EffectManager = Site02.API.Customeffect.EffectManager;
using Player = Exiled.API.Features.Player;
using Random = System.Random;

namespace Site02.EventHandlers;

public class _914Handler
{

    public static bool IsUsedSetVeryFineCommand = false;
    public static bool IsUsedSetFineCommand = false;

    public static float Save939Health;

    public static int randomVeryFine;
    public static int randomFine;

    private readonly List<CoroutineHandle> RunningCoroutines = new();
    private readonly Config config = Plugin.Instance.Config;
    internal static Dictionary<string, int> SCP914ModLimit = new();
    private const int SCPModLimit = 3;

    public _914Handler()
    {
        Exiled.Events.Handlers.Scp914.UpgradingPlayer += OnUpgradingPlayer;
        Exiled.Events.Handlers.Scp914.UpgradingPickup += OnUpgradingPickup;
    }

    ~_914Handler()
    {
        Exiled.Events.Handlers.Scp914.UpgradingPlayer -= OnUpgradingPlayer;
        Exiled.Events.Handlers.Scp914.UpgradingPickup -= OnUpgradingPickup;
    }

    public void OnUpgradingPlayer(UpgradingPlayerEventArgs ev)
    {
        if (ev.Player == null) return;

        ev.Player.Stamina += 1;
        var player = ev.Player;
        Customeffect.EffectManager.ExecuteEffects(player, 70, 1, 9);

        switch (ev.KnobSetting)
        {
            case Scp914KnobSetting.VeryFine:
                if (!IsUsedSetVeryFineCommand) 
                    randomVeryFine = UnityEngine.Random.Range(1, 12);
                IsUsedSetVeryFineCommand = false;
                HandleVeryFine(player);
                break;

            case Scp914KnobSetting.Fine:
                if (!IsUsedSetFineCommand) 
                    randomFine = UnityEngine.Random.Range(1, 12);
                IsUsedSetFineCommand = false;
                HandleFine(player);
                break;

            case Scp914KnobSetting.OneToOne:
                if (player.Role.Type == RoleTypeId.Scp939)
                {
                    Save939Health = player.Health / player.MaxHealth;
                    player.Role.Set(RoleTypeId.Scp3114);
                    player.Health = player.MaxHealth * Save939Health;
                }
                break;

            case Scp914KnobSetting.Coarse:
                Timing.CallDelayed(0.2f, () =>
                {
                    player.Hurt(player, 200f, DamageType.Crushed, new(""), deathText: "骨や手足、臓器などが綺麗に切断されている。");
                });
                break;

            case Scp914KnobSetting.Rough:
                Timing.CallDelayed(0.2f, () =>
                {
                    player.Hurt(player, 600f, DamageType.Crushed, new(""), deathText: "潰され高熱で切断されたコレは、元の姿が何だったかもわからない。");
                });
                break;
        }
    }

    private void HandleVeryFine(Player player)
    {
        bool IsScp = player.IsScp || player.IsCustomSCPRole();
        if (IsScp)
        {
            if (SCP914ModLimit.ContainsKey(player.UserId))
            {
                if (SCP914ModLimit[player.UserId] == SCPModLimit)
                {
                    player.ShowHint("これ以上は受け付けてくれない。");
                    return;
                }

                SCP914ModLimit[player.UserId] += 1;
            }
            else
            {
                SCP914ModLimit[player.UserId] = 1;
            }
        }
        switch (randomVeryFine)
        {
            case <= 3:
                player.Stamina = -10;
                EffectManager.ExecuteCustomEffect(player, 20, 1, CustomEffectType.Transparent);
                EffectManager.ExecuteCustomEffect(player, 8, 1, CustomEffectType.CollapsingBody);
                break;

            case 4:
                player.Stamina = -10;
                player.ExecuteCustomEffect<Weakened>(0, 50);
                player.ExecuteCustomEffect<Regeneration>(0, 0);
                break;

            case 5:
                player.EnableEffect<Scp207>(5, false);
                player.EnableEffect<AntiScp207>(5, false);
                player.ShowHitMarker(1f);
                break;

            case 6:
                if (!IsScp)
                    MakeMachineMonster(player);
                else
                    player.Heal(200, false);
                break;

            case 7:
                EffectManager.ExecuteCustomEffect(player, 240, 1, CustomEffectType.Immunity);
                EffectManager.ExecuteCustomEffect(player, 180, 1, CustomEffectType.Undying);
                player.ShowHint("<size=80%>体に何かを詰め込まれた気がする...</size>");
                break;

            case 8:
                float intensity = 8;

                if (IsScp)
                {
                    intensity = 4;
                    EffectManager.ExecuteCustomEffect(player, 80, intensity, CustomEffectType.Exposed);
                }

                player.EnableEffect<FogControl>(1, 0, false);
                player.EnableEffect<Scp1853>(1, 0, false);
                player.EnableEffect<Burned>(1, 0, false);
                player.EnableEffect<Bleeding>(1, 90, false);
                player.EnableEffect<Hemorrhage>(1, 90, false);
                player.EnableEffect<RainbowTaste>(3, 90, false);
                EffectManager.ExecuteCustomEffect(player, 0, intensity, CustomEffectType.Slender);
                EffectManager.RemoveCustomEffect(player, 9);

                break;

            case 9:
                if (player.IsHuman)
                {
                    int rnd = UnityEngine.Random.Range(1, 101);
                    var cet = rnd <= 2 ? CustomEffectType.SCP008 : CustomEffectType.Cough;
                    player.ExecuteCustomEffect(0, 1, cet);
                }
                else
                {
                    player.ExecuteCustomEffect<Exposed>(60, 1);
                    player.ExecuteCustomEffect(60, 75, CustomEffectType.Weakened);
                }
                break;

            case 10:
                float dur = 90;
                float loseHP = 0.1f;
                if (IsScp)
                {
                    dur = 240;
                    loseHP = 0.75f;
                }
                player.Health = Math.Max(1, player.Health * loseHP);
                player.ExecuteCustomEffect<Quiet>(90, 1);
                player.ExecuteCustomEffect(dur, 60, CustomEffectType.Strength);
                player.ExecuteCustomEffect(dur, 30, CustomEffectType.DeepWound);
                break;

            case 11:
                player.EnableEffect<HeavyFooted>(80, 0, false);
                player.ShowHint("体が重い...");
                if (player.IsHuman)
                {
                    player.DropItems();
                    player.AddItem(ItemType.ArmorHeavy, 8);
                    player.EnableEffect<Slowness>(80, 0, false);
                    player.ExecuteCustomEffect<Overload>(0, 1);
                }
                else
                {
                    player.EnableEffect<DamageReduction>(66, 0, false);
                    player.EnableEffect<Slowness>(11, 0, false);
                    player.ExecuteCustomEffect<CollapsingBody>(30, 6);
                }
                break;
        }
    }

    private void HandleFine(Player player)
    {
        bool IsScp = player.IsScp || player.IsCustomSCPRole();

        if (IsScp)
        {
            if (SCP914ModLimit.TryGetValue(player.UserId, out int val))
            {
                if (val == SCPModLimit)
                {
                    player.ShowHint("これ以上は受け付けてくれない。");
                    return;
                }

                SCP914ModLimit[player.UserId] += 1;
            }
            else
            {
                SCP914ModLimit[player.UserId] = 1;
            }
        }

        switch (randomFine)
        {
            case 1:
                float Boostdur = 0;
                float cBodydur = 0;

                if (player.IsHuman)
                {
                    EffectManager.RemoveCustomEffect(player, 9);
                }
                else
                {
                    cBodydur = Boostdur = 30;
                }

                player.Stamina = 10;
                player.EnableEffect<MovementBoost>(56, Boostdur, false);
                EffectManager.ExecuteCustomEffect(player, 2.5f, 8, CustomEffectType.Invincible);
                EffectManager.ExecuteCustomEffect(player, cBodydur, 8, CustomEffectType.CollapsingBody);
                break;

            case 2:
                player.EnableEffect<Scp207>(1, 5, false);
                player.EnableEffect<AntiScp207>(1, 5, false);
                player.ShowHitMarker(1f);
                break;

            case 3:
                int addHealth = new Random().Next(5, 21);
                RunningCoroutines.Add(Timing.RunCoroutine(HealCoroutine(player, addHealth)));
                break;

            case 4:
                player.ExecuteCustomEffect<Regeneration>(90, 25);
                break;
            case 5:
                player.AddAhp(120, 120, 0, 1);
                player.EnableEffect<AntiScp207>(byte.MaxValue, 0, false);
                player.EnableEffect<Slowness>(22, 0);
                player.EnableEffect<Exhausted>(1, 0, false);
                player.EnableEffect<DamageReduction>(40, 0, false);
                player.ExecuteCustomEffect<Regeneration>(0, 34);
                RunningCoroutines.Add(Timing.RunCoroutine(HealCoroutine(player, 10)));
                break;

            case 6:
                if (!IsScp) 
                    MakeMachineMonster(player);
                else
                    player.Heal(100, false);
                break;
            case 7:
                EffectManager.ExecuteCustomEffect(player, 120, 1, CustomEffectType.Immunity);
                EffectManager.ExecuteCustomEffect(player, 180, 1, CustomEffectType.Endurance);
                player.ShowHint("<size=80%>体に何かを詰め込まれた気がする...</size>");
                break;

            case 8:
                float intensity = 2;

                if (IsScp)
                {
                    intensity = 1;
                    EffectManager.ExecuteCustomEffect(player, 80, intensity, CustomEffectType.Exposed);
                }

                EffectManager.ExecuteCustomEffect(player, 0, intensity, CustomEffectType.Slender);

                player.EnableEffect<Scp1853>(1, 0, false);
                player.EnableEffect<Hemorrhage>(1, 0, false);
                player.EnableEffect<Bleeding>(1, 0, false);
                player.EnableEffect<RainbowTaste>(2, 10, false);
                break;

            case 9:
                if (player.IsHuman && !player.IsCustomSCPRole())
                {
                    int rnd = UnityEngine.Random.Range(1, 101);
                    var cet = rnd <= 1 ? CustomEffectType.SCP008 : CustomEffectType.Cough;
                    player.ExecuteCustomEffect(0, 1, cet);
                }
                else
                {
                    player.ExecuteCustomEffect(60, 50, CustomEffectType.Weakened);
                }
                break;

            case 10:
                float dur = 60;
                float loseHP = 0.1f;
                if (IsScp)
                {
                    dur = 180;
                    loseHP = 0.75f;
                }

                player.Health = Math.Max(1, player.Health * loseHP);
                player.ExecuteCustomEffect(dur, 20, CustomEffectType.Strength);
                player.ExecuteCustomEffect(dur, 40, CustomEffectType.DeepWound);
                break;

            case 11:
                player.EnableEffect<HeavyFooted>(50, 0, false);
                player.ShowHint("体が重い...");
                if (player.IsHuman && !player.IsCustomSCPRole())
                {
                    player.DropItems();
                    player.AddItem(ItemType.ArmorCombat, 8);
                    player.EnableEffect<Slowness>(60, 0, false);
                    player.ExecuteCustomEffect<Overload>(0, 6);
                }
                else
                {
                    player.EnableEffect<DamageReduction>(40, 0, false);
                    player.EnableEffect<Slowness>(8, 0, false);
                    player.ExecuteCustomEffect<CollapsingBody>(25, 6);
                }
                break;

            case 1000:
                var skin = player.Role.Type;
                Timing.CallDelayed(0.1f, () => player.ChangeAppearance(skin));
                CustomRole.Get(2).AddRole(player);
                break;

            case 1001:
                SAN.LoseSAN(player, 100);
                break;
        }
    }
    private void MakeMachineMonster(Player player)
    {
        uint id;
        if (50 < Plugin.Instance.RandomInt)
            id = 1;
        else
            id = 0;

        CustomRole.Get(id).AddRole(player);

    }
    private IEnumerator<float> HealCoroutine(Player player, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            player.MaxHealth += 1;
            player.Heal(1);
            yield return Timing.WaitForSeconds(0.1f);
        }
    }
    public void OnUpgradingPickup(UpgradingPickupEventArgs ev)
    {
        //OneToOne
        if (ev.KnobSetting == Scp914KnobSetting.OneToOne)
        {
            float rand = UnityEngine.Random.Range(0.0f, 100.0f);
            if (ev.Pickup.Type == ItemType.Coin)
            {
                ev.Pickup.Destroy();
                if (rand < 25)
                    Pickup.CreateAndSpawn(ItemType.Ammo9x19, ev.OutputPosition, ev.Pickup.Rotation);
                else if (rand < 50)
                    Pickup.CreateAndSpawn(ItemType.Ammo44cal, ev.OutputPosition, ev.Pickup.Rotation);
                else if (rand < 75)
                    Pickup.CreateAndSpawn(ItemType.Ammo556x45, ev.OutputPosition, ev.Pickup.Rotation);
                else
                    Pickup.CreateAndSpawn(ItemType.Ammo762x39, ev.OutputPosition, ev.Pickup.Rotation);
            }
            else if (ev.Pickup.Type == ItemType.AntiSCP207)
            {
                ev.IsAllowed = false;
                ev.Pickup.Destroy();
                Pickup.CreateAndSpawn(ItemType.AntiSCP207, ev.OutputPosition, ev.Pickup.Rotation);
            }

            if (config.scp914_keycard_limit)
            {
                if (ev.Pickup.Type == ItemType.KeycardMTFPrivate)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    Pickup.CreateAndSpawn(ItemType.KeycardContainmentEngineer, ev.OutputPosition, ev.Pickup.Rotation);
                }
                else if (ev.Pickup.Type == ItemType.KeycardContainmentEngineer)
                {

                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    Pickup.CreateAndSpawn(ItemType.KeycardMTFPrivate, ev.OutputPosition, ev.Pickup.Rotation);
                }
            }
        }
        //Fine
        else if (ev.KnobSetting == Scp914KnobSetting.Fine)
        {
            float rand = UnityEngine.Random.Range(0.0f, 100.0f);
            if (ev.Pickup.Type == ItemType.Coin)
            {
                ev.IsAllowed = false;
                ev.Pickup.Destroy();
                Pickup.CreateAndSpawn(ItemType.Flashlight, ev.OutputPosition, ev.Pickup.Rotation);
                return;
            }

            if (config.scp914_keycard_limit)
            {
                if (ev.Pickup.Type == ItemType.KeycardJanitor)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    if (rand < 50)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardZoneManager, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardScientist, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
                if (ev.Pickup.Type == ItemType.KeycardScientist)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    if (rand < 80)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardResearchCoordinator, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardGuard, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }

                if (ev.Pickup.Type == ItemType.KeycardResearchCoordinator)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();

                    if (rand < 50)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardGuard, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardResearchCoordinator, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }

                if (ev.Pickup.Type == ItemType.KeycardGuard)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    if (rand < 50)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardResearchCoordinator, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardMTFPrivate, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
                if (ev.Pickup.Type == ItemType.KeycardZoneManager)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();

                    if (rand < 30)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardContainmentEngineer, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else if (rand < 100)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardResearchCoordinator, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
                if (ev.Pickup.Type == ItemType.KeycardContainmentEngineer || ev.Pickup.Type == ItemType.KeycardMTFPrivate)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    if (rand < 10)
                    {
                        int CardChoice = UnityEngine.Random.Range(0, 3);
                        if (CardChoice == 0)
                        {
                            Pickup.CreateAndSpawn(ItemType.KeycardMTFOperative, ev.OutputPosition, ev.Pickup.Rotation);
                        }
                        else if (CardChoice == 1)
                        {
                            Pickup.CreateAndSpawn(ItemType.KeycardFacilityManager, ev.OutputPosition, ev.Pickup.Rotation);
                        }
                        else if (CardChoice == 2)
                        {
                            Pickup.CreateAndSpawn(ItemType.KeycardMTFCaptain, ev.OutputPosition, ev.Pickup.Rotation);
                        }
                    }
                    else if (rand < 30)
                    {

                    }
                    else
                    {
                        Pickup.CreateAndSpawn(ev.Pickup.Type, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
            }
            if (ev.Pickup.Type == ItemType.SCP500)
            {
                ev.IsAllowed = false;
                ev.Pickup.Destroy();
                if (rand < 34)
                {
                    CustomItem.TrySpawn(7u, ev.OutputPosition, out var item);
                }
                else if (rand < 67)
                {
                    Pickup.CreateAndSpawn(ItemType.AntiSCP207, ev.OutputPosition, ev.Pickup.Rotation);
                }
            }
        }

        //VeryFine
        if (ev.KnobSetting == Scp914KnobSetting.VeryFine)
        {
            float rand = UnityEngine.Random.Range(0.0f, 100.0f);
            if (config.scp914_keycard_limit)
            {
                if (ev.Pickup.Type == ItemType.KeycardScientist)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    if (rand < 20)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardScientist, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else if (rand < 40)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardResearchCoordinator, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else if (rand < 60)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardContainmentEngineer, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else if (rand < 80)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardGuard, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardMTFPrivate, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
                if (ev.Pickup.Type == ItemType.KeycardResearchCoordinator)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    if (rand < 35)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardResearchCoordinator, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else if (rand < 60)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardZoneManager, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardGuard, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
                if (ev.Pickup.Type == ItemType.KeycardGuard)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardMTFPrivate, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
                if (ev.Pickup.Type == ItemType.KeycardZoneManager)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    if (rand < 30)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardContainmentEngineer, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                    else if (rand < 100)
                    {
                        Pickup.CreateAndSpawn(ItemType.KeycardResearchCoordinator, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
                if (ev.Pickup.Type == ItemType.KeycardContainmentEngineer || ev.Pickup.Type == ItemType.KeycardMTFPrivate)
                {
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    if (rand < 20)
                    {
                        int CardChoice = UnityEngine.Random.Range(0, 3);
                        if (CardChoice == 0)
                        {
                            Pickup.CreateAndSpawn(ItemType.KeycardMTFOperative, ev.OutputPosition, ev.Pickup.Rotation);
                        }
                        else if (CardChoice == 1)
                        {
                            Pickup.CreateAndSpawn(ItemType.KeycardFacilityManager, ev.OutputPosition, ev.Pickup.Rotation);
                        }
                        else if (CardChoice == 2)
                        {
                            Pickup.CreateAndSpawn(ItemType.KeycardMTFCaptain, ev.OutputPosition, ev.Pickup.Rotation);
                        }
                    }
                    else if (rand < 50)
                    {

                    }
                    else
                    {
                        Pickup.CreateAndSpawn(ev.Pickup.Type, ev.OutputPosition, ev.Pickup.Rotation);
                    }
                }
            }

            if (ev.Pickup.Type == ItemType.SCP500)
            {
                ev.IsAllowed = false;
                ev.Pickup.Destroy();
                if (rand < 67)
                {
                    CustomItem.TrySpawn(7u, ev.OutputPosition, out var _);
                }
                else
                {

                }
            }
        }
    }
}
