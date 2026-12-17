using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace Game.Presentation
{
    public partial class Commander
    {
        // Use the same timeline for the airframe, bomb, camera and return fire.
        // The turn stays visually within half a cell of the declared route.
        const float DropTime=.325f, ImpactTime=.43f, CounterTime=.55f;
        static Vector3 Sortie(Vector3 home,Vector3 target,float t)
        {
            Vector3 axis=ProjectOnPlane(target-home,up).normalized;
            Vector3 rightWing=Cross(up,axis);
            float angle=PI*Clamp01((t-.42f)/.22f);
            float outbound=Clamp01((t-.035f)/.385f);
            float inbound=Clamp01((t-.64f)/.36f);
            float path=outbound*outbound*(2-outbound)-inbound*(1+inbound-inbound*inbound);
            float height=Ease(t,0,.215f)*(1-Ease(t,.79f,1));
            return Lerp(home,target,path)
                +up*height*(1.32f+.19f*Sin(angle))
                +axis*(.26f*Sin(angle))
                +rightWing*(.22f*(1-Cos(angle))*(1-Ease(t,.64f,.97f)));
        }

        static void FlySortie(Transform plane,Vector3 home,Vector3 target,Quaternion initial,float t)
        {
            var tangent=Sortie(home,target,t+.003f)-Sortie(home,target,t-.003f);
            var face=Quaternion.LookRotation(ProjectOnPlane(target-home,up));
            if(ProjectOnPlane(tangent,up).sqrMagnitude>1e-9f)
                face=Quaternion.LookRotation(ProjectOnPlane(tangent,up));
            float pitch=-15*Sin(PI*Clamp01(t/.24f))+11*Sin(PI*Clamp01((t-.76f)/.24f));
            float bank=-53*Sin(PI*Clamp01((t-.34f)/.38f))+9*Sin(PI*Clamp01((t-.72f)/.26f));
            var rotation=Quaternion.Slerp(initial,face,Ease(t,0,.13f))*Quaternion.Euler(pitch,0,bank);
            plane.SetPositionAndRotation(Sortie(home,target,t),Quaternion.Slerp(rotation,initial,Ease(t,.88f,1)));
        }
    }
}
