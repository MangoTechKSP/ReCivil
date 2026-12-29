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
            float _Night;
            #include "Glazing.cginc"
            interpolated vert(appdata_full v) {
                interpolated o;
                o.pos=UnityObjectToClipPos(v.vertex);o.normal=v.normal;
                o.view=ObjSpaceViewDir(v.vertex);o.uv=v.texcoord.xy;o.tint=v.color;
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            fixed4 frag(interpolated i):SV_Target {
                float3 N=normalize(i.normal),V=normalize(i.view);
                float facing=saturate(abs(dot(N,V)));
                float fresnel=.046+.954*pow(1-facing,5);
                float3 R=rcSharedRay(reflect(-V,N));
                float2 env=rcSkyUV(R);
                float2 width=fwidth(i.uv)/float2(2.1,3.4);
                float3 sky=reflected(R,env,.29+.58*rcDistant(width));
                float joint=rcStripe(i.uv.x/3,.010,fwidth(i.uv.x)/3);
                float3 tint=i.tint.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    tint=GammaToLinearSpace(tint);
                #endif
                // The backing lobby and crown are real mesh. A lit interior
                // shows through face-on, while edge views catch the skyline.
                float body=lerp(.30,.17,_Night);
                float opacity=lerp(body,.95,fresnel);
                float3 pane=sky*lerp(.76,1.03,fresnel)+tint*lerp(.17,.035,_Night);
                half4 color=half4(lerp(pane,pane*.6+tint*.15,joint),saturate(opacity+joint*.16));
                UNITY_APPLY_FOG(i.fogCoord,color);
                return color;
            }
            ENDCG
        }
    }
}
