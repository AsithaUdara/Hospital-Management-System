# Consolidated Security Remediation Action Plan

SIMS Hospital Management System: Secure Coding Phase (SAST and DAST)

| Item | Detail |
|---|---|
| **Team** | 05 (IS 4660 Corporate Information Security Management) |
| **Prepared by** | Member 05 (Bandara L.J.M.G.P., 225016P) |
| **Date** | 18 December 2026 |
| **Code assessed** | Commit 31b62c0 on the dev branch. Both scans were run on this same commit. The SAST scan was repeated automatically by the GitHub Actions pipeline on commit 47e9eee (same application code) with the same 50 issues. |
| **Inputs** | SonarQube SAST Report (Output 02), SAST Findings Analysis and Code Review (Output 03), OWASP ZAP HTML report, DAST Findings Analysis, ZAP configuration and scan evidence |
| **Evidence location** | docs/evidence/members on the dev branch of the team repository (see section 10) |

## Summary

We ran two scans on the same version of the code. SonarQube found 50 code issues and OWASP ZAP raised 12 alerts, which makes 62 findings in total. Neither tool found a High risk or an exploitable weakness. SonarQube reported 0 vulnerabilities and 0 security hotspots, and ZAP reported 0 High alerts.

After review, 49 findings need a change or a check, and 13 need no action. The 13 are false positives, items accepted by design, informational alerts, or traffic that does not belong to our application.

The 49 findings were grouped into 14 actions. Six are priority P2 and should be done by 29 December: three weaknesses confirmed by ZAP (the Content Security Policy still allows inline styles, the jQuery Validation library is outdated, and two cookies are missing the Secure flag), two real defects found in the code review (an unlinked label on the Change Password page and a JavaScript global that overwrites the Data Tables library), and adding tests so that the pipeline can measure coverage and the full quality gate can be applied. The other eight are P3 clean-up and checks.

This plan covers the five items:

| Deliverable | Where to find it |
|---|---|
| Combined SAST and DAST findings summary | Section 2 |
| Vulnerability prioritization table | Section 4 |
| Consolidated Security Remediation Action Plan, with recommended remediation actions | Sections 5 and 6 |
| Suggested priority and responsible team or role for each action | Sections 4 and 5 |

## 1. Scope and Inputs

This plan brings the results of the SonarQube SAST scan and the OWASP ZAP DAST scan into one list of actions. For every finding it says whether the finding is real, how important it is, what to do about it, and who should do it. The assignment does not ask us to fix every finding in this phase, so this is a plan for what will be fixed and when.

| Input | Prepared by | What it contains |
|---|---|---|
| Output 02: SonarQube SAST Report | Member 02 | 50 issues (SQ-001 to SQ-050), ratings, quality gate result. SonarQube Community Build 26.12.0 and SonarScanner for .NET 12.2.0, 17,892 lines of code. |
| Output 03: SAST Findings Analysis and Code Review | Member 02 | A decision and a priority for each of the 50 issues, checked against the source code. |
| SonarQube CI pipeline (.github/workflows/sonarqube-sast.yml) and run 50339007979 | Member 01 | GitHub Actions workflow that runs the SonarQube scan on every push and pull request to dev. The first run on dev reproduced the same 50 issues, and its security quality gate passed with both conditions evaluated. |
| ZAP HTML report (2026-12-18-ZAP-Report-.html) | Members 03 and 04 | 12 alerts from an authenticated automated scan (traditional spider and active scan) with ZAP 2.17.1 against https://localhost:7214. |
| DAST Findings Analysis | Member 04 | Detailed tables for 8 alerts (ZAP-01 to ZAP-08). |
| ZAP configuration and scan evidence | Member 03 | Screenshots of the ZAP setup, the target application, scan progress and the alert summary. |

## 2. Combined SAST and DAST Findings Summary

### 2.1 Results at a glance

| Measure | SAST (SonarQube) | DAST (OWASP ZAP) |
|---|---|---|
| **What it examines** | The source code: C#, Razor views, JavaScript and CSS | The running application, signed in, including the Admin and User areas (78 endpoints found on localhost) |
| **Code version** | Commit 31b62c0 | Commit 31b62c0 |
| **Findings reported** | 50 issues: 3 bugs and 47 code smells | 12 alerts: 0 High, 2 Medium, 4 Low, 6 Informational |
| **Security vulnerabilities** | 0 vulnerabilities, 0 security hotspots, security rating A | No High alerts. Three weaknesses confirmed in Member 04's analysis: 2 Medium and 1 Low |
| **Real defects found** | Confirmed after code review: 45 issues (5 of them by design). Two are real defects, SQ-016 and SQ-005 to SQ-007 | Confirmed: ZAP-01, ZAP-02 and ZAP-03. One alert, ZAP-08, needs a manual check |
| **No action needed** | 5 issues: 1 false positive and 4 accepted | 8 alerts: 4 informational detections, 1 keyword match, and 4 raised by Google servers, not by our application |
| **Quality indicators** | Reliability E (caused by one false positive, SQ-004), Maintainability A, coverage 0%, duplication 2.0%.<br>Local quality gate (Sonar way) Passed with no condition evaluated (first scan). CI security gate Passed with 2 conditions evaluated: 0 vulnerabilities and security rating A. After RP-14 (vendored theme excluded, 18 Dec): 49 issues, Reliability C, 5,595 lines of code, duplication 6.1%. | Not applicable |

### 2.2 Outcome after review

| Outcome | SAST findings | DAST alerts | Total |
|---|---|---|---|
| Fix needed, priority P2 | 4 | 3 | 7 |
| Fix or check, priority P3 | 41 | 1 | 42 |
| No action (false positive, accepted, informational or not our application) | 5 | 8 | 13 |
| Total | 50 | 12 | 62 |

### 2.3 What the two tools tell us together

- Neither tool found a High risk or exploitable issue. The ZAP active scan raised no injection or access control alerts, and SonarQube found no vulnerabilities.
- The tools see different things. SonarQube excluded the wwwroot/lib folder, so it could not see the outdated jQuery Validation library that ZAP found. ZAP cannot see code quality problems such as the 22 nullable property warnings.

| • | Some findings sit in the same place and should be fixed in one pass. These are listed below. |
|---|---|

| Place | Findings | What to do |
|---|---|---|
| **SecurityHeadersMiddleware .cs** | ZAP-01 (CSP allows inline styles) and SQ-048 to SQ-050 (typed header properties) | Change the file once: remove unsafe-inline and use the typed header properties (RP-01 and RP-10). |
| **Sign-in and registration pages (Login, LoginWith2fa, Register, ChangePassword)** | ZAP-03, ZAP-08, SQ-016, SQ-017, SQ-018, SQ-019 | Review these four views in one pass (RP-03, RP-04, RP-09, RP-12). |
| **Third-party libraries** | ZAP-02 and the SonarQube exclusion of wwwroot/lib | Upgrade the library and decide whether to scan wwwroot/lib or to check libraries in another way (RP-02). |

## 3. How the Findings Were Consolidated

1. Collected all 50 SonarQube issues and all 12 ZAP alerts from the reports.
2. Checked the affected URLs of every ZAP alert. Four alerts were raised only against Google servers, so they describe the browser's background traffic and not our application (details below).
3. Grouped findings that need the same fix into one action. For example, 23 nullable property warnings became one action.
4. Linked related findings so that one change closes them together.
5. Gave each action a priority using the rules in section 4.
6. Suggested an owner for each action, based on who built or owns that part of the code. The group should confirm the owners.

### 3.1 ZAP alerts that are not about our application

Member 04's analysis covers 8 of the 12 alerts in the ZAP report. The other four are listed here so that none is lost. They were numbered ZAP-09 to ZAP-12 in this plan. All of their instances, apart from three sign-in and home page entries for ZAP-12, are on googleapis.com hosts that Chrome contacted while ZAP was acting as its proxy.

| ID | Alert | ZAP risk | Where ZAP saw it | Decision |
|---|---|---|---|---|
| **ZAP-09** | Server leaks version information via the Server header | Low | clientservices.google apis.com only | Not our application. No action. |
| **ZAP-10** | Strict-Transport-Security header not set | Low | content-autofill.googleapis.c om (5) and clientservices.google apis.com (1) | Not our application.<br>No localhost address is among the instances. |
| **ZAP-11** | X-Content-Type-Options header missing | Low | clientservices.google apis.com only | Not our application. No action. |
| **ZAP-12** | Re-examine Cache-control directives | Informational | googleapis.com (5) and localhost (3) | Informational. The two sign-in pages already send no-cache, no-store. |

**One more note on ZAP-05.** ZAP matched the pattern \bFROM\b in a comment in notifications.js. The pattern is the English word "from", so this is a keyword match and not a real information leak.

## 4. Vulnerability Prioritization

### 4.1 How priority was decided

| Priority | Rule | Examples | Target |
|---|---|---|---|
| **P1** | Confirmed security weakness rated High or Critical, or exploitable now. Fix before release. | None found. | Before release |
| **P2** | Confirmed security weakness rated Medium or Low, or a confirmed defect in security related code (sign-in pages, security settings, libraries) with a small fix. Also the missing tests. | RP-01 to RP-06 | 29 December 2026 |
| **P3** | Confirmed code quality, accessibility or maintainability issue with no security impact, or a check to confirm that something is not a problem. | RP-07 to RP-14 | 31 January 2027, or when the file is next changed |
| **No action** | False positive, accepted by design, informational detection, or not our application. The reason is recorded in section 7. | 13 findings | None |

Tool severity labels were not used on their own. SonarQube marks some harmless code style items as Blocker, and ZAP marks detections as Informational. We combined the tool label with whether the finding is confirmed whether it touches security, and how much work the fix needs.

### 4.2 Prioritization table

Rows are in rank order, with the most important action first.

| ID | Finding | Source | Tool severity and status | Priority | Why this priority |
|---|---|---|---|---|---|
| RP-01 | Content Security Policy allows inline styles (style-src unsafe-inline) | ZAP-01 | Medium, confirmed | P2 | Security setting that affects every page. The fix needs inline styles moved to CSS first. |
| RP-02 | jQuery Validation 1.19.5 has a known vulnerability (CVE-2025-3573) | ZAP-02 | Medium, confirmed | P2 | Known weakness in a component loaded on the form pages. Fix is an upgrade. |
| RP-03 | Antiforgery and TempData cookies set without the Secure flag | ZAP-03 | Low, confirmed | P2 | Affects the sign-in pages. Small change. |
| RP-04 | Change Password label not linked to the new password field | SQ-016 | Medium, confirmed | P2 | Real defect on a security page.<br>Screen readers cannot name the field. |
| RP-05 | DataTables page scripts overwrite the library global | SQ-005 to SQ-007 | Blocker (tool label), confirmed | P2 | Latent reliability bug. No security impact today. Easy fix. |
| RP-06 | No tests, so coverage is 0% and only the security part of the quality gate is evaluated | SAST report, sections 3, 4 and 4.1 | Not rated, confirmed | P2 | The CI gate now checks security, but without tests we cannot show that fixes keep the app working. |
| RP-07 | Nullable reference warnings in the models and repository | SQ-014, SQ-021 to SQ-042 (23) | Medium, confirmed | P3 | Compiler safety only. No runtime defect found. |
| RP-08 | Audit interceptor: parameter named async and synchronous calls | SQ-001 to SQ-003, SQ-008 to SQ-012 (8) | Blocker and Medium, confirmed, some by design | P3 | Readability only.<br>The synchronous calls are deliberate. |
| RP-09 | Dashboard table headers and autocomplete token | SQ-015, SQ-019 | Medium, confirmed | P3 | Accessibility and autofill. No security impact. |
| RP-10 | Typed header properties, RunAsync and the authorization builder | SQ-020, SQ-046 to SQ-050 (6) | Medium and Info, confirmed | P3 | Style only.<br>Behaviour and header values stay the same. |
| RP-11 | Constant array arguments in the repository | SQ-044, SQ-045 | Info, confirmed | P3 | Negligible cost. |
| RP-12 | 14 possible XSS spots on the sign-in and registration pages | ZAP-08 | Informational , needs a manual check | P3 | ZAP lists spots to test, not a confirmed XSS. Razor encodes output by default. |
| RP-13 | Re-run ZAP without browser background traffic and complete the analysis | ZAP-09 to ZAP-12 | Low and Informational , not our application | P3 | Keeps the next report clean and complete. |
| RP-14 | Mark SQ-004 as a false positive and exclude the vendored theme | SQ-004 | Blocker (tool label), false positive | P3 | This one item is the only reason the Reliability rating is E. |

## 5. Consolidated Remediation Action Plan

Every action starts as Planned. Owners are suggestions based on who built each part of the code, and the group should confirm them. Target dates are proposals. The priority colours match section

4.

| ID | Recommended action | Suggested owner (role) | Priority and target | How we will check it |
|---|---|---|---|---|
| RP-01 | Move the inline style attributes in the Razor views into CSS files, then remove 'unsafe-inline' from style-src in SecurityHeadersMiddleware.cs.<br>In the same edit use the typed header properties (RP-10). | Kaushalya T.V.S. (security headers and front end) | P2<br>29 Dec 2026 | ZAP re-scan has no CSP alert. Open every page and confirm the layout is unchanged. |
| RP-02 | Replace jquery.validate.min.js in wwwroot/lib/jquery-validation with version 1.20.0 or later. Read the release notes for any setting needed to enable the fix. | Kaushalya T.V.S. (front end libraries) | P2<br>29 Dec 2026 | File banner shows 1.20.0 or later. ZAP has no Vulnerable JS Library alert. Client-side validation still works on every form. |
| RP-03 | Set the Secure flag on the antiforgery cookie and on the TempData cookie, so both are sent over HTTPS only. The .SIMS.Auth cookie is already Secure. | Bandara L.J.M.G.P.<br>(authentication) | P2<br>29 Dec 2026 | Set-Cookie headers on the sign-in pages show secure. ZAP re-scan has no cookie alert. |
| RP-04 | Link the label on ChangePassword.cshtml to the new password input, for example with an explicit for value, or keep the default id and update password-ui.js. | Bandara L.J.M.G.P.<br>(authentication) | P2<br>29 Dec 2026 | Clicking the label focuses the field.<br>SonarQube rule no longer reports it.<br>Together with RP-04/RP-09, the Reliability rating rises from C to A. |
| RP-05 | In Department.js, Doctors.js and Patient.js declare the table with const, and fix Appointment.js, so the DataTables global is not overwritten. | Kaushalya T.V.S. (front end) | P2<br>29 Dec 2026 | SonarQube shows no S2703 issues. All four tables still load. |
| RP-06 | Add a test project covering the security logic (password validator, appointment ownership checks, audit interceptor). Add a test and coverage step to the existing GitHub Actions SonarQube workflow, and add a coverage condition to the SIMS Security Gate. | Member 01 (SonarQube pipeline) with every control owner | P2<br>15 Jan 2027 | The pipeline runs the tests on every pull request. Coverage appears in the SonarQube results. The gate evaluates the coverage condition as well as the security conditions. |
| RP-07 | Initialise navigation properties and collections, use the required modifier or string.Empty for strings, and declare Get() as returning T?. Do not make a property nullable if the database column should stay NOT NULL. | Deshapriya B.G.A.U. (data layer and models) | P3<br>31 Jan 2027 | Re-scan shows no CS8618 or CS8603. The EF migration check reports no model changes. |
| RP-08 | Rename the async parameter to isAsync. Optionally split the interceptor helpers into separate synchronous and asynchronous versions. | Mayadunna M.W.S. (audit logging) | P3<br>31 Jan 2027 | Build passes.<br>Changing an appointment status still writes an audit row. |
| RP-09 | Change the four header cells in the Dashboard table to th with scope col. Use the autocomplete token address-line1 on the registration address field. | Nirodya P.G.S. (Dashboard view)<br>Bandara L.J.M.G.P.<br>(Register view) | P3<br>31 Jan 2027 | Screen reader announces column headers. Autofill fills the address. Together with RP-04/RP-09, the Reliability rating rises from C to A. |
| RP-10 | Use the typed header properties in SecurityHeadersMiddleware.cs and Program.cs. Use await app.RunAsync() and the authorization builder. | Kaushalya T.V.S. (SQ-048 to SQ-050)<br>Abeywardana I.A. (SQ-046)<br>Bandara L.J.M.G.P. (SQ-020, SQ-047) | P3<br>31 Jan 2027 | Response headers and the 429 Retry-After header are identical before and after. |
| RP-11 | In RepositoryClass.cs use the Split overload that takes a single character and RemoveEmptyEntries. | Deshapriya B.G.A.U. (data layer) | P3<br>31 Jan 2027 | Build passes.<br>Repository queries return the same results. |
| RP-12 | Test the ReturnUrl value and the form fields on Login and Register with special characters and confirm the output is encoded.<br>Write down the result. | Bandara L.J.M.G.P.<br>(Login and Register), with Member 04 for the test | P3<br>29 Dec 2026 | No script runs. The result is recorded as confirmed false positive or as a defect. |
| RP-13 | Run ZAP again with browser background traffic excluded (a clean browser profile, or a context that includes only localhost). Add ZAP-09 to ZAP-12 to the DAST analysis. | Member 03 and Member 04 | P3<br>28 Dec 2026 | The new report lists only localhost addresses. The analysis covers every alert. |
| RP-14 | Exclude the vendored bootstats.css theme (wwwroot/css/bootstats.css) from analysis by adding it to sonar.exclusions in the CI workflow and in scan.ps1. Mark SQ-004 as a false positive on the local SonarQube server. | Member 01 and Member 02 | P3, Done 18 Dec 2026 (PR #9) | Checked: the CI run on dev after PR [#9](https://github.com/AsithaUdara/Hospital-Management-System/pull/9) (run 50348888576) reports 49 issues with no SQ-004.<br>Reliability rose from E to C. The two remaining bugs are SQ-015 (RP-09) and SQ-016 (RP-04). |

## 6. Recommended Remediation Steps in Detail

### RP-01: Content Security Policy

1. Search the Razor views for style attributes. Many views use them, for example the Doctors Create, Edit and Delete views.
2. Move each style into a CSS class in a file under wwwroot/css.
3. Remove 'unsafe-inline' from style-src in SecurityHeadersMiddleware.cs.
4. Open every page in the browser console and check for blocked style messages. Fix any that appear.

### RP-02: jQuery Validation

1. ZAP reported CVE-2025-3573 for version 1.19.5. The public advisories describe a cross-site scripting issue in the showLabel() function, fixed in version 1.20.0.
2. Download version 1.20.0 or later from the project's official release and replace jquery.validate.min.js. Keep jquery.validate.unobtrusive compatible.
3. Test the Register, Doctors, Department and Appointment forms with valid and invalid input.
4. Whether the weakness could be reached in our forms was not tested. The upgrade removes the question.

### RP-03: Cookie Secure flag

1. In Program.cs set Cookie.SecurePolicy to Always in the antiforgery options and in the TempData cookie options.
2. Open the Login page, look at the Set-Cookie headers in the browser developer tools, and confirm secure appears on both cookies.
3. The app already redirects to HTTPS and sends HSTS, so users should see no change.

### RP-04 and RP-05: real defects found in the code review

1. RP-04: the label tag helper writes for=NewPassword, but the input id was changed to Password for the live password checklist. Point the label at Password, or point password-ui.js at the default id.
2. RP-05: each page script assigns DataTable without declaring it, which overwrites the library's own global object. Use a local const in all four scripts.

### RP-07: nullable properties and the database

1. Adding initial values or the required modifier does not change the database. Making a property nullable does, because the column becomes nullable.
2. Before changing nullability, tell the person who owns migrations. The team rule is that only one person creates a migration at a time.
3. After the change run dotnet ef migrations has-pending-model-changes. It should report no changes.

## 7. Findings That Need No Action

| Source ID | Finding | Decision | Reason |
|---|---|---|---|
| **SQ-004** | CSS value auto for -moz-user-select | False positive | auto is a valid value. The line is in the vendored Bootswatch theme. See RP-<br>14. |
| **SQ-013** | Lower-case migration class name | Accepted | The migration is already applied. Use PascalCase names for future migrations. |
| **SQ-017, SQ-018** | autofocus on the two-factor and recovery code pages | Accepted | Each page has a single input. The focus is a deliberate usability choice. |
| **SQ-043** | Constant array in a generated migration | Accepted | Generated code that runs once. |
| **ZAP-04** | Authentication request identified | Informational | ZAP's own text says it is not a vulnerability and nothing needs fixing. |
| **ZAP-05** | Suspicious comments in notifications.js | Keyword match | ZAP matched the word from in a comment. Optionally reword the comment. |
| **ZAP-06** | Session management response identified | Informational | ZAP's own text says nothing needs fixing. It identified the .SIMS.Auth cookie. The cookie is not flagged for any weakness. |
| **ZAP-07** | User agent fuzzer | Informational | Reports that ZAP tried other User-Agent values. No finding is described.<br>Look at it again during the re-scan. |
| **ZAP-09 to ZAP-11** | Server header, HSTS and X-Content-Type-Options alerts | Not our application | Raised against Google servers. See section 3.1. |
| **ZAP-12** | Re-examine Cache-control directives | Informational | The sign-in pages already send no-cache, no-store. |

## 8. Remediation Timeline and Process

The team will follow these steps for every action:

1. Review and confirm the finding.
2. Confirm the priority and the owner.
3. Make the change in a feature branch.
4. Review the code through a pull request into dev.
5. SonarQube runs automatically on the pull request and again on dev after the merge, and the security gate must pass. Run ZAP again on dev with the same settings.
6. Update the status and keep the evidence.

## 9. Limitations and Assumptions

- This plan is based on the reports as delivered. The SAST scan was repeated by the CI pipeline on dev (run 50339007979) and returned the same 50 issues. The DAST scan was not run again for this plan.
- The DAST result comes from one authenticated automated scan. It reached pages in both the Admin and User areas. A longer or manual scan might find more.
- The SAST findings and decisions were checked against the SonarQube export (sonar-issues.csv) and the review file (sonar-review.csv) in the repository. Both match the tables in Output 02 and Output 03.
- Neither report checks vulnerable NuGet packages. Running dotnet list package --vulnerable would cover that gap.
- Owners and target dates are proposals. The group should confirm them.

## 10. References and Evidence

The evidence for this plan is in the team's GitHub repository, on the dev branch, in the folder below.

Repository: [https://github.com/AsithaUdara/Hospital-Management-System](https://github.com/AsithaUdara/Hospital-Management-System)

Evidence folder: [docs/evidence/members](https://github.com/AsithaUdara/Hospital-Management-System/tree/dev/docs/evidence/members)

CI pipeline: .github/workflows/sonarqube-sast.yml (runs on every push and pull request to dev)

CI run evidence: docs/evidence/members/member-01-sonarqube-pipeline/ci-run-50339007979 (quality gate, metrics, issue export and screenshots)

## Appendix: Where Every Finding Went

All 62 findings (50 SonarQube issues and 12 ZAP alerts) appear in this table.

| Source ID | Finding | Action |
|---|---|---|
| **SQ-001 to SQ-003** | Parameter named async | RP-08 |
| **SQ-004** | CSS value auto (false positive) | RP-14 and section 7 |
| **SQ-005 to SQ-007** | Undeclared DataTable variable | RP-05 |
| **SQ-008 to SQ-012** | Synchronous calls in async helpers | RP-08 |
| **SQ-013** | Lower-case migration name | Section 7 |
| **SQ-014** | Possible null return | RP-07 |
| **SQ-015** | Table without header cells | RP-09 |
| **SQ-016** | Label not linked to input | RP-04 |
| **SQ-017, SQ-018** | autofocus | Section 7 |
| **SQ-019** | autocomplete token | RP-09 |
| **SQ-020** | app.Run() | RP-10 |
| **SQ-021 to SQ-042** | Non-nullable properties | RP-07 |
| **SQ-043** | Constant array in migration | Section 7 |
| **SQ-044, SQ-045** | Constant array in repository | RP-11 |
| **SQ-046 to SQ-050** | Typed headers and AddAuthorizationBuilder | RP-10 |
| **ZAP-01** | CSP: style-src unsafe-inline | RP-01 |
| **ZAP-02** | Vulnerable JS Library | RP-02 |
| **ZAP-03** | Cookie Without Secure Flag | RP-03 |
| **ZAP-04, ZAP-06, ZAP-07** | Authentication request, session management response, user agent fuzzer | Section 7 |
| **ZAP-05** | Suspicious comments | Section 7 |
| **ZAP-08** | User controllable HTML attribute | RP-12 |
| **ZAP-09 to ZAP-12** | Alerts raised against Google servers | RP-13 and section 7 |
