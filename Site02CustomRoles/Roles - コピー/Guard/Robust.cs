namespace CustomRoles.Roles;

using System.Collections.Generic;
using System.ComponentModel;
using CustomPlayerEffects;
using CustomRoles.Abilities;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;

using Exiled.Events.Handlers;
using PlayerRoles;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using PlayerStatsSystem;

using MEC;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp914;
using System;
using Exiled.API.Enums;
using Exiled.Events.EventArgs.Map;
using Exiled.Loader;
using Exiled.API.Extensions;
using InventorySystem.Items.Firearms;
using System.Linq;
using Exiled.API.Features.Items;
using Exiled.CustomItems.API.Features;

[CustomRole(RoleTypeId.ChaosConscript)]
public class Robust : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();


    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 70 * config.SpawnCR;

    public StartTeam StartTeam { get; set; } = StartTeam.Guard;

    public override uint Id { get; set; } = 18;

    public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;

    public override int MaxHealth { get; set; } = 105;

    public override string Name { get; set; } = "<color=#5B6370>Keeper</color>";

    public override string Description { get; set; } =
        //$"<size=80%>CI‚É‚æ‚è¶‚İo‚³‚ê‚½•ºmA\n‹­—Í‚È‘•”õ‚Æˆ³“|“I‚È”j‰ó—Í‚Å“G‚ğŸr–Å‚¹‚æI</size><alpha=#88><size=70%>\n" +
        $"<alpha=#88><size=70%>Passive: u’Ç‰Á‘•bv\n" +
        $"ƒ_ƒ[ƒW‚Ì15%‚ğ‹zû‚·‚éAHP‚ğ30‚ÂB";
    //    $"\n<alpha=#88><size=70%>d‘•”õ</size>";
    //–L•x‚È‘•”õ‚Æˆ³“|“I‚È”j‰ó—Í‚Å“G‚ğŸr–Å‚·‚é‚Ì‚ª–Ú•W‚¾B

    public override string CustomInfo { get; set; } = "Facility Guard Keeper";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {

    };


    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.ChangingRole += OnChanging;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.ChangingRole -= OnChanging;
        base.UnsubscribeEvents();
    }
    private void OnChanging(ChangingRoleEventArgs ev)
    {
        if (Check(ev.Player) && CustomAbilities != null)
        {
            foreach (CustomAbility customAbility in CustomAbilities)
            {
                customAbility.RemoveAbility(ev.Player);
            }
        }
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {

            player.AddItem(ItemType.GunFSP9);
            player.AddItem(ItemType.Radio);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.GrenadeFlash);
            player.AddItem(ItemType.KeycardGuard);
            player.AddItem(ItemType.Medkit);
            player.AddAmmo(AmmoType.Nato9, 60);
            player.AddAhp(30, player.MaxArtificialHealth + 30, 0, 0.15f);
        });

        player.Scale = new UnityEngine.Vector3(1.07f, 1.07f, 1.07f);

        // Please work
        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}