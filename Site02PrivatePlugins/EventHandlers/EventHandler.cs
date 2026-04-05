using System;
using System.Collections.Generic;
using CustomPlayerEffects;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp049;
using Exiled.Events.Handlers;
using MEC;
using Player = Exiled.Events.Handlers.Player;
using APIPlayer = Exiled.API.Features.Player;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using Exiled.Events.EventArgs.Scp173;
using static Site02.Component.Component;
using Exiled.API.Extensions;
using Round = Exiled.API.Features.Round;
using Site02.PlayerStatus;
using PlayerRoles.FirstPersonControl;
using VoiceChat;
using VoiceChat.Networking;
using IVoiceRole = PlayerRoles.Voice.IVoiceRole;
using Site02.ConfigObjects;
using PlayerRoles.Voice;
using Intercom = Exiled.API.Features.Intercom;
using Site02.EventHandlers.ActiveSkills;
using Site02.EventHandlers.ActiveSkills.Shift;
using Log = Exiled.API.Features.Log;
using Site02.EventHandlers.ActiveSkills.C;
using Exiled.Events.EventArgs.Scp079;
using Site02.RandomEvents;
using Ragdoll = Exiled.API.Features.Ragdoll;
using Pickup = Exiled.API.Features.Pickups.Pickup;
using ProjectMER.Features.Objects;
using Exiled.API.Features;
using Site02.API;
using Exiled.Events.EventArgs.Scp096;
using Site02.Customeffect;
using Site02.API.Customeffect;
using EffectManager = Site02.Customeffect.EffectManager;
using Exiled.API.Features.Roles;
using Site02.Extensions;
using Site02.PlayData;
using static Site02.PlayData.PlayData;
using Site02.PlayData.Writer;
using Interactables.Interobjects.DoorUtils;
using Site02.PluginMod.SCPsMod.SCP3114;
using Exiled.API.Features.Items;
using Exiled.API.Features.Toys;
using GameCore;
using LabApi.Events.Arguments.Scp3114Events;
using Exiled.Events.EventArgs.Scp3114;
using LabApi.Features.Wrappers;
using InventorySystem.Items.Keycards;
using PlayerRoles.PlayableScps.Scp079.Map;
using CommandSystem.Commands.Shared;
using NightVision = Site02.Customeffect.NightVision;
using Exiled.CustomItems.API.Features;
using Exiled.API.Features.Items.Keycards;
namespace Site02;

public class EventHandler : MonoBehaviour
{
    public SSSHandler sssHandler = new SSSHandler();
    public RegistrationPlayData playData = new RegistrationPlayData();

    private List<APIPlayer> UsingMedList { get; set; } = new List<APIPlayer>();

    public static Config config = Plugin.Instance.Config;

    public static List<CoroutineHandle> RunningCoroutines = new();

    private string DisableMessage = "イベント中は\n" +
                                    "<b>射撃 / ロッカー開閉 / ブリンク移動</b>\n" +
                                    "が無効化されています。";

    public EventHandler()
    {
        Player.PreAuthenticating += OnPreAuth;
        Player.Verified += OnVerified;
        Player.Joined += OnJoined;
        Player.Left += OnLeft;

        Player.Jumping += OnJumping;
        Player.Shooting += OnShooting;
        Player.UsingItemCompleted += OnUsingItemCompleted;
        Player.UsingItem += OnUsingItem;
        Player.CancelledItemUse += OnCanceledItemUse;
        Player.SearchingPickup += OnSerchingItem;
        Player.Hurting += OnHurting;
        Player.Hurt += OnHurt;
        Player.Dying += OnDying;
        Player.Died += OnDied;
        Player.DroppingItem += OnDroppingItem;
        Player.EscapingPocketDimension += OnPDEscape;
        Player.FailingEscapePocketDimension += OnFailedPDEscape;
        
        Player.ChangingRole += OnChangingRole;
        Player.Spawned += OnSpawned;
        Player.Escaping += OnEscaping;
        Player.ReceivingEffect += OnReceivingEffect;
        Player.InteractingLocker += OnIntLocker;
        Player.InteractingDoor += OnIntDoor;
        Player.TogglingNoClip += OnNoClip;
        Player.ChangingMoveState += OnChangiMove;
        Player.VoiceChatting += OnPlayerUsingVoiceChat;
        Player.Handcuffing += OnHandcuffing;
        Player.Healing += OnHealing;
        Player.ReloadingWeapon += OnReloading;


        Exiled.Events.Handlers.Warhead.Detonated += OnDetonated;

        Scp049.Attacking += OnAttackingPlague;
        Scp049.StartingRecall += OnStartingRecall;
        Scp079.GainingExperience += OnGainingExperience;
        Scp079.GainingLevel += OnGainingLevel;
        Scp106.Attacking += OnAttackingOldman;
        Scp173.Blinking += OnBlinking;
        Exiled.Events.Handlers.Scp3114.Disguising += OnDisguising;

        sssHandler.RegistServerSetting();

        var _stats = new Site02.DiscordSender.DiscordStats(Plugin.Instance, config);
        _stats.Start();
    }

    ~EventHandler()
    {
        Player.PreAuthenticating -= OnPreAuth;
        Player.Verified -= OnVerified;
        Player.Joined -= OnJoined;
        Player.Left -= OnLeft;
        
        Player.Jumping -= OnJumping;
        Player.Shooting -= OnShooting;
        Player.UsingItemCompleted -= OnUsingItemCompleted;
        Player.UsingItem -= OnUsingItem;
        Player.CancelledItemUse -= OnCanceledItemUse;
        Player.SearchingPickup -= OnSerchingItem;
        Player.Hurting -= OnHurting;
        Player.Hurt -= OnHurt;
        Player.Dying -= OnDying;
        Player.Died -= OnDied;
        Player.DroppingItem -= OnDroppingItem;
        Player.EscapingPocketDimension -= OnPDEscape;
        Player.FailingEscapePocketDimension -= OnFailedPDEscape;
        Player.ChangingRole -= OnChangingRole;
        Player.Spawned -= OnSpawned;
        Player.Escaping -= OnEscaping;
        Player.ReceivingEffect -= OnReceivingEffect;
        Player.InteractingLocker -= OnIntLocker;
        Player.InteractingDoor -= OnIntDoor;
        Player.TogglingNoClip -= OnNoClip;
        Player.ChangingMoveState -= OnChangiMove;
        Player.VoiceChatting -= OnPlayerUsingVoiceChat;
        Player.Handcuffing -= OnHandcuffing;
        Player.Healing -= OnHealing;
        Player.ReloadingWeapon -= OnReloading;

        Exiled.Events.Handlers.Warhead.Detonated -= OnDetonated;
        
        Scp049.Attacking -= OnAttackingPlague;
        Scp049.StartingRecall -= OnStartingRecall;
        Scp079.GainingExperience -= OnGainingExperience;
        Scp079.GainingLevel -= OnGainingLevel;
        Scp106.Attacking -= OnAttackingOldman;
        Scp173.Blinking -= OnBlinking;
        Exiled.Events.Handlers.Scp3114.Disguising -= OnDisguising;

        sssHandler.UnRegistServerSetting();
    }

    public void OnPreAuth(PreAuthenticatingEventArgs ev)
    {
        var result = Component.ConnectionValidator.CheckIsAllowConnect(ev.UserId, ev.Country, ev.IpAddress);
        if (!result.IsAllow)
        {
            ev.Reject(result.Cause, true);
        }
    }

    public void OnVerified(VerifiedEventArgs ev)
    {
        if (ev.Player == null)
            return;

        if (config.is_use_ipchecker)
        {
            var result = Component.ConnectionValidator.CheckIsAllowConnect(ev.Player);
            if (!result.IsAllow)
            {
                ev.Player.Disconnect(result.Cause);
            }
        }

        RegistrationPlayData.RegistrationPlayer(ev.Player);

        if (Round.InProgress || Round.IsLobby)
        {
            DiscordSender.Sender.ConnectDiscordSender.SendJoinedEmbedToDiscord(ev.Player);
        }
    }

    public void OnJoined(JoinedEventArgs ev)
    {
        if (ev.Player == null)
            return;

        Timing.CallDelayed(3, delegate
        {
            string message = FormatJoinMessage(ev.Player);

            if (!string.IsNullOrEmpty(message))
            {
                ev.Player.Broadcast((ushort)config.JoinMessageDuration, message);
            }
        });
    }
    public string FormatJoinMessage(Exiled.API.Features.Player player) =>
    string.IsNullOrEmpty(config.JoinMessage) ? string.Empty : config.JoinMessage.Replace("%player%", player.Nickname).Replace("%server%", Exiled.API.Features.Server.Name).Replace("%count%", $"{Exiled.API.Features.Player.Dictionary.Count}");
    public bool RoundEnding { get; set; }
    public void OnLeft(LeftEventArgs ev)
    {
        if (ev.Player == null)
            return;

        Info.Info.ExInfoNotice.Remove(ev.Player);
        Info.Info.BaseHint.Remove(ev.Player);

        WriteLastPlayedData.Write(ev.Player);

        int RemainPlayers = PlayerExtension.GetRealPlayers() - 1;

        if (Round.InProgress || Round.IsLobby)
        {
            DiscordSender.Sender.DisconnectSender.SendDisconnectEmbedToDiscord(ev.Player);
        }

        Log.Info($"残りプレイヤー数 {RemainPlayers}");

        if (Round.InProgress)
        {
            if (RemainPlayers == 1)
            {
                Exiled.API.Features.Log.Info("プレイヤーが一名のみになりました。ラウンドを再起動します。");

                Timing.CallDelayed(5f, () =>
                {
                    RoundEnding = false;
                    Round.Restart(false);
                    
                });

                foreach (var player in APIPlayer.List)
                {
                    player.Broadcast(5, "対戦相手が退出しました。5秒後に試合を終了します。");
                }
            }
            else if (RemainPlayers == 0)
            {
                RoundEnding = false;
                Exiled.API.Features.Log.Info("プレイヤーが居なくなりました。ラウンドを再起動します。");
                Round.Restart(false);
            }
        }
    }

    public void OnJumping(JumpingEventArgs ev)
    {
        if (ev.Player.IsEffectActive<Ensnared>())
        {
            ev.IsAllowed = false;
            return;
        }
        if (!(ev.Player.IsEffectActive<Invigorated>() || ev.Player.IsEffectActive<Scp207>()))
        {
            if (ev.Player.Stamina > 0.05f && (ev.Player.IsHuman || (ev.Player.IsScp && config.scp_affected)))
            {
                ev.Player.Stamina -= config.stamina_decrease;
            }

            Timing.CallDelayed(0.1f, delegate
            {
                float dur = 2;
                byte maxinten = 80;
                byte HeavyFootIntensity = ev.Player.GetEffectIntensity<HeavyFooted>();
                
                HeavyFootIntensity = Math.Min(maxinten, (byte)(HeavyFootIntensity * 2));

                if (HeavyFootIntensity <= 0)
                {
                    HeavyFootIntensity = 5;
                }
                else if (HeavyFootIntensity >= maxinten)
                {
                    dur = 0.1f;
                }

                ev.Player.EnableEffect<HeavyFooted>(HeavyFootIntensity, dur, true);
            });
        }
    }

    public void OnShooting(ShootingEventArgs ev)
    {
        ev.IsAllowed = true;
        if (DisablerForEv)
        {
            ev.IsAllowed = false;
            ev.Player.ShowHint($"{DisableMessage}");
        }
    }

    public void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (ev.Item.Type == ItemType.SCP1853)
        {
            ev.Player.Stamina += ev.Player.Stamina + 0.5f;
        }
        else if (ev.Item.Type == ItemType.Painkillers)
        {
            float num = byte.Parse(config.painkiller_duration);
            ev.Player.EnableEffect<DamageReduction>(config.painkiller_intensity, num, false);
            ev.Player.Heal(float.Parse(config.painkillers_bonus_heal));
        }
        else if (ev.Item.Type == ItemType.Adrenaline)
        {
            ev.Player.EnableEffect<MovementBoost>(config.adrenaline_intensity, config.adrenaline_duration, true);

            if (EffectManager.IsAffect(ev.Player, 11))
            {
                ev.Player.AddAhp(5, 90, 1.2f, 0.7f, 15);
            }
        }
        else if (ev.Item.Type == ItemType.SCP500)
        {
            float num3 = config.scp500_duration;
            ev.Player.EnableEffect<DamageReduction>(config.scp500_intensity, num3, false);
            EffectManager.ExecuteEffects<Immunity>(ev.Player, 10d, 1);
        }
        else if (ev.Item.Type == ItemType.Medkit)
        {
            ev.Player.Heal(float.Parse(config.medi_bonus_heal));
            UsingMedList.Remove(ev.Player);
        }
    }

    public void OnUsingItem(UsingItemEventArgs ev)
    {
        if (ev.Item.Type == ItemType.Adrenaline)
        {
            ev.Player.ArtificialHealth = Math.Min(ev.Player.MaxArtificialHealth, ev.Player.ArtificialHealth - config.ahp_debuff);
        
            if (ev.Player.Role.Type == RoleTypeId.Scp049)
            {
                CalmnessLevel.Calmness[ev.Player] = 0;
            }
        }
        else if (ev.Item.Type == ItemType.Medkit && bool.Parse(config.medi_slowness))
        {
            if (!UsingMedList.Contains(ev.Player) && !ev.Player.IsEffectActive<Disabled>() && !(ev.Player.IsEffectActive<Invigorated>() || ev.Player.IsEffectActive<Scp1853>()))
            {
                UsingMedList.Add(ev.Player);
                ev.Player.EnableEffect<Disabled>(1, 4);
            }
        }
    }

    public void OnCanceledItemUse(CancelledItemUseEventArgs ev)
    {
        if (UsingMedList.Contains(ev.Player))
        {
            UsingMedList.Remove(ev.Player);
            ev.Player.DisableEffect<Disabled>();
        }
    }

    List<APIPlayer> FFDamageIgnore = new List<APIPlayer>();

    List<RoleTypeId> Event7TargetSCPs = new List<RoleTypeId>() 
    { 
        RoleTypeId.Scp173,
        RoleTypeId.Scp096,
        RoleTypeId.Scp049,
    };

    public void OnSerchingItem(SearchingPickupEventArgs ev)
    {
        if (EffectManager.IsAffect<Hindered>(ev.Player))
        {
            ev.IsAllowed = false;
            return;
        }
    }
    private List<APIPlayer> SCP939StaminaHeal = new();
    public void OnHurting(HurtingEventArgs ev)
    {
        if (ev.Player is null || ev.IsInstantKill)
            return;

        RoleTypeId role = ev.Player.Role.Type;

        if (EffectManager.IsAffect(ev.Player, 16))
        {
            ev.IsAllowed = false;
            return;
        }

        if (EffectManager.IsAffect(ev.Player, 9))
        {
            ev.Amount *= 5;
        }

        if (ev.Player.CurrentItem is not null && ev.Player.CurrentItem is Jailbird jailitem)
        {
            if (!jailitem.Base._chargeLoadStopwatch.IsRunning)
            {
                ev.Amount *= 0.8f;
            }
        }

        if (RandomEventChance.CurrentEventID == 7)
        {
            if (ev.Player.HumeShield == 0 && Event7TargetSCPs.Contains(ev.Player.Role.Type))
            {
                ev.Amount *= 0.7f;
            }
            else if (ev.Player.HumeShield == 0 && ev.Player.IsScp && ev.Player.Role.Type != RoleTypeId.Scp0492)
            {
                ev.Amount *= 0.8f;
            }
        }

        if (role == RoleTypeId.Scp173)
        {
            if (ev.Player.Role.Is<Scp173Role>(out var scp173))
            {
                ev.Amount *= Math.Min(config.scp173MaxTrackReducation, 1 - ((scp173.ObservingPlayers.Count() * 0.01f) * config.scp173TrackReducation));
            }

            if (Active173C.IsEnableCSkill)
            {
                ev.Amount *= 0.75f;
            }
        }
        else if (role == RoleTypeId.Scp939)
        {
            if (config.scp939HurtStaminaHealAmount > 0 && !SCP939StaminaHeal.Contains(ev.Player))
            {
                ev.Player.Stamina += 0.09f;
                SCP939StaminaHeal.Add(ev.Player);
                Timing.CallDelayed(config.scp939HurtStaminaHealInterval, delegate
                {
                    SCP939StaminaHeal.Remove(ev.Player);
                });
            }
        }

        if (ev.DamageHandler is not null)
        {
            if (ev.DamageHandler.Type == DamageType.Poison && EffectManager.IsAffect(ev.Player, 8))
            {
                ev.Amount = 2;
            }
            else if (ev.DamageHandler.Type == DamageType.Bleeding)
            {
                if (ev.Player.IsHuman && ev.Amount < 10)
                {
                    ev.Amount = 10;
                    ev.Player.PlaceBlood(ev.Player.Position, ev.Player.Transform.forward, ev.Player.Role.Type, 0);
                }
                else if (ev.Player.IsScp)
                {
                    float amount = Math.Min(50 - 2, ev.Player.MaxHealth * 0.01f);

                    ev.Amount = amount;
                }
            }
            if (ev.Player.IsCustomSCPRole())
            {
                if (role == RoleTypeId.Scp0492)
                {
                    if (ev.DamageHandler.Type == DamageType.Jailbird)
                    {
                        ev.Amount /= 4;
                    }
                }
                else if (role == RoleTypeId.Tutorial)
                {
                    if (ev.DamageHandler.Type == DamageType.Explosion)
                    {
                        ev.Amount *= 3;
                    }
                }
            }
        }

        if (ev.Attacker is not null)
        {
            if ((ev.Player.IsScp && ev.Attacker.IsTutorial) || (ev.Player.IsTutorial && ev.Attacker.IsTutorial))
                return;

            if (ev.Attacker.IsAffectingCustomEffect(CustomEffectType.Strength))
            {
                float amount = 1 + EffectManager.GetCustomEffectIntensity<Strength>(ev.Attacker) * 0.01f;
                ev.Amount *= amount;
            }
            if (ev.Attacker.IsAffectingCustomEffect(CustomEffectType.Weakened))
            {
                float amount = (100 - EffectManager.GetCustomEffectIntensity<Weakened>(ev.Attacker)) * 0.01f;
                ev.Amount *= amount;
            }

            if (Active0492Shift.StrugglingVictims.Contains(ev.Player) && Active0492Shift.StrugglingZombies.Contains(ev.Attacker))
            {
                if (ev.Attacker.Role.Type != RoleTypeId.Scp0492 || !Active0492Shift.MoveDuration[ev.Attacker].IsRunning)
                {
                    Active0492Shift.Release(ev.Player, ev.Attacker);
                }
                ev.IsAllowed = false;
                return;
            }

            if (ev.Attacker.Role.Side == ev.Player.Role.Side && ev.Attacker != ev.Player)
            {
                if (FFDamageIgnore.Contains(ev.Player))
                {
                    ev.IsAllowed = false;
                    return;
                }
                else if (!ev.Player.IsAffectingCustomEffect(8))
                {
                    ev.Amount *= 0.2f;

                    FFDamageIgnore.Add(ev.Player);

                    Timing.CallDelayed(6, delegate
                    {
                        FFDamageIgnore.Remove(ev.Player);
                    });

                    if (ev.Amount > config.FFDamageLimit && Round.InProgress && !ev.Player.IsAffectingCustomEffect<Exposed>())
                    {
                        int realAmount = (int)ev.Amount;
                        ev.Amount = config.FFDamageLimit;

                        string title = "一定以上のFFダメージを検知";
                        string desc = 
                            $"Attacker: {ev.Attacker.Nickname}\n" +
                            $"Damage: {ev.DamageHandler.Type}\n" +
                            $"Amount: {realAmount}\n" +
                            $"ID: {ev.Attacker.UserId}\n" +
                            $"IP: {ev.Attacker.IPAddress}\n";

                        DiscordSender.Sender.CustomSender.SendWebhookEmbedToDiscord(title, desc);
                    }
                }
            }

            if (!ev.Player.IsCustomRole())
            {
                if (config.HurtDamageMultiple.ContainsKey(ev.Player.Role.Type))
                {
                    if (ev.Attacker.CurrentItem is not null && ev.Attacker.CurrentItem.IsWeapon && ev.DamageHandler.Type != DamageType.Explosion)
                    {
                        ev.Amount *= config.HurtDamageMultiple[ev.Player.Role.Type];
                    }
                }
            }
            if (!ev.Attacker.IsCustomSCPRole())
            {
                if (config.AttackDamageMultiple.ContainsKey(ev.Attacker.Role.Type))
                {
                    ev.Amount *= config.AttackDamageMultiple[ev.Attacker.Role.Type];
                }
            }

            if (Exiled.API.Features.Warhead.IsDetonated && ev.Player.IsScp)
            {
                int humans = APIPlayer.List.Where(x => x.IsHuman && !x.IsTutorial).Count();
                float damageMultiple = BaseDamageMultipleAmount;

                damageMultiple = Math.Max(0.5f, damageMultiple - humans * 0.02f);

                ev.Amount *= damageMultiple;
            }
        }
    }


    float BaseDamageMultipleAmount = 0.80f;

    private readonly List<RoleTypeId> InorganicMatter = new List<RoleTypeId>()
    {
        RoleTypeId.Scp173,
        RoleTypeId.Scp3114,
    };

    private Dictionary<APIPlayer, DateTime> IgnoreBleeding = new();

    public void OnHurt(HurtEventArgs ev)
    {
        if (ev.Player == null || ev.DamageHandler == null)
            return;

        WriteDamageData.Write(ev.Attacker, ev.Player, ev.Amount);

        if (HumeHealSystem.AttachedPlayers.Contains(ev.Player))
            HumeHealSystem.LastHurt[ev.Player] = DateTime.Now;

        if (ev.Attacker.CurrentItem is not null && ev.Attacker.CurrentItem is Jailbird atkjailitem)
        {
            atkjailitem.TotalDamageDealt -= ev.Amount * 0.9f;
        }


        if (ev.DamageHandler.Type == DamageType.Falldown && Site02.Plugin.Instance.Config.IsEnableSprainLegs)
        {
            int intensity = Math.Min(40, (int)ev.Amount / 2);
            float duration = Math.Min(30, (int)ev.Amount - 4);

            ev.Player.EnableEffect<Slowness>((byte)intensity, duration, false);
        }
        else if (ev.DamageHandler.Type == DamageType.MicroHid && ev.Player.Role.Type == RoleTypeId.Scp106)
        {
            if (ev.Player.HumeShield == 0)
                ev.Player.MaxHealth -= ev.Amount;

            ev.Player.EnableEffect<FogControl>(5, 8, false);

            if (ev.Player.GetEffectIntensity<Slowness>() <= 10)
                ev.Player.EnableEffect<Slowness>(14, 0.2f, true);

            RecontTimers.AddTime(-1f, $"MicroHIDからダメージを受けた");
        }
        else if ((ev.DamageHandler.Type == DamageType.ParticleDisruptor || ev.DamageHandler.Type == DamageType.Jailbird) && ev.Player.Role.Type == RoleTypeId.Scp106)
        {
            RecontTimers.AddTime(-5, $"特殊武器からダメージを受けた");

            ev.Player.EnableEffect<FogControl>(5, 4, false);

            if (ev.Player.GetEffectIntensity<Slowness>() <= 10)
                ev.Player.EnableEffect<Slowness>(14, 4f, true);

        }

        if (Exiled.API.Features.Warhead.IsDetonated)
        {
            if (ev.Attacker != null && (!IgnoreBleeding.ContainsKey(ev.Player) || !ev.Player.IsAffectingCustomEffect<Regeneration>()) && ev.DamageHandler.Type != DamageType.Bleeding)
            {
                ev.Player.EnableEffect<Bleeding>(1, 40);
            }
        }

        if (ev.Attacker is null)
            return;
    }
    private List<DamageType> EnduranceIgnoreDamageTypes = new List<DamageType>()
    {
        DamageType.Explosion,
        DamageType.MicroHid,
        DamageType.ParticleDisruptor,
        DamageType.Decontamination,
        DamageType.Warhead,
        DamageType.FemurBreaker,
        DamageType.Recontainment,
        DamageType.SeveredEyes,
        DamageType.SeveredHands,
        DamageType.Crushed,
    };

    private List<DamageType> UndyingIgnoreDamageTypes = new List<DamageType>()
    {
        DamageType.Decontamination,
        DamageType.Warhead,
        DamageType.FemurBreaker,
        DamageType.Recontainment,
        DamageType.SeveredEyes,
        DamageType.SeveredHands,
        DamageType.Crushed,
    };

    public void OnDying(DyingEventArgs ev)
    {
        if (ev.Player == null)
            return;

        if (ev.DamageHandler == null)
            return;

        if (!UndyingIgnoreDamageTypes.Contains(ev.DamageHandler.Type))
        {
            if (EffectManager.IsAffect(ev.Player, 13))
            {
                ev.IsAllowed = false;
                ev.Player.Health = 10;
                ev.Player.AddAhp(75, 75, 37.5f, 0);
                ev.Player.Stamina = 1;
                ev.Player.DisableAllEffects();
                ev.Player.ShowHint("死神の手を拒んだ。");
                EffectManager.ClearCustomEffect(ev.Player);
                EffectManager.ExecuteEffects(ev.Player, 60, 0, 2);

                Timing.CallDelayed(2, delegate
                {
                    EffectManager.ExecuteEffects(ev.Player, 58, 0, 9);
                });

                EffectManager.ExecuteEffects<Invincible>(ev.Player, 2, 1);
                ev.Player.EnableEffect<MovementBoost>(36, 2f);
                AudioClips.CreateForPlayer(ev.Player, "Save1", 8, 12, 1.5f);

                return;
            }
        }
        if (ev.Player == ev.Attacker || ev.Attacker == null || ev.Attacker.Role.Side == ev.Player.Role.Side) 
            return;

        if (ev.Player.IsEffectActive<Traumatized>())
        {
            foreach(var scp106 in APIPlayer.List.Where(x => x.Role.Type == RoleTypeId.Scp106))
                scp106.ExecuteCustomEffect<Regeneration>(20, 71.5f);
        }

        if (!EnduranceIgnoreDamageTypes.Contains(ev.DamageHandler.Type) && !EffectManager.IsAffect(ev.Player, 14) && EffectManager.IsAffect(ev.Player, 15) && ev.DamageHandler.Damage >= 0)
        {
            ev.IsAllowed = false;
            ev.Player.Health = 0;
            ev.Player.AddAhp(75, 75, 37.5f, 0);
            ev.Player.Stamina += 0.2f;

            EffectManager.ExecuteEffects(ev.Player, 20, 25, 14);
            EffectManager.RemoveCustomEffect(ev.Player, 15);

            ev.Player.EnableEffect<Invigorated>(200, 2f);
            EffectManager.ExecuteEffects<Invincible>(ev.Player, 1.6f, 1);
            ev.Player.EnableEffect<MovementBoost>(40, 2f);

            EffectManager.RemoveCustomEffect<NightVision>(ev.Player);

            AudioClips.CreateForPlayer(ev.Player, "Save3", 12, 16, 1.5f);

            if (Exiled.API.Features.Warhead.IsDetonated)
            {
                EffectManager.ExecuteEffects(ev.Player, 0, 1, 9);
            }

            return;
        }
        else
            ev.Player.Scale = new UnityEngine.Vector3(1f, 1f, 1f);

        Timing.CallDelayed(0.1f, delegate
        {
            ev.Attacker.ShowHitMarker(2.5f);
        });
    }
    public void OnDied(DiedEventArgs ev)
    {
        if (ev.Player == null)
            return;

        PlayData.Writer.WriteDeadData.Write(ev.Attacker, ev.Player);


        if (ev.Attacker == null)
            return;

        if (config.KillStaminaHeal.TryGetValue(ev.Attacker.Role.Type, out float val))
        {
            ev.Attacker.Stamina += val;
        }

        if (ev.Attacker.IsScp)
        {
            if (ev.Attacker.Role.Type != RoleTypeId.Scp106)
            {
                float amount = config.Healhume;

                if (ev.Attacker.Role.Type == RoleTypeId.Scp173 && Active173C.IsEnableCSkill)
                {
                    amount += 100;
                    ev.Attacker.ExecuteCustomEffect<Regeneration>(30, 25);
                }

                if (Exiled.API.Features.Warhead.IsDetonated)
                {
                    amount = Math.Max(250, ev.Player.MaxHumeShield);
                    ev.Attacker.Heal(Math.Min(250, ev.Attacker.MaxHealth * 0.1f));
                    Customeffect.EffectManager.ExecuteEffects(ev.Attacker, 60, 70, 2);
                }

                ev.Attacker.HumeShield += amount;
            }

            if (ev.Attacker.IsEffectActive<Bleeding>())
            {
                ev.Attacker.DisableEffect<Bleeding>();
                if (!IgnoreBleeding.ContainsKey(ev.Player))
                {
                    IgnoreBleeding.Add(ev.Player, DateTime.Now + TimeSpan.FromSeconds(10));

                    RunningCoroutines.Add(Timing.RunCoroutine(Count(ev.Player)));

                    IEnumerator<float> Count(APIPlayer player)
                    {
                        while (Round.InProgress)
                        {
                            if (IgnoreBleeding.TryGetValue(player, out var val) && val < DateTime.Now || player.IsDead)
                            {
                                IgnoreBleeding.Remove(player);
                                yield break;
                            }

                            yield return Timing.WaitForSeconds(1);
                        }
                    }
                }
            }
        }
    }

    float effectDuration = 6;

    public void OnDroppingItem(DroppingItemEventArgs ev)
    {
        if (ev.Player == null)
            return;

        if (ev.Player.IsAffectingCustomEffect<Overload>())
        {
            ev.IsAllowed = false;
        }
    }
    public void OnAttackingOldman(Exiled.Events.EventArgs.Scp106.AttackingEventArgs ev)
    {
        if (ev.Player.IsCustomRole())
            return;

        if (ev.Target.IsEffectActive<Corroding>())
        {
            RecontTimers.AddTime(10, "PDに引きずりこんだ");
        }
        else if (!ev.Target.IsEffectActive<Traumatized>())
        {
            RecontTimers.AddTime(5, "獲物を傷つけた");
            ev.Target.ExecuteCustomEffect<Hindered>(10, 1);
            ev.Target.ExecuteCustomEffect<Weakened>(20, 10);
            ev.Target.EnableEffect<Disabled>(0.25f, true);
        }
        else
        {
            RecontTimers.AddTime(20, "弄んだ"); 
        }
    }
    public void OnAttackingPlague(AttackingEventArgs ev)
    {
        if (ev.Player.IsCustomRole())
            return;

        if (config.Enable_049_debuff)
        {
            Timing.CallDelayed(0.01f, delegate
            {
                ev.Target.EnableEffect<Disabled>(1, effectDuration, true);
                ev.Target.EnableEffect<Blindness>(1, effectDuration, true);
                ev.Target.EnableEffect<Blurred>(1, 0.5f, true);
                ev.Target.ExecuteCustomEffect<Weakened>(effectDuration, 33);
                ev.Target.ChangeEffectIntensity(EffectType.CardiacArrest, 1, effectDuration);
            });
        }
    }
    public void OnStartingRecall(StartingRecallEventArgs ev)
    {
        if (!ev.Player.IsCustomRole())
        {
            string scheName = "1DoctorBag";
            SchematicObject DoctorBag = Site02.API.GlowObjects.AddPlayerDecorate(ev.Player, scheName);

            Timing.CallDelayed(0.1f, delegate
            {
                RunningCoroutines.Add(Timing.RunCoroutine(TrackBag()));
            });

            IEnumerator<float> TrackBag()
            {
                while (Round.InProgress)
                {
                    if (!ev.Scp049.IsRecalling)
                    {
                        Site02.API.GlowObjects.RemovePlayerDecorate(ev.Player, scheName);
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(1);
                }
            }
        }
    }
    public void OnPDEscape(EscapingPocketDimensionEventArgs ev)
    {
        var Scp106 = Exiled.API.Features.Player.List.Where(x => x.Role.Type == RoleTypeId.Scp106).ToList();
        foreach (var Oldman in Scp106)
        {
            Oldman.ShowHitMarker(0.5f);
        }
    }
    public void OnFailedPDEscape(FailingEscapePocketDimensionEventArgs ev)
    {
        var Scp106 = Exiled.API.Features.Player.List.Where(x => x.Role.Type == RoleTypeId.Scp106).ToList();
        foreach (var Oldman in Scp106)
        {
            PlayData.Writer.WriteFailedEscapePD.Write(Oldman);
            Oldman.ShowHitMarker(2.5f);
        }
    }
    public void OnChangingRole(ChangingRoleEventArgs ev)
    {
        if (ev.Player == null || ev == null)
        {
            Log.Warn($"{nameof(OnChangingRole)}: Triggering player is null.");
            return;
        }

        //CommonUtil Item

        if (config.StartingInventories.ContainsKey(ev.NewRole) && !ev.ShouldPreserveInventory)
        {
            if (ev.Items == null)
            {
                Log.Warn("items is null");
                return;
            }

            ev.Items.Clear();
            ev.Items.AddRange(StartItems(ev.NewRole, ev.Player));

            if (config.StartingInventories[ev.NewRole].Ammo != null && config.StartingInventories[ev.NewRole].Ammo.Count > 0)
            {
                if (config.StartingInventories[ev.NewRole].Ammo.Any(s => string.IsNullOrEmpty(s.Group) || s.Group == "none"))
                {
                    ev.Ammo.Clear();
                    foreach ((ItemType type, ushort amount, string group) in config.StartingInventories[ev.NewRole].Ammo)
                    {
                        if (string.IsNullOrEmpty(group) || group == "none")
                        {
                            ev.Ammo.Add(type, amount);
                        }
                    }
                }
            }
        }

        if (ev.Player.IsNPC)
            return;

        ev.Player.Scale = new UnityEngine.Vector3(1f, 1f, 1f);
        EffectManager.ClearCustomEffect(ev.Player);
        CampTimer.LeftCampTimer(ev.Player);
        API.GlowObjects.ClearPlayerDecorate(ev.Player);
        API.GlowObjects.ClearDecorate(ev.Player.GameObject);
        HumeHealSystem.DeAttach(ev.Player);
        Active0492Shift.Release(ev.Player);
        PlayerFFDamageDict.Remove(ev.Player.UserId);
    }
    private IEnumerator<float> Heal106(APIPlayer player)
    {
        while (player.Role.Type == RoleTypeId.Scp106 && !Exiled.API.Features.Warhead.IsDetonated && config.Oldmen_regene_amount > 0 && player.IsAlive)
        {
            if (player.Health < player.MaxHealth)
            {
                player.Heal(config.Oldmen_regene_amount);
            }
            yield return Timing.WaitForSeconds(config.Oldmen_regene_delay);
        }
    }

    public List<ItemType> StartItems(RoleTypeId role, Exiled.API.Features.Player player = null)
    {
        List<ItemType> items = new();

        for (int i = 0; i < config.StartingInventories[role].UsedSlots; i++)
        {
            //IEnumerable<ItemChance> itemChances = config.StartingInventories[role][i].Where(x => player == null || string.IsNullOrEmpty(x.Group) || x.Group == "none" || (ServerStatic.PermissionsHandler._groups.TryGetValue(x.Group, out var group) && group == player.Group));
            IEnumerable<ItemChance> itemChances = config.StartingInventories[role][i].Where(x => player == null || string.IsNullOrEmpty(x.Group) || x.Group == "none");
            double r;
            if (config.AdditiveProbabilities)
                r = Plugin.Instance.Rng.NextDouble() * itemChances.Sum(val => val.Chance);
            else
                r = Plugin.Instance.Rng.NextDouble() * 100;

            Log.Debug($"[StartItems] ActualChance ({r})/{itemChances.Sum(val => val.Chance)}");
            foreach ((string item, double chance, string groupKey) in itemChances)
            {
                Log.Debug($"[StartItems] Probability ({r})/{chance}");

                if (r <= chance)
                {
                    if (Enum.TryParse(item, true, out ItemType type))
                    {
                        items.Add(type);
                        break;
                    }
                    else if (Exiled.CustomItems.API.Features.CustomItem.TryGet(item, out Exiled.CustomItems.API.Features.CustomItem customItem))
                    {
                        if (player != null)
                            customItem!.Give(player);
                        else
                            Log.Warn($"{nameof(StartItems)}: Tried to give {customItem!.Name} to a null player.");

                        break;
                    }
                    else
                        Log.Warn($"{nameof(StartItems)}: {item} is not a valid ItemType or it is a CustomItem that is not installed! It is being skipper in inventory decisions.");
                }

                r -= chance;
            }
        }

        return items;
    }

    public void OnSpawned(SpawnedEventArgs ev)
    {
        if (ev.Player == null)
            return;

        RoleTypeId newRole = ev.Player.Role.Type;

        Info.Info.ExInfoNotice[ev.Player] = "";
        Info.Info.BaseHint[ev.Player] = "";

        SkillsManager.Reset(ev.Player);

        if (newRole == RoleTypeId.FacilityGuard && ev.Player.CurrentRoom.Type == RoomType.EzVent)
        {
            ev.Player.Position = Exiled.API.Features.Room.Get(RoomType.EzVent).Transform.TransformPoint(new Vector3(0, 1, 0));
        }

        if (ev.Player.IsAlive && !ev.Player.IsNPC)
        {
            CampTimer.AddCampTimer(ev.Player);
        }

        if (config.HealthValues != null && config.HealthValues.TryGetValue(newRole, out int health))
        {
            ev.Player.Health = health;
            ev.Player.MaxHealth = health;
        }
        
        if (newRole == RoleTypeId.ClassD || ev.Player.Role.Type == RoleTypeId.Scientist)
        {
            ev.Player.EnableEffect<DamageReduction>(40, 120, false);
            ev.Player.ExecuteCustomEffect<Endurance>(60, 1);
        }
        else if (newRole == RoleTypeId.ChaosConscript)
        {

        }
        else if (newRole == RoleTypeId.Scp0492)
        {
            ev.Player.EnableEffect<SpawnProtected>(1, true);
            Active0492Shift.CoolDown(5, ev.Player);
        }
        else if (newRole == RoleTypeId.Scp096)
        {
            ev.Player.EnableEffect<SilentWalk>(10, 0, false);
        }
        else if (newRole == RoleTypeId.Scp106)
        {
            RunningCoroutines.Add(Timing.RunCoroutine(Heal106(ev.Player)));
            Active106C.CoolDown(config._106_C_skill_ct_for_starting_round, ev.Player);
        }
        else if (newRole == RoleTypeId.Scp079)
        {
            RecontTimers.AddTime(60, "");
        }
        else if (newRole == RoleTypeId.Scp3114)
        {
            PluginMod.SCPsMod.SCP3114.OnSpawnedSCP3114.DealSpawnedSCP3114();
            if (ev.Player.Role.Is<Scp3114Role>(out var scp3114))
            {
                FirstPersonMovementModule fpcmove = scp3114.Base.FpcModule;
                fpcmove.SneakSpeed = 2.4f;
            }
        }

        if (ev.OldRole == RoleTypeId.Scp3114)
            PluginMod.SCPsMod.SCP3114.OnSpawnedSCP3114.DealDeSpawnedSCP3114();

        if (APIPlayer.List.Any(x => x.Role.Type == RoleTypeId.Scp3114))
            ev.Player.InfoViewRange = PluginMod.SCPsMod.SCP3114.OnSpawnedSCP3114.AliveScp3114InfoRange;

        if (ev.Player.IsScp || ev.Player.IsCustomSCPRole())
        {
            PluginMod.SCPsMod.SCPs.SurfaceSCPsBuff(ev.Player); 
        };
    }
    public static int BlinkCountInSkillBlackout = 0;
    public static float BlinkCTMultiple
    {
        get
        {
            return Math.Max(0.5f, 1 - BlinkCountInSkillBlackout * 0.03f);
        }
    }
    public static float BlinkCTReduceRatio
    {
        get
        {
            return (1 - BlinkCTMultiple) * 100;
        }
    }

    public void OnBlinking(BlinkingEventArgs ev)
    {
        if (DisablerForEv)
        {
            ev.IsAllowed = false;
            ev.Player.ShowHint($"{DisableMessage}");
            return;
        }

        Timing.CallDelayed(0.01f, delegate
        {
            byte intensity = 10;
            float duration = 5;
            float distance = 7;

            if (ev.Player.Position.y > 250)
            {
                intensity += 5;
                distance += 20;
            }

            if (Exiled.API.Features.Warhead.IsDetonated)
            {
                intensity += 10;
                duration += 2;
            }

            if (ev.Scp173.BreakneckActive)
            {
                intensity -= 6;
                duration -= 3f;
            }
            else if (ev.Player.IsEffectActive<Disabled>())
            {
                ev.Scp173.BlinkCooldown *= 1.2f;
            }

            if (Active173C.IsEnableCSkill)
            {
                intensity += 10;
                duration += 1;
                BlinkCountInSkillBlackout += 1;

                if (ev.Scp173.RemainingBreakneckCooldown > 1)
                {
                    ev.Scp173.RemainingBreakneckCooldown -= 4;
                    ev.Scp173.RemainingTantrumCooldown -= 3;
                }
            }

            if (BlinkCTReduceRatio > 0)
            {
                ev.Scp173.BlinkCooldown *= BlinkCTMultiple;
            }
            foreach (var target in APIPlayer.List.Where(x => x != null && x.IsHuman && Vector3.Distance(x.Position, ev.Player.Position) < distance))
            {
                if (target.GetEffectIntensity<Slowness>() <= intensity)
                {
                    target.EnableEffect<Slowness>(intensity, duration, true);
                }
                target.EnableEffect<Disabled>(1, 0.2f, true);
            }

            if ((bool)!ev.Player.CurrentRoom?.AreLightsOff)
            {
                ev.Player.CurrentRoom.TurnOffLights(0.1f);
                ev.Player.EnableEffect<Ensnared>(1, 0.1f, true);
            }
        });
    }
    public static APIPlayer RecentEscaped = null;
    public void OnEscaping(EscapingEventArgs ev)
    {
        if (ev.Player == null)
            return;

        /*
        if (ev.Player.Role.Is<Scp3114Role>(out var scp3114) && ev.Player.IsCuffed)
        {
            //EscapingSCP3114.DealEscapingSCP3114(ev, scp3114);
        }
        */
        if (ev.Player.IsHuman && !ev.Player.IsCustomSCPRole())
        {
            if (ev.EscapeScenario is EscapeScenario.ClassD or EscapeScenario.CuffedScientist)
            {
                ev.IsAllowed = true;
                EscapedClassDs += 1;
                RecontTimers.AddTime(-10, "Dクラスが脱出した");
            }
            else if (ev.EscapeScenario is EscapeScenario.Scientist or EscapeScenario.CuffedClassD)
            {
                ev.IsAllowed = true;
                EscapedScientists += 1;
                RecontTimers.AddTime(-10, "研究員が脱出した");
            }
            else if (ev.Player.IsCuffed)
            {
                if (ev.Player.Role.Side == Side.Mtf)
                {
                    ev.NewRole = RoleTypeId.ChaosRifleman;
                }
                else if (ev.Player.Role.Side == Side.ChaosInsurgency)
                {
                    ev.NewRole = RoleTypeId.NtfPrivate;
                }
                ev.Player.Role.Set(ev.NewRole, RoleSpawnFlags.All);
                ev.IsAllowed = false;
            }
        }
        else
        {
            if (IsAllowedEscapeSCP(ev.Player))
            {
                ev.Player.Position = new Vector3(40, 315, -33);
                
                if (RecentEscaped == null || RecentEscaped != ev.Player)
                {
                    EscapedSCPs += 1;
                    RecentEscaped = ev.Player;
                    Site02.AudioClips.CreateGlobal("EscapedSCP");
                }

                foreach (var players in APIPlayer.List)
                {
                    players.Broadcast(10, "<size=35><b><color=red>敵対的</color></b><color=#ffd700>なSCPオブジェクトが\n施設から</color><color=#35e664><b>脱出</b></color><color=#ffd700>した。</color></size>");
                }
                Timing.CallDelayed(1, delegate
                {
                    Round.EndRound(true);
                });
            }
            PlayData.Writer.WriteEscapedFacility.Write(ev.Player);

            ev.IsAllowed = false;
        }
    }
    public static bool IsAllowedEscapeSCP(APIPlayer scp)
    {
        bool isZombie = scp.Role.Type == RoleTypeId.Scp0492;
        bool isAllowedScp = (scp.IsScp && !isZombie) || ((scp.IsTutorial || isZombie) && scp.IsCustomSCPRole());
        bool Detonated = Exiled.API.Features.Warhead.IsDetonated;
        bool AllowedEvent = RandomEventChance.CurrentEventID == 7;

        return isAllowedScp && Detonated && AllowedEvent;
    }

    public void OnReceivingEffect(ReceivingEffectEventArgs ev)
    {
        var effect = ev.Effect.GetEffectType();

        if (ev.Player.Role.Type == RoleTypeId.Scp106 && effect == EffectType.Flashed)
        {
            Timing.CallDelayed(0.01f, delegate
            {
                if (ev.Player.TryGetEffect(EffectType.Flashed, out var fls))
                {
                    ev.Player.EnableEffect<Disabled>(1, Math.Min(7, fls.Duration + 0.01f), false);
                    RecontTimers.AddTime(-fls.Duration, "強い光に怯んだ");
                }
            });
        }
    }
    
    public void OnIntLocker(InteractingLockerEventArgs ev)
    {
        if (DisablerForEv)
        {
            ev.IsAllowed = false;
            ev.Player.ShowHint($"{DisableMessage}");
        }
    }

    private List<APIPlayer> DoorIntCD = new();
    public void OnIntDoor(InteractingDoorEventArgs ev)
    {
        bool IsContain = DoorIntCD.Contains(ev.Player);

        if (EffectManager.IsAffect<Hindered>(ev.Player) && !IsContain && UnityEngine.Random.Range(0, 101) < 10)
        {
            IsContain = true;
            DoorIntCD.Add(ev.Player);
            Timing.CallDelayed(0.5f, delegate
            {
                DoorIntCD.Remove(ev.Player);
            });
        }

        if (IsContain)
            ev.IsAllowed = false;
    }
    public void OnNoClip(TogglingNoClipEventArgs ev)
    {
        if (ev.Player is null || !ev.IsAllowed)
            return;

        Site02.EventHandlers.ActiveSkills.SkillsManager.Check(ev.Player, 0);
    }
    public void OnChangiMove(ChangingMoveStateEventArgs ev)
    {
        if (ev == null || ev.Player == null)
            return;

        if (ev.NewState == PlayerMovementState.Sneaking)
        {
            EventHandlers.ActiveSkills.SkillsManager.Check(ev.Player, 1);
        }
        else if (ev.NewState == PlayerMovementState.Sprinting)
        {
            EventHandlers.ActiveSkills.SkillsManager.Check(ev.Player, 2);
        }
    }


    public static readonly HashSet<APIPlayer> ToggledPlayers = [];

    bool IsShowAIIntercomRemainTime = false;
    public void OnDetonated()
    {
        if (RandomEvents.RandomEventChance.CurrentEventID == 7)
        {
            foreach(var players in APIPlayer.List.Where(x => x.IsScp && x.Role.Type != RoleTypeId.Scp0492))
            {
                players.Broadcast(10, "地上脱出地点から\n<color=#ffd700>脱走</color>することが可能になった!");
            }
            foreach(var scps in APIPlayer.List)
            {
                string mes = "SCPオブジェクトが地上から脱出してしまう。!\n" +
                    "地上脱出地点を防衛せよ!";
                if (scps.Role.Side == Side.Mtf)
                {
                    mes = "<size=80%>弾頭の影響によりセキュリティシステムが停止!\n" +
                    "SCPオブジェクトが敷地外へ逃亡する危険性あり!\n" +
                    "<color=#ffd700>地上脱出地点</color> を防衛し、何としてでも阻止せよ!</size>";
                }
                else
                {
                    mes = "<size=80%>弾頭の影響によりセキュリティシステムが停止したため、\n" +
                    "SCPオブジェクトが敷地外へ逃亡出来るようになってしまった。</size>";
                }

                scps.Broadcast(20, mes);
            }
        }

        foreach (Pickup pickup in Pickup.List.ToList())
        {
            if (pickup != null)
            {
                if (pickup.Position.y < 200f)
                    pickup.Destroy();
            }

        }
        foreach (Ragdoll ragdoll in Ragdoll.List.ToList())
        {
            if (ragdoll != null)
            {
                if (ragdoll.Position.y < 200f)
                    ragdoll.Destroy();
            }
        }

        if (config._173_c_skill_detonated_add_usable_count > 0 && config._173_c_skill)
        {
            Active173C.UsableCount += config._173_c_skill_detonated_add_usable_count;
        }

        Timing.CallDelayed(1, delegate
        {
            RunningCoroutines.Add(Timing.RunCoroutine(countafterdetonated()));
        });
    }
    IEnumerator<float> countafterdetonated()
    {
        float time = config.suddendeath_time;
        while (Round.InProgress && Exiled.API.Features.Warhead.IsDetonated)
        {
            yield return Timing.WaitForSeconds(time);

            time = 1;

            if (Round.InProgress && Exiled.API.Features.Warhead.IsDetonated)
            {
                foreach (var player in APIPlayer.List.Where(x => x.IsAlive))
                {
                    EffectManager.ExecuteEffects(player, 0, 1, 9);
                }
            }
        }
    }
    public void OnPlayerUsingVoiceChat(VoiceChattingEventArgs ev)
    {
        if (MovieEffects.WatchingMoviePlayers.Contains(ev.Player) || ev.Player.IsAffectingCustomEffect<Quiet>())
        {
            ev.IsAllowed = false;
            return;
        }

        if (ev.Player.Role.Type == RoleTypeId.Scp079 && ev.Player.Role.Is(out Exiled.API.Features.Roles.Scp079Role scp079) && config.CanUseIntercomByAI)
        {
            if (scp079.Camera.Type == Exiled.API.Enums.CameraType.EzIntercomPanel || scp079.Camera.Type == Exiled.API.Enums.CameraType.EzIntercomBottom)
            {
                TrySCP079UseIntercom(ev);
            }
        }
        else if (ev.Player.IsScp)
        {
            if (ev.VoiceMessage.Channel != VoiceChatChannel.ScpChat)
                return;

            SendTutorial(ev.VoiceMessage, ev.Player);

            if (!AllowedRoles.Contains(ev.Player.Role.Type) || (config.ToggleChat && !ToggledPlayers.Contains(ev.Player)))
                return;

            SendProximityMessage(ev.VoiceMessage, ev.Player);

            if (!config.ToggleChat)
                return;

            ev.IsAllowed = false;
        }
        else if (ev.Player.IsTutorial && ev.Player.IsCustomRole())
        {
            SendSCP(ev.VoiceMessage, ev.Player);
        }
    }
    private const float MinHearDistance = 6f;
    private const float HearDistance = 24f;
    private const float ProxVcVolume = 1.75f;
    private void SendProximityMessage(VoiceMessage msg, APIPlayer Sender)
    {
        if (!ProxChatDictionary.ContainsKey(Sender))
        {
            Speaker speakerObject = Speaker.Create(0, Sender.Position, ProxVcVolume, true, MinHearDistance, HearDistance);
            speakerObject.transform.parent = Sender.Transform;
            ProxChatDictionary.Add(Sender, speakerObject);
        }

        Sender.VoiceChannel = VoiceChatChannel.Proximity;
        var speaker = ProxChatDictionary[Sender];
        var message = new AudioMessage(speaker.Base.NetworkControllerId, msg.Data, msg.DataLength);
        
        var CanHearPlayers = APIPlayer.List.Where(x => Vector3.Distance(x.Position, Sender.Position) <= HearDistance || x.IsDead);


        foreach (APIPlayer player in CanHearPlayers)
        {
            /*
            if (referenceHub.roleManager.CurrentRole is not IVoiceRole voiceRole2)
                continue;

            if (voiceRole2.VoiceModule.ValidateReceive(msg.Speaker, VoiceChatChannel.Proximity) is VoiceChatChannel.None)
                continue;
            */

            player.Connection.Send(message);
        }
    }
    public static Dictionary<APIPlayer, Speaker> ProxChatDictionary { get; set; } = new Dictionary<APIPlayer, Speaker>();
    private void SendTutorial(VoiceMessage msg, APIPlayer Sender)
    {
        foreach (ReferenceHub referenceHub in ReferenceHub.AllHubs)
        {
            if (referenceHub.roleManager.CurrentRole is not IVoiceRole voiceRole2)
                continue;

            if (voiceRole2.VoiceModule.ValidateReceive(msg.Speaker, VoiceChatChannel.Intercom) is VoiceChatChannel.None)
                continue;

            if (APIPlayer.TryGet(referenceHub, out var receiver) && receiver.IsTutorial)
            {
                msg.Channel = VoiceChatChannel.Intercom;
                referenceHub.connectionToClient.Send(msg);
            }
        }
    }


    private void SendSCP(VoiceMessage msg, APIPlayer Sender)
    {
        foreach (ReferenceHub referenceHub in ReferenceHub.AllHubs)
        {
            if (referenceHub.roleManager.CurrentRole is not IVoiceRole voiceRole2)
                continue; 

            if (voiceRole2.VoiceModule.ValidateReceive(msg.Speaker, VoiceChatChannel.ScpChat) is VoiceChatChannel.None)
                continue;

            msg.Channel = VoiceChatChannel.Intercom;
            referenceHub.connectionToClient.Send(msg);
        }
    }
    private void TrySCP079UseIntercom(VoiceChattingEventArgs ev)
    {
        if (ev.Player.VoiceChannel != VoiceChatChannel.Proximity)
            return;

        if (Intercom.State == PlayerRoles.Voice.IntercomState.Ready)
        {
            Intercom.State = PlayerRoles.Voice.IntercomState.InUse;
            Intercom.PlaySound(true);
            Exiled.API.Features.Map.PlayAmbientSound(13);
            Intercom.SpeechRemainingTime = config.SpeechRemainingTimeByAI;
        }
        else if (Intercom.State == IntercomState.InUse && Intercom.Speaker == null)
        {
            AIUsingIntercom(ev.VoiceMessage);
            ev.IsAllowed = false;

            if (!IsShowAIIntercomRemainTime)
            {
                IsShowAIIntercomRemainTime = true;
                if (Intercom.State == PlayerRoles.Voice.IntercomState.InUse)
                {
                    ev.Player.Broadcast(1, $"<size=75%>残り放送可能時間: {(int)Intercom.SpeechRemainingTime} 秒</size>");
                }

                Timing.CallDelayed(1, delegate
                {
                    IsShowAIIntercomRemainTime = false;
                });
            }

            return;
        }
        else if (Intercom.State == IntercomState.Cooldown)
        {
            if (!IsShowAIIntercomRemainTime)
            {
                IsShowAIIntercomRemainTime = true;
                if (Intercom.State == PlayerRoles.Voice.IntercomState.Cooldown)
                {
                    ev.Player.Broadcast(1, $"<size=75%>クールダウン中 残り: {(int)Intercom.RemainingCooldown} 秒</size>");
                }

                Timing.CallDelayed(1, delegate
                {
                    IsShowAIIntercomRemainTime = false;
                });
            }
        }
    }
    private void AIUsingIntercom(VoiceMessage msg)
    {
        foreach (ReferenceHub referenceHub in ReferenceHub.AllHubs) 
        {
            if (referenceHub.roleManager.CurrentRole is not IVoiceRole voiceRole2)
                continue; 
            
            if (voiceRole2.VoiceModule.ValidateReceive(msg.Speaker, VoiceChatChannel.Intercom) is VoiceChatChannel.None)
                continue;

            msg.Channel = VoiceChatChannel.Intercom;
            referenceHub.connectionToClient.Send(msg);
        }
    }
    public static HashSet<RoleTypeId> AllowedRoles { get; set; } =
    [
        RoleTypeId.Scp049,
        RoleTypeId.Scp939,
        RoleTypeId.Scp3114
    ];
    public void OnHandcuffing(HandcuffingEventArgs ev)
    {
        if (DisablerForEv)
        {
            ev.IsAllowed = false;
            ev.Player.ShowHint($"{DisableMessage}");
            return;
        }

        if (ev.Target.IsAffectingCustomEffect<NightVision>())
        {
            ev.IsAllowed = false;
            return;
        }
    }
    public void OnHealing(HealingEventArgs ev)
    {
        if (ev.Player == null) return;

        if (EffectManager.IsAffect<Immunity>(ev.Player))
        {
            ev.Amount *= 1.25f;
        }
        if (EffectManager.IsAffect<DeepWound>(ev.Player))
        {
            ev.Amount *= 0.5f;
        }
    }
    public void OnReloading(ReloadingWeaponEventArgs ev)
    {
        if (EffectManager.IsAffect<Hindered>(ev.Player))
        {
            ev.IsAllowed = false;
            return;
        }
    }
    public void OnGainingExperience(GainingExperienceEventArgs ev)
    {
        PlayData.Writer.WriteSCP079.WriteGiveExp(ev.Player, ev.GainType);
    }

    public void OnGainingLevel(GainingLevelEventArgs ev)
    {
        PlayData.Writer.WriteSCP079.WriteLvUp(ev.Player, ev.NewLevel);
    }
    public const float DisguiseDuration = 300;
    public void OnDisguising(DisguisingEventArgs ev)
    {
        ev.Scp3114.DisguiseDuration = DisguiseDuration;
        Timing.CallDelayed(Timing.WaitForOneFrame, delegate
        {
            ev.Scp3114.DisguiseDuration = DisguiseDuration;
        });
    }
}