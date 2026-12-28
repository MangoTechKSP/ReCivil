Shader "Hidden/CompareUrbanCoverage" {
 SubShader {
 Pass {
 ZTest Always ZWrite Off Cull Off
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #pragma target 5.0
 #include "UnityCG.cginc"
 SamplerState sampler_linear_clamp;
 float _EmissiveLightMode;
 float3 _BaseDir, _Dx, _Dy;
 #include "NightTransmission.cginc"
 float4 frag(v2f_img i) : SV_Target {
   float3 dir = normalize(_BaseDir+_Dx*(i.uv.x-.5)+_Dy*(i.uv.y-.5));
   float t = ReCivilNightTransmission(dir);
   return float4(t,t,t,1);
 }
 ENDCG
 } } }