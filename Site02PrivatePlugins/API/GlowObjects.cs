using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using MEC;
using Exiled.CustomItems.API.Features;
using CustomItem = Exiled.CustomItems.API.Features.CustomItem;
using UnityEngine;
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using ProjectMER.Features.Serializable;
using LabApi;
using Mirror;
using ProjectMER.Events.Handlers;
using Exiled.Events.EventArgs.Scp939;
using OperationalGuide;
using ProjectMER.Features.Serializable.Schematics;
using Exiled.API.Features.Toys;
using ProjectMER.Commands.Utility;
using Exiled.Events.EventArgs.Player;
using PlayerRoles.FirstPersonControl.Thirdperson;
using InventorySystem.Items.Firearms.Modules;
using Exiled.API.Features.Roles;
using System.Drawing;
using ProjectMER.Features.Extensions;
using PlayerRoles.FirstPersonControl;
using System.Runtime.ConstrainedExecution;
using static Christmas.Scp2536.Scp2536GiftController;
using System.Runtime.CompilerServices;
using HarmonyLib;

namespace Site02.API
{
    public static class GlowObjects
    {
        public static Dictionary<GameObject, SchematicObject> GlowGameObjectList = new();
        public static Dictionary<GameObject, List<SchematicObject>> SchematicGameObjectList = new();

        public static Dictionary<Player, SchematicObject> TrackPlayerItemsList = new();
        public static Dictionary<Player, List<SchematicObject>> TrackPlayerSchematicObjectList = new();

        public static List<SchematicObject> DontSetRotation = new();

        public static List<CoroutineHandle> RunningCoroutines = new();

        public static SerializableLight toy = new SerializableLight()
        {
            Position = new Vector3(),
            Color = "#C800FF",
            Intensity = 1,
            Range = 0.7f,
        };
        public static Dictionary<uint, string> InHandcustomitemids = new Dictionary<uint, string>
        {
            { 10001, "2InHandJuteBag" },
        };

        public static List<uint> doNotGlow = new ()
        {
            1, 2,
        };
        public static Dictionary<uint, string> customitemids = new Dictionary<uint, string>
        {
            { 10000, "2LavenderPrefume" },
            { 10001, "2PutJuteBag" },
            { 10002, "2ContainmentBox" },

            { 1, "2AntiHaemorrhagicSyringeItem" },
            { 2, "2StypticAgentItem" },
            { 6, "2NightVisionItem" },
            { 21, "2NightVisionBlueItem" },
            { 22, "2DaylightItem" },
        };

        public static void RemoveSchematic(SchematicObject schematicObject)
        {
            schematicObject.Destroy();
        }
        public static SchematicObject DecorateObject(GameObject gameObject, string schematicName = "", bool LightTrack = true)
        {
            if (!GlowGameObjectList.ContainsKey(gameObject))
            {
                SchematicObject light = null;
                if (LightTrack)
                {
                    light = ObjectSpawner.SpawnSchematic("1TrackingLight", gameObject.transform.position, new Vector3(0, 0, 0));

                    light.transform.parent = gameObject.transform;
                    light.transform.localPosition = new Vector3(0, 0, 0);
                    light.transform.localRotation = Quaternion.identity;
                }
                GlowGameObjectList.Add(gameObject, light);
            }
            if (schematicName.Length != 0)
            {
                if (!SchematicGameObjectList.ContainsKey(gameObject))
                    SchematicGameObjectList[gameObject] = new List<SchematicObject>();

                if (SchematicGameObjectList[gameObject].Where(x => x.Name == schematicName).Any())
                {
                    return null;
                }

                var schematic = ObjectSpawner.SpawnSchematic(schematicName, gameObject.transform.position, new Vector3(0, 0, 0));

                schematic.transform.parent = gameObject.transform;

                schematic.transform.localPosition = Vector3.zero;
                schematic.transform.localRotation = Quaternion.identity;

                SchematicGameObjectList[gameObject].Add(schematic);


                return schematic;
            }
            return null;
        }
        public static void RemoveDecorate(GameObject gameObject, string schematicName)
        {
            if (GlowGameObjectList.ContainsKey(gameObject))
            {
                GlowGameObjectList[gameObject].Destroy();
                GlowGameObjectList.Remove(gameObject);
            }

            if (SchematicGameObjectList.ContainsKey(gameObject))
            {
                var list = SchematicGameObjectList[gameObject];
                var toRemove = list.Where(x => x.Name == schematicName).ToList();

                foreach (var sc in toRemove)
                {
                    if (sc != null)
                    {
                        sc.Destroy();
                        list.Remove(sc);
                    }
                }

                if (list.Count == 0)
                    SchematicGameObjectList.Remove(gameObject);
            }
        }


        public static void ClearDecorate(GameObject gameObject)
        {
            if (GlowGameObjectList.ContainsKey(gameObject))
            {
                GlowGameObjectList[gameObject].Destroy();
                GlowGameObjectList.Remove(gameObject);
            }
            if (SchematicGameObjectList.ContainsKey(gameObject))
            {
                foreach (var sc in SchematicGameObjectList[gameObject])
                    sc.Destroy();

                SchematicGameObjectList.Remove(gameObject);
            }
        }
        /*
        public static void StartPlayerTracking()
        {
            RunnigCoroutines.Add(Timing.RunCoroutine(PlayerTrackStart()));
        }
        */
        public static void StartLightTracking()
        {
            RunningCoroutines.Add(Timing.RunCoroutine(TrackStart()));
        }

        private static IEnumerator<float> TrackStart()
        {
            while (Round.InProgress)
            {
                foreach (var item in Pickup.List)
                {
                    if (CustomItem.TryGet(item, out var customItem))
                    {
                        if (!GlowGameObjectList.ContainsKey(item.GameObject) && customitemids.TryGetValue(customItem.Id, out var schematicName))
                        {
                            bool glow = true;
                            if (doNotGlow.Contains(customItem.Id))
                                glow = false;

                            DecorateObject(item.GameObject, schematicName, glow);
                        }
                    }
                }
                /*
                var glowSnapshot = GlowGameObjectList.ToList();
                var schematicSnapshot = SchematicGameObjectList.ToList();

                var removeTargets = new HashSet<GameObject>();

                foreach (var pair in glowSnapshot)
                {
                    var pickup = pair.Key;
                    var light = pair.Value;

                    if (pickup == null || !pickup.activeInHierarchy)
                    {
                        removeTargets.Add(pickup);
                    }
                    else
                    {
                        light.transform.position = pickup.transform.position + new Vector3(0, 0.25f, 0);
                    }
                }

                foreach (var pair in schematicSnapshot)
                {
                    var pickup = pair.Key;
                    var schematic = pair.Value;

                    if (pickup == null || !pickup.activeInHierarchy)
                    {
                        removeTargets.Add(pickup);
                    }
                    else
                    {
                        foreach (var sc in schematic)
                        {
                            sc.transform.position = pickup.transform.position;
                            if (sc.Name != "2ContainmentBox")
                                sc.transform.rotation = pickup.transform.rotation;
                        }
                    }
                }
                foreach (var pickup in removeTargets)
                {
                    ClearDecorate(pickup);
                }
                */
                yield return Timing.WaitForSeconds(0.1f);
            }
        }

        public static SchematicObject AddPlayerDecorate(Player player, string schematicName, bool HideForOwner = false, bool HideForOther = false, bool SetParent = true)
        {
            if (HideForOwner && HideForOther)
            {
                Log.Warn("HideForOwner と HideForOtherが両方有効になっています。");
                return null;
            }

            if (!TrackPlayerSchematicObjectList.ContainsKey(player))
            {
                TrackPlayerSchematicObjectList[player] = new List<SchematicObject>();
            }

            if (TrackPlayerSchematicObjectList[player].Any(x => x.Name == schematicName))
            {
                Log.Warn("既に適用されています。");
                return TrackPlayerSchematicObjectList[player].First(x => x.Name == schematicName);
            }

            var schematic = ObjectSpawner.SpawnSchematic(schematicName, Vector3.zero, Vector3.zero);

            if (SetParent)
                schematic.transform.parent = player.ReferenceHub.transform;

            schematic.transform.localPosition = Vector3.zero;
            schematic.transform.localRotation = Quaternion.identity;

            if (HideForOwner)
            {
                Timing.CallDelayed(4, () =>
                {
                    if (player != null && player.IsConnected)
                        CullingExtensions.DestroySchematic(player, schematic);
                });
            }
            if (HideForOther)
            {
                foreach (LabApi.Features.Wrappers.Player plys in Player.List.Where(x => x != player && x.IsConnected))
                {
                    CullingExtensions.DestroySchematic(plys, schematic);
                }
            }

            TrackPlayerSchematicObjectList[player].Add(schematic);

            if (!SetParent)
            {
                RunningCoroutines.Add(Timing.RunCoroutine(TrackPlayer(player, schematic)));
            }
            return schematic;
        }
        public static SchematicObject AddPlayerDecorateForBody(Player player, string schematicName, bool HideForOwner = false, bool HideForOther = false)
        {
            if (HideForOwner && HideForOther)
            {
                Log.Warn("HideForOwner と HideForOtherが両方有効になっています。");
                return null;
            }

            if (!TrackPlayerSchematicObjectList.ContainsKey(player))
            {
                TrackPlayerSchematicObjectList[player] = new List<SchematicObject>();
            }

            if (TrackPlayerSchematicObjectList[player].Any(x => x.Name == schematicName))
                return null;

            var schematic = ObjectSpawner.SpawnSchematic(schematicName, Vector3.zero, Vector3.zero);

            player.Role.Is(out FpcRole fpc);
            var model = fpc.FirstPersonController.FpcModule.CharacterModelInstance;
            var hitbox = model.Hitboxes.FirstOrDefault(x => x.HitboxType == HitboxType.Headshot);
           
            schematic.transform.localPosition = Vector3.zero;
            schematic.transform.localRotation = Quaternion.identity;

            if (HideForOwner)
            {
                Timing.CallDelayed(4, () =>
                {
                    if (player != null && player.IsConnected)
                        CullingExtensions.DestroySchematic(player, schematic);
                });
            }

            if (HideForOther)
            {
                foreach (LabApi.Features.Wrappers.Player plys in Player.List.Where(x => x != player && x.IsConnected))
                {
                    CullingExtensions.DestroySchematic(plys, schematic);
                }
            }

            TrackPlayerSchematicObjectList[player].Add(schematic);

            RunningCoroutines.Add(Timing.RunCoroutine(TrackPlayer()));
            IEnumerator<float> TrackPlayer()
            {
                while (schematic != null)
                {

                    var pos = hitbox.gameObject.transform.position;
                    var rot = hitbox.gameObject.transform.rotation;

                    schematic.Position = pos;
                    schematic.Rotation = new Quaternion(rot.x, rot.y, rot.z, rot.w);

                    yield return Timing.WaitForOneFrame;
                }
            }

            return schematic;
        }

        private static IEnumerator<float> TrackPlayer(Transform schematic, Transform matchingModelT)
        {
            while (schematic != null)
            {
                var pos = matchingModelT.gameObject.transform.position;
                var rot = matchingModelT.gameObject.transform.rotation;

                schematic.position = pos;
                schematic.rotation = rot;

                yield return Timing.WaitForOneFrame;
            }
        }

        public static SchematicObject AttachCustomModel(Player player, string schematicName, Vector3 offset, bool SetParent = true)
        {
            if (!TrackPlayerSchematicObjectList.ContainsKey(player))
                TrackPlayerSchematicObjectList[player] = new List<SchematicObject>();

            if (TrackPlayerSchematicObjectList[player].Any(x => x.Name == schematicName))
                return null;

            if (!player.Role.Is(out FpcRole fpc))
            {
                Log.Error("This is not FpcRole");
                return null;
            }

            var schematic = ObjectSpawner.SpawnSchematic(schematicName, Vector3.zero, Vector3.zero);

            Timing.CallDelayed(4, () =>
            {
                if (player != null && player.IsConnected)
                    CullingExtensions.DestroySchematic(player, schematic);
            });
            schematic.transform.localPosition = Vector3.zero;
            schematic.transform.localRotation = Quaternion.identity;

            TrackPlayerSchematicObjectList[player].Add(schematic);

            if (SetParent)
                schematic.transform.parent = player.Transform;

            RunningCoroutines.Add(Timing.RunCoroutine(TrackCustomModel(player, schematic, offset, !SetParent)));

            return schematic;
        }
        private static IEnumerator<float> TrackPlayer(Player player, SchematicObject schematic)
        {
            while (schematic != null)
            {
                var pos = player.GameObject.transform.position;
                var rot = player.GameObject.transform.rotation;

                schematic.Position = pos;
                schematic.Rotation = rot;

                yield return Timing.WaitForOneFrame;
            }
        }
        
        private static IEnumerator<float> TrackCustomModel(Player player, SchematicObject schematic, Vector3 offset, bool trackPos)
        {
            Vector3 beforePosition = player.Position; 
            var pos = player.GameObject.transform.position;
            var rot = player.GameObject.transform.rotation;

            schematic.Position = pos + offset;
            schematic.Rotation = rot;
            bool WasMoved;
            float animationspeed = 1;

            while (schematic != null)
            {
                WasMoved = Vector3.Distance(beforePosition, player.Position) > 0.05f;

                foreach (var anim in schematic.AnimationController.Animators)
                {

                    if (WasMoved)
                    {
                        anim.speed = animationspeed;
                    }
                    else if (animationspeed > 0)
                    {
                        var state = anim.GetCurrentAnimatorStateInfo(0);
                        anim.Play(state.fullPathHash, 0, 0f);
                        anim.speed = 0;
                    }
                }

                if (trackPos)
                {
                    pos = player.GameObject.transform.position;
                    rot = player.GameObject.transform.rotation;

                    schematic.Position = pos + offset;
                    schematic.Rotation = rot;
                }

                beforePosition = player.Position;
                yield return Timing.WaitForOneFrame;
            }
        }
        public static void RemovePlayerDecorate(Player player, string schematicName)
        {
            if (TrackPlayerSchematicObjectList.ContainsKey(player))
            {
                var list = TrackPlayerSchematicObjectList[player];
                var toRemove = list.Where(x => x.Name == schematicName).ToList();

                foreach (var sc in toRemove)
                {
                    if (sc != null)
                    {
                        sc.Destroy();
                        list.Remove(sc);
                    }
                }

                if (list.Count == 0)
                    TrackPlayerSchematicObjectList.Remove(player);
            }
        }

        public static void ClearPlayerDecorate(Player player)
        {
            if (TrackPlayerSchematicObjectList.TryGetValue(player, out var schematic))
            {
                foreach (var sc in schematic)
                {
                    if (sc != null)
                        sc.Destroy();
                }
                TrackPlayerSchematicObjectList.Remove(player);
            }
        }

        private static IEnumerator<float> PlayerTrackStart(Player player, SchematicObject sc, HitboxType hitboxType)
        {
            while (Round.InProgress)
            {

                /*
foreach (var players in Player.List)
{
    if (CustomItem.TryGet(players.CurrentItem, out var customItem) &&
        InHandcustomitemids.TryGetValue((uint)customItem.Id, out var schematicName))
    {
        bool alreadyExists = TrackPlayerSchematicObjectList.ContainsKey(players) &&
                             TrackPlayerSchematicObjectList[players].Any(x => x != null && x.Name == schematicName);
        if (!alreadyExists)
        {
            AddPlayerDecorate(players, schematicName);
        }
    }
    else
    {
        // リストにあるすべての schematicName に対して RemovePlayerDecorate を実行
        if (TrackPlayerSchematicObjectList.TryGetValue(players, out var list))
        {
            foreach (var schematic in list.ToList())
            {
                if (schematic != null && InHandcustomitemids.ContainsValue(schematic.Name))
                {
                    RemovePlayerDecorate(players, schematic.Name);
                }
            }
        }
    }

    if (TrackPlayerSchematicObjectList.TryGetValue(players, out var schematics))
    {
        foreach (var sc in schematics)
        {
            if (sc == null) continue;

            players.Role.Is(out FpcRole dummyFpc);
            var model = dummyFpc.FirstPersonController.FpcModule.CharacterModelInstance;

            sc.transform.position = players.Position;
            sc.transform.rotation = model.transform.rotation;
        }
    }
}
*/
                yield return Timing.WaitForOneFrame;
            }
        }

        public static void Reset()
        {
            GlowGameObjectList.Clear();
            SchematicGameObjectList.Clear();
            TrackPlayerItemsList.Clear();
            TrackPlayerSchematicObjectList.Clear();
        }
    }
}