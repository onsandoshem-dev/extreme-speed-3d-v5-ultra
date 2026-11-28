#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

public static class ExtremeSpeedSceneBuilder
{
    [MenuItem("Assets/Create/Extreme Speed/Bootstrap Scene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var go = new GameObject("Game Bootstrap");
        go.AddComponent<GameBootstrap>();
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        AssetDatabase.Refresh();
        Debug.Log("Extreme Speed 3D scene created at Assets/Scenes/Main.unity");
    }

    [InitializeOnLoadMethod]
    static void CreateSceneIfMissing()
    {
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists("Assets/Scenes/Main.unity"))
                CreateScene();
        };
    }
}
#endif
