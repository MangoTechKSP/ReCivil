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
        public static void Run(){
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
