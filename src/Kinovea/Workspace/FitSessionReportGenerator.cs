/*
Copyright (C) 2026 Cassette Fit Studio.

This file is part of Cassette Motion Pro and is distributed under the
GNU General Public License version 2.
*/

using CassetteMotionPro.Clients;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace CassetteMotionPro.Workspace
{
    public static class FitSessionReportGenerator
    {
        private const string ConfidentialNotice = "Confidential bike fit report prepared for the named client.";
        // The product version. It is written in one place only: AssemblyVersion in Properties/AssemblyInfo.cs.
        private static readonly string ReportVersion = ReadProductVersion();
        // Subfolder of a report package that holds fitter-only files. It is never included in the client ZIP.
        public const string FitterOnlyFolderName = "Fitter Only";
        private const string BrandLogoResourceName = "CassetteMotionPro.Brand.Logo.png";

        private static string ReadProductVersion()
        {
            System.Version version = typeof(FitSessionReportGenerator).Assembly.GetName().Version;
            return version == null ? "0.0.0" : version.ToString(3);
        }

        private static StudioSettings ReportSettings { get { return StudioSettingsRepository.Current; } }
        private static string StudioName { get { return SettingOrDefault(ReportSettings.StudioName, "Cassette Fit Studio"); } }
        private static string FitterName { get { return ReportSettings.FitterName ?? string.Empty; } }
        private static string StudioPhone { get { return ReportSettings.Phone ?? string.Empty; } }
        private static string StudioEmail { get { return ReportSettings.Email ?? string.Empty; } }
        private static string StudioWebsite { get { return ReportSettings.Website ?? string.Empty; } }
        private static string PreparedByRole { get { return SettingOrDefault(ReportSettings.ReportRole, "Professional Bike Fitting"); } }

        public static string Generate(ClientRecord client, FitSessionRecord session)
        {
            if (client == null)
                throw new ArgumentNullException("client");
            if (session == null)
                throw new ArgumentNullException("session");
            string reportsPath = GetSessionReportsPath(client, session);

            string fileName = BuildFileName(session);
            string path = Path.Combine(reportsPath, fileName);
            File.WriteAllText(path, BuildHtml(client, session, ResolveAbsoluteImageSource, true), Encoding.UTF8);
            return path;
        }

        public static string GeneratePackage(ClientRecord client, FitSessionRecord session)
        {
            if (client == null)
                throw new ArgumentNullException("client");
            if (session == null)
                throw new ArgumentNullException("session");
            string reportsPath = GetSessionReportsPath(client, session);

            string packageFolder = GetUniqueDirectoryPath(Path.Combine(reportsPath, BuildPackageFolderName(client, session)));
            string imagesFolder = Path.Combine(packageFolder, "Images");
            string fitterFolder = Path.Combine(packageFolder, FitterOnlyFolderName);
            Directory.CreateDirectory(packageFolder);
            Directory.CreateDirectory(imagesFolder);
            Directory.CreateDirectory(fitterFolder);

            Dictionary<string, string> imageMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            CopyPackageImages(session, imagesFolder, imageMap);

            // Client-safe files live in the package root: no fitter notes, no internal handoff notes, no local paths.
            string reportPath = Path.Combine(packageFolder, "Bike Fit Report.html");
            File.WriteAllText(reportPath, BuildHtml(client, session, delegate(string imagePath)
            {
                return ResolvePackageImageSource(imagePath, imageMap);
            }, false), Encoding.UTF8);
            File.WriteAllText(Path.Combine(packageFolder, "Client Handoff Notes.txt"), BuildHandoffText(client, session, false), Encoding.UTF8);

            // Fitter-only working files are kept apart so they cannot be sent by accident.
            File.WriteAllText(Path.Combine(fitterFolder, "README - Open This First.txt"), BuildPackageReadmeText(client, session), Encoding.UTF8);
            File.WriteAllText(Path.Combine(fitterFolder, "Session Summary.txt"), BuildSessionSummaryText(client, session), Encoding.UTF8);
            File.WriteAllText(Path.Combine(fitterFolder, "Handoff Notes - With Internal Notes.txt"), BuildHandoffText(client, session, true), Encoding.UTF8);
            File.WriteAllText(Path.Combine(fitterFolder, "Bike Metrics Review.txt"), BuildBikeMetricsReviewText(client, session), Encoding.UTF8);
            File.WriteAllText(Path.Combine(fitterFolder, "Approved Fit Evidence.txt"), AutomatedFitEvidenceBuilder.BuildManifest(session), Encoding.UTF8);

            return packageFolder;
        }

        public static string GeneratePackageZip(ClientRecord client, FitSessionRecord session)
        {
            string packageFolder = GeneratePackage(client, session);
            string zipPath = packageFolder + ".zip";

            if (File.Exists(zipPath))
                zipPath = packageFolder + " " + DateTime.Now.ToString("HHmmss", CultureInfo.InvariantCulture) + ".zip";

            CreateClientZip(packageFolder, zipPath);
            return zipPath;
        }

        // Zips a report package for the client, leaving out the fitter-only subfolder.
        private static void CreateClientZip(string packageFolder, string zipPath)
        {
            string root = packageFolder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string fitterOnlyPrefix = FitterOnlyFolderName + Path.DirectorySeparatorChar;
            try
            {
                using (ZipArchive archive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                {
                    foreach (string file in Directory.GetFiles(packageFolder, "*", SearchOption.AllDirectories))
                    {
                        string relative = file.Substring(root.Length);
                        if (relative.StartsWith(fitterOnlyPrefix, StringComparison.OrdinalIgnoreCase))
                            continue;
                        archive.CreateEntryFromFile(file, relative.Replace(Path.DirectorySeparatorChar, '/'), CompressionLevel.Optimal);
                    }
                }
            }
            catch
            {
                try { if (File.Exists(zipPath)) File.Delete(zipPath); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                throw;
            }
        }

        public static string GenerateClientPortalPackage(ClientRecord client, FitSessionRecord session)
        {
            if (client == null)
                throw new ArgumentNullException("client");
            if (session == null)
                throw new ArgumentNullException("session");

            string reportsPath = GetSessionReportsPath(client, session);
            string date = session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("yyyy-MM-dd") : session.SessionDate.ToString("yyyy-MM-dd");
            string clientName = CleanFileName(string.IsNullOrWhiteSpace(client.DisplayName) ? "Client" : client.DisplayName);
            string packageFolder = GetUniqueDirectoryPath(Path.Combine(reportsPath, date + " - " + clientName + " - Client Portal Package"));
            string mediaFolder = Path.Combine(packageFolder, "Approved Media");
            Directory.CreateDirectory(packageFolder);
            Directory.CreateDirectory(mediaFolder);

            Dictionary<string, string> imageMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            CopyPackageImages(session, mediaFolder, imageMap, "Approved Media");
            File.WriteAllText(Path.Combine(packageFolder, "Bike Fit Report.html"), BuildHtml(client, session, delegate(string imagePath)
            {
                return ResolvePackageImageSource(imagePath, imageMap);
            }, false), Encoding.UTF8);
            File.WriteAllText(Path.Combine(packageFolder, "index.html"), BuildClientPortalIndex(client, session), Encoding.UTF8);
            File.WriteAllText(Path.Combine(packageFolder, "Recommendations.txt"), BuildClientRecommendationsText(client, session), Encoding.UTF8);
            File.WriteAllText(Path.Combine(packageFolder, "Follow-Up Plan.txt"), BuildClientFollowUpText(client, session), Encoding.UTF8);
            File.WriteAllText(Path.Combine(packageFolder, "package.json"), BuildPortalMetadata(client, session, imageMap.Count), Encoding.UTF8);

            string zipPath = packageFolder + ".zip";
            if (File.Exists(zipPath))
                zipPath = packageFolder + " " + DateTime.Now.ToString("HHmmss", CultureInfo.InvariantCulture) + ".zip";
            ZipFile.CreateFromDirectory(packageFolder, zipPath);
            return packageFolder;
        }

        private static string BuildFileName(FitSessionRecord session)
        {
            string title = CleanFileName(string.IsNullOrWhiteSpace(session.Title) ? "Bike Fit Report" : session.Title);
            string date = session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("yyyy-MM-dd") : session.SessionDate.ToString("yyyy-MM-dd");
            return date + " - " + title + ".html";
        }

        public static string GetSessionReportsPath(ClientRecord client, FitSessionRecord session)
        {
            if (client == null)
                throw new ArgumentNullException("client");
            if (session == null)
                throw new ArgumentNullException("session");
            if (string.IsNullOrEmpty(client.ReportsPath))
                throw new InvalidOperationException("The client Reports folder is not available.");

            string reportsPath = Path.Combine(client.ReportsPath, "Fit Sessions", session.StorageFolderName);
            Directory.CreateDirectory(reportsPath);
            return reportsPath;
        }

        private static string BuildPackageReadmeText(ClientRecord client, FitSessionRecord session)
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("Cassette Motion Pro - Open This First");
            text.AppendLine("=====================================");
            text.AppendLine();
            text.AppendLine("Client: " + ValueOrPlaceholder(client.DisplayName));
            text.AppendLine("Bike: " + ValueOrPlaceholder(client.BikeDescription));
            text.AppendLine("Session: " + ValueOrPlaceholder(session.DisplayName));
            text.AppendLine("Date: " + (session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("MMM d, yyyy") : session.SessionDate.ToString("MMM d, yyyy")));
            AddStudioContactText(text);
            text.AppendLine();
            text.AppendLine("FITTER ONLY - do not send the contents of this folder to the client.");
            text.AppendLine("This 'Fitter Only' subfolder is left out of the ZIP package automatically.");
            text.AppendLine("If you share the package folder itself, share it without this subfolder.");
            text.AppendLine();
            text.AppendLine("Start here");
            text.AppendLine("----------");
            text.AppendLine("1. Open the Bike Fit Report.html one folder up to view the client report.");
            text.AppendLine("2. Open Session Summary.txt for a quick plain-text overview, including fitter notes.");
            text.AppendLine("3. Open Bike Metrics Review.txt to check missing values or values that may need another look.");
            text.AppendLine("4. Open Handoff Notes - With Internal Notes.txt for your internal follow-up notes. The client copy (Client Handoff Notes.txt, one folder up) leaves the internal notes out.");
            text.AppendLine("5. Open Approved Fit Evidence.txt to see the automatic inventory of saved measurements and approved visuals.");
            text.AppendLine("6. The Images folder, one folder up, contains the approved report evidence copied into this package.");
            text.AppendLine();
            text.AppendLine("Suggested flow");
            text.AppendLine("--------------");
            text.AppendLine("- Review the metrics text file before sending the report.");
            text.AppendLine("- Open the HTML report and use Print / Save PDF if you want a PDF copy.");
            text.AppendLine("- Keep the report, the Images folder and Client Handoff Notes together so the report can find its images.");
            text.AppendLine();
            text.AppendLine("Reminder");
            text.AppendLine("--------");
            text.AppendLine("Bike Metrics Review is advisory. It helps catch missing or unusual values, but it does not block reporting.");
            text.AppendLine("Saddle setback behind BB should be negative; in front of BB should be positive.");
            return text.ToString();
        }

        private static string BuildSessionSummaryText(ClientRecord client, FitSessionRecord session)
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("Cassette Motion Pro - Session Summary");
            text.AppendLine("=====================================");
            text.AppendLine();
            text.AppendLine("Client: " + ValueOrPlaceholder(client.DisplayName));
            text.AppendLine("Bike: " + ValueOrPlaceholder(client.BikeDescription));
            text.AppendLine("Session: " + ValueOrPlaceholder(session.DisplayName));
            text.AppendLine("Date: " + (session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("MMM d, yyyy") : session.SessionDate.ToString("MMM d, yyyy")));
            AddStudioContactText(text);
            text.AppendLine("Status: " + ValueOrPlaceholder(session.Status));
            text.AppendLine("Report view: " + (session.HideBeforeMeasurementsInReport ? "Final fit only" : "Before / After"));
            text.AppendLine();

            AddSummarySection(text, "Rider goals", session.Goals);
            AddSummarySection(text, "Fit summary - Main goal", session.FitSummaryMainGoal);
            AddSummarySection(text, "Fit summary - Key findings", session.FitSummaryKeyFindings);
            AddSummarySection(text, "Fit summary - Changes made", session.FitSummaryChangesMade);
            AddSummarySection(text, "Fit summary - Recommendations", session.FitSummaryRecommendations);
            AddSummarySection(text, "Fit summary - Follow-up plan", session.FitSummaryFollowUp);

            if (session.FitPositions != null && session.FitPositions.Count > 0)
            {
                text.AppendLine("Position history");
                text.AppendLine("----------------");
                foreach (FitPositionRecord position in session.FitPositions.OrderBy(item => item.Sequence))
                {
                    if (position == null)
                        continue;
                    text.Append("- " + position.Sequence.ToString(CultureInfo.InvariantCulture) + ". " + ValueOrPlaceholder(position.Name));
                    text.Append(" · " + ValueOrPlaceholder(position.Phase));
                    if (position.IsFinal)
                        text.Append(" · FINAL");
                    if (!string.IsNullOrWhiteSpace(position.ChangeNotes))
                        text.Append(" — " + position.ChangeNotes.Trim());
                    text.AppendLine();
                }
                text.AppendLine();
            }

            text.AppendLine("Key bike metrics");
            text.AppendLine("----------------");
            AddSummaryMetric(text, "Saddle height", session.SaddleHeightBefore, session.SaddleHeightAfter, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, "Saddle setback", session.SaddleSetbackBefore, session.SaddleSetbackAfter, !session.HideBeforeMeasurementsInReport);
            bool retul = UsesRetulDefinitions(session);
            AddSummaryMetric(text, retul ? "Grip reach" : "Saddle tip to hood reach (older definition)", session.SaddleTipToGripReachBefore, session.SaddleTipToGripReachAfter, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, retul ? "BB to grip reach" : "Handlebar X (older definition)", session.HandlebarXBefore, session.HandlebarXAfter, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, retul ? "BB to grip stack" : "Handlebar Y (older definition)", session.HandlebarYBefore, session.HandlebarYAfter, !session.HideBeforeMeasurementsInReport);
            foreach (ReportRow extra in RetulExtraRows(session))
                AddSummaryMetric(text, extra.Label, extra.Before, extra.After, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, "Crank length", session.CrankLengthBefore, session.CrankLengthAfter, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, "Wheelbase", session.WheelbaseBefore, session.WheelbaseAfter, !session.HideBeforeMeasurementsInReport);
            text.AppendLine();

            text.AppendLine("Body angles");
            text.AppendLine("-----------");
            AddSummaryMetric(text, "Knee angle", session.KneeAngleBefore, session.KneeAngleAfter, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, "Hip angle", session.HipAngleBefore, session.HipAngleAfter, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, "Ankle angle", session.AnkleAngleBefore, session.AnkleAngleAfter, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, "Body reach", session.TorsoAngleBefore, session.TorsoAngleAfter, !session.HideBeforeMeasurementsInReport);
            AddSummaryMetric(text, "Back angle", session.ShoulderAngleBefore, session.ShoulderAngleAfter, !session.HideBeforeMeasurementsInReport);
            text.AppendLine();

            AddSummarySection(text, "Before short-clip tracking", session.ShortClipTrackingBeforeSummary);
            AddSummarySection(text, "After short-clip tracking", session.ShortClipTrackingAfterSummary);
            AddSummarySection(text, "Before pedal-cycle review", session.PedalCycleBeforeSummary);
            AddSummarySection(text, "After pedal-cycle review", session.PedalCycleAfterSummary);
            AddSummarySection(text, "Before pedal-cycle trends", session.PedalCycleTrendBeforeSummary);
            AddSummarySection(text, "After pedal-cycle trends", session.PedalCycleTrendAfterSummary);
            AddSummarySection(text, "Tracking and camera quality", session.TrackingQualityReviewSummary);
            AddSummarySection(text, "Tracking calibration and accuracy", session.TrackingCalibrationAccuracySummary);
            AddSummarySection(text, "Assisted measurement accuracy review", session.AssistedMeasurementAccuracySummary);
            AddSummarySection(text, "Assisted measurement fitter notes", session.AssistedMeasurementAccuracyNotes);
            if (session.MeasurementRepeatabilityChecks != null)
                foreach (MeasurementRepeatabilityCheck check in session.MeasurementRepeatabilityChecks)
                    if (check.ApprovedForReport)
                        AddSummarySection(text, "Fitter-approved measurement repeatability", check.Summary);
            AddSummarySection(text, "Dual-camera synchronization", session.DualCameraSynchronizationSummary);
            AddSummarySection(text, "Assisted workflow recovery review", session.AssistedWorkflowRecoverySummary);
            AddSummarySection(text, "Before smart measurement frames", session.SmartMeasurementBeforeSummary);
            AddSummarySection(text, "After smart measurement frames", session.SmartMeasurementAfterSummary);
            AddSummarySection(text, "Favorite-frame comparison quality", session.FavoriteFrameComparisonQuality);
            AddSummarySection(text, "Favorite Before frame notes", session.FavoriteFrameBeforeNotes);
            AddSummarySection(text, "Favorite After frame notes", session.FavoriteFrameAfterNotes);
            AddSummarySection(text, "Before assisted bike landmarks", session.AssistedBikeLandmarksBeforeSummary);
            AddSummarySection(text, "After assisted bike landmarks", session.AssistedBikeLandmarksAfterSummary);

            AddSummarySection(text, "Recommendations and notes", session.Notes);

            if (HasHandoffContent(session))
            {
                text.AppendLine("Handoff reminder");
                text.AppendLine("----------------");
                text.AppendLine("This session has handoff notes. Open Handoff Notes - With Internal Notes.txt before sending follow-up.");
                text.AppendLine();
            }

            text.AppendLine("Package files");
            text.AppendLine("-------------");
            text.AppendLine("Client-safe (package root and ZIP):");
            text.AppendLine("- Bike Fit Report.html");
            text.AppendLine("- Client Handoff Notes.txt");
            text.AppendLine("- Images folder");
            text.AppendLine("Fitter only (never in the ZIP):");
            text.AppendLine("- Fitter Only\\Session Summary.txt");
            text.AppendLine("- Fitter Only\\Bike Metrics Review.txt");
            text.AppendLine("- Fitter Only\\Handoff Notes - With Internal Notes.txt");
            text.AppendLine("- Fitter Only\\Approved Fit Evidence.txt");
            return text.ToString();
        }

        private static string BuildHandoffText(ClientRecord client, FitSessionRecord session, bool includeInternalNotes)
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("Cassette Motion Pro - Client Handoff Notes");
            text.AppendLine("==========================================");
            text.AppendLine();
            text.AppendLine("Client: " + ValueOrPlaceholder(client.DisplayName));
            text.AppendLine("Bike: " + ValueOrPlaceholder(client.BikeDescription));
            text.AppendLine("Session: " + ValueOrPlaceholder(session.DisplayName));
            text.AppendLine("Date: " + (session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("MMM d, yyyy") : session.SessionDate.ToString("MMM d, yyyy")));
            text.AppendLine();
            AddHandoffSection(text, "What to send", session.HandoffWhatToSend);
            AddHandoffSection(text, "Client follow-up message", session.HandoffClientMessage);
            AddHandoffSection(text, "Homework / ride instructions", session.HandoffHomework);
            AddHandoffSection(text, "Next appointment", session.HandoffNextAppointment);
            if (includeInternalNotes)
                AddHandoffSection(text, "Internal notes", session.HandoffInternalNotes);
            return text.ToString();
        }

        private static string BuildBikeMetricsReviewText(ClientRecord client, FitSessionRecord session)
        {
            List<string> issues = new List<string>();
            List<string> warnings = new List<string>();

            ReviewRequiredMetric(issues, "Saddle height", session.SaddleHeightBefore, session.SaddleHeightAfter, "Use Guided Capture or Distance from BB center to saddle top. Confirm the value is entered in mm.");
            ReviewRequiredMetric(issues, "Saddle setback", session.SaddleSetbackBefore, session.SaddleSetbackAfter, "Use horizontal distance from BB vertical line to saddle tip. Negative is OK when the saddle tip is behind the BB.");
            ReviewRequiredMetric(issues, "Grip reach", session.SaddleTipToGripReachBefore, session.SaddleTipToGripReachAfter, "Use the horizontal distance from the saddle tip to the trough of the grip.");
            ReviewRequiredMetric(issues, "BB to grip reach", session.HandlebarXBefore, session.HandlebarXAfter, "Use the horizontal distance from the BB centre to the trough of the grip.");
            ReviewRequiredMetric(issues, "BB to grip stack", session.HandlebarYBefore, session.HandlebarYAfter, "Use the vertical distance from the BB centre to the trough of the grip. Recheck image level/calibration if this looks strange.");

            ReviewMetricRange(warnings, "Saddle height After", session.SaddleHeightAfter, 500, 900, "mm", "If low or high, recheck calibration and the BB to saddle top click points.");
            ReviewMetricRange(warnings, "Saddle setback After", session.SaddleSetbackAfter, -120, 60, "mm", "Behind BB should be negative. If the sign is backwards, use Flip Setback Sign or re-enter the value.");
            ReviewMetricRange(warnings, "Grip reach After", session.SaddleTipToGripReachAfter, 350, 800, "mm", "If short or long, confirm you clicked the saddle tip and the trough of the grip.");
            ReviewMetricRange(warnings, "BB to grip reach After", session.HandlebarXAfter, 300, 700, "mm", "Confirm this is the horizontal distance from the BB to the trough of the grip.");
            ReviewMetricRange(warnings, "BB to grip stack After", session.HandlebarYAfter, 400, 950, "mm", "Confirm the image is level and the vertical direction is correct.");

            StringBuilder text = new StringBuilder();
            text.AppendLine("Cassette Motion Pro - Bike Metrics Review");
            text.AppendLine("==========================================");
            text.AppendLine();
            text.AppendLine("Client: " + ValueOrPlaceholder(client.DisplayName));
            text.AppendLine("Bike: " + ValueOrPlaceholder(client.BikeDescription));
            text.AppendLine("Session: " + ValueOrPlaceholder(session.DisplayName));
            text.AppendLine("Date: " + (session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("MMM d, yyyy") : session.SessionDate.ToString("MMM d, yyyy")));
            text.AppendLine();

            if (issues.Count == 0 && warnings.Count == 0)
            {
                text.AppendLine("Status: Ready for report");
                text.AppendLine();
                text.AppendLine("The key Bike Metrics are filled in and the final values look within broad expected ranges.");
                text.AppendLine();
                text.AppendLine("Next action: generate, preview, package, or zip the report.");
            }
            else
            {
                text.AppendLine("Status: Needs review");
                text.AppendLine();
                AddReviewSection(text, "Missing key values", issues);
                AddReviewSection(text, "Values to double-check", warnings);
                text.AppendLine("Next action");
                text.AppendLine("-----------");
                text.AppendLine("Recheck Guided Capture, calibration, or manual entries as needed.");
            }

            text.AppendLine();
            text.AppendLine("Reminder");
            text.AppendLine("--------");
            text.AppendLine("These checks are advisory. They do not block saving, reporting, packaging, or zipping.");
            text.AppendLine("Saddle setback behind BB should be negative; in front of BB should be positive.");
            return text.ToString();
        }

        private static void AddReviewSection(StringBuilder text, string label, List<string> items)
        {
            text.AppendLine(label);
            text.AppendLine(new string('-', label.Length));
            if (items.Count == 0)
            {
                text.AppendLine("None");
                text.AppendLine();
                return;
            }

            foreach (string item in items)
                text.AppendLine("- " + item);
            text.AppendLine();
        }

        private static void ReviewRequiredMetric(List<string> issues, string label, string before, string after, string nextAction)
        {
            if (string.IsNullOrWhiteSpace(before) && string.IsNullOrWhiteSpace(after))
            {
                issues.Add(label + ": Before and After are empty. Next action: " + nextAction);
                return;
            }

            if (string.IsNullOrWhiteSpace(after))
                issues.Add(label + ": After is empty. Next action: enter final/After value before reporting.");

            if (string.IsNullOrWhiteSpace(before))
                issues.Add(label + ": Before is empty. This is OK for final-only reports, but fill it in if you want Before / After comparison.");
        }

        private static void ReviewMetricRange(List<string> warnings, string label, string value, double minimum, double maximum, string unit, string nextAction)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            double parsed;
            if (!TryParseMeasurementNumber(value, out parsed))
            {
                warnings.Add(label + ": could not be read as a number from \"" + value + "\". Next action: enter like 742 mm or -35 mm.");
                return;
            }

            if (parsed < minimum || parsed > maximum)
                warnings.Add(label + ": " + value + " is outside the broad review range of " + minimum.ToString("0") + " to " + maximum.ToString("0") + " " + unit + ". Next action: " + nextAction);
        }

        private static bool TryParseMeasurementNumber(string value, out double number)
        {
            return MeasurementNumber.TryParse(value, out number);
        }

        private static void AddHandoffSection(StringBuilder text, string label, string value)
        {
            text.AppendLine(label);
            text.AppendLine(new string('-', label.Length));
            text.AppendLine(ValueOrPlaceholder(value));
            text.AppendLine();
        }

        private static void AddSummarySection(StringBuilder text, string label, string value)
        {
            text.AppendLine(label);
            text.AppendLine(new string('-', label.Length));
            text.AppendLine(ValueOrPlaceholder(value));
            text.AppendLine();
        }

        private static void AddStudioContactText(StringBuilder text)
        {
            text.AppendLine("Prepared by: " + StudioName);
            text.AppendLine("Role: " + PreparedByRole);
            AddStudioContactTextRow(text, "Fitter", FitterName);
            AddStudioContactTextRow(text, "Phone", StudioPhone);
            AddStudioContactTextRow(text, "Email", StudioEmail);
            AddStudioContactTextRow(text, "Website", StudioWebsite);
        }

        private static void AddStudioContactTextRow(StringBuilder text, string label, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                text.AppendLine(label + ": " + value.Trim());
        }

        private static void AddStudioContactGrid(StringBuilder html)
        {
            html.AppendLine("<div class=\"contact-grid\">");
            AddStudioContactGridRow(html, "Fitter", FitterName);
            AddStudioContactGridRow(html, "Phone", StudioPhone);
            AddStudioContactGridRow(html, "Email", StudioEmail);
            AddStudioContactGridRow(html, "Website", StudioWebsite);
            html.AppendLine("</div>");
        }

        private static void AddStudioContactGridRow(StringBuilder html, string label, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                html.AppendLine("<div class=\"contact-label\">" + Encode(label) + "</div><div>" + Encode(value.Trim()) + "</div>");
        }

        private static string BuildStudioContactLine()
        {
            List<string> parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(StudioPhone)) parts.Add(StudioPhone.Trim());
            if (!string.IsNullOrWhiteSpace(StudioEmail)) parts.Add(StudioEmail.Trim());
            if (!string.IsNullOrWhiteSpace(StudioWebsite)) parts.Add(StudioWebsite.Trim());
            return string.Join(" · ", parts.ToArray());
        }

        private static void AddSummaryMetric(StringBuilder text, string label, string before, string after, bool includeBefore)
        {
            if (includeBefore)
                text.AppendLine("- " + label + ": Before " + ValueOrPlaceholder(before) + " | After " + ValueOrPlaceholder(after) + " | Change " + FormatTextChange(before, after));
            else
                text.AppendLine("- " + label + ": " + ValueOrPlaceholder(after));
        }

        private static string FormatTextChange(string before, string after)
        {
            double beforeValue;
            double afterValue;
            string beforeUnit;
            string afterUnit;

            if (!TryParseMeasurement(before, out beforeValue, out beforeUnit) || !TryParseMeasurement(after, out afterValue, out afterUnit))
                return "Not calculated";

            double difference = afterValue - beforeValue;
            string unit = string.IsNullOrWhiteSpace(afterUnit) ? beforeUnit : afterUnit;
            if (!string.IsNullOrWhiteSpace(unit))
                unit = " " + unit.Trim();
            string sign = difference > 0 ? "+" : string.Empty;
            return sign + difference.ToString("0.##", CultureInfo.InvariantCulture) + unit;
        }

        private static bool HasHandoffContent(FitSessionRecord session)
        {
            return !string.IsNullOrWhiteSpace(session.HandoffWhatToSend) ||
                !string.IsNullOrWhiteSpace(session.HandoffClientMessage) ||
                !string.IsNullOrWhiteSpace(session.HandoffHomework) ||
                !string.IsNullOrWhiteSpace(session.HandoffNextAppointment) ||
                !string.IsNullOrWhiteSpace(session.HandoffInternalNotes);
        }

        private static string ValueOrPlaceholder(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "Not recorded" : value.Trim();
        }

        private static string BuildPackageFolderName(ClientRecord client, FitSessionRecord session)
        {
            string clientName = CleanFileName(string.IsNullOrWhiteSpace(client.DisplayName) ? "Client" : client.DisplayName);
            string title = CleanFileName(string.IsNullOrWhiteSpace(session.Title) ? "Bike Fit" : session.Title);
            string date = session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("yyyy-MM-dd") : session.SessionDate.ToString("yyyy-MM-dd");
            return (date + " - " + clientName + " - " + title + " - Cassette Motion Pro Report Package").Trim();
        }

        private static string BuildClientPortalIndex(ClientRecord client, FitSessionRecord session)
        {
            string sessionDate = session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("MMMM d, yyyy") : session.SessionDate.ToString("MMMM d, yyyy");
            StringBuilder html = new StringBuilder();
            html.AppendLine("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">");
            html.AppendLine("<title>" + Encode(client.DisplayName) + " · Bike Fit</title>");
            html.AppendLine("<style>body{margin:0;font-family:'Segoe UI',system-ui,-apple-system,Roboto,'Helvetica Neue',Arial,sans-serif;background:#e9efea;color:#18201d}.page{max-width:900px;margin:36px auto;background:#fff;border-radius:26px;overflow:hidden;box-shadow:0 24px 70px rgba(10,20,14,.15)}header{padding:42px;background:#111a16;color:#fff}small{color:#b8f34a;font-weight:900;letter-spacing:.16em}h1{font-size:40px;margin:10px 0 6px}header p{color:#c8d2cc}.content{padding:34px}.welcome{font-size:18px;line-height:1.55}.cards{display:grid;grid-template-columns:repeat(3,1fr);gap:16px;margin:28px 0}.card{display:block;text-decoration:none;color:#18201d;border:1px solid #dce5df;border-radius:18px;padding:20px;background:#f8faf8}.card strong{display:block;font-size:17px;margin-bottom:7px}.card span{color:#68766f;font-size:14px}.card{transition:transform .14s ease,box-shadow .14s ease,border-color .14s ease}.card:hover{transform:translateY(-2px);box-shadow:0 12px 26px rgba(10,20,14,.12);border-color:#92c52f}.card:focus-visible{outline:3px solid #557b00;outline-offset:3px}.primary{background:#b8f34a;border-color:#92c52f}.contact{border-top:1px solid #e1e7e3;padding-top:22px;color:#68766f;line-height:1.6}@media(max-width:700px){.page{margin:0;border-radius:0}.cards{grid-template-columns:1fr}header,.content{padding:26px}h1{font-size:32px}}</style></head><body>");
            html.AppendLine("<div class=\"page\"><header><small>CASSETTE MOTION PRO</small><h1>Your Bike Fit</h1><p>" + Encode(client.DisplayName) + " · " + Encode(sessionDate) + " · " + Encode(client.BikeDescription) + "</p></header><div class=\"content\">");
            html.AppendLine("<div class=\"welcome\">Your completed fit information is organized below. Start with the full report, then review the recommendations and follow-up plan.</div>");
            html.AppendLine("<div class=\"cards\"><a class=\"card primary\" href=\"Bike Fit Report.html\"><strong>Open Bike Fit Report</strong><span>Measurements, approved images, comparisons, and fit summary.</span></a>");
            html.AppendLine("<a class=\"card\" href=\"Recommendations.txt\"><strong>Recommendations</strong><span>Client-ready guidance approved by your fitter.</span></a>");
            html.AppendLine("<a class=\"card\" href=\"Follow-Up Plan.txt\"><strong>Follow-Up Plan</strong><span>Adaptation guidance, homework, and next steps.</span></a></div>");
            html.AppendLine("<div class=\"contact\"><strong>Prepared by " + Encode(StudioName) + "</strong><br>" + Encode(FitterName) + " · " + Encode(PreparedByRole) + "<br>" + Encode(BuildStudioContactLine()) + "</div>");
            html.AppendLine("</div></div></body></html>");
            return html.ToString();
        }

        private static string BuildClientRecommendationsText(ClientRecord client, FitSessionRecord session)
        {
            StringBuilder text = NewClientFileHeader("Recommendations", client, session);
            text.AppendLine(ValueOrPlaceholder(session.FitSummaryRecommendations));
            text.AppendLine();
            text.AppendLine("These recommendations were prepared for this fit session. Contact your fitter before making additional changes if comfort or symptoms change.");
            return text.ToString();
        }

        private static string BuildClientFollowUpText(ClientRecord client, FitSessionRecord session)
        {
            StringBuilder text = NewClientFileHeader("Follow-Up Plan", client, session);
            AddHandoffSection(text, "Fit follow-up plan", session.FitSummaryFollowUp);
            AddHandoffSection(text, "Message from your fitter", session.HandoffClientMessage);
            AddHandoffSection(text, "Ride instructions / homework", session.HandoffHomework);
            AddHandoffSection(text, "Next appointment", session.HandoffNextAppointment);
            text.AppendLine("If discomfort increases or new symptoms appear, stop and contact an appropriate qualified professional.");
            return text.ToString();
        }

        private static StringBuilder NewClientFileHeader(string title, ClientRecord client, FitSessionRecord session)
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("Cassette Motion Pro - " + title);
            text.AppendLine(new string('=', 22 + title.Length));
            text.AppendLine();
            text.AppendLine("Client: " + ValueOrPlaceholder(client.DisplayName));
            text.AppendLine("Bike: " + ValueOrPlaceholder(client.BikeDescription));
            text.AppendLine("Session: " + ValueOrPlaceholder(session.DisplayName));
            text.AppendLine("Date: " + (session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("MMM d, yyyy") : session.SessionDate.ToString("MMM d, yyyy")));
            text.AppendLine();
            return text;
        }

        private static string BuildPortalMetadata(ClientRecord client, FitSessionRecord session, int approvedImageCount)
        {
            string sessionDate = session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("yyyy-MM-dd") : session.SessionDate.ToString("yyyy-MM-dd");
            return "{\r\n" +
                "  \"packageType\": \"cassette-motion-pro-client-portal\",\r\n" +
                "  \"packageVersion\": \"" + ReportVersion + "\",\r\n" +
                "  \"createdUtc\": \"" + DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture) + "\",\r\n" +
                "  \"clientName\": \"" + JsonEscape(client.DisplayName) + "\",\r\n" +
                "  \"sessionName\": \"" + JsonEscape(session.DisplayName) + "\",\r\n" +
                "  \"sessionDate\": \"" + sessionDate + "\",\r\n" +
                "  \"studioName\": \"" + JsonEscape(StudioName) + "\",\r\n" +
                "  \"approvedImageCount\": " + approvedImageCount.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                "}\r\n";
        }

        private static string JsonEscape(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n");
        }

        private static string GetUniqueDirectoryPath(string basePath)
        {
            if (!Directory.Exists(basePath))
                return basePath;

            for (int index = 2; index < 1000; index++)
            {
                string candidate = basePath + " " + index.ToString(CultureInfo.InvariantCulture);
                if (!Directory.Exists(candidate))
                    return candidate;
            }

            return basePath + " " + DateTime.Now.ToString("HHmmss", CultureInfo.InvariantCulture);
        }

        private static void CopyPackageImages(FitSessionRecord session, string imagesFolder, Dictionary<string, string> imageMap)
        {
            CopyPackageImages(session, imagesFolder, imageMap, "Images");
        }

        private static void CopyPackageImages(FitSessionRecord session, string imagesFolder, Dictionary<string, string> imageMap, string relativeFolder)
        {
            FitEvidenceBundle evidence = AutomatedFitEvidenceBuilder.Collect(session);
            foreach (FitEvidenceImage image in evidence.Images)
                CopyPackageImage(image.Path, image.Label, imagesFolder, imageMap, relativeFolder);
        }

        private static void CopyPackageImage(string sourcePath, string label, string imagesFolder, Dictionary<string, string> imageMap)
        {
            CopyPackageImage(sourcePath, label, imagesFolder, imageMap, "Images");
        }

        private static void CopyPackageImage(string sourcePath, string label, string imagesFolder, Dictionary<string, string> imageMap, string relativeFolder)
        {
            if (!HasReportImage(sourcePath))
                return;

            string sourceKey = Path.GetFullPath(sourcePath);
            if (imageMap.ContainsKey(sourceKey))
                return;

            string extension = Path.GetExtension(sourcePath);
            if (string.IsNullOrWhiteSpace(extension))
                extension = ".jpg";

            string fileName = CleanFileName(label);
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = "Image";

            string destinationPath = Path.Combine(imagesFolder, fileName + extension);
            int index = 2;
            while (File.Exists(destinationPath))
            {
                destinationPath = Path.Combine(imagesFolder, fileName + " " + index.ToString(CultureInfo.InvariantCulture) + extension);
                index++;
            }

            File.Copy(sourcePath, destinationPath, false);
            imageMap[sourceKey] = relativeFolder + "/" + Uri.EscapeDataString(Path.GetFileName(destinationPath)).Replace("%20", " ");
        }

        private static string ResolveAbsoluteImageSource(string imagePath)
        {
            return new Uri(imagePath).AbsoluteUri;
        }

        private static string ResolvePackageImageSource(string imagePath, Dictionary<string, string> imageMap)
        {
            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                string sourceKey = Path.GetFullPath(imagePath);
                if (imageMap.ContainsKey(sourceKey))
                    return imageMap[sourceKey];
            }

            return ResolveAbsoluteImageSource(imagePath);
        }

        private static string BuildHtml(ClientRecord client, FitSessionRecord session, Func<string, string> imageSourceResolver, bool includeFitterNotes)
        {
            StringBuilder html = new StringBuilder();
            FitEvidenceBundle evidence = AutomatedFitEvidenceBuilder.Collect(session);
            bool useCmBadge = string.Equals(session.ReportLogoStyle, "CM", StringComparison.OrdinalIgnoreCase);
            bool hideBrandLogo = string.Equals(session.ReportLogoStyle, "None", StringComparison.OrdinalIgnoreCase);
            string brandLogoDataUri = useCmBadge || hideBrandLogo
                ? null
                : GetBrandLogoDataUri();
            bool hasVisualReview = (!session.HideSideBySideImageInReport && HasReportImage(session.SideBySideReportImagePath)) ||
                (!session.HideBeforeImageInReport && HasReportImage(session.BeforeReportImagePath)) ||
                (!session.HideAfterImageInReport && HasReportImage(session.AfterReportImagePath));
            bool hasMeasurementReference = !session.HideMeasurementReferenceImageInReport && HasReportImage(session.MeasurementReferenceImagePath);
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang=\"en\">");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset=\"utf-8\">");
            html.AppendLine("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">");
            html.AppendLine("<title>" + Encode(client.DisplayName) + " Bike Fit Report</title>");
            html.AppendLine("<style>");
            html.AppendLine(":root{--ink:#17211d;--muted:#68776f;--line:#dce5df;--soft:#f5f8f6;--brand:#b8f34a;--brand-dark:#557b00;--deep:#0a100e;--warm:#f4f0e8;}");
            html.AppendLine("*{box-sizing:border-box;}");
            html.AppendLine("html{-webkit-text-size-adjust:100%;text-size-adjust:100%}body{font-family:'Segoe UI',system-ui,-apple-system,Roboto,'Helvetica Neue',Arial,sans-serif;margin:0;background:linear-gradient(180deg,#edf2ed 0%,#dde6df 100%);color:var(--ink);}");
            html.AppendLine(".page{max-width:1080px;margin:30px auto;background:white;border-radius:26px;box-shadow:0 24px 72px rgba(12,19,16,.16);overflow:hidden;}");
            html.AppendLine(".hero{background:radial-gradient(circle at 82% 18%,rgba(184,243,74,.22),transparent 28%),linear-gradient(135deg,#090f0d 0%,#14231d 58%,#27351f 100%);color:white;padding:48px 54px 38px;position:relative;}");
            html.AppendLine(".hero:after{content:\"\";position:absolute;left:50px;right:50px;bottom:0;height:1px;background:linear-gradient(90deg,rgba(184,243,74,.7),rgba(255,255,255,.08));}");
            html.AppendLine(".hero-top{display:flex;justify-content:space-between;align-items:flex-start;gap:20px;}");
            html.AppendLine(".brand-lockup{display:flex;align-items:center;gap:14px;}");
            html.AppendLine(".brand-logo{width:54px;height:54px;border-radius:16px;object-fit:contain;background:rgba(255,255,255,.08);border:1px solid rgba(255,255,255,.16);padding:7px;box-shadow:0 10px 22px rgba(0,0,0,.18);}");
            html.AppendLine(".brand-mark{width:54px;height:54px;border-radius:16px;background:rgba(184,243,74,.16);border:1px solid rgba(184,243,74,.34);display:flex;align-items:center;justify-content:center;color:var(--brand);font-weight:900;font-size:22px;letter-spacing:-.08em;box-shadow:0 10px 22px rgba(0,0,0,.18);}");
            html.AppendLine(".eyebrow{color:var(--brand);font-size:12px;font-weight:900;letter-spacing:.2em;text-transform:uppercase;}");
            html.AppendLine("h1{margin:9px 0 9px;font-size:46px;line-height:1.02;letter-spacing:-.045em;}");
            html.AppendLine("h2{margin:38px 0 12px;font-size:22px;letter-spacing:-.01em;display:flex;align-items:center;gap:10px;}");
            html.AppendLine("h2:before{content:\"\";width:8px;height:26px;border-radius:999px;background:var(--brand);display:inline-block;}");
            html.AppendLine("h3{margin:22px 0 8px;font-size:15px;color:#2f3b36;text-transform:uppercase;letter-spacing:.08em;}");
            html.AppendLine(".muted{color:var(--muted);}");
            html.AppendLine(".hero .muted{color:#c4cec8;}");
            html.AppendLine(".report-subtitle{font-size:16px;margin-top:8px;max-width:620px;}");
            html.AppendLine(".print-button{border:0;border-radius:999px;background:var(--brand);color:var(--deep);font-weight:900;padding:13px 20px;cursor:pointer;box-shadow:0 10px 26px rgba(0,0,0,.22);white-space:nowrap;}");
            html.AppendLine(".hero-grid{display:grid;grid-template-columns:repeat(4,1fr);gap:13px;margin-top:32px;}");
            html.AppendLine(".hero-card{background:rgba(255,255,255,.085);border:1px solid rgba(255,255,255,.16);border-radius:17px;padding:15px 16px;box-shadow:inset 0 1px 0 rgba(255,255,255,.06);}");
            html.AppendLine(".hero-card .label{color:var(--brand);font-size:10px;font-weight:900;text-transform:uppercase;letter-spacing:.12em;}");
            html.AppendLine(".hero-card .value{font-size:15px;font-weight:800;margin-top:6px;line-height:1.25;}");
            html.AppendLine(".prepared-card{margin-top:18px;background:rgba(255,255,255,.07);border:1px solid rgba(255,255,255,.14);border-radius:18px;padding:15px 16px;display:grid;grid-template-columns:1fr 1.2fr;gap:18px;align-items:start;}");
            html.AppendLine(".prepared-card .label{color:var(--brand);font-size:10px;font-weight:900;text-transform:uppercase;letter-spacing:.12em;margin-bottom:4px;}");
            html.AppendLine(".prepared-card .value{font-size:14px;font-weight:800;line-height:1.35;}");
            html.AppendLine(".prepared-card .contact{text-align:right;color:#c4cec8;font-size:13px;line-height:1.45;}");
            html.AppendLine(".contact-grid{display:grid;grid-template-columns:auto 1fr;gap:3px 10px;}");
            html.AppendLine(".contact-grid .contact-label{font-weight:900;color:var(--brand);text-transform:uppercase;font-size:10px;letter-spacing:.1em;}");
            html.AppendLine(".review-strip{background:#f4ffe8;border-bottom:1px solid #d2e6b6;color:#24302b;padding:17px 50px;}");
            html.AppendLine(".preview-guide{background:#fff8d9;border-bottom:1px solid #eadb9a;color:#4b4430;padding:13px 50px;font-size:13px;font-weight:750;}");
            html.AppendLine(".review-title{font-weight:900;font-size:12px;text-transform:uppercase;letter-spacing:.13em;margin-bottom:9px;}");
            html.AppendLine(".review-list{display:grid;grid-template-columns:repeat(4,1fr);gap:8px;margin:0;padding:0;list-style:none;font-size:13px;}");
            html.AppendLine(".review-list li{background:rgba(255,255,255,.7);border:1px solid rgba(36,48,43,.1);border-radius:999px;padding:8px 12px;font-weight:650;}");
            html.AppendLine(".content{padding:38px 50px 50px;}");
            html.AppendLine(".client-lead{margin:0 0 26px;padding:24px 26px;border-radius:22px;background:linear-gradient(135deg,#17251f,#263a2c);color:white;display:grid;grid-template-columns:1.25fr .75fr;gap:24px;align-items:center;box-shadow:0 14px 30px rgba(19,35,27,.13);}");
            html.AppendLine(".client-lead .kicker{color:var(--brand);font-size:11px;font-weight:900;text-transform:uppercase;letter-spacing:.16em;margin-bottom:8px;}");
            html.AppendLine(".client-lead .headline{font-size:24px;font-weight:850;line-height:1.18;letter-spacing:-.02em;}");
            html.AppendLine(".client-lead .copy{color:#d2dcd6;font-size:14px;line-height:1.55;margin-top:8px;}");
            html.AppendLine(".client-lead .session-stamp{border-left:1px solid rgba(255,255,255,.16);padding-left:24px;}");
            html.AppendLine(".client-lead .session-stamp strong{display:block;color:var(--brand);font-size:12px;text-transform:uppercase;letter-spacing:.1em;margin-bottom:6px;}");
            html.AppendLine(".client-lead .session-stamp span{display:block;font-size:15px;font-weight:800;line-height:1.45;}");
            html.AppendLine(".summary{display:grid;grid-template-columns:1fr 1fr;gap:18px;margin-top:16px;}");
            html.AppendLine(".summary .panel:only-child{grid-column:1 / -1;}");
            html.AppendLine(".fit-summary{display:grid;grid-template-columns:1fr 1fr;gap:18px;margin-top:14px;}");
            html.AppendLine(".fit-summary .panel{min-height:118px;border-left:5px solid var(--brand);}");
            html.AppendLine(".fit-summary .wide{grid-column:1 / -1;}");
            html.AppendLine(".fit-summary .recommendation{background:linear-gradient(135deg,#f6ffe7,#eef7e7);border-color:#cfe3b6;}");
            html.AppendLine(".fit-summary .follow-up{background:linear-gradient(135deg,#f7f4ed,#fbfaf7);border-left-color:#c8b98c;}");
            html.AppendLine(".panel{background:linear-gradient(180deg,#fbfcfb 0%,var(--soft) 100%);border:1px solid var(--line);border-radius:20px;padding:20px;box-shadow:0 8px 22px rgba(31,45,38,.05);}");
            html.AppendLine(".panel-title{font-weight:900;font-size:12px;text-transform:uppercase;letter-spacing:.12em;color:#51615a;margin-bottom:11px;}");
            html.AppendLine(".panel table{border:1px solid var(--line);border-radius:14px;overflow:hidden;}");
            html.AppendLine(".note{white-space:pre-wrap;background:var(--soft);border:1px solid #e1e8e4;border-radius:18px;padding:18px;line-height:1.5;}");
            html.AppendLine(".summary-text{white-space:pre-wrap;line-height:1.5;}");
            html.AppendLine(".table-wrap{border:1px solid var(--line);border-radius:16px;overflow:hidden;margin-top:11px;box-shadow:0 8px 18px rgba(31,45,38,.04);}");
            html.AppendLine("table{width:100%;border-collapse:separate;border-spacing:0;margin:0;}");
            html.AppendLine("th,td{text-align:left;border-bottom:1px solid #edf1ee;padding:12px 13px;vertical-align:top;}");
            html.AppendLine("tr:last-child td{border-bottom:0;}");
            html.AppendLine("th{font-size:11px;text-transform:uppercase;letter-spacing:.09em;color:#5c6862;background:#f1f5f2;}");
            html.AppendLine("th.before{color:#6e6251;background:#f5f1e9;}th.after{color:#35580a;background:#eff8df;}th.change-head{color:#34423b;}");
            html.AppendLine("tr:nth-child(even) td{background:#fbfcfb;}");
            html.AppendLine("td:first-child{font-weight:650;color:#24302b;}");
            html.AppendLine(".media-grid{display:grid;grid-template-columns:1fr 1fr;gap:18px;margin-top:14px;}");
            html.AppendLine(".media-card{border:1px solid #c9d5cf;border-radius:20px;background:#0f1714;min-height:190px;display:flex;align-items:center;justify-content:center;text-align:center;color:#9eaba5;position:relative;overflow:hidden;box-shadow:0 10px 24px rgba(15,23,20,.12);}");
            html.AppendLine(".media-card.full{margin-top:14px;}");
            html.AppendLine(".media-card img{display:block;width:100%;height:270px;object-fit:contain;background:#0f1714;}");
            html.AppendLine(".media-card.full img{height:410px;}");
            html.AppendLine(".media-label{position:absolute;left:13px;top:13px;background:rgba(13,19,17,.88);color:white;border-radius:999px;padding:7px 12px;font-size:12px;font-weight:800;}");
            html.AppendLine(".change{font-weight:900;color:#0d1311;}");
            html.AppendLine(".positive,.negative{color:#355c4a;}");
            html.AppendLine(".final-snapshot{display:grid;grid-template-columns:repeat(auto-fit,minmax(140px,1fr));gap:12px;margin-top:14px;}");
            html.AppendLine(".snapshot-card{border:1px solid var(--line);border-top:4px solid var(--brand);border-radius:15px;background:#fbfcfb;padding:14px 13px;min-height:82px;}");
            html.AppendLine(".snapshot-label{font-size:10px;font-weight:900;text-transform:uppercase;letter-spacing:.08em;color:#627069;}");
            html.AppendLine(".snapshot-value{font-size:17px;font-weight:900;color:var(--deep);margin-top:7px;}");
            html.AppendLine(".report-meta{margin-top:10px;font-size:11px;color:#89968f;letter-spacing:.03em;}");
            html.AppendLine(".section-kicker{color:#6d7c75;font-size:13px;margin-top:-4px;margin-bottom:13px;max-width:760px;}");
            html.AppendLine(".section-card{background:white;border:1px solid #e6ece8;border-radius:22px;padding:22px;margin-top:16px;box-shadow:0 10px 26px rgba(31,45,38,.045);}");
            html.AppendLine(".prepared-footer{margin-top:38px;border-top:1px solid #e5ebe7;padding-top:20px;display:grid;grid-template-columns:1.2fr 1.2fr;gap:22px;color:#4f5f58;}");
            html.AppendLine(".prepared-footer .label{font-weight:900;font-size:11px;text-transform:uppercase;letter-spacing:.12em;color:#51615a;margin-bottom:6px;}");
            html.AppendLine(".prepared-footer .value{font-weight:800;color:#1f2b25;}");
            html.AppendLine(".confidential{margin-top:12px;background:#f6f8f6;border:1px solid #e5ebe7;border-radius:14px;padding:12px 14px;font-size:12px;color:#607169;}");
            html.AppendLine(".footer{margin-top:18px;color:var(--muted);font-size:12px;display:flex;justify-content:space-between;gap:20px;}");
            html.AppendLine("td,th,.snapshot-value,.hero-card .value,.change{font-variant-numeric:tabular-nums;}");
            html.AppendLine(".print-button{transition:transform .12s ease,box-shadow .12s ease;}.print-button:hover{transform:translateY(-1px);box-shadow:0 14px 30px rgba(0,0,0,.3);}.print-button:focus-visible{outline:3px solid #fff;outline-offset:3px;}");
            html.AppendLine("tbody tr:hover td{background:#f3f9ea;}");
            html.AppendLine("@page{size:Letter portrait;margin:11mm;}");
            html.AppendLine(".screen-only{display:block;}");
            html.AppendLine("@media print{*{-webkit-print-color-adjust:exact;print-color-adjust:exact}body{background:white;font-size:10.5pt}.page{box-shadow:none;margin:0;max-width:none;border-radius:0;overflow:visible}.hero{padding:25px 28px 22px;border-radius:0}.hero:after{left:28px;right:28px}.content{padding:20px 28px 18px}.print-button,.review-strip,.preview-guide,.screen-only{display:none!important}tbody tr:hover td{background:inherit}.hero-grid{margin-top:20px}.hero-card{padding:11px 12px}.prepared-card{padding:11px 13px;margin-top:13px}.client-lead{padding:18px 20px;margin-bottom:18px}.media-card{min-height:100px}.media-card img{height:235px}.media-card.full img{height:330px}.hero-grid,.summary,.fit-summary,.final-snapshot,.media-grid,.section-card,.prepared-footer,.table-wrap,.panel,.media-card,.client-lead{break-inside:avoid;page-break-inside:avoid}h2,h3{break-after:avoid;page-break-after:avoid}h2{margin-top:28px}.section-card{padding:17px;margin-top:11px;box-shadow:none}.table-wrap{box-shadow:none}thead{display:table-header-group}tr{break-inside:avoid;page-break-inside:avoid}.footer{padding-bottom:2mm}}");
            html.AppendLine("@media(max-width:760px){.hero-grid,.summary,.fit-summary,.media-grid,.review-list,.prepared-footer,.final-snapshot,.client-lead{grid-template-columns:1fr}.fit-summary .wide{grid-column:auto}.prepared-card{display:block}.prepared-card .contact{text-align:left;margin-top:10px}.client-lead .session-stamp{border-left:0;border-top:1px solid rgba(255,255,255,.16);padding:16px 0 0}.page{margin:0;border-radius:0}.hero{padding:30px 20px 24px}.hero-top{flex-wrap:wrap}h1{font-size:34px}.content{padding:24px 16px 32px}.review-strip,.preview-guide{padding-left:20px;padding-right:20px}.table-wrap{overflow-x:auto}th,td{padding:10px 8px;font-size:13px}td:not(:first-child){white-space:nowrap}}");
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<div class=\"page\">");
            html.AppendLine("<div class=\"hero\">");
            html.AppendLine("<div class=\"hero-top\">");
            html.AppendLine("<div class=\"brand-lockup\">");
            if (useCmBadge)
                html.AppendLine("<div class=\"brand-mark\">CM</div>");
            else if (!hideBrandLogo && !string.IsNullOrEmpty(brandLogoDataUri))
                html.AppendLine("<img class=\"brand-logo\" src=\"" + brandLogoDataUri + "\" alt=\"Cassette Motion Pro logo\">");
            else if (!hideBrandLogo)
                html.AppendLine("<div class=\"brand-mark\">CM</div>");
            html.AppendLine("<div>");
            html.AppendLine("<div class=\"eyebrow\">Cassette Motion Pro</div>");
            html.AppendLine("<h1>Bike Fit Report</h1>");
            html.AppendLine("<div class=\"muted report-subtitle\">" + Encode(client.DisplayName) + " · " + Encode(client.BikeDescription) + "</div>");
            html.AppendLine("<div class=\"report-meta\">Prepared " + DateTime.Now.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) + " · Report " + Encode(session.Id == Guid.Empty ? "Draft" : session.Id.ToString("N").Substring(0, 8).ToUpperInvariant()) + "</div>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            html.AppendLine("<button class=\"print-button\" onclick=\"window.print()\">Print / Save PDF</button>");
            html.AppendLine("</div>");
            html.AppendLine("<div class=\"hero-grid\">");
            AddHeroCard(html, "Session", session.DisplayName);
            AddHeroCard(html, "Date", session.SessionDate == DateTime.MinValue ? DateTime.Today.ToString("MMM d, yyyy") : session.SessionDate.ToString("MMM d, yyyy"));
            AddHeroCard(html, "Status", session.Status);
            AddHeroCard(html, "Report View", session.HideBeforeMeasurementsInReport ? "Final fit only" : "Before / After");
            html.AppendLine("</div>");
            html.AppendLine("<div class=\"prepared-card\">");
            html.AppendLine("<div><div class=\"label\">Report prepared by</div><div class=\"value\">" + Encode(StudioName) + "<br>" + Encode(PreparedByRole) + "</div></div>");
            html.AppendLine("<div class=\"contact\">");
            AddStudioContactGrid(html);
            html.AppendLine("<div style=\"margin-top:8px\">" + Encode(ConfidentialNotice) + "</div>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            html.AppendLine("<div class=\"preview-guide\">Client preview: confirm the recommendations, measurements, branding, and selected images below. When everything looks right, choose Print / Save PDF.</div>");
            html.AppendLine("<div class=\"content\">");
            AddClientLead(html, client, session);
            html.AppendLine("<div class=\"summary\">");
            if (!string.IsNullOrWhiteSpace(session.Goals))
                html.AppendLine("<div class=\"panel\"><div class=\"panel-title\">Rider Goals</div><div class=\"note\">" + Encode(session.Goals) + "</div></div>");
            html.AppendLine("<div class=\"panel\"><div class=\"panel-title\">Session Details</div>");
            html.AppendLine("<table>");
            AddDetailRow(html, "Client", client.DisplayName);
            AddDetailRow(html, "Bike", client.BikeDescription);
            AddDetailRow(html, "Prepared by", StudioName);
            AddDetailRow(html, "Fitter", FitterName);
            AddDetailRow(html, "Measurement view", session.HideBeforeMeasurementsInReport ? "Final fit measurements only" : "Before / After comparison");
            html.AppendLine("</table>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");

            if (HasFitSummaryContent(session))
                AddFitSummarySection(html, session);

            if (HasAnyFinalPositionMetric(session))
                AddFinalPositionSnapshot(html, session);

            html.AppendLine("<div class=\"screen-only\"><h2>Report Readiness</h2>");
            html.AppendLine("<div class=\"section-kicker\">Preview-only evidence check. This section is hidden from the printed client report.</div>");
            html.AppendLine("<div class=\"final-snapshot\">");
            AddSnapshotCard(html, "Approved images", evidence.Images.Count.ToString(CultureInfo.InvariantCulture));
            AddSnapshotCard(html, "Recorded measurements", evidence.TotalMeasurements.ToString(CultureInfo.InvariantCulture));
            AddSnapshotCard(html, "Before measurements", (evidence.BeforeBikeMeasurements + evidence.BeforeRiderMeasurements).ToString(CultureInfo.InvariantCulture));
            AddSnapshotCard(html, "After measurements", (evidence.AfterBikeMeasurements + evidence.AfterRiderMeasurements).ToString(CultureInfo.InvariantCulture));
            AddSnapshotCard(html, "Before / After visuals", evidence.HasBeforeAfterVisual ? "Ready" : "Incomplete");
            html.AppendLine("</div>");
            html.AppendLine("<div class=\"note\">Only saved session evidence is collected. Hidden report images stay excluded, and fitter approval remains required before the report is shared.</div>");
            html.AppendLine("</div>");

            AddPositionHistory(html, session);

            if (hasVisualReview)
            {
                html.AppendLine("<h2>Visual Fit Review</h2>");
                html.AppendLine("<div class=\"section-kicker\">Selected Before and After evidence from the completed fit session.</div>");
                html.AppendLine("<div class=\"section-card\">");
                if (!session.HideSideBySideImageInReport && HasReportImage(session.SideBySideReportImagePath))
                    AddReportImage(html, "Side-by-side comparison", session.SideBySideReportImagePath, true, imageSourceResolver);
                if (!string.IsNullOrWhiteSpace(session.FavoriteFrameComparisonQuality) ||
                    !string.IsNullOrWhiteSpace(session.FavoriteFrameBeforeNotes) ||
                    !string.IsNullOrWhiteSpace(session.FavoriteFrameAfterNotes))
                {
                    html.AppendLine("<div class=\"note\"><strong>Favorite-frame approval:</strong> " + Encode(session.FavoriteFrameComparisonQuality) + "</div>");
                    if (!string.IsNullOrWhiteSpace(session.FavoriteFrameBeforeNotes))
                        html.AppendLine("<div class=\"note\"><strong>Before frame:</strong> " + Encode(session.FavoriteFrameBeforeNotes) + "</div>");
                    if (!string.IsNullOrWhiteSpace(session.FavoriteFrameAfterNotes))
                        html.AppendLine("<div class=\"note\"><strong>After frame:</strong> " + Encode(session.FavoriteFrameAfterNotes) + "</div>");
                }
                if ((!session.HideBeforeImageInReport && HasReportImage(session.BeforeReportImagePath)) ||
                    (!session.HideAfterImageInReport && HasReportImage(session.AfterReportImagePath)))
                {
                    html.AppendLine("<div class=\"media-grid\">");
                if (!session.HideBeforeImageInReport && HasReportImage(session.BeforeReportImagePath))
                    AddReportImage(html, "Before", session.BeforeReportImagePath, false, imageSourceResolver);
                if (!session.HideAfterImageInReport && HasReportImage(session.AfterReportImagePath))
                    AddReportImage(html, "After", session.AfterReportImagePath, false, imageSourceResolver);
                    html.AppendLine("</div>");
                }
                html.AppendLine("</div>");

            }

            if (!string.IsNullOrWhiteSpace(session.ShortClipTrackingBeforeSummary) || !string.IsNullOrWhiteSpace(session.ShortClipTrackingAfterSummary))
            {
                html.AppendLine("<h2>Short-Clip Motion Review</h2>");
                html.AppendLine("<div class=\"section-kicker\">Fitter-approved joint tracking across selected checkpoints from a short pedaling clip.</div>");
                if (!string.IsNullOrWhiteSpace(session.ShortClipTrackingBeforeSummary))
                    html.AppendLine("<div class=\"note\"><strong>Before:</strong> " + Encode(session.ShortClipTrackingBeforeSummary) + "</div>");
                if (!string.IsNullOrWhiteSpace(session.ShortClipTrackingAfterSummary))
                    html.AppendLine("<div class=\"note\"><strong>After:</strong> " + Encode(session.ShortClipTrackingAfterSummary) + "</div>");
                if (HasReportImage(session.ShortClipTrackingBeforeEvidencePath) || HasReportImage(session.ShortClipTrackingAfterEvidencePath))
                {
                    html.AppendLine("<div class=\"media-grid\">");
                    if (HasReportImage(session.ShortClipTrackingBeforeEvidencePath))
                        AddReportImage(html, "Before approved rider tracking", session.ShortClipTrackingBeforeEvidencePath, false, imageSourceResolver);
                    if (HasReportImage(session.ShortClipTrackingAfterEvidencePath))
                        AddReportImage(html, "After approved rider tracking", session.ShortClipTrackingAfterEvidencePath, false, imageSourceResolver);
                    html.AppendLine("</div>");
                }
            }

            if (!string.IsNullOrWhiteSpace(session.PedalCycleBeforeSummary) || !string.IsNullOrWhiteSpace(session.PedalCycleAfterSummary))
            {
                html.AppendLine("<h2>Pedal-Cycle Measurement Review</h2>");
                html.AppendLine("<div class=\"section-kicker\">Fitter-approved angle ranges and identified top, bottom, front, and rear crank-position checkpoints.</div>");
                if (!string.IsNullOrWhiteSpace(session.PedalCycleBeforeSummary))
                    html.AppendLine("<div class=\"note\"><strong>Before cycle:</strong> " + Encode(session.PedalCycleBeforeSummary) + "</div>");
                if (!string.IsNullOrWhiteSpace(session.PedalCycleAfterSummary))
                    html.AppendLine("<div class=\"note\"><strong>After cycle:</strong> " + Encode(session.PedalCycleAfterSummary) + "</div>");
                if (HasReportImage(session.PedalCycleBeforeEvidencePath) || HasReportImage(session.PedalCycleAfterEvidencePath))
                {
                    html.AppendLine("<div class=\"media-grid\">");
                    if (HasReportImage(session.PedalCycleBeforeEvidencePath))
                        AddReportImage(html, "Before pedal-cycle positions", session.PedalCycleBeforeEvidencePath, false, imageSourceResolver);
                    if (HasReportImage(session.PedalCycleAfterEvidencePath))
                        AddReportImage(html, "After pedal-cycle positions", session.PedalCycleAfterEvidencePath, false, imageSourceResolver);
                    html.AppendLine("</div>");
                }
                if (HasReportImage(session.PedalCycleTrendBeforeEvidencePath) || HasReportImage(session.PedalCycleTrendAfterEvidencePath))
                {
                    html.AppendLine("<h3>Angle Trends Across the Pedal Cycle</h3>");
                    html.AppendLine("<div class=\"section-kicker\">Fitter-approved knee, hip, ankle, body-reach, and back-angle traces across ordered checkpoints.</div>");
                    html.AppendLine("<div class=\"media-grid\">");
                    if (HasReportImage(session.PedalCycleTrendBeforeEvidencePath))
                        AddReportImage(html, "Before pedal-cycle angle trends", session.PedalCycleTrendBeforeEvidencePath, false, imageSourceResolver);
                    if (HasReportImage(session.PedalCycleTrendAfterEvidencePath))
                        AddReportImage(html, "After pedal-cycle angle trends", session.PedalCycleTrendAfterEvidencePath, false, imageSourceResolver);
                    html.AppendLine("</div>");
                }
            }

            if (!string.IsNullOrWhiteSpace(session.TrackingQualityReviewSummary))
            {
                html.AppendLine("<h2>Tracking and Camera Quality</h2>");
                html.AppendLine("<div class=\"section-kicker\">Advisory capture-quality review confirmed by the fitter.</div>");
                html.AppendLine("<div class=\"note\">" + Encode(session.TrackingQualityReviewSummary) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(session.TrackingCalibrationAccuracySummary))
            {
                html.AppendLine("<h2>Tracking Calibration and Accuracy</h2>");
                html.AppendLine("<div class=\"section-kicker\">Known-dimension accuracy and repeatability check confirmed by the fitter.</div>");
                html.AppendLine("<div class=\"note\">" + Encode(session.TrackingCalibrationAccuracySummary) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(session.AssistedMeasurementAccuracySummary))
            {
                html.AppendLine("<h2>Assisted Measurement Accuracy Review</h2>");
                html.AppendLine("<div class=\"section-kicker\">Workflow-quality checks reviewed and explicitly approved by the fitter.</div>");
                html.AppendLine("<div class=\"note\">" + Encode(session.AssistedMeasurementAccuracySummary) + "</div>");
                if (!string.IsNullOrWhiteSpace(session.AssistedMeasurementAccuracyApprovedUtc))
                    html.AppendLine("<div class=\"note\"><strong>Fitter approval recorded:</strong> " + Encode(session.AssistedMeasurementAccuracyApprovedUtc) + "</div>");
                if (!string.IsNullOrWhiteSpace(session.AssistedMeasurementAccuracyNotes))
                    html.AppendLine("<div class=\"note\"><strong>Fitter notes:</strong> " + Encode(session.AssistedMeasurementAccuracyNotes) + "</div>");
            }

            if (session.MeasurementRepeatabilityChecks != null && session.MeasurementRepeatabilityChecks.Any(check => check.ApprovedForReport))
            {
                html.AppendLine("<h2>Measurement Repeatability</h2>");
                html.AppendLine("<div class=\"section-kicker\">Three repeated landmark placements per measurement; fitter-approved checks only. Consistency does not establish absolute accuracy.</div>");
                foreach (MeasurementRepeatabilityCheck check in session.MeasurementRepeatabilityChecks)
                    if (check.ApprovedForReport)
                        html.AppendLine("<div class=\"note\">" + Encode(check.Summary) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(session.DualCameraSynchronizationSummary))
            {
                html.AppendLine("<h2>Dual-Camera Synchronization</h2>");
                html.AppendLine("<div class=\"section-kicker\">Fitter-confirmed matching-event offset and drift review for the paired camera views.</div>");
                html.AppendLine("<div class=\"note\">" + Encode(session.DualCameraSynchronizationSummary) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(session.AssistedWorkflowRecoverySummary))
            {
                html.AppendLine("<h2>Assisted Workflow Review</h2>");
                html.AppendLine("<div class=\"section-kicker\">Saved workflow recovery check, including fitter-approved skipped stages.</div>");
                html.AppendLine("<div class=\"note\">" + Encode(session.AssistedWorkflowRecoverySummary) + "</div>");
            }

            if (!string.IsNullOrWhiteSpace(session.SmartMeasurementBeforeSummary) || !string.IsNullOrWhiteSpace(session.SmartMeasurementAfterSummary))
            {
                html.AppendLine("<h2>Smart Measurement Capture</h2>");
                html.AppendLine("<div class=\"section-kicker\">Clear-frame suggestions for knee extension, hip closure, ankle position, body reach, and back angle.</div>");
                if (!string.IsNullOrWhiteSpace(session.SmartMeasurementBeforeSummary))
                    html.AppendLine("<div class=\"note\"><strong>Before:</strong> " + Encode(session.SmartMeasurementBeforeSummary) + "</div>");
                if (!string.IsNullOrWhiteSpace(session.SmartMeasurementAfterSummary))
                    html.AppendLine("<div class=\"note\"><strong>After:</strong> " + Encode(session.SmartMeasurementAfterSummary) + "</div>");
                if (HasReportImage(session.SmartMeasurementBeforeEvidencePath) || HasReportImage(session.SmartMeasurementAfterEvidencePath))
                {
                    html.AppendLine("<div class=\"media-grid\">");
                    if (HasReportImage(session.SmartMeasurementBeforeEvidencePath))
                        AddReportImage(html, "Before smart measurement frames", session.SmartMeasurementBeforeEvidencePath, false, imageSourceResolver);
                    if (HasReportImage(session.SmartMeasurementAfterEvidencePath))
                        AddReportImage(html, "After smart measurement frames", session.SmartMeasurementAfterEvidencePath, false, imageSourceResolver);
                    html.AppendLine("</div>");
                }
            }

            if (hasMeasurementReference)
            {
                html.AppendLine("<h2>Measurement Reference Image</h2>");
                html.AppendLine("<div class=\"section-kicker\">Image used for manual bike metric reference and scale-assisted measurements.</div>");
                html.AppendLine("<div class=\"section-card\">");
                AddReportImage(html, "Measurement reference", session.MeasurementReferenceImagePath, true, imageSourceResolver);
                html.AppendLine("</div>");
            }

            if (!string.IsNullOrWhiteSpace(session.AssistedBikeLandmarksBeforeSummary) || !string.IsNullOrWhiteSpace(session.AssistedBikeLandmarksAfterSummary))
            {
                html.AppendLine("<h2>Assisted Bike Landmark Tracking</h2>");
                html.AppendLine("<div class=\"section-kicker\">Fitter-confirmed bottom bracket, saddle, handlebar, pedal, and wheel references used to assist bike measurements.</div>");
                if (!string.IsNullOrWhiteSpace(session.AssistedBikeLandmarksBeforeSummary))
                    html.AppendLine("<div class=\"note\"><strong>Before:</strong> " + Encode(session.AssistedBikeLandmarksBeforeSummary) + "</div>");
                if (!string.IsNullOrWhiteSpace(session.AssistedBikeLandmarksAfterSummary))
                    html.AppendLine("<div class=\"note\"><strong>After:</strong> " + Encode(session.AssistedBikeLandmarksAfterSummary) + "</div>");
                if (HasReportImage(session.AssistedBikeLandmarksBeforeEvidencePath) || HasReportImage(session.AssistedBikeLandmarksAfterEvidencePath))
                {
                    html.AppendLine("<div class=\"media-grid\">");
                    if (HasReportImage(session.AssistedBikeLandmarksBeforeEvidencePath))
                        AddReportImage(html, "Before assisted bike landmarks", session.AssistedBikeLandmarksBeforeEvidencePath, false, imageSourceResolver);
                    if (HasReportImage(session.AssistedBikeLandmarksAfterEvidencePath))
                        AddReportImage(html, "After assisted bike landmarks", session.AssistedBikeLandmarksAfterEvidencePath, false, imageSourceResolver);
                    html.AppendLine("</div>");
                }
            }

            if (!session.HideSizingInReport && !string.IsNullOrWhiteSpace(session.SizingSummary))
            {
                html.AppendLine("<h2>Bike Sizing Estimate</h2>");
                html.AppendLine("<div class=\"section-kicker\">Starting position and frame size worked out from the rider's body measurements. Confirmed and adjusted during the fit.</div>");
                html.AppendLine("<div class=\"section-card\"><div style=\"font-family:Consolas,monospace;white-space:pre-wrap;font-size:13px;line-height:1.5\">" + Encode(session.SizingSummary) + "</div></div>");
            }

            html.AppendLine("<h2>Bike Measurements</h2>");
            html.AppendLine("<div class=\"section-kicker\">Position coordinates and contact-point measurements used to describe the bicycle setup.</div>");
            html.AppendLine("<div class=\"section-card\">");
            if (!session.HideMeasurementCaptureTraceInReport && HasBikeMetricsTrace(session))
            {
                html.AppendLine("<h3>Measurement capture trace</h3>");
                AddMeasurementTable(html, new[]
                {
                    Row("Capture method", session.BikeMetricsCaptureMethodBefore, session.BikeMetricsCaptureMethodAfter),
                    Row("Camera setup", session.BikeMetricsCameraSetupBefore, session.BikeMetricsCameraSetupAfter),
                    Row("Level reference", session.BikeMetricsLevelReferenceBefore, session.BikeMetricsLevelReferenceAfter),
                    Row("Saddle setback convention", session.BikeMetricsSetbackConventionBefore, session.BikeMetricsSetbackConventionAfter)
                }, !session.HideBeforeMeasurementsInReport);
            }

            bool retulTables = UsesRetulDefinitions(session);
            if (!retulTables)
                html.AppendLine("<p class=\"section-kicker\">Measured before Cassette Motion Pro used Retül's definitions: the hand point was the top of the hood and saddle-to-hood reach was a straight line, so these numbers do not compare directly with Retül reports or with later fits.</p>");
            else
                html.AppendLine("<p class=\"section-kicker\">Measured with Retül's definitions: the grip is the trough of the hood; reach is horizontal; drops are negative below the saddle.</p>");

            html.AppendLine("<h3>Contact points</h3>");
            List<ReportRow> contact = new List<ReportRow>
            {
                Row("Saddle height", session.SaddleHeightBefore, session.SaddleHeightAfter),
                Row("Saddle setback", session.SaddleSetbackBefore, session.SaddleSetbackAfter)
            };
            AddIfFilled(contact, "Eff. seat tube angle", session.EffSeatTubeAngleBefore, session.EffSeatTubeAngleAfter);
            contact.Add(Row(retulTables ? "Grip reach" : "Saddle tip to hood reach", session.SaddleTipToGripReachBefore, session.SaddleTipToGripReachAfter));
            AddIfFilled(contact, "Grip drop", session.GripDropBefore, session.GripDropAfter);
            contact.Add(Row("Crank length", session.CrankLengthBefore, session.CrankLengthAfter));
            contact.Add(Row("Wheelbase", session.WheelbaseBefore, session.WheelbaseAfter));
            AddMeasurementTable(html, contact, !session.HideBeforeMeasurementsInReport);

            html.AppendLine("<h3>Handlebar position</h3>");
            List<ReportRow> handlebar = new List<ReportRow>
            {
                Row(retulTables ? "BB to grip reach" : "Handlebar X", session.HandlebarXBefore, session.HandlebarXAfter),
                Row(retulTables ? "BB to grip stack" : "Handlebar Y", session.HandlebarYBefore, session.HandlebarYAfter),
                Row("Handlebar reach", session.HandlebarReachBefore, session.HandlebarReachAfter),
                Row("Handlebar drop", session.HandlebarDropBefore, session.HandlebarDropAfter)
            };
            AddIfFilled(handlebar, "Handlebar stack", session.HandlebarStackBefore, session.HandlebarStackAfter);
            AddIfFilled(handlebar, "Handlebar reach (BB)", session.HandlebarStackReachBefore, session.HandlebarStackReachAfter);
            AddIfFilled(handlebar, "Bar reach", session.BarReachBefore, session.BarReachAfter);
            AddMeasurementTable(html, handlebar, !session.HideBeforeMeasurementsInReport);

            List<ReportRow> frame = new List<ReportRow>();
            AddIfFilled(frame, "Frame stack", session.FrameStackBefore, session.FrameStackAfter);
            AddIfFilled(frame, "Frame reach", session.FrameReachBefore, session.FrameReachAfter);
            if (frame.Count > 0)
            {
                html.AppendLine("<h3>Frame</h3>");
                AddMeasurementTable(html, frame, !session.HideBeforeMeasurementsInReport);
            }

            html.AppendLine("<h3>Foot interface</h3>");
            AddMeasurementTable(html, new[]
            {
                Row("Cleat position", session.CleatPositionBefore, session.CleatPositionAfter)
            }, !session.HideBeforeMeasurementsInReport);
            html.AppendLine("</div>");

            if (HasAnyBodyAngle(session))
            {
                html.AppendLine("<h2>Body Angles</h2>");
                html.AppendLine("<div class=\"section-kicker\">Rider posture angles captured at matched fit positions for setup comparison.</div>");
                html.AppendLine("<div class=\"section-card\">");
                AddMeasurementTable(html, new[]
                {
                    Row("Knee angle", session.KneeAngleBefore, session.KneeAngleAfter),
                    Row("Hip angle", session.HipAngleBefore, session.HipAngleAfter),
                    Row("Ankle angle", session.AnkleAngleBefore, session.AnkleAngleAfter),
                    Row("Body reach", session.TorsoAngleBefore, session.TorsoAngleAfter),
                    Row("Back angle", session.ShoulderAngleBefore, session.ShoulderAngleAfter)
                }, !session.HideBeforeMeasurementsInReport);
                html.AppendLine("</div>");
            }

            if (includeFitterNotes && !string.IsNullOrWhiteSpace(session.Notes))
            {
                html.AppendLine("<h2>Additional Fit Notes</h2>");
                html.AppendLine("<div class=\"note\">" + Encode(session.Notes) + "</div>");
            }
            html.AppendLine("<div class=\"prepared-footer\">");
            html.AppendLine("<div><div class=\"label\">Report prepared by</div><div class=\"value\">" + Encode(StudioName) + "</div><div>" + Encode(PreparedByRole) + "</div><div>Fitter: " + Encode(FitterName) + "</div></div>");
            html.AppendLine("<div><div class=\"label\">Studio contact</div>");
            AddStudioContactGrid(html);
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            html.AppendLine("<div class=\"confidential\">" + Encode(ConfidentialNotice) + "</div>");
            html.AppendLine("<div class=\"footer\"><span>Generated by Cassette Motion Pro v" + ReportVersion + "</span><span>Professional bike fitting report</span></div>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }

        private static string GetBrandLogoDataUri()
        {
            try
            {
                string customLogoPath = ReportSettings.CustomLogoPath;
                if (!string.IsNullOrWhiteSpace(customLogoPath) && File.Exists(customLogoPath))
                {
                    string extension = Path.GetExtension(customLogoPath);
                    string mime = string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
                    return "data:" + mime + ";base64," + Convert.ToBase64String(File.ReadAllBytes(customLogoPath));
                }

                using (Stream stream = typeof(FitSessionReportGenerator).Assembly.GetManifestResourceStream(BrandLogoResourceName))
                {
                    if (stream == null)
                        return string.Empty;

                    using (MemoryStream memory = new MemoryStream())
                    {
                        stream.CopyTo(memory);
                        return "data:image/png;base64," + Convert.ToBase64String(memory.ToArray());
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string SettingOrDefault(string value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        private static bool HasBikeMetricsTrace(FitSessionRecord session)
        {
            return !string.IsNullOrWhiteSpace(session.BikeMetricsCaptureMethodBefore) ||
                !string.IsNullOrWhiteSpace(session.BikeMetricsCaptureMethodAfter) ||
                !string.IsNullOrWhiteSpace(session.BikeMetricsLevelReferenceBefore) ||
                !string.IsNullOrWhiteSpace(session.BikeMetricsLevelReferenceAfter) ||
                !string.IsNullOrWhiteSpace(session.BikeMetricsSetbackConventionBefore) ||
                !string.IsNullOrWhiteSpace(session.BikeMetricsSetbackConventionAfter) ||
                !string.IsNullOrWhiteSpace(session.BikeMetricsCameraSetupBefore) ||
                !string.IsNullOrWhiteSpace(session.BikeMetricsCameraSetupAfter);
        }

        private static bool HasFitSummaryContent(FitSessionRecord session)
        {
            return !string.IsNullOrWhiteSpace(session.FitSummaryMainGoal) ||
                !string.IsNullOrWhiteSpace(session.FitSummaryKeyFindings) ||
                !string.IsNullOrWhiteSpace(session.FitSummaryChangesMade) ||
                !string.IsNullOrWhiteSpace(session.FitSummaryRecommendations) ||
                !string.IsNullOrWhiteSpace(session.FitSummaryFollowUp);
        }

        private static void AddClientLead(StringBuilder html, ClientRecord client, FitSessionRecord session)
        {
            string lead = !string.IsNullOrWhiteSpace(session.FitSummaryMainGoal)
                ? session.FitSummaryMainGoal
                : !string.IsNullOrWhiteSpace(session.Goals)
                    ? session.Goals
                    : "A clear record of the completed fit, final setup, and agreed next steps.";
            string sessionDate = session.SessionDate == DateTime.MinValue
                ? DateTime.Today.ToString("MMM d, yyyy", CultureInfo.InvariantCulture)
                : session.SessionDate.ToString("MMM d, yyyy", CultureInfo.InvariantCulture);

            html.AppendLine("<div class=\"client-lead\">");
            html.AppendLine("<div><div class=\"kicker\">Your fit at a glance</div><div class=\"headline\">" + Encode(client.DisplayName) + "</div><div class=\"copy\">" + Encode(lead) + "</div></div>");
            html.AppendLine("<div class=\"session-stamp\"><strong>Fit completed</strong><span>" + Encode(sessionDate) + "</span><strong style=\"margin-top:12px\">Bike</strong><span>" + EncodeOrPlaceholder(client.BikeDescription) + "</span></div>");
            html.AppendLine("</div>");
        }

        private static void AddReviewStrip(StringBuilder html, FitSessionRecord session)
        {
            html.AppendLine("<div class=\"review-strip\">");
            html.AppendLine("<div class=\"review-title\">Review before sending</div>");
            html.AppendLine("<ul class=\"review-list\">");
            AddReviewItem(html, HasFitSummaryContent(session) ? "Fit Summary filled in" : "Add Fit Summary if needed");
            AddReviewItem(html, HasAnyReportImage(session) ? "Report images selected" : "Add or hide report images");
            AddReviewItem(html, HasAnyBikeMeasurement(session) ? "Bike metrics recorded" : "Check Bike Metrics values");
            AddReviewItem(html, session.HideBeforeMeasurementsInReport ? "Final-only report view" : "Before / After report view");
            html.AppendLine("</ul>");
            html.AppendLine("</div>");
        }

        private static void AddReviewItem(StringBuilder html, string text)
        {
            html.AppendLine("<li>" + Encode(text) + "</li>");
        }

        private static bool HasAnyReportImage(FitSessionRecord session)
        {
            return HasReportImage(session.SideBySideReportImagePath) ||
                HasReportImage(session.BeforeReportImagePath) ||
                HasReportImage(session.AfterReportImagePath) ||
                HasReportImage(session.MeasurementReferenceImagePath);
        }

        private static bool HasAnyBikeMeasurement(FitSessionRecord session)
        {
            return !string.IsNullOrWhiteSpace(session.SaddleHeightBefore) ||
                !string.IsNullOrWhiteSpace(session.SaddleHeightAfter) ||
                !string.IsNullOrWhiteSpace(session.SaddleSetbackBefore) ||
                !string.IsNullOrWhiteSpace(session.SaddleSetbackAfter) ||
                !string.IsNullOrWhiteSpace(session.SaddleTipToGripReachBefore) ||
                !string.IsNullOrWhiteSpace(session.SaddleTipToGripReachAfter) ||
                !string.IsNullOrWhiteSpace(session.HandlebarXBefore) ||
                !string.IsNullOrWhiteSpace(session.HandlebarXAfter) ||
                !string.IsNullOrWhiteSpace(session.HandlebarYBefore) ||
                !string.IsNullOrWhiteSpace(session.HandlebarYAfter) ||
                !string.IsNullOrWhiteSpace(session.HandlebarReachBefore) ||
                !string.IsNullOrWhiteSpace(session.HandlebarReachAfter) ||
                !string.IsNullOrWhiteSpace(session.HandlebarDropBefore) ||
                !string.IsNullOrWhiteSpace(session.HandlebarDropAfter) ||
                !string.IsNullOrWhiteSpace(session.CrankLengthBefore) ||
                !string.IsNullOrWhiteSpace(session.CrankLengthAfter) ||
                !string.IsNullOrWhiteSpace(session.WheelbaseBefore) ||
                !string.IsNullOrWhiteSpace(session.WheelbaseAfter) ||
                !string.IsNullOrWhiteSpace(session.CleatPositionBefore) ||
                !string.IsNullOrWhiteSpace(session.CleatPositionAfter) ||
                RetulExtraRows(session).Count > 0;
        }

        private static void AddFitSummarySection(StringBuilder html, FitSessionRecord session)
        {
            html.AppendLine("<h2>Your Fit Plan</h2>");
            html.AppendLine("<div class=\"section-kicker\">The key findings, changes completed today, and the plan for adapting to the new position.</div>");
            html.AppendLine("<div class=\"fit-summary\">");
            AddFitSummaryPanelIfRecorded(html, "Main goal", session.FitSummaryMainGoal, false);
            AddFitSummaryPanelIfRecorded(html, "Key findings", session.FitSummaryKeyFindings, false);
            AddFitSummaryPanelIfRecorded(html, "Changes made", session.FitSummaryChangesMade, false);
            AddFitSummaryPanelIfRecorded(html, "Follow-up plan", session.FitSummaryFollowUp, false, "follow-up");
            AddFitSummaryPanelIfRecorded(html, "Recommendations", session.FitSummaryRecommendations, true, "recommendation");
            html.AppendLine("</div>");
        }

        // Sessions measured from 1.42.0 record "Retül definitions"; older ones used the hood top and straight-line reach.
        private static bool UsesRetulDefinitions(FitSessionRecord session)
        {
            return string.Equals(session.BikeMeasurementStandardAfter, FitSessionRecord.RetulMeasurementStandard, StringComparison.Ordinal) ||
                string.Equals(session.BikeMeasurementStandardBefore, FitSessionRecord.RetulMeasurementStandard, StringComparison.Ordinal);
        }

        private static void AddIfFilled(List<ReportRow> rows, string label, string before, string after)
        {
            if (!string.IsNullOrWhiteSpace(before) || !string.IsNullOrWhiteSpace(after))
                rows.Add(Row(label, before, after));
        }

        // The Retül measurements added in 1.42.0 that have a value in this session.
        private static List<ReportRow> RetulExtraRows(FitSessionRecord session)
        {
            List<ReportRow> rows = new List<ReportRow>();
            AddIfFilled(rows, "Eff. seat tube angle", session.EffSeatTubeAngleBefore, session.EffSeatTubeAngleAfter);
            AddIfFilled(rows, "Grip drop", session.GripDropBefore, session.GripDropAfter);
            AddIfFilled(rows, "Handlebar stack", session.HandlebarStackBefore, session.HandlebarStackAfter);
            AddIfFilled(rows, "Handlebar reach (BB)", session.HandlebarStackReachBefore, session.HandlebarStackReachAfter);
            AddIfFilled(rows, "Bar reach", session.BarReachBefore, session.BarReachAfter);
            AddIfFilled(rows, "Frame stack", session.FrameStackBefore, session.FrameStackAfter);
            AddIfFilled(rows, "Frame reach", session.FrameReachBefore, session.FrameReachAfter);
            return rows;
        }

        private static bool HasAnyFinalPositionMetric(FitSessionRecord session)
        {
            return !string.IsNullOrWhiteSpace(session.SaddleHeightAfter) ||
                !string.IsNullOrWhiteSpace(session.SaddleSetbackAfter) ||
                !string.IsNullOrWhiteSpace(session.SaddleTipToGripReachAfter) ||
                !string.IsNullOrWhiteSpace(session.HandlebarXAfter) ||
                !string.IsNullOrWhiteSpace(session.HandlebarYAfter);
        }

        private static void AddFinalPositionSnapshot(StringBuilder html, FitSessionRecord session)
        {
            html.AppendLine("<h2>Final Position Snapshot</h2>");
            html.AppendLine("<div class=\"section-kicker\">Key final contact-point measurements for quick client reference.</div>");
            html.AppendLine("<div class=\"final-snapshot\">");
            AddSnapshotCard(html, "Saddle height", session.SaddleHeightAfter);
            AddSnapshotCard(html, "Saddle setback", session.SaddleSetbackAfter);
            bool retulSnapshot = UsesRetulDefinitions(session);
            AddSnapshotCard(html, retulSnapshot ? "Grip reach" : "Saddle to hood", session.SaddleTipToGripReachAfter);
            AddSnapshotCard(html, retulSnapshot ? "BB to grip reach" : "Handlebar X", session.HandlebarXAfter);
            AddSnapshotCard(html, retulSnapshot ? "BB to grip stack" : "Handlebar Y", session.HandlebarYAfter);
            html.AppendLine("</div>");
        }

        private static void AddPositionHistory(StringBuilder html, FitSessionRecord session)
        {
            if (session.FitPositions == null || session.FitPositions.Count == 0)
                return;
            html.AppendLine("<h2>Fit Position History</h2>");
            html.AppendLine("<div class=\"section-kicker\">The meaningful positions reviewed during this fit, from baseline through the approved final setup.</div>");
            html.AppendLine("<div class=\"table-wrap\"><table><thead><tr><th>#</th><th>Position</th><th>Stage</th><th>Changes and observations</th></tr></thead><tbody>");
            foreach (FitPositionRecord position in session.FitPositions.OrderBy(item => item.Sequence))
            {
                if (position == null)
                    continue;
                html.AppendLine("<tr><td>" + position.Sequence.ToString(CultureInfo.InvariantCulture) + "</td><td>" + Encode(position.Name) + (position.IsFinal ? " <strong>· FINAL</strong>" : string.Empty) + "</td><td>" + Encode(position.Phase) + "</td><td>" + Encode(string.IsNullOrWhiteSpace(position.ChangeNotes) ? "No change note recorded." : position.ChangeNotes) + "</td></tr>");
            }
            html.AppendLine("</tbody></table></div>");
        }

        private static void AddSnapshotCard(StringBuilder html, string label, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                html.AppendLine("<div class=\"snapshot-card\"><div class=\"snapshot-label\">" + Encode(label) + "</div><div class=\"snapshot-value\">" + Encode(value) + "</div></div>");
        }

        private static bool HasAnyBodyAngle(FitSessionRecord session)
        {
            return !string.IsNullOrWhiteSpace(session.KneeAngleBefore) || !string.IsNullOrWhiteSpace(session.KneeAngleAfter) ||
                !string.IsNullOrWhiteSpace(session.HipAngleBefore) || !string.IsNullOrWhiteSpace(session.HipAngleAfter) ||
                !string.IsNullOrWhiteSpace(session.AnkleAngleBefore) || !string.IsNullOrWhiteSpace(session.AnkleAngleAfter) ||
                !string.IsNullOrWhiteSpace(session.TorsoAngleBefore) || !string.IsNullOrWhiteSpace(session.TorsoAngleAfter) ||
                !string.IsNullOrWhiteSpace(session.ShoulderAngleBefore) || !string.IsNullOrWhiteSpace(session.ShoulderAngleAfter);
        }

        private static void AddFitSummaryPanelIfRecorded(StringBuilder html, string label, string value, bool wide)
        {
            AddFitSummaryPanelIfRecorded(html, label, value, wide, string.Empty);
        }

        private static void AddFitSummaryPanelIfRecorded(StringBuilder html, string label, string value, bool wide, string emphasisClass)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            AddFitSummaryPanel(html, label, value, wide, emphasisClass);
        }

        private static void AddFitSummaryPanel(StringBuilder html, string label, string value, bool wide, string emphasisClass)
        {
            string className = wide ? "panel wide" : "panel";
            if (!string.IsNullOrWhiteSpace(emphasisClass))
                className += " " + emphasisClass;
            html.AppendLine("<div class=\"" + className + "\"><div class=\"panel-title\">" + Encode(label) + "</div><div class=\"summary-text\">" + EncodeOrPlaceholder(value) + "</div></div>");
        }

        private static void AddMeasurementTable(StringBuilder html, IEnumerable<ReportRow> rows, bool showBeforeMeasurements)
        {
            if (showBeforeMeasurements)
                AddBeforeAfterTable(html, rows);
            else
                AddAfterOnlyTable(html, rows);
        }

        private static void AddHeroCard(StringBuilder html, string label, string value)
        {
            html.AppendLine("<div class=\"hero-card\"><div class=\"label\">" + Encode(label) + "</div><div class=\"value\">" + EncodeOrPlaceholder(value) + "</div></div>");
        }

        private static void AddBeforeAfterTable(StringBuilder html, IEnumerable<ReportRow> rows)
        {
            html.AppendLine("<div class=\"table-wrap\">");
            html.AppendLine("<table>");
            html.AppendLine("<tr><th>Measurement</th><th class=\"before\">Baseline</th><th class=\"after\">Final</th><th class=\"change-head\">Difference</th></tr>");
            foreach (ReportRow row in rows)
            {
                html.AppendLine("<tr><td>" + Encode(row.Label) + "</td><td>" + EncodeOrPlaceholder(row.Before) + "</td><td>" + EncodeOrPlaceholder(row.After) + "</td><td>" + FormatChange(row.Before, row.After) + "</td></tr>");
            }
            html.AppendLine("</table>");
            html.AppendLine("</div>");
        }

        private static void AddAfterOnlyTable(StringBuilder html, IEnumerable<ReportRow> rows)
        {
            html.AppendLine("<div class=\"table-wrap\">");
            html.AppendLine("<table>");
            html.AppendLine("<tr><th>Measurement</th><th class=\"after\">Final setup</th></tr>");
            foreach (ReportRow row in rows)
            {
                html.AppendLine("<tr><td>" + Encode(row.Label) + "</td><td>" + EncodeOrPlaceholder(row.After) + "</td></tr>");
            }
            html.AppendLine("</table>");
            html.AppendLine("</div>");
        }

        private static void AddDetailRow(StringBuilder html, string label, string value)
        {
            html.AppendLine("<tr><th>" + Encode(label) + "</th><td>" + EncodeOrPlaceholder(value) + "</td></tr>");
        }

        private static bool HasReportImage(string imagePath)
        {
            return !string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath);
        }

        private static void AddReportImage(StringBuilder html, string label, string imagePath, bool fullWidth, Func<string, string> imageSourceResolver)
        {
            string cardClass = fullWidth ? "media-card full" : "media-card";
            if (HasReportImage(imagePath))
            {
                html.AppendLine("<div class=\"" + cardClass + "\"><img src=\"" + Encode(imageSourceResolver(imagePath)) + "\" alt=\"" + Encode(label) + " report image\"><div class=\"media-label\">" + Encode(label) + "</div></div>");
                return;
            }

            html.AppendLine("<div class=\"" + cardClass + "\"><div><strong>" + Encode(label) + "</strong><br><span>Image not added yet</span></div></div>");
        }

        private static ReportRow Row(string label, string before, string after)
        {
            return new ReportRow(label, before, after);
        }

        private static string EncodeOrPlaceholder(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "<span class=\"muted\">Not recorded</span>" : Encode(value);
        }

        private static string Encode(string value)
        {
            return HttpUtility.HtmlEncode(value ?? string.Empty);
        }

        private static string FormatChange(string before, string after)
        {
            double beforeValue;
            double afterValue;
            string beforeUnit;
            string afterUnit;

            if (!TryParseMeasurement(before, out beforeValue, out beforeUnit) || !TryParseMeasurement(after, out afterValue, out afterUnit))
                return "<span class=\"muted\">—</span>";

            double difference = afterValue - beforeValue;
            string unit = string.IsNullOrWhiteSpace(afterUnit) ? beforeUnit : afterUnit;
            if (!string.IsNullOrWhiteSpace(unit))
                unit = " " + unit.Trim();
            string className = difference < 0 ? "change negative" : difference > 0 ? "change positive" : "change";
            string sign = difference > 0 ? "+" : string.Empty;
            return "<span class=\"" + className + "\">" + sign + difference.ToString("0.##", CultureInfo.InvariantCulture) + Encode(unit) + "</span>";
        }

        private static bool TryParseMeasurement(string value, out double number, out string unit)
        {
            return MeasurementNumber.TryParse(value, out number, out unit);
        }

        private static string CleanFileName(string value)
        {
            string cleaned = value;
            foreach (char invalid in Path.GetInvalidFileNameChars())
                cleaned = cleaned.Replace(invalid, '-');
            return cleaned.Trim();
        }

        private sealed class ReportRow
        {
            public string Label { get; private set; }
            public string Before { get; private set; }
            public string After { get; private set; }

            public ReportRow(string label, string before, string after)
            {
                Label = label;
                Before = before;
                After = after;
            }
        }
    }
}
