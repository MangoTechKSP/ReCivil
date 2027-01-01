using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {

    // Only used for add-on runway models. The optional wheel deck remains
    // the sole physics surface, independent of the visual damage shells.
    public sealed partial class Batch {
        internal const int DeckSpan=128;

        // Cut long, axis-aligned paint and surfacing quads at shared stations.
        // The interpolation uses original UVs so runway numbers, asphalt, and
        // approach-light optics retain their old placement and classification.
        internal Batch FlightSurface(out Batch buildings){
            int stop=BuildingStart<0?Triangles:BuildingStart;
            buildings=stop<Triangles?new Batch():null;
            var skin=new Batch();
            void Vertex(Batch target,int a,int b,float t){
                target.V.Add(a==b?V[a]:Vector3.Lerp(V[a],V[b],t));
                target.Normals.Add(Normals[a]);target.paramsUV.Add(paramsUV[a]);
                target.colours.Add(colours[a]);
                target.uv.Add(a==b?uv[a]:Vector2.Lerp(uv[a],uv[b],t));
            }
            void IndexFace(Batch target,int i,bool quad){
                target.indices.Add(i);target.indices.Add(i+1);target.indices.Add(i+2);
                if(quad){target.indices.Add(i);target.indices.Add(i+2);target.indices.Add(i+3);}
            }
            void Slice(int a,int b,int c,int d){
                float start=V[a].z,end=V[b].z;
                bool increasing=end>start;
                float next=(increasing?Mathf.Floor(start/DeckSpan)+1:Mathf.Ceil(start/DeckSpan)-1)*DeckSpan;
                float t=0;
                while(t<1){
                    float u=(increasing?next<end-.005f:next>end+.005f)?(next-start)/(end-start):1;
                    if(u>t && (u==1 || Mathf.Abs((u-t)*(end-start))>.005f)){
                        int v=skin.V.Count;
                        Vertex(skin,a,b,t);Vertex(skin,a,b,u);
                        Vertex(skin,d,c,u);Vertex(skin,d,c,t);
                        IndexFace(skin,v,true);t=u;
                    }
                    next+=increasing?DeckSpan:-DeckSpan;
                }
            }
            // Loft caps are fans of triangles, e.g. the concrete slab below
            // the strip. Clip both those and skew faces before bay assignment.
            // A triangle between two parallel cuts has at most five corners.
            var cut=new (int a,int b,float t)[5];
            void SliceTriangle(int a,int b,int c){
                float min=Mathf.Min(V[a].z,Mathf.Min(V[b].z,V[c].z));
                float max=Mathf.Max(V[a].z,Mathf.Max(V[b].z,V[c].z));
                if(min==max){
                    IndexFace(skin,skin.V.Count,false);
                    Vertex(skin,a,a,0);Vertex(skin,b,b,0);Vertex(skin,c,c,0);
                    return;
                }
                for(float lo=Mathf.Floor(min/DeckSpan)*DeckSpan;lo<max;lo+=DeckSpan){
                    float hi=lo+DeckSpan;
                    int n=0;
                    void Edge(int p,int q){
                        float z=V[p].z,w=V[q].z;
                        if(z>=lo && z<=hi)cut[n++]=(p,p,0);
                        if(z<lo && w>lo)cut[n++]=(p,q,(lo-z)/(w-z));
                        if(z<hi && w>hi)cut[n++]=(p,q,(hi-z)/(w-z));
                        if(z>hi && w<hi)cut[n++]=(q,p,(hi-w)/(z-w));
                        if(z>lo && w<lo)cut[n++]=(q,p,(lo-w)/(z-w));
                    }
                    Edge(a,b);Edge(b,c);Edge(c,a);
                    for(int j=2;j<n;j++){
                        IndexFace(skin,skin.V.Count,false);
                        Vertex(skin,cut[0].a,cut[0].b,cut[0].t);
                        Vertex(skin,cut[j-1].a,cut[j-1].b,cut[j-1].t);
                        Vertex(skin,cut[j].a,cut[j].b,cut[j].t);
                    }
                }
            }
            for(int i=0;i<Triangles;i++){
                var target=i<stop?skin:buildings;
                int a=Index(3*i),b=Index(3*i+1),c=Index(3*i+2);
                bool quad=i+1<Triangles && Index(3*i+3)==a;
                int d=quad?Index(3*i+5):c;
                if(quad)i++;
                if(target==skin && quad && Mathf.Abs(V[a].z-V[c].z)>.02f &&
                    Mathf.FloorToInt(V[a].z/DeckSpan)!=Mathf.FloorToInt(V[c].z/DeckSpan)){
                    if(V[a].z==V[d].z && V[b].z==V[c].z){Slice(a,b,c,d);continue;}
                    if(V[a].z==V[b].z && V[c].z==V[d].z){Slice(b,c,d,a);continue;}
                }
                if(target==skin){
                    float min=Mathf.Min(Mathf.Min(V[a].z,V[b].z),Mathf.Min(V[c].z,V[d].z));
                    float max=Mathf.Max(Mathf.Max(V[a].z,V[b].z),Mathf.Max(V[c].z,V[d].z));
                    if((Mathf.Floor(min/DeckSpan)+1)*DeckSpan<max){
                        SliceTriangle(a,b,c);
                        if(quad)SliceTriangle(a,c,d);
                        continue;
                    }
                }
                int k=target.V.Count;
                Vertex(target,a,a,0);Vertex(target,b,b,0);Vertex(target,c,c,0);
                if(quad)Vertex(target,d,d,0);
                IndexFace(target,k,quad);
            }
            return skin;
        }
    }

    // A concourse, hotel and tower can share a draw call without becoming
    // a single damage target. Keep complete indexed faces in one bay and
    // preserve a stable key across changes to the level of detail.
    public sealed class FacilitySections {
        public readonly Batch Model;
        public readonly Housing Buildings;
        sealed class Section {
            public LandmarkShell.Face[] Faces;
            public List<LandmarkShell.Paint> Paint;
            public int Id,Count;
            public float Ground;
            public string Name;
        }
        public FacilitySections(Batch model,string site,float span=88,int firstTriangle=0,int stop=int.MaxValue,float floor=0,float deckWidth=0,float end=0,float start=0,int taxiSide=1){
            Model=model;
            if(firstTriangle<0 || firstTriangle>=model.Triangles)return;
            var byCell=new Dictionary<long,Section>();
            var order=new List<Section>();
            Section section=null;
            int previous=-1,shift=0;
            float ground=floor;
            int last=Math.Min(stop,model.Triangles);
            if(last<=firstTriangle)return;
            // One small index per source face replaces repeated growth and
            // copying of every bay's 44-byte collision faces. This first pass
            // also establishes the same stable bay order as the damage mask.
            int[] owners=new int[last-firstTriangle];
            for(int i=firstTriangle;i<last;i++){
                int a=model.Index(i*3),b=model.Index(i*3+1),c=model.Index(i*3+2);
                var pa=model.V[a];var pb=model.V[b];var pc=model.V[c];
                if(a!=previous){
                    previous=a;section=null;
                    bool quad=i+1<last && model.Index(i*3+3)==a;
                    var pd=quad?model.V[model.Index(i*3+5)]:pc;
                    // Runway-only models have a dedicated non-solid damage
                    // index. The terminal and launch masks exclude flat grade.
                    int style=model.Surface(a);
                    while(model.Grounds!=null && shift<model.Grounds.Count && model.Grounds[shift].Vertex<=a)
                        ground=model.Grounds[shift++].Height;
                    // Concrete is also used for above-grade walls. A material
                    // number alone must never immunise an entire storey.
                    float top=Mathf.Max(Mathf.Max(pa.y,pb.y),Mathf.Max(pc.y,pd.y));
                    if(deckWidth<=0 && top<=ground+.36f && style!=5 && style!=46 && style!=33)continue;
                    var mid=quad?(pa+pb+pc+pd)*.25f:(pa+pb+pc)/3;
                    int x=Mathf.FloorToInt(mid.x/span+.5f),z=Mathf.FloorToInt(mid.z/span+.5f);
                    if(deckWidth>0){
                        // Zero is the actual runway. Approach and edge hardware
                        // have their own stations, never close an intact lane.
                        bool along=mid.z>=start && mid.z<=end;
                        // A paved tail can share the last wheel station even
                        // when its midpoint is beyond the deck (LFPG 26R).
                        bool lane=Mathf.Abs(mid.x)<=deckWidth*.5f+1.5f && (along || top<=ground &&
                            Mathf.Min(Mathf.Min(pa.z,pb.z),Mathf.Min(pc.z,pd.z))<end-.005f &&
                            Mathf.Max(Mathf.Max(pa.z,pb.z),Mathf.Max(pc.z,pd.z))>start+.005f);
                        float across=mid.x*taxiSide;
                        bool taxi=along && (site.StartsWith("deck/KTTS/",StringComparison.Ordinal)
                            ?mid.x<0:across>0 && across<=236);
                        if(top<=ground+.36f && (lane || taxi))x=lane?0:1;
                        else x=2+Mathf.FloorToInt(Mathf.Abs(mid.x)/span)*2+(mid.x<0?1:0);
                        z=Mathf.FloorToInt(mid.z/span);
                    }
                    long key=((long)x<<32)|(uint)z;
                    if(!byCell.TryGetValue(key,out section)){
                        section=new Section{Id=order.Count+1,Ground=ground,Name=site+"/"+x+"/"+z};
                        order.Add(section);byCell.Add(key,section);
                    }else section.Ground=Mathf.Min(section.Ground,ground);
                }
                if(section==null)continue;
                model.AssignSection(a,b,c,section.Id);
                owners[i-firstTriangle]=section.Id;
                section.Count++;
            }
            if(order.Count==0)return;
            foreach(var part in order){
                part.Faces=new LandmarkShell.Face[part.Count];
                part.Count=0;
            }
            for(int i=0;i<owners.Length;i++){
                int owner=owners[i];
                if(owner==0)continue;
                var part=order[owner-1];
                int k=(firstTriangle+i)*3;
                int a=model.Index(k),b=model.Index(k+1),c=model.Index(k+2);
                // Live PAPI and sequenced flash materials do not consult the
                // ordinary lamp circuit. Detached optics become unlit metal.
                int material=model.Surface(a);
                bool optic=material==33 || material==46;
                if(!optic)LandmarkShell.Capture(ref part.Paint,model,firstTriangle+i,last,part.Count);
                part.Faces[part.Count++]=new LandmarkShell.Face{
                    A=model.V[a],B=model.V[b],C=model.V[c],Tint=optic?0x625f56:model.Tint(a),Style=optic?41:material
                };
            }
            Buildings=new Housing(2400);
            foreach(var part in order){
                var shell=new LandmarkShell(part.Name,part.Faces,part.Paint?.ToArray());
                int id=Buildings.AddLandmark(shell,Mathf.Max(part.Ground,shell.Extent.min.y));
                Buildings.All[id-1].LocalFloor=part.Ground;
                if(id!=part.Id)throw new InvalidOperationException("Facility mask order "+site);
            }
        }
    }
}
