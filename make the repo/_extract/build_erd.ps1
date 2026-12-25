$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$png = "c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo\MindBalance-ERD.png"
$W = 3400
$H = 2400
$bmp = New-Object System.Drawing.Bitmap $W, $H
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = "AntiAlias"
$g.TextRenderingHint = "ClearTypeGridFit"
$g.Clear([System.Drawing.Color]::FromArgb(247, 243, 238))

function Col([int]$r, [int]$gr, [int]$b) { [System.Drawing.Color]::FromArgb($r, $gr, $b) }
$brown = Col 90 70 53
$ink = Col 50 50 50
$white = [System.Drawing.Color]::White
$sand = Col 242 233 222
$care = Col 228 236 228
$well = Col 236 230 220
$social = Col 244 234 226

$fontTitle = New-Object System.Drawing.Font "Georgia", 30, ([System.Drawing.FontStyle]::Bold)
$fontPanel = New-Object System.Drawing.Font "Georgia", 18, ([System.Drawing.FontStyle]::Bold)
$fontHead = New-Object System.Drawing.Font "Calibri", 12, ([System.Drawing.FontStyle]::Bold)
$fontBody = New-Object System.Drawing.Font "Calibri", 11
$fontCard = New-Object System.Drawing.Font "Calibri", 10, ([System.Drawing.FontStyle]::Bold)
$fontNote = New-Object System.Drawing.Font "Calibri", 12
$brushBrown = New-Object System.Drawing.SolidBrush $brown
$brushInk = New-Object System.Drawing.SolidBrush $ink
$brushWhite = New-Object System.Drawing.SolidBrush $white
$penBox = New-Object System.Drawing.Pen $brown, 1.6
$penSolid = New-Object System.Drawing.Pen $brown, 2.2
$penDash = New-Object System.Drawing.Pen (Col 150 116 84), 2.2
$penDash.DashStyle = "Dash"
$penPanel = New-Object System.Drawing.Pen (Col 210 196 180), 2

$script:boxes = @{}

function Draw-Panel($x, $y, $w, $h, $title) {
  $g.DrawRectangle($penPanel, $x, $y, $w, $h)
  $g.DrawString($title, $fontPanel, $brushBrown, ($x + 16), ($y + 10))
}

function Draw-Entity($id, $x, $y, $w, $title, $lines, $fill) {
  $h = 32 + ($lines.Count * 17) + 8
  $g.FillRectangle((New-Object System.Drawing.SolidBrush $fill), $x, $y, $w, $h)
  $g.DrawRectangle($penBox, $x, $y, $w, $h)
  $g.FillRectangle($brushBrown, $x, $y, $w, 28)
  $sf = New-Object System.Drawing.StringFormat
  $sf.Alignment = "Center"
  $sf.LineAlignment = "Center"
  $g.DrawString($title, $fontHead, $brushWhite, (New-Object System.Drawing.RectangleF $x, $y, $w, 28), $sf)
  $yy = $y + 34
  foreach ($line in $lines) {
    $g.DrawString($line, $fontBody, $brushInk, ($x + 8), $yy)
    $yy += 17
  }
  $script:boxes[$id] = @{ X = $x; Y = $y; W = $w; H = $h; CX = [int]($x + $w / 2); CY = [int]($y + $h / 2); R = $x + $w; B = $y + $h }
}

function Pt($id, $side) {
  $b = $script:boxes[$id]
  switch ($side) {
    "L" { ,@($b.X, $b.CY) }
    "R" { ,@($b.R, $b.CY) }
    "T" { ,@($b.CX, $b.Y) }
    "B" { ,@($b.CX, $b.B) }
  }
}

function Draw-Link($from, $fs, $to, $ts, $fc, $tc, $dashed) {
  $a = Pt $from $fs
  $b = Pt $to $ts
  $pen = if ($dashed) { $penDash } else { $penSolid }
  # orthogonal route
  if ($fs -in @("L", "R") -and $ts -in @("L", "R")) {
    $mid = [int](($a[0] + $b[0]) / 2)
    $g.DrawLine($pen, $a[0], $a[1], $mid, $a[1])
    $g.DrawLine($pen, $mid, $a[1], $mid, $b[1])
    $g.DrawLine($pen, $mid, $b[1], $b[0], $b[1])
  } elseif ($fs -in @("T", "B") -and $ts -in @("T", "B")) {
    $mid = [int](($a[1] + $b[1]) / 2)
    $g.DrawLine($pen, $a[0], $a[1], $a[0], $mid)
    $g.DrawLine($pen, $a[0], $mid, $b[0], $mid)
    $g.DrawLine($pen, $b[0], $mid, $b[0], $b[1])
  } else {
    $g.DrawLine($pen, $a[0], $a[1], $b[0], $a[1])
    $g.DrawLine($pen, $b[0], $a[1], $b[0], $b[1])
  }
  $g.DrawString($fc, $fontCard, $brushBrown, ($a[0] + 3), ($a[1] - 16))
  $g.DrawString($tc, $fontCard, $brushBrown, ($b[0] - 16), ($b[1] + 2))
}

$g.DrawString("MindBalanceDB Entity Relationship Diagram", $fontTitle, $brushBrown, 36, 18)
$g.DrawString("Database design for SQL Server Express. PK primary key, FK foreign key, UQ unique. Solid line = foreign key in schema.sql. Dashed line = stored ID without a foreign-key constraint.", $fontNote, $brushInk, 38, 62)

# Panel 1 identity and personal records
Draw-Panel 30 100 1640 980 "1  Identity and personal records"
Draw-Entity "U1" 620 420 260 "Users" @(
  "PK UserID",
  "UQ Email",
  "FullName",
  "PasswordHash",
  "UserType",
  "ApprovalStatus"
) $sand
Draw-Entity "Sess" 80 180 250 "UserSessions" @("PK SessionID", "FK UserID", "TokenHash", "ExpiresAt", "IsRevoked") $sand
Draw-Entity "Reset" 80 400 250 "PasswordResetTokens" @("PK ResetID", "FK UserID", "CodeHash", "ExpiresAt", "AttemptCount") $sand
Draw-Entity "Intake" 80 620 250 "IntakeProfiles" @("PK IntakeID", "FK UserID  UQ", "Goals, Concerns", "PreferredLanguage", "Budget") $sand
Draw-Entity "Mood" 1280 180 300 "MoodEntries" @("PK MoodID", "FK UserID", "Score 1-10", "Note") $well
Draw-Entity "Journal" 1280 380 300 "JournalEntries" @("PK JournalID", "FK UserID", "Title", "Body") $well
Draw-Entity "NoteN" 1280 580 300 "Notifications" @("PK NotificationID", "UserID", "Title, Body", "Channel, IsRead") $sand
Draw-Entity "AI" 1280 780 300 "AiCheckInReports" @("PK ReportID", "FK PatientID", "SessionNumber", "RiskLevel", "ReportJson") $social

Draw-Link "Sess" "R" "U1" "L" "M" "1" $false
Draw-Link "Reset" "R" "U1" "L" "M" "1" $false
Draw-Link "Intake" "R" "U1" "L" "1" "1" $false
Draw-Link "U1" "R" "Mood" "L" "1" "M" $false
Draw-Link "U1" "R" "Journal" "L" "1" "M" $false
Draw-Link "U1" "R" "NoteN" "L" "1" "M" $true
Draw-Link "U1" "R" "AI" "L" "1" "M" $false

# Panel 2 care
Draw-Panel 1700 100 1660 980 "2  Care, booking, and therapist work"
Draw-Entity "U2" 2460 470 220 "Users" @("PK UserID", "ClientID or", "TherapistID", "both use Users") $sand
Draw-Entity "Slot" 1760 180 300 "AvailabilitySlots" @("PK SlotID", "FK TherapistID", "StartsAt, EndsAt", "IsBooked") $care
Draw-Entity "Appt" 1760 400 300 "Appointments" @("PK AppointmentID", "FK ClientID", "FK TherapistID", "SlotID", "Status, Price", "PaymentStatus") $care
Draw-Entity "Pay" 1760 680 300 "Payments" @("PK PaymentID", "FK ClientID", "TherapistID", "AppointmentID", "Amount, Status") $care
Draw-Entity "Rev" 2920 180 380 "TherapistReviews" @("PK ReviewID", "FK TherapistID", "FK ClientID", "Rating 1-5", "Comment") $care
Draw-Entity "HW" 2920 400 380 "HomeworkAssignments" @("PK HomeworkID", "FK TherapistID", "FK ClientID", "Title, Instructions", "Status") $care
Draw-Entity "SN" 2920 680 380 "SessionNotes" @("PK NoteID", "TherapistID", "ClientID", "AppointmentID", "Body") $care

Draw-Link "Slot" "B" "Appt" "T" "1" "M" $true
Draw-Link "Appt" "B" "Pay" "T" "1" "M" $true
Draw-Link "Slot" "R" "U2" "L" "M" "1" $false
Draw-Link "Appt" "R" "U2" "L" "M" "1" $false
Draw-Link "Pay" "R" "U2" "L" "M" "1" $false
Draw-Link "U2" "R" "Rev" "L" "1" "M" $false
Draw-Link "U2" "R" "HW" "L" "1" "M" $false
Draw-Link "U2" "R" "SN" "L" "1" "M" $true
$g.DrawString("Appointments, reviews, homework, and notes each store both a client and a therapist.", $fontNote, $brushInk, 1760, 980)

# Panel 3 catalogue
Draw-Panel 30 1110 1640 620 "3  Wellbeing catalogue"
Draw-Entity "BT" 80 1220 320 "BreathingTechniques" @("PK TechniqueID", "Name", "Purpose", "Level", "CycleDuration", "IsActive") $well
Draw-Entity "BP" 560 1220 340 "BreathingTechniquePhases" @("PK PhaseID", "FK TechniqueID", "PhaseName", "Duration", "PhaseOrder") $well
Draw-Entity "Yoga" 80 1500 320 "YogaLevels" @("PK LevelID", "Name", "Difficulty", "Category", "Duration", "ImageUrl") $well
Draw-Entity "Lib" 560 1500 340 "LibraryItems" @("PK ItemID", "Title", "Category", "Summary", "Body", "IsPublished") $well
Draw-Link "BT" "R" "BP" "L" "1" "M" $false
$g.DrawString("YogaLevels and LibraryItems are standalone catalogue tables. They are not linked to Users.", $fontNote, $brushInk, 980, 1280)
$g.DrawString("A breathing technique has many ordered phases.", $fontNote, $brushInk, 980, 1320)
$g.DrawString("Example: Box Breathing has Inhale, Hold, Exhale, Hold.", $fontNote, $brushInk, 980, 1356)

# Panel 4 social
Draw-Panel 1700 1110 1660 980 "4  Chat, community, and moderation"
Draw-Entity "U3" 2320 1480 240 "Users" @("PK UserID", "sender, blocker,", "reporter, or leader") $sand
Draw-Entity "Thread" 1760 1220 280 "ChatThreads" @("PK ThreadID", "ClientID", "TherapistID", "UQ pair") $social
Draw-Entity "Msg" 1760 1420 280 "ChatMessages" @("PK MessageID", "FK ThreadID", "SenderID", "CipherText") $social
Draw-Entity "Room" 1760 1640 280 "CommunityRooms" @("PK RoomID", "Name, Topic", "IsSupportGroup", "LeaderTherapistID") $social
Draw-Entity "CMsg" 1760 1840 280 "CommunityMessages" @("PK MessageID", "FK RoomID", "SenderID", "Body, IsHidden") $social
Draw-Entity "Block" 2920 1280 380 "UserBlocks" @("PK BlockID", "BlockerID", "BlockedID", "UQ pair") $social
Draw-Entity "Rep" 2920 1520 380 "ChatReports" @("PK ReportID", "ReporterID", "ReportedUserID", "ContextType", "ContextID", "Reason") $social

Draw-Link "Thread" "B" "Msg" "T" "1" "M" $false
Draw-Link "Room" "B" "CMsg" "T" "1" "M" $false
Draw-Link "Thread" "R" "U3" "L" "M" "1" $true
Draw-Link "Msg" "R" "U3" "L" "M" "1" $true
Draw-Link "Room" "R" "U3" "L" "M" "1" $true
Draw-Link "CMsg" "R" "U3" "L" "M" "1" $true
Draw-Link "U3" "R" "Block" "L" "1" "M" $true
Draw-Link "U3" "R" "Rep" "L" "1" "M" $true

# footer legend
$g.FillRectangle((New-Object System.Drawing.SolidBrush $white), 30, 2120, 3330, 240)
$g.DrawRectangle($penBox, 30, 2120, 3330, 240)
$g.DrawString("Relationship notes", $fontPanel, $brushBrown, 50, 2136)
$g.DrawString("Users is the hub. Care tables store both ClientID and TherapistID, so one Users row can take part as a patient or as a therapist.", $fontNote, $brushInk, 50, 2180)
$g.DrawString("IntakeProfiles is one-to-one. Appointments may point to an AvailabilitySlots row through SlotID, but that link is not a declared foreign key.", $fontNote, $brushInk, 50, 2210)
$g.DrawString("Payments.ClientID is a foreign key. Payments.TherapistID and Payments.AppointmentID are stored, but not constrained.", $fontNote, $brushInk, 50, 2240)
$g.DrawString("Chat, community, blocks, reports, notifications, and session notes keep user IDs, but schema.sql does not declare those foreign keys.", $fontNote, $brushInk, 50, 2270)
$g.DrawString("AiCheckInReports belongs to the patient. A therapist may read the latest report only when an appointment links that therapist to the patient.", $fontNote, $brushInk, 50, 2300)

$bmp.Save($png, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$bmp.Dispose()
Write-Output "Saved $png"
