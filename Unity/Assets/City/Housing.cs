using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Compact broad phase in the east/north tile frame. No collider per streamed house.
    public sealed class Lot {
        public LandmarkShell Shell;
        public int Id,Style,Wall,Roof,Stamp,Last;
        public float Base,Floor,Top,Area;
        internal float LoadArea;
        internal float? LocalFloor;
        public Vector2 Min,Max;
        public Vector2[][] Rings;
        public Vector2 Centre=>(Min+Max)*.5f;
        static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        public float DistanceSquared(Vector3 p){
            float x=p.x-Mathf.Clamp(p.x,Min.x,Max.x);
            float y=p.y-Mathf.Clamp(p.y,Floor,Top);
            float z=p.z-Mathf.Clamp(p.z,Min.y,Max.y);
            return x*x+y*y+z*z;
        }
        public bool InRange(Vector3 p,float radius,out Vector3 point){
            point=p;
            if(!(radius>=0) || DistanceSquared(p)>radius*radius)return false;
            if(Shell==null && Contains(new Vector2(p.x,p.z))){
                point.y=Mathf.Clamp(p.y,Mathf.Max(Base,Floor),Top);
                return (p-point).sqrMagnitude<=radius*radius;
            }
            return CollapseReach.Front(this,p,radius+.001f,out point) &&
                   (p-point).sqrMagnitude<=radius*radius;
        }
        public bool Contains(Vector2 p) {
            bool inside=false;
            foreach(var r in Rings) {
                var a=r[r.Length-1];
                foreach(var b in r){
                    if((a.y>p.y)!=(b.y>p.y) && p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
                    a=b;
                }
            }
            return inside;
        }
        // Clip to the roof and foundation first. Then sweep the complete segment against
        // every facade (including inner courtyards). Fast crossings do not skip thin walls.
        public bool Sweep(Vector3 from,Vector3 to,out float t){
            if(Shell!=null)return Shell.Sweep(from,to,out t);
            t=2;
            float bottom=Mathf.Max(Floor,Base-.25f);
            float y=to.y-from.y,lo=0,hi=1;
            if(Mathf.Abs(y)<.00001f) {if(from.y<bottom || from.y>Top)return false;}
            else {
                float a=(bottom-from.y)/y,b=(Top-from.y)/y;
                lo=Mathf.Max(0,Mathf.Min(a,b));hi=Mathf.Min(1,Mathf.Max(a,b));
                if(hi<lo)return false;
            }
            Vector2 p=new Vector2(from.x,from.z),d=new Vector2(to.x-from.x,to.z-from.z);
            if(Contains(p+lo*d)){t=lo;return true;}
            foreach(var ring in Rings){
                Vector2 a=ring[ring.Length-1];
                foreach(var b in ring){
                    var e=b-a;float c=Cross(d,e);
                    if(Mathf.Abs(c)>1e-7f){
                        float s=Cross(a-p,e)/c,u=Cross(a-p,d)/c;
                        if(s>=lo && s<=hi && u>=0 && u<=1 && s<t)t=s;
                    }
                    a=b;
                }
            }
            return t<=1;
        }
    }
    public sealed class Housing {
        const int N=22;
        readonly List<Lot>[] buckets=new List<Lot>[N*N];
        readonly float factor;
        int serial;
        public readonly List<Lot> All=new List<Lot>();
        public float Reach {get;private set;}
        public Lot ProximitySite {get;private set;}
        public bool AircraftNearby(Vector3 centre,bool airbornePlane,out Vector3 contact){
            const float radius=500;
            contact=centre;
            var lot=ProximitySite;
            if(!airbornePlane || lot==null || lot.DistanceSquared(centre)>radius*radius)return false;
            // Closest uses a strict cut-off. Check the inclusive boundary
            // against the surface itself, including height and courtyard gaps.
            return lot.Shell.Closest(centre,radius+.001f,out contact) &&
                (contact-centre).sqrMagnitude<=radius*radius;
        }
        public Housing(float size){factor=N/size;Reach=size*.5f;}
        public int AddLandmark(LandmarkShell shell,float ground){
            var low=shell.Extent.min;
            var high=shell.Extent.max;
            var min=new Vector2(low.x,low.z);
            var max=new Vector2(high.x,high.z);
            var outline=new List<Vector2>{min,new Vector2(min.x,max.y),max,new Vector2(max.x,min.y)};
            float area=Mathf.Max(1,(max.x-min.x)*(max.y-min.y));
            int id=Add(new List<List<Vector2>>{outline},min,max,low.y,high.y,
                Mathf.Min(ground,high.y-.1f),area,0x97a1ab,0x787878,3);
            var lot=All[id-1];
            lot.Shell=shell;lot.LoadArea=shell.LoadArea(lot.Base,area);
            int stamp=131;
            foreach(char c in shell.Name)stamp=unchecked(31*stamp+c);
            lot.Stamp=stamp;
            if(shell.Name=="Yasukuni")ProximitySite=lot;
            Reach=Mathf.Max(Reach,Mathf.Max(-min.x,Mathf.Max(-min.y,Mathf.Max(max.x,max.y))));
            return id;
        }
        int Cell(float x)=>Mathf.Clamp((int)(x*factor+N*.5f),0,N-1);
        // Look up a supporting lower volume using the same spatial index as collisions.
        // A narrow tower can sit inside a wider podium, or cantilever beyond it.
        internal bool Supported(List<List<Vector2>> paths,Vector2 min,Vector2 max,float floor,float ground){
            bool At(Vector2 p){
                var list=buckets[Cell(p.x)+Cell(p.y)*N];
                if(list==null)return false;
                foreach(var lot in list){
                    if(lot.Shell!=null || lot.Floor>=floor-.5f || lot.Top<floor-.75f ||
                        lot.Top<=ground || p.x<=lot.Min.x || p.x>=lot.Max.x || p.y<=lot.Min.y || p.y>=lot.Max.y)continue;
                    if(lot.Contains(p))return true;
                }
                return false;
            }
            Vector2 centre=(min+max)*.5f;
            if(At(centre))return true;
            var ring=paths[0];
            for(int i=0;i<ring.Count;i+=Math.Max(1,ring.Count/12))
                if(At(Vector2.Lerp(ring[i],centre,.12f)))return true;
            return false;
        }
        public int Add(List<List<Vector2>> paths,Vector2 min,Vector2 max,float floor,float top,float foundation,float area,int wall,int roof,int style){
            return Add(paths,min,max,floor,top,foundation,area,wall,roof,style,null,out _);
        }
        // Use the source height for parcels. Adding terrain and then subtracting
        // it can move a half-metre tie across the rounding boundary on reload.
        internal int Add(List<List<Vector2>> paths,Vector2 min,Vector2 max,float floor,float top,float foundation,float area,int wall,int roof,int style,float? sourceHeight,out int detailStamp){
            if(All.Count>=65534)throw new InvalidOperationException("House index budget");
            var l=new Lot{Id=All.Count+1,Min=min,Max=max,Floor=floor,Top=top,Base=foundation,Area=area,Wall=wall,Roof=roof,
                Style=style,Rings=new Vector2[paths.Count][]};
            for(int i=0;i<paths.Count;i++)l.Rings[i]=paths[i].ToArray();
            unchecked {
                int key=17;
                foreach(var p in paths[0])key=(key*31+Mathf.RoundToInt(p.x*4))*31+Mathf.RoundToInt(p.y*4);
                int metres=Mathf.RoundToInt(sourceHeight??(top-foundation));
                // Window details use the original seed, including its high bits.
                detailStamp=l.Stamp=key*31+metres;
                // Keep half-metre parcels separate from the integer and the
                // opposite tie, even if a sibling is absent at this detail.
                // Heights are below 1100 m. Preserve the low 11 detail bits.
                if(sourceHeight.HasValue && Mathf.Abs(sourceHeight.Value-metres)==.5f)
                    l.Stamp+=sourceHeight.Value<metres?2048:4096;
            }
            All.Add(l);
            int endX=Cell(max.x),endY=Cell(max.y);
            for(int j=Cell(min.y);j<=endY;j++)for(int i=Cell(min.x);i<=endX;i++){
                int k=i+j*N;
                if(buckets[k]==null)buckets[k]=new List<Lot>();
                buckets[k].Add(l);
            }
            return l.Id;
        }
        public void Nearby(Vector3 local,float range,bool ordinary,List<Lot> hits){
            serial++;
            int x1=Cell(local.x+range),z1=Cell(local.z+range);
            for(int j=Cell(local.z-range);j<=z1;j++)for(int i=Cell(local.x-range);i<=x1;i++){
                var list=buckets[i+j*N];
                if(list==null)continue;
                foreach(var lot in list){
                    if(lot.Last==serial || (!ordinary && lot.Shell==null))continue;
                    lot.Last=serial;
                    if(lot.DistanceSquared(local)<=range*range)hits.Add(lot);
                }
            }
        }
        public Lot First(Vector3 a,Vector3 b,HashSet<int> gone,out float fraction,bool ordinary=true){
            fraction=2;
            float x0=Mathf.Min(a.x,b.x),x1=Mathf.Max(a.x,b.x),z0=Mathf.Min(a.z,b.z),z1=Mathf.Max(a.z,b.z);
            float y0=Mathf.Min(a.y,b.y),y1=Mathf.Max(a.y,b.y);
            Lot result=null;serial++;
            int endX=Cell(x1),endY=Cell(z1);
            for(int j=Cell(z0);j<=endY;j++)for(int i=Cell(x0);i<=endX;i++){
                var list=buckets[i+j*N];if(list==null)continue;
                foreach(var lot in list){
                    if(lot.Last==serial || (!ordinary && lot.Shell==null))continue;
                    lot.Last=serial;
                    if(lot.Min.x>x1 || lot.Max.x<x0 || lot.Min.y>z1 || lot.Max.y<z0 || lot.Top<y0 || lot.Floor>y1 || (gone!=null && gone.Contains(lot.Stamp)))continue;
                    if(lot.Sweep(a,b,out var t) && t<fraction){fraction=t;result=lot;}
                }
            }
            return result;
        }
    }
}
