using System;

public enum Station { Machine, Cooler, Fish, Counter }
public enum Cargo { Empty, Ice, Order }

public sealed class MarketDay
{
    public const float Duration = 90, Patience = 23, FreezeTime = 3;
    public const int Goal = 6, Capacity = 4;
    public float Remaining { get; private set; } = Duration;
    public float Ticket { get; private set; } = Patience;
    public float Freezing { get; private set; }
    public int Stock { get; private set; }
    public int Served { get; private set; }
    public int Missed { get; private set; }
    public int Solar { get; private set; }
    public int Grid { get; private set; }
    public int Score { get; private set; }
    public int Combo { get; private set; }
    public Cargo Hands { get; private set; }
    public bool Closed => Remaining <= 0 || Served == Goal;
    public int Panel => Remaining > 60 ? 2 : Remaining > 30 ? 1 : 0;
    public int Stars => Served < Goal ? (Served >= 3 ? 1 : 0) : (Grid <= 1 && Missed == 0 ? 3 : 2);
    public string Customer => new[] {"Bia","Davi","Lia","Rui","Nina","Caio"}[(Served + Missed) % 6];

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
        Ticket -= dt;
        while (Ticket <= 0 && Remaining > 0) { Ticket += Patience; Missed++; Combo=0; }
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
                if (Hands != Cargo.Ice) return "Traga um bloco da térmica.";
                Hands = Cargo.Order; return "Pescado embalado! Entregue no balcão.";
            default:
                if (Hands != Cargo.Order) return "Traga uma caixa de pescado com gelo.";
                int points = 100 + (int)Math.Ceiling(Ticket) + 10 * Math.Min(Combo, 5);
                Served++; Combo++; Score += points; Ticket = Patience; Hands=Cargo.Empty;
                return $"Entrega feita! +{points} pontos";
        }
    }
}
