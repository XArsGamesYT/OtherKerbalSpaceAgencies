using UnityEngine;

namespace OtherKerbalSpaceAgencies
{
    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    public class OKSAPlugin : MonoBehaviour
    {
        private AgencyManager agencyManager;
        private AgencyAI agencyAI;

        private AgencyWindow agencyWindow;

        private void Start()
        {
            Debug.Log("[OKSA] Initializing space agencies...");

            agencyManager = new AgencyManager();
            agencyAI = new AgencyAI();
            agencyWindow = new AgencyWindow(agencyManager);


            foreach (AgencyData agency in agencyManager.Agencies)
            {
                string mission = agencyAI.ChooseMission(agency);

                Debug.Log(
                    "[OKSA] Agency: " + agency.Name +
                    " | Budget: " + agency.Budget +
                    " | Risk: " + agency.RiskTolerance +
                    " | Selected Mission: " + mission
                );
            }

            Debug.Log("[OKSA] Agency AI initialized successfully!");

        }

        private void OnGUI()
        {
            if (agencyWindow != null)
            {
                agencyWindow.Draw();
            }
        }


        private void OnDestroy()
        {
            Debug.Log("[OKSA] Plugin shutting down.");
        }
    }
}
           