@echo off
setlocal
 title EXTREME SPEED 3D V5 - ONE CLICK SETUP
 echo =====================================================
 echo       EXTREME SPEED 3D V5 - BUILD SETUP
 echo =====================================================
 echo.
 echo This project uses Unity 2022.3 LTS.
 echo Install Unity Editor plus Android Build Support, SDK, NDK and OpenJDK in Unity Hub.
 echo Windows builds require Windows Build Support (IL2CPP recommended).
 echo.
 echo Set UNITY_EXE if Unity is installed in a custom location:
 echo   setx UNITY_EXE "C:\Path\To\Unity.exe"
 echo.
 echo 1. Build Windows and Android APK together: BUILD_ALL.bat
 echo 2. Build Windows only: BUILD_WINDOWS.bat
 echo 3. Build Android only: BUILD_ANDROID.bat
 echo.
 choice /C YN /M "Run both builds now"
 if errorlevel 2 exit /b 0
 call "%~dp0BUILD_ALL.bat"
