using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // East / north metres from the mounting point. A facility may need a
    // narrower second footprint behind its main apron for the service house.
    public sealed class PadGrade {
        public struct Slab {
            public readonly float West,East,South,North;
            public Slab(float west,float east,float south,float north){
                West=west;East=east;South=south;North=north;
            }
            public Grid.Clearance Reserve(Vector2 centre,float margin,bool allowsBeds=false){
                float x=(West+East)*.5f;
                return new Grid.Clearance(centre+new Vector2(x,South-margin),
                    centre+new Vector2(x,North+margin),East-West+2*margin,allowsBeds);
            }
        }
        public static Slab[] Layout(string id,PadFamily family){
            if(family==PadFamily.Electron)return new[]{new Slab(-18,18,-20.5f,20.5f)};
            var apron=new Slab(-41,41,-37.5f,37.5f);
            switch(id){
                case "XSLC2":return new[]{apron,new Slab(-13,13,-66,-37.5f)};
                case "CSGELA4":return new[]{apron,new Slab(-28,28,-87,-37.5f)};
                case "Vost1S":return new[]{apron,new Slab(-21,21,-65,-37.5f)};
                case "KSC39A":return new[]{
                    new Slab(-58,80,-73,67),
                    new Slab(-19,61,-272,-69),
                    new Slab(-1,35,-435,-268),
                    new Slab(72,83,38,111),
                    new Slab(73,135,96,121),
                    new Slab(-100,-82,18,29)};
                case "KSC39B":return new[]{
                    new Slab(-63,74,-58,121),
                    new Slab(-25,55,-283,-53),
                    new Slab(-98,-76,-119,-96),
                    new Slab(-140,-116,66,91),
                    new Slab(130,151,39,61),
                    new Slab(67,132,72,141),
                    new Slab(-106,-86,34,49),
                    new Slab(91,108,35,51)};
                case "CCS40":return new[]{
                    new Slab(-72,63,-48,59),
                    new Slab(-27,39,-165,-22),
                    new Slab(23,94,-28,6),
                    new Slab(-47,-25,-68,-45),
                    new Slab(-23,-2,54,77),
                    new Slab(54,77,41,64),
                    new Slab(31,53,-83,-59),
                    new Slab(-73,-40,-79,-69),
                    new Slab(45,130,-111,-50),
                    new Slab(-4,14,95,114)};
                case "CCS41":return new[]{
                    new Slab(-69,65,-48,59),
                    new Slab(-26,39,-132,-22),
                    new Slab(28,78,-21,9),
                    new Slab(-45,-23,-67,-44),
                    new Slab(-22,0,51,75),
                    new Slab(55,77,40,63),
                    new Slab(32,54,-81,-59),
                    new Slab(-99,-52,-98,-33),
                    new Slab(-69,-14,63,118),
                    new Slab(76,111,-92,-58),
                    new Slab(109,136,65,94),
                    new Slab(-77,-57,32,56)};
                case "SDSCSLP":return new[]{apron,new Slab(-6,6,37.5f,47)};
                case "VAFB4E":return new[]{new Slab(-95,41,-83,61)};
                default:return new[]{apron};
            }
        }
        public readonly Slab[] Slabs;
        readonly Vector2[] probes;
        public int Count=>probes.Length;
        public int Completed {get;private set;}
        public double Highest {get;private set;}=double.NegativeInfinity;
        public double Lowest {get;private set;}=double.PositiveInfinity;
        public double Level=>Highest+.18;
        public bool Ready=>Completed==Count;
        public PadGrade(Slab[] slabs){
            Slabs=slabs;
            var points=new List<Vector2>{Vector2.zero};
            foreach(var s in slabs){
                int cols=Mathf.Clamp(Mathf.CeilToInt((s.East-s.West)/13),2,12);
                int rows=Mathf.Clamp(Mathf.CeilToInt((s.North-s.South)/13),2,12);
                for(int j=0;j<=rows;j++)for(int i=0;i<=cols;i++){
                    var p=new Vector2(Mathf.Lerp(s.West,s.East,(float)i/cols),Mathf.Lerp(s.South,s.North,(float)j/rows));
                    if(p.sqrMagnitude>.0001f)points.Add(p);
                }
            }
            probes=points.ToArray();
        }
        public bool Advance(ref int budget,Func<Vector2,double> sample){
            while(!Ready && budget>0){
                var p=probes[Completed];budget--;
                var y=sample(p);
                if(!(y>=-50 && y<9000))return false;
                Highest=Math.Max(Highest,y);Lowest=Math.Min(Lowest,y);
                Completed++;
            }
            return Ready;
        }
        public void Foundation(Batch batch,bool far){
            if(!Ready || Highest-Lowest<1.1)return;
            new RetainingWall(batch,Slabs,(float)(Lowest-Level)-1,far);
        }
        // The original apron remains flat. The buried course and battered toe
        // close gaps on the downhill side. No edits to the planet's terrain.
        sealed class RetainingWall:Form {
            internal RetainingWall(Batch b,Slab[] slabs,float low,bool far):base(b,Vector3.zero){
                foreach(var s in slabs){
                    float w=s.East-s.West,d=s.North-s.South;
                    float x=(s.West+s.East)*.5f,z=(s.South+s.North)*.5f;
                    float toe=Mathf.Clamp(-low*.22f,.7f,4.5f);
                    Loft(Rect(w+2*toe,d+2*toe,low,x,z),Rect(w+.15f,d+.15f,-.08f,x,z),0x817e72,43,false);
                    Box(w+.33f,d+.33f,-.22f,-.035f,0x98958a,43,x,z);
                    if(far)continue;
                    int courses=Mathf.Min(8,(int)(-low/2.25f));
                    for(int i=1;i<=courses;i++){
                        float t=i/(courses+1f),y=Mathf.Lerp(-.08f,low,t),extra=.35f+2*toe*t;
                        Box(w+extra,d+extra,y-.12f,y,0x736e61,43,x,z);
                    }
                }
            }
        }
    }
}
