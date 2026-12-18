using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Game.Core;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace Game.Presentation
{
    // Transient ribbons, mist and sparks share one camera-facing mesh and one draw call.
    internal sealed partial class ActionFX
    {
        readonly List<Vector3> verts=new List<Vector3>(1400);
        readonly List<Color> colors=new List<Color>(1400);
        readonly List<Vector4> uv=new List<Vector4>(2000);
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
        bool fine;
        Vector4 fireLight;
        static readonly int FlashId=Shader.PropertyToID("_ImpactLight");
        bool lit;
        static Texture2D noise;
        // Seamless octave field shared by all bursts, smoke banks and rain curtains.
        static Texture2D Noise()
        {
            if(noise) return noise;
            const int size=128;
            noise=new Texture2D(size,size,TextureFormat.RGBA32,true,true) {
                name="Monsoon turbulence",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear
            };
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++) {
                float u=x/(float)size,v=y/(float)size;
                float Layer(float f,float seed) {
                    float a=seed+u*f,b=seed+v*f;
                    float tx=u*u*(3-2*u),ty=v*v*(3-2*v);
                    return Lerp(Lerp(PerlinNoise(a,b),PerlinNoise(a-f,b),tx),
                        Lerp(PerlinNoise(a,b-f),PerlinNoise(a-f,b-f),tx),ty);
                }
                pixels[x+size*y]=new Color(Layer(6,13),Layer(13,41),Layer(29,80),1);
            }
            noise.SetPixels32(pixels); noise.Apply(true,true);
            return noise;
        }

        public ActionFX(Camera cam)
        {
            eye=cam.transform;
            mesh.MarkDynamic();
            display.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=display.AddComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.sharedMaterial=new Material(Resources.Load<Shader>("Plume")) { mainTexture=Noise() };
            Hide();
        }
        public void Hide()
        {
            if(lit) Shader.SetGlobalVector(FlashId,Vector4.zero);
            lit=false;
            display.SetActive(false);
        }
        public void StartFrame(int quality)
        {
            economy=quality==0; fine=quality>=2; fireLight=Vector4.zero;
            verts.Clear(); colors.Clear(); uv.Clear(); tris.Clear();
        }
        public void Show()
        {
            if(verts.Count==0) {Hide(); return;}
            if(lit || fireLight.w>0) Shader.SetGlobalVector(FlashId,fireLight);
            lit=fireLight.w>0;
            mesh.Clear();
            mesh.SetVertices(verts);
            mesh.SetColors(colors);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(tris,0);
            display.SetActive(true);
        }
        void Quad(Vector3 p,Vector3 a,Vector3 b,Color c,float alpha,float mode=0,float phase=0)
        {
            if(alpha<=0) return;
            int n=verts.Count;
            c.a=Clamp01(alpha);
            verts.Add(p-a-b); verts.Add(p+a-b); verts.Add(p+a+b); verts.Add(p-a+b);
            uv.Add(new Vector4(-1,-1,mode,phase)); uv.Add(new Vector4(1,-1,mode,phase));
            uv.Add(new Vector4(1,1,mode,phase)); uv.Add(new Vector4(-1,1,mode,phase));
            for(int i=0;i<4;i++) colors.Add(c);
            tris.Add(n);tris.Add(n+1);tris.Add(n+2);
            tris.Add(n);tris.Add(n+2);tris.Add(n+3);
        }
        void Puff(Vector3 p,float r,Color c,float alpha)=>Quad(p,eye.right*r,eye.up*r,c,alpha);
        void Ray(Vector3 p,Vector3 d,float w,Color c,float alpha)
            =>Quad(p,d,Cross(eye.forward,d).normalized*w,c,alpha);
        static Vector3 Scatter(int i)=>new Vector3(Sin(i*8.47f),0,Cos(i*8.47f));

        // Render ambient exhaust in one shared mesh. Distances are relative to the token.
        public void Rally(Vector3 p,Vector3 heading,int nation,int skill,float t)
        {
            float fade=Sin(t*PI);
            Vector3 right=Cross(up,heading);
            Color tint=skill==1?core:foam;
            p+=up*.07f;
            for(int i=0;i<32;i++){
                float a=2*PI*i/32;
                var d=heading*Cos(a)+right*Sin(a);
                Ray(p+d*(.22f+.37f*t),Cross(up,d)*.046f,.012f,tint,fade);
            }
            for(int i=0;i<14;i++){
                float f=Repeat(t+i*.381966f,1);
                float side=i%2==0?1:-1;
                float alpha=fade*(1-f);
                if(nation==0) {
                    var arc=Scatter(i)*f*.43f+up*(f*(1-f)*1.4f);
                    if(skill==1) Ray(p+arc,arc*.09f,.009f,core,alpha);
                    else Puff(p+arc*.76f,.09f,dust,alpha*.68f);
                } else if(nation==1) {
                    if(skill==1) Puff(p+right*.11f*side-heading*(.22f+.45f*f)+up*.32f,.11f*(1-f),foam,alpha);
                    else Ray(p+up*(.08f+f*.55f),heading*.24f,.014f,foam,alpha);
                } else if(nation==2) {
                    Puff(p+right*side*.18f-heading*f*.49f+up*f*.23f,.07f+.11f*f,dust,alpha*.57f);
                } else if(nation==4) {
                    var edge=heading*Cos(i*.22f-1.43f)+right*Sin(i*.22f-1.43f);
                    Ray(p+edge*.38f+up*.13f*fade,up*.13f*fade,.026f,tint,fade*.72f);
                } else if(nation==3) {
                    if(skill==1) {
                        var spray=right*side*(.14f+.34f*f)-heading*(.16f+.45f*f)+up*.13f*Sin(f*PI);
                        Puff(p+spray,.044f+.044f*f,foam,alpha);
                    } else {
                        float a=t*PI*2-i*.044f;
                        var beam=heading*Cos(a)+right*Sin(a);
                        Ray(p+up*.18f+beam*.34f,beam*.30f,.012f,foam,fade*(1-i/14f));
                    }
                } else if(nation==5) {
                    if(skill==1) {
                        var gun=p+up*.27f+heading*.36f;
                        Puff(gun+Scatter(i)*.18f*f,.07f+.08f*f,dust,alpha*.7f);
                        Ray(gun+heading*.4f*f+Scatter(i)*.12f*f,heading*.062f,.011f,core,alpha);
                    } else {
                        Vector3 spark=heading*.28f+Scatter(i)*f*.24f+up*.39f*Sin(PI*f);
                        Ray(p+spark,spark*.08f,.009f,core,alpha);
                    }
                } else if(nation==6) {
                    var step=heading*(t*.62f-.3f)+right*side*(.08f+f*.19f);
                    Puff(p+step+up*.14f*Sin(f*PI),.04f+.037f*f,skill==1?foam:dust,alpha);
                } else if(nation==8) {
                    float a=PI*2*i/14+t*1.6f;
                    var edge=right*Cos(a)+up*Sin(a);
                    var center=p+up*.34f+heading*(skill==1?.42f:.12f);
                    Ray(center+edge*(.46f-.29f*fade),Cross(heading,edge)*.043f,.012f,tint,fade);
                    if(skill==2) Puff(p-heading*f*.36f+up*.11f,.085f,dust,alpha);
                } else if(nation==9) {
                    var stone=p+heading*(f*.52f-.13f)+right*side*(.11f+.19f*f)+up*.12f*Sin(PI*f);
                    Puff(stone,skill==1?.038f:.088f,dust,alpha*.8f);
                    if(skill==1) Ray(stone,heading*.037f,.015f,core,alpha);
                } else if(nation==10) {
                    if(skill==1) {
                        var axis=(heading*.56f+up*.84f).normalized;
                        Ray(p+axis*(.28f+.51f*f)+right*.052f*side,axis*.056f,.012f,core,alpha);
                    } else {
                        var chip=Scatter(i)*.23f*f+up*.24f*Sin(PI*f);
                        Ray(p+heading*.39f+chip,chip*.15f,.02f,dust,alpha);
                    }
                } else {
                    var wake=right*side*(.13f+.34f*f)+heading*(.47f*f)+up*(f*(1-f)*.62f);
                    Puff(p+wake,.074f,skill==1?foam:dust,alpha);
                }
            }
        }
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

        // Arcade cues. All coordinates are positions in the presentation scene.
        void Flash(Vector3 p, Vector3 d, float f, float radius)
        {
            if (f<0 || f>1) return;
            float light=1-f;
            Puff(p,radius*(1+f),flame,light*.86f);
            Ray(p+d*radius*.44f,d*radius*(1.75f-f),radius*.4f,core,light);
            Puff(p,.55f*radius,Color.white,light);
            for(int i=0;i<(economy?3:7);i++)
            {
                float a=i*2.4f;
                var v=(eye.right*Cos(a)+eye.up*Sin(a))*radius;
                Ray(p+v*(1+f),v*.53f,radius*.075f,core,.82f*light);
            }
        }

        public void Boarding(Vector3 p,Vector3 ahead,Kind host,Kind sub,float t,float size)
        {
            float contact=Clamp01(1-Abs(t-.866f)*7);
            bool sea=host==Kind.Navy;
            var side=Cross(up,ahead);
            for(int j=0;j<(economy?5:12);j++)
            {
                float f=Repeat(t*2.1f+j*.382f,1);
                var dir=Scatter(j);
                var center=p+size*(dir*(.09f+.155f*f)+up*(.018f+.05f*Sin(f*PI)));
                Puff(center,size*(.019f+f*.031f),sea?foam:dust,contact*(1-f)*.68f);
                if(sub==Kind.Plane)
                    Ray(p+side*(j%2==0?1:-1)*size*.16f-ahead*f*.44f*size,
                        ahead*.063f*size,.014f*size,foam,(1-f)*Sin(t*PI)*.54f);
            }
        }

        public void Burst(Vector3 origin, Vector3 end, float t)
        {
            for(int j=0;j<3;j++)
            {
                float f=(t-.255f-j*.057f)/.061f;
                if(f<0 || f>2.2f) continue;
                var target=end+up*((j-1)*.038f);
                var d=(target-origin).normalized;
                Flash(origin,d,f*1.18f,.115f);
                if(f<=1)
                {
                    var p=Lerp(origin,target,f);
                    float trail=Min(.18f,Distance(origin,end)*f*.46f);
                    Ray(p-d*trail,d*trail,.045f,flame,.94f);
                    Ray(p-d*trail,d*trail,.018f,core,1);
                    Puff(p,.075f,brass,.77f);
                    Round(p,d,.114f,.019f,brass,Color.white,false);
                }
                else Puff(target,.075f,core,.75f*(2.2f-f));
                Puff(origin+up*f*.074f,.058f+.052f*f,Color.gray,.22f*(1-f*.45f));
            }
        }

        public void Toss(Vector3 start,Vector3 end,float f)
        {
            if (f<0 || f>1) return;
            Vector3 Path(float u) => Lerp(start,end,u)+up*(u*(1-u)*2.55f);
            var p=Path(f);
            for(int j=1;j<=12;j++)
            {
                float u=f-j*.019f;
                if(u>=0) Puff(Path(u),.029f,core,(13-j)*.047f);
            }
            Puff(p,.096f,new Color(1,.56f,.13f),.64f);
            Puff(p,.067f,new Color(.07f,.13f,.09f),1);
            Ray(p,(eye.right*Cos(f*13)+eye.up*Sin(f*13))*.049f,.017f,core,.98f);
        }

        public void VehicleAction(Vector3 start,Vector3 end,Kind kind,float t)
        {
            var d=(end-start).normalized;
            if(kind==Kind.Plane || kind==Kind.Guard || kind==Kind.Missile)
            {
                Launch(start,end,kind,(t-.18f)/.25f);
                if(kind==Kind.Missile) Puff(start+up*.12f,.31f,dust,.63f*Clamp01(1-Abs(t-.21f)*14));
                return;
            }
            bool sea=kind==Kind.Navy, arc=kind==Kind.Artillery;
            for(int i=0;i<(sea?2:1);i++)
            {
                float f=(t-.21f-i*.068f)/(sea?.152f:.22f);
                if (f<0 || f>1.5f) continue;
                float height=arc ? 1.03f : sea ? .32f : .04f;
                var p=Lerp(start,end,f)+up*(height*Sin(PI*Clamp01(f)));
                var v=(end-start+up*(height*PI*Cos(PI*f))).normalized;
                Flash(start,d,f*3,arc?.235f:sea?.146f:.21f);
                if(f<1)
                {
                    Ray(p-v*.12f,v*.18f,.065f,sea?foam:flame,1);
                    Puff(p,.104f,arc?brass:core,.66f);
                    Round(p,v,arc?.224f:.177f,arc?.046f:.034f,arc?casing:brass,core,false);
                }
                for(int j=1;j<15;j++)
                {
                    float k=j/15f, a=f-k*(arc?.48f:.29f);
                    if (a<0 || a>1) continue;
                    var q=Lerp(start,end,a)+up*(height*Sin(PI*a));
                    Puff(q,.027f+.058f*k,arc?Color.gray:sea?foam:core,(1-k)*.78f);
                }
                Puff(start+up*f*.17f,.11f+f*.17f,Color.gray,.39f*(1-f*.68f));
            }
        }

        public void Debris(Vector3 p, Kind k, float t)
        {
            if(t<0 || t>=1) return;
            bool sea=k==Kind.Navy;
            bool air=k==Kind.Plane;
            for(int j=0;j<(economy?6:15);j++)
            {
                float a=Min(1,t*(1+.11f*(j%4)));
                var radial=Scatter(j);
                var h=(air?.49f:sea?.12f:.24f)*(1-a)+a*(1-a)*(sea?3.3f:2.3f);
                var pos=p+up*h+radial*(.12f+a*(air?1.13f:sea?.51f:.73f));
                var axis=(eye.up*Cos(j+a*12)+eye.right*Sin(j+a*12))*.071f;
                Ray(pos,axis,.032f,sea?foam:new Color(.13f,.13f,.11f),1-a);
                Puff(pos+axis,.053f,sea?Color.white:flame,(1-a)*.69f);
            }
        }

        public void Launch(Vector3 start,Vector3 end,Kind type,float t)
        {
            if(t<0 || t>1.46f) return;
            bool salvo=type==Kind.Guard;
            if(salvo) Pulse(start,end,t);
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
                var head=Point(Clamp01(f));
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
                var dir=(Point(Min(1,f+.015f))-Point(Max(0,f-.015f))).normalized;
                float body=salvo?.108f:jet?.226f:.325f;
                var nozzle=head-dir*(body*.51f);
                float heat=body*(.6f+.08f*Sin(f*87));
                Ray(nozzle-dir*heat,dir*heat,.084f,salvo?foam:flame,.94f);
                Ray(nozzle-dir*heat*.53f,dir*heat*.59f,.036f,Color.white,1);
                Puff(nozzle,.13f,light,.6f);
                Round(head,dir,body,salvo?.019f:.041f,alloy,salvo?foam:stripe,!salvo);
                Puff(Point(0),.17f,core,1-4*f);
            }
        }
        public void Impact(Vector3 origin,float t,bool blast,bool human,bool water)
        {
            if(t<0 || t>1) return;
            var p=origin+up*(human?.36f:blast?.35f:.24f);
            if(!economy && !human) {
                Detonation(origin,p,t,blast,water);
                return;
            }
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
        public void Trail(Vector3 p,Vector3 dir,float t)
        {
            for(int j=0;j<20;j++)
            {
                float f=Repeat(t*4+j*.05f,1);
                Puff(p+(up-dir*.75f)*f*.68f+Scatter(j)*f*.09f,.08f+f*.184f,j%3==0?flame:smoke,(1-f)*Clamp01((.98f-t)*5));
            }
        }
        public void Crossing(Vector3 p,Vector3 dir,float t,bool bridge)
        {
            var side=Cross(up,dir);
            float mix=Clamp01(1-Abs(p.z)*1.54f);
            for(int q=-1;q<=1;q+=2)
            for(int j=0;j<(economy?9:22);j++)
            {
                float f=Repeat(3*t+j*.17f,1);
                var at=p+side*q*(.13f+f*.39f)-dir*(.32f*f);
                at.y=bridge?.12f:-.022f;
                if(bridge) Puff(at,.084f*f,dust,(1-f)*mix*.46f);
                else
                {
                    Ray(at,(dir-side*q*.53f)*.12f,.029f,foam,(1-f)*mix);
                    Puff(at+up*(Sin(f*PI)*.26f),.028f,foam,(1-f)*mix);
                }
            }
        }
        public void Wake(Vector3 p,Vector3 dir,Kind k,float t)
        {
            bool boat=k==Kind.Navy;
            if(boat || k==Kind.Plane)
            {
                var side=Cross(up,dir);
                for(int q=-1;q<=1;q+=2)
                for(int j=0;j<(economy?6:15);j++)
                {
                    float f=Repeat(j*.17f+2*t,1);
                    var offset=side*q*(boat?.115f+.21f*f:.32f);
                    var center=p+offset-dir*(boat?.22f+.58f*f:.24f+.51f*f)+up*(boat?.01f:.13f);
                    Ray(center,(dir-side*q*(boat?.38f:0))*.082f,.021f,foam,(1-f)*Sin(t*PI)*.47f);
                }
            }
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