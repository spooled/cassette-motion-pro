$ErrorActionPreference = 'Stop'

# Tests the Fit Day rules (FitWorkflow.cs): stage readiness, skipped stages, the next step, and report currency.

# Show the real failure in the GitHub run summary, not only a bare exit code.
trap {
    $detail = $_.Exception.Message
    if ($_.Exception.InnerException) { $detail += ' || INNER: ' + $_.Exception.InnerException.Message }
    Write-Host ('::error::' + ($detail -replace '\r?\n', ' | '))
    exit 1
}

$source = Get-Content 'src/Kinovea/Workspace/FitWorkflow.cs' -Raw
$source += @'

namespace CassetteMotionPro.Workspace
{
    public static class FitWorkflowProbe
    {
        static readonly List<string> failures = new List<string>();
        static readonly string[] Stages = { "Intake", "Record", "Track", "Measure", "Approve", "Report", "Follow-up" };

        static void Equal(string label, object actual, object expected)
        {
            if (!Equals(actual, expected) && failures.Count < 20)
                failures.Add(label + ": expected '" + expected + "', got '" + actual + "'");
        }

        static FitWorkflowFacts Facts(int bits, int skips)
        {
            string skipped = "";
            for (int i = 0; i < Stages.Length; i++)
                if ((skips & (1 << i)) != 0)
                    skipped += "|" + Stages[i] + "|";
            return new FitWorkflowFacts
            {
                HasActiveSession = (bits & 1) != 0,
                HasGoals = (bits & 2) != 0,
                HasBeforeVideo = (bits & 4) != 0,
                HasAfterVideo = (bits & 8) != 0,
                HasSavedEvidence = delegate { return (bits & 16) != 0; },
                HasTrackingEvidence = (bits & 32) != 0,
                HasMeasurements = (bits & 64) != 0,
                HasFitterApproval = (bits & 128) != 0,
                HasCurrentReport = (bits & 256) != 0,
                HasFollowUpPlan = (bits & 512) != 0,
                SkippedStages = skipped
            };
        }

        // The rules as the workspace form had them in 1.42.4. Change these only to change the Fit Day order on purpose.
        static FitWorkflowStep ExpectedStep(FitWorkflowFacts f, int skips)
        {
            if (!f.HasActiveSession) return FitWorkflowStep.OpenSession;
            if (!f.HasGoals && (skips & 1) == 0) return FitWorkflowStep.EnterGoals;
            if (!f.HasBeforeVideo && (skips & 2) == 0) return FitWorkflowStep.RecordBefore;
            if (!f.HasAfterVideo && (skips & 2) == 0) return FitWorkflowStep.RecordAfter;
            if (!f.HasSavedEvidence() && (skips & 2) == 0) return FitWorkflowStep.SaveEvidence;
            if (!f.HasTrackingEvidence && (skips & 4) == 0) return FitWorkflowStep.TrackRider;
            if (!f.HasMeasurements && (skips & 8) == 0) return FitWorkflowStep.Measure;
            if (!f.HasFitterApproval && (skips & 16) == 0) return FitWorkflowStep.Approve;
            if (!f.HasCurrentReport && (skips & 32) == 0) return FitWorkflowStep.GenerateReport;
            if (!f.HasFollowUpPlan && (skips & 64) == 0) return FitWorkflowStep.AddFollowUp;
            return FitWorkflowStep.Complete;
        }

        static void EveryCombination()
        {
            for (int bits = 0; bits < 1024; bits++)
            for (int skips = 0; skips < 128; skips++)
            {
                FitWorkflowFacts f = Facts(bits, skips);
                FitWorkflow workflow = new FitWorkflow(f);
                string label = "facts " + bits + " skips " + skips;
                bool[] ready = { f.HasActiveSession && f.HasGoals, f.HasBeforeVideo && f.HasAfterVideo, f.HasTrackingEvidence,
                    f.HasMeasurements, f.HasFitterApproval, f.HasCurrentReport, f.HasFollowUpPlan };
                int count = 0;
                string next = "Dashboard";
                for (int i = Stages.Length - 1; i >= 0; i--)
                {
                    if (ready[i] || (skips & (1 << i)) != 0) count++;
                    else next = Stages[i];
                }
                Equal(label + " step", workflow.NextStep, ExpectedStep(f, skips));
                Equal(label + " count", workflow.SatisfiedCount, count);
                Equal(label + " stage", workflow.NextIncompleteStage, next);
            }
        }

        static void Cases()
        {
            FitWorkflow workflow = new FitWorkflow(Facts(1 + 2 + 4 + 8, 4));
            Equal("stage count", workflow.StageCount, 7);
            Equal("skipped stage is not ready", workflow.IsReady("Track"), false);
            Equal("skipped stage is satisfied", workflow.IsSatisfied("Track"), true);
            Equal("snapshot", workflow.SnapshotText, "\u2713 Intake  \u2713 Record  \u2713 Track  \u25A1 Measure  \u25A1 Approve  \u25A1 Report  \u25A1 Follow-up");

            // The evidence check reads folders: it must not run before both videos are there, or for the counts.
            int scans = 0;
            FitWorkflowFacts facts = Facts(1 + 2 + 4, 0);
            facts.HasSavedEvidence = delegate { scans++; return true; };
            workflow = new FitWorkflow(facts);
            Equal("no After video", workflow.NextStep, FitWorkflowStep.RecordAfter);
            Equal("counted", workflow.SatisfiedCount, 1);
            Equal("evidence scans", scans, 0);

            DateTime report = new DateTime(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);
            Equal("report never generated", FitWorkflow.IsReportCurrent(DateTime.MinValue, DateTime.MinValue), false);
            Equal("report saved with the session", FitWorkflow.IsReportCurrent(report, report.AddSeconds(5)), true);
            Equal("session saved after the report", FitWorkflow.IsReportCurrent(report, report.AddSeconds(6)), false);
        }

        static void Skips()
        {
            string skips = WorkflowSkips.Set(null, "Track", true);
            Equal("skip saved form", skips, "|Track|");
            skips = WorkflowSkips.Set(skips, "Report", true);
            Equal("two skips saved form", skips, "|Track||Report|");
            Equal("skip twice", WorkflowSkips.Set(skips, "Report", true), skips);
            Equal("restore", WorkflowSkips.Set(skips, "Track", false), "|Report|");
            Equal("contains ignores case", WorkflowSkips.Contains(skips, "track"), true);
            Equal("does not contain", WorkflowSkips.Contains(skips, "Record"), false);
            Equal("contains in null", WorkflowSkips.Contains(null, "Record"), false);

            string notes = WorkflowSkips.AddNote(null, "Track", "no camera");
            Equal("first note", notes, "Track: no camera");
            notes = WorkflowSkips.AddNote(notes, "Report", "by post");
            Equal("two notes", notes, "Track: no camera" + Environment.NewLine + "Report: by post");
            Equal("remove note", WorkflowSkips.RemoveNote(notes, "Track"), "Report: by post");
            Equal("remove from null", WorkflowSkips.RemoveNote(null, "Track"), "");
        }

        public static string Run()
        {
            EveryCombination();
            Cases();
            Skips();
            return string.Join("\n", failures.ToArray());
        }
    }
}
'@
Add-Type -TypeDefinition $source -Language CSharp

$failures = [CassetteMotionPro.Workspace.FitWorkflowProbe]::Run()
if ($failures) {
  throw ("Fit Day workflow checks failed:`n" + $failures)
}
Write-Host 'Fit Day workflow checks passed.'
