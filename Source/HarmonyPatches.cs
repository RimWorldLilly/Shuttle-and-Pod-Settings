using HarmonyLib;
using RimWorld;

namespace Lilly.ShuttlePodSettings
{
    [HarmonyPatch(typeof(CompTransporter), "MassCapacity", MethodType.Getter)]
    internal static class CompTransporter_MassCapacity_Patch
    {
        private static bool Prefix(CompTransporter __instance, ref float __result)
        {
            if (DefSettingsController.TryGetRuntimeCapacity(__instance, out float configuredCapacity))
            {
                __result = configuredCapacity;
                return false;
            }

            return true;
        }
    }
}
