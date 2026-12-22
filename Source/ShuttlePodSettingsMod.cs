using System;
using System.Reflection;
using System.Globalization;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.ShuttlePodSettings
{
    public sealed class ShuttlePodSettingsMod : Mod
    {
        public static ModSettingsData Data { get; private set; }

        private Vector2 scrollPosition;

        private string imperialCapacityBuffer = "2000";
        private string otherShuttleCapacityBuffer = "2000";
        private string podCapacityBuffer = "1000";
        private string fixedLaunchDistanceBuffer = "1000";
        private string fuelPerTileBuffer = "2.25";
        private string minimumFuelCostBuffer = "0";
        private string launchCooldownBuffer = "0";
        private string transportShipRangeBuffer = "70";
        private string shuttleFuelCapacityBuffer = "500";
        private string shuttleFuelConsumptionBuffer = "1";
        private string shuttleRainConsumptionBuffer = "0";
        private string shuttleAutoRefuelBuffer = "0.3";
        private string fuelPortCapacityBuffer = "1000";
        private string fuelPortConsumptionBuffer = "1";
        private string fuelPortAutoRefuelBuffer = "0.3";

        public ShuttlePodSettingsMod(ModContentPack content) : base(content)
        {
            Data = GetSettings<ModSettingsData>();
            InitializeNumericBuffers();

            try
            {
                var harmony = new Harmony("Lilly.ShuttlePodSettings");
                harmony.PatchAll(Assembly.GetExecutingAssembly());
            }
            catch (Exception exception)
            {
                Log.Error("[Shuttle & Pod Settings] Failed to apply Harmony patches: " + exception);
            }

            LongEventHandler.ExecuteWhenFinished(DefSettingsController.CaptureDefaultsAndApply);
        }

        public override string SettingsCategory()
        {
            return "Shuttle & Pod Settings";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            base.DoSettingsWindowContents(inRect);

            Rect viewRect = new Rect(0f, 0f, inRect.width - 18f, 1900f);
            Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(viewRect);

            listing.Label("SPS_Intro".Translate());
            listing.GapLine();

            listing.Label("SPS_CargoSection".Translate());
            listing.CheckboxLabeled("SPS_EnableImperialCapacity".Translate(), ref Data.enableImperialShuttleCapacity);
            if (Data.enableImperialShuttleCapacity)
                DrawFloatField(listing, "SPS_ImperialCapacity".Translate(), ref Data.imperialShuttleCapacityKg, ref imperialCapacityBuffer, "SPS_CapacityTip".Translate());

            listing.CheckboxLabeled("SPS_EnableOtherShuttleCapacity".Translate(), ref Data.enableOtherShuttleCapacity);
            if (Data.enableOtherShuttleCapacity)
                DrawFloatField(listing, "SPS_OtherShuttleCapacity".Translate(), ref Data.otherShuttleCapacityKg, ref otherShuttleCapacityBuffer, "SPS_CapacityTip".Translate());

            listing.CheckboxLabeled("SPS_EnablePodCapacity".Translate(), ref Data.enablePodCapacity);
            if (Data.enablePodCapacity)
                DrawFloatField(listing, "SPS_PodCapacity".Translate(), ref Data.podCapacityKg, ref podCapacityBuffer, "SPS_CapacityTip".Translate());

            listing.CheckboxLabeled("SPS_OverrideQuestMassCapacity".Translate(), ref Data.overrideQuestMassCapacity);
            listing.Label("SPS_OverrideQuestMassCapacityTip".Translate());
            listing.GapLine();

            listing.Label("SPS_LaunchSection".Translate());
            listing.CheckboxLabeled("SPS_EnableFixedLaunchDistance".Translate(), ref Data.enableFixedLaunchDistance);
            if (Data.enableFixedLaunchDistance)
                DrawIntField(listing, "SPS_FixedLaunchDistance".Translate(), ref Data.fixedLaunchDistanceMax, ref fixedLaunchDistanceBuffer, "SPS_UnlimitedDistanceTip".Translate(), -1f);

            listing.CheckboxLabeled("SPS_EnableTransportShipRange".Translate(), ref Data.enableTransportShipRange);
            if (Data.enableTransportShipRange)
                DrawIntField(listing, "SPS_TransportShipRange".Translate(), ref Data.transportShipMaxLaunchDistance, ref transportShipRangeBuffer, "SPS_UnlimitedDistanceTip".Translate(), -1f);

            listing.CheckboxLabeled("SPS_EnableFuelPerTile".Translate(), ref Data.enableFuelPerTile);
            if (Data.enableFuelPerTile)
                DrawFloatField(listing, "SPS_FuelPerTile".Translate(), ref Data.fuelPerTile, ref fuelPerTileBuffer, "SPS_FuelPerTileTip".Translate());

            listing.CheckboxLabeled("SPS_EnableMinimumFuelCost".Translate(), ref Data.enableMinimumFuelCost);
            if (Data.enableMinimumFuelCost)
                DrawFloatField(listing, "SPS_MinimumFuelCost".Translate(), ref Data.minimumFuelCost, ref minimumFuelCostBuffer, "SPS_MinimumFuelCostTip".Translate());

            listing.CheckboxLabeled("SPS_EnableLaunchCooldown".Translate(), ref Data.enableLaunchCooldown);
            if (Data.enableLaunchCooldown)
                DrawIntField(listing, "SPS_LaunchCooldown".Translate(), ref Data.launchCooldownTicks, ref launchCooldownBuffer, "SPS_CooldownTip".Translate());

            listing.CheckboxLabeled("SPS_IgnoreShuttleWeatherLaunchRestrictions".Translate(), ref Data.ignoreShuttleWeatherLaunchRestrictions);
            listing.Label("SPS_IgnoreShuttleWeatherLaunchRestrictionsTip".Translate());
            listing.GapLine();

            listing.Label("SPS_ShuttleFuelSection".Translate());
            listing.CheckboxLabeled("SPS_EnableShuttleFuelCapacity".Translate(), ref Data.enableShuttleFuelCapacity);
            if (Data.enableShuttleFuelCapacity)
                DrawFloatField(listing, "SPS_ShuttleFuelCapacity".Translate(), ref Data.shuttleFuelCapacity, ref shuttleFuelCapacityBuffer, null);

            listing.CheckboxLabeled("SPS_EnableShuttleFuelConsumption".Translate(), ref Data.enableShuttleFuelConsumptionRate);
            if (Data.enableShuttleFuelConsumptionRate)
                DrawFloatField(listing, "SPS_ShuttleFuelConsumption".Translate(), ref Data.shuttleFuelConsumptionRate, ref shuttleFuelConsumptionBuffer, null);

            listing.CheckboxLabeled("SPS_EnableShuttleRainConsumption".Translate(), ref Data.enableShuttleRainFuelConsumption);
            if (Data.enableShuttleRainFuelConsumption)
                DrawFloatField(listing, "SPS_ShuttleRainConsumption".Translate(), ref Data.shuttleRainFuelConsumption, ref shuttleRainConsumptionBuffer, null);

            listing.CheckboxLabeled("SPS_EnableShuttleAutoRefuel".Translate(), ref Data.enableShuttleAutoRefuelPercent);
            if (Data.enableShuttleAutoRefuelPercent)
                DrawFloatField(listing, "SPS_ShuttleAutoRefuel".Translate(), ref Data.shuttleAutoRefuelPercent, ref shuttleAutoRefuelBuffer, "SPS_PercentageTip".Translate());
            listing.GapLine();

            listing.Label("SPS_FuelPortSection".Translate());
            listing.Label("SPS_FuelPortDescription".Translate());
            listing.CheckboxLabeled("SPS_EnableFuelPortCapacity".Translate(), ref Data.enableFuelPortCapacity);
            if (Data.enableFuelPortCapacity)
                DrawFloatField(listing, "SPS_FuelPortCapacity".Translate(), ref Data.fuelPortCapacity, ref fuelPortCapacityBuffer, null);

            listing.CheckboxLabeled("SPS_EnableFuelPortConsumption".Translate(), ref Data.enableFuelPortConsumptionRate);
            if (Data.enableFuelPortConsumptionRate)
                DrawFloatField(listing, "SPS_FuelPortConsumption".Translate(), ref Data.fuelPortConsumptionRate, ref fuelPortConsumptionBuffer, null);

            listing.CheckboxLabeled("SPS_EnableFuelPortAutoRefuel".Translate(), ref Data.enableFuelPortAutoRefuelPercent);
            if (Data.enableFuelPortAutoRefuelPercent)
                DrawFloatField(listing, "SPS_FuelPortAutoRefuel".Translate(), ref Data.fuelPortAutoRefuelPercent, ref fuelPortAutoRefuelBuffer, "SPS_PercentageTip".Translate());

            listing.GapLine();
            listing.Label("SPS_UnloadSection".Translate());
            listing.CheckboxLabeled("SPS_UnloadShuttleContentsAtOnce".Translate(), ref Data.unloadShuttleContentsAtOnce);
            listing.Label("SPS_UnloadShuttleContentsAtOnceTip".Translate());

            listing.GapLine();
            listing.Label("SPS_ApplyExplanation".Translate());
            Rect buttonRect = listing.GetRect(34f);
            if (Widgets.ButtonText(buttonRect, "SPS_Apply".Translate()))
            {
                DefSettingsController.ApplyCurrentSettings();
                WriteSettings();
                Messages.Message("SPS_ApplyDone".Translate(), MessageTypeDefOf.TaskCompletion, false);
            }

            listing.End();
            Widgets.EndScrollView();
        }

        private void InitializeNumericBuffers()
        {
            if (Data == null)
                return;

            imperialCapacityBuffer = FormatFloat(Data.imperialShuttleCapacityKg);
            otherShuttleCapacityBuffer = FormatFloat(Data.otherShuttleCapacityKg);
            podCapacityBuffer = FormatFloat(Data.podCapacityKg);
            fixedLaunchDistanceBuffer = Data.fixedLaunchDistanceMax.ToString(CultureInfo.InvariantCulture);
            fuelPerTileBuffer = FormatFloat(Data.fuelPerTile);
            minimumFuelCostBuffer = FormatFloat(Data.minimumFuelCost);
            launchCooldownBuffer = Data.launchCooldownTicks.ToString(CultureInfo.InvariantCulture);
            transportShipRangeBuffer = Data.transportShipMaxLaunchDistance.ToString(CultureInfo.InvariantCulture);
            shuttleFuelCapacityBuffer = FormatFloat(Data.shuttleFuelCapacity);
            shuttleFuelConsumptionBuffer = FormatFloat(Data.shuttleFuelConsumptionRate);
            shuttleRainConsumptionBuffer = FormatFloat(Data.shuttleRainFuelConsumption);
            shuttleAutoRefuelBuffer = FormatFloat(Data.shuttleAutoRefuelPercent);
            fuelPortCapacityBuffer = FormatFloat(Data.fuelPortCapacity);
            fuelPortConsumptionBuffer = FormatFloat(Data.fuelPortConsumptionRate);
            fuelPortAutoRefuelBuffer = FormatFloat(Data.fuelPortAutoRefuelPercent);
        }

        private static string FormatFloat(float value)
        {
            return value.ToString("R", CultureInfo.InvariantCulture);
        }

        private static void DrawFloatField(Listing_Standard listing, string label, ref float value, ref string buffer, string tip)
        {
            listing.Label(label, tipSignal: tip);
            listing.TextFieldNumeric(ref value, ref buffer);
            listing.Gap(4f);
        }

        private static void DrawIntField(Listing_Standard listing, string label, ref int value, ref string buffer, string tip, float minValue = 0f)
        {
            listing.Label(label, tipSignal: tip);
            listing.TextFieldNumeric(ref value, ref buffer, minValue);
            listing.Gap(4f);
        }
    }
}
