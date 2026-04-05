using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using CustomPlayerEffects;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Roles;
using Exiled.API.Interfaces;
using MEC;
using PlayerRoles.FirstPersonControl;
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using Site02.Commands.SubCommands;
using Site02.RandomEvents;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

namespace Site02.API
{
    public static class MovieEffects
    {
        private static List<CoroutineHandle> RunningCoroutines = new();
        /// <summary>
        /// FeedInDelay が 0 より小さいと無効になります。
        /// </summary>
        /// <param name="player"></param>
        /// <param name="FadeSpeed"></param>
        /// <param name="BlindnessIntensity"></param>
        /// <param name="BrightenDelay"></param>
        /// <param name="FeedBrightenSpeed"></param>
        public static void FadeToBlack(Player player, byte FadeoutSpeed = 10, float FeedInDelay = 1, byte FadeinSpeed = 10)
        {
            if (FadeoutSpeed >= 0)
            {
                RunningCoroutines.Add(Timing.RunCoroutine(black()));
            }
            else
            {
                Log.Error("FadeoutSpeedが設定されていません。");
                return;
            }

            IEnumerator<float> black()
            {
                var role = player.Role.Type;
                byte amount = 0;

                while (player.IsAlive && Round.InProgress && role == player.Role.Type && amount < 100)
                {
                    amount += FadeoutSpeed;
              
                    if (player.GetEffectIntensity<Blindness>() < amount)
                    {
                        player.EnableEffect<Blindness>(amount, FeedInDelay + 0.5f, false);
                    }

                    if (amount >= 100)
                    {
                        if (FeedInDelay >= 0)
                        {
                            Timing.CallDelayed(FeedInDelay, delegate
                            {
                                FadeToBrighten(player, FadeinSpeed);
                            });
                        }
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(0.1f);
                }
            }
        }
        public static void FadeToBrighten(Player player, byte FadeinSpeed = 1)
        {
            RunningCoroutines.Add(Timing.RunCoroutine(black()));

            IEnumerator<float> black()
            {
                var role = player.Role.Type;
                byte amount = 100;

                while (player.IsAlive && Round.InProgress && role == player.Role.Type)
                {
                    amount = (byte)Math.Max(0, amount - FadeinSpeed);

                    player.EnableEffect<Blindness>(amount, 2, false);

                    if (amount == 0)
                    {
                        yield break;
                    }

                    yield return Timing.WaitForSeconds(0.1f);
                }
            }
        }
        private static Dictionary<Player, SavedPlayerInfo> beforeInfo = new();
        public static List<Player> WatchingMoviePlayers { get; private set; } = new();
        public static Dictionary<string, SchematicObject> MovieMap { private get; set; } = new();

        public static void StartMovieAndSceneChange(Player player, Vector3 position, string MERSchematicName, Vector3 SchematicPosition, byte FeedOutSpeed = 20, byte FeedInSpeed = 40, float FeedInDelay = 1)
        {
            Component.Component.DisablerForEv = true;
            WatchingMoviePlayers.Add(player);
            FadeToBlack(player, FeedOutSpeed, FeedInDelay, FeedInSpeed);

            SaveBeforeScenePlayerStatus(player);

            Timing.CallDelayed(FeedInDelay - 0.1f, delegate
            {
                player.Position = position;
                player.EnableEffect<Ensnared>();
                SetPlayerGravityScale(player.ReferenceHub, 0);

                player.CurrentItem = null;
                
                if ((!MovieMap.ContainsKey(MERSchematicName) || MovieMap[MERSchematicName] == null) && MERSchematicName != string.Empty)
                {
                    MovieMap[MERSchematicName] = ObjectSpawner.SpawnSchematic(MERSchematicName, SchematicPosition);
                }
                if (player.Role.Is<FpcRole>(out var fpc))
                {
                    fpc.IsInvisible = true;
                }
            });
        }
        public static void SceneChange(Player player, Vector3 NewPosition, string OldMERSchematicName , string NewMERSchematicName, Vector3 SchematicPosition)
        {
            if (MovieMap.ContainsKey(OldMERSchematicName))
                MovieMap[OldMERSchematicName].Destroy();

            Timing.CallDelayed(0.1f, delegate
            {
                player.Position = NewPosition;
                player.EnableEffect<Ensnared>();
                SetPlayerGravityScale(player.ReferenceHub, 0);
                player.CurrentItem = null;

                MovieMap[NewMERSchematicName] = ObjectSpawner.SpawnSchematic(NewMERSchematicName, SchematicPosition);
            });
        }

        public static void EndMovieScene(Player player, float EndDelay = 0, string MERSchematicName = "")
        {
            Timing.CallDelayed(EndDelay, delegate
            {
                FadeToBlack(player, 20);

                Timing.CallDelayed(0.5f, delegate
                {
                    Component.Component.DisablerForEv = false;
                    WatchingMoviePlayers.Remove(player);
                    RevertPlayerStatus(player);
                    beforeInfo.Remove(player);
                    if (MovieMap.ContainsKey(MERSchematicName))
                        MovieMap[MERSchematicName].Destroy();
                });
            });
        }
        public static void CameraMove(Player player, Vector3 goalPosition, float MoveSpeed, Vector3? LookPosition)
        {
            Timing.CallDelayed(0.5f, delegate
            {
                RunningCoroutines.Add(Timing.RunCoroutine(move()));

                IEnumerator<float> move()
                {
                    while (Round.InProgress && WatchingMoviePlayers.Contains(player))
                    {
                        MoveTowardsPlayer(player, goalPosition, MoveSpeed);

                        if (LookPosition != null)
                        {
                            LookPoint(player, (Vector3)LookPosition);
                        }

                        if (!WatchingMoviePlayers.Contains(player))
                        {
                            yield break;
                        }

                        yield return Timing.WaitForOneFrame;
                    }
                }
            });
        }

        public static void LookPoint(Player player, Vector3 goalPosition)
        {
            if (!player.IsNPC)
            {
                LookAt(player, goalPosition);
            }
        }
        public static void MoveTowardsPlayer(Player player, Vector3 goalPosition, float MoveSpeed)
        {
            var direction = goalPosition - player.Position;
            direction = direction.normalized;
            var velocity = direction * MoveSpeed; 
            
            if (!player.IsNPC)
            {
                player.Position = Vector3.MoveTowards(player.Position, player.Position + velocity * Time.deltaTime, MoveSpeed);
            }
        }
        public static void LookAt(Player player, Vector3 point)
        {
            Vector3 direction = point - player.Position;
            Quaternion quat = Quaternion.LookRotation(direction, Vector3.up);
            FpcMouseLook mouseLook = ((IFpcRole)player.ReferenceHub.roleManager.CurrentRole).FpcModule.MouseLook;
            (float horizontal, float vertical) = Extensions.PlayerExtension.ToClientUShorts(quat);

            float hor = horizontal;
            float ver = vertical;

            mouseLook.CurrentHorizontal = hor; mouseLook.CurrentVertical = ver;
        }

        private static void RevertPlayerStatus(Player player)
        {
            if (player.ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
                return;

            if (!player.Role.Is<FpcRole>(out var role))
                return;

            var info = beforeInfo[player];

            player.DisableEffect<Ensnared>();

            if (beforeInfo.ContainsKey(player))
            {
                role.IsInvisible = info.IsInvisible;
                player.CurrentItem = info.CurrentItem;
                fpcRole.FpcModule.Motor.GravityController.Gravity = info.PlayerGravity;
                player.Position = info.beforePosition;
                player.Rotation = info.beforeRotation;

                if (player.Role.Is<FpcRole>(out var fpc))
                {
                    fpc.IsInvisible = info.IsInvisible;
                }
            }
        }
        private static void SaveBeforeScenePlayerStatus(Player player)
        {
            if (player.ReferenceHub.roleManager.CurrentRole is not IFpcRole fpcRole)
                return;

            if (!player.Role.Is<FpcRole>(out var role))
                return;

            if (!beforeInfo.ContainsKey(player))
            {
                SavedPlayerInfo info = new SavedPlayerInfo()
                {
                    Player = player,
                    CurrentItem = player.CurrentItem,
                    PlayerGravity = fpcRole.FpcModule.Motor.GravityController.Gravity,
                    beforePosition = player.Position,
                    beforeRotation = player.Rotation,
                    IsInvisible = role.IsInvisible,
                };

                beforeInfo.Add(player, info);
            }
        }

        public static void SetPlayerGravityScale(ReferenceHub player, float gravityScale)
        {
            if (player.roleManager.CurrentRole is not IFpcRole fpcRole)
                return;

            FpcGravityController gravCtrl = fpcRole.FpcModule.Motor.GravityController;
            gravCtrl.Gravity = FpcGravityController.DefaultGravity * gravityScale;
        }
    }
    public class SavedPlayerInfo()
    {
        public Player Player { get; set; }
        public Vector3 PlayerGravity { get; set; }
        public Vector3 beforePosition { get; set; }
        public Quaternion beforeRotation { get; set; }
        public Item CurrentItem { get; set; }
        public bool IsInvisible { get; set; } = false;
        public Ensnared EnsnaredDuration { get; set; }
    }
}