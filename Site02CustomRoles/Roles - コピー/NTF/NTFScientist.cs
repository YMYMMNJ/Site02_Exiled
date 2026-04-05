namespace CustomRoles.Roles;

using System.Collections.Generic;
using System.ComponentModel;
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

[CustomRole(RoleTypeId.NtfSpecialist)]
public class NTFScientist : CustomRole, ICustomRole
{

    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 55 * config.SpawnCR;
    public StartTeam StartTeam { get; set; } = StartTeam.Ntf;

    public override uint Id { get; set; } = 8;

    public override RoleTypeId Role { get; set; } = RoleTypeId.NtfSpecialist;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#0096FF>Nine Tailed Fox Scientist</color>";

    public override string Description { get; set; } =
        //$"<size=80%>収容違反に対して臨時で招集された隊員。</size><alpha=#88><size=70%>\n" +
        $"<alpha=#88><size=70%>" +
        $"Passive: 「カウンターアサルト」\n" +
        $"ダメージを受けると、短時間与えるダメージが増加する。</size>";
    //    $"\n<alpha=#88><size=70%>ダメージを受けるとバフ効果を受け取る。\n攻撃者がSCPだった場合、SCP陣営に対する与ダメージが短時間増加する。</size>";
    //ベテランの機動部隊員。収容違反したSCPオブジェクトに対して

    public override string CustomInfo { get; set; } = "Nine-Tailed Fox Scientist";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        (CustomAbility)(object)new CounterStrike(),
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
        if (!Check(ev.Player))
            return;

        if (CustomAbilities != null)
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
        // Please work

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.GunE11SR);
            player.AddItem(ItemType.GunCOM18);
            player.AddItem(ItemType.Adrenaline);
            player.AddItem(ItemType.Radio);
            player.AddItem(ItemType.GrenadeHE);
            player.AddItem(ItemType.Painkillers);
            player.AddItem(ItemType.ArmorCombat);

            player.AddAmmo(AmmoType.Nato556, 120);
            player.AddAmmo(AmmoType.Nato9, 60);

            if (player.Role.Type == RoleTypeId.NtfCaptain || player.Role.Type == RoleTypeId.NtfSpecialist)
            {
                player.AddItem(ItemType.KeycardMTFCaptain);
            }
            else
            {
                player.AddItem(ItemType.KeycardMTFOperative);
            }
        });

        ((AhpStat)player.ReferenceHub.playerStats.StatModules[1]).ServerAddProcess(0, HumeMax, HumeDecayRate, 10f, 0f, true);
    }
}