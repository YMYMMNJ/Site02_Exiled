using System.Collections.Generic;
using CustomItems.API;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;

namespace RailGun.Items;

[CustomItem(ItemType.Lantern)]
public class SCP427B : Exiled.CustomItems.API.Features.CustomItem
{
    
    public override uint Id { get; set; } = 7;
    public override string Name { get; set; } = "SCP-427-B";

    public override string Description { get; set; } = "燃料要らずで癒しの炎を灯してくれるランタン。<alpha=#88><size=70%>\n炎を灯している間、D-[編集済み]の負傷部分が治癒[データ破損]\n暴露し続けたD-[編集済み]は突如[データ破損]</size>";
    //燃料要らずで癒しの炎を灯してくれるランタン。\n
    public override float Weight { get; set; } = 1f;

    public override bool ShouldMessageOnGban { get; } = true;

    public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties
    {};

    public int Limit = 180;

    public Dictionary<Exiled.API.Features.Player, int> Count = new Dictionary<Exiled.API.Features.Player, int>();

    private readonly Dictionary<Exiled.API.Features.Player, CoroutineHandle> activeHoTs = new();
    protected override void SubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ChangedItem += OnChanged;
        Exiled.Events.Handlers.Player.TogglingFlashlight += OnToggle;
        Exiled.Events.Handlers.Server.RestartingRound += OnRestarting;
        base.SubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void UnsubscribeEvents()
    {
        Exiled.Events.Handlers.Player.ChangedItem -= OnChanged;
        Exiled.Events.Handlers.Player.TogglingFlashlight -= OnToggle;
        Exiled.Events.Handlers.Server.RestartingRound -= OnRestarting;
        base.UnsubscribeEvents();
    }

    private void OnRestarting()
    {
        Count.Clear();
    }
    private void OnToggle(TogglingFlashlightEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        ev.IsAllowed = false;
    }
    private void OnChanged(ChangedItemEventArgs ev)
    {
        if (!Check(ev.Player.CurrentItem))
            return;

        if (!Count.ContainsKey(ev.Player))
            Count[ev.Player] = 0;

        activeHoTs[ev.Player] = Timing.RunCoroutine(Heal(ev.Player));
 
        IEnumerator<float> Heal(Exiled.API.Features.Player player)
        {
            while (Check(player.CurrentItem))
            {
                if (ev.Item.Base.enabled)
                {
                    Count[ev.Player] += 1;
                    if (player.Health >= player.MaxHealth)
                    {
                        player.AddAhp(1, 40, 0, 0.7f);
                    }
                    else
                    {
                        player.Heal(1);
                    }
                }

                if (Count[ev.Player] >= Limit)
                {
                    player.DropItems();
                    CustomRole.Get(0).AddRole(player);
                    Count.Remove(ev.Player);
                }

                yield return Timing.WaitForSeconds(0.5f);
            }
        }
    }
}