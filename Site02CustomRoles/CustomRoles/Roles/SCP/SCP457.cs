using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using AssistUnit.API.Extensions;
using AssistUnit.API.Features;
using CustomPlayerEffects;
using CustomRoles.API;
using Decals;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Components;
using Exiled.API.Features.Doors;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups.Projectiles;
using Exiled.API.Features.Roles;
using Exiled.API.Features.Spawn;
using Exiled.API.Interfaces;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp049;
using Exiled.Events.Handlers;
using Exiled.Events.Patches.Events.Player;
using Exiled.Events.Patches.Events.Scp049;
using HarmonyLib;
using Hints;
using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items.Firearms.Modules;
using InventorySystem.Items.Usables.Scp244.Hypothermia;
using LabApi.Events.Arguments.Scp096Events;
using LabApi.Features.Wrappers;
using MEC;
using MEC;
using Mirror;
using PlayerRoles;
using PlayerRoles.PlayableScps.Scp049;
using PlayerStatsSystem;
using ProjectMER.Commands.Modifying.Scale;
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using ProjectMER.Features.Serializable;
using Site02;
using Site02.API;
using Site02.Commands.SubCommands;
using Site02.Customeffect;
using Site02.Extensions;
using Site02.Info;
using UnityEngine;
using UnityEngine.Rendering;
using YamlDotNet.Serialization;
using Cassie = Exiled.API.Features.Cassie;
using Door = Exiled.API.Features.Doors.Door;
using Player = Exiled.API.Features.Player;
using Ragdoll = Exiled.API.Features.Ragdoll;
using Room = Exiled.API.Features.Room;
using Round = Exiled.API.Features.Round;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp049)]
public class SCP457 : CustomRole, ICustomRole
{
    private static CustomRoles.Configs.Config config = Plugin.Singleton.Config;
    public int Chance { get; set; } = 20;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 19;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp049;

    public override int MaxHealth { get; set; } = 2200;

    public override string Name { get; set; } = "<color=red>SCP-457</color>";

    [Description("ヘルファイアヒット時の獲得経験値量")]
    public float HellFireExp { get; set; } = 0;

    [Description("攻撃成功時の獲得経験値量")]
    public float AttackAddExp { get; set; } = 5;

    [Description("ガソリンタンクの獲得経験値量")]
    public float GasTankAddExp { get; set; } = 30;

    [Description("腐敗した死体吸収成功時の獲得経験値量")]
    public float ExpiredAddExp { get; set; } = 12;
    [Description("吸収成功時の獲得経験値量")]
    public float BurnedAddExp { get; set; } = 25;
    [Description("吸収にかかる時間")]
    public float BurnNeedTime { get; set; } = 8;

    [Description("どのレベルから始めるか(0, 1, 2, 3, 4)")]
    public int StartLv { get; set; } = 1;

    [Description("ガソリンタンクの生成数")]
    public int GasTankSpawnAmount { get; set; } = 15;

    [Description("ヒントの表示遅延")]
    public float Showdelay { get; set; } = 18;

    [Description("レベル毎の攻撃力")]
    public float Lv0atk { get; set; } = 10;
    public float Lv1atk { get; set; } = 15;
    public float Lv2atk { get; set; } = 25;
    public float Lv3atk { get; set; } = 30;
    public float Lv4atk { get; set; } = 35;

    [Description("レベル毎の攻撃クールダウン")]
    public float Lv0AttackCD { get; set; } = 1;
    public float Lv1AttackCD { get; set; } = 0.3f;
    public float Lv2AttackCD { get; set; } = 1f;
    public float Lv3AttackCD { get; set; } = 0.9f;
    public float Lv4AttackCD { get; set; } = 0.8f;

    [Description("レベル毎のレベルアップに必要な経験値量")]
    public int Lv1NeedExp { get; set; } = 100; // 100
    public int Lv2NeedExp { get; set; } = 100; // 100
    public int Lv3NeedExp { get; set; } = 200; // 250
    public int Lv4NeedExp { get; set; } = 260; // 400
    [Description("レベル毎の移動速度増加量")]
    public string Lv0MovementIntensity { get; set; } = "-10";
    public string Lv1MovementIntensity { get; set; } = "15";
    public string Lv2MovementIntensity { get; set; } = "12";
    public string Lv3MovementIntensity { get; set; } = "10";
    public string Lv4MovementIntensity { get; set; } = "15";
    [Description("レベル毎の炎の音の可聴範囲")]
    public int Lv0HearDistance { get; set; } = 6;
    public int Lv1HearDistance { get; set; } = 12;
    public int Lv2HearDistance { get; set; } = 16;
    public int Lv3HearDistance { get; set; } = 20;
    public int Lv4HearDistance { get; set; } = 24;
    [Description("レベル毎の炎のダメージ範囲")]
    public int Lv0BurningDistance { get; set; } = 2;
    public int Lv1BurningDistance { get; set; } = 3;
    public int Lv2BurningDistance { get; set; } = 4;
    public int Lv3BurningDistance { get; set; } = 6;
    public int Lv4BurningDistance { get; set; } = 8;

    /*
    [Description("火吹きの基本与ダメージ")]
    public float FireBallDamage { get; set; } = 0.5f;
    [Description("火吹きのレベル毎に増加する与ダメージ量(基本ダメージ + Lv * 設定量)")]
    public float FireBallLvDamage { get; set; } = 0.5f;
    [Description("火吹きの弾の基本速度")]
    public float FireBallBulletSpeed { get; set; } = 0.4f;
    [Description("火吹きのレベル毎に増加する弾の速度")]
    public float FireBallLvBulletSpeed { get; set; } = 0.4f;
    [Description("火吹きの弾の基本持続時間")]
    public float FireBallRange { get; set; } = 0.4f;
    [Description("火球の弾のレベル毎に増加する持続時間")]
    public float FireBallLvRange { get; set; } = 0.2f;
    [Description("火球レート制限")]
    public float FireBallRateLimit { get; set; } = 0.22f;
    */

    [Description("ALTスキルのCT")]
    public float ALTSkillCTConfig { get; set; } = 90;
    [Description("ALTスキルの効果時間")]
    public float ALTDuration { get; set; } = 9.25f;
    [Description("ALTスキルの発動遅延")]
    public float ALTDelay { get; set; } = 0.8f;
    [Description("ALTスキルのレベル毎の被ダメ倍率")]
    public float Lv2ShiftDamageReducation { get; set; } = 0.7f;
    public float Lv3ShiftDamageReducation { get; set; } = 0.5f;
    public float Lv4ShiftDamageReducation { get; set; } = 0f;
    [Description("ALTスキルが使用可能になるレベル")]
    public int ALTSkillRequestLevel { get; set; } = 4;
    [Description("ShiftスキルのCT")]
    public float ShiftCT { get; set; } = 5;
    [Description("Shiftスキルが使用可能になるレベル")]
    public int ShiftSkillRequestLevel { get; set; } = 2;

    [Description("活性化中のステータス上昇量")]
    public float FireUpATKMultipler { get; set; } = 1.15f;
    
    [Description("活性化中の経験値上昇量")]
    public float FireUpEXPMultipler { get; set; } = 1.25f;

    [Description("活性化中の移動速度上昇量")]
    public byte FireUpMovementBoost { get; set; } = 8;
    [Description("ダメージを受けた際、1ダメージ毎に短縮されるALTスキルのCT量")]
    public float ALTCTReduceAmout { get; set; } = 0.08f;

    [Description("活性化の効果時間")]
    public float RSkillDurationConfig { get; set; } = 30;

    [Description("RスキルのCT")]
    public float RSkillCTConfig { get; set; } = 17;
    [Description("活性化が使用可能になるレベル")]
    public int RSkillRequestLevel { get; set; } = 2;
    
    [Description("Fスキル使用時の移動速度減少")]
    public bool SenseSlowness { get; set; } = true;
    [Description("Fスキル使用時の移動速度低下量")]
    public byte SenseSlownessIntensity { get; set; } = 14;
    [Description("Fスキル使用時の移動速度低下時間量")]
    public float SenseSlownessDuration { get; set; } = 6;
    [Description("Fスキルが使用可能になるレベル")]
    public int SenseRequestLevel { get; set; } = 3;
    [Description("自動進化が適用されるレベル")]
    public int AutoLvUpReqLv { get; set; } = 1;
    [Description("自動進化の獲得経験値量")]
    public float AutoLvUpAmount { get; set; } = 1;

    [Description("ALTスキルの説明")]
    public string ALTDescription { get; set; } =
        "Active[<b>ALT</b>] | 火の壁 |";
    [Description("Rスキルの説明")]
    public string RDescription { get; set; } =
        "Active[<b>R</b>] | 分裂 |";

    [YamlIgnore]
    [Description("Shiftスキルの説明")]
    public string ShiftDescription { get; set; } =
        "Active[<b>Shift</b>] | ヘルファイア |";
    [Description("Fスキルの説明")]
    public string FDescription { get; set; } =
        "Active[<b>F</b>] | 加速 |";
    [Description("死因")]
    public string DeathCause { get; set; } =
        "焼きつくされた。";
    public override string Description { get; set; } =
        $"<size=80%>燃え盛る体を持つオブジェクト。\n" +
        $"時間の経過と共に、勢いと危険度が増して行く。\n" +
        // $"このロールは未使用のはずなのに、どうしてコレが選ばれたんだ？\n" +
        $"<alpha=#88><size=70%>" +
        $"Passive: 「火の粉」\n" +
        $"近くの人間にダメージ与える。\n" +
        $"Passive: 「生ける炎」\n" +
        $"燃料を回収したり、人間に対して攻撃を行う、\n" +
        $"死体を燃やし尽くす等で進化エネルギーを獲得する。\n" +
        $"進化レベルが増加すると、新たな能力が解放されるが、\n" +
        $"SCP-244の影響を受けている間、ダメージを受ける。\n" +
        $"Passive: 「自動進化」\n" +
        $"自身の進化レベルが一定以下の場合、進化エネルギーが自動で溜まる。</size>";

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

    
    public static int CurLv = 1;
    public float CurExp = 0;
    public float NextExp = 100;

    public float BurningDamageAmount = 1;
    public float AttackPower = 25;
    public static float NeedExpPercent = 100;
    public string MovementIntensity = "0";
    public float BurningDistance = 4;

    public float HearDistance = 8;

    // FireBall
    public bool CanUseFireBall = true;
    
    // RSkill
    public bool CanUseRSkill = true;
    public bool IsEnabledRSkill = false;
    public float RSkillDuration = 0;
    public float RSkillCT = 0;

    // ALTSkill
    public bool CanUseALT = true;


    public float ALTSkillCT = 0;
    
    public float FireBallCT = 0;

    // SpeedUp
    // public bool CanUseSpeedUp = false;

    private string ALTSkillStatus
    { 
        get
        {
            string result = ALTDescription + $"({GetALTSkillStatus(ALTSkillCT)})";
            if (CurLv < ALTSkillRequestLevel)
            {
                result = string.Empty;
            }

            return result;
         }
    }
    private string ShiftSkillStatus
    {
        get
        {
            string result = ShiftDescription + $"({GetStatus(ShiftSkillCT)})";
            if (CurLv < ShiftSkillRequestLevel)
            {
                result = string.Empty;
            }
            return result;
        }
    }
    private string CSkillStatus
    { 
        get
        {
            return "CDescription" + $"({GetStatus(ShiftSkillCT)})";
        }
    }

    private string FSkillStatus 
    {
        get
        {
            string result = FDescription + $"({GetFSkillStatus()})";
            if (CurLv < SenseRequestLevel)
            {
                result = string.Empty;
            }

            return result;
        }
    }
    private string RSkillStatus 
    {
        get
        {
            string result = RDescription + $"({GetStatus(RSkillCT)})";
            if (CurLv < RSkillRequestLevel)
            {
                result = string.Empty;
            }

            return result;
        }
    }

    int RoundID = 0;
    
    float MovementSpeedStatus = 4.4f;

    public static string SCP457Notice { get; set; } = "";
    static DateTime count { get; set; }

    private Dictionary<SchematicObject, Vector3> SCP457FireBallEffecttList = new Dictionary<SchematicObject, Vector3>();
    private List<ExplosionGrenadeProjectile> SCP457GrenadeList = new List<ExplosionGrenadeProjectile>();

    private List<SchematicObject> GasTankList = new List<SchematicObject>();
    private Dictionary<Player, SchematicObject> Model = new Dictionary<Player, SchematicObject>();
    private Dictionary<Player, SchematicObject> Fire = new Dictionary<Player, SchematicObject>();
    private float BeforeHealth;
    [YamlIgnore]
    public static string ModelName
    {
        get
        {
            if (IsAllowedEasterEgg)
                return "1Aphoom-Zhah-Model";
            else
                return "1SCP457Model";
        }
    }
    public static string EffectName
    {
        get
        {
            if (IsAllowedEasterEgg)
                return "1Aphoom-Zhah-Effect";
            else
                return "1SCP457Effect";
        }
    }
    [YamlIgnore]
    public static bool IsAllowedEasterEgg
    {
        get
        {
            int month = DateTime.Now.Month;
            int day = DateTime.Now.Day;
            return (month == 4 && day == 1) || GameCore.Version.ActiveHoliday != MapGeneration.Holidays.HolidayType.None;
        }
    }
    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        Exiled.Events.Handlers.Player.Hurt += OnHurt;
        Exiled.Events.Handlers.Player.Died += OnDied;
        Exiled.Events.Handlers.Player.ChangingMoveState += OnChangingMove;
        Exiled.Events.Handlers.Player.TogglingNoClip += OnNoClip;
        Exiled.Events.Handlers.Player.UsingItem += OnUsing;
        Exiled.Events.Handlers.Player.ReceivingEffect += OnReceivingEffect;

        Exiled.Events.Handlers.Map.ExplodingGrenade += OnEx;
        Exiled.Events.Handlers.Map.AnnouncingScpTermination += OnTerminated;

        Exiled.Events.Handlers.Scp049.Attacking += OnAttacking;
        Exiled.Events.Handlers.Scp049.StartingRecall += OnStartRecaling;
        Exiled.Events.Handlers.Scp049.FinishingRecall += OnRecalled;
        Exiled.Events.Handlers.Scp049.ActivatingSense += OnSense;
        Exiled.Events.Handlers.Scp049.SendingCall += OnCall;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        Exiled.Events.Handlers.Player.Hurt -= OnHurt;
        Exiled.Events.Handlers.Player.Died -= OnDied;
        Exiled.Events.Handlers.Player.ChangingMoveState -= OnChangingMove;
        Exiled.Events.Handlers.Player.TogglingNoClip -= OnNoClip;
        Exiled.Events.Handlers.Player.UsingItem -= OnUsing;
        Exiled.Events.Handlers.Player.ReceivingEffect -= OnReceivingEffect;

        Exiled.Events.Handlers.Map.ExplodingGrenade -= OnEx;
        Exiled.Events.Handlers.Map.AnnouncingScpTermination -= OnTerminated;

        Exiled.Events.Handlers.Scp049.StartingRecall -= OnStartRecaling;
        Exiled.Events.Handlers.Scp049.FinishingRecall -= OnRecalled;
        Exiled.Events.Handlers.Scp049.ActivatingSense -= OnSense;
        Exiled.Events.Handlers.Scp049.SendingCall -= OnCall;

        base.UnsubscribeEvents();
    }
    protected override void RoleRemoved(Exiled.API.Features.Player player)
    {
        if (Model.ContainsKey(player))
        {
            Model[player].Destroy();
            Model.Remove(player);
        }

        if (Fire.ContainsKey(player))
        {
            Fire[player].Destroy();
            Fire.Remove(player);
        }

        if (player != null)
        {
            var rag = Ragdoll.GetLast(player);
            if (rag != null)
            {
                rag.Destroy();
            }
        }

        base.RoleRemoved(player);
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        if (TrackedPlayers.Count == 1)
            SetVar();

        Fire[player] = Site02.API.GlowObjects.AddPlayerDecorate(player, EffectName, false, false, true);
        Model[player] = Site02.API.GlowObjects.AddPlayerDecorate(player, ModelName, true, false, true);

        for (int i = 0; i <= GasTankSpawnAmount; i++)
        {
            var res = Site02.API.RandomSelectPropsSpawnPoint.SelectRandomSpawnPoint();
            var sche = ObjectSpawner.SpawnSchematic("1GasTank", res.TransformedPoint);
            GasTankList.Add(sche);
        }

        player.EnableEffect<Fade>(255, 0);

        player.EnableEffect<SilentWalk>(10, 0);

        Vector3 spawnPos = new Vector3(-4, 90, 5.75f);

        spawnPos = Room.Get(RoomType.Hcz049).Transform.TransformPoint(spawnPos);

        player.Teleport(spawnPos);

        player.Scale = new Vector3(1f, 1f, 1f);

        SetStatus(player);
        SetMoveStatus(player);
        SetInfo();

        Timing.CallDelayed(0.1f, delegate
        {
            if (IsAllowedEasterEgg)
            {
                player.CustomInfo = player.Nickname + "\nAphoom-Zhah";
                string EasterDesc = Description.Replace("燃え盛る", "凍てつく").Replace("火の粉", "いてつくはどう").Replace("生ける炎", "寒気のとばり").Replace("SCP-244の影響を受けている間", "SCP-244の影響を受けている間、自己を保てなくなり");
                string hint = "あなたは\n<color=#91afff>アフーム=ザー</color>\n" + EasterDesc;
                player.ShowHint(hint, Showdelay);
            }
        });
        Timing.CallDelayed(Showdelay, delegate
        {
            Timing.RunCoroutine(HintCor(player));
        });

        Timing.RunCoroutine(PassiveCoroutine(player));
        Timing.RunCoroutine(BurningSE(player));

        IEnumerator<float> HintCor(Exiled.API.Features.Player player)
        {
            while (TrackedPlayers.Contains(player))
            {
                SetStatus(player);
                SetMoveStatus(player);

                string ex1 = string.Empty;

                if (Site02.Plugin.IsEnabled)
                {
                    if (!Info.ExInfoNotice.ContainsKey(player))
                    {
                        Info.ExInfoNotice.Add(player, "");
                        Info.EffectUI.Add(player, "");
                    }

                    ex1 = $"{Info.ExInfoNotice[player]}\n" +
                          $"{Info.EffectUI[player]}\n";
                }

                string BaseHint =
                    $"<line-height=95%><voffset=14.5em><align=right>" +
                    $"<size=90%>進化レベル</size>\n" +
                    $"<color=red><size=120%><b>[ {CurLv} ]</b></size></color>\n" +
                    $"<size=70%> 進化エネルギー\n</size>" +
                    $"<size=90%> {(int)NeedExpPercent} %</size>\n" +
                    $"\n" +
                    $"{ex1}" +
                    $"<size=75%>{SCP457Notice}\n" +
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
                    // $"移動速度 {MovementSpeedStatus.ToString("F1")} m/s\n" +
                    $"</align></voffset>";

                if (Site02.API.RoundTimer.WhitelistPlayers == null || !Site02.API.RoundTimer.WhitelistPlayers.Contains(player))
                {
                    player.ShowHint($"{BaseHint}", 5);
                }
                
                yield return Timing.WaitForSeconds(0.1f);

                // Fadeの追加により廃止
                /*
                if (player.Role.Is<FpcRole>(out var fpc))
                {
                    foreach(var plys in Player.List.Where(x => !x.IsScp))
                    {
                        if (plys.IsAlive && Round.InProgress)
                            fpc.IsInvisibleFor.Add(plys);
                        else
                            fpc.IsInvisibleFor.Remove(plys);
                    }
                }
                */
            }
        }
    }

    public IEnumerator<float> BurningSE(Player player)
    {
        while (TrackedPlayers.Contains(player) || (Model.TryGetValue(player, out var val) && val != null))
        {
            Site02.AudioClips.CreateForGameObject(Fire[player].gameObject, "Fire", HearDistance * 0.4f, HearDistance, 1.1f, true, false);

            yield return Timing.WaitForSeconds(1);
        }
    }
    private string GetALTSkillStatus(float dur)
    {
        foreach(var player in TrackedPlayers)
        {
            if(ShiftSkillLastUsed.TryGetValue(player, out var val))
            {
                double remain = (val - DateTime.Now).TotalSeconds;
                if (remain > 0)
                {
                    return "<color=yellow>" + (int)remain + "</color>";
                }
            }
        }

        return GetStatus(dur);
    }
    private string GetFSkillStatus()
    {
        foreach(var player in TrackedPlayers)
        {
            if (player.Role.Is<Exiled.API.Features.Roles.Scp049Role>(out var scp049))
            {
                float dur = scp049.RemainingGoodSenseDuration;

                if (dur > 0)
                {
                    return "<color=yellow>" + (int)dur + "</color>";
                }

                dur = scp049.GoodSenseCooldown;
                return GetStatus(dur);
            }
        }
        return "何かがおかしい。";
    }
    private string GetStatus(float time)
    {
        string result;
        if (time <= 0)
        {
            result = "Ready!";
        }
        else
        {
            result = ((int)time).ToString();
        }

        return result;
    }

    private IEnumerator<float> PassiveCoroutine(Exiled.API.Features.Player player)
    {
        while (Round.InProgress && TrackedPlayers.Contains(player))
        {
            float time = Time.deltaTime;

            // 自動進化
            if (CurLv <= AutoLvUpReqLv && AutoLvUpAmount > 0)
            {
                CurExp += AutoLvUpAmount * time;
            }

            var humans = Exiled.API.Features.Player.List
                .Where(p => p.IsHuman && !p.IsTutorial && p.IsConnected).ToList();

            foreach (var h in humans)
            {
                if (h != null)
                {
                    float dist = Vector3.Distance(h.Position, player.Position);
                    if (dist <= BurningDistance)
                    {
                        h.EnableEffect<Burned>(2 * time, true);
                        if (h.Health > 1)
                            h.Hurt(player, BurningDamageAmount * time, DamageType.Custom, deathText: DeathCause, cassieAnnouncement: new(""));
                    }

                    if (dist <= 0.6f && h.Health > 1)
                    {
                        h.EnableEffect<Burned>(2 * time, true);
                        h.Hurt(player, (10 - BurningDamageAmount) * time, DamageType.Custom, deathText: DeathCause, cassieAnnouncement: new(""));
                    }
                }
            }

            // 生ける炎
            if (player.IsEffectActive<Hypothermia>())
            {
                byte intensity = player.GetEffectIntensity<Hypothermia>();
                player.Hurt(player, CurLv * intensity * time, DamageType.Custom, deathText: "鎮火された。", cassieAnnouncement: new(""));
            }

            // ガソリンタンク吸収
            foreach(var obj in GasTankList.Where(x => Vector3.Distance(x.Position, player.Position) < 1f).ToList())
            {
                if (obj != null)
                {
                    GasTankList.Remove(obj);
                    obj.Destroy();
                    AddExp(GasTankAddExp, false);
                    player.Heal(GasTankHealAmount);
                }
                else
                {
                    GasTankList.Remove(obj);
                }
            }

            yield return Timing.WaitForOneFrame;
        }
    }


    private void OnHurting(HurtingEventArgs ev)
    {
        if (ev.Player?.Role is null)
            return;

        if (ev.Player == null)
            return;

        if (Check(ev.Player))
        {
            BeforeHealth = ev.Player.Health;

            float ReductionAmount = 0.5f;

            if (CurLv == 0)
            {
                ev.Amount *= 0.7f;
            }
            else if (CurLv == 1)
            {
                ev.Amount *= 0.8f;
            }

            if (ShiftSkillLastUsed.ContainsKey(ev.Player))
            {
                if (CurLv == 2)
                {
                    ReductionAmount = Lv2ShiftDamageReducation;
                }
                else if (CurLv == 3)
                {
                    ReductionAmount = Lv3ShiftDamageReducation;
                }
                else if (CurLv >= 4)
                {
                    ReductionAmount = Lv4ShiftDamageReducation;
                }

                if (Tire4Wepon.Contains(ev.Attacker.CurrentItem.Type) && ev.DamageHandler.Type != DamageType.Explosion)
                {
                    ev.Amount *= ReductionAmount;
                }
                else
                {
                    ev.Amount *= 0.8f;
                }
            }
        }
    }

    private void OnHurt(HurtEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (CurLv >= 4)
            {
                float lostHP = BeforeHealth - ev.Player.Health;
                ALTSkillCT -= lostHP * ALTCTReduceAmout;
            }
        }
    }

    private List<ItemType> Tire1Wepon = new List<ItemType>
    {
        { ItemType.GunCOM15 },
        { ItemType.GunCOM18 },
    };

    private List<ItemType> Tire2Wepon = new List<ItemType>
    {
        { ItemType.GunCOM15 },
        { ItemType.GunCOM18 },
        { ItemType.GunFSP9 },
        { ItemType.GunCrossvec },
    };

    private List<ItemType> Tire3Wepon = new List<ItemType>
    {
        { ItemType.GunCOM15 },
        { ItemType.GunCOM18 },
        { ItemType.GunFSP9 },
        { ItemType.GunCrossvec },
        { ItemType.GunE11SR },
        { ItemType.GunAK },
        { ItemType.GunRevolver },
    };
    private List<ItemType> Tire4Wepon = new List<ItemType>
    {
        { ItemType.GunCOM15 },
        { ItemType.GunCOM18 },
        { ItemType.GunFSP9 },
        { ItemType.GunCrossvec },
        { ItemType.GunE11SR },
        { ItemType.GunFRMG0 },
        { ItemType.GunAK },
        { ItemType.GunRevolver },
        { ItemType.GunShotgun },
        { ItemType.GunLogicer },
    };

    public const float FSkillBaseCooldown = 25;
    public const float GasTankHealAmount = 80;
    public const float DeadbodyHealAmount = 40;
    private void OnAttacking(AttackingEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.Scp049.RemainingAttackCooldown > 0)
            return;

        if (ev.Target.IsCustomSCPRole())
            return;

        ev.Target.Hurt(ev.Player, AttackPower, DamageType.Custom, default, DeathCause, false);

        if (ev.Scp049.RemainingGoodSenseDuration > 0)
        {
            ev.Scp049.RemainingGoodSenseDuration = 0;
            Timing.CallDelayed(0.02f, delegate
            {
                ev.Scp049.GoodSenseCooldown = FSkillBaseCooldown;
            });
        }

        AddExp(AttackAddExp);

        ev.Target.EnableEffect<Burned>(0, 5, true);

        float CD = 1.5f;

        if (CurLv <= 0)
        {
            CD = Lv0AttackCD;
        }
        else if (CurLv == 1)
        {
            CD = Lv1AttackCD;
        }
        else if (CurLv == 2)
        {
            CD = Lv2AttackCD;
        }
        else if (CurLv == 3)
        {
            CD = Lv3AttackCD;
        }
        else if (CurLv >= 4)
        {
            CD = Lv4AttackCD;
        }

        ev.Scp049.RemainingAttackCooldown = CD;

        ev.IsAllowed = false;
    }
    private void OnReceivingEffect(ReceivingEffectEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.Effect is Burned)
        {
            ev.IsAllowed = false;
            return;
        }
    }
    private void OnEx(ExplodingGrenadeEventArgs ev)
    {
        if (!SCP457GrenadeList.Contains(ev.Projectile))
            return;

        ev.TargetsToAffect.Clear();
        foreach (Player target in Player.List.Where((Player x) => x.Role.Side != ev.Player.Role.Side && Vector3.Distance(x.Position, ev.Position) <= 2f))
        {
            target.Hurt(null, 30f, DamageType.Unknown, deathText: "火傷と骨折が見られる。", cassieAnnouncement: new(""));
        }
    }
    private void OnTerminated(AnnouncingScpTerminationEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
        Cassie.MessageTranslated("SCP 4 5 7 successfully TERMINATED", "SCP-457の無力化に成功しました。");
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

        if (ev.Target != null)
        {
            if (ev.Player.GetEffectIntensity<Slowness>() <= SenseSlownessIntensity && SenseSlowness)
                ev.Player.EnableEffect<Slowness>(SenseSlownessIntensity, SenseSlownessDuration, true);

            Timing.CallDelayed(0.02f, delegate
            {
                ev.Scp049.RemainingGoodSenseDuration = 16;
            });
        }
    }
    private List<Ragdoll> burningRagdolls = new();
    protected void OnStartRecaling(StartingRecallEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (!burningRagdolls.Contains(ev.Ragdoll))
            {
                burningRagdolls.Add(ev.Ragdoll);
                ev.IsAllowed = false;
                Site02.API.GlowObjects.DecorateObject(ev.Ragdoll.GameObject, "1SCP457HellFire", false);

                float exp = BurnedAddExp;
                float burnTime = BurnNeedTime;
                float Multiple = 1;

                if (ev.Ragdoll.IsExpired)
                    exp = ExpiredAddExp;

                if (CurLv >= 4)
                    Multiple -= 0.15f;

                if (ev.Player.IsEffectActive<Hypothermia>())
                    Multiple += 0.20f;

                burnTime *= Multiple;

                ShowSCP457Notice("死体を吸収中", burnTime);
                ev.Player.EnableEffect<Ensnared>(burnTime, false);
                ev.Ragdoll.CreationTime = DateTime.MinValue;

                Timing.CallDelayed(burnTime, delegate
                {
                    ShowSCP457Notice("吸収成功", 5);
                    burningRagdolls.Remove(ev.Ragdoll);
                    ev.Ragdoll.Destroy();
                    float healAmount = DeadbodyHealAmount;

                    ev.Player.Heal(healAmount);
                    ev.Player.Stamina += 0.25f;

                    AddExp(exp);
                });
            }
            else
            {
                ShowSCP457Notice("死体を吸収中", 8);
            }
        }
        else
        {
            if (burningRagdolls.Contains(ev.Ragdoll))
            {
                ev.IsAllowed = false;
                ev.Player.ShowHint("この死体は SCP-457 によって消費されている。", 6);
            }
        }
    }
    protected void OnRecalled(FinishingRecallEventArgs ev)
    {
        if (!Check(ev.Player))
        {
            if (burningRagdolls.Contains(ev.Ragdoll))
            {
                ev.IsAllowed = false;
                ev.Player.ShowHint("この死体は SCP-457 によって消費されている。", 6);
            }
            return;
        }
    }

    private void SetInfo()
    {
        if (CurLv <= 0)
        {
            BurningDamageAmount = 0;
            NextExp = Lv1NeedExp;
            MovementIntensity = $"{Lv0MovementIntensity}";
            AttackPower = Lv0atk;
            HearDistance = Lv0HearDistance;
            BurningDistance = Lv0BurningDistance;

        }
        else if (CurLv <= 1)
        {
            BurningDamageAmount = 1;
            NextExp = Lv2NeedExp;
            MovementIntensity = $"{Lv1MovementIntensity}";
            AttackPower = Lv1atk;
            HearDistance = Lv1HearDistance;
            BurningDistance = Lv1BurningDistance;


        }
        else if (CurLv <= 2)
        {
            BurningDamageAmount = 2;
            NextExp = Lv3NeedExp;
            MovementIntensity = $"{Lv2MovementIntensity}";
            AttackPower = Lv2atk;
            HearDistance = Lv2HearDistance;
            BurningDistance = Lv2BurningDistance;

            /*
            ShiftSkillStatus =
                "Active[Shift] | 火吹き |\n" +
                "Spicy 効果を付与する";
            */
        }
        else if (CurLv <= 3)
        {
            BurningDamageAmount = 3;
            NextExp = Lv4NeedExp;
            AttackPower = Lv3atk;
            HearDistance = Lv3HearDistance;
            BurningDistance = Lv3BurningDistance;

            MovementIntensity = $"{Lv3MovementIntensity}";
        }
        else if (CurLv >= 4)
        {
            BurningDamageAmount = 4;
            MovementIntensity = $"{Lv4MovementIntensity}";
            HearDistance = Lv4HearDistance;
            BurningDistance = Lv4BurningDistance;

            AttackPower = Lv4atk;

            CurExp = 0f;
            CurLv = 4;
        }
    }
    private void SetStatus(Player player = null)
    {
        if (CurExp >= NextExp)
        {
            LvUp(player);
        }

        NeedExpPercent = CurExp / NextExp * 100;
        Vector3 scale = Vector3.one;
        if (CurLv <= 0)
        {
            BurningDamageAmount = 0;
            NextExp = Lv1NeedExp; ;
            MovementIntensity = $"{Lv0MovementIntensity}";
            AttackPower = Lv0atk;
            HearDistance = Lv0HearDistance;
            BurningDistance = Lv0BurningDistance;

            CurLv = 0;
        }
        else if (CurLv == 1)
        {
            BurningDamageAmount = 1;
            NextExp = Lv2NeedExp;
            MovementIntensity = $"{Lv1MovementIntensity}";
            AttackPower = Lv1atk;
            HearDistance = Lv1HearDistance;
            BurningDistance = Lv1BurningDistance;

            scale *= 0.8f;
        }
        else if (CurLv == 2)
        {
            BurningDamageAmount = 2;
            NextExp = Lv3NeedExp;
            MovementIntensity = $"{Lv2MovementIntensity}";
            AttackPower = Lv2atk;
            HearDistance = Lv2HearDistance;
            BurningDistance = Lv2BurningDistance;

            scale *= 0.9f;
        }
        else if (CurLv == 3)
        {
            BurningDamageAmount = 3;
            NextExp = Lv4NeedExp;
            AttackPower = Lv3atk;
            HearDistance = Lv3HearDistance;
            BurningDistance = Lv3BurningDistance;

            MovementIntensity = $"{Lv3MovementIntensity}";
            scale *= 1f;
        }
        else if (CurLv >= 4)
        {
            BurningDamageAmount = 4;
            MovementIntensity = $"{Lv4MovementIntensity}";
            HearDistance = Lv4HearDistance;
            BurningDistance = Lv4BurningDistance;

            AttackPower = Lv4atk;

            CurExp = 0f;
            CurLv = 4;

            scale *= 1.05f;
        }

        Model[player].Scale = player.Scale = scale;

        // FireUpStatus
        /*
        if (IsEnableFireUp)
        {
            AttackPower *= FireUpATKMultipler;
            BurningDamageAmount *= FireUpATKMultipler;
            BurningDistance *= FireUpATKMultipler;
            HearDistance *= FireUpATKMultipler;

            byte MoveInt = byte.Parse(MovementIntensity);
            MoveInt += FireUpMovementBoost;
            MovementIntensity = $"{MoveInt}";
        }
        */
    }
    public AssistUnit.API.Features.AssistUnit? Unit;
    [YamlIgnore]
    public Player? NPC
    {
        get
        {
            if (Unit is null)
            {
                return null;
            }
            return Unit.Unit;
        }
    }
    public AssistUnitOption NPCOption = new()
    {
        UnitName = "SCP-457-B",
        RoleType = RoleTypeId.Scp0492,
        CurrentItem = ItemType.None,
        InventoryItems = new(),
        ChasingSpeed = NpcMovementSpeed + NpcBoostAmount,
        MovementSpeed = NpcMovementSpeed,
        AllowChangeState = false,
        AllowShowInfoForMaster = false,
        FOV = 160,
        MaxVisibleOutFOV = 10,
        SneakingEnemyDetectOutFOVMultip = 0.1f,
        IsAllowedMeleeAttack = false,
        MaxBulletSpread = 0,
        MinBulletSpread = 0,
    };
    protected void OnDied(DiedEventArgs ev)
    {
        if (ev.Player == null || NPC == null)
            return;

        if (ev.Player == NPC)
        {
            var rag = Ragdoll.GetLast(NPC);
            if (rag != null)
            {
                rag.Destroy();
            }
        }
    }
    public const float NpcSpawnDelay = 0.65f;
    protected void OnCall(SendingCallEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;

        if (CurLv < 2 || !CanUseRSkill)
            return;

        RSkillDuration = 0;
        CanUseRSkill = false;

        if (Unit != null)
        {
            AssistUnitManager.DeSpawnAssistUnit(Unit);
            Unit = null;
        }

        PrepareOption();
        ev.Player.EnableEffect<Ensnared>(1, NpcSpawnDelay, true);


        Timing.CallDelayed(NpcSpawnDelay, delegate
        {
            Timing.RunCoroutine(FireUp(ev.Player));
            Timing.RunCoroutine(NPCCoroutine(ev.Player));
            Timing.RunCoroutine(NPCCoroutineSE(ev.Player));
            Timing.RunCoroutine(NPCCoroutinePassives(ev.Player));
        });
    }
    public const float NPCHellFireCoolTime = 2.5f;
    public const float NpcHellFireDamage = 8f;
    public const float NpcMovementSpeed = 5.0f;
    public const float NpcBoostAmount = 0.4f;
    public const float NpcDefaultHealth = 100f;
    public void PrepareOption()
    {
        NPCOption.AllowLootItemsList.Clear();
        float hp = NpcDefaultHealth * CurLv;
        NPCOption.UnitHP = hp;
    }
    public const float DefaultScoutTime = 7;
    public const float NpcBurningDistance = 0.6f;
    public const float NpcBurningDamageAmount = 8;
    private IEnumerator<float> NPCCoroutinePassives(Player player)
    {
        while (NPC != null)
        {
            float time = Time.deltaTime;
            var humans = Exiled.API.Features.Player.List.Where(p => p.IsHuman && !p.IsTutorial && p.IsConnected).ToList();
            foreach(var h in humans)
            {
                float dist = Vector3.Distance(h.Position, NPC.Position);
                if (dist <= NpcBurningDistance)
                {
                    h.EnableEffect<Burned>(2 * time, true);
                    if (h.Health > 1)
                        h.Hurt(player, NpcBurningDamageAmount * time, DamageType.Custom, deathText: DeathCause, cassieAnnouncement: new(""));
                }
            }
            
            yield return Timing.WaitForOneFrame;
        }
    }
    private IEnumerator<float> NPCCoroutineSE(Player player)
    {
        while (NPC != null)
        {
            Site02.AudioClips.CreateForGameObject(NPC.GameObject, "Fire", HearDistance * 0.4f, HearDistance, 1.1f, true, false);
            yield return Timing.WaitForSeconds(1);
        }
    }
    private IEnumerator<float> NPCCoroutine(Player player)
    {
        IsEnabledRSkill = true;
        NPCOption.Master = player;
        var assist = AssistUnit.API.Features.AssistUnitManager.SpawnAssistUnit(player.Position, NPCOption, true);

        assist.Modules.ScoutModule.RemainingScoutingTime = DefaultScoutTime;
        assist._currentState = AssistUnitManager.AssistUnitMode.Scouting;
        assist.Unit.Scale = Vector3.one * 0.75f;

        var model = GlowObjects.AddPlayerDecorate(assist.Unit, ModelName, false, false, true);
        model.Scale = Vector3.one * 0.75f;
        float NPCHellFireCT = 2.5f;

        Unit = assist;
        NPC.EnableEffect<Fade>(255, 0, false);
        NPC.EnableEffect<Ghostly>(255, 0, false);
        NPC.EnableEffect<SilentWalk>(255, 0, false);
        NPC.EnableEffect<DamageReduction>(100, 2, false);
        while (Unit.Unit != null)
        {
            float time = 1 * Time.deltaTime;

            NPCHellFireCT = Math.Max(0, NPCHellFireCT - time);

            if (RSkillDuration <= 0)
            {
                IsEnabledRSkill = false;
                AssistUnitManager.DeSpawnAssistUnit(assist);
                Unit = null;
                yield break;
            }

            if (assist.TargetingPlayer != null)
            {
                assist.Modules.ScoutModule.RemainingScoutingTime = DefaultScoutTime;
                string notice =
                    $"<size=70%><color=red>{assist.Unit.Nickname} が敵を発見\n<b>({Vector3.Distance(assist.Master.Position, assist.TargetingPlayer.Position):F1}m)</b></color></size>";

                ShowSCP457Notice(notice, 1);

                if (NPCHellFireCT <= 0)
                {
                    SpawnHellFire(player, NPC.Position, NPC.Transform.forward, NpcHellFireDamage, 6, 0.75f, 1f, false, false);
                    NPCHellFireCT = NPCHellFireCoolTime;
                    RSkillDuration = RSkillDurationConfig;

                }
            }

            yield return Timing.WaitForOneFrame;
        }
    }
    private IEnumerator<float> FireUp(Player player)
    {
        RSkillCT = RSkillCTConfig;
        RSkillDuration = RSkillDurationConfig;

        while (RSkillDuration > 0)
        {
            float time = 1 * Time.deltaTime;

            RSkillCT -= time;
            RSkillDuration -= time;

            if (RSkillDuration <= 0)
            {
                yield break;
            }

            if (RSkillCT <= 0)
            {
                CanUseRSkill = true;
            }

            yield return Timing.WaitForOneFrame;
        }
    }
    public void OnNoClip(TogglingNoClipEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (CurLv < 4 || !ev.IsAllowed)
            return;

        if (!CanUseALT)
        {
            return;
        }

        CanUseALT = false;

        //ActivateSelfBoom(ev.Player);
        ActivateFireWall(ev.Player);
        Timing.CallDelayed(ALTDelay, delegate
        {
            int rot = 0;
            int forward = 10;

            for(int i = -forward; i <= forward; i += 5)
            {
                rot = i;
                var dir = Quaternion.Euler(0, rot, 0) * ev.Player.Transform.forward;
                SpawnHellFire(ev.Player, ev.Player.Position, dir, 4, 20, 2f, 1.5f);
            }
        });
        Timing.CallDelayed(ALTDelay + ALTDuration, delegate
        {
            Timing.RunCoroutine(ALTSkillCD());
        });
    }

    private void ActivateSelfBoom(Player player)
    {
        ShowSCP457Notice("自爆 使用", 5);
        CanUseALT = false;
        player.EnableEffect<Ensnared>(1, 5);

        Timing.CallDelayed(3, delegate
        {
            ExplosiveGrenade granade = (ExplosiveGrenade)Exiled.API.Features.Items.Item.Create(ItemType.GrenadeHE);
            granade.FuseTime = 0.1f;
            granade.ScpDamageMultiplier = 0f;
            granade.SpawnActive(new Vector3(player.Position.x, player.Position.y + 1, player.Position.z));

            player.Hurt(player, 900 + player.HumeShield, DamageType.Unknown, deathText: "鎮火された。", cassieAnnouncement: new(""));
        });

        SchematicObject selfboom = ObjectSpawner.SpawnSchematic("1SCP457SelfBoomEffect", player.Position, Vector3.zero);

        Timing.CallDelayed(5f, delegate
        {
            player.AddAhp(400, 400, 16, 1, 60);

            selfboom.Destroy();
        });
        //activeHoTs[ev.Player] = Timing.RunCoroutine(ALTSkillCD(ev.Player));

    }

    private IEnumerator<float> ALTSkillCD()
    {
        CanUseALT = false;
        ALTSkillCT = ALTSkillCTConfig;

        while (Round.InProgress)
        {
            float time = 1 * Time.deltaTime;

            ALTSkillCT -= time;
            if (ALTSkillCT <= 0)
            {
                CanUseALT = true;
                ShowSCP457Notice("ALTスキル 再使用可能", 8);
                yield break;
            }

            yield return Timing.WaitForOneFrame;
        }
    }


    public void ShowSCP457Notice(string notice, float time = 3)
    {
        SCP457Notice = notice;

        count = DateTime.Now + TimeSpan.FromSeconds(time);

        Timing.RunCoroutine(Count());

        IEnumerator<float> Count()
        {
            while (Round.InProgress)
            {
                if (count <= DateTime.Now)
                {
                    SCP457Notice = string.Empty;
                    yield break;
                }

                yield return Timing.WaitForSeconds(0.5f);
            }
        }
    }

    private void LvUp(Player player = null)
    {
        if (SCP457Notice.Length == 0)
            ShowSCP457Notice("進化レベル 増加", 3);

        CurLv += 1;
        CurExp = 0;

        if (CurLv <= 0)
        {
            BurningDamageAmount = 0;
            NextExp = Lv1NeedExp;
            MovementIntensity = $"{Lv0MovementIntensity}";
            AttackPower = Lv0atk;
            HearDistance = Lv0HearDistance;
            BurningDistance = Lv0BurningDistance;

            CurLv = 0;
        }

        /*
        else if (CurLv == 1)
            HearDistance = Lv1HearDistance;
        else if (CurLv == 2)
            HearDistance = Lv2HearDistance;
        else if (CurLv == 3)
            HearDistance = Lv3HearDistance;
        else if (CurLv >= 4)
            HearDistance = Lv4HearDistance;


        Site02.AudioClips.CreateForGameObject(Fire[player].gameObject, "Fire", HearDistance * 0.5f, HearDistance, 1.25f, true, true);
        */
        if (player == null)
            return;

        if (CurLv == 4)
        {
            player.MaxHealth += 400;
            player.Health += 400;
        }

        player.EnableEffect<Invigorated>(1, 5, false);
    }

    private void SetVar()
    {
        VarReset();

        CurLv = StartLv;
        CurExp = 0;
        NextExp = 100;

        BurningDamageAmount = 1;
        AttackPower = 25;
        MovementIntensity = "0";
        MovementSpeedStatus = 4.4f;

        CanUseRSkill = true;
        IsEnabledRSkill = false;

        CanUseALT = true;

        SCP457Notice = string.Empty;

        HearDistance = 8;
    }
    private void VarReset()
    {
        ALTSkillCT = 0;
        ShiftSkillCT = 0;
        RSkillCT = 0;

        CanUseRSkill = true;
        CanUseALT = true;
        CanUseFireBall = true;

        Unit = null;

        Fire.Clear();
        Model.Clear();
        foreach (var gas in GasTankList)
        {
            if (gas != null)
            {
                gas.Destroy();
            }
        }

        GasTankList.Clear();
    }

    private void SetMoveStatus(Player player)
    {
        int inten = int.Parse(MovementIntensity);

        if (inten < 0)
        {
            inten *= -1;
            if (inten > player.GetEffectIntensity<Slowness>())
                player.EnableEffect<Slowness>((byte)inten, 0);
        }
        else if (inten > 0 && inten >= player.GetEffectIntensity<MovementBoost>())
        {
            player.EnableEffect<MovementBoost>((byte)inten, 0.2f);
        }
        else if (inten == 0)
        {
            player.DisableEffect<MovementBoost>();
        }

        player.Role.Is(out Exiled.API.Features.Roles.Scp049Role scp049);

        MovementSpeedStatus = scp049.MovementSpeed;
    }
    private void AddExp(float amount, bool allowMultiple = true)
    {
        if (CurLv >= 4)
            return;

        if (allowMultiple)
        {
            if (IsEnabledRSkill)
                amount *= FireUpEXPMultipler;
        }

        CurExp += amount;
    }

    private float ShiftSkillCT = 0;
    
    private void OnChangingMove(ChangingMoveStateEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        var player = ev.Player;

        if (ev.NewState == PlayerRoles.FirstPersonControl.PlayerMovementState.Sprinting)
        {
            if (CurLv > 1)
            {
                if (ShiftSkillCT <= 0 && !player.IsEffectActive<Ensnared>())
                {
                    ev.Player.EnableEffect<Disabled>(1, 0.6f, true);

                    Timing.RunCoroutine(ShiftSkillCD());

                    bool allowBreakDoor = CurLv >= 4;
                    float damage = 12 + CurLv - 2;
                    int bullet = 7 + CurLv - 2;

                    SpawnHellFire(player, player.Position, player.Transform.forward, damage, bullet, 1.2f, 1.5f, allowBreakDoor, false);

                    // 突進
                    /*


                    Timing.CallDelayed(1.4f, delegate
                    {
                        if (RunRaycast(player, out RaycastHit hit))
                        {
                            Log.Debug($"{player.Nickname} -- {player.Position} - {hit.point}");
                            bool line = Physics.Linecast(hit.point, hit.point + (Vector3.down * 2f), out RaycastHit lineHit);
                            if (!line)
                            {
                                ShowSCP457Notice("壁に向かって突撃することはできません！", 5);
                                Timing.CallDelayed(0.5f, () => CT[player] = DateTime.Now + TimeSpan.FromSeconds(5));

                                return;
                            }

                            Log.Debug($"{player.Nickname} -- {lineHit.point}");

                            Timing.RunCoroutine(MovePlayer(player, hit));
                        }
                    });

                    bool RunRaycast(Player player, out RaycastHit hit)
                    {
                        Vector3 forward = player.CameraTransform.forward;
                        return Physics.Raycast(player.Position + forward, forward, out hit, 5f, StandardHitregBase.HitregMask);
                    }


                    IEnumerator<float> MovePlayer(Player player, RaycastHit hit)
                    {
                        float MaxCount = 1.2f;
                        float count = MaxCount;

                        while ((player.Position - hit.point).sqrMagnitude >= 2.5f)
                        {
                            player.Position = Vector3.MoveTowards(player.Position, hit.point, 0.25f);
                            count -= 0.01f;

                            if (count <= 0)
                            {
                                Timing.CallDelayed(0.5f, delegate
                                {
                                    Timing.CallDelayed(0.5f, () => player.EnableEffect<Slowness>(70, 3.5f));
                                });
                                yield break;
                            }

                            yield return Timing.WaitForSeconds(0.01f);
                        }

                        Timing.CallDelayed(0.5f, () => player.EnableEffect<Ensnared>(0, 1.8f));
                        Timing.CallDelayed(0.5f, () => player.EnableEffect<Slowness>(50, 3));

                        Player target = Player.Get(hit.collider.GetComponentInParent<ReferenceHub>());
                        if (target != null)
                        {
                            if ((target.Position - hit.point).sqrMagnitude >= 3f)
                            {
                                target.Hurt(new ScpDamageHandler(player.ReferenceHub, 4 * (MaxCount - count), DeathTranslations.Zombie));
                                target.EnableEffect<Slowness>(30, 5);
                            }
                            else
                            {
                                player.Hurt(new UniversalDamageHandler(0, DeathTranslations.Falldown));
                            }
                        }
                        else
                        {
                            player.Hurt(new UniversalDamageHandler(0, DeathTranslations.Falldown));
                        }
                    }
                    */
                }
                else
                {
                    return;
                }

                // 火吹き
                /*
                if (Halloween)
                {
                    ev.Player.EnableEffect<Spicy>(1, 0.6f);
                    if (ev.Player.Health > 100)
                    {
                        ev.Player.Hurt(1f);
                    }
                }
                else
                */
                // 火弾
                /*
                {
                    if (!CanUseFireBall)
                        return;

                    CanUseFireBall = false;

                    Timing.CallDelayed(FireBallRateLimit, delegate
                    {
                        CanUseFireBall = true;
                    });

                    activeHoTs[ev.Player] = Timing.RunCoroutine(MoveFireBall(ev.Player));

                    if (ev.Player.Health + ev.Player.HumeShield > 100)
                    {
                        ev.Player.Hurt(1f);
                    }
                }
                */
            }
        }
    }
    public IEnumerator<float> ShiftSkillCD()
    {
        ShiftSkillCT = ShiftCT + ShiftSkillRequestLevel - CurLv;

        while (Round.InProgress)
        {
            float time = 1 * Time.deltaTime;

            ShiftSkillCT -= time;
            if (ShiftSkillCT <= 0)
            {
                yield break;
            }

            yield return Timing.WaitForOneFrame;
        }
    }
    public void SpawnHellFire(Player attacker, Vector3 startPosition, Vector3 direction, float damage = 8, int frequent = 7, float hitDistance = 1.2f, float hellfireDistance = 1.5f, bool breakDoor = false, bool MultipleHits = true)
    {
        Vector3 forwardDir = direction.normalized;
        Vector3 lastPosition = startPosition;
        List<Player> Ignores = new List<Player>();

        float groundDetectDistance = Math.Max(1.5f, hellfireDistance);

        for (int i = 1; i <= frequent; i++)
        {
            int index = i;
            Timing.CallDelayed(index * 0.067f, () =>
            {
                Vector3 spawnPosition = lastPosition + (forwardDir * hellfireDistance);
                bool stop = false;

                if (breakDoor)
                {
                    foreach (var door in Door.List.Where(x => !x.IsElevator && !x.IsOpen && Vector3.Distance(spawnPosition, x.Position) < hellfireDistance))
                    {
                        if (door is Exiled.API.Interfaces.IDamageableDoor breaker && !breaker.IsDestroyed)
                            breaker.Break();
                    }
                }

                if (Physics.Raycast(lastPosition + (Vector3.up * 0.1f), forwardDir, out RaycastHit hit, hellfireDistance, HitscanHitregModuleBase.HitregMask)
                    && !Player.TryGet(hit.collider, out _))
                {
                    stop = true;
                    Log.Debug("HellFire stopped by object ahead at distance: " + hit.distance);
                }

                if (!Physics.Raycast(spawnPosition, Vector3.down, groundDetectDistance, HitscanHitregModuleBase.HitregMask)
                    || (Physics.Raycast(spawnPosition, Vector3.down, out RaycastHit downHit, groundDetectDistance, HitscanHitregModuleBase.HitregMask)
                        && Player.TryGet(downHit.collider, out _)))
                {
                    stop = true;
                    Log.Debug("HellFire stopped because nothing below spawn position");
                }

                if (stop)
                    return;

                SchematicObject hellFire = ObjectSpawner.SpawnSchematic("1SCP457HellFire", spawnPosition);
                AudioClips.CreateForGameObject(hellFire.gameObject, "MiniExplosion", 2, 16, 1.5f);
                hellFire.Scale *= hitDistance;

                Timing.CallDelayed(0.4f, () => hellFire.Destroy());
                lastPosition = spawnPosition;

                foreach (var hitplayer in Player.List.Where(x => x.Role.Side != attacker.Role.Side && Vector3.Distance(hellFire.Position, x.Position) < hitDistance && !Ignores.Contains(x)))
                {
                    if (!(attacker.IsScp && (hitplayer.IsScp || hitplayer.IsCustomSCPRole())))
                    {
                        if (!MultipleHits)
                            Ignores.Add(hitplayer);

                        hitplayer.Hurt(attacker, damage, DamageType.Custom, null, DeathCause);
                        hitplayer.EnableEffect<Burned>(3, true);
                        attacker.ShowHitMarker(0.5f);
                        AddExp(HellFireExp);
                    }
                }
            });
        }
    }

    private Dictionary<Player, DateTime> ShiftSkillLastUsed = new Dictionary<Player, DateTime>();
    public void ActivateFireWall(Player player)
    {
        ShowSCP457Notice("ALTスキル 使用", 5);
        player.EnableEffect<Ensnared>(80, ALTDelay);
        Timing.CallDelayed(ALTDelay, delegate
        {
            Timing.RunCoroutine(FireWallCor(player));
        });
    }
    private IEnumerator<float> FireWallCor(Player player)
    {
        ShiftSkillLastUsed.Add(player, DateTime.Now + TimeSpan.FromSeconds(ALTDuration));

        SchematicObject effect = Site02.API.GlowObjects.AddPlayerDecorate(player, "1SCP457FireWallEffect", true);

        while (Round.InProgress)
        {
            effect.transform.position = player.Position;

            if (ShiftSkillLastUsed[player] <= DateTime.Now)
            {
                Site02.API.GlowObjects.RemovePlayerDecorate(player, "1SCP457FireWallEffect");
                ShiftSkillLastUsed.Remove(player);
                ShowSCP457Notice($"ALTスキル 終了", 2);
                yield break;
            }

            yield return Timing.WaitForSeconds(0.1f);
        }
    }
    /*
    private IEnumerator<float> MoveFireBall(Player player)
    {
        float ActiveTime = FireBallRange + (FireBallLvRange * CurLv);

        SchematicObject effect = ObjectSpawner.SpawnSchematic("1SCP457FireBallEffect", player.Position + player.Transform.forward, player.Rotation, null, null);
     
        var SaveForward = player.Transform.forward;

        SCP457FireBallEffecttList.Add(effect, SaveForward);

        while (Round.InProgress)
        {
            if (ActiveTime > 0)
            {
                ActiveTime -= 0.1f;

                if (SCP457FireBallEffecttList.ContainsKey(effect))
                {
                    effect.Position += SCP457FireBallEffecttList[effect] * (FireBallBulletSpeed + (FireBallLvBulletSpeed * CurLv));
                }

                foreach (Door nearDoor in Door.List.Where(x => !x.IsOpen))
                {
                    if (Vector3.Distance(effect.Position, nearDoor.Position) <= (FireBallBulletSpeed + (FireBallLvBulletSpeed * CurLv)) * 0.5f)
                    {
                        if (SCP457FireBallEffecttList.ContainsKey(effect))
                        {
                            SCP457FireBallEffecttList.Remove(effect);
                            effect.Destroy();
                        }

                        yield break;
                    }
                }

                if (RunRaycast(out RaycastHit hit))
                {
                    bool line = Physics.Linecast(hit.point, hit.point + Vector3.down, out RaycastHit lineHit);

                    if (!line)
                    {
                        if (SCP457FireBallEffecttList.ContainsKey(effect))
                        {
                            SCP457FireBallEffecttList.Remove(effect);
                            effect.Destroy();
                        }

                        yield break;
                    }
                }


                foreach (Player nearbyPlayer in Player.List)
                {
                    if (nearbyPlayer != player && !nearbyPlayer.IsScp && nearbyPlayer.Role.Type != RoleTypeId.Tutorial && Vector3.Distance(effect.Position, nearbyPlayer.Position) <= 1.0f)
                    {

                        // ExplosiveGrenade grenade = (ExplosiveGrenade)Item.Create(ItemType.GrenadeHE);
                        // grenade.FuseTime = 0.1f;
                        // grenade.SpawnActive(nearbyPlayer.Position);
                        // grenade.ScpDamageMultiplier = 0;
                        // SCP457GrenadeList.Add(grenade.Projectile);


                        nearbyPlayer.Hurt(player, FireBallDamage + (FireBallLvDamage * CurLv), DamageType.Unknown, new(""), "火達磨となって焼かれた。");
                        nearbyPlayer.EnableEffect<Burned>(0, 1 + CurLv, true);
                        player.ShowHitMarker(0.5f);
                        ActiveTime = 0;

                        if (SCP457FireBallEffecttList.ContainsKey(effect))
                        {
                            SCP457FireBallEffecttList.Remove(effect);
                            effect.Destroy();
                        }

                        yield break;
                    }
                }

                yield return Timing.WaitForSeconds(0.1f);
            }
            else
            {
                if (SCP457FireBallEffecttList.ContainsKey(effect))
                {
                    SCP457FireBallEffecttList.Remove(effect);
                    effect.Destroy();
                }

                yield break;
            }
        }

        bool RunRaycast(out RaycastHit hit)
        {
            Vector3 forward = SaveForward;
            return Physics.Raycast(effect.Position + (SCP457FireBallEffecttList[effect] * FireBallBulletSpeed), SCP457FireBallEffecttList[effect], out hit, 2, StandardHitregBase.HitregMask);
        }
    }
    */
    private void OnUsing(UsingItemEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        if (ev.Item.Type == ItemType.Adrenaline)
        {
            CurLv += 1;
            ev.IsAllowed = false;
        }
        else if (ev.Item.Type == ItemType.Painkillers)
        {
            RSkillDuration = 0;

            CurLv -= 1;
            ev.IsAllowed = false;
        }
    }
}