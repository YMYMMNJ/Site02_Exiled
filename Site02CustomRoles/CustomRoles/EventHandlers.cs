namespace CustomRoles;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CustomPlayerEffects;
using CustomRoles.API;
using CustomRoles.Roles;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp049;
using Exiled.Events.EventArgs.Scp079;
using Exiled.Events.EventArgs.Server;
using InventorySystem.Items.Usables;
using MEC;
using PlayerRoles;
using Site02.Extensions;

public class EventHandlers
{
    private readonly Plugin plugin;
    private CustomRoles.Configs.Config config = Plugin.Singleton.Config;
    public static List<CoroutineHandle> RunningCoroutins = new();
    public EventHandlers(Plugin plugin)
    {
        this.plugin = plugin;
    }
    public void OnRoundStarted()
    {
        RunningCoroutins.Add(Timing.RunCoroutine(SCP008Debuff()));

        if (Player.List.Count == 1)
            return;

        Log.Info("抽選開始");
        if (!config.SpawnCR)
        {
            Log.Info("カスタムロールはスポーンしません。");
            return;
        }

        var classDRoles = new List<ICustomRole>();
        var scientistRoles = new List<ICustomRole>();
        var guardRoles = new List<ICustomRole>();
        var scpRoles = new List<ICustomRole>();

        foreach (var kvp in plugin.Roles)
        {
            var team = kvp.Key;
            var roles = kvp.Value;

            Log.Debug($"Setting enumerator for {team} - {roles.Count}");
            switch (team)
            {
                case StartTeam.ClassD:
                    if (!config.SpawnCRClassd)
                    {
                        Log.Info("カスタムDクラスはスポーンしません。");
                        break;
                    }
                    foreach (var role in roles)
                        if (role.Chance >= UnityEngine.Random.Range(1, 101))
                            classDRoles.Add(role);
                    break;

                case StartTeam.Scientist:
                    if (!config.SpawnCRScientist)
                    {
                        Log.Info("カスタム研究員はスポーンしません。");
                        break;
                    }
                    foreach (var role in roles)
                        if (role.Chance >= UnityEngine.Random.Range(1, 101))
                            scientistRoles.Add(role);
                    break;

                case StartTeam.Guard:
                    if (!config.SpawnCRGuard)
                    {
                        Log.Info("カスタム警備員はスポーンしません。");
                        break;
                    }
                    foreach (var role in roles)
                        if (role.Chance >= UnityEngine.Random.Range(1, 101))
                            guardRoles.Add(role);
                    break;

                case StartTeam.Scp:
                    if (!config.SpawnCRScp)
                    {
                        Log.Info("カスタムSCPはスポーンしません。");
                        break;
                    }

                    int scpsCount = Player.List.Count(x => x.IsScp || x.IsCustomSCPRole());
                    Log.Info(scpsCount);

                    if (scpsCount < config.NumberOfscpsRequiredToSpawnCSCP)
                    {
                        Log.Info("人数が足りないため、カスタムSCPはスポーンしません。");
                        break;
                    }

                    foreach (var role in roles)
                    {
                        int RoleChance = role.Chance;
                        if (RoleChance != 0)
                        {
                            int chance = UnityEngine.Random.Range(1, 101);
                            if (role.Chance >= chance)
                                scpRoles.Add(role);

                            Log.Info($"{role.Chance}|{chance}");
                        }
                    }
                    break;
            }
        }

        var classDEnumerator = classDRoles.OrderBy(_ => Guid.NewGuid()).ToList().GetEnumerator();
        var scientistEnumerator = scientistRoles.OrderBy(_ => Guid.NewGuid()).ToList().GetEnumerator();
        var guardEnumerator = guardRoles.OrderBy(_ => Guid.NewGuid()).ToList().GetEnumerator();
        var scpEnumerator = scpRoles.OrderBy(_ => Guid.NewGuid()).ToList().GetEnumerator();

        foreach (var player in Player.List)
        {
            if (!CustomRoles.API.API.ExemptPlayers.TryGetValue(player, out var exemptionType)
                || !exemptionType.HasFlag(ExemptionType.RoundStart))
            {
                Log.Debug($"Trying to give {player.Nickname} a role | {player.Role.Type}");
                CustomRole role = null;

                switch (player.Role.Type)
                {
                    case RoleTypeId.ClassD:
                        role = Methods.GetCustomRole(ref classDEnumerator);
                        break;
                    case RoleTypeId.Scientist:
                        role = Methods.GetCustomRole(ref scientistEnumerator);
                        break;
                    case RoleTypeId.FacilityGuard:
                        role = Methods.GetCustomRole(ref guardEnumerator);
                        break;
                    default:
                        if (player.Role.Side == Side.Scp)
                            role = Methods.GetCustomRole(ref scpEnumerator);
                        break;
                }

                Timing.CallDelayed(0.1f, () => role?.AddRole(player));
            }
        }

        classDRoles.Clear();
        scientistRoles.Clear();
        guardRoles.Clear();
        scpRoles.Clear();

        classDEnumerator.Dispose();
        scientistEnumerator.Dispose();
        guardEnumerator.Dispose();
        scpEnumerator.Dispose();
    }

    IEnumerator<float> SCP008Debuff()
    {
        while (Round.InProgress)
        {
            if (CustomRole.TryGet(2, out var scp008) && CustomRole.TryGet(3, out var scp008Alpha))
            {
                foreach (Player player in scp008.TrackedPlayers)
                {
                    if (player.GetEffectIntensity<Slowness>() < SCP008.slownessInt)
                    {
                        player.EnableEffect<Slowness>(SCP008.slownessInt, 0);
                    }
                }

                foreach (Player player in scp008Alpha.TrackedPlayers)
                {
                    if (player.GetEffectIntensity<Slowness>() < SCP008Alpha.slownessInt)
                    {
                        player.EnableEffect<Slowness>(SCP008Alpha.slownessInt, 0);
                    }
                }
            }

            yield return Timing.WaitForSeconds(3);
        }
    }
    public void OnRespawningTeam(RespawningTeamEventArgs ev)
    {
        Log.Info("抽選開始");
        if (!config.SpawnCR)
        {
            Log.Info("カスタムロールはスポーンしません。");
            return;
        }

        if (ev.Players.Count == 0)
        {
            Log.Warn(string.Format("{0}: The respawn list is empty ?!? -- {1} / {2}", (object)nameof(OnRespawningTeam), (object)ev.NextKnownTeam, (object)ev.MaximumRespawnAmount));
            foreach (Exiled.API.Features.Player player in Exiled.API.Features.Player.Get((RoleTypeId)2))
                ev.Players.Add(player);
            ev.MaximumRespawnAmount = ev.Players.Count;
        }

        if (ev.NextKnownTeam == Faction.FoundationStaff)
        {
            if (!config.SpawnCRNtf)
            {
                Log.Info("カスタムNTFはスポーンしません。");
                return;
            }
            SpawnNTF(ev.Players);
        }
        else
        {
            if (!config.SpawnCRCi)
            {
                Log.Info("カスタムCIはスポーンしません。");
                return;
            }
            SpawnCI(ev.Players);
        }
    }

    public void SpawnNTF(List<Player> players)
    {
        {
            List<ICustomRole> source1 = new List<ICustomRole>();
            List<ICustomRole>.Enumerator enumerator1 = new List<ICustomRole>.Enumerator();
            foreach (KeyValuePair<StartTeam, List<ICustomRole>> role in this.plugin.Roles)
            {
                switch (role.Key)
                {
                    case StartTeam.Ntf:
                        using (List<ICustomRole>.Enumerator enumerator5 = role.Value.GetEnumerator())
                        {
                            while (enumerator5.MoveNext())
                            {
                                ICustomRole current = enumerator5.Current;
                                if (current.Chance >= UnityEngine.Random.Range(1, 101))
                                    source1.Add(current);
                            }

                            break;
                        }
                }

                enumerator1 = source1.OrderBy<ICustomRole, Guid>((Func<ICustomRole, Guid>)(a => Guid.NewGuid())).ToList<ICustomRole>().GetEnumerator();
            }

            foreach (Exiled.API.Features.Player player in (IEnumerable)players)
            {
                ExemptionType exemptionType;
                if (!CustomRoles.API.API.ExemptPlayers.TryGetValue(player, out exemptionType) || !exemptionType.HasFlag((Enum)ExemptionType.RoundStart))
                {
                    Log.Debug(string.Format("Trying to give {0} a role | {1}", (object)player.Nickname, (object)player.Role.Type));
                    CustomRole role = (CustomRole)null;
                    RoleTypeId type = player.Role.Type;

                    role = Methods.GetCustomRole(ref enumerator1);
                    role?.AddRole(player);
                }
            }

            enumerator1.Dispose();
        }
    }
    public void SpawnCI(List<Player> players)
    {
        {
            List<ICustomRole> source1 = new List<ICustomRole>();
            List<ICustomRole>.Enumerator enumerator1 = new List<ICustomRole>.Enumerator();
            foreach (KeyValuePair<StartTeam, List<ICustomRole>> role in this.plugin.Roles)
            {
                switch (role.Key)
                {
                    case StartTeam.Chaos:
                        using (List<ICustomRole>.Enumerator enumerator5 = role.Value.GetEnumerator())
                        {
                            while (enumerator5.MoveNext())
                            {
                                ICustomRole current = enumerator5.Current;
                                if (current.Chance >= UnityEngine.Random.Range(1, 101))
                                    source1.Add(current);
                            }
                            break;
                        }
                }
                enumerator1 = source1.OrderBy<ICustomRole, Guid>((Func<ICustomRole, Guid>)(a => Guid.NewGuid())).ToList<ICustomRole>().GetEnumerator();
            }
            foreach (Exiled.API.Features.Player player in players)
            {
                ExemptionType exemptionType;
                if (!CustomRoles.API.API.ExemptPlayers.TryGetValue(player, out exemptionType) || !exemptionType.HasFlag((Enum)ExemptionType.RoundStart))
                {
                    Log.Debug(string.Format("Trying to give {0} a role | {1}", (object)player.Nickname, (object)player.Role.Type));
                    CustomRole role = (CustomRole)null;
                    RoleTypeId type = player.Role.Type;

                    role = Methods.GetCustomRole(ref enumerator1);
                    role?.AddRole(player);
                }
            }

            enumerator1.Dispose();
        }
    }

    public void OnReloadedConfigs()
    {
        plugin.Config.LoadConfigs();
    }

    public void FinishingRecall(FinishingRecallEventArgs ev)
    {
        Log.Debug($"{nameof(FinishingRecall)}: Selecting random zombie role.");
        if (plugin.Roles.ContainsKey(StartTeam.Scp) && ev.Target is not null)
        {
            if (API.API.ExemptPlayers.TryGetValue(ev.Target, out ExemptionType type) && type.HasFlag(ExemptionType.Revive))
                return;

            Log.Debug($"{nameof(FinishingRecall)}: List count {plugin.Roles[StartTeam.Scp].Count}");
            List<ICustomRole>.Enumerator roles = plugin.Roles[StartTeam.Scp].GetEnumerator();
            CustomRole? role = Methods.GetCustomRole(ref roles, false, true);

            Log.Debug($"Got custom role {role?.Name}");
            if (ev.Target.GetCustomRoles().Count == 0)
                role?.AddRole(ev.Target);
            roles.Dispose();
        }
    }


    public void OnSpawningRagdoll(SpawningRagdollEventArgs ev)
    {
        if (!plugin.StopRagdollList.Contains(ev.Player))
            return;

        Log.Warn($"Stopped doll for {ev.Player.Nickname}");
        ev.IsAllowed = false;
        plugin.StopRagdollList.Remove(ev.Player);
    }
    public void OnRecontaining079(RecontainingEventArgs ev)
    {

    }
    public void OnDied(DiedEventArgs ev)
    {
        if (ev.Attacker == null)
            return;

        if (!ev.Player.IsNPC && ev.Player.IsCustomSCPRole())
        {
            if (ev.Attacker.Role.Side == Side.Mtf)
            {
                Respawn.GrantInfluence(Faction.FoundationStaff, 15);
            }
            else
            {
                Respawn.GrantInfluence(Faction.FoundationEnemy, 15);
            }
        }
    }
    public void StartKillSCP079()
    {
        Timing.RunCoroutine(KillSCP079Coroutine());
    }
    private IEnumerator<float> KillSCP079Coroutine()
    {
        while(Round.InProgress)
        {

            yield return Timing.WaitForSeconds(1);
        }
    }
}