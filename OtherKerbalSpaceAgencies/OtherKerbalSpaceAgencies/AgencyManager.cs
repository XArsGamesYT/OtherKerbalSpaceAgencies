using System.Collections.Generic;

namespace OtherKerbalSpaceAgencies
{
    public class AgencyManager
    {
        public List<AgencyData> Agencies { get; private set; }

        public AgencyManager()
        {
            Agencies = new List<AgencyData>();

            CreateStartingAgencies();
        }

        private void CreateStartingAgencies()
        {
            Agencies.Add(new AgencyData(
                "Nova Aerospace",
                450000,
                0.85
            ));

            Agencies.Add(new AgencyData(
                "Horizon Exploration",
                500000,
                0.30
            ));

            Agencies.Add(new AgencyData(
                "Titan Industries",
                470000,
                0.50
            ));

            Agencies[0].Latitude = 12.5;
            Agencies[0].Longitude = 154.2;
            Agencies[0].LogoPath = "Nova.png";
            Agencies[0].LogoRed = 0.1f;
            Agencies[0].LogoGreen = 0.4f;
            Agencies[0].LogoBlue = 1.0f;

            Agencies[1].Latitude = -3.8;
            Agencies[1].Longitude = 72.9;
            Agencies[1].LogoPath = "Horizon.png";
            Agencies[1].LogoRed = 0.2f;
            Agencies[1].LogoGreen = 0.8f;
            Agencies[1].LogoBlue = 0.3f;

            Agencies[2].Latitude = 26.7;
            Agencies[2].Longitude = -38.4;
            Agencies[2].LogoPath = "Titan.png";
            Agencies[2].LogoRed = 1.0f;
            Agencies[2].LogoGreen = 0.5f;
            Agencies[2].LogoBlue = 0.1f;

        }
    }
}