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
    // Client stage: overview goals, fit protocol and templates, client history, follow-ups, repeat fits, client files.
    // The shared fields, constructor and layout are in BikeFitWorkspaceForm.cs.
    public partial class BikeFitWorkspaceForm
    {
        private TabPage BuildOverviewTab()
        {
            TabPage page = NewTab(SessionSetupTabName);
            TableLayoutPanel table = NewEditorTable();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;

            Label setupHeading = new Label();
            setupHeading.Text = "Session setup";
            setupHeading.Dock = DockStyle.Fill;
            setupHeading.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            setupHeading.ForeColor = CassetteMotionTheme.Ink;
            setupHeading.TextAlign = ContentAlignment.MiddleLeft;
            int headingRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            table.Controls.Add(setupHeading, 0, headingRow);
            table.SetColumnSpan(setupHeading, 2);

            Control templates = BuildFitTemplatePanel();
            int templateRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 226));
            table.Controls.Add(templates, 0, templateRow);
            table.SetColumnSpan(templates, 2);

            Control protocol = BuildFitProtocolPanel();
            int protocolRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 380));
            table.Controls.Add(protocol, 0, protocolRow);
            table.SetColumnSpan(protocol, 2);

            txtTitle.TextChanged += delegate { UpdateWorkflowChecklist(); };
            AddEditorRow(table, "Session title", txtTitle, 38);

            dtpDate.Format = DateTimePickerFormat.Long;
            dtpDate.Dock = DockStyle.Fill;
            AddEditorRow(table, "Session date", dtpDate, 38);

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Assessment", "In progress", "Complete" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.Dock = DockStyle.Fill;
            AddEditorRow(table, "Status", cmbStatus, 38);

            txtGoals.Multiline = true;
            txtGoals.ScrollBars = ScrollBars.Vertical;
            txtGoals.Dock = DockStyle.Fill;
            txtGoals.TextChanged += delegate { UpdateWorkflowChecklist(); };
            AddEditorRow(table, "Rider goals", txtGoals, 170);

            Label help = new Label();
            help.Text = "Capture the rider’s comfort, performance, injury, and event goals before making changes.";
            help.Dock = DockStyle.Top;
            help.Height = 54;
            help.ForeColor = Color.FromArgb(92, 104, 98);
            help.Padding = new Padding(0, 12, 0, 0);
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            table.Controls.Add(help, 1, row);

            page.AutoScroll = true;
            page.Controls.Add(table);
            return page;
        }

        private Control BuildFitProtocolPanel()
        {
            GroupBox group = new GroupBox();
            group.Text = "Guided fit protocol";
            group.Dock = DockStyle.Fill;
            group.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            group.ForeColor = CassetteMotionTheme.Ink;
            group.Padding = new Padding(12, 10, 12, 10);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 3;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            cmbFitProtocol.Dock = DockStyle.Fill;
            cmbFitProtocol.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (FitProtocol protocol in FitProtocolCatalog.LoadAll())
                cmbFitProtocol.Items.Add(protocol);
            cmbFitProtocol.SelectedIndexChanged += delegate { ChangeFitProtocol(); };

            fitProtocolProgress.Dock = DockStyle.Fill;
            fitProtocolProgress.TextAlign = ContentAlignment.MiddleRight;
            fitProtocolProgress.ForeColor = Color.FromArgb(91, 139, 0);
            fitProtocolProgress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            fitProtocolSummary.Dock = DockStyle.Fill;
            fitProtocolSummary.BackColor = Color.FromArgb(248, 252, 238);
            fitProtocolSummary.ForeColor = CassetteMotionTheme.Muted;
            fitProtocolSummary.Padding = new Padding(10, 8, 10, 8);
            fitProtocolSummary.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            fitProtocolSteps.Dock = DockStyle.Fill;
            fitProtocolSteps.FlowDirection = FlowDirection.TopDown;
            fitProtocolSteps.WrapContents = false;
            fitProtocolSteps.AutoScroll = true;
            fitProtocolSteps.Padding = new Padding(0, 4, 0, 4);

            layout.Controls.Add(cmbFitProtocol, 0, 0);
            layout.Controls.Add(fitProtocolProgress, 1, 0);
            layout.Controls.Add(fitProtocolSummary, 0, 1);
            layout.SetColumnSpan(fitProtocolSummary, 2);
            layout.Controls.Add(fitProtocolSteps, 0, 2);
            layout.SetColumnSpan(fitProtocolSteps, 2);
            group.Controls.Add(layout);
            if (cmbFitProtocol.Items.Count > 0)
                cmbFitProtocol.SelectedIndex = 0;
            return group;
        }

        private void ChangeFitProtocol()
        {
            FitProtocol protocol = cmbFitProtocol.SelectedItem as FitProtocol;
            if (protocol == null)
                return;

            if (!loadingFitProtocol && currentSession != null && !string.Equals(currentSession.FitProtocolBikeType, protocol.BikeType, StringComparison.OrdinalIgnoreCase))
            {
                currentSession.FitProtocolBikeType = protocol.BikeType;
                currentSession.FitProtocolCompletedSteps = string.Empty;
                SaveCurrentSession();
            }
            BuildFitProtocolSteps(protocol);
        }

        private void BuildFitProtocolSteps(FitProtocol protocol)
        {
            loadingFitProtocol = true;
            fitProtocolSteps.SuspendLayout();
            fitProtocolSteps.Controls.Clear();
            HashSet<string> completed = GetCompletedFitProtocolSteps();
            foreach (FitProtocolStep step in protocol.Steps)
            {
                CheckBox check = new CheckBox();
                check.Name = step.Id;
                check.Text = step.Stage + "  ·  " + step.Title + " — " + step.Guidance;
                check.Checked = completed.Contains(step.Id);
                check.AutoSize = false;
                check.Width = Math.Max(760, fitProtocolSteps.ClientSize.Width - 28);
                check.Height = 30;
                check.Font = new Font("Segoe UI", 9F, step.Stage == "FIT" ? FontStyle.Bold : FontStyle.Regular);
                check.ForeColor = check.Checked ? CassetteMotionTheme.Success : CassetteMotionTheme.Ink;
                check.CheckedChanged += FitProtocolStep_CheckedChanged;
                fitProtocolSteps.Controls.Add(check);
            }
            fitProtocolSummary.Text = protocol.BikeType + " protocol · " + protocol.Summary + " Check each step as it is completed; progress is saved with this fit session.";
            fitProtocolSteps.ResumeLayout();
            loadingFitProtocol = false;
            UpdateFitProtocolProgress();
        }

        private void FitProtocolStep_CheckedChanged(object sender, EventArgs e)
        {
            if (loadingFitProtocol)
                return;
            CheckBox changed = sender as CheckBox;
            if (changed == null)
                return;
            if (!HasActiveFitSession())
            {
                loadingFitProtocol = true;
                changed.Checked = false;
                loadingFitProtocol = false;
                MessageBox.Show(this, "Open or create a fit session first. Protocol progress is saved with that session.", "Fit Protocol", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            HashSet<string> completed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Control control in fitProtocolSteps.Controls)
            {
                CheckBox check = control as CheckBox;
                if (check != null && check.Checked)
                    completed.Add(check.Name);
                if (check != null)
                    check.ForeColor = check.Checked ? CassetteMotionTheme.Success : CassetteMotionTheme.Ink;
            }
            currentSession.FitProtocolCompletedSteps = string.Join(";", new List<string>(completed).ToArray());
            SaveCurrentSession();
            UpdateFitProtocolProgress();
        }

        private HashSet<string> GetCompletedFitProtocolSteps()
        {
            HashSet<string> completed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.FitProtocolCompletedSteps))
                return completed;
            foreach (string id in currentSession.FitProtocolCompletedSteps.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                completed.Add(id.Trim());
            return completed;
        }

        private void UpdateFitProtocolProgress()
        {
            int total = 0;
            int complete = 0;
            foreach (Control control in fitProtocolSteps.Controls)
            {
                CheckBox check = control as CheckBox;
                if (check == null)
                    continue;
                total++;
                if (check.Checked)
                    complete++;
            }
            fitProtocolProgress.Text = total == 0 ? "No protocol" : complete.ToString() + " / " + total.ToString() + " complete";
            fitProtocolProgress.ForeColor = total > 0 && complete == total ? CassetteMotionTheme.Success : Color.FromArgb(91, 139, 0);
        }

        private void SelectFitProtocol(string bikeType)
        {
            if (string.IsNullOrWhiteSpace(bikeType))
                bikeType = "Road";
            loadingFitProtocol = true;
            int selected = 0;
            for (int index = 0; index < cmbFitProtocol.Items.Count; index++)
            {
                FitProtocol protocol = cmbFitProtocol.Items[index] as FitProtocol;
                if (protocol != null && string.Equals(protocol.BikeType, bikeType, StringComparison.OrdinalIgnoreCase))
                    selected = index;
            }
            if (cmbFitProtocol.Items.Count > 0)
                cmbFitProtocol.SelectedIndex = selected;
            if (currentSession != null && string.IsNullOrWhiteSpace(currentSession.FitProtocolBikeType))
            {
                FitProtocol selectedProtocol = cmbFitProtocol.SelectedItem as FitProtocol;
                if (selectedProtocol != null)
                    currentSession.FitProtocolBikeType = selectedProtocol.BikeType;
            }
            loadingFitProtocol = false;
            ChangeFitProtocol();
        }

        private Control BuildFitTemplatePanel()
        {
            GroupBox group = new GroupBox();
            group.Text = "Saved fitting template";
            group.Dock = DockStyle.Fill;
            group.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            group.ForeColor = Color.FromArgb(37, 48, 43);
            group.Padding = new Padding(12, 10, 12, 10);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            cmbFitTemplate.Dock = DockStyle.Fill;
            cmbFitTemplate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFitTemplate.SelectedIndexChanged += delegate { UpdateFitTemplatePreview(); };

            fitTemplatePreview.Dock = DockStyle.Fill;
            fitTemplatePreview.BackColor = Color.FromArgb(248, 252, 238);
            fitTemplatePreview.ForeColor = Color.FromArgb(74, 87, 81);
            fitTemplatePreview.Padding = new Padding(10, 8, 10, 8);
            fitTemplatePreview.Font = new Font("Segoe UI", 9F);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = true;
            Button apply = CreateButton("Apply Template", true);
            apply.Size = new Size(135, 34);
            apply.Click += delegate { ApplySelectedFitTemplate(); };
            Button saveCustom = CreateButton("Save Current as Custom", false);
            saveCustom.Size = new Size(190, 34);
            saveCustom.Click += delegate { SaveCurrentFitTemplate(); };
            Button delete = CreateButton("Delete Custom", false);
            delete.Size = new Size(130, 34);
            delete.Click += delegate { DeleteSelectedFitTemplate(); };
            Button refresh = CreateButton("Refresh", false);
            refresh.Size = new Size(90, 34);
            refresh.Click += delegate { RefreshFitTemplates(null); };
            actions.Controls.Add(apply);
            actions.Controls.Add(saveCustom);
            actions.Controls.Add(delete);
            actions.Controls.Add(refresh);

            layout.Controls.Add(cmbFitTemplate, 0, 0);
            layout.Controls.Add(fitTemplatePreview, 0, 1);
            layout.Controls.Add(actions, 0, 2);
            group.Controls.Add(layout);
            RefreshFitTemplates(null);
            return group;
        }

        private void RefreshFitTemplates(string selectName)
        {
            string name = selectName;
            FitSessionTemplate selected = cmbFitTemplate.SelectedItem as FitSessionTemplate;
            if (string.IsNullOrWhiteSpace(name) && selected != null)
                name = selected.Name;

            cmbFitTemplate.BeginUpdate();
            cmbFitTemplate.Items.Clear();
            foreach (FitSessionTemplate template in templateRepository.LoadAll())
                cmbFitTemplate.Items.Add(template);
            cmbFitTemplate.EndUpdate();

            int selectedIndex = -1;
            for (int index = 0; index < cmbFitTemplate.Items.Count; index++)
            {
                FitSessionTemplate template = cmbFitTemplate.Items[index] as FitSessionTemplate;
                if (template != null && string.Equals(template.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    selectedIndex = index;
                    break;
                }
            }
            cmbFitTemplate.SelectedIndex = selectedIndex >= 0 ? selectedIndex : (cmbFitTemplate.Items.Count > 0 ? 0 : -1);
            UpdateFitTemplatePreview();
        }

        private void UpdateFitTemplatePreview()
        {
            FitSessionTemplate template = cmbFitTemplate.SelectedItem as FitSessionTemplate;
            if (template == null)
            {
                fitTemplatePreview.Text = "No fitting template selected.";
                return;
            }

            string active = currentSession != null && string.Equals(currentSession.FitTemplateName, template.Name, StringComparison.OrdinalIgnoreCase) ? "ACTIVE TEMPLATE\n" : string.Empty;
            fitTemplatePreview.Text = active + template.BikeType + " · " + (template.IsBuiltIn ? "Built-in" : "Custom") + Environment.NewLine +
                "Fit focus: " + template.MeasurementFocus + Environment.NewLine +
                "Client questions: " + template.GoalsPrompt;
        }

        private void ApplySelectedFitTemplate()
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Open or create a fit session first, then apply the template.", "Fit Templates", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FitSessionTemplate template = cmbFitTemplate.SelectedItem as FitSessionTemplate;
            if (template == null)
                return;

            DialogResult choice = MessageBox.Show(this,
                "Apply \"" + template.Name + "\"?\n\nYes: replace the current Fit Summary draft fields.\nNo: fill only empty Fit Summary fields.\nCancel: make no changes.\n\nVideos, images, and measurements are never changed.",
                "Apply Fit Template", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (choice == DialogResult.Cancel)
                return;

            bool replace = choice == DialogResult.Yes;
            ApplyTemplateText(txtFitSummaryMainGoal, template.MainGoalPrompt, replace);
            ApplyTemplateText(txtFitSummaryRecommendations, template.RecommendationPrompt, replace);
            ApplyTemplateText(txtFitSummaryFollowUp, template.FollowUpPrompt, replace);
            currentSession.FitTemplateName = template.Name;
            currentSession.FitTemplateBikeType = template.BikeType;
            if (string.IsNullOrWhiteSpace(currentSession.FitProtocolBikeType))
            {
                currentSession.FitProtocolBikeType = template.BikeType;
                SelectFitProtocol(template.BikeType);
            }
            if (string.Equals(Convert.ToString(cmbStatus.SelectedItem), "Assessment", StringComparison.OrdinalIgnoreCase))
                cmbStatus.SelectedItem = "In progress";
            SaveCurrentSession();
            UpdateFitTemplatePreview();
            UpdateWorkflowChecklist();
            UpdateSaveHint(template.Name + " template applied. Review and personalize the Fit Summary draft before reporting.");
        }

        private static void ApplyTemplateText(TextBox destination, string value, bool replace)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;
            if (replace || string.IsNullOrWhiteSpace(destination.Text))
                destination.Text = value;
        }

        private void SaveCurrentFitTemplate()
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Open or create a fit session first.", "Fit Templates", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Name this reusable template. Before saving, remove client names or private details from the Fit Summary fields.",
                "Save Custom Fit Template", "My Fit Template").Trim();
            if (string.IsNullOrWhiteSpace(name))
                return;

            FitSessionTemplate selected = cmbFitTemplate.SelectedItem as FitSessionTemplate;
            FitSessionTemplate template = new FitSessionTemplate();
            template.Name = name;
            template.BikeType = selected != null ? selected.BikeType : "Custom";
            template.MeasurementFocus = selected != null ? selected.MeasurementFocus : "Use the measurements and evidence appropriate to this fitting workflow.";
            template.GoalsPrompt = selected != null ? selected.GoalsPrompt : "Clarify the rider’s goals, comfort, performance needs, and riding context.";
            template.MainGoalPrompt = txtFitSummaryMainGoal.Text.Trim();
            template.RecommendationPrompt = txtFitSummaryRecommendations.Text.Trim();
            template.FollowUpPrompt = txtFitSummaryFollowUp.Text.Trim();
            templateRepository.Save(template);
            RefreshFitTemplates(name);
            UpdateSaveHint("Custom fit template saved for use with any client: " + name + ".");
        }

        private void DeleteSelectedFitTemplate()
        {
            FitSessionTemplate template = cmbFitTemplate.SelectedItem as FitSessionTemplate;
            if (template == null)
                return;
            if (template.IsBuiltIn)
            {
                MessageBox.Show(this, "Built-in templates cannot be deleted. You can save a customized copy instead.", "Fit Templates", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(this, "Delete the custom template \"" + template.Name + "\"?", "Delete Fit Template", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return;
            templateRepository.Delete(template);
            RefreshFitTemplates(null);
            UpdateSaveHint("Custom fit template deleted.");
        }

        private TabPage BuildClientHistoryTab()
        {
            TabPage page = NewTab("Client History");
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(22, 18, 22, 18);
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            Label introduction = new Label();
            introduction.Dock = DockStyle.Fill;
            introduction.Font = new Font("Segoe UI", 10F);
            introduction.ForeColor = Color.FromArgb(74, 87, 81);
            introduction.Text = "Review this client’s saved fits without changing them. Compare a previous fit’s final measurements with the active fit’s Before and After values.";

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.SplitterDistance = 390;
            split.Panel1.Padding = new Padding(0, 0, 12, 0);
            split.Panel2.Padding = new Padding(12, 0, 0, 0);

            historySessionList.Dock = DockStyle.Fill;
            historySessionList.View = View.Details;
            historySessionList.FullRowSelect = true;
            historySessionList.HideSelection = false;
            historySessionList.MultiSelect = false;
            historySessionList.Columns.Add("Previous fit", 150);
            historySessionList.Columns.Add("Date", 82);
            historySessionList.Columns.Add("Status", 78);
            historySessionList.Columns.Add("Adaptation", 110);
            historySessionList.SelectedIndexChanged += delegate { UpdateClientHistoryComparison(); };
            split.Panel1.Controls.Add(historySessionList);

            TableLayoutPanel comparison = new TableLayoutPanel();
            comparison.Dock = DockStyle.Fill;
            comparison.ColumnCount = 1;
            comparison.RowCount = 3;
            comparison.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            comparison.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            comparison.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            historyStatus.Dock = DockStyle.Fill;
            historyStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            historyStatus.ForeColor = Color.FromArgb(37, 48, 43);
            historyStatus.TextAlign = ContentAlignment.MiddleLeft;

            historySummary.Dock = DockStyle.Fill;
            historySummary.Multiline = true;
            historySummary.ReadOnly = true;
            historySummary.ScrollBars = ScrollBars.Vertical;
            historySummary.BackColor = Color.White;
            historySummary.ForeColor = Color.FromArgb(74, 87, 81);

            historyComparisonList.Dock = DockStyle.Fill;
            historyComparisonList.View = View.Details;
            historyComparisonList.FullRowSelect = true;
            historyComparisonList.GridLines = true;
            historyComparisonList.Columns.Add("Measurement", 150);
            historyComparisonList.Columns.Add("Previous final", 100);
            historyComparisonList.Columns.Add("Current before", 100);
            historyComparisonList.Columns.Add("Current final", 100);
            historyComparisonList.Columns.Add("Since previous", 110);

            comparison.Controls.Add(historyStatus, 0, 0);
            comparison.Controls.Add(historySummary, 0, 1);
            comparison.Controls.Add(historyComparisonList, 0, 2);
            split.Panel2.Controls.Add(comparison);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            Button openFit = CreateButton("Open Selected Fit", true);
            openFit.Size = new Size(150, 34);
            openFit.Click += delegate { OpenSelectedHistorySession(); };
            Button startRepeat = CreateButton("Start Repeat Fit", true);
            startRepeat.Size = new Size(150, 34);
            startRepeat.Click += delegate { StartRepeatFitFromSelectedHistory(); };
            Button openFolder = CreateButton("Open Fit Folder", false);
            openFolder.Size = new Size(135, 34);
            openFolder.Click += delegate { OpenSelectedHistoryFolder(); };
            Button refresh = CreateButton("Refresh History", false);
            refresh.Size = new Size(135, 34);
            refresh.Click += delegate { RefreshClientHistory(); };
            Button followUp = CreateButton("Add Follow-up", true);
            followUp.Size = new Size(135, 34);
            followUp.Click += delegate { AddClientFollowUp(); };
            Button positions = CreateButton("Position History", true);
            positions.Size = new Size(145, 34);
            positions.Click += ShowFitPositionHistory;
            actions.Controls.Add(positions);
            actions.Controls.Add(followUp);
            actions.Controls.Add(startRepeat);
            actions.Controls.Add(openFit);
            actions.Controls.Add(openFolder);
            actions.Controls.Add(refresh);

            root.Controls.Add(introduction, 0, 0);
            root.Controls.Add(split, 0, 1);
            root.Controls.Add(actions, 0, 2);
            page.Controls.Add(root);
            return page;
        }

        private void RefreshClientHistory()
        {
            Guid selectedId = Guid.Empty;
            if (historySessionList.SelectedItems.Count > 0)
            {
                FitSessionRecord selected = historySessionList.SelectedItems[0].Tag as FitSessionRecord;
                if (selected != null)
                    selectedId = selected.Id;
            }

            historySessionList.BeginUpdate();
            historySessionList.Items.Clear();
            foreach (FitSessionRecord session in repository.LoadAll())
            {
                if (currentSession != null && currentSession.Id != Guid.Empty && session.Id == currentSession.Id)
                    continue;
                ListViewItem item = new ListViewItem(new[]
                {
                    session.DisplayName,
                    session.SessionDate == DateTime.MinValue ? "" : session.SessionDate.ToString("MMM d, yyyy"),
                    session.Status ?? string.Empty,
                    GetLatestFollowUpStatus(session)
                });
                item.Tag = session;
                historySessionList.Items.Add(item);
            }
            historySessionList.EndUpdate();

            ListViewItem itemToSelect = null;
            foreach (ListViewItem item in historySessionList.Items)
            {
                FitSessionRecord session = item.Tag as FitSessionRecord;
                if (session != null && session.Id == selectedId)
                    itemToSelect = item;
            }
            if (itemToSelect == null && historySessionList.Items.Count > 0)
                itemToSelect = historySessionList.Items[0];
            if (itemToSelect != null)
                itemToSelect.Selected = true;
            else
                UpdateClientHistoryComparison();
        }

        private void UpdateClientHistoryComparison()
        {
            historyComparisonList.Items.Clear();
            historySummary.Clear();
            FitSessionRecord previous = GetSelectedHistorySession();
            if (previous == null)
            {
                historyStatus.Text = "No previous saved fit is available for this client yet.";
                return;
            }
            if (currentSession == null)
            {
                historyStatus.Text = "Open or create the current fit to compare it with history.";
                return;
            }

            string repeatSource = currentSession.RepeatFitSourceSessionId == previous.Id ? " · REPEAT-FIT SOURCE" : string.Empty;
            historyStatus.Text = previous.DisplayName + "  →  " + currentSession.DisplayName + repeatSource;
            historySummary.Text =
                "Previous fit: " + previous.SessionDate.ToString("MMM d, yyyy") + " · " + (previous.Status ?? "No status") + Environment.NewLine +
                "Template: " + (string.IsNullOrWhiteSpace(previous.FitTemplateName) ? "Not recorded" : previous.FitTemplateName) + Environment.NewLine +
                "Main goal: " + HistoryText(previous.FitSummaryMainGoal, previous.Goals) + Environment.NewLine +
                "Changes made: " + HistoryText(previous.FitSummaryChangesMade, "Not recorded") + Environment.NewLine +
                "Recommendations: " + HistoryText(previous.FitSummaryRecommendations, "Not recorded") + Environment.NewLine +
                "Follow-up plan: " + HistoryText(previous.FitSummaryFollowUp, "Not recorded") +
                BuildFollowUpHistory(previous);

            AddHistoryMetric("Saddle height", previous.SaddleHeightAfter, GetMeasurementText("SaddleHeightBefore"), GetMeasurementText("SaddleHeightAfter"), "mm");
            AddHistoryMetric("Saddle setback", previous.SaddleSetbackAfter, GetMeasurementText("SaddleSetbackBefore"), GetMeasurementText("SaddleSetbackAfter"), "mm");
            AddHistoryMetric("Grip reach", previous.SaddleTipToGripReachAfter, GetMeasurementText("SaddleTipToGripReachBefore"), GetMeasurementText("SaddleTipToGripReachAfter"), "mm");
            AddHistoryMetric("BB to grip reach", previous.HandlebarXAfter, GetMeasurementText("HandlebarXBefore"), GetMeasurementText("HandlebarXAfter"), "mm");
            AddHistoryMetric("BB to grip stack", previous.HandlebarYAfter, GetMeasurementText("HandlebarYBefore"), GetMeasurementText("HandlebarYAfter"), "mm");
            AddHistoryMetric("Knee angle", previous.KneeAngleAfter, GetMeasurementText("KneeAngleBefore"), GetMeasurementText("KneeAngleAfter"), "°");
            AddHistoryMetric("Hip angle", previous.HipAngleAfter, GetMeasurementText("HipAngleBefore"), GetMeasurementText("HipAngleAfter"), "°");
            AddHistoryMetric("Ankle angle", previous.AnkleAngleAfter, GetMeasurementText("AnkleAngleBefore"), GetMeasurementText("AnkleAngleAfter"), "°");
            AddHistoryMetric("Body reach", previous.TorsoAngleAfter, GetMeasurementText("TorsoAngleBefore"), GetMeasurementText("TorsoAngleAfter"), "°");
            AddHistoryMetric("Back angle", previous.ShoulderAngleAfter, GetMeasurementText("ShoulderAngleBefore"), GetMeasurementText("ShoulderAngleAfter"), "°");
        }

        private void AddHistoryMetric(string label, string previousFinal, string currentBefore, string currentFinal, string unit)
        {
            string currentReference = string.IsNullOrWhiteSpace(currentFinal) ? currentBefore : currentFinal;
            string difference = "—";
            double previousNumber;
            double currentNumber;
            if (TryParseMeasurementNumber(previousFinal, out previousNumber) && TryParseMeasurementNumber(currentReference, out currentNumber))
            {
                double change = currentNumber - previousNumber;
                difference = (change > 0 ? "+" : "") + change.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " " + unit;
            }
            historyComparisonList.Items.Add(new ListViewItem(new[]
            {
                label,
                HistoryValue(previousFinal),
                HistoryValue(currentBefore),
                HistoryValue(currentFinal),
                difference
            }));
        }

        private static string HistoryValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "—" : value.Trim();
        }

        private static string HistoryText(string preferred, string fallback)
        {
            return string.IsNullOrWhiteSpace(preferred) ? (string.IsNullOrWhiteSpace(fallback) ? "Not recorded" : fallback.Trim()) : preferred.Trim();
        }

        private static string GetLatestFollowUpStatus(FitSessionRecord session)
        {
            FitFollowUpEntry latest = GetLatestFollowUp(session);
            return latest == null ? "Not checked" : latest.AdaptationStatus;
        }

        private static FitFollowUpEntry GetLatestFollowUp(FitSessionRecord session)
        {
            if (session == null || session.FollowUps == null || session.FollowUps.Count == 0)
                return null;
            FitFollowUpEntry latest = null;
            foreach (FitFollowUpEntry entry in session.FollowUps)
            {
                if (entry != null && (latest == null || entry.CheckInDate > latest.CheckInDate ||
                    (entry.CheckInDate == latest.CheckInDate && entry.CreatedUtc > latest.CreatedUtc)))
                    latest = entry;
            }
            return latest;
        }

        private static string BuildFollowUpHistory(FitSessionRecord session)
        {
            if (session == null || session.FollowUps == null || session.FollowUps.Count == 0)
                return Environment.NewLine + Environment.NewLine + "ADAPTATION FOLLOW-UPS\r\nNo check-ins recorded yet.";

            List<FitFollowUpEntry> entries = new List<FitFollowUpEntry>(session.FollowUps);
            entries.Sort(delegate(FitFollowUpEntry left, FitFollowUpEntry right)
            {
                return right.CheckInDate.CompareTo(left.CheckInDate);
            });
            System.Text.StringBuilder text = new System.Text.StringBuilder();
            text.AppendLine();
            text.AppendLine();
            text.AppendLine("ADAPTATION FOLLOW-UPS");
            foreach (FitFollowUpEntry entry in entries)
            {
                if (entry == null)
                    continue;
                text.Append(entry.CheckInDate.ToString("MMM d, yyyy"));
                text.Append(" · " + HistoryText(entry.AdaptationStatus, "No status"));
                text.Append(" · Comfort " + entry.ComfortScore.ToString() + "/10");
                text.Append(" · " + entry.RidesCompleted.ToString() + " ride(s)");
                if (!string.IsNullOrWhiteSpace(entry.RiderFeedback))
                    text.AppendLine().Append("Feedback: " + entry.RiderFeedback.Trim());
                if (!string.IsNullOrWhiteSpace(entry.Symptoms))
                    text.AppendLine().Append("Symptoms: " + entry.Symptoms.Trim());
                if (!string.IsNullOrWhiteSpace(entry.FitterActions))
                    text.AppendLine().Append("Actions: " + entry.FitterActions.Trim());
                if (entry.HasNextCheckIn && entry.NextCheckInDate != DateTime.MinValue)
                    text.AppendLine().Append("Next check-in: " + entry.NextCheckInDate.ToString("MMM d, yyyy"));
                text.AppendLine().AppendLine();
            }
            return text.ToString().TrimEnd();
        }

        private void AddClientFollowUp()
        {
            FitSessionRecord target = GetSelectedHistorySession();
            if (target == null && currentSession != null && currentSession.Id != Guid.Empty)
                target = currentSession;
            if (target == null)
            {
                MessageBox.Show(this, "Save a fit session or select a previous fit first.", "Client Follow-up", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FitFollowUpForm form = new FitFollowUpForm(target.DisplayName))
            {
                if (form.ShowDialog(this) != DialogResult.OK || form.Entry == null)
                    return;
                if (target.FollowUps == null)
                    target.FollowUps = new List<FitFollowUpEntry>();
                target.FollowUps.Add(form.Entry);
                repository.Save(target);
            }

            if (currentSession != null && target.Id == currentSession.Id)
                currentSession = target;
            RefreshSessions(currentSession == null ? Guid.Empty : currentSession.Id);
            RefreshClientHistory();
            UpdateClientHistoryComparison();
            UpdateSaveHint("Client follow-up saved to " + target.DisplayName + ".");
        }

        private FitSessionRecord GetSelectedHistorySession()
        {
            return historySessionList.SelectedItems.Count == 0 ? null : historySessionList.SelectedItems[0].Tag as FitSessionRecord;
        }

        private void OpenRepeatFitWorkflow()
        {
            if (currentSession != null && currentSession.Id != Guid.Empty)
            {
                StartRepeatFitFromSession(currentSession);
                return;
            }

            RefreshClientHistory();
            SelectWorkspaceTab("Client History");
            UpdateSaveHint(historySessionList.Items.Count == 0
                ? "No saved fit is available yet. Complete the first fit before starting a repeat fit."
                : "Choose the fit you want to use as context, then click Start Repeat Fit.");
        }

        private void StartRepeatFitFromSelectedHistory()
        {
            FitSessionRecord source = GetSelectedHistorySession();
            if (source == null)
            {
                MessageBox.Show(this, "Select a saved fit first.", "Start Repeat Fit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            StartRepeatFitFromSession(source);
        }

        private void StartRepeatFitFromSession(FitSessionRecord source)
        {
            if (source == null || source.Id == Guid.Empty)
                return;

            if (currentSession != null && currentSession.Id == Guid.Empty)
            {
                DialogResult result = MessageBox.Show(this, "Start a repeat fit and discard the current unsaved draft?", "Start Repeat Fit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;
            }
            else if (currentSession != null)
            {
                SaveCurrentSession();
            }

            FitSessionRecord repeat = new FitSessionRecord();
            repeat.SessionDate = DateTime.Today;
            repeat.Title = "Repeat Fit - " + DateTime.Today.ToString("MMM d, yyyy");
            repeat.Status = "Assessment";
            repeat.RepeatFitSourceSessionId = source.Id;
            repeat.BikeMeasurementStandardBefore = FitSessionRecord.RetulMeasurementStandard;
            repeat.BikeMeasurementStandardAfter = FitSessionRecord.RetulMeasurementStandard;
            repeat.RepeatFitSourceTitle = source.DisplayName;
            repeat.RepeatFitSourceDate = source.SessionDate;
            repeat.FitTemplateName = source.FitTemplateName;
            repeat.FitTemplateBikeType = source.FitTemplateBikeType;
            repeat.FitProtocolBikeType = string.IsNullOrWhiteSpace(source.FitProtocolBikeType) ? source.FitTemplateBikeType : source.FitProtocolBikeType;
            repeat.Goals = source.Goals;
            repeat.Notes = BuildRepeatFitContext(source);
            // Body measurements rarely change between fits; carry them over so sizing can be rechecked straight away.
            repeat.RiderHeight = source.RiderHeight;
            repeat.RiderInseam = source.RiderInseam;
            repeat.RiderSternalNotchHeight = source.RiderSternalNotchHeight;
            repeat.RiderArmLength = source.RiderArmLength;
            repeat.RiderShoulderWidth = source.RiderShoulderWidth;
            repeat.RiderFlexibility = source.RiderFlexibility;
            repeat.SizingBikeType = source.SizingBikeType;
            repeat.SizingRidingStyle = source.SizingRidingStyle;

            sessionList.SelectedItems.Clear();
            LoadSession(repeat);
            SaveCurrentSession();
            Guid repeatId = currentSession.Id;
            RefreshSessions(repeatId);
            SelectWorkspaceTab(FitDayHomeTabName);
            UpdateSaveHint("Repeat fit created from " + source.DisplayName + ". Confirm today’s goals, then record fresh videos and measurements.");
        }

        private static string BuildRepeatFitContext(FitSessionRecord source)
        {
            System.Text.StringBuilder context = new System.Text.StringBuilder();
            context.AppendLine("REPEAT FIT CONTEXT");
            context.AppendLine("Previous fit: " + source.DisplayName + " (" + (source.SessionDate == DateTime.MinValue ? "date not recorded" : source.SessionDate.ToString("MMM d, yyyy")) + ")");
            if (!string.IsNullOrWhiteSpace(source.FitSummaryRecommendations))
                context.AppendLine("Previous recommendations: " + source.FitSummaryRecommendations.Trim());
            if (!string.IsNullOrWhiteSpace(source.FitSummaryFollowUp))
                context.AppendLine("Previous follow-up: " + source.FitSummaryFollowUp.Trim());
            context.AppendLine();
            context.Append("Fresh videos, images, and measurements are required. Previous measurement values were not copied into this session.");
            return context.ToString();
        }

        private void OpenSelectedHistorySession()
        {
            FitSessionRecord selected = GetSelectedHistorySession();
            if (selected == null)
                return;
            if (currentSession != null && currentSession.Id == Guid.Empty)
            {
                DialogResult result = MessageBox.Show(this, "The current fit has not been saved yet. Open the selected previous fit and discard this unsaved draft?", "Open Previous Fit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes)
                    return;
            }
            else if (currentSession != null)
            {
                SaveCurrentSession();
            }

            foreach (ListViewItem item in sessionList.Items)
            {
                FitSessionRecord session = item.Tag as FitSessionRecord;
                if (session != null && session.Id == selected.Id)
                {
                    item.Selected = true;
                    item.EnsureVisible();
                    SelectWorkspaceTab("Client History");
                    return;
                }
            }
            RefreshSessions(selected.Id);
            SelectWorkspaceTab("Client History");
        }

        private void OpenSelectedHistoryFolder()
        {
            FitSessionRecord selected = GetSelectedHistorySession();
            if (selected == null)
                return;
            OpenClientFolder(selected.FolderPath, "Previous fit");
        }

        private TabPage BuildClientFilesTab()
        {
            TabPage page = NewTab("Client Files");
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.Padding = new Padding(22, 20, 22, 18);
            table.ColumnCount = 3;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));

            AddClientFilesSection(table, "Client folders");
            AddClientFolderRow(table, "Client folder", client.FolderPath);
            AddClientFolderRow(table, "Videos", client.VideosPath);
            AddClientFolderRow(table, "Photos", client.PhotosPath);
            AddClientFolderRow(table, "Side-by-Side", client.SideBySidePath);
            AddClientFolderRow(table, "Reports", client.ReportsPath);
            AddClientFolderRow(table, "Measurements", client.MeasurementsPath);
            AddClientFolderRow(table, "Notes", client.NotesPath);

            AddClientFilesSection(table, "Active fit session folders");
            AddSessionFolderRow(table, "Session record", "Measurements → Sessions → active session");
            AddSessionVideosRow(table, "All session videos", "Videos → Fit Sessions → active session");
            AddSessionVideoViewRow(table, "Before videos", "Videos → Fit Sessions → active session → Before", "Before");
            AddSessionVideoViewRow(table, "After videos", "Videos → Fit Sessions → active session → After", "After");
            AddSessionVideoViewRow(table, "Dual videos", "Videos → Fit Sessions → active session → Dual", "Dual");
            AddSessionPhotosRow(table, "Report images", "Photos → Fit Sessions → active session → Report Images");
            AddSessionSideBySideRow(table, "Side-by-side", "Side-by-Side → Fit Sessions → active session");
            AddSessionAnalysisCapturesRow(table, "Analysis captures", "Client folder → Analysis Captures → active session");
            AddSessionReportsRow(table, "Reports", "Reports → Fit Sessions → active session");
            AddSessionReportPackagesRow(table, "Report packages", "Reports → Fit Sessions → active session; packages and zips save here");

            AddClientFilesSection(table, "Quick actions");
            AddImportActionRow(table, "Add videos", "Copy before/after videos into this active fit session.", "Before Video", delegate { BrowseVideo("BeforeVideoPath"); }, "After Video", delegate { BrowseVideo("AfterVideoPath"); });
            AddImportActionRow(table, "Record live", "Open Video Studio live capture into this session’s Before or After video folder.", "Before Live", delegate { OpenLiveCaptureForVideo("BeforeVideoPath"); }, "After Live", delegate { OpenLiveCaptureForVideo("AfterVideoPath"); });
            AddImportActionRow(table, "Add photos", "Copy before/after report photos into this active fit session.", "Before Photo", delegate { BrowseReportImage("BeforeReportImagePath"); }, "After Photo", delegate { BrowseReportImage("AfterReportImagePath"); });

            Label hint = new Label();
            hint.Text = "Use these shortcuts during a fit when you want to confirm where this client’s files are going. Record live opens Video Studio into this session’s Before/After video folder, and Use Latest selects the newest saved recording without browsing.";
            hint.Dock = DockStyle.Fill;
            hint.ForeColor = Color.FromArgb(92, 104, 98);
            hint.Padding = new Padding(0, 12, 0, 0);
            int hintRow = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            table.Controls.Add(hint, 1, hintRow);
            table.SetColumnSpan(hint, 2);

            page.AutoScroll = true;
            page.Controls.Add(table);
            return page;
        }

        private void AddClientFilesSection(TableLayoutPanel table, string title)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

            Label section = new Label();
            section.Text = title;
            section.Dock = DockStyle.Fill;
            section.TextAlign = ContentAlignment.BottomLeft;
            section.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            section.ForeColor = Color.FromArgb(24, 31, 29);
            section.Padding = new Padding(0, 8, 0, 4);

            table.Controls.Add(section, 0, row);
            table.SetColumnSpan(section, 3);
        }

        private void AddClientFolderRow(TableLayoutPanel table, string labelText, string folderPath)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

            Label path = new Label();
            path.Text = folderPath;
            path.Dock = DockStyle.Fill;
            path.TextAlign = ContentAlignment.MiddleLeft;
            path.ForeColor = Color.FromArgb(92, 104, 98);
            path.AutoEllipsis = true;

            Button open = CreateButton("Open", false);
            open.Margin = new Padding(0, 8, 0, 8);
            open.Dock = DockStyle.Fill;
            open.Click += delegate { OpenClientFolder(folderPath, labelText); };

            table.Controls.Add(FieldLabel(labelText), 0, row);
            table.Controls.Add(path, 1, row);
            table.Controls.Add(open, 2, row);
        }

        private void AddSessionFolderRow(TableLayoutPanel table, string labelText, string description)
        {
            AddDynamicFolderRow(table, labelText, description, GetSessionRecordFolderPath, "Active session record folder opened.");
        }

        private void AddSessionVideosRow(TableLayoutPanel table, string labelText, string description)
        {
            AddDynamicFolderRow(table, labelText, description, GetSessionVideosFolderPath, "Active session videos folder opened.");
        }

        private void AddSessionVideoViewRow(TableLayoutPanel table, string labelText, string description, string viewName)
        {
            AddDynamicFolderRow(table, labelText, description, delegate { return GetSessionVideoViewFolderPath(viewName); }, labelText + " folder opened.");
        }

        private void AddSessionPhotosRow(TableLayoutPanel table, string labelText, string description)
        {
            AddDynamicFolderRow(table, labelText, description, GetSessionReportImagesFolderPath, "Active session report images folder opened.");
        }

        private void AddSessionSideBySideRow(TableLayoutPanel table, string labelText, string description)
        {
            AddDynamicFolderRow(table, labelText, description, GetSessionSideBySideFolderPath, "Active session side-by-side folder opened.");
        }

        private void AddSessionAnalysisCapturesRow(TableLayoutPanel table, string labelText, string description)
        {
            AddDynamicFolderRow(table, labelText, description, GetSessionAnalysisCapturesFolderPath, "Active session analysis captures folder opened.");
        }

        private void AddSessionReportsRow(TableLayoutPanel table, string labelText, string description)
        {
            AddDynamicFolderRow(table, labelText, description, GetSessionReportsFolderPath, "Active session reports folder opened.");
        }

        private void AddSessionReportPackagesRow(TableLayoutPanel table, string labelText, string description)
        {
            AddDynamicFolderRow(table, labelText, description, GetSessionReportsFolderPath, "Active session report packages folder opened.");
        }

        private void AddImportActionRow(TableLayoutPanel table, string labelText, string description, string firstButtonText, Action firstAction, string secondButtonText, Action secondAction)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            Label hint = new Label();
            hint.Text = description;
            hint.Dock = DockStyle.Fill;
            hint.TextAlign = ContentAlignment.MiddleLeft;
            hint.ForeColor = Color.FromArgb(92, 104, 98);
            hint.AutoEllipsis = true;

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.LeftToRight;
            actions.WrapContents = false;
            actions.Margin = new Padding(0, 8, 0, 8);

            Button first = CreateButton(firstButtonText, false);
            first.Size = new Size(112, 34);
            first.Margin = new Padding(0, 0, 8, 0);
            first.Click += delegate { RunImportAction(labelText, firstAction); };
            actions.Controls.Add(first);

            Button second = CreateButton(secondButtonText, false);
            second.Size = new Size(112, 34);
            second.Margin = new Padding(0, 0, 0, 0);
            second.Click += delegate { RunImportAction(labelText, secondAction); };
            actions.Controls.Add(second);

            table.Controls.Add(FieldLabel(labelText), 0, row);
            table.Controls.Add(hint, 1, row);
            table.Controls.Add(actions, 2, row);
        }

        private void RunImportAction(string labelText, Action importAction)
        {
            try
            {
                importAction();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The " + labelText.ToLowerInvariant() + " action could not be completed.\n\n" + exception.Message, labelText, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddDynamicFolderRow(TableLayoutPanel table, string labelText, string description, Func<string> folderProvider, string openedMessage)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

            Label path = new Label();
            path.Text = description;
            path.Dock = DockStyle.Fill;
            path.TextAlign = ContentAlignment.MiddleLeft;
            path.ForeColor = Color.FromArgb(92, 104, 98);
            path.AutoEllipsis = true;

            Button open = CreateButton("Open", false);
            open.Margin = new Padding(0, 8, 0, 8);
            open.Dock = DockStyle.Fill;
            open.Click += delegate
            {
                try
                {
                    SaveCurrentSession();
                    string folderPath = folderProvider();
                    Directory.CreateDirectory(folderPath);
                    Process.Start(folderPath);
                    UpdateSaveHint(openedMessage);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(this, "The " + labelText.ToLowerInvariant() + " folder could not be opened.\n\n" + exception.Message, labelText, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            table.Controls.Add(FieldLabel(labelText), 0, row);
            table.Controls.Add(path, 1, row);
            table.Controls.Add(open, 2, row);
        }

        private string GetSessionRecordFolderPath()
        {
            return currentSession.FolderPath;
        }

        private string GetSessionVideosFolderPath()
        {
            return Path.Combine(client.VideosPath, "Fit Sessions", currentSession.StorageFolderName);
        }

        private string GetSessionVideoViewFolderPath(string viewName)
        {
            return Path.Combine(GetSessionVideosFolderPath(), viewName);
        }

        private string GetSessionPhotosFolderPath()
        {
            return Path.Combine(client.PhotosPath, "Fit Sessions", currentSession.StorageFolderName);
        }

        private string GetSessionReportImagesFolderPath()
        {
            return Path.Combine(GetSessionPhotosFolderPath(), "Report Images");
        }

        private string GetSessionMeasurementEvidenceRootPath()
        {
            return Path.Combine(GetSessionPhotosFolderPath(), "Measurements");
        }

        private string GetSessionMeasurementEvidenceFolderPath(string category, string side)
        {
            return Path.Combine(GetSessionMeasurementEvidenceRootPath(), category, side);
        }

        private string GetSessionSideBySideFolderPath()
        {
            return Path.Combine(client.SideBySidePath, "Fit Sessions", currentSession.StorageFolderName);
        }

        private string GetSessionAnalysisCapturesFolderPath()
        {
            return Path.Combine(client.FolderPath, "Analysis Captures", currentSession.StorageFolderName);
        }

        private string GetSessionReportsFolderPath()
        {
            return FitSessionReportGenerator.GetSessionReportsPath(client, currentSession);
        }

        private void OpenClientFolder(string folderPath, string folderName)
        {
            try
            {
                Directory.CreateDirectory(folderPath);
                Process.Start(folderPath);
                UpdateSaveHint(folderName + " folder opened.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The " + folderName + " folder could not be opened.\n\n" + exception.Message, folderName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
