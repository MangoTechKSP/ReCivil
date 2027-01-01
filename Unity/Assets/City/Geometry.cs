using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReCivil
{
    // All buffers use metres in a tile's east, up, north frame. Unity objects are created only by Upload.
    public sealed partial class Batch
    {
        public readonly List<Vector3> V=new List<Vector3>(),Normals=new List<Vector3>();
        readonly List<Vector2> uv=new List<Vector2>(),paramsUV=new List<Vector2>();
        readonly List<Color32> colours=new List<Color32>();
        readonly List<int> indices=new List<int>();
        public float Seed;
        // Only facilities allocate this stream. Never overload a lamp angle,
        // window seed or surface classification with a structural index.
        Vector2[] sections;
        public int BuildingStart {get;internal set;}=-1;
        // Each surveyed hall is moved as one rigid group. Keep a sparse
        // list of datum changes rather than allocating another vertex stream.
        internal struct Shift {
            public int Vertex;
            public float Height;
        }
        internal List<Shift> Grounds;
        internal void RecordGround(int vertex,float height){
            if(vertex>=V.Count)return;
            if(Grounds==null){
                if(height==0)return;
                Grounds=new List<Shift>();
            }
            if(Grounds.Count==0 || Grounds[Grounds.Count-1].Height!=height)
                Grounds.Add(new Shift{Vertex=vertex,Height=height});
        }
        internal void AssignSection(int a,int b,int c,int id){
            if(sections==null)sections=new Vector2[V.Count];
            sections[a]=sections[b]=sections[c]=new Vector2(id,0);
        }
        public int Section(int vertex)=>sections==null?0:(int)sections[vertex].x;
        internal void SyncLamps(Mesh target)=>target.SetColors(colours);
        internal const int BeaconStyle=58;
        internal const int AsphaltStyle=59;
        internal struct BeaconHead {
            public Vector3 Centre;
            public int Depth;
        }
        internal List<BeaconHead> Heads;
        // City.shader pulls the aperture towards the eye by .06 + .36 * depth metres.
        // Leave small fittings at 1. Only broad mast caps need more clearance.
        internal void ObstructionHead(Vector3 centre,int depth=1){
            if(Heads==null)Heads=new List<BeaconHead>(4);
            Heads.Add(new BeaconHead{Centre=centre,Depth=depth});
        }

        internal void Flash(Vector3 centre,int phase,int depth=0,bool white=false){
            // Phase is packed into UV0. Preserve the damage key in UV1.y.
            // The shader reconstructs one camera-facing disk per head.
            var x=new Vector3(.16f,0,0);var y=new Vector3(0,.16f,0);
            Face(centre-x-y,centre+x-y,centre+x+y,centre-x+y,white?0xffffff:0xff2b16,
                 BeaconStyle,2,2,4*depth-1,4*phase-1);
        }

        public bool Powered(int vertex){
            int kind=Surface(vertex);
            return kind==BeaconStyle || (kind>=1 && kind<=5) || kind==9 || kind==25 || (kind>=28 && kind<=32) || kind==44 || kind==46 || (kind>=47 && kind<=54);
        }
        // Vertical blue-glass panels form the terminal interior. Keep roof
        // glazing, trusses, paving and borrowed materials on their usual pass.
        public int TerminalWindows(){
            int count=0;
            for(int i=0;i<paramsUV.Count;i++){
                var surface=paramsUV[i];
                if(surface.x!=18 || Mathf.Abs(Normals[i].y)>.32f)continue;
                surface.x=47;
                paramsUV[i]=surface;
                count++;
            }
            return count;
        }
        public byte LampGain(int vertex)=>colours[vertex].a;
        public void SetLamp(int vertex,byte gain){
            var colour=colours[vertex];
            colour.a=gain;
            colours[vertex]=colour;
        }
        public void SetTint(int vertex,int rgb){
            var colour=Colour(rgb);
            colour.a=colours[vertex].a;
            colours[vertex]=colour;
        }
        internal void StartCloud(int first,Vector3 position,Vector3 direction,float born,float height,float run){
            for(int i=first;i<first+4;i++){
                V[i]=position;
                Normals[i]=direction;
                paramsUV[i]=new Vector2(paramsUV[i].x>=7?7+run:6,born);
                var c=colours[i];
                c.a=(byte)Mathf.Clamp(Mathf.RoundToInt(height*.25f),0,255);
                colours[i]=c;
            }
        }
        internal void SyncClouds(Mesh target){
            target.SetVertices(V);target.SetNormals(Normals);target.SetUVs(1,paramsUV);target.SetColors(colours);
        }
        public int Index(int i)=>indices[i];
        internal Vector2 FacadeUV(int vertex)=>uv[vertex];
        internal void SetFacadeUV(int vertex,float u,float v)=>uv[vertex]=new Vector2(u,v);
        internal float SurfaceSeed(int vertex)=>paramsUV[vertex].y;
        internal int Surface(int vertex)=>(int)paramsUV[vertex].x;
        public int Tint(int vertex){
            var colour=colours[vertex];
            return colour.r<<16 | colour.g<<8 | colour.b;
        }
        public int Triangles=>indices.Count/3;
        public static Vector3 P(Vector2 p,float y) => new Vector3(p.x,y,p.y);
        public static Color32 Colour(int c) => new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        void Add(Vector3 p,Vector3 n,float a,float b,int c,int style) {
            V.Add(p);Normals.Add(n);uv.Add(new Vector2(a,b));
            paramsUV.Add(new Vector2(style,Seed));colours.Add(Colour(c));
        }
        // The magnitude of a cross product is twice the area. Unity's vector
        // normalization threshold discards valid millimetre-scale facets.
        static Vector3 UnitNormal(Vector3 u,Vector3 v) {
            var n=Vector3.Cross(u,v);
            float square=n.sqrMagnitude;
            if(square>1e-10f && square<float.PositiveInfinity)return n/Mathf.Sqrt(square);
            // Recompute tiny or nearly cancelling products before normalizing.
            double x=(double)u.y*v.z-(double)u.z*v.y;
            double y=(double)u.z*v.x-(double)u.x*v.z;
            double z=(double)u.x*v.y-(double)u.y*v.x;
            double length=Math.Sqrt(x*x+y*y+z*z);
            if(!(length>0))return Vector3.zero;
            return new Vector3((float)(x/length),(float)(y/length),(float)(z/length));
        }
        public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour,int style=0,float width=-1,float height=-1,float start=0,float uStart=0) {
            var n=UnitNormal(b-a,d-a);
            if(n.sqrMagnitude==0)n=UnitNormal(c-b,d-b);
            if(width<0)width=(b-a).magnitude;
            if(height<0)height=(d-a).magnitude;
            int i=V.Count;
            Add(a,n,uStart,start,colour,style);Add(b,n,uStart+width,start,colour,style);
            Add(c,n,uStart+width,start+height,colour,style);Add(d,n,uStart,start+height,colour,style);
            indices.Add(i);indices.Add(i+1);indices.Add(i+2);
            indices.Add(i);indices.Add(i+2);indices.Add(i+3);
        }
        public void Tri(Vector3 a,Vector3 b,Vector3 c,int colour,int style=0) {
            int i=V.Count;Vector3 n=UnitNormal(b-a,c-a);
            Add(a,n,0,0,colour,style);Add(b,n,(b-a).magnitude,0,colour,style);
            Add(c,n,(b-a).magnitude*.5f,(c-a).magnitude,colour,style);
            indices.Add(i);indices.Add(i+1);indices.Add(i+2);
        }
        // Clipping interpolates UV and the local light circuit together.
        // Use the source material seed, independently of the damage lot ID.
        internal void FractureTri(Vector3 a,Vector3 b,Vector3 c,int colour,int style,
            Vector3 u,Vector3 v,Vector3 w,float seed) {
            var normal=UnitNormal(b-a,c-a);
            void Vertex(Vector3 p,Vector3 data) {
                int i=V.Count;
                Add(p,normal,data.x,data.y,colour,style);
                paramsUV[i]=new Vector2(style,seed);
                SetLamp(i,(byte)Mathf.Clamp(Mathf.RoundToInt(data.z),0,255));
                indices.Add(i);
            }
            Vertex(a,u);Vertex(b,v);Vertex(c,w);
        }
        public Mesh Upload(string name,bool dynamic=false) {
            var m=new Mesh{name=name};
            if(dynamic)m.MarkDynamic();
            if(V.Count>=65535)m.indexFormat=IndexFormat.UInt32;
            m.SetVertices(V);m.SetNormals(Normals);m.SetColors(colours);m.SetUVs(0,uv);m.SetUVs(1,paramsUV);
            if(sections!=null)m.uv3=sections;
            m.SetTriangles(indices,0,true);if(!dynamic)m.UploadMeshData(true);
            return m;
        }
    }

    // Reusable shapes for individually authored landmarks and vegetation.
    public class Form
    {
        protected readonly Batch m;
        protected Vector3 origin;
        protected float yaw,factor=1;
        public const int Glass=0x708c99, Pale=0xd6d1bf, Steel=0x9daab3, Gold=0xe1b370, Dark=0x45545f, White=0xeee9d9;
        public Form(Batch target,Vector3 pos,float angle=0) {m=target;origin=pos;yaw=angle;}
        protected static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        protected static Vector3 Polar(float r,float y,float angle)=>V(r*Mathf.Cos(angle),y,r*Mathf.Sin(angle));
        protected static Vector3 Rotate(Vector3 p,float a) {
            float c=Mathf.Cos(a),s=Mathf.Sin(a);return V(c*p.x-s*p.z,p.y,c*p.z+s*p.x);
        }
        protected Vector3 World(Vector3 p)=>origin+Rotate(p*factor,yaw);
        protected void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int kind=0,float start=0) {
            m.Face(World(a),World(b),World(c),World(d),col,kind,-1,-1,start);
        }
        protected void Beam(Vector3 a,Vector3 b,float radius,int col,int kind=0,int sides=5) {
            var axis=(b-a).normalized;
            var u=Vector3.Cross(axis,Math.Abs(axis.y)>.9f?Vector3.right:Vector3.up).normalized*radius;
            var v=Vector3.Cross(axis,u);
            for(int i=0;i<sides;i++) {
                float p=2*Mathf.PI*i/sides,q=2*Mathf.PI*(i+1)/sides;
                var x=u*Mathf.Cos(p)+v*Mathf.Sin(p);var y=u*Mathf.Cos(q)+v*Mathf.Sin(q);
                Quad(a+x,a+y,b+y,b+x,col,kind);
            }
        }
        protected void Loft(Vector3[] bottom,Vector3[] top,int col,int style=0,bool cap=true,float start=0) {
            var center=Vector3.zero;
            foreach(var v in top)center+=v;
            center/=top.Length;
            for(int i=0;i<top.Length;i++) {
                int j=(i+1)%top.Length;
                Quad(bottom[i],bottom[j],top[j],top[i],col,style,start);
                if(cap)m.Tri(World(center),World(top[i]),World(top[j]),col,style==5 || style==22 || (style>=34 && style<=43)?style:0);
            }
        }
        protected static Vector3[] Rect(float w,float d,float y,float x=0,float z=0,float a=0) {
            var c=V(x,y,z);
            return new[]{c+Rotate(V(-w/2,0,d/2),a),c+Rotate(V(w/2,0,d/2),a),
                c+Rotate(V(w/2,0,-d/2),a),c+Rotate(V(-w/2,0,-d/2),a)};
        }
        protected void Box(float w,float d,float lo,float hi,int col,int kind=0,float x=0,float z=0,float a=0) {
            Loft(Rect(w,d,lo,x,z,a),Rect(w,d,hi,x,z,a),col,kind);
        }
        protected static Vector3[] Ring(int n,float r,float h,float angle=0,float ratio=1,float x=0,float z=0) {
            var pts=new Vector3[n];for(int i=0;i<n;i++){
                var p=Polar(r,h,angle-2*Mathf.PI*i/n);pts[i]=V(p.x+x,p.y,p.z*ratio+z);
            }return pts;
        }
        protected void Drum(int sides,float r,float topR,float lo,float hi,int col,int style=0,float x=0,float z=0,float ratio=1) {
            Loft(Ring(sides,r,lo,0,ratio,x,z),Ring(sides,topR,hi,0,ratio,x,z),col,style,true,lo);
        }
        protected void Ball(float x,float h,float z,float r,float tall,int col,int kind=0,int n=12,float ratio=1) {
            for(int i=-n/2;i<n/2;i++) {
                float a=Mathf.PI*i/n,b=Mathf.PI*(i+1)/n;
                Loft(Ring(n*2,Mathf.Max(.001f,r*Mathf.Cos(a)),h+tall*Mathf.Sin(a),0,ratio,x,z),
                    Ring(n*2,Mathf.Max(.001f,r*Mathf.Cos(b)),h+tall*Mathf.Sin(b),0,ratio,x,z),col,kind,false);
            }
        }
    }
}
