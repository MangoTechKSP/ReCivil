Shader "ReCivil/PreviewSky" {
 Properties { _Skyline("Sky",2D)="gray"{} }
 SubShader {
 Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
 sampler2D _Skyline;
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.dir=v.vertex.xyz;return o;}
 float4 frag(v2f i):SV_Target{
    float3 r=normalize(i.dir);
    float2 env=float2(atan2(r.x,r.z)*.159155+.5,.68+asin(max(r.y,0))*.19);
    float3 sky=tex2D(_Skyline,env).rgb;
    return float4(lerp(float3(.72,.79,.85),sky,smoothstep(-.045,.24,r.y)),1);
 }
 ENDCG
 }
 }
}
