// Run MeadowChecks.ps1 to insert the production cache and Meadow method.
#if MEADOW_OFFLINE
using System;
using System.Collections.Generic;

namespace ReCivil.MapTests {
    public sealed class MeadowChecks {
        static class District { public const int Block=1,Water=16,Verge=128; }
        static class Foliage { public const int LightGrass=50; }
        static class Mathf {
            public static int FloorToInt(float x)=>(int)Math.Floor(x);
            public static int CeilToInt(float x)=>(int)Math.Ceiling(x);
            public static float Min(float x,float y)=>Math.Min(x,y);
            public static float Max(float x,float y)=>Math.Max(x,y);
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
            public static Vector3 up=>new Vector3{y=1};
            public static Vector3 one=>new Vector3{x=1,y=1,z=1};
            public static Vector3 operator *(Vector3 a,float s)=>new Vector3{x=a.x*s,y=a.y*s,z=a.z*s};
        }
        static class Quaternion { public static float AngleAxis(float yaw,Vector3 axis)=>yaw; }
        struct Matrix4x4 {
            public float m00,m02,m20,m22,m10,m12;
            public Vector3 position;
            public static int Builds;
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
            public int X,Y;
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
        int Grass,model;
        Matrix4x4 result;
        float breeze;
        void PlantBatch(int id,Matrix4x4 m,float value){model=id;result=m;breeze=value;}
        /* MEADOW_METHODS */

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
        void Test(){
            TestWind();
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
            Compare(a,x:11,fill:true);Compare(a,fill:true);
            Compare(a,scale:0,visible:false);
        }
        // Check every candidate in the old windows, including the two jitter
        // extremes and negative coordinates where C# casts truncate to zero.
        static void CheckWindow(Vector3 cam,float half,float tuft,int reach){
            int u=(int)(cam.x/3),v=(int)(cam.z/3);
            /* GRASS_WINDOW */
            /* INFILL_WINDOW */
            for(int x=u-reach;x<=u+reach;x++)for(int z=v-reach;z<=v+reach;z++){
                for(int k=0;k<4;k++){
                    float a=(k&1)==0?0:255,b=(k&2)==0?0:255;
                    float px=x*3+a*.009f,pz=z*3+b*.009f;
                    float dx=cam.x-px,dz=cam.z-pz;
                    if(px>=-half && pz>=-half && px<=half && pz<=half && dx*dx+dz*dz<=tuft*tuft &&
                        (x<x0 || x>x1 || z<z0 || z>z1))throw new Exception("Lost grass at tile or range boundary");
                    if(Math.Abs(x-u)>5 || Math.Abs(z-v)>5)continue;
                    dx=cam.x-(x*3+2.6475f+(a-127.5f)*.0016f);
                    dz=cam.z-(z*3+2.6475f+(b-127.5f)*.0016f);
                    if(dx*dx+dz*dz<100 && (x<west || x>east || z<south || z>north))
                        throw new Exception("Lost near grass at range boundary");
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
