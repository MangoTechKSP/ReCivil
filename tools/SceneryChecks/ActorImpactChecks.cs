// Add alongside the runtime sources in the CPU check assembly. No scene or vessel needed.
using System;
using UnityEngine;

namespace ReCivil {
    internal static class ActorImpactChecks {
        static void Check(bool good,string label){
            if(!good)throw new InvalidOperationException("Actor contact: "+label);
        }
        internal static void Run(){
            var origin=Vector3.zero;
            var rot=Quaternion.identity;
            var u=Vector3.right;
            var half=new Vector3(1,.7f,2.4f);
            Check(ActorGeometry.Box(-u*10,u*10,origin,half,rot,out var entry) && Mathf.Abs(entry-.45f)<1e-5f,"vehicle first entry");
            Check(!ActorGeometry.Box(-u*10+Vector3.up,u*10+Vector3.up,origin,half,rot,out _),"clear roof");
            Check(ActorGeometry.Box(origin,origin,origin,half,rot,out var exact) && exact==0,"starts inside");
            Check(ActorGeometry.Capsule(-u*10,u*10,.68f,.235f,out var side) && Mathf.Abs(side-.48825f)<1e-5f,"pedestrian entry");
            Check(ActorGeometry.Capsule(Vector3.up*2,Vector3.down*2,.68f,.235f,out var cap) &&
                Mathf.Abs(cap-.27125f)<1e-5f,"vertical capsule pole");
            Check(!ActorGeometry.Capsule(new Vector3(.21f,.9f,0),new Vector3(.21f,.9f,0),.68f,.235f,out _),"rounded cap");
            var longPart=ActorPart.Make(origin,Vector3.forward*310,.02f,Matrix4x4.identity,new Vector3(21,.08f,.09f));
            Check(longPart.Hits(new Vector3(6,0,3.5f),rot,Vector3.one*.16f,origin),"gap between old five samples");
            Check(!longPart.Hits(new Vector3(6,.38f,3.5f),rot,Vector3.one*.16f,origin),"long part clearance");
            Check(!longPart.Hits(new Vector3(22,0,0),rot,Vector3.one*.16f,origin),"past wingtip");
            var sweep=new ActorPart.RoadSweep();
            sweep.Add(longPart);
            Check(sweep.Near(new Vector3(20.95f,0,4),.2f),"moving wing tip");
            Check(!sweep.Near(new Vector3(20.95f,5,4),2),"separate overpass");
            sweep.Reset();
            Check(!sweep.Near(origin,3),"reuse after vessel change");
            for(int kind=0;kind<=16;kind++){
                var h=Traffic.BodySize(kind);
                Check(h.magnitude+h.y<=4.5f,"vehicle broad phase");
            }
            var d=new Driver{Kind=1,Position=origin,Rotation=rot,Serial=1};
            Check(!ActorGeometry.Drop(d,u*8,true,24) && !d.Fallen,"resistant vehicle");
            Check(ActorGeometry.Drop(d,u*8,true,25) && d.Fallen,"threshold");
            Check(!ActorGeometry.Drop(d,u*8,true,80),"single commit");
            var bike=new Driver{Kind=4,Position=origin,Rotation=rot};
            Check(ActorGeometry.Drop(bike,u*8,true,1),"bicycle exemption");
            var person=new Walker{Rotation=rot};
            Walkers.Topple(person,u*8);
            Check(person.Down && person.Velocity.y>0,"walker fall");
            Check((person.Facing*Vector3.forward-u).sqrMagnitude<.00001f,"walker impact direction");
            var van=new Driver{Rotation=rot,Kind=1,Lean=-90};
            ActorGeometry.Shape(van,out var mid,out var bounds,out var tilt);
            Check((mid-u*bounds.y).sqrMagnitude<.00001f,"tilted vehicle centre");
        }
    }
}
