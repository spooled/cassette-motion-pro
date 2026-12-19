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
    public partial class BikeFitWorkspaceForm : Form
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
