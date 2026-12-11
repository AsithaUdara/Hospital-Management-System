# SC-C02 — SQL Server TDE / encrypted backups (Member C)

**Status (Phase 3):** **Partial / residual** — TDE is not enabled on campus SQL Express / LocalDB.

**Threat:** TH-C01 / MU-C01 (stolen DB files or backups expose patient data at rest).

## Compensating control (verified)

**SC-C01** AES-256-GCM encrypts Patient `Phone`, `Address`, `BloodGroup`, and `EmergencyContact` before they hit SQL. A raw `SELECT` or `.bak` file still shows ciphertext for those columns (VT-C01 Pass on SQL Express).

Other at-rest helpers:

- **SC-C04** — connection string and AES key not in git
- OS disk encryption (BitLocker) — host-level, out of app scope

## Why TDE is residual here

| Environment | TDE available? |
|-------------|----------------|
| SQL Server Express (this team: `.\SQLEXPRESS`) | No (Express edition does not support TDE) |
| LocalDB | No |
| SQL Server Standard/Enterprise (production) | Yes — enable before go-live |

## Production TDE checklist (when admin rights exist)

1. Create a Database Master Key in `master`.
2. Create or import a server certificate; back up the cert + private key offline.
3. Create a Database Encryption Key in `HospitalMS`.
4. `ALTER DATABASE HospitalMS SET ENCRYPTION ON;`
5. Confirm: `sys.dm_database_encryption_keys` → `encryption_state = 3` (encrypted).
6. Prefer encrypted backups; store media and cert backups separately.

## Residual risk wording (report / Threat Dragon)

> SC-C02 (TDE) remains **partial**: SQL Express used for Phase 3 cannot enable Transparent Data Encryption. Field-level encryption (SC-C01) and secrets hygiene (SC-C04) are the primary at-rest controls verified. Recommend enabling TDE on production SQL Server (Standard+) before go-live; until then mark TH-C01 residual for full-disk/DB-file theft of non-encrypted columns (e.g. Name).

## Viva one-liner

> “We document TDE as residual because Express has no TDE; SC-C01 field encryption is the control we could prove on this stack.”
