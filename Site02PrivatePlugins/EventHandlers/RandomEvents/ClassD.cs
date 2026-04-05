using System.Collections.Generic;
using CustomPlayerEffects;
using MEC;
using Player = Exiled.Events.Handlers.Player;
using Cassie = Exiled.API.Features.Cassie;
using Exiled.API.Features.Doors;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using Site02.Customeffect;
using System.Xml.Linq;
using Exiled.API.Features;
using Site02.Interface;

namespace Site02.RandomEvents;

public class ClassD : ISite02RandomEvent
{
    private static Site02.Config config = Plugin.Instance.Config;
    public string EventName { get; set; } = "Dクラスの反乱";
    public int ID { get; set; } = 1;
    public float Chance { get; set; } = config.ClassD;
    public int RequiredPlayers { get; set; } = 0;
    public List<RoleTypeId> RequiredRoles { get; set; }
    public void Execute()
    {
        var LCZArmory = RoomType.LczArmory;
        var PC15 = RoomType.LczCafe;

        Cassie.MessageTranslated("Danger, security breach detected in Class D cell and light containment zone armory.", "危険、Dクラス収容房及び武器保管庫にてセキュリティ違反を検知。");

        Timing.CallDelayed(0.1f, () =>
        {
            foreach (var door in Door.List.Where(x => x.Room?.Type == LCZArmory && x.IsKeycardDoor))
            {
                door.IsOpen = true;
            }
        });
        Timing.CallDelayed(0.1f, () =>
        {
            foreach (var orange in Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.ClassD && p.IsConnected))
            {

                orange.ClearItems();
                orange.AddItem(ItemType.GunCOM18);
                orange.AddItem(ItemType.Coin);
                orange.AddItem(ItemType.Painkillers);
                orange.AddItem(ItemType.KeycardZoneManager);
                orange.AddAmmo(AmmoType.Nato9, 30);
                orange.Teleport(LCZArmory);

                EffectManager.ExecuteEffects(orange, 90, 1, 3);
            }

        });
        Timing.CallDelayed(0.1f, () =>
        {
            foreach (var nerds in Exiled.API.Features.Player.List.Where(p => p.Role.Type == RoleTypeId.Scientist && p.IsConnected))
            {
                nerds.ClearItems();
                nerds.AddItem(ItemType.GunCOM15);
                nerds.AddItem(ItemType.Medkit);
                nerds.AddItem(ItemType.Adrenaline);
                nerds.AddItem(ItemType.KeycardResearchCoordinator);
                nerds.AddAmmo(AmmoType.Nato9, 12);
                nerds.Teleport(PC15);

                nerds.EnableEffect<MovementBoost>(15, 30, false);
                nerds.EnableEffect<DamageReduction>(100, 30, false);
                EffectManager.ExecuteEffects<Tireless>(nerds, 30, 3);
                EffectManager.ExecuteEffects<Endurance>(nerds, 60, 1);
            }
        });
    }
}
