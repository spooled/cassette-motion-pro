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
    // Session lifecycle: session list, new, load and save, recovery points, timeline and position history.
    // The shared fields, constructor and layout are in BikeFitWorkspaceForm.cs.
    public partial class BikeFitWorkspaceForm
    {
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
    }
}
