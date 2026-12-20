using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace Lilly.ShuttlePodSettings
{
    internal static class DefSettingsController
    {
        private sealed class LaunchableDefaults
        {
            public int FixedLaunchDistanceMax;
            public float FuelPerTile;
            public float MinFuelCost;
            public int CooldownTicks;
        }

        private sealed class RefuelableDefaults
        {
            public float FuelCapacity;
            public float FuelConsumptionRate;
            public float FuelConsumptionPerTickInRain;
            public float AutoRefuelPercent;
        }

        private static readonly Dictionary<CompProperties_Transporter, float> transporterDefaults =
            new Dictionary<CompProperties_Transporter, float>();

        private static readonly Dictionary<CompProperties_Launchable, LaunchableDefaults> launchableDefaults =
            new Dictionary<CompProperties_Launchable, LaunchableDefaults>();

        private static readonly Dictionary<CompProperties_Refuelable, RefuelableDefaults> refuelableDefaults =
            new Dictionary<CompProperties_Refuelable, RefuelableDefaults>();

        private static readonly Dictionary<TransportShipDef, int> transportShipDefaults =
            new Dictionary<TransportShipDef, int>();

        private static bool defaultsCaptured;

        public static void CaptureDefaultsAndApply()
        {
            CaptureDefaults();
            ApplyCurrentSettings();
        }

        public static void ApplyCurrentSettings()
        {
            ModSettingsData settings = ShuttlePodSettingsMod.Data;
            if (settings == null)
                return;

            CaptureDefaults();
            RestoreDefaults();

            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.comps == null)
                    continue;

                bool isShuttle = IsShuttleDef(def);
                bool hasTransporter = false;

                for (int i = 0; i < def.comps.Count; i++)
                {
                    CompProperties_Transporter transporter = def.comps[i] as CompProperties_Transporter;
                    if (transporter == null)
                        continue;

                    hasTransporter = true;

                    if (IsImperialShuttle(def) && settings.enableImperialShuttleCapacity)
                        transporter.massCapacity = Positive(settings.imperialShuttleCapacityKg, 2000f);
                    else if (isShuttle && !IsImperialShuttle(def) && settings.enableOtherShuttleCapacity)
                        transporter.massCapacity = Positive(settings.otherShuttleCapacityKg, 2000f);
                    else if (!isShuttle && settings.enablePodCapacity)
                        transporter.massCapacity = Positive(settings.podCapacityKg, 1000f);
                }

                if (hasTransporter)
                {
                    for (int i = 0; i < def.comps.Count; i++)
                    {
                        CompProperties_Launchable launchable = def.comps[i] as CompProperties_Launchable;
                        if (launchable == null)
                            continue;

                        if (settings.enableFixedLaunchDistance)
                            launchable.fixedLaunchDistanceMax = settings.fixedLaunchDistanceMax < -1 ? -1 : settings.fixedLaunchDistanceMax;

                        if (settings.enableFuelPerTile)
                            launchable.fuelPerTile = Positive(settings.fuelPerTile, 2.25f);

                        if (settings.enableMinimumFuelCost)
                            launchable.minFuelCost = NonNegative(settings.minimumFuelCost);

                        if (settings.enableLaunchCooldown)
                            launchable.cooldownTicks = NonNegative(settings.launchCooldownTicks);
                    }
                }

                bool isFuelPort = def.building != null && def.building.hasFuelingPort;
                for (int i = 0; i < def.comps.Count; i++)
                {
                    CompProperties_Refuelable refuelable = def.comps[i] as CompProperties_Refuelable;
                    if (refuelable == null)
                        continue;

                    if (hasTransporter && isShuttle)
                    {
                        if (settings.enableShuttleFuelCapacity)
                            refuelable.fuelCapacity = NonNegative(settings.shuttleFuelCapacity);

                        if (settings.enableShuttleFuelConsumptionRate)
                            refuelable.fuelConsumptionRate = NonNegative(settings.shuttleFuelConsumptionRate);

                        if (settings.enableShuttleRainFuelConsumption)
                            refuelable.fuelConsumptionPerTickInRain = NonNegative(settings.shuttleRainFuelConsumption);

                        if (settings.enableShuttleAutoRefuelPercent)
                            refuelable.autoRefuelPercent = Clamp01(settings.shuttleAutoRefuelPercent);
                    }
                    else if (isFuelPort)
                    {
                        if (settings.enableFuelPortCapacity)
                            refuelable.fuelCapacity = NonNegative(settings.fuelPortCapacity);

                        if (settings.enableFuelPortConsumptionRate)
                            refuelable.fuelConsumptionRate = NonNegative(settings.fuelPortConsumptionRate);

                        if (settings.enableFuelPortAutoRefuelPercent)
                            refuelable.autoRefuelPercent = Clamp01(settings.fuelPortAutoRefuelPercent);
                    }
                }
            }

            if (settings.enableTransportShipRange)
            {
                int range = settings.transportShipMaxLaunchDistance < -1 ? -1 : settings.transportShipMaxLaunchDistance;
                foreach (TransportShipDef shipDef in DefDatabase<TransportShipDef>.AllDefsListForReading)
                    shipDef.maxLaunchDistance = range;
            }
        }

        public static bool TryGetRuntimeCapacity(CompTransporter transporter, out float capacity)
        {
            capacity = 0f;

            ModSettingsData settings = ShuttlePodSettingsMod.Data;
            if (settings == null || !settings.overrideQuestMassCapacity || transporter == null || transporter.parent == null)
                return false;

            ThingDef def = transporter.parent.def;
            if (def == null)
                return false;

            if (IsImperialShuttle(def) && settings.enableImperialShuttleCapacity)
            {
                capacity = Positive(settings.imperialShuttleCapacityKg, 2000f);
                return true;
            }

            if (IsShuttleDef(def) && !IsImperialShuttle(def) && settings.enableOtherShuttleCapacity)
            {
                capacity = Positive(settings.otherShuttleCapacityKg, 2000f);
                return true;
            }

            if (!IsShuttleDef(def) && HasTransporter(def) && settings.enablePodCapacity)
            {
                capacity = Positive(settings.podCapacityKg, 1000f);
                return true;
            }

            return false;
        }

        private static void CaptureDefaults()
        {
            if (defaultsCaptured)
                return;

            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.comps == null)
                    continue;

                for (int i = 0; i < def.comps.Count; i++)
                {
                    CompProperties_Transporter transporter = def.comps[i] as CompProperties_Transporter;
                    if (transporter != null && !transporterDefaults.ContainsKey(transporter))
                        transporterDefaults.Add(transporter, transporter.massCapacity);

                    CompProperties_Launchable launchable = def.comps[i] as CompProperties_Launchable;
                    if (launchable != null && !launchableDefaults.ContainsKey(launchable))
                    {
                        launchableDefaults.Add(launchable, new LaunchableDefaults
                        {
                            FixedLaunchDistanceMax = launchable.fixedLaunchDistanceMax,
                            FuelPerTile = launchable.fuelPerTile,
                            MinFuelCost = launchable.minFuelCost,
                            CooldownTicks = launchable.cooldownTicks
                        });
                    }

                    CompProperties_Refuelable refuelable = def.comps[i] as CompProperties_Refuelable;
                    if (refuelable != null && !refuelableDefaults.ContainsKey(refuelable))
                    {
                        refuelableDefaults.Add(refuelable, new RefuelableDefaults
                        {
                            FuelCapacity = refuelable.fuelCapacity,
                            FuelConsumptionRate = refuelable.fuelConsumptionRate,
                            FuelConsumptionPerTickInRain = refuelable.fuelConsumptionPerTickInRain,
                            AutoRefuelPercent = refuelable.autoRefuelPercent
                        });
                    }
                }
            }

            foreach (TransportShipDef shipDef in DefDatabase<TransportShipDef>.AllDefsListForReading)
            {
                if (!transportShipDefaults.ContainsKey(shipDef))
                    transportShipDefaults.Add(shipDef, shipDef.maxLaunchDistance);
            }

            defaultsCaptured = true;
        }

        private static void RestoreDefaults()
        {
            foreach (KeyValuePair<CompProperties_Transporter, float> pair in transporterDefaults)
                pair.Key.massCapacity = pair.Value;

            foreach (KeyValuePair<CompProperties_Launchable, LaunchableDefaults> pair in launchableDefaults)
            {
                pair.Key.fixedLaunchDistanceMax = pair.Value.FixedLaunchDistanceMax;
                pair.Key.fuelPerTile = pair.Value.FuelPerTile;
                pair.Key.minFuelCost = pair.Value.MinFuelCost;
                pair.Key.cooldownTicks = pair.Value.CooldownTicks;
            }

            foreach (KeyValuePair<CompProperties_Refuelable, RefuelableDefaults> pair in refuelableDefaults)
            {
                pair.Key.fuelCapacity = pair.Value.FuelCapacity;
                pair.Key.fuelConsumptionRate = pair.Value.FuelConsumptionRate;
                pair.Key.fuelConsumptionPerTickInRain = pair.Value.FuelConsumptionPerTickInRain;
                pair.Key.autoRefuelPercent = pair.Value.AutoRefuelPercent;
            }

            foreach (KeyValuePair<TransportShipDef, int> pair in transportShipDefaults)
                pair.Key.maxLaunchDistance = pair.Value;
        }

        private static bool IsImperialShuttle(ThingDef def)
        {
            return def == ThingDefOf.Shuttle;
        }

        private static bool IsShuttleDef(ThingDef def)
        {
            return IsImperialShuttle(def) || HasComponent<CompShuttle>(def);
        }

        private static bool HasTransporter(ThingDef def)
        {
            return HasComponent<CompTransporter>(def);
        }

        private static bool HasComponent<TComp>(ThingDef def) where TComp : ThingComp
        {
            if (def == null || def.comps == null)
                return false;

            for (int i = 0; i < def.comps.Count; i++)
            {
                Type compClass = def.comps[i].compClass;
                if (compClass != null && typeof(TComp).IsAssignableFrom(compClass))
                    return true;
            }

            return false;
        }

        private static float Positive(float value, float fallback)
        {
            return value > 0f ? value : fallback;
        }

        private static float NonNegative(float value)
        {
            return value < 0f ? 0f : value;
        }

        private static int NonNegative(int value)
        {
            return value < 0 ? 0 : value;
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }
    }
}
