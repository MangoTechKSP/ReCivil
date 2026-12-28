using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Bridge layers describe crossing order. Fit the connected approaches
    // to the surveyed elevation of each terminal deck.
    // The graph is temporary. Renderers and drivers share sampled lifts.
    internal sealed class BridgeGrade {
        readonly Vector2 start,axis;
        readonly float[] samples;
        readonly bool pinA,pinB;
        BridgeGrade(Vector2 a,Vector2 b,float[] lift,bool first,bool last){
            pinA=first;pinB=last;
            start=a;
            axis=(b-a)*((lift.Length-1)/(b-a).sqrMagnitude);
            samples=lift;
        }
        internal float At(Vector2 p){
            // District overlaps adjoining road quads slightly. Continue the
            // gradient across that overlap except at a pinned junction.
            float t=Vector2.Dot(p-start,axis);
            int end=samples.Length-1;
            if(t<=0 && pinA)return samples[0];
            if(t>=end && pinB)return samples[end];
            int i=Mathf.Clamp((int)t,0,end-1);
            return samples[i]+(samples[i+1]-samples[i])*Mathf.Clamp(t-i,-1,2);
        }

        // Short motorway links and road-class changes often split one
        // approach over several features. Follow their shared nodes, never
        // nearby parallel lanes, the road below, or another bridge level.
        const float Reach=160;
        sealed class Node {
            internal Vector2 P;
            internal readonly List<Node> Edges=new List<Node>(2);
            internal float Lift,Weight,Influence,Distance,Pin;
            internal int Visit;
            internal bool Fixed;
            internal Node(Vector2 p){P=p;}
            internal void Join(Node other){
                if(other==this)return;
                Edges.Add(other);
                other.Edges.Add(this);
            }
            internal float Height(float nominal){
                if(Fixed)return Pin;
                return Weight>0?Mathf.Lerp(nominal,Lift/Weight,Influence):nominal;
            }
        }
        sealed class Run {
            internal int Index;
            internal List<Vector2> Path;
            internal Node[][] Segments;
            internal float Nominal;
        }
        static long Key(Vector2 p,int level){
            // Same quarter-metre tolerance as the directed traffic graph.
            long x=Mathf.RoundToInt(p.x*4),y=Mathf.RoundToInt(p.y*4);
            return ((long)level<<56)|((x&0xfffffff)<<28)|(y&0xfffffff);
        }
        static bool Eligible(Feature f)=>f.Layer=="transportation" && f.Bridge=="bridge" &&
            f.Level>=0 && f.Level<=4 && f.Sub!="steps" && District.Width(f.Class)>0;

        internal static void Prepare(Grid grid,List<Feature> data,List<RoadFloor> floors){
            var nodes=new Dictionary<long,Node>();
            var pins=new List<Node>();
            int levels=0;
            Vector2 low=Vector2.zero,high=Vector2.zero;
            float half=grid.Size*.5f;
            Node Vertex(Vector2 p,int level){
                long key=Key(p,level);
                if(!nodes.TryGetValue(key,out var n))nodes.Add(key,n=new Node(p));
                return n;
            }
            void Pin(Vector2 p,Vector2 other,int level,float width){
                var dir=(p-other).normalized;
                var contact=p+dir*(District.RoadExtension(width)+.015f);
                float normal=level*5.5f+.22f+width*.012f;
                foreach(var floor in floors){
                    if(!floor.Contact(contact,level,normal,out float y,out var datum))continue;
                    // The apron is tangent to the planet at the terminal.
                    // Express that plane in the road tile's frame, including
                    // the case where the datum is outside its sample grid.
                    float lift=y+.15f;
                    if(grid.DeckHeight(datum,out var ground))
                        lift+=ground-grid.H(contact)+Vector2.Dot(datum,datum-contact)/(float)Grid.R;
                    var n=Vertex(p,level);
                    if(!n.Fixed){
                        if(pins.Count==0)low=high=p;
                        low=Vector2.Min(low,p);high=Vector2.Max(high,p);
                        levels|=1<<level;
                        n.Fixed=true;
                        n.Pin=Math.Max(.08f,lift);
                        pins.Add(n);
                    }
                    break;
                }
            }
            foreach(var f in data)if(Eligible(f)){
                int level=Math.Max(1,f.Level);
                float width=District.Width(f.Class);
                foreach(var path in f.Paths){
                    int end=path.Count-1;
                    if(end<1)continue;
                    Pin(path[0],path[1],level,width);
                    Pin(path[end],path[end-1],level,width);
                }
            }
            if(pins.Count==0)return;
            low-=Vector2.one*Reach;high+=Vector2.one*Reach;
            var runs=new List<Run>();
            for(int i=0;i<data.Count;i++){
                var f=data[i];
                if(!Eligible(f))continue;
                int level=Math.Max(1,f.Level);
                if((levels&(1<<level))==0)continue;
                foreach(var path in f.Paths){
                    Node[][] segments=null;
                    for(int j=1;j<path.Count;j++){
                        Vector2 a=path[j-1],b=path[j];
                        if(Math.Max(a.x,b.x)<low.x || Math.Min(a.x,b.x)>high.x ||
                           Math.Max(a.y,b.y)<low.y || Math.Min(a.y,b.y)>high.y)continue;
                        float length=(b-a).magnitude;
                        if(length<.01f)continue;
                        if(segments==null)segments=new Node[path.Count][];
                        int parts=Mathf.Clamp(Mathf.CeilToInt(length/12),1,256);
                        var chain=segments[j]=new Node[parts+1];
                        chain[0]=Vertex(a,level);
                        for(int k=1;k<=parts;k++){
                            chain[k]=k==parts?Vertex(b,level):new Node(Vector2.Lerp(a,b,k/(float)parts));
                            chain[k-1].Join(chain[k]);
                        }
                    }
                    if(segments!=null)runs.Add(new Run{Index=i,Path=path,Segments=segments,
                        Nominal=level*5.5f+.22f+District.Width(f.Class)*.012f});
                }
            }
            var queue=new Queue<Node>();
            var reached=new List<Node>();
            // Spread a pin only along its own bridge for a bounded distance.
            // Distance weighting blends two nearby deck ends without a step.
            void Spread(Node pin,int visit){
                reached.Clear();reached.Add(pin);
                pin.Visit=visit;pin.Distance=0;
                queue.Enqueue(pin);
                while(queue.Count>0){
                    var n=queue.Dequeue();
                    foreach(var next in n.Edges){
                        if(next.Fixed)continue;
                        float d=n.Distance+(next.P-n.P).magnitude;
                        if(d>=Reach || next.Visit==visit && next.Distance<=d)continue;
                        if(next.Visit!=visit)reached.Add(next);
                        next.Distance=d;next.Visit=visit;
                        queue.Enqueue(next);
                    }
                }
                float edge=Math.Max(1,half-Math.Max(Math.Abs(pin.P.x),Math.Abs(pin.P.y)));
                foreach(var n in reached){
                    float t=1-Mathf.SmoothStep(0,1,n.Distance/Reach);
                    // Adjacent tiles may have no survey cut in their source.
                    float room=half-Math.Max(Math.Abs(n.P.x),Math.Abs(n.P.y));
                    t*=Mathf.Clamp01(room/Math.Min(Reach,edge));
                    float w=t/Math.Max(.01f,n.Distance);
                    n.Weight+=w;n.Lift+=pin.Pin*w;n.Influence=Math.Min(1,t+n.Influence);
                }
            }
            for(int i=0;i<pins.Count;i++)Spread(pins[i],i+1);
            // If a short approach really ends on a mapped surface road,
            // preserve that junction without changing the ground network.
            int surveyed=pins.Count;
            void Surface(Vector2 p,float lift){
                for(int level=1;level<=4;level++){
                    if((levels&(1<<level))==0 || !nodes.TryGetValue(Key(p,level),out var n))continue;
                    if(n.Fixed || n.Weight==0 || n.Edges.Count!=1)continue;
                    n.Fixed=true;n.Pin=lift;pins.Add(n);
                }
            }
            foreach(var f in data)if(f.Layer=="transportation" && f.Level==0 && f.Bridge!="bridge" &&
                f.Bridge!="tunnel" && District.Width(f.Class)>=3){
                float lift=.22f+District.Width(f.Class)*.012f;
                foreach(var path in f.Paths)if(path.Count>1){
                    Surface(path[0],lift);Surface(path[path.Count-1],lift);
                }
            }
            for(int i=surveyed;i<pins.Count;i++)Spread(pins[i],i+1);
            int last=-1;
            foreach(var r in runs){
                BridgeGrade[] grades=null;
                for(int j=1;j<r.Segments.Length;j++){
                    var chain=r.Segments[j];
                    if(chain==null)continue;
                    bool adjusted=false;
                    foreach(var n in chain)if(n.Weight>0 || n.Fixed){adjusted=true;break;}
                    if(!adjusted)continue;
                    var values=new float[chain.Length];
                    for(int k=0;k<values.Length;k++)values[k]=chain[k].Height(r.Nominal);
                    if(grades==null)grades=new BridgeGrade[r.Path.Count];
                    grades[j]=new BridgeGrade(r.Path[j-1],r.Path[j],values,chain[0].Fixed,chain[chain.Length-1].Fixed);
                }
                if(grades==null)continue;
                if(r.Index!=last){
                    data[r.Index]=data[r.Index].WithGrades();
                    last=r.Index;
                }
                data[r.Index].Grades[r.Path]=grades;
            }
        }
    }
}
