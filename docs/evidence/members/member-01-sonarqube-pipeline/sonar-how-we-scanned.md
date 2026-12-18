# How we scanned: SonarQube SAST (Phase 3, Output 01)

Owner: Member 1 (pipeline and scan) and Member 2 (findings review).
Run date: 2026-12-18.

## What was scanned

| Item | Value |
|---|---|
| Repository | AsithaUdara/Hospital-Management-System |
| Git branch checked out | `docs/secure-coding-scans` (cut from `dev`) |
| Commit analysed | `31b62c00141268330538485f9a8d57101e348725` (merge of PR #6, rate limiting; `dev` includes security changes A to F) |
| Code in scope | `HospitalManagementSystemMVC.sln`: HospitalManagementSystemweb, Models, Dataaccess (C#, Razor views, JS, CSS) |
| Lines of code | 17,892 |
| Excluded | `**/wwwroot/lib/**` (third-party libraries), `**/bin/**`, `**/obj/**`, `_tmp_*/**` (local scratch projects, not in the solution), `.sonarqube/**` |

## Tools

| Tool | Version |
|---|---|
| SonarQube Community Build (local, http://localhost:9000) | 26.12.0.136340 |
| Database | Embedded H2 (evaluation only; enough for a single-project coursework scan) |
| SonarScanner for .NET (`dotnet-sonarscanner`, global tool) | 12.2.0 |
| .NET SDK used for the build | 10.0.404 (projects target net8.0) |
| Java runtime | 21 |
| Quality profile / gate | Sonar way (defaults, not modified) |

## Pipeline step

The scan is the committed script `scan.ps1` in this folder (`docs/evidence/members/member-01-sonarqube-pipeline/`). It builds from the repository root and runs:

1. Pre-checks: `SONAR_TOKEN` is set, the scanner is installed, the server answers `UP`.
2. `dotnet-sonarscanner begin` with the project key, host URL, exclusions, and the commit SHA as the analysis version.
3. `dotnet restore` and `dotnet build -c Release --no-incremental` on the solution (build log: `dotnet-build.txt`).
4. `dotnet-sonarscanner end`, which uploads the report.
5. Writes `scan-run.txt` with branch, commit, date and tool versions.

The token is a SonarQube project token held only in the `SONAR_TOKEN` environment variable of the shell that runs the scan. It is never written to a file or committed.

Why a script and not GitHub Actions: GitHub-hosted runners cannot reach a SonarQube server on `localhost`. A self-hosted runner on a personal PC was rejected because, on a public repository, a pull request from a fork could run code on that PC. The script is the repeatable pipeline step; any team member with the server running can reproduce the scan with `.\docs\evidence\members\member-01-sonarqube-pipeline\scan.ps1` from the repository root.

## Results (from the SonarQube server, not edited)

| Metric | Value |
|---|---|
| Issues (open) | 50: 3 bugs, 47 code smells |
| Vulnerabilities | 0 |
| Security hotspots | 0 |
| Security rating | A |
| Reliability rating | E (caused by one issue, SQ-004, reviewed as a false positive) |
| Maintainability rating | A |
| Duplication | 2.0% |
| Coverage | 0.0% (no test project; coverage not collected) |
| Quality Gate | **Passed, with no conditions evaluated** (see below) |

### Quality Gate, stated honestly

The server shows the Sonar way gate as Passed, but its condition list is empty. Sonar way only checks *new code*, and this was the project's first analysis, so there was no new code to check. The pass therefore says nothing about quality. It must not be presented as "Quality Gate OK".

For comparison, the earlier SonarCloud attempt (now abandoned and deleted) reported the gate as **Failed**, because it treated 136 lines as new code and coverage on them was 0% (required 80%). Earlier evidence that described that run as "QG OK" was wrong.

## Evidence files

| File | Content |
|---|---|
| `scan-run.txt` | Run record written by `scan.ps1` |
| `dotnet-build.txt` | Build output from the scan |
| `sonar-issues.csv` | All 50 issues exported from the server API, numbered SQ-001 to SQ-050 (sorted by severity, then file and line), with SonarQube issue keys |
| `../member-02-sast-analysis/sonar-review.csv` | Member 2 review of every finding against the source |
| `../member-02-sast-analysis/member5-handoff.md` | Prioritised list for the action plan |
| `sq-dashboard.png` | Project summary, Overall Code: gate Passed, Security A (0), Reliability E (12), Maintainability A (41), analysed commit `31b62c0` |
| `sq-quality-gate.png` | The Sonar way gate definition: all four conditions are "Conditions on New Code", which is why the first analysis had nothing to evaluate. (SonarQube redirects the New Code tab to Overall Code when there is no new code, so that tab cannot be captured.) |
| `../member-02-sast-analysis/sq-issues.png` | Issues list: 50 issues, sorted by priority, SQ-004 (CSS blocker) at the top |

## Limitations

- Community Build analyses one branch only (the main branch, named `dev` on the server). Branch and pull-request analysis need a paid edition.
- Embedded database: results live only on this PC. The CSV export and screenshots are the durable record.
- No code coverage, because the solution has no tests.
- SAST does not see runtime behaviour, configuration on the server, or secrets held in user-secrets. Those are covered by the ZAP (DAST) work.
- The scan build produced 47 warnings (0 errors), from the C# compiler, the .NET analyzers and Sonar's own C# analyzer. Sonar imports them as issues, which is why rules such as CS8618 and ASP0015 appear in the list.
