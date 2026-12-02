using System.Collections.Generic;
using UnityEngine;

// Residents use their own clock and stops. Only ferry passengers enter the order queue.
public sealed class MarketLife : MonoBehaviour
{
    public Transform[] residents;
    public Transform player;
    public int Count => residents.Length;
    readonly List<Walker> walkers=new List<Walker>();
    Transform[] leftFeet, rightFeet, arms;
    float time;

    public readonly struct Role
    {
        public readonly string Name;
        public readonly Vector3 Home, Other;
        public readonly bool Walking;
        public readonly float Facing;
        public Role(string name,float x,float z,float angle){
            Name=name;Home=new Vector3(x,0,z);Other=Home;Facing=angle;Walking=false;
        }
        public Role(string name,float x,float z,float toX,float toZ){
            Name=name;Home=new Vector3(x,0,z);Other=new Vector3(toX,0,toZ);Facing=0;Walking=true;
        }
    }
    public static readonly Role[] Roles={
        new Role("Feirante dos limões",-6.70f,4.64f,165),
        new Role("Vendedor de cestos",6.65f,4.76f,162),
        new Role("Remendeira de redes",.86f,2.48f,6),
        new Role("Peixeiro",7.98f,1.50f,82),
        new Role("Vizinha com sacola",-4.81f,.30f,-85),
        new Role("Vizinho de boné",-3.79f,.35f,82),
        new Role("Compradora da feira",3.19f,2.65f,-76),
        new Role("Criança na feira",4.07f,2.60f,67),
        new Role("Marinheiro no passeio",3.72f,-4.58f,-104),
        new Role("Pescadora com cesta",4.63f,-4.55f,96),
        new Role("Carregador de engradados",-6.53f,-1.55f,-2.16f,4.68f),
        new Role("Compradora de frutas",-2.14f,5.16f,-5.78f,.55f),
        new Role("Entregadora de cestos",5.17f,4.49f,2.03f,-1.73f),
        new Role("Frequentador do cais",1.62f,-.75f,5.57f,3.84f),
        new Role("Ajudante da peixaria",4.45f,-2.35f,7.65f,3.28f),
    };
    sealed class Walker
    {
        public int person, next;
        public List<Vector3> route;
        public bool returning;
        public float waiting, speed;
    }
    public void ResetMarket()
    {
        time=0;walkers.Clear();
        leftFeet=new Transform[Count];rightFeet=new Transform[Count];arms=new Transform[Count];
        for(int i=0;i<Count;i++){
            var t=residents[i];var role=Roles[i];
            leftFeet[i]=t.Find("Passo E");rightFeet[i]=t.Find("Passo D");arms[i]=t.Find("Manga");
            t.position=role.Home;t.rotation=Quaternion.Euler(0,role.Facing,0);
            if(role.Walking){
                walkers.Add(new Walker{person=i,route=PierMap.Route(role.Home,role.Other),
                    speed=.67f+(i%3)*.14f,waiting=(i%4)*.58f});
            }
        }
    }
    public void AnimateMarket(float dt)
    {
        time+=dt;
        for(int i=0;i<Count;i++){
            var t=residents[i];
            if(Roles[i].Walking)continue;
            float beat=time*1.45f+i*1.93f;
            float gesture=Mathf.Max(0,Mathf.Sin(beat*.67f));
            t.rotation=Quaternion.Euler(0,Roles[i].Facing+Mathf.Sin(beat*.58f)*9,0);
            arms[i].localRotation=Quaternion.Euler(gesture*24,0,gesture*14);
            t.position=Roles[i].Home+Vector3.up*(.014f*Mathf.Sin(beat));
        }
        foreach(var w in walkers){
            var t=residents[w.person];var role=Roles[w.person];
            bool moving=false;
            if(w.waiting>0)w.waiting-=dt;
            else if(w.next>=w.route.Count){
                w.returning=!w.returning;w.route=PierMap.Route(t.position,w.returning?role.Home:role.Other);
                w.next=0;w.waiting=1.6f+(w.person%3)*.5f;
            }else{
                var point=w.route[w.next];
                var next=Vector3.MoveTowards(t.position,point,w.speed*dt);
                float distance=(next-player.position).sqrMagnitude;
                if(distance>.65f || distance>=(t.position-player.position).sqrMagnitude){
                    var delta=next-t.position;t.position=next;
                    if(delta.sqrMagnitude>.000001f)t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.LookRotation(-delta),dt*250);
                    moving=delta.sqrMagnitude>.000001f;
                    if(next==point)w.next++;
                }
            }
            float cycle=moving?Mathf.Sin(time*8+w.person):0;
            leftFeet[w.person].localPosition=new Vector3(-.185f,.15f+.09f*Mathf.Max(0,cycle),-.035f);
            rightFeet[w.person].localPosition=new Vector3(.185f,.15f+.09f*Mathf.Max(0,-cycle),-.035f);
        }
    }
}
