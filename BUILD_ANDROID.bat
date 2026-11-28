@echo off
setlocal
set "PROJECT_DIR=%~dp0"
if not defined UNITY_EXE set "UNITY_EXE=C:\Program Files\Unity\Hub\Editor\2022.3.20f1\Editor\Unity.exe"
if not exist "%UNITY_EXE%" (
  for %%D in ("%ProgramFiles%\Unity\Hub\Editor" "C:\Unity\Hub\Editor" "D:\Unity\Hub\Editor") do if exist "%%~D" for /d %%V in ("%%~D\*") do if exist "%%~V\Editor\Unity.exe" set "UNITY_EXE=%%~V\Editor\Unity.exe"
)
if not exist "%UNITY_EXE%" (echo Install Unity 2022.3 LTS and set UNITY_EXE to Unity.exe & pause & exit /b 2)
echo Ensure Unity Hub has Android Build Support, SDK, NDK and OpenJDK installed.
if not exist "%PROJECT_DIR%Builds" mkdir "%PROJECT_DIR%Builds"
"%UNITY_EXE%" -batchmode -quit -buildTarget Android -projectPath "%PROJECT_DIR%" -executeMethod ExtremeSpeedBuild.BuildAndroidCli -logFile "%PROJECT_DIR%Builds\android-build.log"
if errorlevel 1 (echo Android build failed. See Builds\android-build.log & pause & exit /b 1)
echo Android APK ready: Builds\Android\ExtremeSpeed3D.apk
pause
