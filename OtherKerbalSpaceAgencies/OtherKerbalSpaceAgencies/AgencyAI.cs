namespace OtherKerbalSpaceAgencies
{
    public class AgencyAI
    {
        public string ChooseMission(AgencyData agency)
        {
            if (agency.Budget < 100000)
            {
                return "Funding Recovery";
            }

            if (agency.TechnologyLevel < 2)
            {
                return "Suborbital Test Flight";
            }

            if (agency.RiskTolerance >= 0.75)
            {
                return "High Risk Exploration";
            }

            if (agency.RiskTolerance >= 0.40)
            {
                return "Orbital Satellite Launch";
            }

            return "Scientific Research Mission";
        }
    }
}