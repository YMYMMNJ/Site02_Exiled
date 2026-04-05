
using System.Collections.Generic;
using System.ComponentModel;
using CustomPlayerEffects;
using CustomRoles.Abilities;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using Exiled.API.Features;
using PlayerStatsSystem;

using MEC;
using Exiled.Events.EventArgs.Player;
using Exiled.API.Enums;
using Exiled.Loader;
using Exiled.API.Extensions;
using Site02;
using Exiled.Events.Patches.Events.Scp0492;
using Exiled.Events.EventArgs.Scp0492;
using System;
using UnityEngine;
using Random = UnityEngine.Random;
using System.Data.SqlTypes;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp0492)]
public class Sniffer : CustomRole, ICustomRole
{

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Revived;

    public override uint Id { get; set; } = 31;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp0492;

    public override int MaxHealth { get; set; } = 400;

    public override string Name { get; set; } = "<color=red>Sniffer</color>";

    public override string Description { get; set; } =
        $"<size=80%>" +
        $"<alpha=#88><size=70%>" +
        $"Active[ALT]:「香りを嗅ぐ」\n" +
        $"一定時間、SCP-1344の効果を得る。</size>";

    public override string CustomInfo { get; set; } = "SCP-049-2\n(Sniffer)";



    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 0,
        DynamicSpawnPoints = new List<DynamicSpawnPoint>
        {
            new()
            {
                Location = SpawnLocationType.InsideNukeArmory,
                Chance = 0,
            },
        },
    };


    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        new KiDetection(),
    };
}