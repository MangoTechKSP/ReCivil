using System;
using UnityEngine;

namespace ReCivil
{
    public sealed class FallSite {
        public readonly string Id,Name;
        public readonly double Lat,Lon;
        public readonly float Height,Width,Bearing;
        internal readonly int Rock,Water;
        internal readonly float Speed,Curve;
        internal readonly Vector2[] Rim;
        internal readonly float Length;
        internal readonly float[] Chain;
        public float BoundsRadius=>Mathf.Max(220,Mathf.Max(Height*1.65f,Cascades.Back(this)+22)+Length*.68f);

        internal FallSite(string id,string name,double lat,double lon,float height,float width,float bearing,
            int rock,int water,float speed,float curve,params float[] trace) {
            Id=id;Name=name;Lat=lat;Lon=lon;Width=width;Height=height;Bearing=bearing;
            Rock=rock;Water=water;Speed=speed;Curve=curve;
            if(trace.Length<4){Length=width;return;}
            Rim=new Vector2[trace.Length/2];
            Chain=new float[Rim.Length];
            for(int i=0;i<Rim.Length;i++){
                Rim[i]=new Vector2(trace[2*i],trace[2*i+1]);
                if(i!=0)Chain[i]=Chain[i-1]+(Rim[i]-Rim[i-1]).magnitude;
            }
            Length=Chain[Chain.Length-1];
        }
        public Vector2 Point(float u) {
            // Meter offsets from the named WGS84 point. Tangent order puts the plunge on the left.
            if(Rim==null){
                float a=Bearing*Mathf.Deg2Rad;
                var right=new Vector2(Mathf.Cos(a),-Mathf.Sin(a));
                var down=new Vector2(-right.y,right.x);
                float v=u-.5f;
                return right*(v*Width)+down*(Curve*v*v*4+Mathf.Sin(v*11)*.018f*Width);
            }
            float s=u*Length;
            int j=1;
            while(j<Chain.Length-1 && s>Chain[j])j++;
            float t=(s-Chain[j-1])/(Chain[j]-Chain[j-1]);
            Vector2 a1=Rim[j-1],a2=Rim[j];
            if(t<=0 || t>=1)return a1+(a2-a1)*t;
            Vector2 a0=j>1?Rim[j-2]:a1*2-a2;
            Vector2 a3=j+1<Rim.Length?Rim[j+1]:a2*2-a1;
            return a1+t*.5f*((a2-a0)+t*((a0*2-a1*5+a2*4-a3)+t*(-a0+a1*3-a2*3+a3)));
        }
        public Vector2 Direction(float u){
            float eps=Mathf.Min(.085f,12/Length);
            Vector2 v=(Point(u+eps)-Point(u-eps)).normalized;
            return new Vector2(-v.y,v.x);
        }
    }

    public sealed class Cascades {
        // Explicit crest traces are simplified east/north offsets from OSM geometry.
        // The other sites use measured widths and approximate river directions.
        public static readonly FallSite[] All={
            new FallSite("Niagara","Niagara Falls · Horseshoe Falls",43.077305,-79.075620,57,670,337,
                0x635852,0x2c968e,6.1f,0,
                -213,153, -175,111, -139,63, -95,22, -52,-6, -6,-15, 46,-7, 79,8, 94,43, 96,96, 88,139, 70,177, 66,225, 79,267, 94,292),
            new FallSite("Victoria","Victoria Falls",-17.924440,25.856670,108,1708,190,
                0x61483c,0x428176,5,0,
                723,-169, 602,-134, 440,-101, 238,-47, 66,-22, -41,15, -159,49, -343,42, -512,57, -691,95, -864,145, -952,172),
            new FallSite("Iguazu","Iguazu Falls · Devil’s Throat",-25.695590,-54.436340,82,150,330,
                0x62483a,0x7b8667,4.45f,0,
                -289,321, -264,249, -210,183, -156,84, -123,35, -99,-7, -99,-39, -53,-40, -4,-37, 41,-58, 49,-28, 57,14, 68,38, 29,85, -1,98, -15,129, -14,165, -36,216, -78,423),
            new FallSite("Angel","Angel Falls · Main drop",5.967500,-62.535560,807,150,73,
                0x865e4b,0x669a96,3.7f,7, -108,209, -65,148, -21,87),
            new FallSite("Kaieteur","Kaieteur Falls",5.175000,-59.480500,226,113,33,0x835c48,0x8a7958,5.4f,13),
            new FallSite("Huangguoshu","Huangguoshu Waterfall",25.992000,105.666000,77.8f,101,265,
                0x686150,0x538d78,4,0, 22,-4, 29,23, 20,47, 24,71, 12,94),
            new FallSite("Skogafoss","Skógafoss",63.532111,-19.511139,60,25,209,0x4c504a,0x497e82,2.3f,1.2f),
            new FallSite("Dettifoss","Dettifoss",65.814667,-16.384472,45,100,337,0x57504e,0x777c78,5.8f,6.8f),
            new FallSite("Rhine","Rhine Falls",47.677220,8.615830,23,150,275,
                0x666456,0x2e8381,7.4f,0, -1,-42, 21,-15, 16,17, 21,48, 37,67, 53,73, 42,78, 30,89, 28,95, 34,117, 22,136, 18,143)
        };

        public readonly Batch Solid=new Batch(),Spray=new Batch();
        readonly FallSite site;
        readonly bool far;
        readonly Func<Vector2,float> terrain;
        readonly float reach,lip,extent,airTime,bank;
        struct Strip {
            public Vector2 P,Dir;
            public float Top,Low,Ground,Reach,Blend;
            public Vector3 At(float depth,float h)=>Batch.P(P+Dir*depth,h);
        }
        public static Vector4 Solar(Vector3 direction,Vector3 up,bool active){
            // Below the local horizon the spray cannot intercept any direct sun.
            direction.Normalize();
            float height=Vector3.Dot(direction,up);
            float beam=active?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.004f,.13f,height)):0;
            return new Vector4(direction.x,direction.y,direction.z,beam);
        }
        public static Material MaterialFor(Shader shader,bool spray) {
            var m=new Material(shader){name=spray?"ReCivil spray":"ReCivil cataract",hideFlags=HideFlags.HideAndDontSave};
            m.renderQueue=spray?3003:2012;
            m.SetFloat("_Depth",spray?0:1);
            m.SetFloat("_Dst",spray?10:0); // OneMinusSrcAlpha / Zero
            m.SetFloat("_Src",spray?5:1); // SrcAlpha / One
            return m;
        }
        public static Cascades Build(FallSite site,bool far=false,Func<Vector2,float> ground=null) {
            var model=new Cascades(site,far,ground);
            model.Construct();
            return model;
        }
        public static float Reach(FallSite site){
            return Mathf.Max(site.Height*.15f,site.Speed*Mathf.Sqrt(2*site.Height/9.81f));
        }
        public static float Back(FallSite site)=>Mathf.Clamp(site.Height*3.3f,46,468);
        Cascades(FallSite s,bool distant,Func<Vector2,float> ground){
            site=s;far=distant;terrain=ground;
            airTime=Mathf.Sqrt(2*s.Height/9.81f);
            reach=Reach(s);
            extent=Back(s);
            lip=Mathf.Clamp(s.Height*.05f,1.55f,8);
            bank=Mathf.Clamp(s.Height*1.7f,18,170);
        }
        float Ground(Vector2 p)=>terrain==null?0:terrain(p);
        static float Noise(float x)=>Mathf.Sin(x*1.527f+1.2f)*.43f+Mathf.Sin(x*.439f+3.1f)*.35f+Mathf.Sin(x*.0937f)*.22f;
        float Flux(float u) {
            float v=u*site.Length;
            if(site.Id=="Victoria"){
                // The island gaps remain visible even from the high-altitude mesh.
                if((u>.173f && u<.202f) || (u>.357f && u<.395f) || (u>.881f && u<.904f))return 0;
                if(u<.135f && Mathf.Cos(v*.207f)<-.15f)return .01f;
            }
            if(site.Id=="Iguazu" && ((u>.055f && u<.102f) || (u>.766f && u<.826f) || (u>.872f && u<.94f)))return 0;
            if(site.Id=="Angel" && (Mathf.Abs(u-.49f)>.25f || Mathf.Abs(u-.62f)<.041f))return .025f;
            if(site.Id=="Huangguoshu" && (Mathf.Abs(u-.33f)<.022f || Mathf.Abs(u-.78f)<.035f))return .04f;
            if(site.Id=="Rhine" && (Mathf.Abs(u-.58f)<.044f || Mathf.Abs(u-.76f)<.022f))return .01f;
            return Mathf.Clamp01(.79f+.30f*Noise(v*.61f)+.22f*Noise(v*.075f));
        }
        Strip Sample(float u) {
            float s=u*site.Length;
            var r=new Strip{P=site.Point(u),Dir=site.Direction(u)};
            float furthest=reach*1.22f;
            // Slow shallows pull back from the fast channels. All layers use
            // the same cross-section at the crest and at the impact line.
            float discharge=Flux(Mathf.Clamp01(u));
            r.Reach=reach*(.67f+.39f*discharge+.11f*Noise(s*.33f));
            float tail=Ground(r.P+r.Dir*furthest);
            r.Ground=Ground(r.P);
            // No modification of PQS. A low-resolution hillside gets a local edge
            // matched to the downstream terrain, even if the cliff is absent entirely.
            r.Low=Mathf.Max(tail+.56f,Ground(r.P+r.Dir*r.Reach)+.31f);
            float top=Mathf.Max(r.Low+site.Height,Mathf.Max(r.Ground+.86f,Ground(r.P-r.Dir*lip)+.57f));
            float edge=Mathf.Clamp01(Mathf.Max(0,Mathf.Max(-s,s-site.Length))/bank);
            float rim=1-Mathf.SmoothStep(0,1,edge);
            float rough=Noise(s*.57f)*.087f*site.Height*Mathf.Sin(Mathf.PI*edge);
            r.P+=r.Dir*(.074f*bank*Noise(s*.22f)*Mathf.Sin(Mathf.PI*edge));
            r.Top=Mathf.Lerp(r.Ground-1,top,rim);
            r.Top+=rough+rim*Mathf.Min(.5f,lip*.092f)*Noise(s*.77f);
            r.P+=r.Dir*(rim*Mathf.Min(.95f,reach*.07f)*Noise(s*.52f));
            r.Blend=rim;
            return r;
        }
        Vector3 Fall(Strip p,float t,float s,bool sheet) {
            float h=Mathf.Lerp(p.Top,p.Low-.52f,t*t);
            float f=t*(1-t)*4;
            float roll=Noise(s*.43f+2*t)+.45f*Noise(s*.83f+t*6);
            float x=p.Reach*t+roll*Mathf.Min(reach*.047f,2.3f)*f;
            if(site.Id=="Angel")x+=f*13f;
            if(sheet)x+=.19f+f*Mathf.Min(3.8f,.125f*reach)*(1.15f+.89f*Noise(s*.32f));
            return p.At(x,h);
        }
        Vector3 Upstream(Strip p,float t,bool water) {
            float z=-extent*t*(.88f+.09f*Noise(p.P.x*.11f+p.P.y*.09f));
            float outer=Ground(p.P+p.Dir*z);
            float shore=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.3f,1,t));
            float y=Mathf.Lerp(p.Top,outer-2.7f,shore);
            if(!water)y-=lip*p.Blend;
            else y+=Mathf.Sin(t*4.2f)*.23f+Mathf.Min(t*15,1)*.27f*Noise(p.P.x*.66f+p.P.y*.23f+t*45);
            return p.At(z,y);
        }
        Vector3 Face(Strip p,float t,float s){
            float y=Mathf.Lerp(p.Top-lip*p.Blend,p.Low-3,t);
            float v=(.37f*Noise(s*.134f)+.1f*Noise(y*.51f+s*.03f))*(Mathf.Min(22,site.Height*.09f));
            float depth=-1.2f+Mathf.Sin(Mathf.PI*t)*v;
            return p.At(depth,y);
        }
        Vector3 Pool(Strip p,float t) {
            float length=Mathf.Min(77,reach*3.6f)*(.93f+.13f*Noise(p.P.x*.27f+p.P.y*.14f));
            float d=p.Reach-.89f+length*t;
            float h=Ground(p.P+p.Dir*d);
            float swell=Noise((p.P.x+p.P.y*.67f)*.51f+9*t);
            float crest=1-Mathf.SmoothStep(0,1,t*2);
            float y=Mathf.Lerp(p.Low+.15f+crest*(.79f+.65f*swell),h+.29f,
                Mathf.SmoothStep(0,1,Mathf.InverseLerp(.57f,1,t)));
            return p.At(d,y);
        }
        void Slice(Strip a,Strip b,float at,float len,float flux) {
            int bands=far?3:10;
            for(int i=0;i<bands;i++){
                float x=i/(float)bands,y=(i+1)/(float)bands;
                Solid.Face(Face(a,x,at),Face(b,x,at+len),Face(b,y,at+len),Face(a,y,at),site.Rock,0,len,(y-x)*site.Height,x*site.Height,at);
                Solid.Face(Upstream(a,x,false),Upstream(b,x,false),Upstream(b,y,false),Upstream(a,y,false),site.Rock,0,len,(y-x)*extent,x*extent,at);
                if(flux>.045f){
                    Solid.Face(Upstream(a,x,true),Upstream(b,x,true),Upstream(b,y,true),Upstream(a,y,true),site.Water,1,len,(y-x)*extent,x*extent,at);
                    var ripples=y<=.5f?Solid:Spray;
                    ripples.Face(Pool(a,x),Pool(b,x),Pool(b,y),Pool(a,y),site.Water,3,len,y-x,x,at);
                }
            }
            // Wet lip and rock apron meet at the same vertices as the parabola.
            Vector3 topA=a.At(0,a.Top),topB=b.At(0,b.Top);
            Solid.Face(topA,topB,Face(b,0,at+len),Face(a,0,at),site.Rock,0);
            Solid.Face(Face(a,1,at),Face(b,1,at+len),Pool(b,0),Pool(a,0),site.Rock,0);
            if(flux<=.045f)return;
            int rows=far?6:Mathf.Clamp((int)(airTime*4.5f),15,35);
            Solid.Seed=airTime;
            for(int i=0;i<rows;i++){
                float x=i/(float)rows,y=(i+1)/(float)rows;
                Solid.Face(Fall(a,x,at,false),Fall(b,x,at+len,false),Fall(b,y,at+len,false),Fall(a,y,at,false),
                    site.Water,2,len,y-x,x,at);
                if(!far && flux>.39f && i>0 && i<rows-1){
                    Spray.Seed=airTime;
                    Spray.Face(Fall(a,x,at,true),Fall(b,x,at+len,true),Fall(b,y,at+len,true),Fall(a,y,at,true),
                        0xe8ffff,4,len,y-x,x,at);
                }
            }
            Solid.Seed=0;
        }
        // Seal the space behind a wet edge, including cuts made by midstream
        // islands. Stepped rock and a curling sheet replace the open side profile.
        void ReturnEdge(Strip p,float s,bool end){
            int bands=far?3:10;
            for(int j=0;j<bands;j++){
                float x=j/(float)bands,y=(j+1)/(float)bands;
                Solid.Face(Upstream(p,x,false),Upstream(p,y,false),Upstream(p,y,true),Upstream(p,x,true),site.Rock);
            }
            int rows=far?6:Mathf.Clamp((int)(airTime*4.5f),15,35);
            var axis=new Vector3(p.Dir.y,0,-p.Dir.x)*(end?1:-1);
            Vector3 fold(float t){
                var a=Fall(p,t,s,false);
                var wall=Face(p,t*t,s);
                return a+(wall-a)*.29f+axis*(Mathf.Sin(t*Mathf.PI)*(.34f+.14f*Noise(t*9+s)));
            }
            Solid.Seed=airTime;
            for(int i=0;i<rows;i++){
                float x=i/(float)rows,y=(i+1)/(float)rows;
                var a=Fall(p,x,s,false);var b=Fall(p,y,s,false);
                var c=fold(x);var d=fold(y);
                Solid.Face(a,c,d,b,site.Water,2,2,y-x,x,s);
                Solid.Face(c,Face(p,x*x,s),Face(p,y*y,s),d,site.Rock);
            }
            Solid.Seed=0;
        }
        void Cloud(Strip p,float s) {
            // The inside bend of Horseshoe Falls catches spray from both sides.
            // Low clouds cover the impact while tall plumes spill above the lip.
            float u=s/site.Length;
            float convergence=site.Id=="Niagara"?Mathf.Exp(-Mathf.Pow((u-.424f)*6.4f,2)):0;
            float height=Mathf.Clamp(site.Height*(.85f+.96f*convergence+.27f*Noise(s*.053f)
                +(site.Id=="Victoria"?.43f:0)),10,164);
            float radius=Mathf.Clamp(height*.37f,5,43);
            var up=Vector3.up;
            Vector3 axis=new Vector3(p.Dir.y,0,-p.Dir.x);
            Vector3 forward=new Vector3(p.Dir.x,0,p.Dir.y);
            for(int i=0;i<(far?1:3);i++){
                float q=s*1.793f+i*.831f;
                var start=p.At(p.Reach+1+radius*.45f*i,p.Low-height*(i==0?.13f:.065f));
                float scale=.86f+.27f*Noise(q);
                var w=(axis*Mathf.Cos(i*1.047f)+forward*Mathf.Sin(i*1.047f))*radius*scale;
                float factor=i==0?.54f:i==1?1.05f:.78f;
                if(far)factor=1;
                var rise=(up+forward*.20f+axis*(.21f*Noise(q*.43f))+
                    Vector3.left*.125f)*height*scale*factor;
                Spray.Seed=q;
                Spray.Face(start-w,start+w,start+w+rise,start-w+rise,0xe6f4ff,5,1,1);
                if(!far && i==0){
                    w*=.85f;
                    Spray.Face(start-w,start+w,start+w+rise*.46f,start-w+rise*.46f,0xf0fbff,6,1,1);
                }
            }
        }
        // Foam carried out of the Horseshoe. The narrow throat opens into
        // the lower river. Keep all strips inside the downstream basin and
        // let the margins fade into the game's existing water.
        void LowerRiver(){
            int rows=far?9:22;
            int columns=far?5:11;
            Vector3 river(float x,float t){
                float z=12+257*t;
                float w=32+Mathf.SmoothStep(0,1,t*1.9f)*99;
                var p=new Vector2(9-138*t+(2*x-1)*w,z);
                float h=Ground(p);
                return Batch.P(p,h+.17f+.045f*Noise(p.x*.23f+p.y*.07f));
            }
            for(int i=0;i<rows;i++)for(int j=0;j<columns;j++){
                float a=(float)j/columns,b=(float)(j+1)/columns;
                float z=(float)i/rows,w=(float)(i+1)/rows;
                Spray.Face(river(a,z),river(b,z),river(b,w),river(a,w),site.Water,7,b-a,w-z,z,a);
            }
            // Two scales of wind-sheared spray. Their overlap is strongest
            // in the plunge zone rather than above the entire cliff rim.
            int count=far?4:12;
            for(int i=0;i<count;i++){
                float a=i*2.39996f;
                var anchor=new Vector2(5+38*Mathf.Sin(a)-i*2,42+Mathf.Cos(a)*21+i*4);
                float height=49+32*Mathf.Sin(a*3)+23*(i%3);
                var bottom=Batch.P(anchor,Ground(anchor)-.21f*height);
                var plume=new Vector3(-22+12*Mathf.Sin(a),height+31,31+12*Mathf.Cos(a));
                var side=new Vector3(Mathf.Cos(a*.36f),0,Mathf.Sin(a*.36f))*(43+height*.35f);
                Spray.Seed=42.31f+i*3.76f;
                Spray.Face(bottom-side,bottom+side,bottom+side+plume,bottom-side+plume,0xffffff,5,1,1);
            }
        }
        void Construct() {
            int n=Mathf.Clamp(Mathf.CeilToInt(site.Length/(far?17f:4.2f)),far?10:26,far?106:320);
            float step=site.Length/n;
            int flank=Mathf.Clamp(Mathf.CeilToInt(bank/step),2,21);
            var prev=Sample(-bank/site.Length);
            float last=-bank;
            bool flowing=false;
            for(int i=1;i<=n+2*flank;i++){
                int j=i-flank;
                float s=j<0?bank*j/flank:j>n?site.Length+bank*(j-n)/flank:j*step;
                var next=Sample(s/site.Length);
                float f=j>0 && j<=n?Flux((j-.5f)/n):0;
                if((f>.045f)!=flowing)ReturnEdge(prev,last,flowing);
                flowing=f>.045f;
                Slice(prev,next,last,s-last,f);
                last=s;prev=next;
            }
            if(site.Id=="Niagara")LowerRiver();
            float stride=Mathf.Clamp(site.Height*.22f,4.6f,26)*(far?1.8f:1);
            int count=Mathf.Clamp(Mathf.CeilToInt(site.Length/stride),3,far?44:112);
            for(int i=0;i<count;i++) {
                float u=(i+.5f)/count;
                if(Flux(u)>.17f)Cloud(Sample(u),u*site.Length);
            }
        }
    }
}
