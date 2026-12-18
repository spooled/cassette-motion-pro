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
- G2 | Each release changes the version in six files | Stacked PRs conflict on each release. A missed file gives the wrong version in the installer or report | Next
- G3 | `BikeFitWorkspaceForm.cs` has more than 11,000 lines | Each change touches one large file. Review and merges are slow and risky | Planned
- G4 | Each PowerShell test lists its own source files and `using` lines | A new pure file needs edits in many places | Planned, with G3
- G5 | No architecture records for this repository | Decisions are only in PR text and README notes | Started (this file, CMP-0001)

## Cycle 1: measurement model (G1)

See `knowledge/architecture/ADR/CMP-0001-bike-measurement-model.md`.

- New: `src/Kinovea/Workspace/BikeMeasurementModel.cs`, `build/test-bike-measurement.ps1`.
- Changed: `BikeMetricGuidedCaptureForm.cs` uses the model. The CI workflow runs the new test.
- Check on the fitting PC: open guided capture with the same photo before and after the change. The values must be the same, except for the behaviour changes in CMP-0001.

## Cycle 2 proposal: one version source (G2)

- Keep the version in one place (`build.yml` `VERSION`, or a `VERSION` file).
- CI writes it into `AssemblyInfo.cs`, the installer script, and the report generator before the build.
- The report generator reads the assembly version instead of a constant.
- Falsifier: the owner needs the version in the source files for builds made outside CI.

## Cycle 3 proposal: split the workspace form (G3)

- Move each workspace page (Fit Day, Client, Video, Measurements, Report) into its own `UserControl` or partial class file. Do one page per PR.
- Move logic that does not use UI types into pure classes with `Add-Type` tests, as in cycle 1.
- Falsifier: designer files or upstream patch anchors depend on the single-file layout.
