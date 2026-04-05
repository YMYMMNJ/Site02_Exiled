using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

using CustomPlayerEffects;
using CustomRoles.Abilities;
using CustomRoles.API;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Spawn;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp049;
using MEC;
using PlayerRoles;
using ProjectMER.Features;
using ProjectMER.Features.Objects;

namespace CustomRoles.Roles;
[CustomRole(RoleTypeId.Scp049)]
public class OLDSCP035 : CustomRole, ICustomRole
{
    private static CustomRoles.Configs.Config config = new CustomRoles.Configs.Config();
    public int Chance { get; set; } = 20;

    public StartTeam StartTeam { get; set; } = StartTeam.Scp;

    public override uint Id { get; set; } = 33;

    public override RoleTypeId Role { get; set; } = RoleTypeId.Scp049;

    public override int MaxHealth { get; set; } = 3000;

    public override string Name { get; set; } = "<color=red>SCP-035</color>";

    public override string Description { get; set; } =
        $"<size=80%>混乱に乗じて仮面を着用してしまった研究員。\n" +
        $"自身の巧みな話術で弱った人間を洗脳し、味方にできる。\n" +
        $"<alpha=#88><size=70%>" +
        $"Active[ALT]: 「洗脳」\n" +
        $"至近距離内のプレイヤー1人に対して洗脳を試みる。最大3人まで。\n" +
        $"上限に達した場合、対象を自害させる。\n" +
        $"Passive: 「闇の信仰」\n" +
        $"しもべの数に応じて、攻撃力、攻撃速度、防御力、移動速度が強化される。\n" +
        $"しもべが対応するキーカードを持っていた場合、権限付きのドアを開けられる。\n" +
        $"Passive: 「蠱惑の仮面」\n" +
        $"死亡時、HPを800回復して復活できる。しもべが存在しなければ復活できない。\n" +
        $"Passive: 「腐食液」\n" +
        $"HPが500になるまで、持続ダメージを受ける。";

    public override string CustomInfo { get; set; } = "SCP-035";


    public override SpawnProperties SpawnProperties { get; set; } = new()
    {
        Limit = 1,
    };

    [Description("")]

    public override List<CustomAbility>? CustomAbilities { get; set; } = new()
    {
        new Brainwash(),
    };
    private static List<CoroutineHandle> RunnigCoroutines = new();

    public static List<Npc> assists = new();
    public static int assistsLimit = 3;

    protected override void SubscribeEvents()
    {
        Log.Debug($"{Name} loading events.");
        Exiled.Events.Handlers.Player.Dying += OnDying;
        Exiled.Events.Handlers.Player.Died += OnDied;
        Exiled.Events.Handlers.Player.Hurting += OnHurting;
        Exiled.Events.Handlers.Player.InteractingDoor += OnInteractingDoor;

        Exiled.Events.Handlers.Map.AnnouncingScpTermination += OnTerminated;

        Exiled.Events.Handlers.Scp049.Attacking += OnAttacking;
        Exiled.Events.Handlers.Scp049.StartingRecall += OnRecalled;
        Exiled.Events.Handlers.Scp049.ActivatingSense += OnSense;
        base.SubscribeEvents();
    }

    protected override void UnsubscribeEvents()
    {
        Log.Debug($"{Name} unloading events.");
        Exiled.Events.Handlers.Player.Dying -= OnDying;
        Exiled.Events.Handlers.Player.Died -= OnDied;
        Exiled.Events.Handlers.Player.Hurting -= OnHurting;
        Exiled.Events.Handlers.Player.InteractingDoor -= OnInteractingDoor;

        Exiled.Events.Handlers.Map.AnnouncingScpTermination -= OnTerminated;

        Exiled.Events.Handlers.Scp049.StartingRecall -= OnRecalled;
        Exiled.Events.Handlers.Scp049.ActivatingSense -= OnSense;

        base.UnsubscribeEvents();
    }
    protected override void RoleAdded(Exiled.API.Features.Player player)
    {
        RunnigCoroutines.Add(Timing.RunCoroutine(slipDamage(player)));
        Timing.CallDelayed(1, delegate
        {
            player.ChangeAppearance(RoleTypeId.Scientist);
            Site02.API.GlowObjects.DecorateObject(player.GameObject);
            Site02.API.GlowObjects.AddPlayerDecorateForBody(player, "1SCP035MaskModel", true, false);

        });
    }

    byte baseinten = 14;
    byte multiple = 3;
    byte speedlimit = 21;

    private IEnumerator<float> slipDamage(Exiled.API.Features.Player player)
    {
        while(Round.InProgress && CustomRole.TryGet(Id, out var cr) && cr.TrackedPlayers.Contains(player))
        {
            byte inten = Math.Min(speedlimit, (byte)(baseinten + (assists.Count * multiple)));

            if (player.Health > 500)
                player.Health--;

            if (player.GetEffectIntensity<MovementBoost>() < inten)
                player.EnableEffect<MovementBoost>(inten, 8);

            yield return Timing.WaitForSeconds(0.33f);
        }
    }

    private void OnDying(DyingEventArgs ev)
    {
        if (Check(ev.Player))
        {
            if (assists.Count > 0 && ev.DamageHandler.Damage > 0)
            {
                ev.IsAllowed = false;
                var assist = assists.FirstOrDefault();

                var ap = assist.Role.Type;

                Timing.CallDelayed(0.75f, delegate
                {
                    ev.Player.ChangeAppearance(ap);
                });

                ev.Player.Health = 800;
                ev.Player.HumeShield = ev.Player.MaxHumeShield;
                ev.Player.ShowHint("しもべが仮面を確保した。");
                Ragdoll.CreateAndSpawn(ap, "SCP-035", ev.DamageHandler.DeathTranslation.ToString(), ev.Player.Position, ev.Player.Rotation);
                ev.Player.Position = assist.Position;
                ev.Player.DisableAllEffects();

                assist.DropItems();
                assist.Destroy();

                assists.Remove(assist);
            }
        }
    }

    private void OnTerminated(AnnouncingScpTerminationEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
    }

    private void OnDied(DiedEventArgs ev)
    {
        if (ev.Player.IsNPC && assists.Contains(ev.Player))
        {
            assists.Remove((Npc)ev.Player);
        }
        else if (Check(ev.Player))
        {
            Cassie.MessageTranslated("SCP 0 3 5 successfully TERMINATED", "SCP-035の無力化に成功しました。");
            SchematicObject sche = ObjectSpawner.SpawnSchematic("2CrackedSCP035MaskModel", ev.Player.Position - new UnityEngine.Vector3(0, 0.97f, 0));
        }
    }
    private List<DamageType> ignoreDamageTypes = new List<DamageType>()
    {
        DamageType.Decontamination,
        DamageType.Warhead,
        DamageType.FemurBreaker,
        DamageType.Recontainment,
        DamageType.SeveredEyes,
        DamageType.SeveredHands,
        DamageType.Unknown,
        DamageType.Crushed,
    };
    private void OnHurting(HurtingEventArgs ev)
    {
        if ((Check(ev.Player) || assists.Contains(ev.Player)) && !ev.IsInstantKill && !ignoreDamageTypes.Contains(ev.DamageHandler.Type))
        {
            ev.Amount *= 1 - (assists.Count * 0.1f);
        }
    }

    private void OnInteractingDoor(InteractingDoorEventArgs ev)
    {
        if (!ev.IsAllowed)
        {
            foreach(var npc in assists)
            {
                bool kill = false;
                var equiupItem = npc.Items.Where(item => item.IsKeycard).FirstOrDefault();

                if (npc.HasKeycardPermission(ev.Door.KeycardPermissions) && !ev.Door.IsLocked)
                {
                    equiupItem = npc.Items.Where(item => item is Keycard keycard && (keycard.Permissions & ev.Door.KeycardPermissions) != 0).FirstOrDefault();

                    ev.IsAllowed = true;
                    kill = true;
                }

                npc.CurrentItem = equiupItem;

                if (kill)
                    break;
            }
        }
    }

    private void OnAttacking(AttackingEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.Scp049.RemainingAttackCooldown = 0.4f * (1 - (assists.Count * 0.1f));

        float atk = 4 + (2 * assists.Count);

        ev.Target.Hurt(ev.Player, atk, DamageType.Crushed, new(""), "酷い打撲痕が見られる。");

        ev.IsAllowed = false;
    }
    protected void OnSense(ActivatingSenseEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
    }

    protected void OnRecalled(StartingRecallEventArgs ev)
    {
        if (!Check(ev.Player))
            return;

        ev.IsAllowed = false;
    }
    protected override void RoleRemoved(Player player)
    {
        Site02.API.GlowObjects.ClearDecorate(player.GameObject);
        foreach(var unit in assists)
        {
            if (unit != null)
                unit.Destroy();
        }

        assists.Clear();
        
        base.RoleRemoved(player);
    }
}