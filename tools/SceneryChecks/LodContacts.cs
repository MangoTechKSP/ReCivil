using System;
using System.Collections.Generic;
using UnityEngine;

// Compile alongside City sources in a scratch CPU runner, not in Editor.
// The test deliberately uses the internal pane state and contact geometry.
namespace ReCivil {
    internal static class LodContacts {
        static Batch Wall(float z,int style){
            var b=new Batch();
            b.Face(new Vector3(-4,0,z),new Vector3(4,0,z),new Vector3(4,8,z),new Vector3(-4,8,z),0xffffff,style);
            return b;
        }
        static void Fixtures(){
            // Interleave two owners, including full 48-triangle groups and
            // a final partial group of almost coincident triangles.
            var lots=new List<Lot>{new Lot(),new Lot(),new Lot()};
            var b=new Batch();
            for(int i=0;i<210;i++){
                b.Seed=1+(i%2);
                var point=new Vector3(i/2,10+(i%2)*12,i*.000001f);
                b.Tri(point,point+Vector3.right*.9f,point+Vector3.up*.9f,0xffffff);
            }
            b.Seed=0;b.Tri(Vector3.zero,Vector3.right,Vector3.up,0);
            FixtureMesh.Build(lots,b);
            if(lots[2].Fittings!=null)throw new Exception("Unowned fitting");
            for(int k=0;k<2;k++){
                var f=lots[k].Fittings;int count=0;
                foreach(var face in f.CollisionFaces){
                    int offset=3*(2*count+k);
                    if(!face.A.Equals(b.V[b.Index(offset)]) || !face.B.Equals(b.V[b.Index(offset+1)]) ||
                       !face.C.Equals(b.V[b.Index(offset+2)]))throw new Exception("Changed fixture face");
                    var p=(face.A+face.B+face.C)/3;
                    if(!f.Sweep(p-Vector3.forward,p+Vector3.forward,out float t) || Mathf.Abs(t-.5f)>.00001f ||
                       !f.NearestFace(p,.01f,out var normal) || normal.z<.99f)throw new Exception("Fixture contact");
                    count++;
                }
                if(count!=105)throw new Exception("Lost fixture owner");
            }
        }
        public static void Check(){
            Fixtures();
            foreach(int style in new[]{5,9,31,46,47,58}){
                var material=Wall(1,style);
                if(!material.Powered(0))throw new Exception("Unswitched light material "+style);
            }
            var far=Wall(1,5);
            var glazing=Wall(0,18);
            var nearShell=new LandmarkShell("Facade test",Wall(1,5),far,glazing);
            var farShell=new LandmarkShell("Facade test",far,far,new Batch());
            var nearTile=new Housing(200);
            var farTile=new Housing(200);
            nearTile.AddLandmark(nearShell,0);
            farTile.AddLandmark(farShell,0);
            var a=new Vector3(0,4,-1);
            var b=new Vector3(0,4,2);
            var pane=new Vector3(0,4,0);
            var lot=nearTile.First(a,b,null,out var t,false);
            if(lot==null || Mathf.Abs(t-1f/3)>.001f || !nearShell.GlassAt(pane,out _))
                throw new Exception("Did not contact the near pane");
            nearShell.Broken=new GlassBreaks();
            nearShell.Broken.Add(pane,260,1);
            if(!nearShell.Sweep(a,b,out t) || Mathf.Abs(t-2f/3)>.001f)
                throw new Exception("Pane blocked the backing wall");
            var vertices=new List<Vector3>();
            nearShell.ContactGeometry(pane,20,vertices);
            if(vertices.Count<=6 || vertices.Count%3!=0)
                throw new Exception("Native clipping discarded the entire window");
            for(int i=0;i<vertices.Count;i+=3){
                var face=new LandmarkShell.Face{A=vertices[i],B=vertices[i+1],C=vertices[i+2]};
                if((LandmarkShell.Nearest(pane,face)-pane).sqrMagnitude<.0001f)
                    throw new Exception("Native collider sealed the hole");
            }
            var gone=new HashSet<int>{lot.Stamp};
            if(farTile.First(a,b,null,out t,false)==null || Mathf.Abs(t-2f/3)>.001f ||
               farTile.First(a,b,gone,out _,false)!=null || nearTile.First(a,b,gone,out _,false)!=null)
                throw new Exception("Near/far destruction key");
            var collapse=new Collapse(new Grid(4900,6160),lot,pane,Vector3.forward*50,
                                      2*StructureHealth.Capacity(lot),1);
            collapse.Settle();
            int powered=0;
            var m=collapse.MeshData;
            for(int i=0;i<m.V.Count;i++)if(m.Powered(i)){
                powered++;
                if(m.LampGain(i)!=0)throw new Exception("Unpowered wall retained lamp gain");
            }
            if(powered==0)throw new Exception("Power test had no emitting surface");
        }
    }
}
