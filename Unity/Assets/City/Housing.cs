using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Render batches contain many corners shared between neighbouring faces.
    // Keep the original float positions once per group. 48 independent
    // triangles need at most 144 distinct vertices, so a byte always suffices.
    // Only the fitted lots retain the shared arrays after upload.
    internal sealed class FixtureMesh {
        const int Size=48;
        struct Group {
            internal Bounds Box;
            internal int Vertex;
        }
        sealed class Streams {
            internal readonly Group[] Groups;
            internal readonly byte[] Corners;
            internal Vector3[] Points;
            internal Streams(int count,int triangles){
                Groups=new Group[count];
                Corners=new byte[triangles*3];
            }
        }
        readonly Streams data;
        readonly int groupStart,cornerStart,triangles;
        internal readonly Bounds Extent;
        FixtureMesh(Streams arrays,int group,int corner,int count,Bounds extent){
            data=arrays;groupStart=group;cornerStart=corner;triangles=count;Extent=extent;
        }

        // Hashing only chooses the first probe. Match the actual components,
        // never Unity's approximate Vector3 equality or a rounded position.
        static int Slot(Vector3 p){
            unchecked {
                uint hash=(uint)((p.x.GetHashCode()*397^p.y.GetHashCode())*397^p.z.GetHashCode());
                return (int)((hash^(hash>>16))*2654435769u>>24);
            }
        }
        internal static void Build(List<Lot> lots,Batch batch){
            int total=batch.Triangles;
            if(total==0)return;
            // Reverse links keep the original triangle order even if the
            // builder returns to an earlier owner after an intervening run.
            var head=new int[lots.Count];
            var count=new int[lots.Count];
            var next=new int[total];
            int groups=0,valid=0;
            for(int i=total-1;i>=0;i--){
                int key=(int)batch.SurfaceSeed(batch.Index(i*3))-1;
                if(key<0 || key>=lots.Count)continue;
                next[i]=head[key];head[key]=i+1;
                if((count[key]++ % Size)==0)groups++;
                valid++;
            }
            if(valid==0)return;
            var arrays=new Streams(groups,valid);
            // Keep only source offsets until the exact point count is known.
            // Scratch is shared across owners and never retained by a lot.
            var ids=new int[valid*3];
            var slots=new int[256];
            var points=batch.V;
            int vertices=0,corner=0,group=0;
            for(int owner=0;owner<lots.Count;owner++){
                if(count[owner]==0)continue;
                int first=group,start=corner,triangle=head[owner]-1;
                var extent=new Bounds();
                for(int n=0;n<count[owner];n+=Size){
                    int origin=vertices;
                    int end=corner+3*Math.Min(Size,count[owner]-n);
                    var low=points[batch.Index(triangle*3)];var high=low;
                    while(corner<end){
                        for(int j=0;j<3;j++){
                            int id=batch.Index(triangle*3+j);
                            var p=points[id];
                            int slot=Slot(p),at;
                            // Entries older than this group are vacant. A group
                            // cannot fill the table even with no shared points.
                            while((at=slots[slot]-1)>=origin){
                                int saved=ids[at];
                                if(saved==id)break;
                                var q=points[saved];
                                if(p.x==q.x && p.y==q.y && p.z==q.z)break;
                                slot=(slot+1)&255;
                            }
                            if(at<origin){
                                at=vertices++;
                                ids[at]=id;slots[slot]=at+1;
                                if(p.x<low.x)low.x=p.x;else if(p.x>high.x)high.x=p.x;
                                if(p.y<low.y)low.y=p.y;else if(p.y>high.y)high.y=p.y;
                                if(p.z<low.z)low.z=p.z;else if(p.z>high.z)high.z=p.z;
                            }
                            arrays.Corners[corner++]=(byte)(at-origin);
                        }
                        triangle=next[triangle]-1;
                    }
                    var box=new Bounds(low,Vector3.zero);
                    box.Encapsulate(high);
                    if(group==first)extent=box;
                    else extent.Encapsulate(box);
                    arrays.Groups[group++]=new Group{Box=box,Vertex=origin};
                }
                lots[owner].Fittings=new FixtureMesh(arrays,first,start,count[owner],extent);
            }
            var savedPoints=arrays.Points=new Vector3[vertices];
            for(int i=0;i<vertices;i++)savedPoints[i]=points[ids[i]];
        }
        LandmarkShell.Face Read(int triangle,int origin){
            int k=cornerStart+3*triangle;
            var indices=data.Corners;
            var p=data.Points;
            return new LandmarkShell.Face{
                A=p[origin+indices[k]],B=p[origin+indices[k+1]],C=p[origin+indices[k+2]]};
        }
        // Pattern-based foreach for District.SolidSurface. Do not materialise
        // a face array or an iterator object when a nearby collider wakes up.
        internal FaceReader CollisionFaces=>new FaceReader(this);
        internal struct FaceReader {
            readonly FixtureMesh owner;
            int triangle;
            internal FaceReader(FixtureMesh model){owner=model;triangle=-1;}
            public FaceReader GetEnumerator()=>this;
            public bool MoveNext()=>++triangle<owner.triangles;
            public LandmarkShell.Face Current=>owner.Read(triangle,owner.data.Groups[owner.groupStart+triangle/Size].Vertex);
        }
        internal bool Closest(Vector3 origin,float range,out Vector3 contact)=>Closest(origin,range,out contact,out _);
        internal bool NearestFace(Vector3 origin,float range,out Vector3 normal){
            normal=Vector3.zero;
            if(!Closest(origin,range,out _,out var face))return false;
            normal=Vector3.Cross(face.B-face.A,face.C-face.A).normalized;
            return normal.sqrMagnitude>.5f;
        }
        bool Closest(Vector3 origin,float range,out Vector3 contact,out LandmarkShell.Face nearest){
            contact=origin;nearest=default;
            float best=range*range;
            bool found=false;
            int group=groupStart;
            for(int first=0;first<triangles;first+=Size){
                var block=data.Groups[group++];
                if(StructureHealth.Distance2(block.Box,origin)>=best)continue;
                int end=Math.Min(triangles,first+Size);
                for(int i=first;i<end;i++){
                    var face=Read(i,block.Vertex);
                    var p=LandmarkShell.Nearest(origin,face);
                    float d=(p-origin).sqrMagnitude;
                    if(d>=best)continue;
                    best=d;contact=p;nearest=face;found=true;
                }
            }
            return found;
        }
        internal bool Sweep(Vector3 a,Vector3 b,out float fraction){
            fraction=2;
            var segment=new Bounds(a,Vector3.zero);
            segment.Encapsulate(b);
            Vector3 step=b-a;
            int group=groupStart;
            for(int first=0;first<triangles;first+=Size){
                var block=data.Groups[group++];
                if(!block.Box.Intersects(segment))continue;
                int end=Math.Min(triangles,first+Size);
                for(int i=first;i<end;i++){
                    var face=Read(i,block.Vertex);
                    var ab=face.B-face.A;
                    var ac=face.C-face.A;
                    var p=Vector3.Cross(step,ac);
                    float det=Vector3.Dot(ab,p);
                    if(Mathf.Abs(det)<1e-7f)continue;
                    var from=a-face.A;
                    float u=Vector3.Dot(from,p)/det;
                    if(u<0 || u>1)continue;
                    var q=Vector3.Cross(from,ab);
                    float v=Vector3.Dot(step,q)/det;
                    if(v<0 || u+v>1)continue;
                    float t=Vector3.Dot(ac,q)/det;
                    if(t>=0 && t<=1 && t<fraction)fraction=t;
                }
            }
            return fraction<=1;
        }
    }

    // Compact broad phase in the east/north tile frame. No collider per streamed house.
    public sealed class Lot {
        public LandmarkShell Shell;
        // Ordinary roof equipment and facade attachments share the lot's
        // damage ID, but are not part of its structural load or footprint.
        internal FixtureMesh Fittings;
        public float ContactTop=>Fittings==null?Top:Mathf.Max(Top,Fittings.Extent.max.y);
        public float ContactFloor=>Fittings==null?Floor:Mathf.Min(Floor,Fittings.Extent.min.y);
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
            float distance=x*x+y*y+z*z;
            return Fittings==null?distance:Mathf.Min(distance,StructureHealth.Distance2(Fittings.Extent,p));
        }
        public bool InRange(Vector3 p,float radius,out Vector3 point){
            point=p;
            if(!(radius>=0) || DistanceSquared(p)>radius*radius)return false;
            if(Shell==null && Contains(new Vector2(p.x,p.z))){
                point.y=Mathf.Clamp(p.y,Floor,Top);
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
            bool body=BodySweep(from,to,out t);
            if(Fittings!=null && Fittings.Sweep(from,to,out float detail) && (!body || detail<t)){
                t=detail;return true;
            }
            return body;
        }
        bool BodySweep(Vector3 from,Vector3 to,out float t){
            t=2;
            // Base is the high terrain sample used to size the building.
            // The downhill walls and the solid contact mesh extend to Floor.
            float bottom=Floor;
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
        // Index only final positions, after the plant has cleared raised wings.
        public void IndexDetails(Batch batch){
            if(batch.Triangles==0)return;
            FixtureMesh.Build(All,batch);
            foreach(var owner in All){
                var model=owner.Fittings;
                if(model==null)continue;
                var lo=model.Extent.min;var hi=model.Extent.max;
                Reach=Mathf.Max(Reach,Mathf.Max(-lo.x,Mathf.Max(-lo.z,Mathf.Max(hi.x,hi.z))));
                int right=Cell(hi.x),north=Cell(hi.z);
                for(int j=Cell(lo.z);j<=north;j++)for(int i=Cell(lo.x);i<=right;i++){
                    if(i>=Cell(owner.Min.x) && i<=Cell(owner.Max.x) &&
                       j>=Cell(owner.Min.y) && j<=Cell(owner.Max.y))continue;
                    int k=i+j*N;
                    if(buckets[k]==null)buckets[k]=new List<Lot>();
                    if(!buckets[k].Contains(owner))buckets[k].Add(owner);
                }
            }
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
                    if(lot.Min.x>x1 || lot.Max.x<x0 || lot.Min.y>z1 || lot.Max.y<z0 || lot.Top<y0 || lot.Floor>y1){
                        if(lot.Fittings==null)continue;
                        var lo=lot.Fittings.Extent.min;var hi=lot.Fittings.Extent.max;
                        if(lo.x>x1 || hi.x<x0 || lo.z>z1 || hi.z<z0 || hi.y<y0 || lo.y>y1)continue;
                    }
                    if(gone!=null && gone.Contains(lot.Stamp))continue;
                    if(lot.Sweep(a,b,out var t) && t<fraction){fraction=t;result=lot;}
                }
            }
            return result;
        }
    }
}
