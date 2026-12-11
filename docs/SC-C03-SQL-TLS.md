# SC-C03 — SQL Server TLS in transit (Member C)

**Threat:** TH-C02 (eavesdropping on app ↔ SQL traffic).  
**Policy:** POL-CRYP-05 — encrypt the SQL connection; do not blindly trust unknown certs in production.

## Required connection string flags

| Flag | Local SQL Express (dev) | Staging / production |
|------|-------------------------|----------------------|
| `Encrypt=True` | **Required** | **Required** |
| `TrustServerCertificate=True` | Allowed (self-signed Express cert) | **Forbidden** |
| `TrustServerCertificate=False` | Optional if you install a trusted SQL cert | **Required** with a CA-signed SQL cert |

Team local secret (SQL Express):

```text
Server=.\SQLEXPRESS;Database=HospitalMS;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True
```

Production example (placeholders only — never commit real hosts):

```text
Server=sql.prod.example;Database=HospitalMS;User Id=...;Password=...;Encrypt=True;TrustServerCertificate=False
```

## Code enforcement

`SqlConnectionSecurity.EnsureCompliant` runs at startup (`Program.cs`):

- **Always:** refuses to start if `Encrypt` is missing or `False`.
- **Production:** also refuses if `TrustServerCertificate=True`.
- **Development:** allows `TrustServerCertificate=True` for Express, logs a warning.

## How to verify (VT-C02)

### Pass (local — encrypted channel, trusted self-signed)

1. Confirm user-secrets connection string has `Encrypt=True`.
2. Start the app; login / open Patients works.
3. Optional SSMS: connection properties → Encrypt = Mandatory / True.

**Result:** Partial Pass for Phase 3 (TLS on, but TrustServerCertificate=True).

### Full Pass (staging with CA cert)

1. Install a CA-signed certificate on SQL Server.
2. Set `Encrypt=True;TrustServerCertificate=False`.
3. App connects successfully.
4. Temporarily point at a host with an untrusted/wrong cert → connection **fails** (proves validation is active).

## Residual risk wording

> VT-C02 is **partial** on campus SQL Express: traffic is encrypted (`Encrypt=True`) but the self-signed SQL certificate is trusted via `TrustServerCertificate=True`. Production must use a CA-signed SQL certificate and `TrustServerCertificate=False`.

## Viva one-liner

> “Encrypt=True turns on TLS to SQL; TrustServerCertificate=True is only a local Express shortcut — production must validate the SQL cert.”
