Shader "ReCivil/Transport" {
    Properties {
        _Auto ("Body paint",Vector)=(0.42,0.52,0.68,1)
        _Night ("Night",Range(0,1))=0
        _Skyline ("Reflection",2D)="gray"{}
    }
    SubShader {
        Tags {"ReCivilShader"="Fleet" "RenderType"="Opaque" "Queue"="Geometry+5"}
        Cull Off
        Pass {
            Tags {"LightMode"="ForwardBase"}
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            UNITY_INSTANCING_BUFFER_START(Vehicles)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Auto)
            UNITY_INSTANCING_BUFFER_END(Vehicles)
            sampler2D _Skyline;
            half _Night;
            struct Output {
                float4 pos:SV_POSITION;
                half3 tint:COLOR0;
                float3 local:TEXCOORD0;
                half3 normal:TEXCOORD1;
                float3 view:TEXCOORD2;
                float3 refl:TEXCOORD3;
                UNITY_FOG_COORDS(4)
                SHADOW_COORDS(5)
            };
            Output vert(appdata_full v){
                UNITY_SETUP_INSTANCE_ID(v);
                Output o;
                UNITY_INITIALIZE_OUTPUT(Output,o);
                o.pos=UnityObjectToClipPos(v.vertex);
                float type=v.texcoord1.x;
                o.tint=abs(type-22)<.1 ? UNITY_ACCESS_INSTANCED_PROP(Vehicles,_Auto).rgb : v.color.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.tint=GammaToLinearSpace(o.tint);
                #endif
                o.local=float3(v.vertex.yz,type);
                o.normal=UnityObjectToWorldNormal(v.normal);
                o.view=WorldSpaceViewDir(v.vertex);
                o.refl=reflect(-normalize(ObjSpaceViewDir(v.vertex)),v.normal);
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            fixed4 frag(Output i):SV_Target {
                half3 N=normalize(i.normal),V=normalize(i.view),L=normalize(_WorldSpaceLightPos0.xyz);
                half3 base=i.tint;
                half3 glow=0;
                float style=round(i.local.z);
                if(style==22 || style==24){
                    float3 R=normalize(i.refl);
                    float2 uv=float2(atan2(R.x,R.z)*.159155+.5,asin(clamp(R.y,-.999,.999))*.31831+.5);
                    half edge=pow(1-saturate(abs(dot(V,N))),4);
                    half shine=pow(saturate(dot(N,normalize(L+V))),42);
                    glow=(1-_Night)*(tex2D(_Skyline,uv).rgb*((style==22?.055:.25)+.29*edge)+shine*.28);
                    base*=style==22?.72:.27;
                }else if(style==23){
                    float2 p=i.local.xy/.33;
                    float dist=length(p);
                    float spoke=abs(sin(3.5*atan2(p.y,p.x)+.9*dist));
                    float metal=step(dist,.65)*max(step(spoke,.35),max(step(dist,.18),step(.59,dist)));
                    base=lerp(base*(.82+.12*sin(dist*96)),half3(.69,.71,.73),metal);
                }else if(style==5)glow=base*_Night*1.6;
                half direct=saturate(dot(N,L))*SHADOW_ATTENUATION(i);
                half3 ambient=max(ShadeSH9(half4(N,1)),(.15-.13*_Night).xxx);
                fixed4 result=fixed4(base*(ambient+direct*_LightColor0.rgb)+glow,1);
                UNITY_APPLY_FOG(i.fogCoord,result);
                return result;
            }
            ENDCG
        }
        Pass {
            Tags {"LightMode"="ShadowCaster"}
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            struct OutShadow {V2F_SHADOW_CASTER;};
            OutShadow vert(appdata_base v){
                UNITY_SETUP_INSTANCE_ID(v);
                OutShadow o;
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }
            float4 frag(OutShadow i):SV_Target { SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
    Fallback Off
}
