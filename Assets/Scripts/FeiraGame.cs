using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class FeiraGame : MonoBehaviour
{
    public Transform avatar, visitor, boat, heldIce, heldBox, rawFish, lamp;
    public Transform[] stands, blocks;
    public Light sun;
    public HarborCrowd harbor;
    public MarketLife life;
    public bool ChoosingFish {get;private set;}
    static readonly string[] StageNames={"Abertura","Movimento","Hora do rush"};
    readonly Color[] fishColors={C("#83D7E9"),C("#98DFB7"),C("#F4A484")};
    Renderer packedBody, rawBody; MaterialPropertyBlock fishTint;
    public MarketDay Day { get; private set; } = new MarketDay();
    public bool IsPlaying => phase == Phase.Open && !EnergyOpen;
    enum Phase { Title, Modes, Help, Open, Pause, Results }
    Phase phase;
    readonly Vector3[] stops=PierMap.Stops;
    readonly string[] names={"Máquina","Térmica","Peixaria","Balcão","Descarte"};
    List<Vector3> route=new List<Vector3>();
    int waypoint;
    bool practice;
    Camera cam; Font regular,bold; AudioSource fx,ambience; AudioClip ping, chime, motor;
    Transform footL,footR; Vector3 boatStart,visitorStart; int destination=-1; float wave,step,toastUntil,customerBounce;
    float dash, recharge;
    bool mute; string toast=""; int record; int lastTip;
    static readonly Color Ink=C("#17383B"), Paper=C("#FFFAE8"), Yellow=C("#FCC30B"), Teal=C("#207D79"), Coral=C("#A93F30");
    static Color C(string s){ColorUtility.TryParseHtmlString(s,out var c);return c;}
    void Awake()
    {
        Application.targetFrameRate=60;cam=GetComponent<Camera>();
        regular=Resources.Load<Font>("Geist");bold=Resources.Load<Font>("GeistBold");
        footL=avatar.Find("Passo E");footR=avatar.Find("Passo D");boatStart=boat.position;visitorStart=visitor.position;
        fx=gameObject.AddComponent<AudioSource>();ambience=gameObject.AddComponent<AudioSource>();
        ping=MakeSound(640,.16f,1.32f);chime=MakeSound(460,.42f,2.1f);motor=MakeSound(130,.55f,.68f);
        ambience.clip=MakeSea();ambience.loop=true;ambience.volume=.14f;
        record=PlayerPrefs.GetInt("cais-recorde-v4",0); harbor.ResetCrowd(Day);life.ResetMarket();packedBody=heldBox.Find("Peixe/Corpo").GetComponent<Renderer>();rawBody=rawFish.Find("Peixe/Corpo").GetComponent<Renderer>();fishTint=new MaterialPropertyBlock();Refresh();
    }
    AudioClip MakeSound(float frequency,float seconds,float ratio)
    {
        const int rate=22050;var a=new float[(int)(seconds*rate)];double p=0;
        for(int i=0;i<a.Length;i++){float t=(float)i/a.Length;p+=2*Math.PI*frequency*Mathf.Lerp(1,ratio,t)/rate;
            a[i]=(float)(Math.Sin(p)+.23*Math.Sin(2*p))*Mathf.Min(t*25,1)*Mathf.Pow(1-t,2)*.23f;}
        var c=AudioClip.Create("Sinal da banca",a.Length,1,rate,false);c.SetData(a,0);return c;
    }
    AudioClip MakeSea()
    {
        const int rate=11025;var a=new float[rate*6];var rng=new System.Random(7);float v=0;
        for(int i=0;i<a.Length;i++){v=.94f*v+.06f*(float)(rng.NextDouble()*2-1);
            a[i]=v*Mathf.Pow(Mathf.Sin(Mathf.PI*i/a.Length),2);}
        var c=AudioClip.Create("Maré",a.Length,1,rate,false);c.SetData(a,0);return c;
    }
    public void StartDay()
    {
        Day=new MarketDay(practice);EnergyOpen=false;route.Clear();batchIndex=-1;harbor.ResetCrowd(Day);ChoosingFish=false;phase=Phase.Open;destination=-1;avatar.position=PierMap.Spawn;life.ResetMarket();
        avatar.rotation=Quaternion.identity;toast="";customerBounce=0;lastTip=0;dash=recharge=0;Refresh();ambience.Play();fx.PlayOneShot(ping);
    }
    public void Pause()
    {
        if(EnergyOpen){ToggleEnergy();return;}
        if(phase==Phase.Open){phase=Phase.Pause;ambience.Pause();}
        else if(phase==Phase.Pause){phase=Phase.Open;ambience.UnPause();}
    }
    public void WalkTo(int station)
    {
        if(!IsPlaying || station<0 || station>=stops.Length)return;
        ChoosingFish=false;route=PierMap.Route(avatar.position,stops[station]);waypoint=0;
        destination=route.Count==0?-1:station;
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.M)){mute=!mute;fx.mute=ambience.mute=mute;}
        cam.orthographicSize=Mathf.Max(7.65f,11.85f/Mathf.Max(.3f,cam.aspect));
        if(Input.GetKeyDown(KeyCode.Tab)){ToggleEnergy();return;}
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(EnergyOpen)ToggleEnergy();
            else if(phase==Phase.Help)phase=helpReturn;
            else if(phase==Phase.Modes)phase=Phase.Title;
            else Pause();
            return;
        }
        if(EnergyOpen)return;
        if(Input.GetKeyDown(KeyCode.Return)){
            if(phase==Phase.Title){phase=Phase.Modes;return;}
            if(phase==Phase.Modes||phase==Phase.Results){StartDay();return;}
        }
        if(phase==Phase.Pause)return;
        float dt=Time.deltaTime;wave+=dt;
        boat.position=boatStart+Vector3.up*(.09f*Mathf.Sin(wave*1.8f));boat.localRotation=Quaternion.Euler(3*Mathf.Sin(wave),22,3*Mathf.Cos(wave));
        if(IsPlaying||phase==Phase.Title||phase==Phase.Modes)life.AnimateMarket(dt);
        if(!IsPlaying)return;
        int oldStage=Day.Stage;int oldMiss=Day.Missed;int oldSpoiled=Day.SpoiledCount;float was=Day.Freezing;int clock=Mathf.CeilToInt(Day.Remaining);Day.Tick(dt);harbor.Draw(Day,dt);
        if(oldStage!=Day.Stage){Tell(StageNames[Day.Stage-1]+"! Confira os pedidos e a fila.");fx.PlayOneShot(chime);}
        if(clock!=Mathf.CeilToInt(Day.Remaining) && clock<=6)fx.PlayOneShot(ping,.58f);
        if(oldMiss!=Day.Missed){Tell("Um freguês perdeu a paciência e saiu.");customerBounce=1;}
        if(was>0 && Day.Freezing==0){Tell("Gelo pronto na térmica!");fx.PlayOneShot(ping);}
        if(Day.SpoiledCount>oldSpoiled){Tell("O peixe estragou! Leve-o ao descarte.");fx.PlayOneShot(motor,.7f);}
        if(Day.Closed){Finish();return;}
        if(ChoosingFish){
            if(Input.GetKeyDown(KeyCode.Alpha1))Choose(FishKind.Sardinha);
            else if(Input.GetKeyDown(KeyCode.Alpha2))Choose(FishKind.Tainha);
            else if(Input.GetKeyDown(KeyCode.Alpha3))Choose(FishKind.Robalo);
        }
        float x=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
        float z=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
        var forward=Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized;
        var dir=Vector3.ClampMagnitude(cam.transform.right*x+forward*z,1);
        recharge=Mathf.Max(0,recharge-dt);dash=Mathf.Max(0,dash-dt);
        if((Input.GetKeyDown(KeyCode.LeftShift)||Input.GetKeyDown(KeyCode.RightShift)) && recharge==0 && dir.sqrMagnitude>0){dash=.25f;recharge=2;fx.PlayOneShot(ping,.4f);}
        if(dir.sqrMagnitude>0){destination=-1;ChoosingFish=false;}
        var oldPosition=avatar.position;
        float distance=(dash>0?12.5f:8.1f)*dt;
        if(destination>=0){
            while(waypoint<route.Count && distance>0){
                var next=Vector3.MoveTowards(avatar.position,route[waypoint],distance);
                distance-=Vector3.Distance(avatar.position,next);avatar.position=next;
                if(next!=route[waypoint])break;
                waypoint++;
            }
            if(waypoint==route.Count){int reached=destination;destination=-1;Interact(reached);}
        }
        else if(dir.sqrMagnitude>0)avatar.position=PierMap.Slide(avatar.position,dir*distance);
        var actual=avatar.position-oldPosition;
        bool moving=actual.sqrMagnitude>.000001f;
        if(moving){
            avatar.rotation=Quaternion.RotateTowards(avatar.rotation,Quaternion.LookRotation(-actual),dt*640);
            step+=dt*15;
        }
        footL.localPosition=new Vector3(-.185f,.15f+(moving?.10f*Mathf.Max(0,Mathf.Sin(step)):0),-.035f);
        footR.localPosition=new Vector3(.185f,.15f+(moving?.10f*Mathf.Max(0,-Mathf.Sin(step)):0),-.035f);
        if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)) {destination=-1;Interact(Nearest());}
        customerBounce=Mathf.MoveTowards(customerBounce,0,dt*1.15f);

        sun.color=Color.Lerp(new Color(1,.81f,.62f),new Color(1,.95f,.84f),Day.Remaining/90);
        Refresh();
    }
    int Nearest()
    {
        int nearest=-1;float distance=1.02f;
        for(int i=0;i<stops.Length;i++){float d=Vector3.Distance(stops[i],avatar.position);if(d<distance && PierMap.Clear(avatar.position,stops[i])){nearest=i;distance=d;}}return nearest;
    }
    public void Choose(FishKind species)
    {
        if(!IsPlaying || !ChoosingFish || Nearest()!=2)return;
        ChoosingFish=false; Tell(Day.Pack(species));Refresh();fx.PlayOneShot(ping);
    }
    public void Interact(int i)
    {
        if(!IsPlaying)return;
        if(i<0 || i!=Nearest()){Tell("Chegue perto de uma estação.");return;}
        if(i==2 && (Day.Hands==Cargo.Empty||Day.Hands==Cargo.Ice||Day.Hands==Cargo.Order)){ChoosingFish=true;Tell("Qual peixe vai na caixa?");return;}
        int oldScore=Day.Score;int served=Day.Served;float job=Day.Freezing;Cargo hands=Day.Hands;string feedback=Day.Use((Station)i);
        Tell(feedback);if(served!=Day.Served){fx.PlayOneShot(chime);customerBounce=1;lastTip=Day.Score-oldScore;}
        else if(job==0&&Day.Freezing>0)fx.PlayOneShot(motor);
        else if(hands!=Day.Hands)fx.PlayOneShot(ping);
        Refresh();if(Day.Closed)Finish();
    }
    void Finish()
    {
        phase=Phase.Results;destination=-1;ambience.Stop();fx.PlayOneShot(chime);
        if(Day.Score>record && !Day.Practice && !FeiraReplay.Active){record=Day.Score;PlayerPrefs.SetInt("cais-recorde-v4",record);PlayerPrefs.Save();}
        Debug.Log($"FIM DA FEIRA | caixas={Day.Served} | erros={Day.Wrong} | solar={Day.Solar} | rede={Day.Grid} | estrelas={Day.Stars} | pontos={Day.Score}");
    }
    void Tell(string msg){toast=msg;toastUntil=Time.time+2.7f;}
    void Refresh()
    {
        for(int i=0;i<blocks.Length;i++)blocks[i].gameObject.SetActive(i<Day.Stock);
        bool fish=Day.Hands==Cargo.Fresh||Day.Hands==Cargo.Spoiled||Day.Hands==Cargo.Order;
        if(fish){fishTint.SetColor("_Color",Day.Hands==Cargo.Spoiled?C("#686B42"):fishColors[(int)Day.Packed]);packedBody.SetPropertyBlock(fishTint);rawBody.SetPropertyBlock(fishTint);}
        heldIce.gameObject.SetActive(Day.Hands==Cargo.Ice);heldBox.gameObject.SetActive(Day.Hands==Cargo.Order);rawFish.gameObject.SetActive(Day.Hands==Cargo.Fresh||Day.Hands==Cargo.Spoiled);
        lamp.localScale=Vector3.one*(Day.Freezing>0 ? .24f+.08f*Mathf.Sin(wave*15):.19f);
    }
    float factor,W,H;
    void OnGUI()
    {
        factor=Mathf.Min(Screen.width/1200f,Screen.height/675f);
        W=Screen.width/factor;H=Screen.height/factor;GUI.matrix=Matrix4x4.Scale(new Vector3(factor,factor,1));
        if(EnergyOpen){DrawEnergy();return;}
        if(phase==Phase.Title||phase==Phase.Modes||phase==Phase.Help){DrawStart();return;}
        if(phase==Phase.Results||phase==Phase.Pause)
        {
            Panel(new Rect(0,0,W,H),new Color(.04f,.13f,.14f,.56f));
            var r=new Rect((W-530)/2,(H-418)/2,530,418);Panel(r,Ink);
            bool end=phase==Phase.Results;
            Label(r.x+28,r.y+20,458,36,end?"FECHAMENTO DA BANCA":"INTERVALO",16,Yellow,true);
            Label(r.x+28,r.y+57,458,67,end?(Day.Served>=6?"Meta de entregas cumprida!":"O tempo acabou"):"Feira pausada",end?32:41,Paper,true);
            if(end){
                Label(r.x+28,r.y+133,460,38,$"{Day.Score} pontos     •     {Day.Stars} de 3 estrelas",25,Yellow,true);
                Label(r.x+28,r.y+178,460,38,$"{Day.Served} entregas    •    {Day.Missed} desistências",20,Paper);
                Label(r.x+28,r.y+218,480,68,$"Painel {Day.Solar} u.   ·   Rede {Day.Grid} u.   ·   R$ {MarketDay.Price*Day.Grid}\n{Day.SpoiledCount} peixe(s) perdido(s)   ·   "+(Day.Practice?"Treino":"Recorde "+record),17,Paper);
            } else Label(r.x+28,r.y+128,448,112,"WASD ou setas movem. Shift dá um pique. E ou espaço usa a estação. Clicar em uma placa leva você até lá e executa a ação.",22,Paper);
            if(Button(new Rect(r.x+28,r.y+288,474,42),"Consultar painel de energia   ·   Tab",Teal,Paper,18))ToggleEnergy();
            if(Button(new Rect(r.x+28,r.y+346,224,44),end?"Jogar de novo":"Continuar",Yellow,Ink,19)){if(end)StartDay();else Pause();}
            if(Button(new Rect(r.x+263,r.y+346,239,44),end?"Escolher modo":"Como jogar",Teal,Paper,18)){if(end)phase=Phase.Modes;else ShowHelp();}
            return;
        }
        Hud();
        if(Day.Head!=null){
            var head=cam.WorldToScreenPoint(harbor.HeadPosition(Day));var bubble=new Rect(head.x/factor-48,(Screen.height-head.y)/factor-13,96,24);
            Panel(bubble,fishColors[(int)Day.Head.Fish]);Label(bubble.x,bubble.y,96,24,Day.Head.Fish.ToString(),14,Ink,true,TextAnchor.MiddleCenter);
        }
        if(customerBounce>.05f && lastTip>0){
            var sp=cam.WorldToScreenPoint(visitorStart+Vector3.up*(1.6f+(1-customerBounce)*1.1f));
            Label(sp.x/factor-75,(Screen.height-sp.y)/factor-15,150,35,"+"+lastTip+" pontos",21,Yellow,true,TextAnchor.MiddleCenter);
        }
        for(int i=0;i<stands.Length;i++)
        {
            Vector3 wp=stands[i].position+Vector3.up*(i==0?2.26f:i==1?1.83f:i==2?1.72f:1.3f);
            var sp=cam.WorldToScreenPoint(wp);Rect r=new Rect(sp.x/factor-62,(Screen.height-sp.y)/factor-14,124,29);
            bool highlight=NextStation()==i;
            if(Button(r,(i+1)+"  "+names[i],highlight?Yellow:Ink,highlight?Ink:Paper,15))WalkTo(i);
        }
        if(Day.Hands==Cargo.Fresh){
            var pos=cam.WorldToScreenPoint(avatar.position+Vector3.up*2.1f);
            var bar=new Rect(pos.x/factor-52,(Screen.height-pos.y)/factor-22,104,22);
            Panel(bar,Ink);Label(bar.x,bar.y,bar.width,17,Day.Packed+" · "+Mathf.CeilToInt(Day.FreshTime)+" s",12,Paper,true,TextAnchor.MiddleCenter);
            Panel(new Rect(bar.x,bar.yMax-4,104*Day.FreshTime/Day.FreshLimit(Day.Packed),4),Day.FreshTime<3?Coral:Yellow);
        }
        if(ChoosingFish){
            var picker=new Rect((W-550)/2,H-180,550,118);Panel(picker,Ink);
            Label(picker.x+16,picker.y+7,520,33,Day.Hands==Cargo.Empty?"SEM GELO   ·   Prazo até refrigerar cada peixe":"COM GELO   ·   Escolha a espécie do pedido",19,Paper,true);
            for(int f=0;f<3;f++){
                var kind=(FishKind)f;if(Button(new Rect(picker.x+16+174*f,picker.y+55,166,44),(f+1)+"  "+kind+(Day.Hands==Cargo.Empty?"\n"+MarketDay.LevelFor(kind)+" · "+Day.FreshLimit(kind)+" s":""),fishColors[f],Ink,15))Choose(kind);
            }
        }
        Panel(new Rect(0,H-49,W,49),Ink);
        string hint=Day.Hands==Cargo.Order?$"Na caixa: {Day.Packed}. Confira o pedido no balcão.":Day.Hands==Cargo.Ice?"Leve o gelo à peixaria.":Day.Stock>0?"Retire um bloco da térmica.":Day.Freezing>0?"O lote vai para a térmica.":"Ligue a máquina de gelo.";
        if(Day.Hands==Cargo.Fresh)hint=$"{Day.Packed} sem gelo   ·   {Mathf.CeilToInt(Day.FreshTime)} s para refrigerar!";
        if(Day.Hands==Cargo.Spoiled)hint="Peixe estragado   ·   Leve ao descarte.";
        bool urgent=Day.Hands==Cargo.Fresh||Day.Hands==Cargo.Spoiled;
        Label(20,H-45,W*.58f,39,!urgent && Time.time<toastUntil?toast:hint,19,urgent?Yellow:Paper,true);
        Label(W-488,H-43,474,34,"WASD / setas: andar    E: usar    Shift: pique    Esc: pausa",16,Paper);
    }
    int NextStation()=>Day.Hands==Cargo.Spoiled?4:Day.Hands==Cargo.Fresh?(Day.Stock>0||Day.Freezing>0?1:0):Day.Hands==Cargo.Order?(Day.Head!=null && Day.Packed!=Day.Head.Fish?2:3):Day.Hands==Cargo.Ice?2:(Day.Stock>0||Day.Freezing>0?1:0);
    void Hud()
    {
        Panel(new Rect(0,0,W,69),Ink);
        Label(20,4,218,60,"Gelo de Feira",26,Paper,true);
        Label(217,6,173,52,$"{Mathf.CeilToInt(Day.Remaining)} s",32,Day.Remaining<15?Yellow:Paper,true);
        Label(355,7,248,51,(Day.Served<6?$"Entregas   {Day.Served} / 6":$"Entregas   {Day.Served}   ✓"),22,Day.Served<6?Paper:Yellow,true);
        Label(600,5,270,54,$"Pontos   {Day.Score}"+(Day.Combo>1?$"   ×{Day.Combo}":""),21,Yellow,true);
        if(Button(new Rect(W-342,12,271,42),$"Energia  ·  R$ {Day.MoneySaved} poupados   [Tab]",Teal,Paper,16))ToggleEnergy();
        if(Button(new Rect(W-58,14,40,38),"Ⅱ",Teal,Paper,20))Pause();
        int count=Day.Queue.Count;
        Panel(new Rect(17,83,264,count>1?121:90),Paper);
        Label(30,86,232,32,Day.Head==null?"Barco a caminho":$"{Day.Head.Name} quer {Day.Head.Fish}",19,Ink,true);
        Label(30,117,230,25,Day.Head==null?"Prepare a máquina de gelo.":$"{count} na fila    ·    {Mathf.CeilToInt(Day.Ticket)} s para servir",16,Ink);
        Panel(new Rect(30,152,228,7),new Color(.82f,.82f,.72f));Panel(new Rect(30,152,228*Day.Ticket/(Day.Head?.Patience??1),7),Day.Ticket<7?Coral:Teal);
        if(count>1)Label(30,165,244,32,$"A seguir: {Day.Queue[1].Name} · {Day.Queue[1].Fish}",15,Teal,true);
        Panel(new Rect(W-258,83,241,115),Paper);
        Label(W-244,86,216,32,$"{(Day.Stage==3?"Rush":StageNames[Day.Stage-1])}  ·  {(Day.Practice?"Treino":"Desafio")}",18,Ink,true);
        Label(W-244,117,216,24,$"{(Day.Eco?"Eco":"Rápido")}: {MarketDay.LocalFor(Day.Eco,Day.Panel)} solar + {MarketDay.Units(Day.Eco)-MarketDay.LocalFor(Day.Eco,Day.Panel)} rede",16,Ink);
        Label(W-244,169,216,23,$"Barcos com {(Day.Stage==3?3:2)} · prazo {(Day.Panel==2?28:Day.Panel==1?23:18)*(Day.Practice?2:1)} s",14,Ink);
        Label(W-244,141,218,25,Day.Freezing>0?$"Congelando… {Mathf.CeilToInt(Day.Freezing)} s":$"Gelo na térmica: {Day.Stock} / 4",15,Teal,true);
    }
    static void Panel(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
    void Label(float x,float y,float w,float h,string txt,int size,Color color,bool strong=false,TextAnchor align=TextAnchor.MiddleLeft){
        var style=new GUIStyle{font=strong?bold:regular,fontSize=size,alignment=align,wordWrap=true};style.normal.textColor=color;GUI.Label(new Rect(x,y,w,h),txt,style);
    }
    bool Button(Rect r,string txt,Color bg,Color fg,int size=21){
        Panel(r,r.Contains(Event.current.mousePosition)?Color.Lerp(bg,Color.white,.12f):bg);Label(r.x,r.y,r.width,r.height,txt,size,fg,true,TextAnchor.MiddleCenter);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
}
