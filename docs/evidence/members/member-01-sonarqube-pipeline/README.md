# Member 1: SonarQube CI/CD pipeline and SAST scan

Status: done (2026-12-18).

Deliverable: Output 01, SonarQube CI/CD Pipeline Configuration & Execution Evidence.

| File | What it is |
|---|---|
| [`../../../../.github/workflows/sonarqube-sast.yml`](../../../../.github/workflows/sonarqube-sast.yml) | CI/CD pipeline: SonarQube scan and Quality Gate on every push and PR to `dev` |
| [`ci-run-50339007979/`](ci-run-50339007979/) | First CI run on `dev`: Quality Gate OK, 50 issues (baseline), results artifact and screenshots |
| [`ci-run-50348888576/`](ci-run-50348888576/) | CI run after RP-14 (bootstats.css excluded): Quality Gate OK, 49 issues, Reliability C |
| [`scan.ps1`](scan.ps1) | Local pipeline step: begin, restore, build, end |
| [`sonar-how-we-scanned.md`](sonar-how-we-scanned.md) | How the scan was set up and run |
| [`scan-run.txt`](scan-run.txt) | Run record: branch, commit, date, versions |
| [`dotnet-build.txt`](dotnet-build.txt) | Build log from the scan |
| [`sonar-issues.csv`](sonar-issues.csv) | Issue export, SQ-001 to SQ-050 (handed to Member 2) |
| [`sq-dashboard.png`](sq-dashboard.png), [`sq-quality-gate.png`](sq-quality-gate.png) | Dashboard and quality gate screenshots |

All Member 1 files are in this folder. To run the scan again, from the repository root:

```powershell
$env:SONAR_TOKEN = '<project token>'
.\docs\evidence\members\member-01-sonarqube-pipeline\scan.ps1
```
