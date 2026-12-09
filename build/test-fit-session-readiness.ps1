$ErrorActionPreference = 'Stop'

# Show the real failure in the GitHub run summary, not only a bare exit code.
trap {
    $detail = $_.Exception.Message
    if ($_.Exception.InnerException) { $detail += ' || INNER: ' + $_.Exception.InnerException.Message }
    Write-Host ('::error::' + ($detail -replace '\r?\n', ' | '))
    exit 1
}

$sources = @(
  'src/Kinovea/Clients/ClientRecord.cs',
  'src/Kinovea/Workspace/FitFollowUpEntry.cs',
  'src/Kinovea/Workspace/FitSessionRecord.cs',
  'src/Kinovea/Workspace/FitSessionRepository.cs',
  'src/Kinovea/Workspace/SessionPathRebaser.cs',
  'src/Kinovea/Workspace/MeasurementNumber.cs',
  'src/Kinovea/Workspace/BikeFitGeometry.cs',
  'src/Kinovea/Workspace/BikeSizing.cs',
  'src/Kinovea/Workspace/FrameFinder.cs',
  'src/Kinovea/Workspace/FitSessionRecoveryStore.cs'
)
$usings = "using System;`nusing System.IO;`nusing System.Collections.Generic;`nusing System.Linq;`nusing System.Reflection;`nusing System.Globalization;`nusing System.Text.RegularExpressions;`nusing System.Xml.Serialization;`nusing CassetteMotionPro.Clients;`n"
$source = $usings + (($sources | ForEach-Object { (Get-Content $_ -Raw) -replace '(?m)^using [^;]+;\r?\n', '' }) -join "`n")
$source += @'

public static class FitSessionRecoveryProbe
{
    public static void Run(string sessionsRoot, CassetteMotionPro.Workspace.FitSessionRecord session)
    {
        var recovery = new CassetteMotionPro.Workspace.FitSessionRecoveryStore(sessionsRoot);
        recovery.Save(session, "Report");
        recovery.Save(session, "Measure");
        string autosave = Path.Combine(sessionsRoot, ".fit-day-recovery", "autosave.xml");
        File.WriteAllText(autosave, "<broken");
        CassetteMotionPro.Workspace.FitSessionRecord draft;
        string section;
        DateTime savedUtc;
        if (!recovery.TryLoad(out draft, out section, out savedUtc) || draft.Id != session.Id)
            throw new InvalidOperationException("Autosave backup recovery failed.");
        if (section != string.Empty)
            throw new InvalidOperationException("A backup draft inherited the newer workspace section.");
        recovery.Clear();
        if (File.Exists(autosave) || File.Exists(autosave + ".bak"))
            throw new InvalidOperationException("Recovery cleanup failed.");
    }
}
'@
Add-Type -TypeDefinition $source -Language CSharp

$root = Join-Path ([System.IO.Path]::GetTempPath()) ('cassette-readiness-' + [guid]::NewGuid().ToString('N'))
try {
  $clientFolder = Join-Path $root 'Legacy Client'
  [System.IO.Directory]::CreateDirectory($clientFolder) | Out-Null
  $client = [CassetteMotionPro.Clients.ClientRecord]::new()
  $client.FolderPath = $clientFolder
  $repository = [CassetteMotionPro.Workspace.FitSessionRepository]::new($client)

  # A minimal old manifest must still deserialize with the current model.
  $legacyFolder = Join-Path $repository.RootPath 'legacy-session'
  [System.IO.Directory]::CreateDirectory($legacyFolder) | Out-Null
  $legacyId = [guid]::NewGuid()
  $legacyXml = '<FitSessionRecord><Id>' + $legacyId + '</Id><Title>Legacy fit</Title><SessionDate>2026-01-01T00:00:00</SessionDate><Status>Assessment</Status></FitSessionRecord>'
  [System.IO.File]::WriteAllText((Join-Path $legacyFolder 'session.xml'), $legacyXml)
  $loaded = @($repository.LoadAll() | Where-Object { $_.Id -eq $legacyId })
  if ($loaded.Count -ne 1 -or $loaded[0].Title -ne 'Legacy fit') { throw 'Legacy session migration check failed.' }

  $session = [CassetteMotionPro.Workspace.FitSessionRecord]::new()
  $session.Title = 'Current fit'
  $session.Goals = 'Comfort and stability'
  $repository.Save($session) | Out-Null
  $session.Goals = 'Updated goal'
  $repository.Save($session) | Out-Null
  $manifest = Join-Path $session.FolderPath 'session.xml'
  if (!(Test-Path ($manifest + '.bak'))) { throw 'Session backup was not created.' }
  [System.IO.File]::WriteAllText($manifest, '<broken')
  $restored = @($repository.LoadAll() | Where-Object { $_.Id -eq $session.Id })
  if ($restored.Count -ne 1 -or $restored[0].Goals -ne 'Comfort and stability') { throw 'Session backup recovery failed.' }

  # Storage folder must not move when the session date is edited after the first save.
  $keyBefore = $session.StorageFolderName
  if ([string]::IsNullOrWhiteSpace($session.StorageKey) -or $session.StorageKey -ne $keyBefore) { throw 'Storage key was not assigned on first save.' }
  $session.SessionDate = $session.SessionDate.AddDays(-9)
  if ($session.StorageFolderName -ne $keyBefore) { throw 'Editing the session date moved the storage folder.' }
  $repository.Save($session) | Out-Null
  $reloaded = @($repository.LoadAll() | Where-Object { $_.Id -eq $session.Id })
  if ($reloaded.Count -ne 1 -or $reloaded[0].StorageKey -ne $keyBefore) { throw 'Storage key did not survive a save/load round trip.' }
  if ((Split-Path $reloaded[0].FolderPath -Leaf) -ne $keyBefore) { throw 'Session folder does not match its storage key.' }

  # A draft that has never been saved must get a stable, non-pending folder name.
  $draft = [CassetteMotionPro.Workspace.FitSessionRecord]::new()
  $draft.SessionDate = [datetime]::Today
  $draft.EnsureStorageKey() | Out-Null
  $draftKey = $draft.StorageFolderName
  if ($draftKey -like '*pending*') { throw 'Draft session was given a pending storage folder.' }
  $draft.SessionDate = [datetime]::Today.AddDays(3)
  $repository.Save($draft) | Out-Null
  if ($draft.StorageFolderName -ne $draftKey -or (Split-Path $draft.FolderPath -Leaf) -ne $draftKey) { throw 'Saving a draft changed its storage folder.' }

  # Older manifests without a key keep the folder name the app already used for them.
  $legacyLoaded = @($repository.LoadAll() | Where-Object { $_.Id -eq $legacyId })
  $expectedLegacy = '2026-01-01_' + $legacyId.ToString('N').Substring(0, 8)
  if ($legacyLoaded[0].StorageKey -ne $expectedLegacy) { throw 'Legacy session did not keep its existing storage folder name.' }

  # A hostile or damaged key must never escape the session folder.
  foreach ($bad in @('..', '..\..\Windows', 'C:\temp', 'a/b', '')) {
    if ([CassetteMotionPro.Workspace.FitSessionRecord]::IsSafeStorageKey($bad)) { throw ('Unsafe storage key accepted: ' + $bad) }
  }

  # FindById returns the saved session, and nothing for an unknown id.
  if ($null -eq $repository.FindById($draft.Id)) { throw 'FindById did not return a saved session.' }
  if ($null -ne $repository.FindById([guid]::NewGuid())) { throw 'FindById returned a session for an unknown id.' }

  # A follow-up saved elsewhere (Client Manager) must survive a later save of a stale in-memory copy.
  $stale = $repository.FindById($draft.Id)
  $fresh = $repository.FindById($draft.Id)
  $entry = [CassetteMotionPro.Workspace.FitFollowUpEntry]::new()
  $entry.Id = [guid]::NewGuid()
  $entry.RiderFeedback = 'Saved from Client Manager'
  $fresh.FollowUps = [System.Collections.Generic.List[CassetteMotionPro.Workspace.FitFollowUpEntry]]::new()
  $fresh.FollowUps.Add($entry)
  $repository.Save($fresh) | Out-Null
  $stale.Notes = 'Edited in Fit Day after the follow-up was saved'
  $repository.Save($stale) | Out-Null
  $merged = $repository.FindById($draft.Id)
  if ($null -eq $merged.FollowUps -or @($merged.FollowUps | Where-Object { $_.Id -eq $entry.Id }).Count -ne 1) { throw 'A follow-up saved elsewhere was lost by a later save.' }
  if ($merged.Notes -ne 'Edited in Fit Day after the follow-up was saved') { throw 'Follow-up merge discarded the newer in-memory edit.' }
  $repository.Save($merged) | Out-Null
  if (@($repository.FindById($draft.Id).FollowUps).Count -ne 1) { throw 'Saving twice duplicated a follow-up.' }

  # Restored or imported sessions must point inside the client's new folder, and only there.
  $rebaser = [CassetteMotionPro.Workspace.SessionPathRebaser]
  $moved = $rebaser::RebasePath('C:\Users\Old\AppData\Roaming\Kinovea\Clients\Smith_Jo_ab12\Videos\Before\a.mp4', 'Smith_Jo_ab12', 'D:\New\Clients\Smith_Jo_ab12_2')
  if ($moved -ne 'D:\New\Clients\Smith_Jo_ab12_2\Videos\Before\a.mp4') { throw ('Path was not rebased: ' + $moved) }
  if ($rebaser::RebasePath('E:\Other\movie.mp4', 'Smith_Jo_ab12', 'D:\New') -ne 'E:\Other\movie.mp4') { throw 'A path outside the client folder was changed.' }
  if ($rebaser::RebasePath('Videos\Before\a.mp4', 'Smith_Jo_ab12', 'D:\New') -ne 'Videos\Before\a.mp4') { throw 'A relative path was changed.' }
  if ($rebaser::RebasePath('C:\x\Smith_Jo_ab12\Other\a.txt', 'Smith_Jo_ab12', 'D:\New') -ne 'C:\x\Smith_Jo_ab12\Other\a.txt') { throw 'A path without a known client subfolder was changed.' }
  if ($rebaser::RebasePath($moved, 'Smith_Jo_ab12_2', 'D:\New\Clients\Smith_Jo_ab12_2') -ne $moved) { throw 'Rebasing is not stable when repeated.' }
  if (-not [string]::IsNullOrEmpty($rebaser::RebasePath($null, 'a', 'b'))) { throw 'An empty path was not left alone.' }

  $rebaseClientFolder = Join-Path $root 'Rebase Client'
  [System.IO.Directory]::CreateDirectory($rebaseClientFolder) | Out-Null
  $rebaseClient = [CassetteMotionPro.Clients.ClientRecord]::new()
  $rebaseClient.FolderPath = $rebaseClientFolder
  $rebaseRepository = [CassetteMotionPro.Workspace.FitSessionRepository]::new($rebaseClient)
  $rebaseSession = [CassetteMotionPro.Workspace.FitSessionRecord]::new()
  $rebaseSession.Title = 'Moved from another PC'
  $rebaseSession.BeforeVideoPath = 'C:\Old\Clients\Rebase Client\Videos\Before\a.mp4'
  $rebaseSession.AfterReportImagePath = 'F:\Elsewhere\after.png'
  $rebasePosition = [CassetteMotionPro.Workspace.FitPositionRecord]::new()
  $rebasePosition.ImagePath = 'C:\Old\Clients\Rebase Client\Photos\pos.png'
  $rebaseSession.FitPositions = [System.Collections.Generic.List[CassetteMotionPro.Workspace.FitPositionRecord]]::new()
  $rebaseSession.FitPositions.Add($rebasePosition)
  $rebaseRepository.Save($rebaseSession) | Out-Null
  if ($rebaser::RebaseClientSessions($rebaseClient, 'Rebase Client') -ne 1) { throw 'Expected exactly one session to be rebased.' }
  $rebased = $rebaseRepository.FindById($rebaseSession.Id)
  if ($rebased.BeforeVideoPath -ne (Join-Path $rebaseClientFolder 'Videos\Before\a.mp4')) { throw ('Session video path was not rebased: ' + $rebased.BeforeVideoPath) }
  if ($rebased.AfterReportImagePath -ne 'F:\Elsewhere\after.png') { throw 'A session path outside the client folder was changed.' }
  if ($rebased.FitPositions[0].ImagePath -ne (Join-Path $rebaseClientFolder 'Photos\pos.png')) { throw 'A saved position image path was not rebased.' }
  if ($rebaser::RebaseClientSessions($rebaseClient, 'Rebase Client') -ne 0) { throw 'Rebasing saved sessions a second time changed them again.' }

  # Typed measurements: decimal commas, thousands separators, signs and units must not be misread.
  $minus = [string][char]0x2212
  $numberCases = @(
    @('742 mm', 742.0, 'mm'), @('-35 mm', -35.0, 'mm'), @('+5', 5.0, ''), @('12,5 mm', 12.5, 'mm'),
    @('1,025 mm', 1025.0, 'mm'), @('1.025,5 mm', 1025.5, 'mm'), @('1,234.5', 1234.5, ''), @('0,125', 0.125, ''),
    @(($minus + '35'), -35.0, ''), @('12.5mm', 12.5, 'mm'), @(('35' + [string][char]0x00B0), 35.0, [string][char]0x00B0),
    @('.5', 0.5, ''), @('1,25', 1.25, ''), @('1,234,567', 1234567.0, '')
  )
  foreach ($case in $numberCases) {
    $parsedNumber = 0.0
    $parsedUnit = ''
    $ok = [CassetteMotionPro.Workspace.MeasurementNumber]::TryParse([string]$case[0], [ref]$parsedNumber, [ref]$parsedUnit)
    if (-not $ok -or [math]::Abs($parsedNumber - [double]$case[1]) -gt 0.0000001 -or $parsedUnit -ne $case[2]) {
      throw ("Measurement '" + $case[0] + "' parsed as " + $parsedNumber + " '" + $parsedUnit + "' (ok=" + $ok + "), expected " + $case[1] + " '" + $case[2] + "'.")
    }
  }
  foreach ($bad in @('5,5,5', '12.5.3', 'abc', '', '   ', '1,2,3 mm', '--5')) {
    $junk = 0.0
    if ([CassetteMotionPro.Workspace.MeasurementNumber]::TryParse($bad, [ref]$junk)) { throw ("Ambiguous or invalid measurement was accepted: '" + $bad + "'.") }
  }

  # Guided-capture geometry: level line, facing direction, and the calibration error estimate.
  $geometry = [CassetteMotionPro.Workspace.BikeFitGeometry]
  $rx = 0.0; $ry = 0.0
  # A point above a horizontal reference stays above it whichever end of the line was clicked first.
  $geometry::CorrectForLevel(50.0, -30.0, 0.0, 0.0, 100.0, 0.0, $false, [ref]$rx, [ref]$ry)
  if ([math]::Abs($rx - 50.0) -gt 0.0001 -or [math]::Abs($ry + 30.0) -gt 0.0001) { throw ("Level correction moved a point: " + $rx + ',' + $ry) }
  $geometry::CorrectForLevel(50.0, -30.0, 100.0, 0.0, 0.0, 0.0, $false, [ref]$rx, [ref]$ry)
  if ([math]::Abs($rx + 50.0) -gt 0.0001 -or [math]::Abs($ry + 30.0) -gt 0.0001) { throw ("Right-to-left level clicks turned the picture upside down: " + $rx + ',' + $ry) }
  # A tilted reference line becomes horizontal in either click order.
  foreach ($order in @(@(0.0, 0.0, 100.0, 10.0), @(100.0, 10.0, 0.0, 0.0))) {
    $geometry::CorrectForLevel($order[2], $order[3], $order[0], $order[1], $order[2], $order[3], $false, [ref]$rx, [ref]$ry)
    if ([math]::Abs($ry) -gt 0.0001) { throw 'The level reference did not become horizontal.' }
  }
  # A bike facing left is mirrored so forward is +X (rear axle on the right, front axle on the left).
  $geometry::CorrectForLevel(150.0, -40.0, 200.0, 0.0, 0.0, 0.0, $true, [ref]$rx, [ref]$ry)
  if ([math]::Abs($rx - 50.0) -gt 0.0001 -or [math]::Abs($ry + 40.0) -gt 0.0001) { throw ("Left-facing bike was not mirrored: " + $rx + ',' + $ry) }

  # The calibration residual is measured on the four points the fit never saw (4 of 8, not 8 of 8).
  $ideal = [double[]]@(0,0, 0,-350, -350,0, 350,0, 1000,0, 1000,-350, 650,0, 1350,0)
  $image = New-Object 'double[]' 16
  for ($i = 0; $i -lt 16; $i += 2) { $image[$i] = 0.5 * $ideal[$i] + 300; $image[$i + 1] = 0.5 * $ideal[$i + 1] + 400 }
  $transform = New-Object 'double[]' 8
  $residual = 0.0
  if (-not $geometry::TryBuildPerspectiveTransform($image, $ideal, [ref]$transform, [ref]$residual)) { throw 'A clean wheel calibration did not build.' }
  if ($residual -gt 0.001) { throw ('A perfect calibration reported a residual of ' + $residual) }
  $image[4] += 4.0   # move a non-anchor point 4 px = 8 mm
  if (-not $geometry::TryBuildPerspectiveTransform($image, $ideal, [ref]$transform, [ref]$residual)) { throw 'A slightly off wheel calibration did not build.' }
  if ([math]::Abs($residual - 4.0) -gt 0.001) { throw ('Residual should be 4.0 mm (8 mm error over 4 checked points) but was ' + $residual) }
  # A point the transform cannot convert is reported, never returned as raw pixels.
  $horizon = [double[]]@(1,0,0, 0,1,0, 1,0)
  $px = 0.0; $py = 0.0
  if ($geometry::TryApplyPerspectiveTransform($horizon, -1.0, 5.0, [ref]$px, [ref]$py)) { throw 'A point on the transform horizon was converted.' }
  if (-not $geometry::TryApplyPerspectiveTransform($horizon, 3.0, 5.0, [ref]$px, [ref]$py)) { throw 'A normal point could not be converted.' }

  # Chainring centre from three edge clicks (bottom bracket helper).
  $ccx = 0.0; $ccy = 0.0; $cr = 0.0
  $pts = @(@(1100.0, 850.0), @(1045.0, 795.0), @(990.0, 850.0))   # centre (1045,850) radius 55
  if (-not $geometry::TryCircleThroughPoints($pts[0][0], $pts[0][1], $pts[1][0], $pts[1][1], $pts[2][0], $pts[2][1], [ref]$ccx, [ref]$ccy, [ref]$cr)) { throw 'A clean chainring circle did not fit.' }
  if ([math]::Abs($ccx - 1045.0) -gt 0.001 -or [math]::Abs($ccy - 850.0) -gt 0.001 -or [math]::Abs($cr - 55.0) -gt 0.001) { throw ('Chainring centre was ' + $ccx + ',' + $ccy + ' r' + $cr) }
  if ($geometry::TryCircleThroughPoints(0.0, 0.0, 10.0, 0.0, 20.0, 0.0, [ref]$ccx, [ref]$ccy, [ref]$cr)) { throw 'Collinear chainring clicks were accepted.' }
  # Three clicks bunched into one small arc are too unreliable to trust.
  if ($geometry::TryCircleThroughPoints(1100.0, 850.0, 1099.0, 855.0, 1097.0, 860.0, [ref]$ccx, [ref]$ccy, [ref]$cr)) { throw 'Bunched chainring clicks were accepted.' }

  # Bike sizing from body measurements: a 175 cm rider should land on ordinary frame sizes.
  function New-Sizing([string]$type, [string]$style) {
    $in = New-Object CassetteMotionPro.Workspace.BikeSizingInput
    $in.Height = 1750; $in.Inseam = 820; $in.SternalNotch = 1430; $in.ArmLength = 650; $in.ShoulderWidth = 400
    $in.BikeType = $type; $in.Style = $style; $in.Flexibility = 'Average'
    return $in
  }
  function Get-Sizing($in) {
    $r = $null; $err = $null
    if (-not [CassetteMotionPro.Workspace.BikeSizing]::TryCalculate($in, [ref]$r, [ref]$err)) { throw ('Sizing failed: ' + $err) }
    return $r
  }
  $road = Get-Sizing (New-Sizing 'Road' 'Endurance')
  if ([math]::Abs($road.SaddleHeight - 724.06) -gt 0.5) { throw ('Road saddle height should be 0.883 x inseam but was ' + $road.SaddleHeight) }
  if ($road.FrameStack -lt 495 -or $road.FrameStack -gt 560 -or $road.FrameReach -lt 360 -or $road.FrameReach -gt 400) { throw ('Road endurance frame for 175 cm was stack ' + $road.FrameStack + ' reach ' + $road.FrameReach) }
  if ($road.HandlebarX -lt 520 -or $road.HandlebarX -gt 620 -or $road.HandlebarY -lt 600 -or $road.HandlebarY -gt 720) { throw ('Road hands for 175 cm were at ' + $road.HandlebarX + ',' + $road.HandlebarY) }
  if (-not ($road.HandlebarXMin -le $road.HandlebarX -and $road.HandlebarX -le $road.HandlebarXMax -and $road.FrameStackMin -le $road.FrameStack -and $road.FrameStack -le $road.FrameStackMax)) { throw 'The sizing estimate sits outside its own range.' }
  if ($road.BarWidth -ne 400) { throw ('A 40 cm shoulder width should give a 400 mm road bar but gave ' + $road.BarWidth) }
  $race = Get-Sizing (New-Sizing 'Road' 'Performance')
  $comfort = Get-Sizing (New-Sizing 'Road' 'Comfort')
  if (-not ($race.HandlebarY -lt $road.HandlebarY -and $road.HandlebarY -lt $comfort.HandlebarY)) { throw 'Performance should put the hands lowest and comfort highest.' }
  if (-not ($race.FrameStack -lt $comfort.FrameStack)) { throw 'A performance position should need a lower frame stack than a comfort one.' }
  $mtb = Get-Sizing (New-Sizing 'Mountain' 'Endurance')
  if ($mtb.FrameReach -lt 420 -or $mtb.FrameReach -gt 510) { throw ('Mountain frame reach for 175 cm was ' + $mtb.FrameReach) }
  if ($mtb.BarWidth -ne 0) { throw 'A flat-bar bike should not get a drop-bar width.' }
  # A longer stem needs a shorter frame for the same hand position.
  $long = New-Sizing 'Road' 'Endurance'; $long.StemLength = 120
  if (-not ((Get-Sizing $long).FrameReach -lt $road.FrameReach - 15)) { throw 'A longer stem did not shorten the frame reach.' }
  # Frames that fit: the starter list reads cleanly, and the 175 cm rider gets an ordinary size with ordinary parts.
  $problems = New-Object 'System.Collections.Generic.List[string]'
  $catalog = [CassetteMotionPro.Workspace.FrameCatalog]::Parse([CassetteMotionPro.Workspace.FrameCatalog]::StarterCsv, $problems)
  if ($problems.Count -ne 0 -or $catalog.Count -ne 19) { throw ('Starter frame list: ' + $catalog.Count + ' frames, problems: ' + ($problems -join '; ')) }
  $roadFrames = [CassetteMotionPro.Workspace.FrameFinder]::Find($road, 'Road', $catalog)
  if ($roadFrames.Count -lt 2) { throw ('Only ' + $roadFrames.Count + ' road frames fit the 175 cm rider.') }
  $best = $roadFrames[0]
  if ($best.Frame.Name -ne 'Canyon Endurace CF 2XS' -or $best.Stem -ne 100 -or $best.Spacers -ne 10) { throw ('Best road frame was ' + $best.Frame.Name + ' with ' + $best.Stem + ' mm stem and ' + $best.Spacers + ' mm spacers.') }
  if ([math]::Abs($best.HandMissX) -gt 10 -or [math]::Abs($best.HandMissY) -gt 10) { throw 'Stock parts left the hands more than 10 mm from the estimate.' }
  foreach ($m in $roadFrames) {
    if ($m.Frame.BikeType -ne 'Road') { throw 'A non-road frame was offered for a road bike.' }
    if ($m.Stem -lt 70 -or $m.Stem -gt 130 -or $m.Spacers -lt 0 -or $m.Spacers -gt 40) { throw ($m.Frame.Name + ' was offered with parts outside the limits.') }
  }
  if (@($roadFrames | Where-Object { $_.Frame.Name -eq 'Canyon Endurace CF M' }).Count -ne 0) { throw 'A frame that needs negative spacers was offered.' }
  $gravelFrames = [CassetteMotionPro.Workspace.FrameFinder]::Find((Get-Sizing (New-Sizing 'Gravel' 'Endurance')), 'Gravel', $catalog)
  if ($gravelFrames.Count -lt 1 -or @($gravelFrames | Where-Object { $_.Frame.Brand -ne 'Canyon' }).Count -ne 0) { throw 'Gravel matching did not use the gravel frames.' }
  if ([CassetteMotionPro.Workspace.FrameFinder]::Find($mtb, 'Mountain', $catalog).Count -ne 0) { throw 'Mountain bike matches came from a list with no mountain bikes.' }
  $problems.Clear()
  $mixed = [CassetteMotionPro.Workspace.FrameCatalog]::Parse("BikeType,Brand,Model,Size,Stack,Reach,HeadTubeAngle,SeatTubeAngle,Source`nRoad,Test,Comma,M,""560,5"",""380"",""72,5"",73.5,note`nRoad,Test,Bad,M,56,380,72.5,73.5", $problems)
  if ($mixed.Count -ne 1 -or $mixed[0].Stack -ne 560.5 -or $mixed[0].HeadTubeAngle -ne 72.5 -or $problems.Count -ne 1 -or -not $problems[0].StartsWith('Line 3')) { throw ('Frame list parsing: ' + $mixed.Count + ' frames, problems: ' + ($problems -join '; ')) }
  # Triathlon / TT: the elbow pads are sized (pad stack / reach), elbows about under the shoulders.
  $tri = Get-Sizing (New-Sizing 'Triathlon / TT' 'Endurance')
  if (-not $tri.AeroPads -or $tri.BackAngle -ne 18 -or $tri.ShoulderAngle -ne 73) { throw ('Triathlon defaults were back ' + $tri.BackAngle + ', body reach ' + $tri.ShoulderAngle) }
  if ($tri.HandlebarX -lt 400 -or $tri.HandlebarX -gt 460 -or $tri.HandlebarY -lt 560 -or $tri.HandlebarY -gt 630) { throw ('Triathlon pads for 175 cm were at ' + $tri.HandlebarX + ',' + $tri.HandlebarY) }
  if ($tri.SaddleToHandDrop -lt 80 -or $tri.SaddleToHandDrop -gt 150) { throw ('Triathlon saddle-to-pad drop was ' + $tri.SaddleToHandDrop) }
  if ($tri.FrameStack -lt 450 -or $tri.FrameStack -gt 520 -or $tri.FrameReach -lt 380 -or $tri.FrameReach -gt 440) { throw ('Triathlon frame for 175 cm was stack ' + $tri.FrameStack + ' reach ' + $tri.FrameReach) }
  if ($tri.BarWidth -ne 0) { throw 'A triathlon bike should not get a drop-bar width.' }
  $triRace = Get-Sizing (New-Sizing 'Triathlon / TT' 'Performance')
  $triComfort = Get-Sizing (New-Sizing 'Triathlon / TT' 'Comfort')
  if (-not ($triRace.HandlebarY -lt $tri.HandlebarY -and $tri.HandlebarY -lt $triComfort.HandlebarY)) { throw 'Triathlon performance should put the pads lowest and comfort highest.' }
  $riser = New-Sizing 'Triathlon / TT' 'Endurance'; $riser.PadRise = 60
  $riserResult = Get-Sizing $riser
  if ([math]::Abs($riserResult.HandlebarY - $tri.HandlebarY) -gt 0.01 -or [math]::Abs(($tri.FrameStack - $riserResult.FrameStack) - 20) -gt 0.01) { throw 'Higher pads should lower the frame stack by the same amount and keep the pad position.' }
  if (-not [CassetteMotionPro.Workspace.BikeSizing]::IsTriathlon('TT') -or [CassetteMotionPro.Workspace.BikeSizing]::IsTriathlon('Road')) { throw 'Triathlon bike type names were not recognised.' }
  $problems.Clear()
  $triList = [CassetteMotionPro.Workspace.FrameCatalog]::Parse(("Tri,Test,Aero,M," + [math]::Round($tri.FrameStack) + "," + [math]::Round($tri.FrameReach) + ",73,78,test`nRoad,Test,Road,M,560,380,72.5,73.5,test"), $problems)
  if ($problems.Count -ne 0 -or $triList[0].BikeType -ne 'Triathlon') { throw ('Triathlon frame list line: ' + ($problems -join '; ')) }
  $triFrames = [CassetteMotionPro.Workspace.FrameFinder]::Find($tri, 'Triathlon / TT', $triList)
  if ($triFrames.Count -ne 1 -or $triFrames[0].Frame.Model -ne 'Aero' -or $triFrames[0].Stem -ne 70 -or $triFrames[0].Spacers -ne 20) { throw ('Triathlon frame matching gave ' + $triFrames.Count + ' frame(s).') }
  # Headset + stem clamp height: 55 mm by default; a taller stack lowers the frame stack by its vertical share.
  if ($road.HeadsetStack -ne 55) { throw ('Default headset + stem clamp height was ' + $road.HeadsetStack) }
  $tall = New-Sizing 'Road' 'Endurance'; $tall.HeadsetStack = 75
  $tallResult = Get-Sizing $tall
  $expectedDrop = 20 * [math]::Sin(73 * [math]::PI / 180)
  if ([math]::Abs(($road.FrameStack - $tallResult.FrameStack) - $expectedDrop) -gt 0.01) { throw 'A taller headset stack did not lower the frame stack by its vertical share.' }
  # A known saddle height is shown and changes the saddle-to-hands drop, but the hands and frame stay on the inseam formula.
  $known = New-Sizing 'Road' 'Endurance'; $known.SaddleHeight = 760
  $knownResult = Get-Sizing $known
  if (-not $knownResult.SaddleHeightEntered -or $knownResult.SaddleHeight -ne 760 -or [math]::Abs($knownResult.FormulaSaddleHeight - 724.06) -gt 0.01) { throw 'A known saddle height was not used.' }
  if ($knownResult.HandlebarX -ne $road.HandlebarX -or $knownResult.HandlebarY -ne $road.HandlebarY -or $knownResult.FrameStack -ne $road.FrameStack) { throw 'An entered saddle height moved the hands or the frame.' }
  $rise = (760 - 724.06) * [math]::Sin(73.5 * [math]::PI / 180)
  if ([math]::Abs(($knownResult.SaddleToHandDrop - $road.SaddleToHandDrop) - $rise) -gt 0.01) { throw 'The saddle-to-hands drop did not use the entered saddle height.' }
  if ($road.SaddleHeightEntered) { throw 'The formula saddle height was reported as entered.' }
  # Retül-style outputs: grip reach/drop, saddle setback (tip 120 mm ahead of the saddle centre), handlebar stack/reach.
  $expectedSetback = -724.06 * [math]::Cos(73.5 * [math]::PI / 180) + 120
  if ([math]::Abs($road.SaddleSetback - $expectedSetback) -gt 0.01) { throw ('Saddle setback was ' + $road.SaddleSetback) }
  if ([math]::Abs($road.GripReach - ($road.HandlebarX - $road.SaddleSetback)) -gt 0.01) { throw 'Grip reach is not saddle tip to grip.' }
  if ([math]::Abs($road.GripDrop + $road.SaddleToHandDrop) -gt 0.01) { throw 'Grip drop does not use the Retul sign (negative below the saddle).' }
  if ($road.BarReachToGrip -ne 110 -or [math]::Abs($road.HandlebarStack - ($road.HandlebarY - 30)) -gt 0.01 -or [math]::Abs($road.HandlebarStackReach - ($road.HandlebarX - 110)) -gt 0.01) { throw 'Handlebar stack / reach or bar reach are wrong.' }
  if ($road.EffSeatTubeAngle -ne 73.5) { throw ('Effective seat tube angle was ' + $road.EffSeatTubeAngle) }
  # Measurements that cannot be right are refused rather than sized.
  $bad = New-Sizing 'Road' 'Endurance'; $bad.Inseam = 400
  $r = $null; $err = $null
  if ([CassetteMotionPro.Workspace.BikeSizing]::TryCalculate($bad, [ref]$r, [ref]$err)) { throw 'An impossible inseam was accepted.' }

  [FitSessionRecoveryProbe]::Run($repository.RootPath, $session)

  Write-Host 'PASS: legacy session load, current session round-trip, stable storage key, follow-up merge, restore path rebasing, measurement number parsing, level/calibration geometry, bike sizing, Retul-style sizing outputs, frames that fit, triathlon sizing, manifest backup recovery, autosave backup recovery, recovery cleanup.'
}
finally {
  if (Test-Path $root) { Remove-Item $root -Recurse -Force }
}
