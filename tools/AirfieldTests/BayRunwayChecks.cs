using System;
using System.Collections.Generic;
using System.Linq;
using ReCivil;

// Measure paint stations in each approach direction on the exported geometry.
// A count of triangles alone would also accept transposed threshold offsets.
static class BayRunwayChecks {
    internal static void Run(List<Runway> strips){
        int ends=0;
        foreach(var r in strips.Where(x=>x.Code=="KSFO" && (x.Low=="10L" || x.Low=="10R"))){
            foreach(bool reverse in new[]{false,true})foreach(bool near in new[]{false,true}){
                var b=new Batch();
                float length=(float)r.Length;
                AirfieldArt.BuildRunway(b,length,r.Width,reverse?r.High:r.Low,reverse?r.Low:r.High,
                    r.Lit,false,near,r.Code,reverse?r.HighOffset:r.LowOffset,
                    reverse?r.LowOffset:r.HighOffset,r.Concrete,true);
                foreach(int side in new[]{-1,1}){
                    bool east=(side>0)!=reverse;
                    string id=east?r.High:r.Low;
                    float edge=length/2,threshold=edge-(east?91.44f:0);
                    float extension=east?100:id=="10L"?265:230;
                    int Corners(float feet)=>b.V.Count(p=>Math.Abs(p.y-.036f)<.0001f &&
                        Math.Abs(threshold-side*p.z-feet*.3048f)<.003f && Math.Abs(p.x)<30);
                    if(Math.Abs(b.V.Where(p=>p.y==0).Max(p=>p.z*side)-edge-extension)>.01f ||
                        Corners(20)!=32 || Corners(170)!=32 || Corners(1020)!=4 ||
                        Corners(520)!=(near && id!="10R"?12:0))
                        throw new Exception("Threshold stripes, touchdown or overrun mismatch at KSFO "+id);
                    ends++;
                }
            }
        }
        if(ends!=16)throw new Exception("Incomplete KSFO 10/28 review");
        Console.WriteLine("KSFO thresholds, aiming blocks, touchdown groups and visual overruns verified in both directions and levels.");
    }
}
