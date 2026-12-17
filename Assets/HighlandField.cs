using UnityEngine;
using Game.Core;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace Game.Presentation
{
    public partial class Field
    {
        public int detail { get; private set; } = -1;
        public Material cloth13, paint13;
        Renderer land;
        Material grassland, oldLand, terrain;
        GameObject banks, roadBed;
        readonly Dictionary<string,MeshFilter> modules = new Dictionary<string,MeshFilter>();
        readonly List<CombineInstance> pieces = new List<CombineInstance>();
        readonly Dictionary<string,Mesh> rings = new Dictionary<string,Mesh>();

        // Unity imports the Blender axes and unit scale on the FBX transforms.
        void Module(string name, Vector3 p, float yaw=0, float size=1)
        {
            var f=modules[name+(detail==2?"High":"Mid")];
            pieces.Add(new CombineInstance {
                mesh=f.sharedMesh,
                transform=Matrix4x4.TRS(p,Quaternion.Euler(0,yaw,0),Vector3.one*size)*f.transform.localToWorldMatrix
            });
        }
        void Assemble(GameObject parent)
        {
            if(pieces.Count==0) return;
            var o=new GameObject("Karst");
            o.transform.SetParent(parent.transform,false);
            var mesh=new Mesh {name="Highlands",indexFormat=IndexFormat.UInt32};
            mesh.CombineMeshes(pieces.ToArray());
            pieces.Clear();
            mesh.UploadMeshData(true);
            o.AddComponent<MeshFilter>().sharedMesh=mesh;
            o.AddComponent<MeshRenderer>().sharedMaterial=terrain;
        }
        public void Detail(int quality)
        {
            if(detail==quality)return;
            detail=quality;
            roadBed.SetActive(quality==0);
            Shader.SetGlobalFloat("_HighlandQuality",quality);
            if(quality>0 && !terrain)
            {
                var kit=Resources.Load<GameObject>("Karst");
                foreach(var part in kit.GetComponentsInChildren<MeshFilter>(true))
                    modules.Add(part.name,part);
                terrain=new Material(Resources.Load<Shader>("Highland"));
                terrain.SetTexture("_Strata",Resources.Load<Texture2D>("Strata"));
                land=world.transform.Find("Laterite and meadow").GetComponent<Renderer>();
                oldLand=land.sharedMaterial;
                grassland=new Material(terrain);
                grassland.SetFloat("_Land",1);
                paint13=new Material(vietnam) { mainTexture=Resources.Load<Texture2D>("MonsoonCloth") };
                paint13.SetFloat("_Mountain",1);
                cloth13=new Material(paint13);
                cloth13.SetFloat("_Vehicle",0);
            }
            if(land)land.sharedMaterial=quality>0?grassland:oldLand;
            if(banks)
            {
                foreach(var f in banks.GetComponentsInChildren<MeshFilter>()) Object.Destroy(f.sharedMesh);
                Object.Destroy(banks);
            }
            if(quality<=0)return;
            banks=new GameObject("Riparian cover");
            banks.transform.SetParent(world.transform,false);
            var random=new System.Random(1913);
            float R()=>(float)random.NextDouble();
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=-3;i<=7;i++) if(i!=0 && i!=2)
                    Module("bank",new Vector3(i,.006f,s*.34f),s>0?180:0);
                for(int i=0;i<(detail==2?43:28);i++)
                {
                    float x=R()*8-2.63f;
                    if(Mathf.Min(Mathf.Abs(x),Mathf.Abs(x-2))<.27f)continue;
                    Module("meadow",new Vector3(x,.019f,s*(.88f+R()*5.1f)),R()*360,.61f+R()*.38f);
                }
                for(int i=0;i<9;i++)
                    Module("peak",new Vector3(i-2,.02f,s*(7.55f+R())),R()*360,1.16f+R()*1.26f);
            }
            for(int i=0;i<12;i++)
                Module("peak",new Vector3(7.31f+R(),.01f,i-5.5f),R()*360,1.13f+R()*1.13f);
            Assemble(banks);
        }
        public GameObject Ring(Transform parent,Vector3 at,string hex,float radius)
        {
            if(!rings.TryGetValue(hex,out var mesh))
            {
                var v=new List<Vector3>();
                var tris=new List<int>();
                for(int i=0;i<64;i++) {
                    if(i%8==7)continue;
                    var a=Quaternion.Euler(0,i*5.625f,0)*Vector3.forward;
                    var z=Quaternion.Euler(0,(i+1)*5.625f,0)*Vector3.forward;
                    int n=v.Count;
                    v.Add(a*.896f);v.Add(a);v.Add(z);v.Add(z*.896f);
                    tris.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
                }
                mesh=new Mesh{name="Side"};
                mesh.SetVertices(v);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();
                rings[hex]=mesh;
            }
            var o=new GameObject("Side");
            o.transform.SetParent(parent,false);
            o.transform.localPosition=at;
            o.transform.localScale=Vector3.one*radius;
            o.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=o.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=Paint(hex);
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            return o;
        }
    }

    internal sealed partial class ActionFX
    {
        public void Rapids(float time,int quality)
        {
            for(int j=0;j<(quality==2?84:36);j++) {
                float u=Mathf.Repeat(j*.7827f+time*.63f,1);
                float x=Mathf.Repeat(j*1.7057f-u*.84f,10)-3.12f;
                float z=(j%2==0?1:-1)*(.146f+.061f*Mathf.Sin(6*x)+.017f*Mathf.Cos(5*time+j));
                var p=new Vector3(x,-.063f,z);
                Quad(p,Vector3.right*(.014f+u*.056f),Vector3.forward*.009f,foam,.68f*Mathf.Sin(Mathf.PI*u));
                if(quality==2 && j%3==0)Puff(p+Vector3.up*(.046f*Mathf.Sin(u*Mathf.PI)),.011f,Color.white,.67f*(1-u));
            }
        }
        // Phase particles with the walking cycle, avoiding extra emitters per foot.
        public void Footfall(Vector3 p, Vector3 heading, float cycles, float progress, int quality, bool wet)
        {
            var right=Vector3.Cross(Vector3.up,heading).normalized;
            float power=Mathf.Sin(Mathf.PI*progress);
            for(int j=0;j<(quality>1?12:6);j++) {
                float step=2*cycles-j*.027f;
                float a=Mathf.Repeat(step,1);
                float sign=(Mathf.FloorToInt(step)&1)==0?1:-1;
                var d=Scatter(j)*a*.095f;
                var origin=p+right*sign*.053f+d-heading*(a*.19f)+Vector3.up*.022f;
                if(wet) Ray(origin+Vector3.up*(.08f*4*a*(1-a)),d*.13f+Vector3.up*.012f,.005f,foam,power*(1-a)*.76f);
                else Puff(origin+Vector3.up*a*.084f,.012f+a*.049f,dust,.31f*power*(1-a));
            }
        }
    }
}
