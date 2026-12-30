using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReCivil;
using UnityEngine;

// Offline check of the published apron origins. Never load global geometry
// from a UI draw or registration callback.
static class ApronChecks {
    static bool Blocks(Vector2 p,Vector2[] points,int[] ends){
        int start=0;
        bool inside=false;
        foreach(int end in ends){
            for(int i=start;i<end;i++){
                var a=points[i];
                var b=points[i+1<end?i+1:start];
                var d=b-a;
                float t=Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(1e-8f,d.sqrMagnitude));
                if((p-a-d*t).sqrMagnitude<144)return true;
                // Odd-even parity preserves courtyards and nested outlines.
                if((a.y>p.y)!=(b.y>p.y) && p.x<a.x+d.x*(p.y-a.y)/d.y)inside=!inside;
            }
            start=end;
        }
        return inside;
    }
    static float Edge(Vector2 a,Vector2 b){
        var d=b-a;
        float t=Mathf.Clamp01(-Vector2.Dot(a,d)/Mathf.Max(d.sqrMagnitude,1e-8f));
        return (a+t*d).sqrMagnitude;
    }
    static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-b.x*a.y;
    static float Triangle(Vector2 a,Vector2 b,Vector2 c){
        float x=Cross(a,b),y=Cross(b,c),z=Cross(c,a);
        if((x>0&&y>0&&z>0)||(x<0&&y<0&&z<0))return 0;
        return Math.Min(Edge(a,b),Math.Min(Edge(b,c),Edge(c,a)));
    }
    // Distance to the outbound path, not just the reference pose.
    static float Segment(Vector2 a,Vector2 b) {
        if((a.y>0)!=(b.y>0)){
            float x=a.x+(b.x-a.x)*(-a.y)/(b.y-a.y);
            if(x>=105 && x<=137)return 0;
        }
        float dx=a.x-Mathf.Clamp(a.x,105,137);
        return dx*dx+a.y*a.y;
    }
    static float Closest(Batch b,Vector2 centre,Vector2 right,Vector2 forward,float z){
        float d=10000;
        Vector2 Frame(Vector3 v) {
            var q=new Vector2(v.x,v.z)-centre;
            return new Vector2(Vector2.Dot(q,right),Vector2.Dot(q,forward)-z);
        }
        for(int i=0;i<b.Triangles*3;i+=3){
            Vector3 va=b.V[b.Index(i)],vb=b.V[b.Index(i+1)],vc=b.V[b.Index(i+2)];
            if(Math.Max(va.y,Math.Max(vb.y,vc.y))<.8f||Math.Min(va.y,Math.Min(vb.y,vc.y))>23)continue;
            var a=Frame(va);var c=Frame(vb);var e=Frame(vc);
            if(Math.Min(a.x,Math.Min(c.x,e.x))>237||Math.Max(a.x,Math.Max(c.x,e.x))<5 ||
               Math.Min(a.y,Math.Min(c.y,e.y))>100||Math.Max(a.y,Math.Max(c.y,e.y))< -100)continue;
            d=Math.Min(d,Math.Min(Segment(a,c),Math.Min(Segment(c,e),Segment(e,a))));
            var start=new Vector2(137,0);var end=new Vector2(105,0);
            d=Math.Min(d,Triangle(a-start,c-start,e-start));
            d=Math.Min(d,Triangle(a-end,c-end,e-end));
        }
        return Mathf.Sqrt(d);
    }
    static float Survey(Runway row,int side,TerminalAtlas.Site field){
        var origin=field.Field.Local(row.Lat,row.Lon);
        double rad=row.Heading*Math.PI/180;
        var right=new Vector2((float)Math.Cos(rad)*side,-(float)Math.Sin(rad)*side);
        var forward=new Vector2(-right.y,right.x);
        int along=row.ApronAlong;
        row.TaxiRectangle(3,out _,out _,out _,out double length);
        if(Math.Abs(along)+42>length*.5)throw new Exception("Apron edge "+row.Code);
        float gap=100;
        foreach(bool near in new[]{true,false}){
            var batch=TerminalMesh.Build(field,near);
            gap=Math.Min(gap,Closest(batch,origin,right,forward,along));
            if(along==0)continue;
            var paint=new Batch();
            AirfieldArt.BuildLayout(paint,(float)row.Length,row.Width,row.Low,row.High,row.Lit,true,near,row.Code,
                row.LowOffset,row.HighOffset,row.Concrete,true,default,default,along);
            if(!paint.V.Any(p=>Math.Abs(p.x-183)<.01 && Math.Abs(p.z-along)<.2f))
                throw new Exception("Apron lead-in "+row.Code);
            var fallback=new Batch();
            AirfieldArt.BuildLayout(fallback,(float)row.Length,row.Width,row.Low,row.High,row.Lit,true,near,row.Code,
                row.LowOffset,row.HighOffset,row.Concrete,false,default,default,along);
            if(Closest(fallback,Vector2.zero,new Vector2(1,0),new Vector2(0,1),along)<row.ApronSurveyRadius)
                throw new Exception("Apron fallback "+row.Code);
        }
        if(gap<row.ApronSurveyRadius)
            throw new Exception("Review apron taxi path "+row.Code+" clearance "+gap);
        return gap;
    }
    internal static void Run(List<Runway> strips){
        var rings=new[]{new Vector2(-60,-60),new Vector2(60,-60),new Vector2(60,60),new Vector2(-60,60),
                        new Vector2(-20,-20),new Vector2(20,-20),new Vector2(20,20),new Vector2(-20,20)};
        var ends=new[]{4,8};
        if(Blocks(Vector2.zero,rings,ends) || Blocks(new Vector2(72,0),rings,ends) ||
           !Blocks(new Vector2(40,0),rings,ends) || !Blocks(new Vector2(71.99f,0),rings,ends) ||
           !Blocks(new Vector2(12,0),rings,ends))throw new Exception("Apron wall or courtyard boundary");

        var published=File.ReadLines("docs/aprons.tsv").Select(line=>line.Split('\t'))
            .ToDictionary(p=>p[0],p=>int.Parse(p[1]));
        var atlas=new TerminalAtlas("GameData/ReCivil/PluginData");
        int checkedOrigins=0,blocked=0,surveyed=0,moved=0;
        float closest=100;
        foreach(var row in strips){
            if(!row.Primary)continue;
            bool included=published.TryGetValue(row.Code,out int side);
            if(row.ApronObstructed){
                if(included)throw new Exception("Obstructed apron was published "+row.Code);
                // Probe.cs verifies these omitted layouts are all on side +1.
                side=1;
            }else if(!included)continue;
            checkedOrigins++;
            bool conflict=false;
            if(atlas.Fields.TryGetValue(row.Code,out var entry)){
                row.ApronSpawn(side,out double lat,out double lon);
                var p=entry.Local(lat,lon);
                var data=atlas.Read(entry);
                if(included && row.Code!="KTTS"){
                    surveyed++;
                    if(row.ApronAlong!=0)moved++;
                    closest=Math.Min(closest,Survey(row,side,data));
                }
                foreach(var part in data.Buildings){
                    if(part.Kind=='B' || TerminalMesh.Replaced(row.Code,part))continue;
                    if(Blocks(p,part.Points,part.Ends)){conflict=true;break;}
                }
            }
            if(conflict!=row.ApronObstructed)throw new Exception("Review apron clearance "+row.Code);
            if(conflict)blocked++;
        }
        if(surveyed!=2499 || moved!=17)throw new Exception("Apron route coverage");
        Console.WriteLine("Verified {0} mapped taxi paths in both LODs, {1} relocated, minimum planar radius {2:F2} m.",
                          surveyed,moved,closest);
        if(published.Count!=2655 || blocked!=6 || checkedOrigins!=2661)
            throw new Exception("Apron catalogue coverage");
        Console.WriteLine("Screened {0} apron origins, retained {1}, excluded {2} near ground walls.",
                          checkedOrigins,published.Count,blocked);
    }
}
