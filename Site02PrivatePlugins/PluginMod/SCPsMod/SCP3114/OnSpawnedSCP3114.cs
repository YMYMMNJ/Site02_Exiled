using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;

namespace Site02.PluginMod.SCPsMod.SCP3114
{
    public class OnSpawnedSCP3114
    {
        public const float AliveScp3114InfoRange = 0.75f;
        public const float UnAliveScp3114InfoRange = 10f;
        public static void DealSpawnedSCP3114()
        {
            foreach(var ply in Player.List.Where(x => x.IsAlive))
            {
                ply.InfoViewRange = AliveScp3114InfoRange;
            }
        }
        public static void DealDeSpawnedSCP3114()
        {
            foreach(var ply in Player.List.Where(x => x.IsAlive))
            {
                ply.InfoViewRange = UnAliveScp3114InfoRange;
            }
        }
    }
}
