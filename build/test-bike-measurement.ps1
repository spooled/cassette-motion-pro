$ErrorActionPreference = 'Stop'

# Tests the guided-capture measurement model (BikeMeasurementModel.cs) on synthetic photos of a bike with known
# dimensions. Each case puts the bike in the picture (facing right or left, camera rolled, scaled), clicks the
# landmarks, and compares the measured values with the known ones.

# Show the real failure in the GitHub run summary, not only a bare exit code.
trap {
    $detail = $_.Exception.Message
    if ($_.Exception.InnerException) { $detail += ' || INNER: ' + $_.Exception.InnerException.Message }
    Write-Host ('::error::' + ($detail -replace '\r?\n', ' | '))
    exit 1
}

$sources = @(
  'src/Kinovea/Workspace/BikeFitGeometry.cs',
  'src/Kinovea/Workspace/BikeMeasurementModel.cs'
)
$usings = "using System;`nusing System.Collections.Generic;`nusing System.Globalization;`n"
$source = $usings + (($sources | ForEach-Object { (Get-Content $_ -Raw) -replace '(?m)^using [^;]+;\r?\n', '' }) -join "`n")
$source += @'

public static class BikeMeasurementProbe
{
    // The test bike in millimetres from the BB: forward, up.
    const double RearAxleF = -410, AxleU = 70, FrontAxleF = 590, WheelbaseMm = 1000, TireRadius = 340;
    const double SaddleCentreF = -180, SaddleCentreU = 700;
    const double SaddleTipF = -60, SaddleTipU = 705;
    const double GripF = 480, GripU = 600;
    const double BarF = 450, BarU = 620, BarDiameter = 31.8;
    const double PedalF = 0, PedalU = -172.5;

    static readonly List<string> failures = new List<string>();

    sealed class Camera
    {
        public bool FacingLeft;
        public double RollDegrees;
        public double PixelsPerMm = 1.1;
        public double VerticalStretch = 1.0;
        public double OriginX = 900, OriginY = 950;

        public CassetteMotionPro.Workspace.ImagePoint Image(double forward, double up)
        {
            double x = (FacingLeft ? -forward : forward) * PixelsPerMm;
            double y = -up * PixelsPerMm * VerticalStretch;
            double a = RollDegrees * Math.PI / 180.0;
            return new CassetteMotionPro.Workspace.ImagePoint(
                OriginX + x * Math.Cos(a) - y * Math.Sin(a),
                OriginY + x * Math.Sin(a) + y * Math.Cos(a));
        }
    }

    static void Near(string label, double actual, double expected, double tolerance)
    {
        if (double.IsNaN(actual) || Math.Abs(actual - expected) > tolerance)
            failures.Add(label + ": expected " + expected.ToString("0.###", CultureInfo.InvariantCulture) +
                ", got " + actual.ToString("0.###", CultureInfo.InvariantCulture));
    }

    static void Check(string label, bool condition)
    {
        if (!condition)
            failures.Add(label);
    }

    static CassetteMotionPro.Workspace.BikeFrameCalibration QuickBike(Camera camera, bool levelLineReversed)
    {
        var calibration = new CassetteMotionPro.Workspace.BikeFrameCalibration();
        var rear = camera.Image(RearAxleF, AxleU);
        var front = camera.Image(FrontAxleF, AxleU);
        calibration.HorizontalMillimetersPerPixel = 1.0 / camera.PixelsPerMm;
        calibration.VerticalMillimetersPerPixel = 1.0 / camera.PixelsPerMm;
        calibration.KnownWheelbaseMillimeters = WheelbaseMm;
        calibration.SetCalibrationAxles(rear, front);
        if (levelLineReversed)
            calibration.SetLevelLine(front, rear);
        else
            calibration.SetLevelLine(rear, front);
        return calibration;
    }

    static CassetteMotionPro.Workspace.BikeLandmarks Landmarks(Camera camera, bool advanced, double barClickF)
    {
        var landmarks = new CassetteMotionPro.Workspace.BikeLandmarks(
            camera.Image(0, 0),
            camera.Image(SaddleCentreF, SaddleCentreU),
            camera.Image(SaddleTipF, SaddleTipU),
            camera.Image(GripF, GripU));
        if (advanced)
        {
            landmarks.SetHandlebarCentre(camera.Image(barClickF, BarU));
            landmarks.SetWheelPoints(camera.Image(PedalF, PedalU), camera.Image(FrontAxleF, AxleU), camera.Image(RearAxleF, AxleU));
        }
        return landmarks;
    }

    static void ExpectBike(string name, CassetteMotionPro.Workspace.BikeMetrics m, bool advanced)
    {
        const double tol = 0.05;
        Check(name + ": measured", m.Measured);
        if (!m.Measured)
            return;
        Near(name + " saddle height", m.SaddleHeight, Math.Sqrt(SaddleCentreF * SaddleCentreF + SaddleCentreU * SaddleCentreU), tol);
        Near(name + " setback", m.SaddleSetback, SaddleTipF, tol);
        Near(name + " eff. seat tube angle", m.EffectiveSeatTubeAngle, Math.Atan2(SaddleCentreU, -SaddleCentreF) * 180.0 / Math.PI, 0.01);
        Near(name + " Handlebar X", m.HandlebarX, GripF, tol);
        Near(name + " Handlebar Y", m.HandlebarY, GripU, tol);
        Near(name + " grip reach", m.GripReach, GripF - SaddleTipF, tol);
        Near(name + " grip drop", m.GripDrop, GripU - SaddleCentreU, tol);
        if (advanced)
        {
            Near(name + " handlebar stack reach", m.HandlebarStackReach, BarF, tol);
            Near(name + " handlebar stack", m.HandlebarStack, BarU, tol);
            Near(name + " handlebar reach", m.HandlebarReach, BarF - SaddleTipF, tol);
            Near(name + " handlebar drop (bar top)", m.HandlebarDrop, BarU + BarDiameter / 2.0 - SaddleCentreU, tol);
            Near(name + " bar reach", m.BarReach, GripF - BarF, tol);
            Near(name + " crank length", m.CrankLength, 172.5, tol);
            Near(name + " wheelbase", m.Wheelbase, WheelbaseMm, tol);
        }
    }

    static CassetteMotionPro.Workspace.BikeMetricOptions Options(CassetteMotionPro.Workspace.HandlebarClickedPoint clicked)
    {
        var options = new CassetteMotionPro.Workspace.BikeMetricOptions();
        options.HandlebarDiameterMillimeters = BarDiameter;
        options.HandlebarPoint = clicked;
        return options;
    }

    static void WheelbaseScale()
    {
        foreach (bool facingLeft in new[] { false, true })
        foreach (double roll in new[] { 0.0, 3.0, -4.5 })
        foreach (bool reversed in new[] { false, true })
        {
            var camera = new Camera { FacingLeft = facingLeft, RollDegrees = roll };
            var frame = CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(QuickBike(camera, reversed));
            string name = "wheelbase " + (facingLeft ? "facing left" : "facing right") + " roll " + roll.ToString(CultureInfo.InvariantCulture) + (reversed ? " level line reversed" : "");
            Check(name + ": uses wheelbase", frame.Method == CassetteMotionPro.Workspace.BikeScaleMethod.Wheelbase);
            ExpectBike(name, CassetteMotionPro.Workspace.BikeMetrics.Calculate(frame, Landmarks(camera, true, BarF), Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.Centre)), true);
        }
    }

    static void HandlebarEdges()
    {
        foreach (bool facingLeft in new[] { false, true })
        {
            var camera = new Camera { FacingLeft = facingLeft, RollDegrees = 2.0 };
            var frame = CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(QuickBike(camera, false));
            string side = facingLeft ? " facing left" : " facing right";
            ExpectBike("rear edge" + side, CassetteMotionPro.Workspace.BikeMetrics.Calculate(frame, Landmarks(camera, true, BarF - BarDiameter / 2.0),
                Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.RearEdge)), true);
            ExpectBike("front edge" + side, CassetteMotionPro.Workspace.BikeMetrics.Calculate(frame, Landmarks(camera, true, BarF + BarDiameter / 2.0),
                Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.FrontEdge)), true);
        }
    }

    static void ImageScaleOnly()
    {
        foreach (bool facingLeft in new[] { false, true })
        {
            var camera = new Camera { FacingLeft = facingLeft, RollDegrees = 1.5 };
            var calibration = new CassetteMotionPro.Workspace.BikeFrameCalibration();
            calibration.HorizontalMillimetersPerPixel = 1.0 / camera.PixelsPerMm;
            calibration.VerticalMillimetersPerPixel = 1.0 / camera.PixelsPerMm;
            calibration.SetLevelLine(camera.Image(FrontAxleF, AxleU), camera.Image(RearAxleF, AxleU));
            // Known-reference calibration has no axles; the advanced landmark axles give the forward direction.
            var frame = CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(calibration, camera.Image(RearAxleF, AxleU), camera.Image(FrontAxleF, AxleU));
            string name = "image scale " + (facingLeft ? "facing left" : "facing right");
            Check(name + ": method", frame.Method == CassetteMotionPro.Workspace.BikeScaleMethod.ImageScale);
            ExpectBike(name, CassetteMotionPro.Workspace.BikeMetrics.Calculate(frame, Landmarks(camera, true, BarF), Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.Centre)), true);
        }
    }

    static double[] Flatten(List<CassetteMotionPro.Workspace.ImagePoint> points)
    {
        var values = new double[points.Count * 2];
        for (int i = 0; i < points.Count; i++)
        {
            values[i * 2] = points[i].X;
            values[i * 2 + 1] = points[i].Y;
        }
        return values;
    }

    // The same eight wheel points and ideal millimetre positions the capture form uses (front axle at +X, y down).
    static bool TryPerspective(Camera camera, out double[] transform, out double residual)
    {
        var image = new List<CassetteMotionPro.Workspace.ImagePoint>();
        var ideal = new List<CassetteMotionPro.Workspace.ImagePoint>();
        double screenLeft = camera.FacingLeft ? TireRadius : -TireRadius;
        foreach (double axleF in new[] { RearAxleF, FrontAxleF })
        {
            double idealX = axleF - RearAxleF;
            image.Add(camera.Image(axleF, AxleU));
            ideal.Add(new CassetteMotionPro.Workspace.ImagePoint(idealX, 0));
            image.Add(camera.Image(axleF, AxleU + TireRadius));
            ideal.Add(new CassetteMotionPro.Workspace.ImagePoint(idealX, -TireRadius));
            image.Add(camera.Image(axleF + screenLeft, AxleU));
            ideal.Add(new CassetteMotionPro.Workspace.ImagePoint(idealX + screenLeft, 0));
            image.Add(camera.Image(axleF - screenLeft, AxleU));
            ideal.Add(new CassetteMotionPro.Workspace.ImagePoint(idealX - screenLeft, 0));
        }
        return CassetteMotionPro.Workspace.BikeFitGeometry.TryBuildPerspectiveTransform(Flatten(image), Flatten(ideal), out transform, out residual);
    }

    static void PerspectiveModel()
    {
        foreach (bool facingLeft in new[] { false, true })
        {
            var camera = new Camera { FacingLeft = facingLeft, RollDegrees = -2.0 };
            string name = "perspective " + (facingLeft ? "facing left" : "facing right");
            double[] transform;
            double residual;
            if (!TryPerspective(camera, out transform, out residual))
            {
                failures.Add(name + ": transform could not be built");
                continue;
            }

            var calibration = QuickBike(camera, false);
            calibration.PerspectiveTransform = transform;
            calibration.PerspectiveResidualMillimeters = residual;
            var withWheelbase = CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(calibration);
            var both = CassetteMotionPro.Workspace.BikeMetrics.Calculate(withWheelbase, Landmarks(camera, true, BarF), Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.Centre));
            ExpectBike(name + " + wheelbase", both, true);
            Check(name + ": comparison present", both.HasPerspectiveComparison);
            Near(name + " comparison X", both.PerspectiveGripX, GripF, 0.05);
            Near(name + " comparison Y", both.PerspectiveGripY, GripU, 0.05);
            Near(name + " tolerance", withWheelbase.EstimatedToleranceMillimeters, 3.0, 0.0);

            calibration.KnownWheelbaseMillimeters = 0;
            var perspectiveOnly = CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(calibration);
            Check(name + ": method", perspectiveOnly.Method == CassetteMotionPro.Workspace.BikeScaleMethod.Perspective);
            ExpectBike(name + " only", CassetteMotionPro.Workspace.BikeMetrics.Calculate(perspectiveOnly, Landmarks(camera, true, BarF - BarDiameter / 2.0),
                Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.RearEdge)), true);
        }
    }

    static void NearCamera()
    {
        var centre = new CassetteMotionPro.Workspace.ImagePoint(960, 540);
        var correction = new CassetteMotionPro.Workspace.NearCameraCorrection(3000, 200, centre);
        Near("near-camera factor", correction.Factor, 2800.0 / 3000.0, 1e-9);
        var moved = correction.Apply(new CassetteMotionPro.Workspace.ImagePoint(960 + 300, 540 - 150));
        Near("near-camera x", moved.X, 960 + 280, 1e-6);
        Near("near-camera y", moved.Y, 540 - 140, 1e-6);
        Check("near-camera off without distance", new CassetteMotionPro.Workspace.NearCameraCorrection(0, 200, centre).Factor == 1.0);
        Check("near-camera off for an offset of half the distance", new CassetteMotionPro.Workspace.NearCameraCorrection(400, 200, centre).Factor == 1.0);
        Check("near-camera none", CassetteMotionPro.Workspace.NearCameraCorrection.None.Factor == 1.0);

        // A grip drawn bigger about the picture centre (nearer the camera) is measured back at its true position.
        var camera = new Camera { OriginX = 900, OriginY = 950 };
        var frame = CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(QuickBike(camera, false));
        var landmarks = Landmarks(camera, false, BarF);
        var trueGrip = camera.Image(GripF, GripU);
        double magnify = 3000.0 / 2800.0;
        var shown = new CassetteMotionPro.Workspace.BikeLandmarks(landmarks.BottomBracket, landmarks.SaddleCentre, landmarks.SaddleTip,
            new CassetteMotionPro.Workspace.ImagePoint(centre.X + (trueGrip.X - centre.X) * magnify, centre.Y + (trueGrip.Y - centre.Y) * magnify));
        var options = Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.Centre);
        options.NearCamera = correction;
        ExpectBike("near-camera corrected", CassetteMotionPro.Workspace.BikeMetrics.Calculate(frame, shown, options), false);
        var uncorrected = CassetteMotionPro.Workspace.BikeMetrics.Calculate(frame, shown, Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.Centre));
        Check("near-camera: uncorrected grip reads further from the BB", uncorrected.HandlebarX > GripF + 5);
    }

    static void TapeValues()
    {
        var camera = new Camera { FacingLeft = true, RollDegrees = 2.5 };
        var frame = CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(QuickBike(camera, false));
        var options = Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.Centre);
        double rise = GripU - SaddleTipU;
        options.TapeSaddleTipToGripMillimeters = Math.Sqrt((GripF - SaddleTipF) * (GripF - SaddleTipF) + rise * rise) + 10.0;
        var m = CassetteMotionPro.Workspace.BikeMetrics.Calculate(frame, Landmarks(camera, false, BarF), options);
        Check("tape grip reach: from tape", m.GripReachFromTape);
        Near("tape grip reach: horizontal part", m.GripReach, Math.Sqrt(Math.Pow(options.TapeSaddleTipToGripMillimeters.Value, 2) - rise * rise), 0.05);

        options = Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.Centre);
        double barLength = Math.Sqrt((BarF - SaddleTipF) * (BarF - SaddleTipF) + (BarU - SaddleTipU) * (BarU - SaddleTipU));
        options.TapeSaddleTipToBarCentreMillimeters = barLength * 1.02;
        m = CassetteMotionPro.Workspace.BikeMetrics.Calculate(frame, Landmarks(camera, true, BarF), options);
        Check("tape bar centre: from tape", m.HandlebarFromTape);
        Near("tape bar centre: stretched along the picture direction", m.HandlebarStackReach, SaddleTipF + (BarF - SaddleTipF) * 1.02, 0.05);
    }

    static void TapeVertical()
    {
        // The picture squeezes heights by 5% (as the wheel calibration can); the tape saddle height corrects it.
        var camera = new Camera { RollDegrees = 1.0, VerticalStretch = 0.95 };
        var calibration = QuickBike(camera, false);
        var frame = CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(calibration);
        double trueHeight = Math.Sqrt(SaddleCentreF * SaddleCentreF + SaddleCentreU * SaddleCentreU);
        var bb = camera.Image(0, 0);
        var saddle = camera.Image(SaddleCentreF, SaddleCentreU);
        var check = CassetteMotionPro.Workspace.TapeVerticalCheck.Run(frame, bb, saddle, trueHeight);
        Check("tape vertical: applied", check.Outcome == CassetteMotionPro.Workspace.TapeVerticalOutcome.Applied);
        Near("tape vertical: correction", check.Correction, 1.0 / 0.95, 0.002);
        Check("tape vertical: wheel estimate was low", check.DifferencePercent < -3.0 && check.Agreement == CassetteMotionPro.Workspace.TapeScaleAgreement.WellOff);

        calibration.VerticalScaleCorrection = check.Correction;
        var corrected = CassetteMotionPro.Workspace.BikeMetrics.Calculate(CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(calibration),
            Landmarks(camera, false, BarF), Options(CassetteMotionPro.Workspace.HandlebarClickedPoint.Centre));
        Near("tape vertical: corrected saddle height", corrected.SaddleHeight, trueHeight, 0.5);
        Near("tape vertical: corrected Handlebar Y", corrected.HandlebarY, GripU, 1.0);

        Check("tape vertical: too large", CassetteMotionPro.Workspace.TapeVerticalCheck.Run(frame, bb, saddle, 1000).Outcome == CassetteMotionPro.Workspace.TapeVerticalOutcome.CorrectionTooLarge);
        Check("tape vertical: shorter than horizontal", CassetteMotionPro.Workspace.TapeVerticalCheck.Run(frame, bb, saddle, 100).Outcome == CassetteMotionPro.Workspace.TapeVerticalOutcome.TapeShorterThanHorizontal);
        var noWheelbase = new CassetteMotionPro.Workspace.BikeFrameCalibration();
        noWheelbase.HorizontalMillimetersPerPixel = 1;
        noWheelbase.VerticalMillimetersPerPixel = 1;
        Check("tape vertical: needs the wheelbase scale", CassetteMotionPro.Workspace.TapeVerticalCheck.Run(CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(noWheelbase), bb, saddle, trueHeight).Outcome == CassetteMotionPro.Workspace.TapeVerticalOutcome.NoWheelbaseScale);
    }

    static void Blocked()
    {
        var camera = new Camera();
        var none = CassetteMotionPro.Workspace.BikeMetrics.Calculate(CassetteMotionPro.Workspace.BikeMeasurementFrame.Create(new CassetteMotionPro.Workspace.BikeFrameCalibration()),
            Landmarks(camera, false, BarF), null);
        Check("not calibrated: blocked", !none.Measured && none.Block == CassetteMotionPro.Workspace.BikeMetricsBlock.NotCalibrated);
    }

    public static string Run()
    {
        WheelbaseScale();
        HandlebarEdges();
        ImageScaleOnly();
        PerspectiveModel();
        NearCamera();
        TapeValues();
        TapeVertical();
        Blocked();
        return string.Join("\n", failures.ToArray());
    }
}
'@
Add-Type -TypeDefinition $source -Language CSharp

$failures = [BikeMeasurementProbe]::Run()
if ($failures) {
  throw ("Bike measurement model checks failed:`n" + $failures)
}
Write-Host 'Bike measurement model checks passed.'
