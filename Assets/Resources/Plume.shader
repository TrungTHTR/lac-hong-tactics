Shader "Delta/Plume"
{
 Properties { _MainTex("Turbulence",2D)="white" {} }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
  Pass
  {
   Blend One OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   struct Vary {float4 clip:SV_POSITION;float4 uv:TEXCOORD0;half4 col:COLOR;};
   Vary vert(float3 v:POSITION,float4 uv:TEXCOORD0,half4 col:COLOR)
   {
     Vary o;
     o.clip=TransformObjectToHClip(v);
     o.uv=uv;
     o.col=col;
     return o;
   }
   half4 frag(Vary i):SV_Target
   {
     float2 p=i.uv.xy;
     float r=dot(p,p),mode=i.uv.z,phase=i.uv.w;
     half alpha=i.col.a;
     half3 c=i.col.rgb;
     if(mode<.5) alpha*=1-smoothstep(.05,1.,r);
     else if(mode>2.5 && mode<3.5)
       return half4(c*alpha*exp2(-6*r)*saturate(1-r)*1.8,0);
     else {
       float2 uv=p*.32+float2(phase*.37,-phase*.84);
       float3 grain=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
       float3 eddy=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv*.72+.21*(grain.rg-.5)+float2(.41,phase*.54)).rgb;
       float n=dot(grain,float3(.43,.2,.1))+eddy.r*.27;
       float density=1-r+(n-.52)*1.84;
       float edge=saturate(1-r);
       if(mode<1.5) {
         c*=.41+1.52*eddy.g+.66*p.y;
         c+=half3(.34,.28,.21)*smoothstep(.48,.73,n)*saturate(p.y+.22);
         alpha*=smoothstep(.01,.72,density)*saturate(3*edge);
       } else if(mode<2.5) {
         half h=saturate(.59*density+1.28*(eddy.g-.48)-.11*p.y);
         c=lerp(half3(.13,.018,.006),half3(1,.127,.006),smoothstep(.01,.37,h));
         c=lerp(c,half3(1.58,.91,.17),smoothstep(.32,.71,h));
         c=lerp(c,half3(1.9,1.65,1.1),smoothstep(.69,.96,h));
         alpha*=smoothstep(.06,.46,density)*saturate(4*edge);
       } else if(mode<4.5) {
         alpha*=(1-smoothstep(.012,.12,abs(r-.76+.18*(n-.5))))*(.46+.78*n);
       } else {
         alpha*=saturate((n-.23)*2.45)*smoothstep(0.,.8,density)*edge;
         c*=.72+.58*eddy.g;
       }
     }
     return half4(c*alpha,alpha);
   }
   ENDHLSL
  }
 }
}
