using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Game.Core;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace Game.Presentation
{
    // Transient ribbons, mist and sparks share one camera-facing mesh and one draw call.
    internal sealed class ActionFX
    {
        readonly List<Vector3> verts=new List<Vector3>(1400);
        readonly List<Color> colors=new List<Color>(1400);
        readonly List<Vector2> uv=new List<Vector2>(1400);
        readonly List<int> tris=new List<int>(2100);
        readonly Mesh mesh = new Mesh {name="Action FX"};
        readonly Transform eye;
        readonly GameObject display = new GameObject("Action FX");
        static readonly Color flame=new Color(1,.24f,.012f);
        static readonly Color core=new Color(1,.94f,.51f);
        static readonly Color smoke=new Color(.065f,.06f,.059f);
        static readonly Color foam=new Color(.54f,.96f,1);
        static readonly Color dust=new Color(.59f,.4f,.21f);
        bool economy;

        public ActionFX(Camera cam)
        {
            eye=cam.transform;
            mesh.MarkDynamic();
            display.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=display.AddComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.sharedMaterial=new Material(Resources.Load<Shader>("Plume"));
            Hide();
        }
        public void Hide()=>display.SetActive(false);
        public void StartFrame(int quality)
        {
            economy=quality==0;
            verts.Clear(); colors.Clear(); uv.Clear(); tris.Clear();
        }
        public void Show()
        {
            if(verts.Count==0) {Hide(); return;}
            mesh.Clear();
            mesh.SetVertices(verts);
            mesh.SetColors(colors);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(tris,0);
            display.SetActive(true);
        }
        void Quad(Vector3 p,Vector3 a,Vector3 b,Color c,float alpha)
        {
            if(alpha<=0) return;
            int n=verts.Count;
            c.a=Clamp01(alpha);
            verts.Add(p-a-b); verts.Add(p+a-b); verts.Add(p+a+b); verts.Add(p-a+b);
            uv.Add(new Vector2(-1,-1)); uv.Add(new Vector2(1,-1));
            uv.Add(new Vector2(1,1)); uv.Add(new Vector2(-1,1));
            for(int i=0;i<4;i++) colors.Add(c);
            tris.Add(n);tris.Add(n+1);tris.Add(n+2);
            tris.Add(n);tris.Add(n+2);tris.Add(n+3);
        }
        void Puff(Vector3 p,float r,Color c,float alpha)=>Quad(p,eye.right*r,eye.up*r,c,alpha);
        void Ray(Vector3 p,Vector3 d,float w,Color c,float alpha)
            =>Quad(p,d,Cross(eye.forward,d).normalized*w,c,alpha);
        static Vector3 Scatter(int i)=>new Vector3(Sin(i*8.47f),0,Cos(i*8.47f));

        // Render ambient exhaust in one shared mesh. Distances are relative to the token.
        public void Vapor(Transform socket, Vector3 aft, Kind kind, float size, float t, bool studio)
        {
            var origin = socket.position;
            if (kind == Kind.Plane)
            {
                float pulse = .94f+.053f*Sin(40*t)+.06f*Sin(17*t);
                var axis = aft*size*pulse;
                Puff(origin,.068f*size,new Color(.35f,.79f,1f),.85f);
                for (int j=0; j<3; j++)
                {
                    float length=.19f-.043f*j;
                    Ray(origin+axis*length,axis*length,size*(.064f-.015f*j),
                        j==0 ? new Color(.12f,.35f,1) : j==1 ? new Color(.05f,.79f,1) : new Color(.9f,1,1), .63f);
                }
                for (int j=0; j<6; j++)
                {
                    float u=Repeat(t*2+j/6f,1);
                    Puff(origin+axis*(.09f+u*.43f),size*(.028f+u*.025f),
                        new Color(.48f,.77f,.95f),.33f*(1-u));
                }
                return;
            }
            bool ship = kind == Kind.Navy;
            int count = studio ? 21 : economy ? 4 : 8;
            float strength = studio ? 1 : .55f;
            for (int j=0; j<count; j++)
            {
                float u=Repeat(t*(ship ? .52f : .78f)+j/(float)count,1);
                float curl=Sin(4*t+11*u+j*1.23f);
                float swirl=Cos(5*t-9*u+j*.49f);
                float puff = .73f+.26f*Sin((t-u/(ship ? .52f : .78f))*7);
                var offset=up*((ship ? .43f : .25f)*u+.031f*u*swirl)
                    +aft*((ship ? .26f : .21f)*u+.034f*u*curl)
                    +right*(u*.046f*curl);
                var color = Color.Lerp(new Color(.19f,.22f,.23f), new Color(.74f,.78f,.79f), Sqrt(u));
                Puff(origin+size*offset, size*(.019f+u*(ship ? .12f : .085f))*(1+.22f*swirl),
                    color,strength*puff*(1-u)*(studio ? .36f : .52f));
            }
        }

        public void Launch(Vector3 start,Vector3 end,Kind type,float t)
        {
            if(t<0 || t>1.46f) return;
            bool salvo=type==Kind.Guard;
            bool jet=type==Kind.Plane;
            var cross=Cross(up,end-start).normalized;
            int count=salvo?4:jet?2:1;
            for(int j=0;j<count;j++)
            {
                float f=(t-.42f*j/Max(1,count-1))/(count==1?1:.58f);
                if(f<0 || f>1.93f) continue;
                Vector3 Point(float a)
                {
                    float arch=Sin(a*PI);
                    return Lerp(start,end,a)+up*arch*(salvo?.26f:.44f)
                       +cross*(j%2==0?1:-1)*(.12f*(1-a)+arch*.17f);
                }
                var head=Point(f);
                Color light=salvo?foam:core;
                int steps=economy?12:29;
                for(int i=1;i<=steps;i++)
                {
                    float k=i/(float)steps;
                    if(f<k*.78f || f-k*.78f>1) continue;
                    var p=Point(f-k*.78f)+Scatter(i)*k*.065f+up*k*.11f;
                    Puff(p,(.062f+.13f*k)*(salvo?.48f:1),Color.Lerp(light,Color.gray,k*3),.65f*(1-k));
                }
                if(f>1) continue;
                var dir=(head-Point(f-.06f)).normalized;
                Ray(head-dir*.106f,dir*.21f,.063f,salvo?foam:flame,1);
                Ray(head,dir*.108f,.034f,Color.white,1);
                Puff(head,.127f,light,.53f);
                Puff(head,.055f,Color.white,1);
                Puff(Point(0),.17f,core,1-4*f);
            }
        }
        public void Impact(Vector3 origin,float t,bool blast,bool human,bool water)
        {
            if(t<0 || t>1) return;
            var p=origin+up*(human?.36f:blast?.35f:.24f);
            if(blast)
            {
                for(int i=0;i<(economy?9:23);i++)
                {
                    var d=Scatter(i);
                    var v=p+d*(.083f+t*.81f)+up*t*(.85f+i%7*.223f)+right*t*t*.45f;
                    Puff(v,.131f+.41f*t,Color.Lerp(smoke,Color.gray,t*.72f),.83f*(1-t));
                    float age=Clamp01(t*1.84f-.052f*(i%7));
                    if(age<=0) continue;
                    var f=p+d*(.061f+.41f*age)+up*(.047f*(i%5)+age*.55f);
                    Puff(f,.125f+.18f*Sin(PI*age),Color.Lerp(core,flame,age*2.37f),1-age);
                    Puff(f,.058f+.05f*Sin(PI*age),core,1-2.1f*age);
                }
                Puff(p,.365f,flame,1-2*t);
                Puff(p,.283f,core,1-3.4f*t);
                Puff(p,.156f,Color.white,1-4.6f*t);
            }
            for(int i=0;i<(economy?13:37);i++)
            {
                var d=Scatter(i);
                float radius=blast?1.06f:.48f;
                float a=Clamp01(t*(1.11f+.09f*(i%6)));
                var s=d*(.38f+.11f*(i%8))*radius;
                var v=p+s*a+up*(a*(1.45f+.57f*(i%6))*(blast?1:.29f)-a*a*(blast?4.8f:1.44f));
                if(v.y>origin.y && !human)
                    Ray(v,(s+up*(1-3*a))*.111f,.013f,i%2==1?core:flame,1-a);
                var ring=origin+d*radius*(.23f+.81f*a)+up*.065f;
                Puff(ring,.036f+.079f*a,water?foam:dust,(human?.26f:.61f)*(1-a));
            }
            if(!human&&!blast) Puff(p,.246f,core,1-5*t);
        }
        public void Wake(Vector3 p,Vector3 dir,Kind k,float t)
        {
            bool boat=k==Kind.Navy;
            float mix=Sin(t*PI);
            for(int j=0;j<14;j++)
            {
                float a=j/14f;
                var v=p-dir*(a*.7f)+Cross(dir,up)*(j%2==0?1:-1)*(.11f+.27f*a);
                v+=up*(.045f+a*.09f*Sin(j+9*t));
                Puff(v,.056f+a*.1f,boat?foam:dust,mix*(1-a)*.65f);
            }
        }
    }
}