Shader "ReCivil/Glass" {
    Properties {
        _UseSky ("Observed sky enabled",Float)=0
        _SkySeen ("Observed sky",2D)="black"{}
        _UseDistrict ("District lighting",Float)=0
        _District ("Street reflection",Cube)=""{}
        _Skyline ("City reflection",2D)="gray"{}
        _Night ("Night", Range(0,1))=0
    }
    SubShader {
        Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
        ZWrite Off
        Cull Back
        Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Facade.cginc"
            struct interpolated {
                float4 pos:SV_POSITION;
                float3 normal:TEXCOORD0;
                float3 view:TEXCOORD1;
                float2 uv:TEXCOORD2;
                fixed4 tint:COLOR;
                UNITY_FOG_COORDS(3)
            };
            sampler2D _Skyline;
            samplerCUBE _District;
            float _UseDistrict, _UseSky;
        sampler2D _SkySeen;
            float _Night;
            interpolated vert(appdata_full v) {
                interpolated o;
                o.pos=UnityObjectToClipPos(v.vertex);o.normal=v.normal;
                o.view=ObjSpaceViewDir(v.vertex);o.uv=v.texcoord.xy;o.tint=v.color;
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            fixed4 frag(interpolated i):SV_Target {
                float3 N=normalize(i.normal),V=normalize(i.view);
                float fresnel=.075+.925*pow(1-saturate(dot(N,V)),5);
                float3 R=reflect(-V,N);
                float2 env=float2(atan2(R.x,R.z)*.159155+.5,asin(clamp(R.y,-.999,.999))*.31831+.5);
                float3 sky=tex2D(_Skyline,env).rgb*lerp(1,.08,_Night);
                if(_UseSky>.5){
                half4 actual=tex2Dlod(_SkySeen,float4(env,0,0));
                sky=lerp(sky,actual.rgb,saturate(actual.a));
            }
            if(_UseDistrict>.5){
                    float4 sampleCity=texCUBE(_District,R);
                    sky=lerp(sky,sampleCity.rgb,saturate(sampleCity.a*1.15)*.94);
                }
                float joint=rcStripe(i.uv.x/3,.010,fwidth(i.uv.x/3));
                fixed4 color=fixed4((sky*.91+i.tint.rgb*.09*lerp(1,.12,_Night))*lerp(.76,1.11,fresnel),saturate(.38+.61*fresnel+joint*.12));
                UNITY_APPLY_FOG(i.fogCoord,color);
                return color;
            }
            ENDCG
        }
    }
}
