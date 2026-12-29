Shader "ReCivil/Probe" {
    Properties {
        _Missing ("Removed buildings",2D)="black"{}
        _HasDamage ("Damage",Float)=0
    }
    SubShader {
        Pass {
            Cull Off ZWrite On ZTest LEqual
            CGPROGRAM
            #pragma target 4.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Facade.cginc"
            sampler2D _Missing;
            float _HasDamage, _Side, _Night, _Intensity;
            float4 _TaipeiGlow;
            struct data {
                float4 pos:SV_POSITION;
                float4 uv:TEXCOORD0;
                float4 tint:COLOR;
                float3 delta:TEXCOORD1;
            };
            data vert(appdata_full v){
                data o;
                float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.delta=p;
                float3 r;
                if(_Side<.5) r=float3(-p.z,p.y,p.x);
                else if(_Side<1.5)r=float3(p.z,p.y,-p.x);
                else if(_Side<2.5)r=float3(p.x,-p.z,p.y);
                else if(_Side<3.5)r=float3(p.x,p.z,-p.y);
                else if(_Side<4.5)r=p;
                else r=float3(-p.x,p.y,-p.z);
                const float n=38.0,f=1900.0;
                o.pos=float4(r.xy,(r.z-n)*f/(f-n),r.z);
                #if defined(UNITY_REVERSED_Z)
                    o.pos.z=o.pos.w-o.pos.z;
                #endif
                if(_HasDamage>.5){
                    float k=_HasDamage>1.5?v.texcoord2.x:v.texcoord1.y;
                    float2 st=(float2(fmod(k,256),floor(k/256))+.5)/256;
                    if(tex2Dlod(_Missing,float4(st,0,0)).r>.5)o.pos=float4(0,0,-1,-1);
                }
                o.uv=float4(v.texcoord.xy,v.texcoord1.xy);
                o.tint=v.color;
                o.tint.rgb*=.57+.32*saturate(dot(UnityObjectToWorldNormal(v.normal),float3(.38,.8,-.46)));
                return o;
            }
            half4 frag(data i):SV_Target {
                half3 rgb=i.tint.rgb;
                float kind=round(i.uv.z);
                float2 pitch=(kind==3 || kind==4)?float2(1.65,3.9):
                    (kind==48?float2(3,3):(kind==47?float2(2.1,3.4):float2(2.6,3.6)));
                float2 cell=i.uv.xy/pitch;
                float2 fw=fwidth(cell);
                float lit=step(.64,frac(dot(floor(cell),float2(.2314,.7431))+round(i.uv.w)*.73));
                float win=rcStripe(cell.x-.5,.73,fw.x)*rcStripe(cell.y-.5,.73,fw.y);
                float fade=rcDistant(fw);
                float3 light=0;
                if(kind==5 || kind==31 || kind==50)light=i.tint.rgb;
                else if((kind>0 && kind<=4)||kind==25||kind==28)light=float3(1,.71,.43)*win*lerp(lit,.36,fade);
                else if(kind==44 || kind==47 || kind==48 || kind==49)light=float3(.81,.87,.93)*win*lerp(lit,.36,fade);
                else if(kind==51)light=_TaipeiGlow.rgb*1.23;
                else if(kind==52)light=float3(.33,.55,.58);
                else if(kind==53 || kind==54)light=float3(.16,.35,.46);
                else if(kind==32)light=i.tint.rgb*float3(.15,.41,.84)*.78;
                else if(kind==29 || kind==30)light=float3(1,.88,.68)*(kind==29?.41:.79);
                rgb=lerp(rgb*(1-.31*win),rgb*.135+light*.87*_Intensity*i.tint.a,_Night);
                #ifndef UNITY_COLORSPACE_GAMMA
                    rgb=GammaToLinearSpace(rgb);
                #endif
                return half4(rgb,1-smoothstep(950,1880,length(i.delta)));
            }
            ENDCG
        }
    }
}
