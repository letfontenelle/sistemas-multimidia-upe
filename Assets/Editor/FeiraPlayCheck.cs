using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Sends real key events to the Unity Game view and captures the rendered frames.
// Pass -executeMethod FeiraPlayCheck.Run -feiraEvidence <directory>, without -quit.
[InitializeOnLoad]
public static class FeiraPlayCheck
{
    const string RunKey = "Feira.Check.Running";
    static double next;
    static int step;
    static EditorWindow view;
    static string folder;
    static readonly string[] Actions = {
        "foto:abertura", "enter", "foto:manha", "right", "right", "right", "right",
        "foto:escolha", "enter", "right", "enter", "right", "enter", "foto:antecipada",
        "enter", "enter", "right", "right", "right", "right", "enter", "right",
        "right", "enter", "foto:espera", "fim"
    };

    static FeiraPlayCheck()
    {
        if (SessionState.GetBool(RunKey, false))
            EditorApplication.update += Tick;
    }

    public static void Run()
    {
        var args=Environment.GetCommandLineArgs();
        int at=Array.IndexOf(args,"-feiraEvidence");
        if(at<0 || at+1>=args.Length) throw new ArgumentException("Informe -feiraEvidence.");
        Directory.CreateDirectory(args[at+1]);
        SessionState.SetString("Feira.Check.Folder",args[at+1]);
        FeiraBuild.Prepare();
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Feira.unity");
        SessionState.SetBool(RunKey,true);
        EditorApplication.EnterPlaymode();
    }

    static void Tick()
    {
        if (!EditorApplication.isPlaying || EditorApplication.isCompiling || EditorApplication.timeSinceStartup<next) return;
        try
        {
            if(view==null)
            {
                folder=SessionState.GetString("Feira.Check.Folder","");
                view=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
                view.Focus();
                next=EditorApplication.timeSinceStartup+2;
                return;
            }
            var action=Actions[step++];
            if(action=="fim")
            {
                if(!File.Exists(Path.Combine(folder,"espera.png"))) throw new IOException("Captura ausente.");
                SessionState.SetBool(RunKey,false);
                Debug.Log("FEIRA_PLAYCHECK_OK");
                EditorApplication.Exit(0);
                return;
            }
            if(action.StartsWith("foto:"))
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,action.Substring(5)+".png"));
            }
            else
            {
                var key = action=="right" ? KeyCode.RightArrow : KeyCode.Return;
                view.SendEvent(new Event { type=EventType.KeyDown,keyCode=key });
                view.SendEvent(new Event { type=EventType.KeyUp,keyCode=key });
            }
            view.Repaint();
            next=EditorApplication.timeSinceStartup+.65;
        }
        catch(Exception ex)
        {
            SessionState.SetBool(RunKey,false);
            Debug.LogException(ex);
            EditorApplication.Exit(1);
        }
    }
}
