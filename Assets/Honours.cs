using System.Collections;
using Game.Core;
using Game.Rules;
using UnityEngine;
using static Game.Presentation.Field;
using static UnityEngine.Mathf;

namespace Game.Presentation
{
    public partial class Commander
    {
        // All factions keep the original rig and textures. The engraved standard
        // and tiered plinth are reusable parts, removed when seeking backwards.
        void Decorate(GameObject piece, Kind kind, float size, bool hero, bool checking)
        {
            var existing = piece.transform.Find("Honour");
            if (existing)
            {
                existing.gameObject.SetActive(hero);
                existing.localScale = Vector3.one * size * (checking ? 1.045f : 1);
                return;
            }
            if (!hero) return;
            var parent = new GameObject("Honour").transform;
            parent.SetParent(piece.transform, false);
            parent.localScale = Vector3.one * size;
            float h = Person(kind) ? 1.14f : kind == Kind.Navy ? .79f : .93f;
            const string gold = "ffc958";
            field.Part(parent,PrimitiveType.Cylinder,new Vector3(0,.029f,0),new Vector3(.92f,.011f,.92f),gold);
            field.Part(parent,PrimitiveType.Cylinder,new Vector3(0,.042f,0),new Vector3(.84f,.005f,.84f),"74251d");
            var pole = new Vector3(-.32f,0,-.214f);
            field.Part(parent,PrimitiveType.Cylinder,pole+Vector3.up*.5f*h,new Vector3(.026f,h*.5f,.026f),gold);
            field.Part(parent,PrimitiveType.Sphere,pole+Vector3.up*(h+.166f),Vector3.one*.047f,gold);
            foreach(int q in new[]{-1,1})
            {
                var silk=field.Part(parent,PrimitiveType.Cube,pole+new Vector3(.052f*q,h-.19f,0),new Vector3(.082f,.248f,.014f),"c23325");
                silk.transform.localRotation=Quaternion.Euler(0,0,q*12);
                field.Part(parent,PrimitiveType.Cube,pole+new Vector3(.069f*q,h-.276f,0),new Vector3(.083f,.025f,.017f),gold).transform.localRotation=silk.transform.localRotation;
            }
            for(int j=0;j<2;j++)
            {
                var medal=Instantiate(Resources.Load<GameObject>("Honours"),parent,false);
                medal.transform.localPosition=pole+Vector3.up*h+Vector3.forward*(j==0?.013f:-.013f);
                medal.transform.localScale=Vector3.one*.315f;
                medal.transform.localRotation=Quaternion.Euler(0,j*180,0);
                foreach(var part in medal.GetComponentsInChildren<Renderer>())
                    part.sharedMaterial=field.Paint(part.name.Contains("Enamel")?"ad1b23":"ffed81");
            }
        }
        // Ground markers stay off the airframe. Keep the gondola and its passengers.
        static void FlightTrim(GameObject g,bool landed)
        {
            for(int i=1;i<g.transform.childCount;i++)
            {
                var part=g.transform.GetChild(i);
                if(part.name=="Cylinder" || part.name=="Honour")
                    part.gameObject.SetActive(landed);
            }
        }
        IEnumerator Downed(State before,Move m,Vector3 start)
        {
            int token=epoch;
            var g=views[m.id];
            FlightTrim(g,false);
            int p=BoardRules.FallCell(before,m);
            if(p<0) p=m.to;
            var end=Pos(p);
            int defender=BoardRules.Circle(before,p,before.side);
            bool known=defender>0 && !Hidden(before,before.units[defender]);
            var source=known ? Pos(before.units[defender].pos) : end;
            var weapon=known ? before.units[defender].k : Kind.Missile;
            var dir=(end-start).normalized;
            // Avoid intersecting a surviving token at the impact point.
            if(before.board[p]!=0) end-=dir*.42f;
            var face=Quaternion.LookRotation(dir);
            float t=0;
            bool fired=false, hit=false, landed=false;
            Sound(Kind.Plane,1);
            Level(m.id,0);
            while(t<1 && !skip)
            {
                if(token!=epoch) yield break;
                if(pause){ yield return null; continue; }
                t=Min(1,t+Time.deltaTime*options.speed/2.62f);
                var fall=Ease(t,.41f,.79f);
                var pos=Vector3.Lerp(start,end,Ease(t,0,.8f))
                    + Vector3.up*(1.18f*Ease(t,0,.31f)*(1-fall*fall))
                    + Vector3.Cross(Vector3.up,dir)*(.26f*Sin(PI*fall));
                g.transform.SetPositionAndRotation(pos,face*Quaternion.Euler(76*fall,0,-22*Sin(PI*t)-286*fall));
                float w=options.cinema ? Ease(t,0,.35f)*(1-Ease(t,.79f,1)) : 0;
                field.Aim(Vector3.Lerp(field.focus,pos,w),field.yaw+17*w,Lerp(field.pitch,27,w),Lerp(field.distance,3.65f,w));
                effects.StartFrame(options.quality);
                effects.Wake(pos,dir,Kind.Plane,t);
                if(known && t>=.14f && !fired){ fired=true; Sound(weapon,2); }
                if(known && t<.43f) effects.Launch(source+Vector3.up*.35f,pos,weapon,(t-.14f)/.29f);
                if(t>=.43f)
                {
                    if(!hit){ hit=true; Sound(Kind.Plane,3); }
                    effects.Trail(pos,dir,t);
                }
                if(t>=.78f)
                {
                    if(!landed){ landed=true; Sound(Kind.Plane,4); g.SetActive(false); }
                    float age=(t-.78f)/.22f;
                    effects.Impact(end,age,true,false,Stats.Water(p));
                    effects.Debris(end,Kind.Plane,age);
                }
                if(options.fx) effects.Show(); else effects.Hide();
                yield return null;
            }
            effects.Hide();
        }
    }
}
