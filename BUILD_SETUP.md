# Ghost Run cloud Android build

This repository now includes a GitHub Actions workflow at `.github/workflows/android-build.yml`.

## Build environment
- Unity Editor: 6000.0.46f1 (Unity 6)
- Android target API: 36
- Minimum Android API: 26
- Architecture: ARM64
- Application ID: com.ghostgroup.ghostrun
- Build outputs: APK for device testing; signed AAB for Google Play

Unity 6000.0.46f1 is selected because Unity documents API 36 support from this release onward. The original Unity 2020.3.26f1 project will be imported/upgraded by the Unity 6 editor in the CI runner. Upgrade/import errors must be reviewed in the workflow logs before the build can be considered successful.

## Required GitHub repository secrets

### Required for any Unity build
- `UNITY_LICENSE`: Unity Personal/Plus/Pro license activation file contents, stored as a GitHub Actions secret. GameCI documents that a Personal license needs a one-time manual activation per Unity version.

### Required only for signed AAB output
- `GHOSTRUN_KEYSTORE_BASE64`
- `GHOSTRUN_STORE_PASSWORD`
- `GHOSTRUN_KEY_ALIAS`
- `GHOSTRUN_KEY_PASSWORD`

Create a dedicated Ghost Run upload keystore. Do not reuse signing keys from PDFora, FreeBills, ConnectX or any other app. Keep the keystore and passwords private.

## Run
GitHub repository → Actions → Ghost Run Android CI → Run workflow → choose `apk`, `aab`, or `both`.

The APK is for internal device testing only. The AAB job stops safely until all four dedicated signing secrets are configured.

## Current known limitations
- The workflow does not silently create a Unity license. A valid `UNITY_LICENSE` secret must be provided by the repository owner.
- This workflow does not upload anything to Google Play.
- Game scenes, main-menu visuals, Android adaptive icon assets, and splash artwork still require Unity-side asset integration and a successful visual/device test.
- Third-party asset licences and Unity Ads / Analytics / Purchasing usage require a separate source and asset audit before commercial release.
