#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class HeroStrikeSceneSetup
{
    [MenuItem("HeroStrike/Generate Main Scene")]
    public static void Generate()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var bootstrap = new GameObject("HeroStrike Bootstrap");
        bootstrap.AddComponent<HeroStrikeBootstrap>();
        for (int i=0;i<5;i++)
        {
            var bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bot.name = "Training Bot " + (i+1);
            bot.transform.position = new Vector3((i-2)*3f, 1f, 5f + (i%2)*3f);
            bot.GetComponent<Renderer>().material.color = new Color(.1f,.65f,.85f);
            bot.AddComponent<TrainingBot>();
        }
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        var settings = new EditorBuildSettingsScene[] {
            new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true)
        };
        EditorBuildSettings.scenes = settings;
        PlayerSettings.productName = "HeroStrike";
        PlayerSettings.companyName = "Independent Studio";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.herostrike.mobile");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        AssetDatabase.SaveAssets();
        Debug.Log("HeroStrike main scene generated.");
    }

    [MenuItem("HeroStrike/Build Android APK")]
    public static void BuildAndroid()
    {
        Generate();
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { "Assets/Scenes/Main.unity" },
            locationPathName = "Build/HeroStrike.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        Debug.Log("Android build result: " + report.summary.result);
    }
}
#endif