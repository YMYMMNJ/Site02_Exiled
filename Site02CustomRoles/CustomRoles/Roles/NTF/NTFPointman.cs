
using System.Collections.Generic;
using System.ComponentModel;
using CustomRoles.Abilities;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;

using MEC;
using Exiled.API.Enums;
using Exiled.CustomItems.API.Features;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.NtfSpecialist)]
public class NTFPointman : CustomRole, ICustomRole
{

    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 50;

    public StartTeam StartTeam { get; set; } = StartTeam.Ntf;

    public override uint Id { get; set; } = 26;

    public override RoleTypeId Role { get; set; } = RoleTypeId.NtfSergeant;

    public override int MaxHealth { get; set; } = 120;

    public override string Name { get; set; } = "<color=#0096FF>Point man</color>";

    public override string Description { get; set; } =
        $"<size=80%></size>\n" +
        $"<alpha=#88><size=70%>" +
        $"- 小型弾薬箱を持って開始する。\n" +
        $"Active[ALT]:「バンテージ」\n" +
        $"一度だけ、体力を徐々に回復する。\n" +
        $"Passive:「突撃兵」\n" +
        $"銃器を持っている間、移動速度が少し上昇する。";

    public override string CustomInfo { get; set; } = "Nine-Tailed Fox Point man";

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
        new Bantage(),
        new AssaultSoldier(),
    };
    protected override void SubscribeEvents()
    {
        Exiled.API.Features.Log.Debug($"{Name} loading events.");
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.API.Features.Log.Debug($"{Name} unloading events.");
        base.UnsubscribeEvents();
    }

    protected override void RoleAdded(Exiled.API.Features.Player player)
    {

        player.ClearAmmo();
        player.ClearItems();

        Timing.CallDelayed(1f, delegate
        {
            player.AddItem(ItemType.GunCOM18);
            player.AddItem(ItemType.Medkit);

            if (player.Role.Type == RoleTypeId.NtfCaptain || player.Role.Type == RoleTypeId.NtfSpecialist)
            {
                player.AddItem(ItemType.GunFRMG0);
                player.AddItem(ItemType.KeycardMTFCaptain);
                player.AddItem(ItemType.GrenadeHE);
                player.AddItem(ItemType.ArmorHeavy);
                CustomItem.Get(16U).Give(player, false);

                player.AddAmmo(AmmoType.Nato556, 200);
                player.AddAmmo(AmmoType.Nato9, 60);
            }
            else
            {
                player.AddItem(ItemType.GunE11SR);
                player.AddItem(ItemType.KeycardMTFOperative);
                player.AddItem(ItemType.GrenadeHE);
                player.AddItem(ItemType.ArmorCombat);
                CustomItem.Get(16U).Give(player, false);

                player.AddAmmo(AmmoType.Nato556, 120);
                player.AddAmmo(AmmoType.Nato9, 60);
            }
        });
    }
}