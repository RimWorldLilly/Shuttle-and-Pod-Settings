using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.ShuttlePodSettings
{
    /// <summary>
    /// Optionally bypasses only the vanilla weather and game-condition checks
    /// that explicitly prevent a player shuttle from launching.
    /// Pilot, loading, roof, fuel, mass, range and cooldown checks remain intact.
    /// </summary>
    [HarmonyPatch(typeof(CompShuttle), nameof(CompShuttle.CanLaunch), MethodType.Getter)]
    internal static class CompShuttle_WeatherLaunchRestrictionPatch
    {
        private static void Postfix(CompShuttle __instance, ref AcceptanceReport __result)
        {
            ModSettingsData settings = ShuttlePodSettingsMod.Data;
            if (settings == null || !settings.ignoreShuttleWeatherLaunchRestrictions ||
                __result.Accepted || __instance == null || __instance.parent == null ||
                !__instance.parent.Spawned || __instance.parent.Map == null)
            {
                return;
            }

            Map map = __instance.parent.Map;
            WeatherDef weather = map.weatherManager.CurWeatherPerceived;
            if (weather != null && weather.preventsShuttleLaunch &&
                __result.Reason == weather.LabelCap.ToString())
            {
                __result = AcceptanceReport.WasAccepted;
                return;
            }

            foreach (GameCondition condition in map.GameConditionManager.ActiveConditions)
            {
                if (condition != null && condition.def != null &&
                    condition.def.preventShuttleLaunch &&
                    __result.Reason == condition.LabelCap.ToString())
                {
                    __result = AcceptanceReport.WasAccepted;
                    return;
                }
            }
        }
    }
}
