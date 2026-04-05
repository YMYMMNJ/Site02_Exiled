namespace CustomRoles;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CustomRoles.API;

using Exiled.API.Features;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.Handlers;
using PlayerRoles;

using Config = Configs.Config;
using CustomRole = Exiled.CustomRoles.API.Features.CustomRole;
using Player = Exiled.API.Features.Player;
using PlayerEvents = Exiled.Events.Handlers.Player;
using Scp049Events = Exiled.Events.Handlers.Scp049;
using ServerEvents = Exiled.Events.Handlers.Server;

public class Plugin : Plugin<Config>
{
    public static Plugin Singleton { get; private set; } = null!;

    public Dictionary<StartTeam, List<ICustomRole>> Roles { get; } = new();

    public List<Player> StopRagdollList { get; } = new();

    public override string Author { get; } = "Galaxy119";

    public override string Name { get; } = "CustomRoles";

    public override string Prefix { get; } = "CustomRoles";

    public override Version RequiredExiledVersion { get; } = new(8, 0, 0);

    public Methods Methods { get; private set; } = null!;

    public EventHandlers EventHandlers { get; private set; } = null!;
    public override void OnEnabled()
    {
        Singleton = this;
        EventHandlers = new EventHandlers(this);
        Methods = new Methods(this);

        Config.LoadConfigs();

        Config.RoleConfigs.SCP914A.Register();
        Config.RoleConfigs.SCP914B.Register();
        Config.RoleConfigs.SCP008.Register();
        Config.RoleConfigs.SCP008Alpha.Register();
        Config.RoleConfigs.Intruder.Register();
        Config.RoleConfigs.ChiefResearcher.Register();
        Config.RoleConfigs.Gambler.Register();
        Config.RoleConfigs.Raider.Register();
        Config.RoleConfigs.NTFScientist.Register();
        Config.RoleConfigs.NTFScout.Register();
        Config.RoleConfigs.NTFWatchdog.Register();
        Config.RoleConfigs.Assassin.Register();
        Config.RoleConfigs.SCP966.Register();
        Config.RoleConfigs.Escapist.Register();
        Config.RoleConfigs.FieldAgent.Register();
        Config.RoleConfigs.SerpentHand.Register();
        Config.RoleConfigs.Chicken.Register();
        Config.RoleConfigs.Stubborn.Register();
        Config.RoleConfigs.Keeper.Register();
        Config.RoleConfigs.SCP457.Register();
        Config.RoleConfigs.Engineer.Register();
        Config.RoleConfigs.Cadet.Register();
        Config.RoleConfigs.NTFMedic.Register();
        Config.RoleConfigs.Outlaw.Register();
        Config.RoleConfigs.AmmoTank.Register();
        Config.RoleConfigs.Hawk.Register();
        Config.RoleConfigs.NTFStriker.Register();
        Config.RoleConfigs.NTFCaptain.Register();
        Config.RoleConfigs.SCP93953.Register();
        Config.RoleConfigs.SCP93989.Register();
        Config.RoleConfigs.Biter.Register();
        Config.RoleConfigs.Guardroid18.Register();
        Config.RoleConfigs.Guardroid17.Register();
        Config.RoleConfigs.SCP035.Register();


        Config.RoleConfigs.AbilityTest.Register();

        foreach (CustomRole role in CustomRole.Registered)
        {
            if (role.CustomAbilities is not null)
            {
                foreach (CustomAbility ability in role.CustomAbilities)
                {
                    ability.Register();
                }
            }

            if (role is ICustomRole custom)
            {
                Log.Debug($"Adding {role.Name} to dictionary..");
                StartTeam team;
                if (custom.StartTeam.HasFlag(StartTeam.Chaos))
                    team = StartTeam.Chaos;
                else if (custom.StartTeam.HasFlag(StartTeam.Guard))
                    team = StartTeam.Guard;
                else if (custom.StartTeam.HasFlag(StartTeam.Ntf))
                    team = StartTeam.Ntf;
                else if (custom.StartTeam.HasFlag(StartTeam.Scientist))
                    team = StartTeam.Scientist;
                else if (custom.StartTeam.HasFlag(StartTeam.ClassD))
                    team = StartTeam.ClassD;
                else if (custom.StartTeam.HasFlag(StartTeam.Scp))
                    team = StartTeam.Scp;
                else
                    team = StartTeam.Other;

                if (!Roles.ContainsKey(team))
                    Roles.Add(team, new());

                for (int i = 0; i < role.SpawnProperties.Limit; i++)
                    Roles[team].Add(custom);
                Log.Debug($"Roles {team} now has {Roles[team].Count} elements.");
            }
        }

        ServerEvents.RoundStarted += EventHandlers.OnRoundStarted;
        ServerEvents.RespawningTeam += EventHandlers.OnRespawningTeam;
        ServerEvents.ReloadedConfigs += EventHandlers.OnReloadedConfigs;
        Scp049Events.FinishingRecall += EventHandlers.FinishingRecall;
        PlayerEvents.SpawningRagdoll += EventHandlers.OnSpawningRagdoll;
        Scp079.Recontaining += EventHandlers.OnRecontaining079;

        PlayerEvents.Died += EventHandlers.OnDied;

        base.OnEnabled();
    }

    public override void OnDisabled()
    {
        CustomRole.UnregisterRoles();

        ServerEvents.RoundStarted -= EventHandlers.OnRoundStarted;
        ServerEvents.RespawningTeam -= EventHandlers.OnRespawningTeam;
        ServerEvents.ReloadedConfigs -= EventHandlers.OnReloadedConfigs;
        Scp079.Recontaining -= EventHandlers.OnRecontaining079;

        PlayerEvents.Died -= EventHandlers.OnDied;


        base.OnDisabled();
    }
}