$ErrorActionPreference = "Stop"
$root = "c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo"
$out = Join-Path $root "MindBalance-Presentation-TM471-II.pptx"
$logo = Join-Path $root "_extract\aou_logo_final.png"
$mbLogo = "c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\Images\MindBalance_Logo_with_Mandala-removebg-preview.png"
$ui = Join-Path $root "_extract\ui"
$fig = Join-Path $root "_extract\figures"
$hero = "c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\Images\WelcomeBackground-Square.jpg"

function RGB($r, $g, $b) { return $r + ($g * 256) + ($b * 65536) }
$cream = RGB 247 243 238
$white = RGB 255 255 255
$ink = RGB 58 58 58
$brown = RGB 90 70 53
$gold = RGB 196 154 108
$sand = RGB 242 233 222
$muted = RGB 90 90 90

$ppt = New-Object -ComObject PowerPoint.Application
$ppt.Visible = [Microsoft.Office.Core.MsoTriState]::msoTrue
$pres = $ppt.Presentations.Add()
$pres.PageSetup.SlideWidth = 960
$pres.PageSetup.SlideHeight = 540

function Add-Slide {
  $slide = $pres.Slides.Add($pres.Slides.Count + 1, 12)
  $slide.FollowMasterBackground = $false
  $slide.Background.Fill.ForeColor.RGB = $cream
  return $slide
}
function Add-Rect($slide, $l, $t, $w, $h, $color) {
  $s = $slide.Shapes.AddShape(1, $l, $t, $w, $h)
  $s.Fill.ForeColor.RGB = $color
  $s.Line.Visible = 0
  return $s
}
function Add-Text($slide, $l, $t, $w, $h, $text, $size, $color, $bold = $false, $align = 1, $font = "Calibri") {
  $s = $slide.Shapes.AddTextbox(1, $l, $t, $w, $h)
  $s.TextFrame.WordWrap = -1
  $s.TextFrame.AutoSize = 0
  $tr = $s.TextFrame.TextRange
  $tr.Text = $text
  $tr.Font.Name = $font
  $tr.Font.Size = $size
  $tr.Font.Bold = $(if ($bold) { -1 } else { 0 })
  $tr.Font.Color.RGB = $color
  $tr.ParagraphFormat.Alignment = $align
  $s.TextFrame.MarginLeft = 4
  $s.TextFrame.MarginRight = 4
  $s.TextFrame.MarginTop = 2
  $s.TextFrame.MarginBottom = 2
  return $s
}
function Add-Header($slide, $kicker, $title) {
  Add-Rect $slide 0 0 960 8 $gold | Out-Null
  Add-Text $slide 36 18 700 22 $kicker 12 $gold $true 1 | Out-Null
  Add-Text $slide 36 38 880 42 $title 28 $brown $true 1 "Georgia" | Out-Null
}
function Add-Footer($slide, $n) {
  Add-Text $slide 36 508 700 22 "MindBalance  |  TM471-II" 11 $muted $false 1 | Out-Null
  Add-Text $slide 860 508 70 22 "$n" 11 $muted $false 3 | Out-Null
}
function Add-Card($slide, $l, $t, $w, $h, $title, $body) {
  Add-Rect $slide $l $t $w $h $white | Out-Null
  Add-Rect $slide $l $t 6 $h $gold | Out-Null
  Add-Text $slide ($l + 16) ($t + 10) ($w - 28) 28 $title 16 $brown $true 1 | Out-Null
  Add-Text $slide ($l + 16) ($t + 40) ($w - 28) ($h - 50) $body 13 $ink $false 1 | Out-Null
}
function Add-Pic($slide, $path, $l, $t, $w, $h) {
  Add-Type -AssemblyName System.Drawing
  $img = [System.Drawing.Image]::FromFile($path)
  $scale = [Math]::Min($w / $img.Width, $h / $img.Height)
  $pw = $img.Width * $scale
  $ph = $img.Height * $scale
  $img.Dispose()
  $pl = $l + (($w - $pw) / 2)
  $pt = $t + (($h - $ph) / 2)
  $pic = $slide.Shapes.AddPicture($path, 0, -1, $pl, $pt, $pw, $ph)
  return $pic
}

# 1 Title
$s = Add-Slide
Add-Rect $s 0 0 18 540 $brown | Out-Null
Add-Pic $s $logo 48 28 210 78 | Out-Null
Add-Pic $s $hero 640 70 280 400 | Out-Null
Add-Text $s 48 150 530 36 "TM471-II Final Project" 16 $gold $true 1 | Out-Null
Add-Text $s 48 190 540 70 "MindBalance" 48 $brown $true 1 "Georgia" | Out-Null
Add-Text $s 48 268 520 50 "A therapy-support platform with a local AI check-in" 18 $ink $false 1 | Out-Null
Add-Text $s 48 360 500 28 "By Abdo Sekran" 18 $ink $true 1 | Out-Null
Add-Text $s 48 392 500 24 "Supervisor: Dr. Khouloud Samrouth" 16 $muted $false 1 | Out-Null
Add-Text $s 48 420 500 24 "Fall 2025-2026" 16 $muted $false 1 | Out-Null

# 2 Outline
$s = Add-Slide
Add-Header $s "Presentation" "Outline"
$items = @(
  "Chapter 1: Introduction",
  "Chapter 2: Literature Review",
  "Chapter 3: Requirements and Design",
  "Chapter 4: Implementation",
  "Chapter 5: Testing and Ethics",
  "Chapter 6: Results and Discussion",
  "Chapter 7: Conclusion"
)
for ($i = 0; $i -lt $items.Count; $i++) {
  $y = 100 + ($i * 54)
  Add-Rect $s 80 $y 800 44 $white | Out-Null
  Add-Rect $s 80 $y 8 44 $gold | Out-Null
  Add-Text $s 104 ($y + 8) 750 28 $items[$i] 18 $brown $true 1 | Out-Null
}
Add-Footer $s 2

# 3 Introduction
$s = Add-Slide
Add-Header $s "Chapter 1" "Introduction"
Add-Card $s 36 100 430 370 "The problem" "About 1 in 8 people live with a mental-health condition.`r`rCare is often delayed by cost, stigma, and limited specialist time.`r`rExisting tools usually cover one slice only: booking, self-care, or chat.`r`rThe therapist often starts with little structured information."
Add-Card $s 494 100 430 370 "The MindBalance response" "One account for patients, therapists, and administrators.`r`rIntake, matching, booking, mood, journal, breathing, yoga, and community.`r`rSam runs a local text check-in and stores a provisional brief.`r`rThe brief is for the linked therapist to review. It is not a diagnosis."
Add-Footer $s 3

# 4 Literature
$s = Add-Slide
Add-Header $s "Chapter 2" "Literature Review"
Add-Card $s 36 100 430 370 "BetterHelp and Talkspace" "Advantage: remote access to licensed therapists, with matching or messaging.`r`rLimit: paid commercial services, closed workflows, and little self-care between sessions.`r`rThey do not give a student project a local, inspectable check-in."
Add-Card $s 494 100 430 370 "Headspace, Calm, Woebot, Wysa" "Advantage: short practices and chat that can be used without booking a clinician.`r`rLimit: weak crisis handling in published chatbot studies, and cloud storage of sensitive text.`r`rThey do not prepare a therapist brief inside a clinic-style workflow."
Add-Footer $s 4

# 5 Distinction
$s = Add-Slide
Add-Header $s "Chapter 2" "What distinguishes MindBalance"
$points = @(
  @("Approved therapists", "A therapist stays pending until an administrator reviews licence details."),
  @("Care and self-care", "Booking, mood, journal, breathing, yoga, and library share one account."),
  @("Therapist brief", "The check-in is preparation for a linked clinician, not a replacement."),
  @("Local Sam service", "Interview text stays on the local machine, not a commercial model API."),
  @("Limited AI claim", "Reports measure criteria coverage. They do not state a disorder probability."),
  @("Moderated community", "Rooms include blocking, reporting, and administrator review.")
)
for ($i = 0; $i -lt $points.Count; $i++) {
  $col = $i % 3
  $row = [Math]::Floor($i / 3)
  $x = 36 + ($col * 304)
  $y = 108 + ($row * 185)
  Add-Card $s $x $y 290 170 $points[$i][0] $points[$i][1]
}
Add-Footer $s 5

# 6 Users
$s = Add-Slide
Add-Header $s "Chapter 3" "Users"
Add-Card $s 36 108 290 360 "Patient" "Registers and signs in.`r`rCompletes intake and matching.`r`rBooks a slot and uses wellbeing tools.`r`rMay complete an AI check-in."
Add-Card $s 336 108 290 360 "Therapist" "Registers with licence details.`r`rWaits for administrator approval.`r`rSets availability, notes, and homework.`r`rOpens a brief only for a linked client."
Add-Card $s 636 108 288 360 "Administrator" "Approves or rejects therapists.`r`rBans, restores, and views statistics.`r`rReviews reported community messages."
Add-Footer $s 6

# 7 Functional requirements
$s = Add-Slide
Add-Header $s "Chapter 3" "Functional Requirements"
$reqs = @(
  @("Accounts", "Register, log in, reset password"),
  @("Care", "Intake, matching, booking, demo payment"),
  @("Workspace", "Availability, notes, homework, earnings"),
  @("Wellbeing", "Mood, journal, breathing, yoga, library"),
  @("Community", "Threads, rooms, block, report"),
  @("Check-in", "Start, message, end, store report"),
  @("Brief", "Linked therapist reads latest report"),
  @("Admin", "Approve, ban, restore, statistics")
)
for ($i = 0; $i -lt $reqs.Count; $i++) {
  $col = $i % 4
  $row = [Math]::Floor($i / 4)
  $x = 36 + ($col * 228)
  $y = 120 + ($row * 175)
  Add-Rect $s $x $y 214 155 $white | Out-Null
  Add-Rect $s $x $y 214 8 $gold | Out-Null
  Add-Text $s ($x + 12) ($y + 24) 190 36 $reqs[$i][0] 18 $brown $true 1 | Out-Null
  Add-Text $s ($x + 12) ($y + 68) 190 70 $reqs[$i][1] 14 $ink $false 1 | Out-Null
}
Add-Footer $s 7

# 8 Design priorities
$s = Add-Slide
Add-Header $s "Chapter 3" "Security, safety, and inclusion"
Add-Card $s 36 108 290 360 "Security" "Passwords are hashed with BCrypt.`r`rProtected routes require a JWT.`r`rA therapist brief needs approval and an appointment link.`r`rSession revocation is designed, but login does not yet save the session row."
Add-Card $s 336 108 290 360 "Safety" "Sam is a research prototype, not a medical device.`r`rCrisis language is checked before the model replies.`r`rMeasured recall is 70%, so crisis resources stay visible.`r`rNo medication advice and no disorder label for the patient."
Add-Card $s 636 108 288 360 "Inclusion" "Directory filters include language, gender, and price.`r`rSliding-scale minimum is stored for therapists.`r`rWCAG 2.2 is the design target.`r`rKeyboard, contrast, and screen-reader checks are still required."
Add-Footer $s 8

# 9 Use cases
$s = Add-Slide
Add-Header $s "Chapter 3" "Use cases"
Add-Pic $s (Join-Path $fig "fig2_usecases.png") 70 100 820 380 | Out-Null
Add-Footer $s 9

# 10 Activity
$s = Add-Slide
Add-Header $s "Chapter 3" "AI check-in activity"
Add-Pic $s (Join-Path $fig "fig3_checkin.png") 250 92 460 400 | Out-Null
Add-Footer $s 10

# 11 Architecture
$s = Add-Slide
Add-Header $s "Chapter 4" "System architecture"
Add-Pic $s (Join-Path $fig "fig1_architecture.png") 40 100 880 380 | Out-Null
Add-Footer $s 11

# 12 Environment
$s = Add-Slide
Add-Header $s "Chapter 4" "Development Environment"
Add-Card $s 36 108 430 360 "Hardware" "Windows development machine.`r`rIntel Core i7-1355U.`r`rCPU supports AVX2 and not AVX-512.`r`rThat limit mattered when the local model runtime was installed."
Add-Card $s 494 108 430 360 "Software" "Frontend: HTML, CSS, JavaScript.`r`rAPI: ASP.NET Core 8, EF Core, JWT.`r`rDatabase: SQL Server Express, MindBalanceDB.`r`rSam: Python, llama.cpp, quantized GGUF models.`r`rTests: API checks and the Sam pytest suite."
Add-Footer $s 12

# 13 Interfaces
$s = Add-Slide
Add-Header $s "Chapter 4" "Interface Design"
Add-Pic $s (Join-Path $ui "home.png") 36 100 430 250 | Out-Null
Add-Pic $s (Join-Path $ui "breathing.png") 494 100 430 250 | Out-Null
Add-Text $s 36 358 430 24 "Home page" 14 $brown $true 2 | Out-Null
Add-Text $s 494 358 430 24 "Breathing techniques" 14 $brown $true 2 | Out-Null
Add-Text $s 36 400 888 70 "The home page leads to the AI guide and breathing practice. Breathing cards are loaded from the database, with duration, cycle, and a start action." 15 $ink $false 1 | Out-Null
Add-Footer $s 13

# 14 Interfaces 2
$s = Add-Slide
Add-Header $s "Chapter 4" "Interface Design"
Add-Pic $s (Join-Path $ui "yoga.png") 36 100 430 250 | Out-Null
Add-Pic $s (Join-Path $ui "therapy.png") 494 100 430 250 | Out-Null
Add-Text $s 36 358 430 24 "Yoga catalogue" 14 $brown $true 2 | Out-Null
Add-Text $s 494 358 430 24 "Therapist directory" 14 $brown $true 2 | Out-Null
Add-Text $s 36 400 888 70 "Yoga levels can be filtered by category and difficulty. The directory filters by language, gender, and price. The local database currently has no approved therapist, so the list is empty." 15 $ink $false 1 | Out-Null
Add-Footer $s 14

# 15 AI guide
$s = Add-Slide
Add-Header $s "Chapter 4" "AI Guide interface"
Add-Pic $s (Join-Path $ui "aiguide.png") 70 100 520 340 | Out-Null
Add-Card $s 610 120 310 300 "Check-in path" "The signed-in patient starts a Sam session through the API.`r`rEach message is checked before a reply.`r`rEnding the session stores the report for therapist review."
Add-Footer $s 15

# 16 Database
$s = Add-Slide
Add-Header $s "Chapter 4" "Database Design"
Add-Pic $s (Join-Path $fig "fig4_database.png") 40 100 880 360 | Out-Null
Add-Footer $s 16

# 17 Implementation issues
$s = Add-Slide
Add-Header $s "Chapter 4" "Implementation issues and uncertainty"
Add-Card $s 36 108 290 360 "Database host" "The new SQL Server Express instance started empty.`r`rThe schema script, connection string, and table check had to be done together before registration could succeed."
Add-Card $s 336 108 290 360 "Local model runtime" "Prebuilt llama.cpp packages crashed on this CPU.`r`rA CPU build without AVX-512 was required before the GGUF models could load and generate."
Add-Card $s 636 108 288 360 "What stayed uncertain" "A fluent reply is not proof of a correct brief.`r`rPayment is a demonstration record.`r`rLogin still does not persist the session row."
Add-Footer $s 17

# 18 Testing
$s = Add-Slide
Add-Header $s "Chapter 5" "Testing strategy and working features"
Add-Card $s 36 108 430 360 "Strategy" "Schema tests on SQL Server Express.`r`rAPI tests for registration, login, and check-in storage.`r`rSam pytest suite: 36 passed, 1 expected failure.`r`rModel load was accepted only after real generation.`r`rBrowser login was not completed in the automated run."
Add-Card $s 494 108 430 360 "Working results" "24 tables and seed catalogue created.`r`rPatient registration and token login worked.`r`rCheck-in start, message, end, and report storage worked.`r`rThe stored test report had risk level low.`r`rThat confirms integration, not clinical accuracy."
Add-Footer $s 18

# 19 Results
$s = Add-Slide
Add-Header $s "Chapter 6" "Results"
$rows = @(
  "OOD assessor top-1: 0.76, versus 0.22 for keyword rules",
  "OOD criteria F1: 0.59 on a small fictional set",
  "Crisis holdout: 21 of 30 detected, 12 of 100 false alarms",
  "Original 99% crisis target was not met",
  "Software goals are stronger than clinical claims"
)
for ($i = 0; $i -lt $rows.Count; $i++) {
  $y = 108 + ($i * 70)
  Add-Rect $s 70 $y 820 56 $white | Out-Null
  Add-Rect $s 70 $y 8 56 $gold | Out-Null
  Add-Text $s 96 ($y + 14) 770 30 $rows[$i] 18 $ink $false 1 | Out-Null
}
Add-Footer $s 19

# 20 Ethics
$s = Add-Slide
Add-Header $s "Chapter 5" "Social, legal, and ethical issues"
Add-Card $s 36 108 290 360 "Social" "Community rooms need real moderation.`r`rA local model excludes users with weak devices.`r`rThe AI check-in must not become the only door to help."
Add-Card $s 336 108 290 360 "Legal" "Check-in text is sensitive personal data.`r`rDeletion, retention, and a privacy notice are still incomplete.`r`rDemo payment is not a real card transaction."
Add-Card $s 636 108 288 360 "Ethical" "A calm reply can be mistaken for clinical authority.`r`rCrisis detection is not reliable enough to stand alone.`r`rNo real patient interviews were collected."
Add-Footer $s 20

# 21 Future work
$s = Add-Slide
Add-Header $s "Chapter 6" "Further work"
$future = @(
  "Improve the crisis guard and keep a new holdout unused during tuning.",
  "Save and revoke session rows, and encrypt stored reports.",
  "Audit the main pages against WCAG 2.2.",
  "Replace or remove demonstration payment.",
  "Run a usability study only after those controls, and a clinical study only with ethics approval."
)
for ($i = 0; $i -lt $future.Count; $i++) {
  $y = 108 + ($i * 72)
  Add-Rect $s 70 $y 820 58 $white | Out-Null
  Add-Text $s 90 ($y + 14) 40 30 ("0" + ($i + 1)) 18 $gold $true 1 | Out-Null
  Add-Text $s 140 ($y + 12) 720 36 $future[$i] 16 $ink $false 1 | Out-Null
}
Add-Footer $s 21

# 22 Conclusion
$s = Add-Slide
Add-Header $s "Chapter 7" "Conclusion"
Add-Card $s 36 108 430 360 "Problem addressed" "People who need support often face delay, cost, and a split between self-care apps and therapy booking.`r`rClinicians often meet a new patient with little structured information."
Add-Card $s 494 108 430 360 "What the project delivers" "MindBalance joins care, self-care, and administration in one system.`r`rSam can prepare a local provisional brief.`r`rThe prototype is an academic result. It is not ready to be offered as care."
Add-Footer $s 22

# 23 Thank you
$s = Add-Slide
Add-Rect $s 0 0 960 540 $cream | Out-Null
Add-Pic $s $logo 375 70 210 78 | Out-Null
Add-Text $s 80 200 800 70 "Thank you" 48 $brown $true 2 "Georgia" | Out-Null
Add-Text $s 80 280 800 36 "Abdo Sekran" 22 $ink $true 2 | Out-Null
Add-Text $s 80 324 800 28 "MindBalance  |  TM471-II" 16 $muted $false 2 | Out-Null
Add-Text $s 80 370 800 28 "Questions" 16 $gold $true 2 | Out-Null

if (Test-Path $out) { Remove-Item $out -Force }
$pres.SaveAs($out)
Write-Output ("Saved " + $out)
Write-Output ("Slides " + $pres.Slides.Count)
$pres.Close()
$ppt.Quit()
