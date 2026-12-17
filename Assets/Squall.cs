using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace Game.Presentation
{
    public partial class Field
    {
        readonly List<Transform> foliage=new List<Transform>();
        Material meadow;
        Color dry;
        float storm, rain, cloud, fog, dark;
        State climate;
        bool animated;

        public void SetClimate(State state)
        {
            if(state!=null && state.monsoon) {
                climate=state;
                if(!meadow) {
                    foreach(Transform tr in world.transform) {
                        if(tr.name=="Leaves" || tr.name=="Bamboo") foliage.Add(tr);
                        if(tr.name=="Laterite and meadow") {
                            meadow=oldLand ? oldLand : tr.GetComponent<Renderer>().sharedMaterial;
                            dry=meadow.color;
                        }
                    }
                }
                return;
            }
            climate=null;
            if(!animated) return;
            animated=false;
            storm=rain=cloud=fog=dark=0;
            Shader.SetGlobalFloat("_Squall",0);
            Shader.SetGlobalFloat("_Moonlight",0);
            if(meadow){meadow.color=dry;meadow.SetFloat("_Smoothness",.18f);}
            foreach(var tr in foliage) tr.localPosition=zero;
        }

        public void ShiftSky(float t,float dt,bool fx,int quality)
        {
            var s=climate;
            if(s==null || !RenderSettings.sun) return;
            float delta=!fx || !animated ? 1:dt/3.6f;
            animated=true;
            storm=MoveTowards(storm,s.weather==3?1:0,delta);
            rain=MoveTowards(rain,s.weather==2 || s.weather==3?1:0,delta);
            cloud=MoveTowards(cloud,s.weather==0?0:1,delta);
            fog=MoveTowards(fog,s.weather==4?1:0,delta);
            dark=MoveTowards(dark,s.night?1:0,delta);
            var sun=RenderSettings.sun;
            sun.transform.rotation=Quaternion.Euler(47-16*dark,128+84*dark,0);
            sun.color=Color.Lerp(Color.Lerp(new Color(1,.91f,.72f),new Color(.74f,.83f,1),cloud),new Color(.54f,.71f,1),dark);
            float flash=fx && quality>0 ? storm*Pow(Max(0,Cos(t*.54f)),190)*.49f:0;
            sun.intensity=1.17f-.14f*cloud-.12f*rain-.11f*storm-.28f*dark+flash;
            RenderSettings.ambientSkyColor=Color.Lerp(new Color(.72f,.81f,.89f),new Color(.29f,.41f,.64f),dark);
            RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.52f,.54f,.51f),new Color(.24f,.32f,.47f),dark);
            Shader.SetGlobalFloat("_Squall",fx?storm+.35f*rain:0);
            Shader.SetGlobalFloat("_Moonlight",dark);
            if(meadow) {
                meadow.color=dry*(1-.21f*rain);
                meadow.SetFloat("_Smoothness",.18f+(quality==0?0:.46f*rain));
            }
            for(int i=0;i<foliage.Count;i++)
                foliage[i].localPosition=fx?right*((.01f+.021f*rain+.048f*storm)*Sin(t*2.6f+.32f*i)):zero;
        }

        internal void SkyFX(ActionFX particles,float t,int quality)
        {
            if(climate!=null) particles.Monsoon(climate,t,quality,cloud,rain,storm,fog,dark);
        }
    }

    internal sealed partial class ActionFX
    {
        public void Monsoon(State s,float t,int quality,float cloud,float rain,float storm,float fog,float night)
        {
            // A single dynamic mesh for all rain ribbons, landing splashes, drifting haze and pools.
            int count=quality==0?54:quality==1?165:300;
            if(rain>.01f) for(int i=0;i<count;i++) {
                float f=Repeat(t*(1.35f+.32f*storm)+i*.618034f,1);
                var end=new Vector3(Repeat(i*7.469f,14)-7,.05f,Repeat(i*4.117f,15)-7.5f);
                var line=new Vector3(-.21f-.47f*storm,1,.09f);
                Ray(end+line*(4*(1-f)),line*.18f,.009f,foam,.5f*rain);
                if(quality>0 && f>.84f) {
                    float w=(f-.84f)*.53f;
                    Quad(end+up*.022f,right*w,forward*w,Color.white,(1-f)*3*rain);
                }
            }
            for(int i=0;i<132;i++) {
                if(s.surface[i]==0 || s.Tile(i)!=Ground.Plain && s.Tile(i)!=Ground.Rubble) continue;
                var p=Field.Pos(i)-up*.026f;
                bool deep=s.surface[i]==2;
                var color=deep?new Color(.09f,.38f,.46f):new Color(.22f,.088f,.023f);
                Quad(p,right*.62f,forward*.52f,color,.84f);
                if(quality>0) {
                    Quad(p+Scatter(i)*.18f+up*.007f,right*.36f,forward*.215f,foam,deep?.44f:.19f);
                    if(deep) Quad(p+up*.01f+forward*(.22f*Sin(t*2+i)),right*.29f,forward*.026f,Color.white,.64f);
                }
            }
            for(int i=0;i<(economy?6:16);i++) {
                var p=new Vector3(Repeat(i*9.743f+t*(.24f+.61f*storm),20)-10,.11f,Repeat(i*4.782f,15)-7.5f);
                Quad(p,right*3.2f,forward*1.9f,Color.black,.13f*cloud);
                Quad(p+up*.24f,right*3,eye.up*.65f,Color.white,.22f*fog);
                Puff(p+up*(.41f+.24f*Sin(t*1.4f+i)),.033f,core,(.55f+.42f*Sin(t*3+i))*night);
                Puff(p+up*(.3f+.15f*Sin(t+i)),.055f,dust,.38f*(1-cloud)*(1-night));
            }
        }
        public void Flight(Vector3 point,Vector3 aft,float speed)
        {
            Quad(new Vector3(point.x,.07f,point.z),right*.53f,forward*.3f,Color.black,.6f);
            Ray(point+aft*.47f,aft*(.26f+.26f*speed),.09f,foam,.65f);
        }
    }
}
