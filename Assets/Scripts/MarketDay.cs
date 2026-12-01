using System;
using System.Collections.Generic;

public enum Station { Machine, Cooler, Fish, Counter }
public enum Cargo { Empty, Ice, Order }

public sealed class MarketDay
{
    public const float Duration = 90, FreezeTime = 3;
    public const int Goal = 6, Capacity = 4;
    public float Remaining { get; private set; } = Duration;
    public readonly List<FishTicket> Passengers = HarborSchedule.Manifest();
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
        if(Closed || Hands==Cargo.Empty)return "Traga um bloco de gelo.";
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
                int local = Panel;
                Solar += local; Grid += 2-local;
                Freezing = FreezeTime;
                return $"Lote iniciado: {local} do painel, {2-local} da rede.";
            case Station.Cooler:
                if (Hands != Cargo.Empty) return "Suas mãos estão ocupadas.";
                if (Stock == 0) return Freezing > 0 ? "O gelo ainda está congelando." : "Ligue a máquina para produzir gelo.";
                Stock--; Hands = Cargo.Ice; return "Gelo na mão! Leve à peixaria.";
            case Station.Fish:
                return "Escolha a espécie na peixaria.";
            default:
                if (Hands != Cargo.Order) return "Traga uma caixa de pescado com gelo.";
                if(Head==null)return "Aguarde o desembarque.";
                if(Packed!=Head.Fish){Wrong++; return Head.Name+" pediu "+Head.Fish+". Troque o peixe na peixaria."; }
                int points = 100 + (int)Math.Ceiling(Ticket) + 10 * Math.Min(Combo, 5);
                Served++; Combo++; Score += points; Head.LeftAt=Elapsed;queue.RemoveAt(0);Hands=Cargo.Empty;
                return $"Entrega feita! +{points} pontos";
        }
    }
}
