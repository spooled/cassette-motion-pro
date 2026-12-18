---
id: CMP-0001
title: Bike measurement model outside the capture form
status: accepted
date: 2026-12-18
---

# CMP-0001: Bike measurement model outside the capture form

## Context

Guided capture changes clicks on a photo into bike measurements in millimetres. These measurements are the primary output of Cassette Motion Pro. Before this decision, the calculation was in `BikeMetricGuidedCaptureForm.cs` (about 3,500 lines of WinForms code). The form state was the input: checkboxes, number boxes, and point lists.

Only the low-level geometry (`BikeFitGeometry.cs`) had tests. The scale selection, the forward direction, the near-camera correction, and the measurement definitions had no tests. Releases 1.41.1, 1.41.2, 1.41.3 and 1.42.0 all changed this code. Release 1.41.3 repaired a sign error: a bike that faced left gave a negative Handlebar X.

There is no local C# compiler. CI compiles the code and runs PowerShell tests that compile selected `.cs` files with `Add-Type`. A file must not use UI types if a test is to compile it.

## Decisions

### Q1: Where is the boundary of the measurement core?

- **Option A (function library):** Add more static helpers to `BikeFitGeometry`. The form still sets the order of the steps and selects the scale. The interface stays wide and the rules stay in the form.
- **Option B (deep frame and calculator):** A `BikeMeasurementFrame` object holds the calibration. It gives (forward, up) millimetres for two picture points. `BikeMetrics.Calculate(frame, landmarks, options)` gives all measurements. The form only collects inputs and formats text.
- **Option C (capture state machine):** Move all click modes, undo, and calibration steps into a model with events. This removes the most code from the form. But it changes the UI behaviour. A check of it needs a compiler and the fitting PC.

**Selection: Option B.** It moves the calculation that changes most often behind a small interface. It does not change the UI flow. Option C stays possible later, because the state machine can use the same frame.

### Q2: Who selects the scale method?

The frame selects it. The order is: wheelbase scale (when the calibration has axle points and a known wheelbase), then the wheel perspective model, then the plain picture scale. The perspective model is fitted at wheel height. It makes heights at the bars too small. Thus it is only a fallback for points above the wheels. Points at wheel height (crank, axles) use the perspective model first. The form does not branch on the method. It uses `BikeMetrics.Method` only to show which method it used.

### Q3: Who owns the forward direction?

The frame owns it. Invariant: forward always points from the rear axle to the front axle. The frame finds the direction from the calibration axles. If the calibration has no axles, it uses the landmark axles. If neither is available, forward is +X in the picture. The old code had a mirror flag that depended on how the fitter set the level line. The frame does not use the click order of the level line.

### Q4: Where are the near-camera correction and the tape corrections?

They are in the model.

- `NearCameraCorrection` moves the grip and bar back to the plane of the bike. The frame then measures them.
- `BikeMetricOptions` contains the tape lengths.
- `TapeVerticalCheck` calculates the vertical correction from a tape saddle height. It also holds the limits (0.75 to 1.35) and agreement levels (1.5% and 3%).

### Q5: How is the model tested?

`build/test-bike-measurement.ps1` compiles `BikeFitGeometry.cs` and `BikeMeasurementModel.cs` and puts a bike with known dimensions into synthetic photos. The test cases are:

- The bike faces right and left.
- The camera has a roll, and the level line is reversed.
- Each scale method: wheelbase, perspective, and picture scale.
- The rear and front bar edges.
- A grip near the camera, tape lengths, and a squeezed vertical scale. CI runs it after the solution build.

## Depth audit

- **Interface:** two calls (`BikeMeasurementFrame.Create`, `BikeMetrics.Calculate`) and one check (`TapeVerticalCheck.Run`). The inputs are plain data.
- **Hidden inside:** method order, levelling, forward sign, wheelbase scale, perspective conversion, the near-camera factor, bar edge offsets, and Retül definitions.
- **Three uses without contract changes:** guided capture on a still photo. Measurement on a video frame (a future feature that uses the same landmarks). A batch check of old captures against new definitions.
- **Information hiding:** the form no longer knows how a scale is chosen or which way the bike faces.

## Behaviour changes

- In the known-reference method with advanced landmarks, the landmark axles now set the forward direction. Before, a bike that faced left gave negative Handlebar X and setback.
- When the tape vertical check rejects a correction as too large, the tape summary no longer says "rescaled to the tape".
- If the photo has no calibration, the form says so. Before, it showed zeros.

## Falsifier

Change this decision if a measurement needs a value that only the form has and cannot pass as plain data. An example is a value that is read again from the picture during the calculation. Also change it if the CI `Add-Type` tests stop catching regressions that the fitting PC finds.
