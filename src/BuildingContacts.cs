using System;
using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ReCivil {
    // Native KSP collisions are opt-in. Never build a physics scene for a remote camera.
    internal sealed class BuildingContacts {
        const float Range=145;
        struct Candidate {
            public Area Area;
            public Lot Lot;
            public float Distance;
        }
        readonly Dictionary<Lot,BuildingSurface> live=new Dictionary<Lot,BuildingSurface>();
        readonly List<Candidate> candidates=new List<Candidate>();
        readonly List<Lot> nearby=new List<Lot>(),remove=new List<Lot>();
        readonly HashSet<Lot> wanted=new HashSet<Lot>();
        float next;
        public int Count=>live.Count;
        public bool Paused{get;private set;}
        public void Clear(){
            foreach(var face in live.Values)if(face)face.Release();
            live.Clear();candidates.Clear();nearby.Clear();wanted.Clear();next=0;
        }
        void Prune(){
            foreach(var lot in remove){
                var face=live[lot];
                if(face)face.Release();
                live.Remove(lot);
            }
            remove.Clear();
        }
        public void Detach(Area area){
            foreach(var pair in live)if(!pair.Value || pair.Value.Owner==area)remove.Add(pair.Key);
            Prune();
            candidates.Clear();nearby.Clear();wanted.Clear();next=0;
        }
        public void Tick(List<Area> areas,Vessel v,bool ordinary,bool lite){
            Paused=!v || !v.loaded || v.packed || v.srfSpeed>50 || v.heightFromTerrain>1500;
            if(Paused){if(live.Count>0 || candidates.Count>0)Clear();return;}
            foreach(var pair in live){
                var face=pair.Value;
                if(!face || (!ordinary && pair.Key.Shell==null) || face.Owner.Rubble.ContainsKey(pair.Key.Stamp))
                    remove.Add(pair.Key);
            }
            Prune();
            if(Time.fixedTime<next)return;
            next=Time.fixedTime+.10f;
            var centre=(Vector3)v.CoM;
            candidates.Clear();
            foreach(var a in areas){
                var p=a.Root.transform.InverseTransformPoint(centre);
                float reach=a.Housing.Reach+Range;
                if(Mathf.Abs(p.x)>reach || Mathf.Abs(p.z)>reach)continue;
                nearby.Clear();
                a.Housing.Nearby(p,Range,ordinary,nearby);
                foreach(var lot in nearby){
                    if(a.Rubble.ContainsKey(lot.Stamp))continue;
                    // Modest hysteresis keeps an existing surface stable near the budget boundary.
                    candidates.Add(new Candidate{Lot=lot,Area=a,Distance=lot.DistanceSquared(p)*(live.ContainsKey(lot)?.8f:1)});
                }
            }
            candidates.Sort((a,b)=>a.Distance.CompareTo(b.Distance));
            int count=Math.Min(candidates.Count,lite?20:48);
            wanted.Clear();
            for(int i=0;i<count;i++)wanted.Add(candidates[i].Lot);
            foreach(var lot in live.Keys)if(!wanted.Contains(lot))remove.Add(lot);
            Prune();
            int budget=lite?2:4;
            for(int i=0;i<count && budget>0;i++){
                var c=candidates[i];
                if(live.ContainsKey(c.Lot))continue;
                var shape=District.SolidSurface(c.Lot);
                if(shape.Triangles==0)continue;
                var go=new GameObject("ReCivil building contact"){layer=15};
                go.transform.SetParent(c.Area.Root.transform,false);
                var face=go.AddComponent<BuildingSurface>();
                face.Owner=c.Area;face.Lot=c.Lot;
                live.Add(c.Lot,face);
                face.Mesh=shape.Upload("ReCivil collision",true);
                go.AddComponent<MeshCollider>().sharedMesh=face.Mesh;
                budget-=shape.Triangles>1500?4:1;
            }
        }
    }

    // Solid surfaces exist only while destruction is off.
    public sealed class BuildingSurface:MonoBehaviour {
        internal Area Owner;
        internal Lot Lot;
        internal Mesh Mesh;
        internal void Release(){
            gameObject.SetActive(false);
            if(Mesh)Object.Destroy(Mesh);
            Object.Destroy(gameObject);
        }
    }
}
