# SonarCloud SAST — how we scanned (Udara / Output 01)

| Field | Value |
|-------|--------|
| Application | SIMS Hospital Management System (ASP.NET Core 8 MVC) |
| Repository | https://github.com/AsithaUdara/Hospital-Management-System |
| Scan branch | `docs/secure-coding-scans` (from `dev`) |
| Baseline commit SHA | `31b62c00141268330538485f9a8d57101e348725` |
| Solution | `HospitalManagementSystemMVC.sln` |
| Tool | SonarCloud + SonarScanner for .NET (`dotnet-sonarscanner`) via GitHub Actions |
| Host | https://sonarcloud.io |
| Project key | `AsithaUdara_Hospital-Management-System` |
| Organization | `asithaudara` |
| Workflow | `.github/workflows/sonarcloud.yml` |
| Exclusions | `**/wwwroot/lib/**`, `**/bin/**`, `**/obj/**`, `**/_tmp_*/**` |
| Scan date | (fill after successful Actions run) |
| Quality Gate | (fill from SonarCloud dashboard) |

## Procedure

1. Branch `docs/secure-coding-scans` created from latest `origin/dev`.
2. Confirmed `dotnet build HospitalManagementSystemMVC.sln -c Release` locally (see `dotnet-build.txt`).
3. SonarCloud project linked; `SONAR_TOKEN` stored only in GitHub Actions secrets (never in git).
4. Push triggered workflow: begin → restore/build → end.
5. Dashboard / issue export captured under this folder for Member 2 handoff.

## Limitations

- Analysis is CI SAST only (no runtime DAST here — ZAP is Members 3–4).
- NUGet advisories (e.g. NU1903 on obsolete AspNet packages) may appear as build warnings; treat as separate from Sonar issues unless Sonar also raises them.
- Third-party static assets under `wwwroot/lib` are excluded.
- Course rule: **not required to fix every finding** — Udara delivers pipeline + raw results; Member 2 classifies Confirmed / FP / Needs Review.

## Handoff to Member 2

- Use **this** SonarCloud project and export only (Finding IDs `SQ-001`…).
- Do not open a second unrelated Sonar project for the same baseline.
- Classification / remediation prose = Output 03 (Member 2), not Udara.
