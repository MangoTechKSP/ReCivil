using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // East / north metres from the mounting point. A facility may need a
    // narrower second footprint behind its main apron for the service house.
    public sealed class PadGrade {
        public struct Slab {
            public readonly float West,East,South,North;
            internal readonly bool Terraced;
            public Slab(float west,float east,float south,float north):this(west,east,south,north,false){}
            internal Slab(float west,float east,float south,float north,bool terraced){
                Terraced=terraced;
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
                case "XSLC2":return new[]{new Slab(-41,41,-37.5f,37.5f,true),new Slab(-13,13,-66,-37.5f)};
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
        readonly List<Vector2> probes;
        Vector2 summit;
        float step;
        public int Count=>probes.Count;
        public int Completed {get;private set;}
        public double Highest {get;private set;}=double.NegativeInfinity;
        public double Lowest {get;private set;}=double.PositiveInfinity;
        public double Level=>Highest+.18;
        public bool Ready=>Completed==Count;
        public PadGrade(Slab[] slabs):this(slabs,false){}
        public PadGrade(Slab[] slabs,bool refineSummit){
            if(refineSummit)step=6.25f;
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
            probes=points;
        }
        // A coarse survey can straddle a narrow ridge at Xichang. Refine
        // inside the real slabs around the highest reading, in the same
        // per-frame budget. Flat sites need no extra samples.
        void Refine(){
            if(step<.78f || Highest-Lowest<1.1)return;
            for(int z=-1;z<=1;z++)for(int x=-1;x<=1;x++){
                if(x==0 && z==0)continue;
                var p=summit+new Vector2(x*step,z*step);
                foreach(var s in Slabs){
                    if(p.x<s.West || p.x>s.East || p.y<s.South || p.y>s.North)continue;
                    probes.Add(p);break;
                }
            }
            step*=.5f;
        }
        public bool Advance(ref int budget,Func<Vector2,double> sample){
            while(!Ready && budget>0){
                var p=probes[Completed];budget--;
                var y=sample(p);
                if(!(y>=-50 && y<9000))return false;
                if(y>Highest){Highest=y;summit=p;}
                Lowest=Math.Min(Lowest,y);
                Completed++;
                if(Ready && step>0)Refine();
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
                if(slabs.Length==2 && slabs[0].Terraced && low<=-4.4f){
                    Hillside(slabs[0],slabs[1],low,far);return;
                }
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
            // Follow the union of the apron and the narrower rollback slab.
            // The downhill fill is a visual approximation to a terraced bank.
            // All grades, terrain samples and scenery reservations stay fixed.
            void Hillside(Slab pad,Slab tail,float low,bool far){
                Vector3[] RingAt(float y,float r){
                    return new[]{
                        V(pad.West-r,y,pad.North+r),V(pad.East+r,y,pad.North+r),
                        V(pad.East+r,y,pad.South-r),V(tail.East+r,y,pad.South-r),
                        V(tail.East+r,y,tail.South-r),V(tail.West-r,y,tail.South-r),
                        V(tail.West-r,y,pad.South-r),V(pad.West-r,y,pad.South-r)};
                }
                var last=RingAt(-.035f,-.36f);
                void Course(float y,float r,int colour,int style=43){
                    var edge=RingAt(y,r);
                    Loft(edge,last,colour,style,false);
                    last=edge;
                }
                float toe=Mathf.Min(-low*.22f,4.5f),cap=Mathf.Min(-low*.22f,1.92f);
                Course(-.035f,.16f,0xaba89b);
                Course(-.28f,.16f,0x857e70);
                Course(-cap,.21f,0x999487);
                int n=Mathf.Clamp(Mathf.CeilToInt((-low-cap)/10.6f),1,6);
                float rise=(-low-cap)/n,run=(toe-.21f)/n;
                for(int tier=0;tier<n;tier++){
                    float y=-cap-rise*tier,r=.21f+run*tier;
                    // Concrete catch drain, cut slope and planted toe.
                    Course(y-.035f,r+run*.33f,0x737168);
                    Course(y-.41f,r+run*.33f,0xa39c88);
                    var top=last;
                    float pitch=rise-Mathf.Min(rise*.23f,run*.68f);
                    Course(y-pitch,r+run*.47f,tier==0?0x86836e:0x727454,38);
                    if(!far)BankLining(last,top);
                    Course(y-rise,r+run,0x687049,38);
                }
                // On steep ground the outer toe can be below every survey
                // point on the slab. Continue the face into the hillside.
                Course(low-toe*1.25f,toe,0x6c6955,38);
            }
            void BankLining(Vector3[] bottom,Vector3[] top){
                for(int i=0;i<top.Length;i++){
                    int j=(i+1)%top.Length;
                    var side=top[j]-top[i];
                    var u=side.normalized;
                    var outwards=Vector3.Cross(u,Vector3.up);
                    int bays=Mathf.Max(2,Mathf.RoundToInt(side.magnitude/7.7f));
                    // Raised concrete frame on the pitched face. Leave the
                    // corners unlined so adjacent runs never overlap.
                    for(int k=0;k<bays;k++){
                        float a=(k+.055f)/bays,b=(k+.945f)/bays;
                        var p=Vector3.Lerp(bottom[i],bottom[j],a)+outwards*.022f;
                        var q=Vector3.Lerp(bottom[i],bottom[j],b)+outwards*.022f;
                        var v=Vector3.Lerp(top[i],top[j],a)+outwards*.022f;
                        var w=Vector3.Lerp(top[i],top[j],b)+outwards*.022f;
                        var width=u*.132f;
                        Quad(p-width,p+width,w+width,w-width,0x999785,43);
                        var d=outwards*.012f;
                        Quad(q-width+d,q+width+d,v+width+d,v-width+d,0x999785,43);
                        // Weep opening on the lower edge, between the ribs.
                        var c=(p+q)*.5f+d;var lip=u*.22f;
                        var high=Vector3.Lerp(c,(v+w)*.5f+d,.067f);
                        Quad(c-lip,c+lip,high+lip,high-lip,0x393c35,41);
                    }
                }
            }
        }
    }
}
