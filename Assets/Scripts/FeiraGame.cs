using System;
using UnityEngine;

public sealed class FeiraGame : MonoBehaviour
{
    public Transform avatar, visitor, boat, heldIce, heldBox, lamp;
    public Transform[] stands, blocks;
    public Light sun;
    public HarborCrowd harbor;
    public bool ChoosingFish {get;private set;}
    static readonly string[] StageNames={"Abertura","Movimento","Hora do rush"};
    readonly Color[] fishColors={C("#83D7E9"),C("#98DFB7"),C("#F4A484")};
    Renderer packedBody; MaterialPropertyBlock fishTint;
    public MarketDay Day { get; private set; } = new MarketDay();
    public bool IsPlaying => phase == Phase.Open;
    enum Phase { Title, Open, Pause, Results }
    Phase phase;
    readonly Vector3[] stops={new Vector3(-3.24f,0,.12f),new Vector3(0,0,1.81f),
        new Vector3(3.25f,0,.12f),new Vector3(0,0,-2.04f)};
    readonly string[] names={"Máquina","Térmica","Peixaria","Balcão"};
    readonly string[] verbs={"Ligar máquina","Retirar gelo","Embalar peixe","Entregar pedido"};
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
        record=PlayerPrefs.GetInt("cais-recorde-v3",0); harbor.ResetCrowd(Day);packedBody=heldBox.Find("Peixe/Corpo").GetComponent<Renderer>();fishTint=new MaterialPropertyBlock();Refresh();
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
        Day=new MarketDay();harbor.ResetCrowd(Day);ChoosingFish=false;phase=Phase.Open;destination=-1;avatar.position=new Vector3(-1,0,-.45f);
        avatar.rotation=Quaternion.identity;toast="";customerBounce=0;lastTip=0;dash=recharge=0;Refresh();ambience.Play();fx.PlayOneShot(ping);
    }
    public void Pause()
    {
        if(phase==Phase.Open){phase=Phase.Pause;ambience.Pause();}
        else if(phase==Phase.Pause){phase=Phase.Open;ambience.UnPause();}
    }
    public void WalkTo(int station)
    {
        if(IsPlaying && station>=0 && station<4){ChoosingFish=false;destination=station;}
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.M)){mute=!mute;fx.mute=ambience.mute=mute;}
        if(Input.GetKeyDown(KeyCode.Escape))Pause();
        if(Input.GetKeyDown(KeyCode.Return) && (phase==Phase.Title || phase==Phase.Results)){StartDay();return;}
        cam.orthographicSize=Mathf.Max(6.12f,9.35f/Mathf.Max(.3f,cam.aspect));
        if(phase==Phase.Pause)return;
        float dt=Time.deltaTime;wave+=dt;
        boat.position=boatStart+Vector3.up*(.09f*Mathf.Sin(wave*1.8f));boat.localRotation=Quaternion.Euler(3*Mathf.Sin(wave),22,3*Mathf.Cos(wave));
        if(!IsPlaying)return;
        int oldStage=Day.Stage;int oldMiss=Day.Missed;float was=Day.Freezing;int clock=Mathf.CeilToInt(Day.Remaining);Day.Tick(dt);harbor.Draw(Day,dt);
        if(oldStage!=Day.Stage){Tell(StageNames[Day.Stage-1]+"! Confira os pedidos e a fila.");fx.PlayOneShot(chime);}
        if(clock!=Mathf.CeilToInt(Day.Remaining) && clock<=6)fx.PlayOneShot(ping,.58f);
        if(oldMiss!=Day.Missed){Tell("Um freguês perdeu a paciência e saiu.");customerBounce=1;}
        if(was>0 && Day.Freezing==0){Tell("Gelo pronto na térmica!");fx.PlayOneShot(ping);}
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
        bool moving=dir.sqrMagnitude>0;
        if(destination>=0)
        {
            var delta=stops[destination]-avatar.position;
            if(delta.magnitude<.09f){int reached=destination;destination=-1;Interact(reached);}
            else {dir=delta.normalized*Mathf.Min(1,delta.magnitude/(5.35f*Mathf.Max(dt,.001f)));moving=true;}
        }
        if(moving)
        {
            var p=avatar.position+dir*(dash>0?10f:5.35f)*dt;p.x=Mathf.Clamp(p.x,-3.25f,3.25f);p.z=Mathf.Clamp(p.z,-2.04f,1.81f);avatar.position=p;
            avatar.rotation=Quaternion.RotateTowards(avatar.rotation,Quaternion.LookRotation(-dir),dt*640);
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
        for(int i=0;i<4;i++){float d=Vector3.Distance(stops[i],avatar.position);if(d<distance){nearest=i;distance=d;}}return nearest;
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
        if(i==2 && Day.Hands!=Cargo.Empty){ChoosingFish=true;Tell("Qual peixe vai na caixa?");return;}
        int oldScore=Day.Score;int served=Day.Served;float job=Day.Freezing;Cargo hands=Day.Hands;string feedback=Day.Use((Station)i);
        Tell(feedback);if(served!=Day.Served){fx.PlayOneShot(chime);customerBounce=1;lastTip=Day.Score-oldScore;}
        else if(job==0&&Day.Freezing>0)fx.PlayOneShot(motor);
        else if(hands!=Day.Hands)fx.PlayOneShot(ping);
        Refresh();if(Day.Closed)Finish();
    }
    void Finish()
    {
        phase=Phase.Results;destination=-1;ambience.Stop();fx.PlayOneShot(chime);
        if(Day.Score>record && !FeiraReplay.Active){record=Day.Score;PlayerPrefs.SetInt("cais-recorde-v3",record);PlayerPrefs.Save();}
        Debug.Log($"FIM DA FEIRA | caixas={Day.Served} | erros={Day.Wrong} | solar={Day.Solar} | rede={Day.Grid} | estrelas={Day.Stars} | pontos={Day.Score}");
    }
    void Tell(string msg){toast=msg;toastUntil=Time.time+2.7f;}
    void Refresh()
    {
        for(int i=0;i<blocks.Length;i++)blocks[i].gameObject.SetActive(i<Day.Stock);
        if(Day.Hands==Cargo.Order){fishTint.SetColor("_Color",fishColors[(int)Day.Packed]);packedBody.SetPropertyBlock(fishTint);}
        heldIce.gameObject.SetActive(Day.Hands==Cargo.Ice);heldBox.gameObject.SetActive(Day.Hands==Cargo.Order);
        lamp.localScale=Vector3.one*(Day.Freezing>0 ? .24f+.08f*Mathf.Sin(wave*15):.19f);
    }
    float factor,W,H;
    void OnGUI()
    {
        factor=Mathf.Min(Screen.width/1200f,Screen.height/675f);
        W=Screen.width/factor;H=Screen.height/factor;GUI.matrix=Matrix4x4.Scale(new Vector3(factor,factor,1));
        if(phase==Phase.Title)
        {
            Rect r=new Rect(34,(H-424)/2,372,424);Panel(r,Ink);
            Label(r.x+24,r.y+16,320,36,"MERCADO DO CAIS   /   ODS 7",16,Yellow,true);
            Label(r.x+22,r.y+54,330,72,"Gelo de Feira",47,Paper,true);
            Label(r.x+24,r.y+129,322,84,"Os barcos trazem fregueses ao cais. Sirva pelo menos seis em 90 segundos.",23,Paper,true);
            Label(r.x+24,r.y+217,324,80,"Faça gelo, escolha o peixe pedido e entregue a quem chegou primeiro. A fila aperta no fim da tarde.",18,Paper);
            Label(r.x+24,r.y+294,325,48,"3 estrelas: 9 entregas ou mais com pelo menos metade da energia vinda do painel.",16,Yellow);
            if(Button(new Rect(r.x+24,r.y+351,324,53),"Abrir a feira   →",Yellow,Ink))StartDay();
            return;
        }
        if(phase==Phase.Results||phase==Phase.Pause)
        {
            Panel(new Rect(0,0,W,H),new Color(.04f,.13f,.14f,.56f));
            var r=new Rect((W-514)/2,(H-352)/2,514,352);Panel(r,Ink);
            bool end=phase==Phase.Results;
            Label(r.x+28,r.y+20,458,36,end?"FECHAMENTO DA BANCA":"INTERVALO",16,Yellow,true);
            Label(r.x+28,r.y+57,458,67,end?(Day.Served>=6?"Meta de entregas cumprida!":"O tempo acabou"):"Feira pausada",end?32:41,Paper,true);
            if(end){
                Label(r.x+28,r.y+133,460,38,$"{Day.Score} pontos     •     {Day.Stars} de 3 estrelas",25,Yellow,true);
                Label(r.x+28,r.y+178,460,38,$"{Day.Served} entregas    •    {Day.Missed} desistências",20,Paper);
                Label(r.x+28,r.y+219,467,56,$"Energia usada: {Day.Solar} do painel e {Day.Grid} da rede.\nGasto: R$ {2*Day.Grid}    ·    Recorde: {record} pontos",18,Paper);
            } else Label(r.x+28,r.y+128,448,112,"WASD ou setas movem. Shift dá um pique. E ou espaço usa a estação. Clicar em uma placa leva você até lá e executa a ação.",22,Paper);
            if(Button(new Rect(r.x+28,r.y+284,458,47),end?"Jogar de novo":"Continuar",Yellow,Ink)){if(end)StartDay();else Pause();}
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
        for(int i=0;i<4;i++)
        {
            Vector3 wp=stands[i].position+Vector3.up*(i==0?2.26f:i==1?1.83f:i==2?1.72f:1.3f);
            var sp=cam.WorldToScreenPoint(wp);Rect r=new Rect(sp.x/factor-62,(Screen.height-sp.y)/factor-14,124,29);
            bool highlight=NextStation()==i;
            if(Button(r,(i+1)+"  "+names[i],highlight?Yellow:Ink,highlight?Ink:Paper,15))WalkTo(i);
        }
        if(ChoosingFish){
            var picker=new Rect((W-550)/2,H-180,550,118);Panel(picker,Ink);
            Label(picker.x+16,picker.y+7,520,33,"Que peixe vai na caixa?   Clique ou use 1, 2, 3",19,Paper,true);
            for(int f=0;f<3;f++){
                var kind=(FishKind)f;if(Button(new Rect(picker.x+16+174*f,picker.y+55,166,44),(f+1)+"  "+kind,fishColors[f],Ink,18))Choose(kind);
            }
        }
        Panel(new Rect(0,H-49,W,49),Ink);
        string hint=Day.Hands==Cargo.Order?$"Na caixa: {Day.Packed}. Confira o pedido no balcão.":Day.Hands==Cargo.Ice?"Leve o gelo à peixaria.":Day.Stock>0?"Retire um bloco da térmica.":Day.Freezing>0?"O lote vai para a térmica.":"Ligue a máquina de gelo.";
        Label(20,H-45,W*.57f,39,Time.time<toastUntil?toast:hint,19,Paper,true);
        Label(W-488,H-43,474,34,"WASD / setas: andar    E: usar    Shift: pique    Esc: pausa",16,Paper);
    }
    int NextStation()=>Day.Hands==Cargo.Order?(Day.Head!=null && Day.Packed!=Day.Head.Fish?2:3):Day.Hands==Cargo.Ice?2:(Day.Stock>0||Day.Freezing>0?1:0);
    void Hud()
    {
        Panel(new Rect(0,0,W,69),Ink);
        Label(20,4,218,60,"Gelo de Feira",26,Paper,true);
        Label(217,6,173,52,$"{Mathf.CeilToInt(Day.Remaining)} s",32,Day.Remaining<15?Yellow:Paper,true);
        Label(355,7,248,51,(Day.Served<6?$"Entregas   {Day.Served} / 6":$"Entregas   {Day.Served}   ✓"),22,Day.Served<6?Paper:Yellow,true);
        Label(600,5,270,54,$"Pontos   {Day.Score}"+(Day.Combo>1?$"   ×{Day.Combo}":""),21,Yellow,true);
        Label(W-294,7,228,51,$"Rede   R$ {2*Day.Grid}",21,Paper,true);
        if(Button(new Rect(W-58,14,40,38),"Ⅱ",Teal,Paper,20))Pause();
        int count=Day.Queue.Count;
        Panel(new Rect(17,83,264,count>1?121:90),Paper);
        Label(30,86,232,32,Day.Head==null?"Barco a caminho":$"{Day.Head.Name} quer {Day.Head.Fish}",19,Ink,true);
        Label(30,117,230,25,Day.Head==null?"Prepare a máquina de gelo.":$"{count} na fila    ·    {Mathf.CeilToInt(Day.Ticket)} s para servir",16,Ink);
        Panel(new Rect(30,152,228,7),new Color(.82f,.82f,.72f));Panel(new Rect(30,152,228*Day.Ticket/(Day.Head?.Patience??1),7),Day.Ticket<7?Coral:Teal);
        if(count>1)Label(30,165,244,32,$"A seguir: {Day.Queue[1].Name} · {Day.Queue[1].Fish}",15,Teal,true);
        Panel(new Rect(W-258,83,241,115),Paper);
        Label(W-244,86,216,32,$"{Day.Stage}/3   {StageNames[Day.Stage-1]}",20,Ink,true);
        Label(W-244,117,216,24,$"Lote: {Day.Panel} solar + {2-Day.Panel} rede",16,Ink);
        Label(W-244,169,216,23,Day.Panel==2?"Barcos com 2 · prazo 28 s":Day.Panel==1?"Barcos com 2 · prazo 23 s":"Barcos com 3 · prazo 18 s",14,Ink);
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
