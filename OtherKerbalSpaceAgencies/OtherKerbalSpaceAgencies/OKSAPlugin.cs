using UnityEngine;

namespace OtherKerbalSpaceAgencies
{
    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    public class OKSAPlugin : MonoBehaviour
    {
        private AgencyManager agencyManager;
        private AgencyAI agencyAI;

        private AgencyWindow agencyWindow;

        private AgencyMapManager agencyMapManager;


        private bool showAgencyWindow = true;

        private void Start()
        {
            Debug.Log("[OKSA] Initializing space agencies...");

            agencyManager = new AgencyManager();
            agencyAI = new AgencyAI();
            agencyWindow = new AgencyWindow(agencyManager);

            agencyMapManager = new AgencyMapManager(agencyManager);
            agencyMapManager.Initialize();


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
            // Do not display OKSA outside an active game.
            if (!HighLogic.LoadedSceneIsGame ||
                HighLogic.CurrentGame == null)
            {
                return;
            }

            // Toggle button.
            if (GUI.Button(
                new Rect(10, 10, 110, 30),
                showAgencyWindow ? "Hide OKSA" : "Show OKSA"))
            {
                showAgencyWindow = !showAgencyWindow;
            }

            // Agency window.
            if (showAgencyWindow && agencyWindow != null)
            {
                agencyWindow.Draw();
            }
        }
    }
}
           