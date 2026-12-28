Shader "ReCivil/Dust" {
 Properties {
   _Age("Age",Float)=0
   _Delay("Fall",Float)=1.2
   _Night("Night",Float)=0
   _Wind("Local wind",Vector)=(2.4,0,.8,0)
 }
 SubShader {
  Tags {"Queue"="Transparent+12" "RenderType"="Transparent" "IgnoreProjector"="True"}
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #pragma multi_compile_fog
   #include "UnityCG.cginc"
   float _Age,_Delay,_Night;
   float4 _Wind;
   struct Input {
      float4 pos:SV_POSITION;
      float3 uv:TEXCOORD0;
      float4 tint:COLOR;
      UNITY_FOG_COORDS(1)
      float3 fire:TEXCOORD2;
   };
   float hash(float2 p){
      float3 q=frac(p.xyx*float3(.1031,.103,.0973));
      q+=dot(q,q.yzx+33.33);
      return frac((q.x+q.y)*q.z);
   }
   float fogNoise(float2 p){
      float2 v=floor(p),f=frac(p); f=f*f*(3-2*f);
      return lerp(lerp(hash(v),hash(v+float2(1,0)),f.x),lerp(hash(v+float2(0,1)),hash(v+1),f.x),f.y);
   }
   Input vert(appdata_full v){
      Input o;
      o.fire=0;
      float id=v.texcoord1.y,ground=v.texcoord1.x;
      float2 u=v.texcoord.xy-.5;
      float2 breeze=_Wind.xz/max(1,length(_Wind.xz)/12);
      if(ground>8.5){
         o.pos=UnityObjectToClipPos(v.vertex);
         o.uv=float3(v.texcoord.xy,id);
         o.fire=float3(9,0,0);
         o.tint=v.color;
         UNITY_TRANSFER_FOG(o,o.pos);
         return o;
      }
      if(ground>5.5){
         // Cloud is born on a real release / first terrain contact. Initial
         // horizontal momentum decays, while the wake rises and catches wind.
         bool landing=ground>6.5;
         float age=max(0,_Age-id);
         float3 rnd=v.color.rgb;
         float scale=v.normal.y;
         float major=smoothstep(.58,.86,scale);
         float life=(landing?16.+7.8*rnd.z:10.+4.9*rnd.z)*lerp(.53,1.,major);
         float2 outward=v.normal.xz;
         float reach=clamp(length(outward),1.,2.55);
         life+=(reach-1.)*4.;
         float progress=saturate(age/life);
         float roll=rnd.y*6.283+age*(.32+.29*rnd.z);
         float2 curl=float2(cos(roll),sin(roll));
         float outflow=1-exp(-age*(landing?.49:1.34));
         float head=1-exp(-age*(landing?1.46:2.52));
         float radius=scale*(1.8+(landing?11.4:10.2)*head+(landing?3.55:2.8)*sqrt(age));
         radius*=lerp(.65,1.,major)*(.91+.22*rnd.x);
         float3 p=v.vertex.xyz;
         float travel=landing?(10.+26.*rnd.x)*saturate(ground-7.):(5.+9.*rnd.z);
         p.xz+=outward*scale*travel*outflow+curl*radius*.15;
         float drift=landing?.035+.32*progress:.12+.46*progress;
         p.xz+=breeze*age*drift;
         // Heavy dust cascades beside the facade before lifting. Keep the
         // dense base intersecting the ground until it is mostly dispersed.
         float drop=min(v.color.a*1020.,age*age*(1.65+1.7*rnd.y));
         float lift=radius*(.24+.28*rnd.z)+age*(.24+.42*rnd.x)*progress;
         p.y+=landing?lift:max(-drop+radius*.11,-v.color.a*1020.+lift);
         float4 eye=float4(UnityObjectToViewPos(p),1);
         eye.xy+=u*radius*(landing?float2(2.64,2.04):float2(2.48,2.63));
         o.pos=mul(UNITY_MATRIX_P,eye);
         o.uv=float3(u,71*rnd.z+23*rnd.x);
         float alpha=smoothstep(0,.13,age)*(1-smoothstep(.32,1.,progress));
         o.tint=float4(lerp(float3(.46,.444,.426),float3(.62,.606,.574),rnd.x),
            alpha*(landing?.94:.86)*lerp(.6,1.,major)*lerp(1.,.26,_Night));
         o.fire=float3(ground,progress,age);
         if(alpha<=0)o.pos=float4(0,0,-1,1);
         UNITY_TRANSFER_FOG(o,o.pos);
         return o;
      }
      if(ground>=3){
         bool smoke=ground<3.5;
         bool flame=ground>3.5 && ground<4.5;
         float family=floor(id/1000);
         id-=1000*family;
         float3 rand=frac(id*float3(.618,.413,.772));
         bool debris=family==1;
         bool flash=family==0;
         float scale=debris?1.45:flash?.9:.78;
         float life=smoke?4.7+rand.x*2.1:.83+rand.z*1.65;
         float end=flash?.46:debris?11:8.5;
         float time=_Age-(debris?max(0,_Delay-.37):0);
         float start=rand.y*life*(flash?.023:smoke?.78:.86);
         float age=fmod(max(time-start,0),life);
         float birth=time-age;
         float progress=age/life;
         float fade=smoothstep(0,.17,time-start)*(1-smoothstep(end*.78,end,birth));
         fade*=1-smoothstep(.48,1,progress);

         float3 p=v.vertex.xyz;
         float2 size;
         float spin=id+birth*.4;
         float2 swirl=float2(cos(spin+age),sin(spin+age*.72));
         if(smoke){
            p.y+=scale*(1.5+age*(4.3+rand.z*2.4)-.23*age*age);
            p.xz+=breeze*age*(.3+.57*progress)+swirl*age*.78;
            size=scale*(3.7+age*3.6)*float2(.86+rand.x*.48,1.21);
            o.tint=float4(.13,.125,.12,(flash?.44:.77)*fade);
         }else if(flame){
            // Fuel burns on a fixed substrate. Only the crest bends in the
            // local wind. A short initial flash belongs to the contact point.
            float rise=flash?.07:.4+.53*rand.z;
            fade=smoothstep(0,rise,time)*(1-smoothstep(end*(flash?.24:.7),end,time));
            float height=scale*(4.1+3.4*rand.y)*(.57+.43*fade);
            height*=1+.066*sin(time*10+id)+.045*sin(time*15-id);
            float y=u.y+.5;
            if(flash) p.y+=time*2;
            p.y+=height*y;
            p.xz+=y*height*(breeze*.046+float2(sin(time*3+id),cos(time*4-id))*.052);
            size=float2(scale*(2.1+1.8*rand.x),0);
            o.tint=float4(1,1,1,fade*(flash?.92:.81));
         }else{
            p.xz+=breeze*age*.4+swirl*age*(flash?6:1.8);
            p.y+=age*(7+rand.z*6-3.7*age);
            size=float2(.028,.13)*(1+rand.x);
            o.tint=float4(2.1,.36+.48*rand.x,.062,fade);
         }
         float4 eye=float4(UnityObjectToViewPos(p),1);
         float2 up=mul(UNITY_MATRIX_MV,float4(0,1,0,0)).xy;
         if(flame)size.y=scale*3.4*saturate(1-length(up)*2.2);
         up=dot(up,up)>.01?normalize(up):float2(0,1);
         eye.xy+=float2(up.y,-up.x)*u.x*size.x+up*u.y*size.y;
         o.pos=mul(UNITY_MATRIX_P,eye);
         o.uv=float3(u,id);
         o.fire=float3(ground,progress,age);
         if(fade<=0)o.pos=float4(0,0,-1,1);
         UNITY_TRANSFER_FOG(o,o.pos);
         return o;
      }
      float localHit=step(1.5,ground);
      ground*=1-localHit;
      float t=_Age*(1+.97*localHit)-(ground*_Delay+frac(id*.671)*(.42+.85*ground));
      float a=max(0,t),r=pow(a,.64)*(1.5+frac(.98*id)*2.8)+.65;
      r*=1-.57*localHit;
      float3 p=v.vertex.xyz+float3(cos(id*2.39),0,sin(id*2.39))*a*(1+ground*1.4);
      p.xz+=breeze*a*.24;
      p.y+=a*(1+1.4*frac(.71*id));
      float4 eye=UnityObjectToViewPos(p).xyzz;eye.w=1;
      eye.xy+=u*r*2.75;
      o.pos=mul(UNITY_MATRIX_P,eye);
      o.uv=float3(u,id);
      o.tint=float4(v.color.rgb*(1-.84*_Night),(.32-.10*localHit)*smoothstep(0,.19,t)*(1-smoothstep(.6,5.5,t)));
      if(o.tint.a<=0)o.pos=float4(0,0,-1,1);
      UNITY_TRANSFER_FOG(o,o.pos);
      return o;
   }
   float4 frag(Input i):SV_Target {
      float2 p=i.uv.xy;
      float radius=dot(p,p);
      if(i.fire.x>8.5){
         float2 spot=p+fmod(i.uv.z,83.);
         float grain=fogNoise(spot*5.4);
         float ash=fogNoise(spot*1.83)*.52+grain*.32+.16*fogNoise(spot*15.7);
         float heat=saturate((_Age-.69*(1-i.tint.a)-.26*grain)*.58);
         float fray=3.6*i.tint.a*(1-i.tint.a);
         i.tint.a=saturate(i.tint.a+(ash-.52)*fray*1.46)*smoothstep(0,1,heat);
         i.tint.rgb=(i.tint.rgb*(.6+.61*grain)+float3(.075,.069,.06)*smoothstep(.56,.85,ash))*(1-.8*_Night);
      }else if(i.fire.x>5.5){
         clip(.25-radius);
         float2 q=p*5.4+i.uv.z-float2(0,i.fire.z*.19);
         float2 curl=float2(fogNoise(q*.75),fogNoise(q*.79+21.7))-.5;
         q+=curl*.53;
         float2 r=mul(float2x2(.8,.6,-.6,.8),q)*2.14;
         float density=.44*fogNoise(q)+.27*fogNoise(r)+.17*fogNoise(q*4.52)+
                       .085*fogNoise(r*5.3)+.035*fogNoise(q*27.+i.fire.z*.09);
         float2 d=p+curl*.17;
         float rim=1-smoothstep(.135,.25,radius);
         float volume=smoothstep(.045,.66,1.12-5.*dot(d,d)+1.72*(density-.5));
         i.tint.a*=volume*rim;
         // Cool reflected light in the folds and softer sunlit tops.
         float light=saturate(.49+.82*p.y+1.17*(density-.5)+.12*curl.y);
         i.tint.rgb*=lerp(float3(.59,.60,.63),float3(1.29,1.28,1.25),light)*(1-.72*_Night);
      }else if(i.fire.x>3.5 && i.fire.x<4.5){
         // Advect a rippling boundary faster than the larger buoyant eddies.
         // The signed fuel field turns into turbulent soot above the roots.
         float y=p.y+.5;
         float t=_Age*(1.06+frac(i.uv.z*.35)*.55);
         float2 q=float2(p.x*3.4,y*3.2-t*2.9)+i.uv.z;
         float curl=fogNoise(q)-.5;
         float shear=fogNoise(q*1.74+float2(13,-t*1.6))-.5;
         float x=p.x+(curl*.39+shear*.13)*(.13+y);
         float2 st=float2(x*8.7,y*5.6-t*6.4)+i.uv.z+float2(shear,curl)*.88;
         float n=.55*fogNoise(st)+.29*fogNoise(st*2.22)+.16*fogNoise(st*5.13);
         float fuel=.57-abs(x)*1.18-y*.89+1.18*(n-.5)+curl*.34;
         float edge=(1-smoothstep(.39,.5,abs(p.x)))*(1-smoothstep(.78,1,y));
         float burn=smoothstep(-.047,.12,fuel);
         float soot=smoothstep(-.32,-.05,fuel)*smoothstep(.12,.59,y);
         float3 fire=lerp(float3(.74,.076,.009),float3(1.48,.39,.028),smoothstep(-.05,.31,fuel));
         fire=lerp(fire,float3(1.94,1.23,.53),smoothstep(.29,.73,fuel));
         float3 charred=float3(.12,.093,.078)*(.44+n)*(1-.72*_Night);
         i.tint.rgb=lerp(charred,fire,burn);
         i.tint.a*=edge*max(.58*soot,burn);
      }else if(i.fire.x>4.5){
         i.tint.a*=saturate(1-4*radius);
      }else if(i.fire.x>2.5){
         clip(.25-radius);
         float2 v=p*4.3+i.uv.z-float2(0,_Age*.54);
         float2 warp=float2(fogNoise(v*.89),fogNoise(v*.88+9.2))-.5;
         v+=warp*1.46;
         float h=.54*fogNoise(v)+.27*fogNoise(v*2.27)+.13*fogNoise(v*4.7)+.06*fogNoise(v*9.6);
         float lit=saturate(.4+p.y*.66+1.43*(h-.5));
         float hot=1-smoothstep(.2,1.6,i.fire.z);
         i.tint.rgb*=lerp(.21,1.87,lit)*(1-.78*_Night);
         i.tint.rgb+=float3(.37,.074,.012)*hot*hot;
         float2 d=p+warp*.24;
         i.tint.a*=smoothstep(-.05,.52,.72-4*dot(d,d)+1.68*(h-.51))*saturate(2-8*radius);
      }else{
         clip(.25-radius);
         float2 v=p*4+i.uv.z-float2(0,_Age*.45);
         float h=.6*fogNoise(v)+.25*fogNoise(v*2.3)+.15*fogNoise(v*5);
         i.tint.a*=saturate(1.5-6*radius-1.35*h);
         i.tint.rgb*=.77+.32*h;
      }
      UNITY_APPLY_FOG(i.fogCoord,i.tint);
      return i.tint;
   }
   ENDCG
  }
 }
}
