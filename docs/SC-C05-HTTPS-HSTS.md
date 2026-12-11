# SC-C05 — HTTPS and HSTS (Member C)

**Threat:** TH-C04 (unencrypted / weakly protected traffic)  
**Policy:** POL-CRYP-04  
**Depends on / supports:** Member A SC-A04 (`CookieSecurePolicy.Always`)

## What we configured

1. `AddHsts` — `MaxAge = 365 days` (31,536,000 seconds), `IncludeSubDomains = true`
2. `UseHsts()` — also in Development so VT-C04 can see the header locally
3. `UseHttpsRedirection()` — HTTP requests are redirected to HTTPS
4. Removed the HTTP-only launch profile — use `--launch-profile https`

## How to verify (VT-C04)

```powershell
cd "...\HospitalManagementSystemweb"
dotnet run --launch-profile https
```

Open DevTools → Network → any response → look for:

```text
Strict-Transport-Security: max-age=31536000; includeSubDomains
```

## Viva one-liner

> “HSTS tells the browser to use HTTPS only for a year; with Member A’s Secure cookies, sessions cannot be sent over plain HTTP.”
