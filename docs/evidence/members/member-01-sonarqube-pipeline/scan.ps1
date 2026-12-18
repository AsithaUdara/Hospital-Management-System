<#
.SYNOPSIS
  SAST pipeline step: runs SonarScanner for .NET against a local SonarQube server.

.DESCRIPTION
  begin -> restore -> build -> end, for HospitalManagementSystemMVC.sln.
  The token is read from the SONAR_TOKEN environment variable and is never written to disk.
  A run record (branch, commit, date, versions) and the build log are written next to this script (Member 1's evidence folder).

.EXAMPLE
  $env:SONAR_TOKEN = '<project token from SonarQube>'   # set in your own terminal only
  .\docs\evidence\members\member-01-sonarqube-pipeline\scan.ps1   # from the repository root
#>
param(
    [string]$HostUrl    = 'http://localhost:9000',
    [string]$ProjectKey = 'Hospital-Management-System',
    [string]$Solution   = 'HospitalManagementSystemMVC.sln'
)

$ErrorActionPreference = 'Stop'
# The script lives in docs/evidence/members/member-01-sonarqube-pipeline; build from the repository root.
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..\..')).Path
if (-not (Test-Path (Join-Path $repoRoot 'HospitalManagementSystemMVC.sln'))) { throw "Repository root not found at $repoRoot" }
Set-Location -Path $repoRoot

# --- Pre-checks -------------------------------------------------------------
if ([string]::IsNullOrWhiteSpace($env:SONAR_TOKEN)) {
    throw 'SONAR_TOKEN is not set. Run: $env:SONAR_TOKEN = ''<token>''  (do not commit it).'
}
if (-not (Get-Command dotnet-sonarscanner -ErrorAction SilentlyContinue)) {
    throw 'dotnet-sonarscanner not found. Run: dotnet tool install --global dotnet-sonarscanner'
}
try {
    $status = Invoke-RestMethod -Uri "$HostUrl/api/system/status" -TimeoutSec 10
} catch {
    throw "SonarQube is not reachable at $HostUrl. Start it with C:\sonarqube\bin\windows-x86-64\StartSonar.bat"
}
if ($status.status -ne 'UP') { throw "SonarQube status is '$($status.status)', expected 'UP'." }

$dirty = git status --porcelain --untracked-files=no
if ($dirty) { Write-Warning "Tracked files have uncommitted changes; the scan will not match the recorded commit exactly." }

# --- Run metadata -----------------------------------------------------------
$branch  = (git rev-parse --abbrev-ref HEAD).Trim()
$commit  = (git rev-parse HEAD).Trim()
$started = Get-Date -Format 'yyyy-MM-dd HH:mm:ss zzz'
$evidence = $PSScriptRoot
New-Item -ItemType Directory -Force -Path $evidence | Out-Null
$buildLog = Join-Path $evidence 'dotnet-build.txt'

# Third-party libraries, the vendored Bootswatch theme (bootstats.css, SQ-004 false positive, RP-14),
# build output and local scratch projects are not our code.
$exclusions = '**/wwwroot/lib/**,**/wwwroot/css/bootstats.css,**/bin/**,**/obj/**,_tmp_*/**,.sonarqube/**'

# --- Pipeline ---------------------------------------------------------------
# Community Build analyses the main branch only, so no sonar.branch.name is passed.
dotnet-sonarscanner begin `
    /k:"$ProjectKey" `
    /d:sonar.host.url="$HostUrl" `
    /d:sonar.token="$env:SONAR_TOKEN" `
    /d:sonar.exclusions="$exclusions" `
    /d:sonar.scm.provider=git `
    /v:"$commit"
if ($LASTEXITCODE -ne 0) { throw "sonarscanner begin failed ($LASTEXITCODE)" }

dotnet restore $Solution
if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed ($LASTEXITCODE)" }

$buildOutput = dotnet build $Solution --no-restore --no-incremental -c Release 2>&1 | ForEach-Object { "$_" }
$buildExit = $LASTEXITCODE
$buildOutput | Write-Host
$buildOutput | Set-Content -Path $buildLog -Encoding utf8
if ($buildExit -ne 0) { throw "dotnet build failed ($buildExit); see $buildLog" }

dotnet-sonarscanner end /d:sonar.token="$env:SONAR_TOKEN"
if ($LASTEXITCODE -ne 0) { throw "sonarscanner end failed ($LASTEXITCODE)" }

# --- Run record -------------------------------------------------------------
$scannerVersion = ((dotnet tool list -g | Select-String 'dotnet-sonarscanner') -split '\s+')[1]
$record = @"
SonarQube scan run record
-------------------------
Date (start)      : $started
Git branch        : $branch
Commit SHA        : $commit
SonarQube server  : $HostUrl (version $($status.version), Community Build)
Project key       : $ProjectKey
Scanner           : dotnet-sonarscanner $scannerVersion
.NET SDK          : $((dotnet --version).Trim())
Solution          : $Solution (Release build)
Exclusions        : $exclusions
Coverage          : not collected (no test project in the solution)
Quality Gate      : read the real status from the dashboard: $HostUrl/dashboard?id=$ProjectKey
"@
$record | Set-Content -Path (Join-Path $evidence 'scan-run.txt') -Encoding utf8
Write-Host "`n$record"
