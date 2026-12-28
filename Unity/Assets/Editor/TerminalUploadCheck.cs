using System;
using System.Diagnostics;
using System.Linq;
using ReCivil;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
using Debug=UnityEngine.Debug;

public static class TerminalUploadCheck {
    static void Require(bool ok,string label){
        if(!ok)throw new Exception("Terminal transfer check failed at "+label);
    }
    public static void Run(){
        var glass=new Batch();
        glass.Face(Vector3.zero,Vector3.right,Vector3.right+Vector3.up,Vector3.up,0x445566,18);
        glass.Face(Vector3.zero,Vector3.forward,Vector3.forward+Vector3.right,Vector3.right,0x445566,18);
        Require(glass.TerminalWindows()==4 && glass.Powered(0) && !glass.Powered(4),"no glowing roof");
        var model=new Batch();
        TerminalZSPD.Build(model,Vector3.zero,0,true);
        TerminalZSPD.Satellites(model,Vector3.zero,0,true);
        int panes=model.TerminalWindows();
        Require(panes>100 && model.TerminalWindows()==0,"glazing classification");
        int pane=Enumerable.Range(0,model.V.Count).First(i=>model.Powered(i) && model.Normals[i].y<.32f);
        model.SetLamp(pane,25);
        Require(model.LampGain(pane)==25,"local power");
        var shell=new FacilitySections(model,"ZSPD");
        Require(shell.Buildings!=null && model.V.Count>65535,"large facility");
        using(var stream=new Batch.Transfer()){
            var timer=Stopwatch.StartNew();
            var plan=System.Threading.Tasks.Task.Run(()=>new Batch.Transfer.Prepared(model)).GetAwaiter().GetResult();
            double worker=timer.Elapsed.TotalMilliseconds;
            Require(plan.Parts>1,"exercise multi-part allocation");
            stream.Begin(plan,"Discarded terminal");
            // This crosses the first mesh boundary before cancellation.
            for(int i=0;i<9;i++)Require(stream.Active && stream.Step(true)==null,"premature handoff");
            stream.Cancel();
            Require(!stream.Active,"travel interruption");
            stream.Begin(plan,"Full terminal");
            double total=0;
            long peak=0;int slowest=0;
            Mesh[] ready=null;
            int steps=0;
            int max=plan.Parts*(3+Batch.Transfer.PartSize/Batch.Transfer.PageSize);
            do{
                timer.Restart();
                ready=stream.Step(true);
                timer.Stop();
                if(timer.ElapsedTicks>peak){peak=timer.ElapsedTicks;slowest=steps+1;}
                total+=timer.Elapsed.TotalMilliseconds;
                Require(++steps<=max,"bounded work");
            }while(ready==null);
            timer.Restart();
            var original=model.Upload("Reference terminal",true);
            double old=timer.Elapsed.TotalMilliseconds;
            try{
                Require(ready.Length==plan.Parts && !stream.Active,"page count");
                Require(ready.All(m=>m.indexFormat==IndexFormat.UInt32 && m.subMeshCount==1 &&
                    m.vertexCount<=Batch.Transfer.PartSize),"32-bit index buffers and bounded allocation");
                Require(ready.Sum(m=>m.vertexCount)==model.V.Count &&
                    ready.Sum(m=>(long)m.GetIndexCount(0))==model.Triangles*3,"no truncation");
                Require(ready.SelectMany(m=>m.vertices).SequenceEqual(original.vertices),"positions");
                Require(ready.SelectMany(m=>m.normals).SequenceEqual(original.normals),"normals");
                Require(ready.SelectMany(m=>m.colors32).SequenceEqual(original.colors32),"tint and lamp power");
                Require(ready.SelectMany(m=>m.uv).SequenceEqual(original.uv),"texture");
                Require(ready.SelectMany(m=>m.uv2).SequenceEqual(original.uv2),"surface");
                Require(ready.SelectMany(m=>m.uv3).SequenceEqual(original.uv3),"damage sections");
                int vertex=0,index=0;
                var bounds=ready[0].bounds;
                foreach(var mesh in ready){
                    foreach(int k in mesh.triangles)Require(k>=0 && k<mesh.vertexCount &&
                        k+vertex==model.Index(index++),"indices");
                    vertex+=mesh.vertexCount;
                    bounds.Encapsulate(mesh.bounds);
                }
                Require((bounds.min-original.bounds.min).sqrMagnitude<.0001f &&
                    (bounds.max-original.bounds.max).sqrMagnitude<.0001f,"bounds");
                Debug.Log("ReCivil terminal transfer passed ZSPD "+model.V.Count+" vertices, "+
                    model.Triangles+" triangles, "+ready.Length+" parts, "+steps+" steps, peak CPU "+
                    (1000.0*peak/Stopwatch.Frequency).ToString("F2")+" ms including allocation at "+slowest+
                    ", total "+total.ToString("F2")+" ms, worker "+worker.ToString("F2")+" ms, list CPU "+old.ToString("F2")+" ms");
            }finally{
                Object.DestroyImmediate(original);
                foreach(var mesh in ready)Object.DestroyImmediate(mesh);
            }
            var other=new Batch();
            other.Tri(Vector3.zero,Vector3.forward,Vector3.right,0x112233,43);
            stream.Begin(new Batch.Transfer.Prepared(other),"Reused terminal page");
            for(int i=0;i<4;i++)ready=stream.Step(true);
            try{
                Require(ready!=null && ready.Length==1 && ready[0].vertexCount==3 &&
                    ready[0].uv3.All(p=>p==Vector2.zero),"stale damage");
            }finally{if(ready!=null)foreach(var mesh in ready)Object.DestroyImmediate(mesh);}
        }
    }
}
