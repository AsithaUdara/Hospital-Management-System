# Phase 3 submission checklist

SIMS Hospital Management System, IS4660  
Prepared by Member 06 (Kaushalya T.V.S., 225053B)  
18 December 2026

**Status definitions:** [x] = available in the supplied material or prepared by Member 06; [ ] = requires confirmation, handoff or submission. The checks below do not assert that teammates have already committed the evidence or that the lecturer has received anything.

## A. Internal team deliverables

| No. | Deliverable | Owner | Evidence received / review status |
|---|---|---|---|
| 01 | Pipeline configuration, YAML and execution evidence | M01 | Pending direct receipt/repo check. SAST Output 02 describes completed local analysis; it is not pipeline execution proof. |
| 02 | SonarQube SAST report | M02 | Received; 50 issues, scan details and screenshots. |
| 03 | SAST findings analysis and code review | M02 | Received; SQ-001–050 reviewed. Check raw sonar-issues.csv, sonar-review.csv and member5-handoff.md in repo. |
| 04 | OWASP ZAP configuration/target/scan evidence | M03 | Received ZIP; configuration, target, execution, summary screenshots and branch note. Check zap-how-we-scanned.md and original folder. |
| 05 | OWASP ZAP HTML report | M03/M04 | Received; the two HTML exports are byte-identical. Keep original report in its designated folder(s). |
| 06 | DAST findings analysis | M04 | Received; eight alerts detailed; Member 05 accounts for four remaining alerts. Check repo dast-analysis.md and any optional CSV. |
| 07 | Consolidated remediation action plan | M05 | Received; all 62 findings mapped, 14 planned actions. Verify cover team identifier, suggested owners and dates. |
| 08 | Final Security Testing Report | M06 | Prepared as Markdown, Word and PDF; includes methodology, results, action plan, limitations and evidence references. |

## B. Quality and evidence checks

- [x] Both scans refer to dev at 31b62c00141268330538485f9a8d57101e348725.
- [x] Scan date, versions, local target and scan methods recorded.
- [x] SonarQube quality gate wording: Passed with no conditions evaluated (first analysis, so there was no new code).
- [x] Reconciled 50 SAST issues + 12 DAST alert types = 62 findings; 7 P2 + 42 P3 + 13 no direct finding-level fix = 62.
- [x] Recorded 0 High ZAP alerts, 0 SonarQube vulnerabilities and 0 hotspots with caveats.
- [x] Distinguished incidental external ZAP traffic and potential XSS from confirmed local weaknesses.
- [x] Preserved finding ID mapping (ZAP-01 = ZAP-001 etc.).
- [x] Recorded remediation actions as Planned, not completed or verified.
- [x] No credentials, connection strings, keys, token values, real patient records or raw cookies intentionally included in Member 06's new documents.
- [ ] Confirm Member 01 execution screenshots and workflow YAML and the SAST CSVs in their designated folders.
- [ ] Confirm all other member-folder README status lines and required Markdown/CSV evidence; ask the responsible member to fix omissions.
- [ ] Confirm group identifier with action-plan author: SAST says Group 05; action plan cover says Team 18. Check the owner/date proposals and the later RP-06 target.
- [ ] Inspect all originals and screenshots for secrets/personal data before creating any broader submission ZIP or uploading (including session cookies, antiforgery tokens, passwords, API keys and connection strings). Do not upload sensitive evidence; ask the owner to redact it in their own folder.
- [x] Final six-slide deck prepared in PDF and PowerPoint; rendered and reviewed for legibility.
- [ ] Confirm final action-plan format required by lecturer's submission portal; verify the approved version before upload.
- [ ] Do not mark Threat Dragon risks as Mitigated using these scans alone.
- [ ] Team leader confirms submission-ready package and submits two lecturer-required files.

## C. Lecturer's implementation submission

1. Action plan based on SAST findings: use Member 05's consolidated action plan (includes explicit SAST mappings as well as DAST); confirm cover information and any required file format first.
2. Short slide deck explaining work completed: export to PDF and upload.
3. The final security testing report and checklist are internal guide deliverables; upload the report separately only if the lecturer/platform or team leader also requires it.

## D. Git hand-off (Member 06 only)

Repository folder: `docs/evidence/members/member-06-final-submission/`  
Branch: `docs/secure-coding-scans`

From the local repo root, first check `git status`. With a clean working tree, run:

```powershell
git fetch origin
git checkout docs/secure-coding-scans
git pull --ff-only origin docs/secure-coding-scans
```

Copy the prepared report and checklist into the existing Member 06 folder. Update only the Status line of the existing README to describe the prepared files and pending evidence checks; preserve its other contents. Do not overwrite other members' files. Then verify and stage only the Member 06 folder:

```powershell
git status --short
git add docs/evidence/members/member-06-final-submission/
git --no-pager diff --cached --stat
git --no-pager diff --cached --check
git commit -m "docs: Member 6 finalize security testing report and submission checklist"
git push origin docs/secure-coding-scans
git status
```

If unrelated changes are staged, stop before committing and unstage only those paths. If fast-forward pull fails, stop and ask the team to coordinate; do not force-push. Tell the group once the push is successful. Changes to dev must go through a pull request. This checklist does not authorize changing application code or other members' files.
