# Final Security Testing Report

**IS4660 - Corporate Information Security Management**  
**SIMS Hospital Management System - Secure Coding Phase (SAST & DAST)**  
18 December 2026

| Item | Details |
|---|---|
| Prepared by | Member 06 - Kaushalya T.V.S. (225053B) |
| Faculty | Faculty of Information Technology, University of Moratuwa |
| Assessed branch | dev (after PR #6) |
| Assessed commit | 31b62c00141268330538485f9a8d57101e348725 |
| Report status | Consolidated baseline assessment; remediation planned, not re-tested |

## 1. Executive summary

The team assessed the SIMS Hospital Management System using Static Application Security Testing (SAST) with SonarQube and Dynamic Application Security Testing (DAST) with OWASP ZAP. Both assessments refer to the same development commit, 31b62c0, and were completed on 18 December 2026. The objective was to identify weaknesses in the implemented application, review the reported findings and establish an actionable remediation plan.

SonarQube reported 50 issues: 3 bugs, 47 code smells, 0 vulnerabilities and 0 security hotspots. ZAP reported 12 alert types across the exported sites: 0 High, 2 Medium, 4 Low and 6 Informational. Three application-level security weaknesses were confirmed during the review: allowance of inline styles in the Content Security Policy (CSP), an outdated jQuery Validation library and two cookies missing the Secure flag. No P1 action was identified in the supplied assessment. No confirmed exploitable vulnerability was demonstrated; the results do not establish that the application is free of vulnerabilities.

The Member 05 remediation plan accounts for all 62 reported findings and groups the work into 14 planned actions. Seven findings are assigned P2, 42 are P3 fix/check items and 13 are categorized as requiring no direct finding-level fix. Six actions are P2 and eight P3, including follow-up activities that are not separate scanner findings. The team should address the scheduled security improvements and validate them through regression testing and repeat scans. [2–5]

## 2. Scope and testing environment

| Item | SAST | DAST |
|---|---|---|
| System | ASP.NET Core 8 MVC solution | Running SIMS HMS, Admin and User areas |
| Environment | Local SonarQube server | HTTPS localhost:7214 |
| Date | 18 Dec 2026, 16:37 (UTC+05:30) | 18 Dec 2026; report generated 10:10:53 (export time) |
| Source version | dev, 31b62c0 | dev, 31b62c0 |
| Tool | SonarQube Community Build 26.12.0.136340; SonarScanner for .NET 12.2.0 | OWASP ZAP 2.17.1 |
| Coverage scope | HospitalManagementSystemMVC.sln: web, Models and Dataaccess; C#, Razor, JavaScript and CSS | Authenticated automated scan; 78 localhost endpoints reported |
| Boundaries | Excluded wwwroot/lib, bin, obj, _tmp_* and .sonarqube | Local test app only; export also includes incidental Google browser traffic |

The supplied reports and Member 03 branch evidence identify the same full commit. No production system was intentionally scanned. The results refer only to that local test environment and the code included within those scan boundaries. [1–4]

## 3. SAST methodology

1. The team selected the integrated dev revision after PR #6 as the assessment baseline.
2. SonarScanner for .NET analyzed the solution through a local SonarQube Community Build server using the default, unmodified Sonar way quality profile and quality gate. The analysis included compiler and .NET analyzer warnings imported during the build.
3. Generated build output, scratch projects and third-party libraries were excluded as listed in Section 2. The team recorded the overall-code metrics and identified findings SQ-001 to SQ-050.
4. Member 02 reviewed each finding against the corresponding source file and line, including surrounding logic, relevant callers and applicable rules. Findings were categorized as confirmed, confirmed by design, accepted or false positive, then assigned remediation priorities.
5. The SAST report, issue analysis and screenshots were used to consolidate the remediation actions. The separate Member 01 workflow YAML, pipeline execution evidence and raw CSV exports should be confirmed in the repository before submission; the supplied documents substantiate the scan results but do not independently establish a successful automated CI run. [1, 2]

## 4. DAST methodology

1. Member 03 ran the local application using the HTTPS launch profile and recorded the target, branch and commit. The target was https://localhost:7214/.
2. OWASP ZAP 2.17.1 was configured against the local application. The scan was reported as authenticated, and evidence shows routes in both Admin and User areas.
3. The traditional spider discovered application resources, followed by an active scan of the test application. The scan evidence records progress and site coverage; the export identifies 78 localhost endpoints.
4. Member 03 exported the HTML report. Member 04 reviewed eight alert types, including the affected URL, method, evidence, risk and potential impact. Member 05 accounted for the remaining four alert types and consolidated the decisions. The two supplied copies of the HTML export are byte-identical.
5. The raw export includes incidental Google browser traffic on two external hosts. Findings raised solely against those hosts were excluded from application remediation. Cache-control also included three localhost instances, and was treated as informational. The package should retain the original report in its evidence folder with this scope qualification. [3–5]

## 5. Consolidated scan results

### 5.1 SonarQube results

| Metric | Result |
|---|---|
| Lines of code | 17,892 |
| Issues by type | 3 bugs; 47 code smells; 0 vulnerabilities |
| Security hotspots | 0 |
| Security rating | A (0 security issues) |
| Reliability rating | E (12 reliability issues; driven by SQ-004, reviewed as a CSS false positive) |
| Maintainability rating | A (41 maintainability issues) |
| Coverage / duplication | 0.0% / 2.0% |
| Severity | 7 Blocker; 35 Medium; 8 Info |
| Estimated remediation effort | 1 h 18 min (tool estimate) |

Quality gate: Passed with no conditions evaluated (first analysis, so there was no new code). All default Sonar way conditions apply to new code, including no new issues, review of new hotspots, at least 80% new-code coverage and no more than 3% new-code duplication. The pass is therefore not evidence that the code meets those conditions. The solution had no test project and coverage was 0%. The reported Blocker items reflect code-quality or reliability rules, not security vulnerabilities. Quality counts can overlap. [1, 2]

| Code-review decision | Findings |
|---|---:|
| Confirmed | 40 |
| Confirmed by design | 5 |
| Accepted / won't fix | 4 |
| False positive | 1 |
| Total | 50 |

Member 02 assigned 4 findings to P2 (SQ-005 to SQ-007 and SQ-016), 41 to P3 and 5 to no action. [2]

### 5.2 OWASP ZAP results

| Risk | Alert types | Interpretation |
|---|---:|---|
| High | 0 | No High alerts reported |
| Medium | 2 | Two confirmed application weaknesses |
| Low | 4 | One confirmed application weakness; three external-only alerts |
| Informational | 6 | Detections and follow-up checks; no confirmed exploit |
| Total | 12 | Entire export, including background traffic |

ZAP recorded alert types rather than 12 unique exploitable vulnerabilities. The application-specific confirmed weaknesses are detailed in Section 6. The 14 potential XSS instances under one informational alert require manual checking; they are not 14 confirmed XSS vulnerabilities. [3–5]

### 5.3 Consolidated disposition

| Priority / decision | SAST | DAST | Total |
|---|---:|---:|---:|
| P1 - urgent finding | 0 | 0 | 0 |
| P2 - fix needed | 4 | 3 | 7 |
| P3 - fix/check | 41 | 1 | 42 |
| No direct finding-level fix | 5 | 8 | 13 |
| Total | 50 | 12 | 62 |

The disposition counts follow Member 05's Section 2.2. The plan also contains cross-cutting actions for testing, scan scope and false-positive administration; these are not extra findings. [5]

## 6. Security findings and review decisions

### 6.1 Confirmed application weaknesses

| ID and risk | Affected component | Evidence and potential impact |
|---|---|---|
| ZAP-001 (Medium) | CSP on /, Login and LoginWith2fa; SecurityHeadersMiddleware.cs | style-src allows 'unsafe-inline'. This weakens the policy's restrictions on injected styles, without demonstrating an exploit. |
| ZAP-002 (Medium) | /lib/jquery-validation/dist/jquery.validate.min.js | ZAP identified version 1.19.5 and CVE-2025-3573. A vulnerable dependency is present; exploitability in these forms was not tested. |
| ZAP-003 (Low) | Login and LoginWith2fa; antiforgery and TempData cookies | Secure flag missing for the two reported cookie types. This weakens HTTPS-only cookie protection. Existing HTTPS redirection and HSTS reduce exposure. The authentication cookie was not flagged. |

### 6.2 Other DAST alert dispositions

| ID | Alert | Risk and review outcome |
|---|---|---|
| ZAP-004 | Authentication request identified | Info; detection only |
| ZAP-005 | Suspicious comments | Info; Member 05 classified the notification-script keyword match as non-actionable |
| ZAP-006 | Session management response identified | Info; detection only |
| ZAP-007 | User Agent Fuzzer | Info; response variation does not establish a vulnerability |
| ZAP-008 | User-controllable HTML attribute | Info; 14 potential XSS hotspots warrant manual encoding verification (P3) |
| ZAP-009 | Server version disclosure | Low; external-only Google host |
| ZAP-010 | HSTS header not set | Low; external-only Google hosts |
| ZAP-011 | X-Content-Type-Options missing | Low; external-only Google host |
| ZAP-012 | Re-examine cache-control | Info; external and localhost; sign-in pages already send no-cache, no-store |

ID convention: the guide uses three-digit IDs (ZAP-001 to ZAP-012). Members 04 and 05 use ZAP-01 to ZAP-12 for the same respective alerts. The two formats are equivalent; no source IDs have been reassigned. [3–5]

### 6.3 Significant SAST findings

| Finding IDs | Location / decision | Impact and action |
|---|---|---|
| SQ-005 to SQ-007 | Department.js, Doctors.js and Patient.js; P2 | Undeclared DataTable assignment overwrites the library global; latent reliability issue. Remediate with local variables. |
| SQ-016 | ChangePassword.cshtml; P2 | Label is not associated with new-password input; accessibility defect on a security-related page. Link label and input. |
| SQ-004 | bootstats.css; false positive | Valid CSS auto value for -moz-user-select. Record the false-positive decision in SonarQube; do not change working theme styling just to satisfy the rule. |
| SQ-048 to SQ-050 | SecurityHeadersMiddleware.cs; P3 | Typed header property suggestions; preserve the current header values while refactoring. |

Remaining SAST issues primarily concern nullability, audit interceptor readability, accessibility, analyzer suggestions and generated code. They are mapped in the action plan; no new SAST finding is introduced here. [1, 2, 5]

## 7. Consolidated remediation action plan

All actions below are Planned, as reported by Member 05. The proposed owners and target dates are subject to team confirmation. P2 means next sprint or the documented near-term target; P3 is lower-priority cleanup, residual-risk review or verification. No P1 finding was identified. [5, 6]

### 7.1 P2 actions

| Action / finding ID | Planned change and validation | Suggested owner | Target |
|---|---|---|---|
| RP-01 / ZAP-001 | Move inline styles to CSS; remove unsafe-inline from style-src. Re-scan CSP and verify page styling. | Kaushalya T.V.S. | 29 Dec 2026 |
| RP-02 / ZAP-002 | Upgrade jQuery Validation to a supported fixed version after compatibility/advisory review. Re-scan and test forms. | Kaushalya T.V.S. | 29 Dec 2026 |
| RP-03 / ZAP-003 | Enforce Secure on antiforgery and TempData cookies. Check HTTPS response headers and re-scan. | Bandara L.J.M.G.P. | 29 Dec 2026 |
| RP-04 / SQ-016 | Associate the Change Password label and input. Verify focus and re-run SonarQube. | Bandara L.J.M.G.P. | 29 Dec 2026 |
| RP-05 / SQ-005–007 | Use local DataTables variables, including related Appointment.js cleanup; confirm all tables load and re-scan. | Kaushalya T.V.S. | 29 Dec 2026 |
| RP-06 / SAST coverage | Add security regression tests, establish a new-code baseline and evaluate the quality gate. | Member 01 + control owners | 15 Jan 2027 |

### 7.2 P3 actions

| Action / finding ID | Planned change and validation | Suggested owner | Target |
|---|---|---|---|
| RP-07 / SQ-014, SQ-021–042 | Address nullability without unintended database/schema changes; build and check migrations. | Deshapriya B.G.A.U. | 31 Jan 2027 |
| RP-08 / SQ-001–003, SQ-008–012 | Rename async parameter; consider separate sync/async helpers. Verify audit writing. | Mayadunna M.W.S. | 31 Jan 2027 |
| RP-09 / SQ-015, SQ-019 | Correct dashboard table headers and registration autocomplete. Verify accessibility and autofill. | Nirodya P.G.S.; Bandara L.J.M.G.P. | 31 Jan 2027 |
| RP-10 / SQ-020, SQ-046–050 | Use typed headers, RunAsync and authorization builder; verify behavior and header values. Coordinate with RP-01. | Kaushalya T.V.S.; Abeywardana I.A.; Bandara L.J.M.G.P. | 31 Jan 2027 |
| RP-11 / SQ-044–045 | Simplify constant-array repository calls. Verify query results. | Deshapriya B.G.A.U. | 31 Jan 2027 |
| RP-12 / ZAP-008 | Manually check output encoding on login/registration and record whether XSS is reproducible. | Bandara L.J.M.G.P. + M04 | 29 Dec 2026 |
| RP-13 / ZAP-009–012 | Repeat the scan with browser background traffic excluded; complete the alert analysis. | Members 03 & 04 | 28 Dec 2026 |
| RP-14 / SQ-004 | Record CSS false positive; evaluate excluding vendored theme and recheck reliability rating. | Members 01 & 02 | 28 Dec 2026 |

The Member 05 schedule proposes repeat scans on 29 December, updating evidence on 30 December and a viva on 31 December; RP-06 has a later row-specific target (15 January 2027). The team should confirm these dates and owners. RP-13 and RP-14 are administrative/verification follow-ups on findings otherwise classified as requiring no direct remediation. Do not count these activities as additional findings.

## 8. Verification, limitations and residual risk

The scans and source review establish a baseline assessment, not closure of the remediation actions. After approval, each owner should implement the agreed change on a feature branch, obtain pull-request review, and verify the relevant behaviour. Repeat SonarQube and ZAP on the same updated dev commit, compare findings by shared ID, retain the new evidence and update the action-plan status. Any residual risk acceptance should have an owner and rationale.

Limitations:
- The first SonarQube quality gate did not evaluate conditions, and test coverage was 0%. This is an evidence gap, not a passed regression test.
- Third-party wwwroot/lib was excluded from SAST; vulnerable NuGet packages were not assessed by the supplied reports. Dependency review is recommended.
- DAST reflects one reported authenticated automated scan, not exhaustive testing of every role, session, endpoint or business-logic path. Manual authorization, CSRF and XSS checks remain useful.
- External browser traffic broadened the raw ZAP export; repeat scans should isolate localhost. The export reports 35 ZAP warnings which were not investigated in the supplied analysis.
- Threat Dragon mitigation status must be established using the control-specific verification evidence, not scanner results alone.
- Member 01 pipeline evidence, raw SAST CSVs and actual repository folder completeness were not supplied directly for this consolidation. No new scan or code change was made by Member 06. [1–6]

## 9. Conclusion

The baseline security testing and review were completed on the stated development revision. SonarQube did not identify vulnerabilities or security hotspots, while ZAP and manual report analysis identified three confirmed configuration/dependency weaknesses and an informational XSS follow-up. The consolidated action plan records the required improvement work with proposed ownership and dates. The appropriate next step is to review and approve the plan, complete the prioritized actions and verify them with repeat scans and targeted tests. Open findings remain planned until supported closure evidence is available.

## 10. References and supporting evidence

The records below are the sources used to prepare this report. Repository paths refer to the designated member folders under docs/evidence/members/. Keep the original evidence with its owner; do not duplicate other members' files into Member 06's folder.

| Ref. | Source supplied / evidence | Designated repository folder |
|---|---|---|
| [1] | Phase3-Output02-SonarQube-SAST-Report.docx (18 Dec 2026), including screenshots | member-02-sast-analysis/; pipeline/export originals in member-01-sonarqube-pipeline/ |
| [2] | Phase3-Output03-SAST-Findings-Analysis-Code-Review.docx (18 Dec 2026) | member-02-sast-analysis/ |
| [3] | Member 03 - OWASP ZAP Configuration & DAST Scan.zip; branch/commit note, screenshots and 2026-12-18-ZAP-Report-.html | member-03-zap-dast-scan/ |
| [4] | Member 04 - DAST Findings Analysis Report.pdf; Member 04 - ZAP-Report-.html (identical to Member 03 export) | member-04-dast-analysis/ |
| [5] | Consolidated Security Remediation Action Plan (Member 05).docx (18 Dec 2026), Sections 2–9 and Appendix | member-05-remediation-plan/ |
| [6] | Phase3-Team-Folder-Guide (1).pdf; Deliverables List.pdf; lecturer's implementation submission notice | Team instructions supplied separately |

For submission, confirm the team identifier: the SAST reports use Group 05 whereas the Member 05 action-plan cover identifies Team 18. This report uses the project name without imposing a group-number correction. The action-plan author should confirm or correct the cover if required.
