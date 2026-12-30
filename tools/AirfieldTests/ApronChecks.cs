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
        int checkedOrigins=0,blocked=0;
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
                foreach(var part in atlas.Read(entry).Buildings){
                    if(part.Kind=='B' || TerminalMesh.Replaced(row.Code,part))continue;
                    if(Blocks(p,part.Points,part.Ends)){conflict=true;break;}
                }
            }
            if(conflict!=row.ApronObstructed)throw new Exception("Review apron clearance "+row.Code);
            if(conflict)blocked++;
        }
        if(published.Count!=2655 || blocked!=6 || checkedOrigins!=2661)
            throw new Exception("Apron catalogue coverage");
        Console.WriteLine("Screened {0} apron origins, retained {1}, excluded {2} near ground walls.",
                          checkedOrigins,published.Count,blocked);
    }
}
