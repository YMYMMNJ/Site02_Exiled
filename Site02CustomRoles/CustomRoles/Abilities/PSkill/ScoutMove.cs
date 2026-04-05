namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using Site02.Customeffect;

[CustomAbility]
public class ScoutMove : PassiveAbility
{
    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();
    public override string Name { get; set; } = "軽装歩兵";

    public override string Description { get; set; } =
        "ヘビーアーマー、コンバットアーマーを来ていない間、スタミナが少しづつ回復していく。";

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {
        base.UnsubscribeEvents();
    }

    /// <inheritdoc/>
    protected override void AbilityAdded(Player player)
    {
        var saveRole = player.Role;
        activeHoTs[player] = Timing.RunCoroutine(Heal(player));

        IEnumerator<float> Heal(Player ev)
        {
            while (saveRole == ev.Role)
            {
                if (ev.HasItem(ItemType.ArmorHeavy) || ev.HasItem(ItemType.ArmorCombat))
                {
                    yield return Timing.WaitForSeconds(1);
                }
                else
                {
                    ev.Stamina += 0.02f;
                    yield return Timing.WaitForSeconds(1);
                }
            }
        }
    }

    protected override void AbilityRemoved(Player player)
    {
        Timing.KillCoroutines(activeHoTs[player]);
    }
}