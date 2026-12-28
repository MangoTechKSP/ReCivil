#ifndef RECIVIL_SNOW_CGINC
#define RECIVIL_SNOW_CGINC
// ReAtmo supplies the chart in camera-relative kilometres and the snow sheet
// in tilted body space. Sample per vertex so leaf pixels do not re-read either.
sampler2D _RCChart, _RCSheet;
float4 _RCWeather; // local chart, global sheet, fallback depth, mode (1 snow and shade, 2 shade only)
float4 _RCEast, _RCNorth;
float3 _RCEye, _RCRadius;
float4x4 _RCRotation;

float2 SnowOct(float3 body) {
    float2 p=body.xz / max(.0001,dot(abs(body),float3(1,1,1)));
    if(body.y<0) p=(1-abs(p.yx))*float2(p.x<0?-1:1,p.y<0?-1:1);
    return p*.5+.5;
}

// The rolling storm chart already carries scaled optical depth in alpha.
// Fetch blue and alpha together, with no CPU readback or extra map pass.
float2 surfaceWeather(float3 pos) {
    #if defined(UNITY_PASS_SHADOWCASTER)
        return 0;
    #else
        float snow=0,shade=0;
        UNITY_BRANCH if(_RCWeather.w>.5) {
            float3 km=(mul(unity_ObjectToWorld,float4(pos,1)).xyz-_RCEye)*.001;
            float distanceKm=length(km);
            float amount=_RCWeather.z;
            float fade=1-smoothstep(15,30,distanceKm);
            UNITY_BRANCH if(_RCWeather.x>.5 && fade>0) {
                float2 uv=float2(dot(km,_RCEast.xyz)+_RCEast.w,dot(km,_RCNorth.xyz)+_RCNorth.w);
                float2 extent=abs(uv-.5);
                fade*=1-smoothstep(.30,.44,max(extent.x,extent.y));
                float4 column=tex2Dlod(_RCChart,float4(saturate(uv),0,0));
                amount=column.b;
                shade=fade*smoothstep(.025,.78,column.a);
            }
            UNITY_BRANCH if(_RCWeather.w<=1.5) {
                float remote=0;
                UNITY_BRANCH if(_RCWeather.y>.5 && (fade<1 || _RCWeather.x<.5)) {
                    float3 body=mul((float3x3)_RCRotation,km+_RCRadius);
                    remote=tex2Dlod(_RCSheet,float4(SnowOct(body),0,0)).r;
                    if(_RCWeather.x<.5)fade=0;
                }
                snow=smoothstep(.018,.40,lerp(remote,amount,fade));
            }
        }
        return float2(snow,shade);
    #endif
}
float settledSnow(float3 pos) { return surfaceWeather(pos).x; }
#endif
