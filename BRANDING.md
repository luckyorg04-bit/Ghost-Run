# Ghost Run — Brand & Rebrand Specification

## Brand identity
- Product name: Ghost Run
- Publisher / company: Ghost Group of Industries
- Android application ID: `com.ghostgroup.ghostrun`
- Initial release version: `1.0.0`
- Genre: 3D endless runner
- Working visual direction: dark charcoal base, electric lime accent, white typography, restrained ghost/velocity motif.
- Brand voice: energetic, concise, arcade-style.

## Required brand touchpoints
| Touchpoint | Current status | Acceptance criteria |
|---|---|---|
| Unity product name | Configured | Player Settings shows Ghost Run |
| Company / publisher | Configured | Player Settings shows Ghost Group of Industries |
| Android package ID | Configured | `com.ghostgroup.ghostrun` |
| Store/app display name | Pending Unity build validation | Device launcher displays Ghost Run |
| App icon (all Android densities) | Pending | Original artwork, no Lets Run branding |
| In-game title / main menu logo | Pending visual edit in Unity | Main menu visibly says Ghost Run |
| Custom launch/splash artwork | Pending | Ghost Run artwork, subject to Unity licence splash requirements |
| Unity splash screen | Not changed | Must follow the applicable Unity Editor licence; do not hide mandatory branding |
| Screenshots / Play listing graphics | Pending | Capture only from the tested Ghost Run build |
| Ads / monetization | Audit pending | Confirm SDK, app IDs, consent and ad placements before enabling |
| Privacy policy / Data Safety | Pending | Match actual SDKs and collected data |
| Third-party asset licences | Audit pending | Check each bundled asset/package separately |

## Visual direction
Use a distinctive original Ghost Run mark rather than copying upstream artwork. Recommended palette:
- Near-black: `#101318`
- Charcoal: `#202630`
- Electric lime: `#B7F34A`
- White: `#F5F7FA`
- Muted grey: `#9AA4B2`

## Release gates
1. Open the project in the exact Unity version and confirm import succeeds.
2. Replace visual branding in the actual scenes, prefabs, textures and Android icon settings.
3. Audit and configure ad / analytics / purchasing packages; remove anything not intentionally used.
4. Review all third-party asset and package licences.
5. Validate current Google Play target API requirements against a supported Unity / Gradle toolchain.
6. Build and install a fresh APK; test menu, gameplay, pause, restart, audio, device compatibility and ads.
7. Generate the AAB only after the APK passes testing.
8. Prepare privacy policy, Data Safety, content rating and store graphics from the tested build.

## Upstream attribution
Ghost Run is based on the MIT-licensed Lets Run project by Tejas Badone. Keep the upstream copyright and MIT permission notice in the distributed source. Third-party assets may have separate terms.
