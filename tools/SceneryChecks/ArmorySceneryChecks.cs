using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ReCivil {
    // CPU-only constructors. No renderer, Unity scene, native collider or
    // BDArmory installation participates in the production strike path here.
    internal sealed partial class Area {
        internal Area(Grid grid,Housing housing){G=grid;Housing=housing;}
    }
    internal sealed partial class Destruction {
        // The desktop CLR resolves Unity clock calls even on untaken branches.
        // Limit the fixed clock to Destruction in this test assembly.
        static class Time {
            internal static float time=>1;
            internal static float unscaledTime=>time;
            internal static float fixedTime=>time;
            internal static float fixedDeltaTime=>.02f;
            internal static int frameCount=>50;
        }
        Destruction(){}
        internal static void CheckArmory(){
            void Require(bool ok,string message){
                if(!ok)throw new Exception("Armory scenery: "+message);
            }
            var grass=new TreeContacts.Clearings();
            grass.Add(Vector3.zero,500);
            grass.Add(Vector3.right*50,100);
            grass.Add(Vector3.right*600,200);
            Require(grass.Contains(Vector3.zero) && grass.Contains(Vector3.right*720) &&
                !grass.Contains(Vector3.up*501) && !grass.Contains(Vector3.left*501),"3D clearing");
            int saved=ContactOptions.Flags;
            try{
                ContactOptions.Flags=0;
                var ordinary=new Housing(2500);
                var min=new Vector2(-5,-5);var max=-min;
                ordinary.Add(new List<List<Vector2>>{new List<Vector2>{min,new Vector2(-5,5),max,new Vector2(5,-5)}},
                    min,max,0,15,0,100,0,0,0);
                var street=new Area(new Grid(4823,6160),ordinary);
                var test=new Destruction();
                test.BlastBuildings(street,Vector3.zero,100,1,1,false,false);
                Require(test.Total==0,"hidden blocks");
                test.BlastBuildings(street,Vector3.zero,100,100,0,true,false);
                Require(test.Total==1 && Math.Abs(test.Maximum-test.Remaining-100)<.01f,"ordinary HP unchanged");
                foreach(string id in new[]{"ChinaZun","SWFC"}){
                    var mark=Landmark.All.First(m=>m.Id==id);
                    var near=new Batch();var far=new Batch();var glass=new Batch();
                    new Landmark(near,Vector3.zero,mark,false,glass).Build();
                    new Landmark(far,Vector3.zero,mark,true,null).Build();
                    Area previous=null;
                    Destruction live=null;
                    for(int lod=0;lod<=1;lod++){
                        var housing=new Housing(2500);
                        var shell=new LandmarkShell(id,lod==0?near:far,far,lod==0?glass:new Batch());
                        var lot=housing.All[housing.AddLandmark(shell,0)-1];
                        var area=new Area(new Grid(4824,6160),housing);
                        var origin=shell.Extent.center+Vector3.right*125;
                        if(previous!=null){
                            live.Handoff(previous,area);
                            Require(live.pending[0].Pending==area && live.pending[0].Building==lot,"LOD replacement");
                        }
                        var edge=new Destruction();
                        edge.BlastBuildings(area,Vector3.up*(lot.Top+501),500,1,1,false,false);
                        Require(edge.Total==0,"above range");
                        edge.BlastBuildings(area,Vector3.up*(lot.Top+400),500,1,1,false,false);
                        Require(edge.Remaining>0 && edge.Remaining<edge.Maximum,"roof falloff");
                        live=new Destruction();
                        live.BlastBuildings(street,Vector3.zero,500,1,1,true,false);
                        live.BlastBuildings(area,origin,500,1,1,false,false);
                        live.OrderBurst(0);
                        Require(live.QueuedBuildings==2 && live.pending[0].Building==lot,"landmark priority");
                        var hit=live.pending[0];
                        Require(hit.Health.Spent>=hit.Capacity && live.Remaining==0,"terminal hit");
                        var sim=new Collapse(area.G,lot,hit.Point,hit.Velocity,hit.Health.Spent,2,hit.Contact);
                        Require(sim.Total,"collapse threshold");
                        sim.Settle();
                        Require(sim.MeshData.Triangles>0,"settled rubble");
                        ContactOptions.Flags=ContactOptions.ResistStructures;
                        var strong=new Destruction();
                        strong.BlastBuildings(area,origin,500,1,.5f,false,true);
                        Require(strong.Remaining>0 && strong.Remaining<strong.Maximum,"resistance and damage multiplier");
                        ContactOptions.Flags=0;
                        previous=area;
                        Console.WriteLine("PASS NukeFX scenery "+id+" LOD "+lod);
                    }
                }
            }finally{ContactOptions.Flags=saved;}
        }
    }
}
