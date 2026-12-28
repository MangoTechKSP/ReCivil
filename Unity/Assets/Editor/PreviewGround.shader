Shader "ReCivil/PreviewGround" {
 Properties { _MainTex("Land mask", 2D)="white"{} _Grass("Grass",2D)="white"{} _Concrete("Concrete",2D)="white"{} _Winter("Preview winter",float)=0 _Sand("Sand",float)=0 }
 SubShader {
  Tags {"RenderType"="Opaque"}
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows addshadow
  #pragma target 3.0
  sampler2D _MainTex,_Grass,_Concrete;
  float _Sand,_Winter;
  struct Input {float2 uv_MainTex;float3 worldPos;};
  void surf(Input i,inout SurfaceOutputStandard o) {
    float3 zones=tex2D(_MainTex,i.uv_MainTex).rgb;
    float2 p=i.worldPos.xz;
    float3 g=tex2D(_Grass,p/24).rgb;
    float3 large=tex2D(_Grass,p/147).rgb;
    // The only concrete texture is a rooftop atlas with vents. Sample a
    // coarse mip for the editor terrain, retaining the broad surface tint.
    float3 pavement=tex2Dbias(_Concrete,float4(p/65,0,4.8)).rgb;
    float3 water=float3(.16,.29,.36)*(.79+.35*g.y);
    g=lerp(g,large,.45)*float3(1.1,1.0,1.23)+.022;
    float3 urban=lerp(pavement*.68+.09,float3(.67,.56,.39)*(.88+g.y*.3),_Sand);
    o.Albedo=lerp(lerp(urban,g,zones.g),water,zones.b)*lerp(1,.79,zones.r);
    o.Albedo=lerp(o.Albedo,float3(.66,.71,.78)*(.79+.29*g.y),_Winter*(1-zones.b)*(.81+.15*zones.g));
    o.Smoothness=.04+.42*zones.b;
  }
  ENDCG
 }
}
