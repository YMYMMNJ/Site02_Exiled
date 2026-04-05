using System.Collections.Generic;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using Site02.API;
using Site02.Extensions;
using Player = Exiled.API.Features.Player;

namespace Site02.Info
{
    public interface IExInfoForCustomRole
    {
        public IReadOnlyList<uint> TargetCustomRoleIDs { get; }
        public void ReloadInfo(Player target);
    }
    public interface IExInfo
    {
        public RoleTypeId TargetRoleType { get; }
        public Exiled.API.Enums.Side TargetRoleSide { get; }
        public void ReloadInfo(Player target);
    }

    internal static class InfoAPI
    {
        internal static void ReloadCustomRoleInfo(Player target)
        {   
            foreach (var item in ExInfo.CustomRoleInfoList)
            {
                if (item != null && item.TargetCustomRoleIDs.Count != 0)
                {
                    foreach (var id in item.TargetCustomRoleIDs)
                    {
                        if (CustomRole.Get(id).TrackedPlayers.Contains(target) && !RoundTimer.WhitelistPlayers.Contains(target))
                        {
                            item.ReloadInfo(target);
                            ExInfo.ShowExInfo(target);
                        }
                    }
                }
            }
        }
        internal static void ReloadInfo(Player target)
        {
            foreach (var item in ExInfo.InfoList.Where(x => x.TargetRoleType == target.Role.Type || (target.Role.Side == x.TargetRoleSide && x.TargetRoleSide != Exiled.API.Enums.Side.None)))
            {
                if (item != null)
                {
                    item.ReloadInfo(target);
                    ExInfo.ShowExInfo(target);
                }
            }
        }
        internal static bool IsShouldShow(Player target)
        {
            return Info.BaseHint.ContainsKey(target) && Check(target) && !RoundTimer.WhitelistPlayers.Contains(target);
        }
        internal static bool Check(Player target)
        {
            if (!Site02.Plugin.Instance.Config.AllowShowExInfoRole.Contains(target.Role.Type) &&
                !Site02.Plugin.Instance.Config.AllowShowExInfoSide.Contains(target.Role.Side))
                return false;
            
            foreach (var item in ExInfo.CustomRoleInfoList)
            {
                if (item?.TargetCustomRoleIDs?.Count > 0)
                {
                    foreach (var id in item.TargetCustomRoleIDs)
                    {
                        if (CustomRole.Get(id).TrackedPlayers.Contains(target) ||
                            string.IsNullOrEmpty(target.CustomInfo))
                            return true;
                    }
                }
            }
            
            foreach (var ex in ExInfo.InfoList.Where(x =>
                target.Role.Type == x.TargetRoleType ||
                (x.TargetRoleSide != Side.None && target.Role.Side == x.TargetRoleSide)))
            {
                if (ex != null && !target.IsCustomRole())
                {
                    return true;
                }
            }

            return false;
        }

    }
}
