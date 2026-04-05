using System;
using System.Collections.Generic;
using Exiled.API.Features;
using PlayerRoles;
using Site02.Extensions;
using YamlDotNet.Core.Tokens;

namespace Site02.EventHandlers.ActiveSkills
{
    public class PlayerSkillState
    {
        public DateTime AltSkillCooldown { get; set; } = DateTime.MinValue;
        public DateTime ShiftSkillCooldown { get; set; } = DateTime.MinValue;
        public DateTime CSkillCooldown { get; set; } = DateTime.MinValue;

        public bool CanUseAlt { get; set; } = true;
        public bool CanUseShift { get; set; } = true;
        public bool CanUseC { get; set; } = true;

        public string AltSkillHint { get; set; } = string.Empty;
        public string ShiftSkillHint { get; set; } = string.Empty;
        public string CSkillHint { get; set; } = string.Empty;

        public string AltSkillStatus { get; set; } = string.Empty;
        public string ShiftSkillStatus { get; set; } = string.Empty;
        public string CSkillStatus { get; set; } = string.Empty;

        public string AltSkillName { get; set; } = string.Empty;
        public string ShiftSkillName { get; set; } = string.Empty;
        public string CSkillName { get; set; } = string.Empty;
    }

    public class SkillsManager
    {
        public static readonly Dictionary<Player, PlayerSkillState> PlayerSkills = new();

        private static Config config = Plugin.Instance.Config;
        private static int Key;
        private static Player Activator;
        public static void Check(Exiled.API.Features.Player player, int key = 0)
        {
            Key = key;
            Activator = player;

            if (Activator == null)
                return;

            if (!player.IsCustomRole() || player.CustomInfo.Contains("SCP-939"))
            {
                if (Key == 0)
                    ALT();
                else if (Key == 1)
                    C();
                else if (Key == 2)
                    Shift();
            }
        }
        public static void ALT()
        {
            if (Activator.Role.Type == RoleTypeId.Scp106 && config._106_alt_skill)
                ActiveSkills.ALT.Active106ALT.Activate(Activator);
            else if (Activator.Role.Type == RoleTypeId.Scp173 && config._173_alt_skill)
                ActiveSkills.ALT.Active173ALT.Activate(Activator);
            else if (Activator.Role.Type == RoleTypeId.Scp939 && config._939_alt_skill || (Activator.Role.Type == RoleTypeId.Scp049 && (config._049_alt_skill)) || Activator.Role.Type == RoleTypeId.Scp3114)
                ActiveSkills.ALT.ActivePromityChatALT.Activate(Activator);
        }

        public static void C()
        {
            if (Activator.Role.Type == RoleTypeId.Scp106 && config._106_c_skill)
                ActiveSkills.C.Active106C.Activate(Activator);
            else if (Activator.Role.Type == RoleTypeId.Scp173 && config._173_c_skill)
                ActiveSkills.C.Active173C.Activate(Activator);
        }
        public static void Shift()
        {
            if (Activator.Role.Type == RoleTypeId.Scp0492 && (config._0492_shift_skill))
                ActiveSkills.Shift.Active0492Shift.Activate(Activator);
        }

        public static void CantUseSkillForBeginningOfTheRound(Player player)
        {
            ActiveSkills.C.Active173C.CoolDown((config._173_c_skill_ct_for_starting_round), player);
        }
        public static PlayerSkillState Get(Player player)
        {
            if (!PlayerSkills.TryGetValue(player, out var state))
            {
                state = new PlayerSkillState();
                PlayerSkills[player] = state;
            }
            return state;
        }

        public static void Reset(Player player)
        {
            var roleType = player.Role.Type;
            PlayerSkills[player] = new PlayerSkillState();
            if (roleType == RoleTypeId.Scp0492)
            {
                ActiveSkills.Shift.Active0492Shift.SetSkillStatus(player);
            }
            else if (roleType == RoleTypeId.Scp106)
            {
                ActiveSkills.ALT.Active106ALT.SetSkillStatus(player);
                ActiveSkills.C.Active106C.SetSkillStatus(player);
            }
            else if (roleType == RoleTypeId.Scp173)
            {
                ActiveSkills.ALT.Active173ALT.SetSkillStatus(player);
                ActiveSkills.C.Active173C.SetSkillStatus(player);
            }
            else if (EventHandler.AllowedRoles.Contains(roleType))
            {
                ActiveSkills.ALT.ActivePromityChatALT.SetSkillStatus(player);
            }
        }

        public static void ResetAll()
        {
            PlayerSkills.Clear();
        }

        public static void Remove(Player player)
        {
            PlayerSkills.Remove(player);
        }

        public static bool TryGet(Player player, out PlayerSkillState state)
        {
            return PlayerSkills.TryGetValue(player, out state);
        }

        public static void UpdateAltCooldown(Player player, float seconds)
        {
            var state = Get(player);
            state.AltSkillCooldown = DateTime.Now + TimeSpan.FromSeconds(seconds);
            state.CanUseAlt = false;
        }

        public static void UpdateShiftCooldown(Player player, float seconds)
        {
            var state = Get(player);
            state.ShiftSkillCooldown = DateTime.Now + TimeSpan.FromSeconds(seconds);
            state.CanUseShift = false;
        }

        public static void UpdateCCooldown(Player player, float seconds)
        {
            var state = Get(player);
            state.CSkillCooldown = DateTime.Now + TimeSpan.FromSeconds(seconds);
            state.CanUseC = false;
        }

        public static bool IsAltReady(Player player)
        {
            var state = Get(player);
            if (!state.CanUseAlt && DateTime.Now >= state.AltSkillCooldown)
                state.CanUseAlt = true;
            return state.CanUseAlt;
        }

        public static bool IsShiftReady(Player player)
        {
            var state = Get(player);
            
            if (!state.CanUseShift && DateTime.Now >= state.ShiftSkillCooldown)
                state.CanUseShift = true;

            return state.CanUseShift;
        }

        public static bool IsCReady(Player player)
        {
            var state = Get(player);
            if (!state.CanUseC && DateTime.Now >= state.CSkillCooldown)
                state.CanUseC = true;
            return state.CanUseC;
        }

        public static void UpdateSkillHintAlt(Player player)
        {
            var state = Get(player);
            state.AltSkillStatus = state.CanUseAlt ? "Ready!" :
                $"CT {Math.Round((state.AltSkillCooldown - DateTime.Now).TotalSeconds)}s";
            state.AltSkillHint = $"Active[ALT]: {state.AltSkillName} | {state.AltSkillStatus} |";
        }

        public static void UpdateSkillHintShift(Player player)
        {
            var state = Get(player);
            state.ShiftSkillStatus = state.CanUseShift ? "Ready!" :
                $"CT {Math.Round((state.ShiftSkillCooldown - DateTime.Now).TotalSeconds)}s";
            state.ShiftSkillHint = $"Active[SHIFT]: {state.ShiftSkillName} | {state.ShiftSkillStatus} |";
        }

        public static void UpdateSkillHintC(Player player)
        {
            var state = Get(player);
            state.CSkillStatus = state.CanUseC ? "Ready!" :
                $"CT {Math.Round((state.CSkillCooldown - DateTime.Now).TotalSeconds)}s";
            state.CSkillHint = $"Active[C]: {state.CSkillName} | {state.CSkillStatus} |";
        }
    }
}
