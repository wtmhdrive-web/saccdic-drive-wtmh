using System.Collections.Generic;

using SettingsWindowData = Gley.UrbanSystem.Editor.SettingsWindowData;

namespace Gley.PedestrianSystem.Editor
{
    /// <summary>
    /// Add additional specific pedestrian settings for the settings window data. 
    /// </summary>
    public class PedestrianSettingsWindowData : SettingsWindowData
    {
        public List<PedestrianTypes> GlobalPedestrianList = new List<PedestrianTypes>();

        public override SettingsWindowData Initialize()
        {
            if (LaneWidth == default)
            {
                LaneWidth = 4;
            }
            if (WaypointDistance == default)
            {
                WaypointDistance = 4;
            }
            return this;
        }
    }
}