using System.Collections.Generic;

public enum FishKind { Sardinha, Tainha, Robalo }

public sealed class FishTicket
{
    public readonly int Id, Seat, Trip, Patience;
    public readonly string Name;
    public readonly FishKind Fish;
    public readonly float SailAt, LandAt, ReadyAt, Deadline;
    public float LeftAt { get; internal set; } = -1;
    public FishTicket(int id, int seat, int trip, int launch, int patience, string name, FishKind fish)
    {
        Id=id; Seat=seat; Trip=trip; SailAt=launch; Name=name; Fish=fish; Patience=patience;
        LandAt=launch+3f+.55f*seat; ReadyAt=LandAt+2.8f; Deadline=ReadyAt+patience;
    }
}

public static class HarborSchedule
{
    public static readonly int[] Sailings={0,16,30,41,52,62,70,78};
    static readonly string[] Names={"Bia","Davi","Lia","Rui","Nina","Caio","Luzia","Ivo","Rosa","Gil","Ana","Téo"};
    public static List<FishTicket> Manifest(bool practice=false)
    {
        var tickets=new List<FishTicket>();
        for(int trip=0;trip<Sailings.Length;trip++)
        {
            int launch=Sailings[trip], stage=launch<30?0:launch<60?1:2;
            int people=stage==2?3:2;
            for(int seat=0;seat<people;seat++){
                int id=tickets.Count;
                var fish=(FishKind)(stage==0?id%2:(id+1)%3);
                tickets.Add(new FishTicket(id,seat,trip,launch,(stage==0?28:stage==1?23:18)*(practice?2:1),Names[id%Names.Length],fish));
            }
        }
        return tickets;
    }
}
