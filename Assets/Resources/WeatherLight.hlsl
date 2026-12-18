#ifndef LAC_HONG_WEATHERLIGHT
#define LAC_HONG_WEATHERLIGHT
float4 _ImpactLight;
float4 _WeatherLight; // rain, mist, discharge, night
half3 WeatherLight(half3 c,float3 p,half3 normal)
{
    float3 delta=_ImpactLight.xyz-p;
    float r2=dot(delta,delta);
    half facing=saturate(dot(normal,delta*rsqrt(r2+.01)));
    half burn=_ImpactLight.w*(.31+.98*facing)*saturate(1-r2*.17)/(1+r2*1.1);
    c+=half3(1.48,.46,.082)*burn;
    half wet=_WeatherLight.x;
    half3 view=SafeNormalize(GetWorldSpaceViewDir(p));
    half3 h=SafeNormalize(view+half3(.34,.88,.32));
    half rim=1-saturate(dot(normal,view));
    c+=half3(.54,.77,1.)*wet*(.48*pow(saturate(dot(h,normal)),43)+.081*rim*rim);
    c+=half3(.42,.66,1.)*_WeatherLight.z*(.25+.38*saturate(normal.y)+rim*.57);
    float range=length(_WorldSpaceCameraPos-p);
    half veil=_WeatherLight.y*(.055+.31*smoothstep(4.,27.,range))*saturate(1.-.27*p.y);
    return lerp(c,lerp(half3(.46,.56,.6),half3(.105,.19,.29),_WeatherLight.w),veil);
}
#endif
