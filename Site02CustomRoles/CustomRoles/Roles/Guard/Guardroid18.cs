namespace CustomRoles.Roles;

using System.Collections.Generic;
using System.ComponentModel;
using CustomRoles.API;

using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using Exiled.API.Features;

using MEC;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using System.Security.Permissions;
using Exiled.Events.EventArgs.Player;
using System;
using PlayerRoles.PlayableScps.Scp173;
using Exiled.Events.Handlers;
using Player = Exiled.API.Features.Player;
using Exiled.API.Features.Roles;
using Scp173Role = Exiled.API.Features.Roles.Scp173Role;
using LabApi.Events.Arguments.Scp096Events;
using Exiled.Events.EventArgs.Scp096;
using CustomRoles.Abilities;

[CustomRole(RoleTypeId.FacilityGuard)]
public class Guardroid18 : CustomRole, ICustomRole
{
    private List<CoroutineHandle> RunningCoroutines = new List<CoroutineHandle>();
    private Dictionary<Player, DateTime> LastHurt = new Dictionary<Player, DateTime>();

    private static Configs.Config config = new Configs.Config();
    public int Chance { get; set; } = 0;

    public StartTeam StartTeam { get; set; } = StartTeam.Guard;

    public override uint Id { get; set; } = 31;

    public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;

    public override int MaxHealth { get; set; } = 300;

    public override string Name { get; set; } = "<color=#5B6370>Guardroid18</color>";

    public override string Description { get; set; } =
        $"収容違反の対応をするためのアンドロイド。\n" +
        $"<b>[注意]</b> 財団陣営のロールだが、これの生存自体は勝敗や試合終了の判定材料されない。\n" +
        $"<alpha=#88><size=70%>" +
        $"Passive: 「人造人間」\n" +
        $"受けるダメージを20%軽減する。\n" +
        $"Passive: 「プラスチックボディ」\n" +
        $"アイテムを使用できない。\n" +
        $"SCP-096を攻撃しない限りターゲットにならない。\n" +
        $"SCP-173を視認しても動きを止められない。\n" +
        $"Passive: 「自己修復機能」\n" +
        $"20秒間ダメージを受けなかった場合、毎秒5AHPを受け取る。\n" +
        $"AHPは受けたダメージの50%を吸収する。";

    public override string CustomInfo { get; set; } = "Guardroid18";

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
        new TheAndroid(),
    };


    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurt += OnHurt;
        Exiled.Events.Handlers.Player.UsingItem += OnUsing;
        Exiled.Events.Handlers.Scp096.AddingTarget += OnAdd;
        Log.Debug($"{Name} loading events.");
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.Hurt -= OnHurt;
        Exiled.Events.Handlers.Player.UsingItem -= OnUsing;
        Exiled.Events.Handlers.Scp096.AddingTarget -= OnAdd;
        
        Log.Debug($"{Name} unloading events.");
        base.UnsubscribeEvents();
    }

    protected void OnUsing(UsingItemEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
        ev.Player.ShowHint("機械の体では使えない。");
    }
    protected void OnHurt(HurtEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        LastHurt[ev.Player] = DateTime.Now;
    }

    protected void OnAdd(AddingTargetEventArgs ev)
    {
        if (Check(ev.Target) && ev.IsLooking)
        {
            ev.IsAllowed = false;
        }
    }

    protected override void RoleRemoved(Player player)
    {
        Scp173Role.TurnedPlayers.Remove(player);
        LastHurt.Remove(player);
        Round.IgnoredPlayers.Remove(player.ReferenceHub);
        base.RoleRemoved(player);
    }
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        Log.Debug($"{Name}: Setting Max AHP and Decay");

        player.ClearAmmo();
        player.ClearItems();

        Round.IgnoredPlayers.Add(player.ReferenceHub);
        Scp173Role.TurnedPlayers.Add(player);

        LastHurt.Add(player, DateTime.Now);

        Timing.CallDelayed(1f, delegate
        {
            player.ChangeAppearance(RoleTypeId.FacilityGuard);

            player.AddItem(ItemType.GunE11SR);
            player.AddItem(ItemType.Radio);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.KeycardGuard);
            player.AddAmmo(AmmoType.Nato556, 120);

            RunningCoroutines.Add(Timing.RunCoroutine(HealCoroutine()));

            IEnumerator<float> HealCoroutine()
            {
                while (Round.InProgress)
                {
                    if (!LastHurt.ContainsKey(player))
                    {
                        yield break;
                    }

                    if (LastHurt[player] + TimeSpan.FromSeconds(20) < DateTime.Now)
                    {
                        player.MaxArtificialHealth = player.MaxHealth - player.Health;
                        player.AddAhp(1f, player.MaxHealth - player.Health, 0, 0.5f);
                    }

                    yield return Timing.WaitForSeconds(0.2f);
                }
            }
        });
    }
}