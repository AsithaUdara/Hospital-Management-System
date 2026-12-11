# Phase 3 — Member C residual risks

| ID | Issue | Severity | Compensating / next step | Status |
|----|-------|----------|--------------------------|--------|
| SC-C02 / R-CRYP | SQL Express cannot enable TDE | Medium | SC-C01 field encryption; enable TDE on production SQL Standard+ | Partial |
| VT-C02 | `TrustServerCertificate=True` on local Express | Medium | Keep `Encrypt=True`; staging/prod use CA SQL cert + `TrustServerCertificate=False` | Partial |
| R-CRYP-01 | Rows written before SC-C01 may still be plaintext | Medium | Re-save patient once; decrypt accepts legacy plaintext | Open (ops) |
| Name / Age / Gender | Not field-encrypted (lower sensitivity / search) | Low | Covered partly by TDE when available; access control (Member B) | Accepted for Phase 3 |

See also: `SC-C02-TDE-Notes.md`, `SC-C03-SQL-TLS.md`.
