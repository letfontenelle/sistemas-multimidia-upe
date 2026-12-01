using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class FeiraBuild
{
    public const string Scene="Assets/Scenes/Feira.unity";
    [MenuItem("Feira/Recriar cenário do cais")]
    public static void Bake()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var g=new GameObject("Câmera do cais");g.tag="MainCamera";var cam=g.AddComponent<Camera>();
        cam.transform.position=new Vector3(3.1f,12.4f,-12.2f);
        cam.transform.LookAt(new Vector3(0,.55f,0));cam.orthographic=true;cam.orthographicSize=5.75f;
        cam.backgroundColor=new Color(.38f,.72f,.73f);cam.clearFlags=CameraClearFlags.SolidColor;
        g.AddComponent<AudioListener>();var controller=g.AddComponent<FeiraGame>();new PierArt().Make(controller);
        EditorSceneManager.SaveScene(scene,Scene);AssetDatabase.SaveAssets();
    }
    static void Expect(bool ok,string why){if(!ok)throw new Exception(why);}
    [MenuItem("Feira/Testar regras")]
    public static void Verify()
    {
        var d=new MarketDay();d.Use(Station.Fish);d.Use(Station.Counter);Expect(d.Served==0,"Pedido sem gelo");
        d.Use(Station.Machine);d.Use(Station.Machine);Expect(d.Solar==2 && d.Grid==0,"Lote duplicado");
        d.Tick(3);d.Use(Station.Machine);d.Tick(3);d.Use(Station.Machine);
        Expect(d.Stock==4 && d.Solar==4 && d.Freezing==0,"Limite da térmica");
        for(int i=0;i<6;i++){
            if(d.Stock==0){d.Use(Station.Machine);d.Tick(3);}
            d.Use(Station.Cooler);int left=d.Stock;d.Use(Station.Cooler);Expect(d.Stock==left,"Inventário duplicado");
            d.Use(Station.Fish);d.Use(Station.Counter);
        }
        Expect(d.Closed && d.Stars==3 && d.Served==6,"Vitória");
        d=new MarketDay();d.Tick(32);d.Use(Station.Machine);d.Tick(3);
        Expect(d.Solar==1 && d.Grid==1 && d.Missed==1,"Sol parcial e fila");
        d.Tick(30);d.Use(Station.Machine);Expect(d.Grid==3,"Final de tarde");
        d.Tick(30);d.Use(Station.Cooler);Expect(d.Closed && d.Hands==Cargo.Empty && d.Stars==0,"Tempo esgotado");
        Debug.Log("REGRAS_3D_OK");
    }
    [MenuItem("Feira/Gerar aplicativo macOS")]
    public static void BuildMac()
    {
        if(!File.Exists(Scene))Bake();
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
        PlayerSettings.bundleVersion="2.0.0";PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        AssetDatabase.SaveAssets();Verify();Directory.CreateDirectory("Build");
        var r=BuildPipeline.BuildPlayer(new[]{Scene},"Build/Gelo de Feira.app",BuildTarget.StandaloneOSX,BuildOptions.None);
        if(r.summary.result!=BuildResult.Succeeded)throw new Exception("Falha na compilação.");
    }
    public static void FirstBuild(){Bake();BuildMac();}
}
