using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Enums;
using Exiled.API.Features;
using MEC;
using PlayerRoles;

namespace Site02.Facility
{
    public class CameraScan
    {
        public static int ScanCoolTime { get; set; }
        private static Config config = EventHandler.config;
        public static void ScanCT()
        {
            ScanCoolTime = config.Scanct;
            EventHandler.RunningCoroutines.Add(Timing.RunCoroutine(ScanCount()));
        }
        private static IEnumerator<float> ScanCount()
        {
            while (Round.InProgress)
            {
                Log.Debug($"ScanCT Start");

                if (ScanCoolTime > 0)
                {
                    ScanCoolTime -= 1;
                }
                else
                {
                    int RandomMax = config.randommax + 1;
                    int randomFine = new System.Random().Next(1, RandomMax);
                    ScanCoolTime = config.Scanct + randomFine;

                    var MTF = Exiled.API.Features.Player.List.Where(p => p.Role.Side == Side.Mtf && p.Role.Type != RoleTypeId.Scientist && p.Role.Type != RoleTypeId.FacilityGuard).ToList();

                    if (MTF.Count > 0)
                    {
                        Scan();
                    }
                }

                yield return Timing.WaitForSeconds(1);
            }
        }
        public static void Scan()
        {
            Log.Debug($"Scanning...");
            var AI = Exiled.API.Features.Player.List.Any(p => p.Role.Type == RoleTypeId.Scp079);
            int UnknownSurvivors = Exiled.API.Features.Player.List.Where(p => p.Role.Side == Side.ChaosInsurgency).Count();

            if (AI)
            {
                Cassie.MessageTranslated("Control to Epsilon 11, Camera scan failed. ", translation: "E-11の操作。カメラスキャンに失敗。");
            }
            else if (UnknownSurvivors > 0)
            {
                Cassie.MessageTranslated($"Control to Epsilon 11, Camera scan complete, detected {UnknownSurvivors} Unknown survivors.", translation: $"E-11の操作。カメラスキャンが完了。{UnknownSurvivors}体の不明な生存者を検出。");
            }
            else
            {
                Cassie.MessageTranslated($"Control to Epsilon 11, Camera scan complete, No detected Unknown survivors.", translation: "E-11の操作。カメラスキャンが完了。不明な生存者は検出されませんでした。");
            }
        }

    }
}
