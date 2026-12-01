using System;
using UnityEngine;

// One logical canvas is scaled uniformly for different window and projector sizes.
public sealed class FeiraGame : MonoBehaviour
{
    enum Page { Opening, Trading, Closing }
    Page page;
    MarketDay day = new MarketDay();
    MarketDay previous;
    int selected;
    bool muted;
    string notice = "";
    float changedAt = -10;
    Texture2D market;
    Font regular, bold;
    AudioSource player, sea;
    AudioClip click, ice, till;
    static readonly Color Ink = new Color32(23, 41, 39, 255);
    static readonly Color Paper = new Color32(250, 247, 234, 255);
    static readonly Color Yellow = new Color32(252, 195, 11, 255);
    static readonly Color Teal = new Color32(22, 99, 95, 255);
    static readonly Color Rule = new Color32(195, 199, 183, 255);
    static readonly string[] Period = { "Manhã", "Meio-dia", "Tarde" };
    static readonly string[] Weather = { "Sol forte", "Sol entre nuvens", "Céu encoberto" };

    void Awake()
    {
        Application.targetFrameRate = 40;
        market = Resources.Load<Texture2D>("Feira");
        regular = Resources.Load<Font>("Geist");
        bold = Resources.Load<Font>("GeistBold");
        player = gameObject.AddComponent<AudioSource>();
        sea = gameObject.AddComponent<AudioSource>();
        sea.clip = ShoreAmbience();
        sea.loop = true;
        sea.volume = .12f;
        click = Tone(550, .07f, 1.4f);
        ice = Tone(700, .28f, .53f);
        till = Tone(480, .40f, 1.68f);
    }

    // Filtered noise with a periodic envelope suggests waves beside the market.
    AudioClip ShoreAmbience()
    {
        const int rate = 11025;
        var data = new float[rate * 6];
        var random = new System.Random(7);
        float smooth = 0;
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / data.Length;
            smooth = .94f * smooth + .06f * (float)(random.NextDouble() * 2 - 1);
            data[i] = smooth * Mathf.Pow(Mathf.Sin(Mathf.PI * t), 2) * .9f;
        }
        var clip = AudioClip.Create("Ondas da feira", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    void ToggleSound() { muted = !muted; sea.mute = muted; player.mute = muted; }

    AudioClip Tone(float hz, float seconds, float endRatio)
    {
        const int rate = 22050;
        var data = new float[(int)(rate * seconds)];
        double phase = 0;
        for (int i = 0; i < data.Length; i++)
        {
            float p = (float)i / data.Length;
            phase += Math.PI * 2 * hz * Mathf.Lerp(1, endRatio, p) / rate;
            data[i] = (float)(Math.Sin(phase) + .25 * Math.Sin(phase * 2.03)) *
                Mathf.Min(1, p * 45) * Mathf.Pow(1 - p, 2) * .18f;
        }
        var clip = AudioClip.Create("Som da banca", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    void Play(AudioClip sound) { if (!muted) player.PlayOneShot(sound); }

    void StartDay()
    {
        if (day.Closed) previous = day;
        day = new MarketDay();
        selected = 0;
        notice = "O primeiro carregamento chega ao meio-dia.";
        page = Page.Trading;
        if (!sea.isPlaying) sea.Play();
        Play(click);
    }

    void Select(int delta)
    {
        int next = Mathf.Clamp(selected + delta, 0, day.Space);
        if (next != selected) Play(click);
        selected = next;
    }

    void Confirm()
    {
        if (page != Page.Trading) { StartDay(); return; }
        int before = day.Preserved;
        int arriving = MarketDay.Deliveries[day.Turn];
        int hour = MarketDay.Hours[day.Turn];
        day.Produce(selected);
        notice = arriving == 0 ? $"Às {hour}h, você guardou {day.Ice} bloco(s)." :
            $"Às {hour}h, {day.Preserved - before} de {arriving} caixas receberam gelo.";
        selected = 0;
        changedAt = Time.unscaledTime;
        if (day.Closed)
        {
            page = Page.Closing;
            Debug.Log($"Fechamento: {day.Preserved}/6 caixas | R$ {day.Cost} | {day.SolarPercent}% solar");
        }
        Play(day.Closed ? till : ice);
    }

    void OnGUI()
    {
        const float w = 1200, h = 700;
        float scale = Mathf.Min(Screen.width / w, Screen.height / h);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-w*scale)/2,
            (Screen.height-h*scale)/2), Quaternion.identity, new Vector3(scale,scale,1));
        var ev = Event.current;
        if (ev.type == EventType.KeyDown)
        {
            switch (ev.keyCode)
            {
                case KeyCode.LeftArrow: if (page == Page.Trading) Select(-1); break;
                case KeyCode.RightArrow: if (page == Page.Trading) Select(1); break;
                case KeyCode.Return: case KeyCode.KeypadEnter: Confirm(); break;
                case KeyCode.M: ToggleSound(); break;
                default: break;
            }
            ev.Use();
        }
        Box(0,0,w,h,Paper);
        Box(0,0,w,56,Ink);
        Label(28,7,340,39,"GELO DE FEIRA",22,Paper,true);
        Label(350,9,520,37,"ENERGIA SOLAR  /  MERCADO DE PESCADO",15,Yellow,true);
        if (Button(1040,8,132,39,muted ? "Som desligado" : "Som ligado",Paper,Ink,15))
            ToggleSound();
        if (page == Page.Opening) Opening();
        else if (page == Page.Trading) Trading();
        else Closing();
        Box(0,658,1200,42,Ink);
        Label(28,660,780,36,"←  →   Quantidade       Enter   Confirmar       M   Som",15,Paper);
        Label(850,660,322,36,"SIMULAÇÃO DIDÁTICA   /   ODS 7",14,Yellow,true,TextAnchor.MiddleRight);
    }

    void Opening()
    {
        GUI.DrawTexture(new Rect(0,56,659,602),market,ScaleMode.ScaleAndCrop);
        Label(699,86,465,38,"ABERTURA DA FEIRA   /   08H",16,Teal,true);
        Label(695,124,478,160,"Gelo de\nFeira",72,Ink,true);
        Label(700,302,460,80,"O peixe chega ao meio-dia.\nQuando você liga a máquina?",27,Ink,true);
        Label(700,396,457,98,"Cuide da banca por três turnos. Conserve seis caixas de pescado e gaste até R$ 4 com energia da rede.",23,Ink);
        if (Button(700,544,450,66,"Abrir a banca   →",Yellow,Ink,25)) StartDay();
    }

    void Trading()
    {
        int t = day.Turn;
        GUI.DrawTexture(new Rect(0,56,560,344),market,ScaleMode.ScaleAndCrop);
        Box(0,400,560,258,Ink);
        Label(28,415,510,42,"Agenda da banca",25,Paper,true);
        Label(28,461,510,29,"HORÁRIO                 SOL DISPONÍVEL             ENTREGA",15,Yellow,true);
        for (int i=0; i<3; i++)
        {
            float y=500+i*42;
            if (i==t) Box(15,y-1,526,36,Teal);
            Label(29,y,127,32,MarketDay.Hours[i]+"h",20,Paper,true);
            Label(178,y,197,32,MarketDay.Sun[i]+" un.",20,Paper);
            Label(383,y,150,32,MarketDay.Deliveries[i]+" caixas",20,Paper);
        }
        Label(594,70,565,32,$"TURNO {t+1} DE 3     /     {Weather[t].ToUpperInvariant()}",16,Teal,true);
        Label(592,106,565,62,$"{MarketDay.Hours[t]}h  {Period[t]}",48,Ink,true);
        Label(595,173,568,32,notice,18,Ink);
        Box(596,220,565,2,Rule);
        Label(596,234,570,36,"Quanto gelo produzir?",27,Ink,true);
        Label(596,273,568,32,$"Na caixa térmica: {day.Ice} de {MarketDay.Capacity} blocos",19,Ink);
        // Five animated marks make remaining room visible after a turn change.
        float pulse = Mathf.Clamp01((Time.unscaledTime-changedAt)*4);
        for(int i=0;i<MarketDay.Capacity;i++)
            Box(596+i*44,311,35,9,i<day.Ice?Color.Lerp(Yellow,Teal,pulse):Rule);
        if(Button(596,342,66,58,"−",Ink,Paper,33,selected>0)) Select(-1);
        Label(671,340,131,63,selected.ToString(),44,Ink,true,TextAnchor.MiddleCenter);
        if(Button(814,342,66,58,"+",Ink,Paper,32,selected<day.Space)) Select(1);
        int solar = Math.Min(MarketDay.Sun[t],selected);
        int grid = selected-solar;
        Label(595,416,575,34,$"Painel: {solar} un.     Rede: {grid} un.     Custo: R$ {grid*MarketDay.GridPrice}",21,Teal,true);
        Label(596,456,563,48,"1 bloco usa 1 unidade de energia e conserva 1 caixa. Cada unidade da rede custa R$ 2.",17,Ink);
        if(Button(596,520,565,61,t==2?"Confirmar e fechar a feira":"Confirmar turno   →",Yellow,Ink,23)) Confirm();
        Label(597,596,564,45,$"Caixas conservadas: {day.Preserved}/6      Gasto: R$ {day.Cost} / R$ 4",19,Ink,true);
    }

    void Closing()
    {
        Box(0,56,473,602,Teal);
        Label(32,86,407,38,"FECHAMENTO DA BANCA",16,Paper,true);
        Label(30,140,420,180,day.Won?"Meta\ncumprida!":"Feira\nencerrada",51,Paper,true);
        string reason = day.Won ? "As seis caixas receberam gelo dentro do orçamento." :
            day.Preserved<6 ? "Faltou gelo quando o pescado chegou. Consulte os horários e tente de novo." :
            "O pescado foi conservado, mas a compra de energia passou de R$ 4.";
        Label(33,337,397,140,reason,25,Paper);
        Label(33,519,400,83,"Meta do dia\n6 caixas por até R$ 4",22,Yellow,true);
        Label(509,87,655,50,"Balanço do dia",34,Ink,true);
        string[] names={"Caixas conservadas","Gasto com a rede","Energia do painel local"};
        string[] values={day.Preserved+" / 6","R$ "+day.Cost,day.SolarPercent+"%"};
        for(int i=0;i<3;i++)
        {
            float y=161+i*71;
            Box(510,y-6,648,2,Rule);
            Label(510,y,440,55,names[i],23,Ink);
            Label(940,y,215,55,values[i],32,Teal,true,TextAnchor.MiddleRight);
        }
        Label(510,384,649,42,"Produção às 8h, 12h e 16h:   "+string.Join("  /  ",day.Production)+" blocos",19,Ink,true);
        string compare=previous==null?"Repita o mesmo dia e compare as duas estratégias." :
            $"Partida anterior: {previous.Preserved}/6 caixas  ·  R$ {previous.Cost}  ·  {previous.SolarPercent}% solar";
        Label(510,448,647,69,compare,21,Ink);
        if(Button(509,552,649,64,"Repetir o mesmo dia   →",Yellow,Ink,24)) StartDay();
    }

    void Box(float x,float y,float w,float h,Color color)
    {
        GUI.color=color;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        GUI.color=Color.white;
    }

    void Label(float x,float y,float w,float h,string text,int size,Color color,bool strong=false,
        TextAnchor anchor=TextAnchor.MiddleLeft)
    {
        var style = new GUIStyle { font=strong?bold:regular,fontSize=size,
            alignment=anchor,wordWrap=true,clipping=TextClipping.Clip };
        style.normal.textColor=color;
        GUI.Label(new Rect(x,y,w,h),text,style);
    }

    bool Button(float x,float y,float w,float h,string text,Color bg,Color fg,int size,bool enabled=true)
    {
        var area=new Rect(x,y,w,h);
        bool hover=area.Contains(Event.current.mousePosition);
        Box(x,y,w,h,enabled?(hover?Color.Lerp(bg,Teal,.14f):bg):Rule);
        Label(x,y,w,h,text,size,enabled?fg:Ink,true,TextAnchor.MiddleCenter);
        return enabled && GUI.Button(area,GUIContent.none,GUIStyle.none);
    }
}
