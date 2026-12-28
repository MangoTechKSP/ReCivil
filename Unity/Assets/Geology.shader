Shader "ReCivil/Geology"
{
    Properties {
        _Clock("Time",Float)=0
        _Night("Night",Float)=0
        _Fallout("Fallout",Float)=1
        [HideInInspector] _Depth("Depth",Float)=1
        [HideInInspector] _Src("Source",Float)=1
        [HideInInspector] _Dst("Target",Float)=0
    }
    SubShader {
        Tags { "Queue"="Geometry+13" "RenderType"="Opaque" }
        Blend [_Src] [_Dst]
        ZWrite [_Depth]
        Cull Off
        Pass {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            float _Clock,_Night,_Fallout;
            struct v2f {
                float4 pos:SV_POSITION;
                float4 data:TEXCOORD0;
                half3 tint:TEXCOORD1;
                float3 local:TEXCOORD2;
                half3 n:TEXCOORD3;
                float3 eye:TEXCOORD4;
                half alpha:TEXCOORD5;
                UNITY_FOG_COORDS(6)
            };
            v2f vert(appdata_full v){
                v2f o;
                o.data=float4(v.texcoord.xy,v.texcoord1.xy);
                o.local=v.vertex.xyz;
                o.eye=WorldSpaceViewDir(v.vertex);
                o.tint=v.color.rgb;
                o.alpha=1;
                if(o.data.z>=4 && o.data.z!=8){
                    // Dynamic normals carry parcel radius and optical density.
                    float3 eye=UnityObjectToViewPos(v.vertex.xyz);
                    eye.xy+=(v.texcoord.xy*2-1)*v.normal.x;
                    o.pos=mul(UNITY_MATRIX_P,float4(eye,1));
                    o.alpha=v.normal.y;
                    o.n=half3(0,1,0);
                }else{
                    o.pos=UnityObjectToClipPos(v.vertex);
                    o.n=UnityObjectToWorldNormal(v.normal);
                }
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            float hash(float2 p){
                float3 v=frac(p.xyx*float3(.107,.123,.093));
                v+=dot(v,v.zyx+29.71);
                return frac((v.x+v.z)*v.y);
            }
            float noise(float2 p){
                float2 a=floor(p),f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),
                            lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
            }
            float grain(float2 p){
                float2 q=mul(float2x2(1.91,-1.25,1.25,1.91),p);
                return .55*noise(p)+.3*noise(q)+.15*noise(q*2.55+4);
            }
            // Summit UVs carry surveyed elevation and an ice mask. Use a
            // warped bed coordinate plus two oblique rock projections so
            // the grain follows the strata without stretching across a face.
            half3 summit(v2f i,float3 lightDir,float ndl){
                float2 p=i.local.xz;
                float h=i.data.x;
                float bed=h+.195*p.y;
                float snow=saturate(-1-i.data.w);
                float ice=saturate(i.data.y);
                float2 q=float2(.81*p.x-.58*p.y,.58*p.x+.81*p.y);
                float warp=grain(q*.029+bed*.004);
                float2 wall=float2(q.x+.38*bed,q.y-.75*bed);
                float rubble=grain(wall*.115+2.4*warp);
                float2 planes=float2(q.y*.038,bed*.137)+float2(1.8*warp,1.2*rubble);
                float lamina=grain(planes);
                float joint=abs(frac(q.x*.079+.026*bed+.68*warp+.25*rubble)-.5);
                float lod=1-smoothstep(.45,3.8,fwidth(q.x)+fwidth(q.y));
                float split=(1-smoothstep(.015,.06+.3*fwidth(joint),joint))*lod;
                float frost=.62*warp+.38*rubble;
                float coverage=smoothstep(.36,.64,snow+.92*(frost-.5)+.34*(lamina-.5));
                // Preserve the broad tint and break the snow edge at outcrop scale.
                half3 rock=lerp(half3(.29,.28,.29),i.tint,saturate(1-1.3*snow));
                rock*=.55+.55*lamina+.39*rubble-.24*split;
                half3 firn=lerp(half3(.82,.88,.94),i.tint,saturate(2*snow-1));
                float flow=p.x<0?dot(p,float2(-.72,-.30)):dot(p,float2(.87,-.23));
                float cut=abs(frac(.037*flow+.46*warp+.16*rubble)-.5);
                float seam=(1-smoothstep(.006,.055+fwidth(cut),cut))*ice*smoothstep(.35,.65,warp);
                firn=lerp(firn,half3(.22,.43,.54),seam*.79);
                firn*=.85+.24*frost+.045*lamina;
                float3 v=normalize(i.eye);
                float glint=pow(saturate(dot(normalize(i.n),normalize(lightDir+v))),28);
                firn+=half3(.11,.13,.15)*glint*ndl;
                half3 tint=lerp(rock,firn,coverage);
                return tint*lerp(half3(.81,.89,1),half3(1,.99,.96),smoothstep(.05,.82,ndl));
            }
            fixed4 frag(v2f i):SV_Target{
                float k=round(i.data.z);
                float2 uv=i.data.xy;
                half3 rgb=i.tint;
                half alpha=i.alpha;
                float t=_Clock;
                float3 lightDir=normalize(_WorldSpaceLightPos0.xyz);
                float day=saturate(1-_Night);
                if(k==9){
                    alpha*=1-smoothstep(.15,.87,length(2*uv-1));
                    rgb*=.22+.78*day;
                }else if(k>=4 && k<8){
                    float2 q=2*uv-1;
                    float r=dot(q,q);
                    clip(1-r);
                    float2 air=q*2.5+i.data.w*23;
                    float sw=grain(air+float2(.02,-.04)*t);
                    float mist=grain(air*1.72+1.4*sw+float2(.01,.058)*t);
                    float density=saturate((.88-r)*1.6+sw*.78+mist*.69-.64);
                    alpha*=density*smoothstep(0,.42,1-r);
                    if(k==6){
                        rgb*=1.8-r;
                        alpha*=1-r;
                    }else{
                        float3 ray=mul((float3x3)UNITY_MATRIX_V,lightDir);
                        float sun=saturate(dot(ray,float3(q,sqrt(saturate(1-r))))*.5+.5);
                        rgb*=(.2+.8*day)*(.58+sun*.55+mist*.45-.22*density);
                        if(k==7)alpha*=.52+.48*noise(q*32+float2(0,t*1.7));
                    }
                }else{
                    float2 p=i.local.xz;
                    float y=i.local.y;
                    float ndl=saturate(dot(normalize(i.n),lightDir));
                    if(i.data.w<-.9){
                        rgb=summit(i,lightDir,ndl);
                    }else if(k==8){
                        float ash=grain(p*.019);
                        alpha=_Fallout*saturate((1-abs(uv.y))*2.8+ash-.76)*smoothstep(0,.08,uv.x)*
                              (1-smoothstep(.52,1,uv.x))*(.35+.42*ash);
                        rgb*=.8+.47*noise(p*.36);
                    }else if(k==3){
                        float wave=grain(p*.61+float2(t*.42,t*.26));
                        float rim=pow(1-saturate(abs(dot(normalize(i.eye),i.n))),4);
                        rgb=lerp(rgb,half3(.83,.96,1),.33*rim+.19*smoothstep(.51,.83,wave));
                    }else if(k==2){
                        float n=grain(p*.92);
                        rgb*=.69+.42*n+.19*noise(p*7);
                    }else{
                        float2 wall=float2(p.x+p.y*.66,y);
                        float seam=grain(wall*.042);
                        float2 joint=k==0?wall*float2(.058,.005):wall*float2(.042,.38);
                        float cracks=abs(frac(joint.x+.16*noise(joint)+.31*seam)-.5);
                        float weather=grain(joint+seam);
                        float band=smoothstep(.62,.84,weather);
                        float dry=1-smoothstep(.018,.056+fwidth(cracks),cracks);
                        rgb*=.71+.44*seam+.23*noise(wall*1.85)-.32*band-.19*dry;
                        if(k==1)rgb*=.79+.36*noise(float2(p.y*.03,y*.58+seam));
                    }
                    rgb*=(.23+.77*day)*(.65+.41*ndl);
                }
                fixed4 col=fixed4(rgb,alpha);
                UNITY_APPLY_FOG(i.fogCoord,col);
                return col;
            }
            ENDCG
        }
    }
}
