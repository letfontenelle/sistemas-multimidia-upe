using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FeiraBuild
{
    const string Scene = "Assets/Scenes/Feira.unity";

    [MenuItem("Feira/Preparar cena e projeto")]
    public static void Prepare()
    {
        if (!File.Exists(Scene))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            var root = new GameObject("Banca de pescado");
            var cam = root.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(25, 39, 38, 255);
            cam.orthographic = true;
            root.AddComponent<AudioListener>();
            root.AddComponent<FeiraGame>();
            EditorSceneManager.SaveScene(scene, Scene);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
        PlayerSettings.companyName = "Sistemas Multimídia UPE";
        PlayerSettings.productName = "Gelo de Feira";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "br.upe.gelodefeira");
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.bundleVersion = "1.0.0";
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Feira/Verificar regras")]
    public static void Verify()
    {
        Check(new[] {4,1,1}, 6, 2, 83, true);
        Check(new[] {0,4,2}, 6, 10, 17, false);
        Check(new[] {0,0,0}, 0, 0, 0, false);
        Check(new[] {5,0,1}, 6, 4, 67, true);
        var day = new MarketDay();
        bool rejected = false;
        try { day.Produce(6); } catch (ArgumentOutOfRangeException) { rejected = true; }
        if (!rejected || day.Turn != 0) throw new Exception("Capacidade inválida.");
        Debug.Log("FEIRA_TESTS_OK");
    }

    static void Check(int[] actions, int boxes, int cost, int percent, bool won)
    {
        var day = new MarketDay();
        foreach (var n in actions) day.Produce(n);
        if (!day.Closed || day.Preserved != boxes || day.Cost != cost ||
            day.SolarPercent != percent || day.Won != won) throw new Exception("Resultado divergente.");
        Debug.Log($"FEIRA {string.Join("/", actions)}: {day.Preserved} caixas, R$ {day.Cost}, {day.SolarPercent}% solar, vitória={day.Won}");
    }

    [MenuItem("Feira/Gerar aplicativo macOS")]
    public static void BuildMac()
    {
        Prepare();
        Verify();
        Directory.CreateDirectory("Build");
        var result = BuildPipeline.BuildPlayer(new[] { Scene }, "Build/Gelo de Feira.app",
            BuildTarget.StandaloneOSX, BuildOptions.None);
        if (result.summary.result != BuildResult.Succeeded) throw new Exception("Build falhou.");
    }
}
