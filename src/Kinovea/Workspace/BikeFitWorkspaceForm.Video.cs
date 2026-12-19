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
    // Video stage: media tab, camera profiles, live and dual capture, video analysis, media library, favorite frames.
    // The shared fields, constructor and layout are in BikeFitWorkspaceForm.cs.
    public partial class BikeFitWorkspaceForm
    {
        private TabPage BuildMediaTab()
        {
            TabPage page = NewTab(KinoveaVideoTabName);
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.Padding = new Padding(24, 22, 24, 18);
            table.ColumnCount = 6;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86));

            Label analysisHint = new Label();
            analysisHint.Text = "Use Video Studio to record Before/After clips into the active client session, analyze the latest videos, then save images or dual evidence for the report.";
            analysisHint.Dock = DockStyle.Fill;
            analysisHint.ForeColor = Color.FromArgb(92, 104, 98);
            int analysisHintRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            table.Controls.Add(analysisHint, 1, analysisHintRow);
            table.SetColumnSpan(analysisHint, 5);

            Control commandCenter = BuildVideoWorkspaceCommandCenter();
            int commandCenterRow = table.RowCount++;
            // Row must cover the card's rows and padding plus its 10px bottom margin, or the card's
            // bottom border cuts through the last row of buttons.
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 252));
            table.Controls.Add(commandCenter, 1, commandCenterRow);
            table.SetColumnSpan(commandCenter, 5);

            AddMediaRow(table, "Before", "BeforeVideoPath");
            AddMediaRow(table, "After", "AfterVideoPath");

            AddSavedEvidenceReview(table);

            Control fitDayPath = BuildFitDayPathGuide();
            int fitDayPathRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            table.Controls.Add(fitDayPath, 1, fitDayPathRow);
            table.SetColumnSpan(fitDayPath, 5);

            recordingFoldersGuide.Text = GetRecordingFolderGuideText();
            recordingFoldersGuide.Dock = DockStyle.Fill;
            recordingFoldersGuide.ForeColor = Color.FromArgb(74, 87, 81);
            recordingFoldersGuide.Padding = new Padding(0, 4, 0, 0);
            int recordingFoldersRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            table.Controls.Add(recordingFoldersGuide, 1, recordingFoldersRow);
            table.SetColumnSpan(recordingFoldersGuide, 5);

            Control folderShortcuts = BuildSessionFolderShortcuts();
            int folderShortcutsRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            table.Controls.Add(folderShortcuts, 1, folderShortcutsRow);
            table.SetColumnSpan(folderShortcuts, 5);

            FlowLayoutPanel comparisons = new FlowLayoutPanel();
            comparisons.Dock = DockStyle.Fill;
            comparisons.FlowDirection = FlowDirection.LeftToRight;
            comparisons.WrapContents = true;
            comparisons.Padding = new Padding(0, 18, 0, 0);

            Button synchronize = CreateButton("Sync + Compare Two Cameras", false);
            synchronize.Size = new Size(235, 38);
            synchronize.Click += ShowDualCameraSynchronization;
            comparisons.Controls.Add(synchronize);

            Button savedMedia = CreateButton("Open Saved Media", false);
            savedMedia.Size = new Size(170, 38);
            savedMedia.Click += delegate { OpenSessionMediaLibrary(); };
            comparisons.Controls.Add(savedMedia);

            int comparisonRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            table.Controls.Add(comparisons, 1, comparisonRow);
            table.SetColumnSpan(comparisons, 5);

            Control cameraProfiles = BuildCameraProfilePanel();
            int cameraProfilesRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 350));
            table.Controls.Add(cameraProfiles, 1, cameraProfilesRow);
            table.SetColumnSpan(cameraProfiles, 5);

            Label toolsTitle = new Label();
            toolsTitle.Text = "Cassette Motion Pro analysis + saved evidence";
            toolsTitle.Dock = DockStyle.Fill;
            toolsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            toolsTitle.ForeColor = Color.FromArgb(24, 31, 29);
            int toolsTitleRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            table.Controls.Add(toolsTitle, 1, toolsTitleRow);
            table.SetColumnSpan(toolsTitle, 4);

            FlowLayoutPanel analysisActions = new FlowLayoutPanel();
            analysisActions.Dock = DockStyle.Fill;
            analysisActions.FlowDirection = FlowDirection.LeftToRight;
            analysisActions.WrapContents = true;
            analysisActions.Padding = new Padding(0, 6, 0, 0);

            Button prepare = CreateButton("Prepare Capture Folder", true);
            prepare.Size = new Size(205, 38);
            prepare.Click += delegate { PrepareAnalysisCaptureFolder(); };

            Button captures = CreateButton("Open Captures Folder", false);
            captures.Size = new Size(180, 38);
            captures.Click += delegate { OpenAnalysisCapturesFolder(); };

            Button checkCaptures = CreateButton("Check Saved Evidence", true);
            checkCaptures.Size = new Size(190, 38);
            checkCaptures.Click += delegate { CheckSavedAnalysisEvidence(); };

            analysisActions.Controls.Add(prepare);
            analysisActions.Controls.Add(captures);
            analysisActions.Controls.Add(checkCaptures);

            int analysisActionsRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            table.Controls.Add(analysisActions, 1, analysisActionsRow);
            table.SetColumnSpan(analysisActions, 4);

            analysisCapturesStatus.Text = "Evidence status: Record Live saves raw fit clips into this active session’s Before/After video folders. Prepare Capture Folder sets this session’s Analysis Captures folder for screenshots, exports, and extra evidence.";
            analysisCapturesStatus.Dock = DockStyle.Fill;
            analysisCapturesStatus.ForeColor = Color.FromArgb(92, 104, 98);
            int statusRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            table.Controls.Add(analysisCapturesStatus, 1, statusRow);
            table.SetColumnSpan(analysisCapturesStatus, 4);

            Panel saveGuide = BuildAnalysisSaveGuide();
            int saveGuideRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 188));
            table.Controls.Add(saveGuide, 1, saveGuideRow);
            table.SetColumnSpan(saveGuide, 4);

            Label hint = new Label();
            hint.Text = "For a real fit, record as many live clips as needed. Analyze Latest Before + After pulls in the newest takes from this active client session, opens Video Studio playback, and the saved evidence plus Measurements become the report foundation.";
            hint.Dock = DockStyle.Fill;
            hint.ForeColor = Color.FromArgb(92, 104, 98);
            int hintRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            table.Controls.Add(hint, 1, hintRow);
            table.SetColumnSpan(hint, 4);

            page.AutoScroll = true;
            page.Controls.Add(table);
            RefreshVideoWorkspaceSummary();
            return page;
        }

        private Control BuildVideoWorkspaceCommandCenter()
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 0, 10);
            card.Padding = new Padding(14, 12, 14, 10);
            card.BackColor = CassetteMotionTheme.Surface;
            card.BorderStyle = BorderStyle.FixedSingle;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 3;
            layout.RowCount = 4;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

            Label heading = new Label();
            heading.Text = "Video Fit Desk";
            heading.Dock = DockStyle.Fill;
            heading.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            heading.ForeColor = CassetteMotionTheme.Ink;
            heading.TextAlign = ContentAlignment.MiddleLeft;

            videoWorkspaceStatus.Dock = DockStyle.Fill;
            videoWorkspaceStatus.AutoEllipsis = true;
            videoWorkspaceStatus.TextAlign = ContentAlignment.MiddleRight;
            videoWorkspaceStatus.Font = new Font("Segoe UI", 9F);
            videoWorkspaceStatus.ForeColor = CassetteMotionTheme.Muted;

            ConfigureVideoStatusCard(videoBeforeStatus);
            ConfigureVideoStatusCard(videoAfterStatus);
            ConfigureVideoStatusCard(videoFavoriteStatus);

            FlowLayoutPanel primary = NewVideoActionRow();
            Button recordBefore = CreateButton("Record Before", true);
            recordBefore.Size = new Size(145, 40);
            recordBefore.Click += delegate { ApplyCameraProfileAndOpenCapture("Before"); };
            Button recordAfter = CreateButton("Record After", true);
            recordAfter.Size = new Size(140, 40);
            recordAfter.Click += delegate { ApplyCameraProfileAndOpenCapture("After"); };
            Button playback = CreateButton("Play Latest Before + After", true);
            playback.Size = new Size(220, 40);
            playback.Click += delegate { UseLatestBothVideos(); };
            primary.Controls.Add(recordBefore);
            primary.Controls.Add(recordAfter);
            primary.Controls.Add(playback);

            FlowLayoutPanel favorites = NewVideoActionRow();
            Button beforeFrame = CreateButton("Choose Before Frame", false);
            beforeFrame.Size = new Size(175, 38);
            beforeFrame.Click += delegate { ReviewFavoriteFrames("Before"); };
            Button afterFrame = CreateButton("Choose After Frame", false);
            afterFrame.Size = new Size(170, 38);
            afterFrame.Click += delegate { ReviewFavoriteFrames("After"); };
            Button compare = CreateButton("Compare Favorites", false);
            compare.Size = new Size(165, 38);
            compare.Click += delegate { CompareAndApproveFavoriteFrames(); };
            favorites.Controls.Add(beforeFrame);
            favorites.Controls.Add(afterFrame);
            favorites.Controls.Add(compare);

            layout.Controls.Add(heading, 0, 0);
            layout.SetColumnSpan(heading, 1);
            layout.Controls.Add(videoWorkspaceStatus, 1, 0);
            layout.SetColumnSpan(videoWorkspaceStatus, 2);
            layout.Controls.Add(videoBeforeStatus, 0, 1);
            layout.Controls.Add(videoAfterStatus, 1, 1);
            layout.Controls.Add(videoFavoriteStatus, 2, 1);
            layout.Controls.Add(primary, 0, 2);
            layout.SetColumnSpan(primary, 3);
            layout.Controls.Add(favorites, 0, 3);
            layout.SetColumnSpan(favorites, 3);
            card.Controls.Add(layout);
            return card;
        }

        private static FlowLayoutPanel NewVideoActionRow()
        {
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.FlowDirection = FlowDirection.LeftToRight;
            row.WrapContents = false;
            // A scrollbar here would eat into the row and clip the buttons.
            row.AutoScroll = false;
            row.Padding = new Padding(0, 5, 0, 3);
            return row;
        }

        private static void ConfigureVideoStatusCard(Label label)
        {
            label.Dock = DockStyle.Fill;
            label.Margin = new Padding(0, 2, 8, 4);
            label.Padding = new Padding(10, 7, 10, 6);
            label.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.AutoEllipsis = true;
            label.BackColor = CassetteMotionTheme.SurfaceSoft;
            label.ForeColor = CassetteMotionTheme.Muted;
        }

        private void ShowDualCameraSynchronization(object sender, EventArgs e)
        {
            if (!RequireActiveFitSessionBeforeKinovea("Dual-Camera Synchronization"))
                return;

            using (DualCameraSynchronizationForm form = new DualCameraSynchronizationForm(
                GetSessionVideosFolderPath(),
                currentSession.DualCameraLeftVideoPath,
                currentSession.DualCameraRightVideoPath,
                currentSession.DualCameraLeftRole,
                currentSession.DualCameraRightRole,
                currentSession.DualCameraEventOneLeftMs,
                currentSession.DualCameraEventOneRightMs,
                currentSession.DualCameraEventTwoLeftMs,
                currentSession.DualCameraEventTwoRightMs))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                currentSession.DualCameraLeftVideoPath = form.LeftVideoPath;
                currentSession.DualCameraRightVideoPath = form.RightVideoPath;
                currentSession.DualCameraLeftRole = form.LeftCameraRole;
                currentSession.DualCameraRightRole = form.RightCameraRole;
                currentSession.DualCameraEventOneLeftMs = form.EventOneLeftMs;
                currentSession.DualCameraEventOneRightMs = form.EventOneRightMs;
                currentSession.DualCameraEventTwoLeftMs = form.EventTwoLeftMs;
                currentSession.DualCameraEventTwoRightMs = form.EventTwoRightMs;
                currentSession.DualCameraSynchronizationSummary = form.SynchronizationSummary;
                SaveCurrentSession();
                UpdateSaveHint("Dual-camera synchronization saved. " + form.SynchronizationSummary);

                if (form.OpenComparisonRequested)
                    OpenDualCameraComparison(form.LeftVideoPath, form.RightVideoPath);
            }
        }

        private void OpenDualCameraComparison(string first, string second)
        {
            if (!ValidateVideo(first) || !ValidateVideo(second))
                return;
            PrepareAnalysisCaptureFolder();
            SetFitCommandCenterMode("Synchronized dual-camera comparison");
            Close();
            if (openVideoPair != null)
                openVideoPair(first, second);
            else if (openVideo != null)
            {
                openVideo(first);
                openVideo(second);
            }
        }

        private Control BuildCameraProfilePanel()
        {
            GroupBox group = new GroupBox();
            group.Text = "Reusable dual-camera setup";
            group.Dock = DockStyle.Fill;
            group.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            group.ForeColor = Color.FromArgb(37, 48, 43);
            group.Padding = new Padding(12, 10, 12, 10);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 4;
            layout.RowCount = 8;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int index = 0; index < 7; index++)
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            cmbCameraProfile.Dock = DockStyle.Fill;
            cmbCameraProfile.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCameraProfile.SelectedIndexChanged += delegate { LoadSelectedCameraProfile(); };
            layout.Controls.Add(CreateFieldLabel("Profile"), 0, 0);
            layout.Controls.Add(cmbCameraProfile, 1, 0);
            layout.SetColumnSpan(cmbCameraProfile, 3);

            AddCameraProfileField(layout, "Left screen", txtCameraLeftRole, 0, 1);
            AddCameraProfileField(layout, "Right screen", txtCameraRightRole, 2, 1);
            AddCameraProfileField(layout, "Left camera", txtCameraLeftDevice, 0, 2);
            AddCameraProfileField(layout, "Right camera", txtCameraRightDevice, 2, 2);
            AddCameraProfileField(layout, "Resolution", txtCameraResolution, 0, 3);
            AddCameraProfileField(layout, "Frame rate", txtCameraFrameRate, 2, 3);
            AddCameraProfileField(layout, "Exposure / gain", txtCameraExposure, 0, 4);
            AddCameraProfileField(layout, "Shutter", txtCameraShutterSpeed, 2, 4);
            AddCameraProfileField(layout, "Camera interface", txtCameraDriverInterface, 0, 5);
            AddCameraProfileField(layout, "Lens calibration", txtCameraLensCalibration, 2, 5);
            AddCameraProfileField(layout, "Setup notes", txtCameraNotes, 0, 6);
            layout.SetColumnSpan(txtCameraNotes, 3);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.WrapContents = false;
            Button openBefore = CreateButton("Record Before", true);
            openBefore.Size = new Size(130, 36);
            openBefore.Click += delegate { ApplyCameraProfileAndOpenCapture("Before"); };
            Button openAfter = CreateButton("Record After", true);
            openAfter.Size = new Size(125, 36);
            openAfter.Click += delegate { ApplyCameraProfileAndOpenCapture("After"); };
            Button save = CreateButton("Save as Custom", false);
            save.Size = new Size(145, 36);
            save.Click += delegate { SaveCameraProfile(); };
            Button delete = CreateButton("Delete Custom", false);
            delete.Size = new Size(135, 36);
            delete.Click += delegate { DeleteCameraProfile(); };
            Button check = CreateButton("Run Camera Check", true);
            check.Size = new Size(155, 36);
            check.Click += delegate { RunProfessionalCameraCheck(); };
            cameraProfileStatus.AutoSize = false;
            cameraProfileStatus.Size = new Size(430, 38);
            cameraProfileStatus.Padding = new Padding(8, 8, 0, 0);
            cameraProfileStatus.ForeColor = Color.FromArgb(74, 87, 81);
            actions.Controls.Add(openBefore);
            actions.Controls.Add(openAfter);
            actions.Controls.Add(save);
            actions.Controls.Add(delete);
            actions.Controls.Add(check);
            actions.Controls.Add(cameraProfileStatus);
            layout.Controls.Add(actions, 0, 7);
            layout.SetColumnSpan(actions, 4);
            group.Controls.Add(layout);
            RefreshCameraProfiles(null);
            return group;
        }

        private static Label CreateFieldLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            return label;
        }

        private static void AddCameraProfileField(TableLayoutPanel layout, string label, TextBox box, int column, int row)
        {
            box.Dock = DockStyle.Fill;
            layout.Controls.Add(CreateFieldLabel(label), column, row);
            layout.Controls.Add(box, column + 1, row);
        }

        private void RefreshCameraProfiles(string selectName)
        {
            string name = selectName;
            if (string.IsNullOrWhiteSpace(name) && currentSession != null)
                name = currentSession.CameraSetupProfileName;
            cmbCameraProfile.BeginUpdate();
            cmbCameraProfile.Items.Clear();
            foreach (CameraSetupProfile profile in cameraProfileRepository.LoadAll())
                cmbCameraProfile.Items.Add(profile);
            cmbCameraProfile.EndUpdate();
            int selectedIndex = 0;
            for (int index = 0; index < cmbCameraProfile.Items.Count; index++)
            {
                CameraSetupProfile profile = cmbCameraProfile.Items[index] as CameraSetupProfile;
                if (profile != null && string.Equals(profile.Name, name, StringComparison.OrdinalIgnoreCase))
                    selectedIndex = index;
            }
            cmbCameraProfile.SelectedIndex = cmbCameraProfile.Items.Count == 0 ? -1 : selectedIndex;
        }

        private void LoadSelectedCameraProfile()
        {
            CameraSetupProfile profile = cmbCameraProfile.SelectedItem as CameraSetupProfile;
            if (profile == null)
                return;
            txtCameraLeftRole.Text = profile.LeftRole ?? string.Empty;
            txtCameraRightRole.Text = profile.RightRole ?? string.Empty;
            txtCameraLeftDevice.Text = profile.LeftCamera ?? string.Empty;
            txtCameraRightDevice.Text = profile.RightCamera ?? string.Empty;
            txtCameraResolution.Text = profile.Resolution ?? string.Empty;
            txtCameraFrameRate.Text = profile.FrameRate ?? string.Empty;
            txtCameraExposure.Text = profile.Exposure ?? string.Empty;
            txtCameraShutterSpeed.Text = profile.ShutterSpeed ?? string.Empty;
            txtCameraDriverInterface.Text = profile.DriverInterface ?? string.Empty;
            txtCameraLensCalibration.Text = profile.LensCalibration ?? string.Empty;
            txtCameraNotes.Text = profile.Notes ?? string.Empty;
            cameraProfileStatus.Text = (profile.IsBuiltIn ? "Built-in" : "Custom") + " · Settings guide the setup; choose the physical device in Video Studio capture controls.";
        }

        private void ApplyCameraProfileAndOpenCapture(string phase)
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Open or create a fit session first, then apply a camera profile.", "Camera Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            CameraSetupProfile profile = cmbCameraProfile.SelectedItem as CameraSetupProfile;
            if (profile == null)
            {
                MessageBox.Show(this, "Choose a camera setup profile first. The built-in Side + Front profile is a good starting point.", "Camera Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            currentSession.CameraSetupProfileName = profile.Name;
            currentSession.CameraSetupLeftRole = txtCameraLeftRole.Text.Trim();
            currentSession.CameraSetupRightRole = txtCameraRightRole.Text.Trim();
            SaveCurrentSession();
            OpenProfileDualLiveCapture(phase);
        }

        private void OpenProfileDualLiveCapture(string phase)
        {
            if (openProfileDualLiveCaptureFolders == null)
            {
                OpenDualLiveCapture();
                return;
            }
            try
            {
                string destination = GetSessionVideoViewFolderPath(phase);
                Directory.CreateDirectory(destination);
                WriteCaptureFolderHint(destination, phase);
                WriteCameraProfileHint(destination);
                string leftRole = string.IsNullOrWhiteSpace(currentSession.CameraSetupLeftRole) ? "Camera 1" : currentSession.CameraSetupLeftRole;
                string rightRole = string.IsNullOrWhiteSpace(currentSession.CameraSetupRightRole) ? "Camera 2" : currentSession.CameraSetupRightRole;
                SetFitCommandCenterMode("Record Live: " + phase + " · " + currentSession.CameraSetupProfileName);
                UpdateSaveHint("Dual-camera " + phase + " capture opened. Both screens save into this client's " + phase + " folder with separate camera-role filenames.");
                Close();
                openProfileDualLiveCaptureFolders(destination, destination, phase + "-" + leftRole, phase + "-" + rightRole);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The camera profile could not be opened.\n\n" + exception.Message, "Camera Setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveCameraProfile()
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Name this reusable dual-camera setup.", "Save Camera Profile", "My Camera Setup").Trim();
            if (string.IsNullOrWhiteSpace(name))
                return;
            CameraSetupProfile profile = new CameraSetupProfile();
            profile.Name = name;
            profile.LeftRole = txtCameraLeftRole.Text.Trim();
            profile.RightRole = txtCameraRightRole.Text.Trim();
            profile.LeftCamera = txtCameraLeftDevice.Text.Trim();
            profile.RightCamera = txtCameraRightDevice.Text.Trim();
            profile.Resolution = txtCameraResolution.Text.Trim();
            profile.FrameRate = txtCameraFrameRate.Text.Trim();
            profile.Exposure = txtCameraExposure.Text.Trim();
            profile.ShutterSpeed = txtCameraShutterSpeed.Text.Trim();
            profile.DriverInterface = txtCameraDriverInterface.Text.Trim();
            profile.LensCalibration = txtCameraLensCalibration.Text.Trim();
            profile.Notes = txtCameraNotes.Text.Trim();
            cameraProfileRepository.Save(profile);
            RefreshCameraProfiles(name);
            UpdateSaveHint("Camera setup saved for use with any client: " + name + ".");
        }

        private void DeleteCameraProfile()
        {
            CameraSetupProfile profile = cmbCameraProfile.SelectedItem as CameraSetupProfile;
            if (profile == null)
                return;
            if (profile.IsBuiltIn)
            {
                MessageBox.Show(this, "Built-in camera profiles cannot be deleted. Save a customized copy instead.", "Camera Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(this, "Delete the custom camera profile \"" + profile.Name + "\"?", "Camera Setup", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            cameraProfileRepository.Delete(profile);
            RefreshCameraProfiles(null);
            UpdateSaveHint("Custom camera profile deleted.");
        }

        private void RunProfessionalCameraCheck()
        {
            List<string> ready = new List<string>();
            List<string> review = new List<string>();
            string resolution = txtCameraResolution.Text.Trim();
            string frameRate = txtCameraFrameRate.Text.Trim();
            string exposure = txtCameraExposure.Text.Trim();
            string shutter = txtCameraShutterSpeed.Text.Trim();
            string cameraInterface = txtCameraDriverInterface.Text.Trim();
            string calibration = txtCameraLensCalibration.Text.Trim();

            if (resolution.IndexOf("1920", StringComparison.OrdinalIgnoreCase) >= 0 && resolution.IndexOf("1080", StringComparison.OrdinalIgnoreCase) >= 0)
                ready.Add("Resolution target is 1920 × 1080.");
            else
                review.Add("Set and verify a dependable resolution such as 1920 × 1080.");

            int framesPerSecond;
            if (TryReadFirstNumber(frameRate, out framesPerSecond) && framesPerSecond >= 60)
                ready.Add("Frame-rate target is at least 60 FPS.");
            else
                review.Add("Set the capture format to 60 FPS or faster and verify the recorded file reports that rate.");

            if (ContainsAny(exposure, "manual", "locked", "fixed"))
                ready.Add("Exposure is marked manual or locked.");
            else
                review.Add("Lock exposure/gain so brightness does not change while the rider pedals.");

            if (!string.IsNullOrWhiteSpace(shutter))
                ready.Add("Shutter target is recorded: " + shutter + ".");
            else
                review.Add("Record a shutter target; start near 1/500 s for pedaling and adjust for available light.");

            if (cameraInterface.IndexOf("DirectShow", StringComparison.OrdinalIgnoreCase) >= 0)
                ready.Add("Profile uses the DirectShow camera path.");
            else
                review.Add("Confirm that the camera exposes a DirectShow/UVC device to Video Studio.");

            if (ContainsAny(calibration, "verified", "complete", "passed", "checkerboard"))
                ready.Add("Lens calibration is recorded.");
            else
                review.Add("Run a checkerboard/straight-line lens check at the real camera distance before measuring.");

            string message = "PROFILE CHECK\n\n" +
                (ready.Count == 0 ? "No profile checks are ready." : "Ready:\n• " + string.Join("\n• ", ready.ToArray())) +
                "\n\n" +
                (review.Count == 0 ? "No profile warnings." : "Needs review:\n• " + string.Join("\n• ", review.ToArray())) +
                "\n\nPHYSICAL CAMERA TEST\n" +
                "1. Select the camera in the Video Studio capture screen.\n" +
                "2. Confirm 1920 × 1080 at 60 FPS in camera properties.\n" +
                "3. Record 10 seconds of pedaling and verify the saved file.\n" +
                "4. Check for dropped frames, blur, exposure changes, and curved straight lines.\n" +
                "5. For IDS, install IDS peak with its DirectShow component before opening Cassette Motion Pro.\n" +
                "6. For a USB 3 global shutter camera (for example ELP AR0234): use a blue USB 3 port on the computer itself, choose an MJPG 1920 × 1080 media type at 60 or 90 fps, and turn auto exposure off with a short exposure (about 1 ms). Choppy, black or frozen video almost always means a raw (YUY2) mode or a USB 2 port.\n\n" +
                "This check validates the saved setup, not whether disconnected hardware is functioning.";

            cameraProfileStatus.Text = review.Count == 0 ? "Profile ready · Complete the physical 10-second camera test." : review.Count + " profile item(s) need review.";
            MessageBox.Show(this, message, "Professional Camera Check", MessageBoxButtons.OK, review.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private static bool ContainsAny(string value, params string[] terms)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;
            foreach (string term in terms)
            {
                if (value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private static bool TryReadFirstNumber(string value, out int number)
        {
            number = 0;
            if (string.IsNullOrWhiteSpace(value))
                return false;
            string digits = string.Empty;
            foreach (char character in value)
            {
                if (char.IsDigit(character))
                    digits += character;
                else if (digits.Length > 0)
                    break;
            }
            return int.TryParse(digits, out number);
        }

        private TabPage BuildVideoAnalysisTab()
        {
            TabPage page = NewTab(KinoveaVideoTabName);
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.Padding = new Padding(24, 24, 24, 18);
            table.ColumnCount = 1;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Label title = new Label();
            title.Text = "Measure in Cassette Motion Pro Video Studio";
            title.Dock = DockStyle.Fill;
            title.Font = new Font(Font.FontFamily, 16, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(26, 30, 34);
            int titleRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            table.Controls.Add(title, 0, titleRow);

            Label explanation = new Label();
            explanation.Text = "Use these buttons to open the selected fit video in Cassette Motion Pro’s main video player. This is where you should do the actual measuring with the hand tool, drawing tools, distance and angle tools, timeline, playback buttons, side-by-side view, and joint controls.";
            explanation.Dock = DockStyle.Fill;
            explanation.ForeColor = Color.FromArgb(92, 104, 98);
            int explanationRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            table.Controls.Add(explanation, 0, explanationRow);

            Label keyboardHint = new Label();
            keyboardHint.Text = "FIT-DAY KEYS (while this workspace is open): Ctrl+Shift+R Record Live · Ctrl+Shift+P open latest playback · Ctrl+Shift+F favorite frames · Ctrl+Shift+E prepare evidence saving. In Video Studio, use Save Image / Save Video; choose Before, After, or Dual with Alt+B / Alt+A / Alt+D.";
            keyboardHint.Dock = DockStyle.Fill;
            keyboardHint.ForeColor = Color.FromArgb(54, 83, 37);
            keyboardHint.BackColor = Color.FromArgb(240, 250, 223);
            keyboardHint.Padding = new Padding(10, 7, 10, 4);
            int keyboardRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            table.Controls.Add(keyboardHint, 0, keyboardRow);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = true;
            actions.Padding = new Padding(0, 12, 0, 0);

            Button before = CreateButton("Analyze Before Video", false);
            before.Size = new Size(190, 48);
            before.Click += delegate { OpenSingle("BeforeVideoPath"); };

            Button after = CreateButton("Analyze After Video", true);
            after.Size = new Size(190, 48);
            after.Click += delegate { OpenSingle("AfterVideoPath"); };

            Button pair = CreateButton("Analyze Latest Before + After", false);
            pair.Size = new Size(285, 48);
            pair.Click += delegate { UseLatestBothVideos(); };

            Button prepare = CreateButton("Prepare Capture Folder", true);
            prepare.Size = new Size(215, 48);
            prepare.Click += delegate { PrepareAnalysisCaptureFolder(); };

            Button captures = CreateButton("Open Captures Folder", false);
            captures.Size = new Size(190, 48);
            captures.Click += delegate { OpenAnalysisCapturesFolder(); };

            Button checkCaptures = CreateButton("Check Saved Evidence", true);
            checkCaptures.Size = new Size(205, 48);
            checkCaptures.Click += delegate { CheckSavedAnalysisEvidence(); };

            Button favoriteFrames = CreateButton("Review Favorite Frames", true);
            favoriteFrames.Size = new Size(215, 48);
            favoriteFrames.Click += delegate { ReviewFavoriteFrames(); };

            Button compareFrames = CreateButton("Compare + Approve Frames", false);
            compareFrames.Size = new Size(225, 48);
            compareFrames.Click += delegate { CompareAndApproveFavoriteFrames(); };

            Button mediaLibrary = CreateButton("Session Media Library", true);
            mediaLibrary.Size = new Size(200, 48);
            mediaLibrary.Click += delegate { OpenSessionMediaLibrary(); };

            actions.Controls.Add(before);
            actions.Controls.Add(after);
            actions.Controls.Add(pair);
            actions.Controls.Add(prepare);
            actions.Controls.Add(captures);
            actions.Controls.Add(checkCaptures);
            actions.Controls.Add(favoriteFrames);
            actions.Controls.Add(compareFrames);
            actions.Controls.Add(mediaLibrary);

            int actionRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            table.Controls.Add(actions, 0, actionRow);

            analysisCapturesStatus.Text = "Evidence status: click Prepare Capture Folder or Analyze to set this session as the active Video Studio capture destination.";
            analysisCapturesStatus.Dock = DockStyle.Fill;
            analysisCapturesStatus.ForeColor = Color.FromArgb(92, 104, 98);
            int statusRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            table.Controls.Add(analysisCapturesStatus, 0, statusRow);

            Label reminder = new Label();
            reminder.Text = "Recommended order: prepare the capture folder, open Before/After analysis, measure in Video Studio first, save useful photos or video evidence into Analysis Captures, then return here to enter Bike Metrics and choose report images.";
            reminder.Dock = DockStyle.Fill;
            reminder.ForeColor = Color.FromArgb(92, 104, 98);
            int reminderRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            table.Controls.Add(reminder, 0, reminderRow);

            Label folderHint = new Label();
            folderHint.Text = "Active capture destination: Client folder → Analysis Captures → active session. Use Open Captures Folder if you want to confirm it before or after measuring.";
            folderHint.Dock = DockStyle.Fill;
            folderHint.ForeColor = Color.FromArgb(92, 104, 98);
            int folderHintRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            table.Controls.Add(folderHint, 0, folderHintRow);

            Panel saveGuide = BuildAnalysisSaveGuide();
            int saveGuideRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 188));
            table.Controls.Add(saveGuide, 0, saveGuideRow);

            page.AutoScroll = true;
            page.Controls.Add(table);
            return page;
        }

        private Panel BuildAnalysisSaveGuide()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Color.White;
            panel.Padding = new Padding(16, 12, 16, 12);

            TableLayoutPanel guide = new TableLayoutPanel();
            guide.Dock = DockStyle.Fill;
            guide.ColumnCount = 3;
            guide.RowCount = 0;
            guide.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            guide.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            guide.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));

            Label title = new Label();
            title.Text = "After measuring: what goes where";
            title.Dock = DockStyle.Fill;
            title.Font = new Font(Font.FontFamily, 11, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 31, 29);
            int headerRow = guide.RowCount++;
            guide.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            guide.Controls.Add(title, 0, headerRow);
            guide.SetColumnSpan(title, 3);

            AddSaveGuideRow(guide, "Evidence", "Screenshots, exported frames, clips, and reference media saved from Video Studio.", "Analysis Captures");
            AddSaveGuideRow(guide, "Final numbers", "Saddle height, setback, reach, handlebar X/Y, and body-angle values after you measure.", "Bike Metrics");
            AddSaveGuideRow(guide, "Report visuals", "The images you actually want shown in the client report.", "Report Images");
            AddSaveGuideRow(guide, "Client files", "Reports, packages, zips, notes, videos, and photos organized by this fit session.", "Client Files");

            panel.Controls.Add(guide);
            return panel;
        }

        private void AddSaveGuideRow(TableLayoutPanel table, string item, string description, string destination)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

            Label itemLabel = FieldLabel(item);
            itemLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            itemLabel.TextAlign = ContentAlignment.MiddleLeft;

            Label descriptionLabel = FieldLabel(description);
            descriptionLabel.ForeColor = Color.FromArgb(92, 104, 98);
            descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            Label destinationLabel = FieldLabel(destination);
            destinationLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            destinationLabel.ForeColor = Color.FromArgb(60, 145, 76);
            destinationLabel.TextAlign = ContentAlignment.MiddleLeft;

            table.Controls.Add(itemLabel, 0, row);
            table.Controls.Add(descriptionLabel, 1, row);
            table.Controls.Add(destinationLabel, 2, row);
        }

        private void BrowseVideo(string key)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                string viewName = GetVideoViewName(key);
                dialog.Title = "Import " + viewName.ToLowerInvariant() + " video";
                dialog.Filter = "Video files|*.mp4;*.mov;*.avi;*.mkv;*.m4v;*.mpg;*.mpeg;*.wmv|All files|*.*";
                dialog.RestoreDirectory = true;
                string sessionViewFolder = GetSessionVideoViewFolderPath(viewName);
                if (Directory.Exists(sessionViewFolder))
                    dialog.InitialDirectory = sessionViewFolder;
                else if (Directory.Exists(client.VideosPath))
                    dialog.InitialDirectory = client.VideosPath;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        Cursor previousCursor = Cursor.Current;
                        Cursor.Current = Cursors.WaitCursor;
                        try
                        {
                            SaveCurrentSession();
                            SetMedia(key, ImportVideo(dialog.FileName, viewName));
                            SaveCurrentSession();
                            UpdateSaveHint(viewName + " video copied into this active fit session: " + FormatLatestVideoSelection(mediaBoxes[key].Text));
                        }
                        finally
                        {
                            Cursor.Current = previousCursor;
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(this, "The video could not be imported into the client folder.\n\n" + exception.Message, "Video import", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void OpenLiveCaptureForVideo(string key)
        {
            if (!RequireActiveFitSessionBeforeKinovea("Record Live"))
                return;

            if (openDualLiveCaptureFolders != null && (key == "BeforeVideoPath" || key == "AfterVideoPath"))
            {
                OpenDualLiveCapture();
                return;
            }

            if (openLiveCaptureFolder == null)
            {
                MessageBox.Show(this, "Live capture is not available from this workspace yet.", "Live capture", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string viewName = GetVideoViewName(key);
                SaveCurrentSession();
                Directory.CreateDirectory(GetSessionVideosFolderPath());
                string destinationDirectory = GetSessionVideoViewFolderPath(viewName);
                Directory.CreateDirectory(destinationDirectory);
                WriteCaptureFolderHint(destinationDirectory, viewName);
                SetFitCommandCenterMode("Record Live: " + viewName);
                UpdateSaveHint(viewName + " live recording folder is now active for this client. Record in Video Studio, save there, then return here and click Analyze Latest Before + After.");

                Close();
                openLiveCaptureFolder(destinationDirectory);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Live capture could not be opened for this session.\n\n" + exception.Message, "Live capture", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenDualLiveCapture()
        {
            if (!RequireActiveFitSessionBeforeKinovea("Dual Live Capture"))
                return;

            if (openDualLiveCaptureFolders == null && openLiveCaptureFolder == null)
            {
                MessageBox.Show(this, "Live capture is not available from this workspace yet.", "Dual Live Capture", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveCurrentSession();
                Directory.CreateDirectory(GetSessionVideosFolderPath());

                string beforeDirectory = GetSessionVideoViewFolderPath("Before");
                string afterDirectory = GetSessionVideoViewFolderPath("After");
                Directory.CreateDirectory(beforeDirectory);
                Directory.CreateDirectory(afterDirectory);
                WriteCaptureFolderHint(beforeDirectory, "Before");
                WriteCaptureFolderHint(afterDirectory, "After");
                WriteCameraProfileHint(beforeDirectory);
                WriteCameraProfileHint(afterDirectory);
                SetFitCommandCenterMode("Record Live: Before + After");
                UpdateSaveHint("Dual live capture opened. Video Studio is pointed at this client's Before/After video folders. Record, save, then return here and click Analyze Latest Before + After.");

                Close();
                if (openDualLiveCaptureFolders != null)
                {
                    openDualLiveCaptureFolders(beforeDirectory, afterDirectory);
                }
                else
                {
                    openLiveCaptureFolder(beforeDirectory);
                    openLiveCaptureFolder(afterDirectory);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Dual live capture could not be opened for this session.\n\n" + exception.Message, "Dual Live Capture", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WriteCameraProfileHint(string directory)
        {
            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.CameraSetupProfileName))
                return;
            CameraSetupProfile selectedProfile = null;
            foreach (CameraSetupProfile profile in cameraProfileRepository.LoadAll())
            {
                if (string.Equals(profile.Name, currentSession.CameraSetupProfileName, StringComparison.OrdinalIgnoreCase))
                {
                    selectedProfile = profile;
                    break;
                }
            }
            string content = "Cassette Motion Pro camera profile: " + currentSession.CameraSetupProfileName + Environment.NewLine +
                "Left screen: " + (currentSession.CameraSetupLeftRole ?? string.Empty) + Environment.NewLine +
                "Right screen: " + (currentSession.CameraSetupRightRole ?? string.Empty) + Environment.NewLine +
                (selectedProfile == null ? string.Empty :
                    "Resolution: " + (selectedProfile.Resolution ?? string.Empty) + Environment.NewLine +
                    "Frame rate: " + (selectedProfile.FrameRate ?? string.Empty) + Environment.NewLine +
                    "Exposure / gain: " + (selectedProfile.Exposure ?? string.Empty) + Environment.NewLine +
                    "Shutter: " + (selectedProfile.ShutterSpeed ?? string.Empty) + Environment.NewLine +
                    "Camera interface: " + (selectedProfile.DriverInterface ?? string.Empty) + Environment.NewLine +
                    "Lens calibration: " + (selectedProfile.LensCalibration ?? string.Empty) + Environment.NewLine) +
                "The client Before/After destination is controlled automatically by the fit session.";
            File.WriteAllText(Path.Combine(directory, "Camera Setup.txt"), content);
        }

        private void UseLatestVideo(string key)
        {
            try
            {
                string viewName = GetVideoViewName(key);
                string latestVideoPath = PrepareVideoViewFolderAndFindLatest(viewName);
                if (string.IsNullOrEmpty(latestVideoPath))
                {
                    MessageBox.Show(this, "No saved video files were found in this session’s " + viewName + " folder yet.\n\nClick Record Live, record and save the clip, then return to this same fit session and click Use Latest.", "Use Latest Video", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SetMedia(key, latestVideoPath);
                SaveCurrentSession();
                SetFitCommandCenterMode("Use Latest: " + viewName);
                UpdateSaveHint(viewName + " video set to latest: " + FormatLatestVideoSelection(latestVideoPath));
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The newest video could not be selected for this session.\n\n" + exception.Message, "Use Latest Video", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UseLatestBothVideos()
        {
            try
            {
                string beforePath = PrepareVideoViewFolderAndFindLatest("Before");
                string afterPath = PrepareVideoViewFolderAndFindLatest("After");

                List<string> missing = new List<string>();
                if (string.IsNullOrEmpty(beforePath))
                    missing.Add("Before");
                if (string.IsNullOrEmpty(afterPath))
                    missing.Add("After");

                if (missing.Count > 0)
                {
                    MessageBox.Show(this, "No saved video files were found in the " + string.Join(" and ", missing.ToArray()) + " folder yet.\n\nUse Dual Live Capture or Record Live, record and save the clip(s), then return to this same fit session and click Analyze Latest Before + After.", "Analyze Latest Before + After", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SetMedia("BeforeVideoPath", beforePath);
                SetMedia("AfterVideoPath", afterPath);
                SaveCurrentSession();
                SetFitCommandCenterMode("Analyze Latest: Before + After");
                string beforeSummary = FormatLatestVideoSelection(beforePath);
                string afterSummary = FormatLatestVideoSelection(afterPath);
                UpdateSaveHint("Latest selected — Before: " + beforeSummary + " | After: " + afterSummary + ". Opening dual playback analysis.");
                OpenPair("BeforeVideoPath", "AfterVideoPath");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The newest Before/After videos could not be selected for this session.\n\n" + exception.Message, "Analyze Latest Before + After", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string PrepareVideoViewFolderAndFindLatest(string viewName)
        {
            SaveCurrentSession();
            Directory.CreateDirectory(GetSessionVideosFolderPath());
            string destinationDirectory = GetSessionVideoViewFolderPath(viewName);
            Directory.CreateDirectory(destinationDirectory);
            WriteCaptureFolderHint(destinationDirectory, viewName);
            return FindLatestVideoFile(destinationDirectory);
        }

        private static string FindLatestVideoFile(string folder)
        {
            string[] patterns = new string[] { "*.mp4", "*.mov", "*.avi", "*.mkv", "*.m4v", "*.mpg", "*.mpeg", "*.wmv" };
            string latestPath = null;
            DateTime latestWriteTime = DateTime.MinValue;

            foreach (string pattern in patterns)
            {
                string[] files = new string[0];
                try
                {
                    files = Directory.GetFiles(folder, pattern, SearchOption.TopDirectoryOnly);
                }
                catch
                {
                    continue;
                }

                foreach (string file in files)
                {
                    DateTime writeTime = File.GetLastWriteTime(file);
                    if (latestPath == null || writeTime > latestWriteTime)
                    {
                        latestPath = file;
                        latestWriteTime = writeTime;
                    }
                }
            }

            return latestPath;
        }

        private static string FormatLatestVideoSelection(string path)
        {
            if (string.IsNullOrEmpty(path))
                return "none";

            string fileName = Path.GetFileName(path);
            try
            {
                DateTime writeTime = File.GetLastWriteTime(path);
                return fileName + " (" + writeTime.ToString("MMM d, h:mm tt") + ")";
            }
            catch
            {
                return fileName;
            }
        }

        private void RefreshMediaStatus(string key)
        {
            Label status;
            if (!mediaStatusLabels.TryGetValue(key, out status))
                return;

            string path = mediaBoxes.ContainsKey(key) ? mediaBoxes[key].Text : string.Empty;
            string viewName = GetVideoViewName(key);

            if (string.IsNullOrEmpty(path))
            {
                status.Text = "No " + viewName.ToLowerInvariant() + " video selected yet.";
                return;
            }

            if (!File.Exists(path))
            {
                status.Text = viewName + " selected, but file is missing: " + Path.GetFileName(path);
                return;
            }

            status.Text = viewName + " selected: " + FormatLatestVideoSelection(path);
        }

        private void RefreshVideoWorkspaceSummary()
        {
            if (videoWorkspaceStatus == null)
                return;

            if (currentSession == null)
            {
                videoWorkspaceStatus.Text = "Open or create a fit session first";
                SetVideoStatusCard(videoBeforeStatus, "BEFORE", false, "No active session");
                SetVideoStatusCard(videoAfterStatus, "AFTER", false, "No active session");
                SetVideoStatusCard(videoFavoriteStatus, "FAVORITES", false, "No active session");
                return;
            }

            string beforeVideo = mediaBoxes.ContainsKey("BeforeVideoPath") ? mediaBoxes["BeforeVideoPath"].Text : string.Empty;
            string afterVideo = mediaBoxes.ContainsKey("AfterVideoPath") ? mediaBoxes["AfterVideoPath"].Text : string.Empty;
            string beforeFrame = imageBoxes.ContainsKey("BeforeReportImagePath") ? imageBoxes["BeforeReportImagePath"].Text : string.Empty;
            string afterFrame = imageBoxes.ContainsKey("AfterReportImagePath") ? imageBoxes["AfterReportImagePath"].Text : string.Empty;
            bool beforeReady = File.Exists(beforeVideo);
            bool afterReady = File.Exists(afterVideo);
            bool beforeFavorite = File.Exists(beforeFrame);
            bool afterFavorite = File.Exists(afterFrame);
            bool favoritesReady = beforeFavorite && afterFavorite;

            SetVideoStatusCard(videoBeforeStatus, "BEFORE", beforeReady,
                beforeReady ? Path.GetFileName(beforeVideo) : "Record or choose a clip");
            SetVideoStatusCard(videoAfterStatus, "AFTER", afterReady,
                afterReady ? Path.GetFileName(afterVideo) : "Record or choose a clip");
            string favoriteDetail = "Before " + (beforeFavorite ? "✓" : "—") + "   After " + (afterFavorite ? "✓" : "—");
            if (currentSession.FavoriteFrameComparisonApprovedUtc != DateTime.MinValue)
                favoriteDetail += "   Approved ✓";
            SetVideoStatusCard(videoFavoriteStatus, "FAVORITES", favoritesReady, favoriteDetail);

            if (!beforeReady)
                videoWorkspaceStatus.Text = "Next: record the Before clip";
            else if (!afterReady)
                videoWorkspaceStatus.Text = "Next: record the After clip";
            else if (!beforeFavorite)
                videoWorkspaceStatus.Text = "Next: choose the Before favorite frame";
            else if (!afterFavorite)
                videoWorkspaceStatus.Text = "Next: choose the After favorite frame";
            else if (currentSession.FavoriteFrameComparisonApprovedUtc == DateTime.MinValue)
                videoWorkspaceStatus.Text = "Next: compare and approve the favorite pair";
            else
                videoWorkspaceStatus.Text = "Video evidence is ready for measurements and report";
        }

        private static void SetVideoStatusCard(Label label, string title, bool ready, string detail)
        {
            label.Text = title + "  " + (ready ? "READY" : "NEEDED") + Environment.NewLine + detail;
            label.BackColor = ready ? Color.FromArgb(235, 250, 238) : Color.FromArgb(255, 248, 226);
            label.ForeColor = ready ? CassetteMotionTheme.Success : CassetteMotionTheme.Warning;
        }

        private static void WriteCaptureFolderHint(string folder, string viewName)
        {
            string hintPath = Path.Combine(folder, "README - Record Live Here.txt");
            if (File.Exists(hintPath))
                return;

            string contents =
                "Cassette Motion Pro live recording folder" + Environment.NewLine +
                Environment.NewLine +
                "This is the " + viewName + " video folder for the active fit session." + Environment.NewLine +
                "Record live capture clips here, then return to the Bike Fit Workspace and click Analyze Latest Before + After to select the newest saved videos automatically." + Environment.NewLine +
                "Keep this fit session open while saving so Cassette Motion Pro knows this client is the active target." + Environment.NewLine +
                Environment.NewLine +
                "You can still use Browse when you want to pick an older take instead.";
            File.WriteAllText(hintPath, contents);
        }

        private string ImportVideo(string sourcePath, string viewName)
        {
            string destinationDirectory = GetSessionVideoViewFolderPath(viewName);
            Directory.CreateDirectory(destinationDirectory);

            string destinationPath = Path.Combine(destinationDirectory, Path.GetFileName(sourcePath));
            if (string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destinationPath), StringComparison.OrdinalIgnoreCase))
                return destinationPath;

            if (File.Exists(destinationPath))
            {
                string name = Path.GetFileNameWithoutExtension(sourcePath);
                string extension = Path.GetExtension(sourcePath);
                destinationPath = Path.Combine(destinationDirectory, name + "_" + DateTime.Now.ToString("HHmmss") + extension);
            }

            File.Copy(sourcePath, destinationPath, false);
            return destinationPath;
        }

        private static string GetVideoViewName(string key)
        {
            return key.Replace("VideoPath", string.Empty);
        }

        private void OpenSessionMediaLibrary()
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Create or open a client fit session first so the media library can show the correct files.",
                    "Session Media Library", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveCurrentSession();
                List<SessionMediaItem> items = BuildSessionMediaLibrary();
                using (SessionMediaLibraryForm form = new SessionMediaLibraryForm(items, client.DisplayName + " · " + currentSession.DisplayName))
                {
                    DialogResult result = form.ShowDialog(this);
                    if (result == DialogResult.Retry && File.Exists(form.VideoToAnalyze))
                    {
                        PrepareAnalysisCaptureFolder();
                        SetFitCommandCenterMode("Analyze from Media Library");
                        string videoPath = form.VideoToAnalyze;
                        Close();
                        if (openVideo != null) openVideo(videoPath);
                        return;
                    }
                    if (result == DialogResult.OK && File.Exists(form.ImageToAssign))
                        AssignMediaLibraryImage(form.ImageToAssign, form.AssignmentRole);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The session media library could not be opened.\n\n" + exception.Message,
                    "Session Media Library", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<SessionMediaItem> BuildSessionMediaLibrary()
        {
            List<SessionMediaItem> items = new List<SessionMediaItem>();
            HashSet<string> knownPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            AddSessionMediaFolder(items, knownPaths, GetSessionVideoViewFolderPath("Before"), "Before", "Videos", false);
            AddSessionMediaFolder(items, knownPaths, GetSessionVideoViewFolderPath("After"), "After", "Videos", false);
            AddSessionMediaFolder(items, knownPaths, GetSessionVideoViewFolderPath("Dual"), "Dual", "Videos", false);
            AddSessionMediaFolder(items, knownPaths, GetSessionAnalysisCapturesFolderPath(), "Captures", "Analysis Captures", true);
            string reportImages = GetSessionReportImagesFolderPath();
            AddSessionMediaFolder(items, knownPaths, Path.Combine(reportImages, "Before"), "Before", "Report Images", true);
            AddSessionMediaFolder(items, knownPaths, Path.Combine(reportImages, "After"), "After", "Report Images", true);
            AddSessionMediaFolder(items, knownPaths, Path.Combine(reportImages, "Dual"), "Dual", "Report Images", true);
            AddSessionMediaFolder(items, knownPaths, reportImages, "Report Images", "Report Images", false);
            AddSessionMediaFolder(items, knownPaths, GetSessionSideBySideFolderPath(), "Dual", "Side-by-Side", true);
            AddSessionMediaFile(items, knownPaths, currentSession.BeforeVideoPath, "Before", "Selected Video");
            AddSessionMediaFile(items, knownPaths, currentSession.AfterVideoPath, "After", "Selected Video");
            AddSessionMediaFile(items, knownPaths, currentSession.BeforeReportImagePath, "Before", "Selected Report Image");
            AddSessionMediaFile(items, knownPaths, currentSession.AfterReportImagePath, "After", "Selected Report Image");
            AddSessionMediaFile(items, knownPaths, currentSession.SideBySideReportImagePath, "Dual", "Selected Report Image");
            AddSessionMediaFile(items, knownPaths, currentSession.MeasurementReferenceImagePath, "Report Images", "Measurement Reference");
            items.Sort(delegate(SessionMediaItem left, SessionMediaItem right) { return right.SavedAt.CompareTo(left.SavedAt); });
            return items;
        }

        private static void AddSessionMediaFolder(List<SessionMediaItem> items, HashSet<string> knownPaths, string folder,
            string role, string location, bool recursive)
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return;
            string[] files = Directory.GetFiles(folder, "*.*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
            foreach (string file in files)
                AddSessionMediaFile(items, knownPaths, file, role, location);
        }

        private static void AddSessionMediaFile(List<SessionMediaItem> items, HashSet<string> knownPaths, string path,
            string role, string location)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path) || knownPaths.Contains(path)) return;
            bool video = IsEvidenceFile(path, true);
            bool image = IsEvidenceFile(path, false);
            if (!video && !image) return;
            FileInfo info = new FileInfo(path);
            knownPaths.Add(path);
            items.Add(new SessionMediaItem
            {
                Path = path,
                Kind = video ? "Video" : "Image",
                Role = role,
                Location = location,
                SavedAt = info.LastWriteTime,
                SizeBytes = info.Length
            });
        }

        private void AssignMediaLibraryImage(string sourcePath, string role)
        {
            string key;
            string destinationFolder;
            if (string.Equals(role, "Before", StringComparison.OrdinalIgnoreCase))
            {
                key = "BeforeReportImagePath";
                destinationFolder = Path.Combine(GetSessionReportImagesFolderPath(), "Before");
                chkShowBeforeImageInReport.Checked = true;
            }
            else if (string.Equals(role, "After", StringComparison.OrdinalIgnoreCase))
            {
                key = "AfterReportImagePath";
                destinationFolder = Path.Combine(GetSessionReportImagesFolderPath(), "After");
                chkShowAfterImageInReport.Checked = true;
            }
            else if (string.Equals(role, "Dual", StringComparison.OrdinalIgnoreCase))
            {
                key = "SideBySideReportImagePath";
                destinationFolder = GetSessionSideBySideFolderPath();
                chkShowSideBySideImageInReport.Checked = true;
            }
            else
            {
                key = "MeasurementReferenceImagePath";
                destinationFolder = Path.Combine(GetSessionReportImagesFolderPath(), "Reference");
                chkShowMeasurementReferenceImageInReport.Checked = true;
            }

            Directory.CreateDirectory(destinationFolder);
            string extension = Path.GetExtension(sourcePath);
            if (string.IsNullOrWhiteSpace(extension)) extension = ".png";
            string destinationPath = Path.Combine(destinationFolder,
                "Library-" + role.Replace(" ", "-") + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + extension);
            File.Copy(sourcePath, destinationPath, false);
            imageBoxes[key].Text = destinationPath;
            SaveCurrentSession();
            RefreshSavedEvidenceReview();
            RefreshVideoWorkspaceSummary();
            UpdateWorkflowChecklist();
            UpdateSaveHint("Media library image assigned as " + role + " report evidence.");
        }

        private void ReviewFavoriteFrames()
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Create or open a client fit session first so favorite frames can be saved to the correct report.",
                    "Favorite Frame Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult sideChoice = MessageBox.Show(this,
                "Which fit stage are these frames for?\n\nYes = Before\nNo = After",
                "Favorite Frame Review", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (sideChoice == DialogResult.Cancel)
                return;
            string side = sideChoice == DialogResult.Yes ? "Before" : "After";

            ReviewFavoriteFrames(side);
        }

        private void ReviewFavoriteFrames(string side)
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Create or open a client fit session first so favorite frames can be saved to the correct report.",
                    "Favorite Frame Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveCurrentSession();
                string[] frames = FindReviewFrames(side);
                if (frames.Length == 0)
                {
                    MessageBox.Show(this,
                        "No saved frames were found for this session yet.\n\nOpen the " + side + " video in Video Studio, pause on useful positions, and use Save Image. Then return here and click Review Favorite Frames.",
                        "Favorite Frame Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (FavoriteFrameReviewForm form = new FavoriteFrameReviewForm(frames, side))
                {
                    if (form.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(form.SelectedFramePath))
                        return;

                    string destinationFolder = Path.Combine(GetSessionReportImagesFolderPath(), side);
                    Directory.CreateDirectory(destinationFolder);
                    string extension = Path.GetExtension(form.SelectedFramePath);
                    if (string.IsNullOrWhiteSpace(extension)) extension = ".png";
                    string destinationPath = Path.Combine(destinationFolder,
                        "Favorite-" + side + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + extension);
                    File.Copy(form.SelectedFramePath, destinationPath, false);

                    string key = side + "ReportImagePath";
                    imageBoxes[key].Text = destinationPath;
                    if (side == "Before") chkShowBeforeImageInReport.Checked = true;
                    else chkShowAfterImageInReport.Checked = true;
                    SaveCurrentSession();
                    RefreshSavedEvidenceReview();
                    RefreshVideoWorkspaceSummary();
                    UpdateWorkflowChecklist();
                    UpdateSaveHint("Favorite " + side.ToLowerInvariant() + " frame selected and added to this fit session’s report.");
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Favorite frames could not be reviewed.\n\n" + exception.Message,
                    "Favorite Frame Review", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CompareAndApproveFavoriteFrames()
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Create or open a client fit session first.",
                    "Favorite-Frame Comparison", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string beforePath = imageBoxes["BeforeReportImagePath"].Text;
            string afterPath = imageBoxes["AfterReportImagePath"].Text;
            if (!File.Exists(beforePath) || !File.Exists(afterPath))
            {
                MessageBox.Show(this,
                    "Select both a Before and an After report image first.\n\nUse Review Favorite Frames for each side, then return to Compare + Approve Frames.",
                    "Favorite-Frame Comparison", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (FavoriteFrameComparisonForm form = new FavoriteFrameComparisonForm(
                    beforePath, afterPath, currentSession.FavoriteFrameBeforeNotes, currentSession.FavoriteFrameAfterNotes))
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                        return;

                    string approvedBefore = CopyApprovedFavoriteFrame(form.BeforePath, "Before");
                    string approvedAfter = CopyApprovedFavoriteFrame(form.AfterPath, "After");
                    imageBoxes["BeforeReportImagePath"].Text = approvedBefore;
                    imageBoxes["AfterReportImagePath"].Text = approvedAfter;
                    chkShowBeforeImageInReport.Checked = true;
                    chkShowAfterImageInReport.Checked = true;

                    currentSession.FavoriteFrameBeforeNotes = form.BeforeNotes;
                    currentSession.FavoriteFrameAfterNotes = form.AfterNotes;
                    currentSession.FavoriteFrameComparisonQuality = form.QualitySummary;
                    currentSession.FavoriteFrameComparisonApprovedUtc = DateTime.UtcNow;
                    AddTimelineEvent("Approval", "Favorite Before/After frame pair approved");

                    string combinedPath = CreateBeforeAfterCombinedImage(approvedBefore, approvedAfter);
                    imageBoxes["SideBySideReportImagePath"].Text = combinedPath;
                    chkShowSideBySideImageInReport.Checked = true;
                    SaveCurrentSession();
                    RefreshSavedEvidenceReview();
                    RefreshVideoWorkspaceSummary();
                    UpdateWorkflowChecklist();
                    UpdateSaveHint("Favorite Before/After pair approved and a new Dual report image was created.");
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The favorite-frame comparison could not be approved.\n\n" + exception.Message,
                    "Favorite-Frame Comparison", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string CopyApprovedFavoriteFrame(string sourcePath, string side)
        {
            string destinationFolder = Path.Combine(GetSessionReportImagesFolderPath(), side);
            Directory.CreateDirectory(destinationFolder);
            string extension = Path.GetExtension(sourcePath);
            if (string.IsNullOrWhiteSpace(extension)) extension = ".png";
            string destinationPath = Path.Combine(destinationFolder,
                "Approved-Favorite-" + side + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + extension);
            File.Copy(sourcePath, destinationPath, false);
            return destinationPath;
        }

        private string[] FindReviewFrames(string side)
        {
            List<string> frames = new List<string>();
            AddReviewFrames(frames, GetSessionAnalysisCapturesFolderPath(), true);
            AddReviewFrames(frames, Path.Combine(GetSessionReportImagesFolderPath(), side), true);
            AddReviewFrames(frames, GetSessionPhotosFolderPath(), false);

            frames.Sort(delegate(string left, string right)
            {
                int timeComparison = File.GetLastWriteTime(left).CompareTo(File.GetLastWriteTime(right));
                return timeComparison != 0 ? timeComparison : StringComparer.CurrentCultureIgnoreCase.Compare(Path.GetFileName(left), Path.GetFileName(right));
            });
            if (frames.Count > 120)
                frames.RemoveRange(0, frames.Count - 120);
            return frames.ToArray();
        }

        private static void AddReviewFrames(List<string> frames, string folder, bool recursive)
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                return;
            string[] files = Directory.GetFiles(folder, "*.*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
            foreach (string file in files)
            {
                if (IsEvidenceFile(file, false) && !frames.Contains(file))
                    frames.Add(file);
            }
        }
    }
}
