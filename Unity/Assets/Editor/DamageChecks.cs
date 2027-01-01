using System;
using System.Collections.Generic;
using UnityEngine;
using ReCivil;
using Grid=ReCivil.Grid;

// CPU tests shared by the Unity asset build and the stand-alone audit.
public static class DamageChecks {
    static void Check(bool value,string message){
        if(!value)throw new InvalidOperationException("Damage: "+message);
    }
    static void Attachments(){
        var housing=new Housing(220);
        var ring=new List<Vector2>{new Vector2(1,1),new Vector2(1,8),new Vector2(8,8),new Vector2(8,1)};
        int id=housing.Add(new List<List<Vector2>>{ring},ring[0],ring[2],-2,10,0,49,0,0,1);
        var lot=housing.All[id-1];
        int plain=District.SolidSurface(lot).Triangles;
        var details=new Batch{Seed=id};
        // The canopy crosses a grid boundary. The plant is entirely above
        // the old lot bounds. Empty space between them must remain open.
        details.Face(new Vector3(-2,3,2),new Vector3(-2,3,6),new Vector3(1,3,6),new Vector3(1,3,2),0);
        details.Face(new Vector3(3,10,2),new Vector3(3,10,6),new Vector3(3,13,6),new Vector3(3,13,2),0);
        housing.IndexDetails(details);
        Vector3 a=new Vector3(-1,4,4),b=a+Vector3.down*2;
        Vector3 c=new Vector3(2,12,4),d=c+Vector3.right*2;
        Check(housing.First(a,b,null,out var t)==lot && Mathf.Abs(t-.5f)<.001f &&
              housing.First(c,d,null,out t)==lot && Mathf.Abs(t-.5f)<.001f &&
              housing.First(c,d,new HashSet<int>{lot.Stamp},out _)==null &&
              housing.First(a+Vector3.up*2,b+Vector3.up*2,null,out _)==null &&
              housing.First(a,b,null,out _,false)==null,"fixture hits and exclusions");
        Check(lot.ContactTop==13 && lot.Top==10 && District.SolidSurface(lot).Triangles==plain+4 &&
              StructureHealth.Exposure(lot,a,2,out var hit)>.49f &&
              StructureHealth.Resolve(lot,hit,Vector3.down*20,100).Alignment>.99f,
              "fixture solid surface, blast and normal");
    }
    public static void Basic(){
        Attachments();
        var mesh=new Batch();
        mesh.Tri(new Vector3(-6,0,-4),new Vector3(6,0,-4),new Vector3(0,0,6),0xffffff);
        var near=new Housing(2500);
        near.AddLandmark(new LandmarkShell("Yasukuni",mesh,mesh,new Batch()),0);
        Check(near.AircraftNearby(Vector3.up*500,true,out var at) && at.sqrMagnitude<1e-6f &&
              !near.AircraftNearby(Vector3.up*500.01f,true,out _) &&
              near.AircraftNearby(new Vector3(295,0,0),true,out _) &&
              !near.AircraftNearby(new Vector3(500,100,0),true,out _) &&
              !near.AircraftNearby(Vector3.up*4,false,out _),"aircraft boundary");
        var ribbon=new Batch();
        Vector3 a=new Vector3(-2136.719f,6.53893f,-1187.711f);
        Vector3 b=new Vector3(-2042.218f,6.53893f,-1187.611f),c=b+Vector3.up*.34f;
        ribbon.Tri(a,b,c,0x789abc);
        var fascia=new LandmarkShell("Fascia",ribbon,ribbon,new Batch());
        var centre=(a+b+c)/3;
        Check(fascia.Closest(centre,.001f,out var projected) &&
            (projected-centre).sqrMagnitude<1e-6f,"narrow terminal fascia");
        var other=new Housing(2500);
        other.AddLandmark(new LandmarkShell("Control",mesh,mesh,new Batch()),0);
        Check(!other.AircraftNearby(Vector3.up,true,out _),"unexpected proximity site");
        Check(CollapseReach.Emits(true,true,false) && !CollapseReach.Emits(true,true,true) &&
              !CollapseReach.Emits(false,true,false) && !CollapseReach.Emits(true,false,false),
              "propagation through a secondary, partial or replayed collapse");
        float last=0;
        for(int h=5;h<=1000;h++){
            float r=CollapseReach.Radius(h);
            Check(r>=last && r<=285 && CollapseReach.Work(h,10,r,1)==0,"collateral boundary");
            last=r;
        }
        Check(CollapseReach.Work(12,3,31,1)==0 && CollapseReach.Work(205,15,31,1)>1200 &&
              CollapseReach.Work(205,15,31,1)>CollapseReach.Work(205,15,31,-1) &&
              CollapseReach.Drift(500)>CollapseReach.Drift(150) && CollapseReach.Drift(10)==1,
              "debris range, direction or tall-building dust travel");
        var target=new Lot{Floor=0,Base=0,Top=23,Rings=new[]{new[]{new Vector2(3,0),
            new Vector2(8,0),new Vector2(8,10),new Vector2(3,10)}}};
        Check(CollapseReach.Front(target,new Vector3(0,3,5),3.1f,out var face) &&
              (face-new Vector3(3,3,5)).sqrMagnitude<.001f &&
              !CollapseReach.Front(target,new Vector3(0,36,5),12,out _),"neighbouring frontage");
        target.Min=new Vector2(3,0);target.Max=new Vector2(8,10);
        Check(target.InRange(new Vector3(-247,2,4),250,out _) &&
              !target.InRange(new Vector3(-247.01f,2,4),250,out _) &&
              target.InRange(new Vector3(5,273,3),250,out _) &&
              !target.InRange(new Vector3(5,273.01f,3),250,out _) &&
              near.ProximitySite.InRange(Vector3.up*250,250,out _) &&
              !near.ProximitySite.InRange(Vector3.up*250.01f,250,out _),"regional range");
        // Ground differs by six metres between opposite corners. The
        // facade is physically present below the high terrain sample.
        target.Base=6;
        var downhill=new Vector3(1,1,5);
        var lowerWall=new Vector3(3,1,5);
        Check(target.Sweep(downhill,new Vector3(5,1,5),out var entry) &&
              Mathf.Abs(entry-.5f)<.0001f &&
              StructureHealth.Resolve(target,lowerWall,Vector3.right*20,100).Alignment>.99f &&
              StructureHealth.Exposure(target,downhill,4,out var lowerHit)>.49f &&
              (lowerHit-lowerWall).sqrMagnitude<.0001f &&
              target.InRange(downhill,2,out _),"downhill frontage");
        target.Floor=4;
        Check(!target.Sweep(downhill,new Vector3(5,1,5),out _) &&
              !target.InRange(downhill,2,out _) &&
              StructureHealth.Exposure(target,downhill,3,out _)==0,
              "open space beneath elevated wing");
        var burst=new StructureHealth.ContactBurst();
        Check(burst.Increment(1,11)==11 && burst.Increment(1.02f,8)==0 &&
            burst.Increment(1.06f,110)==99 && burst.Increment(1.14f,110)==0 &&
            burst.Increment(2.2f,16)==16,"continuous contact and re-entry");
        var health=new StructureHealth();
        Check(health.Apply(260,82000) && health.NeedsMesh(82000),"visible tower breach");
        health.Commit();
        Check(!health.NeedsMesh(82000),"unchanged breach");
    }
    // Strike an actual triangle. An empty space inside the bounding volume
    // must not suffice, even when the building is a bridge or open frame.
    public static void Contact(string id,Housing housing,Lot lot,Batch source){
        float best=0;
        Vector3 point=Vector3.zero,normal=Vector3.zero;
        for(int i=0;i<source.Triangles;i++){
            Vector3 a=source.V[source.Index(3*i)],b=source.V[source.Index(3*i+1)],c=source.V[source.Index(3*i+2)];
            Vector3 axis=Vector3.Cross(b-a,c-a);
            float score=axis.sqrMagnitude;
            if(score<=best)continue;
            best=score;point=(a+b+c)/3;normal=axis.normalized;
        }
        Check(best>0,id+" no usable face");
        var start=point+normal*.17f;
        var end=point-normal*.17f;
        Check(housing.First(start,end,null,out float fraction,false)==lot,id+" missed the shell");
        var p=Vector3.Lerp(start,end,fraction);
        float hp=StructureHealth.Capacity(lot);
        var response=StructureHealth.Resolve(lot,p,-normal*70,hp*4);
        Check(response.Valid && response.Damage>0 && response.Damage<float.PositiveInfinity,id+" no response");
        var state=new StructureHealth();
        for(int i=0;i<128 && state.Spent<hp;i++)state.Apply(response.Damage,hp);
        Check(state.NeedsMesh(hp) && state.Spent>=hp,id+" repeated hits never reached failure");
        Check(housing.First(start,end,new HashSet<int>{lot.Stamp},out fraction,false)==null,id+" destroyed still blocking");
    }
    public static void Tower(Grid grid,Housing housing,Lot lot){
        float hp=StructureHealth.Capacity(lot);
        Check(hp>11000 && hp<73000,"China Zun occupied profile");
        int sideHits=0;
        for(int face=0;face<4;face++)for(int level=0;level<3;level++){
            Vector3 axis=(face<2?Vector3.right:Vector3.forward)*(face%2==0?1:-1);
            Vector3 centre=Vector3.up*(95+level*149)+new Vector3(.72f,0,.38f);
            Vector3 start=centre-axis*80,end=centre+axis*80;
            Check(housing.First(start,end,null,out float f,false)==lot,"China Zun side "+face+"/"+level);
            var point=Vector3.Lerp(start,end,f);
            var contact=StructureHealth.Resolve(lot,point,axis*100,5000);
            var hpState=new StructureHealth();
            Check(hpState.Apply(contact.Damage,hp),"China Zun contact");
            if(hpState.NeedsMesh(hp))sideHits++;
            if(face!=0 || level!=1)continue;
            var local=new Collapse(grid,lot,point,axis*100,contact.Damage,2,contact);
            var lost=new Collapse(grid,lot,point,axis*100,hp*2,2,contact);
            Check(!local.Total && lost.Total && lost.Progressive && lost.CoreSegments>0,"China Zun fracture");
            Check(local.Pieces>32 && lost.Pieces>local.Pieces,"China Zun detached bays");
            int lit=Powered(lost.MeshData);
            Check(lit>100,"missing powered storeys");
            lost.Advance(.04f);
            Check(Powered(lost.MeshData)>0,"whole tower instantly darkened");
            lost.Settle();local.Settle();
            Check(Powered(lost.MeshData)==0 && Powered(local.MeshData)>0,"night lighting after collapse");
            Check(lost.Moving==0,"settled motion");
        }
        Check(sideHits>=8,"China Zun visible contacts "+sideHits+"/12");
    }
    static int Powered(Batch data){
        int n=0;
        for(int i=0;i<data.V.Count;i++)if(data.Powered(i) && data.LampGain(i)!=0)n++;
        return n;
    }
}
