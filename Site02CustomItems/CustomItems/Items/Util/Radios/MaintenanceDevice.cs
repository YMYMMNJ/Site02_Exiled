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
using InventorySystem.Items.Firearms;
using MEC;
using PlayerRoles.PlayableScps.Scp939;
using PlayerRoles.Spectating;
using PlayerRoles.Voice;
using UnityEngine;
using VoiceChat;
using VoiceChat.Networking;
using YamlDotNet.Serialization;
using Cassie = Exiled.API.Features.Cassie;

namespace RailGun.Items;

[CustomItem(ItemType.Radio)]
public class MaintenanceDevice : Exiled.CustomItems.API.Features.CustomItem
{

    public override uint Id { get; set; } = 11;

    public override string Name { get; set; } = "メンテナンス用デバイス";

    public override string Description { get; set; } =
        "<size=70%>" +
        "施設のメンテナンス用デバイス。\n" +
        "無線機としても使用でき、レンジを変えることで機能を変えられる。\n" +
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

    [Description("MR使用時の停電期間。")]
    public float BlackOutTime { get; set; } = 1.5f;

    [Description("LR使用時の電力消費量。")]
    public byte LongUseAmmount { get; set; } = 4;

    [Description("LR使用時のクールタイム。")]
    public int LongCT { get; set; } = 5;
    [Description("UR使用時の電力消費量。")]
    public byte UltraUseAmmount { get; set; } = 16;

    [Description("UR使用時のクールタイム。")]
    public int UltraCT { get; set; } = 60;

    [Description("UR使用時のロックダウン期間。")]
    public float LockTime { get; set; } = 6f;

    [YamlIgnore]
    public Dictionary<Radio, bool> CanUseIntercom = new Dictionary<Radio, bool>();
    public Dictionary<Radio, DateTime> CT = new Dictionary<Radio, DateTime>();
    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.DroppingItem += OnDropping;
        Exiled.Events.Handlers.Player.ChangingRadioPreset += OnChangingRadio;
        Exiled.Events.Handlers.Player.VoiceChatting += OnVoiceChatting;

        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.DroppingItem -= OnDropping;
        Exiled.Events.Handlers.Player.ChangingRadioPreset -= OnChangingRadio;
        Exiled.Events.Handlers.Player.VoiceChatting -= OnVoiceChatting;

        base.UnsubscribeEvents();
    }
    protected void OnChangingRadio(ChangingRadioPresetEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        var radio = ev.Player.CurrentItem as Radio;

        if (!CanUseIntercom.ContainsKey(radio))
        {
            CanUseIntercom[radio] = false;
        }

        Timing.CallDelayed(0.01f, delegate
        {

            if (ev.Radio.Range == RadioRange.Short)
                ev.Player.ShowHint($"<alpha=#88><size=70%>テスラゲート操作\n" +
                    $"テスラゲートを 有効化/無効化 する。\n" +
                    $"({ShortUseAmmount}%, CT:{ShortCT}s)</size>");
            else if (ev.Radio.Range == RadioRange.Medium)
                ev.Player.ShowHint($"<alpha=#88><size=70%>照明システムリフレッシュ\n" +
                    $"施設内の全ての照明を{BlackOutTime}秒間消す。\n" +
                    $"既に消えている部屋は{BlackOutTime}秒後に点灯する。\n" +
                    $"({MidiumUseAmmount}%, CT:{MidiumCT}s)</size>");
            else if (ev.Radio.Range == RadioRange.Long)
                ev.Player.ShowHint($"<alpha=#88><size=70%>館内放送\n" +
                    $"インターコムシステムを利用して情報を送信する。\n" +
                    $"Trueの間、Vキーを押すことで館内放送を利用できる。" +
                    $"({LongUseAmmount}%, CT:{LongCT}s, 使用中?: {CanUseIntercom[radio]})" +
                    $"</size>");
            else if (ev.Radio.Range == RadioRange.Ultra)
                ev.Player.ShowHint($"<alpha=#88><size=70%>ドアシステム操作\n" +
                    $"近くのドアを{LockTime}秒間ロックする。\n" +
                    $"({UltraUseAmmount}%, CT:{UltraCT}s)" +
                    $"</size>");

        });
    }

    /// <inheritdoc/>
    protected override void OnDropping(DroppingItemEventArgs ev)
    {
        if (!Check(ev.Item))
            return;

        var radio = ev.Item as Radio;

        if (ev.IsThrown)
        {
            ev.IsAllowed = false;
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
                                Cassie.MessageTranslated("control to engineer, tesla gate disable.", translation: "技術者の操作。テスラゲートを無効化。");
                            tesla.Base.enabled = false;
                        }
                        else if (!IsTeslaEnables)
                        {
                            if (!ShouldCassie)
                                Cassie.MessageTranslated("control to engineer, tesla gate enable.", translation: "技術者の操作。テスラゲートを有効化。");
                            tesla.Base.enabled = true;
                        }
                    }

                    radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - ShortUseAmmount);
                    CoolDown(radio, ShortCT);
                }
                else if (radio.Range == RadioRange.Medium)
                {
                    Exiled.API.Features.Map.TurnOffAllLights(BlackOutTime);

                    radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - MidiumUseAmmount);
                    CoolDown(radio, MidiumCT);
                }
                else if (radio.Range == RadioRange.Long)
                {
                    if (!CanUseIntercom.ContainsKey(radio))
                    {
                        CanUseIntercom[radio] = true;
                    }
                    else if (!CanUseIntercom[radio])
                    {
                        CanUseIntercom[radio] = true;
                        Exiled.API.Features.Intercom.PlaySound(true);

                    }
                    else if (CanUseIntercom[radio])
                    {
                        if (Exiled.API.Features.Intercom.State == IntercomState.InUse)
                        {
                            ev.Player.ShowHint("誰かが放送室を使用している。");
                            return;
                        }

                        CanUseIntercom[radio] = false;
                        Exiled.API.Features.Intercom.PlaySound(false);
                    }

                    radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - LongUseAmmount);
                    CoolDown(radio, LongCT);
                }
                else if (radio.Range == RadioRange.Ultra)
                {
                    var closestDoor = Exiled.API.Features.Doors.Door.List.Where(x => x.Room.Type != RoomType.Hcz079 && !x.IsLocked)
                        .OrderBy(door => Vector3.Distance(door.Base.transform.position, ev.Player.Position))
                        .FirstOrDefault();

                    if (closestDoor != null)
                    {
                        closestDoor.Lock(LockTime, DoorLockType.AdminCommand);
                    }

                    radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - UltraUseAmmount);
                    CoolDown(radio, UltraCT);
                }
            }
        }
        else if (CanUseIntercom[radio])
        {
            CanUseIntercom[radio] = false;
            Exiled.API.Features.Intercom.PlaySound(false);

            radio.BatteryLevel = (byte)Math.Max(0, radio.BatteryLevel - LongUseAmmount);
            CoolDown(radio, LongCT);
        }
    }

    protected void CoolDown(Radio rad, int ct)
    {
        CT[rad] = DateTime.Now + TimeSpan.FromSeconds(ct);
    }

    protected void OnVoiceChatting(VoiceChattingEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        if (ev.VoiceMessage.Channel != VoiceChatChannel.Radio)
            return;

        var radio = ev.Player.CurrentItem as Radio;

        if (CanUseIntercom[radio])

        SendProximityMessage(ev.VoiceMessage);

        ev.IsAllowed = false;
    }
    private static void SendProximityMessage(VoiceMessage msg)
    {
        foreach (ReferenceHub referenceHub in ReferenceHub.AllHubs)
        {
            if (referenceHub.roleManager.CurrentRole is SpectatorRole && !msg.Speaker.IsSpectatedBy(referenceHub))
                continue;

            if (referenceHub.roleManager.CurrentRole is not IVoiceRole voiceRole2)
                continue;

            if (voiceRole2.VoiceModule.ValidateReceive(msg.Speaker, VoiceChatChannel.Intercom) is VoiceChatChannel.None)
                continue;

            msg.Channel = VoiceChatChannel.Intercom;
            referenceHub.connectionToClient.Send(msg);
        }
    }
}