---
id: CMP-0002
title: One source for the version number
status: accepted
date: 2026-12-18
---

# CMP-0002: One source for the version number

## Context

Each release changed the version in six files: `build.yml`, `kinovea.nsi`, `Kinovea.csproj`, `AssemblyInfo.cs`, `FitSessionReportGenerator.cs`, and `README.md`. Releases come as stacked PRs, so each PR in a stack conflicted with the one below it in all six files. If a file was not changed, the installer, the executable, or the report could show a different version. The release test found this only at the end of the CI run.

## Decision

**Q1: Which file is the source?**

- **Option A (CI variable):** `build.yml` keeps `VERSION`. A CI step writes it into the other files before the build. The files in the repository then show an old number.
- **Option B (assembly attribute):** `AssemblyVersion` in `AssemblyInfo.cs` is the source. The executable already gets its version from it. CI reads it. The program reads it at run time.
- **Option C (consistency check only):** Keep six copies and make the check run earlier. The conflicts stay.

**Selection: Option B.** The executable version and the source file cannot differ. Only `AssemblyInfo.cs` and the README milestone change in a release.

**Q2: How do the other users get the version?**

- CI: the first step after checkout reads `AssemblyVersion` and writes `VERSION` to `GITHUB_ENV`. The step stops the build if the value does not have the form `1.2.3.0`.
- Installer: CI already passes `/DVERSION=`. The fallback in `kinovea.nsi` is `0.0.0`.
- Report: `FitSessionReportGenerator` reads the version of its own assembly.
- `Kinovea.csproj`: `ApplicationVersion` is removed. It is a ClickOnce setting, and Cassette does not use ClickOnce.
- `test-v1-release-readiness.ps1`: it checks the three `AssemblyInfo.cs` attributes, the README milestone, and the file version of the built executable.

## Falsifier

Change this decision if the owner builds releases outside CI and needs the version in the installer script. Also change it if a test compiles the report generator with `Add-Type` and then checks the version, because that assembly has the version `0.0.0.0`.
