using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace Game.Presentation
{
    internal sealed partial class ActionFX
    {
        // Opaque facets use the centre of Plume, sharing the spark draw call.
        void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color tint)
        {
            int n=verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
            for(int i=0;i<4;i++) { uv.Add(Vector2.zero); colors.Add(tint); }
            tris.Add(n); tris.Add(n+1); tris.Add(n+2);
            tris.Add(n); tris.Add(n+2); tris.Add(n+3);
        }

        static readonly Color brass=new Color(1,.58f,.095f);
        static readonly Color casing=new Color(.24f,.32f,.19f);
        static readonly Color alloy=new Color(.83f,.89f,.91f);
        static readonly Color stripe=new Color(1,.2f,.035f);

        void Round(Vector3 p,Vector3 axis,float length,float radius,Color shell,Color tip,bool fins)
        {
            var x=Cross(Abs(axis.y)>.94f ? right : up,axis).normalized;
            var y=Cross(axis,x);
            var tail=p-axis*(length*.51f);
            var nose=p+axis*(length*.23f);
            var point=p+axis*(length*.54f);
            int sides=economy?6:8;
            Vector3 prev=x*radius;
            for(int i=1;i<=sides;i++)
            {
                float a=2*PI*i/sides;
                var next=(x*Cos(a)+y*Sin(a))*radius;
                float light=.68f+.32f*Sin(a-PI/sides);
                Color metal=new Color(shell.r*light,shell.g*light,shell.b*light);
                Panel(tail+prev,tail+next,nose+next,nose+prev,metal);
                Panel(nose+prev,nose+next,point,point,tip);
                if(fins && i%2==0)
                    Panel(tail,tail+next*2.2f,tail+next*1.95f+axis*length*.09f,tail+axis*length*.35f,metal);
                prev=next;
            }
            Puff(tail,radius*1.32f,tip,.9f);
        }

        public void Bomb(Vector3 start,Vector3 target,float f)
        {
            if(f<0 || f>1) return;
            Vector3 At(float t) => Lerp(start,target,t)+up*((start.y-target.y)*t*(1-t)*.89f);
            var p=At(f);
            var d=(p-At(Max(0,f-.025f))).normalized;
            if(d.sqrMagnitude<.01f) d=down;
            for(int j=1;j<=8;j++) {
                float t=f-j*.046f;
                if(t>=0) Puff(At(t),.047f+j*.003f,core,(9-j)*.062f);
            }
            Puff(p,.155f,brass,.38f);
            Round(p,d,.263f,.057f,casing,brass,true);
        }

        // Expanding pressure fronts perpendicular to the firing line.
        void Pulse(Vector3 source,Vector3 target,float time)
        {
            var d=(target-source).normalized;
            var x=Cross(Abs(d.y)>.95f?right:up,d).normalized;
            var y=Cross(d,x);
            int steps=economy?16:32;
            for(int j=0;j<3;j++)
            {
                float f=(time-j*.18f)/.83f;
                if(f<0 || f>=1) continue;
                float r=.082f+.38f*Sqrt(f);
                var center=Lerp(source,target,.04f+.91f*f);
                var tint=new Color(.21f+.55f*(1-f),.91f,1,.93f*(1-f*f));
                float width=.026f-.014f*f;
                var prev=x;
                for(int i=1;i<=steps;i++) {
                    float a=2*PI*i/steps;
                    var cur=x*Cos(a)+y*Sin(a);
                    Panel(center+prev*r,center+prev*(r+width),center+cur*(r+width),center+cur*r,tint);
                    prev=cur;
                }
                Puff(center,r,foam,.22f*(1-f));
            }
        }
    }
}
