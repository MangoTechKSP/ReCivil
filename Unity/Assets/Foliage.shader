Shader "ReCivil/Foliage"
{
    Properties {
        [HideInInspector] _RCWeather ("Snow sources",Vector)=(0,0,0,0)
        [HideInInspector] _RCChart ("Local weather",2D)="black"{}
        [HideInInspector] _RCSheet ("Global snow",2D)="black"{}
        [HideInInspector] _LeafTone ("Leaf warmth",Float)=0
        [HideInInspector] _LeafFall ("Deciduous leaf loss",Range(0,1))=0
        _Meadow ("Meadow blades",2D)="white"{}
        _Twigs ("Shoot coverage",2D)="white"{}
        _Tree ("Canopy",2D)="white"{}
        _Night ("Night",Range(0,1))=0
    }
    SubShader {
        Tags { "ReCivilShader"="Canopy" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        ZWrite On
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert addshadow noforwardadd nolightmap nodynlightmap novertexlights
        #pragma target 3.5
        #pragma multi_compile_instancing
        #pragma instancing_options assumeuniformscaling
        #include "UnityCG.cginc"
        #include "Snow.cginc"
        sampler2D _Tree, _Twigs, _Meadow;
        UNITY_INSTANCING_BUFFER_START(Stand)
            UNITY_DEFINE_INSTANCED_PROP(float, _LeafTone)
        UNITY_INSTANCING_BUFFER_END(Stand)
        half _Night, _LeafFall;
        struct Input {
            float4 plant;
            half3 powder;
            half3 tint;
            float3 viewDir;
            float4 screenPos;
        };
        void vert(inout appdata_full v,out Input o){
            UNITY_INITIALIZE_OUTPUT(Input,o);
            float id=v.texcoord1.x;
            float seed=v.texcoord1.y;
            o.plant=float4(v.texcoord.xy,id,seed);
            o.tint=v.color.rgb;
            // Vertex alpha flags deciduous leaves, including the near shoots
            // and their distant equivalents. Phase is constant across a leaf
            // and is shared by the main pass and the shadow caster.
            if(v.color.a<.5){
                half offset=frac(abs(seed)*.7173);
                o.powder.z=saturate(_LeafFall*3-2*offset);
                o.tint=lerp(o.tint,half3(.63,.35,.115),.46*(1-abs(o.powder.z*2-1)));
            }
            if(id==14 || id==20 || id==21 || id==25 || id==26 || id==29 || id==30 || id==31){
                half warmth=UNITY_ACCESS_INSTANCED_PROP(Stand,_LeafTone);
                o.tint*=1+warmth*half3(.174,.077,-.069);
            }
            #ifndef UNITY_COLORSPACE_GAMMA
                o.tint=GammaToLinearSpace(o.tint);
            #endif
            float crown=1;
            if(id==14 || id==20 || id==25 || id==26){
                float2 corner=sign(v.texcoord.xy);
                float2 radii=abs(v.texcoord.xy);
                float3 center=v.vertex.xyz-v.texcoord.xyx;
                // The projected covariance of an axially symmetric 3D kernel is
                // b² I + (a²-b²) q q^T, q = the 3D principal axis in the view plane.
                // Its positive square root includes the degenerate head-on case.
                // The light view in the shadow caster uses the same projection.
                float3 right=normalize(mul((float3x3)unity_WorldToObject,UNITY_MATRIX_V[0].xyz));
                float3 up=normalize(mul((float3x3)unity_WorldToObject,UNITY_MATRIX_V[1].xyz));
                float3 axis=normalize(v.normal);
                float2 q=float2(dot(axis,right),dot(axis,up));
                float delta=radii.x*radii.x-radii.y*radii.y;
                float along=sqrt(max(.0001,radii.y*radii.y+delta*dot(q,q)));
                float2 offset=corner*radii.y+q*(dot(corner,q)*delta/(radii.y+along));
                float3 displacement=right*offset.x+up*offset.y;
                float wind=.053*sin(1.53*_Time.y+seed*.091)+.017*sin(3.11*_Time.y+seed*.47);
                center.x+=wind;
                v.vertex.xyz=center+displacement;
                // The lower fringe of a projected branch is sheltered. Use the
                // actual vertical displacement even when the camera rolls.
                crown=saturate(.66+.5*displacement.y/max(.05,radii.y));
                float3 viewNormal=-cross(right,up);
                // Interpolated normals follow the lobe. Fixed plane normals would
                // change all the leaf lighting at once as the lens moves.
                // A light-facing kernel cuts through its camera-facing twin at
                // their common centre. Cast from the back of the leaf volume to
                // avoid a straight, dark seam across each visible branch.
                #if defined(UNITY_PASS_SHADOWCASTER)
                    v.vertex.xyz=center+displacement*.91-viewNormal*min(1.35,.74*radii.y);
                    v.normal=viewNormal;
                #else
                    v.normal=normalize(viewNormal*.47+float3(0,1.20,0)+axis*.26+
                        displacement*(.53/max(radii.x,radii.y)));
                #endif
                // Different branch bearings break up repeating circular outlines.
                float2 u=normalize(q+float2(.036,.053));
                o.plant.xy=float2(dot(corner,u),dot(corner,float2(-u.y,u.x)));
            }else if(id==32){
                // UVs occupy one quadrant. Keep roots still as the crown bends.
                float tip=saturate(frac(2*v.texcoord.y)*1.02-.01);
                // Only azimuth changes between tufts. Bend in a shared
                // ground direction even on rebased or rotated tiles.
                float gust=UNITY_ACCESS_INSTANCED_PROP(Stand,_LeafTone);
                float bits=floor(gust*(1.0/256));
                // Vary the leaf wax with the stable tuft heading, never with
                // the wind phase, which would paint moving stripes on slopes.
                half dry=frac(bits*.381966);
                o.tint*=lerp(half3(.73,.82,.94),half3(.94,.86,.90),dry);
                float z=floor(bits*(1.0/128));
                float2 breeze=(float2(bits-z*128,z)-63)*(1.0/63);
                float phase=(gust-bits*256)*(6.2831853/256);
                float ripple=dot(v.vertex.xz,breeze);
                float wave=sin(phase-1.87*_Time.y+.39*ripple);
                v.vertex.xz+=breeze*(.059*wave*tip);
                crown=.28+.72*tip;
            }else if(id==29 || id==30){
                float t=sin(seed*2.21+_Time.y*1.36);
                v.vertex.x+=.039*t*v.texcoord.x;
                v.vertex.z+=.026*sin(2.13*_Time.y+seed*4.12)*v.texcoord.y;
            }else if(id==31){
                float flutter=sin(seed*3.13+_Time.y*3.6);
                v.vertex.xz+=float2(.014,.006)*flutter*(v.texcoord.x+v.texcoord.y);
                v.vertex.y+=.008*flutter*v.texcoord.x;
            }else if(id==28){
                float gust=sin(dot(v.vertex.xyz,float3(1.27,.4,.6))+_Time.y*2.5);
                v.vertex.xz+=float2(.017,.012)*gust*v.texcoord.y;
                if(v.normal.y<0)v.normal=-v.normal;
            }else if(id==12 || id==21){
                float wave=sin(v.vertex.z*.21+_Time.y*1.82);
                v.vertex.x+=wave*min(.094,max(0,v.vertex.y)*(id==12?.18:.007));
            }
            if(id==32 || id==10 || id==14 || id==20 || id==21 || id==25 || id==26 || id==29 || id==30 || id==31){
                half2 weather=surfaceWeather(v.vertex.xyz);
                o.powder.xy=half2(weather.x,saturate(v.normal.y)*crown);
                // Preserve the species palette. Cloud-filtered daylight loses
                // a little warmth, with less variation on sheltered branches.
                half shade=weather.y*(1-saturate(_Night))*(.62+.38*o.powder.y);
                o.tint*=1-shade*half3(.108,.073,.028);
            }
        }
        float grain(float2 p){
            return frac(52.982*frac(dot(p,float2(.06711056,.00583715))));
        }
        void treeSnow(Input i,half id,inout SurfaceOutput o){
            UNITY_BRANCH if(i.powder.x>.001){
                half seed=frac(i.plant.w*4.703);
                half exposure=smoothstep(.17,.95,i.powder.y);
                half woody=id==10?1:0;
                half depth=i.powder.x*lerp(.23,.92,exposure);
                float2 p=i.plant.xy;
                half veins=saturate(dot(o.Albedo,half3(.47,1.39,.34)));
                half patchiness=.24*sin(p.x*7+p.y*2+seed*13)+.19*cos(p.y*11-p.x*4+seed*9);
                half crest=.36*(seed-.5)+.48*(veins-.51)+.55*patchiness;
                half mask=smoothstep(.28,.89,depth+crest)*smoothstep(.02,.33,i.powder.x);
                mask*=lerp(.96,.77*smoothstep(.46,.94,i.powder.y),woody);
                half3 powder=half3(.64,.685,.74)*(.50+.21*exposure+.29*veins+.13*patchiness);
                o.Albedo=lerp(o.Albedo,powder,mask);
                o.Emission*=1-mask;
            }
        }
        void surf(Input i,inout SurfaceOutput o) {
            float2 p=i.plant.xy;
            half id=round(i.plant.z);
            half3 c=i.tint;
            if(id==14 || id==20 || id==25 || id==26){
                float seed=i.plant.w;
                bool farTree=id>24;
                bool needle=id==20 || id==26;
                // The complete tree image is never drawn on a plane. Only a small
                // foliage sample supplies leaf contrast within each spatial lobe.
                float2 tile=frac(seed*float2(12.319,17.839));
                float2 sampleUv=float2(.254,.432)+tile*float2(.492,.31)+
                    p*(farTree?float2(.218,.184):float2(.153,.142));
                half4 leaf=tex2D(_Tree,sampleUv);
                half green=leaf.g;
                #ifndef UNITY_COLORSPACE_GAMMA
                    green=sqrt(saturate(green));
                #endif
                float edge=max(abs(p.x),abs(p.y));
                float rough=grain(floor((p+tile)*(needle?73:56)));
                float2 quadrant=float2(step(.5,tile.x),needle?1:0);
                float2 tc=clamp(.5+p*.478,.01,.99);
                half4 tips=tex2Dbias(_Twigs,float4((quadrant+tc)*.5,0,-.52));
                float density=saturate(tips.a*(farTree?1.50:1.22));
                float motif=saturate(.14*leaf.a+green*.91+.22*(rough-.5));
                // Keep the projected axis but let shoots, not an ellipse, define the silhouette.
                float alpha=saturate(density*(2.72+.89*motif))*(1-smoothstep(.79,.985,edge));
                // At distance the narrowest wood vanishes in the atlas mips.
                // Keep a sparse, brown branch silhouette on the same kernels.
                alpha*=1-i.powder.z*(.54+.27*tips.g);
                float2 pix=floor(i.screenPos.xy*_ScreenParams.xy/max(.00001,i.screenPos.w));
                float dither=grain(pix+floor(tile*39));
                #if defined(UNITY_PASS_SHADOWCASTER)
                    clip(alpha-(.27+.64*dither));
                #else
                    clip(alpha-(.13+.78*dither));
                #endif
                half tint=lerp(.42+.42*motif,.22+.93*tips.r,density);
                c*=tint*(.84+.17*tile.x+.08*rough);
                c=lerp(c,dot(c,half3(.23,.67,.10)).xxx,.21);
                c*=needle?half3(.94,.99,1.04):half3(.87,.91,.98);
                c*=lerp(half3(.76,.56,.45),half3(1,1,1),saturate(1-density+tips.g));
                c=lerp(c,half3(.245,.198,.157)*(.62+.57*tips.r),i.powder.z);
                // Thin, backlit leaves transmit a restrained yellow-green tint.
                float3 sun=normalize(_WorldSpaceLightPos0.xyz+float3(0,.0001,0));
                half trans=pow(saturate(dot(-normalize(i.viewDir),sun)),4);
                o.Emission=c*(1-_Night)*(.123+.24*trans+.074*tips.b)*half3(1.07,1,.72);
            }else if(id==29 || id==30){
                float seed=i.plant.w;
                float2 quadrant=float2(step(.5,frac(seed*21.8)),id==30?1:0);
                float2 uv=(quadrant+clamp(.5+p*.495,.008,.992))*.5;
                half4 tip=tex2Dbias(_Twigs,float4(uv,0,-.57));
                float t=grain(floor(uv*1024));
                float border=1-smoothstep(.81,.995,max(abs(p.x),abs(p.y)));
                float cutoff=lerp(.308,.139,smoothstep(.009,.094,max(fwidth(p.x),fwidth(p.y))));
                // Green distinguishes leaf pixels from the fine woody veins
                // already present in the atlas. Retain the veins in winter.
                clip(tip.a*(1-i.powder.z*tip.g)*border-cutoff-.27*(t-.5));
                float vein=tip.r*1.12+tip.b*.095;
                c*=lerp(.33,.87,saturate(vein))*(.83+.21*frac(seed*32.2)+.11*t);
                c=lerp(c,dot(c,half3(.27,.65,.08)).xxx,.19);
                c*=lerp(half3(.62,.43,.39),half3(.94,.94,1),tip.g);
                c=lerp(c,half3(.24,.185,.145),i.powder.z);
                float3 sun=normalize(_WorldSpaceLightPos0.xyz+float3(0,.0001,0));
                half glow=pow(saturate(dot(-normalize(i.viewDir),sun)),5);
                o.Emission=c*(1-_Night)*(.055+.235*glow)*half3(1.02,1,.58);
            }else if(id==31){
                clip(.5-i.powder.z);
                float seed=i.plant.w;
                float stem=(p.x+p.y)*.5;
                float u=abs(p.x-p.y);
                float serration=.057*sin(stem*34+sin(seed))+.019*cos(stem*112);
                float shape=pow(saturate(4*stem*(1-stem)),.82)*(.57+.079*sin(seed*4.17)+serration);
                clip(shape-u);
                float vein=1-smoothstep(.01,.078,abs(frac((stem-u*.39)*8)-.5));
                float rib=1-smoothstep(.006,.041,u);
                c*=.89+.075*vein+.086*stem-.074*cos(seed*1.31);
                c*=.52+.18*frac(seed*3.47)+.16*rib+.098*(p.x+p.y)+.083*step(p.x,p.y);
                c=lerp(c,dot(c,half3(.28,.60,.12)).xxx,.15);
                float3 sun=normalize(_WorldSpaceLightPos0.xyz+float3(0,.0001,0));
                o.Emission=c*(1-_Night)*(.065+.22*pow(saturate(dot(-normalize(i.viewDir),sun)),4))*half3(1.1,1,.54);
            }else if(id==32){
                // Let minified tips converge toward a continuous tuft rather
                // than sharpening individual stems into high-frequency stripes.
                half4 fan=tex2D(_Meadow,p);
                half distanceFade=smoothstep(.004,.042,max(fwidth(p.x),fwidth(p.y)));
                clip(fan.a-lerp(.42,.29,distanceFade));
                c*=lerp(half3(1.37,1.02,.92),half3(.79,.97,1.17),fan.g);
                c*=.43+.85*fan.r;
                c=lerp(c,half3(.61,.56,.34),.51*fan.b);
                // Fade root occlusion into the mip average. A dark stripe
                // across each entire card reads as a row from overhead.
                c*=lerp(.76+.24*smoothstep(.08,.47,frac(2*p.y)),.91,distanceFade);
                o.Emission=c*(1-_Night)*(.033+.05*fan.r);
            }else if(id==28){
                float x=abs(p.x*2-1),t=p.y;
                float edge=pow(saturate(4*t*(1-t)),.76)*(.84+.096*sin(t*37)+.035*sin(t*103));
                clip(edge-x);
                float midrib=1-smoothstep(.012,.054,x);
                float vein=1-smoothstep(.005,.072,abs(frac(10*(t-x*.19))-.5));
                c*=.74+.34*t+.32*midrib+.14*vein+.11*step(.5,p.x);
                c=lerp(c,half3(.27,.34,.11),.09);
                o.Emission=c*(1-_Night)*half3(.18,.21,.08);
            }else if(id==10){
                float groove=sin(p.x*71+sin(p.y*3.5+p.x*6)*.81);
                float fiber=.55+.29*grain(floor(p*float2(38,1.4)))+.23*grain(floor(p*float2(81,7)))+.12*groove;
                c*=half3(.86,.94,.98);
                c*=fiber;
            }else if(id==21){
                float x=abs(2*p.x-1);
                float u=p.y;
                float leaf=abs(frac(19*u-2.2*x)-.5);
                clip(min(.04+3.96*u*(1-u)-x,.51-leaf-.18*x));
                c*=.78+.26*u+.3*leaf;
            }else if(id==13){
                float2 r=p/float2(1.58,1.93)-.5;
                clip(.39-dot(r,r)*1.7+.08*frac(dot(floor(p*18),float2(.223,.61))));
            }
            o.Albedo=c;
            if(id<28 && id!=14 && id!=20 && id!=25 && id!=26)o.Emission=c*(1-_Night)*.08;
            treeSnow(i,id,o);
        }
        ENDCG
    }
    Fallback Off
}
