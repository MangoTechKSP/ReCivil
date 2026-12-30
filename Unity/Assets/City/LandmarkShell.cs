using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Tile-space apertures are shared by continuous collision and the glass
    // material. Never allocate an impact history for an undamaged facade.
    internal sealed class GlassBreaks {
        internal const int Limit=4;
        internal readonly Vector4[] Holes=new Vector4[Limit];
        internal int Revision{get;private set;}
        internal int Count{get;private set;}
        internal float Latest{get;private set;}
        // Two overlapping irregular cuts share the same supporting planes as
        // Glass.shader. Axes are orthonormal, |axis distance| <= .76 radius,
        // L1 <= 1.34 radius, so every corner fits the old bounding sphere.
        internal const int Faces=14,Parts=2;
        internal static readonly Vector3[][] Slabs=MakeSlabs();
        static Vector3[][] MakeSlabs(){
            var table=new Vector3[Limit*Parts][];
            for(int j=0;j<table.Length;j++){
                bool b=(j&1)!=0;
                var x=b?new Vector3(-.36f,.8f,.48f):new Vector3(.8f,.6f,0);
                var y=b?new Vector3(.8f,0,.6f):new Vector3(-.48f,.64f,.6f);
                var z=b?new Vector3(.48f,.6f,-.64f):new Vector3(.36f,-.48f,.8f);
                Vector3 Face(Vector3 v){
                    if((j&2)!=0)v=new Vector3(v.z,v.x,v.y);
                    if((j&4)!=0)v=new Vector3(-v.z,v.y,v.x);
                    return v;
                }
                x=Face(x);y=Face(y);z=Face(z);
                var a=table[j]=new Vector3[Faces];
                a[0]=x/.76f;a[1]=-x/.49f;
                a[2]=y/.52f;a[3]=-y/.71f;
                a[4]=z/.68f;a[5]=-z/.56f;
                for(int k=0;k<8;k++)
                    a[k+6]=(((k&1)==0?x:-x)+((k&2)==0?y:-y)+((k&4)==0?z:-z))/1.34f;
            }
            return table;
        }
        static float Reach(Vector3 delta,int hole){
            float best=float.PositiveInfinity;
            for(int part=0;part<Parts;part++){
                float d=0;
                foreach(var plane in Slabs[Parts*hole+part]){
                    d=Mathf.Max(d,Vector3.Dot(plane,delta));
                    if(d>=best)break;
                }
                best=Mathf.Min(best,d);
            }
            return best;
        }
        internal bool Open(Vector3 p){
            for(int i=0;i<Count;i++){
                var h=Holes[i];
                float x=p.x-h.x,y=p.y-h.y,z=p.z-h.z;
                if(x*x+y*y+z*z<h.w*h.w && Reach(new Vector3(x,y,z),i)<h.w)return true;
            }
            return false;
        }
        internal bool Add(Vector3 p,float damage,float alignment){
            float radius=Mathf.Clamp(.24f+Mathf.Sqrt(damage)*(.027f+.025f*alignment),.25f,3.2f);
            for(int i=0;i<Count;i++){
                var h=Holes[i];
                float span=Reach(p-new Vector3(h.x,h.y,h.z),i);
                if(span>h.w+.42f*radius || span+radius>3.2f)continue;
                h.w=Mathf.Max(h.w,span+radius);
                Holes[i]=h;Latest=radius;Revision++;return true;
            }
            if(Count==Limit)return false;
            Holes[Count++]=new Vector4(p.x,p.y,p.z,radius);
            Latest=radius;Revision++;return true;
        }
    }

    // Store just the faces required by swept collision and fracture, in tile coordinates.
    // Groups of consecutive faces share a broad-phase box, including thin glazing.
    public sealed class LandmarkShell {
        internal struct Face {
            public Vector3 A,B,C;
            public int Tint,Style;
            public float Low=>Mathf.Min(A.y,Mathf.Min(B.y,C.y));
            public float High=>Mathf.Max(A.y,Mathf.Max(B.y,C.y));
        }
        const int Group=48;
        readonly Face[] faces;
        readonly int windowStart;
        internal GlassBreaks Broken;
        internal bool HasWindows=>windowStart<faces.Length;
        internal bool GlassAt(Vector3 point,out Vector3 contact){
            contact=point;
            return HasWindows && Closest(point,.18f,out contact,out int index) && index>=windowStart;
        }
        // A curtain wall can be an opaque surface with shader windows.
        // Only distinct transparent triangles admit the next ray, but both
        // types of glazing shed fragments during a structural failure.
        internal bool StrikeMaterial(Vector3 point,out bool glazed){
            glazed=false;
            if(!Closest(point,.18f,out _,out int index))return false;
            int style=faces[index].Style;
            glazed=index>=windowStart || style==3 || style==4 || style==18 ||
                   style==28 || style==47 || style==48 || style==52;
            return true;
        }
        bool Through(int index,Vector3 point)=>index>=windowStart && Broken!=null && Broken.Open(point);
        readonly Bounds[] boxes;
        internal readonly Face[] Debris;
        // Save only the visible material data used by fracture. A normal
        // indexed quad shares one entry. Collision faces remain 44 bytes.
        internal struct Paint {
            public int Key;
            public float Seed;
            public Vector2 A,B,C,D;
            public uint Gain;
            public int First=>Key>>1;
            public int Last=>First+(Key&1);
            public Vector3 Corner(int index){
                var p=index==0?A:index==1?B:index==2?C:D;
                return new Vector3(p.x,p.y,(Gain>>(8*index))&255);
            }
        }
        internal readonly Paint[] Materials;
        internal static void Capture(ref List<Paint> list,Batch batch,int triangle,int limit,int target){
            // A second triangle may share all but the last vertex. Never
            // cross the end of a section or a separate source stream.
            if(list!=null && list[list.Count-1].Last>=target)return;
            int k=3*triangle;
            int a=batch.Index(k),b=batch.Index(k+1),c=batch.Index(k+2);
            int style=batch.Surface(a);
            if(!batch.Powered(a) && style!=16 && style!=18)return;
            bool pair=triangle+1<limit && batch.Index(k+3)==a && batch.Index(k+4)==c;
            int d=pair?batch.Index(k+5):c;
            if(list==null)list=new List<Paint>();
            list.Add(new Paint{
                Key=2*target+(pair?1:0),Seed=batch.SurfaceSeed(a),
                A=batch.FacadeUV(a),B=batch.FacadeUV(b),C=batch.FacadeUV(c),D=batch.FacadeUV(d),
                Gain=(uint)batch.LampGain(a)|((uint)batch.LampGain(b)<<8)|
                     ((uint)batch.LampGain(c)<<16)|((uint)batch.LampGain(d)<<24)
            });
        }
        static void Capture(ref List<Paint> list,Batch batch,int offset){
            for(int i=0;i<batch.Triangles;i++)Capture(ref list,batch,i,batch.Triangles,offset+i);
        }
        internal Face[] CollisionFaces=>faces;

        // A nearby physics mesh needs positions and indices only. Use the same
        // full-resolution face groups as the continuous damage sweep. Include
        // entire triangles crossing the sphere, even if all corners lie outside.
        internal bool ContactGeometry(Vector3 centre,float radius,List<Vector3> vertices){
            vertices.Clear();
            bool partial=false;
            Vector3 low=centre-Vector3.one*radius,high=centre+Vector3.one*radius;
            for(int g=0;g<boxes.Length;g++){
                if(StructureHealth.Distance2(boxes[g],centre)>radius*radius){partial=true;continue;}
                int end=Math.Min(faces.Length,(g+1)*Group);
                for(int i=g*Group;i<end;i++){
                    // Exporters may interleave distant wings in a single group.
                    // A crossing triangle must survive even with all three vertices outside.
                    var face=faces[i];
                    var min=Vector3.Min(face.A,Vector3.Min(face.B,face.C));
                    var max=Vector3.Max(face.A,Vector3.Max(face.B,face.C));
                    if(min.x>high.x || max.x<low.x || min.y>high.y || max.y<low.y ||
                       min.z>high.z || max.z<low.z){partial=true;continue;}
                    if(i>=windowStart && Broken!=null && CutContact(face,vertices))continue;
                    vertices.Add(face.A);
                    vertices.Add(face.B);
                    vertices.Add(face.C);
                }
            }
            return partial;
        }
        public readonly Bounds Extent;
        public readonly string Name;
        // The collision box includes eaves, entrance canopies and low podiums.
        // Estimate the occupied shaft independently from the broad phase. Sample
        // the same reduced envelope in both LODs, without retaining a second mesh.
        internal float LoadArea(float baseY,float area){
            if(Extent.max.y-baseY<55 || area<100)return area;
            float sum=0;int count=0;
            for(int j=1;j<=3;j++){
                float y=Mathf.Lerp(baseY,Extent.max.y,j*.25f);
                float minX=float.MaxValue,minZ=float.MaxValue,maxX=float.MinValue,maxZ=float.MinValue;
                void Edge(Vector3 a,Vector3 b){
                    if((a.y>y)==(b.y>y))return;
                    var p=a+(b-a)*((y-a.y)/(b.y-a.y));
                    minX=Mathf.Min(minX,p.x);maxX=Mathf.Max(maxX,p.x);
                    minZ=Mathf.Min(minZ,p.z);maxZ=Mathf.Max(maxZ,p.z);
                }
                foreach(var f in Debris){
                    if(f.Low>y || f.High<y)continue;
                    Edge(f.A,f.B);Edge(f.B,f.C);Edge(f.C,f.A);
                }
                if(maxX>minX && maxZ>minZ){sum+=(maxX-minX)*(maxZ-minZ);count++;}
            }
            return count==0?area:Mathf.Clamp(sum/count,.3f*area,area);
        }

        static Face[] Together(Batch near,Batch windows){
            var result=new Face[near.Triangles+windows.Triangles];
            Copy(near,result,0);Copy(windows,result,near.Triangles);
            return result;
        }
        public LandmarkShell(string name,Batch near,Batch far,Batch windows):this(name,Together(near,windows)){
            windowStart=near.Triangles;
            List<Paint> paint=null;
            if(far.Triangles>0 && far.Triangles<faces.Length){
                Debris=new Face[far.Triangles];
                Copy(far,Debris,0);
                Capture(ref paint,far,0);
            }else{
                Capture(ref paint,near,0);
                Capture(ref paint,windows,near.Triangles);
            }
            Materials=paint?.ToArray();
        }
        internal LandmarkShell(string name,Face[] subset,Paint[] materials=null){
            Name=name;faces=Debris=subset;Materials=materials;windowStart=faces.Length;
            if(faces.Length==0)throw new ArgumentException("Empty landmark "+name);
            boxes=new Bounds[(faces.Length+Group-1)/Group];
            for(int i=0;i<faces.Length;i++){
                int group=i/Group;
                var face=faces[i];
                if(i%Group==0)boxes[group]=new Bounds(face.A,Vector3.zero);
                boxes[group].Encapsulate(face.A);
                boxes[group].Encapsulate(face.B);
                boxes[group].Encapsulate(face.C);
            }
            var extent=boxes[0];
            for(int i=1;i<boxes.Length;i++)extent.Encapsulate(boxes[i]);
            Extent=extent;
        }
        static void Copy(Batch batch,Face[] target,int start){
            for(int i=0;i<batch.Triangles;i++){
                int a=batch.Index(3*i);
                target[start+i]=new Face{
                    A=batch.V[a],B=batch.V[batch.Index(3*i+1)],C=batch.V[batch.Index(3*i+2)],
                    Style=batch.Surface(a),Tint=batch.Tint(a)
                };
            }
        }
        // Use double precision through the barycentric calculation. On a
        // 95 m fascia only 34 cm tall, single precision dot products lose
        // enough information to move a contact by several centimetres.
        static double Dot64(Vector3 a,Vector3 b)=>(double)a.x*b.x+(double)a.y*b.y+(double)a.z*b.z;
        internal static Vector3 Nearest(Vector3 p,Face face){
            Vector3 a=face.A,b=face.B,c=face.C,ab=b-a,ac=c-a;
            var ap=p-a;
            double d1=Dot64(ab,ap),d2=Dot64(ac,ap);
            if(d1<=0 && d2<=0)return a;
            var bp=p-b;
            double d3=Dot64(ab,bp),d4=Dot64(ac,bp);
            if(d3>=0 && d4<=d3)return b;
            double vc=d1*d4-d3*d2;
            if(vc<=0 && d1>=0 && d3<=0 && d1>d3)return a+ab*(float)(d1/(d1-d3));
            var cp=p-c;
            double d5=Dot64(ab,cp),d6=Dot64(ac,cp);
            if(d6>=0 && d5<=d6)return c;
            double vb=d5*d2-d1*d6;
            if(vb<=0 && d2>=0 && d6<=0 && d2>d6)return a+ac*(float)(d2/(d2-d6));
            double va=d3*d6-d5*d4,s=d4-d3,t=d5-d6;
            if(va<=0 && s>=0 && t>=0 && s+t>0)return b+(c-b)*(float)(s/(s+t));
            double sum=va+vb+vc;
            return sum>1e-20?a+ab*(float)(vb/sum)+ac*(float)(vc/sum):a;
        }
        // Subtract the two footprints in sequence. Every cut adds at most
        // one vertex to a convex piece. A half-millimetre of tolerance keeps
        // tile-relative float roundoff from sealing a visible opening.
        sealed class PaneCut {
            const int Cuts=GlassBreaks.Parts*GlassBreaks.Limit;
            const int Capacity=4+GlassBreaks.Faces*Cuts;
            readonly Vector3[][] work=new Vector3[2*Cuts+1][];
            internal PaneCut(){
                for(int i=0;i<work.Length;i++)work[i]=new Vector3[Capacity];
            }

            Vector3 normal,query;
            internal float Best;
            internal Vector3 Point;
            internal void Run(Face face,GlassBreaks breaks,List<Vector3> output,Vector3 origin,float best){
                Best=best;Point=origin;query=origin;
                var cross=Vector3.Cross(face.B-face.A,face.C-face.A);
                float square=cross.sqrMagnitude;
                if(!(square>1e-16f))return;
                normal=cross/Mathf.Sqrt(square);
                var p=work[0];p[0]=face.A;p[1]=face.B;p[2]=face.C;
                Cut(breaks,output,0,p,3);
            }
            void Cut(GlassBreaks breaks,List<Vector3> output,int hole,Vector3[] polygon,int n){
                for(;hole<breaks.Count*GlassBreaks.Parts;hole++){
                    var sphere=breaks.Holes[hole/GlassBreaks.Parts];
                    var centre=new Vector3(sphere.x,sphere.y,sphere.z);
                    float offset=Vector3.Dot(centre-polygon[0],normal);
                    float square=sphere.w*sphere.w-offset*offset;
                    if(!(square>0))continue;
                    bool intersects=false;
                    for(int i=2;i<n;i++){
                        var triangle=new Face{A=polygon[0],B=polygon[i-1],C=polygon[i]};
                        if((Nearest(centre,triangle)-centre).sqrMagnitude<sphere.w*sphere.w){
                            intersects=true;break;
                        }
                    }
                    if(!intersects)continue;
                    float radius=sphere.w+.0005f;
                    var inside=work[2*hole+1];var outside=work[2*hole+2];
                    foreach(var axis in GlassBreaks.Slabs[hole]){
                        int kept=0,exposed=0;
                        var a=polygon[n-1];
                        float da=Vector3.Dot(a-centre,axis)-radius;
                        for(int k=0;k<n;k++){
                            var b=polygon[k];
                            float db=Vector3.Dot(b-centre,axis)-radius;
                            if((da<0 && db>0) || (da>0 && db<0)){
                                var p=a+(b-a)*(da/(da-db));
                                inside[kept++]=p;outside[exposed++]=p;
                            }
                            if(db<=0)inside[kept++]=b;
                            if(db>=0)outside[exposed++]=b;
                            a=b;da=db;
                        }
                        if(exposed>=3)Cut(breaks,output,hole+1,outside,exposed);
                        if(kept<3)return;
                        var swap=polygon;polygon=inside;inside=swap;n=kept;
                    }
                    return;
                }
                for(int i=2;i<n;i++){
                    var a=polygon[0];var b=polygon[i-1];var c=polygon[i];
                    if(Vector3.Dot(Vector3.Cross(b-a,c-a),normal)<=1e-8f)continue;
                    if(output!=null){
                        output.Add(a);output.Add(b);output.Add(c);
                    }else{
                        var p=Nearest(query,new Face{A=a,B=b,C=c});
                        float d=(p-query).sqrMagnitude;
                        if(d<Best && !breaks.Open(p)){Best=d;Point=p;}
                    }
                }
            }
        }
        // Scratch space is created only for a touched pane. No per-query
        // allocations and no retained references to a shell or its damage.
        [ThreadStatic]static PaneCut paneCut;
        static PaneCut Cutter=>paneCut??(paneCut=new PaneCut());
        bool CutContact(Face face,List<Vector3> output){
            for(int i=0;i<Broken.Count;i++){
                var h=Broken.Holes[i];
                var c=new Vector3(h.x,h.y,h.z);
                if((Nearest(c,face)-c).sqrMagnitude>=h.w*h.w)continue;
                Cutter.Run(face,Broken,output,Vector3.zero,0);
                return true;
            }
            return false;
        }
        public bool Closest(Vector3 origin,float range,out Vector3 contact)=>Closest(origin,range,out contact,out _);
        internal bool NearestFace(Vector3 origin,float range,out Vector3 normal){
            bool found=Closest(origin,range,out _,out int index);
            normal=Vector3.zero;
            if(!found)return false;
            var face=faces[index];
            normal=Vector3.Cross(face.B-face.A,face.C-face.A).normalized;
            return normal.sqrMagnitude>.5f;
        }
        bool Closest(Vector3 origin,float range,out Vector3 contact,out int index){
            index=-1;
            contact=origin;float best=range*range;
            bool found=false;
            for(int group=0;group<boxes.Length;group++){
                if(StructureHealth.Distance2(boxes[group],origin)>=best)continue;
                int end=Math.Min(faces.Length,(group+1)*Group);
                for(int i=group*Group;i<end;i++){
                    var p=Nearest(origin,faces[i]);float d=(p-origin).sqrMagnitude;
                    if(d>=best)continue;
                    if(Through(i,p)){
                        // The closest unbroken point may be on this very triangle.
                        var clip=Cutter;
                        clip.Run(faces[i],Broken,null,origin,best);
                        if(clip.Best>=best)continue;
                        p=clip.Point;d=clip.Best;
                    }
                    best=d;contact=p;index=i;found=true;
                }
            }
            return found;
        }
        public bool Sweep(Vector3 a,Vector3 b,out float fraction){
            fraction=2;
            var segment=new Bounds(a,Vector3.zero);
            segment.Encapsulate(b);
            Vector3 step=b-a;
            for(int group=0;group<boxes.Length;group++){
                if(!boxes[group].Intersects(segment))continue;
                int end=Math.Min(faces.Length,(group+1)*Group);
                for(int i=group*Group;i<end;i++){
                    var face=faces[i];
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
                    if(t>=0 && t<=1 && t<fraction && !Through(i,a+step*t))fraction=t;
                }
            }
            return fraction<=1;
        }
    }

    public sealed partial class Collapse {
        // Clip tall faces to the same horizontal cuts as the adjacent facade.
        // A single pane can span hundreds of metres on the distant mesh.
        static int Slice(Vector3[] input,int count,Vector3[] output,float plane,bool above,
            Vector3[] attributes,Vector3[] result,bool painted){
            int n=0;
            var previous=input[count-1];
            bool inside=above?previous.y>=plane:previous.y<=plane;
            for(int i=0;i<count;i++){
                var current=input[i];
                bool next=above?current.y>=plane:current.y<=plane;
                if(inside!=next){
                    float t=(plane-previous.y)/(current.y-previous.y);
                    if(painted){
                        var prior=attributes[i==0?count-1:i-1];
                        result[n]=prior+(attributes[i]-prior)*t;
                    }
                    output[n++]=previous+(current-previous)*t;
                }
                if(next){
                    if(painted)result[n]=attributes[i];
                    output[n++]=current;
                }
                previous=current;
                inside=next;
            }
            return n;
        }
        struct Cut {
            public int Index,Paint;
            public float Low,High;
        }
        void FractureLandmark(){
            var shell=lot.Shell;
            int limit=quality==2?30:quality==1?19:10;
            int bands=Mathf.Clamp(Mathf.CeilToInt((lot.Top-lot.Base)/9),2,limit);
            float step=Mathf.Max(.01f,(lot.Top-lot.Floor)/bands);
            int sectors=quality==2?12:quality==1?8:5;
            var cells=new List<Cut>[bands*sectors];
            var faces=shell.Debris;
            var paints=shell.Materials;
            int at=0,count=paints==null?0:paints.Length;
            for(int i=0;i<faces.Length;i++){
                while(at<count && paints[at].Last<i)at++;
                int material=at<count && paints[at].First<=i?at:-1;
                var face=faces[i];
                int bottom=Mathf.Clamp((int)((face.Low-lot.Floor)/step),0,bands-1);
                int top=Mathf.Clamp((int)((face.High-lot.Floor)/step),bottom,bands-1);
                Vector3 radial=(face.A+face.B+face.C)/3-shell.Extent.center;
                float yaw=Mathf.Atan2(radial.z,radial.x)+Mathf.PI;
                int sector=Mathf.Clamp((int)(yaw*(sectors/(2*Mathf.PI))),0,sectors-1);
                for(int j=bottom;j<=top;j++){
                    int key=sectors*j+sector;
                    if(cells[key]==null)cells[key]=new List<Cut>();
                    float low=lot.Floor+j*step;
                    cells[key].Add(new Cut{Index=i,Paint=material,Low=j==0?lot.Floor-1:low,High=j==bands-1?lot.Top+1:low+step});
                }
            }
            var source=new Vector3[8];
            var clip=new Vector3[8];
            var coords=new Vector3[8];var temp=new Vector3[8];
            int floors=0;
            int floorBudget=quality==2?56:quality==1?32:14;
            foreach(var cell in cells){
                if(cell==null)continue;
                int first=m.V.Count;
                Vector3 edgeA=Vector3.zero,edgeB=Vector3.zero;
                float longest=0;
                foreach(var cut in cell){
                    var f=faces[cut.Index];
                    source[0]=f.A;source[1]=f.B;source[2]=f.C;
                    bool painted=cut.Paint>=0;
                    float seed=0;
                    if(painted){
                        var paint=paints[cut.Paint];
                        int second=cut.Index-paint.First;
                        coords[0]=paint.Corner(0);
                        coords[1]=paint.Corner(1+second);
                        coords[2]=paint.Corner(2+second);
                        seed=paint.Seed;
                    }
                    int n=Slice(source,3,clip,cut.Low,true,coords,temp,painted);
                    if(n<3)continue;
                    n=Slice(clip,n,source,cut.High,false,temp,coords,painted);
                    if(cell[0].Low>lot.Floor && floors<floorBudget){
                        for(int k=0;k<n;k++){
                            var a=source[k];
                            var b=source[(k+1)%n];
                            float span=(a-b).sqrMagnitude;
                            if(span>longest && Mathf.Abs(a.y-cut.Low)<.02f && Mathf.Abs(b.y-cut.Low)<.02f){
                                edgeA=a;edgeB=b;longest=span;
                            }
                        }
                    }
                    for(int i=2;i<n;i++){
                        if(Vector3.Cross(source[i-1]-source[0],source[i]-source[0]).sqrMagnitude<1e-9f)continue;
                        if(painted)m.FractureTri(source[0],source[i-1],source[i],f.Tint,f.Style,
                            coords[0],coords[i-1],coords[i],seed);
                        else m.Tri(source[0],source[i-1],source[i],f.Tint,f.Style);
                    }
                }
                if(m.V.Count>first)Break(first,false);
                // Short return slabs at cut edges expose depth without filling atria.
                if(longest<4 || floors>=floorBudget)continue;
                var side=Vector3.Cross(Vector3.up,edgeB-edgeA).normalized;
                if(Vector3.Dot(side,shell.Extent.center-edgeA)<0)side=-side;
                var inset=side*Mathf.Min(4,Mathf.Sqrt(longest)*.3f);
                first=m.V.Count;
                Quad(edgeA,edgeB,edgeB+inset,edgeA+inset,0x8b8881);
                Quad(edgeA+inset,edgeB+inset,edgeB,edgeA,0x696664);
                if(quality>0 && step>3){
                    Beam(edgeA+inset,edgeA+inset+Vector3.up*Mathf.Min(3.5f,step),.17f,0x736e68,0,4);
                    Frames++;
                }
                Break(first,false,1);
                floors++;
                Decks++;
            }
        }
    }
}
