using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using AssistUnit.API.Extensions;
using AssistUnit.API.Features;
using AssistUnit.API.Features.Actions;
using CustomItems.API;
using CustomPlayerEffects;
using CustomRoles.Abilities;
using CustomRoles.API;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Roles;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp049;
using InventorySystem.Configs;
using MEC;
using PlayerRoles;
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using Site02;
using Site02.API.Customeffect;
using Site02.Extensions;
using Site02.Info;
using Site02.Interface;
using Site02CustomRoles;
using UnityEngine;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Tutorial)]
public class SCP035 : CustomRole, ICustomRole, ISerpentHand
{
    public int Chance { get; set; } = 20;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 33;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Tutorial;

    public override int MaxHealth { get; set; } = 1250;

    public override string Name { get; set; } = "<color=red>SCP-035</color>";

    public override string Description { get; set; } =
        $"<size=80%>混乱に乗じて仮面を着用してしまった研究員。\n" +
        $"自身の巧みな話術で弱った人間を洗脳し、味方にできる。また、アイテムをいくつか持つことができる。医療アイテムや特別なアイテムは取得できない\n" +
        $"<alpha=#88><size=70%>" +
        $"Active[ALT]: 「洗脳」\n" +
        $"至近距離内のプレイヤー1人に対して洗脳を試みる。最大3人まで。\n" +
        $"上限に達した場合、対象を自害させる。\n" +
        $"Passive: 「闇の信仰」\n" +
        $"しもべの数に応じて、攻撃力、防御力、移動速度が強化される。\n" +
        $"更に、しもべが対応するキーカードを持っている場合、権限付きのドアを開けられる。\n" +
        $"Passive: 「蠱惑の仮面」\n" +
        $"死亡時、HPを回復して復活できる。待機中ではないしもべが存在しなければ復活できない。\n" +
        $"Passive: 「腐食液」\n" +
        $"HPが一定以下になるまで、持続ダメージを受ける。\n" +
        $"自身が与えるダメージが50%減少する。\n" +
        $"Passive: 思念波\n" +
        $"VCで発言した内容は、仲間SCPと近くの人間に共有される。\n" +
        $"\n" +
        $"特殊アクション: 使役\n" +
        $"コインを使用して、しもべに指示を出せる。";

    public override string CustomInfo { get; set; } = "SCP-035";


    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {
        new Brainwash(),
    };
    private static List<CoroutineHandle> RunnigCoroutines = new();

    [Description("しもべの上限")]
    public static int assistsLimit = 3;
    [Description("インベントリ上限")]
    public static int InventoryLimit = 3;
    [Description("HS")]
    private float HumeMax = 120;
    [Description("HSの増加量")]
    private int ExHume = 20;
    [Description("HSの秒間回復量")]
    private float HumeHealAmount = 30;
    [Description("HSの回復遅延")]
    private float HumeHealDelay = 10;
    [Description("持続ダメージが停止するHP下限")]
    private float StopSlipDamageAmount = 800;
    
    [Description("しもべ一人につき増加する与ダメ量")]
    private float ExDamageUp = 0.08f;
    [Description("しもべ一人につき増加する被ダメ軽減量")]
    private float ExGuard = 0.1f;
    byte baseinten = 2;
    byte multiple = 3;
    byte speedlimit = 10;

    public static List<Player> assists = new();
    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Dying += OnDying;
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        
        Exiled.Events.Handlers.Player.InteractingDoor += OnInteractingDoor;
        Exiled.Events.Handlers.Player.ActivatingWarheadPanel += OnWarheadUnlock;
        Exiled.Events.Handlers.Player.InteractingLocker += OnLockerInteract;
        Exiled.Events.Handlers.Player.UnlockingGenerator += OnGeneratorUnlock;

        Exiled.Events.Handlers.Player.SearchingPickup += OnSerchingPickup;
        Exiled.Events.Handlers.Player.DroppingItem += OnDroppingItem;
        Exiled.Events.Handlers.Player.ChangedItem += OnChangedItem;
        Exiled.Events.Handlers.Player.FlippingCoin += OnUsingCoin;

        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Dying -= OnDying;
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;

        Exiled.Events.Handlers.Player.InteractingDoor -= OnInteractingDoor;
        Exiled.Events.Handlers.Player.ActivatingWarheadPanel -= OnWarheadUnlock;
        Exiled.Events.Handlers.Player.InteractingLocker -= OnLockerInteract;
        Exiled.Events.Handlers.Player.UnlockingGenerator -= OnGeneratorUnlock;

        Exiled.Events.Handlers.Player.SearchingPickup -= OnSerchingPickup;
        Exiled.Events.Handlers.Player.DroppingItem -= OnDroppingItem;
        Exiled.Events.Handlers.Player.ChangedItem -= OnChangedItem;
        Exiled.Events.Handlers.Player.FlippingCoin -= OnUsingCoin;

        base.UnsubscribeEvents();
    }
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        if (TrackedPlayers.Count == 1)
        {
            App.Clear();
        }

        Scp173Role.TurnedPlayers.Add(player);
        Scp096Role.TurnedPlayers.Add(player);

        player.Position = Room.Get(RoomType.HczNuke).Transform.TransformPoint(new Vector3(12.5f, -70.65f, 12f));

        Site02.API.GlowObjects.AddPlayerDecorate(player, "1TrackSCPNV", false, false);
        Site02.API.GlowObjects.AddPlayerDecorateForBody(player, "1SCP035MaskModel", true, false);

        EventHandlers.RunningCoroutins.Add(Timing.RunCoroutine(slipDamage(player)));

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.GunCOM15);
            player.AddAmmo(AmmoType.Nato9, 60);
            player.AddItem(ItemType.Coin);
        });

        Site02.API.HumeHealSystem.Attach(player, HumeMax, HumeHealAmount, ExHume, HumeHealDelay);

        Timing.CallDelayed(1, delegate
        {
            player.ChangeAppearance(RoleTypeId.Scientist);
        });
    }

    private IEnumerator<float> slipDamage(Exiled.API.Features.Player player)
    {
        while(Round.InProgress && CustomRole.TryGet(Id, out var cr) && cr.TrackedPlayers.Contains(player))
        {
            byte inten = Math.Min(speedlimit, (byte)(baseinten + (assists.Count * multiple)));

            if (player.Health > StopSlipDamageAmount)
                player.Health--;

            if (player.GetEffectIntensity<MovementBoost>() <= inten)
                player.EnableEffect<MovementBoost>(inten, 1, false);

            player.EnableEffect(EffectType.NightVision, 1, false);

            yield return Timing.WaitForSeconds(0.67f);
        }
    }
    public static Dictionary<Player, RoleTypeId> App = new();
    private void OnDying(DyingEventArgs ev)
    {
        if (Check(ev.Player))
        {
        reroll:
            var availables = assists.Where(x => !x.ReferenceHub.TryGetAssistUnit(out var unit) && unit.UnitOption.FreezePosition && x.ReferenceHub.TryGetAssistUnit(out unit) && unit.State != AssistUnitManager.AssistUnitMode.Scouting).ToList();

            if (availables.Count() != 0)
            {
                var assist = availables.FirstOrDefault();
                if (assist != null)
                {
                    ev.IsAllowed = false;
                    var ap = assist.Role.Type;

                    if (App.TryGetValue(assist, out var appe))
                    {
                        ap = appe;
                        App.Remove(assist);
                    }

                    Timing.CallDelayed(0.75f, delegate
                    {
                        ev.Player.ChangeAppearance(ap);
                    });

                    ev.Player.Health = ev.Player.MaxHealth / 2;
                    ev.Player.HumeShield = ev.Player.MaxHumeShield;
                    ev.Player.ShowHint("しもべが仮面を確保した。");
                    Ragdoll.CreateAndSpawn(ap, "SCP-035", ev.DamageHandler.DeathTranslation.ToString(), ev.Player.Position, ev.Player.Rotation);
                    ev.Player.Position = assist.Position;
                    ev.Player.DisableAllEffects();
                    ev.Player.ClearCustomEffect();

                    assists.Remove(assist);
                    assist.DropItems();

                    if (assist.ReferenceHub.TryGetAssistUnit(out var assistUnit))
                    {
                        AssistUnitManager.DeSpawnAssistUnit(assistUnit);

                    }
                }
                else
                {
                    assists.Remove(assist);
                    goto reroll;
                }
            }
            else
            {
                App.Clear();
                Cassie.MessageTranslated("SCP 0 3 5 successfully TERMINATED", "SCP-035の無力化に成功しました。");
                SchematicObject sche = ObjectSpawner.SpawnSchematic("2CrackedSCP035MaskModel", ev.Player.Position - new UnityEngine.Vector3(0, 0.97f, 0));
                var rag = Ragdoll.GetLast(ev.Player);
                rag.Base._existenceTime = 0;
            }
        }
        else if (assists.Contains(ev.Player))
        {
            assists.Remove(ev.Player);
        }
    }
    private void OnTerminated(AnnouncingScpTerminationEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
    }

    private List<DamageType> ignoreDamageTypes = new List<DamageType>()
    {
        DamageType.Decontamination,
        DamageType.Warhead,
        DamageType.FemurBreaker,
        DamageType.Recontainment,
        DamageType.SeveredEyes,
        DamageType.SeveredHands,
        DamageType.Unknown,
        DamageType.Crushed,
    };
    private void OnHurting(HurtingEventArgs ev)
    {
        if ((Check(ev.Player) || assists.Contains(ev.Player)) && !ignoreDamageTypes.Contains(ev.DamageHandler.Type))
        {
            if (ev.Attacker != null && (ev.Attacker.IsScp || assists.Contains(ev.Attacker)))
            {
                ev.Amount = 0;
                ev.IsAllowed = false;
                return;
            }

            if (ev.IsInstantKill)
                return;

            if (ev.DamageHandler.Type == DamageType.Explosion)
                ev.Amount *= 3;

            ev.Amount *= 1f - (assists.Count * ExGuard);
        }
        else if (Check(ev.Attacker))
        {
            if (ev.Attacker != null && (ev.Attacker.IsScp || assists.Contains(ev.Player)))
            {
                ev.Amount = 0;
                ev.IsAllowed = false;
                return;
            }
            else
            {
                ev.Amount *= 0.5f;
            }
        }

        if (Check(ev.Attacker) || assists.Contains(ev.Attacker))
        {
            ev.Amount *= 1 + (assists.Count * ExDamageUp);
        }
    }

    private void OnInteractingDoor(InteractingDoorEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (!ev.IsAllowed)
            {
                if (ev.Door.KeycardPermissions.HasFlag(KeycardPermissions.ScpOverride))
                {
                    if (ev.Door.DoorLockType == DoorLockType.Regular079 || ev.Door.DoorLockType == DoorLockType.Lockdown079 || !ev.Door.IsLocked)
                    {
                        ev.IsAllowed = CheckIsAllow(ev.Door);
                        return;
                    }
                }
                foreach (var npc in assists)
                {
                    bool kill = false;
                    var equiupItem = npc.Items.Where(item => item.IsKeycard).FirstOrDefault();

                    if (npc.HasKeycardPermission(ev.Door.KeycardPermissions) && !ev.Door.IsLocked)
                    {
                        equiupItem = npc.Items.Where(item => item is Keycard keycard && (keycard.Permissions & ev.Door.KeycardPermissions) != 0).FirstOrDefault();
                        ev.IsAllowed = CheckIsAllow(ev.Door);

                        kill = true;
                    }

                    npc.CurrentItem = equiupItem;

                    if (kill)
                        break;
                }
            }
        }
    }
    private void OnWarheadUnlock(ActivatingWarheadPanelEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (!ev.IsAllowed)
            {
                foreach (var npc in assists)
                {
                    bool kill = false;
                    var equiupItem = npc.Items.Where(item => item.IsKeycard).FirstOrDefault();

                    if (npc.HasKeycardPermission(KeycardPermissions.AlphaWarhead))
                    {
                        equiupItem = npc.Items.Where(item => item is Keycard keycard && keycard.Permissions != 0).FirstOrDefault();
                        kill = ev.IsAllowed = true;
                    }

                    npc.CurrentItem = equiupItem;

                    if (kill)
                        break;
                }
            }
        }
    }

    private void OnGeneratorUnlock(UnlockingGeneratorEventArgs ev)
    {
        if (Check(ev.Player))
            ev.IsAllowed = false;
    }

    private void OnLockerInteract(InteractingLockerEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (!ev.IsAllowed)
            {
                foreach (var npc in assists)
                {
                    bool kill = false;
                    var equiupItem = npc.Items.Where(item => item.IsKeycard).FirstOrDefault();

                    if (npc.HasKeycardPermission(ev.InteractingChamber.RequiredPermissions, true))
                    {
                        equiupItem = npc.Items.Where(item => item is Keycard keycard && (keycard.Permissions & ev.InteractingChamber.RequiredPermissions) != 0).FirstOrDefault();
                        ev.IsAllowed = true;

                        kill = true;
                    }

                    npc.CurrentItem = equiupItem;

                    if (kill)
                        break;
                }
            }
        }
    }
    bool CheckIsAllow(Exiled.API.Features.Doors.Door door)
    {
        return door.DoorLockType == DoorLockType.Regular079 || door.DoorLockType == DoorLockType.Lockdown079 || !door.IsLocked;

    }
    List<ItemType> IgnoreItem = new List<ItemType>()
    { ItemType.Coin };
    List<ItemType> BanItem = new List<ItemType>()
    {
        ItemType.MicroHID,
    };

    protected void OnSerchingPickup(SearchingPickupEventArgs ev)
    {
        if (Check(ev.Player))
        {
            //if (ev.Pickup.Type.IsMedical() || BanItem.Contains(ev.Pickup.Type) || Exiled.CustomItems.API.Features.CustomItem.TryGet(ev.Pickup, out var _))
            if (ev.Pickup.Type.IsMedical() || BanItem.Contains(ev.Pickup.Type))
            {
                ev.Player.ShowHint($"この体では使えない。");

                ev.IsAllowed = false;
                return;
            }

            if (ev.Player.Items.Where(x => !IgnoreItem.Contains(x.Type)).Count() == InventoryLimit && !ev.Pickup.Type.IsAmmo())
            {
                ev.Player.ShowHint($"所持可能なアイテム数は {InventoryLimit}個 まで。(コインは除く)");
                ev.IsAllowed = false;
                return;
            }
        }
    }
    public void OnDroppingItem(DroppingItemEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (ev.Item.Type == ItemType.Coin && ev.IsThrown)
            {
                ev.IsAllowed = false;
                Orders.ChangeOrder(ev.Player);
                AudioClips.CreateForPlayer(ev.Player, "pirororo", 1, 6);
            }
        }
    }
    public void OnChangedItem(ChangedItemEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (ev.Item != null)
            {
                if (ev.Item.Type == ItemType.Coin)
                {
                    ev.Player.ShowHint(Orders.GetOrderStatus(ev.Player), 4);
                }
            }
        }
    }
    public void OnUsingCoin(FlippingCoinEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (ev.Item.Type == ItemType.Coin)
            {
                Orders.GiveOrder(ev.Player);
            }

            ev.IsAllowed = false;
        }
    }
    protected override void RoleRemoved(Player player)
    {
        Site02.API.GlowObjects.ClearDecorate(player.GameObject);
        /*
        foreach(var unit in assists)
        {
            if (unit != null)
                unit.Destroy();
        }
        */
        assists.Clear();

        base.RoleRemoved(player);
    }

    public void AttackOrder(bool IsAllow)
    {
        foreach(var unit in assists)
        {
            unit.ReferenceHub.TryGetAssistUnit(out var assistUnit);
            assistUnit.UnitOption.IsAllowedAttack = IsAllow;
        }
    }
}
public static class Extensions
{
    /// <summary>
    ///     Checks whether the player has a keycard of a specific permission.
    /// </summary>
    /// <param name="player"><see cref="Player" /> trying to interact.</param>
    /// <param name="permissions">The permission that's gonna be searched for.</param>
    /// <param name="requiresAllPermissions">Whether all permissions are required.</param>
    /// <returns>Whether the player has the required keycard.</returns>
    public static bool HasKeycardPermission(this Player player, KeycardPermissions permissions, bool requiresAllPermissions = false)
    {
        return requiresAllPermissions
            ? player.Items.Any(item => item is Keycard keycard && keycard.Permissions.HasFlag(permissions))
            : player.Items.Any(item => item is Keycard keycard && (keycard.Permissions & permissions) != 0);
    }
}