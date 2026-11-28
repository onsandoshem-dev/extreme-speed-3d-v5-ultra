EXTREME SPEED 3D V5 ULTRA - BUILD

1. Extract the complete es3d_phase3 project folder.
2. Install Unity 2022.3 LTS (the project version is in ProjectSettings/ProjectVersion.txt).
3. In Unity Hub install Windows Build Support and Android Build Support with Android SDK & NDK and OpenJDK.
4. Double-click SETUP_AND_BUILD.bat for setup notes and a build launcher, or use:
   - BUILD_WINDOWS.bat (Windows x64 EXE)
   - BUILD_ANDROID.bat (Android ARM64 APK)
   - BUILD_ALL.bat (both targets)
5. If Unity is in a custom location, set UNITY_EXE to the full path of Unity.exe or paste it when prompted by BUILD_ALL.bat.

Build output and logs are written to Builds\.
V5 controls: F6 opens Windows graphics menu; F7 cycles Windows presets; F8 toggles rain.
On Android, use the GRAPHICS and WEATHER buttons at the top-right.

Unity Editor and platform modules are required for compilation. Source package was upgraded, but compiled player builds must be generated and tested in Unity on your computer.
