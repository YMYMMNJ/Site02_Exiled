namespace CustomRoles.Abilities;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Roles;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using Site02.API.Customeffect;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[CustomAbility]
public class SCP966Echo : ActiveAbility
{
    public override string Name { get; set; } = "騒霊";

    public override string Description { get; set; } =
        "";

    public override float Duration { get; set; } = 5f;

    public override float Cooldown { get; set; } = 30f;

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
    }
    protected override void UnsubscribeEvents()
    {

        base.UnsubscribeEvents();
    }
    protected override void AbilityAdded(Player player)
    {
        base.AbilityAdded(player);
        SelectAbility(player);
    }
    private readonly List<string> meslisat = new()
    {
        "何かが近くに居る気がする...",
        "気配を感じる...",
        "頭がおかしくなったのか、それとも他に誰かいるのか？",
        "生暖かい風を感じた。",
        "何かを近くに感じるが、何も見えない。",
    };
    protected override void AbilityUsed(Player player)
    {
        float affectdistance = Roles.SCP966.InsomniaDistance + 6;
        Site02.AudioClips.CreatePlayerOnly(player, "SCP966Echo1", 1.25f, false);
        foreach (var ply in Player.List.Where(x => x.IsHuman && !x.IsTutorial && Vector3.Distance(x.Position, player.Position) < affectdistance))
        {
            if (ply != null)
            {
                ply.EnableEffect<Disabled>(0.25f, true);
                ply.ExecuteCustomEffect(Duration, 20, Site02.Customeffect.CustomEffectType.Weakened);
                Site02.AudioClips.CreatePlayerOnly(ply, "SCP966Echo1", 1, false);
                ply.ShowHint($"<size=75%><b>{meslisat.RandomItem()}</b></size>", 5);
            }
        }
    }
}