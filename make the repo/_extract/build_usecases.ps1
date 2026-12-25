$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$outDir = "c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo"

function Col([int]$r, [int]$g, [int]$b) { [System.Drawing.Color]::FromArgb($r, $g, $b) }
$brown = Col 90 70 53
$ink = Col 40 40 40
$cream = Col 247 243 238
$white = [System.Drawing.Color]::White
$includeInk = Col 140 100 60

function Draw-Actor($g, $x, $y, $name) {
  $pen = New-Object System.Drawing.Pen $brown, 2.5
  $g.DrawEllipse($pen, $x + 32, $y, 40, 40)
  $g.DrawLine($pen, $x + 52, $y + 40, $x + 52, $y + 100)
  $g.DrawLine($pen, $x + 22, $y + 64, $x + 82, $y + 64)
  $g.DrawLine($pen, $x + 52, $y + 100, $x + 26, $y + 142)
  $g.DrawLine($pen, $x + 52, $y + 100, $x + 78, $y + 142)
  $font = New-Object System.Drawing.Font "Calibri", 14, ([System.Drawing.FontStyle]::Bold)
  $sf = New-Object System.Drawing.StringFormat
  $sf.Alignment = "Center"
  $g.DrawString($name, $font, (New-Object System.Drawing.SolidBrush $brown), (New-Object System.Drawing.RectangleF ($x - 10), ($y + 150), 130, 48), $sf)
  $pen.Dispose(); $font.Dispose()
}

function Draw-Oval($g, $x, $y, $w, $h, $text) {
  $g.FillEllipse((New-Object System.Drawing.SolidBrush $white), $x, $y, $w, $h)
  $g.DrawEllipse((New-Object System.Drawing.Pen $brown, 1.8), $x, $y, $w, $h)
  $font = New-Object System.Drawing.Font "Calibri", 13
  $sf = New-Object System.Drawing.StringFormat
  $sf.Alignment = "Center"
  $sf.LineAlignment = "Center"
  $g.DrawString($text, $font, (New-Object System.Drawing.SolidBrush $ink), (New-Object System.Drawing.RectangleF ($x + 10), $y, ($w - 20), $h), $sf)
  $font.Dispose()
}

function Draw-IncludeArrow($g, $pen, $x1, $y1, $x2, $y2) {
  $g.DrawLine($pen, $x1, $y1, $x2, $y2)
  $size = 8
  $pts = @(
    (New-Object System.Drawing.Point $x2, $y2),
    (New-Object System.Drawing.Point ($x2 - 5), ($y2 - $size)),
    (New-Object System.Drawing.Point ($x2 + 5), ($y2 - $size))
  )
  $g.FillPolygon((New-Object System.Drawing.SolidBrush $includeInk), $pts)
}

function New-Diagram($title, $subtitle, $actor, $cases, $includes, $note, $path) {
  $rowH = 84
  $rows = [Math]::Ceiling($cases.Count / 2)
  $height = 168 + ($rows * $rowH) + 96
  $width = 1480
  $bmp = New-Object System.Drawing.Bitmap $width, $height
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = "AntiAlias"
  $g.TextRenderingHint = "ClearTypeGridFit"
  $g.Clear($cream)

  $ft = New-Object System.Drawing.Font "Georgia", 24, ([System.Drawing.FontStyle]::Bold)
  $fs = New-Object System.Drawing.Font "Calibri", 12
  $g.DrawString($title, $ft, (New-Object System.Drawing.SolidBrush $brown), 28, 16)
  $g.DrawString($subtitle, $fs, (New-Object System.Drawing.SolidBrush $ink), 30, 54)

  $boundX = 240
  $boundY = 96
  $boundW = 1200
  $boundH = $height - 118
  $g.DrawRectangle((New-Object System.Drawing.Pen $brown, 2), $boundX, $boundY, $boundW, $boundH)
  $fb = New-Object System.Drawing.Font "Calibri", 13, ([System.Drawing.FontStyle]::Bold)
  $g.DrawString("MindBalance", $fb, (New-Object System.Drawing.SolidBrush $brown), ($boundX + 14), ($boundY + 8))

  $actorY = [int]($boundY + $boundH / 2 - 90)
  Draw-Actor $g 42 $actorY $actor

  $ovalW = 330
  $ovalH = 54
  $leftX = 330
  $rightX = 860
  $leftBus = 292
  $rightBus = 820
  $topOvalY = 156

  $positions = @{}
  for ($i = 0; $i -lt $cases.Count; $i++) {
    $col = $i % 2
    $row = [Math]::Floor($i / 2)
    $x = if ($col -eq 0) { $leftX } else { $rightX }
    $y = $topOvalY + ($row * $rowH)
    $positions[$cases[$i]] = @{
      X = $x; Y = $y; CX = [int]($x + $ovalW / 2); CY = [int]($y + $ovalH / 2)
      L = $x; R = $x + $ovalW; Col = $col
    }
  }

  $pen = New-Object System.Drawing.Pen $brown, 1.6
  $g.DrawLine($pen, 122, ($actorY + 64), $leftBus, ($actorY + 64))

  $leftYs = @()
  $rightYs = @()
  for ($i = 0; $i -lt $cases.Count; $i++) {
    $row = [Math]::Floor($i / 2)
    $cy = $topOvalY + ($row * $rowH) + [int]($ovalH / 2)
    if (($i % 2) -eq 0) { $leftYs += $cy } else { $rightYs += $cy }
  }

  if ($leftYs.Count -gt 0) {
    $g.DrawLine($pen, $leftBus, $leftYs[0], $leftBus, $leftYs[-1])
    foreach ($cy in $leftYs) { $g.DrawLine($pen, $leftBus, $cy, $leftX, $cy) }
  }
  if ($rightYs.Count -gt 0) {
    $bridgeY = $boundY + 36
    $g.DrawLine($pen, $leftBus, $leftYs[0], $leftBus, $bridgeY)
    $g.DrawLine($pen, $leftBus, $bridgeY, $rightBus, $bridgeY)
    $g.DrawLine($pen, $rightBus, $bridgeY, $rightBus, $rightYs[-1])
    foreach ($cy in $rightYs) { $g.DrawLine($pen, $rightBus, $cy, $rightX, $cy) }
  }
  $pen.Dispose()

  $includeList = @()
  if ($null -ne $includes -and $includes.Count -gt 0) {
    if ($includes[0] -is [string]) { $includeList = @(, $includes) }
    else { $includeList = @($includes) }
  }

  $dash = New-Object System.Drawing.Pen $includeInk, 1.5
  $dash.DashStyle = "Dash"
  $fi = New-Object System.Drawing.Font "Calibri", 9, ([System.Drawing.FontStyle]::Italic)
  foreach ($inc in $includeList) {
    $a = $positions[$inc[0]]
    $b = $positions[$inc[1]]
    if ($null -eq $a -or $null -eq $b) { continue }
    if ($a.Col -eq $b.Col -and $b.Y -gt $a.Y) {
      Draw-IncludeArrow $g $dash $a.CX ($a.Y + $ovalH) $b.CX $b.Y
      $labelX = if ($a.Col -eq 0) { $a.R + 8 } else { $a.L - 86 }
      $g.DrawString("<<include>>", $fi, (New-Object System.Drawing.SolidBrush $includeInk), $labelX, ([int](($a.Y + $ovalH + $b.Y) / 2) - 8))
    }
  }
  $dash.Dispose(); $fi.Dispose()

  for ($i = 0; $i -lt $cases.Count; $i++) {
    $p = $positions[$cases[$i]]
    Draw-Oval $g $p.X $p.Y $ovalW $ovalH $cases[$i]
  }

  $fn = New-Object System.Drawing.Font "Calibri", 12
  $g.DrawString($note, $fn, (New-Object System.Drawing.SolidBrush $ink), 270, ($height - 52))
  $fn.Dispose()

  $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose(); $bmp.Dispose()
}

New-Diagram "Use Case Diagram: Visitor" "A visitor is not signed in. Public pages can be opened without an account." "Visitor" @(
  "Browse home page",
  "Browse approach page",
  "Browse yoga catalogue",
  "Browse breathing techniques",
  "Browse therapist directory",
  "Register as patient",
  "Filter therapists",
  "Register as therapist",
  "Request password reset",
  "Sign in",
  "Set a new password"
) @(
  @("Browse therapist directory", "Filter therapists"),
  @("Request password reset", "Set a new password")
) "Solid lines are associations. Dashed arrows are include relationships. Filter therapists is used from the directory. A new password follows a successful reset request." (Join-Path $outDir "MindBalance-UseCase-Visitor.png")

New-Diagram "Use Case Diagram: Patient" "A signed-in patient can use care, self-care, community, and the AI check-in." "Patient" @(
  "Sign in",
  "Manage profile",
  "Complete intake",
  "View notifications",
  "Find therapist matches",
  "Book appointment",
  "Cancel appointment",
  "Record demo payment",
  "Join session",
  "Save mood entry",
  "Write journal entry",
  "Complete homework",
  "Review a therapist",
  "Practise breathing",
  "Browse yoga levels",
  "Open library item",
  "Start AI check-in",
  "Chat with therapist",
  "Send check-in message",
  "Join community room",
  "End check-in",
  "Block a user",
  "Report a message",
  "Sign out"
) @(
  @("Start AI check-in", "Send check-in message"),
  @("Send check-in message", "End check-in")
) "Protected patient actions require Sign in. The check-in use cases call the local Sam service. A finished check-in is stored for the linked therapist." (Join-Path $outDir "MindBalance-UseCase-Patient.png")

New-Diagram "Use Case Diagram: Therapist" "A therapist registers first. Workspace actions require an approved account." "Therapist" @(
  "Register with licence",
  "Sign in",
  "Wait for approval",
  "Manage profile",
  "View client list",
  "Publish availability",
  "View client progress",
  "Write session notes",
  "Assign homework",
  "View earnings",
  "Read client AI brief",
  "Chat with client",
  "Join session",
  "Create support group",
  "Join community room",
  "Hide community message",
  "Sign out"
) @(
  @("Register with licence", "Wait for approval")
) "Workspace use cases stay unavailable while approval is pending. Read client AI brief is allowed only when an appointment links the therapist to that patient." (Join-Path $outDir "MindBalance-UseCase-Therapist.png")

New-Diagram "Use Case Diagram: Content Helper" "In this project the Content Helper role is the administrator." "Content Helper" @(
  "Sign in",
  "View platform statistics",
  "List pending therapists",
  "Approve therapist",
  "Reject therapist",
  "Ban therapist",
  "Unban therapist",
  "Delete therapist account",
  "Restore therapist account",
  "Review reported messages",
  "Hide community message",
  "Manage yoga levels",
  "Manage breathing techniques",
  "Sign out"
) @() "Only a Content Helper account can open the admin dashboard. Therapist approval, report review, and content changes require Sign in." (Join-Path $outDir "MindBalance-UseCase-ContentHelper.png")

Write-Output "Saved use case diagrams"
