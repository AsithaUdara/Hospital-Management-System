# SAST analysis (Member 2) — Output 03

**Word deliverable:** [`Phase3-Output03-SAST-Code-Review.docx`](Phase3-Output03-SAST-Code-Review.docx)

Review date: 2026-12-18 · Source: `docs/evidence/sonarqube/sonar-issues.csv` (SQ-001 … SQ-050)

## Summary

| Decision | Count |
|----------|------:|
| Confirmed | 46 |
| False Positive | 2 |
| Needs Review | 2 |
| **Total** | **50** |

Sonar: vulnerabilities 0 · hotspots 0 · bugs (type) 3 · Quality Gate OK.

## Priority for Member 5

- **P1:** SQ-005–007, SQ-040–042  
- **P2:** SQ-030, SQ-032–037  
- **P3:** SQ-001–003, SQ-008–029  
- **Defer/accept:** SQ-004, SQ-031 (FP); SQ-038–039 (Needs Review); SQ-043–050 (INFO)

## FP / Needs Review notes

| ID | Decision | Note |
|----|----------|------|
| SQ-004 | False Positive | Vendor `bootstats.css` |
| SQ-031 | False Positive | EF migration scaffold name |
| SQ-038 / SQ-039 | Needs Review | 2FA/recovery `autofocus` UX vs a11y |

Full Decision / Impact / Remediation for all 50 IDs is in the Word document.
