using System;

// All quantities are educational units. One block protects one arriving crate.
public sealed class MarketDay
{
    public static readonly int[] Hours = { 8, 12, 16 };
    public static readonly int[] Sun = { 4, 1, 0 };
    public static readonly int[] Deliveries = { 0, 4, 2 };
    public const int Capacity = 5, Budget = 4, GridPrice = 2;
    public int Turn { get; private set; }
    public int Ice { get; private set; }
    public int Preserved { get; private set; }
    public int SolarUsed { get; private set; }
    public int GridUsed { get; private set; }
    public int Cost => GridUsed * GridPrice;
    public bool Closed => Turn == Hours.Length;
    public int Space => Capacity - Ice;
    public bool Won => Closed && Preserved == 6 && Cost <= Budget;
    public int SolarPercent => SolarUsed + GridUsed == 0 ? 0 :
        (int)Math.Round(100.0 * SolarUsed / (SolarUsed + GridUsed));
    public int[] Production { get; } = new int[Hours.Length];

    public void Produce(int blocks)
    {
        if (Closed) throw new InvalidOperationException("Feira encerrada.");
        if (blocks < 0 || blocks > Space) throw new ArgumentOutOfRangeException(nameof(blocks));
        int solar = Math.Min(blocks, Sun[Turn]);
        SolarUsed += solar;
        GridUsed += blocks - solar;
        Production[Turn] = blocks;
        Ice += blocks;
        int served = Math.Min(Ice, Deliveries[Turn]);
        Ice -= served;
        Preserved += served;
        Turn++;
    }
}
