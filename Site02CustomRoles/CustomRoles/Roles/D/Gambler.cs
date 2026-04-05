namespace CustomRoles.Roles;

using System.Collections.Generic;
using System.ComponentModel;
using CustomRoles.Abilities;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;

using Exiled.Events.Handlers;
using PlayerRoles;
using Exiled.API.Features;
using PlayerStatsSystem;

using MEC;
using Exiled.Events.EventArgs.Player;
using System.Linq;
using Exiled.CustomItems.API.Features;

[CustomRole(RoleTypeId.ClassD)]
public class Gambler : CustomRole, ICustomRole
{
    private Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>> PlayerCoroutinePairs = new Dictionary<Exiled.API.Features.Player, List<CoroutineHandle>>();

    private List<CoroutineHandle> RunnigCoroutines;

    private List<CoroutineHandle> PreviousCoroutines;

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 80;

    public StartTeam StartTeam { get; set; } = StartTeam.ClassD;

    public override uint Id { get; set; } = 6;

    public override RoleTypeId Role { get; set; } = RoleTypeId.ClassD;

    public override int MaxHealth { get; set; } = 100;

    public override string Name { get; set; } = "<color=#ff8e00>Gambler</color>";

    public override string Description { get; set; } =
        //$"<size=80%>ペテンと舌先三寸で博打の世界を生き抜き、結局パクられた彼だが\n常に幸運の女神に好かれていると信じている。\n遂にチャンスが巡ってきた、果たして生き残れるか?</size>\n" +
        $"<alpha=#88><size=70%>Active[ALT]: 「CALL」\n" +
        $"状況によって効果が変わる。\n" +
        $"Passive: 「スキンヘッド」\n" +
        $"ヘッドショットダメージを軽減する。</size>";

    public override string CustomInfo { get; set; } = "Gambler";

    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]
    public int HumeMax { get; set; } = 0;

    [Description("The rate at which his hume shield will decay.")]
    public float HumeDecayRate { get; set; } = 0f;

    /// <inheritdoc/>
    public override List<CustomAbility> CustomAbilities { get; set; } = new List<CustomAbility>
    {
        new CALL(),
    };

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Shot += OnShot;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Shot -= OnShot;
        base.UnsubscribeEvents();
    }
    private void OnShot(ShotEventArgs ev)
    {
        if (Check(ev.Target))
        {
            if ((int)ev.Hitbox.HitboxType == 2)
            {
                // ev.Damage *= 0.5f;
            }
        }

    }
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Timing.CallDelayed(0.5f, delegate
        {
            for (int i = 0; i < 3; i++)
            {
                float rnd = UnityEngine.Random.Range(0f, 100f);

                Log.Info($"Choosing custom coins: {rnd}");

                if (rnd < 5)
                {
                    uint id = (uint)UnityEngine.Random.Range(17, 21);

                    CustomItem.Get(id).Give(player, true);
                    Timing.CallDelayed(0.1f, delegate
                    {
                        player.ShowHint(
                            $"あなたは\n<size=120%>{Name}</size>\n" +
                            $"{Description}", 20);
                    });
                    Log.Info("Add custom coin");
                    break;
                }
                else
                {
                    player.AddItem(ItemType.Coin);
                }
            }
        });
    }
}