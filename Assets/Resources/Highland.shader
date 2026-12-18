Shader "LacHong/Highland"
{
    Properties {
        _Strata ("Stone, micro relief and moss",2D)="gray"{}
        _Land ("Meadow", Float)=0
    }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "WeatherLight.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Strata); SAMPLER(sampler_Strata);
            CBUFFER_START(UnityPerMaterial)
                float _Land;
            CBUFFER_END
            float _HighlandQuality, _Squall, _Moonlight, _Breeze;
            struct In { float3 p:POSITION; float3 n:NORMAL; half4 color:COLOR; };
            struct Out { float4 pos:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half4 color:COLOR; };
            Out Vert(In i) {
                Out o;
                o.p=TransformObjectToWorld(i.p);
                float wind=sin(o.p.x*3.7+o.p.z*4.3+_Breeze*2.3)+.4*sin(_Breeze*4+o.p.x*2.4);
                o.p.x+=(1-_Land)*i.color.a*wind*(.012+.026*_Squall);
                o.n=TransformObjectToWorldNormal(i.n);
                o.pos=TransformWorldToHClip(o.p);
                o.color=i.color;
                return o;
            }
            half4 Frag(Out i, bool front:SV_IsFrontFace):SV_Target {
                float3 n=normalize(i.n)*(front?1:-1);
                float2 uv=i.p.xz+float2(.42,.78)*i.p.y;
                half3 s=SAMPLE_TEXTURE2D(_Strata,sampler_Strata,uv*1.32).rgb;
                half3 broad=SAMPLE_TEXTURE2D(_Strata,sampler_Strata,uv*.237).rgb;
                half3 c=sqrt(saturate(i.color.rgb));
                half grass=i.color.a;
                half wet=saturate(_Squall*1.34);
                if(_Land>.5) {
                    float track=min(abs(i.p.x),abs(i.p.x-2));
                    half path=1-smoothstep(.18,.38,track+(broad.r-.5)*.46);
                    half clay=smoothstep(.413,.68,broad.b+.31*(s.g-.5));
                    c=lerp(half3(.325,.412,.192),half3(.601,.436,.288),max(path,clay));
                    half rut=1-smoothstep(.015,.056,abs(track-.13+.028*(broad.r-.5)));
                    c*=1-.19*rut*(.36+broad.g);
                    c+=half3(.11,.08,.046)*(saturate(abs(i.p.z)*.2)-.5);
                    grass=0;
                }
                if(_HighlandQuality>1.5){
                    half3 grit=SAMPLE_TEXTURE2D(_Strata,sampler_Strata,uv*4.21).rgb;
                    c*=1+.46*(grit.r-.5);
                    n=normalize(n+float3(grit.g-.5,0,grit.b-.5)*.52);
                }
                c*=.965+.76*(s.r-.45)+.53*(broad.g-.5);
                n=normalize(n+float3(s.g-.5,0,s.b-.5)*.43);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.p));
                half3 view=SafeNormalize(GetWorldSpaceViewDir(i.p));
                half direct=saturate(dot(n,sun.direction))*sun.shadowAttenuation;
                half fill=.51+.16*n.y+.14*grass;
                half puddle=wet*smoothstep(.53,.78,broad.r)*saturate(n.y);
                half glint=pow(saturate(dot(n,normalize(sun.direction+view))),32);
                c*=lerp(1,.79,wet);
                c*=fill*half3(.93,.97,1.02)+.62*direct*sun.color;
                c+=.13*grass*sun.color*saturate(dot(-n,sun.direction));
                c+=glint*(.045+wet*.14)+half3(.13,.19,.21)*puddle;
                if(_HighlandQuality>1.5) {
                    half grazing=pow(1-saturate(dot(view,n)),3);
                    half sky=saturate(reflect(-view,n).y);
                    c+=half3(.12,.19,.25)*puddle*sky*(.25+grazing);
                    c+=half3(.16,.20,.065)*grass*sun.shadowAttenuation*
                        pow(saturate(dot(-view,sun.direction)),4);
                    c*=lerp(.89,1.,sun.shadowAttenuation);
                }
                c*=lerp(half3(1,1,1),half3(.46,.61,.8),_Moonlight);
                return half4(WeatherLight(c,i.p,n),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
