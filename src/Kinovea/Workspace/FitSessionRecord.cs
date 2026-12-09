/*
Copyright (C) 2026 Cassette Fit Studio.

This file is part of Cassette Motion Pro and is distributed under the
GNU General Public License version 2.
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace CassetteMotionPro.Workspace
{
    [Serializable]
    public class FitSessionRecord
    {
        public Guid Id { get; set; }
        // Folder name used for this session's media, evidence and reports. Assigned once and never
        // recomputed, so editing the session date later cannot move the destination folders.
        public string StorageKey { get; set; }
        public string Title { get; set; }
        public DateTime SessionDate { get; set; }
        public string Status { get; set; }
        public string FitTemplateName { get; set; }
        public string FitTemplateBikeType { get; set; }
        public string FitProtocolBikeType { get; set; }
        public string FitProtocolCompletedSteps { get; set; }
        public string CameraSetupProfileName { get; set; }
        public string CameraSetupLeftRole { get; set; }
        public string CameraSetupRightRole { get; set; }
        public Guid RepeatFitSourceSessionId { get; set; }
        public string RepeatFitSourceTitle { get; set; }
        public DateTime RepeatFitSourceDate { get; set; }
        public string Goals { get; set; }
        public string Notes { get; set; }
        public string FitSummaryMainGoal { get; set; }
        public string FitSummaryKeyFindings { get; set; }
        public string FitSummaryChangesMade { get; set; }
        public string FitSummaryRecommendations { get; set; }
        public string FitChangeRecommendationDraft { get; set; }
        public string FitChangeRecommendationAppliedText { get; set; }
        public string FitSummaryFollowUp { get; set; }
        public string AssistedWorkflowLastStage { get; set; }
        public string AssistedWorkflowSkippedStages { get; set; }
        public string AssistedWorkflowSkipNotes { get; set; }
        public string AssistedWorkflowRecoverySummary { get; set; }
        public DateTime AssistedWorkflowLastSavedUtc { get; set; }
        public DateTime AssistedWorkflowReportGeneratedUtc { get; set; }
        public string FitDayFieldTestSummary { get; set; }
        public DateTime FitDayFieldTestCompletedUtc { get; set; }
        public bool FitDayFieldTestHasFriction { get; set; }
        public bool FitDayFieldTestComplete { get; set; }
        public string HandoffWhatToSend { get; set; }
        public string HandoffClientMessage { get; set; }
        public string HandoffHomework { get; set; }
        public string HandoffNextAppointment { get; set; }
        public string HandoffInternalNotes { get; set; }
        public List<FitFollowUpEntry> FollowUps { get; set; }
        public List<FitSessionTimelineEvent> TimelineEvents { get; set; }
        public List<FitPositionRecord> FitPositions { get; set; }

        public string LeftVideoPath { get; set; }
        public string RightVideoPath { get; set; }

        // Retained so sessions created by the first 0.3 build remain readable.
        public string SideVideoPath { get; set; }
        public string FrontVideoPath { get; set; }
        public string RearVideoPath { get; set; }
        public string BeforeVideoPath { get; set; }
        public string AfterVideoPath { get; set; }
        public string BeforeReportImagePath { get; set; }
        public string AfterReportImagePath { get; set; }
        public string SideBySideReportImagePath { get; set; }
        public string FavoriteFrameBeforeNotes { get; set; }
        public string FavoriteFrameAfterNotes { get; set; }
        public string FavoriteFrameComparisonQuality { get; set; }
        public DateTime FavoriteFrameComparisonApprovedUtc { get; set; }
        public string MeasurementReferenceImagePath { get; set; }
        public bool HideBeforeMeasurementsInReport { get; set; }
        public bool HideSideBySideImageInReport { get; set; }
        public bool HideBeforeImageInReport { get; set; }
        public bool HideAfterImageInReport { get; set; }
        public bool HideMeasurementReferenceImageInReport { get; set; }
        public bool HideMeasurementCaptureTraceInReport { get; set; }
        public string ReportLogoStyle { get; set; }
        public string ReportApprovalNotes { get; set; }
        public string ReportApprovalFingerprint { get; set; }
        public DateTime ReportApprovedUtc { get; set; }
        public string ReportDeliveryFormat { get; set; }
        public string ReportDeliveryOutputPath { get; set; }
        public DateTime ReportDeliveryPreparedUtc { get; set; }

        public string SaddleHeightBefore { get; set; }
        public string SaddleHeightAfter { get; set; }
        public string SaddleSetbackBefore { get; set; }
        public string SaddleSetbackAfter { get; set; }
        public string HandlebarReachBefore { get; set; }
        public string HandlebarReachAfter { get; set; }
        public string HandlebarDropBefore { get; set; }
        public string HandlebarDropAfter { get; set; }
        // Retül-standard measurements (1.42.0)
        public string GripDropBefore { get; set; }
        public string GripDropAfter { get; set; }
        public string HandlebarStackBefore { get; set; }
        public string HandlebarStackAfter { get; set; }
        public string HandlebarStackReachBefore { get; set; }
        public string HandlebarStackReachAfter { get; set; }
        public string BarReachBefore { get; set; }
        public string BarReachAfter { get; set; }
        public string EffSeatTubeAngleBefore { get; set; }
        public string EffSeatTubeAngleAfter { get; set; }
        public string FrameStackBefore { get; set; }
        public string FrameStackAfter { get; set; }
        public string FrameReachBefore { get; set; }
        public string FrameReachAfter { get; set; }
        // Which definitions the bike measurements were taken with: "Retül definitions" from 1.42.0; empty = the older
        // ones (hood top, straight-line saddle tip to hood, Handlebar X/Y to the bar centre in advanced mode).
        public const string RetulMeasurementStandard = "Retül definitions";
        public string BikeMeasurementStandardBefore { get; set; }
        public string BikeMeasurementStandardAfter { get; set; }
        public string SaddleTipToGripReachBefore { get; set; }
        public string SaddleTipToGripReachAfter { get; set; }
        public string HandlebarXBefore { get; set; }
        public string HandlebarXAfter { get; set; }
        public string HandlebarYBefore { get; set; }
        public string HandlebarYAfter { get; set; }
        public string CrankLengthBefore { get; set; }
        public string CrankLengthAfter { get; set; }
        public string WheelbaseBefore { get; set; }
        public string WheelbaseAfter { get; set; }
        public string CleatPositionBefore { get; set; }
        public string CleatPositionAfter { get; set; }
        public string BikeMetricsCaptureMethodBefore { get; set; }
        public string BikeMetricsCaptureMethodAfter { get; set; }
        public string BikeMetricsLevelReferenceBefore { get; set; }
        public string BikeMetricsLevelReferenceAfter { get; set; }
        public string BikeMetricsSetbackConventionBefore { get; set; }
        public string BikeMetricsSetbackConventionAfter { get; set; }
        public string BikeMetricsCameraSetupBefore { get; set; }
        public string BikeMetricsCameraSetupAfter { get; set; }
        public string AssistedBikeLandmarksBeforeSummary { get; set; }
        public string AssistedBikeLandmarksAfterSummary { get; set; }
        public string AssistedBikeLandmarksBeforeEvidencePath { get; set; }
        public string AssistedBikeLandmarksAfterEvidencePath { get; set; }

        // Bike sizing: rider body measurements (cm), choices, and the saved estimate.
        public string RiderHeight { get; set; }
        public string RiderInseam { get; set; }
        public string RiderSternalNotchHeight { get; set; }
        public string RiderArmLength { get; set; }
        public string RiderShoulderWidth { get; set; }
        public string RiderFlexibility { get; set; }
        public string SizingBikeType { get; set; }
        public string SizingRidingStyle { get; set; }
        public string SizingBackAngle { get; set; }
        public string SizingShoulderAngle { get; set; }
        public string SizingStemLength { get; set; }
        public string SizingStemAngle { get; set; }
        public string SizingSpacers { get; set; }
        public string SizingHeadTubeAngle { get; set; }
        public string SizingBarReach { get; set; }
        public string SizingPadRise { get; set; }
        public string SizingHeadsetStack { get; set; }
        public string SizingSaddleHeight { get; set; }
        public string SizingSummary { get; set; }
        public bool HideSizingInReport { get; set; }

        public string KneeAngleBefore { get; set; }
        public string KneeAngleAfter { get; set; }
        public string HipAngleBefore { get; set; }
        public string HipAngleAfter { get; set; }
        public string AnkleAngleBefore { get; set; }
        public string AnkleAngleAfter { get; set; }
        public string TorsoAngleBefore { get; set; }
        public string TorsoAngleAfter { get; set; }
        public string ShoulderAngleBefore { get; set; }
        public string ShoulderAngleAfter { get; set; }
        public string ElbowAngleBefore { get; set; }
        public string ElbowAngleAfter { get; set; }
        public string ShortClipTrackingBeforeSummary { get; set; }
        public string ShortClipTrackingAfterSummary { get; set; }
        public string ShortClipTrackingBeforeEvidencePath { get; set; }
        public string ShortClipTrackingAfterEvidencePath { get; set; }
        public string PedalCycleBeforeSummary { get; set; }
        public string PedalCycleAfterSummary { get; set; }
        public string PedalCycleBeforeEvidencePath { get; set; }
        public string PedalCycleAfterEvidencePath { get; set; }
        public string PedalCycleTrendBeforeSummary { get; set; }
        public string PedalCycleTrendAfterSummary { get; set; }
        public string PedalCycleTrendBeforeEvidencePath { get; set; }
        public string PedalCycleTrendAfterEvidencePath { get; set; }
        public string TrackingQualityReviewSummary { get; set; }
        public string TrackingCalibrationReferenceName { get; set; }
        public string TrackingCalibrationKnownDimensionMm { get; set; }
        public string TrackingCalibrationPixelSpan { get; set; }
        public string TrackingCalibrationTestOneMm { get; set; }
        public string TrackingCalibrationTestTwoMm { get; set; }
        public string TrackingCalibrationTestThreeMm { get; set; }
        public string TrackingCalibrationAccuracySummary { get; set; }
        public string AssistedMeasurementAccuracySummary { get; set; }
        public string AssistedMeasurementAccuracyNotes { get; set; }
        public string AssistedMeasurementAccuracyApprovedUtc { get; set; }
        public List<MeasurementRepeatabilityCheck> MeasurementRepeatabilityChecks { get; set; }
        public string DualCameraLeftVideoPath { get; set; }
        public string DualCameraRightVideoPath { get; set; }
        public string DualCameraLeftRole { get; set; }
        public string DualCameraRightRole { get; set; }
        public string DualCameraEventOneLeftMs { get; set; }
        public string DualCameraEventOneRightMs { get; set; }
        public string DualCameraEventTwoLeftMs { get; set; }
        public string DualCameraEventTwoRightMs { get; set; }
        public string DualCameraSynchronizationSummary { get; set; }
        public string SmartMeasurementBeforeSummary { get; set; }
        public string SmartMeasurementAfterSummary { get; set; }
        public string SmartMeasurementBeforeEvidencePath { get; set; }
        public string SmartMeasurementAfterEvidencePath { get; set; }

        public DateTime CreatedUtc { get; set; }
        public DateTime ModifiedUtc { get; set; }

        [XmlIgnore]
        public string FolderPath { get; set; }

        [XmlIgnore]
        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Title))
                    return Title.Trim();
                return SessionDate == DateTime.MinValue ? "Bike Fit Session" : SessionDate.ToString("MMM d, yyyy");
            }
        }

        [XmlIgnore]
        public string StorageFolderName
        {
            get
            {
                if (IsSafeStorageKey(StorageKey))
                    return StorageKey;
                return BuildStorageKey(false);
            }
        }

        // Fixes the storage folder name the first time it is needed and returns it.
        // Existing sessions keep the name the app already used for them, so nothing moves on upgrade.
        public string EnsureStorageKey()
        {
            if (!IsSafeStorageKey(StorageKey))
                StorageKey = BuildStorageKey(true);
            return StorageKey;
        }

        private string BuildStorageKey(bool randomForDraft)
        {
            DateTime date = SessionDate == DateTime.MinValue ? DateTime.Today : SessionDate;
            string id;
            if (Id != Guid.Empty)
                id = Id.ToString("N").Substring(0, 8);
            else if (randomForDraft)
                id = Guid.NewGuid().ToString("N").Substring(0, 8);
            else
                id = "pending";
            return string.Format("{0:yyyy-MM-dd}_{1}", date, id);
        }

        // A key read from session.xml becomes part of a file path, so reject anything that could
        // leave the session folder (separators, "..", drive letters, invalid characters).
        public static bool IsSafeStorageKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key) || key.Length > 80)
                return false;
            if (key != key.Trim() || key == "." || key == ".." || key.EndsWith("."))
                return false;
            return key.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
        }

        [XmlIgnore]
        public string ManifestPath
        {
            get { return Path.Combine(FolderPath ?? string.Empty, "session.xml"); }
        }
    }

    [Serializable]
    public class FitSessionTimelineEvent
    {
        public DateTime OccurredUtc { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
    }

    [Serializable]
    public class FitPositionRecord
    {
        public Guid Id { get; set; }
        public int Sequence { get; set; }
        public string Name { get; set; }
        public string Phase { get; set; }
        public string ChangeNotes { get; set; }
        public DateTime CapturedUtc { get; set; }
        public bool IsFinal { get; set; }
        public string VideoPath { get; set; }
        public string ImagePath { get; set; }
        public string SaddleHeight { get; set; }
        public string SaddleSetback { get; set; }
        public string SaddleTipToGripReach { get; set; }
        public string HandlebarX { get; set; }
        public string HandlebarY { get; set; }
        public string KneeAngle { get; set; }
        public string HipAngle { get; set; }
        public string AnkleAngle { get; set; }
        public string BodyReach { get; set; }
        public string BackAngle { get; set; }
    }

    [Serializable]
    public class MeasurementRepeatabilityCheck
    {
        public string Measurement { get; set; }
        public string Phase { get; set; }
        public string Unit { get; set; }
        public double ReadingOne { get; set; }
        public double ReadingTwo { get; set; }
        public double ReadingThree { get; set; }
        public double AllowedRange { get; set; }
        public bool ApprovedForReport { get; set; }
        public DateTime CheckedUtc { get; set; }

        [XmlIgnore]
        public double Range { get { return Math.Max(ReadingOne, Math.Max(ReadingTwo, ReadingThree)) - Math.Min(ReadingOne, Math.Min(ReadingTwo, ReadingThree)); } }

        [XmlIgnore]
        public double Mean { get { return (ReadingOne + ReadingTwo + ReadingThree) / 3.0; } }

        [XmlIgnore]
        public bool WithinRange { get { return Range <= AllowedRange; } }

        public string Summary
        {
            get
            {
                return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "{0} {1}: {2:0.##}, {3:0.##}, {4:0.##} {5}; mean {6:0.##}, spread {7:0.##} (limit {8:0.##}) — {9}",
                    Phase, Measurement, ReadingOne, ReadingTwo, ReadingThree, Unit, Mean, Range, AllowedRange,
                    WithinRange ? "consistent within chosen limit" : "review landmark placement");
            }
        }
    }
}
