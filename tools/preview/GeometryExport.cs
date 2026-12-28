using System;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ReCivil {
    public static class GeometryExport {
        public static void Run(){
            var output=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
            foreach(var id in new[]{"Clock","Pearl","Petronas","USCapitol","KDEN","EGLL","RJTT","OMDB","ZBAD","WSSS","ZBAA","VHHH","KLAX","LFPG","EDDF","KJFK",
                "Fenchurch20","Leadenhall122","LloydsLondon","Orsay","NotreDameParis","PantheonParis","ArtScience","SingaporeFlyer","SupertreeGrove","TokyoMetroGov","Sensoji","ShinjukuPark","Seagram","GraceNY","Madison550","QVBSydney","SydneyTower","SydneyHall"}){
                var b=new Batch();var glass=new Batch();
                var site=Landmark.All.FirstOrDefault(s=>s.Id==id);
                if(site==null)AirfieldArt.Build(b,3600,45,"09L","27R",true,true,true,id);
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
