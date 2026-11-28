@echo off
setlocal EnableExtensions
 title EXTREME SPEED 3D - One Click Build

 echo =====================================================
 echo           EXTREME SPEED 3D - BUILD ALL
 echo =====================================================
 echo.

 set "PROJECT_DIR=%~dp0"
 set "UNITY_EXE=%UNITY_EXE%"

 rem First try the Unity version recorded by this project.
 if not defined UNITY_EXE set "UNITY_EXE=C:\Program Files\Unity\Hub\Editor\2022.3.20f1\Editor\Unity.exe"
 if exist "%UNITY_EXE%" goto :unity_found

 rem Try common Unity Hub locations: exact project version first, then any installed version.
 set "UNITY_EXE="
 for %%D in ("%ProgramFiles%\Unity\Hub\Editor" "%ProgramFiles(x86)%\Unity\Hub\Editor" "C:\Unity\Hub\Editor" "D:\Unity\Hub\Editor") do (
   if exist "%%~D\2022.3.20f1\Editor\Unity.exe" set "UNITY_EXE=%%~D\2022.3.20f1\Editor\Unity.exe"
   if not defined UNITY_EXE if exist "%%~D" for /d %%V in ("%%~D\*") do if exist "%%~V\Editor\Unity.exe" set "UNITY_EXE=%%~V\Editor\Unity.exe"
 )
 if defined UNITY_EXE if exist "%UNITY_EXE%" goto :unity_found

 echo Unity Editor was not found automatically.
 echo Open Unity Hub ^> Installs, then locate Unity.exe.
 echo.
 set /p "UNITY_EXE=Paste the FULL path to Unity.exe here, then press Enter: "
 if not exist "%UNITY_EXE%" (
   echo.
   echo ERROR: The path you entered does not point to Unity.exe:
   echo %UNITY_EXE%
   echo.
   echo Example: C:\Program Files\Unity\Hub\Editor\2022.3.20f1\Editor\Unity.exe
   echo.
   pause
   exit /b 2
 )

 :unity_found
 if not exist "%PROJECT_DIR%Assets\Scripts\GameBootstrap.cs" (
   echo ERROR: This file must be placed in the EXTREME SPEED 3D Unity project root.
   pause
   exit /b 3
 )

 echo Unity:   %UNITY_EXE%
 echo Project: %PROJECT_DIR%
 echo.
 if not exist "%PROJECT_DIR%Builds" mkdir "%PROJECT_DIR%Builds"
 echo [1/2] Building Windows EXE...
 "%UNITY_EXE%" -batchmode -quit -projectPath "%PROJECT_DIR%" -executeMethod ExtremeSpeedBuild.BuildWindowsCli -logFile "%PROJECT_DIR%Builds\windows-build.log"
 if errorlevel 1 goto :build_failed

 echo.
 echo [2/2] Building Android APK...
 "%UNITY_EXE%" -batchmode -quit -buildTarget Android -projectPath "%PROJECT_DIR%" -executeMethod ExtremeSpeedBuild.BuildAndroidCli -logFile "%PROJECT_DIR%Builds\android-build.log"
 if errorlevel 1 goto :build_failed

 echo.
 echo BUILD SUCCESSFUL!
 echo Windows: %PROJECT_DIR%Builds\Windows\ExtremeSpeed3D.exe
 echo Android: %PROJECT_DIR%Builds\Android\ExtremeSpeed3D.apk
 echo Logs:    %PROJECT_DIR%Builds\
 echo.
 pause
 exit /b 0

 :build_failed
 echo.
 echo BUILD FAILED. Check Builds\windows-build.log or Builds\android-build.log.
 echo.
 pause
 exit /b 1
