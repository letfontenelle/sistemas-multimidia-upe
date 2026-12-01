using System;
using System.Collections;
using System.IO;
using UnityEngine;

// An opt-in integration check for the exact executable distributed to students.
public sealed class FeiraReplay : MonoBehaviour
{
    public static bool Active { get; private set; }
    string folder;FeiraGame game;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-feira-autoteste");
        if(i<0||i+1>=args.Length)return;
        Active=true;var r=new GameObject("Teste de integração").AddComponent<FeiraReplay>();r.folder=args[i+1];r.game=FindFirstObjectByType<FeiraGame>();
    }
    IEnumerator Photo(string id)
    {
        yield return new WaitForEndOfFrame();
        var t=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(folder,id+".png"),t.EncodeToPNG());Destroy(t);
    }
    void Check(bool ok,string what){if(!ok){Debug.LogError("TESTE_3D_FALHOU "+what);Application.Quit(1);throw new Exception(what);}}
    IEnumerator Use(int i, Func<bool> finished)
    {
        game.WalkTo(i);float end=Time.realtimeSinceStartup+8;
        while(!finished() && Time.realtimeSinceStartup<end)yield return null;
        Check(finished(),"Caminho para estação "+i);
    }
    IEnumerator Start()
    {
        Application.runInBackground=true;Directory.CreateDirectory(folder);yield return new WaitForSeconds(.6f);
        yield return Photo("abertura");game.StartDay();game.Interact(0);Check(game.Day.Freezing==0,"alcance");
        game.Pause();float t=game.Day.Remaining;yield return new WaitForSeconds(.3f);Check(game.Day.Remaining==t,"pausa");game.Pause();
        var d=game.Day;
        for(int n=0;n<6;n++)
        {
            if(d.Stock==0)
            {
                yield return Use(0,()=>d.Freezing>0);if(n==0)yield return Photo("maquina");
                yield return new WaitUntil(()=>d.Stock>0);
                if(n==0){yield return Use(0,()=>d.Freezing>0);yield return new WaitUntil(()=>d.Stock==4);}
            }
            yield return Use(1,()=>d.Hands==Cargo.Ice);
            yield return Use(2,()=>d.Hands==Cargo.Order);if(n==1)yield return Photo("embalagem");
            yield return Use(3,()=>d.Served==n+1);
        }
        Check(d.Closed && d.Served==6,"vitória");yield return Photo("resultado");
        Debug.Log($"CAIS_PLAY_OK entregas={d.Served} pontos={d.Score} solar={d.Solar} rede={d.Grid} estrelas={d.Stars} restantes={d.Remaining:F1}");
        game.StartDay(); d=game.Day;
        Time.timeScale=8;yield return new WaitUntil(()=>d.Remaining<=29.5f);Time.timeScale=1;
        for(int n=0;n<6;n++){
            if(d.Stock==0){yield return Use(0,()=>d.Freezing>0);yield return new WaitUntil(()=>d.Stock>0);}
            yield return Use(1,()=>d.Hands==Cargo.Ice);yield return Use(2,()=>d.Hands==Cargo.Order);yield return Use(3,()=>d.Served==n+1);
        }
        Check(d.Closed && d.Grid==6 && d.Served==6 && d.Solar==0,"estratégia tardia");
        yield return Photo("tardia");
        Debug.Log($"CAIS_TARDE_OK entregas={d.Served} pontos={d.Score} solar={d.Solar} rede={d.Grid} estrelas={d.Stars}");
        game.StartDay();Check(game.Day.Served==0 && game.Day.Stock==0 && game.Day.Score==0,"reinício");
        // Speed up the same runtime clock for the idle/timeout path.
        Time.timeScale=8;
        yield return new WaitUntil(()=>game.Day.Closed);
        Time.timeScale=1;Check(game.Day.Missed>0 && game.Day.Served==0 && game.Day.Remaining==0,"expiração");
        yield return Photo("tempo");Debug.Log("TEMPO_E_REINICIO_OK");Application.Quit(0);
    }
}
