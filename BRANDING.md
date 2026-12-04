# Ghost Run — Brand, Monetization & Release Audit

## Brand identity
- Product: Ghost Run
- Publisher: Ghost Group of Industries
- Android application ID: `com.ghostgroup.ghostrun`
- Version: `1.0.0`
- Visual direction: near-black / charcoal, electric-lime accents, white ghost mascot.

## Implemented in repository
- Unity Player Settings company name and product name.
- Android package ID and bundle version.
- Android Internet permission.
- ARM64 target architecture and API 36 build defaults in the Editor build-settings script.
- Runtime main-menu title overlay script.
- GitHub Actions Android cloud-build workflow.
- New-player starting stars set to zero.
- Upstream MIT attribution retained.

## Branding work still not verified
- The Ghost Run icon and portrait/landscape splash artwork are prepared in the separate `GhostRun_Brand_Assets.zip` handoff, but are not yet imported into this repository or assigned to Unity Android icon/splash settings.
- The main-menu title overlay is code-added, not visually tested. It may need positioning/contrast adjustments after an actual Unity run.
- Existing scene artwork and UI have not been fully replaced. Inspect for original Lets Run branding before release.
- Unity splash screen is still enabled. Whether it can be suppressed depends on the applicable Unity licence terms; do not assume it can be removed under every licence.

## Android build configuration
- CI editor: Unity 6000.0.46f1.
- Android target API: 36.
- Minimum Android API: 26.
- Architecture: ARM64.
- Bundle ID: `com.ghostgroup.ghostrun`.

The source project was originally created with Unity 2020.3.26f1. Importing it into Unity 6 may require package, API, shader, serialization or scene fixes. A successful CI build and device test are mandatory release gates.

## Ads and subscription audit
The package manifest currently includes:
- `com.unity.ads` 3.7.5
- `com.unity.analytics` 3.6.11
- `com.unity.purchasing` 4.0.3

Repository source-code searches did not find direct calls to common Ads or Purchasing APIs (including `Advertisement`, `UnityEngine.Advertisements`, `UnityPurchasing`, `IStoreController`, `GoogleMobileAds` or `MobileAds`). This is a source-search result, not proof that the packages are unused: scene objects, serialized references, plugins or indirect calls may exist.

**No functional ad integration or subscription system is currently verified.** There are no confirmed ad unit IDs, placement rules, Play Billing product IDs, purchase/restore UI, entitlement handling or subscription validation. Do not claim the app is monetized. Before monetization:
1. Choose an ad provider and create the correct Android app/ad unit IDs.
2. Implement and test ads with test mode first; add frequency caps and avoid disruptive placements.
3. If subscriptions are offered, create Play Console subscription products and implement purchase, acknowledgement, entitlement, expiry and restore handling using a supported Billing library.
4. Add a privacy policy, data safety disclosures, consent flow where applicable, and accurate Play Console ads declarations.
5. Test on a physical Android device and verify purchases with Play licence testers.

## Asset and legal audit
- Upstream project is MIT licensed; retain the original copyright and permission notice in `LICENSE`.
- MIT does not grant rights to separately licensed third-party assets. Audit models, textures, fonts, music, sound effects, plugins and sample content individually.
- The Ghost Run mascot artwork was generated for this rebrand, but has not yet been integrated into the Unity project.

## Release acceptance checklist
1. Resolve Unity 6 import and package errors in CI.
2. Integrate and assign Ghost Run Android launcher/adaptive icon assets and splash artwork.
3. Inspect and redesign remaining old-brand UI in MainMenu and other scenes.
4. Complete third-party asset provenance/licence audit.
5. Decide whether ads, subscriptions, both or neither are included in v1; implement only after IDs/products and policy disclosures are ready.
6. Build a fresh APK and install it on a physical Android device.
7. Test menu, gameplay, pause, restart, audio, persistence, orientation, permissions and network behavior.
8. Generate and verify a signed AAB only after APK/device tests pass.
9. Prepare Play listing graphics, short/full descriptions, privacy policy, Data Safety, ads declaration and content rating from the final tested build.

## Upstream attribution
Based on the MIT-licensed Lets Run project by Tejas Badone:
https://github.com/tejasbadone/letsrun

Keep the upstream copyright and MIT permission notice in distributed source. Third-party assets may have separate terms.
