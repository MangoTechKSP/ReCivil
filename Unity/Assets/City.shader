Shader "ReCivil/City"
{
    Properties {
        [HideInInspector] _RCWeather ("Snow sources",Vector)=(0,0,0,0)
        [HideInInspector] _RCChart ("Local weather",2D)="black"{}
        [HideInInspector] _RCSheet ("Global snow",2D)="black"{}
        _Night ("Night",Range(0,1))=0
        [NoScaleOffset] _Missing ("Damaged houses",2D)="black"{}
        _HasDamage ("Damage enabled",Float)=0
        _Intensity ("Light gain",Range(0,4))=1
        _Curtain ("Curtain wall",2D)="white"{}
        _Apartment ("Apartments",2D)="white"{}
        _Classic ("Masonry",2D)="white"{}
        _Roof ("Roof",2D)="white"{}
        _UseSky ("Observed sky enabled",Float)=0
        _SkySeen ("Observed sky",2D)="black"{}
        _UseDistrict ("District lighting",Float)=0
        _District ("Street reflection",Cube)=""{}
        _Skyline ("City reflection",2D)="gray"{}
        _Tree ("Tree canopy",2D)="white"{}
        _Lawn ("Lawn",2D)="white"{}
    }
    SubShader {
        Tags { "ReCivilShader"="City" "RenderType"="Opaque" "Queue"="Geometry+4" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow vertex:vert
        #pragma target 4.0
        #pragma multi_compile_instancing
        #pragma instancing_options assumeuniformscaling
        #include "UnityCG.cginc"
        #include "Snow.cginc"
        #include "Facade.cginc"
        struct Input {
            float4 tint : COLOR;
            float4 coords;
            float3 worldNormal;
            float3 worldPos;
            float3 local;
            half2 powder;
        };
        half _Night,_Intensity;
        float _HasDamage;
        sampler2D _Missing;
        UNITY_DECLARE_TEX2D(_Curtain);
        UNITY_DECLARE_TEX2D_NOSAMPLER(_Classic);
        UNITY_DECLARE_TEX2D_NOSAMPLER(_Apartment);
        UNITY_DECLARE_TEX2D_NOSAMPLER(_Roof);
        UNITY_DECLARE_TEX2D_NOSAMPLER(_Lawn);
        sampler2D _Skyline, _Tree;
        samplerCUBE _District;
        float _UseDistrict, _UseSky;
        sampler2D _SkySeen;
        float3 reflected(float3 ray,float2 uv,float roughness){
            float3 sky=tex2Dbias(_Skyline,float4(uv,0,.6+roughness)).rgb*lerp(1,.068,_Night);
            if(_UseSky>.5){
                half4 actual=tex2Dlod(_SkySeen,float4(uv,0,0));
                sky=lerp(sky,actual.rgb,saturate(actual.a));
            }
            if(_UseDistrict>.5){
                float4 scene=texCUBElod(_District,float4(ray,roughness));
                sky=lerp(sky,scene.rgb,saturate(scene.a*1.21)*.89);
            }
            return sky;
        }
        #define ATLAS(tex,coord) UNITY_SAMPLE_TEX2D_SAMPLER(tex,_Curtain,coord)
        #ifdef UNITY_SEPARATE_TEXTURE_SAMPLER
            #define RC_WALL(tex,uv,dx,dy) tex.SampleGrad(sampler_Curtain,uv,dx,dy)
        #else
            #define RC_WALL(tex,uv,dx,dy) tex2Dgrad(tex,uv,dx,dy)
        #endif
        float noise21(float2 p) {
            float3 p3=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
            p3+=dot(p3,p3.yzx+33.33);
            return frac((p3.x+p3.y)*p3.z);
        }
        void vert(inout appdata_full v,out Input o) {
            UNITY_INITIALIZE_OUTPUT(Input,o);
            o.tint=v.color;
            o.local=v.vertex.xyz;
            float style=v.texcoord1.x;
            // Loft caps use style zero. Exclude glazing, lights, roads, pools
            // and vertical surfaces before reading the local weather chart.
            if(v.normal.y>.38 && (style==0 || style==6 || style==15 || style==17 || style==19 || style==32))
                o.powder=half2(settledSnow(v.vertex.xyz),v.normal.y);
            o.coords=float4(v.texcoord.xy,v.texcoord1.xy);
            if(_HasDamage>.5){
                float key=v.texcoord1.y;
                float2 lookup=(float2(fmod(key,256),floor(key/256))+.5)/256;
                if(tex2Dlod(_Missing,float4(lookup,0,0)).r>.5)v.vertex.xyz=0;
            }
            if(v.texcoord1.x>10.5 && v.texcoord1.x<13.5) {
                float phase=dot(mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz,float3(.015,.013,.01));
                float sway=sin(v.vertex.z+phase+_Time.y*1.9)+.3*sin(v.vertex.x+_Time.y*4);
                v.vertex.x+=sway*min(.115,v.vertex.y*(v.texcoord1.x>11.5?.13:.009));
            }
        }
        float driftNoise(float2 p){
            float2 f=frac(p),b=floor(p);
            f=f*f*(3-2*f);
            return lerp(lerp(noise21(b),noise21(b+float2(1,0)),f.x),
                        lerp(noise21(b+float2(0,1)),noise21(b+1),f.x),f.y);
        }
        void roofSnow(Input i,inout SurfaceOutputStandard o){
            UNITY_BRANCH if(i.powder.x>.001){
                float2 p=i.local.xz+float2(.31,.78)*i.local.y;
                half pile=driftNoise(p*float2(.34,.19))*.67+driftNoise(p*1.73)*.33;
                half depth=i.powder.x*smoothstep(.38,.94,i.powder.y);
                half mask=smoothstep(.09,.68,depth+(pile-.5)*.94)*smoothstep(0,.15,depth);
                half3 dust=half3(.78,.86,.94)*(.87+.13*pile);
                o.Albedo=lerp(o.Albedo,dust,mask);
                o.Smoothness=lerp(o.Smoothness,.19,mask);
                o.Metallic*=1-mask;
            }
        }
        void surf(Input i,inout SurfaceOutputStandard o) {
            float2 p=i.coords.xy;
            float kind=round(i.coords.z),seed=i.coords.w;
            half3 base=i.tint.rgb;
            #ifndef UNITY_COLORSPACE_GAMMA
                base=GammaToLinearSpace(base);
            #endif
            o.Albedo=base;
            o.Smoothness=.12;
            o.Occlusion=1;
            float night=_Night*_Intensity;
            float3 V=normalize(_WorldSpaceCameraPos-i.worldPos);
            float3 N=normalize(i.worldNormal);
            float edgeF=pow(1-saturate(abs(dot(N,V))),4);
            float3 R=mul((float3x3)unity_WorldToObject,reflect(-V,N));
            float2 env=float2(atan2(R.x,R.z)*.159155+.5,asin(clamp(R.y,-.999,.999))*.31831+.5);
            UNITY_BRANCH if(kind==33) {
                // The PAPI lamp threshold is a tangent, stored independently on each housing.
                float3 localRay=mul((float3x3)unity_WorldToObject,V);
                float slope=localRay.y/max(.0001,length(localRay.xz));
                float white=smoothstep(seed-.00045,seed+.00045,slope);
                float visible=smoothstep(.90,.97,dot(N,V));
                half3 lamp=lerp(half3(1,.008,.002),half3(1,.96,.87),white);
                o.Albedo=lamp*.32;
                o.Emission=lamp*visible*(1.35+.9*night);
                return;
            }
            UNITY_BRANCH if(kind==32) {
                // ETFE cells reflect the local sky above a diffuse blue membrane.
                // UV y starts at the seam on each of the inflated triangular faces.
                float seam=1-smoothstep(0,.17+fwidth(p.y),p.y);
                o.Albedo=base*(.79+.09*seam);
                o.Smoothness=.61;
                o.Metallic=.19;
                o.Emission=reflected(R,env,.9)*(.235+.42*edgeF);
                o.Emission+=night*base*float3(.15,.41,.84)*(.62+.33*seam);
                roofSnow(i,o);
                return;
            }
            if(kind==28 || kind==29 || kind==30) {
                // Jin Mao. Keep the steel brise-soleil independent of the office
                // glass. Each horizontal louvre integrates to a stable area.
                float3 sky=reflected(R,env,.56);
                if(kind==28){
                    float upper=smoothstep(339,352,p.y);
                    float2 bay=p/float2(1.46,3.99);
                    float2 fw=fwidth(bay);
                    float rails=rcStripe(bay.y*4,.132,fw.y*4);
                    float piers=rcStripe(bay.x,.142,fw.x);
                    float floorBar=rcStripe(bay.y,.104,fw.y);
                    float frame=1-(1-piers)*(1-rails)*(1-floorBar);
                    float3 trim=lerp(float3(.62,.65,.68),float3(.87,.86,.79),max(upper,piers));
                    float shade=noise21(floor(bay)+11);
                    float fade=rcDistant(fw);
                    float lit=lerp(step(.762,shade),.238,fade);
                    float3 interior=base*lerp(.58+.14*shade,.65,fade);
                    o.Albedo=lerp(interior,trim,frame);
                    o.Emission=sky*(.35+edgeF*.38)*(1-.57*frame);
                    o.Emission+=night*(float3(1,.79,.51)*lit*.53*(1-frame)+
                        float3(1,.88,.68)*frame*(.11+upper*1.15));
                    o.Metallic=.32;o.Smoothness=.58;
                } else {
                    float joint=rcStripe(p.y/(kind==29?.94:1.28),.07,fwidth(p.y)/(kind==29?.94:1.28));
                    o.Albedo=base*(1-.57*joint);
                    o.Emission=sky*.23+night*float3(1,.89,.71)*(kind==29?.41:.79)*(1-.72*joint);
                    o.Metallic=.48;o.Smoothness=.63;
                }
                return;
            }
            if(kind==31){
                // Limestone floodlighting on the upper Empire State setbacks.
                float directional=.68+.19*N.y+.13*abs(dot(N,float3(.72,0,.69)));
                float veins=rcStripe(p.y/.81,.04,fwidth(p.y)/.81);
                o.Emission=base*night*directional*(1-.13*veins);
                o.Smoothness=.34;
                return;
            }
            if(kind==27) {
                float3 look=mul((float3x3)unity_WorldToObject,V);
                float2 ray=float2(-.872*look.x+.489*look.z,.489*look.x+.872*look.z)/max(.02,look.y);
                float2 side=(30.5-sign(ray)*p)/max(abs(ray),.0001);
                float depth=min(side.x,side.y);
                float2 hit=p+ray*min(depth,9.14);
                float foam=.51+.38*noise21(floor(float2(side.x<side.y?hit.y:hit.x,depth*1.25-_Time.y*4)*float2(5,1)));
                float fall=step(depth,9.14);
                float drain=smoothstep(8.75,9.25,max(abs(hit.x),abs(hit.y)));
                o.Albedo=lerp(base*.42*drain,base*(.89+foam),fall);
                o.Emission=reflected(R,env,1.05)*(.14+.16*edgeF)*drain*(1-fall);
                o.Emission+=float3(.67,.77,.72)*foam*fall*lerp(.37,.23,_Night);
                o.Emission+=float3(.96,.69,.39)*night*fall*(.14+.19*foam);
                o.Smoothness=.62;
                return;
            }
            if(kind==25 || kind==26) {
                float2 bay=p/float2(1.06,3.68);
                float2 fw=fwidth(bay);
                float rib=rcStripe(bay.x,.43,fw.x);
                float ledge=rcStripe(bay.y,.18,fw.y);
                float pane=(1-rib)*(1-.63*ledge);
                float lit=step(.59,noise21(floor(bay/float2(4,1))+round(seed)));
                o.Albedo=kind==25?lerp(base*.87,float3(.15,.2,.24),pane):base*(.67+.72*rib);
                o.Emission=reflected(R,env,.85)*.26*pane+
                    (kind==25?night*pane*lerp(lit,.41,rcDistant(fw/float2(4,1))):0)*float3(.96,.74,.47);
                o.Smoothness=.37+pane*.21;
                return;
            }
            if(kind>=1 && kind<=4) {
                // Perspective interpolation can nudge a constant lot ID below
                // a tile boundary. Round before fmod so neighbouring fragments
                // sample the same mip level even at an exact atlas wrap.
                seed=round(seed);
                bool glass=kind>=3;
                float2 cell=p/float2(kind==1?2.9:kind==2?2.55:1.65,glass?3.9:3.25);
                float2 dx=ddx(cell),dy=ddy(cell);
                float2 fw=abs(dx)+abs(dy);
                float2 span=glass?float2(.942,kind==4?.684:.908):float2(kind==1?.546:.64,.646);
                float win=rcStripe(cell.x-.5,span.x,fw.x)-.74*rcStripe(cell.x-.5,.033,fw.x);
                float pane=saturate(win)*rcStripe(cell.y-.5,span.y,fw.y);
                float2 idx=floor(cell);
                float farBlend=rcDistant(fw);
                float h=noise21(idx+seed), row=noise21(float2(seed,idx.y));
                float2 distort=(frac(cell)-.5)*.006+(float2(h,row)-.5)*.004;
                float3 reflection=reflected(R+float3(distort.x,distort.y,0)*(1-farBlend),env+distort*(1-farBlend),glass?.35:1.1);
                // The baked blinds and mullions can beat against the analytic
                // window pattern even when the procedural frames are filtered.
                // Widen the mip footprint only on the undersampled axis.
                // Differentiate before adding the per-building atlas offset.
                float2 period=glass?float2(14,5.22):(kind==1?float2(8,5.44):float2(6,4.77));
                float2 spread=(1+1.2*smoothstep(.16,.53,fw))/period;
                dx*=spread;dy*=spread;
                if(glass) {
                    float2 facade=(cell+float2(fmod(abs(seed),14),0))/period;
                    float3 sheet=RC_WALL(_Curtain,facade,dx,dy).rgb;
                    float3 tint=lerp(1,base*1.76,.78);
                    o.Albedo=sheet*tint*(.62+.04*lerp(row,.5,rcDistant(fw.yy)))*lerp(.72,1,pane);
                    o.Emission=reflection*tint*(.39+.44*edgeF)*(.26+.74*pane);
                } else {
                    float3 wall;
                    float2 facade=(cell+float2(fmod(seed,period.x),0))/period;
                    facade.y+=kind==1?.075:.146;
                    if(kind==1)wall=RC_WALL(_Apartment,facade,dx,dy).rgb;
                    else wall=RC_WALL(_Classic,facade,dx,dy).rgb;
                    o.Albedo=wall*lerp(1,base*1.48,.81);
                    o.Emission=reflection*pane*(.16+.26*edgeF);
                }
                o.Metallic=pane*.34;
                o.Smoothness=lerp(.18,.68,pane);
                float office=noise21(floor(idx/float2(4,1))+seed);
                float lit=step(glass?.54:.68,h*.45+office*.55+row*.12)*step(.12,row);
                // Warm homes, mixed warm offices and a few cooler suites. Blend
                // unresolved occupancy separately from the geometric coverage.
                float suite=frac(.47*row+.53*office+seed*.075);
                float3 lamp=lerp(float3(1,.59,.285),float3(1,.84,.63),glass?suite:suite*.7);
                lamp=lerp(lamp,float3(.88,.93,1),smoothstep(.86,.95,suite)*(glass?1:.22));
                float shade=.68+.32*smoothstep(h*.6-.5*fw.y-.001,h*.6+.5*fw.y+.001,frac(cell.y));
                float3 distant=glass?float3(.292,.215,.144):float3(.132,.09,.052);
                // A window can be smaller than a pixel while its two-bay
                // suite and the floor above remain legible. Integrate suite
                // occupancy at the projected pixel bounds before fading to
                // the city mean. Use the same building seed as the close view.
                float2 groupFW=fw/float2(2,1);
                float groupWeight=1-smoothstep(.26,.78,max(groupFW.x,groupFW.y));
                UNITY_BRANCH if(night>.001 && farBlend*groupWeight>.001){
                    float2 suiteUV=cell/float2(2,1)-.5;
                    float2 group=floor(suiteUV)+seed;
                    float2 mix=saturate((frac(suiteUV)-.5)/max(.075,groupFW*1.26)+.5);
                    float occupied=lerp(lerp(noise21(group),noise21(group+float2(1,0)),mix.x),
                                        lerp(noise21(group+float2(0,1)),noise21(group+1),mix.x),mix.y);
                    distant*=1+(occupied-.5)*groupWeight*.94;
                }
                o.Emission+=night*pane*lerp(lamp*lit*shade*(.46+.59*row),distant,farBlend);
                o.Occlusion=lerp(.54,1,smoothstep(-.4,6,p.y));
            } else if(kind==5) {
                o.Emission=base*night*1.42;o.Smoothness=.45;
            } else if(kind==6) {
                o.Albedo=ATLAS(_Roof,i.local.xz/26).rgb*(base*1.7+.16);
            } else if(kind==7) {
                float x=abs(p.x-.5);
                float2 fw=fwidth(p);
                float e=.012+.5*fw.x;
                float edge=smoothstep(.439-e,.439+e,x);
                float stripe=rcStripe(x-.41,.02,fw.x);
                float lanes=max(1,round(seed));
                float dash=rcStripe(p.x*lanes,min(.019*lanes,.35),fw.x*lanes)*rcStripe(p.y/7-.8,.4,fw.y/7);
                float clear=1-smoothstep(.08,.42,fw.x);
                float grain=ATLAS(_Roof,float2(p.x*.23,p.y*.025)).r;
                o.Albedo=lerp(base*(.6+grain*.82),float3(.51,.49,.44),edge*.6);
                if(seed>0)o.Albedo=lerp(o.Albedo,float3(.85,.83,.72),clear*max(stripe,dash));
                o.Emission=night*half3(1,.665,.345)*i.tint.a*(.08+.65*o.Albedo)*(.48+.52*saturate(4*p.x*(1-p.x)));
            } else if(kind==8) {
                float2 block=p/float2(1.6,.74);
                float distant=rcDistant(fwidth(block));
                block.x+=floor(block.y)*.5;
                o.Albedo*=.88+.12*lerp(noise21(floor(block)),.5,distant);
                o.Emission=night*base*.19;
            } else if(kind==9) {
                o.Albedo*=.48;o.Smoothness=.72;
                o.Emission=night*float3(.82,.52,.24)*.57+reflected(R,env,.55)*(.34+edgeF*.4);
            } else if(kind==14) {
                float4 leaf=tex2D(_Tree,p);clip(leaf.a-.38);
                o.Albedo=leaf.rgb*base*.8;
                o.Emission=leaf.rgb*base*.21*(1-_Night);
            } else if(kind==15) {
                float2 stone=p*float2(.7,1.6);
                float2 fw=fwidth(stone);
                stone.x+=.5*fmod(floor(stone.y),2);
                float joint=rcJoint(stone,fw,.018);
                o.Albedo=base*(.97+.05*lerp(noise21(floor(stone)),.5,rcDistant(fw))-.14*lerp(joint,.036,rcDistant(fw.yy)));
            } else if(kind==16 || kind==18) {
                float2 panel=p/(kind==16?float2(1.08,1.84):float2(2.1,3.4));
                float strip=rcJoint(panel,fwidth(panel),.014);
                o.Albedo=lerp(base,float3(.65,.68,.72),strip*.67);
                o.Emission=reflected(R,env,.45)*(kind==16?.17:.47);
                o.Metallic=.36;o.Smoothness=.63;
            } else if(kind==17) {
                float2 grooves=p*float2(9,.3);
                o.Albedo=base*(.88+.11*lerp(noise21(floor(grooves)),.5,rcDistant(fwidth(grooves))));
            } else if(kind==19) {
                o.Albedo=ATLAS(_Lawn,i.local.xz/23).rgb*base;
            } else if(kind>=11) {
                float tuft=noise21(floor(p*8));
                if(kind==13) {
                    float2 q=p/float2(1.58,1.93)-.5;
                    clip(.45-dot(q,q)*1.7+.44*(tuft-.52)+.25*(noise21(floor(p*19))-.5));
                }
                o.Albedo*=.68+.46*tuft+.15*noise21(floor(p*2.5));
                o.Smoothness=.035;
            }
            roofSnow(i,o);
        }
        ENDCG
    }
    Fallback "Diffuse"
}
