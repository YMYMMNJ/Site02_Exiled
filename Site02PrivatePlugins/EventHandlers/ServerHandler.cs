using System.Collections.Generic;
using MEC;
using Round = Exiled.API.Features.Round;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using Server = Exiled.Events.Handlers.Server;
using Log = Exiled.API.Features.Log;
using Exiled.Events.EventArgs.Server;
using Site02.PlayerStatus;
using static Site02.RandomEvents.RandomEventChance;
using static Site02.Component.Component;
using KeycardPermissions = Exiled.API.Enums.KeycardPermissions;
using Exiled.API.Features;
using Exiled.Loader;
using Site02.Info;
using Site02.EventHandlers.ActiveSkills;
using Room = Exiled.API.Features.Room;
using Pickup = Exiled.API.Features.Pickups.Pickup;
using Door = Exiled.API.Features.Doors.Door;
using System;
using Site02.Extensions;
using static Site02.PlayData.PlayData;
using Site02.PlayData.Writer;
using Site02.DiscordSender.Sender;
using Site02.Facility.FacilitySetup;
using Site02.API;

namespace Site02;

public class ServerHandler : MonoBehaviour
{
    private Site02.Config config = Plugin.Instance.Config;

    public static Player SurfaceGuardNPC { get; private set; } 
    public ServerHandler()
    {
        Server.RoundStarted += OnRoundStarted;
        Server.RoundEnded += OnRoundEnded;
        Server.EndingRound += OnEndingRound;
        Server.WaitingForPlayers += OnWaitingForPlayers;
        Server.RestartingRound += OnRestarting;
        Server.RespawningTeam += OnRespawning;
    }

    ~ServerHandler()
    {
        Server.RoundStarted -= OnRoundStarted;
        Server.RoundEnded -= OnRoundEnded;
        Server.EndingRound -= OnEndingRound;
        Server.WaitingForPlayers -= OnWaitingForPlayers;
        Server.RestartingRound -= OnRestarting;
        Server.RespawningTeam -= OnRespawning;
    }

    public void OnWaitingForPlayers()
    {
        RoundID = Loader.Random.Next(int.MaxValue);

        CustomSender.SendWebhookEmbedToDiscord("", $"**✅ プレイヤーを受け入れる準備が整いました。[ {Exiled.API.Features.Server.Port} ]**");

        EvChance();
        DoorSetup.SetCustomDoor();
        SkillsManager.ResetAll();
        LobbyInfo.ShowLobbyInfo();
        PlayData.PlayData.cantjoinAgainList.Clear();
    }



    public void OnRoundStarted()
    {
        Log.Info($"試合開始！: {Exiled.API.Features.Server.PlayerCount} player(s)");
        
        DiscordSender.Sender.CustomSender.SendWebhookEmbedToDiscord("", $"**🚨 試合開始。[ {Exiled.API.Features.Server.Port} ]**", 02550);
        RandomEvents.RandomEventChance.Execute();
        Site02.API.GlowObjects.StartLightTracking();
        RecontTimers.DefaultRecontTimer();
        Site02.EventHandlers.ActiveSkills.SkillsManager.CantUseSkillForBeginningOfTheRound(null);
        Info.ExInfo.StartExInfoCoroutine();
        Facility.CameraScan.ScanCT();
        RespawnTimer.ShowTimer();
        RecontTimers.StartKillZoneCoroutine();
        ItemSetup.SetItem();
        DoorSetup.SetDoor();
    }
    public static bool rsr = false;
    public void OnRoundEnded(RoundEndedEventArgs ev)
    {
        if (rsr)
        {
            rsr = false;
            Timing.CallDelayed(8, delegate
            {
                Log.Info("Reserved soft restart");
                if (!Round.IsLocked)
                    Exiled.API.Features.Server.Restart();
            });
        }
        WriteEndRoundPlayData.Write(ev.LeadingTeam);
        ShowRoundResult();

        EventHandler.RecentEscaped = null;

        PlayerStatus.CalmnessLevel.Calmness.Clear();
        Site02.API.GlowObjects.Reset();
    }
    public void ShowRoundResult()
    {
        // 文字列の内容を一度にMap.Broadcastする

        if (config.endboradcast)
        {
            var endData = WriteEndRoundPlayData.endData;

            Exiled.API.Features.Map.Broadcast(10,
                $"<size=30>{endData.broadcastMessage1}{endData.broadcastMessage2}{endData.broadcastMessage3}{endData.broadcastMessage4}<size=30>");
            Log.Info(
                $"{endData.broadcastMessage1}{endData.broadcastMessage2}{endData.broadcastMessage3}{endData.broadcastMessage4}\n-------以上の内容を送信しました-------");
        }

        var PlayerList = Exiled.API.Features.Player.List.Where(x => !x.IsNPC).ToList();
        foreach (var player in PlayerList)
        {
            if (!player.DoNotTrack)
            {
                if (PlayData.PlayData.playerDataDict.ContainsKey(player.UserId))
                {
                    PlayData.PlayData.playerDataDict[player.UserId].LastPlayed = DateTime.Now;
                    ShowResult(player);
                    Log.Info($"{player.Nickname}にResultを表示しました。");
                }
                else
                {
                    Log.Warn($"{player.UserId} は playerDataDict に存在しません。Result の表示をスキップしました。");
                }
            }
            else
            {
                Log.Info($"{player.Nickname}はDoNotTrackが有効なので表示しませんでした。");
            }
        }
    }

    public void ShowResult(Exiled.API.Features.Player player)
    {
        if (config.endboradcast)
        {
            if (playerDataDict.ContainsKey(player.UserId) && !player.IsScp)
            {
                var playerData = playerDataDict[player.UserId];
                if (PlayerDataDamageDict.ContainsKey(player.UserId))
                {
                    player.ShowHint($"<size=80%><align=center><voffset=-26em><color=red>キル数</color>: {playerData.Kill}　<color=red>SCP</color>に与えた<color=#00bfff>ダメージ</color>: {PlayerDataDamageDict[player.UserId]}　<color=yellow>デス数</color>: {playerData.Death}</voffset></align></size>", 10f);
                }
                else
                {
                    player.ShowHint($"<size=80%><align=center><voffset=-26em><color=red>キル数</color>: {playerData.Kill}　<color=red>SCP</color>に与えた<color=#00bfff>ダメージ</color>: なし　<color=yellow>デス数</color>: {playerData.Death}</voffset></align></size>", 10f);
                }

            }
            else if (playerDataDict.ContainsKey(player.UserId) && player.IsScp)
            {
                var playerData = playerDataDict[player.UserId];
                player.ShowHint($"<size=80%><align=center><voffset=-26em><color=red>キル数</color>: {playerData.Kill}　<color=yellow>デス数</color>: {playerData.Death}</voffset></align></size>", 10f);
            }
            else
            {
                Exiled.API.Features.Log.Info($"{player.Nickname}のプレイヤーデータが見つかりません");
            }
        }
    }

    public void OnEndingRound(EndingRoundEventArgs ev)
    {
        bool IsAliveSerpentHands = Exiled.API.Features.Player.List.Any(x => x.IsTutorial && PlayerExtension.IsCustomRole(x));
        bool IsAliveHumans = Exiled.API.Features.Player.List.Any(x => x.IsHuman && !x.IsTutorial && !x.IsNPC);
        bool IsAliveSCPs = Exiled.API.Features.Player.List.Any(x => x.IsScp);
        bool IsAliveCustomSCPs = Exiled.API.Features.Player.List.Any(x => (x.IsScp || x.IsTutorial) && x.IsCustomRole());

        if (IsAliveSerpentHands || IsAliveCustomSCPs)
        {
            if (IsAliveHumans)
            {
                ev.IsAllowed = false;
            }
            else
            {
                if (IsAliveSCPs || IsAliveCustomSCPs)
                    ev.LeadingTeam = LeadingTeam.Anomalies;
                else
                    ev.LeadingTeam = LeadingTeam.Draw;

                ev.IsAllowed = true;
            }
        }

        if (CurrentEventID == 7 && Site02.Component.Component.EscapedSCPs > 0)
        {
            ev.LeadingTeam = LeadingTeam.Anomalies;
            ev.IsAllowed = true;
        }
    }

    public void OnRestarting()
    {
        VarReset();
        NpcUtils.FakePlayers.Clear();
        Component.Component.DisablerForEv = false;
        EventHandler.ToggledPlayers.Clear();
        Timing.CallDelayed(0.01f, Info.Info.Reset);
        PlayData.PlayData.ResetDicts();
        CampTimer.ClearCampTimer();
        EventHandler.RunningCoroutines.Clear();
    }
    public void OnRespawning(RespawningTeamEventArgs ev)
    {
        foreach(var player in ev.Players)
        {
            if (PlayData.PlayData.cantjoinAgainList.Contains(player.UserId) && config.CantJoinAgainWork == 2)
            {
                ev.Players.Remove(player);
                player.Broadcast(3, "あなたはこのラウンド中に不適切なタイミングで切断したため、\n次のウェーブまでリスポーンできません。");
                PlayData.PlayData.cantjoinAgainList.Remove(player.UserId);
            }
        }
    }

    public static void ShowVar(Exiled.API.Features.Player player)
    {
        API.RoundTimer.Coroutine = Timing.RunCoroutine(VarInfo.DisplayRoundTime(player));
    }
}