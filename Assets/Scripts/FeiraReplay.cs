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
    // Optional short in-game recording for the classroom demonstration.
    IEnumerator RecordArrival()
    {
        string frames=Path.Combine(folder,"chegada");Directory.CreateDirectory(frames);
        float start=Time.time;
        for(int i=0;i<80;i++){
            while(Time.time<start+i/10f)yield return null;
            yield return new WaitForEndOfFrame();
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(frames,i.ToString("D3")+".jpg"),frame.EncodeToJPG(88));Destroy(frame);
        }
    }
    IEnumerator Start()
    {
        Application.runInBackground=true;Directory.CreateDirectory(folder);yield return new WaitForSeconds(.6f);
        Vector3 first=game.life.residents[10].position;
        yield return new WaitForSeconds(2.2f);
        Check(game.life.Count==15 && Vector3.Distance(first,game.life.residents[10].position)>.12f,"circulação no mercado antes da primeira lancha");
        yield return Photo("abertura");game.ShowHelp();yield return Photo("como-jogar");
        game.SelectMode(true);Check(game.Day.Practice && game.Day.FreshLimit(FishKind.Robalo)==12,"modo treino");
        yield return Use(2,()=>game.ChoosingFish);
        game.Choose(FishKind.Robalo);Check(game.Day.Hands==Cargo.Fresh,"captura sem gelo");
        yield return Photo("sem-gelo");
        Time.timeScale=4;
        yield return new WaitUntil(()=>game.Day.Hands==Cargo.Spoiled);
        Time.timeScale=1;
        yield return Use(4,()=>game.Day.Hands==Cargo.Empty);
        Check(game.Day.SpoiledCount==1,"descarte no cais");
        game.SelectMode(false);game.Interact(0);Check(game.Day.Freezing==0,"alcance");
        game.Pause();float t=game.Day.Remaining;yield return new WaitForSeconds(.3f);Check(game.Day.Remaining==t,"pausa");game.Pause();
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-gravar-chegada")>=0)StartCoroutine(RecordArrival());
        var d=game.Day;
        game.ToggleEnergy();game.SetEco(true);
        float frozenClock=d.Remaining;yield return new WaitForSeconds(.3f);
        Check(game.EnergyOpen && d.Remaining==frozenClock && d.Eco,"consulta pausa o turno");
        game.ToggleEnergy();yield return Use(0,()=>d.Freezing>0);
        while(d.Elapsed<2.6f)yield return null;
        yield return Photo("barco");
        yield return new WaitUntil(()=>d.Stock==2);
        game.ToggleEnergy();game.SetEco(false);game.ToggleEnergy();
        yield return Use(0,()=>d.Freezing>0);yield return new WaitUntil(()=>d.Stock==4);
        Check(d.EnergySaved==1 && d.Solar==3 && d.MoneySaved==8,"primeiros lotes: Eco e Rápido");
        yield return Photo("fila");
        int checkedStages=0, species=0;
        while(!d.Closed && d.Elapsed<81)
        {
            if(d.Stock==0){
                yield return Use(0,()=>d.Freezing>0);
                yield return new WaitUntil(()=>d.Stock>0 || d.Closed);
            }
            while(d.Head==null && !d.Closed)yield return null;
            if(d.Closed)break;
            int before=d.Served;
            yield return Use(1,()=>d.Hands==Cargo.Ice);
            yield return Use(2,()=>game.ChoosingFish);
            var order=d.Head;
            if(before==0 && d.Wrong==0){
                yield return Photo("especies");game.Choose(FishKind.Robalo);
                yield return Use(3,()=>d.Wrong==1);
                Check(d.Head==order && d.Served==0 && d.Hands==Cargo.Order,"peixe errado");
                yield return Use(2,()=>game.ChoosingFish);
            }
            if(d.Stage==3 && (checkedStages&4)==0)yield return Photo("rush");
            checkedStages |= 1<<(d.Stage-1);
            species |= 1<<(int)d.Head.Fish;
            game.Choose(d.Head.Fish);
            yield return Use(3,()=>d.Served==before+1);
        }
        Check(checkedStages==7 && species==7 && d.Served>=6,"progressão e variedade");
        Time.timeScale=5;yield return new WaitUntil(()=>d.Closed);Time.timeScale=1;
        yield return Photo("resultado");
        game.ToggleEnergy();yield return Photo("painel-energia");
        Check(game.EnergyOpen && d.History.Count==d.Batches && d.MoneySaved==(2*d.Batches-d.Grid)*MarketDay.Price,"painel final");
        game.ToggleEnergy();
        Debug.Log($"CAIS4_OK lotes={d.Batches} consumoEvitado={d.EnergySaved} economia={d.MoneySaved}");
        Debug.Log($"PORTO_OK atendidos={d.Served} perdidos={d.Missed} erros={d.Wrong} solar={d.Solar} rede={d.Grid} pontos={d.Score} estrelas={d.Stars}");
        game.StartDay();Check(game.Day.Head==null && game.Day.Served==0 && game.Day.Elapsed==0,"reinício");
        Time.timeScale=8;yield return new WaitUntil(()=>game.Day.Closed);Time.timeScale=1;
        Check(game.Day.Missed>0 && game.Day.Served==0,"fila ociosa");
        Debug.Log("PORTO_PAUSA_REINICIO_TEMPO_OK");Application.Quit(0);
    }
}
