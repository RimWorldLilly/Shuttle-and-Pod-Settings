using Verse;

namespace Lilly.ShuttlePodSettings
{
    public sealed class ModSettingsData : ModSettings
    {
        // Cargo capacities (kg)
        public bool enableImperialShuttleCapacity = true;
        public float imperialShuttleCapacityKg = 2000f;

        public bool enableOtherShuttleCapacity;
        public float otherShuttleCapacityKg = 2000f;

        public bool enablePodCapacity;
        public float podCapacityKg = 1000f;

        // When enabled, our configured value wins over CompTransporter.massCapacityOverride.
        public bool overrideQuestMassCapacity;

        // Launchable properties shared by transporter-based shuttles and pods.
        public bool enableFixedLaunchDistance;
        public int fixedLaunchDistanceMax = 1000;

        public bool enableFuelPerTile;
        public float fuelPerTile = 2.25f;

        public bool enableMinimumFuelCost;
        public float minimumFuelCost;

        public bool enableLaunchCooldown;
        public int launchCooldownTicks;

        // Ignore weather and active game-condition restrictions that specifically block shuttle launch.
        public bool ignoreShuttleWeatherLaunchRestrictions;

        // TransportShipDef range used by shuttle ship jobs and shuttle return travel.
        public bool enableTransportShipRange;
        public int transportShipMaxLaunchDistance = 70;

        // Shuttle-owned refuelable components.
        public bool enableShuttleFuelCapacity;
        public float shuttleFuelCapacity = 500f;

        public bool enableShuttleFuelConsumptionRate;
        public float shuttleFuelConsumptionRate = 1f;

        public bool enableShuttleRainFuelConsumption;
        public float shuttleRainFuelConsumption;

        public bool enableShuttleAutoRefuelPercent;
        public float shuttleAutoRefuelPercent = 0.3f;

        // External fuel-port buildings used by transport pods.
        public bool enableFuelPortCapacity;
        public float fuelPortCapacity = 1000f;

        public bool enableFuelPortConsumptionRate;
        public float fuelPortConsumptionRate = 1f;

        public bool enableFuelPortAutoRefuelPercent;
        public float fuelPortAutoRefuelPercent = 0.3f;

        // When enabled, unload all eligible shuttle contents during the same unload tick.
        public bool unloadShuttleContentsAtOnce;

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look(ref enableImperialShuttleCapacity, "enableImperialShuttleCapacity", true);
            Scribe_Values.Look(ref imperialShuttleCapacityKg, "imperialShuttleCapacityKg", 2000f);
            Scribe_Values.Look(ref enableOtherShuttleCapacity, "enableOtherShuttleCapacity", false);
            Scribe_Values.Look(ref otherShuttleCapacityKg, "otherShuttleCapacityKg", 2000f);
            Scribe_Values.Look(ref enablePodCapacity, "enablePodCapacity", false);
            Scribe_Values.Look(ref podCapacityKg, "podCapacityKg", 1000f);
            Scribe_Values.Look(ref overrideQuestMassCapacity, "overrideQuestMassCapacity", false);

            Scribe_Values.Look(ref enableFixedLaunchDistance, "enableFixedLaunchDistance", false);
            Scribe_Values.Look(ref fixedLaunchDistanceMax, "fixedLaunchDistanceMax", 1000);
            Scribe_Values.Look(ref enableFuelPerTile, "enableFuelPerTile", false);
            Scribe_Values.Look(ref fuelPerTile, "fuelPerTile", 2.25f);
            Scribe_Values.Look(ref enableMinimumFuelCost, "enableMinimumFuelCost", false);
            Scribe_Values.Look(ref minimumFuelCost, "minimumFuelCost", 0f);
            Scribe_Values.Look(ref enableLaunchCooldown, "enableLaunchCooldown", false);
            Scribe_Values.Look(ref launchCooldownTicks, "launchCooldownTicks", 0);
            Scribe_Values.Look(ref ignoreShuttleWeatherLaunchRestrictions, "ignoreShuttleWeatherLaunchRestrictions", false);
            Scribe_Values.Look(ref enableTransportShipRange, "enableTransportShipRange", false);
            Scribe_Values.Look(ref transportShipMaxLaunchDistance, "transportShipMaxLaunchDistance", 70);

            Scribe_Values.Look(ref enableShuttleFuelCapacity, "enableShuttleFuelCapacity", false);
            Scribe_Values.Look(ref shuttleFuelCapacity, "shuttleFuelCapacity", 500f);
            Scribe_Values.Look(ref enableShuttleFuelConsumptionRate, "enableShuttleFuelConsumptionRate", false);
            Scribe_Values.Look(ref shuttleFuelConsumptionRate, "shuttleFuelConsumptionRate", 1f);
            Scribe_Values.Look(ref enableShuttleRainFuelConsumption, "enableShuttleRainFuelConsumption", false);
            Scribe_Values.Look(ref shuttleRainFuelConsumption, "shuttleRainFuelConsumption", 0f);
            Scribe_Values.Look(ref enableShuttleAutoRefuelPercent, "enableShuttleAutoRefuelPercent", false);
            Scribe_Values.Look(ref shuttleAutoRefuelPercent, "shuttleAutoRefuelPercent", 0.3f);

            Scribe_Values.Look(ref enableFuelPortCapacity, "enableFuelPortCapacity", false);
            Scribe_Values.Look(ref fuelPortCapacity, "fuelPortCapacity", 1000f);
            Scribe_Values.Look(ref enableFuelPortConsumptionRate, "enableFuelPortConsumptionRate", false);
            Scribe_Values.Look(ref fuelPortConsumptionRate, "fuelPortConsumptionRate", 1f);
            Scribe_Values.Look(ref enableFuelPortAutoRefuelPercent, "enableFuelPortAutoRefuelPercent", false);
            Scribe_Values.Look(ref fuelPortAutoRefuelPercent, "fuelPortAutoRefuelPercent", 0.3f);
            Scribe_Values.Look(ref unloadShuttleContentsAtOnce, "unloadShuttleContentsAtOnce", false);

            imperialShuttleCapacityKg = PositiveOrDefault(imperialShuttleCapacityKg, 2000f);
            otherShuttleCapacityKg = PositiveOrDefault(otherShuttleCapacityKg, 2000f);
            podCapacityKg = PositiveOrDefault(podCapacityKg, 1000f);
            fixedLaunchDistanceMax = fixedLaunchDistanceMax < -1 ? -1 : fixedLaunchDistanceMax;
            fuelPerTile = PositiveOrDefault(fuelPerTile, 2.25f);
            minimumFuelCost = NonNegative(minimumFuelCost);
            launchCooldownTicks = NonNegative(launchCooldownTicks);
            transportShipMaxLaunchDistance = transportShipMaxLaunchDistance < -1 ? -1 : transportShipMaxLaunchDistance;
            shuttleFuelCapacity = NonNegative(shuttleFuelCapacity);
            shuttleFuelConsumptionRate = NonNegative(shuttleFuelConsumptionRate);
            shuttleRainFuelConsumption = NonNegative(shuttleRainFuelConsumption);
            shuttleAutoRefuelPercent = Clamp01(shuttleAutoRefuelPercent);
            fuelPortCapacity = NonNegative(fuelPortCapacity);
            fuelPortConsumptionRate = NonNegative(fuelPortConsumptionRate);
            fuelPortAutoRefuelPercent = Clamp01(fuelPortAutoRefuelPercent);
        }

        private static float PositiveOrDefault(float value, float fallback)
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
