# EXTREME SPEED 3D — V5 Ultra Upgrade

This upgrade is applied to the supplied Unity 2022.3.20f1 Phase 5 project. Existing gameplay scripts and data are retained.

## V5 visual and handling upgrades

- Procedural sports-car body kit: bonnet/deck shaping, roof and window glass, side skirts, splitter/diffuser, rear wing, LED lights, performance tyres and alloy wheel detail. Paint uses metallic/smoothness material settings.
- Enhanced world presentation: darker asphalt with metallic response, procedural sky, ambient sky/equator/ground lighting, soft directional shadows, roadside LED lamps, trees and finish gantry.
- Rigidbody handling update: suspension raycasts with spring/damper forces, lower centre of mass, continuous collision detection, downforce, lateral grip, drift grip and yaw damping.
- Nitro exhaust and drifting smoke retained; added road dust and tyre smoke. Rain particle volume and weather toggle included.
- Platform graphics presets: Windows High and Ultra; Android Low, Balanced and High. Android preset button is available during gameplay; Windows F6 opens graphics settings and F7 cycles presets. F8 toggles rain.
- Existing Phase 5 gameplay files (garage, AI, career, championship, multiplayer foundation and leaderboard) are preserved.

## Build

Unity Editor 2022.3 LTS is required. In Unity Hub install Windows Build Support and Android Build Support (Android SDK & NDK + OpenJDK).

- `BUILD_WINDOWS.bat` — one-click Windows x64 executable.
- `BUILD_ANDROID.bat` — one-click ARM64 Android APK.
- `BUILD_ALL.bat` — builds both targets sequentially.
- `SETUP_AND_BUILD.bat` — setup reminder and launcher for both builds.

Build output: `Builds/Windows/ExtremeSpeed3D.exe` and `Builds/Android/ExtremeSpeed3D.apk`.

## Important verification note

This environment does not include the Unity Editor or Android toolchain, so the project was source-upgraded and packaged, but Unity compilation, in-editor play testing, and actual EXE/APK generation must be run on a computer with Unity 2022.3 LTS and the required build modules installed. No compiled build is represented as tested here.
