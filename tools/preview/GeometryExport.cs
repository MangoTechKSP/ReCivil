using System;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ReCivil {
    public static class GeometryExport {
        static Batch Animal(int kind,float stride){
            var mesh=new Batch();
            var pose=new Matrix4x4[10];
            WildlifeArt.Articulate(new WildlifeArt.PoseState{Kind=kind,Size=1,Forward=Vector3.forward,
                Alert=.27f,Clock=1.35f,Stride=stride},Matrix4x4.identity,pose);
            for(int i=0;i<pose.Length;i++){
                var b=WildlifeArt.Sculpt.Build(WildlifeArt.Segment(kind,i));
                var m=pose[i];
                for(int j=0;j<b.Triangles*3;j+=3){
                    int a=b.Index(j),c=b.Index(j+1),d=b.Index(j+2);
                    mesh.Tri(m.MultiplyPoint3x4(b.V[a]),m.MultiplyPoint3x4(b.V[c]),m.MultiplyPoint3x4(b.V[d]),b.Tint(a));
                }
            }
            return mesh;
        }
        static Batch Ruin(int step){
            var g=new Grid(4900,6160){Complexity=2};
            var f=new Feature{Layer="building",H=24};
            f.Paths.Add(new System.Collections.Generic.List<Vector2>{new Vector2(-11,-8),new Vector2(-11,8),
                new Vector2(11,8),new Vector2(11,-8)});
            var d=new District(g);d.Build(new System.Collections.Generic.List<Feature>{f});
            var sim=new Collapse(g,d.Housing.All.Single(),new Vector3(0,9,-8),Vector3.forward*36,1e6f,2);
            for(int k=0;k<step;k++)sim.Advance(.05f);
            return sim.MeshData;
        }
        public static void Run(){
            var output=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
            foreach(var id in new[]{"101","Needle","Sands","LEMD","OTHH","VTBS","KIAD",
                "Tree2","Tree25","Tree26","Tree27","Tree28","Tree29","Jet","Escape","Balcony","Bison","Moose","Oryx","Zebra","Ruin0","Ruin20","Ruin40","Ruin160","Clock","Pearl","Petronas","USCapitol","KDEN","EGLL","RJTT","OMDB","ZBAD","WSSS","ZBAA","VHHH","KLAX","LFPG","EDDF","KJFK","RKSI","LTFM",
                "Fenchurch20","Leadenhall122","LloydsLondon","Orsay","NotreDameParis","PantheonParis","ArtScience","SingaporeFlyer","SupertreeGrove","TokyoMetroGov","Sensoji","ShinjukuPark","Seagram","GraceNY","Madison550","QVBSydney","SydneyTower","SydneyHall"}){
                var b=new Batch();var glass=new Batch();
                var site=Landmark.All.FirstOrDefault(s=>s.Id==id);
                if(id.StartsWith("Tree"))new Foliage(b).Model(int.Parse(id.Substring(4)));
                else if(id=="Jet"){
                    new ApronJet(b,0,1).Build();
                    for(int i=0;i<b.V.Count;i++)b.V[i]-=Vector3.right*186;
                }else if(id=="Escape" || id=="Balcony"){
                    var grid=id=="Escape"?new Grid(4825,6158):new Grid(8200,8200);
                    grid.Complexity=2;
                    var lot=new Feature{Layer="building",Class="apartments",H=22};
                    lot.Paths.Add(new System.Collections.Generic.List<Vector2>{new Vector2(-12,-15),new Vector2(-12,15),
                        new Vector2(12,15),new Vector2(12,-15),new Vector2(-12,-15)});
                    var district=new District(grid);district.Build(new System.Collections.Generic.List<Feature>{lot});
                    b=district.Buildings;glass=district.Details;
                }else if(id=="Bison")b=Animal(WildlifeArt.Bison,.48f);
                else if(id=="Moose")b=Animal(WildlifeArt.Moose,1.19f);
                else if(id=="Oryx")b=Animal(WildlifeArt.Oryx,.21f);
                else if(id=="Zebra")b=Animal(WildlifeArt.Zebra,1.34f);
                else if(id.StartsWith("Ruin"))b=Ruin(int.Parse(id.Substring(4)));
                else if(site==null)AirfieldArt.Build(b,3600,45,"09L","27R",true,true,true,id);
                else new Landmark(b,Vector3.zero,site,false,glass).Build();
                using(var f=new BinaryWriter(File.Create(Path.Combine(output,id+".bin")))){
                    f.Write(b.Triangles+glass.Triangles);
                    foreach(var part in new[]{b,glass})for(int i=0;i<part.Triangles*3;i++){
                        int n=part.Index(i);
                        Vector3 p=part.V[n];
                        if(!(p.sqrMagnitude<1e8f))throw new Exception("Invalid vertex "+id);
                        f.Write(p.x);f.Write(p.y);f.Write(p.z);f.Write(part.Tint(n));
                    }
                }
                Debug.Log("GeometryExport "+id+" "+(b.Triangles+glass.Triangles));
            }
            Debug.Log("GeometryExport PASS");
        }
    }
}
