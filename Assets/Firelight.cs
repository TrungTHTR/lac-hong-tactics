using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Game.Presentation
{
    internal sealed partial class ActionFX
    {
        // Vertex UV.z selects the Plume response. UV.w is a continuous local phase.
        const int Soot=1, Combustion=2, Glare=3, Ripple=4, Veil=5;
        void Halo(Vector3 p,float r,Color tint,float alpha)
            => Quad(p,eye.right*r,eye.up*r,tint,alpha,Glare);

        void Detonation(Vector3 ground,Vector3 p,float t,bool blast,bool water)
        {
            float scale=blast?1:.48f;
            float heat=Exp(-6*t)*(1+.14f*Sin(35*t));
            float roll=1-Pow(1-t,3);
            if(heat*scale>fireLight.w) fireLight=new Vector4(p.x,p.y,p.z,heat*scale);
            var amber=new Color(1,.38f,.061f);
            var rim=water ? new Color(.63f,.91f,1) : new Color(.89f,.67f,.43f);
            float radius=scale*(.19f+1.12f*roll);
            Quad(ground+up*.065f,right*radius,forward*radius,rim,.68f*(1-t)*(1-t),Ripple,t);
            Quad(ground+up*.058f,right*scale,forward*scale,amber,.82f*heat,Glare);
            // Backlit smoke rolls up and away, a denser column in the centre.
            int lobes=blast?(fine?10:6):3;
            for(int i=0;i<lobes;i++) {
                float a=Clamp01((t-.014f*(i%5))*1.08f);
                var d=Scatter(i);
                float r=scale*(.15f+.41f*Sqrt(a))*(1+.13f*Sin(i*12.4f));
                var pos=p+scale*(d*(.06f+roll*(.26f+.035f*(i%6)))+
                    up*(a*(.81f+.21f*(i%5)))+right*(a*a*.41f));
                var ash=Color.Lerp(new Color(.07f,.048f,.04f),new Color(.24f,.26f,.29f),a);
                Quad(pos,eye.right*r,eye.up*r*1.16f,ash,
                    .88f*SmoothStep(0,1,a*9)*(1-t*t),Soot,i*1.61f+t*.36f);
                var basePoint=ground+up*.1f+radius*.77f*d;
                Quad(basePoint,eye.right*r,eye.up*r*(water?.89f:.44f),rim,.45f*(1-t),Veil,i+a*.6f);
            }
            // Staggered flame fronts. Hot spots retreat into the cloud as it rises.
            for(int i=0;i<lobes;i++) {
                float a=Clamp01((t-.035f*(i%5))*1.68f);
                if(a>=1 || a<=0) continue;
                float r=scale*(.14f+.29f*Sin(PI*Pow(a,.63f)));
                var c=p+scale*(Scatter(i)*(.07f+.34f*a)+up*(a*(.42f+.13f*(i%5))));
                Quad(c,eye.right*r,eye.up*r*(1.08f+.45f*a),Color.white,1-a*a,Combustion,i*1.73f+a*.49f);
            }
            Halo(p,scale*(.82f+.5f*roll),amber,.86f*heat);
            Halo(p,.49f*scale,Color.white,1-t*5.4f);
            if(fine) Quad(p,eye.right*1.31f*scale,eye.up*.055f,core,.64f*heat,Glare);
            int count=blast?(fine?37:21):11;
            for(int i=0;i<count;i++){
                float a=t*(1.1f+.16f*(i%5));
                var velocity=Scatter(i)*(.61f+.18f*(i%7))+up*(1.32f+.49f*(i%8));
                var v=p+scale*a*(velocity-up*(4.9f*a));
                if(a>=1 || v.y<ground.y) continue;
                var tail=(velocity-up*9.8f*a)*scale*.029f;
                Quad(v,tail,Cross(eye.forward,tail).normalized*.009f,Color.Lerp(core,amber,a),1-a,Glare);
                if(fine) Halo(v,.041f,amber,.52f*(1-a));
            }
        }
    }
}
