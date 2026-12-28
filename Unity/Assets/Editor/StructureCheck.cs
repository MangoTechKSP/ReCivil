using System;
using System.Collections.Generic;
using UnityEngine;
using ReCivil;

public static class StructureCheck {
    static void Check(bool ok,string label){if(!ok)throw new Exception("StructureCheck "+label);}
    static List<Vector2> Box(float r)=>new List<Vector2>{new Vector2(-r,-r),new Vector2(r,-r),new Vector2(r,r),new Vector2(-r,r)};
    public static void Run(){
        var housing=new Housing(256);
        housing.Add(new List<List<Vector2>>{Box(12),Box(5)},Vector2.one*-12,Vector2.one*12,0,20,0,476,0,0,1);
        var lot=housing.All[0];
        float hp=StructureHealth.Capacity(lot);
        var state=new StructureHealth();
        Check(!state.Apply(float.NaN,hp) && !state.Apply(-12,hp) && !state.Apply(float.PositiveInfinity,hp),"invalid HP");
        for(int i=0;i<10;i++)Check(state.Apply(hp*.003f,hp),"rapid burst");
        Check(!state.NeedsMesh(hp),"small hits should accumulate without mesh churn");
        state.Apply(hp*.03f,hp);Check(state.NeedsMesh(hp),"first breach");
        state.Commit();state.Apply(hp*.06f,hp);Check(!state.NeedsMesh(hp),"visual throttling");
        for(int i=0;i<89;i++)state.Apply(hp*.01f,hp);
        Check(state.NeedsMesh(hp) && state.Spent>=hp && !state.Apply(1,hp),"collapse once");
        state.Commit();Check(!state.NeedsMesh(hp),"no repeated collapse");
        Check(StructureHealth.Capacity(new Lot{Top=130,Area=476})>hp*3,"tower resistance");
        Check(StructureHealth.Exposure(lot,Vector3.up*3,4,out _)==0,"open courtyard");
        Check(Mathf.Abs(StructureHealth.Exposure(lot,Vector3.up*3,10,out var p)-.5f)<.0001f && p.y==3,"court walls");
        Check(StructureHealth.Exposure(lot,new Vector3(9,25,0),10,out p)==.5f && p.y==20,"roof falloff");
        Check(StructureHealth.Exposure(lot,new Vector3(13,2,0),10,out p)>.89f && p.x==12,"frontage");
        var mesh=new Batch();mesh.Tri(new Vector3(22,0,-10),new Vector3(22,0,10),new Vector3(22,20,-10),0xffffff);
        var shell=new LandmarkShell("Test",mesh,new Batch(),new Batch());
        housing.AddLandmark(shell,0);
        var target=housing.All[1];
        Check(StructureHealth.Exposure(target,new Vector3(21,16,8),3,out _)==0,"empty landmark bounds");
        Check(Mathf.Abs(StructureHealth.Exposure(target,new Vector3(21,3,-5),2,out p)-.5f)<.0001f,"landmark face");
        var start=new Vector3(-60,4,0);var end=new Vector3(60,4,0);
        var destroyed=new HashSet<int>();
        Check(housing.First(start,end,destroyed,out float t)==lot && Mathf.Abs(t-.4f)<.001f,"first hit");
        Check(housing.First(start,end,destroyed,out t,false)==target,"landmarks only");
        destroyed.Add(lot.Stamp);
        Check(housing.First(start,end,destroyed,out t)==target && Mathf.Abs(t*120-82)<.001f,"destroyed no longer blocks");
        Debug.Log("StructureCheck OK");
    }
}
