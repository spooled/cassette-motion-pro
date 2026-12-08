/* Copyright (C) 2026 Cassette Fit Studio. GPL-2.0 */

namespace CassetteMotionPro.Workspace
{
    public class StudioSettings
    {
        public string StudioName { get; set; }
        public string FitterName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string ReportRole { get; set; }
        public string CustomLogoPath { get; set; }

        // Guided capture: camera lens to the bike's centre line (mm, 0 = no near-camera correction), and how far the hood /
        // grip contact points sit from the bike's centre line towards the camera (mm, 0 = use 200, half a 400 mm bar).
        public double CaptureCameraDistanceMillimeters { get; set; }
        public double CaptureHandOffsetMillimeters { get; set; }

        public static StudioSettings CreateDefault()
        {
            return new StudioSettings
            {
                StudioName = "Cassette Fit Studio",
                FitterName = "Cesar Correa",
                Phone = string.Empty,
                Email = string.Empty,
                Website = string.Empty,
                ReportRole = "Professional Bike Fitting",
                CustomLogoPath = string.Empty
            };
        }
    }
}
