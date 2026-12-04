# Ghost Run

Ghost Run is a rebrand and development fork of the original **Lets Run** Unity 3D endless-runner project.

## Project identity
- Product: **Ghost Run**
- Publisher / company: **Ghost Group of Industries**
- Android application ID: **com.ghostgroup.ghostrun**
- Unity Editor version: **2020.3.26f1**
- Genre: **3D endless runner**

## Rebrand status
The Unity Player Settings identity has been changed to Ghost Run / Ghost Group of Industries, and the Android package identifier is set to `com.ghostgroup.ghostrun`.

The complete visual rebrand is not yet finished. The in-game menu/logo, Android launcher icon, launch artwork, store assets, monetization configuration and release build still need to be updated and tested in Unity. See [BRANDING.md](BRANDING.md) for the checklist and release gates.

The original `LetsRun.apk` in this repository is an upstream/original APK and is **not** a Ghost Run build. Do not distribute it as Ghost Run.

## Build
1. Install Unity Hub and Unity Editor **2020.3.26f1** with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Open this repository's project folder in Unity.
3. Resolve import or package errors and review Android Player Settings.
4. Build and test a fresh APK before producing a Play Store AAB.

## Gameplay
The source project includes an endless running track, obstacles, collectible coins, avatar selection/shop, power-ups, collision animations and audio.

## Upstream project and attribution
This project is based on **Lets Run** by Tejas Badone:
https://github.com/tejasbadone/letsrun

The upstream project is distributed under the MIT License. The original copyright and permission notice are retained in [LICENSE](LICENSE). Bundled third-party assets, packages, fonts, sounds or other materials may have separate licence terms and must be reviewed independently before commercial distribution.
