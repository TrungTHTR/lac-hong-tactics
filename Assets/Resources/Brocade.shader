Shader "LacHong/Brocade"
{
    Properties
    {
        [MainTexture] _MainTex ("Dong Son", 2D) = "white" {}
        _Weather ("Patina, relief, chipped paint", 2D) = "gray" {}
        _Vehicle ("Painted body", Float) = 1
        _Mountain ("Highland livery", Float) = 0
        [HideInInspector] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "WeatherLight.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_Weather); SAMPLER(sampler_Weather);
            CBUFFER_START(UnityPerMaterial)
                float _Vehicle, _Mountain;
            CBUFFER_END
            float _Squall, _Moonlight, _HighlandQuality;
            struct Input { float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; float2 grain:TEXCOORD1; half4 tint:COLOR; };
            struct Varyings { float4 clipPos:SV_POSITION; float3 pos:TEXCOORD0; float3 normal:TEXCOORD1; float4 uv:TEXCOORD2; half ao:TEXCOORD3; };
            Varyings Vert(Input i)
            {
                Varyings o;
                o.pos = TransformObjectToWorld(i.vertex.xyz);
                o.clipPos = TransformWorldToHClip(o.pos);
                o.normal = TransformObjectToWorldNormal(i.normal);
                o.uv = float4(i.uv,i.grain);
                o.ao = lerp(i.tint.a,1,_Vehicle*(1-_Mountain));
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                half3 base = SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv.xy).rgb;
                half3 mask = SAMPLE_TEXTURE2D(_Weather,sampler_Weather,i.uv.zw).rgb;
                float index = floor(i.uv.x*8)+floor(i.uv.y*8)*8;
                half glass = index==6 ? 1 : 0;
                half skin = index>=32 || (index>=17 && index<=20) ? 1 : 0;
                half metal = index>=3 && index<=5 ? 1 : 0;
                half paint = _Vehicle*(1-glass)*step(2,index);
                half wear = mask.b*paint;
                base *= 1 + paint*(mask.r-.5)*.51;
                base = lerp(base,half3(.56,.51,.41),wear*.52);
                float3 n = normalize(i.normal);
                float3 v = SafeNormalize(GetWorldSpaceViewDir(i.pos));
                float3 dx = ddx(i.pos), dy = ddy(i.pos);
                float3 tx = cross(dy,n), ty = cross(n,dx);
                float det = dot(dx,tx);
                float3 gradient = sign(det)*(ddx(mask.g)*tx+ddy(mask.g)*ty)/max(abs(det),1e-7);
                n = normalize(n-gradient*(.00032+.0013*paint)*(1-glass)*(1-.88*skin));
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.pos));
                half lit = saturate(dot(n,sun.direction))*sun.shadowAttenuation;
                float3 key = normalize(float3(.55,.74,-.73));
                half fill = saturate(dot(n,key)*.79+.21);
                half rim = pow(1-saturate(dot(n,v)),3.0);
                half3 ambient = half3(.54,.57,.61)+.135*n.y;
                half3 color = base*(ambient + lit*sun.color*.64 + fill*half3(.55,.51,.46));
                float3 h = SafeNormalize(v+key);
                half gloss = saturate(.1+metal*.48+glass*.9+paint*.23+wear*.14-mask.r*.09);
                half spec = pow(saturate(dot(n,h)),lerp(14,108,gloss));
                half matte=_Mountain*(1-_Vehicle)*(1-glass)*(1-metal);
                color += spec*(.025+.34*gloss+.033*skin)*(1-.64*matte);
                color += rim*half3(.12,.17,.2)*(.37+gloss+.36*lit);
                color += glass*saturate(reflect(-v,n).y)*half3(.16,.31,.41);
                if (_Vehicle < .5)
                {
                    half fabric = ((index >= 8 && index <= 15) || index == 29) ? 1 : 0;
                    half thread = SAMPLE_TEXTURE2D(_Weather,sampler_Weather,i.uv.zw*2.1).g;
                    // Woven cotton catches a broad grazing highlight. Tighter highlights
                    // are reserved for moist skin around the eye and the bridge of the nose.
                    color *= 1 + fabric*(thread-.5)*.41;
                    if (index >= 32)
                    {
                        float2 st = float2(frac(i.uv.x*4)-.5, (i.uv.y-.5)*2);
                        float2 bridge = st*float2(21,8)-float2(0,3.14);
                        half oil = exp(-dot(bridge,bridge));
                        half pore = SAMPLE_TEXTURE2D(_Weather,sampler_Weather,i.uv.xy*6).g;
                        half scatter = saturate(dot(n,key)*.46+.53);
                        color += half3(.09,.035,.022)*base*(1-fill)*scatter;
                        color *= 1+(pore-.5)*.22;
                        color += pow(saturate(dot(n,h)),58)*(.023+.089*oil)*(1-.64*_Mountain);
                        color += half3(.08,.035,.015)*rim*scatter;
                    }
                    if (index == 16 || index == 1)
                    {
                        half strand = SAMPLE_TEXTURE2D(_Weather,sampler_Weather,i.uv.zw*float2(4,.72)).g;
                        color += half3(.042,.034,.031)*strand*(rim+spec);
                    }
                    if (index == 7) color += half3(.03,.31,.42);
                    color += half3(.09,.10,.082)*fabric*rim;
                    color *= lerp(half3(.43,.38,.355),half3(1,1,1),i.ao);
                    color += half3(.034,.013,.009)*skin*saturate(1-fill)*i.ao;
                }
                if(_Mountain>.5) {
                    half wet=saturate(_Squall*1.4);
                    if (_Vehicle>.5) {
                        // Staining in the recesses and a lighter edge on sun-facing panels.
                        half3 patina=SAMPLE_TEXTURE2D(_Weather,sampler_Weather,i.uv.zw*float2(1.52,.48)).rgb;
                        half grime=saturate((1-i.ao)*.91+(patina.r-.52)*.54);
                        half dust=(1-glass)*saturate(grime+.17*(1-mask.b));
                        color=lerp(color,color*half3(.63,.49,.38)+half3(.094,.06,.027),dust);
                        color+=half3(.124,.083,.052)*saturate(patina.b+mask.b-.88)*lit*(1-glass);
                        color+=glass*half3(.064,.113,.125)*pow(saturate(1-dot(n,v)),2);
                    } else {
                        half fabricWeight = ((index>=8 && index<=15)||index==30||index==29||index==22)?1:0;
                        color*=1-.12*fabricWeight;
                        color+=half3(.056,.03,.025)*skin*saturate(.61-dot(n,key))*i.ao;
                        color+=half3(.061,.049,.037)*fabricWeight*rim*(.4+.6*lit);
                    }
                    half sheen=pow(saturate(dot(n,SafeNormalize(v+sun.direction))),42);
                    color*=lerp(1,.66+.19*i.ao,_Vehicle);
                    color*=1-.15*wet;
                    color+=sheen*(.033+.18*wet)*sun.color;
                    if(_HighlandQuality>1.5) {
                        half flecks=SAMPLE_TEXTURE2D(_Weather,sampler_Weather,i.uv.zw*3.82).r;
                        color*=1+.18*(flecks-.5)*(1-skin);
                        color+=half3(.09,.059,.025)*rim*saturate(n.y)*lit;
                        // Broaden glossy highlights as fine normals recede below a pixel.
                        float variance=dot(ddx(n),ddx(n))+dot(ddy(n),ddy(n));
                        half sharpness=rcp(1+min(10.,variance*6));
                        half coat=saturate(.64*metal+.38*paint+.94*glass+.22*wet);
                        half lobe=pow(saturate(dot(n,SafeNormalize(v+sun.direction))),16+100*sharpness);
                        color+=sun.color*lit*coat*sharpness*lobe*.34;
                        color+=half3(.08,.13,.17)*coat*rim*saturate(reflect(-v,n).y)*i.ao;
                    }
                    color*=lerp(half3(1,1,1),half3(.64,.73,.91),_Moonlight);
                }
                return half4(WeatherLight(color,i.pos,n),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}