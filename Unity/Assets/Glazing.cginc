#ifndef RECIVIL_GLAZING_INCLUDED
#define RECIVIL_GLAZING_INCLUDED
// Sky history, the offline panorama and the local probe share one direction.
// Use the shorter longitude difference across the back of the panorama.
sampler2D _Skyline, _SkySeen;
samplerCUBE _District;
float _UseDistrict, _UseSky;
float4x4 _DistrictWorldToLocal;
float2 rcSkyUV(float3 ray){
    return float2(atan2(ray.x,ray.z)*.15915494+.5,asin(clamp(ray.y,-.99999,.99999))*.31830989+.5);
}
// Rotated terminals, animated gantries and their neighbours must agree on
// the position of the sun and the azimuth of a cloud or nearby silhouette.
float3 rcSharedRay(float3 objectRay){
    float3 direction=objectRay;
    if(max(_UseSky,_UseDistrict)>.5){
        float3 worldRay=mul((float3x3)unity_ObjectToWorld,objectRay);
        float3 localRay=mul((float3x3)_DistrictWorldToLocal,worldRay);
        float length2=dot(localRay,localRay);
        // A newly allocated material may not have its first probe frame.
        // Retain the panorama direction until the basis is usable.
        if(length2>1e-8)direction=localRay*rsqrt(max(length2,1e-8));
    }
    return direction;
}
float3 reflected(float3 ray,float2 uv,float roughness){
    float2 gx=ddx(uv),gy=ddy(uv);
    gx.x-=round(gx.x);gy.x-=round(gy.x);
    float blur=exp2(.56+roughness);
    float3 sky=tex2Dgrad(_Skyline,uv,gx*blur,gy*blur).rgb*lerp(1,.068,_Night);
    if(_UseSky>.5){
        half4 observed=tex2Dlod(_SkySeen,float4(frac(uv.x),saturate(uv.y),0,0));
        sky=lerp(sky,observed.rgb,saturate(observed.a));
    }
    if(_UseDistrict>.5){
        float4 scene=texCUBElod(_District,float4(ray,roughness));
        // The alpha channel falls off with probe distance. Preserve the sky
        // in uncovered directions instead of treating cleared texels as black.
        sky=lerp(sky,scene.rgb,saturate(scene.a*1.15)*.92);
    }
    return sky;
}
#endif
