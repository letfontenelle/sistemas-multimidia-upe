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
        cam.transform.LookAt(new Vector3(0,.55f,-.63f));cam.orthographic=true;cam.orthographicSize=5.75f;
        cam.backgroundColor=new Color(.38f,.72f,.73f);cam.clearFlags=CameraClearFlags.SolidColor;
        g.AddComponent<AudioListener>();var controller=g.AddComponent<FeiraGame>();new PierArt().Make(controller);
        EditorSceneManager.SaveScene(scene,Scene);AssetDatabase.SaveAssets();
    }
    static void Expect(bool ok,string why){if(!ok)throw new Exception(why);}
    [MenuItem("Feira/Testar regras")]
    public static void Verify()
    {
        var manifest=HarborSchedule.Manifest();int[] varieties=new int[3], counts=new int[3];
        foreach(var ticket in manifest){int tier=ticket.SailAt<30?0:ticket.SailAt<60?1:2;
            varieties[tier]|=1<<(int)ticket.Fish;counts[tier]++;}
        Expect(varieties[0]==3 && varieties[1]==7 && varieties[2]==7,"Espécies em cada fase");
        Expect(counts[0]==4 && counts[1]==6 && counts[2]==9,"Passageiros por fase");
        var d=new MarketDay();d.Use(Station.Fish);d.Use(Station.Counter);Expect(d.Served==0,"Pedido sem gelo");
        d.Use(Station.Machine);d.Use(Station.Machine);Expect(d.Solar==2 && d.Grid==0,"Lote duplicado");
        d.Tick(3);d.Use(Station.Machine);d.Tick(3);d.Use(Station.Machine);
        Expect(d.Stock==4 && d.Solar==4 && d.Freezing==0,"Limite da térmica");
        Expect(d.Queue.Count==1,"Primeiro desembarque");
        d.Tick(1);Expect(d.Queue.Count==2,"Fila inicial");
        var first=d.Head;
        d.Use(Station.Cooler);d.Pack(FishKind.Robalo);d.Use(Station.Counter);
        Expect(d.Head==first && d.Wrong==1 && d.Hands==Cargo.Order && d.Score==0,"Recusa da espécie errada");
        d.Pack(first.Fish);d.Use(Station.Counter);
        Expect(d.Served==1 && d.Head.Id==1 && d.Head.Fish!=first.Fish,"Ordem de chegada");
        d.Tick(25);Expect(d.Stage==2 && d.Head!=null,"Segunda fase");
        d.Tick(32);Expect(d.Stage==3 && d.Missed>0,"Pico e desistências");
        d.Tick(40);Expect(d.Closed && d.Remaining==0,"Encerramento");
        var star=new MarketDay();star.Tick(90);Expect(star.Stars==0,"Feira ociosa");
        Debug.Log("REGRAS_3D_OK");
    }
    [MenuItem("Feira/Gerar aplicativo macOS")]
    public static void BuildMac()
    {
        if(!File.Exists(Scene))Bake();
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
        PlayerSettings.bundleVersion="3.0.0";PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        AssetDatabase.SaveAssets();Verify();Directory.CreateDirectory("Build");
        var r=BuildPipeline.BuildPlayer(new[]{Scene},"Build/Gelo de Feira.app",BuildTarget.StandaloneOSX,BuildOptions.None);
        if(r.summary.result!=BuildResult.Succeeded)throw new Exception("Falha na compilação.");
    }
    public static void FirstBuild(){Bake();BuildMac();}
}
