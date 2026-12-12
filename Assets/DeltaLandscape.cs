using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using R = UnityEngine.Random;

namespace Game.Presentation
{
    // One static mesh per surface. Coordinates are in board squares, including the riparian margin.
    internal sealed class DeltaLandscape
    {
        sealed class Surface
        {
            readonly List<Vector3> vertices = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<int> indices = new List<int>();
            public void Triangle(Vector3 a, Vector3 b, Vector3 c)
            {
                void Add(Vector3 p)
                {
                    indices.Add(vertices.Count);
                    vertices.Add(p);
                    uv.Add(new Vector2(p.x + .41f*p.y, p.z + .74f*p.y));
                }
                Add(a); Add(b); Add(c);
            }
            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                Triangle(a,b,c); Triangle(c,d,a);
            }
            public void Bake(Transform parent, string name, Material mat)
            {
                Mesh mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
                mesh.SetVertices(vertices);
                mesh.SetUVs(0,uv);
                mesh.SetTriangles(indices,0);
                mesh.RecalculateNormals();
                mesh.UploadMeshData(true);
                var g = new GameObject(name);
                g.transform.SetParent(parent,false);
                g.AddComponent<MeshFilter>().sharedMesh=mesh;
                g.AddComponent<MeshRenderer>().sharedMaterial=mat;
            }
        }

        // The four octaves wrap on both axes, keeping the grain seamless across triangles.
        public static Material Grain(Field field, string low, string high, float scale, float contrast)
        {
            ColorUtility.TryParseHtmlString("#"+low, out Color a);
            ColorUtility.TryParseHtmlString("#"+high, out Color b);
            const int N=256;
            var image = new Texture2D(N,N,TextureFormat.RGBA32,true) { anisoLevel=4 };
            var pixels = new Color32[N*N];
            for(int i=0;i<pixels.Length;i++)
            {
                float u=(i%N)/(float)N, v=(i/N)/(float)N;
                float Sample(float h)
                {
                    float x=u*h+57,y=v*h+53;
                    return Lerp(Lerp(PerlinNoise(x,y),PerlinNoise(x-h,y),u),
                        Lerp(PerlinNoise(x,y-h),PerlinNoise(x-h,y-h),u),v);
                }
                float grain=.48f*Sample(3)+.27f*Sample(9)+.15f*Sample(23)+.10f*Sample(63);
                pixels[i]=Color.Lerp(a,b,.5f+(grain-.5f)*contrast+R.Range(-.12f,.12f));
            }
            image.SetPixels32(pixels);
            image.Apply(true,true);
            Material mat=field.Paint(Color.white);
            mat.SetTexture("_BaseMap",image);
            mat.SetTextureScale("_BaseMap",Vector2.one*scale);
            return mat;
        }

        Surface meadow=new Surface(), basalt=new Surface(), moss=new Surface(), culms=new Surface();
        Surface[] canopy={new Surface(),new Surface(),new Surface(),new Surface()};
        static Vector3 Radial(float angle)=>new Vector3(Cos(angle),0,Sin(angle));
        static float Height(float x,float z)
        {
            float margin=Clamp01(Max(x-5.65f,Abs(z)-6.15f)*.57f)*Clamp01(Abs(z)-.41f);
            float n=PerlinNoise(x*.83f+25,z*.83f+10);
            float road=Clamp01((Min(Abs(x),Abs(x-2))-.24f)*6f);
            return -.004f+road*(.039f*n+.65f*margin*n);
        }
        void Rock(Vector3 o,float w)
        {
            float angle=R.value*PI;
            var peak=o+w*(up*R.Range(.34f,.92f)+.23f*Radial(angle));
            Vector3 a=zero, b=zero;
            for(int i=0;i<=7;i++)
            {
                var d=w*Radial(angle+2*PI*i/7);
                var c=o+d*.65f-up*(.22f*w);
                var e=Lerp(o,peak,.7f)+d*R.Range(.28f,.63f);
                if(i>0)
                {
                    basalt.Quad(a,b,e,c);
                    (R.value>.57f?moss:basalt).Triangle(peak,e,b);
                }
                a=c;b=e;
            }
        }
        void Blade(Vector3 start, Vector3 end, float width, int shade)
        {
            var side=Cross(end-start,up).normalized*width;
            var knee=Lerp(start,end,.43f)+up*width;
            var m=canopy[shade];
            m.Quad(start,knee-side,end,knee+side);
            m.Quad(start,knee+side,end,knee-side);
        }
        void Bamboo(Vector3 origin,float height)
        {
            for(int j=0;j<5;j++)
            {
                var d=Radial(j*2.4f);
                var stem=origin+d*.09f;
                var reach=(up*R.Range(.61f,1f)+d*R.Range(.06f,.23f))*height;
                for(int segment=0;segment<5;segment++)
                {
                    var p=stem+reach*segment*.2f;
                    var q=p+reach*.2f;
                    for(int f=0;f<4;f++)
                    {
                        var a=Radial(f*PI*.5f)*.019f;
                        var b=Radial((f+1)*PI*.5f)*.019f;
                        culms.Quad(p+a,q+a,q+b,p+b);
                        canopy[3].Quad(p+1.16f*a,p+up*.021f+1.16f*a,p+up*.021f+1.16f*b,p+1.16f*b);
                    }
                    if(segment<2) continue;
                    var axis=Radial(j*5+segment*2.3f);
                    var tip=q+(axis*.24f+up*.087f)*height;
                    Blade(q,tip,.014f,1);
                    for(int k=0;k<9;k++)
                    {
                        var root=Lerp(q,tip,k*.11f);
                        var fan=Quaternion.Euler(0,(k%2==0?-1:1)*(79-6*k),0)*axis;
                        Blade(root,root+(fan*.26f+up*R.Range(-.22f,.13f))*height,.032f*height,R.Range(0,4));
                    }
                }
            }
        }
        public DeltaLandscape(Field field)
        {
            var parent=field.world.transform;
            var sediment=new Surface();
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 lip=zero, toe=zero;
                for(int j=0;j<=200;j++)
                {
                    float x=-3.12f+.1f*j;
                    var edge=new Vector3(x,-.005f,.371f*side);
                    var waterline=new Vector3(x,-.09f,side*(.195f+.075f*Sin(6*x)+.037f*Sin(17*x)));
                    if(j>0)
                    {
                        if(side<0) sediment.Quad(lip, toe, waterline, edge);
                        else sediment.Quad(edge, waterline, toe, lip);
                    }
                    toe=waterline;
                    lip=edge;
                    if(Abs(x)<.44f || Abs(x-2)<.44f) continue;
                    var p=Lerp(edge,toe,R.Range(.16f,.74f));
                    if(j%3!=0) Rock(p,R.Range(.064f,.152f));
                    if(j%4==0)
                    for(int k=0;k<8;k++)
                        Blade(p,p+up*R.Range(.045f,.18f)+Radial(k*2.4f)*.068f,.014f,R.Range(0,4));
                }
            }
            sediment.Bake(parent,"Gravel",Grain(field,"574830","b79564",1.34f,4.6f));
            var water=new Surface();
            water.Quad(new Vector3(-90,-.071f,-90),new Vector3(-90,-.071f,90),
                new Vector3(90,-.071f,90),new Vector3(90,-.071f,-90));
            water.Bake(parent,"Tidal channel",new Material(Resources.Load<Shader>("Tide")));
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 Land(int x,int z)
                {
                    float a=x*.16f-3, b=s*(.355f+z*.16f);
                    return new Vector3(a,Height(a,b),b);
                }
                for(int x=0;x<125;x++)
                for(int z=0;z<110;z++)
                {
                    int k=s>0?z:z+1;
                    meadow.Quad(Land(x,k),Land(x,k+s),Land(x+1,k+s),Land(x+1,k));
                }
            }
            for(int i=0;i<1740;i++)
            {
                float x=R.Range(-3f,11f), z=R.Range(-11f,11f);
                bool bank=i<190;
                if(bank) x=R.Range(-3.38f,-2.88f);
                if(Abs(z)<.39f||Min(Abs(x),Abs(x-2))<.28f) continue;
                bool fringe=x>6.17f||Abs(z)>6.86f;
                Vector3 o=new Vector3(x,bank?-.061f:Height(x,z)-.009f,z);
                if(fringe&&i%9==0) Bamboo(o,R.Range(.77f,1.93f));
                if(bank||i%4==0)
                {
                    float radius=fringe?R.Range(.25f,.95f):bank?R.Range(.09f,.25f):R.Range(.03f,.11f);
                    Rock(o,radius);
                    Rock(o+right*radius*.58f,radius*.48f);
                }
                if(bank&&x<-3.09f) continue;
                float h=fringe?R.Range(.15f,.47f):R.Range(.038f,.1f);
                for(int j=0;j<8;j++)
                    Blade(o,o+(Radial(j*2.4f)*R.Range(.33f,1.38f)+up*R.Range(.45f,1.2f))*h,.12f*h,R.Range(0,4));
            }
            meadow.Bake(parent,"Laterite and meadow",Grain(field,"405232","a9a760",.26f,3.5f));
            basalt.Bake(parent,"Weathered rock",Grain(field,"343939","ad9c83",1.35f,4.5f));
            moss.Bake(parent,"Lichen",Grain(field,"495232","93a553",1.65f,4));
            culms.Bake(parent,"Bamboo",field.Paint("698043"));
            string[] green={"204533","3b652e","659336","aab755"};
            for(int i=0;i<4;i++) canopy[i].Bake(parent,"Leaves",field.Paint(green[i]));
        }
    }
}