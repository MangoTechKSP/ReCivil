using System;
using System.Collections.Generic;
using UnityEngine;
namespace ReCivil {
    internal static class RoadChecks {
        static void Check(bool ok,string hint){if(!ok)throw new Exception(hint);}
        static void Deck(Batch b,float z,float y,float half=3){
            b.Face(new Vector3(-half,y,z),new Vector3(half,y,z),new Vector3(half,y,z+8),new Vector3(-half,y,z+8),0x353535,7);
        }
        static RoadSpans Bake(bool reverse=false){
            var b=new Batch();
            if(reverse)Deck(b,2,6);
            Deck(b,2,0);
            if(!reverse)Deck(b,2,6);
            Deck(b,10,0,1);
            var g=new Grid(9327,4742);
            var roads=new RoadSpans(g,b);
            b.Face(new Vector3(4,0,5),new Vector3(4.1f,0,5),new Vector3(4.1f,7,5),new Vector3(4,7,5),0x606060);
            roads.Lamp(12,16,new Vector3(4,0,5),new Vector3(2,7,5),new Vector3(0,.35f,5));
            roads.Bind(b);
            Check(b.Section(0)==1 && b.Section(7)==2 && b.Section(11)==3 && b.Section(15)==4,"section stream");
            return roads;
        }
        static void Fixtures(bool broad){
            float h=broad?9.2f:6.7f,x=broad?2.8f:1.9f;
            for(int level=0;level<3;level++){
                var fixture=new Batch();
                new StreetLantern(fixture,Vector3.zero,0).Build(broad,level);
                int lenses=0;
                float crown=0;
                for(int k=0;k<fixture.V.Count;k++){
                    var v=fixture.V[k];
                    Check(fixture.Normals[k].sqrMagnitude>.96f && v.sqrMagnitude<110,"invalid lamp geometry");
                    if(v.x<.1f)crown=Mathf.Max(crown,v.y);
                    if(fixture.Surface(k)==5){
                        Check(Mathf.Abs(v.x-x)<.46f && Mathf.Abs(v.y-h)<.14f,"detached light");
                        lenses++;
                    }
                }
                Check(lenses>0 && crown>h && crown<h+.5f,"finial and lens");
                Console.WriteLine("Street lamp {0} LOD {1}, {2} triangles",broad?"avenue":"lane",level,fixture.Triangles);
            }
            var deck=new Batch();Deck(deck,2,0);
            var spans=new RoadSpans(new Grid(9327,4742),deck);
            var foot=new Vector3(-4,0,5);
            spans.Lamp(4,4,foot,foot+new Vector3(x,h-.09f,0),new Vector3(0,.35f,5));
            spans.Bind(deck);
            Check(spans.LampPose(0,out var origin,out var arm,out bool wide) && wide==broad &&
                (origin-foot).sqrMagnitude<.0001f && Mathf.Abs(arm.x-x)<.0001f,"instance placement");
            bool Hit(float u,float y){
                var p=foot+new Vector3(u,y,0);
                return spans.Trace(p-Vector3.forward,p+Vector3.forward,out _,out int id) && id==2;
            }
            float reach=x-StreetLantern.HalfHead(broad),rise=StreetLantern.Rise(broad);
            for(int k=0;k<=20;k++){
                float t=k*.05f;
                Check(Hit(reach*(.083f+.917f*t),h-rise+rise*t*t*(3-2*t)),"curved arm");
            }
            Check(Hit(0,h+.2f) && Hit(x,h) && Hit(-.3f,h-rise) && !Hit(x,h-.4f),"finial, head and tail");
            var blast=new List<int>();
            foreach(var p in new[]{foot+Vector3.up*(h+.2f),foot+new Vector3(x+.32f,h,0),foot+new Vector3(-.3f,h-rise,0)}){
                spans.Nearby(p,.07f,blast);
                Check(blast.Count==1 && blast[0]==2 && (spans.Contact(2,p)-p).sqrMagnitude<.001f,"blast contact");
            }
            spans.Remove(2);
            Check(!spans.Broken(1) && !spans.LampPose(0,out _,out _,out _) && !Hit(x,h),"lamp alone");
            spans.Missing=null;
            spans.Remove(1);
            Check(!spans.LampPose(0,out _,out _,out _) && !Hit(x,h),"broken instance");
            spans.Missing=null;
            Check(spans.LampPose(0,out _,out _,out _) && Hit(x,h),"repaired instance");
        }
        // Exercise real worker placement twice. Loading a save on hardware
        // with different instancing support must preserve every damage key.
        static District Street(bool instance){
            var district=new District(new Grid(9327,4742)){InstanceLamps=instance};
            for(int i=0;i<district.Mask.Length;i++)district.Mask[i]=District.Urban;
            for(int z=-80;z<80;z+=8)Deck(district.Roads,z,0,6);
            var road=new Feature{Layer="transportation",Class="primary",Type=2};
            road.Paths.Add(new List<Vector2>{new Vector2(0,-80),new Vector2(0,80)});
            int n=StreetLights.Build(district,new List<Feature>{road});
            var spans=district.RoadIndex;
            Check(n>=4 && spans.InstancedCount==(instance?n:0),"lamp count");
            Check(district.Roads.Triangles==40+(instance?0:n*44),"fallback or instance geometry");
            var channel=typeof(Batch).GetField("sections",System.Reflection.BindingFlags.NonPublic|
                System.Reflection.BindingFlags.Instance);
            var mask=(Vector2[])channel.GetValue(district.Roads);
            var lamps=new HashSet<int>();
            for(int i=0;i<80;i++){
                if(district.Roads.LampGain(i)==0)continue;
                int key=(int)mask[i].y;
                Check(key>20 && key<=spans.Count && spans.IsLamp(key),"street illumination key");
                lamps.Add(key);
            }
            Check(lamps.Count==n,"each lamp has pavement receivers");
            for(int i=80;i<mask.Length;i++)
                Check(lamps.Contains((int)mask[i].x),"baked fixture uses its own damage key");
            return district;
        }
        public static void Run(){
            Fixtures(false);Fixtures(true);
            var baked=Street(false).RoadIndex;
            var shared=Street(true).RoadIndex;
            Check(baked.Count==shared.Count,"instance parity");
            for(int i=1;i<=baked.Count;i++)Check(baked.Key(i)==shared.Key(i),"replay across render paths");
            var roads=Bake();
            var sky=new Vector3(0,12,5);
            var low=new Vector3(0,-3,5);
            Check(roads.Trace(sky,low,out float t,out int span) && span==2 && Mathf.Abs(t-.4f)<.0001f,"nearest stacked deck");
            Check(!roads.Trace(new Vector3(-2,.1f,5),new Vector3(2,-.1f,5),out _,out _,.02f),"normal craft movement");
            Check(roads.Trace(new Vector3(-2,.25f,5),new Vector3(2,-.25f,5),out _,out _,.02f),"downward craft impact");
            Check(roads.Trace(new Vector3(5,4,5),new Vector3(3,4,5),out _,out int mast) && mast==4,"street lamp");
            var blast=new List<int>();
            roads.Nearby(new Vector3(0,6,5),.8f,blast);
            Check(blast.Count==1 && blast[0]==2,"blast separation");
            roads.Remove(2);
            Check(roads.Gap(new Vector3(0,6,5)) && !roads.Gap(new Vector3(0,0,5)),"traffic elevation");
            Check(roads.Trace(sky,low,out _,out span) && span==1 && !roads.Broken(4),"lower road preserved");
            Check(Bake(true).Key(1)==roads.Key(2),"stable replay despite reordered records");
            roads.Remove(1);
            Check(roads.Broken(4) && !roads.Broken(3),"lamp owner and adjacent path");
            Check(!roads.Trace(sky,low,out _,out _),"missing sections no longer hit");
            roads.Missing=null;
            Check(roads.Trace(sky,low,out _,out span) && span==2,"repair");
            Check(roads.Trace(new Vector3(0,1,12),new Vector3(0,-1,12),out _,out span) && span==3,"path");
        }
    }
}
