using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Enums;
using Exiled.API.Features;
using UnityEngine;
using APIPlayer = Exiled.API.Features.Player;

namespace Site02.API
{
    public class RandomSelectPropsSpawnPoint
    {
        public RoomType RoomType { get; private set; }
        public Vector3 Position { get; private set; }
        public Vector3 TransformedPoint 
        { get
            {
                return Room.Get(RoomType).Transform.TransformPoint(Position);
            }
        }

        private static readonly (RoomType room, Vector3 pos)[] SpawnPoints =
        {
            (RoomType.LczAirlock, new Vector3(-2.1f, 0.3f, -4.8f)), 
            (RoomType.LczGlassBox, new Vector3(-0.7f, 0.3f, 6.65f)),
            (RoomType.LczArmory, new Vector3(-6.7f, 0.3f, -1.25f)),
            (RoomType.LczPlants, new Vector3(0.9f, 0.3f, -5.28f)),

            (RoomType.HczCrossRoomWater, new Vector3(-2.5f, 0.2f, 5.7f)),
            (RoomType.HczCrossRoomWater, new Vector3(1.4f, 0.2f, -6.9f)),
            
            (RoomType.HczStraightPipeRoom, new Vector3(-3.5f, 5.5f, 3.75f)),

            (RoomType.HczHid, new Vector3(-1.25f, 5.8f, -2.27f)),
            (RoomType.HczHid, new Vector3(-6.9f, 5f, 6.67f)),
            (RoomType.HczHid, new Vector3(0.85f, 0.3f, -5.5f)),

            (RoomType.Hcz049, new Vector3(3.5f, 89.4f, -11)),
            (RoomType.Hcz049, new Vector3(-1f, 89.4f, 7.1f)),

            (RoomType.Hcz106, new Vector3(19.5f, 0.3f, 2.65f)),
            (RoomType.Hcz106, new Vector3(21.9f, 0.3f, -4.5f)),
            (RoomType.Hcz106, new Vector3(-3.8f, 0.65f, 2.85f)),

            (RoomType.Hcz127, new Vector3(-0.75f, 0.3f, -2.2f)),

            (RoomType.HczServerRoom, new Vector3(6.4f, -4f, 0.9f)),
            (RoomType.HczServerRoom, new Vector3(5.9f, 0.3f, 3.2f)),

            (RoomType.HczTestRoom, new Vector3(1.55f, 0.3f, -5.1f)),

            (RoomType.HczNuke, new Vector3(3.3f, 0.3f, 6.7f)),
            (RoomType.HczNuke, new Vector3(12.5f, -70.65f, 12f)),
            (RoomType.HczNuke, new Vector3(12.5f, -75.15f, -0.9f)),
            (RoomType.HczNuke, new Vector3(-9, -72, -2.8f)),

            (RoomType.HczIntersectionJunk, new Vector3(-1, 0.3f, 1.9f)),
            (RoomType.HczIntersectionJunk, new Vector3(-5.55f, 0.3f, -2.7f)),

            (RoomType.HczCornerDeep, new Vector3(-2f, 0.3f, 1.25f)),

            (RoomType.EzDownstairsPcs, new Vector3(6.35f, 0.3f, 6.2f)),
            (RoomType.EzDownstairsPcs, new Vector3(2.07f, 0.3f, -4.5f)),

            (RoomType.EzCafeteria, new Vector3(-1, 0.3f, 0.5f)),
            (RoomType.EzCafeteria, new Vector3(2f, 0.3f, -3.4f)),

            (RoomType.EzUpstairsPcs, new Vector3(-2.28f, 0.3f, -6.87f)),

            (RoomType.EzPcs, new Vector3(-2.7f, 0.2f, -6.82f)),

            (RoomType.EzVent, new Vector3(-3.3f, 0.3f, -3.2f)),
            (RoomType.EzVent, new Vector3(-3.9f, 0.3f, -1.5f)),

            (RoomType.Surface, new Vector3(28.27f, -8.8f, -28.1f)),
            (RoomType.Surface, new Vector3(132.6f, -11.8f, 24.77f)),
        };

        private static readonly HashSet<int> UsedIndices = new();

        public static RandomSelectPropsSpawnPoint SelectRandomSpawnPoint()
        {
            if (UsedIndices.Count >= SpawnPoints.Length)
                UsedIndices.Clear();

            int index;
            do
            {
                index = UnityEngine.Random.Range(0, SpawnPoints.Length);
            }
            while (UsedIndices.Contains(index));

            UsedIndices.Add(index);

            var choice = SpawnPoints[index];
            var room = Room.Get(choice.room);

            if (room == null)
                return SelectRandomSpawnPoint();

            return new RandomSelectPropsSpawnPoint
            {
                RoomType = choice.room,
                Position = choice.pos
            };
        }
    }
}
