using System.Linq;
using UnityEngine;
using UserSettings.ServerSpecific;
using Exiled.API.Features.Core.UserSettings;
using MEC;
using Player = Exiled.Events.Handlers.Player;
using APIPlayer = Exiled.API.Features.Player;
using Exiled.API.Features;
using System.Collections.Generic;
using Site02.EventHandlers.ActiveSkills;

namespace Site02;

public class SSSHandler : MonoBehaviour
{
    private Site02.Config config = Plugin.Instance.Config;


    internal static class SessionKeys
    {
        public const string ShowRespawnTimer = "ShowRespawnTimer";
        public const string ShowExInfoStatus = "ShowExInfoStatus";
        public const string HearSayableSCPs = "HearSayableSCPs";

        public const string PLKbEmotion1 = "PLKbEmotion1";
        public const string PLKbEmotion2 = "PLKbEmotion2";
        public const string PLKbEmotion3 = "PLKbEmotion3";
        public const string PLKbEmotion4 = "PLKbEmotion4";
        public const string PLKbEmotion5 = "PLKbEmotion5";
        public const string PLKbEmotion6 = "PLKbEmotion6";
        public const string PLKbEmotion7 = "PLKbEmotion7";
        
        public const string PlayVoiceLineKey1 = "PlayVoiceLineKey1";
        public const string PlayVoiceLineKey2 = "PlayVoiceLineKey2";
        public const string PlayVoiceLineKey3 = "PlayVoiceLineKey3";

        public const string KbActiveSkill1 = "ActiveSkill1";
        public const string KbActiveSkill2 = "ActiveSkill2";
        public const string KbActiveSkill3 = "ActiveSkill3";
    }

    public TwoButtonsSetting TBShowHint { get; set; }
    public TwoButtonsSetting TBShowCurrentStatusUI { get; set; }
    public TwoButtonsSetting TBSayableSCPVCHear { get; set; }
    public HeaderSetting SSSVoiceLine { get; set; }
    public HeaderSetting SSSSCP079PassivePerk { get; set; }
    public DropdownSetting SCP079PassiveSetting { get; set; }
    public IEnumerable<string> SCP079PassiveString { get; set; } = null;

    public HeaderSetting SSSPLKbEmotion { get; set; }
    public HeaderSetting SSSExInfo { get; set; }
    public HeaderSetting SSSActiveSkill { get; set; }
    public KeybindSetting KeybindVoiceLine1 { get; set; }
    public KeybindSetting KeybindVoiceLine2 { get; set; }
    public KeybindSetting KeybindVoiceLine3 { get; set; }
    public KeybindSetting KeybindEmotion1 { get; set; }
    public KeybindSetting KeybindEmotion2 { get; set; }
    public KeybindSetting KeybindEmotion3 { get; set; }
    public KeybindSetting KeybindEmotion4 { get; set; }
    public KeybindSetting KeybindEmotion5 { get; set; }
    public KeybindSetting KeybindEmotion6 { get; set; }
    public KeybindSetting KeybindEmotion7 { get; set; }
    public KeybindSetting KbActiveSkill1 { get; set; }
    public KeybindSetting KbActiveSkill2 { get; set; }
    public KeybindSetting KbActiveSkill3 { get; set; }

    private IEnumerable<SettingBase> AllSettings
    {
        get
        {
            yield return TBSayableSCPVCHear;
            yield return SCP079PassiveSetting;
            yield return TBShowHint;
            yield return TBShowCurrentStatusUI;

            yield return KeybindVoiceLine1;
            yield return KeybindVoiceLine2;
            yield return KeybindVoiceLine3;

            yield return KeybindEmotion1;
            yield return KeybindEmotion2;
            yield return KeybindEmotion3;
            yield return KeybindEmotion4;
            yield return KeybindEmotion5;
            yield return KeybindEmotion6;
            yield return KeybindEmotion7;
            yield return KbActiveSkill1;
            yield return KbActiveSkill2;
            yield return KbActiveSkill3;
        }
    }

    private IEnumerable<HeaderSetting> AllHeaderSettings
    {
        get
        {
            yield return SSSVoiceLine;
            yield return SSSSCP079PassivePerk;
        }
    }

    public void UnRegistServerSetting()
    {
        SettingBase.Unregister(settings: AllSettings.ToArray());
        HeaderSetting.Unregister(settings: AllHeaderSettings.ToArray());

        ServerSpecificSettingsSync.ServerOnSettingValueReceived -= OnUserInput;
    }

    public void RegistServerSetting()
    {
        RegistHeader();
        RegistTwoButtons();
        RegistKeybind();
        DropdownSetting();

        SettingBase.Register(AllSettings.ToArray());
        HeaderSetting.Register(AllHeaderSettings.ToArray());
        ServerSpecificSettingsSync.ServerOnSettingValueReceived += OnUserInput;
    }

    void RegistHeader()
    {
        SSSPLKbEmotion = new HeaderSetting(1, "表情のショートカットキー");
        SSSExInfo = new HeaderSetting(2, "UI");
        SSSActiveSkill = new HeaderSetting(3, "アクティブスキル");
    }

    void RegistTwoButtons()
    {
        TBShowHint = new TwoButtonsSetting(1000, "観戦時のヒントを表示する。", "Yes", "No", false, string.Empty, 255, false, SSSExInfo, (player, setting) =>
        {
            bool showHints = (setting as TwoButtonsSetting)?.IsFirst ?? true;
            player.SessionVariables[SessionKeys.ShowRespawnTimer] = showHints;
        });

        TBShowCurrentStatusUI = new TwoButtonsSetting(1001, "EffectUIを表示する。", "Yse", "No", false, string.Empty, 255, false, null, (player, setting) =>
        {
            bool showHints = (setting as TwoButtonsSetting)?.IsFirst ?? true;
            player.SessionVariables[SessionKeys.ShowExInfoStatus] = showHints;
        });
    }

    void RegistKeybind()
    {
        KeybindEmotion1 = CreateKeybind(1001, "表情変化 (通常)", KeyCode.Alpha3, SessionKeys.PLKbEmotion1, SSSPLKbEmotion);
        KeybindEmotion2 = CreateKeybind(1002, "表情変化 (怒り)", KeyCode.Alpha4, SessionKeys.PLKbEmotion2, SSSPLKbEmotion);
        KeybindEmotion3 = CreateKeybind(1003, "表情変化 (恐怖)", KeyCode.Alpha5, SessionKeys.PLKbEmotion3, SSSPLKbEmotion);
        KeybindEmotion4 = CreateKeybind(1004, "表情変化 (苦笑い)", KeyCode.Alpha6, SessionKeys.PLKbEmotion4, SSSPLKbEmotion);
        KeybindEmotion5 = CreateKeybind(1005, "表情変化 (しかめっ面)", KeyCode.Alpha7, SessionKeys.PLKbEmotion5, SSSPLKbEmotion);
        KeybindEmotion6 = CreateKeybind(1006, "表情変化 (Chad)", KeyCode.Alpha8, SessionKeys.PLKbEmotion6, SSSPLKbEmotion); 
        KeybindEmotion7 = CreateKeybind(1007, "表情変化 (喜び)", KeyCode.Alpha9, SessionKeys.PLKbEmotion7, SSSPLKbEmotion);

        KbActiveSkill1 = CreateKeybind(0, "アクティブスキル1", KeyCode.LeftAlt, SessionKeys.KbActiveSkill1, SSSActiveSkill);
        KbActiveSkill2 = CreateKeybind(1, "アクティブスキル2", KeyCode.C, SessionKeys.KbActiveSkill2, SSSActiveSkill);
        KbActiveSkill3 = CreateKeybind(2, "アクティブスキル3", KeyCode.LeftShift, SessionKeys.KbActiveSkill3, SSSActiveSkill);
    }
    private KeybindSetting CreateKeybind(int id, string label, KeyCode defaultKey, string sessionKey, HeaderSetting header = null)
    {
        return new KeybindSetting(
            id: id,
            label: label,
            suggested: defaultKey,
            hintDescription: "",
            header: header,
            onChanged: (player, setting) =>
            {
                KeyCode key = (setting as KeybindSetting)?.KeyCode ?? defaultKey;
                player.SessionVariables[sessionKey] = key;
            });
    }
    public void InitializationSettings(APIPlayer player)
    {

    }

    void DropdownSetting()
    {
        // SCP079PassiveSetting = new DropdownSetting(2000, "SCP-079 Select Passive", SCP079PassiveString, 0);
    }

    public void OnUserInput(ReferenceHub sender, ServerSpecificSettingBase settingBase)
    {
        APIPlayer player = APIPlayer.Get(sender);

        if (settingBase is SSKeybindSetting keybindSetting && keybindSetting.SyncIsPressed)
        {            
            int ID = keybindSetting.SettingId;

            if (ID < 5)
            {
                SkillsManager.Check(player, ID);
            }
            else if (ID < 2000)
            {
                player.Emotion = ID switch
                {
                    1001 => PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers.EmotionPresetType.Neutral,
                    1002 => PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers.EmotionPresetType.Angry,
                    1003 => PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers.EmotionPresetType.Scared,
                    1004 => PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers.EmotionPresetType.AwkwardSmile,
                    1005 => PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers.EmotionPresetType.Ogre,
                    1006 => PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers.EmotionPresetType.Chad,
                    1007 => PlayerRoles.FirstPersonControl.Thirdperson.Subcontrollers.EmotionPresetType.Happy,
                    _ => player.Emotion
                };
            }
        }
    }

    private void VoiceLine(APIPlayer player, SSKeybindSetting keybindSetting)
    {
        int ID = keybindSetting.SettingId;

        if (ID == 5001)
            PlayVoice(player, "ア゛ア゛ー↑イイッ↑タイ↓メガァァァ↑", "Hurt_Voice");
        else if (ID == 5002)
            PlayVoice(player, "罪人が！\n永遠に自らの罪に\n気づかぬ生命体が！", "Angry_Voice");
        else if (ID == 5003)
            PlayVoice(player, "ち・・・・  ちくしょーー・・・・！！！\nちくしょおおお～～～っ！！！！！", "Regret_Voice");
    }

    private void PlayVoice(APIPlayer player, string subtitle, string clipname)
    {
        AudioClips.CreateForPlayer(player, clipname);

        foreach (var nearPlayer in APIPlayer.List.Where(x => Vector3.Distance(x.Position, player.Position) <= 15f))
        {
            player.ShowHint(
                $"<line-height=95%><voffset=-8em><b><color={player.Role.Color.ToHex()}>{player.Role.Type}/ {player.Nickname}</color>\n{subtitle}</b></voffset></line-height>",
                7);
        }
    }
}
