$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$outPath = Join-Path $PSScriptRoot 'Phase3-Output03-SAST-Code-Review.docx'
if (Test-Path $outPath) { Remove-Item $outPath -Force }

function Escape-Xml([string]$s) {
  if ($null -eq $s) { return '' }
  return ($s -replace '&', '&amp;' -replace '<', '&lt;' -replace '>', '&gt;' -replace '"', '&quot;')
}
function New-DocParagraph([string]$text) {
  return "<w:p><w:r><w:t xml:space=`"preserve`">$(Escape-Xml $text)</w:t></w:r></w:p>"
}
function New-DocHeading([string]$text, [int]$level) {
  return "<w:p><w:pPr><w:pStyle w:val=`"Heading$level`"/></w:pPr><w:r><w:t>$(Escape-Xml $text)</w:t></w:r></w:p>"
}
function New-DocCell([string]$text, [bool]$bold = $false) {
  $rPr = if ($bold) { '<w:rPr><w:b/></w:rPr>' } else { '' }
  return "<w:tc><w:tcPr><w:tcW w:w=`"1400`" w:type=`"dxa`"/></w:tcPr><w:p><w:r>$rPr<w:t xml:space=`"preserve`">$(Escape-Xml $text)</w:t></w:r></w:p></w:tc>"
}

$rows = @(
  @('SQ-001', 'csharpsquid:S2306', 'BLOCKER', 'AuditSaveChangesInterceptor.cs:268', 'Confirmed', 'Maintainability; low security impact', 'Rename parameter async to isAsync.'),
  @('SQ-002', 'csharpsquid:S2306', 'BLOCKER', 'AuditSaveChangesInterceptor.cs:182', 'Confirmed', 'Maintainability', 'Rename parameter to isAsync.'),
  @('SQ-003', 'csharpsquid:S2306', 'BLOCKER', 'AuditSaveChangesInterceptor.cs:117', 'Confirmed', 'Maintainability', 'Rename parameter to isAsync.'),
  @('SQ-004', 'css:S9424', 'BLOCKER', 'wwwroot/css/bootstats.css:9766', 'False Positive', 'Vendor/generated CSS noise', 'Do not edit vendor CSS; optionally exclude from analysis.'),
  @('SQ-005', 'javascript:S2703', 'BLOCKER', 'wwwroot/js/Doctors.js:8', 'Confirmed', 'Reliability — implicit global', 'Declare with let/const/var.'),
  @('SQ-006', 'javascript:S2703', 'BLOCKER', 'wwwroot/js/Patient.js:7', 'Confirmed', 'Reliability — implicit global', 'Declare with let/const/var.'),
  @('SQ-007', 'javascript:S2703', 'BLOCKER', 'wwwroot/js/Department.js:7', 'Confirmed', 'Reliability — implicit global', 'Declare with let/const/var.'),
  @('SQ-008', 'external_roslyn:CS8618', 'MAJOR', 'Models/Patient.cs:26', 'Confirmed', 'Null-safety / maintainability', 'Initialize collection or mark nullable/required.'),
  @('SQ-009', 'external_roslyn:CS8618', 'MAJOR', 'Models/Patient.cs:24', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-010', 'external_roslyn:CS8618', 'MAJOR', 'Models/Patient.cs:22', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-011', 'external_roslyn:CS8618', 'MAJOR', 'Models/Patient.cs:20', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-012', 'external_roslyn:CS8618', 'MAJOR', 'Models/Patient.cs:17', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-013', 'external_roslyn:CS8618', 'MAJOR', 'Models/Patient.cs:13', 'Confirmed', 'Null-safety / maintainability', 'Use required or ctor init.'),
  @('SQ-014', 'external_roslyn:CS8618', 'MAJOR', 'Models/Patient.cs:19', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-015', 'external_roslyn:CS8618', 'MAJOR', 'Models/Doctor.cs:35', 'Confirmed', 'Null-safety / maintainability', 'Initialize or mark nullable.'),
  @('SQ-016', 'external_roslyn:CS8618', 'MAJOR', 'Models/Doctor.cs:30', 'Confirmed', 'Null-safety / maintainability', 'Initialize collection in ctor.'),
  @('SQ-017', 'external_roslyn:CS8618', 'MAJOR', 'Models/Doctor.cs:21', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-018', 'external_roslyn:CS8618', 'MAJOR', 'Models/Doctor.cs:19', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-019', 'external_roslyn:CS8618', 'MAJOR', 'Models/Doctor.cs:17', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-020', 'external_roslyn:CS8618', 'MAJOR', 'Models/Doctor.cs:15', 'Confirmed', 'Null-safety / maintainability', 'Use required or ctor init.'),
  @('SQ-021', 'external_roslyn:CS8618', 'MAJOR', 'Models/Department.cs:15', 'Confirmed', 'Null-safety / maintainability', 'Initialize collection in ctor.'),
  @('SQ-022', 'external_roslyn:CS8618', 'MAJOR', 'Models/Department.cs:13', 'Confirmed', 'Null-safety / maintainability', 'Use required or ctor init.'),
  @('SQ-023', 'external_roslyn:CS8618', 'MAJOR', 'Models/Appointment.cs:28', 'Confirmed', 'Null-safety / maintainability', 'Use string? or required.'),
  @('SQ-024', 'external_roslyn:CS8618', 'MAJOR', 'Models/Appointment.cs:20', 'Confirmed', 'Null-safety / maintainability', 'Mark nullable or ensure loaded.'),
  @('SQ-025', 'external_roslyn:CS8618', 'MAJOR', 'Models/Appointment.cs:16', 'Confirmed', 'Null-safety / maintainability', 'Mark nullable or ensure loaded.'),
  @('SQ-026', 'external_roslyn:CS8618', 'MAJOR', 'ViewModel/AppointmentVM.cs:12', 'Confirmed', 'Null-safety / maintainability', 'Initialize SelectList in ctor.'),
  @('SQ-027', 'external_roslyn:CS8618', 'MAJOR', 'ViewModel/AppointmentVM.cs:10', 'Confirmed', 'Null-safety / maintainability', 'Initialize SelectList in ctor.'),
  @('SQ-028', 'external_roslyn:CS8618', 'MAJOR', 'ViewModel/AppointmentVM.cs:8', 'Confirmed', 'Null-safety / maintainability', 'Initialize or mark required.'),
  @('SQ-029', 'external_roslyn:CS8618', 'MAJOR', 'ViewModel/DashboardVM.cs:12', 'Confirmed', 'Null-safety / maintainability', 'Initialize list (= new()).'),
  @('SQ-030', 'csharpsquid:S6966', 'MAJOR', 'Program.cs:256', 'Confirmed', 'Reliability — sync host Run', 'Use await app.RunAsync().'),
  @('SQ-031', 'external_roslyn:CS8981', 'MAJOR', 'Migrations/...creatingtablestodb.cs:8', 'False Positive', 'EF scaffolded migration naming', 'Leave name; renaming breaks history.'),
  @('SQ-032', 'csharpsquid:S6966', 'MAJOR', 'AuditSaveChangesInterceptor.cs:234', 'Confirmed', 'Reliability — sync-over-async', 'Await RollbackAsync.'),
  @('SQ-033', 'csharpsquid:S6966', 'MAJOR', 'AuditSaveChangesInterceptor.cs:218', 'Confirmed', 'Reliability — sync-over-async', 'Await CommitAsync.'),
  @('SQ-034', 'csharpsquid:S6966', 'MAJOR', 'AuditSaveChangesInterceptor.cs:207', 'Confirmed', 'Reliability — sync-over-async', 'Await SaveChangesAsync.'),
  @('SQ-035', 'csharpsquid:S6966', 'MAJOR', 'AuditSaveChangesInterceptor.cs:176', 'Confirmed', 'Reliability — sync-over-async', 'Await BeginTransactionAsync.'),
  @('SQ-036', 'csharpsquid:S6966', 'MAJOR', 'AuditSaveChangesInterceptor.cs:287', 'Confirmed', 'Reliability — sync-over-async', 'Await RollbackAsync.'),
  @('SQ-037', 'external_roslyn:CS8603', 'MAJOR', 'RepositoryClass.cs:34', 'Confirmed', 'Reliability — possible NRE', 'Return T? or throw NotFound.'),
  @('SQ-038', 'Web:S9379', 'MAJOR', 'LoginWithRecoveryCode.cshtml:15', 'Needs Review', 'A11y vs auth UX trade-off', 'Keep for OTP UX or remove for strict a11y; document.'),
  @('SQ-039', 'Web:S9379', 'MAJOR', 'LoginWith2fa.cshtml:15', 'Needs Review', 'A11y vs auth UX trade-off', 'Same as SQ-038 — intentional for 2FA.'),
  @('SQ-040', 'Web:InputWithoutLabelCheck', 'MAJOR', 'ChangePassword.cshtml:28', 'Confirmed', 'Accessibility — label/id mismatch', 'Align asp-for/id; or aria-labelledby.'),
  @('SQ-041', 'Web:S6840', 'MAJOR', 'Register.cshtml:66', 'Confirmed', 'Security/UX — password managers', 'Set correct autocomplete values.'),
  @('SQ-042', 'Web:S5256', 'MAJOR', 'Admin/Dashboard/Index.cshtml:41', 'Confirmed', 'Accessibility — missing th headers', 'Change thead td to th.'),
  @('SQ-043', 'external_roslyn:ASP0015', 'INFO', 'Program.cs:53', 'Confirmed', 'Style only — low impact', 'Optional typed header API; defer.'),
  @('SQ-044', 'external_roslyn:ASP0025', 'INFO', 'Program.cs:185', 'Confirmed', 'Style/modernization', 'Optional AddAuthorizationBuilder; defer.'),
  @('SQ-045', 'external_roslyn:ASP0015', 'INFO', 'SecurityHeadersMiddleware.cs:37', 'Confirmed', 'Style only; headers OK', 'Optional typed API; defer.'),
  @('SQ-046', 'external_roslyn:ASP0015', 'INFO', 'SecurityHeadersMiddleware.cs:35', 'Confirmed', 'Style only', 'Optional typed API; defer.'),
  @('SQ-047', 'external_roslyn:ASP0015', 'INFO', 'SecurityHeadersMiddleware.cs:22', 'Confirmed', 'Style only', 'Optional typed API; defer.'),
  @('SQ-048', 'external_roslyn:CA1861', 'INFO', 'Migrations/...AddAuditLog.cs:38', 'Confirmed', 'Micro-perf / style', 'Defer.'),
  @('SQ-049', 'external_roslyn:CA1861', 'INFO', 'RepositoryClass.cs:28', 'Confirmed', 'Micro-perf / style', 'Cache separator as static readonly if optimizing.'),
  @('SQ-050', 'external_roslyn:CA1861', 'INFO', 'RepositoryClass.cs:43', 'Confirmed', 'Micro-perf / style', 'Same as SQ-049.')
)

$confirmed = @($rows | Where-Object { $_[4] -eq 'Confirmed' }).Count
$fp = @($rows | Where-Object { $_[4] -eq 'False Positive' }).Count
$nr = @($rows | Where-Object { $_[4] -eq 'Needs Review' }).Count

$sb = New-Object System.Text.StringBuilder
[void]$sb.Append('<?xml version="1.0" encoding="UTF-8" standalone="yes"?>')
[void]$sb.Append('<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body>')
[void]$sb.Append((New-DocHeading 'Phase 3 - Output 03: SAST Code Review (SonarCloud)' 1))
[void]$sb.Append((New-DocParagraph 'Application: SIMS Hospital Management System (ASP.NET Core 8 MVC)'))
[void]$sb.Append((New-DocParagraph 'Role: Member 2 - finding classification / code review'))
[void]$sb.Append((New-DocParagraph 'Reviewer: Udara (acting Member 2 for deliverable completion)'))
[void]$sb.Append((New-DocParagraph 'Review date: 2026-12-18'))
[void]$sb.Append((New-DocParagraph 'Source: docs/evidence/sonarqube/sonar-issues.csv (SQ-001 ... SQ-050)'))
[void]$sb.Append((New-DocParagraph 'Baseline: docs/secure-coding-scans from dev @ 31b62c0; CI commit 6c5fd14; Actions run #5 success; Quality Gate OK.'))
[void]$sb.Append((New-DocParagraph 'Course rule: analyse and prioritise findings; fixing every issue is not required.'))

[void]$sb.Append((New-DocHeading '1. Purpose and scope' 2))
[void]$sb.Append((New-DocParagraph 'This Output 03 report classifies each SonarCloud issue from Udara Output 01 without inventing findings. Decisions: Confirmed, False Positive, or Needs Review. Impact and remediation support Member 5 action planning.'))

[void]$sb.Append((New-DocHeading '2. Summary of review decisions' 2))
[void]$sb.Append((New-DocParagraph "Total findings reviewed: 50"))
[void]$sb.Append((New-DocParagraph "Confirmed: $confirmed"))
[void]$sb.Append((New-DocParagraph "False Positive: $fp"))
[void]$sb.Append((New-DocParagraph "Needs Review: $nr"))
[void]$sb.Append((New-DocParagraph 'Sonar vulnerabilities: 0. Security hotspots: 0. Bugs (Sonar type): 3. Most items are code smells / maintainability / accessibility.'))

[void]$sb.Append((New-DocHeading '3. Priority themes for remediation (Member 5)' 2))
[void]$sb.Append((New-DocParagraph 'P1 (soon, low effort): SQ-005-SQ-007 (JS globals); SQ-042 (table th); SQ-040 (password label/id); SQ-041 (autocomplete).'))
[void]$sb.Append((New-DocParagraph 'P2 (reliability): SQ-030, SQ-032-SQ-036 (async APIs); SQ-037 (nullable repository return).'))
[void]$sb.Append((New-DocParagraph 'P3 (maintainability batch): SQ-001-SQ-003 (rename async param); SQ-008-SQ-029 (nullable models/VMs).'))
[void]$sb.Append((New-DocParagraph 'Defer / accept: SQ-004, SQ-031 (FP); SQ-038-SQ-039 (Needs Review - 2FA autofocus); SQ-043-SQ-050 (INFO style).'))

[void]$sb.Append((New-DocHeading '4. Finding review table' 2))
[void]$sb.Append((New-DocParagraph 'Columns: Finding ID, Rule, Severity, File/Line, Decision, Impact, Remediation.'))

[void]$sb.Append('<w:tbl><w:tblPr><w:tblW w:w="9000" w:type="dxa"/><w:tblBorders><w:top w:val="single" w:sz="4"/><w:left w:val="single" w:sz="4"/><w:bottom w:val="single" w:sz="4"/><w:right w:val="single" w:sz="4"/><w:insideH w:val="single" w:sz="4"/><w:insideV w:val="single" w:sz="4"/></w:tblBorders></w:tblPr>')
$headers = @('Finding ID', 'Rule', 'Severity', 'File / Line', 'Decision', 'Impact', 'Remediation')
[void]$sb.Append('<w:tr>')
foreach ($h in $headers) { [void]$sb.Append((New-DocCell $h $true)) }
[void]$sb.Append('</w:tr>')
foreach ($r in $rows) {
  [void]$sb.Append('<w:tr>')
  for ($i = 0; $i -lt 7; $i++) { [void]$sb.Append((New-DocCell ([string]$r[$i]))) }
  [void]$sb.Append('</w:tr>')
}
[void]$sb.Append('</w:tbl>')

[void]$sb.Append((New-DocHeading '5. False positives and accepted risks (documented, not deleted)' 2))
[void]$sb.Append((New-DocParagraph 'SQ-004: Vendor/generated bootstats.css parser warning. Documented FP; do not edit vendor CSS.'))
[void]$sb.Append((New-DocParagraph 'SQ-031: EF Core scaffolded migration type name. Documented FP for remediation (rename breaks history).'))
[void]$sb.Append((New-DocParagraph 'SQ-038 / SQ-039: autofocus on 2FA/recovery inputs is intentional for sign-in UX. Needs Review - accept for usability or remove for strict a11y.'))

[void]$sb.Append((New-DocHeading '6. Member 2 deliverables checklist' 2))
[void]$sb.Append((New-DocParagraph '[x] Used only Udara Output 01 Sonar project/export (no second project).'))
[void]$sb.Append((New-DocParagraph '[x] Finding IDs SQ-001 ... SQ-050 retained.'))
[void]$sb.Append((New-DocParagraph '[x] Each finding has Decision, Impact, Remediation.'))
[void]$sb.Append((New-DocParagraph '[x] False positives documented (not deleted from Sonar).'))
[void]$sb.Append((New-DocParagraph '[x] Not required to fix all issues before handoff.'))
[void]$sb.Append((New-DocParagraph '[x] Handoff to Member 5: Section 3 priorities + review table.'))

[void]$sb.Append((New-DocHeading '7. Evidence references' 2))
[void]$sb.Append((New-DocParagraph 'docs/evidence/sonarqube/sonar-how-we-scanned.md'))
[void]$sb.Append((New-DocParagraph 'docs/evidence/sonarqube/sonar-issues.csv'))
[void]$sb.Append((New-DocParagraph 'docs/evidence/sonarqube/sonar-dashboard.png'))
[void]$sb.Append((New-DocParagraph 'docs/evidence/sonarqube/sonar-actions-success.png'))
[void]$sb.Append((New-DocParagraph 'https://github.com/AsithaUdara/Hospital-Management-System/actions/runs/50269069848'))
[void]$sb.Append((New-DocParagraph 'https://sonarcloud.io/project/overview?id=AsithaUdara_Hospital-Management-System'))

[void]$sb.Append('<w:sectPr><w:pgSz w:w="16838" w:h="11906" w:orient="landscape"/><w:pgMar w:top="720" w:right="720" w:bottom="720" w:left="720"/></w:sectPr>')
[void]$sb.Append('</w:body></w:document>')

$contentTypes = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/><Override PartName="/word/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"/></Types>'
$rels = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/></Relationships>'
$docRels = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/></Relationships>'
$styles = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:styles xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:style w:type="paragraph" w:styleId="Normal" w:default="1"><w:name w:val="Normal"/><w:qFormat/></w:style>
  <w:style w:type="paragraph" w:styleId="Heading1"><w:name w:val="heading 1"/><w:basedOn w:val="Normal"/><w:qFormat/><w:rPr><w:b/><w:sz w:val="32"/></w:rPr></w:style>
  <w:style w:type="paragraph" w:styleId="Heading2"><w:name w:val="heading 2"/><w:basedOn w:val="Normal"/><w:qFormat/><w:rPr><w:b/><w:sz w:val="26"/></w:rPr></w:style>
</w:styles>
'@

$tmp = Join-Path $env:TEMP ('docxbuild-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path "$tmp\_rels", "$tmp\word\_rels" -Force | Out-Null
$utf8 = New-Object System.Text.UTF8Encoding $false
[System.IO.File]::WriteAllText("$tmp\[Content_Types].xml", $contentTypes, $utf8)
[System.IO.File]::WriteAllText("$tmp\_rels\.rels", $rels, $utf8)
[System.IO.File]::WriteAllText("$tmp\word\document.xml", $sb.ToString(), $utf8)
[System.IO.File]::WriteAllText("$tmp\word\_rels\document.xml.rels", $docRels, $utf8)
[System.IO.File]::WriteAllText("$tmp\word\styles.xml", $styles, $utf8)

[System.IO.Compression.ZipFile]::CreateFromDirectory($tmp, $outPath)
Remove-Item $tmp -Recurse -Force
Write-Output "Wrote $outPath ($((Get-Item $outPath).Length) bytes)"
