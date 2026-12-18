# CI run 50348888576: SonarQube SAST on `dev` after PR #9 (RP-14)

Run: https://github.com/AsithaUdara/Hospital-Management-System/actions/runs/50348888576

This is the first scan with the vendored Bootswatch theme `**/wwwroot/css/bootstats.css` excluded (action plan RP-14, PR #9). It checks RP-14.

| Item | Value |
|---|---|
| Workflow | `.github/workflows/sonarqube-sast.yml` ("SonarQube SAST") |
| Trigger | push to `dev` (merge of PR #9), 2026-12-18 |
| Commit analysed | `27d0e38` |
| Result | Success |
| SonarQube | 26.12.0.136340 Community Build (temporary server in Docker on the runner) |
| Quality Gate (SIMS Security Gate) | **OK**: 2 conditions evaluated |
| - Vulnerabilities > 0 fails | actual 0: OK |
| - Security Rating worse than A fails | actual A: OK |
| Lines of code | 5,595 |
| Bugs / Vulnerabilities / Hotspots / Code smells | 2 / 0 / 0 / 47 |
| Ratings: Security / Reliability / Maintainability | A / C / A |
| Duplication | 6.1% |
| Issues | 49 |

## Compared with the baseline (run 50339007979 and the local scan)

| | Baseline | This run |
|---|---|---|
| Issues | 50 | 49 |
| Bugs | 3 | 2 |
| Reliability rating | E | C |
| Lines of code | 17,892 | 5,595 |
| Duplication | 2.0% | 6.1% |

- The 49 issues are the baseline SQ-001 to SQ-050 minus SQ-004. Every other issue matches on rule, file and line, and nothing new appeared.
- RP-14 is confirmed: SQ-004 is gone and the Reliability rating moved from E to C.
- The two remaining bugs are SQ-015 (Dashboard table without header cells, RP-09) and SQ-016 (unlinked label on ChangePassword, RP-04). Fixing them should raise Reliability to A.
- `bootstats.css` was about 12,300 lines, so the line count fell to 5,595. The duplicated code itself did not change; the percentage rose to 6.1% only because the total is smaller.
- Reports and slides that describe the baseline scan (17,892 lines, 50 issues, Reliability E) are still correct for that scan.

## Files (the run's `sonarqube-sast-results` artifact, not edited)

| File | Content |
|---|---|
| `quality-gate.json` | Quality Gate status and conditions for this analysis |
| `measures.json` | Project metrics |
| `issues.json` | All 49 issues (SonarQube API format) |
| `hotspots.json` | Security hotspots (none) |
| `sonarqube-version.txt` | Server version |

## Screenshots (GitHub run page, taken 2026-12-18)

| File | Content |
|---|---|
| `ci-run-overview.png` | Run header: push to `dev` (merge of PR #9), commit `27d0e38`, Success, 2 m 45 s, 1 artifact, and the job |
| `ci-run-summary.png` | The full "SonarQube SAST result" job summary: metrics table and both gate conditions (security_rating GT 1: actual 1, OK; vulnerabilities GT 0: actual 0, OK). Joined from two screen captures because the table is taller than the browser window. |
