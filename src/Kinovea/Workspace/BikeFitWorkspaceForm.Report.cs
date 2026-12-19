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
    // Report stage: report builder, finalization and approval, recommendations, report images, report output and packages.
    // The shared fields, constructor and layout are in BikeFitWorkspaceForm.cs.
    public partial class BikeFitWorkspaceForm
    {
        private TabPage BuildReportWorkspaceTab()
        {
            return BuildGroupedWorkspaceTab("Report", BuildFitSessionFinalizationTab(), BuildReportBuilderTab(), BuildFitSummaryTab(), BuildReportImagesTab(), BuildHandoffTab(), BuildNotesTab());
        }

        private TabPage BuildFitSessionFinalizationTab()
        {
            TabPage page = NewTab("Review & Deliver");
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(24, 22, 24, 18);
            layout.ColumnCount = 1;
            layout.RowCount = 6;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));

            Label eyebrow = new Label();
            eyebrow.Text = "REPORT REVIEW, APPROVAL, AND DELIVERY CENTER";
            eyebrow.Dock = DockStyle.Fill;
            eyebrow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            eyebrow.ForeColor = Color.FromArgb(85, 122, 18);

            Label title = new Label();
            title.Text = "Review once, approve clearly, deliver confidently";
            title.Dock = DockStyle.Fill;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 31, 29);

            finalizationStatus.Dock = DockStyle.Fill;
            finalizationStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            finalizationStatus.BackColor = Color.FromArgb(248, 252, 238);
            finalizationStatus.ForeColor = Color.FromArgb(74, 87, 81);
            finalizationStatus.Padding = new Padding(12, 10, 12, 8);

            finalizationChecklist.Dock = DockStyle.Fill;
            finalizationChecklist.Multiline = true;
            finalizationChecklist.ReadOnly = true;
            finalizationChecklist.ScrollBars = ScrollBars.Vertical;
            finalizationChecklist.BackColor = Color.White;
            finalizationChecklist.ForeColor = Color.FromArgb(24, 31, 29);
            finalizationChecklist.Font = new Font("Segoe UI", 10F);

            FlowLayoutPanel reviewActions = new FlowLayoutPanel();
            reviewActions.Dock = DockStyle.Fill;
            reviewActions.FlowDirection = FlowDirection.LeftToRight;
            reviewActions.WrapContents = true;
            reviewActions.Padding = new Padding(0, 8, 0, 4);
            Button refresh = CreateButton("Refresh Check", true);
            refresh.Size = new Size(140, 38);
            refresh.Click += delegate { RefreshFitSessionFinalization(); };
            Button measurements = CreateButton("Measurements", false);
            measurements.Size = new Size(140, 38);
            measurements.Click += delegate { SelectWorkspaceTab("Measurement Review"); };
            Button preview = CreateButton("Preview Report", false);
            preview.Size = new Size(135, 38);
            preview.Click += delegate { PreviewReport_Click(this, EventArgs.Empty); };
            Button approve = CreateButton("Review + Approve", true);
            approve.Size = new Size(160, 38);
            approve.Click += ShowReportReviewApproval;
            reviewActions.Controls.Add(refresh);
            reviewActions.Controls.Add(measurements);
            reviewActions.Controls.Add(preview);
            reviewActions.Controls.Add(approve);

            FlowLayoutPanel finishActions = new FlowLayoutPanel();
            finishActions.Dock = DockStyle.Fill;
            finishActions.FlowDirection = FlowDirection.LeftToRight;
            finishActions.WrapContents = true;
            finishActions.Padding = new Padding(0, 8, 0, 4);
            Button complete = CreateButton("Mark Complete", true);
            complete.Size = new Size(145, 38);
            complete.Click += delegate { TryMarkFitSessionComplete(); };
            Button package = CreateButton("Create Package", false);
            package.Size = new Size(145, 38);
            package.Click += delegate { ReportPackage_Click(this, EventArgs.Empty); };
            Button zip = CreateButton("Create ZIP", false);
            zip.Size = new Size(120, 38);
            zip.Click += delegate { ZipReportPackage_Click(this, EventArgs.Empty); };
            Button portal = CreateButton("Portal Package", false);
            portal.Size = new Size(140, 38);
            portal.Click += delegate { ClientPortalPackage_Click(this, EventArgs.Empty); };
            Button open = CreateButton("Open Reports", false);
            open.Size = new Size(130, 38);
            open.Click += delegate { OpenReports_Click(this, EventArgs.Empty); };
            finishActions.Controls.Add(complete);
            finishActions.Controls.Add(package);
            finishActions.Controls.Add(zip);
            finishActions.Controls.Add(portal);
            finishActions.Controls.Add(open);

            layout.Controls.Add(eyebrow, 0, 0);
            layout.Controls.Add(title, 0, 1);
            layout.Controls.Add(finalizationStatus, 0, 2);
            layout.Controls.Add(finalizationChecklist, 0, 3);
            layout.Controls.Add(reviewActions, 0, 4);
            layout.Controls.Add(finishActions, 0, 5);
            page.Controls.Add(layout);
            return page;
        }

        private TabPage BuildReportBuilderTab()
        {
            TabPage page = NewTab("Report Builder");
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Top;
            layout.AutoSize = true;
            layout.Padding = new Padding(24, 22, 24, 22);
            layout.ColumnCount = 1;
            layout.RowCount = 0;

            Label title = new Label();
            title.Text = "Build the client report";
            title.Dock = DockStyle.Fill;
            title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 31, 29);
            title.TextAlign = ContentAlignment.MiddleLeft;
            AddReportBuilderRow(layout, title, 46);

            Label intro = new Label();
            intro.Text = "Finish the report story, choose the evidence, check the final measurements, then preview before creating the client package.";
            intro.Dock = DockStyle.Fill;
            intro.ForeColor = Color.FromArgb(74, 87, 81);
            intro.TextAlign = ContentAlignment.TopLeft;
            AddReportBuilderRow(layout, intro, 42);

            reportBuilderStatus.Dock = DockStyle.Fill;
            reportBuilderStatus.BackColor = Color.White;
            reportBuilderStatus.BorderStyle = BorderStyle.FixedSingle;
            reportBuilderStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            reportBuilderStatus.ForeColor = Color.FromArgb(74, 87, 81);
            reportBuilderStatus.Padding = new Padding(14, 10, 14, 8);
            reportBuilderStatus.TextAlign = ContentAlignment.TopLeft;
            AddReportBuilderRow(layout, reportBuilderStatus, 112);

            GroupBox smartRecommendations = new GroupBox();
            smartRecommendations.Text = "Fit Change Recommendations — editable guidance";
            smartRecommendations.Dock = DockStyle.Fill;
            smartRecommendations.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            smartRecommendations.ForeColor = Color.FromArgb(37, 48, 43);
            smartRecommendations.Padding = new Padding(12, 10, 12, 10);

            TableLayoutPanel recommendationLayout = new TableLayoutPanel();
            recommendationLayout.Dock = DockStyle.Fill;
            recommendationLayout.ColumnCount = 1;
            recommendationLayout.RowCount = 3;
            recommendationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            recommendationLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            recommendationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            smartRecommendationStatus.Dock = DockStyle.Fill;
            smartRecommendationStatus.ForeColor = Color.FromArgb(74, 87, 81);
            smartRecommendationStatus.Text = "Build guidance from saved measurements and fitter observations. Review and edit it—nothing is added automatically and it is not a diagnosis.";

            smartRecommendationDraft.Dock = DockStyle.Fill;
            smartRecommendationDraft.Multiline = true;
            smartRecommendationDraft.ScrollBars = ScrollBars.Vertical;
            smartRecommendationDraft.BackColor = Color.White;
            smartRecommendationDraft.ForeColor = Color.FromArgb(24, 31, 29);
            smartRecommendationDraft.Font = new Font("Segoe UI", 9.5F);

            FlowLayoutPanel recommendationActions = new FlowLayoutPanel();
            recommendationActions.Dock = DockStyle.Fill;
            recommendationActions.FlowDirection = FlowDirection.LeftToRight;
            recommendationActions.WrapContents = true;
            Button generateSuggestions = CreateButton("Build Editable Draft", true);
            generateSuggestions.Size = new Size(165, 36);
            generateSuggestions.Click += delegate { GenerateSmartRecommendationDraft(); };
            Button addRecommendations = CreateButton("Add to Recommendations", false);
            addRecommendations.Size = new Size(185, 36);
            addRecommendations.Click += delegate { AddSmartDraftToSummary(txtFitSummaryRecommendations, "Recommendations"); };
            Button addFollowUp = CreateButton("Add to Follow-up", false);
            addFollowUp.Size = new Size(145, 36);
            addFollowUp.Click += delegate { AddSmartDraftToSummary(txtFitSummaryFollowUp, "Follow-up plan"); };
            Button clearDraft = CreateButton("Clear Draft", false);
            clearDraft.Size = new Size(110, 36);
            clearDraft.Click += delegate { ClearSmartRecommendationDraft(); };
            recommendationActions.Controls.Add(generateSuggestions);
            recommendationActions.Controls.Add(addRecommendations);
            recommendationActions.Controls.Add(addFollowUp);
            recommendationActions.Controls.Add(clearDraft);

            recommendationLayout.Controls.Add(smartRecommendationStatus, 0, 0);
            recommendationLayout.Controls.Add(smartRecommendationDraft, 0, 1);
            recommendationLayout.Controls.Add(recommendationActions, 0, 2);
            smartRecommendations.Controls.Add(recommendationLayout);
            AddReportBuilderRow(layout, smartRecommendations, 260);

            GroupBox actions = new GroupBox();
            actions.Text = "Preview and finish";
            actions.Dock = DockStyle.Fill;
            actions.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            actions.ForeColor = Color.FromArgb(37, 48, 43);
            actions.Padding = new Padding(12, 8, 12, 10);

            FlowLayoutPanel actionButtons = new FlowLayoutPanel();
            actionButtons.Dock = DockStyle.Fill;
            actionButtons.FlowDirection = FlowDirection.LeftToRight;
            actionButtons.WrapContents = true;
            actionButtons.AutoScroll = true;
            AddReportBuilderButton(actionButtons, "Check Readiness", false, delegate { ReviewSession_Click(this, EventArgs.Empty); });
            AddReportBuilderButton(actionButtons, "Preview Report", true, delegate { PreviewReport_Click(this, EventArgs.Empty); });
            AddReportBuilderButton(actionButtons, "Review + Deliver", false, delegate { SelectWorkspaceTab("Review & Deliver"); });
            actions.Controls.Add(actionButtons);
            AddReportBuilderRow(layout, actions, 76);

            reportBuilderOutput.Dock = DockStyle.Fill;
            reportBuilderOutput.BackColor = Color.FromArgb(247, 255, 229);
            reportBuilderOutput.BorderStyle = BorderStyle.FixedSingle;
            reportBuilderOutput.ForeColor = Color.FromArgb(74, 87, 81);
            reportBuilderOutput.Padding = new Padding(12, 8, 12, 8);
            reportBuilderOutput.TextAlign = ContentAlignment.MiddleLeft;
            AddReportBuilderRow(layout, reportBuilderOutput, 66);

            txtFitSummaryMainGoal.TextChanged += delegate { UpdateReportBuilderStatus(); };
            txtFitSummaryKeyFindings.TextChanged += delegate { UpdateReportBuilderStatus(); };
            txtFitSummaryChangesMade.TextChanged += delegate { UpdateReportBuilderStatus(); };
            txtFitSummaryRecommendations.TextChanged += delegate { UpdateReportBuilderStatus(); };
            txtFitSummaryFollowUp.TextChanged += delegate { UpdateReportBuilderStatus(); };
            txtHandoffWhatToSend.TextChanged += delegate { UpdateReportBuilderStatus(); };
            txtHandoffClientMessage.TextChanged += delegate { UpdateReportBuilderStatus(); };
            txtHandoffHomework.TextChanged += delegate { UpdateReportBuilderStatus(); };
            txtHandoffNextAppointment.TextChanged += delegate { UpdateReportBuilderStatus(); };

            page.AutoScroll = true;
            page.Controls.Add(layout);
            UpdateReportBuilderStatus();
            return page;
        }

        private static void AddReportBuilderRow(TableLayoutPanel layout, Control control, int height)
        {
            int row = layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            control.Margin = new Padding(0, 0, 0, 8);
            layout.Controls.Add(control, 0, row);
        }

        private void AddReportBuilderButton(FlowLayoutPanel buttons, string text, bool primary, Action action)
        {
            Button button = CreateButton(text, primary);
            button.Size = new Size(148, 36);
            button.Margin = new Padding(0, 4, 8, 4);
            button.Click += delegate
            {
                if (action != null)
                    action();
                UpdateReportBuilderStatus();
            };
            buttons.Controls.Add(button);
        }

        private TabPage BuildFitSummaryTab()
        {
            TabPage page = NewTab("Fit Summary");
            TableLayoutPanel table = NewEditorTable();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;

            ConfigureSummaryBox(txtFitSummaryMainGoal);
            ConfigureSummaryBox(txtFitSummaryKeyFindings);
            ConfigureSummaryBox(txtFitSummaryChangesMade);
            ConfigureSummaryBox(txtFitSummaryRecommendations);
            ConfigureSummaryBox(txtFitSummaryFollowUp);

            AddEditorRow(table, "Main goal", txtFitSummaryMainGoal, 78);
            AddEditorRow(table, "Key findings", txtFitSummaryKeyFindings, 118);
            AddEditorRow(table, "Changes made", txtFitSummaryChangesMade, 118);
            AddEditorRow(table, "Recommendations", txtFitSummaryRecommendations, 118);
            AddEditorRow(table, "Follow-up plan", txtFitSummaryFollowUp, 96);

            Label help = new Label();
            help.Text = "These fields create the polished Fit Summary section in the generated report. You can keep Notes as your raw fitter notes.";
            help.Dock = DockStyle.Fill;
            help.ForeColor = Color.FromArgb(92, 104, 98);
            help.Padding = new Padding(0, 12, 0, 0);
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            table.Controls.Add(help, 1, row);

            page.AutoScroll = true;
            page.Controls.Add(table);
            return page;
        }

        private TabPage BuildReportImagesTab()
        {
            TabPage page = NewTab("Report Images");
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.Padding = new Padding(24, 22, 24, 18);
            table.ColumnCount = 4;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));

            AddReportImageQuickSaveRow(table);
            AddImageRow(table, "Before image", "BeforeReportImagePath");
            AddImageRow(table, "After image", "AfterReportImagePath");
            AddImageRow(table, "Side-by-side image", "SideBySideReportImagePath");
            AddReportImageDisplayOptions(table);

            FlowLayoutPanel combineActions = new FlowLayoutPanel();
            combineActions.Dock = DockStyle.Fill;
            combineActions.FlowDirection = FlowDirection.LeftToRight;
            combineActions.Padding = new Padding(0, 8, 0, 4);

            Button combine = CreateButton("Combine Before + After", true);
            combine.Size = new Size(190, 34);
            combine.Click += delegate { CombineBeforeAfterImages(true); };
            combineActions.Controls.Add(combine);

            Button mediaLibrary = CreateButton("Session Media Library", false);
            mediaLibrary.Size = new Size(180, 34);
            mediaLibrary.Click += delegate { OpenSessionMediaLibrary(); };
            combineActions.Controls.Add(mediaLibrary);

            int actionRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            table.Controls.Add(combineActions, 1, actionRow);
            table.SetColumnSpan(combineActions, 3);

            Label hint = new Label();
            hint.Text = "You can use one side-by-side image by itself. Choose Side-by-side image and it will also become the Bike Metrics measurement image. Only use Before/After images if you want the app to combine them for you.";
            hint.Dock = DockStyle.Fill;
            hint.ForeColor = Color.FromArgb(92, 104, 98);
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            table.Controls.Add(hint, 1, row);
            table.SetColumnSpan(hint, 3);

            page.AutoScroll = true;
            page.Controls.Add(table);
            return page;
        }

        private void AddReportImageQuickSaveRow(TableLayoutPanel table)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 122));

            Label label = new Label();
            label.Text = "Quick save";
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = CassetteMotionTheme.Muted;

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = true;
            actions.Padding = new Padding(0, 4, 0, 0);

            Button setSaveFolder = CreateButton("Set Save Folder", true);
            setSaveFolder.Size = new Size(132, 32);
            setSaveFolder.Margin = new Padding(0, 0, 8, 6);
            setSaveFolder.Click += delegate { SetReportImagesSaveFolder(); };

            Button openFolder = CreateButton("Open Folder", false);
            openFolder.Size = new Size(104, 32);
            openFolder.Margin = new Padding(0, 0, 8, 6);
            openFolder.Click += delegate { OpenReportImagesFolderForSaving(); };

            Button copyPath = CreateButton("Copy Folder Path", false);
            copyPath.Size = new Size(136, 32);
            copyPath.Margin = new Padding(0, 0, 8, 6);
            copyPath.Click += delegate { CopyReportImagesFolderPath(); };

            Button latestBefore = CreateButton("Use Latest Before", false);
            latestBefore.Size = new Size(136, 32);
            latestBefore.Margin = new Padding(0, 0, 8, 6);
            latestBefore.Click += delegate { UseLatestReportImage("BeforeReportImagePath"); };

            Button latestAfter = CreateButton("Use Latest After", false);
            latestAfter.Size = new Size(128, 32);
            latestAfter.Margin = new Padding(0, 0, 8, 6);
            latestAfter.Click += delegate { UseLatestReportImage("AfterReportImagePath"); };

            Button latestSideBySide = CreateButton("Use Latest Side-by-side", false);
            latestSideBySide.Size = new Size(170, 32);
            latestSideBySide.Margin = new Padding(0, 0, 8, 6);
            latestSideBySide.Click += delegate { UseLatestReportImage("SideBySideReportImagePath"); };

            Label hint = new Label();
            hint.AutoSize = true;
            hint.MaximumSize = new Size(820, 0);
            hint.ForeColor = Color.FromArgb(92, 104, 98);
            hint.Text = "Click Set Save Folder before saving images from Video Studio. If Windows still opens somewhere else, Copy Folder Path and paste it into the save dialog.";
            hint.Margin = new Padding(0, 2, 0, 0);

            actions.Controls.Add(setSaveFolder);
            actions.Controls.Add(openFolder);
            actions.Controls.Add(copyPath);
            actions.Controls.Add(latestBefore);
            actions.Controls.Add(latestAfter);
            actions.Controls.Add(latestSideBySide);
            actions.Controls.Add(hint);

            table.Controls.Add(label, 0, row);
            table.Controls.Add(actions, 1, row);
            table.SetColumnSpan(actions, 3);
        }

        private void AddReportImageDisplayOptions(TableLayoutPanel table)
        {
            Label label = new Label();
            label.Text = "Show in report";
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = Color.FromArgb(74, 87, 81);

            FlowLayoutPanel options = new FlowLayoutPanel();
            options.Dock = DockStyle.Fill;
            options.FlowDirection = FlowDirection.LeftToRight;
            options.WrapContents = true;
            options.Padding = new Padding(0, 4, 0, 4);

            ConfigureReportImageCheckbox(chkShowSideBySideImageInReport, "Side-by-side");
            ConfigureReportImageCheckbox(chkShowBeforeImageInReport, "Before");
            ConfigureReportImageCheckbox(chkShowAfterImageInReport, "After");
            ConfigureReportImageCheckbox(chkShowMeasurementReferenceImageInReport, "Measurement reference");
            ConfigureReportImageCheckbox(chkShowMeasurementCaptureTraceInReport, "Measurement trace");

            options.Controls.Add(chkShowSideBySideImageInReport);
            options.Controls.Add(chkShowBeforeImageInReport);
            options.Controls.Add(chkShowAfterImageInReport);
            options.Controls.Add(chkShowMeasurementReferenceImageInReport);
            options.Controls.Add(chkShowMeasurementCaptureTraceInReport);

            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            table.Controls.Add(label, 0, row);
            table.Controls.Add(options, 1, row);
            table.SetColumnSpan(options, 3);

            AddReportLogoStyleRow(table);
        }

        private void AddReportLogoStyleRow(TableLayoutPanel table)
        {
            Label label = new Label();
            label.Text = "Report logo";
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = Color.FromArgb(74, 87, 81);

            cmbReportLogoStyle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportLogoStyle.Items.Add("Full Cassette logo");
            cmbReportLogoStyle.Items.Add("CM badge");
            cmbReportLogoStyle.Items.Add("No logo");
            cmbReportLogoStyle.SelectedIndex = 0;
            cmbReportLogoStyle.Dock = DockStyle.Left;
            cmbReportLogoStyle.Width = 220;
            cmbReportLogoStyle.SelectedIndexChanged += delegate
            {
                if (currentSession != null)
                    UpdateSaveHint("Report logo option updated.");
            };

            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            table.Controls.Add(label, 0, row);
            table.Controls.Add(cmbReportLogoStyle, 1, row);
            table.SetColumnSpan(cmbReportLogoStyle, 3);
        }

        private void ConfigureReportImageCheckbox(CheckBox checkbox, string text)
        {
            checkbox.Text = text;
            checkbox.Checked = true;
            checkbox.AutoSize = true;
            checkbox.Margin = new Padding(0, 8, 18, 4);
            checkbox.ForeColor = Color.FromArgb(24, 31, 29);
            checkbox.CheckedChanged += delegate
            {
                if (currentSession != null)
                    UpdateSaveHint("Report display options updated.");
            };
        }

        private TabPage BuildNotesTab()
        {
            TabPage page = NewTab("Notes");
            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(24, 22, 24, 22);

            Label label = new Label();
            label.Text = "Recommendations, observations, and follow-up items";
            label.Dock = DockStyle.Top;
            label.Height = 30;
            label.ForeColor = Color.FromArgb(74, 87, 81);

            txtNotes.Multiline = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.BorderStyle = BorderStyle.FixedSingle;

            content.Controls.Add(txtNotes);
            content.Controls.Add(label);
            page.Controls.Add(content);
            return page;
        }

        private TabPage BuildHandoffTab()
        {
            TabPage page = NewTab("Handoff");
            TableLayoutPanel table = NewEditorTable();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;

            ConfigureSummaryBox(txtHandoffWhatToSend);
            ConfigureSummaryBox(txtHandoffClientMessage);
            ConfigureSummaryBox(txtHandoffHomework);
            ConfigureSummaryBox(txtHandoffNextAppointment);
            ConfigureSummaryBox(txtHandoffInternalNotes);

            AddEditorRow(table, "What to send", txtHandoffWhatToSend, 88);
            AddEditorRow(table, "Client message", txtHandoffClientMessage, 138);
            AddEditorRow(table, "Homework / rides", txtHandoffHomework, 112);
            AddEditorRow(table, "Next appointment", txtHandoffNextAppointment, 74);
            AddEditorRow(table, "Internal notes", txtHandoffInternalNotes, 112);

            Label help = new Label();
            help.Text = "Handoff notes are saved with the session and included as a separate Client Handoff Notes.txt file in report packages and zipped packages.";
            help.Dock = DockStyle.Fill;
            help.ForeColor = Color.FromArgb(92, 104, 98);
            help.Padding = new Padding(0, 12, 0, 0);
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            table.Controls.Add(help, 1, row);

            page.AutoScroll = true;
            page.Controls.Add(table);
            return page;
        }

        private void RefreshFitSessionFinalization()
        {
            if (finalizationStatus == null || finalizationChecklist == null)
                return;

            if (!HasActiveFitSession())
            {
                finalizationStatus.Text = "START HERE · Open or create a client fit session first.";
                finalizationStatus.ForeColor = Color.FromArgb(181, 118, 35);
                finalizationChecklist.Text = "The finalization assistant will check the active session’s client details, media, evidence, measurements, report writing, and output readiness.";
                return;
            }

            List<string> required = GetReportReadinessWarnings();
            List<string> qualityNotes = GetCombinedMeasurementReviewNotes();
            bool hasGoals = HasFitGoals();
            bool hasSummary = HasReportSummaryContent();
            bool hasRecommendations = !string.IsNullOrWhiteSpace(txtFitSummaryRecommendations.Text) || !string.IsNullOrWhiteSpace(txtFitSummaryFollowUp.Text);
            bool hasBodyAngles = HasAnyBodyAngleMeasurements();
            bool isComplete = string.Equals(Convert.ToString(cmbStatus.SelectedItem), "Complete", StringComparison.OrdinalIgnoreCase);
            bool isApproved = IsCurrentReportApprovalValid();

            System.Text.StringBuilder checklist = new System.Text.StringBuilder();
            checklist.AppendLine("REQUIRED FIT-DAY ITEMS");
            checklist.AppendLine(FinalizationLine(true, "Client and active fit session", currentSession.DisplayName));
            checklist.AppendLine(FinalizationLine(HasMediaFile("BeforeVideoPath"), "Before video", "Record or select the Before video."));
            checklist.AppendLine(FinalizationLine(HasMediaFile("AfterVideoPath"), "After video", "Record or select the After video."));
            checklist.AppendLine(FinalizationLine(HasAnalysisCaptureEvidence() || HasSavedSessionEvidence(), "Saved fit evidence", "Save useful Before, After, or Dual evidence."));
            checklist.AppendLine(FinalizationLine(HasCoreBikeMetrics(), "Core bike measurements", "Complete the final Bike Metrics."));
            checklist.AppendLine(FinalizationLine(HasReportImage(), "Report image", "Choose a Before, After, or Dual report image."));
            checklist.AppendLine();
            checklist.AppendLine("REPORT POLISH");
            checklist.AppendLine(FinalizationLine(hasGoals, "Rider goals", "Recommended for report context."));
            checklist.AppendLine(FinalizationLine(hasBodyAngles, "Rider body measurements", "Optional; add the rider angles used during the fit."));
            checklist.AppendLine(FinalizationLine(hasSummary, "Fit Summary", "Add findings, changes made, or recommendations."));
            checklist.AppendLine(FinalizationLine(hasRecommendations, "Recommendations / follow-up", "Review the smart draft or write your own."));
            checklist.AppendLine(FinalizationLine(qualityNotes.Count == 0, "Measurement quality review", qualityNotes.Count == 0 ? "No broad warnings found." : qualityNotes.Count.ToString() + " item(s) need professional review."));
            checklist.AppendLine();
            checklist.AppendLine("OUTPUT");
            checklist.AppendLine(FinalizationLine(isApproved, "Fitter report approval", isApproved ? "Current report content is approved for delivery." : "Preview, review, and approve the current report."));
            checklist.AppendLine(FinalizationLine(isComplete, "Session status", isComplete ? "Complete" : "Mark complete after reviewing the preview."));
            if (currentSession.ReportDeliveryPreparedUtc != DateTime.MinValue)
                checklist.AppendLine("✓ PREPARED  " + currentSession.ReportDeliveryFormat + " — " + currentSession.ReportDeliveryOutputPath);
            checklist.AppendLine("Reports folder: " + GetSessionReportsFolderPath());

            if (required.Count > 0)
            {
                checklist.AppendLine();
                checklist.AppendLine("ITEMS TO CHECK BEFORE FINAL OUTPUT");
                foreach (string warning in required)
                    checklist.AppendLine("• " + warning);
            }

            finalizationChecklist.Text = checklist.ToString();
            bool ready = required.Count == 0;
            finalizationStatus.Text = (ready && isApproved ? "APPROVED FOR DELIVERY" : ready ? "READY FOR PREVIEW AND APPROVAL" : "NEEDS " + required.Count.ToString() + " REQUIRED STEP(S)") +
                "   ·   Session status: " + Convert.ToString(cmbStatus.SelectedItem) + Environment.NewLine +
                (ready && isApproved ? "Create the client package, ZIP, or portal package below." : ready ? "Preview the client-facing report, then use Review + Approve." : "Use the checklist below to return to the unfinished parts of the fit.");
            finalizationStatus.ForeColor = ready && isApproved ? Color.FromArgb(60, 145, 76) : Color.FromArgb(181, 118, 35);
        }

        private void ShowReportReviewApproval(object sender, EventArgs e)
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Open or create a client fit session first.", "Report Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveCurrentSession();
            List<string> warnings = GetReportReadinessWarnings();
            System.Text.StringBuilder review = new System.Text.StringBuilder();
            review.AppendLine("REPORT READINESS");
            review.AppendLine(warnings.Count == 0 ? "✓ Required report items are ready." : "○ " + warnings.Count.ToString() + " item(s) still need attention.");
            foreach (string warning in warnings)
                review.AppendLine("• " + warning);
            review.AppendLine();
            review.AppendLine("CLIENT-FACING CONTENT");
            review.AppendLine(FinalizationLine(HasReportSummaryContent(), "Fit summary", "Review findings, changes, and recommendations."));
            review.AppendLine(FinalizationLine(HasReportImage(), "Selected evidence", "Review the Before, After, or Dual image."));
            review.AppendLine(FinalizationLine(HasCoreBikeMetrics(), "Final bike metrics", "Confirm the After measurements."));
            review.AppendLine(FinalizationLine(!string.IsNullOrWhiteSpace(currentSession.AssistedMeasurementAccuracyApprovedUtc), "Measurement accuracy review", "Recommended before client delivery."));
            review.AppendLine();
            review.AppendLine("Approval applies only to the current report content. Editing report text, measurements, images, or report options will require approval again.");

            using (ReportReviewApprovalForm form = new ReportReviewApprovalForm(currentSession.DisplayName, review.ToString(), currentSession.ReportApprovalNotes))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                currentSession.ReportApprovalNotes = form.ApprovalNotes;
                currentSession.ReportApprovalFingerprint = BuildReportContentFingerprint();
                currentSession.ReportApprovedUtc = DateTime.UtcNow;
                AddTimelineEvent("Approval", "Report approved by fitter");
                repository.Save(currentSession);
                RefreshFitSessionFinalization();
                UpdateSaveHint("Current client report approved for delivery. Later report edits will require a fresh approval.");
            }
        }

        private bool IsCurrentReportApprovalValid()
        {
            return currentSession != null && currentSession.ReportApprovedUtc != DateTime.MinValue &&
                !string.IsNullOrWhiteSpace(currentSession.ReportApprovalFingerprint) &&
                string.Equals(currentSession.ReportApprovalFingerprint, BuildReportContentFingerprint(), StringComparison.Ordinal);
        }

        private bool EnsureCurrentReportApproval()
        {
            if (IsCurrentReportApprovalValid())
                return true;

            MessageBox.Show(this, "Preview and approve the current report before creating a delivery package. If the report was approved earlier, its client-facing content has changed since then.", "Report Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SelectWorkspaceTab("Review & Deliver");
            return false;
        }

        private string BuildReportContentFingerprint()
        {
            List<string> values = new List<string>();
            values.Add(client == null ? string.Empty : client.DisplayName);
            values.Add(client == null ? string.Empty : client.BikeDescription);
            values.Add(txtTitle.Text);
            values.Add(dtpDate.Value.Date.ToString("yyyy-MM-dd"));
            values.Add(txtGoals.Text);
            values.Add(txtNotes.Text);
            values.Add(txtFitSummaryMainGoal.Text);
            values.Add(txtFitSummaryKeyFindings.Text);
            values.Add(txtFitSummaryChangesMade.Text);
            values.Add(txtFitSummaryRecommendations.Text);
            values.Add(txtFitSummaryFollowUp.Text);
            values.Add(txtHandoffWhatToSend.Text);
            values.Add(txtHandoffClientMessage.Text);
            values.Add(txtHandoffHomework.Text);
            values.Add(txtHandoffNextAppointment.Text);
            values.Add(currentSession == null ? string.Empty : currentSession.TrackingQualityReviewSummary);
            values.Add(currentSession == null ? string.Empty : currentSession.TrackingCalibrationAccuracySummary);
            values.Add(currentSession == null ? string.Empty : currentSession.AssistedMeasurementAccuracySummary);
            if (currentSession != null && currentSession.MeasurementRepeatabilityChecks != null)
                foreach (MeasurementRepeatabilityCheck check in currentSession.MeasurementRepeatabilityChecks)
                    values.Add(check.Summary + check.ApprovedForReport.ToString());
            values.Add(currentSession == null ? string.Empty : currentSession.FavoriteFrameComparisonQuality);
            AddSortedReportImageValues(values, imageBoxes);
            AddSortedTextBoxValues(values, measurementBoxes);
            values.Add(chkShowBeforeMeasurementsInReport.Checked.ToString());
            values.Add(chkShowSideBySideImageInReport.Checked.ToString());
            values.Add(chkShowBeforeImageInReport.Checked.ToString());
            values.Add(chkShowAfterImageInReport.Checked.ToString());
            values.Add(chkShowMeasurementReferenceImageInReport.Checked.ToString());
            values.Add(chkShowMeasurementCaptureTraceInReport.Checked.ToString());
            values.Add(GetReportLogoStyle());
            AddSessionReportValues(values, currentSession);

            string content = string.Join("\u001f", values.ToArray());
            unchecked
            {
                ulong hash = 1469598103934665603UL;
                for (int index = 0; index < content.Length; index++)
                {
                    hash ^= content[index];
                    hash *= 1099511628211UL;
                }
                return hash.ToString("X16", System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        // Session fields the report generator reads that have no editor control feeding the
        // fingerprint above. Without these, editing them after approval left the approval "valid"
        // while the report content had changed. Keep in step with FitSessionReportGenerator.
        private static readonly string[] ReportSessionFieldNames = new string[]
        {
            "ReportLogoStyle", "HandoffInternalNotes",
            "SaddleHeightBefore", "SaddleHeightAfter", "SaddleSetbackBefore", "SaddleSetbackAfter",
            "SaddleTipToGripReachBefore", "SaddleTipToGripReachAfter", "HandlebarXBefore", "HandlebarXAfter",
            "HandlebarYBefore", "HandlebarYAfter", "CleatPositionBefore", "CleatPositionAfter",
            "CrankLengthBefore", "CrankLengthAfter", "HandlebarReachBefore", "HandlebarReachAfter",
            "HandlebarDropBefore", "HandlebarDropAfter", "WheelbaseBefore", "WheelbaseAfter",
            "GripDropBefore", "GripDropAfter", "HandlebarStackBefore", "HandlebarStackAfter", "HandlebarStackReachBefore", "HandlebarStackReachAfter", "BarReachBefore", "BarReachAfter", "EffSeatTubeAngleBefore", "EffSeatTubeAngleAfter", "FrameStackBefore", "FrameStackAfter", "FrameReachBefore", "FrameReachAfter", "BikeMeasurementStandardBefore", "BikeMeasurementStandardAfter",
            "KneeAngleBefore", "KneeAngleAfter", "HipAngleBefore", "HipAngleAfter",
            "AnkleAngleBefore", "AnkleAngleAfter", "TorsoAngleBefore", "TorsoAngleAfter",
            "ShoulderAngleBefore", "ShoulderAngleAfter",
            "BikeMetricsCameraSetupBefore", "BikeMetricsCameraSetupAfter",
            "BikeMetricsCaptureMethodBefore", "BikeMetricsCaptureMethodAfter",
            "BikeMetricsLevelReferenceBefore", "BikeMetricsLevelReferenceAfter",
            "BikeMetricsSetbackConventionBefore", "BikeMetricsSetbackConventionAfter",
            "AssistedMeasurementAccuracyNotes", "AssistedWorkflowRecoverySummary", "DualCameraSynchronizationSummary",
            "FavoriteFrameBeforeNotes", "FavoriteFrameAfterNotes",
            "SmartMeasurementBeforeSummary", "SmartMeasurementAfterSummary",
            "ShortClipTrackingBeforeSummary", "ShortClipTrackingAfterSummary",
            "PedalCycleBeforeSummary", "PedalCycleAfterSummary", "PedalCycleTrendBeforeSummary", "PedalCycleTrendAfterSummary",
            "AssistedBikeLandmarksBeforeSummary", "AssistedBikeLandmarksAfterSummary",
            "SmartMeasurementBeforeEvidencePath", "SmartMeasurementAfterEvidencePath",
            "ShortClipTrackingBeforeEvidencePath", "ShortClipTrackingAfterEvidencePath",
            "PedalCycleBeforeEvidencePath", "PedalCycleAfterEvidencePath",
            "PedalCycleTrendBeforeEvidencePath", "PedalCycleTrendAfterEvidencePath",
            "AssistedBikeLandmarksBeforeEvidencePath", "AssistedBikeLandmarksAfterEvidencePath",
            "MeasurementReferenceImagePath", "BeforeReportImagePath", "AfterReportImagePath", "SideBySideReportImagePath"
        };

        private static void AddSessionReportValues(List<string> values, FitSessionRecord session)
        {
            if (session == null)
                return;

            Type type = session.GetType();
            foreach (string name in ReportSessionFieldNames)
            {
                System.Reflection.PropertyInfo property = type.GetProperty(name);
                object value = property == null ? null : property.GetValue(session, null);
                string text = value == null ? string.Empty : Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
                string fileState = string.Empty;
                if (name.EndsWith("Path", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(text))
                {
                    try
                    {
                        if (File.Exists(text))
                        {
                            FileInfo info = new FileInfo(text);
                            fileState = "|" + info.Length.ToString() + "|" + info.LastWriteTimeUtc.Ticks.ToString();
                        }
                    }
                    catch
                    {
                        fileState = "|unavailable";
                    }
                }
                values.Add("session." + name + "=" + text + fileState);
            }

            if (session.FitPositions != null)
            {
                foreach (FitPositionRecord position in session.FitPositions)
                {
                    values.Add("pos|" + position.Id + "|" + position.Sequence + "|" + position.Name + "|" + position.Phase + "|" +
                        position.ChangeNotes + "|" + position.IsFinal + "|" + position.VideoPath + "|" + position.ImagePath + "|" +
                        position.SaddleHeight + "|" + position.SaddleSetback + "|" + position.SaddleTipToGripReach + "|" +
                        position.HandlebarX + "|" + position.HandlebarY + "|" + position.KneeAngle + "|" + position.HipAngle + "|" + position.AnkleAngle);
                }
            }
        }

        private static void AddSortedTextBoxValues(List<string> values, Dictionary<string, TextBox> boxes)
        {
            List<string> keys = new List<string>(boxes.Keys);
            keys.Sort(StringComparer.Ordinal);
            foreach (string key in keys)
                values.Add(key + "=" + boxes[key].Text);
        }

        private static void AddSortedReportImageValues(List<string> values, Dictionary<string, TextBox> boxes)
        {
            List<string> keys = new List<string>(boxes.Keys);
            keys.Sort(StringComparer.Ordinal);
            foreach (string key in keys)
            {
                string path = boxes[key].Text;
                string fileState = string.Empty;
                try
                {
                    if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                    {
                        FileInfo info = new FileInfo(path);
                        fileState = "|" + info.Length.ToString() + "|" + info.LastWriteTimeUtc.Ticks.ToString();
                    }
                }
                catch
                {
                    fileState = "|unavailable";
                }
                values.Add(key + "=" + path + fileState);
            }
        }

        private void RecordReportDeliveryPrepared(string format, string path)
        {
            if (currentSession == null)
                return;
            currentSession.ReportDeliveryFormat = format;
            currentSession.ReportDeliveryOutputPath = path;
            currentSession.ReportDeliveryPreparedUtc = DateTime.UtcNow;
            repository.Save(currentSession);
            RefreshFitSessionFinalization();
        }

        private static string FinalizationLine(bool ready, string label, string detail)
        {
            return (ready ? "✓ READY   " : "○ CHECK   ") + label + " — " + detail;
        }

        private bool HasAnyBodyAngleMeasurements()
        {
            string[] keys = new string[] { "KneeAngle", "HipAngle", "AnkleAngle", "TorsoAngle", "ShoulderAngle" };
            foreach (string key in keys)
            {
                if (!string.IsNullOrWhiteSpace(GetMeasurementText(key + "Before")) || !string.IsNullOrWhiteSpace(GetMeasurementText(key + "After")))
                    return true;
            }
            return false;
        }

        private bool TryMarkFitSessionComplete()
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Open or create a client fit session first.", "Review & Deliver", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (string.Equals(Convert.ToString(cmbStatus.SelectedItem), "Complete", StringComparison.OrdinalIgnoreCase))
                return true;

            SaveCurrentSession();
            List<string> warnings = GetReportReadinessWarnings();
            string message = warnings.Count == 0
                ? "Mark this fit session Complete?\n\nYou can still reopen and edit it later."
                : "This session still has items to review:\n\n• " + string.Join("\n• ", warnings.ToArray()) + "\n\nMark it Complete anyway?";
            DialogResult result = MessageBox.Show(this, message, "Complete Fit Session", MessageBoxButtons.YesNo, warnings.Count == 0 ? MessageBoxIcon.Question : MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return false;

            cmbStatus.SelectedItem = "Complete";
            SaveCurrentSession();
            Guid sessionId = currentSession.Id;
            RefreshSessions(sessionId);
            RefreshFitSessionFinalization();
            UpdateSaveHint("Fit session marked Complete. It can still be reopened and edited.");
            return true;
        }

        private void RefreshSmartRecommendationStatus()
        {
            if (smartRecommendationStatus == null || smartRecommendationDraft == null)
                return;

            string[] keys = new string[] { "SaddleHeight", "SaddleSetback", "SaddleTipToGripReach", "HandlebarX", "HandlebarY", "KneeAngle", "HipAngle", "AnkleAngle", "TorsoAngle", "ShoulderAngle" };
            int pairs = 0;
            foreach (string key in keys)
            {
                double before;
                double after;
                if (TryParseMeasurementNumber(GetMeasurementText(key + "Before"), out before) && TryParseMeasurementNumber(GetMeasurementText(key + "After"), out after))
                    pairs++;
            }

            bool hasObservations = HasFitChangeObservations();
            smartRecommendationStatus.Text = pairs == 0 && !hasObservations
                ? "Add measurements or fitter observations to build guidance. Nothing is added automatically."
                : pairs.ToString() + " measurement pairs plus fitter observations are available. " + (string.IsNullOrWhiteSpace(smartRecommendationDraft.Text) ? "Build an editable draft when ready." : "Guidance only—review and edit before adding it to the report.");
            smartRecommendationStatus.ForeColor = pairs == 0 && !hasObservations ? Color.FromArgb(181, 118, 35) : Color.FromArgb(60, 145, 76);
        }

        private void GenerateSmartRecommendationDraft()
        {
            if (currentSession == null)
            {
                MessageBox.Show(this, "Open or create a client fit session first.", "Smart Recommendations", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<string> observations = new List<string>();
            List<string> recommendations = new List<string>();
            AddSmartChangeObservation(observations, "SaddleHeight", 2, "mm", "Saddle height was raised", "Saddle height was lowered");
            AddSmartChangeObservation(observations, "SaddleSetback", 2, "mm", "The saddle moved forward", "The saddle moved rearward");
            AddSmartChangeObservation(observations, "SaddleTipToGripReach", 3, "mm", "Saddle-to-grip reach increased", "Saddle-to-grip reach decreased");
            AddSmartChangeObservation(observations, "HandlebarX", 3, "mm", "The handlebar contact point moved forward", "The handlebar contact point moved rearward");
            AddSmartChangeObservation(observations, "HandlebarY", 3, "mm", "The handlebar contact point moved upward", "The handlebar contact point moved downward");
            AddSmartChangeObservation(observations, "KneeAngle", 1, "°", "Knee angle increased", "Knee angle decreased");
            AddSmartChangeObservation(observations, "HipAngle", 1, "°", "Hip angle increased", "Hip angle decreased");
            AddSmartChangeObservation(observations, "AnkleAngle", 1, "°", "Ankle angle increased", "Ankle angle decreased");
            AddSmartChangeObservation(observations, "TorsoAngle", 1, "°", "Body reach angle increased", "Body reach angle decreased");
            AddSmartChangeObservation(observations, "ShoulderAngle", 1, "°", "Back angle became more upright", "Back angle became lower");

            AddFitChangeRecommendation(recommendations, "SaddleHeight", 2, "Recheck knee extension, pelvic stability, and pedaling control after the saddle-height change.");
            AddFitChangeRecommendation(recommendations, "SaddleSetback", 2, "Confirm weight distribution, hip stability, and access to the controls after the saddle-position change.");
            AddFitChangeRecommendation(recommendations, "SaddleTipToGripReach", 3, "Recheck hand pressure, shoulder relaxation, and the rider's ability to sustain the revised reach.");
            AddFitChangeRecommendation(recommendations, "HandlebarX", 3, "Review hand pressure and upper-body relaxation after the horizontal handlebar change.");
            AddFitChangeRecommendation(recommendations, "HandlebarY", 3, "Review neck, shoulder, breathing, and control feedback after the handlebar-height change.");
            AddFitChangeRecommendation(recommendations, "KneeAngle", 1, "Confirm knee extension through a complete pedal cycle using the approved camera view and rider feedback.");
            AddFitChangeRecommendation(recommendations, "HipAngle", 1, "Review hip closure through the pedal cycle and confirm the rider can maintain the position comfortably.");
            AddFitChangeRecommendation(recommendations, "AnkleAngle", 1, "Review the ankle pattern across several pedal cycles instead of relying on a single frame.");
            AddFitChangeRecommendation(recommendations, "TorsoAngle", 1, "Confirm the revised body reach supports relaxed control, breathing, and the rider's stated goals.");
            AddFitChangeRecommendation(recommendations, "ShoulderAngle", 1, "Confirm the revised back angle can be sustained without unwanted neck, shoulder, or hand tension.");
            AddObservationBasedRecommendations(recommendations);

            int availablePairs = CountSmartRecommendationPairs();
            if (availablePairs == 0 && !HasFitChangeObservations())
            {
                MessageBox.Show(this, "Enter at least one Before/After measurement or fitter observation first.", "Fit Change Recommendations", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            System.Text.StringBuilder draft = new System.Text.StringBuilder();
            draft.AppendLine("FIT CHANGE RECOMMENDATION DRAFT");
            draft.AppendLine("Guidance only — fitter review required — not a diagnosis.");
            draft.AppendLine();
            draft.AppendLine("Recorded changes:");
            if (observations.Count > 0)
            {
                foreach (string observation in observations)
                    draft.AppendLine("• " + observation);
            }
            else
                draft.AppendLine("• No measurement change exceeded the review threshold; recommendations below use the fitter's written observations.");

            draft.AppendLine();
            draft.AppendLine("Editable recommendations:");
            if (recommendations.Count == 0)
                draft.AppendLine("• Confirm comfort, control, and pedaling response with the rider before treating the fit changes as final.");
            else
            {
                foreach (string recommendation in recommendations)
                    draft.AppendLine("• " + recommendation);
            }
            draft.AppendLine("• Recheck measurements using the same camera view and crank position when comparison evidence is uncertain.");
            draft.AppendLine("• Reassess after an appropriate adaptation period and revise this guidance using the rider's feedback.");
            draft.AppendLine();
            draft.Append("Fitter note: Edit or remove any statement that does not match the session. Persistent, worsening, or medically concerning symptoms should be evaluated by an appropriate healthcare professional.");

            smartRecommendationDraft.Text = draft.ToString();
            currentSession.FitChangeRecommendationDraft = smartRecommendationDraft.Text;
            SaveCurrentSession();
            RefreshSmartRecommendationStatus();
            UpdateSaveHint("Editable fit-change guidance created and saved with this session. Review it before adding it to the report.");
        }

        private bool HasFitChangeObservations()
        {
            return !string.IsNullOrWhiteSpace(txtGoals.Text) ||
                !string.IsNullOrWhiteSpace(txtNotes.Text) ||
                !string.IsNullOrWhiteSpace(txtFitSummaryKeyFindings.Text) ||
                !string.IsNullOrWhiteSpace(txtFitSummaryChangesMade.Text);
        }

        private void AddFitChangeRecommendation(List<string> recommendations, string key, double minimumChange, string recommendation)
        {
            double before;
            double after;
            if (!TryParseMeasurementNumber(GetMeasurementText(key + "Before"), out before) || !TryParseMeasurementNumber(GetMeasurementText(key + "After"), out after))
                return;
            if (Math.Abs(after - before) >= minimumChange && !recommendations.Contains(recommendation))
                recommendations.Add(recommendation);
        }

        private void AddObservationBasedRecommendations(List<string> recommendations)
        {
            string source = (txtGoals.Text + " " + txtNotes.Text + " " + txtFitSummaryKeyFindings.Text + " " + txtFitSummaryChangesMade.Text).ToLowerInvariant();
            AddKeywordRecommendation(recommendations, source, new string[] { "knee", "kneecap" }, "Use the rider's knee feedback with repeat video and approved measurements to guide any further adjustment.");
            AddKeywordRecommendation(recommendations, source, new string[] { "hand", "wrist", "shoulder", "neck" }, "Recheck hand pressure, wrist position, shoulder relaxation, and control access during the follow-up ride.");
            AddKeywordRecommendation(recommendations, source, new string[] { "saddle", "seat", "sit bone" }, "Recheck saddle comfort, support, and pelvic stability after the rider has spent time in the revised position.");
            AddKeywordRecommendation(recommendations, source, new string[] { "foot", "cleat", "ankle" }, "Review cleat and foot position together with the rider's pedaling pattern before making another change.");
            AddKeywordRecommendation(recommendations, source, new string[] { "pain", "injury", "numb", "tingling" }, "Document the rider's reported symptoms and recommend appropriate clinical evaluation if they persist, worsen, or fall outside bike-fitting scope.");
        }

        private void AddKeywordRecommendation(List<string> recommendations, string source, string[] keywords, string recommendation)
        {
            foreach (string keyword in keywords)
            {
                if (source.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (!recommendations.Contains(recommendation))
                        recommendations.Add(recommendation);
                    return;
                }
            }
        }

        private int CountSmartRecommendationPairs()
        {
            string[] keys = new string[] { "SaddleHeight", "SaddleSetback", "SaddleTipToGripReach", "HandlebarX", "HandlebarY", "KneeAngle", "HipAngle", "AnkleAngle", "TorsoAngle", "ShoulderAngle" };
            int count = 0;
            foreach (string key in keys)
            {
                double before;
                double after;
                if (TryParseMeasurementNumber(GetMeasurementText(key + "Before"), out before) && TryParseMeasurementNumber(GetMeasurementText(key + "After"), out after))
                    count++;
            }
            return count;
        }

        private void AddSmartChangeObservation(List<string> observations, string key, double minimumChange, string unit, string positiveText, string negativeText)
        {
            double before;
            double after;
            if (!TryParseMeasurementNumber(GetMeasurementText(key + "Before"), out before) || !TryParseMeasurementNumber(GetMeasurementText(key + "After"), out after))
                return;

            double change = after - before;
            if (Math.Abs(change) < minimumChange)
                return;
            string direction = change > 0 ? positiveText : negativeText;
            observations.Add(direction + " by " + Math.Abs(change).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " " + unit + " (" + GetMeasurementText(key + "Before") + " → " + GetMeasurementText(key + "After") + ").");
        }

        private void AddSmartDraftToSummary(TextBox destination, string destinationName)
        {
            string draft = smartRecommendationDraft.Text.Trim();
            if (string.IsNullOrWhiteSpace(draft))
            {
                MessageBox.Show(this, "Generate and review a draft first.", "Smart Recommendations", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string existing = destination.Text.Trim();
            destination.Text = string.IsNullOrEmpty(existing) ? draft : existing + Environment.NewLine + Environment.NewLine + draft;
            currentSession.FitChangeRecommendationAppliedText = draft;
            SaveCurrentSession();
            UpdateReportBuilderStatus();
            UpdateSaveHint("Reviewed smart draft added to " + destinationName + ".");
        }

        private void ClearSmartRecommendationDraft()
        {
            string currentDraft = smartRecommendationDraft.Text.Trim();
            string appliedDraft = currentSession == null ? string.Empty : (currentSession.FitChangeRecommendationAppliedText ?? string.Empty).Trim();

            RemoveRecommendationDraftFrom(txtFitSummaryRecommendations, currentDraft);
            RemoveRecommendationDraftFrom(txtFitSummaryFollowUp, currentDraft);
            if (!string.Equals(appliedDraft, currentDraft, StringComparison.Ordinal))
            {
                RemoveRecommendationDraftFrom(txtFitSummaryRecommendations, appliedDraft);
                RemoveRecommendationDraftFrom(txtFitSummaryFollowUp, appliedDraft);
            }

            smartRecommendationDraft.Clear();
            if (currentSession != null)
            {
                currentSession.FitChangeRecommendationDraft = string.Empty;
                currentSession.FitChangeRecommendationAppliedText = string.Empty;
                SaveCurrentSession();
            }
            RefreshSmartRecommendationStatus();
            UpdateReportBuilderStatus();
            UpdateSaveHint("Fit-change draft cleared from the editor and report. Other recommendations were kept.");
        }

        private void RemoveRecommendationDraftFrom(TextBox destination, string draft)
        {
            if (destination == null || string.IsNullOrWhiteSpace(draft) || string.IsNullOrWhiteSpace(destination.Text))
                return;

            destination.Text = destination.Text.Replace(draft, string.Empty).Trim();
        }

        private void UpdateReportBuilderStatus()
        {
            if (loadingSession || reportBuilderStatus == null || reportBuilderOutput == null)
                return;

            bool hasSession = HasActiveFitSession();
            bool hasSummary = HasReportSummaryContent();
            bool hasImages = HasReportImage();
            bool hasMetrics = HasCoreBikeMetrics();
            int ready = 0;
            if (hasSession) ready++;
            if (hasSummary) ready++;
            if (hasImages) ready++;
            if (hasMetrics) ready++;

            reportBuilderStatus.Text = "REPORT READINESS  " + ready + "/4" + Environment.NewLine +
                FormatReportBuilderLine("Client and fit session", hasSession) + Environment.NewLine +
                FormatReportBuilderLine("Fit Summary story", hasSummary) + Environment.NewLine +
                FormatReportBuilderLine("Before / After / Dual report image", hasImages) + Environment.NewLine +
                FormatReportBuilderLine("Final Bike Metrics", hasMetrics) + Environment.NewLine +
                (HasReportHandoffContent() ? "Optional handoff notes are included." : "Optional: add Handoff notes if the client needs instructions.");
            reportBuilderStatus.ForeColor = ready == 4 ? Color.FromArgb(60, 145, 76) : Color.FromArgb(181, 118, 35);

            if (!hasSession)
            {
                reportBuilderOutput.Text = "Open or save a client fit session first. Report previews and packages will then stay inside that session’s Reports folder.";
                reportBuilderOutput.ForeColor = Color.FromArgb(181, 118, 35);
                return;
            }

            reportBuilderOutput.Text = "Output folder: " + GetSessionReportsFolderPath() + Environment.NewLine +
                (IsCurrentReportApprovalValid() ? "APPROVED: current report content is ready for a delivery package." : "NOT YET APPROVED: preview the report, then approve it in Review & Deliver.");
            reportBuilderOutput.ForeColor = Color.FromArgb(74, 87, 81);
        }

        private static string FormatReportBuilderLine(string label, bool ready)
        {
            return (ready ? "READY  " : "NEEDS STEP  ") + label;
        }

        private bool HasReportSummaryContent()
        {
            return !string.IsNullOrWhiteSpace(txtFitSummaryMainGoal.Text) ||
                !string.IsNullOrWhiteSpace(txtFitSummaryKeyFindings.Text) ||
                !string.IsNullOrWhiteSpace(txtFitSummaryChangesMade.Text) ||
                !string.IsNullOrWhiteSpace(txtFitSummaryRecommendations.Text) ||
                !string.IsNullOrWhiteSpace(txtFitSummaryFollowUp.Text);
        }

        private bool HasReportHandoffContent()
        {
            return !string.IsNullOrWhiteSpace(txtHandoffWhatToSend.Text) ||
                !string.IsNullOrWhiteSpace(txtHandoffClientMessage.Text) ||
                !string.IsNullOrWhiteSpace(txtHandoffHomework.Text) ||
                !string.IsNullOrWhiteSpace(txtHandoffNextAppointment.Text);
        }

        private void ReviewMetrics_Click(object sender, EventArgs e)
        {
            List<string> issues = new List<string>();
            List<string> warnings = new List<string>();

            ReviewRequiredMetric(issues, "Saddle height", "SaddleHeight", "Use Guided Capture or Distance from BB center to saddle top. Confirm the value is entered in mm.");
            ReviewRequiredMetric(issues, "Saddle setback", "SaddleSetback", "Use horizontal distance from BB vertical line to saddle tip. Negative is OK when the saddle tip is behind the BB.");
            ReviewRequiredMetric(issues, "Grip reach", "SaddleTipToGripReach", "Use the horizontal distance from the saddle tip to the trough of the grip.");
            ReviewRequiredMetric(issues, "BB to grip reach", "HandlebarX", "Use the horizontal distance from the BB centre to the trough of the grip.");
            ReviewRequiredMetric(issues, "BB to grip stack", "HandlebarY", "Use the vertical distance from the BB centre to the trough of the grip. Recheck image level/calibration if this looks strange.");

            ReviewMetricRangeBothSides(warnings, "Saddle height", "SaddleHeight", 500, 900, "mm", "Recheck calibration and the BB → saddle top points.");
            ReviewMetricRangeBothSides(warnings, "Saddle setback", "SaddleSetback", -120, 60, "mm", "Behind BB should be negative; check the sign and saddle-tip point.");
            ReviewMetricRangeBothSides(warnings, "Grip reach", "SaddleTipToGripReach", 350, 800, "mm", "Confirm the saddle tip and the trough of the grip.");
            ReviewMetricRangeBothSides(warnings, "BB to grip reach", "HandlebarX", 300, 700, "mm", "Confirm the horizontal distance from the BB to the trough of the grip.");
            ReviewMetricRangeBothSides(warnings, "BB to grip stack", "HandlebarY", 400, 950, "mm", "Confirm image level and vertical direction.");

            ReviewMetricRangeBothSides(warnings, "Knee angle", "KneeAngle", 90, 175, "degrees", "Confirm hip, knee, and ankle landmarks and use the intended crank position.");
            ReviewMetricRangeBothSides(warnings, "Hip angle", "HipAngle", 25, 150, "degrees", "Confirm shoulder, hip, and knee landmarks.");
            ReviewMetricRangeBothSides(warnings, "Ankle angle", "AnkleAngle", 55, 175, "degrees", "Confirm knee, ankle, and toe landmarks.");
            ReviewMetricRangeBothSides(warnings, "Body reach", "TorsoAngle", 20, 180, "degrees", "Confirm hip, shoulder, and hand-contact landmarks.");
            ReviewMetricRangeBothSides(warnings, "Back angle", "ShoulderAngle", 5, 85, "degrees", "Confirm hip and shoulder landmarks and image level.");

            ReviewMeasurementChange(warnings, "Saddle height", "SaddleHeight", 60, "mm");
            ReviewMeasurementChange(warnings, "Saddle setback", "SaddleSetback", 50, "mm");
            ReviewMeasurementChange(warnings, "Knee angle", "KneeAngle", 20, "°");
            ReviewMeasurementChange(warnings, "Hip angle", "HipAngle", 20, "°");
            ReviewMeasurementChange(warnings, "Back angle", "ShoulderAngle", 20, "°");
            ReviewMeasurementImageQuality(warnings);
            ReviewGuidedCaptureQuality(warnings);

            string message;
            MessageBoxIcon icon;
            if (issues.Count == 0 && warnings.Count == 0)
            {
                message = "Measurement quality check passed.\n\nThe key bike measurements and entered rider angles look consistent with the broad advisory checks.\n\nNext action: preview the report and confirm the values still match your professional judgment.";
                icon = MessageBoxIcon.Information;
            }
            else
            {
                message = "Measurement Quality Review\n\n";
                if (issues.Count > 0)
                    message += "Missing key values:\n- " + string.Join("\n- ", issues.ToArray()) + "\n\n";
                if (warnings.Count > 0)
                    message += "Values to double-check:\n- " + string.Join("\n- ", warnings.ToArray()) + "\n\n";
                message += "Next action: recheck the reference frame, calibration, landmarks, or manual entries as needed.\n\nThese checks are advisory. They do not diagnose the rider and never block saving or reporting.";
                icon = issues.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information;
            }

            UpdateSaveHint(issues.Count == 0 && warnings.Count == 0 ? "Measurement quality review passed." : "Measurement quality review found items to check.");
            MessageBox.Show(this, message, "Measurement Quality Review", MessageBoxButtons.OK, icon);
        }

        private void ReviewMetricRangeBothSides(List<string> warnings, string label, string metricKey, double minimum, double maximum, string unit, string nextAction)
        {
            ReviewMetricRange(warnings, label + " Before", metricKey + "Before", minimum, maximum, unit, nextAction);
            ReviewMetricRange(warnings, label + " After", metricKey + "After", minimum, maximum, unit, nextAction);
        }

        private void ReviewMeasurementChange(List<string> warnings, string label, string metricKey, double maximumChange, string unit)
        {
            double before;
            double after;
            if (!TryParseMeasurementNumber(GetMeasurementText(metricKey + "Before"), out before) ||
                !TryParseMeasurementNumber(GetMeasurementText(metricKey + "After"), out after))
                return;

            double change = Math.Abs(after - before);
            if (change > maximumChange)
                warnings.Add(label + ": Before/After changed by " + change.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " " + unit + ". Confirm both measurements used the same reference method and frame position.");
        }

        private void ReviewMeasurementImageQuality(List<string> warnings)
        {
            string path = imageBoxes.ContainsKey("MeasurementReferenceImagePath") ? imageBoxes["MeasurementReferenceImagePath"].Text : string.Empty;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                warnings.Add("Measurement reference image is missing. Add a clear side-view image if guided measurements were used.");
                return;
            }

            try
            {
                using (Image image = Image.FromFile(path))
                {
                    if (image.Width < 960 || image.Height < 540)
                        warnings.Add("Measurement reference image is only " + image.Width.ToString() + " × " + image.Height.ToString() + ". A sharper image may improve landmark placement.");
                }
            }
            catch
            {
                warnings.Add("Measurement reference image could not be checked. Re-open it before finalizing measurements.");
            }
        }

        private void ReviewGuidedCaptureQuality(List<string> warnings)
        {
            if (currentSession == null)
                return;

            if (!string.IsNullOrWhiteSpace(currentSession.BikeMetricsCaptureMethodBefore) &&
                !string.Equals(currentSession.BikeMetricsCameraSetupBefore, "Confirmed", StringComparison.OrdinalIgnoreCase))
                warnings.Add("Before guided bike capture did not confirm the camera setup checklist.");
            if (!string.IsNullOrWhiteSpace(currentSession.BikeMetricsCaptureMethodAfter) &&
                !string.Equals(currentSession.BikeMetricsCameraSetupAfter, "Confirmed", StringComparison.OrdinalIgnoreCase))
                warnings.Add("After guided bike capture did not confirm the camera setup checklist.");
            if (!string.IsNullOrWhiteSpace(currentSession.BikeMetricsCaptureMethodBefore) &&
                string.Equals(currentSession.BikeMetricsLevelReferenceBefore, "Not set", StringComparison.OrdinalIgnoreCase))
                warnings.Add("Before guided bike capture has no level reference. This is fine for a truly level image; otherwise recheck horizontal and vertical values.");
            if (!string.IsNullOrWhiteSpace(currentSession.BikeMetricsCaptureMethodAfter) &&
                string.Equals(currentSession.BikeMetricsLevelReferenceAfter, "Not set", StringComparison.OrdinalIgnoreCase))
                warnings.Add("After guided bike capture has no level reference. This is fine for a truly level image; otherwise recheck horizontal and vertical values.");
        }

        private void ReviewSession_Click(object sender, EventArgs e)
        {
            try
            {
                SaveCurrentSession();
                if (currentSession == null)
                {
                    UpdateSaveHint("Open or create a client fit session first, then check report readiness.");
                    MessageBox.Show(this, "Open or create a client fit session first so Cassette Motion Pro knows what to review.", "Review Session", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                List<string> ready = new List<string>();
                List<string> missing = new List<string>();
                List<string> optional = new List<string>();

                ReviewTextField(ready, missing, "Session title", currentSession.Title, "Add a clear session title on the Overview tab.");
                ReviewTextField(ready, optional, "Rider goals", currentSession.Goals, "Optional, but useful for the report story.");
                ReviewFileField(ready, missing, "Before video", currentSession.BeforeVideoPath, "Use Client Files → Add videos → Before Video.");
                ReviewFileField(ready, missing, "After video", currentSession.AfterVideoPath, "Use Client Files → Add videos → After Video.");
                ReviewFileField(ready, optional, "Side-by-side report image", currentSession.SideBySideReportImagePath, "Use Report Images or Client Files to add before/after photos, then combine them.");
                ReviewFileField(ready, optional, "Measurement reference image", currentSession.MeasurementReferenceImagePath, "Use Bike Metrics measurement reference image if you want the report to show it.");
                ReviewMetricReady(ready, missing, "Saddle height After", "SaddleHeightAfter", "Add the final saddle height on Bike Metrics.");
                ReviewMetricReady(ready, missing, "Saddle setback After", "SaddleSetbackAfter", "Add the final saddle setback on Bike Metrics. Behind BB should be negative.");
                ReviewMetricReady(ready, missing, "Saddle tip to grip reach After", "SaddleTipToGripReachAfter", "Add the final saddle tip to grip reach on Bike Metrics.");
                ReviewMetricReady(ready, missing, "Handlebar X After", "HandlebarXAfter", "Add final Handlebar X on Bike Metrics.");
                ReviewMetricReady(ready, missing, "Handlebar Y After", "HandlebarYAfter", "Add final Handlebar Y on Bike Metrics.");
                ReviewTextField(ready, optional, "Fit Summary", currentSession.FitSummaryMainGoal + currentSession.FitSummaryKeyFindings + currentSession.FitSummaryChangesMade + currentSession.FitSummaryRecommendations + currentSession.FitSummaryFollowUp, "Optional, but this makes the report feel much more professional.");

                string message = BuildSessionReviewMessage(ready, missing, optional);
                MessageBoxIcon icon = missing.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning;
                UpdateSaveHint(missing.Count == 0 ? "Session review passed. Ready to preview or generate." : "Session review found items to complete before the report.");
                MessageBox.Show(this, message, "Review Session", MessageBoxButtons.OK, icon);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The session review could not be completed.\n\n" + exception.Message, "Review Session", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReviewTextField(List<string> ready, List<string> missing, string label, string value, string nextAction)
        {
            if (string.IsNullOrWhiteSpace(value))
                missing.Add(label + ": missing. Next action: " + nextAction);
            else
                ready.Add(label);
        }

        private void ReviewFileField(List<string> ready, List<string> missing, string label, string path, string nextAction)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                missing.Add(label + ": missing. Next action: " + nextAction);
                return;
            }

            if (!File.Exists(path))
            {
                missing.Add(label + ": file path is saved, but the file was not found. Next action: re-add it from Client Files.");
                return;
            }

            ready.Add(label);
        }

        private void ReviewMetricReady(List<string> ready, List<string> missing, string label, string measurementKey, string nextAction)
        {
            string value = GetMeasurementText(measurementKey);
            if (string.IsNullOrWhiteSpace(value))
                missing.Add(label + ": missing. Next action: " + nextAction);
            else
                ready.Add(label + " = " + value);
        }

        private string BuildSessionReviewMessage(List<string> ready, List<string> missing, List<string> optional)
        {
            string message = missing.Count == 0 ? "Session Review: ready for report.\n\n" : "Session Review: a few things still need attention.\n\n";

            if (ready.Count > 0)
                message += "Ready:\n- " + string.Join("\n- ", ready.ToArray()) + "\n\n";

            if (missing.Count > 0)
                message += "Complete before final report:\n- " + string.Join("\n- ", missing.ToArray()) + "\n\n";

            if (optional.Count > 0)
                message += "Optional polish:\n- " + string.Join("\n- ", optional.ToArray()) + "\n\n";

            message += missing.Count == 0
                ? "Next action: Preview the report, then Generate, Package, or Zip it."
                : "Next action: fill the missing items, then press Review again.";

            return message;
        }

        private bool ConfirmReportReadinessBeforeOutput(string actionName)
        {
            List<string> warnings = GetReportReadinessWarnings();
            if (warnings.Count == 0)
                return true;

            string message = actionName + " can continue, but this fit session is missing a few items.\n\n" +
                "Items to check:\n- " + string.Join("\n- ", warnings.ToArray()) + "\n\n" +
                "Choose Yes to continue anyway, or No to go back and finish the session.";
            DialogResult result = MessageBox.Show(this, message, "Report readiness check", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                UpdateSaveHint("Report paused. Complete the readiness items, then try again.");
                return false;
            }

            UpdateSaveHint(actionName + " continued with readiness items still needing review.");
            return true;
        }

        private List<string> GetReportReadinessWarnings()
        {
            List<string> warnings = new List<string>();

            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
            {
                warnings.Add("Open or create a client fit session first.");
                return warnings;
            }

            AddReportFileWarning(warnings, "Before video", currentSession.BeforeVideoPath, "save a Before video from Video Studio.");
            AddReportFileWarning(warnings, "After video", currentSession.AfterVideoPath, "save an After video from Video Studio.");

            if (!HasAnalysisCaptureEvidence() && !HasSavedSessionEvidence())
                warnings.Add("Save at least one useful Before, After, or Dual evidence file.");

            if (!HasReportImage())
                warnings.Add("Choose or save a report image.");

            AddReportMetricWarning(warnings, "Saddle height After", "SaddleHeightAfter");
            AddReportMetricWarning(warnings, "Saddle setback After", "SaddleSetbackAfter");
            AddReportMetricWarning(warnings, "Saddle tip to grip reach After", "SaddleTipToGripReachAfter");
            AddReportMetricWarning(warnings, "Handlebar X After", "HandlebarXAfter");
            AddReportMetricWarning(warnings, "Handlebar Y After", "HandlebarYAfter");

            return warnings;
        }

        private static void AddReportFileWarning(List<string> warnings, string label, string path, string nextAction)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                warnings.Add(label + " is missing - " + nextAction);
                return;
            }

            if (!File.Exists(path))
                warnings.Add(label + " is selected, but the file was not found - re-add it from Client Files.");
        }

        private void AddReportMetricWarning(List<string> warnings, string label, string metricKey)
        {
            if (string.IsNullOrWhiteSpace(GetMeasurementText(metricKey)))
                warnings.Add(label + " is missing on Bike Metrics.");
        }

        private void ReviewRequiredMetric(List<string> issues, string label, string metricKey, string nextAction)
        {
            string before = GetMeasurementText(metricKey + "Before");
            string after = GetMeasurementText(metricKey + "After");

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

        private void ReviewMetricRange(List<string> warnings, string label, string measurementKey, double minimum, double maximum, string unit, string nextAction)
        {
            string value = GetMeasurementText(measurementKey);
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

        private string GetMeasurementText(string key)
        {
            if (!measurementBoxes.ContainsKey(key))
                return string.Empty;

            return measurementBoxes[key].Text.Trim();
        }

        private static bool TryParseMeasurementNumber(string value, out double number)
        {
            return MeasurementNumber.TryParse(value, out number);
        }

        private void GenerateReport_Click(object sender, EventArgs e)
        {
            if (!BeginOutputOperation()) return;
            try
            {
                SaveCurrentSession();
                if (!ConfirmReportReadinessBeforeOutput("Generate report"))
                    return;

                string reportPath = FitSessionReportGenerator.Generate(client, currentSession);
                AddTimelineEvent("Report", "Report generated: " + Path.GetFileName(reportPath));
                MarkAssistedWorkflowReportGenerated();
                UpdateSaveHint("Report saved to this session’s Reports folder.");
                MessageBox.Show(this,
                    "The report was saved in this fit session’s Reports folder.\n\n" + reportPath,
                    "Report created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The report could not be created.\n\n" + exception.Message, "Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { EndOutputOperation(); }
        }

        private void PreviewReport_Click(object sender, EventArgs e)
        {
            if (!BeginOutputOperation()) return;
            try
            {
                SaveCurrentSession();
                if (!ConfirmReportReadinessBeforeOutput("Preview report"))
                    return;

                string reportPath = FitSessionReportGenerator.Generate(client, currentSession);
                AddTimelineEvent("Report", "Report preview generated: " + Path.GetFileName(reportPath));
                MarkAssistedWorkflowReportGenerated();
                Process.Start(reportPath);
                UpdateSaveHint("Report preview opened. Use Print / Save PDF after reviewing it.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The report preview could not be opened.\n\n" + exception.Message, "Report Preview", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { EndOutputOperation(); }
        }

        private void ReportPackage_Click(object sender, EventArgs e)
        {
            if (!BeginOutputOperation()) return;
            try
            {
                SaveCurrentSession();
                if (!ConfirmReportReadinessBeforeOutput("Package report"))
                    return;
                if (!EnsureCurrentReportApproval())
                    return;

                string packageFolder = FitSessionReportGenerator.GeneratePackage(client, currentSession);
                AddTimelineEvent("Delivery", "Report package prepared: " + Path.GetFileName(packageFolder));
                MarkAssistedWorkflowReportGenerated();
                RecordReportDeliveryPrepared("Client report package", packageFolder);
                Process.Start(packageFolder);
                UpdateSaveHint("Report package created and opened.");
                MessageBox.Show(this,
                    "The report package was created in this fit session’s Reports folder.\n\n" +
                    packageFolder + "\n\n" +
                    "It includes the client report HTML, copied report images and client handoff notes.\n\n" +
                    "Fitter-only files (summary, metrics review, internal notes) are in the \"Fitter Only\" subfolder. Do not send that subfolder to the client; the ZIP leaves it out automatically.",
                    "Report package created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The report package could not be created.\n\n" + exception.Message, "Report Package", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { EndOutputOperation(); }
        }

        private void ZipReportPackage_Click(object sender, EventArgs e)
        {
            if (!BeginOutputOperation()) return;
            try
            {
                SaveCurrentSession();
                if (!ConfirmReportReadinessBeforeOutput("Zip report package"))
                    return;
                if (!EnsureCurrentReportApproval())
                    return;

                string zipPath = FitSessionReportGenerator.GeneratePackageZip(client, currentSession);
                AddTimelineEvent("Delivery", "ZIP package prepared: " + Path.GetFileName(zipPath));
                MarkAssistedWorkflowReportGenerated();
                RecordReportDeliveryPrepared("Client ZIP package", zipPath);
                Process.Start(Path.GetDirectoryName(zipPath));
                UpdateSaveHint("Zipped report package created in this session’s Reports folder.");
                MessageBox.Show(this,
                    "The zipped report package was created in this fit session’s Reports folder.\n\n" +
                    zipPath + "\n\n" +
                    "The ZIP contains only client-safe files. Fitter-only files stay in the package folder.",
                    "Zipped report package created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The zipped report package could not be created.\n\n" + exception.Message, "Zip Report Package", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { EndOutputOperation(); }
        }

        private void ClientPortalPackage_Click(object sender, EventArgs e)
        {
            if (!BeginOutputOperation()) return;
            try
            {
                SaveCurrentSession();
                if (!ConfirmReportReadinessBeforeOutput("Build client portal package") || !ConfirmClientPortalReadiness())
                    return;
                if (!EnsureCurrentReportApproval())
                    return;

                string packageFolder = FitSessionReportGenerator.GenerateClientPortalPackage(client, currentSession);
                AddTimelineEvent("Delivery", "Client portal package prepared: " + Path.GetFileName(packageFolder));
                MarkAssistedWorkflowReportGenerated();
                RecordReportDeliveryPrepared("Client portal package", packageFolder);
                Process.Start(packageFolder);
                UpdateSaveHint("Client portal package and upload-ready zip created in this session’s Reports folder.");
                MessageBox.Show(this,
                    "The client portal package is ready.\n\n" + packageFolder + "\n\n" +
                    "Open index.html to review the client experience. A matching zip was created beside the folder for future portal upload. Fitter-only internal notes were excluded.",
                    "Client portal package created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The client portal package could not be created.\n\n" + exception.Message, "Client Portal Package", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { EndOutputOperation(); }
        }

        private bool BeginOutputOperation()
        {
            if (outputInProgress)
            {
                UpdateSaveHint("Please wait—the current report action is still finishing.");
                return false;
            }
            outputInProgress = true;
            UseWaitCursor = true;
            return true;
        }

        private void EndOutputOperation()
        {
            outputInProgress = false;
            UseWaitCursor = false;
        }

        private bool ConfirmClientPortalReadiness()
        {
            List<string> missing = new List<string>();
            if (string.IsNullOrWhiteSpace(currentSession.FitSummaryRecommendations))
                missing.Add("Client recommendations");
            if (string.IsNullOrWhiteSpace(currentSession.FitSummaryFollowUp) && string.IsNullOrWhiteSpace(currentSession.HandoffClientMessage) && string.IsNullOrWhiteSpace(currentSession.HandoffHomework))
                missing.Add("Client follow-up plan or ride instructions");
            if (AutomatedFitEvidenceBuilder.Collect(currentSession).Images.Count == 0)
                missing.Add("At least one approved report image");

            if (missing.Count == 0)
                return true;

            string detail = "CLIENT PORTAL READINESS\n\nStill missing:\n- " + string.Join("\n- ", missing.ToArray()) +
                "\n\nThe package can still be created, but these client-facing sections will show as not recorded. Continue?";
            return MessageBox.Show(this, detail, "Client Portal Package", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        private void OpenReports_Click(object sender, EventArgs e)
        {
            string folderPath = HasActiveFitSession() ? GetSessionReportsFolderPath() : client.ReportsPath;
            OpenClientFolder(folderPath, HasActiveFitSession() ? "Active session reports" : "Reports");
        }

        private void MarkAssistedWorkflowReportGenerated()
        {
            if (currentSession == null)
                return;
            currentSession.AssistedWorkflowReportGeneratedUtc = DateTime.UtcNow;
            currentSession.AssistedWorkflowLastStage = "Report";
            currentSession.AssistedWorkflowLastSavedUtc = DateTime.UtcNow;
            repository.Save(currentSession);
            UpdateWorkflowChecklist();
        }

        private string GetReportLogoStyle()
        {
            if (cmbReportLogoStyle.SelectedIndex == 1)
                return "CM";
            if (cmbReportLogoStyle.SelectedIndex == 2)
                return "None";
            return "Full";
        }

        private void SetReportLogoStyle(string value)
        {
            if (string.Equals(value, "CM", StringComparison.OrdinalIgnoreCase))
                cmbReportLogoStyle.SelectedIndex = 1;
            else if (string.Equals(value, "None", StringComparison.OrdinalIgnoreCase))
                cmbReportLogoStyle.SelectedIndex = 2;
            else
                cmbReportLogoStyle.SelectedIndex = 0;
        }

        private void BrowseReportImage(string key)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                string viewName = GetReportImageViewName(key);
                dialog.Title = "Choose " + viewName.ToLowerInvariant() + " report image";
                dialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files|*.*";
                dialog.RestoreDirectory = true;
                if (Directory.Exists(client.PhotosPath))
                    dialog.InitialDirectory = client.PhotosPath;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        SaveCurrentSession();
                        imageBoxes[key].Text = ImportReportImage(dialog.FileName, viewName);
                        if (key == "SideBySideReportImagePath" && imageBoxes.ContainsKey("MeasurementReferenceImagePath"))
                            imageBoxes["MeasurementReferenceImagePath"].Text = imageBoxes[key].Text;
                        SaveCurrentSession();
                        RefreshVideoWorkspaceSummary();
                        if (key == "SideBySideReportImagePath")
                            UpdateSaveHint("Side-by-side image saved and set as the Bike Metrics measurement image.");
                        else
                            UpdateSaveHint(viewName + " report image saved to this session’s Photos folder.");
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(this, "The report image could not be imported into the client folder.\n\n" + exception.Message, "Report image", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void OpenReportImagesFolderForSaving()
        {
            try
            {
                SaveCurrentSession();
                string folderPath = GetSessionReportImagesFolderPath();
                Directory.CreateDirectory(folderPath);
                ReportImageSaveTarget.SetActiveFolder(folderPath);
                Process.Start(folderPath);
                UpdateSaveHint("Report Images folder opened. Save or copy report screenshots here, then click Use Latest.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The Report Images folder could not be opened.\n\n" + exception.Message, "Report Images", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetReportImagesSaveFolder()
        {
            try
            {
                SaveCurrentSession();
                string folderPath = GetSessionReportImagesFolderPath();
                Directory.CreateDirectory(folderPath);
                ReportImageSaveTarget.SetActiveFolder(folderPath);

                if (prepareCaptureFolder != null)
                    prepareCaptureFolder(folderPath);

                Clipboard.SetText(folderPath);
                UpdateSaveHint("Report Images save folder set and copied. Save report screenshots here: " + folderPath);
                MessageBox.Show(
                    this,
                    "Report Images save folder is ready for this active fit session.\n\n" +
                    "The folder path was also copied, so if Windows asks where to save, paste it into the folder box.",
                    "Report Images",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The Report Images save folder could not be set.\n\n" + exception.Message, "Report Images", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CopyReportImagesFolderPath()
        {
            try
            {
                SaveCurrentSession();
                string folderPath = GetSessionReportImagesFolderPath();
                Directory.CreateDirectory(folderPath);
                ReportImageSaveTarget.SetActiveFolder(folderPath);
                Clipboard.SetText(folderPath);
                UpdateSaveHint("Report Images folder path copied. Paste it into the Windows save dialog if needed.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The Report Images folder path could not be copied.\n\n" + exception.Message, "Report Images", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UseLatestReportImage(string key)
        {
            try
            {
                SaveCurrentSession();
                string folderPath = GetSessionReportImagesFolderPath();
                Directory.CreateDirectory(folderPath);
                ReportImageSaveTarget.SetActiveFolder(folderPath);

                string latestImagePath = FindLatestReportImageFile(folderPath, key);
                if (string.IsNullOrEmpty(latestImagePath))
                {
                    MessageBox.Show(
                        this,
                        "No report images were found yet.\n\nOpen the Report Images folder, save or copy an image there, then click Use Latest again.",
                        "Report Images",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                imageBoxes[key].Text = latestImagePath;
                if (key == "SideBySideReportImagePath" && imageBoxes.ContainsKey("MeasurementReferenceImagePath"))
                    imageBoxes["MeasurementReferenceImagePath"].Text = latestImagePath;

                SaveCurrentSession();
                RefreshVideoWorkspaceSummary();

                string viewName = GetReportImageViewName(key);
                if (key == "SideBySideReportImagePath")
                    UpdateSaveHint("Latest side-by-side image selected and set as the Bike Metrics measurement image: " + Path.GetFileName(latestImagePath));
                else
                    UpdateSaveHint("Latest " + viewName.ToLowerInvariant() + " report image selected: " + Path.GetFileName(latestImagePath));
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The latest report image could not be selected.\n\n" + exception.Message, "Report Images", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FindLatestImageFile(string folderPath)
        {
            return FindLatestImageFile(folderPath, string.Empty);
        }

        private static string FindLatestReportImageFile(string folderPath, string key)
        {
            string prefix = string.Empty;
            if (key == "BeforeReportImagePath")
                prefix = "Before-ReportImage-";
            else if (key == "AfterReportImagePath")
                prefix = "After-ReportImage-";

            if (!string.IsNullOrEmpty(prefix))
            {
                string matchingImage = FindLatestImageFile(folderPath, prefix);
                if (!string.IsNullOrEmpty(matchingImage))
                    return matchingImage;
            }

            return FindLatestImageFile(folderPath);
        }

        private static string FindLatestImageFile(string folderPath, string requiredPrefix)
        {
            if (!Directory.Exists(folderPath))
                return string.Empty;

            string[] extensions = new[] { "*.jpg", "*.jpeg", "*.png", "*.bmp", "*.gif" };
            string latestPath = string.Empty;
            DateTime latestWriteTime = DateTime.MinValue;

            foreach (string extension in extensions)
            {
                foreach (string path in Directory.GetFiles(folderPath, extension, SearchOption.TopDirectoryOnly))
                {
                    if (!string.IsNullOrEmpty(requiredPrefix) && !Path.GetFileName(path).StartsWith(requiredPrefix, StringComparison.OrdinalIgnoreCase))
                        continue;

                    DateTime writeTime = File.GetLastWriteTime(path);
                    if (writeTime > latestWriteTime)
                    {
                        latestWriteTime = writeTime;
                        latestPath = path;
                    }
                }
            }

            return latestPath;
        }

        private string GetReportImageViewName(string key)
        {
            if (key.StartsWith("Before"))
                return "Before";
            if (key.StartsWith("After"))
                return "After";
            if (key.StartsWith("Measurement"))
                return "Measurement reference";
            return "Side-by-side";
        }

        private string ImportReportImage(string sourcePath, string viewName)
        {
            string destinationDirectory = Path.Combine(client.PhotosPath, "Fit Sessions", currentSession.StorageFolderName, "Report Images");
            Directory.CreateDirectory(destinationDirectory);

            string extension = Path.GetExtension(sourcePath);
            string destinationPath = Path.Combine(destinationDirectory, viewName + extension);
            if (string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destinationPath), StringComparison.OrdinalIgnoreCase))
                return destinationPath;

            if (File.Exists(destinationPath))
            {
                string name = Path.GetFileNameWithoutExtension(destinationPath);
                destinationPath = Path.Combine(destinationDirectory, name + "_" + DateTime.Now.ToString("HHmmss") + extension);
            }

            File.Copy(sourcePath, destinationPath, false);
            return destinationPath;
        }

        private string CreateBeforeAfterCombinedImage(string beforePath, string afterPath)
        {
            string destinationDirectory = Path.Combine(client.SideBySidePath, "Fit Sessions", currentSession.StorageFolderName);
            Directory.CreateDirectory(destinationDirectory);

            string destinationPath = Path.Combine(destinationDirectory, "Before_After_Side_by_side.jpg");
            if (File.Exists(destinationPath))
                destinationPath = Path.Combine(destinationDirectory, "Before_After_Side_by_side_" + DateTime.Now.ToString("HHmmss") + ".jpg");

            using (Image before = Image.FromFile(beforePath))
            using (Image after = Image.FromFile(afterPath))
            {
                const int labelHeight = 46;
                const int padding = 18;
                const int gap = 16;
                const int panelWidth = 850;
                const int panelHeight = 900;
                int canvasWidth = (panelWidth * 2) + gap + (padding * 2);
                int canvasHeight = panelHeight + labelHeight + (padding * 2);

                using (Bitmap combined = new Bitmap(canvasWidth, canvasHeight))
                using (Graphics graphics = Graphics.FromImage(combined))
                using (Brush background = new SolidBrush(Color.FromArgb(18, 24, 31)))
                using (Brush imagePanelBrush = new SolidBrush(Color.FromArgb(8, 12, 16)))
                using (Brush labelBrush = new SolidBrush(Color.White))
                using (Brush accentBrush = new SolidBrush(Color.FromArgb(184, 243, 74)))
                using (Font labelFont = new Font("Segoe UI", 18F, FontStyle.Bold))
                using (Pen dividerPen = new Pen(Color.FromArgb(76, 91, 106), 2F))
                using (Pen panelPen = new Pen(Color.FromArgb(76, 91, 106), 1F))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.FillRectangle(background, 0, 0, canvasWidth, canvasHeight);

                    Rectangle beforePanel = new Rectangle(padding, padding + labelHeight, panelWidth, panelHeight);
                    Rectangle afterPanel = new Rectangle(padding + panelWidth + gap, padding + labelHeight, panelWidth, panelHeight);

                    graphics.DrawString("BEFORE", labelFont, accentBrush, beforePanel.Left, padding + 8);
                    graphics.DrawString("AFTER", labelFont, labelBrush, afterPanel.Left, padding + 8);
                    graphics.DrawLine(dividerPen, padding + panelWidth + (gap / 2), padding + 8, padding + panelWidth + (gap / 2), canvasHeight - padding);

                    graphics.FillRectangle(imagePanelBrush, beforePanel);
                    graphics.FillRectangle(imagePanelBrush, afterPanel);
                    graphics.DrawRectangle(panelPen, beforePanel);
                    graphics.DrawRectangle(panelPen, afterPanel);
                    graphics.DrawImage(before, GetCenteredImageRectangle(before, beforePanel));
                    graphics.DrawImage(after, GetCenteredImageRectangle(after, afterPanel));

                    combined.Save(destinationPath, ImageFormat.Jpeg);
                }
            }

            return destinationPath;
        }

        private static Rectangle GetCenteredImageRectangle(Image image, Rectangle bounds)
        {
            if (image == null || image.Width <= 0 || image.Height <= 0)
                return bounds;

            double widthScale = bounds.Width / (double)image.Width;
            double heightScale = bounds.Height / (double)image.Height;
            double scale = Math.Min(widthScale, heightScale);
            int width = Math.Max(1, (int)Math.Round(image.Width * scale));
            int height = Math.Max(1, (int)Math.Round(image.Height * scale));
            int left = bounds.Left + ((bounds.Width - width) / 2);
            int top = bounds.Top + ((bounds.Height - height) / 2);
            return new Rectangle(left, top, width, height);
        }

        private void OpenReportImage(string key)
        {
            string path = imageBoxes[key].Text;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show(this, "Choose an existing image file first.", "Image required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Process.Start(path);
        }

        private void OpenSingle(string key)
        {
            string path = mediaBoxes[key].Text;
            if (!ValidateVideo(path))
                return;
            PrepareAnalysisCaptureFolder();
            SetFitCommandCenterMode("Analyze");
            Close();
            if (openVideo != null)
                openVideo(path);
        }

        private void OpenPair(string firstKey, string secondKey)
        {
            string first = mediaBoxes[firstKey].Text;
            string second = mediaBoxes[secondKey].Text;
            if (!ValidateVideo(first) || !ValidateVideo(second))
                return;
            PrepareAnalysisCaptureFolder();
            SetFitCommandCenterMode("Analyze: Before + After");
            Close();
            if (openVideoPair != null)
            {
                openVideoPair(first, second);
            }
            else if (openVideo != null)
            {
                openVideo(first);
                openVideo(second);
            }
        }

        private void OpenAnalysisCapturesFolder()
        {
            try
            {
                PrepareAnalysisCaptureFolder();
                Process.Start(GetSessionAnalysisCapturesFolderPath());
                RefreshAnalysisCapturesStatus();
                UpdateSaveHint("Analysis Captures folder is ready for this fit session.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The Analysis Captures folder could not be opened.\n\n" + exception.Message, "Analysis Captures", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
