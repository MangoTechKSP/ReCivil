using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace ReCivil {
    public static partial class Geology {
        public sealed class Site {
            public readonly string Name;
            public readonly double Lat,Lon;
            public readonly float Radius;
            public readonly int Kind;
            public Site(string name,double lat,double lon,float radius,int kind){
                Name=name;Lat=lat;Lon=lon;Radius=radius;Kind=kind;
            }
        }
        public static readonly Site[] Parks={
            new Site("ElCapitan",37.7315,-119.6376,1200,0),
            new Site("YellowstoneRim",44.654,-110.7707,960,1),
            new Site("GrandPrismatic",44.525,-110.8382,94,2),
            new Site("OldFaithful",44.46046,-110.82815,44,3),
            new Site("Everest",27.9881,86.9250,SummitRadius,SummitKind)
        };
        static float Sin(float v)=>Mathf.Sin(v);
        static float Sat(float v)=>Mathf.Clamp01(v);
        static float Weather(float x,float y){
            int i=Mathf.FloorToInt(x),j=Mathf.FloorToInt(y);
            float a=x-i,b=y-j;
            a*=a*(3-2*a);b*=b*(3-2*b);
            int key=i+1559*j;
            return Mathf.Lerp(Mathf.Lerp(U(key),U(key+1),a),Mathf.Lerp(U(key+1559),U(key+1560),a),b);
        }
        static int Mix(int a,int b,float t){
            t=Sat(t);
            int c=0;
            for(int k=0;k<24;k+=8)c|=(int)Mathf.Lerp((a>>k)&255,(b>>k)&255,t)<<k;
            return c;
        }
        static float[] Decode(bool granite,int w,int h){
            var field=new float[w*h];
            using(var br=new BinaryReader(new GZipStream(new MemoryStream(Convert.FromBase64String(granite?Cap:Gibbon)),CompressionMode.Decompress))){
                int value=0;
                for(int i=0;i<field.Length;i++)field[i]=(value+=br.ReadInt16())*.1f;
            }
            return field;
        }
        public static bool MaskAt(int index,float east,float north){
            float x,z;
            switch(index){
                case 0:x=(east-100)/650;z=(north-75)/360;break;
                case 1:x=east/50;z=north/330;break;
                case 2:x=east/65;z=north/54;break;
                case 3:x=east/26;z=north/23;break;
                case 4:x=east/1530;z=north/1800;break;
                default:return false;
            }
            return x*x+z*z<1;
        }
        static float Sag(float east,float north)=>(float)((east*east+north*north)/(2*Grid.R));
        static float Median(float[] a,int count){
            Array.Sort(a,0,count);
            return (a[(count-1)/2]+a[count/2])*.5f;
        }
        // Estimate a local datum from the low ground and the high shoulders.
        // Both the DEM and host samples live in the same tangent frame. The
        // difference between the two residual medians is the missing relief.
        static void Register(float[] data,int w,int h,bool granite,Func<float,float,float> ground,
                             out float bias,out float unresolved){
            var low=new float[512];var high=new float[512];var middle=new float[512];
            int n=0,m=0,k=0;
            float floor=granite?1209:2132,peak=granite?2190:2220;
            for(int j=6;j<h-5;j+=7)for(int i=6;i<w-5;i+=7){
                float x=15*(i-w/2),z=15*(j-h/2),dem=data[j*w+i];
                float residual=ground(x,z)+Sag(x,z)-dem;
                middle[k++]=residual;
                if(dem<floor+(granite?21:9))low[n++]=residual;
                if(dem>peak)high[m++]=residual;
            }
            float robust=Median(middle,k);
            float valley=n>=4?Median(low,n):robust;
            float plateau=m>=4?Median(high,m):robust;
            float gap=Math.Max(0,valley-plateau);
            // Already detailed terrain can be vertically offset. Preserve its
            // relief and register texture to a robust, shared elevation offset.
            unresolved=Mathf.SmoothStep(0,1,Sat((gap/(peak-floor)-.085f)/.74f));
            bias=Mathf.Lerp(robust,valley,unresolved);
        }
        static float Conform(float terrain,float desired,float edge,float unresolved,bool granite){
            // Only replace missing relief. At a matching or higher surface,
            // this is a depth skin, never an additive cliff above an existing one.
            float skin=granite?.095f:.07f;
            float delta=desired-terrain;
            float ceiling=skin+unresolved*(granite?1200:165);
            float target=Mathf.Clamp(delta+skin,-2.5f,ceiling);
            float weight=Mathf.SmoothStep(0,1,Sat(edge/(granite?19:13)));
            return terrain+Mathf.Lerp(-3.5f,target,weight);
        }
        public static void CheckTerrainFit(){
            CheckSummitFit();
            for(int index=0;index<2;index++){
                bool granite=index==0;
                int w=granite?161:129,h=granite?133:113;
                int sx=15*(w/2),sz=15*(h/2);
                float[] data=Decode(granite,w,h);
                float Sample(float x,float z){
                    int col=Mathf.RoundToInt(x/15)+w/2,row=Mathf.RoundToInt(z/15)+h/2;
                    return data[row*w+col]-Sag(x,z);
                }
                float flat=granite?1209:2135;
                // Constant valley floor, a fully resolved DEM, and an offset
                // high-resolution slope with a higher native outcrop at center.
                for(int mode=0;mode<3;mode++){
                    float Host(float x,float z){
                        if(mode==0)return flat-Sag(x,z);
                        if(mode==1)return Sample(x,z)+83;
                        float outcrop=Mathf.Max(0,1-(x*x+z*z)/8100);
                        return Sample(x,z)-32+.003f*x+37*outcrop;
                    }
                    Register(data,w,h,granite,Host,out float bias,out float fraction);
                    if(mode==0 && fraction<.98f || mode>0 && fraction>.0001f || mode==1 && Math.Abs(bias-83)>.01f)
                        throw new Exception("Geology vertical registration");
                    bool lite=mode==2;
                    var batch=Build(Parks[index],lite,Host,default(Eruption));
                    int expected=(w-1)*(h-1)*(lite?1:4)/2;
                    float peak=0;int edgeCount=0;
                    for(int i=0;i<expected*3;i++){
                        var p=batch.V[i];var n=batch.Normals[i];
                        float native=Host(p.x,p.z),offset=p.y-native;
                        if(!(n.y>0 && Math.Abs(n.sqrMagnitude-1)<.0002f) || !(Math.Abs(p.y)<20000))
                            throw new Exception("Geology normal or vertex");
                        if(Math.Abs(p.x)==sx || Math.Abs(p.z)==sz){
                            if(Math.Abs(offset+3.5f)>.003f)throw new Exception("Geology seam");
                            edgeCount++;
                        }
                        peak=Mathf.Max(peak,offset);
                        if(mode==2 && p.x==0 && p.z==0 && offset>0)
                            throw new Exception("Geology native crest");
                    }
                    if(edgeCount<100 || (mode==0?peak<(granite?900:85):peak>.101f))
                        throw new Exception("Geology relief envelope");
                }
            }
            for(int i=0;i<Parks.Length;i++){
                if(!MaskAt(i,0,0) || MaskAt(i,Parks[i].Radius,0) || MaskAt(i,0,Parks[i].Radius))
                    throw new Exception("Geology exclusion extent");
            }
        }
        static void Relief(Batch b,bool granite,bool lite,Func<float,float,float> ground){
            int w=granite?161:129,h=granite?133:113;
            float[] data=Decode(granite,w,h);
            Register(data,w,h,granite,ground,out var bias,out var unresolved);
            int step=lite?2:1;
            var points=new Vector3[w*h];
            for(int j=0;j<h;j+=step)for(int i=0;i<w;i+=step){
                float x=15*(i-w/2),z=15*(j-h/2);
                int index=j*w+i;
                float edge=Math.Min(Math.Min(i,w-i-1),Math.Min(j,h-j-1));
                float y=ground(x,z),target=data[index]+bias-Sag(x,z);
                points[index]=new Vector3(x,Conform(y,target,edge,unresolved,granite),z);
            }
            for(int j=0;j<h-step;j+=step)for(int i=0;i<w-step;i+=step){
                int k=j*w+i,top=k+w*step;
                var a=points[k];var c=points[top+step];var d=points[k+step];var p=points[top];
                float slope=1-Vector3.Cross(p-a,d-a).normalized.y;
                float colour=.53f*Weather(a.x*.0061f,a.z*.0048f)+
                    .32f*Weather(a.x*.017f+63,a.z*.019f)+.15f*Weather(a.x*.051f,a.z*.049f-22);
                int stone=Mix(granite?0x958779:0x986944,granite?0xe0d4be:0xe2b786,colour);
                if(granite){
                    // Darker diorite intrusions cross the southeast wall.
                    float x=a.x-267,y=a.y-bias-1790;
                    float band=Math.Abs(y+.45f*x+79*Sin(x*.021f));
                    stone=Mix(stone,0x464443,Sat((112-band)/67)*Sat((255-Math.Abs(x))/85));
                }
                int soil=Mix(0x3c4834,granite?0x817d64:0x828051,colour);
                int rgb=Mix(soil,stone,Sat((slope-.034f)*5));
                b.Tri(a,p,c,rgb,granite?0:1);
                b.Tri(a,c,d,rgb,granite?0:1);
            }
            if(granite)return;
            // Trace the thalweg of the Gibbon across the drop, keeping the film above the fitted bed.
            int[] river={120,120,105,75,45,90,120,105,105,120,105,90,30,0,-30,-60,-60,-45,-30,-15,0,15,0,0,-15,-30,-45,-45};
            Vector3 left=default(Vector3),right=left;
            for(int i=0;i<=3*(river.Length-1);i++){
                int row=98-i;
                int u=Math.Min(i/3,river.Length-2);
                float x=Mathf.Lerp(river[u],river[u+1],i/3f-u);
                int n=row*w+(int)Math.Round(64+x/15);
                if(step==2){
                    row-=row%2;
                    if(i%2!=0)continue;
                    n=row*w+2*(int)Math.Round(32+x/30);
                }
                var pt=points[n];
                float extent=7+1.1f*Sin(i*.73f);
                var mid=new Vector3(x,pt.y+.12f,pt.z);
                var l=mid-Vector3.right*extent;var r=mid+Vector3.right*extent;
                if(i>0)b.Face(left,right,r,l,Math.Abs(mid.y-left.y)>1.7f?0xc9e4df:0x48797a,3);
                left=l;right=r;
            }
        }
        static void Thermal(Batch b,bool geyser,bool lite,Func<float,float,float> ground){
            int n=lite?72:180,m=lite?19:40;
            float level=ground(0,0)+(geyser?2.5f:.64f);
            var prev=new Vector3[n+1];
            var next=new Vector3[n+1];
            for(int j=0;j<=m;j++){
                float r=j/(float)m;
                for(int i=0;i<=n;i++){
                    float a=(i%n)*2*Mathf.PI/n;
                    float dx=Mathf.Cos(a),dz=Sin(a);
                    float lobe=.062f*Sin(3*a+.91f)+.033f*Sin(7*a+1)+.071f*(Weather(dx*6,dz*6)-.5f);
                    float split=Weather(dx*15+2*r,dz*15-r);
                    float run=Sat((Weather(dx*8+1.5f*r,dz*8+.65f*r)+.35f*split-.53f)*2.39f);
                    float k=r*(1+lobe+.036f*run*r);
                    float x=k*Mathf.Cos(a)*(geyser?31:72),z=k*Sin(a)*(geyser?27:61);
                    float g=ground(x,z);
                    float basin=geyser?.072f:.56f;
                    float margin=Sat((r-basin)/(1-basin));
                    float h=geyser?g+2.45f*Mathf.Exp(-4*r)+.08f*Sin(r*54+a*3):Mathf.Lerp(level,g+.27f,Sat(margin*3));
                    if(r<=basin)h=level;
                    else h+=.085f*(1-run)+.037f*Sin(151*r+Sin(21*a));
                    h-=Sat((r-.91f)*12)*1.2f;
                    next[i]=new Vector3(x,h,z);
                    if(j==0 || i==0)continue;
                    float edge=r+.129f*(split-.49f)*r-.124f*run*r;
                    int col=Mix(0x064280,0x00bcd3,Mathf.Pow(Sat(r/basin),2));
                    if(r>basin){
                        col=geyser?Mix(0x998978,0xefe1c1,.6f*Weather(x*.7f,z*.8f)+.4f*Weather(x*.22f,z*.23f)):
                            edge<.64f?Mix(0x5ebd7b,0xf2d05c,(edge-.53f)*10):
                            edge<.78f?Mix(0xf6b93f,0xb34516,(edge-.64f)*8):
                            Mix(0xac4b1e,0xded1a7,(edge-.78f)*7);
                    }
                    int style=r<=basin?3:2;
                    if(j==1)b.Tri(prev[i],next[i],next[i-1],col,style);
                    else b.Face(prev[i-1],prev[i],next[i],next[i-1],col,style);
                }
                var tmp=prev;prev=next;next=tmp;
            }
        }
        public static Batch Build(Site s,bool lite,Func<float,float,float> ground,Eruption e){
            var b=new Batch();
            if(s.Kind<2)Relief(b,s.Kind==0,lite,ground);
            else if(s.Kind<4)Thermal(b,s.Kind==3,lite,ground);
            else if(s.Kind==SummitKind)Summit(b,lite,ground);
            else Deposit(b,e,lite,ground);
            return b;
        }
    }
}
