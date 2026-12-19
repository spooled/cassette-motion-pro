/* Copyright (C) 2026 Cassette Fit Studio. GPL-2.0 */

using System;
using System.Collections.Generic;

namespace CassetteMotionPro.Workspace
{
    // The Fit Day rules: which of the seven stages are ready, and what the fitter does next.
    // It has no UI or file access, so CI tests it with build/test-fit-workflow.ps1.
    // Decision record: knowledge/architecture/ADR/CMP-0004-fit-workflow-rules.md.

    // What is true about the session now. The workspace form fills this from its boxes and folders.
    public sealed class FitWorkflowFacts
    {
        public bool HasActiveSession { get; set; }
        public bool HasGoals { get; set; }
        public bool HasBeforeVideo { get; set; }
        public bool HasAfterVideo { get; set; }
        public bool HasTrackingEvidence { get; set; }
        public bool HasMeasurements { get; set; }
        public bool HasFitterApproval { get; set; }
        public bool HasCurrentReport { get; set; }
        public bool HasFollowUpPlan { get; set; }

        // Reads several folders, so it is called only when the next step depends on it.
        public Func<bool> HasSavedEvidence { get; set; }

        // The session's AssistedWorkflowSkippedStages value.
        public string SkippedStages { get; set; }
    }

    public enum FitWorkflowStep
    {
        OpenSession,
        EnterGoals,
        RecordBefore,
        RecordAfter,
        SaveEvidence,
        TrackRider,
        Measure,
        Approve,
        GenerateReport,
        AddFollowUp,
        Complete
    }

    public sealed class FitWorkflow
    {
        // The names are saved in session files. Do not change them.
        public const string Intake = "Intake";
        public const string Record = "Record";
        public const string Track = "Track";
        public const string Measure = "Measure";
        public const string Approve = "Approve";
        public const string Report = "Report";
        public const string FollowUp = "Follow-up";
        public const string Dashboard = "Dashboard";

        private static readonly string[] Stages = new string[] { Intake, Record, Track, Measure, Approve, Report, FollowUp };

        private readonly FitWorkflowFacts facts;

        public FitWorkflow(FitWorkflowFacts facts)
        {
            if (facts == null)
                throw new ArgumentNullException("facts");
            this.facts = facts;
        }

        public int StageCount { get { return Stages.Length; } }

        // The work of the stage is done. A skipped stage is not ready.
        public bool IsReady(string stage)
        {
            switch (stage)
            {
                case Intake: return facts.HasActiveSession && facts.HasGoals;
                case Record: return facts.HasBeforeVideo && facts.HasAfterVideo;
                case Track: return facts.HasTrackingEvidence;
                case Measure: return facts.HasMeasurements;
                case Approve: return facts.HasFitterApproval;
                case Report: return facts.HasCurrentReport;
                case FollowUp: return facts.HasFollowUpPlan;
                default: throw new ArgumentException("Unknown workflow stage: " + stage, "stage");
            }
        }

        public bool IsSkipped(string stage)
        {
            return WorkflowSkips.Contains(facts.SkippedStages, stage);
        }

        // Ready, or skipped by the fitter.
        public bool IsSatisfied(string stage)
        {
            return IsReady(stage) || IsSkipped(stage);
        }

        public int SatisfiedCount
        {
            get
            {
                int count = 0;
                foreach (string stage in Stages)
                {
                    if (IsSatisfied(stage))
                        count++;
                }
                return count;
            }
        }

        // The first stage that is not satisfied, or Dashboard. Missing saved evidence does not hold a stage open.
        public string NextIncompleteStage
        {
            get
            {
                foreach (string stage in Stages)
                {
                    if (!IsSatisfied(stage))
                        return stage;
                }
                return Dashboard;
            }
        }

        public FitWorkflowStep NextStep
        {
            get
            {
                if (!facts.HasActiveSession)
                    return FitWorkflowStep.OpenSession;
                if (!IsSatisfied(Intake))
                    return FitWorkflowStep.EnterGoals;
                if (!IsSkipped(Record))
                {
                    if (!facts.HasBeforeVideo)
                        return FitWorkflowStep.RecordBefore;
                    if (!facts.HasAfterVideo)
                        return FitWorkflowStep.RecordAfter;
                    if (facts.HasSavedEvidence == null || !facts.HasSavedEvidence())
                        return FitWorkflowStep.SaveEvidence;
                }
                if (!IsSatisfied(Track))
                    return FitWorkflowStep.TrackRider;
                if (!IsSatisfied(Measure))
                    return FitWorkflowStep.Measure;
                if (!IsSatisfied(Approve))
                    return FitWorkflowStep.Approve;
                if (!IsSatisfied(Report))
                    return FitWorkflowStep.GenerateReport;
                return IsSatisfied(FollowUp) ? FitWorkflowStep.Complete : FitWorkflowStep.AddFollowUp;
            }
        }

        // One line for each stage state, for example "✓ Intake  □ Record".
        public string SnapshotText
        {
            get
            {
                List<string> items = new List<string>();
                foreach (string stage in Stages)
                    items.Add((IsSatisfied(stage) ? "✓ " : "□ ") + stage);
                return string.Join("  ", items.ToArray());
            }
        }

        // A report is current when the session was not saved after it. Generating the report saves the session, so
        // 5 seconds are allowed.
        public static bool IsReportCurrent(DateTime reportGeneratedUtc, DateTime sessionModifiedUtc)
        {
            return reportGeneratedUtc != DateTime.MinValue && sessionModifiedUtc <= reportGeneratedUtc.AddSeconds(5);
        }
    }

    // The skipped stages and their notes, in the text form that session files use: "|Track||Report|", and one
    // "Track: reason" line for each skip.
    public static class WorkflowSkips
    {
        public static bool Contains(string skippedStages, string stage)
        {
            if (string.IsNullOrWhiteSpace(stage))
                return false;
            return (skippedStages ?? string.Empty).IndexOf(Token(stage), StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static string Set(string skippedStages, string stage, bool skipped)
        {
            string values = (skippedStages ?? string.Empty).Replace(Token(stage), string.Empty);
            return skipped ? values + Token(stage) : values;
        }

        public static string AddNote(string notes, string stage, string note)
        {
            return ((notes ?? string.Empty).Trim() + Environment.NewLine + stage + ": " + note).Trim();
        }

        public static string RemoveNote(string notes, string stage)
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

        private static string Token(string stage)
        {
            return "|" + stage + "|";
        }
    }
}
