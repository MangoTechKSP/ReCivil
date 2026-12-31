using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using ReCivil;

namespace UnityEngine {
    public class Object {
        public bool dead;
        public static implicit operator bool(Object o)=>!ReferenceEquals(o,null)&&!o.dead;
        public static void Destroy(Object o){o.dead=true;}
        public static void DestroyImmediate(Object o){o.dead=true;}
    }
    public enum TextureFormat {R8}
    public enum TextureWrapMode {Clamp}
    public enum FilterMode {Bilinear}
    public enum HideFlags {HideAndDontSave}
    public static class Application {public static bool isPlaying=true;}
    public static class Time {public static float realtimeSinceStartup;}
    public static class Debug {public static int warnings;public static void LogWarning(string msg){warnings++;Console.WriteLine("Expected fault "+msg);}}
    public struct Vector4 {
        public float x,y,z,w;
        public Vector4(float a,float b,float c,float d){x=a;y=b;z=c;w=d;}
        public static Vector4 zero=>default(Vector4);
        public static Vector4 operator *(Vector4 a,float k)=>new Vector4(a.x*k,a.y*k,a.z*k,a.w*k);
    }
    public class Texture2D:Object {
        public static int uploads,loads,created;
        public static bool fault;
        public string name;
        public int width;
        public TextureWrapMode wrapMode;
        public FilterMode filterMode;
        public HideFlags hideFlags;
        public int centre;
        public Texture2D(int w,int h,TextureFormat f,bool m,bool l){width=w;created++;Shader.Check();}
        public void LoadRawTextureData(byte[] data){Shader.Check();loads++;if(data.Length!=width*width)throw new Exception("bad image span");centre=data[width*width/2+width/2];}
        public void Apply(bool m,bool r){Shader.Check();if(fault)throw new InvalidOperationException("upload");uploads++;}
    }
    public static class Shader {
        static int next=1;
        public static int main,writes;
        static Dictionary<string,int> keys=new Dictionary<string,int>();
        static Dictionary<int,Vector4> vectors=new Dictionary<int,Vector4>();
        public static Texture2D mask;
        internal static void Check(){if(Thread.CurrentThread.ManagedThreadId!=main)throw new Exception("Unity call on worker");}
        public static int PropertyToID(string key){int n;if(!keys.TryGetValue(key,out n))keys[key]=n=next++;return n;}
        public static void SetGlobalVector(int k,Vector4 v){Check();vectors[k]=v;writes++;}
        public static void SetGlobalTexture(int k,Texture2D tex){Check();mask=tex;writes++;}
        public static Vector4 Get(string key){Vector4 v;vectors.TryGetValue(PropertyToID(key),out v);return v;}
        public static bool Bound=>Get("_ReCivilCentre").w==1&&mask;
        public static bool Blank=>!mask && Get("_ReCivilCentre").Equals(Vector4.zero)&&Get("_ReCivilEast").Equals(Vector4.zero)&&Get("_ReCivilNorth").Equals(Vector4.zero);
    }
}
namespace ReCivil {
    public class Grid {
        public const double R=6371000,Rad=Math.PI/180;
        public const int N=16384;
        public int Y=8192;
        public double Cos=1,Lat=0,Lon;
        public double Size=2*Math.PI*R/N;
        public static double TileX(double lon)=>(lon+180)/360*N;
        public static double TileY(double lat)=>(1-Math.Log(Math.Tan(lat*Rad)+1/Math.Cos(lat*Rad))/Math.PI)/2*N;
        public static double Latitude(double y)=>Math.Atan(Math.Sinh(Math.PI*(1-2*y/N)))/Rad;
    }
    public struct Point {public float x,y,z;public Point(float x,float y){this.x=x;this.y=y;z=y;}}
    public struct Face {public Point A,B,C;}
    public class Shell {public List<Face> Debris=new List<Face>();}
    public class Lot {
        public int Stamp=8; public Shell Shell;
        public Point[][] Rings=new[]{new[]{new Point(-31,-29),new Point(31,-29),new Point(31,29),new Point(-31,29)}};
    }
    public sealed class Lots {
        public static int draws;
        public static bool fail;
        public static ManualResetEventSlim gate=new ManualResetEventSlim(true),entered=new ManualResetEventSlim();
        readonly List<Lot> list=new List<Lot>{new Lot()};
        public static int reads;
        public int Count {get{reads++;return list.Count;}}
        public List<Lot>.Enumerator GetEnumerator(){
            Interlocked.Increment(ref draws);entered.Set();
            if(!gate.Wait(10000))throw new TimeoutException("gate");
            if(fail)throw new InvalidOperationException("raster");
            return list.GetEnumerator();
        }
    }
    public class Housing {public Lots All=new Lots();public float Reach=50;}
    public class Area {
        public Grid G=new Grid();public Housing Housing=new Housing();public HashSet<int> Destroyed=new HashSet<int>();
        public int Landmarks;
        public Area(double lon=0){G.Lon=lon;}
    }
}
static class Test {
    static readonly List<Area> centre=new List<Area>{new Area()};
    static int assertions;
    static void Check(bool yes,string name){assertions++;if(!yes)throw new Exception(name);}
    static object Get(MirageLights l,string key)=>typeof(MirageLights).GetField(key,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(l);
    static Task Work(MirageLights l)=>(Task)Get(l,"worker");
    static void Finish(MirageLights l){var w=Work(l);if(w==null)return;Check(SpinWait.SpinUntil(()=>w.IsCompleted,10000),"worker timeout");}
    static void Tick(MirageLights l,List<Area> a=null,bool visible=true,bool blocks=true,double lat=0,double lon=0){
        Time.realtimeSinceStartup+=1;
        l.Tick(a??centre,visible,blocks,lat,lon);
    }
    static void Warm(MirageLights l,List<Area> a=null){
        Tick(l,a);Finish(l);Tick(l,a);Check(Shader.Bound&&Work(l)==null,"warm");
    }
    static void Pause(){Lots.fail=false;Lots.entered.Reset();Lots.gate.Reset();}
    static void Enter(){Check(Lots.entered.Wait(10000),"worker not held");}
    static void Open(){Lots.gate.Set();}
    static void RoundTrip(){
        var a=new List<Area>{new Area(-.22),new Area(.22)};
        using(var l=new MirageLights()){
            Warm(l,a);
            var storage=(LightFootprint.Buffers)Get(l,"reuse");
            long bytes=storage.Pixels.LongLength+2*storage.Distances.LongLength;
            var original=Shader.mask;
            var vectors=new[]{Shader.Get("_ReCivilCentre"),Shader.Get("_ReCivilEast"),Shader.Get("_ReCivilNorth")};
            int uploads=Texture2D.uploads,draws=Lots.draws;
            Check(original.width==4096,"4K mask");
            for(int i=0;i<100;i++){
                l.Suspend();Check(Shader.Blank,"hidden globals");int write=Shader.writes;
                l.Suspend();Tick(l,a,false);Check(Shader.writes==write,"hidden write");
                int reads=Lots.reads;
                Tick(l,a);Check(Shader.Bound&&Shader.mask==original&&Work(l)==null,"warm restore");
                Check(Lots.reads-reads==a.Count,"warm restore scanned districts twice");
                Check(Shader.Get("_ReCivilCentre").Equals(vectors[0])&&Shader.Get("_ReCivilEast").Equals(vectors[1])&&Shader.Get("_ReCivilNorth").Equals(vectors[2]),"vectors");
            }
            Check(Texture2D.uploads==uploads&&Texture2D.loads==uploads&&Lots.draws==draws&&ReferenceEquals(storage,Get(l,"reuse")),"rerasterized");
            Console.WriteLine("PASS 100 unchanged cycles, 0 raster calls and 0 texture uploads. Retained "+bytes+" bytes.");
        }
    }
    static void Invalidation(){
        using(var l=new MirageLights()){
            Warm(l);Check(Shader.mask.centre==255,"real seed");
            l.Suspend();centre[0].Destroyed.Add(8);Tick(l);
            Check(Shader.Blank,"damage exposed stale");Finish(l);Tick(l);
            Check(Shader.Bound&&Shader.mask.centre==0,"damage not rasterized");centre[0].Destroyed.Clear();
            l.Suspend();var other=new List<Area>{new Area()};Tick(l,other);
            Check(Shader.Blank,"identity");Finish(l);Tick(l,other);Check(Shader.Bound&&Shader.mask.centre==255,"replacement");
            l.Suspend();Tick(l,other,true,false);Check(Shader.Blank&&Work(l)==null,"changed ordinary");
            Warm(l);l.Suspend();Tick(l,null,true,true,0,1.3);Check(Shader.Blank&&Work(l)==null,"focus moved");
            Warm(l);l.Suspend();Tick(l,new List<Area>());Check(Shader.Blank&&Get(l,"reuse")==null,"empty clear");
            Warm(l);var tex=Shader.mask;l.Suspend();UnityEngine.Object.Destroy(tex);Tick(l);
            Check(Shader.Blank,"lost texture");Finish(l);Tick(l);Check(Shader.Bound&&Shader.mask!=tex,"lost texture replacement");
            l.Clear();Check(Shader.Blank&&Get(l,"reuse")==null,"hard clear");
        }
        Console.WriteLine("PASS damage, district replacement, visibility settings, travel, empty list, texture loss, hard clear");
    }
    static void EmptyAndSplit(){
        var a=new List<Area>{new Area()};
        using(var l=new MirageLights()){
            for(int i=0;i<40;i++){
                if(i%4==0)l.Suspend();
                Tick(l,a,true,false);
            }
            Check(Shader.Blank && Work(l)==null && Get(l,"reuse")==null,"unlit scene");
            a[0].Landmarks=1;
            Tick(l,a,true,false);
            Check(Work(l)!=null,"new landmark must start immediately");
            Finish(l);Tick(l,a,true,false);Check(Shader.Bound,"new landmark");
            // A remote append passes the focus check but still needs a split snapshot.
            l.Suspend();a.Add(new Area(2));Tick(l,a,true,false);
            Check(Shader.Bound && Work(l)==null,"hidden ordinary district");
            a[1].Landmarks=1;
            l.Suspend();Tick(l,a,true,false);
            Check(Shader.Bound && Work(l)!=null,"new remote district skipped the split update");
            Finish(l);Tick(l,a,true,false);Check(Shader.Bound,"split coverage");
            l.Suspend();Tick(l,a,true,false,0,2);
            Check(Shader.Blank && Work(l)!=null,"remote focus stale");
            Finish(l);Tick(l,a,true,false,0,2);Check(Shader.Bound,"remote focus return");
        }
        Console.WriteLine("PASS empty eligibility, immediate landmark, remote append and split focus");
    }
    static void DamageSet(){
        var a=new List<Area>{new Area()};
        a[0].Destroyed.UnionWith(new[]{8,17});
        using(var l=new MirageLights()){
            Warm(l,a);Check(Shader.mask.centre==0,"damaged lot emitted");
            l.Suspend();a[0].Destroyed.Clear();a[0].Destroyed.UnionWith(new[]{17,8});Tick(l,a);
            Check(Shader.Bound && Work(l)==null,"reordered damage");
            l.Suspend();a[0].Destroyed.Remove(8);a[0].Destroyed.Add(73);Tick(l,a);
            Check(Shader.Blank && Work(l)!=null,"same-count damage replacement");
            Finish(l);Tick(l,a);Check(Shader.Bound && Shader.mask.centre==255,"new damage set");
        }
        Console.WriteLine("PASS equal, reordered and replaced damage sets");
    }
    static void Allocation(){
        var meter=typeof(GC).GetMethod("GetAllocatedBytesForCurrentThread");
        if(meter==null)return;
        var bytes=(Func<long>)Delegate.CreateDelegate(typeof(Func<long>),meter);
        var a=new List<Area>();
        for(int i=0;i<128;i++)a.Add(new Area());
        using(var l=new MirageLights()){
            Tick(l,a,true,false);
            long start=bytes();
            for(int i=0;i<100;i++)Tick(l,a,true,false);
            Check(bytes()==start,"allocated for an empty coverage mask");
            a[0].Destroyed.Add(8);Warm(l,a);
            l.Suspend();Tick(l,a);
            start=bytes();
            for(int i=0;i<100;i++){l.Suspend();Tick(l,a);}
            Check(bytes()==start,"allocated on unchanged damaged coverage");
        }
        Console.WriteLine("PASS empty and warm damaged coverage without managed allocations");
    }

    static void Pending(){
        using(var l=new MirageLights()){
            int u=Texture2D.uploads;
            Pause();Tick(l);Enter();l.Suspend();Open();Finish(l);Check(Shader.Blank,"publish while hidden");
            Tick(l);Check(Shader.Bound&&Texture2D.uploads==u+1,"pending completed while hidden");
            var old=Shader.mask;
            Pause();var other=new List<Area>{new Area(.08)};Tick(l,other);Enter();l.Suspend();
            Tick(l);Check(Shader.Bound&&Shader.mask==old&&Work(l)!=null,"restore valid during stale worker");
            Lots.fail=true;Open();Finish(l);Tick(l);Lots.fail=false;
            Check(Shader.Bound&&Texture2D.uploads==u+1&&Debug.warnings==0,"invalid obsolete result");
            Pause();Tick(l,other);Enter();l.Suspend();
            Tick(l,other);Check(Shader.Blank&&Work(l)!=null,"new work waiting");Open();Finish(l);Tick(l,other);
            Check(Shader.Bound&&Texture2D.uploads==u+2,"new work valid");
            Pause();Tick(l);Enter();l.Suspend();var extra=new List<Area>{centre[0],new Area(.1)};
            Tick(l,extra);Check(Shader.Blank&&Work(l)!=null,"stale partial scene");
            Open();Finish(l);Tick(l,extra);Check(Shader.Blank&&Work(l)!=null,"no stale partial publish");
            Finish(l);Tick(l,extra);Check(Shader.Bound&&Texture2D.uploads==u+3,"fresh full coverage");
            Pause();Tick(l);Enter();l.Clear();Tick(l);Check(Shader.Blank&&Work(l)!=null,"clear in progress");
            Open();Finish(l);Tick(l);Check(Shader.Blank&&Work(l)!=null,"discard cancelled mask");Finish(l);Tick(l);
            Check(Shader.Bound,"recover from clear");
        }
        Console.WriteLine("PASS current/stale, changed or additive scene, cancellation, failure of stale job, one worker at a time");
    }
    static void Errors(){
        var l=new MirageLights();Pause();Tick(l);Enter();l.Suspend();Lots.fail=true;Open();Finish(l);Tick(l);
        Check(Shader.Blank&&Debug.warnings==1&&Work(l)==null,"live worker fault");Lots.fail=false;
        Tick(l);l.Suspend();l.Dispose();Check(Shader.Blank&&Work(l)==null,"failure terminal");
        l=new MirageLights();Tick(l);Finish(l);Texture2D.fault=true;Tick(l);Texture2D.fault=false;
        Check(Shader.Blank&&Debug.warnings==2&&!((Texture2D)Get(l,"texture")),"upload fault");
        l=new MirageLights();Warm(l);var retained=Shader.mask;Pause();Tick(l,new List<Area>{new Area(.01)});Enter();
        var late=Work(l);l.Suspend();l.Dispose();Check(retained.dead&&Shader.Blank&&Work(l)==null,"dispose retained");
        int writes=Shader.writes;Lots.fail=true;Open();Check(SpinWait.SpinUntil(()=>late.IsCompleted,10000),"late worker timeout");
        Tick(l);l.Dispose();l.Suspend();Check(Shader.writes==writes&&Shader.Blank&&late.IsFaulted,"late completion touched shaders");
        Lots.fail=false;
        Console.WriteLine("PASS worker error, upload error, late fault after disposal, double disposal");
    }
    static void Main(){
        Shader.main=Thread.CurrentThread.ManagedThreadId;
        RoundTrip();
        Invalidation();EmptyAndSplit();DamageSet();Allocation();Pending();Errors();
        Console.WriteLine("PASS "+assertions+" checks");
    }
}
