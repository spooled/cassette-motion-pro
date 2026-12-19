---
id: CMP-0003
title: Workspace window split by stage
status: accepted
date: 2026-12-18
---

# CMP-0003: Workspace window split by stage

## Context

`BikeFitWorkspaceForm.cs` had 11,193 lines and about 600 members. All five workspace stages (Fit Day, Client, Video, Measurements, Report) and the session save and load code were in it. Each change touched this one file. Stacked PRs conflicted in it. A review had to find the changed lines in a very large diff. No local compiler is available, and the fitting PC is the only place to check the UI.

## Decision

**Q1: What is the first step to split the window?**

- **Option A (partial class by stage):** Move members, without changes, into one `partial` file for each stage. The compiler sees the same class.
- **Option B (one UserControl for each stage):** Each stage becomes a control with its own fields and a small interface to the session. This is the final target. But the stages share many fields and controls, and a check of the UI needs the fitting PC.
- **Option C (rules first):** Move readiness and next-step rules (`Has...`, `Is...Ready`, `GetNextFitDayHint`) into a pure class with tests. Keep the window as one file.

**Selection: Option A now, then Option C, then Option B one stage at a time.** Option A cannot change behaviour, and CI can prove it. It shows which fields each stage uses, which is the information that Option B needs.

**Q2: How is the move proved safe?**

- The split script counts braces and ignores strings and comments. It cuts only between class members.
- The script puts the pieces back together in their original order and compares the result with the original class body. The two are identical.
- No field moved out of `BikeFitWorkspaceForm.cs`, except one static array that only one method reads. Thus the order of field initialization does not change.
- CI compiles the result.

## Files

- `BikeFitWorkspaceForm.cs`: fields, constructor, layout, autosave, stage bars, shared row and button helpers, status updates, folder openers.
- `BikeFitWorkspaceForm.FitDay.cs`, `.Client.cs`, `.Video.cs`, `.Measurements.cs`, `.Report.cs`: the members of each stage.
- `BikeFitWorkspaceForm.Sessions.cs`: session list, new, load and save, recovery points, timeline, and position history.

## Falsifier

Change this decision if the Visual Studio designer must open the window. A partial file with `DependentUpon` is not a designer file, but the designer was not used for this window before. Also change it if a later stage control (Option B) needs fields that more than two stages share. That shows that a shared session context must come first.
