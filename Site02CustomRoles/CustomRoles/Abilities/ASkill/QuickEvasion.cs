namespace CustomRoles.Abilities;

using System;
using System.ComponentModel;
using System.Linq;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using UnityEngine;

[CustomAbility]
public class QuickEvasion : ActiveAbility
{
    public override string Name { get; set; } = "ステップ回避";

    public override string Description { get; set; } =
        "ステップ回避を行う。\n回避中に受けたダメージを軽減するが、スタミナを使用する。";

    public override float Duration { get; set; } = 0.35f;

    public override float Cooldown { get; set; } = 7f;

    [Description("スキル使用時のスタミナ消費量")]
    public float StaminaUse { get; set; } = 0.05f;
    
    [Description("スキル使用後のスタミナ減少デバフ(Site-02 Pluginが必要)")]
    public int StaminaDebuff { get; set; } = 2;
    
    [Description("スキル使用後のスタミナ減少の効果時間(Site-02 Pluginが必要)")]
    public int StaminaDebuffDuration { get; set; } = 3;

    [Description("スキル使用不可のスタミナ下限")]
    public float StaminaLowerLimit { get; set; } = 0.20f;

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
        if (player.Stamina < StaminaLowerLimit)
        {
            Timing.CallDelayed(0.01f, delegate
            {
                player.ShowHint("スタミナが足りない", 2);
            });
            return;

        }

        player.Stamina -= 0.05f;
        player.EnableEffect<MovementBoost>(50, Duration);
        player.EnableEffect<DamageReduction>(150, Duration);
        Site02.API.Customeffect.EffectManager.ExecuteCustomEffect(player, StaminaDebuffDuration, StaminaDebuff, Site02.Customeffect.CustomEffectType.Languor);

        try
        {
            Log.Debug($"{Name} enabled for {Duration}");
        }
        catch (Exception e)
        {
            Log.Error($"{e}\n{e.StackTrace}");
        }
    }

    protected override void AbilityEnded(Player player)
    {
        player.EnableEffect<Slowness>(60, 0.15f);
        Log.Debug($"{Name} ended.");
    }
}