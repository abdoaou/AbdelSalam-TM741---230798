$ErrorActionPreference = "Stop"
$root = "c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo"
$src = Join-Path $root "_extract\report_source.txt"
$fig = Join-Path $root "_extract\figures"
$out = Join-Path $root "Report-MindBalance-TM471-II.docx"

$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
$doc = $word.Documents.Add()

$doc.PageSetup.LeftMargin = 113.75
$doc.PageSetup.RightMargin = 85.05
$doc.PageSetup.TopMargin = 85.05
$doc.PageSetup.BottomMargin = 85.05

$normal = $doc.Styles.Item("Normal")
$normal.Font.Name = "Calibri"
$normal.Font.Size = 11
$normal.ParagraphFormat.LineSpacingRule = 1
$normal.ParagraphFormat.SpaceAfter = 8
$normal.ParagraphFormat.SpaceBefore = 0

$h1 = $doc.Styles.Item("Heading 1")
$h1.Font.Name = "Calibri Light"
$h1.Font.Size = 16
$h1.Font.Bold = $false
$h1.Font.Color = 0
$h1.ParagraphFormat.SpaceBefore = 12
$h1.ParagraphFormat.SpaceAfter = 8

$h2 = $doc.Styles.Item("Heading 2")
$h2.Font.Name = "Calibri Light"
$h2.Font.Size = 13
$h2.Font.Bold = $false
$h2.Font.Color = 0

$h3 = $doc.Styles.Item("Heading 3")
$h3.Font.Name = "Calibri"
$h3.Font.Size = 12
$h3.Font.Bold = $true
$h3.Font.Color = 0

function Add-Para([string]$text, [string]$style, [int]$align = 0, [int]$size = 0, [bool]$bold = $false) {
  $p = $doc.Paragraphs.Add()
  $p.Range.Text = $text
  $p.Range.Style = $style
  $p.Alignment = $align
  if ($size -gt 0) { $p.Range.Font.Size = $size }
  if ($bold) { $p.Range.Font.Bold = $true }
  $p.Range.InsertParagraphAfter() | Out-Null
}

# Cover, matching the sample report layout
1..6 | ForEach-Object { Add-Para "" "Normal" 1 }
Add-Para "MindBalance: A Therapy-Support Platform with a Local AI Check-in" "Normal" 1 20 $true
Add-Para "TM471-II Final Project Report" "Normal" 1 14 $false
Add-Para "" "Normal" 1
Add-Para "Abdo Sekran" "Normal" 1 14 $false
Add-Para "Student ID: ____________________" "Normal" 1 12 $false
Add-Para "Dr Khouloud Samrouth" "Normal" 1 12 $false
Add-Para "" "Normal" 1
Add-Para "Academic Year 25-26" "Normal" 1 12 $false
$doc.Paragraphs.Last.Range.InsertBreak(7) | Out-Null

$lines = Get-Content -Path $src -Encoding UTF8
$tableRows = New-Object System.Collections.Generic.List[object]

function Flush-Table {
  if ($tableRows.Count -eq 0) { return }
  $rows = $tableRows.Count
  $cols = $tableRows[0].Count
  $range = $doc.Paragraphs.Last.Range
  $table = $doc.Tables.Add($range, $rows, $cols)
  $table.Borders.Enable = $true
  for ($r = 0; $r -lt $rows; $r++) {
    for ($c = 0; $c -lt $cols; $c++) {
      $table.Cell($r + 1, $c + 1).Range.Text = [string]$tableRows[$r][$c]
      $table.Cell($r + 1, $c + 1).Range.Font.Name = "Calibri"
      $table.Cell($r + 1, $c + 1).Range.Font.Size = 10
      if ($r -eq 0) { $table.Cell($r + 1, $c + 1).Range.Font.Bold = $true }
    }
  }
  $tableRows.Clear()
  $doc.Paragraphs.Add() | Out-Null
}

foreach ($line in $lines) {
  if ([string]::IsNullOrWhiteSpace($line)) { continue }
  if ($line.StartsWith("T|")) {
    $tableRows.Add($line.Substring(2).Split("||")) | Out-Null
    continue
  } else {
    Flush-Table
  }

  if ($line.StartsWith("H1|")) {
    if ($doc.Paragraphs.Count -gt 12) { $doc.Paragraphs.Last.Range.InsertBreak(7) | Out-Null }
    Add-Para $line.Substring(3) "Heading 1"
  } elseif ($line.StartsWith("H2|")) {
    Add-Para $line.Substring(3) "Heading 2"
  } elseif ($line.StartsWith("H3|")) {
    Add-Para $line.Substring(3) "Heading 3"
  } elseif ($line.StartsWith("P|")) {
    Add-Para $line.Substring(2) "Normal"
  } elseif ($line.StartsWith("F|")) {
    $parts = $line.Substring(2).Split("|")
    $path = Join-Path $fig $parts[0]
    $p = $doc.Paragraphs.Add()
    $p.Alignment = 1
    $shape = $p.Range.InlineShapes.AddPicture($path)
    $shape.Width = 430
    $p.Range.InsertParagraphAfter() | Out-Null
    Add-Para $parts[1] "Normal" 1 10 $false
  }
}
Flush-Table

# Table of contents after the cover, before Abstract: insert at start of Abstract
$abstract = $null
foreach ($p in $doc.Paragraphs) {
  if ($p.Range.Text.Trim() -eq "Abstract") { $abstract = $p; break }
}
if ($abstract -ne $null) {
  $tocRange = $abstract.Range
  $tocRange.Collapse(1)
  $tocRange.InsertBreak(7) | Out-Null
  $tocRange.InsertBefore("Table of Contents`r")
  $tocPara = $doc.Paragraphs | Where-Object { $_.Range.Text.Trim() -eq "Table of Contents" } | Select-Object -First 1
  if ($tocPara -ne $null) { $tocPara.Range.Style = "Heading 1" }
  $insertAt = $tocPara.Range
  $insertAt.Collapse(0)
  $doc.TablesOfContents.Add($insertAt, $true, 1, 2) | Out-Null
}

foreach ($toc in $doc.TablesOfContents) { $toc.Update() }
$doc.Fields.Update() | Out-Null

if (Test-Path $out) { Remove-Item $out -Force }
$doc.SaveAs([ref]$out, [ref]16)
$pages = $doc.ComputeStatistics(2)
$words = $doc.ComputeStatistics(0)
$doc.Close($false)
$word.Quit()
[System.Runtime.Interopservices.Marshal]::ReleaseComObject($word) | Out-Null
Write-Output "Saved $out"
Write-Output "Pages $pages"
Write-Output "Words $words"
