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
using PlayerRoles.PlayableScps.Scp096;
using Scp096Role = Exiled.API.Features.Roles.Scp096Role;
using Site02.Info;
using ProjectMER.Features.Objects;
using ProjectMER.Features;
using Site02.API;

namespace RailGun.Items.EventItem;

[CustomItem(ItemType.Medkit)]
public class JuteBag : Exiled.CustomItems.API.Features.CustomItem
{
    public List<CoroutineHandle> RunningCoroutines = new List<CoroutineHandle>();
    public override uint Id { get; set; } = 10001;

    public override string Name { get; set; } = "麻袋";
    public override float Weight { get; set; } = 0.1f;
    public override SpawnProperties SpawnProperties { get; set; }


    public override string Description { get; set; } =
        "<size=70%><alpha=#88>" +
        $"沈静状態のSCP-096の近くで使用すると、顔を隠して無力化することができる。" +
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

    protected void OnUsing(UsingItemEventArgs ev)
    {
        if (Check(ev.Item))
        {
            var nearPlayer = Exiled.API.Features.Player.List
                .Where(x => x != ev.Player && x.Role.Type == RoleTypeId.Scp096 && Vector3.Distance(x.Position, ev.Player.Position) <= 2f)
                .OrderBy(x => Vector3.Distance(x.Position, ev.Player.Position))
                .FirstOrDefault();

            if (nearPlayer != null)
            {
                HealingPairs[ev.Player] = nearPlayer;
                if (nearPlayer.Role.Is<Scp096Role>(out var scp096) && scp096.RageState != Scp096RageState.Docile)
                {
                    ev.Player.ShowHint($"<size=70%>現在の状態では使用できない。</size>");
                    ev.IsAllowed = false;
                    return;
                }
                ev.Player.ShowHint($"<size=70%>麻袋を顔にかぶせている...</size>");
                nearPlayer.ShowHint("<b>麻袋を顔にかぶせられている！</b>", 3);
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
            ev.IsAllowed = false;

            if (HealingPairs.TryGetValue(ev.Player, out var nearPlayer))
            {
                if (Vector3.Distance(nearPlayer.Position, ev.Player.Position) <= 2f)
                {
                    if (nearPlayer.Role.Is<Scp096Role>(out var scp096) && scp096.RageState != Scp096RageState.Docile)
                    {
                        ev.Player.ShowHint($"<size=70%>対象は興奮状態だ。</size>");
                        return;
                    }

                    ev.Player.ShowHint($"<size=70%>麻袋をかぶせた。</size>");
                    nearPlayer.ShowHint($"<size=70%>麻袋をかぶせられた。");
                    ev.Item.Destroy();

                    Cassie.MessageTranslated("SCP 0 9 6 successfully terminated", "SCP-096 successfully terminated");
                    //SchematicObject JuteBag = ObjectSpawner.SpawnSchematic("2UsedJuteBag", nearPlayer.Position - new Vector3(0, 0.96f, 0), new Vector3(nearPlayer.Transform.rotation.x, nearPlayer.Transform.rotation.y, nearPlayer.Transform.rotation.z));

                    nearPlayer.Kill("麻袋を被せられている...", default);
                    var rag = Ragdoll.GetLast(nearPlayer);
                    GlowObjects.DecorateObject(rag.GameObject, "2UsedJuteBag", false);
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