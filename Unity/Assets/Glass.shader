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
                float3 local:TEXCOORD4;
                UNITY_FOG_COORDS(3)
            };
            float _Night;
            #include "Glazing.cginc"
            interpolated vert(appdata_full v) {
                interpolated o;
                o.pos=UnityObjectToClipPos(v.vertex);o.normal=v.normal;
                o.local=v.vertex.xyz;
                o.view=ObjSpaceViewDir(v.vertex);o.uv=v.texcoord.xy;o.tint=v.color;
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            float4 _PaneHoles[4];
            float _PaneCount;
            // All distances are tile-local metres, identical to the swept shell.
            // Angular spokes and discontinuous cross cracks fade below a pixel.
            float fracture(float3 p,float3 n,float pixel) {
                float3 axis=abs(n.y)>.94?float3(1,0,0):float3(0,1,0);
                float3 u=normalize(cross(n,axis)),v=cross(n,u);
                float crackMask=0;
                [unroll] for(int k=0;k<4;k++){
                    if(k>=_PaneCount)break;
                    float4 hole=_PaneHoles[k];
                    float3 d=p-hole.xyz;
                    float d2=dot(d,d);
                    if(d2>hole.w*hole.w*8.41)continue;
                    // Both hulls match GlassBreaks.MakeSlabs, including the
                    // per-hit rotation. A sharp notch can cross triangle edges.
                    float3 e=d;
                    if(k>=2)e=float3(e.z,e.y,-e.x);
                    if(k==1 || k==3)e=e.yzx;
                    float3 c0=float3(dot(e,float3(.8,.6,0)),dot(e,float3(-.48,.64,.6)),dot(e,float3(.36,-.48,.8)));
                    float3 c1=float3(dot(e,float3(-.36,.8,.48)),dot(e,float3(.8,0,.6)),dot(e,float3(.48,.6,-.64)));
                    float reach=1e6;
                    [unroll] for(int j=0;j<2;j++){
                        float3 q=j==0?c0:c1;
                        float3 slab=max(q/float3(.76,.52,.68),-q/float3(.49,.71,.56));
                        reach=min(reach,max(max(slab.x,max(slab.y,slab.z)),dot(abs(q),float3(1,1,1))/1.34));
                    }
                    clip(reach-hole.w);
                    float r=reach/hole.w;
                    float a=atan2(dot(d,v),dot(d,u))*0.15915494+.5;
                    float wedge=floor(a*19);
                    float seed=frac((wedge+17.13+k*6.1)*(wedge+2.57)*.4719);
                    float t=frac(a*19);
                    // Short straight fractures at changing angles. Let unequal
                    // spokes fork and stop at different junctions.
                    float bend=(abs(frac(r*(1.87+seed)+seed)-.5)-.25)*.17;
                    float spine=t-(.26+.45*seed)+bend;
                    float ray=abs(spine)*r*.33;
                    float fork=abs(spine-(r-1.18-seed*.37)*(.65+seed))*r*.33;
                    if(r>1.18+seed*.37 && r<1.46+seed*.52)ray=min(ray,fork);
                    float crossR=r+spine*(.21-seed*.43)+.055*abs(spine);
                    float ring=abs(crossR-(1.08+seed*.35));
                    if(seed>.35)ring=min(ring,abs(crossR-(1.36+seed*.31)));
                    float width=max(.0025,pixel*.78);
                    float branch=min(ray,ring);
                    float vein=1-smoothstep(.002,.002+width,branch*hole.w);
                    // Keep the physical opening exact. The annulus around it
                    // is a row of chipped facets with uneven triangular tips.
                    float tooth=max(0,1-abs(spine)*4.5);
                    float edge=(r-1)*hole.w;
                    float bevel=min(.13,hole.w*.17)*tooth*(.36+seed);
                    float rim=1-smoothstep(.002,.012+width,edge);
                    rim=max(rim,(.42+seed*.51)*(1-smoothstep(bevel,bevel+width,edge)));
                    float fade=1-smoothstep(1.16+seed*.45,1.74+seed*1.12,r);
                    crackMask=max(crackMask,max(rim,vein*fade)*saturate(.027/width));
                }
                return crackMask;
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
                [branch] if(_PaneCount>.5){
                    float crack=fracture(i.local,N,length(fwidth(i.local)));
                    color.rgb=lerp(color.rgb,sky*.68+tint*lerp(.52,.33,_Night),crack);
                    color.a=lerp(color.a,.92,crack);
                }
                UNITY_APPLY_FOG(i.fogCoord,color);
                return color;
            }
            ENDCG
        }
    }
}
