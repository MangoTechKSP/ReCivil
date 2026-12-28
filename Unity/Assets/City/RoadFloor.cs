using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // A surveyed floor may wrap around a courtyard or several road entrances.
    // Use the roof triangulation as a 2D interior. Its holes are already cut.
    public sealed class RoadFloor {
        [Flags]
        public enum Levels { First=1,Second=2,Third=4,Fourth=8,Pair=First|Second }
        // Use the model's own mitred edges on ramps. A constant envelope
        // across a bend also hides service roads through the inside corner.
        internal sealed class Deck {
            readonly List<Vector2> points=new List<Vector2>();
            readonly List<int> faces=new List<int>();
            readonly List<float> heights=new List<float>();
            void Point(Vector3 p){points.Add(new Vector2(p.x,p.z));heights.Add(p.y);}
            internal void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
                int k=points.Count;
                Point(a);Point(b);Point(c);Point(d);
                faces.Add(k);faces.Add(k+1);faces.Add(k+2);
                faces.Add(k);faces.Add(k+2);faces.Add(k+3);
            }
            internal void Span(Vector3 a,Vector3 b,float width){
                var n=new Vector3(b.z-a.z,0,a.x-b.x).normalized*(width*.5f);
                Quad(a-n,b-n,b+n,a+n);
            }
            internal RoadFloor Build(Vector2 origin,Levels levels=Levels.Pair)=>new RoadFloor(origin,points.ToArray(),faces.ToArray(),levels);
            // Only surveys carrying actual road elevations opt in. Many older
            // exclusions project a plan at y=0 regardless of its storey.
            internal RoadFloor Graded(Vector2 origin,Levels levels=Levels.Pair)=>new RoadFloor(origin,points.ToArray(),faces.ToArray(),levels,heights.ToArray());
        }
        readonly Vector2 low,high,datum;
        readonly float[] elevations;
        readonly Vector2[] points;
        readonly int[] triangles;
        readonly Levels bridgeLevels;
        bool Applies(int level)=>level==0 || (level>0 && level<=4 && ((int)bridgeLevels & (1<<(level-1)))!=0);
        public RoadFloor(Vector2 origin,Vector2[] outline,int[] roof,Levels levels=Levels.Pair):this(origin,outline,roof,levels,null){}
        internal RoadFloor(Vector2 origin,Vector2[] outline,int[] roof,Levels levels,float[] heights){
            datum=origin;
            elevations=heights;
            bridgeLevels=levels;
            points=new Vector2[outline.Length];
            triangles=roof;
            low=high=origin+outline[0];
            for(int i=0;i<points.Length;i++){
                var p=origin+outline[i];
                points[i]=p;
                low=Vector2.Min(low,p);
                high=Vector2.Max(high,p);
            }
        }
        // Project the centre of the road end cap onto the actual deck. If
        // several ramps overlap, choose the closest grade on this level.
        internal bool Contact(Vector2 p,int level,float nominal,out float height,out Vector2 origin){
            origin=datum;
            height=0;
            if(elevations==null || !Applies(level) || !Intersects(p,p))return false;
            float best=float.PositiveInfinity;
            for(int i=0;i<triangles.Length;i+=3){
                int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                var d=p-points[a];var u=points[b]-points[a];var v=points[c]-points[a];
                double area=Cross(u,v);
                if(Math.Abs(area)<1e-9)continue;
                double s=Cross(d,v)/area,t=Cross(u,d)/area;
                if(s< -1e-5 || t< -1e-5 || s+t>1.00001)continue;
                float y=elevations[a]+(float)s*(elevations[b]-elevations[a])+(float)t*(elevations[c]-elevations[a]);
                float error=Math.Abs(y-nominal);
                if(error<best){best=error;height=y;}
            }
            return best<float.PositiveInfinity;
        }
        bool Intersects(Vector2 min,Vector2 max){
            return low.x<=max.x && low.y<=max.y && high.x>=min.x && high.y>=min.y;
        }
        // Clip against the three directed edges using double precision, then
        // merge all intervals. A diagonal is not an entrance to the building.
        static double Cross(Vector2 a,Vector2 b)=>a.x*(double)b.y-a.y*(double)b.x;
        static bool Edge(Vector2 a,Vector2 b,Vector2 start,Vector2 d,double sign,ref double lo,ref double hi){
            var e=b-a;
            double p=sign*Cross(e,start-a),s=sign*Cross(e,d);
            if(Math.Abs(s)<1e-10)return p>=0;
            double t=-p/s;
            if(s>0)lo=Math.Max(lo,t);else hi=Math.Min(hi,t);
            return hi>lo;
        }
        void Cut(Vector2 a,Vector2 b,float margin,List<Vector2> spans){
            if(!Intersects(Vector2.Min(a,b),Vector2.Max(a,b)))return;
            var d=b-a;
            float length=d.magnitude;
            if(length<.001f)return;
            float extra=Mathf.Min(margin/length,1);
            for(int i=0;i<triangles.Length;i+=3){
                var u=points[triangles[i]];
                var v=points[triangles[i+1]];
                var w=points[triangles[i+2]];
                double area=Cross(v-u,w-u);
                if(Math.Abs(area)<1e-9)continue;
                double sign=area>0?1:-1,lo=0,hi=1;
                if(!Edge(u,v,a,d,sign,ref lo,ref hi) ||
                   !Edge(v,w,a,d,sign,ref lo,ref hi) ||
                   !Edge(w,u,a,d,sign,ref lo,ref hi))continue;
                if((hi-lo)*length<.001)continue;
                spans.Add(new Vector2(Math.Max(0,(float)lo-extra),Math.Min(1,(float)hi+extra)));
            }
        }
        static readonly Comparison<Vector2> ByStart=(p,q)=>p.x.CompareTo(q.x);
        // Preserve the input lists outside the cut. Keep road metadata and
        // path orientation so traffic, lamps and markings use the same runs.
        public static List<List<Vector2>> Trim(List<List<Vector2>> paths,List<RoadFloor> floors,float margin,int bridgeLevel=0){
            List<List<Vector2>> output=null;
            List<Vector2> spans=null;
            for(int k=0;k<paths.Count;k++){
                var path=paths[k];
                if(path.Count<2){output?.Add(path);continue;}
                Vector2 min=path[0],max=min;
                foreach(var p in path){min=Vector2.Min(min,p);max=Vector2.Max(max,p);}
                bool nearby=false;
                foreach(var f in floors)if(f.Applies(bridgeLevel) && f.Intersects(min,max)){nearby=true;break;}
                if(!nearby){output?.Add(path);continue;}
                if(spans==null)spans=new List<Vector2>();
                List<Vector2> run=null;
                for(int j=1;j<path.Count;j++){
                    var a=path[j-1];var b=path[j];
                    spans.Clear();
                    foreach(var f in floors)if(f.Applies(bridgeLevel))f.Cut(a,b,margin,spans);
                    if(spans.Count==0){
                        if(run!=null){
                            if(run.Count==0)run.Add(a);
                            run.Add(b);
                        }
                        continue;
                    }
                    if(output==null)output=paths.GetRange(0,k);
                    if(run==null)run=path.GetRange(0,j);
                    spans.Sort(ByStart);
                    float cursor=0;
                    foreach(var span in spans){
                        if(span.x>cursor+1e-6f){
                            if(run.Count==0)run.Add(Vector2.Lerp(a,b,cursor));
                            run.Add(Vector2.Lerp(a,b,span.x));
                        }
                        if(run.Count>=2)output.Add(run);
                        if(run.Count>0)run=new List<Vector2>();
                        cursor=Math.Max(cursor,span.y);
                        if(cursor>=1)break;
                    }
                    if(cursor<1){
                        run.Add(Vector2.Lerp(a,b,cursor));
                        run.Add(b);
                    }
                }
                if(run==null)output?.Add(path);
                else if(run.Count>=2)output.Add(run);
            }
            return output??paths;
        }
    }
}
