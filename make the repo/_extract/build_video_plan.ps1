$ErrorActionPreference = "Stop"
$root = "c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo"
$out = Join-Path $root "MindBalance-4min-Video-Plan.docx"
$logo = Join-Path $root "_extract\aou_logo_final.png"

$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
$doc = $word.Documents.Add()

$doc.PageSetup.LeftMargin = 72
$doc.PageSetup.RightMargin = 72
$doc.PageSetup.TopMargin = 72
$doc.PageSetup.BottomMargin = 72

$normal = $doc.Styles.Item("Normal")
$normal.Font.Name = "Calibri"
$normal.Font.Size = 11
$normal.ParagraphFormat.SpaceAfter = 8
$normal.ParagraphFormat.SpaceBefore = 0
$normal.ParagraphFormat.LineSpacingRule = 0

$h1 = $doc.Styles.Item("Heading 1")
$h1.Font.Name = "Calibri Light"
$h1.Font.Size = 16
$h1.Font.Bold = $false
$h1.Font.Color = 5914170
$h1.ParagraphFormat.SpaceBefore = 14
$h1.ParagraphFormat.SpaceAfter = 6

$h2 = $doc.Styles.Item("Heading 2")
$h2.Font.Name = "Calibri"
$h2.Font.Size = 13
$h2.Font.Bold = $true
$h2.Font.Color = 5914170
$h2.ParagraphFormat.SpaceBefore = 12
$h2.ParagraphFormat.SpaceAfter = 4

function Add-Para([string]$text, [string]$style = "Normal", [int]$align = 0, [int]$size = 0, [bool]$bold = $false, [bool]$italic = $false) {
  $p = $doc.Paragraphs.Add()
  $p.Range.Text = $text
  $p.Range.Style = $style
  $p.Alignment = $align
  if ($size -gt 0) { $p.Range.Font.Size = $size }
  if ($bold) { $p.Range.Font.Bold = $true }
  if ($italic) { $p.Range.Font.Italic = $true }
  $p.Range.InsertParagraphAfter() | Out-Null
}

function Add-Bullet([string]$text) {
  $p = $doc.Paragraphs.Add()
  $p.Range.Text = $text
  $p.Range.Style = "Normal"
  $p.Range.ListFormat.ApplyBulletDefault() | Out-Null
  $p.Range.InsertParagraphAfter() | Out-Null
}

function Add-Say([string]$text) {
  $p = $doc.Paragraphs.Add()
  $p.Range.Text = $text
  $p.Range.Style = "Normal"
  $p.Range.Font.Italic = $true
  $p.Range.ParagraphFormat.LeftIndent = 18
  $p.Range.InsertParagraphAfter() | Out-Null
}

if (Test-Path $logo) {
  $p = $doc.Paragraphs.Item(1)
  $shape = $p.Range.InlineShapes.AddPicture($logo)
  $shape.LockAspectRatio = $true
  $shape.Height = 48
  $p.Alignment = 1
  $p.Range.InsertParagraphAfter() | Out-Null
}

Add-Para "MindBalance" "Normal" 1 22 $true
Add-Para "4-Minute Demonstration Video Plan" "Normal" 1 16 $false
Add-Para "TM471-II Final Project" "Normal" 1 12 $false
Add-Para "Abdo Sekran" "Normal" 1 12 $false
Add-Para "Supervisor: Dr Khouloud Samrouth" "Normal" 1 11 $false
Add-Para "Academic Year 25-26" "Normal" 1 11 $false
Add-Para "" "Normal"

Add-Para "Purpose" "Heading 1"
Add-Para "This document is the recording plan for a 4-minute video of MindBalance. Four minutes is enough to show the full pathway, not every click. Record one story: visitor, patient, therapist, then administrator. Prepare the slow parts before you press record."

Add-Para "Before you record" "Heading 1"
Add-Para "Start these first and leave them running:" "Heading 2"
Add-Bullet "SQL Server"
Add-Bullet "MindBalance API on port 5000"
Add-Bullet "The website on port 5500"
Add-Bullet "Sam on 127.0.0.1:7861, with the local models loaded"

Add-Para "Prepare four test accounts and keep the passwords on a card beside you:" "Heading 2"
Add-Bullet "A patient"
Add-Bullet "An approved therapist linked to that patient by an appointment"
Add-Bullet "A pending therapist"
Add-Bullet "A Content Helper admin account"

Add-Para "Seed the patient account so you do not wait on forms: intake saved, one booked slot, one mood entry, one journal entry, one homework item, and one finished Sam check-in. The therapist brief must already open. Use fictional wording only, such as: I have been sleeping badly and feeling tense before exams."

Add-Para "Recording setup" "Heading 2"
Add-Bullet "1920x1080, browser zoom 100%, bookmarks bar hidden"
Add-Bullet "OBS or Xbox Game Bar, microphone on, notifications off"
Add-Bullet "Speak at a calm pace, about 130 words a minute"
Add-Bullet "Do one silent rehearsal with a timer, then record"

Add-Para "If Sam takes more than 8 seconds to reply, do not wait on camera. Cut to the already finished brief."

Add-Para "Shot list and what to say" "Heading 1"

Add-Para "0:00-0:18  Title" "Heading 2"
Add-Para "Show: the home page, or slide 1 of MindBalance-Presentation-TM471-II.pptx."
Add-Para "Say:"
Add-Say "Hello, I am Abdo Sekran. This is MindBalance, my TM471 final project. It joins self-care, therapist booking, and a local AI check-in called Sam. Sam is a research prototype. It does not diagnose, prescribe, or replace a clinician."

Add-Para "0:18-0:40  Visitor" "Heading 2"
Add-Para "Show: scroll Home, open Therapy, filter the directory, then flash breathing and yoga."
Add-Para "Say:"
Add-Say "A visitor can browse the public pages without an account: home, the therapist directory, breathing, and yoga. A therapist appears here only after admin approval. A visitor can register as a patient or as a therapist, then sign in."

Add-Para "0:40-1:35  Patient" "Heading 2"
Add-Para "Show: sign in as the patient. Show the client home cards, then intake, matches, booking, demo payment, mood, journal, homework, library, and community. Spend only 2-3 seconds on each panel."
Add-Para "Say:"
Add-Say "After sign-in, the patient lands on the care space. Intake stores goals, language, preference, and budget. Matching uses the approved directory. The patient can book a slot, record a demonstration payment, log mood, write a journal, complete homework, and open the library. Community rooms allow chat, blocking, and reporting."

Add-Para "1:35-2:10  Sam check-in" "Heading 2"
Add-Para "Show: open the check-in page. Show the disclaimer and consent. If a reply is fast, send one short message. Then open the already finished result."
Add-Para "Say:"
Add-Say "Before a session, the patient can complete a check-in with Sam. The page states that this is not emergency care. Crisis resources stay visible. Sam runs on this machine, so the interview text stays local. When the session ends, the API stores a provisional report for the linked therapist."

Add-Para "2:10-2:50  Therapist" "Heading 2"
Add-Para "Show: sign out, sign in as the approved therapist. Show availability, client list, progress, notes, homework, earnings, chat, then open the pre-exam brief."
Add-Para "Say:"
Add-Say "An approved therapist uses this workspace. A new therapist stays pending until approval. Here the therapist publishes availability, reviews clients, writes a private note, assigns homework, and reads earnings. The pre-exam brief opens only because an appointment links this therapist to that patient. The percentages are criteria coverage from the interview, not a diagnosis."
Add-Para "If you have 5 seconds, flash the pending therapist waiting room."
Add-Para "Say:"
Add-Say "A pending therapist sees the waiting room and cannot use this workspace yet."

Add-Para "2:50-3:20  Content Helper / admin" "Heading 2"
Add-Para "Show: sign in as Content Helper. Show stats, therapist approval actions, chat reports, yoga, and breathing."
Add-Para "Say:"
Add-Say "The Content Helper role is the administrator. This dashboard shows platform statistics, pending therapists, approve, reject, ban, and restore. The admin can review reported messages and manage yoga and breathing content."

Add-Para "3:20-3:45  Design and results" "Heading 2"
Add-Para "Show: the architecture figure or ERD for 8 seconds, then one results line from the report."
Add-Para "Say:"
Add-Say "The system is a static website, an ASP.NET Core API, SQL Server, and Sam as a local service. Passwords are hashed, and protected routes need a token. In testing, the assessor beat the keyword baseline on fictional cases, and the crisis guard recalled 21 of 30 locked prompts. That is why the crisis notice stays on the page."

Add-Para "3:45-4:00  Close" "Heading 2"
Add-Para "Show: return to the home page."
Add-Para "Say:"
Add-Say "MindBalance shows the joined pathway from self-care to a therapist brief. The limits are clear: payment is a demonstration, crisis detection is not reliable enough to stand alone, and this prototype is for academic demonstration, not clinical use. Thank you."

Add-Para "Timing overview" "Heading 1"

$range = $doc.Paragraphs.Last.Range
$table = $doc.Tables.Add($range, 9, 3)
$table.Borders.Enable = $true
$headers = @("Time", "Shot", "What the viewer should understand")
$rows = @(
  @("0:00-0:18", "Title / home", "Project name, student, and that Sam is a prototype"),
  @("0:18-0:40", "Visitor pages", "Public browsing, directory, self-care, registration"),
  @("0:40-1:35", "Patient care space", "Intake, matching, booking, payment, mood, journal, homework, community"),
  @("1:35-2:10", "Sam check-in", "Local interview, safety notice, stored therapist report"),
  @("2:10-2:50", "Therapist workspace", "Approval, clients, notes, homework, linked AI brief"),
  @("2:50-3:20", "Admin dashboard", "Therapist approval, reports, yoga and breathing content"),
  @("3:20-3:45", "Design and results", "Architecture, security, and measured AI limits"),
  @("3:45-4:00", "Close", "What was achieved and what is not claimed")
)
for ($c = 0; $c -lt 3; $c++) {
  $table.Cell(1, $c + 1).Range.Text = $headers[$c]
  $table.Cell(1, $c + 1).Range.Font.Bold = $true
  $table.Cell(1, $c + 1).Range.Font.Name = "Calibri"
  $table.Cell(1, $c + 1).Range.Font.Size = 10
}
for ($r = 0; $r -lt $rows.Count; $r++) {
  for ($c = 0; $c -lt 3; $c++) {
    $table.Cell($r + 2, $c + 1).Range.Text = $rows[$r][$c]
    $table.Cell($r + 2, $c + 1).Range.Font.Name = "Calibri"
    $table.Cell($r + 2, $c + 1).Range.Font.Size = 10
    $table.Cell($r + 2, $c + 1).Range.Font.Bold = $false
  }
}
$doc.Paragraphs.Add() | Out-Null

Add-Para "What everything means in 4 minutes" "Heading 1"
Add-Para "Show each role and each major feature once. Do not fill forms live, do not run a full Sam interview, and do not open code unless the supervisor asked for a technical demo."
Add-Para "If you overrun, cut in this order: yoga and breathing flash, earnings, community, then the architecture still. Keep the patient booking, the Sam disclaimer, the therapist brief, and the admin approval. Those four shots prove the project."

Add-Para "After recording" "Heading 1"
Add-Para "Watch once with sound. Check that names, emails, and passwords are not readable, that Sam is described as a prototype, and that the video ends at or before 4:00."

Add-Para "Spoken script, continuous" "Heading 1"
Add-Para "Read this straight through if you prefer one block of narration. Pause only to change screens."
Add-Say "Hello, I am Abdo Sekran. This is MindBalance, my TM471 final project. It joins self-care, therapist booking, and a local AI check-in called Sam. Sam is a research prototype. It does not diagnose, prescribe, or replace a clinician."
Add-Say "A visitor can browse the public pages without an account: home, the therapist directory, breathing, and yoga. A therapist appears here only after admin approval. A visitor can register as a patient or as a therapist, then sign in."
Add-Say "After sign-in, the patient lands on the care space. Intake stores goals, language, preference, and budget. Matching uses the approved directory. The patient can book a slot, record a demonstration payment, log mood, write a journal, complete homework, and open the library. Community rooms allow chat, blocking, and reporting."
Add-Say "Before a session, the patient can complete a check-in with Sam. The page states that this is not emergency care. Crisis resources stay visible. Sam runs on this machine, so the interview text stays local. When the session ends, the API stores a provisional report for the linked therapist."
Add-Say "An approved therapist uses this workspace. A new therapist stays pending until approval. Here the therapist publishes availability, reviews clients, writes a private note, assigns homework, and reads earnings. The pre-exam brief opens only because an appointment links this therapist to that patient. The percentages are criteria coverage from the interview, not a diagnosis. A pending therapist sees the waiting room and cannot use this workspace yet."
Add-Say "The Content Helper role is the administrator. This dashboard shows platform statistics, pending therapists, approve, reject, ban, and restore. The admin can review reported messages and manage yoga and breathing content."
Add-Say "The system is a static website, an ASP.NET Core API, SQL Server, and Sam as a local service. Passwords are hashed, and protected routes need a token. In testing, the assessor beat the keyword baseline on fictional cases, and the crisis guard recalled 21 of 30 locked prompts. That is why the crisis notice stays on the page."
Add-Say "MindBalance shows the joined pathway from self-care to a therapist brief. The limits are clear: payment is a demonstration, crisis detection is not reliable enough to stand alone, and this prototype is for academic demonstration, not clinical use. Thank you."

# Remove the empty first paragraph leftover if present
if ($doc.Paragraphs.Count -gt 1 -and [string]::IsNullOrWhiteSpace($doc.Paragraphs.Item(1).Range.Text.Trim([char]13, [char]7, [char]32))) {
  # keep logo paragraph
}

if (Test-Path $out) { Remove-Item $out -Force }
$doc.SaveAs2($out)
$doc.Close()
$word.Quit()
[System.Runtime.Interopservices.Marshal]::ReleaseComObject($doc) | Out-Null
[System.Runtime.Interopservices.Marshal]::ReleaseComObject($word) | Out-Null
Write-Output "Saved $out"
