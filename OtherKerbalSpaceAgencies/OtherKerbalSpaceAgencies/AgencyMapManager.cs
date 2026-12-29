using System;
using UnityEngine;
using FinePrint;

namespace OtherKerbalSpaceAgencies
{
    public class AgencyMapManager
    {
        private readonly AgencyManager agencyManager;

        public AgencyMapManager(AgencyManager manager)
        {
            agencyManager = manager;
        }

        public void Initialize()
        {
            CelestialBody kerbin =
                FlightGlobals.GetBodyByName("Kerbin");

            if (kerbin == null)
            {
                Debug.LogWarning("[OKSA] Kerbin not found.");
                return;
            }

            foreach (AgencyData agency in agencyManager.Agencies)
            {
                Waypoint waypoint = new Waypoint();

                waypoint.name = agency.Name + " Headquarters";
                waypoint.celestialName = "Kerbin";

                waypoint.latitude = agency.Latitude;
                waypoint.longitude = agency.Longitude;

                waypoint.altitude = 0;
                waypoint.isOnSurface = true;
                waypoint.isCustom = true;

                waypoint.enableMarker = true;
                waypoint.enableTooltip = true;

                waypoint.navigationId = Guid.NewGuid();

                WaypointManager.AddWaypoint(waypoint);

                Debug.Log(
                    "[OKSA] Created map waypoint: " +
                    waypoint.name
                );
            }
        }
    }
}