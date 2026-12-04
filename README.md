# Ghost Run

Ghost Run is a rebrand and development fork of the original **Lets Run** Unity 3D endless-runner project.

## Project identity
- Product: **Ghost Run**
- Publisher / company: **Ghost Group of Industries**
- Android application ID: `com.ghostgroup.ghostrun`
- Release version: **1.0.0**
- Genre: **3D endless runner**
- Cloud build editor: **Unity 6000.0.46f1 (Unity 6)**

## Current status
The repository contains the Ghost Run product identity, Android package ID, ARM64/API 36 build configuration, a GitHub Actions cloud-build workflow, and a runtime title overlay for the main menu.

**This repository is not yet a verified release.** No successful Ghost Run APK/AAB or device test has been confirmed. The original `LetsRun.apk` is an upstream build and must not be distributed as Ghost Run.

## Cloud Android build
See [BUILD_SETUP.md](BUILD_SETUP.md). A valid `UNITY_LICENSE` GitHub Actions secret is required for any build. A signed Play Store AAB additionally requires a dedicated Ghost Run upload keystore and four `GHOSTRUN_*` secrets.

The workflow is configured for:
- Android ARM64
- Minimum Android API 26
- Target Android API 36
- Package ID `com.ghostgroup.ghostrun`

The project was authored with Unity 2020.3.26f1 and the cloud workflow imports it with Unity 6000.0.46f1. Unity upgrade/import compatibility is not yet verified; inspect CI logs and fix any import or API errors before release.

## Monetization status
No working ad SDK integration, ad placement, Play Billing product, subscription flow, or purchase restore implementation has been verified. Unity Ads, Analytics and Purchasing packages are present in `Packages/manifest.json`, but package presence alone does not mean monetization is configured. Do not advertise subscriptions or ads until the implementation, store products, consent/privacy disclosures and real-device test are complete.

## Branding status
See [BRANDING.md](BRANDING.md) for the detailed checklist. Generated Ghost Run icon and splash artwork was prepared separately, but is not yet committed or assigned in Unity Player Settings. The existing Unity splash screen remains enabled.

## Gameplay
The source project includes an endless running track, obstacles, collectible stars, avatar selection/shop, power-ups, collision animations and audio.

## Upstream project and attribution
This project is based on **Lets Run** by Tejas Badone:
https://github.com/tejasbadone/letsrun

The upstream project is distributed under the MIT License. The original copyright and permission notice are retained in [LICENSE](LICENSE). MIT does not automatically clear third-party assets bundled in the project. Models, textures, fonts, music, sound effects, plugins and other imported materials require their own licence/provenance review before commercial distribution.
