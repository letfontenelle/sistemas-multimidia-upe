using UnityEngine;

// The manifest drives both visible passengers and order deadlines.
public sealed class HarborCrowd : MonoBehaviour
{
    public Transform ferry, guest;
    Transform[] people;
    Vector3[] exits;
    bool[] leaving;
    static readonly Vector3 Moor=new Vector3(-4.75f,-.75f,-5.83f), Offshore=new Vector3(-10.4f,-.75f,-4.65f);
    static readonly Color[] Shirts={new Color32(226,95,69,255),new Color32(76,159,171,255),new Color32(210,153,58,255),new Color32(143,103,163,255),new Color32(100,157,98,255)};
    public Vector3 HeadPosition(MarketDay day)=>day.Head==null?Vector3.zero:people[day.Head.Id].position+Vector3.up*1.82f;
    public void ResetCrowd(MarketDay day)
    {
        guest.gameObject.SetActive(false);
        if(people!=null)foreach(var p in people)Destroy(p.gameObject);
        people=new Transform[day.Passengers.Count];exits=new Vector3[people.Length];leaving=new bool[people.Length];
        foreach(var order in day.Passengers)
        {
            var p=Instantiate(guest,transform);p.name=order.Name+" • "+order.Fish;people[order.Id]=p;
            var tint=new MaterialPropertyBlock();tint.SetColor("_Color",Shirts[order.Id%Shirts.Length]);
            foreach(Transform part in p)if(part.name=="Manga"||part.name=="Corpo")part.GetComponent<Renderer>().SetPropertyBlock(tint);
            p.localScale=Vector3.one*(.80f+(order.Id%3)*.055f);
        }
        Draw(day,0);
    }
    static Vector3 Slot(int index)
    {
        // The waiting line follows the front promenade and curves back at the mooring.
        if(index<5)return new Vector3(.3f-index*.85f,0,-4.10f);
        return new Vector3(-3.1f+(index-5)*.85f,0,-4.98f);
    }
    public void Draw(MarketDay d,float dt)
    {
        float time=d.Elapsed;int trip=0;
        while(trip+1<HarborSchedule.Sailings.Length && time>=HarborSchedule.Sailings[trip+1])trip++;
        float age=time-HarborSchedule.Sailings[trip];
        float along=age<3?Mathf.SmoothStep(0,1,age/3):1-Mathf.SmoothStep(0,1,(age-5.7f)/2.2f);
        ferry.position=Vector3.Lerp(Offshore,Moor,along)+Vector3.up*(.048f*Mathf.Sin(time*2.2f));
        ferry.rotation=Quaternion.Euler(0,92,1.5f*Mathf.Sin(time*2.3f));
        int waiting=0;
        foreach(var o in d.Passengers)
        {
            var p=people[o.Id];bool visible=time>=o.SailAt && (o.LeftAt<0||time<o.LeftAt+2.6f);
            if(p.gameObject.activeSelf!=visible)p.gameObject.SetActive(visible);
            if(!visible)continue;
            var seat=ferry.TransformPoint(new Vector3(0,.51f,(o.Seat-1)*.84f));
            if(time<o.LandAt){p.position=seat;p.rotation=Quaternion.Euler(0,18,0);continue;}
            Vector3 target=Slot(waiting);
            bool onFoot=time<o.ReadyAt;
            if(o.LeftAt>=0){
                if(!leaving[o.Id]){leaving[o.Id]=true;exits[o.Id]=p.position;}
                float t=Mathf.Clamp01((time-o.LeftAt)/2.6f);
                target=Vector3.Lerp(exits[o.Id],new Vector3(5.6f,0,-4.7f),t);
                p.localScale=Vector3.one*(.85f*(1-Mathf.SmoothStep(0,1,(t-.78f)/.22f)));
                onFoot=true;
            }else{
                waiting++;
                if(onFoot){
                    float t=Mathf.Clamp01((time-o.LandAt)/2.8f);
                    var ramp=new Vector3(-4.65f,0,-4.75f);
                    target=t<.32f?Vector3.Lerp(seat,ramp,t/.32f):Vector3.Lerp(ramp,target,(t-.32f)/.68f);
                }
            }
            var last=p.position;
            var next=onFoot?target:Vector3.MoveTowards(last,target,dt*4.8f);
            var delta=Vector3.ProjectOnPlane(next-last,Vector3.up);
            p.position=new Vector3(next.x,next.y+(onFoot?.043f*Mathf.Abs(Mathf.Sin(time*13+o.Id)):0),next.z);
            var orientation=delta.sqrMagnitude>.00001f?Quaternion.LookRotation(-delta):Quaternion.Euler(0,180,0);
            p.rotation=Quaternion.RotateTowards(p.rotation,orientation,dt*620);
        }
    }
}
