using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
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
        public FacilitySections(Batch model,string site,float span=88,int firstTriangle=0,int stop=int.MaxValue,float floor=0){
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
                    // Keep pavement, deck markings, inset lamps and approach
                    // aids out of the structure index and the damage mask.
                    int style=model.Surface(a);
                    while(model.Grounds!=null && shift<model.Grounds.Count && model.Grounds[shift].Vertex<=a)
                        ground=model.Grounds[shift++].Height;
                    // Concrete is also used for above-grade walls. A material
                    // number alone must never immunise an entire storey.
                    if(style==33 || style==46 ||
                       Mathf.Max(Mathf.Max(pa.y,pb.y),Mathf.Max(pc.y,pd.y))<=ground+.36f)continue;
                    var mid=quad?(pa+pb+pc+pd)*.25f:(pa+pb+pc)/3;
                    int x=Mathf.FloorToInt(mid.x/span+.5f),z=Mathf.FloorToInt(mid.z/span+.5f);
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
                LandmarkShell.Capture(ref part.Paint,model,firstTriangle+i,last,part.Count);
                part.Faces[part.Count++]=new LandmarkShell.Face{
                    A=model.V[a],B=model.V[b],C=model.V[c],Tint=model.Tint(a),Style=model.Surface(a)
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
