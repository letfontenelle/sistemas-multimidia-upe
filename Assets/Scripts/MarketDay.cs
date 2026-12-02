using System;
using System.Collections.Generic;

public enum Station { Machine, Cooler, Fish, Counter, Compost }
public enum Cargo { Empty, Ice, Order, Fresh, Spoiled }

public sealed class MarketDay
{
    public const float Duration = 90, FreezeTime = 3;
    public const int Goal = 6, Capacity = 4;
    public float Remaining { get; private set; } = Duration;
    public readonly List<FishTicket> Passengers;
    public readonly bool Practice;
    public MarketDay(bool practice=false){Practice=practice;Passengers=HarborSchedule.Manifest(practice);}
    public const int Price=2;
    public bool Eco {get;set;}
    public int Batches {get;private set;}
    public int EnergySaved => 2*Batches-Solar-Grid;
    public int MoneySaved => (2*Batches-Grid)*Price;
    public int HandlingBonus {get;private set;}
    public static int BonusFor(FishKind fish) => fish==FishKind.Sardinha?10:fish==FishKind.Tainha?25:45;
    public static string LevelFor(FishKind fish) => fish==FishKind.Sardinha?"Fácil":fish==FishKind.Tainha?"Média":"Difícil";
    public int SpoiledCount {get;private set;}
    public float FreshTime {get;private set;}
    public int FreshLimit(FishKind fish) => (fish==FishKind.Sardinha?14:fish==FishKind.Tainha?10:6)*(Practice?2:1);
    public readonly List<EnergyBatch> History=new List<EnergyBatch>();
    public readonly struct EnergyBatch
    {
        public readonly bool Eco;
        public readonly int Time, Solar, Grid;
        public EnergyBatch(bool eco, int time, int solar, int grid){Eco=eco;Time=time;Solar=solar;Grid=grid;}
    }
    public static int Units(bool eco) => eco?1:2;
    public static int Seconds(bool eco) => eco?6:3;
    public static int LocalFor(bool eco,int panel) => Math.Min(Units(eco),panel);
    readonly List<FishTicket> queue = new List<FishTicket>();
    int nextArrival;
    public IReadOnlyList<FishTicket> Queue => queue;
    public FishTicket Head => queue.Count>0 ? queue[0] : null;
    public float Elapsed => Duration-Remaining;
    public float Ticket => Head==null?0:Math.Max(0,Head.Deadline-Elapsed);
    public FishKind Packed { get; private set; }
    public int Wrong { get; private set; }
    public int Stage => 3-Panel;
    public float Freezing { get; private set; }
    public int Stock { get; private set; }
    public int Served { get; private set; }
    public int Missed { get; private set; }
    public int Solar { get; private set; }
    public int Grid { get; private set; }
    public int Score { get; private set; }
    public int Combo { get; private set; }
    public Cargo Hands { get; private set; }
    public bool Closed => Remaining <= 0;
    public int Panel => Remaining > 60 ? 2 : Remaining > 30 ? 1 : 0;
    public int Stars => Served>=9 && Solar>=Grid ? 3 : Served>=Goal ? 2 : Served>=3 ? 1 : 0;
    
    public void Tick(float dt)
    {
        if (Closed || dt <= 0) return;
        dt = Math.Min(dt, Remaining);
        Remaining = Math.Max(0, Remaining - dt);
        if (Hands==Cargo.Fresh){
            FreshTime=Math.Max(0,FreshTime-dt);
            if(FreshTime==0){Hands=Cargo.Spoiled;SpoiledCount++;Combo=0;}
        }
        if (Freezing > 0)
        {
            Freezing = Math.Max(0, Freezing - dt);
            if (Freezing == 0) Stock += 2;
        }
        while (nextArrival < Passengers.Count && Passengers[nextArrival].ReadyAt <= Elapsed)
            queue.Add(Passengers[nextArrival++]);
        for(int i=queue.Count-1;i>=0;i--){
            var order=queue[i];
            if(order.Deadline>Elapsed)continue;
            order.LeftAt=order.Deadline;queue.RemoveAt(i);Missed++;Combo=0;
        }
    }

    public string Pack(FishKind fish)
    {
        if(Closed)return "Expediente encerrado.";
        if(Hands==Cargo.Spoiled)return "Descarte o peixe estragado na composteira.";
        if(Hands==Cargo.Fresh)return "Refrigere o peixe que já está na sua mão.";
        if(Hands==Cargo.Empty){
            Packed=fish;Hands=Cargo.Fresh;FreshTime=FreshLimit(fish);
            return fish+" sem gelo. Leve à térmica antes que estrague!";
        }
        if(fish!=Packed)HandlingBonus=0;
        Packed=fish;Hands=Cargo.Order;
        return fish+" na caixa! Leve ao balcão.";
    }

    public string Use(Station where)
    {
        if (Closed) return "Expediente encerrado.";
        switch (where)
        {
            case Station.Machine:
                if (Freezing > 0) return "Lote em produção.";
                if (Stock + 2 > Capacity) return "Retire gelo da térmica para liberar espaço.";
                int local = LocalFor(Eco,Panel), imported=Units(Eco)-local;
                Solar += local; Grid += imported; Batches++;
                History.Add(new EnergyBatch(Eco,(int)Elapsed,local,imported));
                Freezing = Seconds(Eco);
                return $"Lote iniciado: {local} do painel, {imported} da rede.";
            case Station.Cooler:
                if(Hands!=Cargo.Empty && Hands!=Cargo.Fresh)return Hands==Cargo.Spoiled?"Peixe estragado. Leve à composteira.":"Suas mãos estão ocupadas.";
                if (Stock == 0) return Freezing > 0 ? "O gelo ainda está congelando." : "Ligue a máquina para produzir gelo.";
                Stock--;
                if(Hands==Cargo.Fresh){Hands=Cargo.Order;FreshTime=0;HandlingBonus=BonusFor(Packed);return Packed+" no gelo! Bônus na entrega: +"+HandlingBonus+"."; }
                Hands = Cargo.Ice; return "Gelo na mão! Leve à peixaria.";
            case Station.Fish:
                return Hands==Cargo.Spoiled?"Leve o peixe ao descarte.":Hands==Cargo.Fresh?"Leve o peixe à térmica com gelo.":"Escolha a espécie na peixaria.";
            case Station.Compost:
                if(Hands!=Cargo.Spoiled)return "Aqui só entram peixes estragados.";
                Hands=Cargo.Empty;return "Peixe descartado. Você pode preparar outro pedido.";
            default:
                if(Hands==Cargo.Fresh)return "Resfrie o peixe com um bloco na térmica antes de servir.";
                if(Hands==Cargo.Spoiled)return "Este peixe estragou. Use a composteira.";
                if (Hands != Cargo.Order) return "Traga uma caixa de pescado com gelo.";
                if(Head==null)return "Aguarde o desembarque.";
                if(Packed!=Head.Fish){Wrong++; return Head.Name+" pediu "+Head.Fish+". Troque o peixe na peixaria."; }
                int points = 100 + (int)Math.Ceiling(Ticket) + 10 * Math.Min(Combo, 5) + HandlingBonus;
                HandlingBonus=0;
                Served++; Combo++; Score += points; Head.LeftAt=Elapsed;queue.RemoveAt(0);Hands=Cargo.Empty;
                return $"Entrega feita! +{points} pontos";
        }
    }
}
