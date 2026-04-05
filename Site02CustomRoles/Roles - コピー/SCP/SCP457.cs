
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

using AudioPlayer.API;
using AudioPlayer.Commands.SubCommands;
using AudioPlayer.Other;
using CustomPlayerEffects;
using CustomRoles.API;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp049;
using Exiled.Events.Patches.Events.Scp049;
using HarmonyLib;
using InventorySystem.Items.Usables.Scp244.Hypothermia;
using MapEditorReborn.API.Features;
using MapEditorReborn.API.Features.Objects;
using MapEditorReborn.API.Features.Serializable;
using MEC;
using PlayerRoles;
using PlayerStatsSystem;
using Site02.Info;
using UnityEngine;
using UnityEngine.Rendering;
using YamlDotNet.Serialization;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp049)]
public class SCP457 : CustomRole, ICustomRole
{
    private static CustomRoles.Configs.Config config = new CustomRoles.Configs.Config();
    public int Chance { get; set; } = 55 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 19;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp049;

    public override int MaxHealth { get; set; } = 2300;

    public override string Name { get; set; } = "<color=red>SCP-457</color>";

    [Description("攻撃成功時の獲得経験値量")]
    public int AttackAddExp { get; set; } = 5;

    [Description("吸収成功時の獲得経験値量")]
    public int BurnedAddExp { get; set; } = 25;

    [Description("どのレベルから始めるか(0, 1, 2, 3, 4)")]
    public int StartLv = 1;

    [Description("レベル毎の攻撃力")]
    public int Lv0atk { get; set; } = 10;
    public int Lv1atk { get; set; } = 25;
    public int Lv2atk { get; set; } = 30;
    public int Lv3atk { get; set; } = 35;
    public int Lv4atk { get; set; } = 40;
    [Description("レベル毎のレベルアップに必要な経験値量")]
    public int Lv1NeedExp { get; set; } = 15; // 100
    public int Lv2NeedExp { get; set; } = 100; // 100
    public int Lv3NeedExp { get; set; } = 250; // 250
    public int Lv4NeedExp { get; set; } = 400; // 400
    [Description("レベル毎の炎の音の可聴範囲")]
    public int Lv0HearDistance { get; set; } = 6;
    public int Lv1HearDistance { get; set; } = 8;
    public int Lv2HearDistance { get; set; } = 16;
    public int Lv3HearDistance { get; set; } = 20;
    public int Lv4HearDistance { get; set; } = 24;
    [Description("レベル毎の炎の音の可聴範囲")]
    public int Lv0BurningDistance { get; set; } = 2;
    public int Lv1BurningDistance { get; set; } = 3;
    public int Lv2BurningDistance { get; set; } = 4;
    public int Lv3BurningDistance { get; set; } = 6;
    public int Lv4BurningDistance { get; set; } = 8;
    [Description("活性化中の攻撃力上昇量")]
    public float FireUpATKMultipler { get; set; } = 1.10f;

    [Description("活性化中の経験値上昇量")]
    public float FireUpEXPMultipler { get; set; } = 1.10f;
    [YamlIgnore]
    int ID = 457;

    string AUBotName = "SCP-457";

    public static int CurLv = 1;
    public float CurExp { get; set; } = 0;
    public float NextExp { get; set; } = 100;

    public float BurningDamageAmount = 1;
    public float AttackPower = 25;
    public float NeedExpPercent = 100;
    public string MovementIntensity = "0";
    public float BurningDistance { get; set; } = 4;

    public float HearDistance = 8;

    // FireUp
    public bool CanUseFireUp = true;
    public bool IsEnableFireUp = false;

    // Explosion
    public bool CanUseExplosion = true;


    //SpeedUp
    //public bool CanUseSpeedUp = false;

    string ALTSkillStatus = "";
    string ShiftSkillStatus = "";
    string CSkillStatus = "";
    string FSkillStatus = "";
    string RSkillStatus = "";

    int RoundID = 0;

    public static string SCP457Notice { get; set; } = "";
    static float ShowCount { get; set; } = 0;
    static bool IsCalled { get; set; } = false;

    private readonly Dictionary<Exiled.API.Features.Player, CoroutineHandle> activeHoTs = new();

    private List<SchematicObject> SCP457EffectList = new List<SchematicObject>();

    public static Config.Config site02config = new Config.Config();
    public override string Description { get; set; } =
        $"<size=80%>燃え盛る体を持つ。\n" +
        $"このロールは未使用のはずなのに、どうしてコレが選ばれたんだ？\n" +
        $"<alpha=#88><size=70%>" +
        $"Passive: 「火の粉」\n" +
        $"近くの人間にダメージ与える。\n" +
        $"Passive: 「種火」\n" +
        $"レベルシステムを持って開始する。" +
        $"人間に対して攻撃をしたり、死体に対してEキーを押して\n" +
        $"燃料として燃やし尽くすことで進化ゲージを獲得する。</size>";

    public override string CustomInfo { get; set; } = "SCP-457";


    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 10;

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {

    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurt;
        Exiled.Events.Handlers.Player.ReceivingEffect += OnReceivingEffect;
        Exiled.Events.Handlers.Player.ChangingMoveState += OnChangingMove;
        Exiled.Events.Handlers.Player.TogglingNoClip += OnNoClip;

        Exiled.Events.Handlers.Map.AnnouncingScpTermination += OnTerminated;

        Exiled.Events.Handlers.Scp049.Attacking += OnAttacking;
        Exiled.Events.Handlers.Scp049.FinishingRecall += OnRecalled;
        Exiled.Events.Handlers.Scp049.ActivatingSense += OnSense;
        Exiled.Events.Handlers.Scp049.SendingCall += OnCall;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurt;
        Exiled.Events.Handlers.Player.ReceivingEffect -= OnReceivingEffect;
        Exiled.Events.Handlers.Player.ChangingMoveState -= OnChangingMove;
        Exiled.Events.Handlers.Player.TogglingNoClip -= OnNoClip;

        Exiled.Events.Handlers.Map.AnnouncingScpTermination -= OnTerminated;
        
        Exiled.Events.Handlers.Scp049.FinishingRecall -= OnRecalled;
        Exiled.Events.Handlers.Scp049.ActivatingSense -= OnSense;
        Exiled.Events.Handlers.Scp049.SendingCall -= OnCall;

        base.UnsubscribeEvents();
    }

    private void OnHurt(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (ev.Player == null || ev.Attacker == null)
            return;

        if (Check(ev.Player))
        {
            if (CurLv == 1)
            {
                ev.Amount *= 0.8f;
            }
            else if (CurLv == 2)
            {
                ev.Amount *= 0.9f;
            }
            else
            {
                ev.Amount *= 1.15f;
            }
        }
    }
    private void OnAttacking(AttackingEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.Target.Hurt(ev.Player, AttackPower, deathText: "皮膚が焼けただれ、炭化している。", cassieAnnouncement: new(""));

        AddExp(AttackAddExp);
        ev.Target.EnableEffect<Burned>(0, 40);


        if (!ev.Target.IsEffectActive<CardiacArrest>())
        {
            Timing.CallDelayed(0.01f, delegate
            {
                ev.Target.DisableEffect<CardiacArrest>();
            });
        }
    }
    private void OnReceivingEffect(ReceivingEffectEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (Check(ev.Player))
        {
            activeHoTs[ev.Player] = Timing.RunCoroutine(Damage(ev.Player));

            IEnumerator<float> Damage(Exiled.API.Features.Player player)
            {
                while (ev.Player.IsEffectActive<Hypothermia>())
                {
                    // if (ev.Player.GetEffectIntensity<Hypothermia>() > 30)
                    {
                        if (CurLv < 2)
                        {
                            player.Hurt(player, 0.2f, DamageType.Unknown, deathText: "鎮火された。", cassieAnnouncement: new(""));
                        }
                        else if (CurLv == 2)
                        {
                            player.Hurt(player, 0.3f, DamageType.Unknown, deathText: "鎮火された。", cassieAnnouncement: new(""));
                        }
                        else
                        {
                            player.Hurt(player, 0.5f, DamageType.Unknown, deathText: "鎮火された。", cassieAnnouncement: new(""));
                        }
                    }
                    yield return Timing.WaitForSeconds(0.5f);
                }
            }
        }
    }
    private void OnTerminated(AnnouncingScpTerminationEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
        Cassie.MessageTranslated("SCP 4 5 7 successfully TERMINATED", "SCP-457の無力化に成功しました。");
    }

    protected void OnCall(SendingCallEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;

        if (CurLv < 2)
            return;

        if (!CanUseFireUp)
        {
            if (IsEnableFireUp)
            {
                ShowSCP457Notice("活性化は発動中です。", 5);
            }
            else
            {
                ShowSCP457Notice("活性化はクールダウン中です。", 5);
            }

            return;
        }


        activeHoTs[ev.Player] = Timing.RunCoroutine(FireUp(ev.Player));
    }

    private IEnumerator<float> FireUp(Player player)
    {

        ShowSCP457Notice("活性化 使用", 5);
        CanUseFireUp = false;
        IsEnableFireUp = true;
        player.EnableEffect<Invigorated>(0, 20, false);
        AttackPower *= FireUpATKMultipler;
        yield return Timing.WaitForSeconds(20);
        IsEnableFireUp = false;
        yield return Timing.WaitForSeconds(45);
        CanUseFireUp = true;
        ShowSCP457Notice("活性化 再使用可能", 10);
    }

    protected void OnSense(ActivatingSenseEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (CurLv < 3)
        {
            ev.IsAllowed = false;
            return;
        }
    }
    protected void OnRecalled(FinishingRecallEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
        ev.Ragdoll.Destroy();
        ev.Player.Heal(200);

        AddExp(BurnedAddExp);
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.EnableEffect<SilentWalk>(10, 0);
        player.EnableEffect<Slowness>(4, 60);

        player.Teleport(RoomType.HczNuke);

        player.Scale = new Vector3(0.85f, 0.85f, 0.85f);

        if (RoundID != Site02.Component.Component.RoundID)
        {
            SetVar();
            RoundID = Site02.Component.Component.RoundID;
        }

        SchematicObject obj = ObjectSpawner.SpawnSchematic("SCP457Effect", player.Position - new Vector3(0f, player.Scale.y, 0f) + player.Transform.forward, (Quaternion?)player.Rotation, (Vector3?)null, (SchematicObjectDataList)null);
        SCP457EffectList.Add(obj);

        var CurRole = player.Role.Type;


        Timing.CallDelayed(1f, delegate
        {
            player.ChangeAppearance(RoleTypeId.Scp106);
        });
        Timing.CallDelayed(1f, delegate
        {
            activeHoTs[player] = Timing.RunCoroutine(Burning(player));
        });
        Timing.CallDelayed(1f, delegate
        {
            SetInfo(player);
        });
        Timing.CallDelayed(1f, delegate
        {
            activeHoTs[player] = Timing.RunCoroutine(BurningSE(player));
        });
        Timing.CallDelayed(22f, delegate
        {
            activeHoTs[player] = Timing.RunCoroutine(HintCor(player));
        });

        IEnumerator<float> Burning(Exiled.API.Features.Player player)
        {
            while (Round.InProgress)
            {
                if (!player.IsScp)
                {
                    ((MapEditorObject)obj).Destroy();
                    SCP457EffectList.Remove(obj);
                    yield break;
                }

                obj.Position = player.Position;
                obj.Rotation = player.Rotation;
                var nearhuman = Exiled.API.Features.Player.List.Where(p => p.IsHuman && Vector3.Distance(p.Position, player.Position) <= BurningDistance);

                foreach (Exiled.API.Features.Player humans in nearhuman)
                {
                    humans.Hurt(player, BurningDamageAmount * 0.2f, DamageType.Unknown, deathText: "皮膚が炭化し、肉は生焼けになっている。", cassieAnnouncement: new(""));
                }

                yield return Timing.WaitForSeconds(0.2f);
            }
        }

        IEnumerator<float> BurningSE(Exiled.API.Features.Player player)
        {
            while (Round.InProgress)
            {

                if (CurRole != player.Role.Type)
                {
                    AudioController.DisconnectDummy(ID);
                    yield break;
                }

                var CanHearPlayers = Player.List
                    .Where(x => Vector3.Distance(x.Position, player.Position) <= HearDistance && x.IsHuman)
                    .OrderBy(x => Vector3.Distance(x.Position, player.Position))
                    .ToList();

                if (CanHearPlayers.Count == 0 && Extensions.IsThereAudioBot(ID))
                {
                    AudioController.DisconnectDummy(ID);
                    yield return Timing.WaitForSeconds(1);
                }

                if (CanHearPlayers.Count > 0 && !Extensions.IsThereAudioBot(ID))
                {
                    Extensions.SpawnDummy($"{AUBotName}", "", "red", id: ID);
                }

                if (Extensions.TryGetAudioBot(ID, out FakeConnectionList hub))
                {
                    string path = $"{site02config.AudioFolder}VoiceLines/457/Fire.ogg";
                    var audioPlayer = hub.audioplayer;

                    audioPlayer.BroadcastTo = CanHearPlayers.Select(p => p.Id).ToList();
                    audioPlayer.BroadcastChannel = VoiceChat.VoiceChatChannel.Intercom;
                    audioPlayer.Volume = 25;
                    audioPlayer.Enqueue(path, -1);
                    audioPlayer.Play(0);
                }


                yield return Timing.WaitForSeconds(1);
            }

        }
        IEnumerator<float> HintCor(Exiled.API.Features.Player player)
        {

            while (CurRole == player.Role.Type)
            {
                SetStatus(player);

                string BaseHint =
                    $"<line-height=95%><voffset=16.5em><align=right>" +
                    $"<size=90%>進化レベル</size>\n" +
                    $"<color=red><size=120%><b>[ {CurLv} ]</b></size></color>\n" +
                    $"<size=70%> 次の進化まで\n</size>" +
                    $"<size=90%> {(int)NeedExpPercent} %</size>\n" +
                    $"\n" +
                    $"<size=100%>" +
                    $"{Info.SCPsNotice}\n" +
                    $"{SCP457Notice}\n" +
                    $"</size></voffset>" +
                    $"<voffset=10em>" +
                    $"\n<size=70%>" +
                    $"{ALTSkillStatus}\n" +
                    $"{ShiftSkillStatus}\n" +
                    $"{FSkillStatus}\n" +
                    $"{RSkillStatus}\n" +
                    $"\n</size>" +
                    $"<size=75%>" +
                    $"攻撃力 {AttackPower}\n" +
                    $"火の粉 {BurningDamageAmount}/s {BurningDistance}m\n" +
                    $"接近警告 {HearDistance}m\n" +
                    $"移動速度 {MovementIntensity}%\n" +
                    $"</align></voffset>";

                if (!RoundTimer.API.RoundTimerApi.WhitelistPlayers.Contains(player))
                {
                    player.ShowHint($"{BaseHint}", 5);
                }

                yield return Timing.WaitForSeconds(0.5f);
            }
        }
    }
    private void SetInfo(Player player = null)
    {
        if (CurLv <= 0)
        {
            BurningDamageAmount = 0;
            player.EnableEffect<Slowness>(9, 5);
            NextExp = Lv1NeedExp; ;
            MovementIntensity = "-9";
            AttackPower = Lv0atk;
            HearDistance = Lv0HearDistance;
            BurningDistance = Lv0BurningDistance;

            player.Scale = new Vector3(0.67f, 0.67f, 0.67f);
        }
        else if (CurLv <= 1)
        {
            BurningDamageAmount = 1;
            player.EnableEffect<Slowness>(5, 5);
            NextExp = Lv2NeedExp;
            MovementIntensity = "-5";
            AttackPower = Lv1atk;
            HearDistance = Lv1HearDistance;
            BurningDistance = Lv1BurningDistance;


            player.Scale = new Vector3(0.75f, 0.75f, 0.75f);
        }
        else if (CurLv <= 2)
        {
            BurningDamageAmount = 2;
            NextExp = Lv3NeedExp;
            MovementIntensity = "+0";
            AttackPower = Lv2atk;
            HearDistance = Lv2HearDistance;
            BurningDistance = Lv2BurningDistance;

            player.Scale = new Vector3(0.9f, 0.9f, 0.9f);
            RSkillStatus =
                "Active[R] | 活性化 |\n" +
                "攻撃力と獲得経験値が上昇する";

            ShiftSkillStatus =
                "Active[Shift] | 火吹き |\n" +
                "Spicy 効果を付与する";
        }
        else if (CurLv <= 3)
        {
            BurningDamageAmount = 3;
            player.EnableEffect<MovementBoost>(4, 5);
            NextExp = Lv4NeedExp;
            AttackPower = Lv3atk;
            HearDistance = Lv3HearDistance;
            BurningDistance = Lv3BurningDistance;

            MovementIntensity = "+4";
            FSkillStatus =
                "Active[F] | 加速 |";
            player.Scale = new Vector3(1f, 1f, 1f);
        }
        else if (CurLv >= 4)
        {
            BurningDamageAmount = 4;
            player.EnableEffect<MovementBoost>(8, 5);
            MovementIntensity = "+8";
            HearDistance = Lv4HearDistance;
            BurningDistance = Lv4BurningDistance;

            ALTSkillStatus =
            "Active[ALT] | 自爆 |";
            AttackPower = Lv4atk;

            CurExp = 0f;
            CurLv = 4;

            player.Scale = new Vector3(1.10f, 1.10f, 1.10f);
        }


    }
    private void SetStatus(Player player = null)
    {
        if (CurExp >= NextExp)
        {
            LvUp(player);
        }

        NeedExpPercent = CurExp / NextExp * 100;

        if (CurLv <= 0)
        {
            BurningDamageAmount = 0;
            player.EnableEffect<Slowness>(6, 5);
            NextExp = Lv1NeedExp; ;
            MovementIntensity = "-6";
            AttackPower = Lv0atk;
            HearDistance = Lv0HearDistance;
            BurningDistance = Lv0BurningDistance;

            player.Scale = new Vector3(0.67f, 0.67f, 0.67f);
        }
        else if (CurLv == 1)
        {
            BurningDamageAmount = 1;
            player.EnableEffect<Slowness>(4, 5);
            NextExp = Lv2NeedExp;
            MovementIntensity = "-4";
            AttackPower = Lv1atk;
            HearDistance = Lv1HearDistance;
            BurningDistance = Lv1BurningDistance;


            player.Scale = new Vector3(0.75f, 0.75f, 0.75f);
        }
        else if (CurLv == 2)
        {
            BurningDamageAmount = 2;
            NextExp = Lv3NeedExp;
            MovementIntensity = "+0";
            AttackPower = Lv2atk;
            HearDistance = Lv2HearDistance;
            BurningDistance = Lv2BurningDistance;

            player.Scale = new Vector3(0.9f, 0.9f, 0.9f);
            RSkillStatus =
                "Active[R] | 活性化 |\n" +
                "攻撃力と獲得経験値が上昇する";

            ShiftSkillStatus =
                "Active[Shift] | 火吹き |\n" +
                "Spicy 効果を付与する";
        }
        else if (CurLv == 3)
        {
            BurningDamageAmount = 3;
            player.EnableEffect<MovementBoost>(4, 5);
            NextExp = Lv4NeedExp;
            AttackPower = Lv3atk;
            HearDistance = Lv3HearDistance;
            BurningDistance = Lv3BurningDistance;

            MovementIntensity = "+4";
            FSkillStatus =
                "Active[F] | 加速 |";
            player.Scale = new Vector3(1f, 1f, 1f);
        }
        else if (CurLv >= 4)
        {
            BurningDamageAmount = 4;
            player.EnableEffect<MovementBoost>(8, 5);
            MovementIntensity = "+8";
            HearDistance = Lv4HearDistance;
            BurningDistance = Lv4BurningDistance;

            ALTSkillStatus =
            "Active[ALT] | 自爆 |";
            AttackPower = Lv4atk;

            CurExp = 0f;
            CurLv = 4;

            player.Scale = new Vector3(1.10f, 1.10f, 1.10f);
        }

        // FireUpStatus
        if (IsEnableFireUp)
        {
            AttackPower *= FireUpATKMultipler;
            BurningDamageAmount *= FireUpATKMultipler;
            BurningDistance *= FireUpATKMultipler;
            HearDistance *= FireUpATKMultipler;
        }
    }
    public void OnNoClip(TogglingNoClipEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (CurLv < 4 || ev.IsAllowed == true)
            return;

        if (!CanUseExplosion)
        {
            ShowSCP457Notice("自爆はクールタイム中です", 5);
            return;
        }
        activeHoTs[ev.Player] = Timing.RunCoroutine(ActivateSelfBoom(ev.Player));
    }

    private IEnumerator<float> ActivateSelfBoom(Player player)
    {

        ShowSCP457Notice("自爆 使用", 5);
        CanUseExplosion = false;
        player.EnableEffect<Slowness>(95, 5);

        Timing.CallDelayed(2, delegate
        {
            player.EnableEffect<Scp207>();
            player.EnableEffect<AntiScp207>();

        });

        SchematicObject obj = ObjectSpawner.SpawnSchematic("SCP457SelfBoomEffect", player.Position - new Vector3(0f, player.Scale.y, 0f) + player.Transform.forward, (Quaternion?)player.Rotation, (Vector3?)null, (SchematicObjectDataList)null);
        SCP457EffectList.Add(obj);
        Timing.CallDelayed(5f, delegate
        {
            player.DisableEffect<Scp207>();
            player.DisableEffect<AntiScp207>();
            player.AddAhp(400, 400, 16, 1, 60);

            ((MapEditorObject)obj).Destroy();
            SCP457EffectList.Remove(obj);
        });

        yield return Timing.WaitForSeconds(120);
        CanUseExplosion = true;
        ShowSCP457Notice("自爆 再使用可能", 10);
    }


    public static void ShowSCP457Notice(string notice, int time = 3)
    {
        ShowCount = time;

        SCP457Notice = notice;

        if (!IsCalled)
        {
            Timing.RunCoroutine(Count());
            IEnumerator<float> Count()
            {
                while (Round.InProgress && ShowCount >= 0)
                {
                    if (ShowCount <= 0)
                    {
                        SCP457Notice = "";
                        IsCalled = false;
                        yield break;
                    }

                    ShowCount -= 0.5f;

                    yield return Timing.WaitForSeconds(0.5f);
                }
            }
        }
    }
    private void LvUp(Player player)
    {
        CurLv += 1;
        CurExp = 0;
    }

    private void SetVar()
    {
        CurLv = StartLv;
        CurExp = 0;
        NextExp = 100;

        BurningDamageAmount = 1;
        AttackPower = 25;
        MovementIntensity = "0";

        ALTSkillStatus = string.Empty;
        ShiftSkillStatus = string.Empty;
        CSkillStatus = string.Empty;
        FSkillStatus = string.Empty;
        RSkillStatus = string.Empty;

        CanUseFireUp = true;
        IsEnableFireUp = false;

        CanUseExplosion = true;

        SCP457Notice = string.Empty;

        HearDistance = 8;
    }

    private void AddExp(float amount)
    {
        if (IsEnableFireUp)
            amount *= FireUpEXPMultipler;

        CurExp += amount;
    }

    private void OnChangingMove(ChangingMoveStateEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.NewState == PlayerRoles.FirstPersonControl.PlayerMovementState.Sprinting)
        {
            if (CurLv > 1)
            {
                ev.Player.EnableEffect<Spicy>(1, 0.6f);
                if (ev.Player.Health > 100)
                {
                    ev.Player.Hurt(1f);
                }
            }
        }
    }
}