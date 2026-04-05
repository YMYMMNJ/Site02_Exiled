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


[CustomAbility]
public class VoiceLineTest : ActiveAbility
{
    public override string Name { get; set; } = "セリフ (ここに感情) Test";

    public override string Description { get; set; } =
        "イイッ↑タイ↓メガァァァ↑";

    public override float Duration { get; set; } = 0f;

    public override float Cooldown { get; set; } = 30f;

    private readonly Dictionary<Player, CoroutineHandle> activeHoTs = new();
    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {
        foreach (Player player in ActivePlayers.ToList())
            EndAbility(player);
        base.UnsubscribeEvents();
    }
    protected override void AbilityAdded(Player player)
    {
        base.AbilityAdded(player);
        SelectAbility(player);
    }
    protected override void AbilityUsed(Player player)
    {
        foreach (var Players in Player.List)
        {
            Timing.CallDelayed(0.01f, delegate
            {
                if (player.CustomInfo == null || player.CustomInfo.Length == 0)
                {
                    Players.ShowHint($"<b><color={player.Role.Color.ToHex()}>{player.Role.Type}</color>\n{Description}</b>");
                }
                else
                {
                    Players.ShowHint($"<b><color={player.Role.Color.ToHex()}>{player.CustomInfo}</color>\n{Description}</b>", 5);
                }
            });
        }
    }

    protected override void AbilityEnded(Player player)
    {
        Log.Debug($"{Name} ended.");
    }
}