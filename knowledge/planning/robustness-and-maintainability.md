---
title: Robustness and maintainability plan
status: active
date: 2026-12-18
---

# Robustness and maintainability plan

## Intent

Cassette Motion Pro is bike-fit software for one fitting PC. It must measure the bike and the rider accurately from a normal camera. It must keep each client session safe. It makes client reports and mechanic spec sheets. It is a fork of Kinovea. Changes to upstream Kinovea files must stay small and must use the patch scripts in `build/`.

## Gaps

Format: ID | gap | effect | status.

- G1 | The measurement calculation was in the guided capture form, with no tests | Each release in 1.41.x repaired a measurement bug | Done in cycle 1 (CMP-0001)
- G2 | Each release changes the version in six files | Stacked PRs conflict on each release. A missed file gives the wrong version in the installer or report | Done in cycle 2 (CMP-0002)
- G3 | `BikeFitWorkspaceForm.cs` has more than 11,000 lines | Each change touches one large file. Review and merges are slow and risky | Step 1 done in cycle 3 (CMP-0003)
- G4 | Each PowerShell test lists its own source files and `using` lines | A new pure file needs edits in many places | Planned, with G3
- G5 | No architecture records for this repository | Decisions are only in PR text and README notes | Started (this file, CMP-0001)

## Cycle 1: measurement model (G1)

See `knowledge/architecture/ADR/CMP-0001-bike-measurement-model.md`.

- New: `src/Kinovea/Workspace/BikeMeasurementModel.cs`, `build/test-bike-measurement.ps1`.
- Changed: `BikeMetricGuidedCaptureForm.cs` uses the model. The CI workflow runs the new test.
- Check on the fitting PC: open guided capture with the same photo before and after the change. The values must be the same, except for the behaviour changes in CMP-0001.

## Cycle 2: one version source (G2)

See `knowledge/architecture/ADR/CMP-0002-single-version-source.md`.

- `AssemblyVersion` in `AssemblyInfo.cs` is the only version in code. CI, the installer, and the report read it.
- A release changes `AssemblyInfo.cs` and the README milestone.

## Cycle 3: split the workspace form (G3)

See `knowledge/architecture/ADR/CMP-0003-workspace-form-split.md`.

- Step 1 (done): one `partial` file for each stage. The code did not change.
- Step 2 (done in cycle 4, CMP-0004): the readiness and next-step rules are in `FitWorkflow.cs`, with tests.
- Step 3: move one stage at a time into a `UserControl`. Start with the stage that uses the fewest shared fields.
