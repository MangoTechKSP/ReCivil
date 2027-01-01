#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
namespace ReCivil {
    public static class QuietTrafficChecks {
        static void Check(bool test,string label){if(!test)throw new Exception("vehicle exclusion "+label);}
        static Vector2 P(float x,float z)=>new Vector2(x,z);
        static List<Vector2> Rect(float w,float h)=>new List<Vector2>{P(-w,-h),P(w,-h),P(w,h),P(-w,h)};
        static Feature Road(float half,float z){
            var f=new Feature{Layer="transportation",Class="service",Type=2};
            f.Paths.Add(new List<Vector2>{P(-half,z),P(half,z)});
            return f;
        }
        public static void Run(){
            var g=new Grid(9327,4742);
            var runway=new Grid.Clearance(P(0,-80),P(0,80),80);
            g.ExcludeTraffic(runway);
            Check(g.TrafficExcluded(P(20,50)) && !g.TrafficExcluded(P(55,50)),"bounds");
            Check(g.TrafficExcluded(P(-120,10),P(120,10),0),"endpoints outside");
            Check(g.Clearances==null && g.RouteExclusions==null,"roads and pedestrian data unchanged");
            var edge=g.Size*.5f;
            g.ExcludeTraffic(new Grid.Clearance(P(edge+3,-10),P(edge+3,10),4));
            Check(g.TrafficExcluded(P(edge-.5f,0),3),"adjoining tile");
            var data=new List<Feature>{Road(210,0)};
            var gate=Grid.TrafficArea.Snapshot(g,data);
            var cuts=new List<Vector2>();var crossings=new List<float>();
            gate.Cuts(P(-100,0),P(100,0),0,cuts,crossings);
            Check(cuts.Count==1 && Mathf.Abs(cuts[0].x-.3f)<.0001f && Mathf.Abs(cuts[0].y-.7f)<.0001f,"exterior stubs");
            g.ExcludeTraffic(new Grid.Clearance(P(115,0),P(160,0),12));
            Check(!gate.Contains(P(140,0),0),"snapshot immutability");
            var airport=new Feature{Layer="landuse",Class="aerodrome",Type=3};
            airport.Paths.Add(Rect(90,70));airport.Paths.Add(Rect(20,20));
            var polygon=Grid.TrafficArea.Snapshot(new Grid(9327,4742),new List<Feature>{airport});
            airport.Paths[0].Clear();
            Check(!polygon.Contains(P(0,0),2) && polygon.Contains(P(45,0),2),"polygon courtyard");
            polygon.Cuts(P(-100,0),P(100,0),0,cuts,crossings);
            Check(cuts.Count==2 && Mathf.Abs(cuts[0].y-.4f)<.001f && Mathf.Abs(cuts[1].x-.6f)<.001f,"polygon crossing");
            CheckGraph(g,data);
        }
        static void CheckGraph(Grid g,List<Feature> data){
            var blocked=new Traffic(g,new List<Feature>{Road(35,0)});
            blocked.Step(.05f,Vector3.zero);
            Check(blocked.Drivers.Count==0,"no interior spawn");
            var flow=new Traffic(g,data);
            flow.Drivers.Add(new Driver{Position=Vector3.zero});
            flow.Step(0,Vector3.zero);
            Check(flow.Drivers.Count==0,"paused stale driver");
            int seen=0;
            for(int i=0;i<300;i++){
                flow.Step(.1f,Vector3.zero);
                foreach(var driver in flow.Drivers){
                    var p=driver.Position;
                    Check(!g.TrafficExcluded(P(p.x,p.z),4),"active vehicle");
                    seen++;
                }
            }
            Check(seen>0,"traffic survives outside airport");
            Check(data[0].Paths.Count==1 && data[0].Paths[0].Count==2 && data[0].Paths[0][0].x==-210,"shared road immutable");
        }
    }
}
#endif
