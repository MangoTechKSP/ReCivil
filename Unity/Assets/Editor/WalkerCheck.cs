using System;
using System.Collections.Generic;
using ReCivil;
using UnityEngine;
using Grid=ReCivil.Grid;

public static class WalkerCheck {
    static void Check(bool ok,string label){
        if(!ok)throw new Exception("Walker check "+label);
    }
    public static void Run(){
        var g=new Grid(Grid.N/2,Grid.N/2);
        var district=new District(g);
        var street=new Feature{Layer="transportation",Class="minor"};
        street.Paths.Add(new List<Vector2>{new Vector2(-40,0),new Vector2(40,0)});
        var data=new List<Feature>{street};
        // Water on one side and a building on the other. Exactly one usable sidewalk.
        int n=District.Pixels;
        for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            district.Mask[x+y*n]=y<n/2?District.Water:x>n/2+3?District.Block:District.Urban;
        var flow=new Walkers(district,data);
        Vector3 focus=Vector3.zero;
        flow.Step(.1f,Vector3.up*900);
        Check(flow.People.Count==0,"altitude culling");
        for(int i=0;i<10;i++)flow.Step(.1f,focus);
        Check(flow.People.Count==1,"sidewalk occupancy");
        var p=flow.People[0];var first=p.Position;
        flow.Step(.1f,focus);
        Check((first-p.Position).magnitude>.09f,"walking");
        for(int i=0;i<600;i++){
            flow.Step(.1f,focus);
            Check(p.Position.z>3.3f && district.Zone(new Vector2(p.Position.x,p.Position.z))==District.Urban,"sidewalk clearance");
        }
        Vector3 hit=p.Position,delta=Vector3.forward*10,v=delta*15;
        Check(flow.Sweep(hit-delta+Vector3.up*4,hit+delta+Vector3.up*4,.5f,v)==0,"flight clearance");
        Check(flow.Sweep(hit-delta,hit+delta,.12f,Vector3.zero)==0,"stationary");
        Check(flow.Sweep(hit-delta,hit+delta,.12f,v)==1 && p.Down,"fast impact");
        Check(flow.Sweep(hit-delta,hit+delta,.12f,v)==0,"single hit");
        flow.Step(0,focus);
        Check((p.Position-hit).sqrMagnitude==0,"pause");
        flow.Step(.1f,focus);
        Check(p.Position.z>hit.z && p.Position.y>hit.y,"launch");
        for(int i=0;i<40;i++)flow.Step(.1f,focus);
        Check(p.Resting && Mathf.Abs((p.Rotation*Vector3.up).y)<.01f && p.Position.y<.3f,"settled pose");
        var view=new ViewCone();
        view.Set(p.Position-delta,Quaternion.identity,p.Position,60,1,1);
        using(var pool=new WalkerPool((Material)null)){
            pool.Clear();pool.Submit(flow,0,Matrix4x4.identity,focus,view);
            Check(pool.Count==1,"instanced pose");
            pool.Clear();Check(pool.Count==0,"batch reset");
        }
        for(int i=0;i<130;i++)flow.Step(.1f,focus);
        Check(flow.People.Count==1 && !flow.People[0].Down,"recycling");
        flow.Step(.1f,Vector3.right*650);
        Check(flow.People.Count==0,"distance culling");
        street.Bridge="bridge";
        flow=new Walkers(district,data);flow.Step(.1f,focus);
        Check(flow.People.Count==0,"bridge exclusion");
        Debug.Log("[ReCivil] Walker checks passed");
    }
}
