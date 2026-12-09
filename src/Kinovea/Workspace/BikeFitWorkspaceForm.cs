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
    public class BikeFitWorkspaceForm : Form
    {
        private readonly ClientRecord client;
        private readonly FitSessionRepository repository;
        private readonly FitSessionRecoveryStore recoveryStore;
        private readonly FitSessionTemplateRepository templateRepository = new FitSessionTemplateRepository();
        private readonly CameraSetupProfileRepository cameraProfileRepository = new CameraSetupProfileRepository();
        private readonly Action<string> openVideo;
        private readonly Action<string, string> openVideoPair;
        private readonly Action<string> prepareCaptureFolder;
        private readonly Action<string> openLiveCaptureFolder;
        private readonly Action<string, string> openDualLiveCaptureFolders;
        private readonly Action<string, string, string, string> openProfileDualLiveCaptureFolders;
        private readonly Action<string> openBodyAngleGuide;
        private readonly ListView sessionList = new ListView();
        private readonly ListView historySessionList = new ListView();
        private readonly ListView historyComparisonList = new ListView();
        private readonly TextBox historySummary = new TextBox();
        private readonly Label historyStatus = new Label();
        private readonly TextBox txtTitle = new TextBox();
        private readonly DateTimePicker dtpDate = new DateTimePicker();
        private readonly ComboBox cmbStatus = new ComboBox();
        private readonly ComboBox cmbFitTemplate = new ComboBox();
        private readonly ComboBox cmbFitProtocol = new ComboBox();
        private readonly FlowLayoutPanel fitProtocolSteps = new FlowLayoutPanel();
        private readonly Label fitProtocolSummary = new Label();
        private readonly Label fitProtocolProgress = new Label();
        private bool loadingFitProtocol;
        private readonly ComboBox cmbCameraProfile = new ComboBox();
        private readonly TextBox txtCameraLeftRole = new TextBox();
        private readonly TextBox txtCameraRightRole = new TextBox();
        private readonly TextBox txtCameraLeftDevice = new TextBox();
        private readonly TextBox txtCameraRightDevice = new TextBox();
        private readonly TextBox txtCameraResolution = new TextBox();
        private readonly TextBox txtCameraFrameRate = new TextBox();
        private readonly TextBox txtCameraExposure = new TextBox();
        private readonly TextBox txtCameraShutterSpeed = new TextBox();
        private readonly TextBox txtCameraDriverInterface = new TextBox();
        private readonly TextBox txtCameraLensCalibration = new TextBox();
        private readonly TextBox txtCameraNotes = new TextBox();
        private readonly Label cameraProfileStatus = new Label();
        private readonly Label fitTemplatePreview = new Label();
        private readonly TextBox txtGoals = new TextBox();
        private readonly TextBox txtNotes = new TextBox();
        private readonly TextBox txtFitSummaryMainGoal = new TextBox();
        private readonly TextBox txtFitSummaryKeyFindings = new TextBox();
        private readonly TextBox txtFitSummaryChangesMade = new TextBox();
        private readonly TextBox txtFitSummaryRecommendations = new TextBox();
        private readonly TextBox txtFitSummaryFollowUp = new TextBox();
        private readonly TextBox txtHandoffWhatToSend = new TextBox();
        private readonly TextBox txtHandoffClientMessage = new TextBox();
        private readonly TextBox txtHandoffHomework = new TextBox();
        private readonly TextBox txtHandoffNextAppointment = new TextBox();
        private readonly TextBox txtHandoffInternalNotes = new TextBox();
        private readonly Label saveHint = new Label();
        private readonly Label autosaveStatus = new Label();
        private readonly Label activeSessionStatus = new Label();
        private readonly Label analysisCapturesStatus = new Label();
        private readonly Label recordingFoldersGuide = new Label();
        private readonly Label nextRecommendedStep = new Label();
        private readonly Label fitDayHomeStatus = new Label();
        private readonly Label fitDayHomeReadiness = new Label();
        private readonly Label fitDayHomeFolders = new Label();
        private readonly FlowLayoutPanel fitDayHomeFolderButtons = new FlowLayoutPanel();
        private readonly Button fitDayPrimaryAction = new Button();
        private readonly Panel fitDayAdvancedPanel = new Panel();
        private readonly Label fitCommandCenterStatus = new Label();
        private readonly Label activeSaveTargetStatus = new Label();
        private readonly Label savedEvidenceReviewStatus = new Label();
        private readonly Label reportBuilderStatus = new Label();
        private readonly Label reportBuilderOutput = new Label();
        private readonly Label smartRecommendationStatus = new Label();
        private readonly TextBox smartRecommendationDraft = new TextBox();
        private readonly Label finalizationStatus = new Label();
        private readonly TextBox finalizationChecklist = new TextBox();
        private readonly Label combinedMeasurementReviewStatus = new Label();
        private readonly TextBox combinedMeasurementReview = new TextBox();
        private readonly FlowLayoutPanel measurementReviewCards = new FlowLayoutPanel();
        private TableLayoutPanel measurementReviewLayout;
        private GroupBox measurementQuickStart;
        private FlowLayoutPanel measurementQuickActions;
        private bool fittingMeasurementRows;
        private readonly Label measurementApprovalStatus = new Label();
        private readonly Button measurementApprovalButton = new Button();
        private readonly Label measurementTrackingReviewStatus = new Label();
        private readonly Label measurementAssistedReviewStatus = new Label();
        private readonly Label measurementCorrectionReviewStatus = new Label();
        private readonly Label measurementConfidenceReviewStatus = new Label();
        private readonly Label integratedReviewStatus = new Label();
        private readonly Label integratedMeasurementSummary = new Label();
        private readonly Label integratedEvidenceSummary = new Label();
        private readonly Label integratedApprovalSummary = new Label();
        private readonly TextBox integratedRecommendationsEditor = new TextBox();
        private readonly PictureBox reportCenterBeforePreview = new PictureBox();
        private readonly PictureBox reportCenterAfterPreview = new PictureBox();
        private readonly PictureBox reportCenterDualPreview = new PictureBox();
        private readonly Label reportCenterBeforeStatus = new Label();
        private readonly Label reportCenterAfterStatus = new Label();
        private readonly Label reportCenterDualStatus = new Label();
        private readonly Label reportCenterBrandingStatus = new Label();
        private readonly Label reportCenterDeliveryStatus = new Label();
        private readonly ComboBox reportCenterLogoStyle = new ComboBox();
        private readonly Label captureActionsLabel = new Label();
        private readonly Label analysisActionsLabel = new Label();
        private readonly Button nextRecommendedStepAction = new Button();
        private readonly Button nextRecommendedFolderAction = new Button();
        private readonly CheckBox chkShowBeforeMeasurementsInReport = new CheckBox();
        private readonly CheckBox chkShowSideBySideImageInReport = new CheckBox();
        private readonly CheckBox chkShowBeforeImageInReport = new CheckBox();
        private readonly CheckBox chkShowAfterImageInReport = new CheckBox();
        private readonly CheckBox chkShowMeasurementReferenceImageInReport = new CheckBox();
        private readonly CheckBox chkShowMeasurementCaptureTraceInReport = new CheckBox();
        private readonly ComboBox cmbReportLogoStyle = new ComboBox();
        private readonly Dictionary<string, TextBox> mediaBoxes = new Dictionary<string, TextBox>();
        private readonly Dictionary<string, Label> mediaStatusLabels = new Dictionary<string, Label>();
        private readonly Label videoWorkspaceStatus = new Label();
        private readonly Label videoBeforeStatus = new Label();
        private readonly Label videoAfterStatus = new Label();
        private readonly Label videoFavoriteStatus = new Label();
        private readonly Dictionary<string, TextBox> imageBoxes = new Dictionary<string, TextBox>();
        private readonly Dictionary<string, TextBox> measurementBoxes = new Dictionary<string, TextBox>();
        private readonly List<WorkflowChecklistItem> workflowChecklistItems = new List<WorkflowChecklistItem>();
        private readonly List<FitDayFlowStep> fitDayFlowSteps = new List<FitDayFlowStep>();
        private TabControl editorTabs;
        private Panel workflowStageBar;
        private FlowLayoutPanel workflowSectionBar;
        private readonly List<RailButton> workflowStageButtons = new List<RailButton>();
        private TableLayoutPanel workspaceRoot;
        private SplitContainer workspaceSplit;
        private Panel editorActionPanel;
        private FlowLayoutPanel editorActionButtons;
        private Button embeddedSaveButton;
        private Button embeddedCloseButton;
        private Button embeddedReviewButton;
        private Button embeddedPreviewButton;
        private Button embeddedNextButton;
        private bool embeddedLayout;
        private bool embeddedSplitterPreferenceHooked;
        private FitSessionRecord currentSession;
        public event Action<string> ActiveSessionChanged;
        public event Action FitDayHeaderChanged;
        public string ActiveSessionDisplayName
        {
            get { return currentSession == null ? string.Empty : currentSession.DisplayName; }
        }
        public string ActiveClientDisplayName
        {
            get { return client == null ? string.Empty : client.DisplayName; }
        }
        public bool HasBeforeVideo
        {
            get { return HasMediaFile("BeforeVideoPath"); }
        }
        public bool HasAfterVideo
        {
            get { return HasMediaFile("AfterVideoPath"); }
        }
        public string FitDayAutosaveSummary
        {
            get { return autosaveStatus == null || string.IsNullOrWhiteSpace(autosaveStatus.Text) ? "Autosave ready" : autosaveStatus.Text; }
        }
        public string FitDayNextActionSummary
        {
            get { return GetNextFitDayHint(); }
        }

        public void RunFitDayNextAction()
        {
            RunNextBestFitDayStep();
        }

        public void OpenIntegratedReview()
        {
            SelectWorkspaceTab("Report Center");
            RefreshIntegratedReview();
        }

        private void RaiseFitDayHeaderChanged()
        {
            if (FitDayHeaderChanged != null)
                FitDayHeaderChanged();
        }

        public void ConfigureEmbeddedLayout()
        {
            embeddedLayout = true;
            if (workspaceRoot != null && workspaceRoot.RowStyles.Count > 0)
            {
                // The main window already shows the active client/session header.
                // Remove this duplicate banner in embedded mode so it cannot cover
                // the laptop workspace or consume useful vertical video space.
                Control duplicateHeader = workspaceRoot.GetControlFromPosition(0, 0);
                if (duplicateHeader != null)
                    duplicateHeader.Visible = false;
                workspaceRoot.RowStyles[0].SizeType = SizeType.Absolute;
                workspaceRoot.RowStyles[0].Height = 0;
            }
            if (workspaceSplit != null)
            {
                workspaceSplit.Panel1MinSize = 176;
                workspaceSplit.Panel2MinSize = 360;
                WorkspaceLayoutPreferences preferences = WorkspaceLayoutPreferences.Load();
                int preferredSessionWidth = preferences.SessionPaneWidth > 0
                    ? preferences.SessionPaneWidth
                    : Math.Min(198, Math.Max(176, workspaceSplit.Width / 5));
                int maximumSessionWidth = Math.Max(176, workspaceSplit.Width - workspaceSplit.Panel2MinSize - workspaceSplit.SplitterWidth);
                workspaceSplit.SplitterDistance = Math.Max(176, Math.Min(maximumSessionWidth, preferredSessionWidth));
                if (!embeddedSplitterPreferenceHooked)
                {
                    workspaceSplit.SplitterMoved += delegate
                    {
                        WorkspaceLayoutPreferences latest = WorkspaceLayoutPreferences.Load();
                        latest.SessionPaneWidth = workspaceSplit.SplitterDistance;
                        latest.Save();
                    };
                    embeddedSplitterPreferenceHooked = true;
                }
            }
            if (editorActionPanel != null)
            {
                editorActionPanel.Height = 76;
                editorActionPanel.Padding = new Padding(14, 7, 14, 7);
            }
            if (embeddedCloseButton != null)
                embeddedCloseButton.Visible = false;
            EnableEmbeddedScrolling(this);
            EnlargeEmbeddedButtons(this);
            UpdateEmbeddedActionBar();
        }

        private static void EnableEmbeddedScrolling(Control root)
        {
            foreach (Control control in root.Controls)
            {
                TabPage page = control as TabPage;
                if (page != null)
                    page.AutoScroll = true;
                FlowLayoutPanel flow = control as FlowLayoutPanel;
                if (flow != null)
                    flow.AutoScroll = true;
                EnableEmbeddedScrolling(control);
            }
        }

        private static void EnlargeEmbeddedButtons(Control root)
        {
            foreach (Control control in root.Controls)
            {
                Button button = control as Button;
                if (button != null && button.Visible)
                {
                    button.MinimumSize = new Size(Math.Min(110, Math.Max(88, button.Width)), 40);
                    button.Margin = new Padding(Math.Max(4, button.Margin.Left), Math.Max(4, button.Margin.Top), 6, 6);
                }
                EnlargeEmbeddedButtons(control);
            }
        }

        private void UpdateEmbeddedActionBar()
        {
            if (!embeddedLayout || editorTabs == null || editorTabs.SelectedTab == null)
                return;

            bool reportStage = string.Equals(editorTabs.SelectedTab.Text, "Report", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(editorTabs.SelectedTab.Text, "Report Center", StringComparison.OrdinalIgnoreCase);
            chkShowBeforeMeasurementsInReport.Visible = reportStage;
            embeddedReviewButton.Visible = reportStage;
            embeddedPreviewButton.Visible = reportStage;
            embeddedNextButton.Visible = !reportStage;
            embeddedSaveButton.Text = reportStage ? "Save Draft" : "Save";
            saveHint.Text = reportStage
                ? "Report stage: save the draft, review readiness, then preview the client report."
                : "Autosaved to this client session. Use Next Step to continue the fit-day path.";
        }
        private Action nextRecommendedStepActionHandler;
        private Action nextRecommendedFolderActionHandler;
        private bool loadingSession;
        private bool outputInProgress;
        private readonly Timer autosaveTimer = new Timer();
        private bool hasUnsavedChanges;
        private bool suppressSessionSelection;
        private string lastAutosaveError = string.Empty;
        private string lastRecoveryError = string.Empty;
        private string lastSavedFingerprint = string.Empty;
        private string cachedEvidenceFolder;
        private int cachedEvidenceCount;
        private DateTime cachedEvidenceUtc = DateTime.MinValue;
        private string fitCommandCenterMode = "Plan";
        private const string FitDayHomeTabName = "Fit Day";
        private const string SessionSetupTabName = "Session Setup";
        private const string KinoveaVideoTabName = "Video Studio";

        public BikeFitWorkspaceForm(ClientRecord client, Action<string> openVideo, Action<string, string> openVideoPair, Action<string> prepareCaptureFolder, Action<string> openLiveCaptureFolder, Action<string, string> openDualLiveCaptureFolders, Action<string, string, string, string> openProfileDualLiveCaptureFolders, Action<string> openBodyAngleGuide)
        {
            if (client == null)
                throw new ArgumentNullException("client");

            this.client = client;
            this.openVideo = openVideo;
            this.openVideoPair = openVideoPair;
            this.prepareCaptureFolder = prepareCaptureFolder;
            this.openLiveCaptureFolder = openLiveCaptureFolder;
            this.openDualLiveCaptureFolders = openDualLiveCaptureFolders;
            this.openProfileDualLiveCaptureFolders = openProfileDualLiveCaptureFolders;
            this.openBodyAngleGuide = openBodyAngleGuide;
            repository = new FitSessionRepository(client);
            recoveryStore = new FitSessionRecoveryStore(repository.RootPath);

            Text = client.DisplayName + " — Cassette Motion Pro Fit Day";
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            KeyPreview = true;
            CassetteMotionTheme.ApplyForm(this);
            ClientSize = new Size(1180, 760);
            MinimumSize = new Size(980, 650);
            StartPosition = FormStartPosition.CenterParent;
            ReportImageSaveTarget.ReportImageSaved += ReportImageSaveTarget_ReportImageSaved;
            VideoSaveTarget.VideoSaved += VideoSaveTarget_VideoSaved;
            FormClosing += BikeFitWorkspaceForm_FormClosing;

            SuspendLayout();
            BuildInterface();
            ApplyVisualIdentity(this);
            CassetteMotionTheme.KeepReadable(this);
            ResumeLayout(true);
            RefreshSessions(Guid.Empty);
            OfferCrashRecovery();
            WireAutosaveEvents(this);
            lastSavedFingerprint = BuildAutosaveFingerprint();
            SetAutosaveStatus("Saved", false);
            autosaveTimer.Interval = 4000;
            autosaveTimer.Tick += AutosaveTimer_Tick;
            autosaveTimer.Start();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                Save_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F6)
            {
                RunNextBestFitDayStep();
                return true;
            }
            if (keyData == (Keys.Control | Keys.D1)) { SelectWorkspaceTab(FitDayHomeTabName); return true; }
            if (keyData == (Keys.Control | Keys.D2)) { SelectWorkspaceTab(SessionSetupTabName); return true; }
            if (keyData == (Keys.Control | Keys.D3)) { SelectWorkspaceTab(KinoveaVideoTabName); return true; }
            if (keyData == (Keys.Control | Keys.D4)) { SelectWorkspaceTab("Measurement Review"); return true; }
            if (keyData == (Keys.Control | Keys.D5)) { SelectWorkspaceTab("Report Center"); return true; }
            if (keyData == (Keys.Control | Keys.Shift | Keys.R)) { OpenDualLiveCapture(); return true; }
            if (keyData == (Keys.Control | Keys.Shift | Keys.P)) { UseLatestBothVideos(); return true; }
            if (keyData == (Keys.Control | Keys.Shift | Keys.F)) { ReviewFavoriteFrames(); return true; }
            if (keyData == (Keys.Control | Keys.Shift | Keys.E)) { PrepareAndSelectVideoAnalysis(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void WireAutosaveEvents(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                TextBox textBox = control as TextBox;
                ComboBox comboBox = control as ComboBox;
                CheckBox checkBox = control as CheckBox;
                DateTimePicker datePicker = control as DateTimePicker;
                TabControl tabs = control as TabControl;
                if (textBox != null) textBox.TextChanged += AutosaveValueChanged;
                if (comboBox != null) comboBox.SelectedIndexChanged += AutosaveValueChanged;
                if (checkBox != null) checkBox.CheckedChanged += AutosaveValueChanged;
                if (datePicker != null) datePicker.ValueChanged += AutosaveValueChanged;
                if (tabs != null) tabs.SelectedIndexChanged += AutosaveValueChanged;
                if (control.HasChildren) WireAutosaveEvents(control);
            }
        }

        private void AutosaveValueChanged(object sender, EventArgs e)
        {
            if (loadingSession || outputInProgress)
                return;
            TextBox editedMeasurement = sender as TextBox;
            if (editedMeasurement != null && measurementBoxes.ContainsValue(editedMeasurement))
                InvalidateMeasurementAccuracyApproval("A measurement changed after the accuracy review.");
            hasUnsavedChanges = true;
            SetAutosaveStatus("Unsaved changes", true);
        }

        private void InvalidateMeasurementAccuracyApproval(string reason)
        {
            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.AssistedMeasurementAccuracyApprovedUtc))
                return;

            currentSession.AssistedMeasurementAccuracyApprovedUtc = string.Empty;
            AddTimelineEvent("Measurements", reason + " Fitter approval must be renewed.");
        }

        private void AutosaveTimer_Tick(object sender, EventArgs e)
        {
            if (!hasUnsavedChanges || loadingSession || outputInProgress || currentSession == null)
                return;
            string fingerprint = BuildAutosaveFingerprint();
            if (string.Equals(fingerprint, lastSavedFingerprint, StringComparison.Ordinal))
            {
                hasUnsavedChanges = false;
                SetAutosaveStatus("Saved", false);
                return;
            }

            try
            {
                SetAutosaveStatus("Saving…", false);
                SaveCurrentSession();
                UpdateSaveHint("Autosaved " + DateTime.Now.ToString("h:mm:ss tt") + ".");
            }
            catch (Exception exception)
            {
                hasUnsavedChanges = true;
                lastAutosaveError = exception.Message;
                SetAutosaveStatus("Autosave failed — press Save", true);
                UpdateSaveHint("Autosave could not finish. Press Save to retry. " + exception.Message);
            }
        }

        private string BuildAutosaveFingerprint()
        {
            List<string> values = new List<string>();
            values.Add(txtTitle.Text);
            values.Add(dtpDate.Value.Date.ToString("yyyy-MM-dd"));
            values.Add(Convert.ToString(cmbStatus.SelectedItem));
            values.Add(txtGoals.Text);
            values.Add(txtNotes.Text);
            values.Add(txtFitSummaryMainGoal.Text);
            values.Add(txtFitSummaryKeyFindings.Text);
            values.Add(txtFitSummaryChangesMade.Text);
            values.Add(txtFitSummaryRecommendations.Text);
            values.Add(smartRecommendationDraft.Text);
            values.Add(txtFitSummaryFollowUp.Text);
            values.Add(txtHandoffWhatToSend.Text);
            values.Add(txtHandoffClientMessage.Text);
            values.Add(txtHandoffHomework.Text);
            values.Add(txtHandoffNextAppointment.Text);
            values.Add(txtHandoffInternalNotes.Text);
            foreach (TextBox box in mediaBoxes.Values) values.Add(box.Text);
            AddSortedTextBoxValues(values, imageBoxes);
            AddSortedTextBoxValues(values, measurementBoxes);
            values.Add(chkShowBeforeMeasurementsInReport.Checked.ToString());
            values.Add(chkShowSideBySideImageInReport.Checked.ToString());
            values.Add(chkShowBeforeImageInReport.Checked.ToString());
            values.Add(chkShowAfterImageInReport.Checked.ToString());
            values.Add(chkShowMeasurementReferenceImageInReport.Checked.ToString());
            values.Add(chkShowMeasurementCaptureTraceInReport.Checked.ToString());
            values.Add(GetReportLogoStyle());
            values.Add(GetCurrentWorkspaceSection());
            return string.Join("\u001f", values.ToArray());
        }

        private void SetAutosaveStatus(string text, bool warning)
        {
            autosaveStatus.Text = text;
            autosaveStatus.ForeColor = warning ? Color.FromArgb(255, 197, 92) : Color.FromArgb(184, 243, 74);
            RaiseFitDayHeaderChanged();
        }

        private string GetCurrentWorkspaceSection()
        {
            return GetCurrentWorkspaceSection(editorTabs);
        }

        private static string GetCurrentWorkspaceSection(TabControl tabs)
        {
            if (tabs == null || tabs.SelectedTab == null)
                return FitDayHomeTabName;
            foreach (Control control in tabs.SelectedTab.Controls)
            {
                TabControl nested = control as TabControl;
                if (nested != null)
                    return GetCurrentWorkspaceSection(nested);
            }
            return tabs.SelectedTab.Text;
        }

        private void OfferCrashRecovery()
        {
            FitSessionRecord recovered;
            string workspaceSection;
            DateTime savedUtc;
            if (!recoveryStore.TryLoad(out recovered, out workspaceSection, out savedUtc))
                return;

            // Point the recovered copy at its real folder, and ignore a recovery point that
            // is older than what was already saved to disk.
            FitSessionRecord onDisk = null;
            try { onDisk = repository.FindById(recovered.Id); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            if (onDisk != null)
            {
                if (onDisk.ModifiedUtc > recovered.ModifiedUtc)
                {
                    recoveryStore.Clear();
                    return;
                }
                recovered.FolderPath = onDisk.FolderPath;
            }

            DialogResult result = MessageBox.Show(this,
                "Cassette Motion Pro found a fit-day recovery point from " + savedUtc.ToLocalTime().ToString("MMM d, h:mm tt") + ".\n\n" +
                "Session: " + recovered.DisplayName + "\n\nRestore it and return to the last workspace section?",
                "Recover Fit-Day Work",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                recoveryStore.Clear();
                return;
            }

            LoadSession(recovered);
            try
            {
                // Save first so the session list reloads the recovered data instead of the older copy on disk.
                SaveCurrentSession();
                RefreshSessions(recovered.Id);
                UpdateSaveHint("Recovered the last autosaved fit-day session.");
            }
            catch (Exception exception)
            {
                hasUnsavedChanges = true;
                lastAutosaveError = exception.Message;
                SetAutosaveStatus("Recovered - press Save", true);
                UpdateSaveHint("Recovered the session, but it could not be saved yet. Press Save to retry. " + exception.Message);
            }
            if (!string.IsNullOrWhiteSpace(workspaceSection))
                SelectWorkspaceTab(workspaceSection);
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = CassetteMotionTheme.Header;

            Label brandBadge = new Label();
            brandBadge.Text = "CMP";
            brandBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            brandBadge.ForeColor = CassetteMotionTheme.Header;
            brandBadge.BackColor = CassetteMotionTheme.Accent;
            brandBadge.TextAlign = ContentAlignment.MiddleCenter;
            brandBadge.Size = new Size(52, 42);
            brandBadge.Location = new Point(22, 16);

            Label eyebrow = new Label();
            eyebrow.Text = "CASSETTE MOTION PRO   ·   FIT WORKSPACE";
            eyebrow.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            eyebrow.ForeColor = CassetteMotionTheme.Accent;
            eyebrow.AutoSize = true;
            eyebrow.Location = new Point(90, 11);

            Label title = new Label();
            title.Text = client.DisplayName;
            title.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.AutoSize = true;
            title.Location = new Point(88, 27);

            Label bike = new Label();
            bike.Text = client.BikeDescription;
            bike.Font = new Font("Segoe UI", 9F);
            bike.ForeColor = Color.FromArgb(175, 187, 181);
            bike.AutoSize = true;
            bike.Location = new Point(90, 56);

            activeSessionStatus.Text = "Active session\nChoose or create a fit session";
            activeSessionStatus.Font = new Font("Segoe UI", 9F);
            activeSessionStatus.ForeColor = Color.FromArgb(205, 216, 210);
            activeSessionStatus.TextAlign = ContentAlignment.TopRight;
            activeSessionStatus.AutoSize = false;
            activeSessionStatus.Size = new Size(430, 48);
            activeSessionStatus.Location = new Point(720, 13);
            activeSessionStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            Label shortcuts = new Label();
            shortcuts.Text = "Ctrl+S Save   ·   F6 Next Step   ·   Ctrl+1–5 Navigate";
            shortcuts.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            shortcuts.ForeColor = Color.FromArgb(175, 187, 181);
            shortcuts.TextAlign = ContentAlignment.MiddleRight;
            shortcuts.AutoSize = false;
            shortcuts.Size = new Size(430, 22);
            shortcuts.Location = new Point(720, 66);
            shortcuts.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            autosaveStatus.Text = "Saved";
            autosaveStatus.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            autosaveStatus.ForeColor = Color.FromArgb(184, 243, 74);
            autosaveStatus.AutoSize = false;
            autosaveStatus.Size = new Size(300, 20);
            autosaveStatus.Location = new Point(90, 74);

            header.Controls.Add(brandBadge);
            header.Controls.Add(eyebrow);
            header.Controls.Add(title);
            header.Controls.Add(bike);
            header.Controls.Add(activeSessionStatus);
            header.Controls.Add(shortcuts);
            header.Controls.Add(autosaveStatus);

            workspaceSplit = new SplitContainer();
            workspaceSplit.Dock = DockStyle.Fill;
            workspaceSplit.SplitterDistance = 230;
            workspaceSplit.SplitterWidth = 1;
            workspaceSplit.BackColor = CassetteMotionTheme.Border;
            workspaceSplit.Panel1.BackColor = CassetteMotionTheme.Rail;
            workspaceSplit.Panel2.BackColor = CassetteMotionTheme.Canvas;
            BuildSessionPanel(workspaceSplit.Panel1);
            BuildEditor(workspaceSplit.Panel2);

            workspaceRoot = new TableLayoutPanel();
            workspaceRoot.Dock = DockStyle.Fill;
            workspaceRoot.ColumnCount = 1;
            workspaceRoot.RowCount = 2;
            workspaceRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            workspaceRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            workspaceRoot.Controls.Add(header, 0, 0);
            workspaceRoot.Controls.Add(workspaceSplit, 0, 1);
            Controls.Add(workspaceRoot);

            Panel accentLine = new Panel();
            accentLine.Dock = DockStyle.Bottom;
            accentLine.Height = 4;
            accentLine.BackColor = CassetteMotionTheme.Accent;
            header.Controls.Add(accentLine);
        }

        private void BuildSessionPanel(Control parent)
        {
            parent.BackColor = CassetteMotionTheme.Rail;
            Panel heading = new Panel();
            heading.Dock = DockStyle.Top;
            heading.Height = 68;
            heading.Padding = new Padding(14, 12, 14, 8);
            heading.BackColor = CassetteMotionTheme.Rail;

            TableLayoutPanel sessionActions = new TableLayoutPanel();
            sessionActions.Dock = DockStyle.Fill;
            sessionActions.ColumnCount = 2;
            sessionActions.RowCount = 1;
            sessionActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            sessionActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            sessionActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Button newSession = CreateButton("+ New Session", true);
            newSession.Dock = DockStyle.Fill;
            newSession.Margin = new Padding(0, 0, 4, 0);
            newSession.Click += delegate
            {
                BeginNewSession();
                SelectWorkspaceTab(SessionSetupTabName);
            };
            Button repeatFit = CreateButton("Repeat Fit", false);
            repeatFit.Dock = DockStyle.Fill;
            repeatFit.Margin = new Padding(4, 0, 0, 0);
            repeatFit.Click += delegate { OpenRepeatFitWorkflow(); };
            sessionActions.Controls.Add(newSession, 0, 0);
            sessionActions.Controls.Add(repeatFit, 1, 0);
            heading.Controls.Add(sessionActions);

            sessionList.Dock = DockStyle.Fill;
            sessionList.View = View.Details;
            sessionList.BorderStyle = BorderStyle.None;
            sessionList.FullRowSelect = true;
            sessionList.HideSelection = false;
            sessionList.MultiSelect = false;
            sessionList.Columns.Add("Fit sessions", 155);
            sessionList.Columns.Add("Status", 85);
            sessionList.SelectedIndexChanged += SessionList_SelectedIndexChanged;
            CassetteMotionTheme.StyleListView(sessionList);
            sessionList.BackColor = CassetteMotionTheme.Rail;
            sessionList.ForeColor = Color.FromArgb(226, 234, 229);

            Label hint = new Label();
            hint.Text = "Sessions are saved inside the client’s Measurements folder.";
            hint.Dock = DockStyle.Bottom;
            hint.Height = 42;
            hint.Padding = new Padding(14, 6, 10, 6);
            hint.Font = new Font("Segoe UI", 8F);
            hint.ForeColor = Color.FromArgb(151, 166, 158);
            hint.BackColor = CassetteMotionTheme.Rail;

            parent.Controls.Add(sessionList);
            parent.Controls.Add(hint);
            parent.Controls.Add(heading);
        }

        private void BuildEditor(Control parent)
        {
            editorTabs = new TabControl();
            editorTabs.Dock = DockStyle.Fill;
            CassetteMotionTheme.StyleTabs(editorTabs);
            // The five-stage bar is the primary navigation. Keep the underlying
            // tab pages for their proven behavior without showing a second,
            // competing row of navigation.
            editorTabs.Appearance = TabAppearance.FlatButtons;
            editorTabs.SizeMode = TabSizeMode.Fixed;
            editorTabs.ItemSize = new Size(0, 1);
            editorTabs.Padding = new Point(0, 0);
            editorTabs.SelectedIndexChanged += delegate
            {
                UpdateWorkflowChecklist();
                UpdateEmbeddedActionBar();
                RefreshIntegratedReview();
                UpdateWorkflowStageBar();
                UpdateWorkflowSectionBar();
            };
            editorTabs.TabPages.Add(BuildFitDayDashboardTab());
            editorTabs.TabPages.Add(BuildOverviewTab());
            editorTabs.TabPages.Add(BuildClientFilesTab());
            editorTabs.TabPages.Add(BuildClientHistoryTab());
            editorTabs.TabPages.Add(BuildMediaTab());
            editorTabs.TabPages.Add(BuildMeasurementsWorkspaceTab());
            editorTabs.TabPages.Add(BuildIntegratedReviewTab());
            editorTabs.TabPages.Add(BuildReportWorkspaceTab());

            workflowStageBar = BuildWorkflowStageBar();
            workflowSectionBar = BuildWorkflowSectionBar();

            editorActionPanel = new Panel();
            editorActionPanel.Dock = DockStyle.Bottom;
            editorActionPanel.Height = 98;
            editorActionPanel.Padding = new Padding(24, 10, 24, 10);
            editorActionPanel.BackColor = CassetteMotionTheme.Surface;

            embeddedCloseButton = CreateButton("Save && Close", false);
            embeddedCloseButton.Width = 105;
            embeddedCloseButton.Click += delegate { Close(); };

            embeddedSaveButton = CreateButton("Save", true);
            embeddedSaveButton.Width = 82;
            embeddedSaveButton.Click += Save_Click;

            embeddedPreviewButton = CreateButton("Preview", false);
            embeddedPreviewButton.Width = 88;
            embeddedPreviewButton.Click += PreviewReport_Click;

            embeddedReviewButton = CreateButton("Review", true);
            embeddedReviewButton.Width = 86;
            embeddedReviewButton.Click += ReviewSession_Click;

            embeddedNextButton = CreateButton("Next Step", true);
            embeddedNextButton.Width = 112;
            embeddedNextButton.Click += delegate { RunNextBestFitDayStep(); };

            chkShowBeforeMeasurementsInReport.Text = "Show Before measurements in report";
            chkShowBeforeMeasurementsInReport.Checked = true;
            chkShowBeforeMeasurementsInReport.Width = 215;
            chkShowBeforeMeasurementsInReport.TextAlign = ContentAlignment.MiddleLeft;
            chkShowBeforeMeasurementsInReport.ForeColor = Color.FromArgb(24, 31, 29);
            chkShowBeforeMeasurementsInReport.CheckedChanged += delegate
            {
                if (currentSession != null)
                    UpdateSaveHint(chkShowBeforeMeasurementsInReport.Checked ? "Report will show Before, After, and Change." : "Report will show After/final measurements only.");
            };

            saveHint.Text = "Autosaves to this client’s Measurements folder.";
            saveHint.Dock = DockStyle.Top;
            saveHint.Height = 26;
            saveHint.TextAlign = ContentAlignment.MiddleLeft;
            saveHint.ForeColor = Color.FromArgb(92, 104, 98);

            editorActionButtons = new FlowLayoutPanel();
            editorActionButtons.Dock = DockStyle.Bottom;
            editorActionButtons.Height = 52;
            editorActionButtons.FlowDirection = FlowDirection.LeftToRight;
            editorActionButtons.WrapContents = false;
            editorActionButtons.AutoScroll = true;
            editorActionButtons.Padding = new Padding(0);

            editorActionButtons.Controls.Add(chkShowBeforeMeasurementsInReport);
            editorActionButtons.Controls.Add(embeddedSaveButton);
            editorActionButtons.Controls.Add(embeddedCloseButton);
            editorActionButtons.Controls.Add(embeddedNextButton);
            editorActionButtons.Controls.Add(embeddedReviewButton);
            editorActionButtons.Controls.Add(embeddedPreviewButton);

            editorActionPanel.Controls.Add(editorActionButtons);
            editorActionPanel.Controls.Add(saveHint);
            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = CassetteMotionTheme.Canvas;
            content.Controls.Add(editorTabs);
            content.Controls.Add(editorActionPanel);
            content.Controls.Add(workflowSectionBar);

            // Keep the primary navigation in its own layout row. When the stage
            // bar and the fill content were siblings docked directly to the same
            // panel, WinForms could layer the bar over the top of the selected
            // page at narrower laptop sizes. A fixed navigation row guarantees
            // that every page begins below the black stage bar.
            TableLayoutPanel editorShell = new TableLayoutPanel();
            editorShell.Dock = DockStyle.Fill;
            editorShell.Margin = new Padding(0);
            editorShell.Padding = new Padding(0);
            editorShell.ColumnCount = 2;
            editorShell.RowCount = 1;
            editorShell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, workflowStageBar.Width));
            editorShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editorShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            workflowStageBar.Dock = DockStyle.Fill;
            workflowStageBar.Margin = new Padding(0);
            content.Dock = DockStyle.Fill;
            content.Margin = new Padding(0);
            editorShell.Controls.Add(workflowStageBar, 0, 0);
            editorShell.Controls.Add(content, 1, 0);
            parent.Controls.Add(editorShell);
            UpdateWorkflowStageBar();
            UpdateWorkflowSectionBar();
        }

        private Panel BuildWorkflowStageBar()
        {
            Panel rail = new Panel();
            rail.Width = 84;
            rail.Padding = new Padding(8, 14, 8, 8);
            rail.BackColor = Color.FromArgb(15, 21, 18);

            // Docked top-down in reverse so the first stage ends up first.
            AddWorkflowStageButton(rail, "REPORT", "Report Center", "Report", RailButton.Glyph.Report);
            AddWorkflowStageButton(rail, "MEASUREMENTS", "Measurement Review", "Measure", RailButton.Glyph.Measure);
            AddWorkflowStageButton(rail, "VIDEO", KinoveaVideoTabName, "Video", RailButton.Glyph.Video);
            AddWorkflowStageButton(rail, "CLIENT", SessionSetupTabName, "Client", RailButton.Glyph.Client);
            AddWorkflowStageButton(rail, "FIT DAY", FitDayHomeTabName, "Fit Day", RailButton.Glyph.FitDay);
            workflowStageButtons.Reverse();
            return rail;
        }

        private FlowLayoutPanel BuildWorkflowSectionBar()
        {
            FlowLayoutPanel bar = new FlowLayoutPanel();
            bar.Dock = DockStyle.Top;
            bar.Height = 46;
            bar.Padding = new Padding(22, 6, 12, 6);
            bar.WrapContents = false;
            bar.AutoScroll = true;
            bar.BackColor = CassetteMotionTheme.SurfaceSoft;
            return bar;
        }

        private void AddWorkflowStageButton(Panel rail, string accessibleName, string tabName, string label, RailButton.Glyph glyph)
        {
            RailButton button = new RailButton();
            button.Tag = tabName;
            button.AccessibleName = accessibleName;
            button.Text = label;
            button.Icon = glyph;
            button.Dock = DockStyle.Top;
            button.Height = 66;
            button.Click += delegate { SelectWorkspaceTab(tabName); };
            workflowStageButtons.Add(button);
            rail.Controls.Add(button);
        }

        private void UpdateWorkflowStageBar()
        {
            if (editorTabs == null || editorTabs.SelectedTab == null)
                return;

            string active = GetActiveWorkspaceStage();

            foreach (RailButton button in workflowStageButtons)
                button.Active = string.Equals(Convert.ToString(button.Tag), active, StringComparison.OrdinalIgnoreCase);
        }

        private string GetActiveWorkspaceStage()
        {
            string selected = editorTabs == null || editorTabs.SelectedTab == null ? string.Empty : editorTabs.SelectedTab.Text;
            if (string.Equals(selected, SessionSetupTabName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(selected, "Client Files", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(selected, "Client History", StringComparison.OrdinalIgnoreCase))
                return SessionSetupTabName;
            if (string.Equals(selected, KinoveaVideoTabName, StringComparison.OrdinalIgnoreCase))
                return KinoveaVideoTabName;
            if (string.Equals(selected, "Measurements", StringComparison.OrdinalIgnoreCase))
                return "Measurement Review";
            if (string.Equals(selected, "Report Center", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(selected, "Report", StringComparison.OrdinalIgnoreCase))
                return "Report Center";
            return FitDayHomeTabName;
        }

        private void UpdateWorkflowSectionBar()
        {
            if (workflowSectionBar == null || editorTabs == null || editorTabs.SelectedTab == null)
                return;

            workflowSectionBar.SuspendLayout();
            while (workflowSectionBar.Controls.Count > 0)
            {
                Control oldControl = workflowSectionBar.Controls[0];
                workflowSectionBar.Controls.RemoveAt(0);
                oldControl.Dispose();
            }
            string stage = GetActiveWorkspaceStage();
            if (string.Equals(stage, SessionSetupTabName, StringComparison.OrdinalIgnoreCase))
            {
                AddWorkspaceSectionLabel("CLIENT");
                AddWorkspaceSectionButton("Setup", SessionSetupTabName);
                AddWorkspaceSectionButton("Files", "Client Files");
                AddWorkspaceSectionButton("History", "Client History");
            }
            workflowSectionBar.Visible = workflowSectionBar.Controls.Count > 0;
            workflowSectionBar.ResumeLayout();
        }

        private void AddWorkspaceSectionLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = false;
            label.Size = new Size(76, 32);
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            label.ForeColor = CassetteMotionTheme.Muted;
            workflowSectionBar.Controls.Add(label);
        }

        private void AddWorkspaceSectionButton(string text, string tabName)
        {
            Button button = CreateButton(text, false);
            bool selected = string.Equals(editorTabs.SelectedTab.Text, tabName, StringComparison.OrdinalIgnoreCase);
            button.Height = 32;
            button.Width = 88;
            button.Margin = new Padding(0, 0, 6, 0);
            button.BackColor = selected ? CassetteMotionTheme.HeaderSoft : CassetteMotionTheme.Surface;
            button.ForeColor = selected ? Color.White : CassetteMotionTheme.Muted;
            button.FlatAppearance.BorderColor = selected ? CassetteMotionTheme.HeaderSoft : CassetteMotionTheme.Border;
            button.Click += delegate { SelectWorkspaceTab(tabName); };
            workflowSectionBar.Controls.Add(button);
        }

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

        private void AddMediaRow(TableLayoutPanel table, string labelText, string key)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));

            Label label = FieldLabel(labelText);
            Panel pathPanel = new Panel();
            pathPanel.Dock = DockStyle.Fill;
            pathPanel.Margin = new Padding(0, 6, 8, 4);

            TextBox path = new TextBox();
            path.Dock = DockStyle.Top;
            path.ReadOnly = true;
            path.BorderStyle = BorderStyle.FixedSingle;
            path.Margin = new Padding(0, 0, 0, 0);
            mediaBoxes.Add(key, path);

            Label status = new Label();
            status.Dock = DockStyle.Bottom;
            status.Height = 20;
            status.ForeColor = Color.FromArgb(92, 104, 98);
            status.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            status.Text = "No " + labelText.ToLowerInvariant() + " video selected yet.";
            status.AutoEllipsis = true;
            mediaStatusLabels.Add(key, status);

            pathPanel.Controls.Add(status);
            pathPanel.Controls.Add(path);

            Button browse = CreateButton("Browse…", false);
            browse.Margin = new Padding(0, 6, 8, 6);
            browse.Dock = DockStyle.Fill;
            browse.Click += delegate { BrowseVideo(key); };

            Button record = CreateButton("Record Live", true);
            record.Margin = new Padding(0, 6, 8, 6);
            record.Dock = DockStyle.Fill;
            record.Click += delegate { OpenLiveCaptureForVideo(key); };

            Button latest = CreateButton("Use Latest", false);
            latest.Margin = new Padding(0, 6, 8, 6);
            latest.Dock = DockStyle.Fill;
            latest.Click += delegate { UseLatestVideo(key); };

            Button open = CreateButton("Analyze", false);
            open.Margin = new Padding(0, 6, 0, 6);
            open.Dock = DockStyle.Fill;
            open.Click += delegate { OpenSingle(key); };

            table.Controls.Add(label, 0, row);
            table.Controls.Add(pathPanel, 1, row);
            table.Controls.Add(browse, 2, row);
            table.Controls.Add(record, 3, row);
            table.Controls.Add(latest, 4, row);
            table.Controls.Add(open, 5, row);
        }

        private void AddImageRow(TableLayoutPanel table, string labelText, string key)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            TextBox path = new TextBox();
            path.Dock = DockStyle.Fill;
            path.ReadOnly = true;
            path.BorderStyle = BorderStyle.FixedSingle;
            path.Margin = new Padding(0, 8, 8, 8);
            imageBoxes.Add(key, path);

            Button browse = CreateButton("Browse…", false);
            browse.Margin = new Padding(0, 6, 8, 6);
            browse.Dock = DockStyle.Fill;
            browse.Click += delegate { BrowseReportImage(key); };

            Button open = CreateButton("Open", false);
            open.Margin = new Padding(0, 6, 0, 6);
            open.Dock = DockStyle.Fill;
            open.Click += delegate { OpenReportImage(key); };

            table.Controls.Add(FieldLabel(labelText), 0, row);
            table.Controls.Add(path, 1, row);
            table.Controls.Add(browse, 2, row);
            table.Controls.Add(open, 3, row);
        }

        private void AddMeasurementReferenceImageControls(TableLayoutPanel table)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(0, 8, 0, 8);

            TextBox path = new TextBox();
            path.Dock = DockStyle.Top;
            path.ReadOnly = true;
            path.BorderStyle = BorderStyle.FixedSingle;
            path.Margin = new Padding(0, 0, 0, 8);
            imageBoxes.Add("MeasurementReferenceImagePath", path);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Bottom;
            buttons.Height = 38;
            buttons.FlowDirection = FlowDirection.LeftToRight;

            Button browse = CreateButton("Browse…", false);
            browse.Size = new Size(86, 32);
            browse.Click += delegate { BrowseReportImage("MeasurementReferenceImagePath"); };

            Button useBefore = CreateButton("Use Before", false);
            useBefore.Size = new Size(98, 32);
            useBefore.Click += delegate { UseMeasurementReferenceImage("BeforeReportImagePath", "Before image"); };

            Button useAfter = CreateButton("Use After", false);
            useAfter.Size = new Size(90, 32);
            useAfter.Click += delegate { UseMeasurementReferenceImage("AfterReportImagePath", "After image"); };

            Button useSideBySide = CreateButton("Use Side-by-side", false);
            useSideBySide.Size = new Size(128, 32);
            useSideBySide.Click += delegate { UseMeasurementReferenceImage("SideBySideReportImagePath", "Side-by-side image"); };

            Button combine = CreateButton("Combine B+A", false);
            combine.Size = new Size(112, 32);
            combine.Click += delegate { CombineBeforeAfterImages(true); };

            Button guided = CreateButton("Guided Capture", true);
            guided.Size = new Size(128, 32);
            guided.Click += delegate { ShowGuidedBikeMetricCapture(); };

            Button open = CreateButton("Open", true);
            open.Size = new Size(70, 32);
            open.Click += delegate { OpenReportImage("MeasurementReferenceImagePath"); };

            buttons.Controls.Add(browse);
            buttons.Controls.Add(useBefore);
            buttons.Controls.Add(useAfter);
            buttons.Controls.Add(useSideBySide);
            buttons.Controls.Add(combine);
            buttons.Controls.Add(guided);
            buttons.Controls.Add(open);
            panel.Controls.Add(buttons);
            panel.Controls.Add(path);

            table.Controls.Add(FieldLabel("Measurement image"), 0, row);
            table.Controls.Add(panel, 1, row);
            table.SetColumnSpan(panel, 4);
        }

        private void AddMeasurementHeader(TableLayoutPanel table)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            table.Controls.Add(FieldLabel("Measurement"), 0, row);
            table.Controls.Add(HeaderLabel("BEFORE"), 1, row);
            table.Controls.Add(HeaderLabel("AFTER"), 2, row);
        }

        private void AddBikeMetricHeader(TableLayoutPanel table)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            table.Controls.Add(FieldLabel("Metric"), 0, row);
            table.Controls.Add(HeaderLabel("HOW TO MEASURE"), 1, row);
            table.Controls.Add(HeaderLabel("BEFORE"), 2, row);
            table.Controls.Add(HeaderLabel("AFTER"), 3, row);
            table.Controls.Add(HeaderLabel("ASSIST"), 4, row);
        }

        private void AddBikeMetricRow(TableLayoutPanel table, string labelText, string instructions, string key)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));

            Label instructionLabel = FieldLabel(instructions);
            instructionLabel.Padding = new Padding(0, 6, 12, 6);

            TextBox before = NewMeasurementBox();
            TextBox after = NewMeasurementBox();
            measurementBoxes.Add(key + "Before", before);
            measurementBoxes.Add(key + "After", after);

            Button assist = CreateButton("Assist", false);
            assist.Margin = new Padding(0, 14, 0, 14);
            assist.Dock = DockStyle.Fill;
            assist.Click += delegate { ShowBikeMetricAssist(labelText, instructions, key); };

            table.Controls.Add(FieldLabel(labelText), 0, row);
            table.Controls.Add(instructionLabel, 1, row);
            table.Controls.Add(before, 2, row);
            table.Controls.Add(after, 3, row);
            table.Controls.Add(assist, 4, row);
        }

        private void AddMeasurementRow(TableLayoutPanel table, string labelText, string key)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            TextBox before = NewMeasurementBox();
            TextBox after = NewMeasurementBox();
            measurementBoxes.Add(key + "Before", before);
            measurementBoxes.Add(key + "After", after);
            table.Controls.Add(FieldLabel(labelText), 0, row);
            table.Controls.Add(before, 1, row);
            table.Controls.Add(after, 2, row);
        }

        private static TextBox NewMeasurementBox()
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Margin = new Padding(0, 6, 12, 6);
            return box;
        }

        private static TableLayoutPanel NewEditorTable()
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.BackColor = CassetteMotionTheme.Canvas;
            table.Padding = new Padding(22, 20, 22, 18);
            table.ColumnCount = 2;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return table;
        }

        private static void AddEditorRow(TableLayoutPanel table, string labelText, Control control, int height)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(0, 4, 0, 4);
            table.Controls.Add(FieldLabel(labelText), 0, row);
            table.Controls.Add(control, 1, row);
        }

        private static Label FieldLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = CassetteMotionTheme.Muted;
            return label;
        }

        private static Label HeaderLabel(string text)
        {
            Label label = FieldLabel(text);
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(113, 127, 120);
            return label;
        }

        private static TabPage NewTab(string text)
        {
            TabPage page = new TabPage(text);
            page.BackColor = CassetteMotionTheme.Canvas;
            page.Padding = new Padding(0);
            return page;
        }

        private static void ApplyVisualIdentity(Control root)
        {
            foreach (Control control in root.Controls)
            {
                if (control is TextBox || control is ComboBox || control is DateTimePicker)
                    CassetteMotionTheme.StyleTextInput(control);
                ListView list = control as ListView;
                if (list != null)
                    CassetteMotionTheme.StyleListView(list);
                ApplyVisualIdentity(control);
            }
        }

        private void SaveAndSelectVideos()
        {
            if (!RequireActiveFitSessionBeforeKinovea("Record / Analyze"))
                return;

            try
            {
                PrepareAnalysisCaptureFolder();
                SetFitCommandCenterMode("Record / Analyze");
                SelectWorkspaceTab(KinoveaVideoTabName);
                UpdateSaveHint("Client and fit details saved. Next step: record/import videos, analyze in Video Studio, and save evidence.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The session could not be saved before opening analysis.\n\n" + exception.Message, "Open Analysis", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrepareAndSelectVideoAnalysis()
        {
            if (!RequireActiveFitSessionBeforeKinovea("Analyze Videos"))
                return;

            try
            {
                PrepareAnalysisCaptureFolder();
                SetFitCommandCenterMode("Analyze");
                SelectWorkspaceTab(KinoveaVideoTabName);
                UpdateSaveHint("Analysis Captures is ready. Open a video, measure in Video Studio, then save screenshots, exports, or clips into that folder.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The Analysis Captures folder could not be prepared.\n\n" + exception.Message, KinoveaVideoTabName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectOverviewGoals()
        {
            SelectWorkspaceTab("Overview");
            txtGoals.Focus();
        }

        private void SelectFitSessionStart()
        {
            SelectWorkspaceTab(SessionSetupTabName);
            UpdateSaveHint("Start here: use + New Session on the left or choose an existing session, enter the details, then Save before opening Video Studio.");
            if (txtTitle != null)
            {
                txtTitle.Focus();
                txtTitle.SelectAll();
            }
        }

        private bool RequireActiveFitSessionBeforeKinovea(string actionName)
        {
            if (HasActiveFitSession())
                return true;

            SelectFitSessionStart();
            MessageBox.Show(
                this,
                "Create or open a client fit session first.\n\n" +
                "Click + New Session on the left, enter the session details, then click Save. After that, " + actionName + " will know where the Before / After / Dual folders are.",
                actionName,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return false;
        }

        private void SelectWorkspaceTab(string tabText)
        {
            if (editorTabs == null)
                return;

            string requestedTab = NormalizeWorkspaceTabName(tabText);
            if (SelectWorkspaceTab(editorTabs, requestedTab))
            {
                if (string.Equals(requestedTab, "Measurement Review", StringComparison.OrdinalIgnoreCase))
                    RefreshCombinedMeasurementReview();
                UpdateSaveHint("Opened " + requestedTab + " from the Fit Day workspace.");
            }
        }

        private static bool SelectWorkspaceTab(TabControl tabs, string requestedTab)
        {
            foreach (TabPage page in tabs.TabPages)
            {
                if (string.Equals(page.Text, requestedTab, StringComparison.OrdinalIgnoreCase))
                {
                    tabs.SelectedTab = page;
                    return true;
                }

                foreach (Control control in page.Controls)
                {
                    TabControl nestedTabs = control as TabControl;
                    if (nestedTabs != null && SelectWorkspaceTab(nestedTabs, requestedTab))
                    {
                        tabs.SelectedTab = page;
                        return true;
                    }
                }
            }

            return false;
        }

        private static string NormalizeWorkspaceTabName(string tabText)
        {
            if (string.Equals(tabText, "Overview", StringComparison.OrdinalIgnoreCase))
                return SessionSetupTabName;

            if (string.Equals(tabText, "Video Capture + Analysis", StringComparison.OrdinalIgnoreCase))
                return KinoveaVideoTabName;

            if (string.Equals(tabText, "Kinovea Video", StringComparison.OrdinalIgnoreCase))
                return KinoveaVideoTabName;

            return tabText;
        }

        private void UpdateWorkflowChecklist()
        {
            if (loadingSession)
                return;

            foreach (WorkflowChecklistItem item in workflowChecklistItems)
            {
                bool ready = false;
                if (item.IsReady != null)
                    ready = item.IsReady();

                item.StatusLabel.Text = ready ? "Ready" : "Needs step";
                item.StatusLabel.ForeColor = ready ? Color.FromArgb(60, 145, 76) : Color.FromArgb(181, 118, 35);
            }

            UpdateFitCommandCenterStatus();
            UpdateFitDayHomeStatus();
            UpdateGuidedFitDayFlow();
            UpdateNextRecommendedStep();
            UpdateReportBuilderStatus();
            RefreshCombinedMeasurementReview();
            RefreshSmartRecommendationStatus();
            RefreshFitSessionFinalization();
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

        private void RefreshSessions(Guid selectId)
        {
            IList<FitSessionRecord> sessions = repository.LoadAll();
            sessionList.BeginUpdate();
            sessionList.Items.Clear();
            foreach (FitSessionRecord session in sessions)
            {
                ListViewItem item = new ListViewItem(new[] { session.DisplayName, session.Status ?? string.Empty });
                item.Tag = session;
                sessionList.Items.Add(item);
            }
            sessionList.EndUpdate();

            if (sessionList.Items.Count == 0)
            {
                BeginNewSession();
                return;
            }

            ListViewItem selected = null;
            foreach (ListViewItem item in sessionList.Items)
            {
                FitSessionRecord session = item.Tag as FitSessionRecord;
                if (session != null && session.Id == selectId)
                    selected = item;
            }
            (selected ?? sessionList.Items[0]).Selected = true;
        }

        private void SessionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressSessionSelection)
                return;
            if (sessionList.SelectedItems.Count == 0)
                return;
            FitSessionRecord selected = sessionList.SelectedItems[0].Tag as FitSessionRecord;
            if (selected == null)
                return;

            if (currentSession != null && currentSession.Id != selected.Id && hasUnsavedChanges)
            {
                try
                {
                    SaveCurrentSession();
                }
                catch (Exception exception)
                {
                    RestoreCurrentSessionSelection();
                    MessageBox.Show(this, "The current fit session could not be autosaved before switching.\n\n" + exception.Message,
                        "Session Switch Paused", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            LoadSession(selected);
        }

        private void RestoreCurrentSessionSelection()
        {
            suppressSessionSelection = true;
            try
            {
                sessionList.SelectedItems.Clear();
                if (currentSession == null)
                    return;

                foreach (ListViewItem item in sessionList.Items)
                {
                    FitSessionRecord listed = item.Tag as FitSessionRecord;
                    if (listed != null && listed.Id == currentSession.Id)
                    {
                        item.Selected = true;
                        item.Focused = true;
                        item.EnsureVisible();
                        break;
                    }
                }
            }
            finally
            {
                suppressSessionSelection = false;
            }
        }

        private void BeginNewSession()
        {
            if (currentSession != null && hasUnsavedChanges)
            {
                try
                {
                    SaveCurrentSession();
                    RefreshSessions(currentSession.Id);
                }
                catch (Exception exception)
                {
                    RestoreCurrentSessionSelection();
                    MessageBox.Show(this,
                        "A new session was not started because the current session could not be saved.\n\n" + exception.Message + "\n\nPress Save and resolve the folder or storage problem before trying again.",
                        "New Session Paused", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            sessionList.SelectedItems.Clear();
            FitSessionRecord session = new FitSessionRecord();
            session.SessionDate = DateTime.Today;
            session.Title = "Bike Fit - " + DateTime.Today.ToString("MMM d, yyyy");
            session.Status = "Assessment";
            // New sessions measure with Retül's definitions, whether by guided capture or typed in.
            session.BikeMeasurementStandardBefore = FitSessionRecord.RetulMeasurementStandard;
            session.BikeMeasurementStandardAfter = FitSessionRecord.RetulMeasurementStandard;
            LoadSession(session);
            txtTitle.Focus();
            txtTitle.SelectAll();
        }

        private void LoadSession(FitSessionRecord session)
        {
            session.EnsureStorageKey();
            loadingSession = true;
            try
            {
                currentSession = session;
                txtTitle.Text = session.Title ?? string.Empty;
                dtpDate.Value = session.SessionDate == DateTime.MinValue ? DateTime.Today : session.SessionDate;
                cmbStatus.SelectedItem = string.IsNullOrEmpty(session.Status) ? "Assessment" : session.Status;
                if (cmbStatus.SelectedIndex < 0)
                    cmbStatus.SelectedIndex = 0;
                txtGoals.Text = session.Goals ?? string.Empty;
                txtNotes.Text = session.Notes ?? string.Empty;
                txtFitSummaryMainGoal.Text = session.FitSummaryMainGoal ?? string.Empty;
                txtFitSummaryKeyFindings.Text = session.FitSummaryKeyFindings ?? string.Empty;
                txtFitSummaryChangesMade.Text = session.FitSummaryChangesMade ?? string.Empty;
                txtFitSummaryRecommendations.Text = session.FitSummaryRecommendations ?? string.Empty;
                smartRecommendationDraft.Text = session.FitChangeRecommendationDraft ?? string.Empty;
                txtFitSummaryFollowUp.Text = session.FitSummaryFollowUp ?? string.Empty;
                txtHandoffWhatToSend.Text = session.HandoffWhatToSend ?? string.Empty;
                txtHandoffClientMessage.Text = session.HandoffClientMessage ?? string.Empty;
                txtHandoffHomework.Text = session.HandoffHomework ?? string.Empty;
                txtHandoffNextAppointment.Text = session.HandoffNextAppointment ?? string.Empty;
                txtHandoffInternalNotes.Text = session.HandoffInternalNotes ?? string.Empty;
                chkShowBeforeMeasurementsInReport.Checked = !session.HideBeforeMeasurementsInReport;

                string beforePath = session.BeforeVideoPath;
                if (string.IsNullOrEmpty(beforePath))
                    beforePath = string.IsNullOrEmpty(session.LeftVideoPath) ? session.SideVideoPath : session.LeftVideoPath;
                string afterPath = session.AfterVideoPath;
                if (string.IsNullOrEmpty(afterPath))
                    afterPath = string.IsNullOrEmpty(session.RightVideoPath) ? session.FrontVideoPath : session.RightVideoPath;
                SetMedia("BeforeVideoPath", beforePath);
                SetMedia("AfterVideoPath", afterPath);
                SetImage("BeforeReportImagePath", session.BeforeReportImagePath);
                SetImage("AfterReportImagePath", session.AfterReportImagePath);
                SetImage("SideBySideReportImagePath", session.SideBySideReportImagePath);
                SetImage("MeasurementReferenceImagePath", session.MeasurementReferenceImagePath);
                chkShowSideBySideImageInReport.Checked = !session.HideSideBySideImageInReport;
                chkShowBeforeImageInReport.Checked = !session.HideBeforeImageInReport;
                chkShowAfterImageInReport.Checked = !session.HideAfterImageInReport;
                chkShowMeasurementReferenceImageInReport.Checked = !session.HideMeasurementReferenceImageInReport;
                chkShowMeasurementCaptureTraceInReport.Checked = !session.HideMeasurementCaptureTraceInReport;
                SetReportLogoStyle(session.ReportLogoStyle);

                SetMeasurement("SaddleHeightBefore", session.SaddleHeightBefore);
                SetMeasurement("SaddleHeightAfter", session.SaddleHeightAfter);
                SetMeasurement("SaddleSetbackBefore", session.SaddleSetbackBefore);
                SetMeasurement("SaddleSetbackAfter", session.SaddleSetbackAfter);
                SetMeasurement("HandlebarReachBefore", session.HandlebarReachBefore);
                SetMeasurement("HandlebarReachAfter", session.HandlebarReachAfter);
                SetMeasurement("HandlebarDropBefore", session.HandlebarDropBefore);
                SetMeasurement("HandlebarDropAfter", session.HandlebarDropAfter);
                SetMeasurement("GripDropBefore", session.GripDropBefore);
                SetMeasurement("GripDropAfter", session.GripDropAfter);
                SetMeasurement("HandlebarStackBefore", session.HandlebarStackBefore);
                SetMeasurement("HandlebarStackAfter", session.HandlebarStackAfter);
                SetMeasurement("HandlebarStackReachBefore", session.HandlebarStackReachBefore);
                SetMeasurement("HandlebarStackReachAfter", session.HandlebarStackReachAfter);
                SetMeasurement("BarReachBefore", session.BarReachBefore);
                SetMeasurement("BarReachAfter", session.BarReachAfter);
                SetMeasurement("EffSeatTubeAngleBefore", session.EffSeatTubeAngleBefore);
                SetMeasurement("EffSeatTubeAngleAfter", session.EffSeatTubeAngleAfter);
                SetMeasurement("FrameStackBefore", session.FrameStackBefore);
                SetMeasurement("FrameStackAfter", session.FrameStackAfter);
                SetMeasurement("FrameReachBefore", session.FrameReachBefore);
                SetMeasurement("FrameReachAfter", session.FrameReachAfter);
                SetMeasurement("SaddleTipToGripReachBefore", session.SaddleTipToGripReachBefore);
                SetMeasurement("SaddleTipToGripReachAfter", session.SaddleTipToGripReachAfter);
                SetMeasurement("HandlebarXBefore", session.HandlebarXBefore);
                SetMeasurement("HandlebarXAfter", session.HandlebarXAfter);
                SetMeasurement("HandlebarYBefore", session.HandlebarYBefore);
                SetMeasurement("HandlebarYAfter", session.HandlebarYAfter);
                SetMeasurement("CrankLengthBefore", session.CrankLengthBefore);
                SetMeasurement("CrankLengthAfter", session.CrankLengthAfter);
                SetMeasurement("WheelbaseBefore", session.WheelbaseBefore);
                SetMeasurement("WheelbaseAfter", session.WheelbaseAfter);
                SetMeasurement("CleatPositionBefore", session.CleatPositionBefore);
                SetMeasurement("CleatPositionAfter", session.CleatPositionAfter);
                SetMeasurement("KneeAngleBefore", session.KneeAngleBefore);
                SetMeasurement("KneeAngleAfter", session.KneeAngleAfter);
                SetMeasurement("HipAngleBefore", session.HipAngleBefore);
                SetMeasurement("HipAngleAfter", session.HipAngleAfter);
                SetMeasurement("AnkleAngleBefore", session.AnkleAngleBefore);
                SetMeasurement("AnkleAngleAfter", session.AnkleAngleAfter);
                SetMeasurement("TorsoAngleBefore", session.TorsoAngleBefore);
                SetMeasurement("TorsoAngleAfter", session.TorsoAngleAfter);
                SetMeasurement("ShoulderAngleBefore", session.ShoulderAngleBefore);
                SetMeasurement("ShoulderAngleAfter", session.ShoulderAngleAfter);

                RefreshFitTemplates(session.FitTemplateName);
                SelectFitProtocol(string.IsNullOrWhiteSpace(session.FitProtocolBikeType) ? session.FitTemplateBikeType : session.FitProtocolBikeType);
                RefreshCameraProfiles(session.CameraSetupProfileName);
                RefreshClientHistory();
            }
            finally
            {
                loadingSession = false;
            }
            cachedEvidenceFolder = null;
            cachedEvidenceUtc = DateTime.MinValue;
            UpdateActiveSessionStatus();
            UpdateWorkflowChecklist();
            RefreshAnalysisCapturesStatus();
            RefreshRecordingFolderGuide();
            RefreshVideoWorkspaceSummary();
            UpdateReportImageSaveTarget();
            UpdateVideoSaveTarget();
            lastSavedFingerprint = BuildAutosaveFingerprint();
            hasUnsavedChanges = false;
            SetAutosaveStatus("Saved", false);
        }

        private void SetMedia(string key, string value)
        {
            mediaBoxes[key].Text = value ?? string.Empty;
            RefreshMediaStatus(key);
            RefreshVideoWorkspaceSummary();
        }

        private void SetImage(string key, string value)
        {
            imageBoxes[key].Text = value ?? string.Empty;
            RefreshVideoWorkspaceSummary();
        }

        private void SetMeasurement(string key, string value)
        {
            measurementBoxes[key].Text = value ?? string.Empty;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                SaveCurrentSession();
                RefreshSessions(currentSession.Id);
                UpdateSaveHint("Saved \"" + currentSession.DisplayName + "\" to this client’s Measurements → Sessions folder.");
            }
            catch (Exception exception)
            {
                lastAutosaveError = exception.Message;
                hasUnsavedChanges = true;
                SetAutosaveStatus("Save failed — work kept open", true);
                MessageBox.Show(this, "The fit session could not be saved.\n\n" + exception.Message, "Bike Fit Workspace", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void BikeFitWorkspaceForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            autosaveTimer.Stop();
            if (currentSession == null)
            {
                recoveryStore.Clear();
                ReportImageSaveTarget.ReportImageSaved -= ReportImageSaveTarget_ReportImageSaved;
                VideoSaveTarget.VideoSaved -= VideoSaveTarget_VideoSaved;
                return;
            }

            try
            {
                SaveCurrentSession();
                recoveryStore.Clear();
                ReportImageSaveTarget.ReportImageSaved -= ReportImageSaveTarget_ReportImageSaved;
                VideoSaveTarget.VideoSaved -= VideoSaveTarget_VideoSaved;
            }
            catch (Exception exception)
            {
                e.Cancel = true;
                autosaveTimer.Start();
                lastAutosaveError = exception.Message;
                hasUnsavedChanges = true;
                SetAutosaveStatus("Close paused — save failed", true);
                MessageBox.Show(this, "The fit session could not be saved.\n\n" + exception.Message, "Bike Fit Workspace", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReportImageSaveTarget_ReportImageSaved(string slot, string path)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string, string>(ReportImageSaveTarget_ReportImageSaved), slot, path);
                return;
            }

            if (slot.StartsWith("Bike", StringComparison.OrdinalIgnoreCase) ||
                slot.StartsWith("Rider", StringComparison.OrdinalIgnoreCase))
            {
                AddTimelineEvent("Evidence", GetMeasurementSlotDisplayName(slot) + " image saved: " + Path.GetFileName(path));
                SaveCurrentSession();
                UpdateSaveHint(GetMeasurementSlotDisplayName(slot) + " image saved to this client fit session.");
                return;
            }

            string key;
            if (string.Equals(slot, "After", StringComparison.OrdinalIgnoreCase))
                key = "AfterReportImagePath";
            else if (string.Equals(slot, "Dual", StringComparison.OrdinalIgnoreCase))
                key = "SideBySideReportImagePath";
            else
                key = "BeforeReportImagePath";

            if (!imageBoxes.ContainsKey(key))
                return;

            imageBoxes[key].Text = path;
            SaveCurrentSession();
            RefreshVideoWorkspaceSummary();
            UpdateWorkflowChecklist();
            UpdateFitCommandCenterStatus();
            UpdateSaveHint(slot + " report image saved to this client fit session: " + Path.GetFileName(path));
        }

        private void VideoSaveTarget_VideoSaved(string slot, string path)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string, string>(VideoSaveTarget_VideoSaved), slot, path);
                return;
            }

            if (string.Equals(slot, "Dual", StringComparison.OrdinalIgnoreCase))
            {
                AddTimelineEvent("Recording", "Dual recording saved: " + Path.GetFileName(path));
                SaveCurrentSession();
                UpdateWorkflowChecklist();
                UpdateFitCommandCenterStatus();
                UpdateSaveHint("Dual video saved to this client fit session: " + Path.GetFileName(path));
                return;
            }

            if (slot.StartsWith("Bike", StringComparison.OrdinalIgnoreCase) ||
                slot.StartsWith("Rider", StringComparison.OrdinalIgnoreCase))
            {
                AddTimelineEvent("Evidence", GetMeasurementSlotDisplayName(slot) + " video saved: " + Path.GetFileName(path));
                SaveCurrentSession();
                UpdateSaveHint(GetMeasurementSlotDisplayName(slot) + " video saved to this client fit session.");
                return;
            }

            string key = string.Equals(slot, "After", StringComparison.OrdinalIgnoreCase) ? "AfterVideoPath" : "BeforeVideoPath";
            if (!mediaBoxes.ContainsKey(key))
                return;

            mediaBoxes[key].Text = path;
            SaveCurrentSession();
            RefreshMediaStatus(key);
            RefreshVideoWorkspaceSummary();
            UpdateWorkflowChecklist();
            UpdateFitCommandCenterStatus();
            UpdateSaveHint(slot + " video saved to this client fit session: " + Path.GetFileName(path));
        }

        private static string GetMeasurementSlotDisplayName(string slot)
        {
            string subject = slot.StartsWith("Bike", StringComparison.OrdinalIgnoreCase) ? "Bike measurement" : "Rider measurement";
            string side = slot.EndsWith("After", StringComparison.OrdinalIgnoreCase) ? "After" : "Before";
            return subject + " · " + side;
        }

        private void SaveCurrentSession()
        {
            if (currentSession == null)
                currentSession = new FitSessionRecord();

            RecordSessionChangesForTimeline();

            string title = txtTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
                title = "Bike Fit - " + dtpDate.Value.ToString("MMM d, yyyy");

            currentSession.Title = title;
            currentSession.SessionDate = dtpDate.Value.Date;
            currentSession.Status = Convert.ToString(cmbStatus.SelectedItem);
            currentSession.Goals = txtGoals.Text.Trim();
            currentSession.Notes = txtNotes.Text.Trim();
            currentSession.FitSummaryMainGoal = txtFitSummaryMainGoal.Text.Trim();
            currentSession.FitSummaryKeyFindings = txtFitSummaryKeyFindings.Text.Trim();
            currentSession.FitSummaryChangesMade = txtFitSummaryChangesMade.Text.Trim();
            currentSession.FitSummaryRecommendations = txtFitSummaryRecommendations.Text.Trim();
            currentSession.FitChangeRecommendationDraft = smartRecommendationDraft.Text.Trim();
            currentSession.FitSummaryFollowUp = txtFitSummaryFollowUp.Text.Trim();
            currentSession.HandoffWhatToSend = txtHandoffWhatToSend.Text.Trim();
            currentSession.HandoffClientMessage = txtHandoffClientMessage.Text.Trim();
            currentSession.HandoffHomework = txtHandoffHomework.Text.Trim();
            currentSession.HandoffNextAppointment = txtHandoffNextAppointment.Text.Trim();
            currentSession.HandoffInternalNotes = txtHandoffInternalNotes.Text.Trim();
            currentSession.BeforeVideoPath = mediaBoxes["BeforeVideoPath"].Text;
            currentSession.AfterVideoPath = mediaBoxes["AfterVideoPath"].Text;
            currentSession.BeforeReportImagePath = imageBoxes["BeforeReportImagePath"].Text;
            currentSession.AfterReportImagePath = imageBoxes["AfterReportImagePath"].Text;
            currentSession.SideBySideReportImagePath = imageBoxes["SideBySideReportImagePath"].Text;
            currentSession.MeasurementReferenceImagePath = imageBoxes["MeasurementReferenceImagePath"].Text;
            currentSession.HideBeforeMeasurementsInReport = !chkShowBeforeMeasurementsInReport.Checked;
            currentSession.HideSideBySideImageInReport = !chkShowSideBySideImageInReport.Checked;
            currentSession.HideBeforeImageInReport = !chkShowBeforeImageInReport.Checked;
            currentSession.HideAfterImageInReport = !chkShowAfterImageInReport.Checked;
            currentSession.HideMeasurementReferenceImageInReport = !chkShowMeasurementReferenceImageInReport.Checked;
            currentSession.HideMeasurementCaptureTraceInReport = !chkShowMeasurementCaptureTraceInReport.Checked;
            currentSession.ReportLogoStyle = GetReportLogoStyle();
            currentSession.SaddleHeightBefore = measurementBoxes["SaddleHeightBefore"].Text.Trim();
            currentSession.SaddleHeightAfter = measurementBoxes["SaddleHeightAfter"].Text.Trim();
            currentSession.SaddleSetbackBefore = measurementBoxes["SaddleSetbackBefore"].Text.Trim();
            currentSession.SaddleSetbackAfter = measurementBoxes["SaddleSetbackAfter"].Text.Trim();
            currentSession.HandlebarReachBefore = measurementBoxes["HandlebarReachBefore"].Text.Trim();
            currentSession.HandlebarReachAfter = measurementBoxes["HandlebarReachAfter"].Text.Trim();
            currentSession.HandlebarDropBefore = measurementBoxes["HandlebarDropBefore"].Text.Trim();
            currentSession.HandlebarDropAfter = measurementBoxes["HandlebarDropAfter"].Text.Trim();
            currentSession.GripDropBefore = measurementBoxes["GripDropBefore"].Text.Trim();
            currentSession.GripDropAfter = measurementBoxes["GripDropAfter"].Text.Trim();
            currentSession.HandlebarStackBefore = measurementBoxes["HandlebarStackBefore"].Text.Trim();
            currentSession.HandlebarStackAfter = measurementBoxes["HandlebarStackAfter"].Text.Trim();
            currentSession.HandlebarStackReachBefore = measurementBoxes["HandlebarStackReachBefore"].Text.Trim();
            currentSession.HandlebarStackReachAfter = measurementBoxes["HandlebarStackReachAfter"].Text.Trim();
            currentSession.BarReachBefore = measurementBoxes["BarReachBefore"].Text.Trim();
            currentSession.BarReachAfter = measurementBoxes["BarReachAfter"].Text.Trim();
            currentSession.EffSeatTubeAngleBefore = measurementBoxes["EffSeatTubeAngleBefore"].Text.Trim();
            currentSession.EffSeatTubeAngleAfter = measurementBoxes["EffSeatTubeAngleAfter"].Text.Trim();
            currentSession.FrameStackBefore = measurementBoxes["FrameStackBefore"].Text.Trim();
            currentSession.FrameStackAfter = measurementBoxes["FrameStackAfter"].Text.Trim();
            currentSession.FrameReachBefore = measurementBoxes["FrameReachBefore"].Text.Trim();
            currentSession.FrameReachAfter = measurementBoxes["FrameReachAfter"].Text.Trim();
            currentSession.SaddleTipToGripReachBefore = measurementBoxes["SaddleTipToGripReachBefore"].Text.Trim();
            currentSession.SaddleTipToGripReachAfter = measurementBoxes["SaddleTipToGripReachAfter"].Text.Trim();
            currentSession.HandlebarXBefore = measurementBoxes["HandlebarXBefore"].Text.Trim();
            currentSession.HandlebarXAfter = measurementBoxes["HandlebarXAfter"].Text.Trim();
            currentSession.HandlebarYBefore = measurementBoxes["HandlebarYBefore"].Text.Trim();
            currentSession.HandlebarYAfter = measurementBoxes["HandlebarYAfter"].Text.Trim();
            currentSession.CrankLengthBefore = measurementBoxes["CrankLengthBefore"].Text.Trim();
            currentSession.CrankLengthAfter = measurementBoxes["CrankLengthAfter"].Text.Trim();
            currentSession.WheelbaseBefore = measurementBoxes["WheelbaseBefore"].Text.Trim();
            currentSession.WheelbaseAfter = measurementBoxes["WheelbaseAfter"].Text.Trim();
            currentSession.CleatPositionBefore = measurementBoxes["CleatPositionBefore"].Text.Trim();
            currentSession.CleatPositionAfter = measurementBoxes["CleatPositionAfter"].Text.Trim();
            currentSession.KneeAngleBefore = measurementBoxes["KneeAngleBefore"].Text.Trim();
            currentSession.KneeAngleAfter = measurementBoxes["KneeAngleAfter"].Text.Trim();
            currentSession.HipAngleBefore = measurementBoxes["HipAngleBefore"].Text.Trim();
            currentSession.HipAngleAfter = measurementBoxes["HipAngleAfter"].Text.Trim();
            currentSession.AnkleAngleBefore = measurementBoxes["AnkleAngleBefore"].Text.Trim();
            currentSession.AnkleAngleAfter = measurementBoxes["AnkleAngleAfter"].Text.Trim();
            currentSession.TorsoAngleBefore = measurementBoxes["TorsoAngleBefore"].Text.Trim();
            currentSession.TorsoAngleAfter = measurementBoxes["TorsoAngleAfter"].Text.Trim();
            currentSession.ShoulderAngleBefore = measurementBoxes["ShoulderAngleBefore"].Text.Trim();
            currentSession.ShoulderAngleAfter = measurementBoxes["ShoulderAngleAfter"].Text.Trim();
            repository.Save(currentSession);
            WriteRecoveryPoint();
            lastAutosaveError = string.Empty;
            lastSavedFingerprint = BuildAutosaveFingerprint();
            hasUnsavedChanges = false;
            SetAutosaveStatus("Saved " + DateTime.Now.ToString("h:mm tt"), false);
            UpdateActiveSessionStatus();
            UpdateWorkflowChecklist();
            RefreshRecordingFolderGuide();
        }

        // The recovery point is a convenience copy. A failure here must never make a
        // successful session save look failed, so it is reported but not thrown.
        private void WriteRecoveryPoint()
        {
            try
            {
                recoveryStore.Save(currentSession, GetCurrentWorkspaceSection());
                lastRecoveryError = string.Empty;
            }
            catch (Exception exception)
            {
                lastRecoveryError = exception.Message;
            }
        }

        private void ShowFitSessionTimeline(object sender, EventArgs e)
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Open or create a client fit session first.", "Session Timeline", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (hasUnsavedChanges)
                SaveCurrentSession();
            using (FitSessionTimelineForm form = new FitSessionTimelineForm(currentSession))
                form.ShowDialog(this);
        }

        private void ShowFitPositionHistory(object sender, EventArgs e)
        {
            if (!HasActiveFitSession())
            {
                MessageBox.Show(this, "Open or create a client fit session first.", "Position History", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SaveCurrentSession();
            using (FitPositionHistoryForm form = new FitPositionHistoryForm(currentSession))
            {
                form.ShowDialog(this);
                if (form.Changed)
                {
                    AddTimelineEvent("Position", "Position history updated (" + currentSession.FitPositions.Count.ToString() + " saved position(s))");
                    repository.Save(currentSession);
                    WriteRecoveryPoint();
                    SetAutosaveStatus("Position history saved " + DateTime.Now.ToString("h:mm tt"), false);
                    UpdateWorkflowChecklist();
                }
            }
        }

        private void AddTimelineEvent(string category, string description)
        {
            if (currentSession == null)
                return;
            if (currentSession.TimelineEvents == null)
                currentSession.TimelineEvents = new List<FitSessionTimelineEvent>();
            currentSession.TimelineEvents.Add(new FitSessionTimelineEvent
            {
                OccurredUtc = DateTime.UtcNow,
                Category = category,
                Description = description
            });
        }

        private void RecordSessionChangesForTimeline()
        {
            if (currentSession.Id == Guid.Empty &&
                (currentSession.TimelineEvents == null || !currentSession.TimelineEvents.Exists(item => item.Category == "Session")))
                AddTimelineEvent("Session", "Fit session created");

            string newStatus = Convert.ToString(cmbStatus.SelectedItem);
            if (currentSession.Id != Guid.Empty && !string.Equals(currentSession.Status ?? string.Empty, newStatus ?? string.Empty, StringComparison.Ordinal))
                AddTimelineEvent("Session", "Status changed to " + newStatus);

            string beforeVideo = mediaBoxes["BeforeVideoPath"].Text;
            string afterVideo = mediaBoxes["AfterVideoPath"].Text;
            if (!string.IsNullOrWhiteSpace(beforeVideo) && !string.Equals(beforeVideo, currentSession.BeforeVideoPath, StringComparison.OrdinalIgnoreCase))
                AddTimelineEvent("Recording", "Before recording selected: " + Path.GetFileName(beforeVideo));
            if (!string.IsNullOrWhiteSpace(afterVideo) && !string.Equals(afterVideo, currentSession.AfterVideoPath, StringComparison.OrdinalIgnoreCase))
                AddTimelineEvent("Recording", "After recording selected: " + Path.GetFileName(afterVideo));

            string[] imageKeys = { "BeforeReportImagePath", "AfterReportImagePath", "SideBySideReportImagePath" };
            foreach (string key in imageKeys)
            {
                string path = imageBoxes[key].Text;
                string old = Convert.ToString(currentSession.GetType().GetProperty(key).GetValue(currentSession, null));
                if (!string.IsNullOrWhiteSpace(path) && !string.Equals(path, old, StringComparison.OrdinalIgnoreCase))
                    AddTimelineEvent("Image", key.Replace("ReportImagePath", " report image") + " saved: " + Path.GetFileName(path));
            }

            List<string> changedMeasurements = new List<string>();
            foreach (KeyValuePair<string, TextBox> pair in measurementBoxes)
            {
                System.Reflection.PropertyInfo property = currentSession.GetType().GetProperty(pair.Key);
                if (property == null)
                    continue;
                string old = Convert.ToString(property.GetValue(currentSession, null));
                if (!string.Equals(old ?? string.Empty, pair.Value.Text.Trim(), StringComparison.Ordinal))
                    changedMeasurements.Add(pair.Key);
            }
            if (changedMeasurements.Count > 0)
                AddTimelineEvent("Measurements", changedMeasurements.Count + " measurement value(s) updated: " + string.Join(", ", changedMeasurements.ToArray()));

            if (!string.Equals(currentSession.FitSummaryChangesMade ?? string.Empty, txtFitSummaryChangesMade.Text.Trim(), StringComparison.Ordinal) ||
                !string.Equals(currentSession.FitSummaryRecommendations ?? string.Empty, txtFitSummaryRecommendations.Text.Trim(), StringComparison.Ordinal))
                AddTimelineEvent("Fit changes", "Changes made or recommendations updated");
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

        private void UpdateSaveHint(string message)
        {
            if (saveHint == null)
                return;
            saveHint.Text = message;
        }

        private void UpdateActiveSessionStatus()
        {
            if (activeSessionStatus == null)
                return;

            if (currentSession == null)
            {
                if (ActiveSessionChanged != null)
                    ActiveSessionChanged(string.Empty);
                ReportImageSaveTarget.Clear();
                VideoSaveTarget.Clear();
                activeSessionStatus.Text = "Active session\nChoose or create a fit session";
                UpdateFitCommandCenterStatus();
                RefreshIntegratedReview();
                RaiseFitDayHeaderChanged();
                return;
            }

            UpdateReportImageSaveTarget();
            UpdateVideoSaveTarget();

            string status = string.IsNullOrWhiteSpace(currentSession.Status) ? "Assessment" : currentSession.Status.Trim();
            string folder = currentSession.Id == Guid.Empty ? "pending until saved" : currentSession.StorageFolderName;
            activeSessionStatus.Text = "Active session: " + currentSession.DisplayName + " · " + status + "\n" +
                "Client: " + client.DisplayName + "\n" +
                "Session record: Measurements → Sessions → " + folder;
            if (ActiveSessionChanged != null)
                ActiveSessionChanged(currentSession.DisplayName);
            UpdateFitCommandCenterStatus();
            RefreshIntegratedReview();
            RaiseFitDayHeaderChanged();
        }

        private void UpdateReportImageSaveTarget()
        {
            if (currentSession == null)
            {
                ReportImageSaveTarget.Clear();
                return;
            }

            try
            {
                string reportImagesFolder = GetSessionReportImagesFolderPath();
                Directory.CreateDirectory(Path.Combine(reportImagesFolder, "Before"));
                Directory.CreateDirectory(Path.Combine(reportImagesFolder, "After"));
                Directory.CreateDirectory(Path.Combine(reportImagesFolder, "Dual"));
                ReportImageSaveTarget.SetActiveFolder(reportImagesFolder);
            }
            catch
            {
                ReportImageSaveTarget.Clear();
            }
        }

        private void UpdateVideoSaveTarget()
        {
            if (currentSession == null)
            {
                VideoSaveTarget.Clear();
                return;
            }

            try
            {
                string beforeFolder = GetSessionVideoViewFolderPath("Before");
                string afterFolder = GetSessionVideoViewFolderPath("After");
                string dualFolder = GetSessionVideoViewFolderPath("Dual");
                Directory.CreateDirectory(beforeFolder);
                Directory.CreateDirectory(afterFolder);
                Directory.CreateDirectory(dualFolder);
                VideoSaveTarget.SetActiveFolders(beforeFolder, afterFolder, dualFolder);
            }
            catch
            {
                VideoSaveTarget.Clear();
            }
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

        private void OpenSessionVideoFolder(string viewName)
        {
            try
            {
                SaveCurrentSession();
                Directory.CreateDirectory(GetSessionVideosFolderPath());
                string folder = GetSessionVideoViewFolderPath(viewName);
                Directory.CreateDirectory(folder);
                WriteCaptureFolderHint(folder, viewName);
                Process.Start(folder);
                RefreshRecordingFolderGuide();
                RefreshSavedEvidenceReview();
                UpdateSaveHint(viewName + " video folder opened for this active fit session.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The " + viewName + " video folder could not be opened.\n\n" + exception.Message, viewName + " Video Folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenLatestSavedEvidence(string label, string folder, bool videoFiles)
        {
            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
            {
                MessageBox.Show(this, "Open a client fit session first so Cassette Motion Pro knows which folder to check.", "Open Latest Evidence", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string latest = FindLatestEvidenceFile(folder, videoFiles);
                if (string.IsNullOrWhiteSpace(latest))
                {
                    MessageBox.Show(this, "No saved " + label + " was found for this fit session yet.", "Open Latest Evidence", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Process.Start(latest);
                UpdateSaveHint("Opened latest " + label + ": " + Path.GetFileName(latest));
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The latest " + label + " could not be opened.\n\n" + exception.Message, "Open Latest Evidence", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenLatestReportImage()
        {
            if (currentSession == null || string.IsNullOrWhiteSpace(currentSession.StorageFolderName))
            {
                MessageBox.Show(this, "Open a client fit session first so Cassette Motion Pro knows which report image folder to check.", "Open Latest Report Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string reportImagesFolder = GetSessionReportImagesFolderPath();
                string latest = FindLatestEvidenceFileInFolders(
                    false,
                    Path.Combine(reportImagesFolder, "Before"),
                    Path.Combine(reportImagesFolder, "After"),
                    Path.Combine(reportImagesFolder, "Dual"));

                if (string.IsNullOrWhiteSpace(latest))
                {
                    MessageBox.Show(this, "No saved report image was found for this fit session yet.", "Open Latest Report Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Process.Start(latest);
                UpdateSaveHint("Opened latest report image: " + Path.GetFileName(latest));
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The latest report image could not be opened.\n\n" + exception.Message, "Open Latest Report Image", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenReportImagesFolder()
        {
            try
            {
                SaveCurrentSession();
                string folder = GetSessionReportImagesFolderPath();
                Directory.CreateDirectory(folder);
                Directory.CreateDirectory(Path.Combine(folder, "Before"));
                Directory.CreateDirectory(Path.Combine(folder, "After"));
                Directory.CreateDirectory(Path.Combine(folder, "Dual"));
                Process.Start(folder);
                RefreshSavedEvidenceReview();
                UpdateSaveHint("Report Images folder opened for this active fit session.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The Report Images folder could not be opened.\n\n" + exception.Message, "Report Images Folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrepareAnalysisCaptureFolder()
        {
            SaveCurrentSession();
            Directory.CreateDirectory(GetSessionVideosFolderPath());
            Directory.CreateDirectory(GetSessionPhotosFolderPath());
            Directory.CreateDirectory(GetSessionAnalysisCapturesFolderPath());

            if (prepareCaptureFolder != null)
                prepareCaptureFolder(GetSessionAnalysisCapturesFolderPath());

            UpdateSaveHint("Analysis Captures folder prepared for this fit session.");
            RefreshAnalysisCapturesStatus();
        }

        private void CheckSavedAnalysisEvidence()
        {
            try
            {
                PrepareAnalysisCaptureFolder();
                int count = CountAnalysisCaptureEvidenceFiles();
                RefreshAnalysisCapturesStatus();
                UpdateWorkflowChecklist();

                if (count > 0)
                {
                    UpdateSaveHint(count + " saved evidence file" + (count == 1 ? "" : "s") + " found in Analysis Captures.");
                    MessageBox.Show(this,
                        count + " saved evidence file" + (count == 1 ? "" : "s") + " found in this session’s Analysis Captures folder.\n\n" +
                        "Next best step: enter the final measured values in Measurements, choose report images, then preview the report.",
                        "Saved Evidence Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    UpdateSaveHint("No saved evidence files found yet in Analysis Captures.");
                    MessageBox.Show(this,
                        "No saved evidence files were found yet.\n\n" +
                        "After measuring in Video Studio, save screenshots, exported frames, or clips into this session’s Analysis Captures folder, then check again.",
                        "No Saved Evidence Yet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Saved evidence could not be checked.\n\n" + exception.Message, "Analysis Captures", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateVideo(string path)
        {
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
                return true;
            MessageBox.Show(this, "Choose an existing video file first.", "Video required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private static Button CreateButton(string text, bool primary)
        {
            Button button = new Button();
            button.Text = text;
            CassetteMotionTheme.StyleButton(button, primary);
            return button;
        }

        private sealed class WorkflowChecklistItem
        {
            public WorkflowChecklistItem(Label statusLabel, Func<bool> isReady)
            {
                StatusLabel = statusLabel;
                IsReady = isReady;
            }

            public Label StatusLabel { get; private set; }

            public Func<bool> IsReady { get; private set; }
        }

        private sealed class FitDayFlowStep
        {
            public FitDayFlowStep(Panel card, Label numberLabel, Label titleLabel, Label detailLabel, Button actionButton, string numberText, Func<bool> isReady, Func<string> getDetail)
            {
                Card = card;
                NumberLabel = numberLabel;
                TitleLabel = titleLabel;
                DetailLabel = detailLabel;
                ActionButton = actionButton;
                NumberText = numberText;
                IsReady = isReady;
                GetDetail = getDetail;
            }

            public Panel Card { get; private set; }

            public Label NumberLabel { get; private set; }

            public Label TitleLabel { get; private set; }

            public Label DetailLabel { get; private set; }

            public Button ActionButton { get; private set; }

            public string NumberText { get; private set; }

            public Func<bool> IsReady { get; private set; }

            public Func<string> GetDetail { get; private set; }
        }
    }
}
