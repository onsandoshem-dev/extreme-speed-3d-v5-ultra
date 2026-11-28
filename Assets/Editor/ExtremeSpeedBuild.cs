#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ExtremeSpeedBuild
{
    private const string MainScene = "Assets/Scenes/Main.unity";

    public static void BuildWindowsCli() { RunCliBuild(BuildWindows, "Windows"); }
    public static void BuildAndroidCli() { RunCliBuild(BuildAndroid, "Android"); }

    private static void RunCliBuild(Action buildAction, string label)
    {
        try
        {
            EnsureMainScene();
            Directory.CreateDirectory("Builds/Windows");
            Directory.CreateDirectory("Builds/Android");
            buildAction();
            Debug.Log("EXTREME SPEED 3D " + label + " build completed successfully.");
            EditorApplication.Exit(0);
        }
        catch (Exception ex)
        {
            Debug.LogError("EXTREME SPEED 3D " + label + " build failed: " + ex);
            EditorApplication.Exit(1);
        }
    }

    public static void BuildWindows()
    {
        PlayerSettings.productName = "EXTREME SPEED 3D V5";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.extremespeed3d.v5");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { MainScene },
            locationPathName = "Builds/Windows/ExtremeSpeed3D.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        RunBuild(options, "Windows x86_64");
    }

    public static void BuildAndroid()
    {
        PlayerSettings.productName = "EXTREME SPEED 3D V5";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.extremespeed3d.v5");
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            throw new Exception("Android Build Support is not installed in this Unity Editor. Install Android Build Support, Android SDK & NDK, and OpenJDK using Unity Hub.");

        var options = new BuildPlayerOptions
        {
            scenes = new[] { MainScene },
            locationPathName = "Builds/Android/ExtremeSpeed3D.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        PlayerSettings.Android.buildAppBundle = false;
        RunBuild(options, "Android APK");
    }

    private static void EnsureMainScene()
    {
        if (File.Exists(MainScene)) return;
        Directory.CreateDirectory("Assets/Scenes");
        ExtremeSpeedSceneBuilder.CreateScene();
        AssetDatabase.Refresh();
        if (!File.Exists(MainScene))
            throw new Exception("Could not generate " + MainScene);
    }

    private static void RunBuild(BuildPlayerOptions options, string label)
    {
        Debug.Log("Starting " + label + " build...");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception(label + " build result: " + report.summary.result + "; errors: " + report.summary.totalErrors);
        Debug.Log(label + " build succeeded: " + options.locationPathName);
    }
}
#endif
