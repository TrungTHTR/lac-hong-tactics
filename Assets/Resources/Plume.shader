Shader "Delta/Plume"
{
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
  Pass
  {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct Vary {float4 clip:SV_POSITION;float2 uv:TEXCOORD0;half4 col:COLOR;};
   Vary vert(float3 v:POSITION,float2 uv:TEXCOORD0,half4 col:COLOR)
   {
     Vary o;
     o.clip=TransformObjectToHClip(v);
     o.uv=uv;
     o.col=col;
     return o;
   }
   half4 frag(Vary i):SV_Target
   {
     float r=dot(i.uv,i.uv);
     i.col.a*=1-smoothstep(.05,1,r);
     return i.col;
   }
   ENDHLSL
  }
 }
}