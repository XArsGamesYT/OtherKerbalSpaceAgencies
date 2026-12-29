namespace OtherKerbalSpaceAgencies
{
    public class AgencyData
    {
        public string Name { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string LogoPath { get; set; }

        public float LogoRed { get; set; }
        public float LogoGreen { get; set; }
        public float LogoBlue { get; set; }

        public double Budget { get; set; }

        public double Reputation { get; set; }

        public int TechnologyLevel { get; set; }

        public double RiskTolerance { get; set; }

        public int MissionsCompleted { get; set; }

        public int MissionsFailed { get; set; }

        public AgencyData(
            string name,
            double startingBudget,
            double riskTolerance)
        {
            Name = name;
            Budget = startingBudget;
            RiskTolerance = riskTolerance;

            Reputation = 0;
            TechnologyLevel = 1;

            MissionsCompleted = 0;
            MissionsFailed = 0;
        }
    }
}