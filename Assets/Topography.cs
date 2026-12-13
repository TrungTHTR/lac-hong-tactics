using System;
using UnityEngine;
using Game.Core;

namespace Game.Presentation
{
    public partial class Field
    {
        static readonly float[] rise=new float[132];
        GameObject features;
        public void Weather(State s)
        {
            var sun=RenderSettings.sun;
            if(!sun) return;
            int sky=s==null ? 0 : s.weather;
            sun.intensity=1.15f-.13f*sky;
            sun.color=Color.Lerp(new Color(1,.9f,.72f),new Color(.74f,.83f,1f),sky/3f);
        }
        public void Landscape(State state)
        {
            Weather(state);
            Array.Clear(rise,0,rise.Length);
            if(features) {
                foreach(var f in features.GetComponentsInChildren<MeshFilter>()) UnityEngine.Object.Destroy(f.sharedMesh);
                UnityEngine.Object.Destroy(features);
            }
            if(state==null || !state.advanced) return;
            features=new GameObject("Monsoon terrain");
            features.transform.SetParent(world.transform,false);
            var random=new System.Random(state.seed);
            for(int p=0;p<132;p++) {
                Ground kind=state.Tile(p);
                if(kind==Ground.Plain) continue;
                Vector3 center=Pos(p)-Vector3.up*.042f;
                float R() => (float)random.NextDouble();
                void Shape(PrimitiveType type,Vector3 pos,Vector3 size,string color,float yaw=0,float tilt=0) {
                    Part(features.transform,type,center+pos,size,color).transform.localRotation=Quaternion.Euler(0,yaw,tilt);
                }
                if(kind==Ground.Hill) {
                    rise[p]=.22f;
                    Shape(PrimitiveType.Sphere,Vector3.zero,new Vector3(1.28f,.48f,1.18f),"726443");
                    Shape(PrimitiveType.Sphere,new Vector3(0,.13f,0),new Vector3(1.08f,.26f,1.02f),"84914c");
                    for(int j=0;j<8;j++)
                        Shape(PrimitiveType.Cube,Quaternion.Euler(0,45*j,0)*new Vector3(.49f,.09f,0),new Vector3(.15f,.13f,.18f),"82775e",j*45,18);
                } else if(kind==Ground.Reef || kind==Ground.Peak) {
                    bool reef=kind==Ground.Reef;
                    for(int j=0;j<9;j++){
                        float h=(reef?.28f:.93f)*(1-j*.071f);
                        Shape(PrimitiveType.Cube,Quaternion.Euler(0,j*137,0)*new Vector3(j*.046f,h*.26f-.04f,0),
                            new Vector3(.29f,h,.27f),j%3==0?"857f6f":j%3==1?"57594c":"645d51",j*137,12+R()*17);
                    }
                    if(reef) for(int j=0;j<11;j++)
                        Shape(PrimitiveType.Sphere,Quaternion.Euler(0,33*j,0)*new Vector3(.42f,.008f,0),new Vector3(.044f,.022f,.138f),"c8e5d6",33*j);
                } else if(kind==Ground.Grove) {
                    for(int j=0;j<9;j++){
                        float angle=40*j;
                        var trunk=Quaternion.Euler(0,angle,0)*new Vector3(.43f,0,0);
                        float height=.34f+R()*.36f;
                        Shape(PrimitiveType.Cylinder,trunk+Vector3.up*height*.5f,new Vector3(.038f,height*.5f,.038f),"605534");
                        for(int k=0;k<4;k++) Shape(PrimitiveType.Sphere,trunk+Vector3.up*(height-.08f*k),
                            new Vector3(.086f,.36f,.145f),k==0?"8ea738":k==1?"57832c":"2d642a",angle+85*k,28+k*11);
                    }
                } else if(kind==Ground.Pit) {
                    Shape(PrimitiveType.Cylinder,new Vector3(0,.012f,0),new Vector3(.88f,.014f,.88f),"483629");
                    for(int j=0;j<14;j++) Shape(PrimitiveType.Sphere,
                        Quaternion.Euler(0,j*25.714f,0)*new Vector3(.41f,.058f,0),
                        new Vector3(.154f,.174f,.26f),j%2==0?"836043":"966c45",j*25.714f);
                } else {
                    bool wall=kind==Ground.Wall;
                    for(int j=0;j<(wall?10:7);j++)
                        Shape(wall?PrimitiveType.Cube:PrimitiveType.Sphere,new Vector3(.365f,.06f+j/4*.094f,(j%4-1.5f)*.196f+.043f*(j/4)),
                            new Vector3(.18f,wall?.092f:.134f,wall?.189f:.245f),wall?(j%2==0?"998b72":"827764"):"b3a06d",R()*6);
                }
            }
            Batch(features);
        }
    }
}
