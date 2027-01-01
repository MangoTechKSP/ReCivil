Shader "ReCivil/City"
{
    Properties {
        [HideInInspector] _RCWeather ("Snow sources",Vector)=(0,0,0,0)
        [HideInInspector] _RCChart ("Local weather",2D)="black"{}
        [HideInInspector] _RCSheet ("Global snow",2D)="black"{}
        [HideInInspector] _TaipeiGlow ("Taipei evening colour",Vector)=(0,0,0,0)
        [HideInInspector] _PlazaQuarter ("Harbour clock",Float)=0
        _Night ("Night",Range(0,1))=0
        [NoScaleOffset] _Missing ("Damaged houses",2D)="black"{}
        [HideInInspector] _RoadRows ("Road mask rows",Float)=256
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
        float _PlazaQuarter;
        float4 _TaipeiGlow;
        float _RoadRows;
        float _HasDamage;
        sampler2D _Missing;
        UNITY_DECLARE_TEX2D(_Curtain);
        UNITY_DECLARE_TEX2D_NOSAMPLER(_Classic);
        UNITY_DECLARE_TEX2D_NOSAMPLER(_Apartment);
        UNITY_DECLARE_TEX2D_NOSAMPLER(_Roof);
        UNITY_DECLARE_TEX2D_NOSAMPLER(_Lawn);
        sampler2D _Tree;
        #include "Glazing.cginc"
        #include "Office.cginc"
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
            // Derive a single ray for each physical aperture. An expanded
            // footprint remains legible several kilometres out without a
            // separate light source, texture, particle or draw call.
            UNITY_BRANCH if(style==33){
                float2 corner=v.texcoord.xy;
                float sector=round(corner.y*.25);
                corner.y-=4*sector;
                float3 centre=v.vertex.xyz-float3(corner.x*.72*v.normal.z,corner.y*.145,0);
                float3 eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz-centre;
                float axial=eye.z*v.normal.z;
                float inv=rcp(max(axial,.1));
                float slope=eye.y*inv;
                float side=abs(eye.x)*inv,allowed=1;
                // Positive right is the pilot's right on final. Tilt the
                // horizontal beam without changing the vertical glide angle.
                UNITY_BRANCH if(sector>0){
                    float right=-eye.x*v.normal.z;
                    float track=-(eye.x+centre.x)*v.normal.z;
                    if(sector==1){
                        side=abs(right-axial*.176327)/max(.1,axial+right*.176327);
                        allowed=smoothstep(-.25,0,track);
                    }else if(sector==2){
                        side=abs(right+axial*.069927)/max(.1,axial-right*.069927);
                    }else{
                        // 22R is unusable beyond 8 degrees right of centreline.
                        float distanceToThreshold=max(.1,axial-449.96);
                        allowed=1-smoothstep(.131652,.140541,track/distanceToThreshold);
                    }
                }
                float visibility=allowed*smoothstep(0,3,axial)*(1-smoothstep(.176327,.267949,side));
                visibility*=1-smoothstep(.20,.28,slope);
                float white=smoothstep(v.texcoord1.y-.00042,v.texcoord1.y+.00042,slope);
                float pixel=2*max(0,axial)/max(1,_ScreenParams.y*abs(UNITY_MATRIX_P._m11));
                float2 extent=max(float2(.72,.145),min(3.30,pixel*.91));
                v.vertex.xy=centre.xy+corner*float2(v.normal.z,1)*extent;
                o.local=float3(white,visibility,saturate((pixel-.03)*3.8));
                #if defined(UNITY_PASS_SHADOWCASTER)
                    v.vertex.xyz=centre;
                #endif
            }
            // Runway lights with signed approach codes use U = -82 or -80.
            // One quad serves both bearings, so red and white never overlap.
            UNITY_BRANCH if(style==5 && v.texcoord.x>=-82 && v.texcoord.x<=-80){
                float code=round(v.texcoord.y*.25);
                float2 corner=float2(v.texcoord.y-4*code,v.texcoord.x+81);
                float3 centre=v.vertex.xyz-.24*float3(corner.x,0,corner.y);
                float3 eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz-centre;
                float axial=-eye.z*sign(code);
                // Code 1 is a one-way fitting, 2 is red with a white reverse,
                // and 3 is a two-way white light. Leave circuit gain intact.
                float optic=abs(code);
                if(optic==2 && axial<0)o.tint.rgb=half3(.98,.96,.88);
                // The displaced segment has red/amber edges. At the opposite
                // threshold the same fitting shows green inbound and red outbound.
                if(optic==4 && axial<0)o.tint.rgb=half3(1,.773,.333);
                if(optic==5 && axial<0)o.tint.rgb=half3(1,.192,.125);
                float pixel=2*abs(eye.z)/max(1,_ScreenParams.y*abs(UNITY_MATRIX_P._m11));
                float radius=clamp(pixel*.66,.24,1.35);
                float lift=smoothstep(60,230,abs(eye.z))*(1-smoothstep(.25,.75,abs(eye.y)/max(1,abs(eye.z))));
                // Present the aperture to a shallow approach without pulling
                // the lower edge into the pavement or lifting the near fitting.
                float top=eye.z>0?-corner.y:corner.y;
                v.vertex.xyz=centre+float3(corner.x,lift*(top+1),corner.y*(1-lift))*radius;
                if((optic==1 || optic>=6) && axial<=0)v.vertex.xyz=centre;
                // Two approach sweeps per second. The 10L REIL pair (6) is in
                // sync. ALSF-2 (10..24) and MALSR (30..34) travel inwards.
                UNITY_BRANCH if(optic>=6){
                    float delay=optic>=30?(optic-30)*.14:optic>=10?(optic-10)*.04:0;
                    float pulse=(1-smoothstep(.035,.095,frac(_Time.y*2-delay)))*saturate(v.color.a);
                    v.vertex.xyz=centre+(v.vertex.xyz-centre)*pulse*1.45;
                }
                #if defined(UNITY_PASS_SHADOWCASTER)
                    v.vertex.xyz=centre;
                #endif
            }
            UNITY_BRANCH if(style==58){
                // The red circuit has a two-second clock. Phase belongs to the building,
                // independent of camera, floating origin and model detail.
                float2 tag=round(v.texcoord.xy*.25);
                float2 corner=v.texcoord.xy-4*tag;
                float3 head=v.vertex.xyz-float3(corner*.16,0);
                float beat=frac(.5*_Time.y+tag.x/64);
                float flash=smoothstep(0,.028,beat)*(1-smoothstep(.177,.24,beat));
                float power=flash*smoothstep(.08,.65,_Night)*_Intensity*v.color.a;
                // Blue distinguishes the daylight-capable white strobe from
                // red lenses without taking a channel from the damage mask.
                if(v.color.b>.5){
                    float cycle=frac(_Time.y/1.5+tag.x/64);
                    float width=lerp(.05,.12,smoothstep(.65,.9,_Night));
                    float u=cycle/width;
                    // A 75 ms white pulse can fit between two frames. Average
                    // its smooth ramps over the last frame in pulse units.
                    // Even the longest exposure fits inside the dark gap.
                    float exposure=clamp(unity_DeltaTime.x,0,.5)/(1.5*width);
                    if(exposure>.001){
                        float2 t=saturate(float2(u,u-exposure));
                        float2 rise=saturate(t/.12);
                        float2 fall=saturate((t-.38)/.62);
                        float2 area=.12*rise*rise*rise*(1-.5*rise)+max(t-.12,0)
                                   -.62*fall*fall*fall*(1-.5*fall);
                        power=saturate((area.x-area.y)/exposure);
                    }else{
                        power=smoothstep(0,.12,u)*(1-smoothstep(.38,1,u));
                    }
                    power*=lerp(1.5,1,smoothstep(.65,.9,_Night))*_Intensity*v.color.a;
                }
                #if defined(UNITY_PASS_SHADOWCASTER)
                    v.vertex.xyz=head;
                #else
                    if(power<.003)v.vertex.xyz=head;
                    else{
                        float3 eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz-head;
                        float range=max(.1,length(eye));
                        float pull=min(range*.12,lerp(.06,.42,max(0,tag.y)));
                        float3 lens=head+eye*(pull/range);
                        float depth=max(.01,abs(UnityObjectToViewPos(lens).z));
                        float pixel=2*depth/max(1,_ScreenParams.y*abs(UNITY_MATRIX_P._m11));
                        // Negative depth marks the small generated roof fixture.
                        // Keep the emitter inside its cover at arm's length.
                        float aperture=tag.y<0?clamp(range*.002,.032,.18):.18;
                        float size=clamp(1.6*pixel,aperture,5);
                        // Reuse the decoded tags for the radius in pixels. The
                        // support can span three samples, the power cannot grow.
                        float radiusPx=min(1.5,size/pixel);
                        v.texcoord.xy=float2(radiusPx,1-smoothstep(1,1.5,radiusPx));
                        size=max(size,1.5*pixel);
                        float3 right=normalize(mul((float3x3)unity_WorldToObject,UNITY_MATRIX_V[0].xyz));
                        float3 up=normalize(mul((float3x3)unity_WorldToObject,UNITY_MATRIX_V[1].xyz));
                        v.vertex.xyz=lens+(right*corner.x+up*corner.y)*size;
                    }
                #endif
                o.local=float3(corner,power);
            }
            // Loft caps use style zero. Exclude glazing, lights, roads, pools
            // and vertical surfaces before reading the local weather chart.
            if(v.normal.y>.38 && (style==0 || (style>=55 && style<=57) || style==59 || style==6 || style==15 || style==17 || style==19 || style==32 || (style>=34 && style<=43)))
                o.powder=half2(settledSnow(v.vertex.xyz),v.normal.y);
            o.coords=float4(v.texcoord.xy,v.texcoord1.xy);
            if(_HasDamage>.5){
                float key=_HasDamage>1.5?v.texcoord2.x:v.texcoord1.y;
                float2 lookup=(float2(fmod(key,256),floor(key/256))+.5)/256;
                if(_HasDamage>2.5){
                    lookup.y*=256/_RoadRows;
                    // The second key references the lamp which baked this vertex.
                    float lamp=v.texcoord2.y;
                    if(lamp>.5){
                        float2 uv=(float2(fmod(lamp,256),floor(lamp/256))+.5)/float2(256,_RoadRows);
                        if(tex2Dlod(_Missing,float4(uv,0,0)).r>.5){
                            v.color.a=0;
                            o.tint.a=0;
                        }
                    }
                }
                if(tex2Dlod(_Missing,float4(lookup,0,0)).r>.5)v.vertex.xyz=0;
            }
            if(v.texcoord1.x>10.5 && v.texcoord1.x<13.5) {
                float phase=dot(mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz,float3(.015,.013,.01));
                float sway=sin(v.vertex.z+phase+_Time.y*1.9)+.3*sin(v.vertex.x+_Time.y*4);
                v.vertex.x+=sway*min(.115,v.vertex.y*(v.texcoord1.x>11.5?.13:.009));
            }
        }
        float rcCircuit(float tenant,float row){
            return step(.57,tenant*.83+row*.17+.036)*step(.12,row);
        }
        // Use the same lamp for a resolved suite and its contribution to
        // a filtered pixel. Adjacent suites share some of the floor tint.
        float4 rcLampMix(float4 tenant,float4 row,float bias){
            return saturate(1.26*frac(tenant*7.13)+.64*frac(row*3.21)-bias);
        }
        float driftNoise(float2 p){
            float2 f=frac(p),b=floor(p);
            f=f*f*(3-2*f);
            return lerp(lerp(noise21(b),noise21(b+float2(1,0)),f.x),
                        lerp(noise21(b+float2(0,1)),noise21(b+1),f.x),f.y);
        }
        #include "Architecture.cginc"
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
        // Apertures measured on the two 1254-square source atlases, top down.
        // They have unequal storeys and a few double bays. Fitting a regular
        // window grid here also lights the stone piers and lintels at night.
        float4 rcMasonryBay(float2 t,bool apartment){
            if(apartment){
                float col=floor(t.x*(8./1254.));
                float x=83+156.25*col;
                float2 bounds=t.y<232?float2(43,193):
                              t.y<467?float2(274,424):
                              t.y<698?float2(506,657):
                              t.y<935?float2(739,889):
                              t.y<1094?float2(971,1072):float2(1114,1242);
                // The four wide glazed balconies span two regular bays each.
                float pair=bounds.x==43?3:bounds.x==739?4:
                           (bounds.x==506 || bounds.x==1114)?2:-4;
                bool wide=col==pair || col==pair+1;
                if(wide)x=83+156.25*(pair+.5);
                return float4(x,(bounds.x+bounds.y)*.5,wide?138:60,(bounds.y-bounds.x)*.5);
            }
            float x=t.x<220?118:t.x<430?331:t.x<637?537:t.x<840?738:t.x<1040?936:1145;
            float2 bounds=t.y<300?float2(57,244):
                          t.y<580?float2(365,525):
                          t.y<830?float2(629,777):
                          t.y<1060?float2(885,1029):float2(1108,1239);
            return float4(x,(bounds.x+bounds.y)*.5,53,(bounds.y-bounds.x)*.5);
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
            // Vertex alpha is the local power circuit on lit building
            // surfaces. Sky reflection always uses the actual time of day.
            float night=_Night*_Intensity;
            if((kind>=1 && kind<=5) || kind==9 || kind==25 || (kind>=28 && kind<=32) || kind==44 || (kind>=47 && kind<=54))
                night*=i.tint.a;
            UNITY_BRANCH if(kind==58){
                float r2=dot(i.local.xy,i.local.xy);
                float radiusPx=p.x;
                float scale=1.5/max(1,radiusPx);
                r2*=scale*scale;
                half rim=1-smoothstep(.12,1,r2);
                half core=1-smoothstep(.015,.33,r2);
                half3 disc=half3(2.9,.022,.006)*(.08+.92*rim)+half3(2.1,.39,.095)*core;
                disc*=step(r2,.98);
                // Separable quadratic B-spline. The weights over adjacent
                // pixels sum to one at any subpixel position. Coefficients
                // integrate the rim and hot core over the original unit disc.
                float2 d=abs(i.local.xy)*1.5;
                float2 a=max(0,1.5-d),b=max(0,.5-d);
                float2 w=.5*a*a-1.5*b*b;
                // Use a narrower tent for the smallest lights so a thin
                // occluder can still mask the aperture. Keep the dim fringe
                // out of the opaque depth buffer as the pulse fades.
                w=lerp(saturate(1-d),w,smoothstep(.5,.95,radiusPx));
                half3 spot=half3(6.546,.25238,.06267)*(radiusPx*radiusPx*w.x*w.y);
                half3 light=lerp(disc,spot,p.y);
                if(i.tint.b>.5)light=half3(.94,.98,1)*light.r;
                clip(light.r*lerp(1,max(.4,saturate(i.local.z)),p.y)-.008);
                o.Albedo=0;
                o.Emission=i.local.z*light;
                return;
            }
            float3 V=normalize(_WorldSpaceCameraPos-i.worldPos);
            float3 N=normalize(i.worldNormal);
            float edgeF=pow(1-saturate(abs(dot(N,V))),4);
            float3 R=rcSharedRay(normalize(mul((float3x3)unity_WorldToObject,reflect(-V,N))));
            float2 env=rcSkyUV(R);
            // The deck stays one quad. Reuse filtered grain at two scales in
            // strip-local metres, independent of the floating origin and paint.
            UNITY_BRANCH if((kind>=55 && kind<=57) || kind==59) {
                float2 q=i.local.xz;
                float2 wide=float2(.024*q.x+.003*q.y,.011*q.y-.007*q.x);
                float2 fine=float2(.35*q.x-.16*q.y,.16*q.x+.35*q.y);
                // Reuse the filtered material sampler at aggregate scale.
                // A wide tile here would repeat full rooftop outlines on asphalt.
                if(kind==59){
                    wide=float2(.79*q.x+.42*q.y,.67*q.y-.51*q.x);
                    fine=float2(1.46*q.x-.57*q.y,.33*q.x+1.58*q.y);
                }
                half2 grain=half2(ATLAS(_Roof,wide).r,ATLAS(_Roof,fine).r);
                #ifdef UNITY_COLORSPACE_GAMMA
                    grain-=.473;
                #else
                    grain-=.196;
                #endif
                half tone=clamp(.36*grain.x+.48*grain.y,-.125,.125);
                if(kind==59){
                    // Continuous asphalt aggregate. Preserve the same local
                    // texture across wheel deposits and unmarked pavement.
                    tone=.62*tone+.084*(driftNoise(q*float2(.15,.23))-.5);
                    o.Smoothness=.19+.12*grain.x;
                }else if(kind!=56){
                    // Nominal transverse saw cuts. Integrate over each pixel
                    // before wrapping, retaining the mean at approach distance.
                    float pitch=q.y/.0381;
                    float groove=rcStripe(pitch,1./6.,fwidth(pitch))-1./6.;
                    float feather=smoothstep(1.8,3.2,(kind==55?30.5:25)-abs(q.x));
                    tone-=.21*groove*feather;
                    o.Smoothness=.19+.12*grain.x-.065*groove*feather;
                }else{
                    // The slab grid coincides with the edges of the panel mesh.
                    float2 slab=float2(q.x/7.5,(p.x-8)/12);
                    float shade=noise21(floor(slab))-.5;
                    tone+=.075*shade*(1-rcDistant(fwidth(slab)));
                    o.Smoothness=.16+.065*grain.x;
                }
                o.Albedo=base*(1+tone);
                roofSnow(i,o);
                return;
            }
            UNITY_BRANCH if(kind==52) {
                // Jewel. Barycentric coordinates keep all three gaskets attached
                // to each pane. Integrate fine edges as the roof recedes.
                float3 bary=float3(p,1-p.x-p.y);
                float3 fw=max(fwidth(bary),.00001);
                float3 edge=saturate(.5+(.009-bary)/fw)*saturate(.018/fw);
                float gasket=lerp(max(edge.x,max(edge.y,edge.z)),.053,
                    smoothstep(.15,.65,max(fw.x,max(fw.y,fw.z))));
                float frit=smoothstep(.33,.68,dot(base,float3(.235,.67,.095)));
                float inner=1-step(0,dot(N,V));
                float3 sky=reflected(R,env,.38+frit*.82);
                float3 atrium=lerp(float3(.061,.134,.115),float3(.13,.227,.223),inner);
                float3 pane=lerp(atrium,base*.75,.31+.59*frit);
                o.Albedo=lerp(pane,float3(.27,.32,.34),gasket);
                o.Emission=sky*(.25+.55*edgeF)*(1-.65*frit)*(1-.69*gasket)*(1-.52*inner);
                o.Emission+=night*lerp(float3(.38,.76,.87),float3(.84,.79,.59),frit)
                    *(.71-.56*gasket)*(1-.43*edgeF);
                o.Smoothness=.84-.32*frit-.23*gasket;
                o.Metallic=.14+.31*gasket;
                return;
            }
            UNITY_BRANCH if(kind==53 || kind==54) {
                // Indoor Rain Vortex. The mesh carries local coordinates, so
                // rebasing the vessel cannot restart or slide the cascade.
                float foam,flow;
                if(kind==53) {
                    // Fall time from a 2.8 m/s spill. Integer turns on U make
                    // the two cylinders continuous around the texture seam.
                    float t=(sqrt(7.84+19.62*max(0,p.y))-2.8)*.101937;
                    // Sample closed circles. The flow and turbulence meet
                    // across the U seam, including their first derivatives.
                    float angle=p.x*6.2831853;
                    float2 ring=float2(cos(angle),sin(angle));
                    float advect=t-_Time.y;
                    float slow=driftNoise(ring*5.36+advect*float2(1.91,2.27));
                    float2 strand=ring*18.7+advect*float2(-4.72,3.45)+slow*1.7;
                    float detail=driftNoise(strand);
                    float footprint=max(fwidth(p.x)*117,fwidth(t)*6);
                    float visible=1-smoothstep(.24,1.23,footprint);
                    float variation=lerp(slow,detail,.65*visible);
                    flow=lerp(.5,variation,1-smoothstep(1,3.9,footprint));
                    float veil=smoothstep(9,22,p.y);
                    foam=saturate(1-smoothstep(.03,.65,p.y)+veil*(.08+.74*flow*flow));
                } else {
                    // Turbulence is concentrated around the impact ring.
                    // Phase offsets keep the outer ripples out of lockstep.
                    float r=length(p);
                    float eddy=driftNoise(p*1.15+float2(.52,-.44)*_Time.y);
                    float wave=(r-3.55)*1.23-_Time.y*1.65+eddy*.51;
                    float ripple=sin(frac(wave)*6.283185)*(1-smoothstep(.12,.58,fwidth(wave)));
                    float spray=driftNoise(p*3.76+float2(-.91,1.2)*_Time.y);
                    spray=lerp(spray,.5,smoothstep(.08,.35,length(fwidth(p))));
                    foam=(1-smoothstep(.04,1.26+eddy,abs(r-3.55+.39*(spray-.5))))*
                         saturate(.31+.63*spray+.28*eddy+.11*ripple);
                    flow=.21+(.08*ripple+.15*(eddy-.5))*(1-smoothstep(4,10.86,r));
                }
                o.Albedo=lerp(base*(.31+.47*flow),float3(.71,.87,.89),foam);
                o.Metallic=.085;
                o.Smoothness=.86-.33*foam;
                o.Emission=reflected(R,env,1.1)*(.095+.21*edgeF)*(1-.6*foam);
                o.Emission+=night*float3(.32,.69,.91)*(.29+.37*flow+.47*foam);
                return;
            }
            UNITY_BRANCH if(kind==51) {
                // Architectural luminaires have a separate daily circuit.
                // The roof slabs keep their ordinary response to the sun.
                o.Albedo=base*.67;
                o.Emission=_TaipeiGlow.rgb*night*1.23;
                o.Metallic=.28;
                o.Smoothness=.59;
                return;
            }
            UNITY_BRANCH if(kind==50) {
                // At each quarter one more band changes to next hour's
                // colour. UV.y is the band number, independent of lot IDs.
                float hour=floor(_PlazaQuarter*.25);
                float advanced=step(round(p.y)+.5,_PlazaQuarter-hour*4);
                float slot=fmod(hour+advanced,6);
                float3 tube=slot<.5?float3(1,.043,.025):slot<1.5?float3(.93,.97,1):
                            slot<2.5?float3(.41,.16,1):slot<3.5?float3(1,.72,.08):
                            slot<4.5?float3(1,.17,.52):float3(.07,1,.31);
                o.Albedo=base*(.68-.35*saturate(night));
                o.Emission=tube*night*1.83;
                o.Metallic=.29;
                o.Smoothness=.6;
                return;
            }
            UNITY_BRANCH if(kind==49) {
                // Jardine House. Intersect the same ray with the outer rim
                // and the glass 44 cm behind it, in physical panel units.
                float2 size=float2(4.02,3.386);
                float2 w=fwidth(p);
                float distant=rcDistant(w);
                float width=max(.004,.55*length(w*size));
                float2 q=(frac(p)-.5)*size;
                float3 wall=normalize(mul((float3x3)unity_WorldToObject,N));
                float3 ray=mul((float3x3)unity_WorldToObject,V);
                float3 tangent=normalize(cross(float3(0,1,0),wall));
                float2 shift=float2(dot(ray,tangent),ray.y)*(.44/max(.08,abs(dot(N,V))));
                float2 back=q-shift;
                float r=length(q);
                float bore=1-smoothstep(1.07-width,1.07+width,r);
                float rim=(1-smoothstep(1.111-width,1.111+width,r))-bore;
                float lens=1-smoothstep(.979-width,.979+width,length(back));
                float visible=bore*lens;
                // Retain mean projected area when several cells fall within
                // a pixel. Oblique sight lines lose part of the glass disc.
                float coverage=.221*saturate(1-.60*length(shift));
                visible=lerp(visible,coverage,distant);
                bore=lerp(bore,.264,distant);
                rim=lerp(rim,.021,distant);
                float joint=rcJoint(p,w,.010)+.47*rcStripe(p.x-.5,.007,w.x);
                float service=1-smoothstep(.47-.35*min(1,w.y),.53+.35*min(1,w.y),abs(p.y-15.5));
                float2 office=floor(p)+round(wall.xz*43);
                float warm=noise21(office+float2(4,7));
                float on=lerp(smoothstep(.54,.73,noise21(office)),.365,distant)*(1-service);
                float blind=rcStripe(back.y*.524-.39,.28,width*.51);
                float metal=lerp(.42-.29*clamp(back.y,-1,1),.42,distant);
                float3 cladding=base*(1-.53*saturate(joint));
                float3 glass=lerp(float3(.17,.25,.28),float3(.052,.067,.079),service);
                float3 lamp=lerp(float3(1,.725,.46),float3(.74,.88,1),lerp(warm,.5,distant));
                // Room-by-room shades interrupt the sky reflection even by
                // day. Use a continuous mean once the rim is below resolution.
                float down=noise21(office+float2(13,19));
                float reveal=1-smoothstep(down*2.82-1.24-width,down*2.82-1.24+width,back.y);
                float diffuse=lerp(1-reveal,.44,distant)*(1-service);
                float3 sky=reflected(R,env,.32+distant*.9);
                glass=lerp(glass,float3(.41,.45,.445),.62*diffuse);
                o.Albedo=cladding*max(0,1-bore-rim)+base*(bore-visible)*metal+glass*visible+rim*.16;
                o.Emission=sky*((.51+.2*edgeF-.21*diffuse)*visible*(1-.88*service)+.047*(1-bore));
                o.Emission+=night*lamp*visible*on*(.48+.35*blind)*(1-.28*diffuse);
                o.Smoothness=.36+.42*visible+.13*rim;
                o.Metallic=.24+.11*rim;
                return;
            }
            UNITY_BRANCH if(kind==48) {
                // Structural glass. Pane coordinates retain level floor lines
                // across the inclined edges of the triangular shafts.
                float2 w=fwidth(p);
                float3 wall=normalize(mul((float3x3)unity_WorldToObject,N));
                float roof=smoothstep(.35,.6,abs(wall.y));
                float joints=rcJoint(p,w,lerp(.027,.046,roof));
                float apron=rcStripe(p.y/3,.236,w.y/3)*(1-roof);
                float3 lateral=normalize(cross(float3(0,1,0),wall)+float3(.0001,0,0));
                float3 viewRay=mul((float3x3)unity_WorldToObject,V);
                float2 offset=float2(dot(viewRay,lateral),viewRay.y)*(.51/max(.29,abs(dot(N,V))));
                float2 rooms=p/3-offset;
                float2 area=w/3;
                float distant=rcDistant(area);
                // The occupants stay in fixed suites. Only the image inside a
                // window shifts when the camera passes a corner.
                float2 office=floor(p/3)+round(seed)*37+round(wall.xz*61);
                float schedule=noise21(office);
                float warm=noise21(office+float2(41,7));
                float blinds=rcStripe(rooms.y-.58,.75,area.y);
                float ceiling=rcStripe(rooms.y-.816,.062,area.y)*rcStripe(rooms.x-.5,.69,area.x);
                float occupied=lerp(smoothstep(.56,.69,schedule),.375,distant);
                float3 lamp=lerp(float3(1,.69,.38),float3(.68,.84,1),lerp(warm,.52,distant));
                float3 sky=reflected(R,env,.49+.61*distant);
                float mask=(1-joints)*(1-.81*apron);
                float variation=lerp(.82+.25*schedule,.945,distant);
                o.Albedo=lerp(base*(.59+.26*variation-.13*apron),float3(.46,.54,.59),joints);
                o.Emission=sky*(.34+.53*edgeF)*(.32+.68*mask)*variation;
                float glow=.2+.205*blinds+.53*ceiling;
                UNITY_BRANCH if(_Night>.001){
                    float2 slope=rcSightLine(p,i.worldPos,V,N);
                    glow=rcRoomLight(p/3,float2(4.95,3.9),w/3,slope,
                                     occupied*(1-edgeF)*(1-roof),warm,schedule,glow);
                }
                o.Emission+=night*mask*occupied*lamp*glow*(1-roof)*(1-.72*edgeF);
                o.Metallic=.31+.27*joints;
                o.Smoothness=.82-.31*joints;
                return;
            }
            UNITY_BRANCH if(kind==47) {
                // Passenger halls. The steel grid is tied to the front pane.
                // The second layer follows the sight line to a plane recessed
                // 2.8 m, so the ceiling strips move behind the mullions.
                float2 face=p/float2(2.1,3.4);
                float2 width=fwidth(face);
                float frame=rcJoint(face,width,.018);
                float3 localV=mul((float3x3)unity_WorldToObject,V);
                float3 wall=normalize(mul((float3x3)unity_WorldToObject,N));
                float2 axis=abs(wall.x)>abs(wall.z)?float2(0,1):float2(1,0);
                float2 plane=float2(dot(i.local.xz,axis),i.local.y);
                float2 ray=float2(dot(localV.xz,axis),localV.y);
                float2 room=(plane-ray*(2.8/max(.28,abs(dot(V,N)))))/float2(8.4,4.55);
                float2 footprint=fwidth(room);
                float farRoom=rcDistant(footprint);
                float zone=noise21(floor(room/float2(3,1)));
                zone=lerp(zone,.5,rcDistant(footprint/float2(3,1)));
                float back=rcJoint(room,footprint,.039);
                float exposed=1-frame;
                float lamps=rcStripe(room.y-.83,.056,footprint.y)*
                            rcStripe(room.x*2-.5,.79,footprint.x*2);
                float shadow=rcStripe(room.y-.12,.21,footprint.y);
                float3 light=lerp(float3(1,.69,.43),float3(.73,.89,1),smoothstep(.19,.83,zone));
                float3 sheen=reflected(R,env,.52+.58*farRoom);
                float3 metal=half3(.62,.68,.71);
                o.Albedo=lerp(base*(.65-.18*back-.16*shadow),metal,frame*.86);
                o.Emission=sheen*(.31+.49*edgeF)*(.23+.77*exposed);
                o.Emission+=light*night*(.42+.58*zone)*exposed*
                    (.28-.105*back-.081*shadow+lamps*.86);
                o.Metallic=.25+.24*frame;
                o.Smoothness=.74-.18*frame;
                return;
            }
            UNITY_BRANCH if(kind==44) {
                // Suspended concourse glazing. The rear rail shifts against
                // the exterior steel grid with the viewer's direction.
                float2 uv=p/float2(1.8,1.57);
                float2 size=fwidth(uv);
                float glassRail=rcJoint(uv,size,.021);
                float3 ray=mul((float3x3)unity_WorldToObject,V);
                float3 normal=normalize(mul((float3x3)unity_WorldToObject,N));
                float3 lateral=normalize(cross(float3(0,1,0),normal)+float3(.0001,0,0));
                float2 behind=p+float2(dot(ray,lateral),ray.y)*(3.75/max(.26,abs(dot(N,V))));
                float2 b=behind/float2(8.95,4.25);
                float2 fw=fwidth(b);
                float inner=rcJoint(b,fw,.041);
                float ledge=rcStripe(b.y-.61,.064,fw.y);
                float lamp=rcStripe(b.x,.19,fw.x)*ledge;
                float weight=1-rcDistant(size);
                half3 light=reflected(R,env,.64);
                half3 steel=lerp(half3(.21,.28,.31),half3(.73,.8,.81),glassRail);
                o.Albedo=lerp(base*(.51-.18*inner),steel,glassRail);
                o.Emission=light*(.28+.45*edgeF)*(1-.77*glassRail)+
                    half3(.79,.91,1.0)*night*(.12+.44*lamp+.047*weight*ledge)*(1-glassRail);
                o.Smoothness=.76-glassRail*.25;
                o.Metallic=.22;
                return;
            }
            UNITY_BRANCH if(kind>=34 && kind<=43) {
                float3 localNormal=normalize(mul((float3x3)unity_WorldToObject,N));
                rcArchitecture(kind,i.local,localNormal,p,o);
                UNITY_BRANCH if(kind==39 || kind==41 || kind==42)
                    o.Emission+=reflected(R,env,1.2)*(.038+.087*edgeF)*o.Metallic;
                roofSnow(i,o);
                return;
            }
            UNITY_BRANCH if(kind==46) {
                float phase=frac(_Time.y*2.-i.coords.w);
                float pulse=1.-smoothstep(.055,.1,phase);
                o.Albedo=base*.065;
                o.Emission=base*pulse*(3.3+1.45*night)*i.tint.a;
                o.Smoothness=.21;
                return;
            }
            UNITY_BRANCH if(kind==33) {
                // The lens itself is not a coloured object on the back of
                // the box. Behind the bank only the housing remains visible.
                clip(i.local.y-.001);
                float2 lens=float2(abs(abs(p.x)-.52)*2.13,p.y);
                float pair=length(lens);
                float singleLens=length(p);
                float radius=lerp(pair,singleLens,i.local.z);
                float edge=max(.045,min(.38,fwidth(radius)*.6));
                clip(1.03-radius);
                float beam=(1-smoothstep(.73-edge,1.03+edge,radius))*i.local.y;
                half3 lamp=lerp(half3(1,.0018,.0004),half3(1,.96,.87),i.local.x);
                o.Albedo=lamp*(.13*beam);
                o.Smoothness=.12h;
                o.Emission=lamp*beam*(1.82+.61*night);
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
                    float glow=.53;
                    UNITY_BRANCH if(_Night>.001){
                        float2 slope=rcSightLine(bay,i.worldPos,V,N);
                        float2 rooms=bay/float2(3,1);
                        float plan=noise21(floor(rooms)+round(seed));
                        float zone=1-smoothstep(.055,.21,max(fw.x/3,fw.y));
                        lit=lerp(lit,step(.762,plan),zone);
                        glow=rcRoomLight(rooms,float2(4.38,3.99),fw/float2(3,1),slope,
                                         lit*(1-edgeF),plan,shade,glow);
                    }
                    o.Emission+=night*(float3(1,.79,.51)*lit*glow*(1-frame)+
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
                float3 bent=normalize(R+float3(R.z*distort.x,distort.y,-R.x*distort.x)*(1-farBlend));
                float3 reflection=reflected(bent,rcSkyUV(bent),glass?.38+.55*farBlend:1.1);
                // The baked blinds and mullions can beat against the analytic
                // window pattern even when the procedural frames are filtered.
                // Widen the mip footprint only on the undersampled axis.
                // Differentiate before adding the per-building atlas offset.
                float2 period=glass?float2(14,5.22):(kind==1?float2(8,5.44):float2(6,4.77));
                float2 spread=(1+1.2*smoothstep(.16,.53,fw))/period;
                dx*=spread;dy*=spread;
                float2 roomCentre=cell;
                float masonryFade=0;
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
                    // The original far material, texture gradients and lot key remain
                    // unchanged. Only spend the extra arithmetic on resolved masonry.
                    float footprint=max(fw.x,fw.y);
                    float occluded=0;
                    float3 reveal=0;
                    UNITY_BRANCH if(footprint<.046){
                        float fade=1-smoothstep(.012,.046,footprint);
                        float2 scale=float2(1254,-1254)/period;
                        float2 texel=frac(facade)*float2(1254,-1254)+float2(0,1254);
                        float4 bay=rcMasonryBay(texel,kind==1);
                        float2 at=texel-bay.xy;
                        float2 pixel=max(.55,fw*abs(scale)*1.1);
                        float2 open=saturate(.5+(bay.zw-abs(at))/pixel);
                        float aperture=open.x*open.y;
                        // Batch.Face has +U tangent along the wall and +V up.
                        // Move the atlas behind the opening and keep the masonry fixed.
                        float3 look=mul((float3x3)unity_WorldToObject,V);
                        float3 axis=mul((float3x3)unity_WorldToObject,N);
                        float2 ray=-float2(look.x*axis.z-look.z*axis.x,look.y)/max(.09,abs(dot(N,V)));
                        float2 back=at+ray*(kind==1?.14:.195)*scale/float2(kind==1?2.9:2.55,3.25);
                        float2 margin=bay.zw-abs(back);
                        float2 visible=saturate(.5+margin/pixel);
                        float2 inset=saturate(.5+(margin-float2(5,6))/pixel);
                        facade+=(clamp(back,-bay.zw,bay.zw)-at)*float2(1,-1)*(aperture*fade/1254);
                        float sill=step(0,back.y)*(1-visible.y)*visible.x;
                        float soffit=step(back.y,0)*(1-visible.y);
                        reveal=base*(.55+.46*sill-.22*soffit);
                        occluded=fade*aperture*(1-visible.x*visible.y);
                        // Protect the sash from both room light and sky reflection.
                        float post=kind==1?abs(back.x):abs(abs(back.x)-16);
                        if(bay.z>100)post=min(post,abs(abs(back.x)-65));
                        float rail=kind==1?abs(back.y+bay.w-34):min(abs(back.y),abs(abs(back.y)-bay.w*.5));
                        float bar=saturate(.5+(post-(kind==1?3:1.6))/pixel.x)*
                                  saturate(.5+(rail-(kind==1?3:1.8))/pixel.y);
                        float glassMask=aperture*inset.x*inset.y*bar;
                        pane=lerp(pane,glassMask,fade);
                        roomCentre=cell-at/scale;
                        masonryFade=fade;
                    }
                    if(kind==1)wall=RC_WALL(_Apartment,facade,dx,dy).rgb;
                    else wall=RC_WALL(_Classic,facade,dx,dy).rgb;
                    o.Albedo=wall*lerp(1,base*1.48,.81);
                    o.Albedo=lerp(o.Albedo,reveal,occluded);
                    o.Emission=reflection*pane*(.16+.26*edgeF);
                }
                o.Metallic=pane*.34;
                o.Smoothness=lerp(.18,.68,pane);
                float2 suites=cell/float2(4,1);
                float2 groupFW=fw/float2(4,1);
                float2 offset=glass?float2(27,5):float2(0,0);
                float tenant=noise21(floor(suites)+seed+offset);
                float lit=step(.68,h*.45+tenant*.55+row*.12)*step(.12,row);
                // Warm domestic lighting and a larger share of neutral or
                // cool lamps in offices. The building bias survives minification.
                float temperature=frac(seed*.618034+.157)-.5;
                float bias=(glass?.45:.84)-.44*temperature;
                float3 warm=glass?float3(1,.683,.407):float3(1,.617,.335);
                float3 cool=glass?float3(.69,.839,1):float3(.82,.865,.94);
                float3 lamp=lerp(warm,cool,rcLampMix(tenant,row,bias).x);
                float shade=.68+.32*smoothstep(h*.6-.5*fw.y-.001,h*.6+.5*fw.y+.001,frac(cell.y));
                float3 distant=lerp(warm,cool,(glass?.51:.25)+.30*temperature)*(glass?.292:.132);
                float groupWeight=1-smoothstep(.21,.64,max(groupFW.x,groupFW.y));
                float glow=shade*(.46+.59*row);
                float boundary=0,transmission=1;
                UNITY_BRANCH if(glass && _Night>.001){
                    float2 ray=rcSightLine(cell,i.worldPos,V,N);
                    // Blinds vary between panes, power belongs to the suite.
                    // Resolve furniture only while the room is large enough.
                    lit=rcCircuit(tenant,row);
                    glow=rcRoomLight(suites,float2(6.6,3.9),groupFW,ray,
                                     lit*(1-edgeF),tenant,h,glow);
                    // Preserve mean output as the visible room gives way to
                    // the much simpler, brighter curtain fallback.
                    float fade=smoothstep(.024,.10,max(groupFW.x,groupFW.y));
                    // Near a pane edge, a pixel can cover different blinds or
                    // tenants. Blend to the integrated occupancy inside this
                    // footprint before the discontinuous room lookup changes.
                    float2 cover=saturate(1-abs(frac(cell+.5)-.5)/max(.001,fw*.52));
                    cover=cover*cover*(3-2*cover);
                    boundary=max(cover.x,cover.y);
                    transmission=(1-.72*edgeF)*(1-.255*fade);
                }
                float3 detailLight=lamp*lit*glow;
                UNITY_BRANCH if(night>.001 && max(farBlend,boundary)*groupWeight>.001){
                    float2 suiteUV=suites-.5;
                    float2 group=floor(suiteUV);
                    // Soften high-contrast edges over a little under two pixels.
                    // Limit the footprint to the two available samples per axis.
                    float2 mix=saturate((frac(suiteUV)-.5)/clamp(groupFW*1.84,.075,1)+.5);
                    float2 key=group+seed+offset;
                    float4 value=float4(noise21(key),noise21(key+float2(1,0)),
                                        noise21(key+float2(0,1)),noise21(key+1));
                    float row0=noise21(float2(seed,group.y));
                    float row1=noise21(float2(seed,group.y+1));
                    float4 floors=float4(row0,row0,row1,row1);
                    float4 balance=rcLampMix(value,floors,bias);
                    if(glass){
                        value=float4(rcCircuit(value.x,row0),rcCircuit(value.y,row0),
                                     rcCircuit(value.z,row1),rcCircuit(value.w,row1));
                    }else{
                        // Integrate the home occupancy test over h in [0,1].
                        // Keep the same four-bay key and the dark floor cutoff.
                        value=saturate((.55*value+.12*floors-.23)/.45)*step(.12,floors);
                    }
                    // Filter emitted light, so dark rooms supply neither
                    // colour nor power. Mean occupancy is .415 / .268.
                    float4 weight=value*float4(1-mix.x,mix.x,1-mix.x,mix.x)
                                       *float4(1-mix.y,1-mix.y,mix.y,mix.y);
                    float3 filtered=warm*dot(weight,1)+(cool-warm)*dot(weight,balance);
                    filtered*=glass?.292/.415:.132/.268;
                    detailLight=lerp(detailLight,filtered,boundary);
                    distant=lerp(distant,filtered,groupWeight);
                }
                // Resolve the original occupancy test once per photographed bay.
                // Atlas seams can lie inside a regular three-metre grid cell.
                UNITY_BRANCH if(masonryFade>0 && night>.001){
                    float2 home=floor(roomCentre);
                    float key=noise21(home+seed);
                    float floorLight=noise21(float2(seed,home.y));
                    float rooms=noise21(floor(home/float2(4,1))+seed);
                    float on=step(.68,key*.45+rooms*.55+floorLight*.12)*step(.12,floorLight);
                    float3 light=lerp(warm,cool,rcLampMix(rooms,floorLight,bias).x);
                    // Keep the blinds, curtains and shadows in the existing wall sample.
                    float veil=.53+.72*saturate(o.Albedo.g);
                    float gain=veil*(.75+.44*key)*(.46+.59*floorLight);
                    detailLight=lerp(detailLight,light*on*gain,masonryFade);
                }
                o.Emission+=night*pane*transmission*lerp(detailLight,distant,farBlend);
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
                o.Emission=reflected(R,env,.45)*(kind==16?.17:.36+.47*edgeF)*(1-.52*strip);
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
