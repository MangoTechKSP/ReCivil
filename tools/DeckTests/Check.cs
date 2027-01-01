using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using HarmonyLib;
using static ReCivil.KscDeckMath;

namespace ReCivil
{
    static class Trial
    {
        const double R=6371010;
        static int checks;
        static void Verify(bool ok,string name){
            checks++;
            if(!ok)throw new Exception(name);
        }
        static Deck Measure(float a,bool pad,bool hole=false){
            var u=new Vector2((float)Math.Cos(a),(float)Math.Sin(a));
            var v=new Vector2(-u.y,u.x);
            bool ProbeFlat(Vector2 p,out double h){
                h=pad?-7:-2.3;
                double x=Vector2.Dot(u,p),y=Vector2.Dot(v,p);
                if(pad)return x>=-36 && x<=40 && y>=-26 && y<=30 && !(Math.Abs(y)<4 && Math.Abs(x)<22);
                return x>=-52 && x<=2448 && Math.Abs(y)<=35 && (!hole || x<420 || x>505);
            }
            var start=pad?new Vector2(494,300):new Vector2(-1100,52);
            return pad?Pad(ProbeFlat,start,u,R+17):Runway(ProbeFlat,start,v,R+12.3);
        }
        struct Span<T> {
            public T[] Items;
            public ref T this[int i]=>ref Items[i];
        }
        struct Mock {
            public int VertexCount=>vertHeight.Items.Length;
            public Span<Vector3d> directionFromCenter {get;set;}
            public Span<double> vertHeight {get;set;}
        }
        sealed class Queue {
            [MethodImpl(MethodImplOptions.NoInlining)]
            public void Build(in Mock m){Calls++;}
            public int Calls;
        }
        static string[] inputs;
        static void Main(string[] args){
            inputs=args;
            AppDomain.CurrentDomain.AssemblyResolve+=(sender,e)=>{
                string dll=new AssemblyName(e.Name).Name+".dll";
                for(int i=0;i<2;i++){
                    var path=System.IO.Path.Combine(args[i],dll);
                    if(System.IO.File.Exists(path))return Assembly.LoadFrom(path);
                }
                return null;
            };
            try{Run();}catch(Exception ex){
                while(ex!=null){
                    Console.Error.WriteLine(ex.GetType().FullName);
                    try{Console.Error.WriteLine(ex.Message);}catch{}
                    ex=ex.InnerException;
                }
                Environment.Exit(1);
            }
        }
        static void CheckLift(){
            foreach(float scale in new[]{.5f,1f,2f}){
                float datum=24.8f;
                foreach(float top in new[]{0f,12.58f,-.05f}){
                    var source=new[]{
                        new Vector3(-35,top,-1262),new Vector3(35,top-.49f,1262),
                        new Vector3(-65,top-5/scale,1200),new Vector3(82,top-15/scale,1250),
                        new Vector3(95,top-25/scale,1372),new Vector3(-95,top-25/scale,-1372)
                    };
                    var bounds=new Bounds(new Vector3(0,top-12.5f/scale,0),new Vector3(190,25/scale,2744));
                    var vertices=(Vector3[])source.Clone();
                    Verify(ExtendBase(vertices,bounds,scale),"foundation not extended");
                    float delta=Raised(datum,scale)-datum;
                    Verify(Math.Abs(delta*scale-3)<.00001,"wrong local lift");
                    for(int i=0;i<vertices.Length;i++){
                        var v=vertices[i];
                        Verify(v.x==source[i].x && v.z==source[i].z,"footprint changed");
                        float rise=(v.y-source[i].y+delta)*scale;
                        if(i<3)Verify(Math.Abs(rise-3)<.00001,"distorted pavement or shoulder");
                        if(i==3)Verify(rise>0 && rise<3,"discontinuous foundation");
                        if(i>=4)Verify(Math.Abs(rise)<.00001,"foundation lost its original base");
                    }
                    Verify(Crown(vertices,top,out var crown) && crown.size.x==70 && crown.size.z==2524 &&
                        Math.Abs(crown.min.y-top+.49f)<.00001,"irregular upper crown includes embankment");
                    Verify(!Crown(new[]{vertices[0],vertices[4]},top,out _),"unsupported section");
                    var repeated=(Vector3[])source.Clone();
                    Verify(ExtendBase(repeated,bounds,scale) && repeated[4].y==vertices[4].y,"stacked extension");
                    Verify(!ExtendBase(repeated,new Bounds(Vector3.zero,new Vector3(190,.15f,2744)),scale),
                        "flat markings modified");
                    Verify(!ExtendBase(repeated,new Bounds(Vector3.zero,new Vector3(1,25/scale,1)),scale),
                        "light fixture modified");
                }
            }
            var raised=Measure(0,false);
            raised.Plane+=Lift;
            Verify(Math.Abs(raised.Limit(0,52,1,R+18)-(R+12.28))<.00001,
                "residual terrain intrusion above raised runway");
            Verify(raised.Limit(0,52,1,R+11.5)==R+11.5,"terrain already clear after lift");
            var host=typeof(PSystemSetup.SpaceCenterFacility.SpawnPoint)
                .GetField("host",BindingFlags.Instance|BindingFlags.NonPublic);
            Verify(host?.FieldType==typeof(PSystemSetup.SpaceCenterFacility),"KSP spawn host");
            Console.WriteLine("PASS raised KSC surfaces, dirt profile, shoulders, grounded base and launch API");
        }
        static void Run(){
            CheckLift();
            foreach(float a in new[]{0f,.51f,1.240f,2.875f,-1.587f}){
                var r=Measure(a,false);var p=Measure(a,true);
                Verify(r.Valid && Math.Abs(2*r.HalfLength-2500)<.14 && Math.Abs(2*r.HalfWidth-70)<.04,"strip dimensions");
                Verify(p.Valid && Math.Abs(2*p.HalfLength-76)<.02 && Math.Abs(2*p.HalfWidth-56)<.02,"open flame trench");
                Verify(!Measure(a,false,true).Valid,"disconnected runway");
                Verify(!Runway((Vector2 q,out double y)=>{y=-1;return true;},default,new Vector2(1,0),R).Valid,"wrong ground layer");
                Verify(!Pad((Vector2 q,out double y)=>{y=-2;return q.x>0;},default,new Vector2(1,0),R).Valid,"incomplete pad");
            }
            var runway=Measure(0,false);var pad=Measure(0,true);
            var up=new Vector3d(1,0,0);var e=new Vector3d(0,0,1);var n=new Vector3d(0,1,0);
            var s=new Survey(runway,pad,up,e,n,R);
            Verify(s.Footprints(up,out var strip,out var slab),"fresh footprints");
            Verify(Math.Abs(strip.HalfLength-1250)<.12 && Math.Abs(slab.HalfWidth-28)<.02,"full width");
            Verify(!s.Footprints((up*R+12*e).normalized,out _,out _),"stale coordinates");
            Verify(s.Footprints((up*R-3*e+2*n).normalized,out var shifted,out _) &&
              Math.Abs(shifted.Centre.x-strip.Centre.x-3)<.01 &&
              Math.Abs(shifted.Centre.y-strip.Centre.y+2)<.01,"coordinates relative to supplied centre");
            Verify(!new Survey(default,pad,up,e,n,R).Footprints(up,out _,out _),"incomplete pair");
            Vector3d Dir(double x,double y)=>(up*(R+10)+x*e+y*n).normalized;
            Verify(Math.Abs(s.Limit(Dir(0,52),R+11.5)*Dot(Dir(0,52),up)-(R+9.28))<.001,"deck limit");
            Verify(Math.Abs(s.Limit(Dir(496,302),R+11.5)*Dot(Dir(496,302),up)-(R+9.28))<.001,"separate pad");
            Verify(s.Limit(Dir(0,88),R+11.5)==R+11.5,"outside edge");
            Verify(s.Limit(Dir(0,52),R+8)==R+8,"never raise terrain");
            Verify(s.Limit(Dir(0,52),R+40)==R+40,"large mismatch");
            Verify(s.Limit(Dir(0,52),double.NaN).Equals(double.NaN),"NaN");
            Verify(s.Limit(-up,R+10)==R+10,"antipode");
            Verify(s.Limit(Dir(0,52),R+15.8)==R+15.8,"reject deep excavation");
            Verify(s.Limit(Dir(0,52),R+9.05)==R+9.05,"adequate clearance");
            Verify(s.Limit(Dir(0,-800),R+10)==R+10,"same level unrelated terrain");
            Verify(s.Limit(Dir(1360,52),R+10)==R+10,"past threshold");
            Verify(s.Limit(Dir(0,86.1),R+11)>R+9.28 && s.Limit(Dir(0,86.1),R+11)<R+11,"edge fade");
            Verify(KscDeckGuard.Near(up*R,13,s) && !KscDeckGuard.Near(-up*R,13,s),"batch culling");
            var cross=new System.Random(427);
            for(int j=0;j<15000;j++){
                double x=cross.NextDouble()*5500-2750,y=cross.NextDouble()*5500-2750;
                double h=R+cross.NextDouble()*20;
                var dir=Dir(x,y);
                double q=s.Limit(dir,h);
                Verify(q<=h && h-q<6,"lower only and within cap");
                if(Math.Abs(x-98)>1251 || Math.Abs(y-52)>36){
                    if(Math.Abs(x-496)>39 || Math.Abs(y-302)>29)
                        Verify(q==h,"outside either measured rectangle");
                }
            }
            var field=new Mock{
                directionFromCenter=new Span<Vector3d>{Items=new[]{Dir(0,52),Dir(496,302),Dir(0,88),-up}},
                vertHeight=new Span<double>{Items=new[]{R+11.5,R+11.5,R+11.5,R+11.5}}
            };
            KscDeckGuard.HeightSpans<Mock,Span<Vector3d>,Span<double>>.Prepare();
            KscDeckGuard.HeightSpans<Mock,Span<Vector3d>,Span<double>>.Apply(ref field,s);
            for(int i=0;i<4;i++)
                Verify(field.vertHeight.Items[i]==s.Limit(field.directionFromCenter.Items[i],R+11.5),"batch vs scalar");
            Console.WriteLine("PASS synthetic collider probes, oblique and reversed strips, pad opening, thresholds, stale data, scalar and batch");
            var asm=Assembly.GetExecutingAssembly();
            foreach(var reference in asm.GetReferencedAssemblies())
                Verify(!reference.Name.Contains("BurstPQS") && !reference.Name.Contains("Mirage"),"hard dependency");
            string lib=inputs[2];
            if(System.IO.File.Exists(lib)){
                AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve+=(sender,args)=>{
                    var name=new AssemblyName(args.Name);
                    var path=System.IO.Path.Combine(inputs[0],name.Name+".dll");
                    if(!System.IO.File.Exists(path))path=System.IO.Path.Combine(
                        System.IO.Path.GetDirectoryName(lib),"..","..","000_KSPBurst","Plugins",name.Name+".dll");
                    return System.IO.File.Exists(path)?Assembly.ReflectionOnlyLoadFrom(path):Assembly.ReflectionOnlyLoad(args.Name);
                };
                var assembly=Assembly.ReflectionOnlyLoadFrom(lib);
                var t=assembly.GetType("BurstPQS.BuildHeightsData",true);
                Verify(t.GetProperty("VertexCount").PropertyType.FullName=="System.Int32","real count");
                foreach(string prop in new[]{"directionFromCenter","vertHeight"}){
                    var array=t.GetProperty(prop).PropertyType;
                    var element=array.GetProperty("Item").GetMethod.ReturnType;
                    Verify(element.IsByRef && element.GetElementType().FullName==(prop=="vertHeight"?"System.Double":"Vector3d"),"real span type");
                }
                var method=assembly.GetType("BurstPQS.BatchPQSJobSet").GetMethod("BuildHeights",BindingFlags.NonPublic|BindingFlags.Instance);
                Verify(method.GetParameters()[0].ParameterType==t.MakeByRefType(),"actual batch parameter");
                Console.WriteLine("PASS reflection-only API inspection of "+assembly.GetName());
            }
            var harmony=new Harmony("KscDeckTest");
            var hook=typeof(KscDeckGuard.HeightSpans<Mock,Span<Vector3d>,Span<double>>).GetMethod("AfterBuild");
            harmony.Patch(typeof(Queue).GetMethod("Build"),postfix:new HarmonyMethod(hook));
            var queue=new Queue();queue.Build(in field);Verify(queue.Calls==1,"synthetic Harmony call");
            harmony.UnpatchAll("KscDeckTest");
            Console.WriteLine("PASS closed generic Harmony postfix for a mocked in-struct height job");
            var sw=Stopwatch.StartNew();double sum=0;
            var pos=Dir(0,52);
            for(int i=0;i<1000000;i++)sum+=s.Limit((i&1)==0?pos:-up,R+11.5);
            Console.WriteLine("{0} assertions, 1M alternating probes {1:F2} ms, checksum {2:F0}",checks,sw.Elapsed.TotalMilliseconds,sum);
            Console.WriteLine("PASS offline verification. No live scene or collider was loaded.");
        }
    }
}
