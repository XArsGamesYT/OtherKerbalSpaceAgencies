using UnityEngine;
using System.Collections.Generic;

namespace OtherKerbalSpaceAgencies
{
    public class AgencyWindow
    {
        private Rect windowRect = new Rect(100, 100, 440, 310);

        private readonly AgencyManager manager;

        private readonly Dictionary<string, Texture2D> logos =
            new Dictionary<string, Texture2D>();

        public AgencyWindow(AgencyManager agencyManager)
        {
            manager = agencyManager;

            LoadLogos();
        }

        private void LoadLogos()
        {
            foreach (AgencyData agency in manager.Agencies)
            {
                string textureName =
                    agency.LogoPath.Replace(".png", "");

                string path =
                    "OtherKerbalSpaceAgencies/Logos/" +
                    textureName;

                Texture2D texture =
                    GameDatabase.Instance.GetTexture(path, false);

                if (texture != null)
                {
                    logos[agency.Name] = texture;

                    Debug.Log(
                        "[OKSA] Loaded logo for " +
                        agency.Name
                    );
                }
                else
                {
                    Debug.LogWarning(
                        "[OKSA] Could not load logo: " +
                        path
                    );
                }
            }
        }

        public void Draw()
        {
            windowRect = GUI.Window(
                4201,
                windowRect,
                DrawWindow,
                "OKSA - Other Kerbal Space Agencies"
            );
        }

        private void DrawWindow(int windowId)
        {
            GUILayout.Space(10);

            foreach (AgencyData agency in manager.Agencies)
            {
                GUILayout.BeginHorizontal();

                Texture2D logo;

                if (logos.TryGetValue(agency.Name, out logo))
                {
                    GUILayout.Label(
                        logo,
                        GUILayout.Width(70),
                        GUILayout.Height(70)
                    );
                }
                else
                {
                    Color previousColor = GUI.color;

                    GUI.color = new Color(
                        agency.LogoRed,
                        agency.LogoGreen,
                        agency.LogoBlue
                    );

                    GUILayout.Box(
                        agency.Name.Substring(0, 1),
                        GUILayout.Width(70),
                        GUILayout.Height(70)
                    );

                    GUI.color = previousColor;
                }

                GUILayout.BeginVertical();

                GUILayout.Label(agency.Name);

                GUILayout.Label(
                    "Budget: " + agency.Budget
                );

                GUILayout.Label(
                    "Location: " +
                    agency.Latitude + ", " +
                    agency.Longitude
                );

                GUILayout.Label(
                    "Technology Level: " +
                    agency.TechnologyLevel
                );

                GUILayout.EndVertical();

                GUILayout.EndHorizontal();

                GUILayout.Space(5);
            }

            GUI.DragWindow();
        }
    }
}