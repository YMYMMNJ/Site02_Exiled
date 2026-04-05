using System.Collections.Generic;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using MEC;
using Exiled.Events.EventArgs.Player;
using CustomItem = Exiled.CustomItems.API.Features.CustomItem;
using CustomPlayerEffects;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using Site02.API;
using Exiled.API.Extensions;
using Site02.Info;
using ProjectMER.Features.Objects;
using ProjectMER.Features;

namespace RailGun.Items.EventItem;

[CustomItem(ItemType.Medkit)]
public class ContainmentBox : Exiled.CustomItems.API.Features.CustomItem
{
    public List<CoroutineHandle> RunningCoroutines = new List<CoroutineHandle>();
    public override uint Id { get; set; } = 10002;

    public override string Name { get; set; } = "大型オブジェクト収容ケース";
    public override float Weight { get; set; } = 5f;
    public override SpawnProperties SpawnProperties { get; set; }


    public override string Description { get; set; } =
        "<size=70%>大型のオブジェクトを一時的に封じ込めておく檻。\n" +
        "<alpha=#88>" +
        $"3人以上に視認されているSCP-173の近くで使用すると、無力化することができる。" +
        "</size>";

    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.UsingItemCompleted += OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.UsingItem += OnUsing;
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {

        Exiled.Events.Handlers.Player.UsingItemCompleted -= OnUsingItemCompleted;
        Exiled.Events.Handlers.Player.UsingItem -= OnUsing;
        base.UnsubscribeEvents();
    }
    private Dictionary<Exiled.API.Features.Player, Exiled.API.Features.Player> HealingPairs = new Dictionary<Exiled.API.Features.Player, Exiled.API.Features.Player>();

    float Lenght = 5f;
    protected void OnUsing(UsingItemEventArgs ev)
    {
        if (Check(ev.Item))
        {
            var nearPlayer = Exiled.API.Features.Player.List
                .Where(x => x != ev.Player && x.Role.Type == RoleTypeId.Scp173 && Vector3.Distance(x.Position, ev.Player.Position) <= Lenght)
                .OrderBy(x => Vector3.Distance(x.Position, ev.Player.Position))
                .FirstOrDefault();

            if (nearPlayer != null)
            {
                if (nearPlayer.Role.Is<Scp173Role>(out var scp173) && scp173.ObservingPlayers.Count() < 3)
                {
                    ev.Player.ShowHint($"<size=70%>現在の状態では使用できない。</size>");
                    ev.IsAllowed = false;
                    return;
                }
                ev.Player.ShowHint($"<size=70%>収容中...</size>");
                nearPlayer.ShowHint("<b>収容ボックスへ移送されている！</b>", 3);
            }
            else
            {
                ev.Player.ShowHint($"<size=70%>対象が居ません。</size>");
                ev.IsAllowed = false;
            }
        }
    }

    protected void OnUsingItemCompleted(UsingItemCompletedEventArgs ev)
    {
        if (Check(ev.Item))
        {
            if (HealingPairs.TryGetValue(ev.Player, out var nearPlayer))
            {
                if (nearPlayer.Role.Is<Scp173Role>(out var scp173) && scp173.ObservingPlayers.Count() < 3)
                {
                    ev.Player.ShowHint($"<size=70%>現在の状態では使用できない。</size>");
                    ev.IsAllowed = false;
                    return;
                }

                if (Vector3.Distance(nearPlayer.Position, ev.Player.Position) <= 3f)
                {
                    ev.Player.ShowHint($"<size=70%>収容成功。</size>");
                    nearPlayer.ShowHint($"<size=70%>収容された。");
                    ev.IsAllowed = false;
                    ev.Item.Destroy();

                    if (ev.Player.Role.Side == Exiled.API.Enums.Side.Mtf)
                    {
                        Cassie.MessageTranslated("SCP 1 7 3 contained successfully by foundation personnel", "SCP-173 contained successfully by foundation personnel");
                    }
                    else
                    {
                        Cassie.MessageTranslated("SCP 1 7 3 contained successfully by unknown personnel", "SCP-173 contained successfully by unknown personnel");
                    }

                    var npc = NpcUtils.SpawnNPC($"{nearPlayer.Nickname} (Dummy)", RoleTypeId.Tutorial, true);

                    Timing.CallDelayed(0.5f, delegate
                    {
                        Timing.CallDelayed(0.5f, delegate
                        {
                            npc.ChangeAppearance(RoleTypeId.Scp173);
                        });
                        npc.EnableEffect<DamageReduction>(byte.MaxValue, 0);
                        npc.IsGodModeEnabled = true;
                        npc.Position = nearPlayer.Position;

                        SchematicObject box = ObjectSpawner.SpawnSchematic("2ContainmentBox", nearPlayer.Position - new Vector3(0, 0.96f, 0), new Vector3(0, 0, 0));
                        nearPlayer.Kill("収容された。", "");
                        var ragdoll = Ragdoll.GetLast(nearPlayer);
                        ragdoll.Destroy();
                    });
                }
                else
                {
                    ev.Player.ShowHint($"<size=70%>対象が近くに居なければ使用できません。</size>");
                    ev.IsAllowed = false;
                }

                HealingPairs.Remove(ev.Player); // 処理完了後に削除
            }
        }
    }

}