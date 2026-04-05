using System.Collections.Generic;
using System.Linq;
using System.Text;
using MEC;
using PlayerRoles;
using static Site02.Component.Component;
using Player = Exiled.API.Features.Player;
using Round = Exiled.API.Features.Round;
using static Site02.RandomEvents.RandomEventChance;
using static Site02.ServerHandler;
using Exiled.API.Features.Roles;
using static Site02.Info.Info;
using Site02.PlayerStatus;
using Exiled.CustomRoles.API.Features;
using Exiled.CustomRoles;
using Respawning;
using System;
using Exiled.API.Features;
using Site02.Extensions;

namespace Site02.Info
{
    public class RespawnTimer
    {
        static string WarheadStatus = "";
        static string ContStatus = "";
        public static string ExInfo = $"";
        public static void ShowTimer() 
        {
            ExInfo = $"";
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(Timer()));
        }

        static float mainvar = 14.5f;
        static float subemvar = mainvar - 10.5f;
        static float rolemvar = subemvar + 2;

        public static IEnumerator<float> Timer()
        {
            while (Round.InProgress)
            {
                foreach (Player ghost in Player.List.Where(x => (x.Role.Type == RoleTypeId.Spectator || x.Role.Type == RoleTypeId.Overwatch) && !API.RoundTimer.WhitelistPlayers.Contains(x)))
                {
                    SetWarheadStatus();
                    SetBreachCheck();

                    //16.5em
                    
                    string BaseHint = $"<line-height=95%><voffset={mainvar}em><align=right>" +
                                    $"経過時間/LOG-A71\n{API.RoundTimer.FormatTime(Round.ElapsedTime)}\n" +
                                    // $"<color=#d68b22>部隊到着まで</color>\n{Exiled.API.Features.Round}分 {Respawn.TimeUntilSpawnWave.Seconds}秒\n" +
                                    // $"<color=#ffee00>サイト制圧率</color>\n" +
                                    // $"[<color=#0096FF>{(int)PluginAPI.Core.Respawn.NtfTickets}</color>% / <color=#008F1c>{(int)PluginAPI.Core.Respawn.ChaosTickets}</color>%]\n" +
                                    $"</voffset></align>" +
                                    
                                    
                                    $"<voffset=6em><align=right><size=60%>" +
                                    $"生命維持システム: オンライン <color=green>●</color>\n" +
                                    $"災害対応システム: オフライン <color=red>●</color>\n" +
                                    $"電力システム: 応答なし <color=orange>●</color>\n" +
                                    $"警備システム: 応答なし <color=orange>●</color>\n" +
                                    $"SCiP収容状況: {ContStatus}\n" +
                                    $"核弾頭ステータス: {WarheadStatus}\n" +
                                    $"</voffset></align></size>" +
                                    

                                    $"<voffset={subemvar}em><align=left>進行中のイベント:\n" +
                                    $"<color=#b02323>{EvName}</color>\n" +
                                    $"脱出したDクラス/研究員: <b><color=#ff8e00>{EscapedClassDs}</color> / <color=#FFFF7C>{EscapedScientists}</color></b>\n" +
                                    $"</voffset></align>";

                    string RoleInfo = $"";
                    string SpectPlyStatusEffect = $"";

                    var spectatorRole = ghost.Role as SpectatorRole;
                    Player currentspectating = spectatorRole?.SpectatedPlayer;

                    if (currentspectating == null)
                    {
                        goto show;
                    }
                    else if (!PlayerExtension.IsCustomRole(currentspectating))
                    {
                        if (currentspectating.Role.Type == RoleTypeId.Scp106)
                        {
                            RoleInfo = $"<voffset={rolemvar}em><align=right>" +
                                   $"<b><color={currentspectating.Role.Color.ToHex()}>{currentspectating.Role.Name}</b></color> :ロール\n" +
                                   $"<b><color={currentspectating.Role.Color.ToHex()}>{RecontTimers.GetRemainTime()}</b></color> :再収容まで\n" +
                                   $"</align>";
                        }
                        else if (currentspectating.Role.Type == RoleTypeId.Scp049 && CalmnessLevel.Calmness.ContainsKey(currentspectating) && CurrentEventID == 7)
                        {
                            RoleInfo = $"<voffset={rolemvar}em><align=right>" +
                                   $"<b><color={currentspectating.Role.Color.ToHex()}>{currentspectating.Role.Name}</b></color> :ロール\n" +
                                   $"<b><color=#C000FF>{Math.Min(100, (int)CalmnessLevel.Calmness[currentspectating])}</b></color>% :沈静度\n" +
                                   $"</align>";
                        }
                        else
                        {
                            RoleInfo = $"<voffset={rolemvar}em><align=right>" +
                                   $"<b><color={currentspectating.Role.Color.ToHex()}>{currentspectating.Role.Name}</b></color> :ロール\n" +
                                   $"</align>";
                        }

                    }
                    else
                    {
                        if (CustomRole.Get(19).Check(currentspectating))
                        {
                            RoleInfo = $"<voffset={rolemvar + 2}em><align=right>" +
                                       $"<b><color={currentspectating.Role.Color.ToHex()}>{currentspectating.CustomInfo}</b></color> :ロール\n" +
                                       $"<b><color={currentspectating.Role.Color.ToHex()}>{CustomRoles.Roles.SCP457.CurLv}</b></color> :進化レベル\n" +
                                       $"<b><color={currentspectating.Role.Color.ToHex()}>{(int)CustomRoles.Roles.SCP457.NeedExpPercent}</b> %</color> :進化エネルギー" +
                                       $"</align>";
                        }
                        else
                        {
                            RoleInfo = $"<voffset={rolemvar}em><align=right>" +
                                       $"<b><color={currentspectating.Role.Color.ToHex()}>{currentspectating.CustomInfo}</b></color> :ロール" +
                                       $"</align>";
                        }
                        RoleInfo = RoleInfo.Replace($"{currentspectating.Nickname}\n", string.Empty);

                    }

                    if (EffectUI.ContainsKey(currentspectating))
                    {
                        if (Info.EffectUI[currentspectating].Count(c => c == '\n') > 1)
                        {
                            SpectPlyStatusEffect = Info.EffectUI[currentspectating].Replace("\n", "/");
                        }
                        else
                        {
                            SpectPlyStatusEffect = Info.EffectUI[currentspectating].Replace("\n", " ");
                        }

                        RoleInfo += $"\n\n<size=70%>{SpectPlyStatusEffect}</size>\n";
                    }
                show:
                    if (ghost.SessionVariables.TryGetValue("ShowRespawnTimer", out var showHints) && !(bool)showHints)
                    {

                    }
                    else
                    {
                        ghost.ShowHint($"{BaseHint}\n" +
                                    $"{RoleInfo}\n" +
                                    $"{ExInfo}", 2);

                    }
                }

                yield return Timing.WaitForSeconds(1);
            }
        }
        public static void SetWarheadStatus()
        {
            if (Warhead.Status == Exiled.API.Enums.WarheadStatus.NotArmed)
                WarheadStatus = "安全装置 作動中 <color=green>●</color>";
            else if (Warhead.Status == Exiled.API.Enums.WarheadStatus.Armed)
                WarheadStatus = "安全装置 停止中 <color=orange>●</color>";
            else if (Warhead.Status == Exiled.API.Enums.WarheadStatus.InProgress)
                WarheadStatus = "直ちに避難 <color=red>●</color>";
            else if (Warhead.Status == Exiled.API.Enums.WarheadStatus.Detonated)
                WarheadStatus = "起動済み <color=#737373>●</color>";
        }
        public static void SetBreachCheck()
        {
            var SCPs = Player.List.Where(x => x.IsScp || x.IsCustomSCPRole());
            int SCPsAmount = SCPs.Count();

            if (SCPsAmount > 0)
                ContStatus = "違反 <color=red>●</color>";
            else if (SCPsAmount == 0)
                ContStatus = "安全 <color=green>●</color>";
        }
    }
}
