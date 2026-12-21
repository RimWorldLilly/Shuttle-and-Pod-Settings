using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace Lilly.ShuttlePodSettings
{
    [HarmonyPatch(typeof(CompLaunchable), nameof(CompLaunchable.CompGetGizmosExtra))]
    internal static class CompLaunchable_DestinationMenuPatch
    {
        private static readonly Texture2D LaunchCommandTexture = ContentFinder<Texture2D>.Get("UI/Commands/LaunchShip", true);

        private static void Postfix(CompLaunchable __instance, ref IEnumerable<Gizmo> __result)
        {
            if (__instance == null || __instance.parent == null || !__instance.parent.Spawned) return;
            CompTransporter transporter = __instance.parent.GetComp<CompTransporter>();
            if (transporter == null || !transporter.LoadingInProgressOrReadyToLaunch) return;
            Command_Action command = new Command_Action
            {
                defaultLabel = "SPS_LaunchToDestination".Translate(),
                defaultDesc = "SPS_LaunchToDestinationDesc".Translate(),
                icon = LaunchCommandTexture,
                action = delegate { OpenDestinationMenu(__instance); }
            };
            if (!__instance.CanLaunch().Accepted) command.Disable("SPS_LaunchNotReady".Translate());
            List<Gizmo> gizmos = __result == null ? new List<Gizmo>() : __result.ToList();
            gizmos.Add(command);
            __result = gizmos;
        }

        private static void OpenDestinationMenu(CompLaunchable launchable)
        {
            if (!CanLaunchNow(launchable))
            {
                Messages.Message("SPS_LaunchNotReady".Translate(), MessageTypeDefOf.RejectInput, false);
                return;
            }
            List<CompTransporter> group = GetTransporterGroup(launchable);
            if (group == null || group.Count == 0)
            {
                Messages.Message("SPS_LaunchNotReady".Translate(), MessageTypeDefOf.RejectInput, false);
                return;
            }
            List<IThingHolder> pods = group.Cast<IThingHolder>().ToList();
            List<FloatMenuOption> options = new List<FloatMenuOption>();
            bool hasDestination = false;

            List<Settlement> settlements = Find.WorldObjects.Settlements
                .Where(x => x != null && x.Spawned && x.Faction == Faction.OfPlayer)
                .OrderBy(x => x.LabelCap).ToList();
            if (settlements.Count > 0)
            {
                options.Add(new FloatMenuOption("SPS_OwnedSettlementsHeader".Translate(), null));
                foreach (Settlement settlement in settlements)
                {
                    hasDestination = true;
                    AddSettlementOption(options, launchable, group, pods, settlement);
                }
            }

            List<Site> sites = Find.WorldObjects.Sites
                .Where(x => x != null && x.Spawned)
                .OrderBy(x => x.LabelCap).ToList();
            if (sites.Count > 0)
            {
                options.Add(new FloatMenuOption("SPS_QuestSitesHeader".Translate(), null));
                foreach (Site site in sites)
                {
                    hasDestination = true;
                    AddSiteOption(options, launchable, group, pods, site);
                }
            }
            if (!hasDestination) options.Add(new FloatMenuOption("SPS_NoDestinations".Translate(), null));
            Find.WindowStack.Add(new FloatMenu(options));
        }

        private static void AddSettlementOption(List<FloatMenuOption> options, CompLaunchable launchable, List<CompTransporter> group, List<IThingHolder> pods, Settlement settlement)
        {
            string label = settlement.LabelCap;
            if (!TransportersArrivalAction_LandInSpecificCell.CanLandInSpecificCell(pods, settlement))
            {
                options.Add(new FloatMenuOption(label + " (" + "SPS_SettlementUnavailable".Translate() + ")", null));
                return;
            }
            if (!CanReachDestination(launchable, group, settlement.Tile))
            {
                options.Add(new FloatMenuOption(label + " (" + "SPS_DestinationOutOfRange".Translate() + ")", null));
                return;
            }
            options.Add(new FloatMenuOption(label, delegate { LaunchToSettlement(launchable, group, pods, settlement); }));
        }

        private static void AddSiteOption(List<FloatMenuOption> options, CompLaunchable launchable, List<CompTransporter> group, List<IThingHolder> pods, Site site)
        {
            string label = site.LabelCap;
            if (!TransportersArrivalAction_VisitSite.CanVisit(pods, site))
            {
                options.Add(new FloatMenuOption(label + " (" + "SPS_SiteUnavailable".Translate() + ")", null));
                return;
            }
            if (!CanReachDestination(launchable, group, site.Tile))
            {
                options.Add(new FloatMenuOption(label + " (" + "SPS_DestinationOutOfRange".Translate() + ")", null));
                return;
            }
            options.Add(new FloatMenuOption(label, delegate { LaunchToSite(launchable, group, pods, site); }));
        }

        private static void LaunchToSettlement(CompLaunchable launchable, List<CompTransporter> group, List<IThingHolder> pods, Settlement settlement)
        {
            if (settlement == null || !settlement.Spawned ||
                !TransportersArrivalAction_LandInSpecificCell.CanLandInSpecificCell(pods, settlement) ||
                !CanLaunchNow(launchable) || !CanReachDestination(launchable, group, settlement.Tile))
            {
                Messages.Message("SPS_DestinationNoLongerAvailable".Translate(), MessageTypeDefOf.RejectInput, false);
                return;
            }
            Map map = settlement.Map;
            if (map == null)
            {
                Messages.Message("SPS_DestinationNoLongerAvailable".Translate(), MessageTypeDefOf.RejectInput, false);
                return;
            }
            IntVec3 cell = DropCellFinder.RandomDropSpot(map, true);
            bool isSingleShuttle = group.Count == 1 && group[0].Shuttle != null;
            TransportersArrivalAction_LandInSpecificCell arrival;
            if (isSingleShuttle)
            {
                CompShuttle shuttle = group[0].Shuttle;
                Rot4 rotation = group[0].parent.Rotation;
                TransportShipDef shipDef = shuttle.Props.shipDef;
                if (shipDef != null && shipDef.shipThing != null) rotation = shipDef.shipThing.defaultPlacingRot;
                arrival = new TransportersArrivalAction_LandInSpecificCell(settlement, cell, rotation, true);
            }
            else arrival = new TransportersArrivalAction_LandInSpecificCell(settlement, cell);
            launchable.TryLaunch(settlement.Tile, arrival);
        }

        private static void LaunchToSite(CompLaunchable launchable, List<CompTransporter> group, List<IThingHolder> pods, Site site)
        {
            if (site == null || !site.Spawned ||
                !TransportersArrivalAction_VisitSite.CanVisit(pods, site) ||
                !CanLaunchNow(launchable) || !CanReachDestination(launchable, group, site.Tile))
            {
                Messages.Message("SPS_DestinationNoLongerAvailable".Translate(), MessageTypeDefOf.RejectInput, false);
                return;
            }
            launchable.TryLaunch(site.Tile, new TransportersArrivalAction_VisitSite(site, PawnsArrivalModeDefOf.EdgeDrop));
        }

        private static List<CompTransporter> GetTransporterGroup(CompLaunchable launchable)
        {
            if (launchable == null || launchable.parent == null || !launchable.parent.Spawned || launchable.parent.Map == null) return null;
            CompTransporter transporter = launchable.parent.GetComp<CompTransporter>();
            if (transporter == null) return null;
            List<CompTransporter> group = transporter.TransportersInGroup(launchable.parent.Map);
            return group == null ? null : group.ToList();
        }

        private static bool CanLaunchNow(CompLaunchable launchable)
        {
            return launchable != null && launchable.parent != null && launchable.parent.Spawned && launchable.CanLaunch().Accepted;
        }

        private static bool CanReachDestination(CompLaunchable launchable, List<CompTransporter> group, PlanetTile destination)
        {
            if (launchable == null || group == null || group.Count == 0) return false;
            float minimumFuel = float.MaxValue;
            for (int i = 0; i < group.Count; i++)
            {
                CompLaunchable groupLaunchable = group[i].Launchable;
                if (groupLaunchable == null) return false;
                minimumFuel = Math.Min(minimumFuel, groupLaunchable.FuelLevel);
            }
            int distance = Find.WorldGrid.TraversalDistanceBetween(launchable.parent.Tile, destination, true, int.MaxValue, true);
            return distance <= launchable.MaxLaunchDistanceAtFuelLevel(minimumFuel, destination.Layer);
        }
    }
}
