# One-time SonarCloud + GitHub secret setup (Udara)

Do this once so `.github/workflows/sonarcloud.yml` can upload analysis.

## 1. SonarCloud project

1. Sign in at https://sonarcloud.io with the **AsithaUdara** GitHub account.
2. **Analyze new project** → import `AsithaUdara/Hospital-Management-System`.
3. Confirm organization key and project key. Expected defaults (adjust workflow if Sonar shows different values):
   - Organization: `asithaudara`
   - Project key: `AsithaUdara_Hospital-Management-System`
4. Choose **GitHub Actions** as the analysis method when prompted.
5. On **Analysis method**, turn **Automatic analysis Off**. CI and AutoScan cannot run together.

## 2. Analysis token

1. SonarCloud → account → **My Account** → **Security** → Generate token (name e.g. `sims-hms-gha`).
2. Copy the token once.

## 3. GitHub Actions secret

Repository → **Settings** → **Secrets and variables** → **Actions** → **New repository secret**:

| Name | Value |
|------|--------|
| `SONAR_TOKEN` | (paste SonarCloud token) |

Do **not** commit the token, put it in screenshots of the value, or store it in `appsettings.json`.

## 4. If org/project key differs

Edit `.github/workflows/sonarcloud.yml` and `sonar-project.properties` so `/o:` and `/k:` match the SonarCloud UI exactly, then push again.

## 5. Trigger

```powershell
git push -u origin docs/secure-coding-scans
```

Then open **Actions** → **SonarCloud Analysis** → confirm success. Capture dashboard + Actions screenshots into this folder.
