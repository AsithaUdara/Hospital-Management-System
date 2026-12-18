# SAST Analysis Report (Member 2)

IS4660 Mini Project, Group 05, Phase 3 Secure Coding. Review date 2026-12-18.

Word versions for submission: `Phase3-Output02-SonarQube-SAST-Report.docx` and `Phase3-Output03-SAST-Findings-Analysis-Code-Review.docx` in this folder (`docs/evidence/members/member-02-sast-analysis/`).

## 1. Input

| Item | Value |
|---|---|
| Scan | Local SonarQube Community Build 26.12, project `Hospital-Management-System` (see `../member-01-sonarqube-pipeline/sonar-how-we-scanned.md`) |
| Commit analysed | `31b62c00141268330538485f9a8d57101e348725` (`dev`, after PR #6) |
| Issue export | `../member-01-sonarqube-pipeline/sonar-issues.csv`, SQ-001 to SQ-050 |
| Per-finding review | `sonar-review.csv` |

Only Member 1's export was used. No findings were added beyond it.

## 2. Scan results

| Metric | Value |
|---|---|
| Lines of code | 17,892 |
| Issues | 50 (3 bugs, 47 code smells) |
| Vulnerabilities / security hotspots | 0 / 0 |
| Ratings | Security A, Reliability E, Maintainability A |
| Coverage / duplication | 0.0% (no tests) / 2.0% |
| Quality Gate (Sonar way) | Passed with no conditions evaluated: first analysis, all gate conditions apply to new code only |
| Quality Gate (CI, SIMS Security Gate) | Passed with 2 conditions evaluated (0 vulnerabilities, Security A) in GitHub Actions run 50339007979 on `dev` (`47e9eee`); same 50 issues. See `../member-01-sonarqube-pipeline/ci-run-50339007979/` |

## 3. Method

Each finding was opened at its file and line in the analysed commit and checked against the surrounding code, the callers where relevant, and the library or standard the rule refers to. Each received one decision:

- **Confirmed**: the rule applies and the code should change.
- **Confirmed (by design)**: the rule applies, but the code is written that way on purpose; the risk is low and documented.
- **Won't fix (accepted)**: the rule applies, but changing the code brings no benefit (generated code, applied migrations, deliberate UX).
- **False Positive**: the rule does not apply to this code.

Priority: P1 fix before release, P2 next sprint, P3 clean-up when the code is next touched, "-" no action.

## 4. Decisions

| Decision | Count | Findings |
|---|---|---|
| Confirmed | 40 | SQ-001 to 003, 005 to 007, 014 to 016, 019 to 042, 044 to 050 |
| Confirmed (by design) | 5 | SQ-008 to 012 |
| Won't fix (accepted) | 4 | SQ-013, 017, 018, 043 |
| False Positive | 1 | SQ-004 |

**Security verdict: no finding is an exploitable security vulnerability.** The three findings in `SecurityHeadersMiddleware.cs` (SQ-048 to 050) are style suggestions; the header values (CSP, `X-Frame-Options: DENY`, `nosniff`) are correct.

## 5. Findings by group

| IDs | Rule | Location | Decision, priority | Review note |
|---|---|---|---|---|
| SQ-001 to 003 | S2306 | `Dataaccess/Audit/AuditSaveChangesInterceptor.cs` 117, 182, 268 | Confirmed, P3 | Parameter named `async` (contextual keyword). Compiles and works; readability only. Rename to `isAsync`. |
| SQ-004 | css:S9424 | `wwwroot/css/bootstats.css` 9766 | False Positive | `-moz-user-select: auto` is a valid value. Line is in the vendored Bootswatch 5.3.8 theme. This one issue causes the Reliability E rating. |
| SQ-005 to 007 | S2703 | `wwwroot/js/Department.js` 7, `Doctors.js` 8, `Patient.js` 7 | Confirmed, P2 | `DataTable = $(...).DataTable(...)` writes to the global that DataTables 2.3.4 defines as its own constructor (`window.DataTable`), replacing it with a table instance. Nothing else uses the global today, so it is a latent bug. `Appointment.js` has the same pattern (not flagged). Use a local `const table`. |
| SQ-008 to 012 | S6966 | `AuditSaveChangesInterceptor.cs` 176, 207, 218, 234, 287 | Confirmed (by design), P3 | Sync EF calls sit in the `else` branch of a runtime `async` flag that serves EF's synchronous `SaveChanges` path; the async path awaits. Optionally split into sync and async helpers. |
| SQ-013 | CS8981 | `Migrations/20251023153346_creatingtablestodb.cs` 8 | Won't fix | Lower-case name of an applied migration. Use PascalCase for future migrations. |
| SQ-014 | CS8603 | `Repository/GenericRepo/RepositoryClass.cs` 34 | Confirmed, P3 | `Get()` returns `FirstOrDefault()` as non-nullable `T`. All 16 controller callers already null-check. Declare `T?`. |
| SQ-015 | Web:S5256 | `Areas/Admin/Views/Dashboard/Index.cshtml` 41 | Confirmed, P3 | Header row uses `<td>`; screen readers get no column headers. Use `<th scope="col">`. |
| SQ-016 | Web:InputWithoutLabelCheck | `Areas/User/Views/Account/ChangePassword.cshtml` 28 | Confirmed, P2 | `<label asp-for="NewPassword">` renders `for="NewPassword"`, but the input's id is overridden to `Password`, so the label is not linked to the field. Real accessibility bug. |
| SQ-017, 018 | Web:S9379 | `LoginWith2fa.cshtml` 15, `LoginWithRecoveryCode.cshtml` 15 | Won't fix | `autofocus` on the only input of the 2FA and recovery-code pages is a deliberate usability choice. |
| SQ-019 | Web:S6840 | `Areas/User/Views/Account/Register.cshtml` 66 | Confirmed, P3 | `autocomplete="street-address"` is for multi-line fields; use `address-line1` on a single-line input. |
| SQ-020 | S6966 | `HospitalManagementSystemweb/Program.cs` 256 | Confirmed, P3 | `app.Run()` to `await app.RunAsync()`. |
| SQ-021 to 042 | CS8618 | `Models/Models/*.cs`, `ViewModel/*.cs` | Confirmed, P3 | 22 non-nullable properties without initial values: EF navigation properties, view-model lists, and strings. No runtime defect found; compiler-safety issue. Initialise (`= null!`, `= []`, `required`) or mark optional fields nullable. |
| SQ-043 | CA1861 | `Migrations/20261215061354_SC_D01_AddAuditLog.cs` 38 | Won't fix | EF-generated migration code. |
| SQ-044, 045 | CA1861 | `RepositoryClass.cs` 28, 43 | Confirmed, P3 | `new char[] { ',' }` allocated per call; use the `Split(',', ...)` overload. |
| SQ-046 to 050 | ASP0015, ASP0025 | `Program.cs` 53, 185; `Security/SecurityHeadersMiddleware.cs` 22, 35, 37 | Confirmed, P3 | Informational style: typed header properties and `AddAuthorizationBuilder`. Behaviour unchanged. |

## 6. Prioritised remediation (input to Member 5)

- **P1:** none.
- **P2:** SQ-016 (label not linked to the new-password field); SQ-005 to 007 (global `DataTable` overwrite, also fix `Appointment.js`).
- **P3:** SQ-001 to 003, 014, 015, 019, 020, 021 to 042, 044 to 050; optionally refactor SQ-008 to 012.
- **No action:** SQ-004 (mark False Positive in SonarQube), SQ-013, 017, 018, 043.

Details: `member5-handoff.md`.

## 7. Changes from the first-pass review

The first pass (SonarCloud run, 46 Confirmed / 2 False Positive / 2 Needs Review) was redone against the source:

- No finding is left as Needs Review; the autofocus findings are now recorded as an accepted UX decision.
- The lower-case migration name (now SQ-013) is Won't fix, not a false positive: the rule is correct, the change is not worth making.
- The CSS finding (SQ-004) is a false positive because `auto` is a valid value, not merely because the file is vendor CSS.
- SQ-016 and SQ-005 to 007 were found to be more than style issues (unlinked label; overwrite of the library global) and moved to P2.
- Finding IDs changed. The last column of `sonar-review.csv` gives the first-pass ID where it maps cleanly.

## 8. Limitations

SAST does not cover runtime behaviour, server configuration or secrets held outside the repository; those are covered by the ZAP (DAST) work. There is no code coverage because the solution has no tests. The local Quality Gate result is not evidence of quality; the CI security gate is, for security only (section 2).
