# CI run 50339007979: SonarQube SAST on `dev` after PR #7

Run: https://github.com/AsithaUdara/Hospital-Management-System/actions/runs/50339007979

| Item | Value |
|---|---|
| Workflow | `.github/workflows/sonarqube-sast.yml` ("SonarQube SAST") |
| Trigger | push to `dev` (merge of PR #7), 2026-12-18 |
| Commit analysed | `47e9eee0258024e462996b65602520c4e49c6528` |
| Result | Success, 2 m 13 s |
| SonarQube | 26.12.0.136340 Community Build (temporary server in Docker on the runner) |
| Quality Gate (SIMS Security Gate) | **OK**: 2 conditions evaluated |
| - Vulnerabilities > 0 fails | actual 0: OK |
| - Security Rating worse than A fails | actual A: OK |
| Lines of code | 17,892 |
| Bugs / Vulnerabilities / Hotspots / Code smells | 3 / 0 / 0 / 47 |
| Ratings: Security / Reliability / Maintainability | A / E / A |
| Duplication | 2.0% |
| Issues | 50 |

The 50 issues are the same as the local scan in `../sonar-issues.csv` (SQ-001 to SQ-050): every issue matches on rule, file and line, with none added or missing. The review in `../../member-02-sast-analysis/` therefore applies unchanged.

## Files (the run's `sonarqube-sast-results` artifact, not edited)

| File | Content |
|---|---|
| `quality-gate.json` | Quality Gate status and conditions for this analysis |
| `measures.json` | Project metrics |
| `issues.json` | All 50 issues (SonarQube API format) |
| `hotspots.json` | Security hotspots (none) |
| `sonarqube-version.txt` | Server version |

## Screenshots (GitHub run page, taken 2026-12-18)

| File | Content |
|---|---|
| `ci-run-overview.png` | Run header (push to `dev`, commit `47e9eee`, Success, 2 m 13 s, 1 artifact), the job, and the start of the summary table |
| `ci-run-summary.png` | The full "SonarQube SAST result" job summary: metrics table and both gate conditions (security_rating GT 1: actual 1, OK; vulnerabilities GT 0: actual 0, OK) |
