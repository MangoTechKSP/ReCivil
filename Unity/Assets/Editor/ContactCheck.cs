using System;
using System.Collections.Generic;
using System.Linq;
using ReCivil;
using UnityEngine;
using Grid=ReCivil.Grid;
using Object=UnityEngine.Object;

public static class ContactCheck {
    static void Check(bool ok,string label){if(!ok)throw new Exception("Building check "+label);}
    static List<Vector2> Square(float r)=>new List<Vector2>{
        new Vector2(-r,-r),new Vector2(-r,r),new Vector2(r,r),new Vector2(r,-r)};
    static List<Vector2> Parcel(Vector2 p,float x,float y)=>Square(1)
        .Select(v=>p+new Vector2(v.x*x,v.y*y)).ToList();
    static void LandmarkClearance(){
        var site=Landmark.All.Single(l=>l.Id=="Tokyo");
        var g=new Grid((int)Grid.TileX(site.Lon),(int)Grid.TileY(site.Lat));
        var p=g.Local(site.Lat,site.Lon);
        // The last strip of the grid slopes sharply away under the east foot.
        for(int y=0;y<=Grid.Steps;y++)g.Heights[(y+1)*(Grid.Steps+1)-1]=-14;
        var f=new Feature{Layer="building",H=15};
        // No corner lies inside the protected disk. One long edge crosses it.
        f.Paths.Add(Parcel(p+new Vector2(-20,68),70,2));
        f.Paths.Add(Parcel(p+new Vector2(-82,0),18,12));
        f.Paths.Add(Parcel(p+new Vector2(-128,0),12,12));
        var zone=new District(g);
        zone.Build(new List<Feature>{f});
        Check(zone.Count==1 && zone.Housing.All.Single(l=>l.Shell==null).Centre.x<p.x-120,
            "Tokyo intersecting edges excluded, unrelated parcel in same feature preserved");
        var tower=zone.Structures.Single(t=>zone.Housing.All[t.LotId-1].Shell.Name=="Tokyo");
        Check(tower.Near.V.Min(v=>v.y)<-13 && tower.Far.V.Min(v=>v.y)<-13,"stepped terrain beneath tower feet");
        Check(tower.Far.Triangles<tower.Near.Triangles,"distant lattice budget");
        var next=new Grid(g.X+1,g.Y);
        var east=next.Local(site.Lat,site.Lon);
        var seam=new Feature{Layer="building",H=12};
        seam.Paths.Add(Parcel(east+new Vector2(72,0),9,6));
        // Only the buffered part (west of this tile) intersects the tower.
        seam.Paths.Add(Parcel(east+new Vector2(70,46),20,5));
        seam.Paths.Add(Parcel(east+new Vector2(120,0),10,10));
        var other=new District(next);
        other.Build(new List<Feature>{seam});
        Check(other.Count==1 && other.Housing.All.All(l=>l.Shell==null || l.Shell.Name!="Tokyo"),
            "cross-tile exclusion, no duplicate landmark");
        var bridge=Landmark.Brooklyn;
        var bg=new Grid((int)Grid.TileX(bridge.Lon),(int)Grid.TileY(bridge.Lat));
        var at=bg.Local(bridge.Lat,bridge.Lon);
        var normal=new Vector2(-Mathf.Sin(bridge.Angle),Mathf.Cos(bridge.Angle));
        var beside=new Feature{Layer="building",H=92};
        beside.Paths.Add(Parcel(at,5,5));
        beside.Paths.Add(Parcel(at+normal*80,5,5));
        var bank=new District(bg);
        bank.Build(new List<Feature>{beside});
        Check(bank.Count==1,"bridge clearance follows deck instead of clearing a city block");
    }
    static void Foundations(){
        Feature Part(float x,float top,float bottom){
            var f=new Feature{Layer="building",H=top,Min=bottom};
            f.Paths.Add(Parcel(new Vector2(x,0),14,14));
            return f;
        }
        var span=Part(200,32,24);span.Bridge="bridge";
        var zone=new District(new Grid(4900,6160));
        zone.Build(new List<Feature>{Part(0,120,46),Part(100,95,19),Part(100,19,0),span,Part(300,7,4)});
        Lot Roof(float y)=>zone.Housing.All.Single(l=>l.Top==y);
        Check(Roof(120).Floor<0 && Roof(120).Sweep(new Vector3(-20,1,0),new Vector3(20,1,0),out _),
            "unsupported upper tower extended to ground with matching collisions");
        Check(Roof(95).Floor==19 && Roof(32).Floor==24 && Roof(7).Floor==4,
            "out-of-order podium, elevated bridge and canopy preserved");
    }
    static void Cast(Lot lot){
        var body=new GameObject("Building physics check");
        var mesh=District.SolidSurface(lot).Upload("Courtyard physics",true);
        try{
            var c=body.AddComponent<MeshCollider>();
            c.sharedMesh=mesh;
            Physics.SyncTransforms();
            bool Hit(Vector3 p,Vector3 v)=>c.Raycast(new Ray(p,v),out _,220);
            Check(Hit(new Vector3(-80,15,0),Vector3.right),"street wall");
            Check(Hit(new Vector3(0,15,0),Vector3.right),"court wall");
            Check(!Hit(new Vector3(0,160,0),Vector3.down),"open courtyard");
            Check(Hit(new Vector3(17,160,0),Vector3.down),"roof");
        }finally{Object.DestroyImmediate(body);Object.DestroyImmediate(mesh);}
    }
    public static void Run(){
        LandmarkClearance();
        Foundations();
        var high=new Feature{Layer="building",H=125};
        high.Paths.Add(Square(25));
        int last=-1;
        for(int i=0;i<3;i++){
            var district=new District(new Grid(4900,6160){Complexity=i});
            district.Build(new List<Feature>{high});
            Check(district.Count==1 && district.Details.Triangles>last,"detail levels");
            last=district.Details.Triangles;
            var block=district.Housing.All.Single();
            var p=new Vector3(-25,17,0);
            var weak=new Collapse(district.G,block,p,Vector3.right*12,500,i);
            var strong=new Collapse(district.G,block,p,Vector3.right*20,1e6f,i);
            Check(!weak.Total && weak.CoreSegments>=2,"partial impact");
            Check(strong.Progressive && strong.CoreSegments>=2 && strong.CoreReleaseDelay(90)>strong.ReleaseDelay(90),"delayed core");
        }
        var court=Square(8);court.Reverse();high.Paths.Add(court);
        var d=new District(new Grid(4900,6160));d.Build(new List<Feature>{high});
        var hits=new List<Lot>();
        d.Housing.Nearby(Vector3.zero,145,true,hits);
        Cast(hits.Single());
        hits.Clear();d.Housing.Nearby(Vector3.up*500,145,true,hits);
        Check(hits.Count==0,"overflight");
        d.Housing.Nearby(Vector3.zero,145,false,hits);
        Check(hits.Count==0,"hidden buildings");
        var g=new Grid(4900,6160);
        var site=new PlacedSite{Id="test",Label="Test",Lat=g.Lat,Lon=g.Lon,Level=true,Radius=30,Elevation=2,Asset="pine"};
        g.Sites=new[]{JsonUtility.FromJson<PlacedSite>(JsonUtility.ToJson(site))};
        var placed=new District(g);
        placed.Build(new List<Feature>{high});
        Check(placed.Pads.Triangles>0 && placed.Count==0 && placed.Canopy.Groups.Single().Items.Single().Placed,"custom site and tree");
        Debug.Log("ReCivil Unity physics, roof, open court, building complexity, core timing and custom site passed");
    }
}
