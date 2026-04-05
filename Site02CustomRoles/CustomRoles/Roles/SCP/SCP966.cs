using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CustomPlayerEffects;
using CustomRoles.Abilities;
using CustomRoles.API;
using Discord;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Roles;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp0492;
using MEC;
using PlayerRoles;
using ProjectMER.Features;
using ProjectMER.Features.Extensions;
using ProjectMER.Features.Objects;
using Site02;
using Site02.API.Customeffect;
using Site02.Customeffect;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;
using NightVision = Site02.Customeffect.NightVision;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp0492)]
public class SCP966 : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 20;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 12;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp0492;

    public override int MaxHealth { get; set; } = 800;
    
    public override string Name { get; set; } = "<color=red>SCP-966</color>";

    public override string Description { get; set; } =
        $"<size=80%>体は脆く、動きも鈍いが、不可視の体を持ち、\n" +
        $"特殊な波長を発して近くの人間に対して妨害を行う。\n" +
        $"<alpha=#88><size=70%>" +
        $"Active[ALT]: 「騒霊」\n" +
        $"近くのプレイヤーに対して、自身の存在を示すサインを送り、相手を弱らせる。\n" +
        $"Active[E]: 「捕食」\n" +
        $"まだ誰にも食べられていない死体を捕食して体力を回復できる。\n" +
        $"Passive: 「不可視の存在」\n" +
        $"NVスコープ、NVゴーグル使用者以外からは姿が見えない。\n" +
        $"Passive: 「不眠症」\n" +
        $"近くの人間の特定の行動を封じる。\n" +
        $"更に、人数に応じて移動速度が上昇する。</size>";

    public override string CustomInfo { get; set; } = "SCP-966";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 100;

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {
        new SCP966Echo(),
    };
    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.Dying += OnDying;
        Exiled.Events.Handlers.Player.AimingDownSight += OnAiming;
        Exiled.Events.Handlers.Player.DroppingItem += OnDropping;
        Exiled.Events.Handlers.Player.ChangingItem += OnChangingItem;

        Exiled.Events.Handlers.Scp0492.ConsumedCorpse += OnConsumed;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        Exiled.Events.Handlers.Player.Dying -= OnDying;
        Exiled.Events.Handlers.Player.AimingDownSight -= OnAiming;
        Exiled.Events.Handlers.Player.DroppingItem -= OnDropping;
        Exiled.Events.Handlers.Player.ChangingItem -= OnChangingItem;

        Exiled.Events.Handlers.Scp0492.ConsumedCorpse -= OnConsumed;
        base.UnsubscribeEvents();
    }
    public const float InsomniaDistance = 8f;
    public static bool IsHalloween => GameCore.Version.ActiveHoliday == MapGeneration.Holidays.HolidayType.Halloween;
    public static bool IsChristmas => GameCore.Version.ActiveHoliday == MapGeneration.Holidays.HolidayType.Christmas;
    private void OnDropping(DroppingItemEventArgs ev)
    {
        if (ev.Player.GetCustomEffectIntensity<NightVision>() == 3)
        {
            NVScopeUser.Remove(ev.Player);
            ev.Player.RemoveCustomEffect<NightVision>();
        }
    }
    private void OnChangingItem(ChangingItemEventArgs ev)
    {
        if (ev.Player.GetCustomEffectIntensity<NightVision>() == 3)
        {
            NVScopeUser.Remove(ev.Player);
            ev.Player.RemoveCustomEffect<NightVision>();
        }
    }

    private void OnConsumed(ConsumedCorpseEventArgs ev)
    {
        if (Check(ev.Player))
            ev.ConsumeHeal = 120;
    }
    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (Check(ev.Attacker))
        {
            ev.Player.EnableEffect<Disabled>(0.35f, true);
            ev.Amount *= 0.875f;
            AudioClips.CreatePlayerOnly(ev.Player, "TearDamage", 0.8f);
        }
    }
    private void OnDying(DyingEventArgs ev)
    {
        if (!Check(ev.Player))
        {
            NVScopeUser.Remove(ev.Player);
            ev.Player.RemoveCustomEffect<NightVision>();
            return;
        }

        Timing.CallDelayed(1f, delegate
        {
            var rag = Ragdoll.GetLast(ev.Player);
            var sche = ObjectSpawner.SpawnSchematic("2SCP966DeadModel", rag.Position, rag.Rotation);
            rag.Destroy();
        });

        Cassie.MessageTranslated("SCP 9 6 6 successfully TERMINATED", "SCP-966の無力化に成功しました。");
    }
    private List<Player> NVScopeUser { get; } = new();

    public void OnAiming(AimingDownSightEventArgs ev)
    {
        Timing.CallDelayed(0.1f, delegate
        {
            if (CustomRole.Get(12u).TrackedPlayers.Count > 0)
            {
                if (ev.Firearm.TryGetAttachment(InventorySystem.Items.Firearms.Attachments.AttachmentName.NightVisionSight, out var NV))
                {
                    if (ev.Firearm.NightVisionEnabled)
                    {
                        foreach (var scp966 in _scp966Roles.Values)
                        {
                            if (scp966.Owner != null)
                            {
                                if (!NVScopeUser.Contains(ev.Player) && ev.AdsIn && !ev.Player.IsAffectingCustomEffect<NightVision>())
                                {
                                    NVScopeUser.Add(ev.Player);
                                    ev.Player.ExecuteCustomEffect<NightVision>(0, 3);
                                }
                                else if (NVScopeUser.Contains(ev.Player))
                                {
                                    NVScopeUser.Remove(ev.Player);
                                    ev.Player.RemoveCustomEffect<NightVision>();
                                }
                            }
                        }
                    }
                    else if (ev.Player.GetCustomEffectIntensity<NightVision>() == 3)
                    {
                        NVScopeUser.Remove(ev.Player);
                        ev.Player.RemoveCustomEffect<NightVision>();
                    }
                }
            }
        });
    }
    protected override void RoleRemoved(Exiled.API.Features.Player player)
    {
        if (TrackedPlayers.Count == 0)
        {
            Reset();
        }
        else
        {
            Model.Remove(player);
        }

        base.RoleRemoved(player);
    }
    private void Reset()
    {
        Model.Clear();
        _scp966Roles.Clear();
    }
    private static Dictionary<Player, SchematicObject> Model = new Dictionary<Player, SchematicObject>();
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        if (TrackedPlayers.Count == 1)
        {
            Reset();
        }

        if (Exiled.CustomItems.API.Features.CustomItem.TryGet(6, out var ciNV) && ciNV.TrackedSerials.Count < 2)
        {
            var NVSpawnPoint1 = Room.Get(RoomType.Hcz106).Transform.TransformPoint(new Vector3(19.5f, 1.5f, -7));
            var NVSpawnPoint2 = Room.Get(RoomType.LczArmory).Transform.TransformPoint(new Vector3(4, 1, 2));

            Exiled.CustomItems.API.Features.CustomItem.TrySpawn(6, NVSpawnPoint1, out var nv1);

            if (ciNV.TrackedSerials.Count < 2)
            {
                Exiled.CustomItems.API.Features.CustomItem.TrySpawn(6, NVSpawnPoint2, out var nv2);
            }
        }

        player.Position = Room.Get(RoomType.LczGlassBox).Transform.TransformPoint(4.5f, 2, 1.5f);

        foreach (var GR18 in Exiled.API.Features.Doors.Door.List.Where(x => x.Type == DoorType.GR18Gate || x.Type == DoorType.GR18Inner))
        {

            int SaveID = Site02.Component.Component.RoundID;

            GR18.Lock(15, DoorLockType.AdminCommand);
            Timing.CallDelayed(15, delegate
            {
                if (SaveID == Site02.Component.Component.RoundID)
                    GR18.IsOpen = true;
            });
        }

        FpcRole scp966 = player.Role as FpcRole;

        _scp966Roles[player] = player.Role as FpcRole;

        scp966.IsInvisibleFor.Clear();

        Model[player] = Site02.API.GlowObjects.AttachCustomModel(player, "1SCP966Model", Vector3.zero, true);

        if (IsHalloween)
        {
            var pump = Site02.API.GlowObjects.AddPlayerDecorate(player, "3PumpkinHead", true);
            pump.transform.localPosition = Vector3.up * 0.255f;
        }

        if (IsChristmas)
        {
            var pump = Site02.API.GlowObjects.AddPlayerDecorate(player, "3PresentBox", true);
        }

        Site02.API.HumeHealSystem.Attach(player, HumeMax, 15, 20, 8);
        player.EnableEffect<Fade>(255, 0);

        Timing.CallDelayed(1, delegate
        {
            player.Scale = new Vector3(1.06f, 1.16f, 1.06f);
            activeHoTs[player] = Timing.RunCoroutine(Insomnia(player));
        });
    }

    private static Dictionary<Player, FpcRole> _scp966Roles = new Dictionary<Player, FpcRole>();
    public const byte MovementPenalty = 14;
    private IEnumerator<float> Insomnia(Player player)
    {
        _scp966Roles[player] = player.Role as FpcRole;

        FpcRole scp966 = _scp966Roles[player];

        while (TrackedPlayers.Contains(player) && Round.InProgress)
        {
            if (player.GetEffectIntensity<Slowness>() < MovementPenalty)
                player.EnableEffect<Slowness>(MovementPenalty, 0);

            foreach (var plys in Player.List.Where(x => x != player))
            {
                if (plys != null)
                {
                    if (Model.TryGetValue(player, out var value))
                    {
                        bool IsHuman = plys.IsHuman && !Site02.Extensions.PlayerExtension.IsCustomSCPRole(plys);
                        bool CheckEffect = !plys.IsAffectingCustomEffect<NightVision>() && !plys.IsEffectActive<Scp1344>();

                        if (IsHuman && CheckEffect)
                        {
                            scp966.IsInvisibleFor.Add(plys);
                            ProjectMER.Features.Extensions.CullingExtensions.DestroySchematic(plys, Model[scp966.Owner]);
                        }
                        else if (plys.IsEffectActive<Scp1344>() && !plys.IsAffectingCustomEffect<NightVision>())
                        {
                            scp966.IsInvisibleFor.Remove(plys);
                        }
                        else
                        {
                            if (plys != scp966.Owner)
                            {
                                ProjectMER.Features.Extensions.CullingExtensions.SpawnSchematic(plys, Model[scp966.Owner]);
                                scp966.IsInvisibleFor.Remove(plys);
                            }
                        }
                    }
                }
            }

            var nearhumans = Player.List.Where(p => p.IsHuman && Vector3.Distance(p.Position, player.Position) <= InsomniaDistance);
            int count = nearhumans.Count();

            if (count == 0)
            {
                goto loop;
            }

            foreach (Player humans in nearhumans)
            {
                if (humans != null)
                {
                    humans.EnableEffect<AmnesiaItems>(InsomniaDuration, false);
                    if (humans.GetEffectIntensity<Slowness>() <= slowinten)
                    {
                        humans.EnableEffect<Slowness>(slowinten, InsomniaDuration, false);
                    }

                    Site02.API.Customeffect.EffectManager.ChangeCustomEffectDuration(humans, CustomEffectType.Hindered, InsomniaDuration);
                }
            }

            byte speedinten = (byte)(3 * count);

            if (player.GetEffectIntensity<MovementBoost>() <= speedinten)
            {
                player.EnableEffect<MovementBoost>(speedinten, 8, false);
            }

        loop:
            yield return Timing.WaitForSeconds(delay);
        }
    }
    private float InsomniaDuration = 1;
    private static byte slowinten = 4;
    private static float delay = 0.1f;
}