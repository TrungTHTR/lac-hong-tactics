Shader "Delta/Tide"
{
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass
  {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   #include "WeatherLight.hlsl"
   #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
   struct Vary {float4 clip:SV_POSITION;float3 world:TEXCOORD0;};
   Vary vert(float3 v:POSITION)
   {
     Vary o;
     o.world=TransformObjectToWorld(v);
     o.clip=TransformWorldToHClip(o.world);
     return o;
   }
   float _QuietWater, _Squall, _Moonlight, _HighlandQuality;
   half4 frag(Vary i):SV_Target
   {
     float2 p=i.world.xz;
     float t=_Time.y*(1-_QuietWater)*(1+.52*_Squall);
     float sea=-3.19-p.x;
     float bank=max(sea,.24-abs(p.y));
     float drift=sin(.97*p.x+.66*p.y+.7*t)+.48*cos(3*p.y+.55*t);
     float a=sin(5*p.x-2*t+sin(4*p.y+t)+drift);
     float b=sin(19*p.y+5*p.x+1.8*t+2*a+drift*1.7);
     float c=sin(38*p.y-6*p.x+3*t+2*b);
     float ripple=(.53*a+.31*b+.16*c)*(1+.36*_Squall);
     float depth=saturate(bank*.74+.12*ripple);
     float3 color=lerp(float3(.067,.345,.286),float3(.011,.098,.156),depth);
     float3 view=normalize(_WorldSpaceCameraPos-i.world);
     float3 normal=normalize(float3(.17*a+.08*b,1,.18*b+.09*c));
     float fresnel=pow(1-saturate(dot(normal,view)),3);
     color+=float3(.21,.35,.44)*(fresnel+.13*ripple);
     float glint=pow(saturate(dot(normal,normalize(view+float3(.45,.77,.38)))),72);
     float crest=smoothstep(.69,.98,ripple)*(.65+.31*drift);
     float edge=bank+.032*b+.02*c;
     float wave=.5+.5*sin(26*edge+3*t+1.2*a);
     float foam=(1-smoothstep(.01,.42,edge)) * smoothstep(.5,1, wave+.22*c);
     color+=float3(.6,.94,1)*(.42*glint+.26*crest+.58*foam);
     if(_HighlandQuality>.5 && sea<0) {
       float fine=sin(p.y*67+4*a+t*1.72+3*sin(p.x*11-t*6));
       float stream=smoothstep(.37,.95,.44*c+.29*b+.27*fine);
       color=lerp(color,float3(.17,.44,.365),.41);
       color+=float3(.69,.85,.72)*stream*(.24+.55*foam);
       if(_HighlandQuality>1.5) color+=float3(.79,.91,.83)*pow(saturate(fine*b+.12),7)*.54;
     }
     if(_HighlandQuality>1.5) {
       Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
       float sparkle=saturate(dot(normal,SafeNormalize(view+sun.direction)));
       float shine=pow(sparkle,96)/(1+48*fwidth(sparkle));
       color+=sun.color*shine*.42;
       color*=lerp(.58,1.,sun.shadowAttenuation);
     }
     color=lerp(color,color*float3(.47,.59,.84)+float3(.25,.43,.76)*glint,_Moonlight);
     float haze=smoothstep(15,46,length(i.world.xz-_WorldSpaceCameraPos.xz));
     float3 horizon=float3(.69,.81,.85);
     #if !defined(UNITY_COLORSPACE_GAMMA)
       horizon=SRGBToLinear(horizon);
     #endif
     return half4(WeatherLight(lerp(color,horizon,haze),i.world,normal),1);
   }
   ENDHLSL
  }
 }
}