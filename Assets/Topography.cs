using System;
using UnityEngine;
using Game.Core;

namespace Game.Presentation
{
    public partial class Field
    {
        static readonly float[] rise=new float[132];
        GameObject features;
        readonly GameObject[] bridges=new GameObject[2];
        Ground[] lastTiles;
        public void Refresh(State s) {
            Weather(s);
            if(!s.frontier) return;
            for(int p=0;p<132;p++) if(lastTiles==null || lastTiles[p]!=s.tiles[p]) { Landscape(s); return; }
        }
        public void Weather(State s)
        {
            SetClimate(s);
            if(s!=null && s.monsoon) return;
            var sun=RenderSettings.sun;
            if(!sun) return;
            int sky=s==null ? 0 : s.weather;
            bool night=s!=null && s.night;
            RenderSettings.ambientSkyColor=night ? new Color(.29f,.41f,.64f):new Color(.72f,.81f,.89f);
            RenderSettings.ambientEquatorColor=night ? new Color(.24f,.32f,.47f):new Color(.52f,.54f,.51f);
            sun.transform.rotation=Quaternion.Euler(night?31:47,night?212:128,0);
            if(night) {sun.color=new Color(.54f,.71f,1);sun.intensity=.83f-.06f*sky;return;}
            sun.intensity=1.15f-.13f*sky;
            sun.color=Color.Lerp(new Color(1,.9f,.72f),new Color(.74f,.83f,1f),sky/3f);
        }
        public void Landscape(State state)
        {
            Weather(state);
            lastTiles=state?.tiles;
            for(int i=0;i<2;i++)
                bridges[i].SetActive(state==null || !state.frontier || state.Tile(60+i*2)==Ground.Bridge);
            Array.Clear(rise,0,rise.Length);
            if(features) {
                foreach(var f in features.GetComponentsInChildren<MeshFilter>()) UnityEngine.Object.Destroy(f.sharedMesh);
                UnityEngine.Object.Destroy(features);
            }
            if(detail>0) for(int i=0;i<2;i++) if(bridges[i].activeSelf) {
                Module("crossing",new Vector3(2*i,0,0));
                Module("bridgewood",new Vector3(2*i,0,0));
            }
            if(state==null || !state.advanced) {
                if(pieces.Count>0) {
                    features=new GameObject("Crossings");
                    features.transform.SetParent(world.transform,false);
                    Assemble(features);
                }
                return;
            }
            features=new GameObject("Monsoon terrain");
            features.transform.SetParent(world.transform,false);
            var random=new System.Random(state.seed);
            for(int p=0;p<132;p++) {
                Ground kind=state.Tile(p);
                if(kind==Ground.Plain || kind==Ground.Bridge) continue;
                Vector3 center=Pos(p)-Vector3.up*.042f;
                float R() => (float)random.NextDouble();
                void Shape(PrimitiveType type,Vector3 pos,Vector3 size,string color,float yaw=0,float tilt=0) {
                    Part(features.transform,type,center+pos,size,color).transform.localRotation=Quaternion.Euler(0,yaw,tilt);
                }
                if(detail>0 && (kind==Ground.Pit || kind==Ground.Bags || kind==Ground.Wall)) {
                    Module(kind==Ground.Pit?"pit":kind==Ground.Bags?"bags":"wall",center);
                    continue;
                }
                if(detail>0 && (kind==Ground.Peak || kind==Ground.Hill || kind==Ground.Grove || kind==Ground.Reef)) {
                    if(kind==Ground.Hill)rise[p]=.22f;
                    bool reef=kind==Ground.Reef;
                    Module(kind==Ground.Hill?"hill":kind==Ground.Grove?"grove":"peak",
                        center-Vector3.up*(reef?.365f:0),kind==Ground.Hill ? 0 : R()*360,reef?.58f:1);
                    if(reef)for(int j=0;j<9;j++)
                        Shape(PrimitiveType.Sphere,Quaternion.Euler(0,j*40,0)*new Vector3(.285f,-.038f,0),new Vector3(.03f,.017f,.104f),"c8e5d6",40*j);
                    continue;
                }
                if(kind==Ground.Gap || kind==Ground.Scaffold) {
                    float sign=p<66?1:-1;
                    for(int j=-1;j<=1;j+=2)
                        Shape(PrimitiveType.Cube,new Vector3(j*.32f,0,sign*.14f),new Vector3(.07f,.23f,.09f),"594630");
                    for(int j=0;j<(kind==Ground.Gap?2:5);j++)
                        Shape(PrimitiveType.Cube,new Vector3(0,.023f,sign*.072f*j),new Vector3(.74f,.045f,.054f),"986845",j*3);
                } else if(kind==Ground.Rubble) {
                    for(int j=0;j<10;j++)
                        Shape(PrimitiveType.Cube,new Vector3(R()*.72f-.36f,.032f,R()*.72f-.36f),
                            new Vector3(.13f,.08f,.092f),"847567",R()*180,12);
                } else if(kind==Ground.Fort || kind==Ground.Foundation) {
                    for(int j=0;j<4;j++) {
                        var q=Quaternion.Euler(0,j*90,0);
                        Shape(PrimitiveType.Cube,q*new Vector3(.355f,.083f,.35f),new Vector3(.067f,.265f,.067f),"534330");
                        for(int k=0;k<(kind==Ground.Fort?3:1);k++)
                            Shape(PrimitiveType.Cube,q*new Vector3(.365f,.055f+.074f*k,0),
                                 new Vector3(.084f,.067f,.66f),k%2==0?"746c4c":"a3946c",90*j);
                    }
                } else if(kind==Ground.Hill) {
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
            Assemble(features);
        }
    }
}
