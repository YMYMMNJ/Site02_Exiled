using System.Collections.Generic;
using System.ComponentModel;
using Exiled.API.Enums;
using Exiled.API.Interfaces;
using PlayerRoles;
using Site02.ConfigObjects;
using Site02.Configs;
using YamlDotNet.Serialization;

namespace Site02;

public class Config : IConfig
{
    public bool IsEnabled { get; set; } = true;

    [Description("接続制限を無視するプレイヤーのSteamID")]
    public List<string> IgnoredPlayer { get; set; } = new List<string>
        {
            "76561199036225401@steam",
            "76561199749883229@steam",
        };
    [Description("接続元を確認するかどうか。")]
    public bool is_use_ipchecker { get; set; } = true;

    [Description("接続を許可する国コード(大文字)")]
    public List<string> IgnoredCountry { get; set; } = new List<string>
        {
            "JP",
        };
    [Description("プレイヤーデータを収集するかどうか。")]
    public bool TrackPlayerData { get; set; } = true;
    [Description("SCPロールのプレイヤーが切断後、再接続した時の動作。(0 = 何もしない | 1 = ラウンド中接続禁止 | 2 = ラウンド中OverWatch)")]
    public int CantJoinAgainWork { get; set; } = 0;
    public bool Debug { get; set; }
    [Description("プレイヤー人数を送信するかどうか。")]
    public bool IsEnableServerStats { get; set; } = true;
    [Description("サーバーログを有効化するかどうか。")]
    public bool IsEnableServerLog { get; set; } = true;
    [Description("ラウンドログ用webhookurl")]
    public string webhookUrl { get; set; } = "https://discord.com/api/webhooks/1249559997281599519/WSRlCJeMHaApXwi0LIBWkbLPpzutChukprf1ILCG2w7PTx4OaAsiuW96n68NEAk9gqzu";

    [Description("SCP切断ログ用webhookurl")]
    public string ScpDisconnectLogWebhookUrl { get; set; } = "https://discord.com/api/webhooks/1308074219652775988/h7Pf-5P6dWQnByw2E7X_XLdqEuwoSGf_40s8RfE_z2UCCwmgCt1NNI4kT-y8mIDu7njC";

    [Description("サーバーログ用webhookurl")]
    public string ServerLogWebhookUrl { get; set; } = "https://discord.com/api/webhooks/1307973585041887262/PsOkZRWAu160QRMRy1YmMRuX5O-cbQg8G2-9VCtLP3CI_R03qbamGEMYgMneqWwBCt7s";
    public float FFNoticeLimit { get; set; } = 150;
    public float FFDamageLimit { get; set; } = 30;

    [Description("Joinメッセージ")]
    public string JoinMessage { get; set; } = "<size=35><color=#ffd700>このサーバーは <color=red>ロールプレイ</color> サーバーのため、\n ボイスチャットの使用は <color=red>必須</color> です。\n詳しくはルールまたはDiscordをご覧ください。</align></size>";

    [Description("Joinメッセージの表示時間")]
    public float JoinMessageDuration { get; set; } = 15;

    [Description("ゲーム終了時の戦績表示")]
    public bool endboradcast { get; set; } = false;
    [Description("ゲートA/Bの初期ロックダウン時間")]
    public float gatelocktime { get; set; } = 210;

    [Description("ジャンプによるスタミナ使用率の設定。")]
    public float stamina_decrease { get; set; } = 0.12f;
    [Description("弾頭起動後、被ダメージが5倍になるまでの時間。")]
    public float suddendeath_time { get; set; } = 180;

    [Description("落下ダメージによる速度低下を有効にするかどうか。")]
    public bool IsEnableSprainLegs { get; set; } = true;

    [Description("SCPは影響を受けるかどうか。デフォルトはfalse")]
    public bool scp_affected { get; set; } = false;

    [Description("ランダムイベントを有効にするか")]
    public bool randomevents { get; set; } = true;

    [Description("ランダムイベントの確率")]
    public float ClassD { get; set; } = 9f;
    public float Pandemic { get; set; } = 4f;
    public float Experiment { get; set; } = 11f;
    public float Lightout { get; set; } = 6f;
    public float Revised { get; set; } = 2.5f;
    public float BattleForFacilities { get; set; } = 0;
    public float RecontainmentStrategy { get; set; } = 7;
    public float EvChanceMultiple { get; set; } = 1;

    [Description("消灯イベントのタイプ | 1 = ゾーン点灯 | 2 = 施設全体停電")]
    public string lightouttype { get; set; } = "2";

    [Description("カメラスキャンクールタイム(基本)")]
    public int Scanct { get; set; } = 240;

    [Description("カメラスキャンクールタイム(ランダム)")]
    public int randommax { get; set; } = 100;
    [Description("アシストユニットのスポーン制限")]
    public int npcSpawnLimit { get; set; } = 0;

    [Description("地上ゲートBにNPCの警備員を召喚するかどうか。")]
    public bool IsAllowSurfaceGuardSpawn { get; set; } = false;

    [Description("鎮痛剤のダメージ軽減時間 デフォルト10秒")]
    public string painkiller_duration { get; set; } = "10";

    [Description("鎮痛剤のダメージ軽減率 デフォルト15%")]
    public byte painkiller_intensity { get; set; } = 15;

    [Description("鎮痛剤使用後のHP追加回復量")]
    public string painkillers_bonus_heal { get; set; } = "0";

    [Description("アドレナリンの加速時間 デフォルト8秒")]
    public float adrenaline_duration { get; set; } = 8;

    [Description("アドレナリンの加速率 デフォルト8%")]
    public byte adrenaline_intensity { get; set; } = 8;

    [Description("アドレナリンを使用した瞬間に減るAHP量")]
    public byte ahp_debuff { get; set; } = 0;

    [Description("SCP500のダメージ軽減時間 デフォルト20秒")]
    public byte scp500_duration { get; set; } = 20;

    [Description("SCP500のダメージ軽減率 デフォルト20%")]
    public byte scp500_intensity { get; set; } = 20;

    [Description("メディキ使用後のHP追加回復量")]
    public string medi_bonus_heal { get; set; } = "0";

    [Description("メディキを使用中に速度低下を有効にするかどうか")]
    public string medi_slowness { get; set; } = "true";
    [Description("SCP-914のキーカード強化制限")]
    public bool scp914_keycard_limit { get; set; } = true;
    [Description("一部エフェクトのIntensityを加算するかどうか")]
    public bool EnableAddEffectIntensity { get; set; } = true;
    [Description("MovementBoostのIntensity加算の上限")]
    public byte AddMovementBoostIntensityLimit { get; set; } = 30;
    [Description("SlownessのIntensity加算の上限")]
    public byte AddSlownessIntensityLimit { get; set; } = 100;

    [Description("SCPがキルしたときのHS回復量")]
    public float Healhume { get; set; } = 20;

    [Description("SCP106の自動再生を有効にするかどうか")]
    public bool Oldmen_heal { get; set; } = true;
    [Description("SCP-079が放送室で放送かどうか")]
    public bool CanUseIntercomByAI { get; set; } = true;
    [Description("SCP079が放送室で放送可能な制限時間")]
    public float SpeechRemainingTimeByAI { get; set; } = 20f;

    [Description("SCP106のベースHP回復量")]
    public float Oldmen_regene_amount { get; set; } = 1f;

    [Description("SCP106のHP回復間隔")]
    public float Oldmen_regene_delay { get; set; } = 0.5f;

    [Description("SCP049が攻撃した際のデバフ付与を有効にするかどうか")]
    public bool Enable_049_debuff { get; set; } = true;
    [Description("攻撃力乗数")]
    public Dictionary<RoleTypeId, float> AttackDamageMultiple { get; set; } = new Dictionary<RoleTypeId, float>()
    {
        { RoleTypeId.Scp0492, 0.775f },
        { RoleTypeId.Scp096, 1.3f },
        { RoleTypeId.Scp106, 0.5f },
        { RoleTypeId.Scp3114, 0.67f },
    };
    [Description("銃撃に対する防御力乗数")]
    public Dictionary<RoleTypeId, float> HurtDamageMultiple { get; set; } = new Dictionary<RoleTypeId, float>()
    {
        { RoleTypeId.Scp106, 0.67f },
    };
    [Description("殺害成功時のスタミナ回復量")]
    public Dictionary<RoleTypeId, float> KillStaminaHeal { get; set; } = new Dictionary<RoleTypeId, float>()
    {
        { RoleTypeId.Scp939, 0.18f },
    };
    [Description("SCP106の再収容シーケンス基本開始時間")]
    public int Oldmen_recont_delay { get; set; } = 750;

    [Description("SCP106再収用タイマーの加速ペナルティ。起動済み発電機一台につきカウントが早まります。")]
    public string Oldmen_engaged_penalty { get; set; } = "0.15";

    [Description("SCP106再収用タイマーの加速ペナルティ。弾頭が起爆するとカウントが早まります。")]
    public string Oldmen_detonated_penalty { get; set; } = "0.3";

    [Description("SCP-173が監視されている人数に応じて適応されるダメージ軽減倍率。デフォルトは一人につき6%軽減される。")]
    public float scp173TrackReducation { get; set; } = 6f;

    [Description("SCP-173が監視されている人数に応じて適応される最大軽減量。デフォルトは50%")]
    public float scp173MaxTrackReducation { get; set; } = 50f;
    [Description("SCP-939がダメージを受けた際に回復するスタミナ量")]
    public float scp939HurtStaminaHealAmount { get; set; } = 0.09f;
    [Description("SCP-939がダメージを受けた際のスタミナ回復の間隔。デフォルトでは一度回復すると3秒間回復しなくなる。")]
    public float scp939HurtStaminaHealInterval { get; set; } = 3f;

    [Description("キャンプタイマーを有効にするかどうか")]
    public bool enable_camp_timer { get; set; } = true;

    [Description("キャンプの検知時間")]
    public float camp_time_limit { get; set; } = 180;

    [Description("オーディファイルが入っているフォルダのパス。")]
    public string AudioFolder { get; set; } = "/home/ymymmnj/.config/EXILED/Plugins/audio/";
    [Description("アイテム置き換え。(Hcz106MTFOperativeキーカード)")]
    public string ReplaceHcz106OpCard { get; set; } = "9";
    [Description("アイテム置き換え。(GR18キーカード)")]
    public string ReplaceLczGRRandomCard { get; set; } = "2";
    [Description("SCPのExInfoの表示")]
    public bool IsShowSCPsExInfo { get; set; } = true;
    [Description("SCPのExInfoの個別表示")]
    public List<RoleTypeId> AllowShowExInfoRole { get; set; } = new ()
    {
        RoleTypeId.Scp049,
        RoleTypeId.Scp0492,
        RoleTypeId.Scp106,
        RoleTypeId.Scp173,
        RoleTypeId.Scp939,
        RoleTypeId.Scp3114,
        RoleTypeId.Tutorial,
    };
    public List<Side> AllowShowExInfoSide { get; set; } = new()
    {
        Side.Mtf,
        Side.ChaosInsurgency,
        Side.Tutorial,
    };
	[Description("SCPのExSkill[ALT]の有効化とCT設定")]
	public bool _049_alt_skill {  get; set; } = true;
    public bool _106_alt_skill { get; set; } = true;
    public string _106_alt_skill_name { get; set; } = "笑う";
    public int _106_alt_skill_ct { get; set; } = 15;
    public string _173_alt_skill_name { get; set; } = "硬質化";
    public bool _173_alt_skill { get; set; } = false;
    public int _173_alt_skill_ct { get; set; } = 70;
    public int _173_alt_skill_duration { get; set; } = 10;
    public bool _939_alt_skill { get; set; } = true;
    [Description("SCPのExSkill[C]の有効化とCT設定")]
    public bool _106_c_skill { get; set; } = true;
    public string _106_c_skill_name { get; set; } = "追跡";
    public int _106_c_skill_ct { get; set; } = 75;
    public int _106_c_skill_duration { get; set; } = 15;
    public int _106_c_skill_vigor_cost { get; set; } = 70;
    public bool _173_c_skill { get; set; } = false;
    public string _173_c_skill_name { get; set; } = "停電";
    public int _173_c_skill_ct { get; set; } = 120;
    public int _173_c_skill_duration { get; set; } = 45;
    [Description("SCPのExSkill[Shift]の有効化とCT設定")]
    public bool _0492_shift_skill { get; set; } = false;
	public int _0492_shift_skill_ct { get; set; } = 16;
	public string _0492_shift_skill_name { get; set; } = "噛み付く";
	[Description("[ExSkills]その他")]
    public int _0492_shift_skill_exct { get; set; } = 16;
    public float _0492_shift_skill_hear_distance { get; set; } = 15;
    public float _0492_shift_skill_attack_damage { get; set; } = 35;
    public float _0492_shift_skill_heal_amount { get; set; } = 25;
    public float _0492_shift_skill_struggling_time { get; set; } = 1.7f;
    public float _0492_shift_skill_after_struggled_ensnare_duration_for_zombie { get; set; } = 2.5f;
    public float _0492_shift_skill_after_struggled_ensnare_duration_for_victim { get; set; } = 1.4f;
    [Description("噛み付き攻撃の持続時間")]
    public float _0492_shift_skill_bite_duration { get; set; } = 0.3f;
    [Description("噛み付き攻撃中の速度")]
    public float _0492_shift_skill_bite_speed { get; set; } = 12f;
    public int _106_alt_skill_ct_for_starting_round { get; set; } = 5;

    public float _106_alt_skill_hear_distance { get; set; } = 40;
    public int _106_C_skill_ct_for_starting_round { get; set; } = 180;
    public int _106_c_skill_found_distance { get; set; } = 70;
    public int _106_c_skill_used_add_ct_for_sinkhole { get; set; } = 10;
    public byte _173_alt_skill_intensity { get; set; } = 68;
    public int _173_c_skill_ct_for_starting_round { get; set; } = 420;
    public int _173_c_skill_usable_count { get; set; } = 1;
    public int _173_c_skill_detonated_add_usable_count { get; set; } = 0;

    [Description("SCPVoiceChatExtention")]
    public bool ToggleChat { get; set; } = true;
    public float MaxProximityDistance { get; set; } = 18;
    public string EnableProximityChat { get; set; } = " <b><color=#42f57b>有効</color></b>";
    public string DisableProximityChat { get; set; } = " <b><color=red>無効</color></b>";
    [Description("A list of roles and what their default starting health should be.")]
    public Dictionary<RoleTypeId, int> HealthValues { get; set; } = new()
    {
        {
            RoleTypeId.NtfCaptain, 120
        },
        {
            RoleTypeId.NtfSpecialist, 120
        },
        {
           RoleTypeId.ChaosRepressor, 120
        },
        {
            RoleTypeId.ChaosConscript, 120
        },
    };
    [Description("Whether or not probabilities should be additive (50 + 50 = 100) or not (50 + 50 = 2 seperate 50% chances)")]
    public bool AdditiveProbabilities { get; set; } = true;
    public Dictionary<RoleTypeId, RoleInventory> StartingInventories { get; set; } = new()
        {
            {
                RoleTypeId.ClassD, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Coin.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Painkillers.ToString(),
                            Chance = 50,
                            Group = "none",
                        },
                        new()
                        {
                            ItemName = ItemType.Coin.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo556x45,
                            Amount = 0,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.Scientist, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardScientist.ToString(),
                            Chance = 10,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Adrenaline.ToString(),
                            Chance = 30,
                            Group = "none",
                        },
                        new()
                        {
                            ItemName = ItemType.Coin.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo9x19,
                            Amount = 12,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.FacilityGuard, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunFSP9.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardGuard.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Radio.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot4 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.ArmorLight.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot5 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GrenadeFlash.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot6 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo9x19,
                            Amount = 61,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.NtfCaptain, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunFRMG0.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardMTFCaptain.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Radio.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot4 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.ArmorHeavy.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot5 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GrenadeHE.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot6 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot7 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Adrenaline.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot8 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunCOM18.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo9x19,
                            Amount = 91,
                            Group = "none",
                        },
                        new()
                        {
                            Type = ItemType.Ammo556x45,
                            Amount = 260,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.NtfSergeant, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunE11SR.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardMTFOperative.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Radio.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot4 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.ArmorCombat.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot5 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GrenadeHE.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot6 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot7 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunCOM18.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo9x19,
                            Amount = 61,
                            Group = "none",
                        },
                        new()
                        {
                            Type = ItemType.Ammo556x45,
                            Amount = 160,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.NtfPrivate, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunCrossvec.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardMTFOperative.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Radio.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot4 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.ArmorCombat.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot5 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot6 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunCOM18.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo9x19,
                            Amount = 200,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.ChaosRifleman, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunA7.ToString(),
                            Chance = 5,
                            Group = "none",
                        },
                        new()
                        {
                            ItemName = ItemType.GunAK.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardChaosInsurgency.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.ArmorCombat.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot4 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot5 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Painkillers.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo762x39,
                            Amount = 150,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.ChaosMarauder, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunShotgun.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardChaosInsurgency.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.ArmorCombat.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot4 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot5 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Painkillers.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot6 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunRevolver.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo12gauge,
                            Amount = 54,
                            Group = "none",
                        },
                        new()
                        {
                            Type = ItemType.Ammo44cal,
                            Amount = 48,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.ChaosRepressor, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunLogicer.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardChaosInsurgency.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.ArmorHeavy.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot4 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot5 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Painkillers.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot6 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Adrenaline.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo762x39,
                            Amount = 300,
                            Group = "none",
                        },
                    },
                }
            },
            {
                RoleTypeId.ChaosConscript, new RoleInventory
                {
                    Slot1 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.GunLogicer.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot2 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.KeycardChaosInsurgency.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot3 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.ArmorHeavy.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot4 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Medkit.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot5 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Painkillers.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Slot6 = new List<ItemChance>
                    {
                        new()
                        {
                            ItemName = ItemType.Adrenaline.ToString(),
                            Chance = 100,
                            Group = "none",
                        },
                    },
                    Ammo = new List<StartingAmmo>
                    {
                        new()
                        {
                            Type = ItemType.Ammo762x39,
                            Amount = 300,
                            Group = "none",
                        },
                    },
                }
            },
        };
};