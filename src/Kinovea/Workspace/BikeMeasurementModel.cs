/* Copyright (C) 2026 Cassette Fit Studio. GPL-2.0 */

using System;

namespace CassetteMotionPro.Workspace
{
    // The measurement core of guided bike capture: picture pixels in, bike millimetres out.
    // It has no UI types, so CI tests it with build/test-bike-measurement.ps1.
    // Decision record: knowledge/architecture/ADR/CMP-0001-bike-measurement-model.md.

    // A point in picture pixels: x to the right, y down.
    public struct ImagePoint
    {
        private readonly double x;
        private readonly double y;

        public ImagePoint(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public double X { get { return x; } }
        public double Y { get { return y; } }
    }

    // How points above the wheels are measured. Wheelbase is preferred when it is available.
    public enum BikeScaleMethod
    {
        None,
        ImageScale,
        Perspective,
        Wheelbase
    }

    // What the calibration steps found. The capture form fills this from its clicks.
    public sealed class BikeFrameCalibration
    {
        public BikeFrameCalibration()
        {
            PerspectiveResidualMillimeters = double.NaN;
            VerticalScaleCorrection = 1.0;
        }

        // The 8-point wheel perspective transform (image to bike-plane millimetres, front axle at +X), or null.
        public double[] PerspectiveTransform { get; set; }
        public double PerspectiveResidualMillimeters { get; set; }

        // Millimetres per pixel for the plain image scale (quick bike or known reference).
        public double HorizontalMillimetersPerPixel { get; set; }
        public double VerticalMillimetersPerPixel { get; set; }

        public bool HasLevelLine { get; private set; }
        public ImagePoint LevelFirst { get; private set; }
        public ImagePoint LevelSecond { get; private set; }

        // The axle centres clicked during calibration. With a known wheelbase they give the wheelbase scale.
        public bool HasCalibrationAxles { get; private set; }
        public ImagePoint RearAxle { get; private set; }
        public ImagePoint FrontAxle { get; private set; }
        public double KnownWheelbaseMillimeters { get; set; }

        // The tape-calibrated correction for vertical distances on the wheelbase scale (1 = not calibrated).
        public double VerticalScaleCorrection { get; set; }

        public void SetLevelLine(ImagePoint first, ImagePoint second)
        {
            LevelFirst = first;
            LevelSecond = second;
            HasLevelLine = true;
        }

        public void SetCalibrationAxles(ImagePoint rearAxle, ImagePoint frontAxle)
        {
            RearAxle = rearAxle;
            FrontAxle = frontAxle;
            HasCalibrationAxles = true;
        }
    }

    // Turns picture points into (forward, up) millimetres in the plane of the bike.
    // Invariant: forward always points from the rear axle to the front axle, whichever way the bike faces in the picture.
    public sealed class BikeMeasurementFrame
    {
        private const double MinimumAxleSeparationPixels = 20.0;

        private readonly BikeFrameCalibration calibration;
        private readonly double forwardSign;
        private readonly double wheelbaseMillimetersPerPixel;

        private BikeMeasurementFrame(BikeFrameCalibration calibration, double forwardSign, double wheelbaseMillimetersPerPixel)
        {
            this.calibration = calibration;
            this.forwardSign = forwardSign;
            this.wheelbaseMillimetersPerPixel = wheelbaseMillimetersPerPixel;
        }

        public static BikeMeasurementFrame Create(BikeFrameCalibration calibration)
        {
            return Create(calibration, false, new ImagePoint(), new ImagePoint());
        }

        // The landmark axles give the forward direction when the calibration has no axles (the known-reference method).
        public static BikeMeasurementFrame Create(BikeFrameCalibration calibration, ImagePoint landmarkRearAxle, ImagePoint landmarkFrontAxle)
        {
            return Create(calibration, true, landmarkRearAxle, landmarkFrontAxle);
        }

        private static BikeMeasurementFrame Create(BikeFrameCalibration calibration, bool hasLandmarkAxles, ImagePoint landmarkRearAxle, ImagePoint landmarkFrontAxle)
        {
            if (calibration == null)
                throw new ArgumentNullException("calibration");

            double forwardSign = 1.0;
            double wheelbaseScale = 0.0;
            if (calibration.HasCalibrationAxles)
            {
                ImagePoint rear = Level(calibration, calibration.RearAxle);
                ImagePoint front = Level(calibration, calibration.FrontAxle);
                forwardSign = front.X >= rear.X ? 1.0 : -1.0;
                double separation = Math.Abs(front.X - rear.X);
                if (calibration.KnownWheelbaseMillimeters > 0 && separation >= MinimumAxleSeparationPixels)
                    wheelbaseScale = calibration.KnownWheelbaseMillimeters / separation;
            }
            else if (hasLandmarkAxles)
            {
                ImagePoint rear = Level(calibration, landmarkRearAxle);
                ImagePoint front = Level(calibration, landmarkFrontAxle);
                forwardSign = front.X >= rear.X ? 1.0 : -1.0;
            }

            return new BikeMeasurementFrame(calibration, forwardSign, IsFinite(wheelbaseScale) ? wheelbaseScale : 0.0);
        }

        public bool UsesWheelbase { get { return wheelbaseMillimetersPerPixel > 0; } }

        public bool HasPerspective { get { return calibration.PerspectiveTransform != null; } }

        private bool HasImageScale
        {
            get { return calibration.HorizontalMillimetersPerPixel > 0 && calibration.VerticalMillimetersPerPixel > 0; }
        }

        public BikeScaleMethod Method
        {
            get
            {
                if (UsesWheelbase)
                    return BikeScaleMethod.Wheelbase;
                if (HasPerspective)
                    return BikeScaleMethod.Perspective;
                return HasImageScale ? BikeScaleMethod.ImageScale : BikeScaleMethod.None;
            }
        }

        public double VerticalScaleCorrection { get { return calibration.VerticalScaleCorrection; } }

        // The perspective residual (never under 3 mm) when the wheel perspective is used, otherwise 5 mm.
        public double EstimatedToleranceMillimeters
        {
            get
            {
                double residual = calibration.PerspectiveResidualMillimeters;
                if (!HasPerspective || !IsFinite(residual))
                    return 5.0;
                return Math.Max(3.0, Math.Ceiling(residual));
            }
        }

        // The perspective transform must convert a point before it can be measured; a point it cannot convert
        // is outside the calibrated area. Without a perspective transform every point converts.
        public bool CanConvert(ImagePoint point)
        {
            if (!HasPerspective)
                return true;
            double x;
            double y;
            return BikeFitGeometry.TryApplyPerspectiveTransform(calibration.PerspectiveTransform, point.X, point.Y, out x, out y);
        }

        // Point minus origin as (forward, up) millimetres, with the best method for points above the wheels:
        // the wheelbase scale on both axes after levelling (vertical tape-corrected), else the calibrated picture.
        // The perspective model is fitted at wheel height and compresses heights at the bars, so it is only a fallback.
        public bool TryOffset(ImagePoint point, ImagePoint origin, out double forward, out double up)
        {
            if (TryWheelbaseOffset(point, origin, calibration.VerticalScaleCorrection, out forward, out up))
                return true;
            return TryOffsetAtWheelHeight(point, origin, out forward, out up);
        }

        // Point minus origin for points at wheel height (crank, axles), where the perspective model is valid.
        public bool TryOffsetAtWheelHeight(ImagePoint point, ImagePoint origin, out double forward, out double up)
        {
            double pointForward;
            double pointDown;
            double originForward;
            double originDown;
            if (TryLocateCalibrated(point, out pointForward, out pointDown) &&
                TryLocateCalibrated(origin, out originForward, out originDown))
            {
                forward = pointForward - originForward;
                up = originDown - pointDown;
                return IsFinite(forward) && IsFinite(up);
            }
            return TryWheelbaseOffset(point, origin, calibration.VerticalScaleCorrection, out forward, out up);
        }

        // The wheelbase-scale offset before the tape vertical correction, for checking the scale against a tape.
        public bool TryUncorrectedWheelbaseOffset(ImagePoint point, ImagePoint origin, out double forward, out double up)
        {
            return TryWheelbaseOffset(point, origin, 1.0, out forward, out up);
        }

        private bool TryWheelbaseOffset(ImagePoint point, ImagePoint origin, double verticalCorrection, out double forward, out double up)
        {
            forward = 0;
            up = 0;
            if (!UsesWheelbase)
                return false;
            // Pixels are square. Once the axle line is level, the known wheelbase gives one scale for both axes.
            // This prevents reading "700c" as a measured 700 mm outside tire diameter.
            ImagePoint levelledPoint = Level(calibration, point);
            ImagePoint levelledOrigin = Level(calibration, origin);
            forward = (levelledPoint.X - levelledOrigin.X) * wheelbaseMillimetersPerPixel * forwardSign;
            up = (levelledOrigin.Y - levelledPoint.Y) * wheelbaseMillimetersPerPixel * verticalCorrection;
            return IsFinite(forward) && IsFinite(up);
        }

        // A point in calibrated bike-plane millimetres (forward, down).
        private bool TryLocateCalibrated(ImagePoint point, out double forward, out double down)
        {
            forward = 0;
            down = 0;
            if (HasPerspective)
            {
                // The ideal wheel points already put the front axle at +X.
                return BikeFitGeometry.TryApplyPerspectiveTransform(calibration.PerspectiveTransform, point.X, point.Y, out forward, out down);
            }
            if (!HasImageScale)
                return false;
            ImagePoint levelled = Level(calibration, point);
            forward = levelled.X * calibration.HorizontalMillimetersPerPixel * forwardSign;
            down = levelled.Y * calibration.VerticalMillimetersPerPixel;
            return true;
        }

        private static ImagePoint Level(BikeFrameCalibration calibration, ImagePoint point)
        {
            if (!calibration.HasLevelLine)
                return point;
            double x;
            double y;
            BikeFitGeometry.CorrectForLevel(point.X, point.Y,
                calibration.LevelFirst.X, calibration.LevelFirst.Y,
                calibration.LevelSecond.X, calibration.LevelSecond.Y,
                false, out x, out y);
            return new ImagePoint(x, y);
        }

        internal static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }

    // The grip and bar sit nearer the camera than the bike's centre line (the plane of the BB, saddle and axles that the
    // calibration measures). They look bigger by camera distance / (camera distance - offset), about the point the camera
    // looks at (the picture centre for a camera square to the bike). Apply brings a point back to the plane.
    public sealed class NearCameraCorrection
    {
        public static readonly NearCameraCorrection None = new NearCameraCorrection(0, 0, new ImagePoint());

        private readonly double cameraDistanceMillimeters;
        private readonly double offsetMillimeters;
        private readonly ImagePoint imageCentre;

        public NearCameraCorrection(double cameraDistanceMillimeters, double offsetMillimeters, ImagePoint imageCentre)
        {
            this.cameraDistanceMillimeters = cameraDistanceMillimeters;
            this.offsetMillimeters = offsetMillimeters;
            this.imageCentre = imageCentre;
        }

        public double CameraDistanceMillimeters { get { return cameraDistanceMillimeters; } }
        public double OffsetMillimeters { get { return offsetMillimeters; } }

        // 1 when off: no camera distance, no offset, or an offset of half the distance or more (not a real setup).
        public double Factor
        {
            get
            {
                if (cameraDistanceMillimeters <= 0 || offsetMillimeters <= 0 || offsetMillimeters >= cameraDistanceMillimeters * 0.5)
                    return 1.0;
                return (cameraDistanceMillimeters - offsetMillimeters) / cameraDistanceMillimeters;
            }
        }

        public bool IsApplied { get { return Factor < 1.0; } }

        public ImagePoint Apply(ImagePoint point)
        {
            double factor = Factor;
            if (factor >= 1.0)
                return point;
            return new ImagePoint(
                imageCentre.X + (point.X - imageCentre.X) * factor,
                imageCentre.Y + (point.Y - imageCentre.Y) * factor);
        }
    }

    // Which part of the handlebar the fitter clicked for the bar centre landmark.
    public enum HandlebarClickedPoint
    {
        Centre,
        RearEdge,
        FrontEdge
    }

    // The clicked bike landmarks, in picture pixels. The first four are always present.
    public sealed class BikeLandmarks
    {
        public BikeLandmarks(ImagePoint bottomBracket, ImagePoint saddleCentre, ImagePoint saddleTip, ImagePoint grip)
        {
            BottomBracket = bottomBracket;
            SaddleCentre = saddleCentre;
            SaddleTip = saddleTip;
            Grip = grip;
        }

        public ImagePoint BottomBracket { get; private set; }
        public ImagePoint SaddleCentre { get; private set; }
        public ImagePoint SaddleTip { get; private set; }
        public ImagePoint Grip { get; private set; }

        public bool HasHandlebarCentre { get; private set; }
        public ImagePoint HandlebarCentre { get; private set; }

        public bool HasWheelPoints { get; private set; }
        public ImagePoint PedalSpindle { get; private set; }
        public ImagePoint FrontAxle { get; private set; }
        public ImagePoint RearAxle { get; private set; }

        public void SetHandlebarCentre(ImagePoint handlebarCentre)
        {
            HandlebarCentre = handlebarCentre;
            HasHandlebarCentre = true;
        }

        public void SetWheelPoints(ImagePoint pedalSpindle, ImagePoint frontAxle, ImagePoint rearAxle)
        {
            PedalSpindle = pedalSpindle;
            FrontAxle = frontAxle;
            RearAxle = rearAxle;
            HasWheelPoints = true;
        }
    }

    public sealed class BikeMetricOptions
    {
        public BikeMetricOptions()
        {
            NearCamera = NearCameraCorrection.None;
            HandlebarPoint = HandlebarClickedPoint.Centre;
        }

        public NearCameraCorrection NearCamera { get; set; }
        public HandlebarClickedPoint HandlebarPoint { get; set; }
        public double HandlebarDiameterMillimeters { get; set; }

        // A tape saddle tip to grip, straight line. Grip reach becomes its horizontal part.
        public double? TapeSaddleTipToGripMillimeters { get; set; }

        // A tape saddle tip to bar centre, straight line. It sets the bar centre distance along the picture direction.
        public double? TapeSaddleTipToBarCentreMillimeters { get; set; }
    }

    public enum BikeMetricsBlock
    {
        None,
        NotCalibrated,
        OutsideCalibratedArea
    }

    // Bike measurements in millimetres (angles in degrees), with Retül's definitions:
    // Saddle height: BB to saddle centre. Setback: BB to saddle tip, horizontal, negative = behind the BB.
    // Grip reach: saddle tip to grip trough, horizontal. Grip drop: saddle centre to grip trough, negative = below.
    // Handlebar X / Y (BB to grip reach / stack): BB to grip trough. Effective seat tube angle: BB to saddle centre.
    // With the bar centre: handlebar stack / reach from the BB, handlebar reach (saddle tip to bar, horizontal),
    // handlebar drop (saddle centre to bar top, negative = below) and bar reach (bar centre to grip).
    public sealed class BikeMetrics
    {
        private BikeMetrics()
        {
            PerspectiveGripX = double.NaN;
            PerspectiveGripY = double.NaN;
        }

        public BikeMetricsBlock Block { get; private set; }
        public bool Measured { get { return Block == BikeMetricsBlock.None; } }

        public BikeScaleMethod Method { get; private set; }
        public double NearCameraFactor { get; private set; }

        public double SaddleHeight { get; private set; }
        public double SaddleSetback { get; private set; }
        public double EffectiveSeatTubeAngle { get; private set; }
        public double GripReach { get; private set; }
        public bool GripReachFromTape { get; private set; }
        public double GripDrop { get; private set; }
        public double HandlebarX { get; private set; }
        public double HandlebarY { get; private set; }

        // The wheel perspective model's BB to grip, for comparison, when the wheelbase scale was used. NaN otherwise.
        public double PerspectiveGripX { get; private set; }
        public double PerspectiveGripY { get; private set; }
        public bool HasPerspectiveComparison { get { return BikeMeasurementFrame.IsFinite(PerspectiveGripX) && BikeMeasurementFrame.IsFinite(PerspectiveGripY); } }

        public bool HasHandlebar { get; private set; }
        public bool HandlebarFromTape { get; private set; }
        public double HandlebarStack { get; private set; }
        public double HandlebarStackReach { get; private set; }
        public double HandlebarReach { get; private set; }
        public double HandlebarDrop { get; private set; }
        public double BarReach { get; private set; }

        public bool HasWheelMetrics { get; private set; }
        public double CrankLength { get; private set; }
        public double Wheelbase { get; private set; }

        public static BikeMetrics Calculate(BikeMeasurementFrame frame, BikeLandmarks landmarks, BikeMetricOptions options)
        {
            if (frame == null)
                throw new ArgumentNullException("frame");
            if (landmarks == null)
                throw new ArgumentNullException("landmarks");
            if (options == null)
                options = new BikeMetricOptions();
            NearCameraCorrection nearCamera = options.NearCamera ?? NearCameraCorrection.None;

            BikeMetrics metrics = new BikeMetrics();
            metrics.Method = frame.Method;
            metrics.NearCameraFactor = nearCamera.Factor;
            if (frame.Method == BikeScaleMethod.None)
                return Blocked(metrics, BikeMetricsBlock.NotCalibrated);

            ImagePoint bottomBracket = landmarks.BottomBracket;
            ImagePoint grip = nearCamera.Apply(landmarks.Grip);
            ImagePoint bar = landmarks.HasHandlebarCentre ? nearCamera.Apply(landmarks.HandlebarCentre) : new ImagePoint();
            if (!frame.CanConvert(bottomBracket) || !frame.CanConvert(landmarks.SaddleCentre) || !frame.CanConvert(landmarks.SaddleTip) ||
                !frame.CanConvert(grip) || (landmarks.HasHandlebarCentre && !frame.CanConvert(bar)) ||
                (landmarks.HasWheelPoints && (!frame.CanConvert(landmarks.PedalSpindle) || !frame.CanConvert(landmarks.FrontAxle) || !frame.CanConvert(landmarks.RearAxle))))
                return Blocked(metrics, BikeMetricsBlock.OutsideCalibratedArea);

            double saddleX, saddleY, tipX, tipY, gripX, gripY;
            if (!frame.TryOffset(landmarks.SaddleCentre, bottomBracket, out saddleX, out saddleY) ||
                !frame.TryOffset(landmarks.SaddleTip, bottomBracket, out tipX, out tipY) ||
                !frame.TryOffset(grip, bottomBracket, out gripX, out gripY))
                return Blocked(metrics, BikeMetricsBlock.OutsideCalibratedArea);

            metrics.SaddleHeight = Math.Sqrt((saddleX * saddleX) + (saddleY * saddleY));
            metrics.SaddleSetback = tipX;
            metrics.EffectiveSeatTubeAngle = Math.Atan2(saddleY, -saddleX) * 180.0 / Math.PI;
            metrics.HandlebarX = gripX;
            metrics.HandlebarY = gripY;
            metrics.GripDrop = gripY - saddleY;
            metrics.GripReach = gripX - tipX;
            if (options.TapeSaddleTipToGripMillimeters.HasValue)
            {
                // A tape gives the straight line saddle tip to grip; Retül's grip reach is its horizontal part.
                double tape = options.TapeSaddleTipToGripMillimeters.Value;
                double rise = gripY - tipY;
                double horizontalSquared = (tape * tape) - (rise * rise);
                if (horizontalSquared > 0)
                {
                    metrics.GripReach = Math.Sqrt(horizontalSquared);
                    metrics.GripReachFromTape = true;
                }
            }

            double perspectiveX, perspectiveY;
            if (frame.UsesWheelbase && frame.HasPerspective && frame.TryOffsetAtWheelHeight(grip, bottomBracket, out perspectiveX, out perspectiveY))
            {
                metrics.PerspectiveGripX = perspectiveX;
                metrics.PerspectiveGripY = perspectiveY;
            }

            if (landmarks.HasHandlebarCentre)
            {
                double barX, barY;
                if (!frame.TryOffset(bar, bottomBracket, out barX, out barY))
                    return Blocked(metrics, BikeMetricsBlock.OutsideCalibratedArea);
                double barRadius = options.HandlebarDiameterMillimeters / 2.0;
                // A clicked rear edge is one radius behind the centre; a clicked front edge is one radius ahead.
                if (options.HandlebarPoint == HandlebarClickedPoint.RearEdge)
                    barX += barRadius;
                else if (options.HandlebarPoint == HandlebarClickedPoint.FrontEdge)
                    barX -= barRadius;

                if (options.TapeSaddleTipToBarCentreMillimeters.HasValue)
                {
                    double vx = barX - tipX;
                    double vy = barY - tipY;
                    double length = Math.Sqrt((vx * vx) + (vy * vy));
                    if (length > 1.0)
                    {
                        double factor = options.TapeSaddleTipToBarCentreMillimeters.Value / length;
                        barX = tipX + (vx * factor);
                        barY = tipY + (vy * factor);
                        metrics.HandlebarFromTape = true;
                    }
                }

                metrics.HasHandlebar = true;
                metrics.HandlebarStack = barY;
                metrics.HandlebarStackReach = barX;
                metrics.HandlebarReach = barX - tipX;
                metrics.HandlebarDrop = barY + barRadius - saddleY;
                metrics.BarReach = gripX - barX;
            }

            if (landmarks.HasWheelPoints)
            {
                double crankX, crankY, axleX, axleY;
                if (!frame.TryOffsetAtWheelHeight(landmarks.PedalSpindle, bottomBracket, out crankX, out crankY) ||
                    !frame.TryOffsetAtWheelHeight(landmarks.FrontAxle, landmarks.RearAxle, out axleX, out axleY))
                    return Blocked(metrics, BikeMetricsBlock.OutsideCalibratedArea);
                metrics.HasWheelMetrics = true;
                metrics.CrankLength = Math.Sqrt((crankX * crankX) + (crankY * crankY));
                metrics.Wheelbase = Math.Abs(axleX);
            }

            return metrics;
        }

        private static BikeMetrics Blocked(BikeMetrics metrics, BikeMetricsBlock block)
        {
            metrics.Block = block;
            return metrics;
        }
    }

    public enum TapeVerticalOutcome
    {
        Applied,
        NoWheelbaseScale,
        UnstablePoints,
        TapeShorterThanHorizontal,
        CorrectionTooLarge
    }

    public enum TapeScaleAgreement
    {
        Agrees,
        Off,
        WellOff
    }

    // Checks the wheelbase scale against a tape saddle height (BB to saddle centre) and gives the vertical correction
    // that makes the two agree. The corrected height equals the tape by construction, so the real accuracy figure is how
    // far the wheel calibration alone was from the tape.
    public sealed class TapeVerticalCheck
    {
        public const double MinimumCorrection = 0.75;
        public const double MaximumCorrection = 1.35;

        private TapeVerticalCheck()
        {
        }

        public TapeVerticalOutcome Outcome { get; private set; }
        public double Correction { get; private set; }
        public double WheelEstimateMillimeters { get; private set; }
        public double DifferencePercent { get; private set; }

        public TapeScaleAgreement Agreement
        {
            get
            {
                double difference = Math.Abs(DifferencePercent);
                return difference <= 1.5 ? TapeScaleAgreement.Agrees : difference <= 3.0 ? TapeScaleAgreement.Off : TapeScaleAgreement.WellOff;
            }
        }

        public static TapeVerticalCheck Run(BikeMeasurementFrame frame, ImagePoint bottomBracket, ImagePoint saddleCentre, double tapeSaddleHeightMillimeters)
        {
            if (frame == null)
                throw new ArgumentNullException("frame");
            TapeVerticalCheck check = new TapeVerticalCheck();
            double dx, dy;
            if (!frame.UsesWheelbase)
                return check.With(TapeVerticalOutcome.NoWheelbaseScale);
            if (!frame.TryUncorrectedWheelbaseOffset(saddleCentre, bottomBracket, out dx, out dy) || Math.Abs(dy) < 1.0)
                return check.With(TapeVerticalOutcome.UnstablePoints);

            double target = tapeSaddleHeightMillimeters;
            double verticalSquared = (target * target) - (dx * dx);
            if (verticalSquared <= 0)
                return check.With(TapeVerticalOutcome.TapeShorterThanHorizontal);

            check.WheelEstimateMillimeters = Math.Sqrt((dx * dx) + (dy * dy));
            check.DifferencePercent = (check.WheelEstimateMillimeters - target) / target * 100.0;
            check.Correction = Math.Sqrt(verticalSquared) / Math.Abs(dy);
            if (check.Correction < MinimumCorrection || check.Correction > MaximumCorrection)
                return check.With(TapeVerticalOutcome.CorrectionTooLarge);
            return check.With(TapeVerticalOutcome.Applied);
        }

        private TapeVerticalCheck With(TapeVerticalOutcome outcome)
        {
            Outcome = outcome;
            return this;
        }
    }
}
