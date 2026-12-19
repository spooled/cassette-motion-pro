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
    // Measurements stage: guided and integrated measurement review, bike metrics, body angles, rider tracking, guided capture.
    // The shared fields, constructor and layout are in BikeFitWorkspaceForm.cs.
    public partial class BikeFitWorkspaceForm
    {
        private TabPage BuildMeasurementsWorkspaceTab()
        {
            TabPage group = BuildGroupedWorkspaceTab("Measurements", BuildCombinedMeasurementReviewTab(), BuildGuidedMeasurementsTab(), BuildBikeMetricsTab(), BuildBodyAnglesTab());
            if (group.Controls.Count > 0)
            {
                TabControl sections = group.Controls[0] as TabControl;
                if (sections != null)
                    sections.SelectedIndexChanged += delegate
                    {
                        if (sections.SelectedTab != null && string.Equals(sections.SelectedTab.Text, "Measurement Review", StringComparison.OrdinalIgnoreCase))
                            RefreshCombinedMeasurementReview();
                    };
            }
            return group;
        }

        private TabPage BuildIntegratedReviewTab()
        {
            TabPage page = NewTab("Report Center");
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Top;
            layout.AutoSize = true;
            layout.AutoScroll = true;
            layout.Padding = new Padding(24, 20, 24, 18);
            layout.ColumnCount = 2;
            layout.RowCount = 10;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 226));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 128));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 102));

            Label title = new Label();
            title.Text = "Professional Client Report";
            title.Dock = DockStyle.Fill;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 31, 29);

            integratedReviewStatus.Dock = DockStyle.Fill;
            integratedReviewStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            integratedReviewStatus.ForeColor = Color.FromArgb(74, 87, 81);
            integratedReviewStatus.BackColor = Color.FromArgb(248, 252, 238);
            integratedReviewStatus.Padding = new Padding(12, 10, 12, 8);

            ConfigureIntegratedReviewCard(integratedMeasurementSummary, "MEASUREMENTS");
            ConfigureIntegratedReviewCard(integratedEvidenceSummary, "FAVORITE FRAMES + SAVED IMAGES");
            ConfigureIntegratedReviewCard(integratedApprovalSummary, "FITTER APPROVAL");

            GroupBox recommendations = new GroupBox();
            recommendations.Text = "Client fit plan — recommendations and follow-up";
            recommendations.Dock = DockStyle.Fill;
            recommendations.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            recommendations.ForeColor = Color.FromArgb(37, 48, 43);
            recommendations.Padding = new Padding(12, 10, 12, 10);
            TableLayoutPanel recommendationLayout = new TableLayoutPanel();
            recommendationLayout.Dock = DockStyle.Fill;
            recommendationLayout.ColumnCount = 1;
            recommendationLayout.RowCount = 2;
            recommendationLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            recommendationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            integratedRecommendationsEditor.Dock = DockStyle.Fill;
            integratedRecommendationsEditor.Multiline = true;
            integratedRecommendationsEditor.ScrollBars = ScrollBars.Vertical;
            integratedRecommendationsEditor.Font = new Font("Segoe UI", 10F);
            integratedRecommendationsEditor.BackColor = Color.White;
            integratedRecommendationsEditor.TextChanged += delegate
            {
                if (!string.Equals(txtFitSummaryRecommendations.Text, integratedRecommendationsEditor.Text, StringComparison.Ordinal))
                    txtFitSummaryRecommendations.Text = integratedRecommendationsEditor.Text;
            };
            FlowLayoutPanel recommendationActions = new FlowLayoutPanel();
            recommendationActions.Dock = DockStyle.Fill;
            recommendationActions.FlowDirection = FlowDirection.LeftToRight;
            recommendationActions.WrapContents = true;
            Button buildRecommendation = CreateButton("Build Editable Draft", true);
            buildRecommendation.Size = new Size(165, 36);
            buildRecommendation.Click += delegate { BuildIntegratedRecommendationDraft(); };
            Button openSummary = CreateButton("Full Fit Summary", false);
            openSummary.Size = new Size(145, 36);
            openSummary.Click += delegate { SelectWorkspaceTab("Fit Summary"); };
            recommendationActions.Controls.Add(buildRecommendation);
            recommendationActions.Controls.Add(openSummary);
            recommendationLayout.Controls.Add(integratedRecommendationsEditor, 0, 0);
            recommendationLayout.Controls.Add(recommendationActions, 0, 1);
            recommendations.Controls.Add(recommendationLayout);

            GroupBox reportImages = new GroupBox();
            reportImages.Text = "Client evidence — choose the images they will receive";
            reportImages.Dock = DockStyle.Fill;
            reportImages.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            reportImages.ForeColor = Color.FromArgb(37, 48, 43);
            reportImages.Padding = new Padding(12, 8, 12, 8);
            FlowLayoutPanel imageActions = new FlowLayoutPanel();
            imageActions.Dock = DockStyle.Fill;
            imageActions.FlowDirection = FlowDirection.LeftToRight;
            imageActions.WrapContents = true;
            imageActions.AutoScroll = true;
            imageActions.Controls.Add(CreateReportImageSelectionCard("Before", "BeforeReportImagePath", reportCenterBeforePreview, reportCenterBeforeStatus));
            imageActions.Controls.Add(CreateReportImageSelectionCard("After", "AfterReportImagePath", reportCenterAfterPreview, reportCenterAfterStatus));
            imageActions.Controls.Add(CreateReportImageSelectionCard("Side-by-side", "SideBySideReportImagePath", reportCenterDualPreview, reportCenterDualStatus));
            reportImages.Controls.Add(imageActions);

            GroupBox branding = BuildReportCenterBrandingCard();

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = true;
            actions.Padding = new Padding(0, 8, 0, 4);
            Button refresh = CreateButton("Refresh Review", true);
            refresh.Size = new Size(135, 40);
            refresh.Click += delegate { RefreshIntegratedReview(); };
            Button measurements = CreateButton("Measurement Review", false);
            measurements.Size = new Size(185, 40);
            measurements.Click += delegate { SelectWorkspaceTab("Measurement Review"); };
            Button favorites = CreateButton("Favorite Frames", false);
            favorites.Size = new Size(145, 40);
            favorites.Click += delegate { ReviewFavoriteFrames(); RefreshIntegratedReview(); };
            Button compare = CreateButton("Compare + Approve", true);
            compare.Size = new Size(160, 40);
            compare.Click += delegate { CompareAndApproveFavoriteFrames(); RefreshIntegratedReview(); };
            Button media = CreateButton("Saved Media", false);
            media.Size = new Size(120, 40);
            media.Click += delegate { OpenSessionMediaLibrary(); RefreshIntegratedReview(); };
            Button approve = CreateButton("Review + Approve Report", true);
            approve.Size = new Size(190, 40);
            approve.Click += delegate { ShowReportReviewApproval(this, EventArgs.Empty); RefreshIntegratedReview(); };
            actions.Controls.Add(refresh);
            actions.Controls.Add(measurements);
            actions.Controls.Add(favorites);
            actions.Controls.Add(compare);
            actions.Controls.Add(media);
            actions.Controls.Add(approve);

            FlowLayoutPanel outputActions = new FlowLayoutPanel();
            outputActions.Dock = DockStyle.Fill;
            outputActions.FlowDirection = FlowDirection.LeftToRight;
            outputActions.WrapContents = true;
            outputActions.Padding = new Padding(0, 8, 0, 4);
            Button save = CreateButton("Save Report Draft", false);
            save.Size = new Size(145, 40);
            save.Click += delegate { Save_Click(this, EventArgs.Empty); RefreshIntegratedReview(); };
            Button preview = CreateButton("Preview Client Report", true);
            preview.Size = new Size(190, 40);
            preview.Click += delegate { PreviewReport_Click(this, EventArgs.Empty); RefreshIntegratedReview(); };
            Button package = CreateButton("Prepare Package", false);
            package.Size = new Size(145, 40);
            package.Click += delegate { ReportPackage_Click(this, EventArgs.Empty); RefreshIntegratedReview(); };
            Button zip = CreateButton("Prepare ZIP", false);
            zip.Size = new Size(120, 40);
            zip.Click += delegate { ZipReportPackage_Click(this, EventArgs.Empty); RefreshIntegratedReview(); };
            Button portal = CreateButton("Portal Package", true);
            portal.Size = new Size(135, 40);
            portal.Click += delegate { ClientPortalPackage_Click(this, EventArgs.Empty); RefreshIntegratedReview(); };
            Button openReports = CreateButton("Open Reports", false);
            openReports.Size = new Size(120, 40);
            openReports.Click += delegate { OpenReports_Click(this, EventArgs.Empty); };
            outputActions.Controls.Add(save);
            outputActions.Controls.Add(preview);
            outputActions.Controls.Add(package);
            outputActions.Controls.Add(zip);
            outputActions.Controls.Add(portal);
            outputActions.Controls.Add(openReports);

            reportCenterDeliveryStatus.Dock = DockStyle.Fill;
            reportCenterDeliveryStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            reportCenterDeliveryStatus.ForeColor = Color.FromArgb(74, 87, 81);
            reportCenterDeliveryStatus.BackColor = Color.FromArgb(247, 255, 229);
            reportCenterDeliveryStatus.BorderStyle = BorderStyle.FixedSingle;
            reportCenterDeliveryStatus.Padding = new Padding(12, 10, 12, 8);

            layout.Controls.Add(title, 0, 0);
            layout.SetColumnSpan(title, 2);
            layout.Controls.Add(integratedReviewStatus, 0, 1);
            layout.SetColumnSpan(integratedReviewStatus, 2);
            layout.Controls.Add(recommendations, 0, 2);
            layout.SetColumnSpan(recommendations, 2);
            layout.Controls.Add(reportImages, 0, 3);
            layout.SetColumnSpan(reportImages, 2);
            layout.Controls.Add(branding, 0, 4);
            layout.SetColumnSpan(branding, 2);
            layout.Controls.Add(integratedMeasurementSummary, 0, 5);
            layout.Controls.Add(integratedEvidenceSummary, 1, 5);
            layout.Controls.Add(integratedApprovalSummary, 0, 6);
            layout.SetColumnSpan(integratedApprovalSummary, 2);
            layout.Controls.Add(actions, 0, 7);
            layout.SetColumnSpan(actions, 2);
            layout.Controls.Add(reportCenterDeliveryStatus, 0, 8);
            layout.SetColumnSpan(reportCenterDeliveryStatus, 2);
            layout.Controls.Add(outputActions, 0, 9);
            layout.SetColumnSpan(outputActions, 2);
            page.AutoScroll = true;
            page.Controls.Add(layout);
            return page;
        }

        private static void ConfigureIntegratedReviewCard(Label label, string title)
        {
            label.Dock = DockStyle.Fill;
            label.AutoEllipsis = true;
            label.Font = new Font("Segoe UI", 10F);
            label.ForeColor = Color.FromArgb(24, 31, 29);
            label.BackColor = Color.White;
            label.BorderStyle = BorderStyle.FixedSingle;
            label.Padding = new Padding(14, 12, 14, 12);
            label.Margin = new Padding(4, 5, 8, 5);
            label.Text = title + Environment.NewLine + "Open a fit session to review this section.";
        }

        private GroupBox CreateReportImageSelectionCard(string title, string key, PictureBox preview, Label status)
        {
            GroupBox card = new GroupBox();
            card.Text = title;
            card.Size = new Size(260, 250);
            card.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            card.ForeColor = Color.FromArgb(37, 48, 43);
            card.Padding = new Padding(9, 8, 9, 8);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.AutoScroll = false;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

            preview.Dock = DockStyle.Fill;
            preview.BackColor = Color.FromArgb(236, 240, 237);
            preview.BorderStyle = BorderStyle.FixedSingle;
            preview.SizeMode = PictureBoxSizeMode.Zoom;

            status.Dock = DockStyle.Fill;
            status.AutoEllipsis = true;
            status.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            status.ForeColor = Color.FromArgb(74, 87, 81);
            status.TextAlign = ContentAlignment.MiddleLeft;

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = false;
            actions.AutoScroll = false;
            Button latest = CreateButton("Use Latest", true);
            latest.Size = new Size(104, 40);
            latest.Click += delegate { UseLatestReportImage(key); RefreshIntegratedReview(); };
            Button choose = CreateButton("Choose…", false);
            choose.Size = new Size(104, 40);
            choose.Click += delegate { BrowseReportImage(key); RefreshIntegratedReview(); };
            actions.Controls.Add(latest);
            actions.Controls.Add(choose);

            layout.Controls.Add(preview, 0, 0);
            layout.Controls.Add(status, 0, 1);
            layout.Controls.Add(actions, 0, 2);
            card.Controls.Add(layout);
            return card;
        }

        private GroupBox BuildReportCenterBrandingCard()
        {
            GroupBox branding = new GroupBox();
            branding.Text = "Report branding";
            branding.Dock = DockStyle.Fill;
            branding.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            branding.ForeColor = Color.FromArgb(37, 48, 43);
            branding.Padding = new Padding(12, 8, 12, 8);

            FlowLayoutPanel controls = new FlowLayoutPanel();
            controls.Dock = DockStyle.Fill;
            controls.FlowDirection = FlowDirection.LeftToRight;
            controls.WrapContents = true;
            controls.Padding = new Padding(0, 4, 0, 0);

            reportCenterLogoStyle.DropDownStyle = ComboBoxStyle.DropDownList;
            reportCenterLogoStyle.Items.Add("Full Cassette logo");
            reportCenterLogoStyle.Items.Add("CM badge");
            reportCenterLogoStyle.Items.Add("No logo");
            reportCenterLogoStyle.SelectedIndex = 0;
            reportCenterLogoStyle.Size = new Size(185, 34);
            reportCenterLogoStyle.SelectedIndexChanged += delegate
            {
                if (reportCenterLogoStyle.SelectedIndex >= 0 && cmbReportLogoStyle.Items.Count > reportCenterLogoStyle.SelectedIndex)
                    cmbReportLogoStyle.SelectedIndex = reportCenterLogoStyle.SelectedIndex;
                RefreshReportCenterBrandingStatus();
            };

            Button studio = CreateButton("Studio Details + Logo", true);
            studio.Size = new Size(175, 36);
            studio.Click += delegate { ShowReportCenterStudioSettings(); };

            reportCenterBrandingStatus.AutoSize = false;
            reportCenterBrandingStatus.Size = new Size(440, 42);
            reportCenterBrandingStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            reportCenterBrandingStatus.ForeColor = Color.FromArgb(74, 87, 81);
            reportCenterBrandingStatus.TextAlign = ContentAlignment.MiddleLeft;

            controls.Controls.Add(reportCenterLogoStyle);
            controls.Controls.Add(studio);
            controls.Controls.Add(reportCenterBrandingStatus);
            branding.Controls.Add(controls);
            return branding;
        }

        private void BuildIntegratedRecommendationDraft()
        {
            GenerateSmartRecommendationDraft();
            if (string.IsNullOrWhiteSpace(smartRecommendationDraft.Text))
                return;

            if (!string.IsNullOrWhiteSpace(integratedRecommendationsEditor.Text))
            {
                DialogResult result = MessageBox.Show(this,
                    "Add the new editable guidance below the existing client recommendations?",
                    "Client Recommendations", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;
                integratedRecommendationsEditor.AppendText(Environment.NewLine + Environment.NewLine);
            }
            integratedRecommendationsEditor.AppendText(smartRecommendationDraft.Text.Trim());
            integratedRecommendationsEditor.Focus();
            SaveCurrentSession();
            UpdateSaveHint("Editable recommendation guidance added. Review the wording before client delivery.");
        }

        private void ShowReportCenterStudioSettings()
        {
            using (StudioSettingsForm form = new StudioSettingsForm())
                form.ShowDialog(this);
            RefreshReportCenterBrandingStatus();
        }

        private void RefreshReportCenterBrandingStatus()
        {
            StudioSettings settings = StudioSettingsRepository.Current;
            string studioName = string.IsNullOrWhiteSpace(settings.StudioName) ? "Studio name needed" : settings.StudioName;
            string fitterName = string.IsNullOrWhiteSpace(settings.FitterName) ? "fitter name needed" : settings.FitterName;
            reportCenterBrandingStatus.Text = studioName + " · " + fitterName + " · " + Convert.ToString(reportCenterLogoStyle.SelectedItem);
        }

        private static void UpdateReportImagePreview(PictureBox preview, Label status, string path)
        {
            string normalizedPath = path ?? string.Empty;
            if (preview.Tag != null && string.Equals(Convert.ToString(preview.Tag), normalizedPath, StringComparison.OrdinalIgnoreCase))
                return;
            preview.Tag = normalizedPath;

            Image previous = preview.Image;
            preview.Image = null;
            if (previous != null)
                previous.Dispose();

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                status.Text = "No image selected";
                return;
            }

            try
            {
                using (Image source = Image.FromFile(path))
                    preview.Image = new Bitmap(source);
                status.Text = Path.GetFileName(path);
            }
            catch
            {
                status.Text = "Image could not be previewed";
            }
        }

        private void RefreshIntegratedReview()
        {
            if (integratedReviewStatus == null)
                return;

            if (currentSession == null)
            {
                integratedReviewStatus.Text = "Open or create a fit session to review measurements, favorite frames, saved images, and approvals.";
                integratedMeasurementSummary.Text = "MEASUREMENTS\nNo active session.";
                integratedEvidenceSummary.Text = "FAVORITE FRAMES + SAVED IMAGES\nNo active session.";
                integratedApprovalSummary.Text = "FITTER APPROVAL\nNo active session.";
                UpdateReportImagePreview(reportCenterBeforePreview, reportCenterBeforeStatus, string.Empty);
                UpdateReportImagePreview(reportCenterAfterPreview, reportCenterAfterStatus, string.Empty);
                UpdateReportImagePreview(reportCenterDualPreview, reportCenterDualStatus, string.Empty);
                reportCenterDeliveryStatus.Text = "Open or create a client fit session before previewing or preparing delivery.";
                if (!integratedRecommendationsEditor.Focused)
                    integratedRecommendationsEditor.Clear();
                return;
            }

            if (!integratedRecommendationsEditor.Focused &&
                !string.Equals(integratedRecommendationsEditor.Text, txtFitSummaryRecommendations.Text, StringComparison.Ordinal))
                integratedRecommendationsEditor.Text = txtFitSummaryRecommendations.Text;

            int completedMeasurements = 0;
            foreach (TextBox box in measurementBoxes.Values)
            {
                if (box != null && !string.IsNullOrWhiteSpace(box.Text))
                    completedMeasurements++;
            }

            int selectedImages = 0;
            string selectedNames = string.Empty;
            foreach (KeyValuePair<string, TextBox> entry in imageBoxes)
            {
                if (entry.Value == null || string.IsNullOrWhiteSpace(entry.Value.Text))
                    continue;
                selectedImages++;
                string name = Path.GetFileName(entry.Value.Text);
                if (!string.IsNullOrWhiteSpace(name))
                    selectedNames += (selectedNames.Length == 0 ? string.Empty : ", ") + name;
            }

            bool favoriteBefore = !string.IsNullOrWhiteSpace(currentSession.FavoriteFrameBeforeNotes);
            bool favoriteAfter = !string.IsNullOrWhiteSpace(currentSession.FavoriteFrameAfterNotes);
            bool favoriteApproved = currentSession.FavoriteFrameComparisonApprovedUtc != DateTime.MinValue;
            bool reportApproved = IsCurrentReportApprovalValid();

            UpdateReportImagePreview(reportCenterBeforePreview, reportCenterBeforeStatus, imageBoxes["BeforeReportImagePath"].Text);
            UpdateReportImagePreview(reportCenterAfterPreview, reportCenterAfterStatus, imageBoxes["AfterReportImagePath"].Text);
            UpdateReportImagePreview(reportCenterDualPreview, reportCenterDualStatus, imageBoxes["SideBySideReportImagePath"].Text);
            if (cmbReportLogoStyle.SelectedIndex >= 0 && reportCenterLogoStyle.SelectedIndex != cmbReportLogoStyle.SelectedIndex)
                reportCenterLogoStyle.SelectedIndex = cmbReportLogoStyle.SelectedIndex;
            RefreshReportCenterBrandingStatus();

            integratedReviewStatus.Text = client.DisplayName + " · " + currentSession.DisplayName + "  |  " + GetFitDayReadinessText();
            integratedMeasurementSummary.Text =
                "MEASUREMENTS" + Environment.NewLine +
                completedMeasurements + " of " + measurementBoxes.Count + " measurement fields completed." + Environment.NewLine +
                (HasCompleteMeasurementWorkflow() ? "✓ Measurement workflow ready" : "□ More measurements or quality review needed");
            integratedEvidenceSummary.Text =
                "FAVORITE FRAMES + SAVED IMAGES" + Environment.NewLine +
                (favoriteBefore ? "✓" : "□") + " Before favorite   " + (favoriteAfter ? "✓" : "□") + " After favorite   " + (favoriteApproved ? "✓ Approved" : "□ Comparison pending") + Environment.NewLine +
                selectedImages + " report image selection(s)" + (string.IsNullOrWhiteSpace(selectedNames) ? string.Empty : ": " + selectedNames);
            integratedApprovalSummary.Text =
                "FITTER APPROVAL" + Environment.NewLine +
                (reportApproved ? "✓ Current report content is approved." : "□ Report approval is pending or needs renewal.") + Environment.NewLine +
                (HasSavedSessionEvidence() || HasAnalysisCaptureEvidence() ? "✓ Saved session evidence is available." : "□ Save useful Before, After, or Dual evidence.");
            reportCenterDeliveryStatus.Text = reportApproved
                ? "READY TO DELIVER · Preview / Print PDF once more, then choose Package, ZIP, or Portal Package."
                : "PREVIEW FIRST · Review the client-facing report, approve its current content, then prepare the delivery format.";
            reportCenterDeliveryStatus.ForeColor = reportApproved ? Color.FromArgb(60, 145, 76) : Color.FromArgb(181, 118, 35);
        }

        private TabPage BuildCombinedMeasurementReviewTab()
        {
            TabPage page = NewTab("Measurement Review");
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Top;
            layout.AutoSize = true;
            layout.Padding = new Padding(24, 22, 24, 18);
            layout.ColumnCount = 2;
            layout.RowCount = 7;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 154));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 480));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));

            Label eyebrow = new Label();
            eyebrow.Text = "MEASUREMENT REVIEW";
            eyebrow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            eyebrow.ForeColor = Color.FromArgb(85, 122, 18);
            eyebrow.Dock = DockStyle.Fill;

            Label title = new Label();
            title.Text = "Review Before and After measurements in one place";
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 31, 29);
            title.Dock = DockStyle.Fill;

            combinedMeasurementReviewStatus.Dock = DockStyle.Fill;
            combinedMeasurementReviewStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            combinedMeasurementReviewStatus.ForeColor = Color.FromArgb(74, 87, 81);
            combinedMeasurementReviewStatus.BackColor = Color.FromArgb(248, 252, 238);
            combinedMeasurementReviewStatus.Padding = new Padding(12, 10, 12, 8);

            GroupBox quickStart = new GroupBox();
            quickStart.Text = "START HERE — choose exactly what you are measuring";
            quickStart.Dock = DockStyle.Fill;
            quickStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            quickStart.ForeColor = Color.FromArgb(37, 48, 43);
            quickStart.Padding = new Padding(12, 8, 12, 10);
            FlowLayoutPanel quickActions = new FlowLayoutPanel();
            quickActions.Dock = DockStyle.Fill;
            quickActions.FlowDirection = FlowDirection.LeftToRight;
            quickActions.WrapContents = true;
            // No inner scrollbar: the row is sized to fit its buttons (FitMeasurementReviewRows).
            quickActions.AutoScroll = false;
            AddMeasurementQuickStartButton(quickActions, "BEFORE BIKE\nmeasurements", true, delegate { ShowGuidedBikeMetricCapture("Before"); RefreshCombinedMeasurementReview(); });
            AddMeasurementQuickStartButton(quickActions, "AFTER BIKE\nmeasurements", true, delegate { ShowGuidedBikeMetricCapture("After"); RefreshCombinedMeasurementReview(); });
            AddMeasurementQuickStartButton(quickActions, "BEFORE RIDER\nmeasurements", false, delegate { ShowGuidedRiderMeasurements("BeforeReportImagePath", "Before"); RefreshCombinedMeasurementReview(); });
            AddMeasurementQuickStartButton(quickActions, "AFTER RIDER\nmeasurements", false, delegate { ShowGuidedRiderMeasurements("AfterReportImagePath", "After"); RefreshCombinedMeasurementReview(); });
            Button openFolders = CreateButton("Open Measurement Folders", false);
            openFolders.Size = new Size(190, 58);
            openFolders.Margin = new Padding(6, 8, 6, 5);
            openFolders.Click += delegate
            {
                if (!HasActiveFitSession())
                {
                    MessageBox.Show(this, "Open or create a client fit session first.", "Measurement Folders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                OpenClientFolder(GetSessionMeasurementEvidenceRootPath(), "Measurement evidence");
            };
            quickActions.Controls.Add(openFolders);
            quickStart.Controls.Add(quickActions);

            measurementReviewCards.Dock = DockStyle.Fill;
            // The page scrolls as a whole; the cards grow the page instead of scrolling inside it.
            measurementReviewCards.AutoScroll = false;
            measurementReviewCards.WrapContents = true;
            measurementReviewCards.FlowDirection = FlowDirection.LeftToRight;
            measurementReviewCards.Padding = new Padding(2, 8, 2, 8);
            measurementReviewCards.BackColor = Color.FromArgb(244, 247, 245);

            Panel approval = new Panel();
            approval.Dock = DockStyle.Fill;
            approval.BackColor = Color.FromArgb(248, 252, 238);
            approval.BorderStyle = BorderStyle.FixedSingle;
            measurementApprovalStatus.Dock = DockStyle.Fill;
            measurementApprovalStatus.Padding = new Padding(12, 9, 200, 6);
            measurementApprovalStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            measurementApprovalStatus.TextAlign = ContentAlignment.MiddleLeft;
            CassetteMotionTheme.StyleButton(measurementApprovalButton, true);
            measurementApprovalButton.Text = "APPROVE MEASUREMENTS";
            measurementApprovalButton.Dock = DockStyle.Right;
            measurementApprovalButton.Width = 190;
            measurementApprovalButton.Click += ShowAssistedMeasurementAccuracyReview;
            approval.Controls.Add(measurementApprovalStatus);
            approval.Controls.Add(measurementApprovalButton);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = true;
            actions.Padding = new Padding(0, 8, 0, 4);

            Button refresh = CreateButton("Refresh Review", true);
            refresh.Size = new Size(150, 38);
            refresh.Click += delegate { RefreshCombinedMeasurementReview(); };
            Button quality = CreateButton("Run Quality Check", false);
            quality.Size = new Size(160, 38);
            quality.Click += ReviewMetrics_Click;
            Button bike = CreateButton("Edit Bike Metrics", false);
            bike.Size = new Size(145, 38);
            bike.Click += delegate { SelectWorkspaceTab("Bike Metrics"); };
            Button rider = CreateButton("Edit Body Angles", false);
            rider.Size = new Size(145, 38);
            rider.Click += delegate { SelectWorkspaceTab("Body Angles"); };
            Button report = CreateButton("Open Report Builder", false);
            report.Size = new Size(165, 38);
            report.Click += delegate { SelectWorkspaceTab("Report Builder"); };
            actions.Controls.Add(refresh);
            actions.Controls.Add(quality);
            actions.Controls.Add(bike);
            actions.Controls.Add(rider);
            actions.Controls.Add(report);

            layout.Controls.Add(eyebrow, 0, 0);
            layout.SetColumnSpan(eyebrow, 2);
            layout.Controls.Add(title, 0, 1);
            layout.SetColumnSpan(title, 2);
            layout.Controls.Add(combinedMeasurementReviewStatus, 0, 2);
            layout.SetColumnSpan(combinedMeasurementReviewStatus, 2);
            layout.Controls.Add(quickStart, 0, 3);
            layout.SetColumnSpan(quickStart, 2);
            layout.Controls.Add(measurementReviewCards, 0, 4);
            layout.SetColumnSpan(measurementReviewCards, 2);
            layout.Controls.Add(approval, 0, 5);
            layout.SetColumnSpan(approval, 2);
            layout.Controls.Add(actions, 0, 6);
            layout.SetColumnSpan(actions, 2);
            page.AutoScroll = true;
            page.Controls.Add(layout);

            measurementReviewLayout = layout;
            measurementQuickStart = quickStart;
            measurementQuickActions = quickActions;
            layout.SizeChanged += delegate { FitMeasurementReviewRows(); };
            return page;
        }

        // Sizes the "Start here" and card rows to their content so nothing is clipped and
        // only the page itself scrolls (no scrollbars nested inside it).
        private void FitMeasurementReviewRows()
        {
            if (fittingMeasurementRows || measurementReviewLayout == null || measurementQuickStart == null ||
                measurementQuickActions == null || measurementReviewCards == null)
                return;

            // Leave room for the page scrollbar so showing it cannot change how the rows wrap.
            int contentWidth = measurementReviewLayout.ClientSize.Width - measurementReviewLayout.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth;
            if (contentWidth < 240)
                return;

            fittingMeasurementRows = true;
            try
            {
                int quickWidth = Math.Max(120, contentWidth - measurementQuickStart.Padding.Horizontal - 8);
                int quickHeight = measurementQuickActions.GetPreferredSize(new Size(quickWidth, 0)).Height + measurementQuickStart.Padding.Vertical + 26;
                int cardsHeight = measurementReviewCards.GetPreferredSize(new Size(contentWidth, 0)).Height + 8;
                SetMeasurementRowHeight(3, Math.Max(96, quickHeight));
                SetMeasurementRowHeight(4, Math.Max(160, cardsHeight));
            }
            finally
            {
                fittingMeasurementRows = false;
            }
        }

        private void SetMeasurementRowHeight(int row, int height)
        {
            if (measurementReviewLayout == null || row >= measurementReviewLayout.RowStyles.Count)
                return;
            RowStyle style = measurementReviewLayout.RowStyles[row];
            if (style.SizeType == SizeType.Absolute && (int)style.Height != height)
                style.Height = height;
        }

        private void AddMeasurementQuickStartButton(FlowLayoutPanel actions, string text, bool bike, EventHandler click)
        {
            Button button = CreateButton(text, bike);
            button.Size = new Size(175, 58);
            button.Margin = new Padding(6, 8, 6, 5);
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Click += click;
            actions.Controls.Add(button);
        }

        private GroupBox CreateMeasurementReviewGroup(string title, Label status)
        {
            GroupBox group = new GroupBox();
            group.Text = title;
            group.Dock = DockStyle.Fill;
            group.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            group.ForeColor = Color.FromArgb(37, 48, 43);
            group.Padding = new Padding(12, 8, 12, 10);

            TableLayoutPanel contents = new TableLayoutPanel();
            contents.Dock = DockStyle.Fill;
            contents.ColumnCount = 1;
            contents.RowCount = 2;
            contents.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            contents.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            status.AutoSize = false;
            status.Dock = DockStyle.Fill;
            status.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            status.ForeColor = Color.FromArgb(74, 87, 81);
            status.Padding = new Padding(2, 2, 2, 2);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Name = "MeasurementReviewActions";
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = true;
            actions.Padding = new Padding(0, 2, 0, 0);

            contents.Controls.Add(status, 0, 0);
            contents.Controls.Add(actions, 0, 1);
            group.Controls.Add(contents);
            return group;
        }

        private void AddMeasurementReviewButton(GroupBox group, string text, bool primary, EventHandler click)
        {
            FlowLayoutPanel actions = FindControl(group, "MeasurementReviewActions") as FlowLayoutPanel;
            if (actions == null)
                return;

            Button button = CreateButton(text, primary);
            button.AutoSize = true;
            button.MinimumSize = new Size(145, 36);
            button.Click += click;
            actions.Controls.Add(button);
        }

        private static Control FindControl(Control parent, string name)
        {
            if (parent == null)
                return null;

            foreach (Control child in parent.Controls)
            {
                if (string.Equals(child.Name, name, StringComparison.Ordinal))
                    return child;
                Control match = FindControl(child, name);
                if (match != null)
                    return match;
            }
            return null;
        }

        private TabPage BuildGuidedMeasurementsTab()
        {
            TabPage page = NewTab("Guided Measurements");
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Top;
            layout.AutoSize = true;
            layout.Padding = new Padding(24, 22, 24, 22);
            layout.ColumnCount = 1;
            layout.RowCount = 0;

            Label eyebrow = new Label();
            eyebrow.Text = "SEMI-AUTOMATIC MEASUREMENT WORKFLOW";
            eyebrow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            eyebrow.ForeColor = Color.FromArgb(85, 122, 18);
            eyebrow.Dock = DockStyle.Fill;
            eyebrow.Height = 28;
            layout.Controls.Add(eyebrow, 0, layout.RowCount++);

            Label title = new Label();
            title.Text = "Measure the bike with a guided image";
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 31, 29);
            title.Dock = DockStyle.Fill;
            title.Height = 52;
            layout.Controls.Add(title, 0, layout.RowCount++);

            Label intro = new Label();
            intro.Text = "Choose a clear side-view image, confirm camera setup, calibrate one known distance, then click the requested bike landmarks. Cassette Motion Pro calculates the measurements and saves them to Before or After for review.";
            intro.Font = new Font("Segoe UI", 10.5F);
            intro.ForeColor = Color.FromArgb(74, 87, 81);
            intro.Dock = DockStyle.Fill;
            intro.Height = 66;
            layout.Controls.Add(intro, 0, layout.RowCount++);

            FlowLayoutPanel imageActions = new FlowLayoutPanel();
            imageActions.Dock = DockStyle.Fill;
            imageActions.FlowDirection = FlowDirection.LeftToRight;
            imageActions.WrapContents = true;
            imageActions.Padding = new Padding(0, 8, 0, 4);

            Button useBefore = CreateButton("1. Use Before Image", false);
            useBefore.Size = new Size(170, 38);
            useBefore.Click += delegate { UseMeasurementReferenceImage("BeforeReportImagePath", "Before image"); };
            Button useAfter = CreateButton("Use After Image", false);
            useAfter.Size = new Size(155, 38);
            useAfter.Click += delegate { UseMeasurementReferenceImage("AfterReportImagePath", "After image"); };
            Button useDual = CreateButton("Use Side-by-side", false);
            useDual.Size = new Size(155, 38);
            useDual.Click += delegate { UseMeasurementReferenceImage("SideBySideReportImagePath", "Side-by-side image"); };
            Button browse = CreateButton("Browse Image…", false);
            browse.Size = new Size(145, 38);
            browse.Click += delegate { BrowseReportImage("MeasurementReferenceImagePath"); };
            imageActions.Controls.Add(useBefore);
            imageActions.Controls.Add(useAfter);
            imageActions.Controls.Add(useDual);
            imageActions.Controls.Add(browse);
            layout.Controls.Add(imageActions, 0, layout.RowCount++);

            FlowLayoutPanel workflowActions = new FlowLayoutPanel();
            workflowActions.Dock = DockStyle.Fill;
            workflowActions.FlowDirection = FlowDirection.LeftToRight;
            workflowActions.WrapContents = true;
            workflowActions.Padding = new Padding(0, 8, 0, 8);

            Button start = CreateButton("2. Start Guided Measurements", true);
            start.Size = new Size(235, 42);
            start.Click += delegate { ShowGuidedBikeMetricCapture(); };
            Button review = CreateButton("3. Review Measurements", false);
            review.Size = new Size(205, 42);
            review.Click += ReviewMetrics_Click;
            Button calibration = CreateButton("Calibration & Accuracy Test", false);
            calibration.Size = new Size(215, 42);
            calibration.Click += ShowTrackingCalibrationAccuracy;
            Button edit = CreateButton("Open Bike Metrics", false);
            edit.Size = new Size(175, 42);
            edit.Click += delegate { SelectWorkspaceTab("Bike Metrics"); };
            workflowActions.Controls.Add(start);
            workflowActions.Controls.Add(review);
            workflowActions.Controls.Add(calibration);
            workflowActions.Controls.Add(edit);
            layout.Controls.Add(workflowActions, 0, layout.RowCount++);

            Label note = new Label();
            note.Text = "The guide assists with point order and calculations; you remain in control of point placement and can drag points to fine-tune them. All original Video Studio drawing and measurement tools remain available.";
            note.Dock = DockStyle.Fill;
            note.Height = 64;
            note.ForeColor = Color.FromArgb(92, 104, 98);
            note.BackColor = Color.FromArgb(248, 252, 238);
            note.Padding = new Padding(12, 12, 12, 8);
            layout.Controls.Add(note, 0, layout.RowCount++);

            page.AutoScroll = true;
            page.Controls.Add(layout);
            return page;
        }

        private void ShowTrackingCalibrationAccuracy(object sender, EventArgs e)
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Calibration and Accuracy Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (TrackingCalibrationAccuracyForm form = new TrackingCalibrationAccuracyForm(
                currentSession.TrackingCalibrationReferenceName,
                currentSession.TrackingCalibrationKnownDimensionMm,
                currentSession.TrackingCalibrationPixelSpan,
                currentSession.TrackingCalibrationTestOneMm,
                currentSession.TrackingCalibrationTestTwoMm,
                currentSession.TrackingCalibrationTestThreeMm))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                currentSession.TrackingCalibrationReferenceName = form.ReferenceName;
                currentSession.TrackingCalibrationKnownDimensionMm = form.KnownDimensionMm;
                currentSession.TrackingCalibrationPixelSpan = form.PixelSpan;
                currentSession.TrackingCalibrationTestOneMm = form.TestOneMm;
                currentSession.TrackingCalibrationTestTwoMm = form.TestTwoMm;
                currentSession.TrackingCalibrationTestThreeMm = form.TestThreeMm;
                currentSession.TrackingCalibrationAccuracySummary = form.AccuracySummary;
                SaveCurrentSession();
                UpdateSaveHint("Calibration accuracy test saved with its repeatability and confidence result.");
            }
        }

        private void ShowAssistedMeasurementAccuracyReview(object sender, EventArgs e)
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Assisted Accuracy Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int score;
            string scoreText;
            string summary = BuildAssistedMeasurementAccuracySummary(out score, out scoreText);
            bool approved = !string.IsNullOrWhiteSpace(currentSession.AssistedMeasurementAccuracyApprovedUtc);
            using (AssistedMeasurementAccuracyReviewForm form = new AssistedMeasurementAccuracyReviewForm(currentSession.DisplayName, scoreText, summary, currentSession.AssistedMeasurementAccuracyNotes, approved))
            {
                if (form.ShowDialog(this) != DialogResult.OK || !form.Approved)
                    return;

                currentSession.AssistedMeasurementAccuracySummary = scoreText + Environment.NewLine + summary;
                currentSession.AssistedMeasurementAccuracyNotes = form.ReviewNotes;
                currentSession.AssistedMeasurementAccuracyApprovedUtc = DateTime.UtcNow.ToString("o", System.Globalization.CultureInfo.InvariantCulture);
                AddTimelineEvent("Approval", "Assisted measurement accuracy review approved");
                SaveCurrentSession();
                RefreshCombinedMeasurementReview();
                UpdateSaveHint("Assisted measurement accuracy review approved and saved to the client session.");
            }
        }

        private void ShowBikeSizing(object sender, EventArgs e)
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Bike Sizing", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Compare with the final position if it has been measured, otherwise the starting one.
            string x = GetMeasurementText("HandlebarXAfter"), y = GetMeasurementText("HandlebarYAfter"), label = "final";
            if (string.IsNullOrWhiteSpace(x) && string.IsNullOrWhiteSpace(y))
            {
                x = GetMeasurementText("HandlebarXBefore");
                y = GetMeasurementText("HandlebarYBefore");
                label = "starting";
            }
            using (BikeSizingForm form = new BikeSizingForm(currentSession, x, y, label))
            {
                form.ShowDialog(this);
                if (!form.Changed)
                    return;
                AddTimelineEvent("Measurements", "Bike sizing estimate saved");
                SaveCurrentSession();
                UpdateSaveHint("Rider measurements and the bike sizing estimate were saved to the client session.");
            }
        }

        private void ShowMeasurementRepeatabilityLab(object sender, EventArgs e)
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Repeatability Lab", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (MeasurementRepeatabilityLabForm form = new MeasurementRepeatabilityLabForm(currentSession.MeasurementRepeatabilityChecks))
            {
                form.ShowDialog(this);
                if (!form.Changed)
                    return;
                currentSession.MeasurementRepeatabilityChecks = form.Checks;
                AddTimelineEvent("Measurements", "Repeatability checks saved");
                SaveCurrentSession();
                RefreshCombinedMeasurementReview();
                UpdateSaveHint("Repeatability checks saved to the client session.");
            }
        }

        private string BuildAssistedMeasurementAccuracySummary(out int score, out string scoreText)
        {
            string[] keys = new string[] { "SaddleHeight", "SaddleSetback", "EffSeatTubeAngle", "SaddleTipToGripReach", "GripDrop", "HandlebarX", "HandlebarY", "HandlebarReach", "HandlebarDrop", "HandlebarStack", "HandlebarStackReach", "BarReach", "FrameStack", "FrameReach", "CrankLength", "Wheelbase", "KneeAngle", "HipAngle", "AnkleAngle", "TorsoAngle", "ShoulderAngle" };
            string[] labels = new string[] { "Saddle height", "Saddle setback", "Eff. seat tube angle", "Grip reach", "Grip drop", "BB to grip reach", "BB to grip stack", "Handlebar reach", "Handlebar drop", "Handlebar stack", "Handlebar reach (BB)", "Bar reach", "Frame stack", "Frame reach", "Crank length", "Wheelbase", "Knee angle", "Hip angle", "Ankle angle", "Body reach", "Back angle" };
            double[] minimums = new double[] { 450, -180, 65, 250, -250, 150, 400, 200, -300, 450, 300, 20, 450, 330, 130, 700, 90, 25, 40, 0, 5 };
            double[] maximums = new double[] { 950, 180, 85, 900, 150, 900, 950, 900, 350, 950, 650, 160, 700, 500, 220, 1300, 175, 150, 160, 120, 85 };
            double[] maxChanges = new double[] { 60, 50, 5, 100, 80, 100, 100, 100, 100, 80, 80, 40, 60, 40, 30, 100, 20, 20, 25, 30, 20 };

            int warnings = 0;
            int complete = 0;
            System.Text.StringBuilder text = new System.Text.StringBuilder();
            text.AppendLine("MEASUREMENT                 BEFORE       AFTER        QUALITY");
            text.AppendLine("──────────────────────────────────────────────────────────────");
            for (int index = 0; index < keys.Length; index++)
            {
                string beforeText = GetMeasurementText(keys[index] + "Before");
                string afterText = GetMeasurementText(keys[index] + "After");
                double before;
                double after;
                string quality;
                bool hasBefore = TryParseMeasurementNumber(beforeText, out before);
                bool hasAfter = TryParseMeasurementNumber(afterText, out after);
                if (!hasBefore && !hasAfter)
                    quality = "OPTIONAL / NOT RECORDED";
                else if (!hasBefore || !hasAfter)
                {
                    quality = "CHECK: incomplete pair";
                    warnings++;
                }
                else
                {
                    complete++;
                    bool rangeWarning = before < minimums[index] || before > maximums[index] || after < minimums[index] || after > maximums[index];
                    bool changeWarning = Math.Abs(after - before) > maxChanges[index];
                    if (rangeWarning)
                    {
                        quality = "CHECK: broad range";
                        warnings++;
                    }
                    else if (changeWarning)
                    {
                        quality = "CHECK: large change";
                        warnings++;
                    }
                    else
                        quality = "PASS";
                }
                text.AppendLine(labels[index].PadRight(28) + DisplayReviewValue(beforeText).PadRight(13) + DisplayReviewValue(afterText).PadRight(13) + quality);
            }

            text.AppendLine();
            text.AppendLine("CALIBRATION, TRACKING, AND EVIDENCE");
            bool calibrated = !string.IsNullOrWhiteSpace(currentSession.TrackingCalibrationAccuracySummary);
            bool trackingReviewed = !string.IsNullOrWhiteSpace(currentSession.TrackingQualityReviewSummary);
            bool hasTracking = !string.IsNullOrWhiteSpace(currentSession.ShortClipTrackingBeforeSummary) || !string.IsNullOrWhiteSpace(currentSession.ShortClipTrackingAfterSummary);
            text.AppendLine((calibrated ? "PASS  " : "CHECK ") + "Known-dimension calibration and repeatability test");
            text.AppendLine((trackingReviewed ? "PASS  " : "CHECK ") + "Camera and tracking quality review");
            text.AppendLine((hasTracking ? "PASS  " : "INFO  ") + "Short-clip tracking evidence");
            if (!calibrated) warnings++;
            if (!trackingReviewed) warnings++;

            score = Math.Max(0, 100 - warnings * 10 - (complete == 0 ? 30 : 0));
            string tier = score >= 90 ? "HIGH CONFIDENCE" : score >= 70 ? "REVIEW ADVISED" : "INCOMPLETE / VERIFY";
            scoreText = "Quality score " + score.ToString() + "/100 · " + tier;
            text.AppendLine();
            text.AppendLine("This score is a transparent workflow-quality check, not a guarantee of measurement accuracy or a diagnosis.");
            text.AppendLine("Verify warnings with Video Studio's playback and drawing tools before approving the report.");
            return text.ToString();
        }

        private TabPage BuildBikeMetricsTab()
        {
            TabPage page = NewTab("Bike Metrics");
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.Padding = new Padding(24, 22, 24, 18);
            table.ColumnCount = 5;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));

            AddMeasurementReferenceImageControls(table);
            AddBikeMetricsWorkflowGuide(table);

            FlowLayoutPanel reviewActions = new FlowLayoutPanel();
            reviewActions.Dock = DockStyle.Fill;
            reviewActions.FlowDirection = FlowDirection.LeftToRight;
            reviewActions.Padding = new Padding(0, 0, 0, 8);

            Button reviewMetrics = CreateButton("Review Measurement Quality", true);
            reviewMetrics.Size = new Size(210, 34);
            reviewMetrics.Click += ReviewMetrics_Click;
            reviewActions.Controls.Add(reviewMetrics);

            Button sizing = CreateButton("Bike Sizing", false);
            sizing.Size = new Size(130, 34);
            sizing.Click += ShowBikeSizing;
            reviewActions.Controls.Add(sizing);

            Label reviewHint = new Label();
            reviewHint.Text = "Checks missing key bike metrics and flags values that may be worth reviewing before generating reports.";
            reviewHint.AutoSize = true;
            reviewHint.Margin = new Padding(12, 8, 0, 0);
            reviewHint.ForeColor = Color.FromArgb(92, 104, 98);
            reviewActions.Controls.Add(reviewHint);

            int reviewRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            table.Controls.Add(reviewActions, 0, reviewRow);
            table.SetColumnSpan(reviewActions, 5);

            AddBikeMetricHeader(table);
            // Retül definitions (1.42.0). The grip point is the trough of the hood: the lowest point of its top, where the hand sits.
            AddBikeMetricRow(table, "Saddle height", "BB centre → centre of the saddle (middle of its top), along the seat tube line.", "SaddleHeight");
            AddBikeMetricRow(table, "Saddle setback", "BB centre → saddle tip, horizontal. − = saddle tip behind the BB.", "SaddleSetback");
            AddBikeMetricRow(table, "Eff. seat tube angle", "BB centre → centre of the saddle, angle to horizontal (°).", "EffSeatTubeAngle");
            AddBikeMetricRow(table, "Grip reach", "Saddle tip → trough of the grip (lowest point of the hood's top), horizontal.", "SaddleTipToGripReach");
            AddBikeMetricRow(table, "Grip drop", "Saddle centre → trough of the grip, vertical. − = grip below the saddle.", "GripDrop");
            AddBikeMetricRow(table, "BB to grip reach", "BB centre → trough of the grip, horizontal.", "HandlebarX");
            AddBikeMetricRow(table, "BB to grip stack", "BB centre → trough of the grip, vertical (Cassette extra, used by Bike Sizing).", "HandlebarY");
            AddBikeMetricRow(table, "Handlebar reach", "Saddle tip → top of the bar, horizontal.", "HandlebarReach");
            AddBikeMetricRow(table, "Handlebar drop", "Saddle centre → top of the bar, vertical. − = bar below the saddle.", "HandlebarDrop");
            AddBikeMetricRow(table, "Handlebar stack", "BB centre → centre of the bar at the stem, vertical.", "HandlebarStack");
            AddBikeMetricRow(table, "Handlebar reach (BB)", "BB centre → centre of the bar at the stem, horizontal.", "HandlebarStackReach");
            AddBikeMetricRow(table, "Bar reach", "Centre of the bar → trough of the grip, horizontal.", "BarReach");
            AddBikeMetricRow(table, "Frame stack", "BB centre → centre of the top of the head tube, vertical (frame maker's geometry chart).", "FrameStack");
            AddBikeMetricRow(table, "Frame reach", "BB centre → centre of the top of the head tube, horizontal (frame maker's geometry chart).", "FrameReach");
            AddBikeMetricRow(table, "Crank length", "Crank center → pedal spindle.", "CrankLength");
            AddBikeMetricRow(table, "Wheelbase", "Rear axle center → front axle center, measured horizontally.", "Wheelbase");
            AddBikeMetricRow(table, "Cleat position", "Shoe/cleat reference point → cleat center.", "CleatPosition");

            Label hint = new Label();
            hint.Text = "Enter the unit with the value (for example, 742 mm). Use Assist when you want guided image measurement, or enter values manually after measuring in Video Studio.";
            hint.Dock = DockStyle.Fill;
            hint.ForeColor = Color.FromArgb(92, 104, 98);
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            table.Controls.Add(hint, 0, row);
            table.SetColumnSpan(hint, 5);

            page.AutoScroll = true;
            page.Controls.Add(table);
            return page;
        }

        private void AddBikeMetricsWorkflowGuide(TableLayoutPanel table)
        {
            GroupBox guide = new GroupBox();
            guide.Text = "Bike Metrics workflow";
            guide.Dock = DockStyle.Fill;
            guide.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            guide.ForeColor = Color.FromArgb(37, 48, 43);
            guide.Padding = new Padding(12, 8, 12, 12);

            TableLayoutPanel guideTable = new TableLayoutPanel();
            guideTable.Dock = DockStyle.Fill;
            guideTable.ColumnCount = 2;
            guideTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            guideTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddBikeMetricsWorkflowGuideRow(guideTable, "1. Open video tools", "Use Video Studio to open Before, After, or Before + After in the full analysis workspace.");
            AddBikeMetricsWorkflowGuideRow(guideTable, "2. Save evidence", "Save screenshots, exports, or short clips into the active session Analysis Captures folder.");
            AddBikeMetricsWorkflowGuideRow(guideTable, "3. Record numbers", "Enter the final Before/After values here, or use Assist with the measurement reference image.");
            AddBikeMetricsWorkflowGuideRow(guideTable, "4. Review report", "Use Review Metrics, then Preview/Generate so the report reflects the saved client session.");

            guide.Controls.Add(guideTable);

            int guideRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 156));
            table.Controls.Add(guide, 0, guideRow);
            table.SetColumnSpan(guide, 5);
        }

        private void AddBikeMetricsWorkflowGuideRow(TableLayoutPanel table, string labelText, string instructions)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

            Label label = FieldLabel(labelText);
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(60, 145, 76);

            Label instructionLabel = FieldLabel(instructions);
            instructionLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            instructionLabel.ForeColor = Color.FromArgb(74, 87, 81);

            table.Controls.Add(label, 0, row);
            table.Controls.Add(instructionLabel, 1, row);
        }

        private TabPage BuildBodyAnglesTab()
        {
            TabPage page = NewTab("Body Angles");
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.Padding = new Padding(24, 22, 24, 18);
            table.ColumnCount = 3;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            AddMeasurementHeader(table);
            AddMeasurementRow(table, "Knee angle", "KneeAngle");
            AddMeasurementRow(table, "Hip angle", "HipAngle");
            AddMeasurementRow(table, "Ankle angle", "AnkleAngle");
            AddMeasurementRow(table, "Body reach", "TorsoAngle");
            AddMeasurementRow(table, "Back angle", "ShoulderAngle");

            Label guidance = new Label();
            guidance.Text = "Recommended process: save matching paused side-view frames, use automatic rider tracking to suggest editable joint points, confirm each point, then keep Video Studio tools available for any precision check.";
            guidance.Dock = DockStyle.Fill;
            guidance.ForeColor = Color.FromArgb(92, 104, 98);
            guidance.Padding = new Padding(0, 12, 0, 4);
            int guidanceRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            table.Controls.Add(guidance, 0, guidanceRow);
            table.SetColumnSpan(guidance, 3);

            AddBodyAngleGuide(table);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = true;

            Button capturePosition = CreateButton("Capture Position", true);
            capturePosition.Size = new Size(170, 38);
            capturePosition.Click += delegate { ShowPositionCapture(); };
            Button guidedBefore = CreateButton("Track Before Rider", true);
            guidedBefore.Size = new Size(180, 38);
            guidedBefore.Click += delegate { ShowGuidedRiderMeasurements("BeforeReportImagePath", "Before"); };
            Button guidedAfter = CreateButton("Track After Rider", true);
            guidedAfter.Size = new Size(175, 38);
            guidedAfter.Click += delegate { ShowGuidedRiderMeasurements("AfterReportImagePath", "After"); };
            Button compareTracking = CreateButton("Compare Before + After", true);
            compareTracking.Size = new Size(205, 38);
            compareTracking.Click += ShowRiderTrackingComparison;
            Button shortBefore = CreateButton("Track Short Before Clip", false);
            shortBefore.Size = new Size(195, 38);
            shortBefore.Click += delegate { ShowShortClipTracking("Before"); };
            Button shortAfter = CreateButton("Track Short After Clip", false);
            shortAfter.Size = new Size(190, 38);
            shortAfter.Click += delegate { ShowShortClipTracking("After"); };
            Button pedalCycle = CreateButton("Review Complete Pedal Cycle", true);
            pedalCycle.Size = new Size(220, 38);
            pedalCycle.Click += ShowPedalCycleReview;
            Button trackingQuality = CreateButton("Camera & Tracking Quality", false);
            trackingQuality.Size = new Size(210, 38);
            trackingQuality.Click += ShowTrackingQualityReview;

            Button measureBefore = CreateButton("Measure Before Video", false);
            measureBefore.Size = new Size(170, 38);
            measureBefore.Click += delegate { StartBodyAngleGuide("BeforeVideoPath"); };
            Button measureAfter = CreateButton("Measure After Video", true);
            measureAfter.Size = new Size(170, 38);
            measureAfter.Click += delegate { StartBodyAngleGuide("AfterVideoPath"); };
            Button reviewQuality = CreateButton("Review Measurement Quality", false);
            reviewQuality.Size = new Size(210, 38);
            reviewQuality.Click += ReviewMetrics_Click;
            actions.Controls.Add(capturePosition);
            actions.Controls.Add(guidedBefore);
            actions.Controls.Add(guidedAfter);
            actions.Controls.Add(compareTracking);
            actions.Controls.Add(shortBefore);
            actions.Controls.Add(shortAfter);
            actions.Controls.Add(pedalCycle);
            actions.Controls.Add(trackingQuality);
            actions.Controls.Add(measureBefore);
            actions.Controls.Add(measureAfter);
            actions.Controls.Add(reviewQuality);

            int actionRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 178));
            table.Controls.Add(actions, 0, actionRow);
            table.SetColumnSpan(actions, 3);

            page.AutoScroll = true;
            page.Controls.Add(table);
            return page;
        }

        private void ShowGuidedRiderMeasurements(string imageKey, string defaultSide)
        {
            string path = ResolveMeasurementSourceImage("Rider", defaultSide, imageKey);
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show(this,
                    "No saved " + defaultSide + " image was found for this fit session.\n\n" +
                    "Open the client’s video, pause on a clear side-view frame, click Save Image, and choose " + defaultSide + ". Then return here and try again.",
                    "Guided Rider Measurements", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string outputFolder = GetSessionMeasurementEvidenceFolderPath("Rider", defaultSide);
            using (RiderBodyGuidedMeasurementForm form = new RiderBodyGuidedMeasurementForm(path, defaultSide, outputFolder))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                foreach (KeyValuePair<string, string> measurement in form.ResultValues)
                {
                    string key = measurement.Key + form.ResultSide;
                    if (measurementBoxes.ContainsKey(key))
                        measurementBoxes[key].Text = measurement.Value;
                }

                if (!string.IsNullOrWhiteSpace(form.AnnotatedImagePath) && imageBoxes.ContainsKey("MeasurementReferenceImagePath"))
                {
                    imageBoxes["MeasurementReferenceImagePath"].Text = form.AnnotatedImagePath;
                    chkShowMeasurementReferenceImageInReport.Checked = true;
                }

                SaveCurrentSession();
                UpdateSaveHint("Tracked rider measurements and annotated report image saved to " + form.ResultSide.ToLowerInvariant() + ".");
            }
        }

        private void ShowRiderTrackingComparison(object sender, EventArgs e)
        {
            string beforePath = ResolveSessionReportImage("BeforeReportImagePath");
            string afterPath = ResolveSessionReportImage("AfterReportImagePath");
            if (!File.Exists(beforePath) || !File.Exists(afterPath))
            {
                MessageBox.Show(this,
                    "Saved Before and After images are both needed for this comparison.\n\n" +
                    "For either missing side, pause its client video on a clear side-view frame, click Save Image, and choose Before or After. Then return here and try again.",
                    "Before / After Rider Tracking", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (RiderTrackingComparisonForm form = new RiderTrackingComparisonForm(beforePath, afterPath, GetSessionReportImagesFolderPath()))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                ApplyTrackedValues(form.BeforeValues, "Before");
                ApplyTrackedValues(form.AfterValues, "After");
                if (!string.IsNullOrWhiteSpace(form.ComparisonImagePath))
                {
                    imageBoxes["SideBySideReportImagePath"].Text = form.ComparisonImagePath;
                    imageBoxes["MeasurementReferenceImagePath"].Text = form.ComparisonImagePath;
                    chkShowSideBySideImageInReport.Checked = true;
                    chkShowMeasurementReferenceImageInReport.Checked = true;
                }
                SaveCurrentSession();
                UpdateSaveHint("Approved Before / After rider measurements and comparison image saved to this fit session.");
            }
        }

        private void ApplyTrackedValues(Dictionary<string, string> values, string side)
        {
            if (values == null)
                return;
            foreach (KeyValuePair<string, string> measurement in values)
            {
                string key = measurement.Key + side;
                if (measurementBoxes.ContainsKey(key))
                    measurementBoxes[key].Text = measurement.Value;
            }
        }

        private void ShowShortClipTracking(string side)
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Short-Clip Rider Tracking", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string videoKey = side + "VideoPath";
            if (!mediaBoxes.ContainsKey(videoKey) || !File.Exists(mediaBoxes[videoKey].Text))
            {
                MessageBox.Show(this, "Choose or record the " + side + " video first. Open it in Video Studio, select a short pedaling zone, and save 3–12 evenly spaced checkpoint images.", "Short-Clip Rider Tracking", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose 3–12 " + side + " checkpoint images in time order";
                dialog.Filter = "Rider checkpoint images|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*";
                dialog.Multiselect = true;
                Directory.CreateDirectory(GetSessionReportImagesFolderPath());
                dialog.InitialDirectory = GetSessionReportImagesFolderPath();
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                if (dialog.FileNames.Length < 3 || dialog.FileNames.Length > 12)
                {
                    MessageBox.Show(this, "Select between 3 and 12 checkpoint images from one short clip.", "Short-Clip Rider Tracking", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string[] orderedFrames = (string[])dialog.FileNames.Clone();
                Array.Sort(orderedFrames, delegate(string left, string right)
                {
                    return StringComparer.CurrentCultureIgnoreCase.Compare(Path.GetFileName(left), Path.GetFileName(right));
                });
                using (ShortClipRiderTrackingForm form = new ShortClipRiderTrackingForm(orderedFrames, GetSessionReportImagesFolderPath(), side))
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                        return;
                    ApplyTrackedValues(form.ResultValues, side);
                    if (string.Equals(side, "Before", StringComparison.OrdinalIgnoreCase))
                    {
                        currentSession.ShortClipTrackingBeforeSummary = form.TrackingSummary;
                        currentSession.ShortClipTrackingBeforeEvidencePath = form.EvidenceImagePath;
                    }
                    else
                    {
                        currentSession.ShortClipTrackingAfterSummary = form.TrackingSummary;
                        currentSession.ShortClipTrackingAfterEvidencePath = form.EvidenceImagePath;
                    }
                    if (!string.IsNullOrWhiteSpace(form.EvidenceImagePath))
                    {
                        imageBoxes["MeasurementReferenceImagePath"].Text = form.EvidenceImagePath;
                        chkShowMeasurementReferenceImageInReport.Checked = true;
                    }
                    AddTimelineEvent("Measurements", side + " short-clip tracking reviewed and saved");
                    SaveCurrentSession();
                    UpdateSaveHint(side + " short-clip tracking saved with accepted motion ranges and correction history.");
                }
            }
        }

        // Pick a clip and a few steady seconds, pull frames out automatically, review the joints,
        // and file the result as a named position in the fit log.
        private void ShowPositionCapture()
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Capture Position", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string suggestedClip = string.Empty;
            if (mediaBoxes.ContainsKey("AfterVideoPath") && File.Exists(mediaBoxes["AfterVideoPath"].Text))
                suggestedClip = mediaBoxes["AfterVideoPath"].Text;
            else if (mediaBoxes.ContainsKey("BeforeVideoPath") && File.Exists(mediaBoxes["BeforeVideoPath"].Text))
                suggestedClip = mediaBoxes["BeforeVideoPath"].Text;

            int nextSequence = 1;
            if (currentSession.FitPositions != null)
                foreach (FitPositionRecord existing in currentSession.FitPositions)
                    nextSequence = Math.Max(nextSequence, existing.Sequence + 1);

            Directory.CreateDirectory(GetSessionReportImagesFolderPath());
            using (PositionCaptureForm capture = new PositionCaptureForm(suggestedClip, "Position " + nextSequence.ToString(), GetSessionReportImagesFolderPath()))
            {
                if (capture.ShowDialog(this) != DialogResult.OK)
                    return;

                using (ShortClipRiderTrackingForm review = new ShortClipRiderTrackingForm(capture.Frames, GetSessionReportImagesFolderPath(), capture.Side, capture.PedalTurn))
                {
                    if (review.ShowDialog(this) != DialogResult.OK)
                        return;

                    bool baseline = capture.Phase == "Baseline";
                    bool isFinal = capture.Phase == "Final";
                    if (currentSession.FitPositions == null)
                        currentSession.FitPositions = new List<FitPositionRecord>();
                    if (isFinal)
                        foreach (FitPositionRecord existing in currentSession.FitPositions)
                            existing.IsFinal = false;

                    Dictionary<string, string> angles = review.ResultValues ?? new Dictionary<string, string>();
                    string notes = capture.Notes;
                    if (!string.IsNullOrWhiteSpace(review.TrackingSummary))
                        notes = (string.IsNullOrWhiteSpace(notes) ? string.Empty : notes + " | ") + review.TrackingSummary;

                    FitPositionRecord position = new FitPositionRecord
                    {
                        Id = Guid.NewGuid(),
                        Sequence = nextSequence,
                        Name = capture.PositionName,
                        Phase = capture.Phase,
                        ChangeNotes = notes,
                        CapturedUtc = DateTime.UtcNow,
                        IsFinal = isFinal,
                        VideoPath = capture.VideoPath,
                        ImagePath = review.EvidenceImagePath,
                        SaddleHeight = baseline ? currentSession.SaddleHeightBefore : currentSession.SaddleHeightAfter,
                        SaddleSetback = baseline ? currentSession.SaddleSetbackBefore : currentSession.SaddleSetbackAfter,
                        SaddleTipToGripReach = baseline ? currentSession.SaddleTipToGripReachBefore : currentSession.SaddleTipToGripReachAfter,
                        HandlebarX = baseline ? currentSession.HandlebarXBefore : currentSession.HandlebarXAfter,
                        HandlebarY = baseline ? currentSession.HandlebarYBefore : currentSession.HandlebarYAfter,
                        KneeAngle = AngleValue(angles, "KneeAngle"),
                        HipAngle = AngleValue(angles, "HipAngle"),
                        AnkleAngle = AngleValue(angles, "AnkleAngle"),
                        BodyReach = AngleValue(angles, "TorsoAngle"),
                        BackAngle = AngleValue(angles, "ShoulderAngle")
                    };
                    currentSession.FitPositions.Add(position);
                    AddTimelineEvent("Measurements", "Captured position " + position.Name + " (" + position.Phase + ")");
                    SaveCurrentSession();
                    UpdateSaveHint("Saved position \"" + position.Name + "\" to the fit log with knee, hip, ankle, body reach and back angles.");
                }
            }
        }

        private static string AngleValue(Dictionary<string, string> values, string key)
        {
            string value;
            return values.TryGetValue(key, out value) ? value : string.Empty;
        }

        private void ShowPedalCycleReview(object sender, EventArgs e)
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Pedal-Cycle Measurement Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult sideChoice = MessageBox.Show(this,
                "Which complete pedal cycle do you want to review?\n\nYes = Before\nNo = After",
                "Pedal-Cycle Measurement Review", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (sideChoice == DialogResult.Cancel)
                return;
            string side = sideChoice == DialogResult.Yes ? "Before" : "After";
            string videoKey = side + "VideoPath";
            if (!mediaBoxes.ContainsKey(videoKey) || !File.Exists(mediaBoxes[videoKey].Text))
            {
                MessageBox.Show(this, "Choose or record the " + side + " video first. In Video Studio, isolate one complete pedal turn and save 6–16 evenly spaced checkpoint images.", "Pedal-Cycle Measurement Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                Directory.CreateDirectory(GetSessionReportImagesFolderPath());
                dialog.Title = "Choose 6–16 " + side + " images covering one complete pedal turn";
                dialog.Filter = "Pedal-cycle checkpoint images|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*";
                dialog.Multiselect = true;
                dialog.InitialDirectory = GetSessionReportImagesFolderPath();
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                if (dialog.FileNames.Length < 6 || dialog.FileNames.Length > 16)
                {
                    MessageBox.Show(this, "Select between 6 and 16 ordered images covering one complete pedal turn.", "Pedal-Cycle Measurement Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string[] orderedFrames = (string[])dialog.FileNames.Clone();
                Array.Sort(orderedFrames, delegate(string left, string right)
                {
                    return StringComparer.CurrentCultureIgnoreCase.Compare(Path.GetFileName(left), Path.GetFileName(right));
                });
                using (ShortClipRiderTrackingForm form = new ShortClipRiderTrackingForm(orderedFrames, GetSessionReportImagesFolderPath(), side, true))
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                        return;
                    ApplyTrackedValues(form.ResultValues, side);
                    if (side == "Before")
                    {
                        currentSession.PedalCycleBeforeSummary = form.TrackingSummary;
                        currentSession.PedalCycleBeforeEvidencePath = form.EvidenceImagePath;
                        currentSession.SmartMeasurementBeforeSummary = form.SmartFrameSummary;
                        currentSession.SmartMeasurementBeforeEvidencePath = form.SmartFrameEvidencePath;
                        currentSession.PedalCycleTrendBeforeSummary = form.TrendSummary;
                        currentSession.PedalCycleTrendBeforeEvidencePath = form.TrendEvidencePath;
                    }
                    else
                    {
                        currentSession.PedalCycleAfterSummary = form.TrackingSummary;
                        currentSession.PedalCycleAfterEvidencePath = form.EvidenceImagePath;
                        currentSession.SmartMeasurementAfterSummary = form.SmartFrameSummary;
                        currentSession.SmartMeasurementAfterEvidencePath = form.SmartFrameEvidencePath;
                        currentSession.PedalCycleTrendAfterSummary = form.TrendSummary;
                        currentSession.PedalCycleTrendAfterEvidencePath = form.TrendEvidencePath;
                    }
                    if (!string.IsNullOrWhiteSpace(form.EvidenceImagePath))
                    {
                        imageBoxes["MeasurementReferenceImagePath"].Text = form.EvidenceImagePath;
                        chkShowMeasurementReferenceImageInReport.Checked = true;
                    }
                    AddTimelineEvent("Measurements", side + " pedal-cycle review saved");
                    SaveCurrentSession();
                    UpdateSaveHint(side + " pedal-cycle positions, angle trend chart, and five smart measurement frames saved to this fit session.");
                }
            }
        }

        private void ShowTrackingQualityReview(object sender, EventArgs e)
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Create or open a client fit session first.", "Tracking Quality", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string beforePath = imageBoxes.ContainsKey("BeforeReportImagePath") ? imageBoxes["BeforeReportImagePath"].Text : string.Empty;
            string afterPath = imageBoxes.ContainsKey("AfterReportImagePath") ? imageBoxes["AfterReportImagePath"].Text : string.Empty;
            if (!File.Exists(beforePath) || !File.Exists(afterPath))
            {
                MessageBox.Show(this, "Choose matching Before and After report images first. Use clear side-view frames from the same camera position.", "Tracking Quality", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (TrackingQualityReviewForm form = new TrackingQualityReviewForm(beforePath, afterPath))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                currentSession.TrackingQualityReviewSummary = form.ReviewSummary;
                SaveCurrentSession();
                UpdateSaveHint("Camera and tracking quality review saved to this fit session.");
            }
        }

        private void AddBodyAngleGuide(TableLayoutPanel table)
        {
            GroupBox guide = new GroupBox();
            guide.Text = "Body angle guide";
            guide.Dock = DockStyle.Fill;
            guide.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            guide.ForeColor = Color.FromArgb(37, 48, 43);
            guide.Padding = new Padding(12, 8, 12, 12);

            TableLayoutPanel guideTable = new TableLayoutPanel();
            guideTable.Dock = DockStyle.Fill;
            guideTable.ColumnCount = 2;
            guideTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            guideTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddBodyAngleGuideRow(guideTable, "Knee angle", "Click hip -> knee -> ankle. Use bottom of the pedal stroke for leg extension.");
            AddBodyAngleGuideRow(guideTable, "Hip angle", "Click shoulder/torso point -> hip -> knee. Use the same crank position before and after.");
            AddBodyAngleGuideRow(guideTable, "Ankle angle", "Click knee -> ankle -> toe/forefoot. Keep frame timing consistent.");
            AddBodyAngleGuideRow(guideTable, "Body reach", "Use the rider contact points to record how stretched the rider looks on the bike.");
            AddBodyAngleGuideRow(guideTable, "Back angle", "Use the hip-to-shoulder/back line to describe posture and back position.");

            guide.Controls.Add(guideTable);

            int guideRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            table.Controls.Add(guide, 0, guideRow);
            table.SetColumnSpan(guide, 3);
        }

        private void AddBodyAngleGuideRow(TableLayoutPanel table, string labelText, string instructions)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

            Label label = FieldLabel(labelText);
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(60, 145, 76);

            Label instructionLabel = FieldLabel(instructions);
            instructionLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            instructionLabel.ForeColor = Color.FromArgb(74, 87, 81);
            instructionLabel.Padding = new Padding(0, 0, 0, 0);

            table.Controls.Add(label, 0, row);
            table.Controls.Add(instructionLabel, 1, row);
        }

        private void RefreshCombinedMeasurementReview()
        {
            if (combinedMeasurementReview == null || combinedMeasurementReviewStatus == null)
                return;

            string[] bikeKeys = new string[] { "SaddleHeight", "SaddleSetback", "EffSeatTubeAngle", "SaddleTipToGripReach", "GripDrop", "HandlebarX", "HandlebarY", "HandlebarReach", "HandlebarDrop", "HandlebarStack", "HandlebarStackReach", "BarReach", "FrameStack", "FrameReach", "CrankLength", "Wheelbase", "CleatPosition" };
            string[] bikeLabels = new string[] { "Saddle height", "Saddle setback", "Eff. seat tube angle", "Grip reach", "Grip drop", "BB to grip reach", "BB to grip stack", "Handlebar reach", "Handlebar drop", "Handlebar stack", "Handlebar reach (BB)", "Bar reach", "Frame stack", "Frame reach", "Crank length", "Wheelbase", "Cleat position" };
            string[] riderKeys = new string[] { "KneeAngle", "HipAngle", "AnkleAngle", "TorsoAngle", "ShoulderAngle" };
            string[] riderLabels = new string[] { "Knee angle", "Hip angle", "Ankle angle", "Body reach", "Back angle" };

            int completePairs = 0;
            int partialPairs = 0;
            int missingPairs = 0;
            System.Text.StringBuilder text = new System.Text.StringBuilder();
            text.AppendLine("MEASUREMENT                     BEFORE          AFTER           CHANGE");
            text.AppendLine("────────────────────────────────────────────────────────────────────────");
            text.AppendLine("BIKE MEASUREMENTS");
            AppendCombinedMeasurementSection(text, bikeLabels, bikeKeys, ref completePairs, ref partialPairs, ref missingPairs);
            text.AppendLine();
            text.AppendLine("RIDER BODY MEASUREMENTS");
            AppendCombinedMeasurementSection(text, riderLabels, riderKeys, ref completePairs, ref partialPairs, ref missingPairs);

            List<string> notes = GetCombinedMeasurementReviewNotes();
            text.AppendLine();
            text.AppendLine("REVIEW NOTES");
            if (notes.Count == 0)
                text.AppendLine("✓ No broad quality warnings found. Confirm the results against your professional judgment.");
            else
            {
                foreach (string note in notes)
                    text.AppendLine("• " + note);
            }
            text.AppendLine();
            text.AppendLine(string.IsNullOrWhiteSpace(currentSession == null ? string.Empty : currentSession.AssistedMeasurementAccuracyApprovedUtc)
                ? "ASSISTED ACCURACY REVIEW: Not yet fitter-approved"
                : "ASSISTED ACCURACY REVIEW: Approved by fitter");
            if (currentSession != null && currentSession.MeasurementRepeatabilityChecks != null && currentSession.MeasurementRepeatabilityChecks.Count > 0)
            {
                text.AppendLine();
                text.AppendLine("REPEATABILITY CHECKS");
                foreach (MeasurementRepeatabilityCheck check in currentSession.MeasurementRepeatabilityChecks)
                    text.AppendLine("• " + check.Summary + (check.ApprovedForReport ? " [approved]" : " [session only]"));
            }

            combinedMeasurementReview.Text = text.ToString();
            string sessionName = currentSession == null ? "No active session" : currentSession.DisplayName;
            bool hasMeasurements = completePairs > 0 || partialPairs > 0;
            bool reviewReady = hasMeasurements && notes.Count == 0;
            combinedMeasurementReviewStatus.Text = sessionName + "   ·   Complete Before/After pairs: " + completePairs.ToString() + "   ·   Partial: " + partialPairs.ToString() + "   ·   Not recorded: " + missingPairs.ToString() + Environment.NewLine +
                (reviewReady ? "COMBINED VIEW READY — blank optional measurements are okay" : hasMeasurements ? "REVIEW THE NOTES BELOW BEFORE FINALIZING THE REPORT" : "ADD BIKE OR RIDER MEASUREMENTS TO BEGIN THE COMBINED REVIEW");
            combinedMeasurementReviewStatus.ForeColor = reviewReady ? Color.FromArgb(60, 145, 76) : Color.FromArgb(181, 118, 35);
            RefreshMeasurementReviewCards();

            if (currentSession == null)
            {
                measurementTrackingReviewStatus.Text = "Open or create a client fit session to begin.";
                measurementAssistedReviewStatus.Text = "Saved Before and After images will appear here.";
                measurementCorrectionReviewStatus.Text = "Corrections and repeatability checks are session-specific.";
                measurementConfidenceReviewStatus.Text = "Confidence and fitter approval require an active session.";
                return;
            }

            bool hasBeforeTracking = !string.IsNullOrWhiteSpace(currentSession.ShortClipTrackingBeforeSummary);
            bool hasAfterTracking = !string.IsNullOrWhiteSpace(currentSession.ShortClipTrackingAfterSummary);
            bool hasTrackingQuality = !string.IsNullOrWhiteSpace(currentSession.TrackingQualityReviewSummary);
            int completedValues = 0;
            foreach (TextBox box in measurementBoxes.Values)
            {
                if (!string.IsNullOrWhiteSpace(box.Text))
                    completedValues++;
            }
            int repeatabilityCount = currentSession.MeasurementRepeatabilityChecks == null ? 0 : currentSession.MeasurementRepeatabilityChecks.Count;
            bool calibrated = !string.IsNullOrWhiteSpace(currentSession.TrackingCalibrationAccuracySummary);
            bool approved = !string.IsNullOrWhiteSpace(currentSession.AssistedMeasurementAccuracyApprovedUtc);
            int confidenceScore;
            string confidenceText;
            BuildAssistedMeasurementAccuracySummary(out confidenceScore, out confidenceText);

            measurementTrackingReviewStatus.Text =
                (hasBeforeTracking ? "✓" : "□") + " Before   " +
                (hasAfterTracking ? "✓" : "□") + " After   " +
                (hasTrackingQuality ? "✓ Quality reviewed" : "□ Quality review");
            measurementAssistedReviewStatus.Text = completedValues.ToString() + " measurement values saved · use the session’s Before/After images directly.";
            measurementCorrectionReviewStatus.Text = repeatabilityCount == 0
                ? "Correct drifting points, then add a repeatability check when needed."
                : repeatabilityCount.ToString() + " repeatability check(s) saved · corrections remain fitter-controlled.";
            measurementConfidenceReviewStatus.Text =
                confidenceText + "   " + (calibrated ? "✓ Calibrated" : "□ Calibration") + "   " + (approved ? "✓ Approved" : "□ Fitter approval");
        }

        private void AppendCombinedMeasurementSection(System.Text.StringBuilder text, string[] labels, string[] keys, ref int completePairs, ref int partialPairs, ref int missingPairs)
        {
            for (int index = 0; index < keys.Length; index++)
            {
                string before = GetMeasurementText(keys[index] + "Before");
                string after = GetMeasurementText(keys[index] + "After");
                if (!string.IsNullOrWhiteSpace(before) && !string.IsNullOrWhiteSpace(after))
                    completePairs++;
                else if (!string.IsNullOrWhiteSpace(before) || !string.IsNullOrWhiteSpace(after))
                    partialPairs++;
                else
                    missingPairs++;

                string change = FormatMeasurementChange(before, after);
                text.AppendLine(labels[index].PadRight(31) + DisplayReviewValue(before).PadRight(16) + DisplayReviewValue(after).PadRight(16) + change);
            }
        }

        private void RefreshMeasurementReviewCards()
        {
            if (measurementReviewCards == null)
                return;
            measurementReviewCards.SuspendLayout();
            measurementReviewCards.Controls.Clear();

            AddMeasurementReviewCard("Saddle height", "SaddleHeight", "mm", true, 500, 900, 60, "Bike Metrics");
            AddMeasurementReviewCard("Saddle setback", "SaddleSetback", "mm", true, -120, 60, 50, "Bike Metrics");
            AddMeasurementReviewCard("Grip reach", "SaddleTipToGripReach", "mm", true, 350, 800, 80, "Bike Metrics");
            AddMeasurementReviewCard("Grip drop", "GripDrop", "mm", false, -250, 150, 80, "Bike Metrics");
            AddMeasurementReviewCard("BB to grip reach", "HandlebarX", "mm", true, 300, 700, 80, "Bike Metrics");
            AddMeasurementReviewCard("BB to grip stack", "HandlebarY", "mm", true, 400, 950, 80, "Bike Metrics");
            AddMeasurementReviewCard("Handlebar reach", "HandlebarReach", "mm", false, -500, 800, 100, "Bike Metrics");
            AddMeasurementReviewCard("Handlebar drop", "HandlebarDrop", "mm", false, -300, 300, 100, "Bike Metrics");
            AddMeasurementReviewCard("Crank length", "CrankLength", "mm", false, 140, 200, 25, "Bike Metrics");
            AddMeasurementReviewCard("Wheelbase", "Wheelbase", "mm", false, 750, 1400, 150, "Bike Metrics");
            AddMeasurementReviewCard("Cleat position", "CleatPosition", string.Empty, false, double.MinValue, double.MaxValue, double.MaxValue, "Bike Metrics");
            AddMeasurementReviewCard("Knee angle", "KneeAngle", "°", false, 90, 175, 20, "Body Angles");
            AddMeasurementReviewCard("Hip angle", "HipAngle", "°", false, 25, 150, 20, "Body Angles");
            AddMeasurementReviewCard("Ankle angle", "AnkleAngle", "°", false, 55, 175, 25, "Body Angles");
            AddMeasurementReviewCard("Body reach", "TorsoAngle", "°", false, 20, 180, 25, "Body Angles");
            AddMeasurementReviewCard("Back angle", "ShoulderAngle", "°", false, 5, 85, 20, "Body Angles");

            bool approved = currentSession != null && !string.IsNullOrWhiteSpace(currentSession.AssistedMeasurementAccuracyApprovedUtc);
            measurementApprovalStatus.Text = currentSession == null
                ? "Open a client fit session before approving measurements."
                : approved
                    ? "✓ FITTER APPROVED · Editing any measurement automatically requires renewed approval."
                    : "□ FITTER APPROVAL PENDING · Review warning cards, then approve the values used for this fit.";
            measurementApprovalStatus.ForeColor = approved ? Color.FromArgb(60, 145, 76) : Color.FromArgb(181, 118, 35);
            measurementApprovalButton.Text = approved ? "REVIEW APPROVAL" : "APPROVE MEASUREMENTS";
            measurementApprovalButton.Enabled = currentSession != null;
            measurementReviewCards.ResumeLayout();
            FitMeasurementReviewRows();
        }

        private void AddMeasurementReviewCard(string label, string key, string unit, bool required, double minimum, double maximum, double maximumChange, string editTab)
        {
            string before = GetMeasurementText(key + "Before");
            string after = GetMeasurementText(key + "After");
            string state;
            string detail;
            Color accent;
            GetMeasurementCardState(before, after, unit, required, minimum, maximum, maximumChange, out state, out detail, out accent);

            Panel card = new Panel();
            card.Size = new Size(238, 130);
            card.Margin = new Padding(6);
            card.Padding = new Padding(11, 9, 11, 8);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            Panel stripe = new Panel();
            stripe.Dock = DockStyle.Left;
            stripe.Width = 5;
            stripe.BackColor = accent;

            Label heading = new Label();
            heading.Text = label.ToUpperInvariant();
            heading.Dock = DockStyle.Top;
            heading.Height = 24;
            heading.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(37, 48, 43);

            Label values = new Label();
            values.Text = DisplayReviewValue(before) + "   →   " + DisplayReviewValue(after);
            values.Dock = DockStyle.Top;
            values.Height = 30;
            values.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            values.ForeColor = Color.FromArgb(24, 31, 29);

            Label review = new Label();
            review.Text = state + " · " + detail;
            review.Dock = DockStyle.Fill;
            review.Font = new Font("Segoe UI", 8.5F);
            review.ForeColor = accent;
            review.AutoEllipsis = true;

            Button edit = CreateButton("EDIT", false);
            edit.Dock = DockStyle.Bottom;
            edit.Height = 28;
            edit.Tag = editTab;
            edit.Click += delegate(object sender, EventArgs e)
            {
                Button clicked = sender as Button;
                SelectWorkspaceTab(Convert.ToString(clicked == null ? editTab : clicked.Tag));
            };

            card.Controls.Add(review);
            card.Controls.Add(values);
            card.Controls.Add(heading);
            card.Controls.Add(edit);
            card.Controls.Add(stripe);
            measurementReviewCards.Controls.Add(card);
        }

        private static void GetMeasurementCardState(string before, string after, string unit, bool required, double minimum, double maximum, double maximumChange, out string state, out string detail, out Color accent)
        {
            if (string.IsNullOrWhiteSpace(before) && string.IsNullOrWhiteSpace(after))
            {
                state = required ? "NEEDS VALUE" : "NOT RECORDED";
                detail = required ? "Add the final value" : "Optional for this fit";
                accent = required ? Color.FromArgb(181, 118, 35) : Color.FromArgb(120, 132, 126);
                return;
            }
            if (string.IsNullOrWhiteSpace(after))
            {
                state = "NEEDS FINAL";
                detail = "After value is blank";
                accent = Color.FromArgb(181, 118, 35);
                return;
            }

            double afterNumber;
            bool numericAfter = TryParseMeasurementNumber(after, out afterNumber);
            if (!string.IsNullOrWhiteSpace(unit) && !numericAfter)
            {
                state = "CHECK FORMAT";
                detail = "Enter a numeric value";
                accent = Color.FromArgb(181, 118, 35);
                return;
            }
            if (numericAfter && (afterNumber < minimum || afterNumber > maximum))
            {
                state = "REVIEW";
                detail = "Outside broad review range";
                accent = Color.FromArgb(181, 118, 35);
                return;
            }

            double beforeNumber;
            if (TryParseMeasurementNumber(before, out beforeNumber) && numericAfter && Math.Abs(afterNumber - beforeNumber) > maximumChange)
            {
                state = "REVIEW CHANGE";
                detail = "Δ " + FormatSignedChange(afterNumber - beforeNumber, unit);
                accent = Color.FromArgb(181, 118, 35);
                return;
            }

            state = "READY";
            if (TryParseMeasurementNumber(before, out beforeNumber) && numericAfter)
                detail = "Δ " + FormatSignedChange(afterNumber - beforeNumber, unit);
            else
                detail = "Final value saved";
            accent = Color.FromArgb(60, 145, 76);
        }

        private static string FormatSignedChange(double change, string unit)
        {
            return (change > 0 ? "+" : string.Empty) + change.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + (string.IsNullOrWhiteSpace(unit) ? string.Empty : " " + unit);
        }

        private static string DisplayReviewValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "—" : value;
        }

        private static string FormatMeasurementChange(string before, string after)
        {
            double beforeValue;
            double afterValue;
            if (!TryParseMeasurementNumber(before, out beforeValue) || !TryParseMeasurementNumber(after, out afterValue))
                return "—";
            double change = afterValue - beforeValue;
            return (change > 0 ? "+" : string.Empty) + change.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        }

        private List<string> GetCombinedMeasurementReviewNotes()
        {
            List<string> notes = new List<string>();
            ReviewMeasurementChange(notes, "Saddle height", "SaddleHeight", 60, "mm");
            ReviewMeasurementChange(notes, "Saddle setback", "SaddleSetback", 50, "mm");
            ReviewMeasurementChange(notes, "Knee angle", "KneeAngle", 20, "°");
            ReviewMeasurementChange(notes, "Hip angle", "HipAngle", 20, "°");
            ReviewMeasurementChange(notes, "Back angle", "ShoulderAngle", 20, "°");
            ReviewMetricRangeBothSides(notes, "Knee angle", "KneeAngle", 90, 175, "degrees", "Recheck hip, knee, and ankle landmarks.");
            ReviewMetricRangeBothSides(notes, "Hip angle", "HipAngle", 25, 150, "degrees", "Recheck shoulder, hip, and knee landmarks.");
            ReviewMetricRangeBothSides(notes, "Back angle", "ShoulderAngle", 5, 85, "degrees", "Recheck hip and shoulder landmarks.");
            return notes;
        }

        private void StartBodyAngleGuide(string mediaKey)
        {
            string path = mediaBoxes[mediaKey].Text;
            if (!ValidateVideo(path))
                return;

            SaveCurrentSession();
            MessageBox.Show(this,
                "The Bike Fit Angles tool will be active when the video opens.\n\n" +
                "1. Pause at the measurement frame.\n" +
                "2. Click the rider to place the overlay.\n" +
                "3. Drag each marker onto the matching body landmark.\n" +
                "4. Record knee, hip, ankle, body reach, and back angle in the Body Angles tab.",
                "Bike Fit Angle Guide", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
            if (openBodyAngleGuide != null)
                openBodyAngleGuide(path);
        }

        private void ShowBikeMetricAssist(string measurementName, string instructions, string metricKey)
        {
            string referencePath = imageBoxes.ContainsKey("MeasurementReferenceImagePath") ? imageBoxes["MeasurementReferenceImagePath"].Text : string.Empty;
            if (string.IsNullOrEmpty(referencePath) || !File.Exists(referencePath))
            {
                MessageBox.Show(this,
                    "Choose a Measurement image first.\n\n" +
                    "Use Browse, Use Before, Use After, Use Side-by-side, or Combine B+A at the top of Bike Metrics.",
                    "Bike Metrics Assist",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            ImageMeasurementAssistantForm.DefaultMeasurementAxis defaultAxis = GetDefaultBikeMetricAxis(metricKey);
            using (ImageMeasurementAssistantForm form = new ImageMeasurementAssistantForm(referencePath, measurementName, instructions, defaultAxis))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                string measurementKey = metricKey + form.ResultSide;
                if (!measurementBoxes.ContainsKey(measurementKey))
                    return;

                measurementBoxes[measurementKey].Text = form.ResultValue;
                SaveCurrentSession();
                UpdateSaveHint(measurementName + " " + form.ResultSide.ToLowerInvariant() + " measurement saved from the image assistant.");
            }
        }

        private void ShowGuidedBikeMetricCapture()
        {
            ShowGuidedBikeMetricCapture(null);
        }

        private void ShowGuidedBikeMetricCapture(string preferredSide)
        {
            string referencePath;
            if (string.Equals(preferredSide, "Before", StringComparison.OrdinalIgnoreCase))
                referencePath = ResolveMeasurementSourceImage("Bike", "Before", "BeforeReportImagePath");
            else if (string.Equals(preferredSide, "After", StringComparison.OrdinalIgnoreCase))
                referencePath = ResolveMeasurementSourceImage("Bike", "After", "AfterReportImagePath");
            else
                referencePath = imageBoxes.ContainsKey("MeasurementReferenceImagePath") ? imageBoxes["MeasurementReferenceImagePath"].Text : string.Empty;
            if (string.IsNullOrEmpty(referencePath) || !File.Exists(referencePath))
            {
                MessageBox.Show(this,
                    string.IsNullOrWhiteSpace(preferredSide)
                        ? "Choose a Measurement image first.\n\nUse Browse, Use Before, Use After, Use Side-by-side, or Combine B+A at the top of Bike Metrics."
                        : "No saved " + preferredSide + " image was found for this fit session.\n\nOpen the client's video, pause on a clear side-view frame, click Save Image, and choose " + preferredSide + ". Then return here and try again.",
                    "Guided Bike Metric Capture",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (!string.IsNullOrWhiteSpace(preferredSide) && imageBoxes.ContainsKey("MeasurementReferenceImagePath"))
                imageBoxes["MeasurementReferenceImagePath"].Text = referencePath;
            string outputFolder = string.IsNullOrWhiteSpace(preferredSide)
                ? GetSessionReportImagesFolderPath()
                : GetSessionMeasurementEvidenceFolderPath("Bike", preferredSide);
            using (BikeMetricGuidedCaptureForm form = new BikeMetricGuidedCaptureForm(referencePath, outputFolder, preferredSide))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                foreach (KeyValuePair<string, string> metric in form.ResultValues)
                {
                    string measurementKey = metric.Key + form.ResultSide;
                    if (measurementBoxes.ContainsKey(measurementKey))
                        measurementBoxes[measurementKey].Text = metric.Value;
                }

                ApplyGuidedCaptureTrace(form);

                if (!string.IsNullOrWhiteSpace(form.AnnotatedImagePath) && File.Exists(form.AnnotatedImagePath))
                {
                    imageBoxes["MeasurementReferenceImagePath"].Text = form.AnnotatedImagePath;
                    chkShowMeasurementReferenceImageInReport.Checked = true;
                }

                SaveCurrentSession();
                UpdateSaveHint("Guided Bike Metrics and confirmed bike landmarks saved to " + form.ResultSide.ToLowerInvariant() + ".");
            }
        }

        private void ApplyGuidedCaptureTrace(BikeMetricGuidedCaptureForm form)
        {
            if (currentSession == null || form == null)
                return;

            if (string.Equals(form.ResultSide, "Before", StringComparison.OrdinalIgnoreCase))
            {
                currentSession.BikeMetricsCaptureMethodBefore = form.CaptureMethod;
                currentSession.BikeMetricsLevelReferenceBefore = form.LevelReferenceStatus;
                currentSession.BikeMetricsSetbackConventionBefore = form.SaddleSetbackConvention;
                currentSession.BikeMetricsCameraSetupBefore = form.CameraSetupStatus;
                currentSession.BikeMeasurementStandardBefore = FitSessionRecord.RetulMeasurementStandard;
                currentSession.AssistedBikeLandmarksBeforeSummary = form.AssistedLandmarkSummary;
                currentSession.AssistedBikeLandmarksBeforeEvidencePath = form.AnnotatedImagePath;
                return;
            }

            currentSession.BikeMetricsCaptureMethodAfter = form.CaptureMethod;
            currentSession.BikeMetricsLevelReferenceAfter = form.LevelReferenceStatus;
            currentSession.BikeMetricsSetbackConventionAfter = form.SaddleSetbackConvention;
            currentSession.BikeMetricsCameraSetupAfter = form.CameraSetupStatus;
            currentSession.BikeMeasurementStandardAfter = FitSessionRecord.RetulMeasurementStandard;
            currentSession.AssistedBikeLandmarksAfterSummary = form.AssistedLandmarkSummary;
            currentSession.AssistedBikeLandmarksAfterEvidencePath = form.AnnotatedImagePath;
        }

        private ImageMeasurementAssistantForm.DefaultMeasurementAxis GetDefaultBikeMetricAxis(string metricKey)
        {
            if (string.Equals(metricKey, "SaddleSetback", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "SaddleTipToGripReach", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "HandlebarX", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "HandlebarReach", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "HandlebarStackReach", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "BarReach", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "FrameReach", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "Wheelbase", StringComparison.OrdinalIgnoreCase))
            {
                return ImageMeasurementAssistantForm.DefaultMeasurementAxis.Horizontal;
            }

            if (string.Equals(metricKey, "HandlebarY", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "GripDrop", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "HandlebarDrop", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "HandlebarStack", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(metricKey, "FrameStack", StringComparison.OrdinalIgnoreCase))
                return ImageMeasurementAssistantForm.DefaultMeasurementAxis.Vertical;

            return ImageMeasurementAssistantForm.DefaultMeasurementAxis.Free;
        }

        private void UseMeasurementReferenceImage(string sourceKey, string label)
        {
            string path = ResolveSessionReportImage(sourceKey);
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                string slot = sourceKey == "AfterReportImagePath" ? "After" : sourceKey == "SideBySideReportImagePath" ? "Dual" : "Before";
                MessageBox.Show(this,
                    "No saved " + label.ToLowerInvariant() + " was found for this fit session.\n\n" +
                    "Open the client’s video, pause on the frame you want, click Save Image, and choose " + slot + ". Then click Use " + label + " again.",
                    "Measurement image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            imageBoxes["MeasurementReferenceImagePath"].Text = path;
            SaveCurrentSession();
            UpdateSaveHint("Measurement image loaded from this session’s " + label.ToLowerInvariant() + " folder: " + Path.GetFileName(path));
        }

        private string ResolveSessionReportImage(string key)
        {
            if (currentSession == null || client == null || !imageBoxes.ContainsKey(key))
                return string.Empty;

            string latestPath = string.Empty;
            DateTime latestWriteTime = DateTime.MinValue;
            ConsiderLatestImage(imageBoxes[key].Text, ref latestPath, ref latestWriteTime);

            string reportImagesFolder = GetSessionReportImagesFolderPath();
            if (key == "BeforeReportImagePath")
            {
                ConsiderLatestImage(FindLatestImageFile(Path.Combine(reportImagesFolder, "Before")), ref latestPath, ref latestWriteTime);
                ConsiderLatestImage(FindLatestImageFile(reportImagesFolder, "Before-ReportImage-"), ref latestPath, ref latestWriteTime);
            }
            else if (key == "AfterReportImagePath")
            {
                ConsiderLatestImage(FindLatestImageFile(Path.Combine(reportImagesFolder, "After")), ref latestPath, ref latestWriteTime);
                ConsiderLatestImage(FindLatestImageFile(reportImagesFolder, "After-ReportImage-"), ref latestPath, ref latestWriteTime);
            }
            else if (key == "SideBySideReportImagePath")
            {
                ConsiderLatestImage(FindLatestImageFile(Path.Combine(reportImagesFolder, "Dual")), ref latestPath, ref latestWriteTime);
                ConsiderLatestImage(FindLatestImageFile(GetSessionSideBySideFolderPath()), ref latestPath, ref latestWriteTime);
                ConsiderLatestImage(FindLatestImageFile(reportImagesFolder, "Dual-ReportImage-"), ref latestPath, ref latestWriteTime);
            }

            if (!string.IsNullOrEmpty(latestPath))
                imageBoxes[key].Text = latestPath;

            return latestPath;
        }

        private string ResolveMeasurementSourceImage(string category, string side, string fallbackImageKey)
        {
            if (currentSession == null || client == null)
                return string.Empty;

            string measurementPath = FindLatestImageFile(GetSessionMeasurementEvidenceFolderPath(category, side));
            if (!string.IsNullOrWhiteSpace(measurementPath) && File.Exists(measurementPath))
                return measurementPath;

            return ResolveSessionReportImage(fallbackImageKey);
        }

        private static void ConsiderLatestImage(string path, ref string latestPath, ref DateTime latestWriteTime)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return;

            DateTime writeTime = File.GetLastWriteTime(path);
            if (writeTime <= latestWriteTime)
                return;

            latestPath = path;
            latestWriteTime = writeTime;
        }

        private void CombineBeforeAfterImages(bool useAsMeasurementReference)
        {
            string beforePath = imageBoxes.ContainsKey("BeforeReportImagePath") ? imageBoxes["BeforeReportImagePath"].Text : string.Empty;
            string afterPath = imageBoxes.ContainsKey("AfterReportImagePath") ? imageBoxes["AfterReportImagePath"].Text : string.Empty;

            if (string.IsNullOrEmpty(beforePath) || !File.Exists(beforePath))
            {
                MessageBox.Show(this, "Choose a before image first.", "Combine Before + After", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(afterPath) || !File.Exists(afterPath))
            {
                MessageBox.Show(this, "Choose an after image first.", "Combine Before + After", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Cursor previousCursor = Cursor.Current;
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    SaveCurrentSession();
                    string combinedPath = CreateBeforeAfterCombinedImage(beforePath, afterPath);
                    imageBoxes["SideBySideReportImagePath"].Text = combinedPath;

                    if (useAsMeasurementReference)
                        imageBoxes["MeasurementReferenceImagePath"].Text = combinedPath;

                    SaveCurrentSession();
                    UpdateSaveHint("Before + after image combined and saved to this session’s Side-by-Side folder.");
                }
                finally
                {
                    Cursor.Current = previousCursor;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The before and after images could not be combined.\n\n" + exception.Message, "Combine Before + After", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
