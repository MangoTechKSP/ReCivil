using System;
using System.Linq;
using ReCivil;

static class Program {
    // Project back onto the collider's midpoint normal using a dot product
    // independent of the great-circle distance used by Runway.DeckAltitude.
    static double CheckDeck(Runway r,double lat,double lon){
        const double radius=6371010,datum=1640.24,rad=Math.PI/180;
        double deck=r.DeckAltitude(radius,datum,lat,lon);
        double dot=Math.Sin(r.Lat*rad)*Math.Sin(lat*rad)
                  +Math.Cos(r.Lat*rad)*Math.Cos(lat*rad)*Math.Cos((lon-r.Lon)*rad);
        if(!(Math.Abs((radius+deck)*dot-(radius+datum))<1e-6))
            throw new Exception("Runway deck projection failed: "+r.Code+" "+r.Low);
        return deck-datum;
    }
    static int Main(){
        string[] hubs={"KDEN","ZBAA","ZBAD","WSSS","LEMD","KIAD","RJTT","LFPG","KJFK","YSSY",
                       "EGLL","OMDB","VHHH","KLAX","EDDF","RKSI","LTFM","VTBS","OTHH","FAOR"};
        int errors=0;
        foreach(string id in hubs){
            var near=new Batch();var far=new Batch();
            AirfieldArt.Build(near,4500,60,"09L","27R",true,true,true,id,340,280,true);
            AirfieldArt.Build(far,4500,60,"09L","27R",true,true,false,id);
            Console.WriteLine("{0} near={1}, far={2}",id,near.Triangles,far.Triangles);
            if(near.Triangles>=16000 || far.Triangles>=5000 || near.Triangles<=far.Triangles ||
               near.V.Concat(far.V).Any(p=>!(p.sqrMagnitude<5000*5000)) ||
               near.V.Any(p=>p.x>322 || (p.y>3 && (p.x<140 || Math.Abs(p.z)>225))))errors++;
        }
        int nearMax=0,farMax=0;
        string nearest="",farthest="";
        var strips=Runway.Read("GameData/ReCivil/PluginData/airports.tsv");
        int longEnds=0;
        foreach(var r in strips){
            CheckDeck(r,r.Lat,r.Lon);
            foreach(bool reverse in new[]{false,true}){
                r.Spawn(reverse,out double lat,out double lon);
                if(CheckDeck(r,lat,lon)>.35)longEnds++;
                if(r.Primary){
                    r.ApronSpawn(reverse?-1:1,out lat,out lon);
                    CheckDeck(r,lat,lon);
                }
            }
            var near=new Batch();var far=new Batch();
            AirfieldArt.Build(near,(float)r.Length,r.Width,r.Low,r.High,r.Lit,r.Primary,true,r.Code,r.LowOffset,r.HighOffset,r.Concrete);
            AirfieldArt.Build(far,(float)r.Length,r.Width,r.Low,r.High,r.Lit,r.Primary,false,r.Code,r.LowOffset,r.HighOffset,r.Concrete);
            if(near.Triangles>nearMax){nearMax=near.Triangles;nearest=r.Code;}
            if(far.Triangles>farMax){farMax=far.Triangles;farthest=r.Code;}
            if(near.Triangles>=16000 || far.Triangles>=5000 || near.Triangles<=far.Triangles ||
               near.V.Concat(far.V).Any(p=>!(p.sqrMagnitude<5100*5100) || p.x>322 ||
                   (p.y>3 && (p.x<140 || Math.Abs(p.z)>225)))){
                Console.Error.WriteLine("{0} {1} near={2}, far={3}",r.Code,r.Low,near.Triangles,far.Triangles);
                errors++;
            }
        }
        if(longEnds==0)throw new Exception("Missing long-runway regression cases");
        Console.WriteLine("Deck projection passed for both ends and primary aprons. Ends above 0.35 m: "+longEnds);
        Console.WriteLine("Catalog: {0} strips, near peak {1} at {2}, far peak {3} at {4}",strips.Count,nearMax,nearest,farMax,farthest);
        Console.WriteLine("Airfield mesh failures: "+errors);
        return errors;
    }
}
