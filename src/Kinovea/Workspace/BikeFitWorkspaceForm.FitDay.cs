/*
Copyright (C) 2026 Cassette Fit Studio.

This file is part of Cassette Motion Pro and is distributed under the
GNU General Public License version 2.
*/

using CassetteMotionPro.Clients;
using CassetteMotionPro;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Xml.Serialization;
using System.Windows.Forms;

namespace CassetteMotionPro.Workspace
{
    // Fit Day stage: dashboard, preflight diagnostics, practice mode, guided flow, command center, readiness and next step.
    // The shared fields, constructor and layout are in BikeFitWorkspaceForm.cs.
    public partial class BikeFitWorkspaceForm
    {
        private static TabPage BuildGroupedWorkspaceTab(string title, params TabPage[] pages)
        {
            TabPage group = NewTab(title);
            TabControl sections = new TabControl();
            sections.Dock = DockStyle.Fill;
            sections.Padding = new Point(16, 7);

            foreach (TabPage page in pages)
                sections.TabPages.Add(page);

            group.Controls.Add(sections);
            return group;
        }

        private TabPage BuildFitDayDashboardTab()
        {
            TabPage page = NewTab(FitDayHomeTabName);
            page.AutoScroll = true;
            page.Controls.Add(BuildFitDayHomePanel());
            return page;
        }

        private Control BuildFitDayHomePanel()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Top;
            panel.Height = 670;
            panel.BackColor = CassetteMotionTheme.Canvas;
            panel.Padding = new Padding(28, 22, 28, 18);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 8;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            RowStyle advancedRow = new RowStyle(SizeType.Absolute, 0);
            layout.RowStyles.Add(advancedRow);

            Label title = new Label();
            title.Text = "Fit Day Dashboard";
            title.Dock = DockStyle.Fill;
            title.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            title.ForeColor = CassetteMotionTheme.Ink;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label description = new Label();
            description.Text = "One assisted path: Intake → Record → Track → Measure → Approve → Report → Follow-up. Cassette Motion Pro keeps every save tied to the active client session.";
            description.Dock = DockStyle.Fill;
            description.ForeColor = CassetteMotionTheme.Muted;

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.LeftToRight;
            buttons.WrapContents = true;
            buttons.Padding = new Padding(0, 8, 0, 6);

            Button clientInfo = CreateButton("1  INTAKE", true);
            clientInfo.Size = new Size(125, 46);
            clientInfo.Click += delegate { RunAssistedWorkflowStage("Intake", SelectFitSessionStart); };

            Button video = CreateButton("2  RECORD", false);
            video.Size = new Size(125, 46);
            video.Click += delegate { RunAssistedWorkflowStage("Record", OpenDualLiveCapture); };

            Button tracking = CreateButton("3  TRACK", false);
            tracking.Size = new Size(125, 46);
            tracking.Click += delegate { RunAssistedWorkflowStage("Track", delegate { SelectWorkspaceTab("Body Angles"); }); };

            Button measurements = CreateButton("4  MEASURE", false);
            measurements.Size = new Size(125, 46);
            measurements.Click += delegate { RunAssistedWorkflowStage("Measure", delegate { SelectWorkspaceTab("Guided Measurements"); }); };

            Button approve = CreateButton("5  APPROVE", false);
            approve.Size = new Size(125, 46);
            approve.Click += delegate { RunAssistedWorkflowStage("Approve", delegate { SelectWorkspaceTab("Review & Deliver"); }); };

            Button report = CreateButton("6  REPORT", false);
            report.Size = new Size(125, 46);
            report.Click += delegate { RunAssistedWorkflowStage("Report", delegate { SelectWorkspaceTab("Report Builder"); }); };

            Button followUp = CreateButton("7  FOLLOW-UP", false);
            followUp.Size = new Size(135, 46);
            followUp.Click += delegate { RunAssistedWorkflowStage("Follow-up", AddClientFollowUp); };

            buttons.Controls.Add(clientInfo);
            buttons.Controls.Add(video);
            buttons.Controls.Add(tracking);
            buttons.Controls.Add(measurements);
            buttons.Controls.Add(approve);
            buttons.Controls.Add(report);
            buttons.Controls.Add(followUp);

            fitDayHomeStatus.Dock = DockStyle.Fill;
            fitDayHomeStatus.ForeColor = CassetteMotionTheme.Warning;
            fitDayHomeStatus.BackColor = Color.FromArgb(255, 248, 226);
            fitDayHomeStatus.BorderStyle = BorderStyle.FixedSingle;
            fitDayHomeStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            fitDayHomeStatus.TextAlign = ContentAlignment.MiddleLeft;
            fitDayHomeStatus.Padding = new Padding(10, 0, 10, 0);

            fitDayHomeReadiness.Dock = DockStyle.Fill;
            fitDayHomeReadiness.ForeColor = CassetteMotionTheme.Muted;
            fitDayHomeReadiness.BackColor = CassetteMotionTheme.Surface;
            fitDayHomeReadiness.BorderStyle = BorderStyle.FixedSingle;
            fitDayHomeReadiness.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            fitDayHomeReadiness.TextAlign = ContentAlignment.TopLeft;
            fitDayHomeReadiness.Padding = new Padding(10, 8, 10, 0);

            CassetteMotionTheme.StyleButton(fitDayPrimaryAction, true);
            fitDayPrimaryAction.Text = "DO NEXT STEP";
            fitDayPrimaryAction.Dock = DockStyle.Left;
            fitDayPrimaryAction.Width = 210;
            fitDayPrimaryAction.Margin = new Padding(0, 9, 0, 9);
            fitDayPrimaryAction.Click += delegate { RunNextBestFitDayStep(); };

            FlowLayoutPanel primaryActions = new FlowLayoutPanel();
            primaryActions.Dock = DockStyle.Fill;
            primaryActions.FlowDirection = FlowDirection.LeftToRight;
            primaryActions.WrapContents = true;
            primaryActions.Controls.Add(fitDayPrimaryAction);
            Button resume = CreateButton("Resume Last Stage", false);
            resume.Size = new Size(165, 42);
            resume.Margin = new Padding(8, 9, 0, 9);
            resume.Click += delegate { ResumeAssistedWorkflow(); };
            Button recovery = CreateButton("Workflow Check", false);
            recovery.Size = new Size(150, 42);
            recovery.Margin = new Padding(8, 9, 0, 9);
            recovery.Click += delegate { ShowAssistedWorkflowRecovery(); };
            Button diagnostics = CreateButton("Fit-Day Preflight", true);
            diagnostics.Size = new Size(170, 42);
            diagnostics.Margin = new Padding(8, 9, 0, 9);
            diagnostics.Click += ShowFitDayDiagnostics;
            Button practice = CreateButton("Practice Mode", false);
            practice.Size = new Size(140, 42);
            practice.Margin = new Padding(8, 9, 0, 9);
            practice.Click += ShowFitDayPracticeMode;
            Button gettingStarted = CreateButton("Getting Started", false);
            gettingStarted.Size = new Size(150, 42);
            gettingStarted.Margin = new Padding(8, 9, 0, 9);
            gettingStarted.Click += delegate
            {
                MessageBox.Show(this,
                    "1. Create or open a client and fit session using INTAKE.\n\n" +
                    "2. Run Fit-Day Preflight and Practice Mode before a real recording.\n\n" +
                    "3. Use RECORD for Video Studio live capture, then TRACK and MEASURE.\n\n" +
                    "4. Review the evidence, approve the fit, and create the report.\n\n" +
                    "If a session was interrupted, reopen that client first and use Workflow Check to review recovery. " +
                    "Keep a separate backup of the client folder before updating or moving computers.",
                    "Getting Started — Cassette Motion Pro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            Button timeline = CreateButton("Session Timeline", false);
            timeline.Size = new Size(155, 42);
            timeline.Margin = new Padding(8, 9, 0, 9);
            timeline.Click += ShowFitSessionTimeline;
            Button positionHistory = CreateButton("Position History", true);
            positionHistory.Size = new Size(155, 42);
            positionHistory.Margin = new Padding(8, 9, 0, 9);
            positionHistory.Click += ShowFitPositionHistory;
            Button fieldTest = CreateButton("Run Field Test", true);
            fieldTest.Size = new Size(150, 42);
            fieldTest.Margin = new Padding(8, 9, 0, 9);
            fieldTest.Click += ShowFitDayFieldTest;
            primaryActions.Controls.Add(resume);
            primaryActions.Controls.Add(recovery);
            primaryActions.Controls.Add(diagnostics);

            FlowLayoutPanel secondaryActions = new FlowLayoutPanel();
            secondaryActions.Dock = DockStyle.Top;
            secondaryActions.Height = 108;
            secondaryActions.FlowDirection = FlowDirection.LeftToRight;
            secondaryActions.WrapContents = true;
            secondaryActions.AutoScroll = true;
            secondaryActions.Padding = new Padding(0, 5, 0, 5);
            secondaryActions.Controls.Add(practice);
            secondaryActions.Controls.Add(gettingStarted);
            secondaryActions.Controls.Add(timeline);
            secondaryActions.Controls.Add(positionHistory);
            secondaryActions.Controls.Add(fieldTest);

            Button moreOptions = CreateButton("More Options + Folders", false);
            moreOptions.Dock = DockStyle.Left;
            moreOptions.Width = 190;
            moreOptions.Margin = new Padding(0, 5, 0, 5);
            moreOptions.Click += delegate
            {
                fitDayAdvancedPanel.Visible = !fitDayAdvancedPanel.Visible;
                advancedRow.Height = fitDayAdvancedPanel.Visible ? 240 : 0;
                panel.Height = fitDayAdvancedPanel.Visible ? 910 : 670;
                moreOptions.Text = fitDayAdvancedPanel.Visible ? "Hide Options" : "More Options + Folders";
            };

            fitDayAdvancedPanel.Dock = DockStyle.Fill;
            fitDayAdvancedPanel.Visible = false;
            Control folderPanel = BuildFitDayHomeFolderPanel();
            folderPanel.Dock = DockStyle.Fill;
            fitDayAdvancedPanel.Controls.Add(folderPanel);
            fitDayAdvancedPanel.Controls.Add(secondaryActions);

            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(description, 0, 1);
            layout.Controls.Add(buttons, 0, 2);
            layout.Controls.Add(fitDayHomeStatus, 0, 3);
            layout.Controls.Add(primaryActions, 0, 4);
            layout.Controls.Add(fitDayHomeReadiness, 0, 5);
            layout.Controls.Add(moreOptions, 0, 6);
            layout.Controls.Add(fitDayAdvancedPanel, 0, 7);
            panel.Controls.Add(layout);
            UpdateFitDayHomeStatus();
            return panel;
        }

        private void ShowFitDayDiagnostics(object sender, EventArgs e)
        {
            string saveFolder = HasActiveFitSession() ? GetSessionReportsFolderPath() : client.ReportsPath;
            using (FitDayDiagnosticsForm form = new FitDayDiagnosticsForm(BuildFitDayDiagnosticResults, saveFolder))
                form.ShowDialog(this);
        }

        private void ShowFitDayFieldTest(object sender, EventArgs e)
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Open or create the client fit session you are testing first.", "Real Fit-Day Field Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string saveFolder = GetSessionReportsFolderPath();
            using (FitDayFieldTestForm form = new FitDayFieldTestForm(currentSession.FitDayFieldTestSummary, saveFolder))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                currentSession.FitDayFieldTestSummary = form.FieldTestSummary;
                currentSession.FitDayFieldTestCompletedUtc = DateTime.UtcNow;
                currentSession.FitDayFieldTestHasFriction = form.HasBlockingFriction;
                currentSession.FitDayFieldTestComplete = form.IsComplete;
                AddTimelineEvent("Reliability", form.HasBlockingFriction ? "Field test saved with friction to review" : form.IsComplete ? "Full fit-day field test completed" : "Partial field-test progress saved");
                SaveCurrentSession();
                UpdateSaveHint(form.HasBlockingFriction ? "Field-test friction saved in this session's Reports folder." : form.IsComplete ? "Field test completed and saved with this session." : "Field-test progress saved. Reopen it after the next fit stage.");
                UpdateFitDayHomeStatus();
            }
        }

        private void ShowFitDayPracticeMode(object sender, EventArgs e)
        {
            string practiceRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Cassette Motion Pro", "Practice Mode");
            bool captureConnected = openDualLiveCaptureFolders != null || openLiveCaptureFolder != null;
            bool playbackConnected = openVideoPair != null || openVideo != null;
            bool storageReady;
            string storageDetail;
            GetPracticeStorageReadiness(out storageReady, out storageDetail);
            bool calibrationReady = currentSession != null && !string.IsNullOrWhiteSpace(currentSession.TrackingCalibrationAccuracySummary);
            using (FitDayPracticeModeForm form = new FitDayPracticeModeForm(practiceRoot, captureConnected, playbackConnected, Directory.Exists(client.FolderPath), storageReady, storageDetail, calibrationReady))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                if (currentSession != null)
                    SaveCurrentSession();

                try
                {
                    if (form.RequestedAction == PracticeModeAction.RecordDual)
                    {
                        Directory.CreateDirectory(form.CameraOneFolder);
                        Directory.CreateDirectory(form.CameraTwoFolder);
                        WritePracticeModeHint(form.CameraOneFolder, "Camera 1");
                        WritePracticeModeHint(form.CameraTwoFolder, "Camera 2");
                        Close();
                        if (openDualLiveCaptureFolders != null)
                            openDualLiveCaptureFolders(form.CameraOneFolder, form.CameraTwoFolder);
                        else if (openLiveCaptureFolder != null)
                        {
                            openLiveCaptureFolder(form.CameraOneFolder);
                            openLiveCaptureFolder(form.CameraTwoFolder);
                        }
                    }
                    else if (form.RequestedAction == PracticeModeAction.PlayLatest)
                    {
                        Close();
                        if (openVideoPair != null)
                            openVideoPair(form.LatestCameraOneVideo, form.LatestCameraTwoVideo);
                        else if (openVideo != null)
                        {
                            openVideo(form.LatestCameraOneVideo);
                            openVideo(form.LatestCameraTwoVideo);
                        }
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(this, "Practice Mode could not open Video Studio.\n\n" + exception.Message, "Practice Mode", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GetPracticeStorageReadiness(out bool ready, out string detail)
        {
            ready = false;
            detail = "Recording storage could not be checked.";
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(client.FolderPath));
                DriveInfo drive = new DriveInfo(root);
                double freeGb = drive.AvailableFreeSpace / 1073741824.0;
                ready = freeGb >= 2;
                detail = freeGb.ToString("0.0") + " GB free on " + root + (freeGb < 5 ? " · Free additional space before a long dual-camera fit." : string.Empty);
            }
            catch (Exception exception)
            {
                detail = "Recording storage could not be checked: " + exception.Message;
            }
        }

        private static void WritePracticeModeHint(string folder, string cameraName)
        {
            string text = "Cassette Motion Pro Practice Mode" + Environment.NewLine +
                "Temporary " + cameraName + " test recordings only." + Environment.NewLine +
                "These files are intentionally separate from real client fit-session evidence.";
            File.WriteAllText(Path.Combine(folder, "Practice Capture Folder.txt"), text);
        }

        private List<FitDayDiagnosticResult> BuildFitDayDiagnosticResults()
        {
            List<FitDayDiagnosticResult> results = new List<FitDayDiagnosticResult>();
            AddDiagnostic(results, client != null && Directory.Exists(client.FolderPath) ? "PASS" : "FAIL", "Client folder", client != null && Directory.Exists(client.FolderPath) ? client.FolderPath : "Client folder is unavailable. Reopen the client before the fit.");
            ProbeWritableFolder(results, "Client folder write access", client == null ? string.Empty : client.FolderPath, false);
            AddDiagnostic(results, autosaveTimer.Enabled ? "PASS" : "FAIL", "Autosave timer", autosaveTimer.Enabled ? "Autosave is running every " + (autosaveTimer.Interval / 1000).ToString() + " seconds." : "Autosave is stopped. Close and reopen the workspace before the fit.");
            AddDiagnostic(results, string.IsNullOrWhiteSpace(lastAutosaveError) ? "PASS" : "FAIL", "Last autosave attempt", string.IsNullOrWhiteSpace(lastAutosaveError) ? "No autosave error is waiting for attention." : "Press Save to retry. Last error: " + lastAutosaveError);
            AddDiagnostic(results, hasUnsavedChanges ? "WARN" : "PASS", "Current save state", hasUnsavedChanges ? "Changes are waiting for the next autosave. Press Save before switching computers or closing unexpectedly." : "The workspace has no pending edits.");
            AddDiagnostic(results, openVideo != null ? "PASS" : "FAIL", "Video Studio playback connection", openVideo != null ? "Single-video playback is connected." : "Playback connection is unavailable.");
            AddDiagnostic(results, openVideoPair != null ? "PASS" : "WARN", "Dual playback connection", openVideoPair != null ? "Before/After dual playback is connected." : "Dual playback is unavailable; single playback can still be used.");
            AddDiagnostic(results, openLiveCaptureFolder != null ? "PASS" : "FAIL", "Live capture connection", openLiveCaptureFolder != null ? "Live capture can receive the active client folder." : "Live capture connection is unavailable.");
            AddDiagnostic(results, openDualLiveCaptureFolders != null ? "PASS" : "WARN", "Dual live capture connection", openDualLiveCaptureFolders != null ? "Dual capture folder routing is connected." : "Dual capture is unavailable; single capture can still be used.");

            if (!HasActiveFitSession())
            {
                AddDiagnostic(results, "WARN", "Active fit session", "No session is open. Create or open one to test its Before, After, evidence, autosave, and report folders.");
                CheckDiskSpace(results, client == null ? string.Empty : client.FolderPath);
                return results;
            }

            AddDiagnostic(results, "PASS", "Active fit session", currentSession.DisplayName + " · " + currentSession.StorageFolderName);
            ProbeWritableFolder(results, "Session record folder", GetSessionRecordFolderPath(), false);
            ProbeWritableFolder(results, "Before video folder", GetSessionVideoViewFolderPath("Before"), true);
            ProbeWritableFolder(results, "After video folder", GetSessionVideoViewFolderPath("After"), true);
            ProbeWritableFolder(results, "Dual video folder", GetSessionVideoViewFolderPath("Dual"), true);
            ProbeWritableFolder(results, "Report image folder", GetSessionReportImagesFolderPath(), true);
            ProbeWritableFolder(results, "Analysis capture folder", GetSessionAnalysisCapturesFolderPath(), true);
            ProbeWritableFolder(results, "Report output folder", GetSessionReportsFolderPath(), true);
            TestSessionSerialization(results);
            AddSavedFileDiagnostic(results, "Before video selection", currentSession.BeforeVideoPath, "Record or select a Before clip when the fit begins.");
            AddSavedFileDiagnostic(results, "After video selection", currentSession.AfterVideoPath, "An After clip is normally added after fit changes.");
            AddDiagnostic(results, HasReportImage() ? "PASS" : "WARN", "Report evidence", HasReportImage() ? "At least one selected report image exists." : "No report image is selected yet; this is normal early in a fit.");
            AddDiagnostic(results, IsCurrentReportApprovalValid() ? "PASS" : "WARN", "Report approval", IsCurrentReportApprovalValid() ? "Current client-facing report content is approved." : "Report approval is pending or stale; approve it only after final review.");
            AddDiagnostic(results,
                currentSession.FitDayFieldTestCompletedUtc == DateTime.MinValue || currentSession.FitDayFieldTestHasFriction || !currentSession.FitDayFieldTestComplete ? "WARN" : "PASS",
                "Real fit-day field test",
                currentSession.FitDayFieldTestCompletedUtc == DateTime.MinValue
                    ? "No field-test record is saved for this session yet."
                    : currentSession.FitDayFieldTestHasFriction
                        ? "A field-test record was saved with friction to review."
                        : !currentSession.FitDayFieldTestComplete
                            ? "Partial field-test progress was saved. Reopen Run Field Test after the next stage."
                            : "Full field testing passed " + currentSession.FitDayFieldTestCompletedUtc.ToLocalTime().ToString("MMM d, yyyy h:mm tt") + ".");
            CheckDiskSpace(results, client.FolderPath);
            return results;
        }

        private static void AddDiagnostic(List<FitDayDiagnosticResult> results, string status, string area, string detail)
        {
            results.Add(new FitDayDiagnosticResult { Status = status, Area = area, Detail = detail });
        }

        private static void ProbeWritableFolder(List<FitDayDiagnosticResult> results, string area, string folder, bool createIfMissing)
        {
            if (string.IsNullOrWhiteSpace(folder))
            {
                AddDiagnostic(results, "FAIL", area, "Folder path is unavailable.");
                return;
            }

            string probe = string.Empty;
            try
            {
                if (!Directory.Exists(folder))
                {
                    if (!createIfMissing)
                    {
                        AddDiagnostic(results, "FAIL", area, "Folder does not exist: " + folder);
                        return;
                    }
                    Directory.CreateDirectory(folder);
                }
                probe = Path.Combine(folder, ".cmp-write-test-" + Guid.NewGuid().ToString("N") + ".tmp");
                File.WriteAllText(probe, "Cassette Motion Pro fit-day write test");
                File.Delete(probe);
                AddDiagnostic(results, "PASS", area, "Writable: " + folder);
            }
            catch (Exception exception)
            {
                try { if (!string.IsNullOrWhiteSpace(probe) && File.Exists(probe)) File.Delete(probe); }
                catch { }
                AddDiagnostic(results, "FAIL", area, "Cannot write here: " + folder + " · " + exception.Message);
            }
        }

        private void TestSessionSerialization(List<FitDayDiagnosticResult> results)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(FitSessionRecord));
                using (MemoryStream stream = new MemoryStream())
                {
                    serializer.Serialize(stream, currentSession);
                    stream.Position = 0;
                    FitSessionRecord restored = serializer.Deserialize(stream) as FitSessionRecord;
                    AddDiagnostic(results, restored != null && restored.Id == currentSession.Id ? "PASS" : "FAIL", "Session save format", restored != null && restored.Id == currentSession.Id ? "Session data completed an in-memory save and recovery test." : "Session data did not round-trip correctly.");
                }
            }
            catch (Exception exception)
            {
                AddDiagnostic(results, "FAIL", "Session save format", "Session data could not complete a save/recovery test: " + exception.Message);
            }
        }

        private static void AddSavedFileDiagnostic(List<FitDayDiagnosticResult> results, string area, string path, string missingDetail)
        {
            if (string.IsNullOrWhiteSpace(path))
                AddDiagnostic(results, "WARN", area, missingDetail);
            else if (File.Exists(path))
                AddDiagnostic(results, "PASS", area, "Selected file exists: " + path);
            else
                AddDiagnostic(results, "FAIL", area, "A file is selected but cannot be found: " + path);
        }

        private static void CheckDiskSpace(List<FitDayDiagnosticResult> results, string path)
        {
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(path));
                DriveInfo drive = new DriveInfo(root);
                double freeGb = drive.AvailableFreeSpace / 1073741824.0;
                string status = freeGb >= 5 ? "PASS" : freeGb >= 2 ? "WARN" : "FAIL";
                AddDiagnostic(results, status, "Recording disk space", freeGb.ToString("0.0") + " GB free on " + root + (freeGb < 5 ? " · Free space before recording long dual-camera clips." : string.Empty));
            }
            catch (Exception exception)
            {
                AddDiagnostic(results, "WARN", "Recording disk space", "Free space could not be checked: " + exception.Message);
            }
        }

        private Control BuildFitDayHomeFolderPanel()
        {
            GroupBox group = new GroupBox();
            group.Text = "Active client save folders";
            group.Dock = DockStyle.Fill;
            group.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            group.ForeColor = Color.FromArgb(37, 48, 43);
            group.Padding = new Padding(10, 8, 10, 8);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));

            fitDayHomeFolders.Dock = DockStyle.Fill;
            fitDayHomeFolders.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            fitDayHomeFolders.ForeColor = Color.FromArgb(74, 87, 81);
            fitDayHomeFolders.TextAlign = ContentAlignment.MiddleLeft;

            fitDayHomeFolderButtons.Dock = DockStyle.Fill;
            fitDayHomeFolderButtons.FlowDirection = FlowDirection.LeftToRight;
            fitDayHomeFolderButtons.WrapContents = true;
            fitDayHomeFolderButtons.Padding = new Padding(0, 4, 0, 0);

            AddFitDayHomeFolderButton("Before Videos", delegate { OpenFitDayHomeFolder("Before videos", delegate { return GetSessionVideoViewFolderPath("Before"); }); });
            AddFitDayHomeFolderButton("After Videos", delegate { OpenFitDayHomeFolder("After videos", delegate { return GetSessionVideoViewFolderPath("After"); }); });
            AddFitDayHomeFolderButton("Dual Videos", delegate { OpenFitDayHomeFolder("Dual videos", delegate { return GetSessionVideoViewFolderPath("Dual"); }); });
            AddFitDayHomeFolderButton("Dual Images", delegate { OpenFitDayHomeFolder("Dual images", delegate { return GetSessionSideBySideFolderPath(); }); });
            AddFitDayHomeFolderButton("Report Images", delegate { OpenFitDayHomeFolder("Report images", delegate { return GetSessionReportImagesFolderPath(); }); });
            AddFitDayHomeFolderButton("Captures", delegate { OpenFitDayHomeFolder("Analysis Captures", delegate { return GetSessionAnalysisCapturesFolderPath(); }); });

            layout.Controls.Add(fitDayHomeFolders, 0, 0);
            layout.Controls.Add(fitDayHomeFolderButtons, 0, 1);
            group.Controls.Add(layout);
            return group;
        }

        private void AddFitDayHomeFolderButton(string text, Action action)
        {
            Button button = CreateButton(text, false);
            button.Size = new Size(122, 32);
            button.Margin = new Padding(0, 3, 7, 3);
            button.Click += delegate
            {
                if (action != null)
                    action();
                UpdateWorkflowChecklist();
            };
            fitDayHomeFolderButtons.Controls.Add(button);
        }

        private void OpenFitDayHomeFolder(string folderName, Func<string> folderProvider)
        {
            if (!HasActiveFitSession())
            {
                UpdateSaveHint("Open or save a client fit session first, then these folder shortcuts will open the right Before / After / Dual folders.");
                SelectFitSessionStart();
                return;
            }

            try
            {
                string folderPath = folderProvider();
                OpenClientFolder(folderPath, folderName);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The " + folderName + " folder could not be opened.\n\n" + exception.Message, folderName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateFitDayHomeFolderPanel()
        {
            bool hasSession = HasActiveFitSession();
            foreach (Control control in fitDayHomeFolderButtons.Controls)
                control.Enabled = hasSession;

        if (!hasSession)
        {
            fitDayHomeFolders.Text = GetActiveSaveTargetFolderText();
            fitDayHomeFolders.ForeColor = Color.FromArgb(181, 118, 35);
            return;
        }

        fitDayHomeFolders.ForeColor = Color.FromArgb(74, 87, 81);
        fitDayHomeFolders.Text = GetActiveSaveTargetFolderText();
        }

        private Control BuildGuidedFitDayFlowMap()
        {
            fitDayFlowSteps.Clear();

            GroupBox group = new GroupBox();
            group.Text = "Cassette Motion Pro Fit Day Roadmap";
            group.Dock = DockStyle.Fill;
            group.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            group.ForeColor = Color.FromArgb(37, 48, 43);
            group.Padding = new Padding(12, 8, 12, 12);

            TableLayoutPanel path = new TableLayoutPanel();
            path.Dock = DockStyle.Fill;
            path.ColumnCount = 5;
            path.RowCount = 1;
            for (int i = 0; i < 5; i++)
                path.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            path.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            path.Controls.Add(CreateFitDayFlowCard("1", "Start Here", "Open or create the active client fit session.", "Open Session", SelectFitSessionStart, IsClientFlowStageReady, GetClientFlowDetail), 0, 0);
            path.Controls.Add(CreateFitDayFlowCard("2", "Video Studio", "Record Before / After clips into this client session.", "Record Live", OpenDualLiveCapture, HasBeforeAfterVideos, GetVideoFlowDetail), 1, 0);
            path.Controls.Add(CreateFitDayFlowCard("3", "Evidence", "Analyze latest clips and save images/videos for the report.", "Analyze", PrepareAndSelectVideoAnalysis, IsVideoFlowStageReady, GetVideoFlowDetail), 2, 0);
            path.Controls.Add(CreateFitDayFlowCard("4", "Metrics", "Enter bike metrics and body angle notes.", "Bike Metrics", delegate { SelectWorkspaceTab("Bike Metrics"); }, IsMeasurementFlowStageReady, GetMeasurementFlowDetail), 3, 0);
            path.Controls.Add(CreateFitDayFlowCard("5", "Report", "Review the story, images, measurements, and client package.", "Report Builder", delegate { SelectWorkspaceTab("Report Builder"); }, IsReportFlowStageReady, GetReportFlowDetail), 4, 0);

            group.Controls.Add(path);
            return group;
        }

        private Control CreateFitDayFlowCard(string number, string title, string detail, string buttonText, Action action, Func<bool> isReady, Func<string> getDetail)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(10);
            card.Margin = new Padding(4);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 4;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

            Label numberLabel = new Label();
            numberLabel.Dock = DockStyle.Fill;
            numberLabel.TextAlign = ContentAlignment.MiddleCenter;
            numberLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            numberLabel.BackColor = Color.FromArgb(224, 232, 227);
            numberLabel.ForeColor = Color.FromArgb(37, 48, 43);
            numberLabel.Text = number;

            Label titleLabel = new Label();
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleLabel.ForeColor = Color.FromArgb(24, 31, 29);
            titleLabel.Text = title;

            Label detailLabel = FieldLabel(detail);
            detailLabel.Dock = DockStyle.Fill;
            detailLabel.AutoEllipsis = true;
            detailLabel.ForeColor = Color.FromArgb(92, 104, 98);

            Button actionButton = CreateButton(buttonText, false);
            actionButton.Dock = DockStyle.Fill;
            actionButton.Margin = new Padding(0, 4, 0, 0);
            actionButton.Click += delegate
            {
                if (action != null)
                    action();
                UpdateWorkflowChecklist();
            };

            layout.Controls.Add(numberLabel, 0, 0);
            layout.SetRowSpan(numberLabel, 2);
            layout.Controls.Add(titleLabel, 1, 0);
            layout.Controls.Add(detailLabel, 0, 2);
            layout.SetColumnSpan(detailLabel, 2);
            layout.Controls.Add(actionButton, 0, 3);
            layout.SetColumnSpan(actionButton, 2);

            card.Controls.Add(layout);
            fitDayFlowSteps.Add(new FitDayFlowStep(card, numberLabel, titleLabel, detailLabel, actionButton, number, isReady, getDetail));
            return card;
        }

        private Control BuildWorkflowShortcutBar()
        {
            GroupBox group = new GroupBox();
            group.Text = "Fit Day Shortcuts";
            group.Dock = DockStyle.Fill;
            group.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            group.ForeColor = Color.FromArgb(37, 48, 43);
            group.Padding = new Padding(14, 8, 14, 12);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.LeftToRight;
            buttons.WrapContents = true;
            buttons.Padding = new Padding(0, 4, 0, 0);

            AddWorkflowShortcutButton(buttons, "Client Folders", false, delegate { SelectWorkspaceTab("Client Files"); });
            AddWorkflowShortcutButton(buttons, "1. Start Session", true, SelectFitSessionStart);
            AddWorkflowShortcutButton(buttons, "2. Record / Analyze", false, SaveAndSelectVideos);
            AddWorkflowShortcutButton(buttons, "3. Metrics", false, delegate { SelectWorkspaceTab("Bike Metrics"); });
            AddWorkflowShortcutButton(buttons, "4. Report", false, delegate { SelectWorkspaceTab("Report Images"); });

            group.Controls.Add(buttons);
            return group;
        }

        private Control BuildFitCommandCenter()
        {
            GroupBox group = new GroupBox();
            group.Text = "Fit Day Command Center — Client → Video Studio → Measurements → Report";
            group.Dock = DockStyle.Fill;
            group.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            group.ForeColor = Color.FromArgb(37, 48, 43);
            group.Padding = new Padding(14, 8, 14, 12);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 6;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            fitCommandCenterStatus.Dock = DockStyle.Fill;
            fitCommandCenterStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            fitCommandCenterStatus.ForeColor = Color.FromArgb(74, 87, 81);
            fitCommandCenterStatus.TextAlign = ContentAlignment.MiddleLeft;
            fitCommandCenterStatus.Text = "Ready check: 0/6 complete" + Environment.NewLine +
                "□ Session  □ Before  □ After  □ Evidence  □ Metrics  □ Report image" + Environment.NewLine +
                "Next: create or choose a client fit session.";

            activeSaveTargetStatus.Dock = DockStyle.Fill;
            activeSaveTargetStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            activeSaveTargetStatus.ForeColor = Color.FromArgb(181, 118, 35);
            activeSaveTargetStatus.BackColor = Color.FromArgb(255, 248, 226);
            activeSaveTargetStatus.BorderStyle = BorderStyle.FixedSingle;
            activeSaveTargetStatus.Padding = new Padding(8, 0, 8, 0);
            activeSaveTargetStatus.TextAlign = ContentAlignment.MiddleLeft;
            activeSaveTargetStatus.Text = "START HERE: create/open a client fit session, then Save. Once active, Video Studio Save Image / Save Video can use Before / After / Dual automatically.";

            ConfigureFitCommandSectionLabel(captureActionsLabel, "Record live: send new clips straight to this client");
            ConfigureFitCommandSectionLabel(analysisActionsLabel, "Analyze + report: open latest videos, save evidence, then preview");

            Panel captureScroll = new Panel();
            captureScroll.Dock = DockStyle.Fill;
            captureScroll.AutoScroll = true;
            captureScroll.BackColor = Color.Transparent;

            FlowLayoutPanel captureButtons = new FlowLayoutPanel();
            captureButtons.AutoSize = true;
            captureButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            captureButtons.FlowDirection = FlowDirection.LeftToRight;
            captureButtons.WrapContents = true;
            captureButtons.Padding = new Padding(0, 2, 0, 0);

            AddFitCommandButton(captureButtons, "Dual Live Capture", true, OpenDualLiveCapture);
            Button liveJoints = CreateButton(LivePoseService.Enabled ? "Live Joints: On (Ctrl+J)" : "Live Joints: Off (Ctrl+J)", false);
            liveJoints.Size = new Size(174, 48);
            liveJoints.Margin = new Padding(0, 4, 9, 4);
            liveJoints.Click += delegate { LivePoseService.Enabled = !LivePoseService.Enabled; };
            EventHandler liveJointsChanged = delegate
            {
                liveJoints.Text = LivePoseService.Enabled ? "Live Joints: On (Ctrl+J)" : "Live Joints: Off (Ctrl+J)";
            };
            LivePoseService.EnabledChanged += liveJointsChanged;
            liveJoints.Disposed += delegate { LivePoseService.EnabledChanged -= liveJointsChanged; };
            captureButtons.Controls.Add(liveJoints);
            Button ghostButton = CreateButton("Ghost: Off (Ctrl+G)", false);
            ghostButton.Size = new Size(174, 48);
            ghostButton.Margin = new Padding(0, 4, 9, 4);
            Action refreshGhostText = delegate
            {
                ghostButton.Text = !LivePoseService.HasGhost ? "Ghost: Off (Ctrl+G)" : (LivePoseService.GhostVisible ? "Ghost: On (Ctrl+G)" : "Ghost: Hidden (Ctrl+G)");
            };
            ghostButton.Click += delegate { LivePoseService.ToggleGhost(); };
            LivePoseService.GhostSource = delegate { return ResolveSessionReportImage("BeforeReportImagePath"); };
            EventHandler ghostChanged = delegate { refreshGhostText(); };
            LivePoseService.GhostChanged += ghostChanged;
            ghostButton.Disposed += delegate { LivePoseService.GhostChanged -= ghostChanged; };
            captureButtons.Controls.Add(ghostButton);
            AddFitCommandButton(captureButtons, "Record Before", false, delegate { OpenLiveCaptureForVideo("BeforeVideoPath"); });
            AddFitCommandButton(captureButtons, "Record After", false, delegate { OpenLiveCaptureForVideo("AfterVideoPath"); });
            AddFitCommandButton(captureButtons, "Use Latest Before", false, delegate { UseLatestVideo("BeforeVideoPath"); });
            AddFitCommandButton(captureButtons, "Use Latest After", false, delegate { UseLatestVideo("AfterVideoPath"); });
            AddFitCommandButton(captureButtons, "Client Folders", false, delegate { SelectWorkspaceTab("Client Files"); });
            AddFitCommandButton(captureButtons, "Open Client Folder", false, delegate { OpenClientFolder(client.FolderPath, "Client"); });

            captureScroll.Controls.Add(captureButtons);

            Panel analysisScroll = new Panel();
            analysisScroll.Dock = DockStyle.Fill;
            analysisScroll.AutoScroll = true;
            analysisScroll.BackColor = Color.Transparent;

            FlowLayoutPanel analysisButtons = new FlowLayoutPanel();
            analysisButtons.AutoSize = true;
            analysisButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            analysisButtons.FlowDirection = FlowDirection.LeftToRight;
            analysisButtons.WrapContents = true;
            analysisButtons.Padding = new Padding(0, 2, 0, 0);

            AddFitCommandButton(analysisButtons, "Analyze Latest Before + After", true, UseLatestBothVideos);
            AddFitCommandButton(analysisButtons, "Analyze Before", false, delegate { OpenSingle("BeforeVideoPath"); });
            AddFitCommandButton(analysisButtons, "Analyze After", false, delegate { OpenSingle("AfterVideoPath"); });
            AddFitCommandButton(analysisButtons, "Captures Folder", false, OpenAnalysisCapturesFolder);
            AddFitCommandButton(analysisButtons, "Report Images", false, delegate { SelectWorkspaceTab("Report Images"); });
            AddFitCommandButton(analysisButtons, "Review Evidence", true, delegate
            {
                RefreshSavedEvidenceReview();
                SelectWorkspaceTab(KinoveaVideoTabName);
            });
            AddFitCommandButton(analysisButtons, "Do Next Step", true, RunNextBestFitDayStep);
            AddFitCommandButton(analysisButtons, "Check Report Readiness", false, delegate { ReviewSession_Click(this, EventArgs.Empty); });
            AddFitCommandButton(analysisButtons, "Preview Report", false, delegate { PreviewReport_Click(this, EventArgs.Empty); });

            analysisScroll.Controls.Add(analysisButtons);

            layout.Controls.Add(fitCommandCenterStatus, 0, 0);
            layout.Controls.Add(activeSaveTargetStatus, 0, 1);
            layout.Controls.Add(captureActionsLabel, 0, 2);
            layout.Controls.Add(captureScroll, 0, 3);
            layout.Controls.Add(analysisActionsLabel, 0, 4);
            layout.Controls.Add(analysisScroll, 0, 5);
            group.Controls.Add(layout);
            return group;
        }

        private Control BuildNextRecommendedStepPanel()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Color.FromArgb(247, 255, 229);
            panel.Padding = new Padding(18, 12, 18, 12);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 3;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label nextRecommendedStepTitle = new Label();
            nextRecommendedStepTitle.Dock = DockStyle.Fill;
            nextRecommendedStepTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            nextRecommendedStepTitle.ForeColor = Color.FromArgb(74, 87, 81);
            nextRecommendedStepTitle.TextAlign = ContentAlignment.MiddleLeft;
            nextRecommendedStepTitle.Text = "NEXT BEST STEP";

            nextRecommendedStep.Dock = DockStyle.Fill;
            nextRecommendedStep.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nextRecommendedStep.ForeColor = Color.FromArgb(37, 48, 43);
            nextRecommendedStep.TextAlign = ContentAlignment.MiddleLeft;
            nextRecommendedStep.Text = "Next best step: enter rider goals so the fit has a clear plan.";

            nextRecommendedStepAction.Dock = DockStyle.Fill;
            nextRecommendedStepAction.FlatStyle = FlatStyle.Flat;
            nextRecommendedStepAction.FlatAppearance.BorderSize = 0;
            nextRecommendedStepAction.BackColor = Color.FromArgb(139, 214, 0);
            nextRecommendedStepAction.ForeColor = Color.FromArgb(20, 30, 24);
            nextRecommendedStepAction.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nextRecommendedStepAction.Text = "Open Goals";
            nextRecommendedStepAction.Click += delegate
            {
                if (nextRecommendedStepActionHandler != null)
                    nextRecommendedStepActionHandler();
                UpdateWorkflowChecklist();
            };

            nextRecommendedFolderAction.Dock = DockStyle.Fill;
            nextRecommendedFolderAction.FlatStyle = FlatStyle.Flat;
            nextRecommendedFolderAction.FlatAppearance.BorderSize = 1;
            nextRecommendedFolderAction.FlatAppearance.BorderColor = Color.FromArgb(139, 214, 0);
            nextRecommendedFolderAction.BackColor = Color.White;
            nextRecommendedFolderAction.ForeColor = Color.FromArgb(37, 48, 43);
            nextRecommendedFolderAction.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nextRecommendedFolderAction.Margin = new Padding(8, 0, 0, 0);
            nextRecommendedFolderAction.Text = "Open Folder";
            nextRecommendedFolderAction.Click += delegate
            {
                if (nextRecommendedFolderActionHandler != null)
                    nextRecommendedFolderActionHandler();
                UpdateWorkflowChecklist();
            };

            layout.Controls.Add(nextRecommendedStepTitle, 0, 0);
            layout.SetColumnSpan(nextRecommendedStepTitle, 3);
            layout.Controls.Add(nextRecommendedStep, 0, 1);
            layout.Controls.Add(nextRecommendedStepAction, 1, 1);
            layout.Controls.Add(nextRecommendedFolderAction, 2, 1);
            panel.Controls.Add(layout);
            return panel;
        }

        private void AddWorkflowShortcutButton(FlowLayoutPanel buttons, string text, bool primary, Action action)
        {
            Button button = CreateButton(text, primary);
            button.Size = new Size(158, 34);
            button.Margin = new Padding(0, 4, 8, 4);
            button.Click += delegate
            {
                if (action != null)
                    action();
                UpdateWorkflowChecklist();
            };
            buttons.Controls.Add(button);
        }

        private void AddFitCommandButton(FlowLayoutPanel buttons, string text, bool primary, Action action)
        {
            Button button = CreateButton(text, primary);
            button.Size = new Size(174, 48);
            button.Margin = new Padding(0, 4, 9, 4);
            button.Click += delegate
            {
                if (action != null)
                    action();
                UpdateWorkflowChecklist();
            };
            buttons.Controls.Add(button);
        }

        private void ConfigureFitCommandSectionLabel(Label label, string text)
        {
            label.Dock = DockStyle.Fill;
            label.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(37, 48, 43);
            label.TextAlign = ContentAlignment.BottomLeft;
            label.Text = text;
        }

        private Control BuildWorkflowChecklist()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(0, 14, 0, 0);

            TableLayoutPanel card = new TableLayoutPanel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(18, 14, 18, 12);
            card.ColumnCount = 4;
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128));

            Label title = new Label();
            title.Text = "Fit Day Checklist";
            title.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 31, 29);
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label hint = new Label();
            hint.Text = "Work left to right: Session → Record → Analyze → Save Evidence → Metrics → Report.";
            hint.ForeColor = Color.FromArgb(92, 104, 98);
            hint.Dock = DockStyle.Fill;
            hint.TextAlign = ContentAlignment.MiddleLeft;

            int headerRow = card.RowCount++;
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            card.Controls.Add(title, 0, headerRow);
            card.SetColumnSpan(title, 2);
            card.Controls.Add(hint, 2, headerRow);
            card.SetColumnSpan(hint, 2);

            workflowChecklistItems.Clear();
            AddWorkflowStageHeader(card, "1. Session", "Set up the person, bike, goals, and session before touching video.");
            AddWorkflowChecklistRow(card, "Client info", "Confirm the client folder, bike, and contact info before recording.", "Client", delegate { SelectWorkspaceTab("Client Files"); }, HasClientFolder);
            AddWorkflowChecklistRow(card, "Fit goals", "Enter the rider goals and session notes before making changes.", "Goals", SelectOverviewGoals, HasFitGoals);
            AddWorkflowStageHeader(card, "2. Video Studio", "Record, review, measure, and save useful Before / After / Dual evidence back to this client.");
            AddWorkflowChecklistRow(card, "Before video", "Record/import the starting video into this client session.", "Video", delegate { SelectWorkspaceTab(KinoveaVideoTabName); }, delegate { return HasMediaFile("BeforeVideoPath"); });
            AddWorkflowChecklistRow(card, "After video", "Record/import the comparison/final video into this client session.", "Video", delegate { SelectWorkspaceTab(KinoveaVideoTabName); }, delegate { return HasMediaFile("AfterVideoPath"); });
            AddWorkflowChecklistRow(card, "Analyze in Video Studio", "Open playback analysis, use the video tools, and save useful evidence into Analysis Captures.", "Tools", PrepareAndSelectVideoAnalysis, delegate { return HasMediaFile("BeforeVideoPath") || HasMediaFile("AfterVideoPath"); });
            AddWorkflowChecklistRow(card, "Saved evidence", "Save screenshots, exported images, or useful video evidence into Analysis Captures.", "Captures", PrepareAndSelectVideoAnalysis, HasAnalysisCaptureEvidence);
            AddWorkflowStageHeader(card, "3. Bike Metrics", "Enter the bike numbers and body angles you want reflected in the report.");
            AddWorkflowChecklistRow(card, "Measurements", "Save the measured saddle height, setback, reach, and handlebar X/Y values.", "Metrics", delegate { SelectWorkspaceTab("Bike Metrics"); }, HasCoreBikeMetrics);
            AddWorkflowStageHeader(card, "4. Report", "Choose report images, preview the client-facing report, then package/send it.");
            AddWorkflowChecklistRow(card, "Report images", "Save/capture the useful analysis photos for the client report.", "Images", delegate { SelectWorkspaceTab("Report Images"); }, HasReportImage);
            AddWorkflowChecklistRow(card, "Preview report", "Review the client-facing report before saving or sending it.", "Preview", delegate { PreviewReport_Click(this, EventArgs.Empty); }, IsReportReady);

            panel.Controls.Add(card);
            return panel;
        }

        private void AddWorkflowStageHeader(TableLayoutPanel table, string stageTitle, string description)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

            Label header = new Label();
            header.Dock = DockStyle.Fill;
            header.TextAlign = ContentAlignment.MiddleLeft;
            header.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            header.ForeColor = Color.FromArgb(37, 48, 43);
            header.BackColor = Color.FromArgb(240, 246, 232);
            header.Padding = new Padding(10, 0, 0, 0);
            header.Text = stageTitle + "  —  " + description;

            table.Controls.Add(header, 0, row);
            table.SetColumnSpan(header, 4);
        }

        private void AddWorkflowChecklistRow(TableLayoutPanel table, string labelText, string description, string buttonText, Action action, Func<bool> isReady)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            Label status = new Label();
            status.Dock = DockStyle.Fill;
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            Label label = FieldLabel(labelText);
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            Label detail = FieldLabel(description);
            detail.ForeColor = Color.FromArgb(92, 104, 98);
            detail.AutoEllipsis = true;

            Button jump = CreateButton(buttonText, false);
            jump.Dock = DockStyle.Fill;
            jump.Margin = new Padding(8, 5, 0, 5);
            jump.Click += delegate
            {
                if (action != null)
                    action();
                UpdateWorkflowChecklist();
            };

            table.Controls.Add(status, 0, row);
            table.Controls.Add(label, 1, row);
            table.Controls.Add(detail, 2, row);
            table.Controls.Add(jump, 3, row);
            workflowChecklistItems.Add(new WorkflowChecklistItem(status, isReady));
        }

        private Control BuildFitDayPathGuide()
        {
            TableLayoutPanel path = new TableLayoutPanel();
            path.Dock = DockStyle.Fill;
            path.ColumnCount = 5;
            path.RowCount = 1;
            path.BackColor = Color.FromArgb(248, 252, 238);
            path.Padding = new Padding(8, 8, 8, 8);

            for (int index = 0; index < 5; index++)
                path.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            AddFitDayPathStep(path, 0, "1. Client", "Confirm info + goals");
            AddFitDayPathStep(path, 1, "2. Record", "Before / After folders");
            AddFitDayPathStep(path, 2, "3. Analyze", "Video Studio playback tools");
            AddFitDayPathStep(path, 3, "4. Save", "Evidence + Bike Metrics");
            AddFitDayPathStep(path, 4, "5. Report", "Preview + package");

            return path;
        }

        private Control BuildSessionFolderShortcuts()
        {
            FlowLayoutPanel shortcuts = new FlowLayoutPanel();
            shortcuts.Dock = DockStyle.Fill;
            shortcuts.FlowDirection = FlowDirection.LeftToRight;
            shortcuts.WrapContents = true;
            shortcuts.Padding = new Padding(0, 6, 0, 0);

            Button before = CreateButton("Before Folder", false);
            before.Size = new Size(170, 36);
            before.Click += delegate { OpenSessionVideoFolder("Before"); };

            Button after = CreateButton("After Folder", false);
            after.Size = new Size(160, 36);
            after.Click += delegate { OpenSessionVideoFolder("After"); };

            shortcuts.Controls.Add(before);
            shortcuts.Controls.Add(after);
            return shortcuts;
        }

        private void AddSavedEvidenceReview(TableLayoutPanel table)
        {
            GroupBox review = new GroupBox();
            review.Text = "Saved Evidence Review";
            review.Dock = DockStyle.Fill;
            review.Padding = new Padding(12, 16, 12, 10);
            review.ForeColor = Color.FromArgb(37, 48, 43);

            TableLayoutPanel reviewLayout = new TableLayoutPanel();
            reviewLayout.Dock = DockStyle.Fill;
            reviewLayout.RowCount = 2;
            reviewLayout.ColumnCount = 1;
            reviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            reviewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));

            savedEvidenceReviewStatus.Dock = DockStyle.Fill;
            // Wrap long lines inside the box instead of running off its right edge.
            savedEvidenceReviewStatus.AutoSize = false;
            savedEvidenceReviewStatus.ForeColor = Color.FromArgb(74, 87, 81);
            savedEvidenceReviewStatus.Padding = new Padding(4, 2, 4, 0);
            savedEvidenceReviewStatus.Text = "Open or create a client fit session first from Client Files. Then Video Studio Save Image and Save Video can offer Before, After, and Dual session folders.";

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = true;
            actions.Padding = new Padding(0, 4, 0, 0);

            Button refresh = CreateButton("Refresh Review", true);
            refresh.Size = new Size(150, 32);
            refresh.Click += delegate { RefreshSavedEvidenceReview(); };

            Button before = CreateButton("Open Before", false);
            before.Size = new Size(130, 32);
            before.Click += delegate { OpenSessionVideoFolder("Before"); };

            Button after = CreateButton("Open After", false);
            after.Size = new Size(120, 32);
            after.Click += delegate { OpenSessionVideoFolder("After"); };

            Button dual = CreateButton("Open Dual", false);
            dual.Size = new Size(120, 32);
            dual.Click += delegate { OpenSessionVideoFolder("Dual"); };

            Button reportImages = CreateButton("Open Report Images", false);
            reportImages.Size = new Size(170, 32);
            reportImages.Click += delegate { OpenReportImagesFolder(); };

            Button latestBefore = CreateButton("Latest Before", false);
            latestBefore.Size = new Size(132, 32);
            latestBefore.Click += delegate { OpenLatestSavedEvidence("Before video", GetSessionVideoViewFolderPath("Before"), true); };

            Button latestAfter = CreateButton("Latest After", false);
            latestAfter.Size = new Size(124, 32);
            latestAfter.Click += delegate { OpenLatestSavedEvidence("After video", GetSessionVideoViewFolderPath("After"), true); };

            Button latestDual = CreateButton("Latest Dual", false);
            latestDual.Size = new Size(120, 32);
            latestDual.Click += delegate { OpenLatestSavedEvidence("Dual video", GetSessionVideoViewFolderPath("Dual"), true); };

            Button latestImage = CreateButton("Latest Image", false);
            latestImage.Size = new Size(128, 32);
            latestImage.Click += delegate { OpenLatestSavedEvidence("report image", GetSessionReportImagesFolderPath(), false); };

            actions.Controls.Add(refresh);
            actions.Controls.Add(before);
            actions.Controls.Add(after);
            actions.Controls.Add(dual);
            actions.Controls.Add(reportImages);
            actions.Controls.Add(latestBefore);
            actions.Controls.Add(latestAfter);
            actions.Controls.Add(latestDual);
            actions.Controls.Add(latestImage);

            reviewLayout.Controls.Add(savedEvidenceReviewStatus, 0, 0);
            reviewLayout.Controls.Add(actions, 0, 1);
            review.Controls.Add(reviewLayout);

            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 316));
            table.Controls.Add(review, 1, row);
            table.SetColumnSpan(review, 5);

            // Size the box to its text and wrapped buttons so the second button row is never cut off.
            bool fitting = false;
            EventHandler fitToContent = delegate
            {
                if (fitting)
                    return;
                int innerWidth = review.ClientSize.Width - review.Padding.Horizontal - 8;
                if (innerWidth < 240)
                    return;
                fitting = true;
                try
                {
                    int statusHeight = savedEvidenceReviewStatus.GetPreferredSize(new Size(innerWidth, 0)).Height + savedEvidenceReviewStatus.Padding.Vertical;
                    int actionsHeight = actions.GetPreferredSize(new Size(innerWidth, 0)).Height + 6;
                    RowStyle actionsRow = reviewLayout.RowStyles[1];
                    if ((int)actionsRow.Height != actionsHeight)
                        actionsRow.Height = actionsHeight;
                    int total = Math.Max(200, statusHeight + actionsHeight + review.Padding.Vertical + 24);
                    RowStyle boxRow = table.RowStyles[row];
                    if ((int)boxRow.Height != total)
                        boxRow.Height = total;
                }
                finally
                {
                    fitting = false;
                }
            };
            review.SizeChanged += fitToContent;
            savedEvidenceReviewStatus.TextChanged += fitToContent;

            RefreshSavedEvidenceReview();
        }

        private void AddFitDayPathStep(TableLayoutPanel path, int column, string title, string detail)
        {
            Label step = new Label();
            step.Dock = DockStyle.Fill;
            step.TextAlign = ContentAlignment.MiddleCenter;
            step.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            step.ForeColor = Color.FromArgb(37, 48, 43);
            step.Text = title + Environment.NewLine + detail;
            step.Margin = new Padding(4, 0, 4, 0);
            path.Controls.Add(step, column, 0);
        }

        private static void ConfigureSummaryBox(TextBox box)
        {
            box.Multiline = true;
            box.ScrollBars = ScrollBars.Vertical;
            box.BorderStyle = BorderStyle.FixedSingle;
        }

        private void UpdateFitDayHomeStatus()
        {
            if (fitDayHomeStatus == null)
                return;

            UpdateFitDayHomeFolderPanel();

            if (!HasActiveFitSession())
            {
                fitDayHomeStatus.Text = "START HERE: create or open a client fit session first.";
                fitDayHomeStatus.ForeColor = Color.FromArgb(181, 118, 35);
                fitDayHomeReadiness.Text = GetActiveSaveTargetShortText() + Environment.NewLine +
                    GetNextFitDayHint();
                fitDayHomeReadiness.ForeColor = Color.FromArgb(181, 118, 35);
                return;
            }

            fitDayHomeStatus.Text = GetActiveSaveTargetShortText();
            fitDayHomeStatus.ForeColor = Color.FromArgb(60, 145, 76);
            fitDayHomeReadiness.Text = GetFitDayHomeProgressText();
            fitDayHomeReadiness.ForeColor = IsReportReady() ? Color.FromArgb(60, 145, 76) : Color.FromArgb(74, 87, 81);
        }

        private string GetFitDayHomeProgressText()
        {
            return GetAssistedFitWorkflowProgressText() + Environment.NewLine +
                GetActiveSaveTargetShortText() + Environment.NewLine +
                GetNextFitDayHint();
        }

        private void RunAssistedWorkflowStage(string stage, Action action)
        {
            SaveAssistedWorkflowRecoveryPoint(stage);
            if (action != null)
                action();
            if (HasActiveFitSession())
                SaveAssistedWorkflowRecoveryPoint(stage);
            UpdateWorkflowChecklist();
        }

        private void SaveAssistedWorkflowRecoveryPoint(string stage)
        {
            if (!HasActiveFitSession())
                return;
            currentSession.AssistedWorkflowLastStage = stage ?? string.Empty;
            currentSession.AssistedWorkflowLastSavedUtc = DateTime.UtcNow;
            SaveCurrentSession();
        }

        private void ResumeAssistedWorkflow()
        {
            if (!HasActiveFitSession())
            {
                SelectFitSessionStart();
                return;
            }

            string stage = string.IsNullOrWhiteSpace(currentSession.AssistedWorkflowLastStage) ? GetNextIncompleteWorkflowStage() : currentSession.AssistedWorkflowLastStage;
            OpenAssistedWorkflowStage(stage);
            UpdateSaveHint("Resumed the assisted workflow at " + stage + ". Progress was last saved " + FormatRecoveryTime(currentSession.AssistedWorkflowLastSavedUtc) + ".");
        }

        private void OpenAssistedWorkflowStage(string stage)
        {
            if (string.Equals(stage, "Intake", StringComparison.OrdinalIgnoreCase)) SelectFitSessionStart();
            else if (string.Equals(stage, "Record", StringComparison.OrdinalIgnoreCase)) OpenDualLiveCapture();
            else if (string.Equals(stage, "Track", StringComparison.OrdinalIgnoreCase)) SelectWorkspaceTab("Body Angles");
            else if (string.Equals(stage, "Measure", StringComparison.OrdinalIgnoreCase)) SelectWorkspaceTab("Guided Measurements");
            else if (string.Equals(stage, "Approve", StringComparison.OrdinalIgnoreCase)) SelectWorkspaceTab("Review & Deliver");
            else if (string.Equals(stage, "Report", StringComparison.OrdinalIgnoreCase)) SelectWorkspaceTab("Report Builder");
            else if (string.Equals(stage, "Follow-up", StringComparison.OrdinalIgnoreCase)) AddClientFollowUp();
            else SelectWorkspaceTab(FitDayHomeTabName);
        }

        private void ShowAssistedWorkflowRecovery()
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Workflow Recovery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SelectFitSessionStart();
                return;
            }

            string summary = BuildAssistedWorkflowRecoverySummary();
            currentSession.AssistedWorkflowRecoverySummary = summary;
            repository.Save(currentSession);
            using (AssistedWorkflowRecoveryForm form = new AssistedWorkflowRecoveryForm(summary, GetNextIncompleteWorkflowStage()))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                SetWorkflowStageSkipped(form.SelectedStage, !form.ClearSkip, form.SkipNote);
                SaveAssistedWorkflowRecoveryPoint(form.SelectedStage);
                currentSession.AssistedWorkflowRecoverySummary = BuildAssistedWorkflowRecoverySummary();
                repository.Save(currentSession);
                UpdateSaveHint(form.ClearSkip ? form.SelectedStage + " was restored to the assisted workflow." : form.SelectedStage + " was skipped with a fitter note.");
            }
        }

        private string BuildAssistedWorkflowRecoverySummary()
        {
            System.Text.StringBuilder text = new System.Text.StringBuilder();
            text.AppendLine("ASSISTED WORKFLOW TEST SUMMARY");
            text.AppendLine("Last stage: " + (string.IsNullOrWhiteSpace(currentSession.AssistedWorkflowLastStage) ? "Not recorded" : currentSession.AssistedWorkflowLastStage));
            text.AppendLine("Last autosave: " + FormatRecoveryTime(currentSession.AssistedWorkflowLastSavedUtc));
            text.AppendLine();
            AppendRecoveryStage(text, "Intake", IsClientFlowStageReady(), "Open the client session and enter rider goals.");
            AppendRecoveryStage(text, "Record", HasBeforeAfterVideos(), GetMissingMediaRecoveryText());
            AppendRecoveryStage(text, "Track", HasTrackingWorkflowEvidence(), "Approve rider tracking, pedal-cycle, or tracking-quality evidence.");
            AppendRecoveryStage(text, "Measure", HasCompleteMeasurementWorkflow(), "Complete core bike metrics and at least one rider body measurement.");
            AppendRecoveryStage(text, "Approve", HasFitterApprovalContent(), "Choose a report image and review the summary and recommendations.");
            AppendRecoveryStage(text, "Report", HasGeneratedClientReport(), GetReportRecoveryText());
            AppendRecoveryStage(text, "Follow-up", HasFollowUpPlan(), "Add an adaptation plan or client follow-up entry.");
            if (!string.IsNullOrWhiteSpace(currentSession.AssistedWorkflowSkipNotes))
            {
                text.AppendLine();
                text.AppendLine("SKIP NOTES");
                text.AppendLine(currentSession.AssistedWorkflowSkipNotes.Trim());
            }
            return text.ToString();
        }

        private void AppendRecoveryStage(System.Text.StringBuilder text, string stage, bool actualReady, string recovery)
        {
            bool skipped = IsWorkflowStageSkipped(stage);
            text.AppendLine((actualReady ? "✓ READY   " : skipped ? "↷ SKIPPED " : "○ CHECK   ") + stage + " — " + (actualReady ? "Completed." : skipped ? "Skipped by fitter; see note below." : recovery));
        }

        private string GetMissingMediaRecoveryText()
        {
            List<string> missing = new List<string>();
            AddMissingWorkflowFile(missing, "Before video", currentSession.BeforeVideoPath);
            AddMissingWorkflowFile(missing, "After video", currentSession.AfterVideoPath);
            return missing.Count == 0 ? "Save both Before and After videos." : string.Join(" ", missing.ToArray());
        }

        private static void AddMissingWorkflowFile(List<string> missing, string label, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                missing.Add(label + " has not been selected.");
            else if (!File.Exists(path))
                missing.Add(label + " was moved or deleted: " + path);
        }

        private string GetReportRecoveryText()
        {
            if (currentSession.AssistedWorkflowReportGeneratedUtc != DateTime.MinValue && currentSession.ModifiedUtc > currentSession.AssistedWorkflowReportGeneratedUtc.AddSeconds(5))
                return "The session changed after the last report; preview and generate it again.";
            return "Preview and generate the approved client report.";
        }

        private static string FormatRecoveryTime(DateTime utc)
        {
            return utc == DateTime.MinValue ? "Not recorded" : utc.ToLocalTime().ToString("MMM d, yyyy h:mm tt");
        }

        private bool IsWorkflowStageSkipped(string stage)
        {
            if (currentSession == null || string.IsNullOrWhiteSpace(stage))
                return false;
            string token = "|" + stage + "|";
            return (currentSession.AssistedWorkflowSkippedStages ?? string.Empty).IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool IsWorkflowStageSatisfied(string stage, bool actualReady)
        {
            return actualReady || IsWorkflowStageSkipped(stage);
        }

        private void SetWorkflowStageSkipped(string stage, bool skipped, string note)
        {
            string token = "|" + stage + "|";
            string values = currentSession.AssistedWorkflowSkippedStages ?? string.Empty;
            values = values.Replace(token, string.Empty);
            if (skipped)
                values += token;
            currentSession.AssistedWorkflowSkippedStages = values;
            if (skipped)
                currentSession.AssistedWorkflowSkipNotes = ((currentSession.AssistedWorkflowSkipNotes ?? string.Empty).Trim() + Environment.NewLine + stage + ": " + note).Trim();
            else
                currentSession.AssistedWorkflowSkipNotes = RemoveWorkflowSkipNote(currentSession.AssistedWorkflowSkipNotes, stage);
        }

        private static string RemoveWorkflowSkipNote(string notes, string stage)
        {
            if (string.IsNullOrWhiteSpace(notes))
                return string.Empty;
            List<string> kept = new List<string>();
            foreach (string line in notes.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None))
            {
                if (!line.TrimStart().StartsWith(stage + ":", StringComparison.OrdinalIgnoreCase))
                    kept.Add(line);
            }
            return string.Join(Environment.NewLine, kept.ToArray()).Trim();
        }

        private string GetNextIncompleteWorkflowStage()
        {
            if (!IsWorkflowStageSatisfied("Intake", IsClientFlowStageReady())) return "Intake";
            if (!IsWorkflowStageSatisfied("Record", HasBeforeAfterVideos())) return "Record";
            if (!IsWorkflowStageSatisfied("Track", HasTrackingWorkflowEvidence())) return "Track";
            if (!IsWorkflowStageSatisfied("Measure", HasCompleteMeasurementWorkflow())) return "Measure";
            if (!IsWorkflowStageSatisfied("Approve", HasFitterApprovalContent())) return "Approve";
            if (!IsWorkflowStageSatisfied("Report", HasGeneratedClientReport())) return "Report";
            if (!IsWorkflowStageSatisfied("Follow-up", HasFollowUpPlan())) return "Follow-up";
            return "Dashboard";
        }

        private string GetAssistedFitWorkflowProgressText()
        {
            int ready = 0;
            if (IsWorkflowStageSatisfied("Intake", IsClientFlowStageReady())) ready++;
            if (IsWorkflowStageSatisfied("Record", HasBeforeAfterVideos())) ready++;
            if (IsWorkflowStageSatisfied("Track", HasTrackingWorkflowEvidence())) ready++;
            if (IsWorkflowStageSatisfied("Measure", HasCompleteMeasurementWorkflow())) ready++;
            if (IsWorkflowStageSatisfied("Approve", HasFitterApprovalContent())) ready++;
            if (IsWorkflowStageSatisfied("Report", HasGeneratedClientReport())) ready++;
            if (IsWorkflowStageSatisfied("Follow-up", HasFollowUpPlan())) ready++;

            return "ASSISTED FIT  " + ready.ToString() + "/7 complete · " +
                FormatCompactReadiness("Intake", IsWorkflowStageSatisfied("Intake", IsClientFlowStageReady())) + "  " +
                FormatCompactReadiness("Record", IsWorkflowStageSatisfied("Record", HasBeforeAfterVideos())) + "  " +
                FormatCompactReadiness("Track", IsWorkflowStageSatisfied("Track", HasTrackingWorkflowEvidence())) + "  " +
                FormatCompactReadiness("Measure", IsWorkflowStageSatisfied("Measure", HasCompleteMeasurementWorkflow())) + "  " +
                FormatCompactReadiness("Approve", IsWorkflowStageSatisfied("Approve", HasFitterApprovalContent())) + "  " +
                FormatCompactReadiness("Report", IsWorkflowStageSatisfied("Report", HasGeneratedClientReport())) + "  " +
                FormatCompactReadiness("Follow-up", IsWorkflowStageSatisfied("Follow-up", HasFollowUpPlan()));
        }

        private string GetActiveSaveTargetShortText()
        {
            if (!HasActiveFitSession())
                return "No active fit session yet - click + New Session on the left, enter the session details, then Save before using Video Studio Save Image / Save Video.";

            string clientName = client != null ? client.DisplayName : "Client";
            return "READY: " + clientName + " - " + currentSession.DisplayName + " - Video Studio Save Image / Save Video will ask Before, After, or Dual and save into this session.";
        }

        private string GetActiveSaveTargetFolderText()
        {
            if (!HasActiveFitSession())
                return "No active saved fit session yet." + Environment.NewLine +
                    "Click + New Session, enter the client/session details, then Save before using Video Studio Save Image or Save Video.";

            string clientName = client != null ? client.DisplayName : "Client";
            return "Active save targets for " + clientName + " - " + currentSession.DisplayName + Environment.NewLine +
                "Videos: Before / After / Dual -> " + GetSessionVideosFolderPath() + Environment.NewLine +
                "Images: Before / After / Dual -> " + GetSessionReportImagesFolderPath();
        }

        private void UpdateFitCommandCenterStatus()
        {
            if (fitCommandCenterStatus == null)
                return;

            string clientName = client != null ? client.DisplayName : "Client";
        if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
        {
            fitCommandCenterStatus.Text = "START HERE: create or open a client fit session first." + Environment.NewLine +
                GetActiveSaveTargetShortText() + Environment.NewLine +
                GetNextFitDayHint();
            fitCommandCenterStatus.ForeColor = Color.FromArgb(181, 118, 35);
            UpdateSaveTargetStatus();
                RefreshSavedEvidenceReview();
                return;
            }

    string session = "Client: " + clientName + " · Session: " + currentSession.DisplayName;
    fitCommandCenterStatus.Text = GetGuidedFitDayStageText() + " · " + GetFitDayReadinessText() + " · " + session + Environment.NewLine +
        GetReadinessSnapshotText() + Environment.NewLine +
        GetActiveSaveTargetShortText() + Environment.NewLine +
        GetNextFitDayHint();
            fitCommandCenterStatus.ForeColor = IsReportReady() ? Color.FromArgb(60, 145, 76) : Color.FromArgb(74, 87, 81);
            UpdateSaveTargetStatus();
            RefreshSavedEvidenceReview();
        }

        private string GetNextFitDayHint()
        {
            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
                return "Next best step: click + New Session on the left or choose an existing session, then Save before opening Video Studio.";
            if (!HasFitGoals() && !IsWorkflowStageSkipped("Intake"))
                return "Next best step: enter rider goals before you start making fit changes.";
            if (!HasMediaFile("BeforeVideoPath") && !IsWorkflowStageSkipped("Record"))
                return "Next best step: record or save the Before video.";
            if (!HasMediaFile("AfterVideoPath") && !IsWorkflowStageSkipped("Record"))
                return "Next best step: record or save the After video.";
            if (!HasAnalysisCaptureEvidence() && !HasSavedSessionEvidence() && !IsWorkflowStageSkipped("Record"))
                return "Next best step: save useful Before / After / Dual evidence from Video Studio.";
            if (!HasTrackingWorkflowEvidence() && !IsWorkflowStageSkipped("Track"))
                return "Next best step: review rider tracking and approve the useful joint points or pedal-cycle evidence.";
            if (!HasCompleteMeasurementWorkflow() && !IsWorkflowStageSkipped("Measure"))
                return "Next best step: complete the bike and rider measurements, then run the accuracy review.";
            if (!HasFitterApprovalContent() && !IsWorkflowStageSkipped("Approve"))
                return "Next best step: review the fit findings and recommendations, then approve the client story.";
            if (!HasGeneratedClientReport() && !IsWorkflowStageSkipped("Report"))
                return "Next best step: preview and generate the client report.";
            if (!HasFollowUpPlan() && !IsWorkflowStageSkipped("Follow-up"))
                return "Next best step: add the adaptation or follow-up plan for this client.";
            return "Complete: the fit has intake, media, tracking, measurements, approval, report, and follow-up.";
        }

        private string GetFitDayReadinessText()
        {
            int ready = 0;
            const int total = 7;

            if (IsWorkflowStageSatisfied("Intake", IsClientFlowStageReady()))
                ready++;
            if (IsWorkflowStageSatisfied("Record", HasBeforeAfterVideos()))
                ready++;
            if (IsWorkflowStageSatisfied("Track", HasTrackingWorkflowEvidence()))
                ready++;
            if (IsWorkflowStageSatisfied("Measure", HasCompleteMeasurementWorkflow()))
                ready++;
            if (IsWorkflowStageSatisfied("Approve", HasFitterApprovalContent()))
                ready++;
            if (IsWorkflowStageSatisfied("Report", HasGeneratedClientReport()))
                ready++;
            if (IsWorkflowStageSatisfied("Follow-up", HasFollowUpPlan()))
                ready++;

            return "Ready check: " + ready + "/" + total + " complete";
        }

        private string GetGuidedFitDayStageText()
        {
            int ready = 0;
            const int total = 7;

            if (IsWorkflowStageSatisfied("Intake", IsClientFlowStageReady()))
                ready++;
            if (IsWorkflowStageSatisfied("Record", HasBeforeAfterVideos()))
                ready++;
            if (IsWorkflowStageSatisfied("Track", HasTrackingWorkflowEvidence()))
                ready++;
            if (IsWorkflowStageSatisfied("Measure", HasCompleteMeasurementWorkflow()))
                ready++;
            if (IsWorkflowStageSatisfied("Approve", HasFitterApprovalContent()))
                ready++;
            if (IsWorkflowStageSatisfied("Report", HasGeneratedClientReport()))
                ready++;
            if (IsWorkflowStageSatisfied("Follow-up", HasFollowUpPlan()))
                ready++;

            return "Roadmap: " + ready + "/" + total + " steps ready";
        }

        private bool HasActiveFitSession()
        {
            return currentSession != null && !string.IsNullOrWhiteSpace(currentSession.StorageFolderName);
        }

        private bool HasBeforeAfterVideos()
        {
            return HasMediaFile("BeforeVideoPath") && HasMediaFile("AfterVideoPath");
        }

        private bool HasTrackingWorkflowEvidence()
        {
            if (currentSession == null)
                return false;

            return !string.IsNullOrWhiteSpace(currentSession.ShortClipTrackingBeforeSummary) ||
                !string.IsNullOrWhiteSpace(currentSession.ShortClipTrackingAfterSummary) ||
                !string.IsNullOrWhiteSpace(currentSession.PedalCycleBeforeSummary) ||
                !string.IsNullOrWhiteSpace(currentSession.PedalCycleAfterSummary) ||
                !string.IsNullOrWhiteSpace(currentSession.TrackingQualityReviewSummary) ||
                !string.IsNullOrWhiteSpace(currentSession.SmartMeasurementBeforeSummary) ||
                !string.IsNullOrWhiteSpace(currentSession.SmartMeasurementAfterSummary);
        }

        private bool HasCompleteMeasurementWorkflow()
        {
            return HasCoreBikeMetrics() && HasAnyBodyAngleMeasurements();
        }

        private bool HasFitterApprovalContent()
        {
            return HasReportImage() && HasReportSummaryContent() &&
                (!string.IsNullOrWhiteSpace(txtFitSummaryRecommendations.Text) || !string.IsNullOrWhiteSpace(txtFitSummaryFollowUp.Text));
        }

        private bool HasGeneratedClientReport()
        {
            if (!HasActiveFitSession())
                return false;

            try
            {
                string folder = GetSessionReportsFolderPath();
                bool hasReport = Directory.Exists(folder) && Directory.GetFiles(folder, "*.html", SearchOption.TopDirectoryOnly).Length > 0;
                bool currentEnough = currentSession.AssistedWorkflowReportGeneratedUtc != DateTime.MinValue &&
                    currentSession.ModifiedUtc <= currentSession.AssistedWorkflowReportGeneratedUtc.AddSeconds(5);
                return hasReport && currentEnough;
            }
            catch
            {
                return false;
            }
        }

        private bool HasFollowUpPlan()
        {
            return !string.IsNullOrWhiteSpace(txtFitSummaryFollowUp.Text) ||
                (currentSession != null && currentSession.FollowUps != null && currentSession.FollowUps.Count > 0);
        }

        private bool IsClientFlowStageReady()
        {
            return HasActiveFitSession() && HasFitGoals();
        }

        private string GetClientFlowDetail()
        {
            if (!HasActiveFitSession())
                return "Click + New Session on the left or choose an existing session, then Save before opening Video Studio.";
            if (!HasFitGoals())
                return "Add session title and rider goals.";
            return "Client session and goals are ready.";
        }

        private bool IsVideoFlowStageReady()
        {
            return HasBeforeAfterVideos() && (HasAnalysisCaptureEvidence() || HasSavedSessionEvidence());
        }

        private string GetVideoFlowDetail()
        {
            if (!HasActiveFitSession())
                return "Create/open a session first so Before / After / Dual folders are known.";
            if (!HasMediaFile("BeforeVideoPath"))
                return "Save or choose the Before video.";
            if (!HasMediaFile("AfterVideoPath"))
                return "Save or choose the After video.";
            if (!HasAnalysisCaptureEvidence() && !HasSavedSessionEvidence())
                return "Save Before / After / Dual evidence.";
            return "Video evidence is ready.";
        }

        private bool IsMeasurementFlowStageReady()
        {
            return HasCoreBikeMetrics();
        }

        private string GetMeasurementFlowDetail()
        {
            if (!HasCoreBikeMetrics())
                return "Enter the core bike metrics from Video Studio.";
            return "Bike metrics are ready.";
        }

        private bool IsReportFlowStageReady()
        {
            return HasReportImage();
        }

        private string GetReportFlowDetail()
        {
            if (!HasReportImage())
                return "Choose Before, After, Dual, or reference image.";
            return "Report images are ready.";
        }

        private void UpdateGuidedFitDayFlow()
        {
            if (fitDayFlowSteps.Count == 0)
                return;

            bool currentAssigned = false;
            foreach (FitDayFlowStep step in fitDayFlowSteps)
            {
                bool ready = step.IsReady != null && step.IsReady();
                bool current = !ready && !currentAssigned;
                if (current)
                    currentAssigned = true;

                step.Card.BackColor = ready ? Color.FromArgb(236, 250, 225) : current ? Color.FromArgb(255, 248, 226) : Color.White;
                step.NumberLabel.Text = ready ? "✓" : step.NumberText;
                step.NumberLabel.BackColor = ready ? Color.FromArgb(60, 145, 76) : current ? Color.FromArgb(181, 118, 35) : Color.FromArgb(224, 232, 227);
                step.NumberLabel.ForeColor = ready || current ? Color.White : Color.FromArgb(37, 48, 43);
                step.TitleLabel.ForeColor = ready ? Color.FromArgb(60, 145, 76) : current ? Color.FromArgb(37, 48, 43) : Color.FromArgb(74, 87, 81);
                step.DetailLabel.Text = step.GetDetail != null ? step.GetDetail() : string.Empty;
                step.ActionButton.BackColor = current ? Color.FromArgb(184, 243, 74) : Color.White;
                step.ActionButton.FlatAppearance.BorderColor = ready ? Color.FromArgb(60, 145, 76) : Color.FromArgb(186, 197, 191);
            }
        }

        private string GetReadinessSnapshotText()
        {
            return FormatCompactReadiness("Intake", IsWorkflowStageSatisfied("Intake", IsClientFlowStageReady())) + "  " +
                FormatCompactReadiness("Record", IsWorkflowStageSatisfied("Record", HasBeforeAfterVideos())) + "  " +
                FormatCompactReadiness("Track", IsWorkflowStageSatisfied("Track", HasTrackingWorkflowEvidence())) + "  " +
                FormatCompactReadiness("Measure", IsWorkflowStageSatisfied("Measure", HasCompleteMeasurementWorkflow())) + "  " +
                FormatCompactReadiness("Approve", IsWorkflowStageSatisfied("Approve", HasFitterApprovalContent())) + "  " +
                FormatCompactReadiness("Report", IsWorkflowStageSatisfied("Report", HasGeneratedClientReport())) + "  " +
                FormatCompactReadiness("Follow-up", IsWorkflowStageSatisfied("Follow-up", HasFollowUpPlan()));
        }

        private static string FormatCompactReadiness(string label, bool ready)
        {
            return (ready ? "✓ " : "□ ") + label;
        }

        private bool HasSavedSessionEvidence()
        {
            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
                return false;

            string reportImagesFolder = GetSessionReportImagesFolderPath();
            return CountSavedEvidenceFiles(GetSessionVideoViewFolderPath("Before"), true) > 0 ||
                CountSavedEvidenceFiles(GetSessionVideoViewFolderPath("After"), true) > 0 ||
                CountSavedEvidenceFiles(GetSessionVideoViewFolderPath("Dual"), true) > 0 ||
                CountSavedEvidenceFiles(Path.Combine(reportImagesFolder, "Before"), false) > 0 ||
                CountSavedEvidenceFiles(Path.Combine(reportImagesFolder, "After"), false) > 0 ||
                CountSavedEvidenceFiles(Path.Combine(reportImagesFolder, "Dual"), false) > 0;
        }

        private void UpdateSaveTargetStatus()
        {
            if (activeSaveTargetStatus == null)
                return;

        if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
        {
            activeSaveTargetStatus.Text = GetActiveSaveTargetShortText();
            activeSaveTargetStatus.ForeColor = Color.FromArgb(181, 118, 35);
            activeSaveTargetStatus.BackColor = Color.FromArgb(255, 248, 226);
            return;
        }

        activeSaveTargetStatus.Text = GetActiveSaveTargetShortText();
            activeSaveTargetStatus.ForeColor = Color.FromArgb(60, 145, 76);
            activeSaveTargetStatus.BackColor = Color.FromArgb(235, 250, 238);
        }

        private void RefreshSavedEvidenceReview()
        {
            if (savedEvidenceReviewStatus == null)
                return;

            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
            {
                savedEvidenceReviewStatus.Text = "Open or create a client fit session first from Client Files. Then Video Studio Save Image and Save Video can offer Before, After, and Dual session folders.";
                savedEvidenceReviewStatus.ForeColor = Color.FromArgb(181, 118, 35);
                return;
            }

            savedEvidenceReviewStatus.ForeColor = Color.FromArgb(74, 87, 81);

            string reportImagesFolder = GetSessionReportImagesFolderPath();
            string beforeVideoFolder = GetSessionVideoViewFolderPath("Before");
            string afterVideoFolder = GetSessionVideoViewFolderPath("After");
            string dualVideoFolder = GetSessionVideoViewFolderPath("Dual");
            string beforeImageFolder = Path.Combine(reportImagesFolder, "Before");
            string afterImageFolder = Path.Combine(reportImagesFolder, "After");
            string dualImageFolder = Path.Combine(reportImagesFolder, "Dual");

            bool hasBeforeVideo = CountSavedEvidenceFiles(beforeVideoFolder, true) > 0;
            bool hasAfterVideo = CountSavedEvidenceFiles(afterVideoFolder, true) > 0;
            bool hasBeforeImage = CountSavedEvidenceFiles(beforeImageFolder, false) > 0;
            bool hasAfterImage = CountSavedEvidenceFiles(afterImageFolder, false) > 0;
            bool hasDualImage = CountSavedEvidenceFiles(dualImageFolder, false) > 0;
            bool hasDualEvidence = CountSavedEvidenceFiles(dualVideoFolder, true) > 0 || hasDualImage;
            bool hasReportImages = hasBeforeImage || hasAfterImage || hasDualImage;
            bool readyForReport = hasBeforeVideo && hasAfterVideo && hasReportImages;
            string nextStep = GetSavedEvidenceNextStep(hasBeforeVideo, hasAfterVideo, hasBeforeImage, hasAfterImage, hasDualEvidence);

            string text =
                "Active session: " + client.DisplayName + " · " + currentSession.DisplayName + Environment.NewLine +
                GetFitDayReadinessText() + Environment.NewLine +
                "Next best step: " + nextStep + Environment.NewLine +
                Environment.NewLine +
                "Fit-day checklist" + Environment.NewLine +
                FormatChecklistLine("Before video saved", hasBeforeVideo) + Environment.NewLine +
                FormatChecklistLine("After video saved", hasAfterVideo) + Environment.NewLine +
                FormatChecklistLine("Before report image saved", hasBeforeImage) + Environment.NewLine +
                FormatChecklistLine("After report image saved", hasAfterImage) + Environment.NewLine +
                FormatChecklistLine("Dual/composite evidence saved", hasDualEvidence) + Environment.NewLine +
                FormatChecklistLine("Ready to preview report", readyForReport) + Environment.NewLine +
                Environment.NewLine +
                "Videos" + Environment.NewLine +
                "Before: " + FormatSavedEvidenceSummary(beforeVideoFolder, true) + Environment.NewLine +
                "After: " + FormatSavedEvidenceSummary(afterVideoFolder, true) + Environment.NewLine +
                "Dual: " + FormatSavedEvidenceSummary(dualVideoFolder, true) + Environment.NewLine +
                Environment.NewLine +
                "Report Images" + Environment.NewLine +
                "Before: " + FormatSavedEvidenceSummary(beforeImageFolder, false) + Environment.NewLine +
                "After: " + FormatSavedEvidenceSummary(afterImageFolder, false) + Environment.NewLine +
                "Dual: " + FormatSavedEvidenceSummary(dualImageFolder, false);

            savedEvidenceReviewStatus.Text = text;
        }

        private static string GetSavedEvidenceNextStep(bool hasBeforeVideo, bool hasAfterVideo, bool hasBeforeImage, bool hasAfterImage, bool hasDualEvidence)
        {
            if (!hasBeforeVideo)
                return "save the Before video into this session.";

            if (!hasAfterVideo)
                return "save the After video into this session.";

            if (!hasBeforeImage && !hasAfterImage && !hasDualEvidence)
                return "save a report image from Video Studio so the report has visual evidence.";

            if (!hasBeforeImage)
                return "save a Before report image if you want the report to show the starting fit.";

            if (!hasAfterImage)
                return "save an After report image, or preview the report if the current evidence is enough.";

            return "preview the report, then generate the final client package.";
        }

        private static string FormatChecklistLine(string label, bool complete)
        {
            return (complete ? "✓ " : "□ ") + label;
        }

        private static string FormatSavedEvidenceSummary(string folder, bool videoFiles)
        {
            int count = CountSavedEvidenceFiles(folder, videoFiles);
            if (count == 0)
                return "No saved files yet";

            string latest = FindLatestEvidenceFile(folder, videoFiles);
            if (string.IsNullOrWhiteSpace(latest))
                return count + " file" + (count == 1 ? "" : "s");

            DateTime savedAt = File.GetLastWriteTime(latest);
            return Path.GetFileName(latest) + " · " + count + " file" + (count == 1 ? "" : "s") + " · " + savedAt.ToString("g");
        }

        private static int CountSavedEvidenceFiles(string folder, bool videoFiles)
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                return 0;

            int count = 0;
            string[] files = Directory.GetFiles(folder, "*.*", SearchOption.TopDirectoryOnly);
            foreach (string file in files)
            {
                if (IsEvidenceFile(file, videoFiles))
                    count++;
            }

            return count;
        }

        private static string FindLatestEvidenceFile(string folder, bool videoFiles)
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                return string.Empty;

            string latest = string.Empty;
            DateTime latestTime = DateTime.MinValue;
            string[] files = Directory.GetFiles(folder, "*.*", SearchOption.TopDirectoryOnly);
            foreach (string file in files)
            {
                if (!IsEvidenceFile(file, videoFiles))
                    continue;

                DateTime savedAt = File.GetLastWriteTime(file);
                if (string.IsNullOrEmpty(latest) || savedAt > latestTime)
                {
                    latest = file;
                    latestTime = savedAt;
                }
            }

            return latest;
        }

        private static string FindLatestEvidenceFileInFolders(bool videoFiles, params string[] folders)
        {
            string latest = string.Empty;
            DateTime latestTime = DateTime.MinValue;
            foreach (string folder in folders)
            {
                string candidate = FindLatestEvidenceFile(folder, videoFiles);
                if (string.IsNullOrWhiteSpace(candidate))
                    continue;

                DateTime savedAt = File.GetLastWriteTime(candidate);
                if (string.IsNullOrEmpty(latest) || savedAt > latestTime)
                {
                    latest = candidate;
                    latestTime = savedAt;
                }
            }

            return latest;
        }

        private static bool IsEvidenceFile(string path, bool videoFiles)
        {
            string extension = Path.GetExtension(path);
            if (videoFiles)
            {
                return string.Equals(extension, ".mp4", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(extension, ".mov", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(extension, ".avi", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(extension, ".mkv", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(extension, ".m4v", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(extension, ".mpg", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(extension, ".mpeg", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(extension, ".wmv", StringComparison.OrdinalIgnoreCase);
            }

            return string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(extension, ".bmp", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(extension, ".gif", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(extension, ".tif", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(extension, ".tiff", StringComparison.OrdinalIgnoreCase);
        }

        private void SetFitCommandCenterMode(string mode)
        {
            fitCommandCenterMode = string.IsNullOrWhiteSpace(mode) ? "Plan" : mode;
            UpdateFitCommandCenterStatus();
        }

        private string GetRecordingFolderGuideText()
        {
            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
            {
                return "Recording folders for this session:" + Environment.NewLine +
                    "Before → choose or create a fit session first" + Environment.NewLine +
                    "After  → choose or create a fit session first" + Environment.NewLine +
                    "Dual   → choose or create a fit session first";
            }

            return "Recording folders for this session:" + Environment.NewLine +
                "Before → " + GetSessionVideoViewFolderPath("Before") + Environment.NewLine +
                "After  → " + GetSessionVideoViewFolderPath("After") + Environment.NewLine +
                "Dual   → " + GetSessionVideoViewFolderPath("Dual");
        }

        private void RefreshRecordingFolderGuide()
        {
            recordingFoldersGuide.Text = GetRecordingFolderGuideText();
        }

        private void UpdateNextRecommendedStep()
        {
            if (nextRecommendedStep == null)
                return;

            string message;
            string actionText;
            Action action;
            string folderActionText;
            Action folderAction;
            Color color;

            if (!HasActiveFitSession())
            {
                message = "Next best step: click + New Session on the left, enter session details, then Save. That unlocks Before / After / Dual saving.";
                actionText = "Open Session";
                action = SelectFitSessionStart;
                folderActionText = "Session Start";
                folderAction = SelectFitSessionStart;
                color = Color.FromArgb(181, 118, 35);
            }
            else if (!HasFitGoals() && !IsWorkflowStageSkipped("Intake"))
            {
                message = "Next best step: enter rider goals first. This keeps the fit focused before you start changing the bike.";
                actionText = "Open Goals";
                action = SelectOverviewGoals;
                folderActionText = "Client Files";
                folderAction = delegate { SelectWorkspaceTab("Client Files"); };
                color = Color.FromArgb(181, 118, 35);
            }
            else if ((!HasMediaFile("BeforeVideoPath") || !HasMediaFile("AfterVideoPath")) && !IsWorkflowStageSkipped("Record"))
            {
                bool beforeMissing = !HasMediaFile("BeforeVideoPath");
                string viewName = beforeMissing ? "Before" : "After";
                message = "Next best step: record or save the " + viewName + " video into this client's folder.";
                actionText = "Record / Analyze";
                action = SaveAndSelectVideos;
                folderActionText = viewName + " Folder";
                folderAction = delegate { OpenClientFolder(GetSessionVideoViewFolderPath(viewName), viewName + " videos"); };
                color = Color.FromArgb(181, 118, 35);
            }
            else if (!HasAnalysisCaptureEvidence() && !HasSavedSessionEvidence() && !IsWorkflowStageSkipped("Record"))
            {
                message = "Next best step: review the saved videos in Video Studio, then save the best images/videos as Before, After, or Dual evidence.";
                actionText = "Review Evidence";
                action = PrepareAndSelectVideoAnalysis;
                folderActionText = "Captures";
                folderAction = OpenAnalysisCapturesFolder;
                color = Color.FromArgb(181, 118, 35);
            }
            else if (!HasTrackingWorkflowEvidence() && !IsWorkflowStageSkipped("Track"))
            {
                message = "Next best step: track the rider, review a short clip or pedal cycle, and approve the useful joint points.";
                actionText = "Rider Tracking";
                action = delegate { SelectWorkspaceTab("Body Angles"); };
                folderActionText = "Captures";
                folderAction = OpenAnalysisCapturesFolder;
                color = Color.FromArgb(181, 118, 35);
            }
            else if (!HasCompleteMeasurementWorkflow() && !IsWorkflowStageSkipped("Measure"))
            {
                message = "Next best step: complete the bike metrics and rider body measurements, then run the calibration accuracy test when needed.";
                actionText = "Measurements";
                action = delegate { SelectWorkspaceTab("Guided Measurements"); };
                folderActionText = "Session File";
                folderAction = delegate { OpenClientFolder(GetSessionRecordFolderPath(), "Session record"); };
                color = Color.FromArgb(181, 118, 35);
            }
            else if (!HasFitterApprovalContent() && !IsWorkflowStageSkipped("Approve"))
            {
                message = "Next best step: review measurements and evidence, then approve or edit the fit recommendations.";
                actionText = "Fitter Approval";
                action = delegate { SelectWorkspaceTab("Review & Deliver"); };
                folderActionText = "Image Folder";
                folderAction = delegate { OpenClientFolder(GetSessionReportImagesFolderPath(), "Report images"); };
                color = Color.FromArgb(181, 118, 35);
            }
            else if (!HasGeneratedClientReport() && !IsWorkflowStageSkipped("Report"))
            {
                message = "Next best step: preview the approved client story and generate the report.";
                actionText = "Preview Report";
                action = delegate { PreviewReport_Click(this, EventArgs.Empty); };
                folderActionText = "Reports";
                folderAction = delegate { OpenClientFolder(GetSessionReportsFolderPath(), "Reports"); };
                color = Color.FromArgb(60, 145, 76);
            }
            else if (!HasFollowUpPlan() && !IsWorkflowStageSkipped("Follow-up"))
            {
                message = "Next best step: add the rider's adaptation plan or schedule a follow-up check-in.";
                actionText = "Add Follow-up";
                action = AddClientFollowUp;
                folderActionText = "Reports";
                folderAction = delegate { OpenClientFolder(GetSessionReportsFolderPath(), "Reports"); };
                color = Color.FromArgb(181, 118, 35);
            }
            else
            {
                message = "Fit workflow complete: intake, recording, tracking, measurements, fitter approval, report, and follow-up are ready.";
                actionText = "Open Dashboard";
                action = delegate { SelectWorkspaceTab(FitDayHomeTabName); };
                folderActionText = "Reports";
                folderAction = delegate { OpenClientFolder(GetSessionReportsFolderPath(), "Reports"); };
                color = Color.FromArgb(60, 145, 76);
            }

            nextRecommendedStep.Text = message;
            nextRecommendedStep.ForeColor = color;
            nextRecommendedStepAction.Text = actionText;
            nextRecommendedStepAction.Enabled = action != null;
            nextRecommendedStepActionHandler = action;
            fitDayPrimaryAction.Text = actionText.ToUpperInvariant();
            fitDayPrimaryAction.Enabled = action != null;
            nextRecommendedFolderAction.Text = folderActionText;
            nextRecommendedFolderAction.Enabled = folderAction != null;
            nextRecommendedFolderActionHandler = folderAction;
            RaiseFitDayHeaderChanged();
        }

        private void RunNextBestFitDayStep()
        {
            UpdateNextRecommendedStep();
            string stage = GetNextIncompleteWorkflowStage();
            SaveAssistedWorkflowRecoveryPoint(stage);
            if (nextRecommendedStepActionHandler != null)
                nextRecommendedStepActionHandler();

            if (HasActiveFitSession())
                SaveAssistedWorkflowRecoveryPoint(stage);

            UpdateWorkflowChecklist();
            UpdateFitCommandCenterStatus();
        }

        private bool HasClientFolder()
        {
            return client != null &&
                !string.IsNullOrWhiteSpace(client.FolderPath) &&
                Directory.Exists(client.FolderPath);
        }

        private bool HasFitGoals()
        {
            return !string.IsNullOrWhiteSpace(txtTitle.Text) &&
                !string.IsNullOrWhiteSpace(txtGoals.Text);
        }

        private bool HasMediaFile(string key)
        {
            if (!mediaBoxes.ContainsKey(key))
                return false;

            string path = mediaBoxes[key].Text;
            return !string.IsNullOrWhiteSpace(path) && File.Exists(path);
        }

        private bool HasReportImage()
        {
            return HasImageFile("SideBySideReportImagePath") ||
                HasImageFile("BeforeReportImagePath") ||
                HasImageFile("AfterReportImagePath") ||
                HasImageFile("MeasurementReferenceImagePath");
        }

        private bool HasAnalysisCaptureEvidence()
        {
            return CountAnalysisCaptureEvidenceFiles() > 0;
        }

        private int CountAnalysisCaptureEvidenceFiles()
        {
            if (currentSession == null)
                return 0;

            string folderPath = GetSessionAnalysisCapturesFolderPath();
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                return 0;

            if (string.Equals(cachedEvidenceFolder, folderPath, StringComparison.OrdinalIgnoreCase) &&
                DateTime.UtcNow - cachedEvidenceUtc < TimeSpan.FromSeconds(3))
                return cachedEvidenceCount;

            try
            {
                cachedEvidenceCount = Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories).Length;
                cachedEvidenceFolder = folderPath;
                cachedEvidenceUtc = DateTime.UtcNow;
                return cachedEvidenceCount;
            }
            catch
            {
                return 0;
            }
        }

        private void RefreshAnalysisCapturesStatus()
        {
            if (analysisCapturesStatus == null)
                return;

            int count = CountAnalysisCaptureEvidenceFiles();
            if (count > 0)
            {
                analysisCapturesStatus.Text = "Evidence status: " + count + " saved file" + (count == 1 ? "" : "s") + " found. Active folder: " + GetSessionAnalysisCapturesFolderPath();
                analysisCapturesStatus.ForeColor = Color.FromArgb(60, 145, 76);
            }
            else
            {
                analysisCapturesStatus.Text = "Evidence status: no saved files found yet. Save screenshots, exported frames, or clips here: " + GetSessionAnalysisCapturesFolderPath();
                analysisCapturesStatus.ForeColor = Color.FromArgb(170, 104, 36);
            }
        }

        private bool HasImageFile(string key)
        {
            if (!imageBoxes.ContainsKey(key))
                return false;

            string path = imageBoxes[key].Text;
            return !string.IsNullOrWhiteSpace(path) && File.Exists(path);
        }

        private bool HasCoreBikeMetrics()
        {
            return HasMeasurement("SaddleHeightAfter") &&
                HasMeasurement("SaddleSetbackAfter") &&
                HasMeasurement("SaddleTipToGripReachAfter") &&
                HasMeasurement("HandlebarXAfter") &&
                HasMeasurement("HandlebarYAfter");
        }

        private bool HasMeasurement(string key)
        {
            return measurementBoxes.ContainsKey(key) && !string.IsNullOrWhiteSpace(measurementBoxes[key].Text);
        }

        private bool IsReportReady()
        {
            return HasMediaFile("BeforeVideoPath") &&
                HasMediaFile("AfterVideoPath") &&
                HasCoreBikeMetrics();
        }
    }
}
