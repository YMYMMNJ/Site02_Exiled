using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using Exiled.API.Features.Pickups;
using MEC;
using UnityEngine;

namespace Site02.Facility.FacilitySetup
{
    public class ItemSetup
    {
        private static Config config = Plugin.Instance.Config;
        public static void SetItem()
        {
            /*
            var NVSpawnPoint2 = Room.Get(RoomType.LczArmory).Transform.TransformPoint(new Vector3(4, 1, 2));
            Exiled.CustomItems.API.Features.CustomItem.TrySpawn(6, NVSpawnPoint2, out var nv);
            */

            Timing.CallDelayed(0.01f, delegate
            {
                foreach (var pickup in Room.List
                    .Where(x => x.Type == RoomType.LczGlassBox)
                    .SelectMany(GR => GR.Pickups)
                    .Where(x => x.Type == ItemType.None || x.Type == ItemType.KeycardJanitor || x.Type == ItemType.KeycardScientist))
                {
                    pickup.Destroy();
                    Pickup.CreateAndSpawn((ItemType)int.Parse(config.ReplaceLczGRRandomCard), pickup.Position, pickup.Base.transform.rotation, null);
                    Log.Info($"GR18 Keycard Replaced.");
                }
            });
            Timing.CallDelayed(0.011f, delegate
            {
                foreach (var pickup in Room.List
                    .Where(x => x.Type == RoomType.Hcz106)
                    .SelectMany(GR => GR.Pickups)
                    .Where(x => x.Type == ItemType.KeycardMTFOperative))
                {
                    pickup.Destroy();
                    Pickup.CreateAndSpawn((ItemType)int.Parse(config.ReplaceHcz106OpCard), pickup.Base.transform.position, pickup.Base.transform.rotation, null);
                    Log.Info($"SCP106 Keycard Replaced.");

                }
            });
            // 106
            // 再収容作動スイッチ
            {
                Vector3 pos = Room.Get(RoomType.Hcz106).Transform.TransformPoint(new Vector3(22.366f, 1.461f, -8.897f));

                Exiled.CustomItems.API.Features.CustomItem.TrySpawn(20001, pos, out var pick);
                pick.Rotation = new Quaternion(90, -90, 0, 0);
                pick.Rigidbody.useGravity = false;
                pick.Rigidbody.freezeRotation = true;

                pick.Scale = new Vector3(1f, 1.2f, 1f);
                freezePosition(pick, pos);
            }
            // 生贄スイッチ
            {

                Vector3 pos = Room.Get(RoomType.Hcz106).Transform.TransformPoint(new Vector3(21.423f, 2.201f, -12.018f));

                Exiled.CustomItems.API.Features.CustomItem.TrySpawn(20000, pos, out var pick);
                pick.Rigidbody.useGravity = false;
                pick.Rigidbody.freezeRotation = true;
                freezePosition(pick, pos);
            }

            Timing.CallDelayed(0.014f, delegate
            {
                foreach (var pickup in Room.List
                        .Where(x => x.Type == RoomType.Hcz106)
                        .SelectMany(GR => GR.Pickups)
                        .Where(x => x.Type == ItemType.GunCOM15))
                {
                    pickup.Destroy();

                    Exiled.CustomItems.API.Features.CustomItem.TrySpawn(3, pickup.Position, out var pick);
                }
            });
            Timing.CallDelayed(0.015f, delegate
            {
                foreach (var pickup in Room.List
                        .Where(x => x.Type == RoomType.EzDownstairsPcs)
                        .SelectMany(GR => GR.Pickups)
                        .Where(x => x.Type == ItemType.Medkit))
                {
                    pickup.Destroy();

                    Exiled.CustomItems.API.Features.CustomItem.TrySpawn(10, pickup.Position, out var pick);
                    pick.Scale = new Vector3(1.5f, 1.5f, 1.5f);
                }
            });
            Timing.CallDelayed(0.016f, delegate
            {
                foreach (var pickup in Room.List
                        .Where(x => x.Type == RoomType.EzDownstairsPcs)
                        .SelectMany(GR => GR.Pickups)
                        .Where(x => x.Type == ItemType.Painkillers))
                {
                    pickup.Destroy();

                    Exiled.CustomItems.API.Features.CustomItem.TrySpawn(2, pickup.Position, out var pick);
                }
            });
            {
                var room = Room.Get(RoomType.EzVent);
                if (room != null)
                {
                    Vector3 pos = room.Transform.TransformPoint(new Vector3(4.268f, 4.354f, -2.506f));
                    Exiled.CustomItems.API.Features.CustomItem.TrySpawn(5, pos, out var pick);
                }
            }

            Exiled.CustomItems.API.Features.CustomItem.TrySpawn(1, Room.Get(RoomType.Hcz049).Transform.TransformPoint(new Vector3(-2.374f, 193.598f, -10.623f)), out var _);
            Exiled.CustomItems.API.Features.CustomItem.TrySpawn(2, Room.Get(RoomType.Hcz049).Transform.TransformPoint(new Vector3(-2.374f, 193.598f, -10.623f)), out var _);
            {
                Room rom = Room.Get(RoomType.EzDownstairsPcs);
                if (rom != null)
                    Exiled.CustomItems.API.Features.CustomItem.TrySpawn(23, Room.Get(RoomType.EzDownstairsPcs).Transform.TransformPoint(new Vector3(1.7f, 0.9f, 0.4f)), out var _);
            }
        }
        public static void freezePosition(Pickup pick, Vector3 position)
        {
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(freezePos(pick, position)));
        }

        private static IEnumerator<float> freezePos(Pickup pickup, Vector3 pos)
        {
            while (pickup != null)
            {
                pickup.Position = pos;
                pickup.Rigidbody.velocity = Vector3.zero;
                yield return Timing.WaitForSeconds(1);
            }
        }
    }
}
