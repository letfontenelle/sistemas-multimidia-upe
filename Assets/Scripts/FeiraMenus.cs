using UnityEngine;

public sealed partial class FeiraGame
{
    public bool EnergyOpen {get;private set;}
    int batchIndex=-1;
    Phase helpReturn=Phase.Title;

    public void ToggleEnergy()
    {
        if(phase!=Phase.Open && phase!=Phase.Pause && phase!=Phase.Results)return;
        EnergyOpen=!EnergyOpen;
        if(EnergyOpen){
            batchIndex=Day.History.Count-1;
            if(phase==Phase.Open)ambience.Pause();
        }else if(phase==Phase.Open)ambience.UnPause();
    }
    public void SetEco(bool eco){if(EnergyOpen && !Day.Closed)Day.Eco=eco;}
    public void SelectMode(bool training){practice=training;StartDay();}
    public void ShowHelp(){helpReturn=phase;phase=Phase.Help;}
    void DrawStart()
    {
        if(phase==Phase.Help){DrawHelp();return;}
        var r=new Rect(35,(H-472)/2,442,472);
        Panel(r,Ink); Panel(new Rect(r.x,r.y,7,r.height),Yellow);
        float x=r.x+30,y=r.y+21;
        Label(x,y,378,32,"MERCADO DO CAIS     /     ODS 7",16,Yellow,true);
        if(phase==Phase.Title){
            Label(x,y+41,386,69,"Gelo de Feira",48,Paper,true);
            Label(x,y+123,374,91,"O primeiro barco vem aí. Sua banca tem 90 segundos para servir seis fregueses.",25,Paper,true);
            Label(x,y+226,368,77,"Contorne as cargas do cais, conserve cada peixe no gelo e acompanhe o consumo da máquina.",18,Paper);
            if(Button(new Rect(x,y+322,379,49),"Jogar   →",Yellow,Ink,23))phase=Phase.Modes;
            if(Button(new Rect(x,y+384,379,46),"Como jogar",Teal,Paper,20))ShowHelp();
        }else{
            Label(x,y+44,388,62,"Escolha seu modo",37,Paper,true);
            if(Button(new Rect(x,y+125,376,45),"Treino",Teal,Paper,22))SelectMode(true);
            Label(x,y+177,378,58,"Dobro do tempo para refrigerar os peixes e atender cada cliente. Experimente os dois ciclos de gelo.",17,Paper);
            if(Button(new Rect(x,y+247,376,45),"Desafio",Yellow,Ink,22))SelectMode(false);
            Label(x,y+300,378,59,"Expediente de 90 s com prazos por espécie, fila crescente e recorde de pontos.",17,Paper);
            if(Button(new Rect(x,y+381,155,43),"Voltar",Teal,Paper,18))phase=Phase.Title;
        }
    }
    void DrawHelp()
    {
        Panel(new Rect(0,0,W,H),new Color(.04f,.13f,.14f,.68f));
        var r=new Rect((W-940)/2,(H-550)/2,940,550);Panel(r,Paper);
        float x=r.x+32,y=r.y+24;
        Label(x,y,770,58,"Como jogar",38,Ink,true);
        Label(x,y+71,850,38,"Uma feira, 90 segundos e uma meta de seis entregas.",22,Teal,true);
        string[] titles={"Percurso","Peixe sem gelo","Frescor no Desafio","Energia e custo"};
        string[] body={
            "Clique nas placas para contornar os obstáculos. A pé, use WASD ou setas, E para usar e Shift para correr.",
            "Faça gelo e pegue um bloco antes da peixaria. Ou escolha o peixe primeiro e corra à térmica com estoque. Peixe estragado vai ao descarte.",
            "Sardinha · fácil · 14 s. Tainha · média · 10 s. Robalo · difícil · 6 s. No Treino esses prazos dobram. Refrigerar a tempo rende +10, +25 ou +45 na entrega, respectivamente.",
            "Abra Energia com Tab ou pelo botão. Rápido faz dois blocos em 3 s por 2 unidades. Eco leva 6 s e consome 1. A rede custa R$ 2 por unidade."
        };
        for(int i=0;i<4;i++){
            float xx=x+(i%2)*451, yy=y+134+(i/2)*142;
            Panel(new Rect(xx,yy,414,3),Yellow);
            Label(xx,yy+9,414,33,titles[i],21,Ink,true);
            Label(xx,yy+47,414,88,body[i],18,Ink,false,TextAnchor.UpperLeft);
        }
        Label(x,y+423,864,32,"Os tempos, a tarifa e as unidades de energia são parâmetros da simulação.",16,Teal);
        if(Button(new Rect(x,y+467,230,43),"Voltar   ·   Esc",Ink,Paper,19))phase=helpReturn;
    }

    void DrawEnergy()
    {
        Panel(new Rect(0,0,W,H),new Color(.025f,.095f,.10f,.70f));
        var r=new Rect((W-920)/2,(H-574)/2,920,574); Panel(r,Paper);
        float x=r.x+30,y=r.y+19;
        Label(x,y,602,55,"Painel de energia",36,Ink,true);
        Label(x,y+56,792,33,Day.Closed?"Balanço do expediente":"Feira pausada enquanto você consulta os dados",17,Teal,true);
        if(Button(new Rect(r.xMax-158,y+5,132,40),"Voltar   ·   Tab",Ink,Paper,16))ToggleEnergy();

        int total=Day.Solar+Day.Grid;
        float fraction=total>0?(float)Day.Solar/total:0;
        Panel(new Rect(x,y+109,853,15),total>0?Teal:new Color32(205,214,207,255));
        if(Day.Solar>0)Panel(new Rect(x,y+109,853*fraction,15),Yellow);
        Label(x,y+132,844,32,$"Painel solar   {Day.Solar} u.      /      Rede   {Day.Grid} u.      /      Consumo total   {total} u.",19,Ink,true);

        Label(x,y+182,262,46,"R$ "+Day.MoneySaved,32,Teal,true);
        Label(x,y+231,290,32,"economizados na conta",17,Ink,true);
        Label(x+303,y+182,250,46,Day.EnergySaved+" u.",32,Teal,true);
        Label(x+303,y+231,264,32,"de consumo evitado no Eco",17,Ink,true);
        Label(x+606,y+182,225,46,"R$ "+(Day.Grid*MarketDay.Price),32,Ink,true);
        Label(x+606,y+231,254,32,"gastos com a rede",17,Ink,true);
        Label(x,y+269,860,45,$"Referência: produzir os mesmos {Day.Batches} lotes no ciclo Rápido só com a rede custaria R$ {Day.Batches*2*MarketDay.Price}.",17,Ink);

        Panel(new Rect(x,y+324,854,1),Teal);
        bool has=Day.History.Count>0;
        Label(x,y+337,400,30,has?$"Histórico   ·   Lote {batchIndex+1} de {Day.History.Count}":"Histórico dos lotes",19,Ink,true);
        if(has){
            var b=Day.History[batchIndex];
            Label(x,y+371,660,34,$"{b.Time} s de feira  ·  {(b.Eco?"Eco":"Rápido")}  ·  {b.Solar} do painel + {b.Grid} da rede  ·  R$ {b.Grid*MarketDay.Price}",18,Ink);
            if(batchIndex>0 && Button(new Rect(x+678,y+348,80,35),"Anterior",Teal,Paper,14))batchIndex--;
            if(batchIndex<Day.History.Count-1 && Button(new Rect(x+769,y+348,84,35),"Próximo",Teal,Paper,14))batchIndex++;
        }else Label(x,y+373,850,29,"Inicie um lote na máquina para registrar o primeiro consumo.",17,Ink);
        Panel(new Rect(x,y+421,854,1),Teal);
        if(!Day.Closed){
            Label(x,y+433,824,30,"Escolha o ciclo do próximo lote de dois blocos",19,Ink,true);
            if(Button(new Rect(x,y+474,414,48),(Day.Eco?"":"✓  ")+"Rápido    ·    3 s    ·    2 u.",Day.Eco?Teal:Yellow,Day.Eco?Paper:Ink,19))SetEco(false);
            if(Button(new Rect(x+438,y+474,415,48),(Day.Eco?"✓  ":"")+"Eco    ·    6 s    ·    1 u.",Day.Eco?Yellow:Teal,Day.Eco?Ink:Paper,19))SetEco(true);
        }else Label(x,y+448,840,52,"O painel solar substitui a compra da rede. O ciclo Eco também reduz a energia consumida pela máquina.",19,Ink);
    }
}
