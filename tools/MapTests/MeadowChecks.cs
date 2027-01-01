// Run MeadowChecks.ps1 to insert the production cache and Meadow method.
#if MEADOW_OFFLINE
using System;
using System.Collections.Generic;

namespace ReCivil.MapTests {
    public sealed class MeadowChecks {
        static class District { public const int Block=1,Meadow=2,Forest=4,Urban=8,Water=16,Verge=128; }
        static class Wilderness { public static bool Arid(int climate)=>climate==4; }
        static class Foliage { public const int LightGrass=50; }
        static class Mathf {
            public static int FloorToInt(float x)=>(int)Math.Floor(x);
            public static int CeilToInt(float x)=>(int)Math.Ceiling(x);
            public static float Min(float x,float y)=>Math.Min(x,y);
            public static float Max(float x,float y)=>Math.Max(x,y);
            public static float Abs(float x)=>Math.Abs(x);
            public static float Clamp01(float x)=>Max(0,Min(1,x));
            public static float Sqrt(float x)=>(float)Math.Sqrt(x);
            public static float Sin(float x)=>(float)Math.Sin(x);
            public static float Cos(float x)=>(float)Math.Cos(x);
            public static float Lerp(float a,float b,float t)=>a+(b-a)*t;
        }
        struct Vector2 {
            public float x,y;
            public Vector2(float x,float y){this.x=x;this.y=y;}
            public static Vector2 right=>new Vector2(1,0);
            public static Vector2 up=>new Vector2(0,1);
            public static Vector2 operator +(Vector2 a,Vector2 b)=>new Vector2(a.x+b.x,a.y+b.y);
            public static Vector2 operator -(Vector2 a,Vector2 b)=>new Vector2(a.x-b.x,a.y-b.y);
            public static Vector2 operator *(Vector2 a,float s)=>new Vector2(a.x*s,a.y*s);
        }
        struct Vector3 {
            public float x,y,z;
            public float sqrMagnitude=>x*x+y*y+z*z;
            public Vector3 normalized=>this*(1/Mathf.Sqrt(sqrMagnitude));
            public static Vector3 up=>new Vector3{y=1};
            public static Vector3 one=>new Vector3{x=1,y=1,z=1};
            public static Vector3 operator *(Vector3 a,float s)=>new Vector3{x=a.x*s,y=a.y*s,z=a.z*s};
            public static Vector3 operator +(Vector3 a,Vector3 b)=>new Vector3{x=a.x+b.x,y=a.y+b.y,z=a.z+b.z};
            public static Vector3 operator -(Vector3 a,Vector3 b)=>new Vector3{x=a.x-b.x,y=a.y-b.y,z=a.z-b.z};
        }
        static class Quaternion { public static float AngleAxis(float yaw,Vector3 axis)=>yaw; }
        struct Matrix4x4 {
            public float m00,m02,m20,m22,m10,m12;
            public Vector3 position;
            public static int Builds;
            public Vector3 MultiplyPoint3x4(Vector3 p)=>p+position;
            public static Matrix4x4 TRS(Vector3 p,float yaw,Vector3 scale){
                Builds++;
                float s=(float)Math.Sin(yaw*Math.PI/180)*scale.x,c=(float)Math.Cos(yaw*Math.PI/180)*scale.x;
                return new Matrix4x4{position=p,m00=c,m02=s,m20=-s,m22=c};
            }
            public static Matrix4x4 operator *(Matrix4x4 world,Matrix4x4 local){
                local.position.x+=world.position.x;return local;
            }
        }
        sealed class Grid {
            public const int Steps=48;
            public int X,Y,Climate;
            public List<Clearance> Clearances;
            public struct Clearance {
                public float Edge;
                public bool Contains(Vector2 p,float radius)=>p.x+radius>=Edge;
            }
            public float Size=1024;
            public readonly float[] Heights=new float[(Steps+1)*(Steps+1)];
            public int Reads;
            public Grid(int x,int y,float h){X=x;Y=y;Array.Fill(Heights,h);}
            public float H(Vector2 p){
                Reads++;
                float x=(p.x/Size+.5f)*Steps,z=(p.y/Size+.5f)*Steps;
                int a=(int)x,b=(int)z,i=b*(Steps+1)+a,j=i+Steps+1;
                return Mathf.Lerp(Mathf.Lerp(Heights[i],Heights[i+1],x-a),
                                  Mathf.Lerp(Heights[j],Heights[j+1],x-a),z-b);
            }
        }
        // Run the actual model branch with the same vertex and UV order used
        // by Batch.Face. A triangle's interior cannot exceed its corner bounds.
        sealed class Batch {
            public static Vector3 P(Vector2 p,float h)=>new Vector3{x=p.x,y=h,z=p.y};
            public readonly List<Vector3> V=new List<Vector3>(),Normals=new List<Vector3>();
            readonly List<Vector2> uv=new List<Vector2>();
            public Vector2 FacadeUV(int i)=>uv[i];
            public void SetFacadeUV(int i,float x,float y)=>uv[i]=new Vector2(x,y);
            public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int style,float w,float h,float v,float u){
                Check(style==32,"Grass material");
                V.Add(a);V.Add(b);V.Add(c);V.Add(d);
                for(int i=0;i<4;i++)Normals.Add(default);
                uv.Add(new Vector2(u,v));uv.Add(new Vector2(u+w,v));
                uv.Add(new Vector2(u+w,v+h));uv.Add(new Vector2(u,v+h));
            }
        }
        static Batch Mesh(int id){
            var m=new Batch();
            const int LightGrass=Foliage.LightGrass;
            const float yaw=0;
            Vector3 World(Vector3 p)=>p;
            Vector3 Polar(float r,float y,float a)=>new Vector3{x=r*Mathf.Cos(a),y=y,z=r*Mathf.Sin(a)};
            Vector3 Rotate(Vector3 p,float a)=>new Vector3{x=p.x*Mathf.Cos(a)-p.z*Mathf.Sin(a),
                y=p.y,z=p.x*Mathf.Sin(a)+p.z*Mathf.Cos(a)};
            /* FAN_MESH */
            return m;
        }
        static void CheckMesh(){
            var full=Mesh(3);
            foreach(var m in new[]{full,Mesh(Foliage.LightGrass)}){
                int species=0;
                bool lite=m!=full;
                Check(m.V.Count==(lite?40:80),"Grass mesh budget");
                for(int i=0;i<m.V.Count;i++){
                    var p=m.V[i];var uv=m.FacadeUV(i);
                    int cell=(int)(2*uv.x)+2*(int)(2*uv.y);
                    species|=1<<cell;
                    Check(uv.x>0 && uv.x<1 && uv.y>0 && uv.y<1,"Atlas bounds");
                    Check(m.Normals[i].y>.6f,"Fan normal");
                    if(i%4<2)Check(p.y*1.4f<.04f,"Exposed grass root");
                    else Check(p.y>.22f,"Meadow fan collapsed");
                    if(i%4==0){
                        float base2=(m.V[i+1]-p).sqrMagnitude;
                        float top2=(m.V[i+3]-m.V[i+2]).sqrMagnitude;
                        Check(base2<.76f*.76f && base2<1.4f*top2,"Overwide blade roots");
                    }
                    Check(p.sqrMagnitude<1.84f*1.84f,"Mesh clearance");
                    // Packed unit wind can overshoot by at most sqrt(2)/126.
                    Check(Mathf.Sqrt(p.x*p.x+p.z*p.z)+.059f*1.012f<1.90f,"Grass outside clearance");
                    int j=lite?i/4*8+i%4:i;
                    Check(full.V[j].Equals(p) && full.FacadeUV(j).Equals(uv),"Root changed with detail");
                }
                Check(species==15,"Missing blade variety");
            }
            Console.WriteLine("PASS full and light grass geometry, wind clearance, buried roots and four atlas quadrants");
        }
        int Grass,model,lightCount;
        Matrix4x4 result;
        float breeze;
        void PlantBatch(int id,Matrix4x4 m,float value){
            model=id;result=m;breeze=value;
            if(id==Foliage.LightGrass)lightCount++;
        }
        /* MEADOW_METHODS */
        /* MIX_METHOD */

        static void Check(bool ok,string reason){if(!ok)throw new Exception(reason);}
        readonly byte[] flags=new byte[1024*1024];
        void Compare(Grid g,int x=0,float scale=1,float shift=0,bool lite=false,bool fill=false,bool visible=true,bool hit=false,bool fit=false){
            long source=0;
            var p=new Vector2(3*x,0);
            var world=new Matrix4x4{position=new Vector3{x=shift}};
            float yaw=37+g.X%89;
            void Draw(ref GrassCell slot){
                Grass=model=0;result=default;
                var pt=new Vector3{x=p.x,y=slot.Height-.055f,z=p.y};
                Meadow(ref slot,g,flags,512+3*x,512,p,pt,slot.Height,yaw,scale,world,lite,fit);
            }
            // An uncached control always samples the current surface and builds
            // its own local matrix. It shares only the production fit and guard.
            var cold=new GrassCell{Height=g.H(p)};
            Draw(ref cold);
            var expected=result;int count=Grass,id=model;float gust=breeze;
            Check(count==(visible?1:0),"Unexpected control visibility");
            int reads=g.Reads,builds=Matrix4x4.Builds;
            ref var slot=ref Sample(g,ref source,x,0,p,fill);
            Draw(ref slot);
            Check(slot.Height==cold.Height && Grass==count && model==id && result.Equals(expected),"Stale meadow placement");
            if(count!=0)Check(gust==breeze,"Cached wind changed");
            if(hit)Check(reads==g.Reads && builds==Matrix4x4.Builds,"Repeated height or matrix work");
        }
        // Garden grass shares the meadow mesh. Validate the actual queue all
        // the way to a full batch, followed by its shorter final draw.
        sealed class GardenBatch {
            const int Limit=1023,Models=Foliage.LightGrass+1;
            readonly Matrix4x4[][] draws=new Matrix4x4[Models][];
            readonly int[] counts=new int[Models];
            readonly List<float>[] tones=new List<float>[Models];
            readonly float[] expected=new float[Limit];
            int submitted,flushes;
            /* PUT_METHOD */
            /* QUEUE_METHOD */
            /* PLANTBATCH_METHOD */
            void Flush(int id){
                int n=counts[id];
                Check(n>0 && n<=Limit,"Unexpected batch size");
                if(id==3 || id==Foliage.LightGrass){
                    Check(tones[id]?.Count==n,"Garden grass missing wind data");
                    for(int i=0;i<n;i++)Check(tones[id][i]==expected[i],"Garden wind order");
                    tones[id].Clear();
                }else Check(tones[id]==null,"Wind on a garden flower");
                submitted+=n;flushes++;counts[id]=0;
            }
            public void Test(int kind){
                draws[kind]=new Matrix4x4[Limit];
                var g=new Grid(9,20,100){Size=1536};
                var world=new Matrix4x4{position=new Vector3{x=8192}};
                // The first garden fan fills a draw started by ordinary meadow.
                bool grass=kind==3 || kind==Foliage.LightGrass;
                if(grass)for(int i=0;i<Limit-1;i++)PlantBatch(kind,default,expected[i]=7000+i);
                foreach(float scale in new[]{.79f,.0001f,.87f,0f}){
                    for(int i=0;i<18;i++){
                        var point=new Vector3{x=i+12,y=100,z=33-i};
                        var item=(Model:kind,Yaw:39f*i+74);
                        if(grass && scale>0)expected[counts[kind]]=Gust(new Vector2(point.x,point.z),g.Size,
                            Matrix4x4.TRS(point,item.Yaw,Vector3.one*scale),scale);
                        /* GARDEN_SUBMISSION */
                    }
                }
                Flush(kind);
                Check(submitted==(grass?Limit-1+54:72) && flushes==(grass?2:1),"Garden batch count");
            }
        }
        static void TestWind(){
            foreach(float scale in new[]{.0001f,.4f,1f,1.4f}){
                for(int yaw=0;yaw<360;yaw++){
                    var local=Matrix4x4.TRS(default,yaw,Vector3.one*scale);
                    float Wind(float x,float z)=>Gust(new Vector2(x,z),2048,local,scale);
                    int bits=(int)Wind(0,0);
                    float dx=(((bits>>8)&127)-63)/63f,dz=((bits>>15)-63)/63f;
                    Check(Math.Abs((dx*local.m00+dz*local.m02)/scale-.9486833f)<.012f &&
                          Math.Abs((dx*local.m20+dz*local.m22)/scale-.3162278f)<.012f,
                          "Wind rotated with a patch");
                    Check(Wind(-1024,75)==Wind(1024,75) && Wind(35,-1024)==Wind(35,1024),
                          "Wind jumped at a boundary");
                    Check(Wind(64,0)==bits+64 && Wind(0,64)==bits+192,"Wind phase");
                }
            }
        }
        // The test view includes the entire disk. This is the worst case for
        // the cache and gives a density measurement independent of lens angle.
        sealed class Parcel {
            public HashSet<Vector2> CutRoots;
            public HashSet<Vector3> Cleared;
            public Vector2 Root;
            public byte[] Flags;
            public object Burns;
            public float CharAt(Vector2 p,float now)=>1;
            public bool Hidden,Outside;
            public bool Excludes(Vector3 k,Vector3 p,float radius)=>true;
            public bool Hides(Vector3 p){Root=new Vector2(p.x,p.z);return Hidden;}
            public bool Contains(Vector3 p,float radius)=>!Outside;
        }
        int Plot(Grid g,Parcel a,float eye=1.4f,float precision=1,bool lite=false,bool nearKsc=false){
            Grass=lightCount=0;
            var cam=new Vector3{y=100+eye};
            var site=a;var exclusions=a;var view=a;
            Vector3 ksc=default;
            Matrix4x4 world=default;
            float now=0,half=g.Size*.5f;
            int dx0=0,dz0=0;
            long source=0;
            bool fitGrass=false;
            /* INFILL */
            return Grass;
        }
        void TestInfill(){
            var g=new Grid(37,52,100){Size=1536};
            var a=new Parcel{Flags=flags};
            Array.Fill(flags,(byte)District.Meadow);
            int count=Plot(g,a),light=lightCount;
            Check(count>800 && count<1024 && light>count*.72f && light<count,"Full meadow infill budget");
            int reads=g.Reads,builds=Matrix4x4.Builds;
            Check(Plot(g,a)==count && reads==g.Reads && builds==Matrix4x4.Builds,"Infill cache reuse");
            a.CutRoots=new HashSet<Vector2>{a.Root};
            Check(Plot(g,a)==count-1 && g.Reads==reads,"Impact on cached root");
            a.CutRoots=null;
            Check(Plot(g,a)==count && g.Reads==reads,"Repair on cached root");
            a.Cleared=new HashSet<Vector3>{Batch.P(a.Root,100-.055f)};
            Check(Plot(g,a)==count-1 && g.Reads==reads,"Blast clearing on cached ground");
            a.Cleared=null;
            Check(Plot(g,a)==count && g.Reads==reads,"Repair on cached ground");
            int high=Plot(g,a,eye:24),medium=Plot(g,a,precision:.8f),low=Plot(g,a,precision:.46f);
            Check(high>count*.55f && high<count && Plot(g,a,eye:55)==0,"Aerial infill range");
            Check(count>medium && medium>low && low>80 && Plot(g,a,precision:0)==0,"Detail progression");
            int liteCount=Plot(g,a,lite:true);
            Check(liteCount>150 && liteCount<count*.35f && liteCount==lightCount,"Light meadow budget");
            Check(Plot(g,a,nearKsc:true)==0,"Site exclusion");
            a.Hidden=true;Check(Plot(g,a)==0,"Geology exclusion");a.Hidden=false;
            a.Outside=true;Check(Plot(g,a)==0,"View exclusion");a.Outside=false;
            a.Burns=a;Check(Plot(g,a)==0,"Burn exclusion");a.Burns=null;
            foreach(int climate in new[]{4,29}){
                g.Climate=climate;Check(Plot(g,a)==0,"Climate exclusion");
            }
            g.Climate=0;
            foreach(int mask in new[]{0,District.Block,District.Water,District.Verge,District.Forest,District.Urban}){
                Array.Fill(flags,(byte)(mask==0?0:mask|District.Meadow));
                Check(Plot(g,a)==0,"Infill in protected district "+mask);
            }
            Array.Fill(flags,(byte)District.Meadow);
            foreach(float height in new[]{0f,1851f}){
                Array.Fill(g.Heights,height);
                Check(Plot(g,a,eye:height-100)==0,"Elevation exclusion");
            }
            Array.Clear(flags,0,flags.Length);
            Console.WriteLine($"PASS infill disk at full {count}, 80% {medium}, 46% {low}, light {liteCount}, 24 m overhead {high}, protected areas empty");
        }
        void Test(){
            TestWind();
            TestInfill();
            foreach(int id in new[]{3,Foliage.LightGrass,21})new GardenBatch().Test(id);
            Console.WriteLine("PASS garden and meadow wind across full and partial batches, flower control");
            var a=new Grid(11,20,120);
            Compare(a);
            for(int frame=0;frame<64;frame++)Compare(a,shift:frame*128,hit:true);
            Compare(a,scale:.995f);
            Compare(a,scale:.995f,lite:true,hit:true);
            Compare(a,fill:true,lite:true);
            Compare(a,fill:true,lite:true,hit:true);
            Compare(a);
            int edge=512*1024+514;
            foreach(byte flag in new byte[]{District.Block,District.Water,District.Verge}){
                flags[edge]=flag;Compare(a,visible:false);
                flags[edge]=0;Compare(a,hit:true);
            }
            // On a 1.5 m mask, a growing fan crosses its first pixel at 0.789x.
            // Only the outer ring may be fitted. The inner square stays protected.
            var field=new Grid(33,22,90){Size=1536};
            foreach(byte mask in new byte[]{District.Block,District.Water,District.Verge}){
                flags[edge]=mask;
                Compare(field,scale:.78f,fit:true);
                Compare(field,scale:.80f,fit:true);
                float radius=1.90f*(float)Math.Sqrt(result.m00*result.m00+result.m20*result.m20);
                Check(radius>1.49f && radius<=1.5f,"Fitted fan must stay in its first clear pixel");
                Compare(field,scale:1.1f,fit:true,hit:true);
                Compare(field,scale:1.1f,fit:false,visible:false);
                flags[edge-1]=mask;
                Compare(field,scale:1.1f,fit:true,visible:false);
                flags[edge-1]=flags[edge]=0;
                Compare(field,scale:1.1f,fit:true);
                Check(result.m00*result.m00+result.m20*result.m20>1.2f,"Cleared ring must allow full growth");
            }
            // Map gap. A neighbouring elevation changes while the root height
            // is identical, then the world origin moves on the first live frame.
            a.Heights[24*49+25]+=.125f;
            Compare(a,shift:8192);Compare(a,shift:-2048,hit:true);
            a.Heights[24*49+24]+=.0001f;Compare(a);
            Compare(new Grid(11,20,70));
            Compare(new Grid(13,20,70)); // same parity, different tile and yaw
            Compare(a);Compare(a,x:39);Compare(a);Compare(a,x:-39);Compare(a);
            Compare(a,x:Rows,fill:true);Compare(a,fill:true);
            Compare(a,scale:0,visible:false);
            a.Clearances=new List<Grid.Clearance>{new Grid.Clearance{Edge=1.89f}};
            Compare(a,visible:false);
            a.Clearances.Clear();
            Compare(a,hit:true);
            // Check the whole local plane, including both directions of the
            // shear on a sloped cell seam. Very steep surfaces stay bare.
            var hill=new Grid(93,37,100){Size=1536};
            for(int i=0;i<hill.Heights.Length;i++)
                hill.Heights[i]+=32*((i%49-24)*.42f+(i/49-24)*.35f);
            Compare(hill);
            Check(Math.Abs(result.m10-result.m00*.42f-result.m20*.35f)<.0001f &&
                  Math.Abs(result.m12-result.m02*.42f-result.m22*.35f)<.0001f &&
                  Math.Abs(result.position.y-99.945f)<.0001f,"Grass roots detached on a grade");
            for(int i=0;i<hill.Heights.Length;i++)hill.Heights[i]+=32*(i%49-24);
            Compare(hill,visible:false);
        }
        // Check every candidate in the old windows, including the two jitter
        // extremes and negative coordinates where C# casts truncate to zero.
        static void CheckWindow(Vector3 cam,float half,float tuft,int reach){
            int u=(int)(cam.x/3),v=(int)(cam.z/3);
            /* GRASS_WINDOW */
            for(int x=u-reach;x<=u+reach;x++)for(int z=v-reach;z<=v+reach;z++){
                for(int k=0;k<4;k++){
                    float a=(k&1)==0?0:255,b=(k&2)==0?0:255;
                    float px=x*3+a*.009f,pz=z*3+b*.009f;
                    float dx=cam.x-px,dz=cam.z-pz;
                    if(px>=-half && pz>=-half && px<=half && pz<=half && dx*dx+dz*dz<=tuft*tuft &&
                        (x<x0 || x>x1 || z<z0 || z>z1))throw new Exception("Lost grass at tile or range boundary");
                }
            }
            bool lite=reach==12;
            float precision=tuft/(lite?32:55);
            /* INFILL_RADIUS */
            /* INFILL_WINDOW */
            Check(north-south<Rows && east-west<Rows,"Infill cache collision");
            for(int x=west-2;x<=east+2;x++)for(int z=south-2;z<=north+2;z++){
                if(x>=west && x<=east && z>=south && z<=north)continue;
                for(int k=0;k<4;k++){
                    uint n=((k&1)==0?0u:255u)|((k&2)==0?0u:65280u);
                    /* INFILL_POINT */
                    float dx=cam.x-p.x,dz=cam.z-p.y;
                    if(Math.Abs(p.x)<=half && Math.Abs(p.y)<=half && dx*dx+dz*dz<infill*infill)
                        throw new Exception("Lost near grass at tile or range boundary");
                }
            }
        }
        /* CANOPY_TRIM */
        static void CheckCanopy(){
            for(int step=0;step<=20;step++){
                float distance=1000-step;
                int cluster=CanopyTrim(distance*distance,1000,100,20);
                int tile=CanopyTrim(100,1000,step,20),visible=0;
                if(tile!=cluster)throw new Exception("Canopy edge mismatch");
                for(int i=0;i<128;i++){
                    float range=1200+i/16f;
                    if(TrimTree(tile,range,true))throw new Exception("Placed stem thinned");
                    if(!TrimTree(tile,range,false))visible++;
                }
                if(visible!=step*128/20)throw new Exception("Canopy transition");
            }
            Console.WriteLine("PASS canopy cluster and tile edges, placed stems and 128 stable ranks");
        }
        public static void Run(){
            CheckMesh();
            CheckCanopy();
            foreach(float half in new[]{133.2f,765.5f,1223f})
            foreach(float offset in new[]{-56.9f,-10f,-3f,-.001f,0,.001f,2.99f,9.99f,55.01f})
            foreach(float side in new[]{-1f,0,1f})
            foreach(float cross in new[]{-1f,0,1f})
            foreach(float detail in new[]{.25f,.46f,.8f,1f}){
                var cam=new Vector3{x=side*half+offset,z=cross*half-offset};
                CheckWindow(cam,half,55*detail,19);
                CheckWindow(cam,half,32*detail,12);
            }
            Console.WriteLine("PASS meadow candidate windows at 1,944 camera and detail combinations");
            new MeadowChecks().Test();
            Console.WriteLine("PASS meadow local reuse, live masks, terrain changes, rebase, tile replacement and slot collisions");
        }
    }
}
#endif
