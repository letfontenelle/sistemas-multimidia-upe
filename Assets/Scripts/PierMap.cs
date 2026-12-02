using System.Collections.Generic;
using UnityEngine;

// X and Z footprints are shared by the scene baker and the walker.
public static class PierMap
{
    public static readonly Vector3 Spawn = new Vector3(-1.65f, 0, -.55f);
    public static readonly Vector3[] Stations = {
        new Vector3(-7.05f,0,2.35f), new Vector3(.65f,0,5.82f),
        new Vector3(6.95f,0,1.35f), new Vector3(0,0,-3.02f), new Vector3(6.85f,0,-2.45f)
    };
    public static readonly Vector3[] Stops = {
        new Vector3(-5.59f,0,2.35f), new Vector3(.65f,0,4.57f),
        new Vector3(5.48f,0,1.35f), new Vector3(0,0,-1.82f), new Vector3(5.58f,0,-2.45f)
    };
    public static readonly Rect[] Cargo = {
        Footprint(-3.65f,2.80f,2.12f,1.58f), Footprint(.32f,1.48f,2.75f,.84f),
        Footprint(3.55f,-.42f,1.12f,2.13f), Footprint(-4.32f,-1.08f,1.60f,1.08f)
    };
    static readonly Rect deck = Rect.MinMaxRect(-8.06f,-2.82f,8.06f,6.48f);
    static readonly List<Rect> solids = MakeSolids();
    static readonly List<Vector3> corners = MakeCorners();
    public static Rect Footprint(float x,float z,float w,float d) => new Rect(x-w/2,z-d/2,w,d);

    static List<Rect> MakeSolids()
    {
        var items = new List<Rect>(Cargo);
        Vector2[] sizes = {new Vector2(1.9f,1.9f),new Vector2(2.94f,1.44f),
            new Vector2(1.9f,2.4f),new Vector2(3.25f,1.25f),new Vector2(1.4f,1.18f)};
        for(int i=0;i<Stations.Length;i++)
            items.Add(Footprint(Stations[i].x,Stations[i].z,sizes[i].x,sizes[i].y));
        items.Add(Footprint(-6.82f,5.90f,2.15f,1.65f));
        items.Add(Footprint(6.67f,5.87f,1.90f,1.04f));
        for(int i=0;i<items.Count;i++){
            var r=items[i];const float radius=.34f;
            items[i]=Rect.MinMaxRect(r.xMin-radius,r.yMin-radius,r.xMax+radius,r.yMax+radius);
        }
        return items;
    }
    static List<Vector3> MakeCorners()
    {
        var list=new List<Vector3>();
        foreach(var r in solids)
            foreach(var x in new[]{r.xMin-.045f,r.xMax+.045f})
                foreach(var z in new[]{r.yMin-.045f,r.yMax+.045f}){
                    var p=new Vector3(x,0,z);if(IsWalkable(p))list.Add(p);
                }
        return list;
    }
    public static bool IsWalkable(Vector3 p)
    {
        var point=new Vector2(p.x,p.z);
        if(!deck.Contains(point))return false;
        foreach(var r in solids)if(r.Contains(point))return false;
        return true;
    }
    static bool ClipAxis(float pos,float delta,float min,float max,ref float start,ref float end)
    {
        if(Mathf.Abs(delta)<.00001f)return pos>=min && pos<=max;
        float a=(min-pos)/delta, b=(max-pos)/delta;
        start=Mathf.Max(start,Mathf.Min(a,b));end=Mathf.Min(end,Mathf.Max(a,b));
        return start<=end;
    }
    public static bool Clear(Vector3 from,Vector3 to)
    {
        if(!IsWalkable(to))return false;
        var step=to-from;
        foreach(var r in solids){
            float start=0,end=1;
            if(ClipAxis(from.x,step.x,r.xMin,r.xMax,ref start,ref end) &&
               ClipAxis(from.z,step.z,r.yMin,r.yMax,ref start,ref end))return false;
        }
        return true;
    }
    public static Vector3 Slide(Vector3 from,Vector3 step)
    {
        if(Clear(from,from+step))return from+step;
        var across=from+new Vector3(step.x,0,0);
        if(Clear(from,across))from=across;
        var along=from+new Vector3(0,0,step.z);
        return Clear(from,along)?along:from;
    }

    // Dijkstra on visible corners. A click uses the same clearance as the keyboard.
    public static List<Vector3> Route(Vector3 from,Vector3 to)
    {
        var route=new List<Vector3>();
        if(Clear(from,to)){route.Add(to);return route;}
        var nodes=new List<Vector3>(corners){from,to};int n=nodes.Count, end=n-1, start=n-2;
        var cost=new float[n];var parent=new int[n];var used=new bool[n];
        for(int i=0;i<n;i++){cost[i]=float.PositiveInfinity;parent[i]=-1;}
        cost[start]=0;
        for(int pass=0;pass<n;pass++){
            int here=-1;
            for(int i=0;i<n;i++)if(!used[i] && !float.IsInfinity(cost[i]) && (here<0||cost[i]<cost[here]))here=i;
            if(here<0||here==end)break;
            used[here]=true;
            for(int i=0;i<n;i++){
                if(used[i])continue;
                float score=cost[here]+Vector3.Distance(nodes[here],nodes[i]);
                if(score>=cost[i] || !Clear(nodes[here],nodes[i]))continue;
                parent[i]=here;cost[i]=score;
            }
        }
        if(parent[end]<0)return route;
        for(int i=end;i!=start;i=parent[i])route.Add(nodes[i]);
        route.Reverse();return route;
    }
}
