# SonarCloud SAST — how we scanned (Udara / Output 01)

| Field | Value |
|-------|--------|
| Application | SIMS Hospital Management System (ASP.NET Core 8 MVC) |
| Repository | https://github.com/AsithaUdara/Hospital-Management-System |
| Scan branch (git) | `docs/secure-coding-scans` (from `dev`) |
| Baseline commit SHA | `31b62c00141268330538485f9a8d57101e348725` |
| Scan commit SHA | `6c5fd14` (workflow + exclusions; CI analysis forced to Sonar main branch `dev`) |
| Solution | `HospitalManagementSystemMVC.sln` |
| Tool | SonarCloud + SonarScanner for .NET 12.2 (`dotnet-sonarscanner`) via GitHub Actions |
| Host | https://sonarcloud.io |
| Project key | `AsithaUdara_Hospital-Management-System` |
| Organization | `asithaudara` |
| Workflow | `.github/workflows/sonarcloud.yml` |
| Successful Actions run | https://github.com/AsithaUdara/Hospital-Management-System/actions/runs/50269069848 (#5, success) |
| Exclusions | `**/wwwroot/lib/**`, `**/bin/**`, `**/obj/**`, `**/_tmp_*/**` |
| Scan date | 2026-12-18 (CI analysis uploaded ~09:46 UTC) |
| Quality Gate | **OK** (`alert_status=OK`) |
| Snapshot (Overall) | Bugs 3 · Vulnerabilities 0 · Code smells 47 · Security hotspots 0 · ~18k LoC · Open issues 50 |

## Procedure

1. Branch `docs/secure-coding-scans` created from latest `origin/dev`.
2. Confirmed `dotnet build HospitalManagementSystemMVC.sln -c Release` locally (see `dotnet-build.txt`).
3. SonarCloud project linked; `SONAR_TOKEN` stored only in GitHub Actions secrets (never in git).
4. **Automatic Analysis disabled** on the project (Analysis method → Off) so CI analysis is allowed.
5. Free SonarCloud only retains **main-branch** visibility; workflow sets `/d:sonar.branch.name=dev` so CI results appear on the dashboard.
6. Push triggered workflow: begin → restore/build → end (green run #5).
7. Dashboard / issue export captured under this folder for Member 2 handoff (`sonar-issues.csv`, Finding IDs `SQ-001`…`SQ-050`).

## Limitations

- Analysis is CI SAST only (no runtime DAST here — ZAP is Members 3–4).
- NUGet advisories (e.g. NU1903) may appear as build warnings; treat as separate from Sonar issues unless Sonar also raises them.
- Third-party static assets under `wwwroot/lib` are excluded.
- Short-lived branch metrics are not available on Free plan; CI is mapped to main branch `dev` for visibility.
- Course rule: **not required to fix every finding** — Udara delivers pipeline + raw results; Member 2 classifies Confirmed / FP / Needs Review.

## Handoff to Member 2

- Use **this** SonarCloud project and export only (Finding IDs `SQ-001`…).
- Do not open a second unrelated Sonar project for the same baseline.
- Classification / remediation prose = Output 03 (Member 2), not Udara.
- Sources: `sonar-issues.csv`, `sonar-dashboard.png`, `sonar-actions-success.png`, this note.
