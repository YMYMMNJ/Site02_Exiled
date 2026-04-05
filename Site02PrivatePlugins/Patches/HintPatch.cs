using Exiled.API.Features;
using HarmonyLib;
using Hints;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using Site02.Info;
using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;

namespace Site02.Patches
{
    public static class HintPatcher
    {
        public static Harmony Harmony { get; private set; }
        public static void Patch()
        {
            Harmony = new Harmony("HintHarmony" + Guid.NewGuid());

            //Unpatch all other patches
            MethodInfo hintDisplayMethod = typeof(Hints.HintDisplay).GetMethod(nameof(Hints.HintDisplay.Show));
            MethodInfo sendHintMethod1 = typeof(LabApi.Features.Wrappers.Player).GetMethod(nameof(LabApi.Features.Wrappers.Player.SendHint), new[] { typeof(string), typeof(float) });
            MethodInfo sendHintMethod2 = typeof(LabApi.Features.Wrappers.Player).GetMethod(nameof(LabApi.Features.Wrappers.Player.SendHint), new[] { typeof(string), typeof(Hints.HintEffect[]), typeof(float) });
            Harmony.Unpatch(hintDisplayMethod, HarmonyPatchType.All);
            Harmony.Unpatch(sendHintMethod1, HarmonyPatchType.All);
            Harmony.Unpatch(sendHintMethod2, HarmonyPatchType.All);

            Type patchType = typeof(HintPatches);
            
            
            // Patch the method
            Harmony.Patch(hintDisplayMethod, new HarmonyMethod(patchType.GetMethod(nameof(HintPatches.HintDisplayPatch))));
            Harmony.Patch(sendHintMethod1, new HarmonyMethod(patchType.GetMethod(nameof(HintPatches.SendHintPatch1))));
            Harmony.Patch(sendHintMethod2, new HarmonyMethod(patchType.GetMethod(nameof(HintPatches.SendHintPatch2))));
            

            //Exiled methods
            MethodInfo showHintMethod1 = typeof(Exiled.API.Features.Player).GetMethod(nameof(Exiled.API.Features.Player.ShowHint), new[] { typeof(string), typeof(float) });
            MethodInfo showHintMethod2 = typeof(Exiled.API.Features.Player).GetMethod(nameof(Exiled.API.Features.Player.ShowHint), new[] { typeof(Exiled.API.Features.Hint) });

            Harmony.Unpatch(showHintMethod1, HarmonyPatchType.All);
            Harmony.Unpatch(showHintMethod2, HarmonyPatchType.All);

            MethodInfo exiledHintPatch1 = patchType.GetMethod(nameof(HintPatches.ExiledHintPatch1));
            MethodInfo exiledHintPatch2 = patchType.GetMethod(nameof(HintPatches.ExiledHintPatch2));
            Harmony.Patch(showHintMethod1, new HarmonyMethod(exiledHintPatch1));
            Harmony.Patch(showHintMethod2, new HarmonyMethod(exiledHintPatch2));

            Log.Info("Hint patched");
        }
        public static void Unpatch()
        {
            Harmony?.UnpatchAll();
        }
    }
    public static class HintPatches
    {
        public static bool HintDisplayPatch(ref Hints.Hint hint, ref HintDisplay __instance)
        {
            try
            {
                if (hint is TextHint textHint && ReferenceHub.TryGetHubNetID(__instance.connectionToClient.identity.netId, out ReferenceHub referenceHub))
                {
                    string assemblyName = Assembly.GetCallingAssembly().FullName;
                    string content = textHint.Text;
                    float duration = textHint.DurationScalar;

                    return true;
                }
            }
            catch (Exception ex)
            {

            }

            return false;
        }

        public static bool SendHintPatch1(ref string text, ref float duration, ref LabApi.Features.Wrappers.Player __instance)
        {
            try
            {
                if (ExInfo.ShowBaseHint)
                {
                    ExInfo.ShowBaseHint = false;
                    return true;
                }

                string assemblyName = Assembly.GetCallingAssembly().FullName;
                if (InfoAPI.IsShouldShow(__instance))
                {
                    __instance.ShowNotice(text, duration);                    
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {

            }

            return false;
        }

        public static bool SendHintPatch2(ref string text, ref HintEffect[] effects, ref float duration, ref LabApi.Features.Wrappers.Player __instance)
        {
            try
            {
                if (ExInfo.ShowBaseHint)
                {
                    ExInfo.ShowBaseHint = false;
                    return true;
                }

                string assemblyName = Assembly.GetCallingAssembly().FullName;
                if (InfoAPI.IsShouldShow(__instance))
                {
                    __instance.ShowNotice(text, duration);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {

            }

            return false;
        }

        public static bool ExiledHintPatch1(ref string message, ref float duration, ref Exiled.API.Features.Player __instance)
        {
            try
            {
                if (ExInfo.ShowBaseHint)
                {
                    ExInfo.ShowBaseHint = false;
                    return true;
                }

                string assemblyName = Assembly.GetCallingAssembly().FullName;
                if (InfoAPI.IsShouldShow(__instance))
                {
                    __instance.ShowNotice(message, duration);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }

            return true;
        }

        public static bool ExiledHintPatch2(ref Exiled.API.Features.Hint hint, ref Exiled.API.Features.Player __instance)
        {
            try
            {
                if (ExInfo.ShowBaseHint)
                {
                    ExInfo.ShowBaseHint = false;
                    return true;
                }

                string assemblyName = Assembly.GetCallingAssembly().FullName;
                if (InfoAPI.IsShouldShow(__instance))
                {
                    __instance.ShowNotice(hint.Content, hint.Duration);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }

            return false;
        }
    }

}
