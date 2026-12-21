using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.ShuttlePodSettings
{
    [HarmonyPatch(typeof(ShipJob_Unload), nameof(ShipJob_Unload.TickInterval))]
    internal static class ShipJobUnloadPatch
    {
        private static readonly MethodInfo DropMethod =
            AccessTools.Method(typeof(ShipJob_Unload), "Drop");

        private static void Prefix(ShipJob_Unload __instance, out int __state)
        {
            __state = GetContentsCount(__instance);
        }

        private static void Postfix(ShipJob_Unload __instance, int __state)
        {
            ModSettingsData settings = ShuttlePodSettingsMod.Data;
            if (settings == null || !settings.unloadShuttleContentsAtOnce || __state < 1)
                return;
            if (__instance.jobState != ShipJobState.Working)
                return;

            TransportShip ship = __instance.transportShip;
            if (ship == null || !ship.ShipExistsAndIsSpawned)
                return;

            CompTransporter transporter = ship.TransporterComp;
            if (transporter == null || transporter.innerContainer == null)
                return;

            int remainingCount = transporter.innerContainer.Count;
            // Continue only if the vanilla call successfully unloaded something.
            if (remainingCount >= __state)
                return;

            if (DropMethod == null)
            {
                Log.Error("[Shuttle & Pod Settings] Could not find ShipJob_Unload.Drop for bulk unloading.");
                return;
            }

            // The final extra attempt lets vanilla end the job after all eligible
            // contents are unloaded, or when only protected passengers remain.
            int maxAdditionalDrops = remainingCount + 1;
            for (int i = 0; i < maxAdditionalDrops; i++)
            {
                if (__instance.jobState != ShipJobState.Working)
                    break;

                int countBefore = transporter.innerContainer.Count;
                try
                {
                    DropMethod.Invoke(__instance, null);
                }
                catch (Exception exception)
                {
                    Log.Error("[Shuttle & Pod Settings] Bulk shuttle unloading failed: " + exception);
                    break;
                }

                if (__instance.jobState != ShipJobState.Working)
                    break;

                // A blocked landing area must not create an endless loop.
                // Vanilla can retry on its next unload interval.
                if (transporter.innerContainer.Count >= countBefore)
                    break;
            }
        }

        private static int GetContentsCount(ShipJob_Unload unloadJob)
        {
            if (unloadJob == null || unloadJob.transportShip == null)
                return -1;
            CompTransporter transporter = unloadJob.transportShip.TransporterComp;
            if (transporter == null || transporter.innerContainer == null)
                return -1;
            return transporter.innerContainer.Count;
        }
    }
}
