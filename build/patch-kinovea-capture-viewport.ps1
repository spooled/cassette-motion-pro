# Keep the live camera picture on screen.
# Upstream saves where each camera's picture was drawn (CameraSummary.DisplayRectangle) and reuses it on the next
# connection, checking only its aspect ratio. A position saved in another layout, or while the capture screen had no
# size yet, draws the picture outside the visible area, so the screen stays dark until the layout is changed.
# This refits the picture to the screen when the saved position is mostly off screen or tiny, and centres and fits it
# when the whole picture is visible but off centre or smaller than the view allows (a zoom past the view edges is
# kept), on connection and on every resize of the capture view.
# It also watches each newly connected camera: if no picture has been painted after 3 s it refreshes the view, and
# after 15 s it logs the display state as an error (it does not reconnect: that interrupts cameras that are slow to
# send their first picture). Each step is logged with the display state, so the cause can be read from the normal log.
# It also keeps the delay buffer's background thread running. When the buffer is resized (for example a screen layout
# change at start-up) upstream asks that thread to pause and waits 1.25 s; a camera that is slow to send its first
# picture makes the wait time out, the resize is skipped, and the thread pauses after the next picture and is never
# switched back on, so the live view stays dark until the next resize. The capture screen now finishes the resize and
# switches the thread back on as soon as it has paused. Fails loudly if upstream changed.
param(
    [string]$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
)

$ErrorActionPreference = "Stop"
$sm = Join-Path $RepoRoot "src\Kinovea.ScreenManager"
$viewport = Join-Path $sm "CaptureScreen\Views\ViewPort.cs"
$capture = Join-Path $sm "CaptureScreen\CaptureScreen.cs"
foreach ($path in @($viewport, $capture)) { if (!(Test-Path $path)) { throw "Upstream file not found: $path" } }

function Edit-File([string]$path, [string]$anchor, [string]$replacement) {
    $text = [System.IO.File]::ReadAllText($path)
    $first = $text.IndexOf($anchor)
    if ($first -lt 0) { throw "Anchor not found in ${path}: $anchor" }
    if ($text.IndexOf($anchor, $first + 1) -ge 0) { throw "Anchor is not unique in ${path}: $anchor" }
    $text = $text.Substring(0, $first) + $replacement + $text.Substring($first + $anchor.Length)
    [System.IO.File]::WriteAllText($path, $text, (New-Object System.Text.UTF8Encoding($true)))
}

# 1. The check, added to the viewport before OnResize.
$helper = @'
        // ---- Cassette Motion Pro: keep the picture on screen ----
        private static readonly log4net.ILog cassetteLog = log4net.LogManager.GetLogger(typeof(Viewport));

        /// <summary>
        /// Refit the picture to the view when it is drawn mostly outside the visible area or at almost no size.
        /// Returns true when it was refitted.
        /// </summary>
        public int CassettePaintedFrames;   // pictures painted since the camera connected (live view watch)

        public bool CassetteRefitIfLost()
        {
            if (referenceSize.Width <= 0 || referenceSize.Height <= 0 || this.Width < 16 || this.Height < 16)
                return false;

            // Where the picture goes when it is fitted: centred, as large as fits (or actual size if smaller).
            Rectangle fitted;
            if (referenceSize.FitsIn(this.Size))
                fitted = new Rectangle((this.Width - referenceSize.Width) / 2, (this.Height - referenceSize.Height) / 2, referenceSize.Width, referenceSize.Height);
            else
                fitted = UIHelper.RatioStretch(referenceSize, this.Size);

            // Lost: almost no size, or less than a quarter of the picture (or of the view, when zoomed in) is visible.
            Rectangle visible = Rectangle.Intersect(displayRectangle, this.ClientRectangle);
            double shown = (double)visible.Width * visible.Height;
            double drawn = (double)displayRectangle.Width * displayRectangle.Height;
            double view = (double)this.ClientRectangle.Width * this.ClientRectangle.Height;
            bool lost = displayRectangle.Width < 16 || displayRectangle.Height < 16 || shown < 0.25 * Math.Min(drawn, view);

            // Not fitted: the whole picture is visible but it is off centre or smaller than it could be (for example a
            // position saved in a narrower layout). A picture zoomed in past the view edges is the user's choice and is kept.
            bool insideView = this.ClientRectangle.Contains(displayRectangle);
            bool offFit = Math.Abs(displayRectangle.X - fitted.X) > 2 || Math.Abs(displayRectangle.Y - fitted.Y) > 2 ||
                          Math.Abs(displayRectangle.Width - fitted.Width) > 2 || Math.Abs(displayRectangle.Height - fitted.Height) > 2;
            if (!lost && !(insideView && offFit))
                return false;

            Rectangle before = displayRectangle;
            InitializeDisplayRectangle(Rectangle.Empty);
            controller.UpdateDisplayRectangle(displayRectangle);
            ForceZoomValue();
            Invalidate();
            if (lost)
                cassetteLog.WarnFormat("Live picture was drawn at {0} in a {1}x{2} view; refitted to {3}.", before, this.Width, this.Height, displayRectangle);
            else
                cassetteLog.InfoFormat("Live picture centred and fitted: {0} -> {1} in a {2}x{3} view.", before, displayRectangle, this.Width, this.Height);
            return true;
        }
        // ---- end Cassette Motion Pro ----

        protected override void OnResize(EventArgs e)
'@
Edit-File $viewport `
    'protected override void OnResize(EventArgs e)' `
    $helper.Replace("`n", "`r`n").Replace("`r`r`n", "`r`n")

# 2. Check again whenever the view changes size (for example when it gets its real size after the camera opened).
Edit-File $viewport `
    'base.OnResize(e);' `
    ('base.OnResize(e);' + "`r`n" + '            CassetteRefitIfLost();')

# 3. Check right after a camera connects with its saved position.
Edit-File $capture `
    'viewportController.InitializeDisplayRectangle(cameraSummary.DisplayRectangle, referenceSize);' `
    ('viewportController.InitializeDisplayRectangle(cameraSummary.DisplayRectangle, referenceSize);' + "`r`n" + '            if (viewportController.View != null) viewportController.View.CassetteRefitIfLost();')

# 4. Count pictures actually painted.
Edit-File $viewport `
    'DrawImage(e.Graphics);' `
    ('DrawImage(e.Graphics);' + "`r`n" + '            CassettePaintedFrames++;')

# 5. Count pictures handed to the view.
Edit-File $capture `
    'viewportController.Bitmap = displayFrame;' `
    ('viewportController.Bitmap = displayFrame;' + "`r`n" + '                cassetteDisplayedFrames++;')

# 6. Start the live view watch when a camera has connected.
Edit-File $capture `
    'cameraConnected = true;' `
    ('cameraConnected = true;' + "`r`n" + '            CassetteStartViewWatch();')

# 7. Stop it when the screen is closed.
Edit-File $capture `
    'displayTimer.Tick -= displayTimer_Tick;' `
    ('displayTimer.Tick -= displayTimer_Tick;' + "`r`n" + '            if (cassetteViewWatch != null) { cassetteViewWatch.Stop(); cassetteViewWatch.Tick -= CassetteViewWatch_Tick; }')

# 8. The watch itself, added before SlowTick.
$watch = @'
        // ---- Cassette Motion Pro: live view watch ----
        private System.Windows.Forms.Timer cassetteViewWatch;
        private readonly Stopwatch cassetteViewClock = new Stopwatch();
        private int cassetteDisplayedFrames, cassetteViewStage;
        private string cassetteWatchedCamera;
        private bool cassetteDelayerNeedsRealloc;
        private readonly Stopwatch cassetteDelayerRestartClock = Stopwatch.StartNew();

        // Runs on the UI thread from SlowTick while a camera is connected.
        // In Delay / Scheduled recording modes the delay buffer is filled by the ConsumerDelayer thread. If that thread
        // has paused (a resize asked it to and then gave up waiting, or it stopped after a push error), finish the
        // resize, or switch it back on. At most once a second.
        private void CassetteKeepDelayerRunning()
        {
            try
            {
                if (recordingMode != CaptureRecordingMode.Delay && recordingMode != CaptureRecordingMode.Scheduled) return;
                if (consumerDelayer == null || !consumerDelayer.Started || consumerDelayer.Active) return;
                if (cassetteDelayerRestartClock.ElapsedMilliseconds < 1000) return;
                cassetteDelayerRestartClock.Restart();

                if (cassetteDelayerNeedsRealloc)
                {
                    cassetteDelayerNeedsRealloc = false;
                    log.WarnFormat("Delay buffer of {0} paused after a resize that timed out. Finishing the resize.", cameraSummary.Alias);
                    AllocateDelayer();
                }

                if (!consumerDelayer.Active)
                {
                    log.WarnFormat("Delay buffer of {0} is paused while the camera is connected. Switching it back on.", cameraSummary.Alias);
                    consumerDelayer.PrepareDelay(delayer);
                    consumerDelayer.Activate();
                }
            }
            catch (Exception ex)
            {
                log.ErrorFormat("Could not restart the delay buffer: {0}", ex.Message);
            }
        }

        private void CassetteStartViewWatch()
        {
            if (cassetteViewWatch == null)
            {
                cassetteViewWatch = new System.Windows.Forms.Timer();
                cassetteViewWatch.Interval = 500;
                cassetteViewWatch.Tick += CassetteViewWatch_Tick;
            }
            string id = cameraSummary == null ? null : cameraSummary.Identifier;
            cassetteWatchedCamera = id;
            cassetteDisplayedFrames = 0;
            cassetteViewStage = 0;
            if (viewportController.View != null) viewportController.View.CassettePaintedFrames = 0;
            cassetteViewClock.Restart();
            cassetteViewWatch.Start();
        }

        private void CassetteViewWatch_Tick(object sender, EventArgs e)
        {
            try
            {
                Viewport view = viewportController.View;
                if (!cameraLoaded || view == null) { cassetteViewWatch.Stop(); return; }
                if (view.CassettePaintedFrames > 0)
                {
                    if (cassetteViewStage > 0)
                        log.WarnFormat("Live view of {0} shows the picture now (after step {1}). {2}", cameraSummary.Alias, cassetteViewStage, CassetteViewState());
                    cassetteViewWatch.Stop();
                    return;
                }

                long ms = cassetteViewClock.ElapsedMilliseconds;
                if (cassetteViewStage == 0 && ms >= 3000)
                {
                    cassetteViewStage = 1;
                    log.WarnFormat("Live view of {0} has painted no picture after 3 s. {1} Refreshing the view.", cameraSummary.Alias, CassetteViewState());
                    view.CassetteRefitIfLost();
                    if (view.Parent != null) view.Parent.PerformLayout();
                    view.Invalidate();
                    view.Update();
                }
                else if (cassetteViewStage == 1 && ms >= 15000)
                {
                    // Log only: reconnecting interrupts cameras that are slow to send their first picture.
                    cassetteViewStage = 2;
                    cassetteViewWatch.Stop();
                    log.ErrorFormat("Live view of {0} still has no picture after 15 s. {1}", cameraSummary.Alias, CassetteViewState());
                }
            }
            catch (Exception ex)
            {
                log.ErrorFormat("Live view watch failed: {0}", ex.Message);
                if (cassetteViewWatch != null) cassetteViewWatch.Stop();
            }
        }

        private string CassetteViewState()
        {
            try
            {
                Viewport view = viewportController.View;
                return string.Format("State: connected {0}, display timer {1} every {2} ms, pictures handed to the view {3}, painted {4}, delay buffer {5} slots at {6}, mode {7}, delay {8}, image {9}x{10} {11}, view {12}x{13} visible {14} handle {15}, picture at {16}, signal {17:0.0} fps.",
                    cameraConnected, displayTimer.Enabled, displayTimer.Interval, cassetteDisplayedFrames, view == null ? -1 : view.CassettePaintedFrames,
                    delayer.FullCapacity, delayer.CurrentPosition, recordingMode, delay,
                    imageDescriptor.Width, imageDescriptor.Height, imageDescriptor.Format,
                    view == null ? 0 : view.Width, view == null ? 0 : view.Height, view != null && view.Visible, view != null && view.IsHandleCreated,
                    viewportController.DisplayRectangle, pipelineManager.Frequency);
            }
            catch (Exception ex)
            {
                return "State unavailable (" + ex.Message + ").";
            }
        }
        // ---- end Cassette Motion Pro ----

        private void SlowTick()
'@
Edit-File $capture `
    'private void SlowTick()' `
    $watch.Replace("`n", "`r`n").Replace("`r`r`n", "`r`n")

# 9. Remember a resize that could not wait for the delay buffer thread.
Edit-File $capture `
    'log.ErrorFormat("Failure to deactivate consumer delayer before memory re-allocation.");' `
    ('log.ErrorFormat("Failure to deactivate consumer delayer before memory re-allocation.");' + "`r`n" + '                    cassetteDelayerNeedsRealloc = true;')

# 10. Keep the delay buffer thread running, on every display tick while connected.
Edit-File $capture `
    '// Get the displayed frame.' `
    ('CassetteKeepDelayerRunning();' + "`r`n`r`n" + '            // Get the displayed frame.')
