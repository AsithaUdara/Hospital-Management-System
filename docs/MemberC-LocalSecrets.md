# Member C — Local secrets (SC-C04 / POL-CRYP-06–07)

**Why:** Real connection strings and encryption keys must not live in git.  
If the repo leaks, attackers must not get a ready-made DB connection or AES key.

**Runtime:** ASP.NET Core loads user-secrets automatically in Development (because `UserSecretsId` is in the web `.csproj`).

---

## 1. Go to the web project

```powershell
cd "c:\Users\ASUS\Desktop\cis mini project\Mini Project Repo\Hospital-Management-System\HospitalManagementSystemweb"
```

## 2. Set the DB connection (SQL Express on this team)

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=HospitalMS;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True"
```

### SC-C03 note (viva)

- **Local Express:** `Encrypt=True` is required; `TrustServerCertificate=True` is allowed for the self-signed Express cert (startup logs a warning).
- **Production / staging:** `Encrypt=True;TrustServerCertificate=False` with a CA-signed SQL certificate (startup fails if TrustServerCertificate=True).
- Full write-up: `docs/SC-C03-SQL-TLS.md`. TDE residual: `docs/SC-C02-TDE-Notes.md`.

## 3. Generate a 32-byte AES key (for SC-C01 later) and store it

```powershell
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
$key = [Convert]::ToBase64String($bytes)
$key
dotnet user-secrets set "Encryption:AesKey" $key
```

Save the key somewhere safe for the team (password manager) — if you lose it, encrypted patient fields cannot be decrypted.

## 4. List what is stored (never commit this output)

```powershell
dotnet user-secrets list
```

## 5. Optional: gitignored Development file

```powershell
copy appsettings.Development.json.example appsettings.Development.json
```

`appsettings.Development.json` is gitignored.

## 6. Staging / production

Prefer environment variables:

- `ConnectionStrings__DefaultConnection`
- `Encryption__AesKey`

## 7. Verify nothing secret is tracked (VT-C03)

```powershell
cd ..
git grep -n "SQLEXPRESS" -- "*.json"
```

`appsettings.json` must only show `REPLACE_VIA_USER_SECRETS_OR_ENV`.
