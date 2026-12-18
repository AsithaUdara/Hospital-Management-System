# SAST handoff to Member 5 (action plan)

From Member 2, 2026-12-18. Source: `sonar-review.csv` (50 findings, SQ-001 to SQ-050, each checked against the code at commit `31b62c0`).

## Bottom line

**No finding is an exploitable security vulnerability.** SonarQube reported 0 vulnerabilities and 0 security hotspots, and the review agrees. Three findings touch security-related code (SQ-048 to SQ-050 in `SecurityHeadersMiddleware.cs`), but they are style suggestions only. The header values themselves are correct.

| Decision | Count |
|---|---|
| Confirmed | 40 |
| Confirmed (by design) | 5 |
| Won't fix (accepted) | 4 |
| False Positive | 1 |

## P1: fix before release

None.

## P2: fix in the next sprint (real defects, low effort)

| IDs | What | Fix |
|---|---|---|
| SQ-016 | Change Password page: the label says `for="NewPassword"` but the input's id is `Password`, so the label is not linked. Screen readers announce an unlabeled field. | Make the label's `for` match the input id. |
| SQ-005, SQ-006, SQ-007 | `Department.js`, `Doctors.js`, `Patient.js` assign to an undeclared `DataTable`, which overwrites the DataTables library's own global `window.DataTable`. No breakage today, but a latent bug. `Appointment.js` has the same pattern (not flagged). | Use a local `const table = ...` in all four files. |

## P3: clean-up when the code is next touched

| IDs | What |
|---|---|
| SQ-001 to SQ-003 | Rename parameter `async` to `isAsync` in the audit interceptor. |
| SQ-020 | `app.Run()` to `await app.RunAsync()`. |
| SQ-014 | Repository `Get()` should return `T?`. All 16 callers already null-check. |
| SQ-015 | Admin dashboard table: header cells `<td>` to `<th scope="col">`. |
| SQ-019 | Register page address field: `autocomplete="address-line1"`. |
| SQ-021 to SQ-042 | Nullable warnings on models and view models (EF navigation properties and strings). Decide with the team which Patient fields are optional. |
| SQ-044 to SQ-050 | Informational style suggestions (typed header properties, `AddAuthorizationBuilder`, array allocation in `Split`). |

## No action (record the decision)

| IDs | Decision | Reason |
|---|---|---|
| SQ-004 | False Positive | `-moz-user-select: auto` is valid CSS; line is in the vendored Bootswatch theme. Mark as False Positive in SonarQube, which also clears the Reliability E rating. |
| SQ-008 to SQ-012 | Confirmed (by design) | Sync EF calls in the audit interceptor exist to serve EF's synchronous `SaveChanges` path. Optionally refactor into separate sync and async helpers. |
| SQ-013 | Won't fix | Lower-case name of an already-applied migration. |
| SQ-017, SQ-018 | Won't fix | `autofocus` on single-field 2FA and recovery-code pages is an intentional usability choice. |
| SQ-043 | Won't fix | EF-generated migration code. |

## Notes for the action plan

- The local Quality Gate (Sonar way) shows Passed only because no conditions were evaluated on the first analysis. Do not cite that one as evidence of quality. See `../member-01-sonarqube-pipeline/sonar-how-we-scanned.md`.
- You can cite the CI gate: the GitHub Actions pipeline's SIMS Security Gate checks the whole codebase and passed with both conditions evaluated (0 vulnerabilities, Security Rating A), on the same 50 issues. It says nothing about reliability or maintainability. Evidence: `../member-01-sonarqube-pipeline/ci-run-50339007979/`.
- Do not mark any Threat Dragon threat as Mitigated based on this scan alone.
- First-pass IDs from the abandoned SonarCloud run are listed in the last column of `sonar-review.csv` where they map cleanly. Use the new SQ IDs from now on.
