# SC-C01 — AES-256-GCM field encryption (Member C)

**Threats:** TH-C01 (plaintext PII), TH-C05 (tampering without integrity)  
**Policy:** POL-CRYP-01–03  
**Key storage:** `Encryption:AesKey` via user-secrets (SC-C04)

## What is encrypted

On `Patient` (transparent via EF ValueConverters):

- Phone  
- Address  
- BloodGroup  
- EmergencyContact  

UI and C# code still see **plaintext**. SQL Server stores **Base64(nonce | ciphertext | tag)**.

## Viva talking points

1. **AES-256-GCM** = encryption + authentication tag (detects tampering).  
2. **Unique 96-bit nonce** per encrypt — never reuse with the same key.  
3. **ValueConverter** = encrypt on SaveChanges, decrypt on query.  
4. Key is **not** in git — only in user-secrets / env.

## How to verify (VT-C01)

1. Run app with HTTPS profile; log in as Admin.  
2. Create or edit a patient with a known phone, e.g. `0771234567`.  
3. In SSMS:

```sql
USE HospitalMS;
SELECT TOP 5 Id, Name, Phone, Address, BloodGroup, EmergencyContact
FROM patients;
```

4. `Phone` etc. must look like Base64, **not** `0771234567`.  
5. In the UI, the same patient still shows the normal phone number.

## VT-C05 (integrity)

If one byte of ciphertext in SQL is changed, decrypt throws `CryptographicException` (auth tag fail).

## Legacy rows

Rows saved **before** SC-C01 may still be plaintext. Decrypt accepts non-Base64 as legacy plaintext. **Re-save** those patients once to encrypt them.
