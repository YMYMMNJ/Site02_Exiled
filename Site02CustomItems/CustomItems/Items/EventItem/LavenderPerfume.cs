using System;
using System.Collections.Generic;
using System.Linq;
using CustomItems.API;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Map;
using MEC;
using PlayerRoles;
using UnityEngine;
using Exiled.Events.EventArgs.Player;
using Exiled.API.Features.Items;
using AdminToys;
using Exiled.API.Features.Toys;
using Light = Exiled.API.Features.Toys.Light;
using Exiled.API.Features.Pickups;
using ProjectMER.Features.Objects;
using ProjectMER.Features;
using Mirror;

namespace RailGun.Items.EventItem;

[CustomItem(ItemType.GrenadeFlash)]
public class LavenderPerfume : Exiled.CustomItems.API.Features.CustomGrenade
{
    public List<CoroutineHandle> RunningCoroutines = new List<CoroutineHandle>();
    public override uint Id { get; set; } = 10000;

    public override string Name { get; set; } = "ラベンダーの精油";
    public override bool ExplodeOnCollision { get; set; } = true;
    public override float FuseTime { get; set; } = 3;
    public override float Weight { get; set; } = 0.1f;
    public override SpawnProperties SpawnProperties { get; set; }


    public override string Description { get; set; } =
        "<size=70%>" +
        $"ラベンダーの香りがする精油。\n" +
        $"<alpha=#88>" +
        $"SCP-049に香りをかがせて落ち着かせることができる。" +
        "</size>";


    float MinAffectDistance = 2;
    float DirectHit = 33;
    float EffectIntensity = 7;
    float EffectDuration = 5;
    List<Player> ResistanseList = new();
    Player thrownPlayer;

    protected override void OnExploding(ExplodingGrenadeEventArgs ev)
    {
        if (!Check(ev.Projectile))
            return;

        thrownPlayer = ev.Player;
        ev.IsAllowed = false;
        ev.Projectile.Destroy();
        ev.TargetsToAffect.Clear();

        SchematicObject effect = ObjectSpawner.SpawnSchematic("1EffectLavender", ev.Position - new Vector3(0, 0, 0), new Vector3(1, 1, 1));

        Timing.CallDelayed(EffectDuration, delegate
        {
            effect.Destroy();
        });

        foreach (var scp049 in Player.List.Where(x => x.Role.Type == RoleTypeId.Scp049 && Vector3.Distance(x.Position, effect.transform.position) <= MinAffectDistance))
        {
            if (scp049 != null)
            {
                Site02.PlayerStatus.CalmnessLevel.GainCalmness(scp049, DirectHit);

                ResistanseList.Add(scp049);
                Timing.CallDelayed(0.6f, delegate
                {
                    ResistanseList.Remove(scp049);
                });

                thrownPlayer.ShowHitMarker(2);
                if (thrownPlayer.Role.Team == Team.FoundationForces)
                {
                    Respawn.GrantInfluence(Faction.FoundationStaff, 8);
                }
                else
                {
                    Respawn.GrantInfluence(Faction.FoundationEnemy, 8);
                }
            }
        }

        Timing.CallDelayed(0.4f, delegate 
        {
            RunningCoroutines.Add(Timing.RunCoroutine(Explodeffect(effect.transform.position)));
        });

        base.OnExploding(ev);
    }

    private IEnumerator<float> Explodeffect(Vector3 effectPos)
    {
        DateTime EffectTime = DateTime.Now + TimeSpan.FromSeconds(EffectDuration);
        float Delay = 0.2f;
        float AffectDistance = MinAffectDistance;

        while (EffectTime > DateTime.Now)
        {

            foreach (var scp049 in Player.List.Where(x => x.Role.Type == RoleTypeId.Scp049 && !ResistanseList.Contains(x)))
            {
                if (Vector3.Distance(effectPos, scp049.Position) < AffectDistance)
                {
                    Site02.PlayerStatus.CalmnessLevel.GainCalmness(scp049, EffectIntensity * Delay);
                }

                AffectDistance += Math.Min(4, AffectDistance / EffectDuration * Delay);
            }
            yield return Timing.WaitForSeconds(Delay);
        }
    }

}