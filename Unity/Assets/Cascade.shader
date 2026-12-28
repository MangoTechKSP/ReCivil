Shader "ReCivil/Cascade"
{
    Properties {
        _Clock("Simulation seconds",Float)=0
        _Night("Night",Range(0,1))=0
        [HideInInspector] _Solar("To sun and direct beam",Vector)=(0,1,0,0)
        [HideInInspector] _Depth ("Depth",Float)=1
        [HideInInspector] _Src ("Source",Float)=1
        [HideInInspector] _Dst ("Target",Float)=0
    }
    SubShader {
        Tags {"Queue"="Geometry+12" "RenderType"="Opaque" "ReCivilShader"="Cascade"}
        Cull Off
        Blend [_Src] [_Dst]
        ZWrite [_Depth]
        Pass {
            Tags {"LightMode"="ForwardBase"}
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            struct v2f {
                float4 pos:SV_POSITION;
                float4 data:TEXCOORD0;
                half3 tint:TEXCOORD1;
                half3 normal:TEXCOORD2;
                float3 view:TEXCOORD3;
                float3 local:TEXCOORD4;
                UNITY_FOG_COORDS(5)
            };
            float _Clock;
            float4 _Solar;
            half _Night;
            v2f vert(appdata_full v) {
                v2f o;
                float phase=v.texcoord1.y;
                float kind=v.texcoord1.x;
                if(kind==2 || kind==4){
                    float q=v.texcoord.y;
                    float wave=(q*phase-_Clock)*4.9;
                    float crossFlow=v.texcoord.x;
                    float swell=sin(wave+crossFlow*.42)+.42*sin(2.31*wave-crossFlow*.19);
                    float3 puff=float3(cos(crossFlow*.044),.28,sin(crossFlow*.041));
                    v.vertex.xyz+=swell*puff*(kind==4?.79:.27)*q*(1-q)*4;
                }else if(kind>=5 && kind<7){
                    float lift=v.texcoord.y;
                    v.vertex.xz+=lift*min(7,abs(v.vertex.y)*.12+1)*
                        float2(sin(phase+_Clock*.36),cos(.49*phase+_Clock*.29));
                }
                o.pos=UnityObjectToClipPos(v.vertex);
                o.data=float4(v.texcoord.xy,v.texcoord1.xy);
                o.local=v.vertex.xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                o.tint=v.color.rgb;
                o.view=WorldSpaceViewDir(v.vertex);
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            float hash21(float2 xy) {
                float3 t=frac(float3(xy.xyx)*float3(.1123,.1379,.1087));
                t+=dot(t,t.yzx+38.42);
                return frac((t.x+t.y)*t.z);
            }
            float fogNoise(float2 uv) {
                float2 tex=floor(uv),f=frac(uv);
                f=f*f*(3-2*f);
                return lerp(lerp(hash21(tex),hash21(tex+float2(1,0)),f.x),
                            lerp(hash21(tex+float2(0,1)),hash21(tex+float2(1,1)),f.x),f.y);
            }
            float fbm(float2 p) {
                return .57*fogNoise(p)+.28*fogNoise(mul(float2x2(1.4,1.57,-1.57,1.4),p)+13.1)
                    +.15*fogNoise(p*4.3+31.44);
            }
            // V points from the droplet to the eye. The observed ray and the
            // antisolar axis are both negated, so their scalar product is V.L.
            // cos(42 deg) = .743145 (red), cos(40 deg) = .766044 (violet).
            // Approximate overlapping spectral responses and the Sun's width
            // in cosine space. No inverse trig or extra textures are needed.
            void primaryBow(float3 eye,half moisture,inout half3 colour,inout half opacity) {
                float mu=dot(eye,_Solar.xyz);
                float x=(mu-.743145)*43.67;
                float footprint=min(5.0,fwidth(x));
                float variance=.047+.11*footprint*footprint;
                float4 wavelengths=x-float4(.05,.42,.76,1.0);
                float4 bands=exp2(-.72135*wavelengths*wavelengths/variance);
                float3 spectral=bands.x*float3(1,.078,.014)+bands.y*float3(.18,.92,.04)
                    +bands.z*float3(.02,.31,.96)+bands.w*float3(.38,.04,.62);
                float peak=max(spectral.r,max(spectral.g,spectral.b));
                float beam=_Solar.w*saturate(1-_Night)*(.006+.19*saturate(moisture))
                    *rsqrt(variance/.031);
                float fringe=smoothstep(-.22,.14,x)*(1-smoothstep(.95,1.9,x));
                colour*=1-.45*peak*beam;
                colour+=beam*(spectral*.85+fringe*.12);
                opacity=saturate(opacity*(1+.66*peak*beam));
            }
            fixed4 frag(v2f i) : SV_Target {
                float2 uv=i.data.xy;
                float style=round(i.data.z),seed=i.data.w,t=_Clock;
                half3 albedo=i.tint;
                half3 N=normalize(i.normal),V=normalize(i.view),L=normalize(_WorldSpaceLightPos0.xyz);
                half3 snow=half3(.91,.97,1);
                half3 base=albedo;
                half alpha=1;
                float sun=saturate(dot(N,L)*.5+.5);
                float glint=pow(saturate(dot(V,reflect(-L,N))),16);
                float detail=1-smoothstep(.22,2,fwidth(uv.x));
                if(style<.5){
                    // Layered rock and damp, green shelves use model coordinates, stable through rebases.
                    float2 p=i.local.xz;
                    float y=i.local.y;
                    float fissures=fbm(p*.085+y*.006);
                    float stone=fogNoise(p*.84+float2(y*.07,-y*.063));
                    float stratum=fogNoise(float2(p.x*.05,y*.62+fissures));
                    float damp=smoothstep(.35,.78,fissures*.72+stone*.28);
                    float slab=abs(frac(y*.25+fissures*.44)-.5);
                    base=lerp(base,half3(.23,.32,.15),saturate(damp*(.13+.9*abs(N.y))));
                    base*=.36+.57*stone+.38*stratum+.26*fissures-.17*step(slab,.045);
                    base*=.61+.44*sun;
                }else if(style<1.5){
                    float2 s=float2(uv.x,uv.y+t*6);
                    float n=fbm(s*float2(.076,.067));
                    float2 race=s*float2(.46,.22)+1.72*n;
                    float ripple=fogNoise(race);
                    float curls=fogNoise(s*float2(1.4,.78)+ripple*2+n);
                    float foam=smoothstep(.52,.79,n*.39+ripple*.37+curls*.24);
                    float wavelet=fogNoise(float2(s.x*.53,s.y*2.15)+n*2);
                    float fresnel=pow(saturate(1-abs(dot(N,V))),4);
                    base=albedo*half3(.47,.67,.72)*(.74+.53*n)+half3(.02,.055,.063);
                    base=lerp(base,half3(.49,.67,.75),fresnel*(.23+.43*wavelet));
                    base=lerp(base,snow,.91*foam);
                    base+=glint*(.11+.27*ripple)+.23*smoothstep(.73,.95,wavelet)*detail;
                }else if(style<2.5 || (style>3.5 && style<4.5)){
                    // y is the fraction of flight time. Vertex spacing grows with t squared.
                    float span=max(.5,seed);
                    float q=uv.y,slide=q*span-t;
                    float lane=fogNoise(float2(uv.x*.064,t*.087));
                    float channel=fogNoise(float2(uv.x*.245+lane,slide*.73));
                    float bend=uv.x+(channel-.5)*(.74+3.28*q*q)+(lane-.5)*q*4;
                    float filament=fogNoise(float2(bend*.88,slide*1.73+lane));
                    float bubbles=fbm(float2(bend*.32,slide*2.83)+filament*.94);
                    float fine=lerp(.5,fogNoise(float2(bend*2.8,slide*6.07)+1.35*bubbles),detail);
                    float air=smoothstep(.285,.83,channel*.29+lane*.34+filament*.21+bubbles*.16+.33*q*q);
                    float haze=smoothstep(.32,.94,q)*.55;
                    float aerated=saturate(air*.87+haze+.31*(fine-.46)+.48*(bubbles-.49));
                    half3 dense=albedo*half3(.39,.64,.65)*(.69+.57*channel)+half3(.026,.061,.088);
                    dense=lerp(dense,half3(.32,.51,.535),q*q*.73);
                    if(style<2.5){
                        base=lerp(dense,snow,aerated);
                        base*=.62+.28*bubbles+.17*filament+.11*fine;
                        base+=.098*glint;
                    }else{
                        base=lerp(half3(.62,.74,.77),snow,.49+.50*fine);
                        alpha=smoothstep(.49,.75,filament*.25+bubbles*.42+channel*.18+fine*.15)
                            *.78*smoothstep(.04,.45,q);
                    }
                }else if(style<3.5){
                    // Advect irregular foam rafts away from the impact seam.
                    float v=uv.y;
                    float2 s=float2(uv.x*.089,v*7.4-t*.87);
                    float boil=fbm(s);
                    float eddies=fogNoise(s*3.7+boil*2.33);
                    float lace=fogNoise(s*8.41+eddies*2.48);
                    float flecks=lerp(.48,fogNoise(s*18.5+boil*4.2),detail);
                    float froth=.40*boil+.28*eddies+.22*lace+.1*flecks;
                    float wakes=smoothstep(.18,.50,1-v);
                    float foam=smoothstep(.18,.42,froth+.25-v*.85)*wakes;
                    foam=max(foam,.82*smoothstep(.53,.70,froth)*wakes);
                    base=lerp(albedo*half3(.52,.69,.74)+half3(.017,.067,.113),snow,foam);
                    base*=.59+.32*boil+.23*lace+.12*glint;
                    alpha=1-smoothstep(.49,.995,v+.16*(boil-.5));
                }else if(style>6.5){
                    float2 offset=i.local.xz+float2(1.8,-5.2)*t;
                    float n=fbm(offset*.041);
                    float ripples=fogNoise(offset*float2(.143,.27)+n*3.4);
                    float curl=fogNoise(offset*.67+n*5+ripples*2);
                    float2 edge=abs(uv-.5)*2;
                    float cover=1-smoothstep(.54,.99,max(edge.x,edge.y));
                    float streaks=fogNoise(offset*float2(1.74,.93)+n*5.7+curl*2.9);
                    float foam=smoothstep(.385,.755,.40*n+.23*ripples+.18*curl+.19*streaks+.19-.45*uv.y);
                    foam*=.58+.42*streaks;
                    foam=max(foam,.58*smoothstep(.58,.83,.64*curl+.36*streaks));
                    base=lerp(half3(.061,.32,.322),snow,.84*foam);
                    base*=.67+.36*ripples+.22*curl;
                    alpha=cover*(.84+.15*foam);
                }else{
                    float2 frame=uv*2-1;
                    float2 p=frame;
                    float g=t*.50+seed;
                    p.x+=.15*uv.y*sin(g);
                    float eddy=fogNoise(float2(p.x*2.17+seed*.317,p.y*2.72-t*.29));
                    float n=fbm(float2(p.x*2+seed+t*.092,p.y*2.3-t*.44)+.84*eddy);
                    float scallop=fogNoise(8.9*p+n*3.7+float2(.061,-.79)*t+seed);
                    float cloud=smoothstep(.11,.93,1-dot(p,p)+1.43*(n-.49)+.56*(eddy-.5)+.31*(scallop-.5));
                    float rims=saturate(1-frame.x*frame.x)*saturate(1-frame.y*frame.y);
                    base=lerp(half3(.52,.63,.68),snow,.19+.57*n+.14*scallop+.10*eddy);
                    if(style<5.5){
                        alpha=rims*cloud*(.16+.42*n)*smoothstep(.6,8,length(i.view));
                        if(_Solar.w>0)primaryBow(normalize(i.view),cloud*(.15+.70*n+.2*scallop),base,alpha);
                    }else{
                        float grains=hash21(floor(float2(54*p.x,67*(p.y-t*.98))));
                        alpha=rims*cloud*smoothstep(.84,.98,grains)*.55;
                    }
                }
                half light=.092+.908*(1-_Night);
                half3 daylight=lerp(half3(1,1,1),clamp(_LightColor0.rgb,.24,1.3),.21);
                base=base*light*daylight;
                #ifndef UNITY_COLORSPACE_GAMMA
                    base=GammaToLinearSpace(base);
                #endif
                fixed4 result=fixed4(base,alpha);
                UNITY_APPLY_FOG(i.fogCoord,result);
                return result;
            }
            ENDCG
        }
    }
    Fallback Off
}
