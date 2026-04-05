using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CustomItems.API;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;
using UnityEngine;
using YamlDotNet.Serialization;
using Cassie = Exiled.API.Features.Cassie;

namespace RailGun.Items;

[CustomItem(ItemType.Radio)]
public class SecurityDevice : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 5;

    public override string Name { get; set; } = "セキュリティデバイス";

    public override string Description { get; set; } =
        "<size=70%>" +
        "施設のセキュリティシステムにアクセスできる無線機。\n" +
        "複数の機能を備えており、レンジを変えることで機能を変えられる。\n" +
        "</size>" +
        "<alpha=#88><size=70%>Tキーを押し、電力を消費して使用。</size>";

    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    private readonly Dictionary<Radio, CoroutineHandle> activeHoTs = new();

    [Description("SR使用時の電力消費量。")]
    public byte ShortUseAmmount { get; set; } = 2;
    [Description("SR使用時のクールタイム。")]
    public int ShortCT { get; set; } = 10; 
    [Description("MR使用時の電力消費量。")]
    public byte MidiumUseAmmount { get; set; } = 4;
    [Description("MR使用時のクールタイム。")]
    public int MidiumCT { get; set; } = 20;
    [Description("LR使用時の電力消費量。")]
    public byte LongUseAmmount { get; set; } = 16;
    [Description("LR使用時のクールタイム。")]
    public int LongCT { get; set; } = 40;
    [Description("LR使用時のロックダウン期間。")]
    public float LockTime { get; set; } = 9f;
    [Description("UR使用時の電力消費量。")]
    public byte UltraUseAmmount { get; set; } = 16;
    [Description("UR使用時のクールタイム。")]
    public int UltraCT { get; set; } = 60;

    [YamlIgnore]
    public Dictionary<Radio, DateTime> CT = new Dictionary<Radio, DateTime>();
    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ChangingRadioPreset += OnChangingRadio;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ChangingRadioPreset -= OnChangingRadio;
        base.UnsubscribeEvents();
    }
    protected void OnChangingRadio(ChangingRadioPresetEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        Timing.CallDelayed(0.01f, delegate
        {

            if (ev.Radio.Range == RadioRange.Short)
                ev.Player.ShowHint($"<alpha=#88><size=70%>テスラゲート操作\n" +
                    $"テスラゲートを 有効化/無効化 する。\n" +
                    $"({ShortUseAmmount}%, CT:{ShortCT}s)</size>");
            else if (ev.Radio.Range == RadioRange.Medium)
                ev.Player.ShowHint($"<alpha=#88><size=70%>カメラスキャン\n" +
                    $"カメラスキャンを行う。\n" +
                    $"({MidiumUseAmmount}%, CT:{MidiumCT}s)</size>");
            else if (ev.Radio.Range == RadioRange.Long)
                ev.Player.ShowHint($"<alpha=#88><size=70%>チェックポイントロックダウン\n" +
                    $"チェックポイントを{LockTime}秒間ロックする。\n" +
                    $"({LongUseAmmount}%, CT:{LongCT}s)</size>");
            else if (ev.Radio.Range == RadioRange.Ultra)
                ev.Player.ShowHint($"<alpha=#88><size=70%>オーバーライド\n" +
                    $"近くのドアやゲートを強制的に開放する。\n" +
                    $"({UltraUseAmmount}%, CT:{UltraCT}s)</size>");

        });
    }

    /// <inheritdoc/>
    protected override void OnDropping(DroppingItemEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        if (ev.IsThrown)
        {
            ev.IsAllowed = false;
            var radio = ev.Player.CurrentItem as Radio;
            {
                if (radio.BatteryLevel == 0 || !radio.IsEnabled)
                {
                    ev.IsAllowed = true;
                    return;
                }

                if (!CT.ContainsKey(radio))
                {
                    CT[radio] = DateTime.Now;
                }

                if (DateTime.Now < CT[radio])
                {
                    ev.Player.ShowHint($"クールダウン中({Math.Round((CT[radio] - DateTime.Now).TotalSeconds)}sec)", 1);
                    return;
                }

                if (radio.Range == RadioRange.Short)
                {

                    var firstTesla = Exiled.API.Features.TeslaGate.List.FirstOrDefault();

                    foreach (var tesla in Exiled.API.Features.TeslaGate.List)
                    {
                        bool IsTeslaEnables = tesla.Base.enabled;
                        bool ShouldCassie = firstTesla.Base.enabled;

                        if (IsTeslaEnables)
                        {
                            if (ShouldCassie)
                                Cassie.MessageTranslated("control to epsilon 11, tesla gate disable.", translation: "E-11の操作。テスラゲートを無効化。");
                            tesla.Base.enabled = false;
                        }
                        else if (!IsTeslaEnables)
                        {
                            if (!ShouldCassie)
                                Cassie.MessageTranslated("control to epsilon 11, tesla gate enable.", translation: "E-11の操作。テスラゲートを有効化。");
                            tesla.Base.enabled = true;
                        }
                    }

                    radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - ShortUseAmmount);
                    CoolDown(radio, ShortCT);
                }
                else if (radio.Range == RadioRange.Medium)
                {
                    Site02.Facility.CameraScan.ScanCoolTime += 20;
                    Site02.Facility.CameraScan.Scan();
                    radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - MidiumUseAmmount);
                    CoolDown(radio, MidiumCT);
                }
                else if (radio.Range == RadioRange.Long)
                {
                    foreach (var CPDoor in Exiled.API.Features.Doors.Door.List.Where(x => x.IsCheckpoint))
                    {
                        CPDoor.Lock(LockTime, DoorLockType.Lockdown079);
                    }
                    radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - LongUseAmmount);
                    CoolDown(radio, LongCT);
                }
                else if (radio.Range == RadioRange.Ultra)
                {
                    // プレイヤーに一番近いドアを取得
                    var closestDoor = Exiled.API.Features.Doors.Door.List
                        .Where(x => !x.IsElevator && x.Room?.Type != RoomType.Hcz079 && !x.IsOpen)
                        .OrderBy(door => Vector3.Distance(door.Position, ev.Player.Position))
                        .FirstOrDefault();

                    // もしドアが存在すれば開ける
                    if (closestDoor != null)
                    {
                        closestDoor.IsOpen = true;  // ドアを開ける
                    }

                    radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - UltraUseAmmount);
                    CoolDown(radio, UltraCT);
                }
            }
        }
    }

    protected void CoolDown(Radio rad, int ct)
    {
        CT[rad] = DateTime.Now + TimeSpan.FromSeconds(ct);
    }
}