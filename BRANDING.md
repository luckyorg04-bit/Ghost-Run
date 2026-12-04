# Ghost Run — Brand & Rebrand Specification

## Brand identity
- Product name: Ghost Run
- Publisher / company: Ghost Group of Industries
- Android application ID: `com.ghostgroup.ghostrun`
- Version: `1.0.0`
- Genre: 3D endless runner
- Visual direction: near-black / charcoal, electric-lime accents, white ghost mascot.

## Completed repository changes
- Unity Player Settings company name set to Ghost Group of Industries.
- Unity Player Settings product name set to Ghost Run.
- Android application ID set to `com.ghostgroup.ghostrun`.
- Bundle version set to `1.0.0`.
- Android Internet permission enabled.
- Test-only 9,000 starting stars removed; new players start at zero.
- README updated and upstream MIT attribution retained.
- Ghost Run brand artwork exported separately in the project handoff ZIP.

## Not yet applied inside Unity
- The generated icon and splash image are not yet imported into the Unity project or assigned to Android icon/splash slots.
- MainMenu.unity has not been visually redesigned. Scene references and serialized Unity UI should be changed and validated inside the Unity Editor.
- No Ghost Run APK/AAB has been built or tested.
- Unity splash remains enabled; check the exact Unity Editor licence terms before changing it.

## Technical blockers before Android release
- Project uses Unity Editor 2020.3.26f1.
- Android target SDK is currently Unity default (Player Settings value 0), not explicitly configured.
- Google Play requires new apps and updates to target Android 16 / API 36 from 31 August 2026. Upgrade to a Unity Editor/toolchain that supports API 36, then build and validate. Do not assume the current Unity 2020 project is Play-ready.
- Minimum SDK is currently 19; review the device support requirement and plugin compatibility during the Unity upgrade.
- Unity Ads 3.7.5, Analytics 3.6.11 and Purchasing 4.0.3 are listed in Packages/manifest.json. Repository code search found no direct C# references to their main APIs, but packages remain installed pending an Editor-level dependency and scene audit. Do not claim they are removed or fully configured.
- Android Internet permission is enabled to support network SDKs if later used. This does not configure ads or consent.

## Asset and legal audit
- Upstream project is MIT licensed. Retain the original copyright and permission notice in LICENSE.
- The MIT licence does not automatically clear third-party assets bundled in the project. Fonts, music, sound effects, models, textures, plugins and other imported assets need individual provenance/licence review before commercial distribution.
- The generated Ghost Run mascot artwork was created for this rebrand. It is included in the separate brand-asset handoff ZIP; it has not yet been committed into this repository.

## Release acceptance checklist
1. Open the project in a compatible Unity Editor and resolve all import/package errors.
2. Import the generated Ghost Run icon and splash artwork; configure Android icon variants and splash.
3. Redesign the main menu and any remaining old-brand UI in the Editor.
4. Audit/remove/configure ad, analytics and purchasing packages intentionally; add consent and privacy disclosures if applicable.
5. Review third-party asset licences and document the results.
6. Upgrade the Android toolchain and explicitly target API 36 or later.
7. Build a fresh APK, install on a physical Android device, and test menu, gameplay, pause, restart, audio, persistence, permissions and any network SDKs.
8. Generate an AAB only after device testing passes.
9. Prepare Play listing assets, privacy policy, Data Safety, ads declaration and content rating based on the final build.

## Upstream attribution
Ghost Run is based on the MIT-licensed Lets Run project by Tejas Badone:
https://github.com/tejasbadone/letsrun

Keep the upstream copyright and MIT permission notice in the distributed source. Third-party assets may have separate terms.
