using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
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
        readonly Bounds[] boxes;
        internal readonly Face[] Debris;
        internal Face[] CollisionFaces=>faces.Length>24000?Debris:faces;
        public readonly Bounds Extent;
        public readonly string Name;

        public LandmarkShell(string name,Batch near,Batch far,Batch windows) {
            Name=name;
            faces=new Face[near.Triangles+windows.Triangles];
            Copy(near,faces,0);
            Copy(windows,faces,near.Triangles);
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
            if(far.Triangles>0 && far.Triangles<faces.Length){
                Debris=new Face[far.Triangles];
                Copy(far,Debris,0);
            }else Debris=faces;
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
        // Two-sided triangle sweep preserves archways, open trusses and courtyards.
        // Closest point on an actual landmark triangle, not its enclosing block.
        static Vector3 Nearest(Vector3 p,Face face){
            Vector3 a=face.A,b=face.B,c=face.C,ab=b-a,ac=c-a;
            float d1=Vector3.Dot(ab,p-a),d2=Vector3.Dot(ac,p-a);
            if(d1<=0 && d2<=0)return a;
            float d3=Vector3.Dot(ab,p-b),d4=Vector3.Dot(ac,p-b);
            if(d3>=0 && d4<=d3)return b;
            float vc=d1*d4-d3*d2;
            if(vc<=0 && d1>=0 && d3<=0 && d1>d3)return a+ab*(d1/(d1-d3));
            float d5=Vector3.Dot(ab,p-c),d6=Vector3.Dot(ac,p-c);
            if(d6>=0 && d5<=d6)return c;
            float vb=d5*d2-d1*d6;
            if(vb<=0 && d2>=0 && d6<=0 && d2>d6)return a+ac*(d2/(d2-d6));
            float va=d3*d6-d5*d4,s=d4-d3,t=d5-d6;
            if(va<=0 && s>=0 && t>=0 && s+t>0)return b+(c-b)*(s/(s+t));
            float sum=va+vb+vc;
            return sum>1e-15f?a+(ab*vb+ac*vc)/sum:a;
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
                    if(d<best){best=d;contact=p;index=i;found=true;}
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
                    if(t>=0 && t<=1 && t<fraction)fraction=t;
                }
            }
            return fraction<=1;
        }
    }

    public sealed partial class Collapse {
        // Clip tall faces to the same horizontal cuts as the adjacent facade.
        // A single pane can span hundreds of metres on the distant mesh.
        static int Slice(Vector3[] input,int count,Vector3[] output,float plane,bool above){
            int n=0;
            var previous=input[count-1];
            bool inside=above?previous.y>=plane:previous.y<=plane;
            for(int i=0;i<count;i++){
                var current=input[i];
                bool next=above?current.y>=plane:current.y<=plane;
                if(inside!=next){
                    float t=(plane-previous.y)/(current.y-previous.y);
                    output[n++]=previous+(current-previous)*t;
                }
                if(next)output[n++]=current;
                previous=current;
                inside=next;
            }
            return n;
        }
        struct Cut {
            public int Index;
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
            for(int i=0;i<faces.Length;i++){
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
                    cells[key].Add(new Cut{Index=i,Low=j==0?lot.Floor-1:low,High=j==bands-1?lot.Top+1:low+step});
                }
            }
            var source=new Vector3[8];
            var clip=new Vector3[8];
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
                    int n=Slice(source,3,clip,cut.Low,true);
                    if(n<3)continue;
                    n=Slice(clip,n,source,cut.High,false);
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
                        m.Tri(source[0],source[i-1],source[i],f.Tint,f.Style);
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
