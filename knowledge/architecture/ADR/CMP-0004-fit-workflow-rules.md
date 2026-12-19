---
id: CMP-0004
title: Fit Day workflow rules outside the workspace window
status: accepted
date: 2026-12-19
---

# CMP-0004: Fit Day workflow rules outside the workspace window

## Context

The Fit Day screen shows which of seven stages are ready and what the fitter does next. The workspace window had four copies of the stage count. It had two copies of the next-step order: one for the hint text and one for the button. No test covered them. A change to one copy could make the hint and the button disagree.

## Decision

**Q1: What is the boundary?**

- **Option A (rule table):** Each stage is a row with a rule and its texts. A generic engine reads the table. The saved-evidence rule does not fit a row.
- **Option B (facts in, answers out):** The window collects facts. A pure class gives the readiness and the next step.
- **Option C (observable session state):** A session object sends events when a fact changes. This needs changes in all stages.

**Selection: Option B.** `FitWorkflow` receives `FitWorkflowFacts`. The window keeps file checks, texts, colours, and actions.

**Q2: How does the model get the saved-evidence fact?**

It is a function, because it reads folders. The model calls it only when the two videos are available and the answer changes the next step.

**Q3: Who owns the skipped stages?**

`WorkflowSkips` owns the text form that session files use. The stage names and the `|Track|` form do not change, so old sessions load as before.

## Tests

`build/test-fit-workflow.ps1` compares all 131,072 combinations of facts and skips with the order from release 1.42.4.

## Known problem, not changed

A report is current only if the session was not saved more than 5 seconds after it. The window also saves the session when the fitter opens the next step. Thus a report can become old although its content did not change. `FitWorkflow.IsReportCurrent` now holds this rule. A comparison of the report content is a possible repair.

## Falsifier

Change this decision if a stage needs a fact that the window cannot collect before the rules run.
