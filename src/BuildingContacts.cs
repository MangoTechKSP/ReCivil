using System;
using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ReCivil {
    // Native KSP collisions are opt-in. Never build a physics scene for a remote camera.
    internal sealed partial class BuildingContacts {
        const float Range=145,Refresh=65;
        // The outer band allows a partial surface to remain active as the
        // vessel moves. Coordinates are tile-local across floating-origin shifts.
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<int> indices=new List<int>();
        struct Candidate {
            public Area Area;
            public Lot Lot;
            public float Distance;
            public Vector3 Local;
        }
        readonly Dictionary<Lot,BuildingSurface> live=new Dictionary<Lot,BuildingSurface>();
        readonly List<Candidate> candidates=new List<Candidate>();
        readonly List<Lot> nearby=new List<Lot>(),remove=new List<Lot>();
        readonly HashSet<Lot> wanted=new HashSet<Lot>();
        float next;
        public int Count=>live.Count;
        internal bool Damage;
        Destruction sink;
        bool reduced;

        internal void Resolve(BuildingSurface surface,Collision collision){
            // A wing can stop at the wall before a swept part centre enters it.
            // Feed the same burst limiter as the ordinary sweep, without
            // applying a second force to the craft or creating a rigid body.
            if(!Damage || sink==null || !ContactOptions.SolidBuildings || MapView.MapIsEnabled ||
               FlightDriver.Pause || TimeWarp.CurrentRate>4 || collision.contactCount==0)return;
            var area=surface.Owner;var lot=surface.Lot;
            if(!area.Root || area.Destroyed.Contains(lot.Stamp))return;
            var part=collision.collider.GetComponentInParent<Part>();
            var v=part?part.vessel:null;
            if(!v || !v.loaded || v.packed || v.isEVA)return;
            Vector3 relative=collision.relativeVelocity;
            var hit=collision.GetContact(0);
            float normalSpeed=Mathf.Abs(Vector3.Dot(relative,hit.normal));
            if(normalSpeed<1.5f)return;
            var t=area.Root.transform;
            // Unity reports the velocity relative to the receiving surface.
            // Orient it towards the struck wall, including a reversing craft.
            Vector3 travel=(Vector3)v.srf_velocity;
            if(Vector3.Dot(relative,travel)<0)relative=-relative;
            float energy=.5f*(float)v.GetTotalMass()*relative.sqrMagnitude;
            sink.Strike(area,lot,t.InverseTransformPoint(hit.point),t.InverseTransformDirection(relative),
                        energy,reduced,false,v.id);
        }
        public bool Paused{get;private set;}
        public void Clear(){
            sink=null;
            ForgetWindow();
            foreach(var face in live.Values)if(face)face.Release();
            live.Clear();candidates.Clear();nearby.Clear();wanted.Clear();next=0;
            vertices.Clear();indices.Clear();
            vertices.Capacity=indices.Capacity=0;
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
            ForgetWindow();
            foreach(var pair in live)if(!pair.Value || pair.Value.Owner==area)remove.Add(pair.Key);
            Prune();
            candidates.Clear();nearby.Clear();wanted.Clear();next=0;
        }
        public void Tick(Destruction areas,Vessel v,bool ordinary,bool lite,CelestialBody hidden){
            sink=areas;reduced=lite;
            Paused=!v || !v.loaded || v.packed || v.srfSpeed>50 || v.heightFromTerrain>1500;
            if(Paused){if(live.Count>0 || candidates.Count>0)Clear();return;}
            foreach(var pair in live){
                var face=pair.Value;
                if(!face || !face.Owner.Solid || face.Owner.Destroyed.Contains(pair.Key.Stamp) || !face.Owner.Root || !face.Owner.Root.activeInHierarchy || (!ordinary && pair.Key.Shell==null) || (face.Owner.Rubble.ContainsKey(pair.Key.Stamp) && pair.Key.Shell?.Broken==null) || face.Holes!=(pair.Key.Shell?.Broken?.Revision??0))
                    remove.Add(pair.Key);
            }
            Prune();
            if(Time.fixedTime<next)return;
            next=Time.fixedTime+.10f;
            var com=v.CoM;
            var centre=(Vector3)com;
            bool sleeping=hidden!=null;
            var window=sleeping?new Window(hidden.GetLatitude(com),hidden.GetLongitude(com)):default;
            candidates.Clear();
            var subset=sleeping?NearbyAreas(areas,window):null;
            int total=sleeping?subset.Count:areas.AreaCount;
            for(int i=0;i<total;i++){
                var a=sleeping?subset[i]:areas.At(i);
                if(!a.Solid || a.Housing.All.Count==0)continue;
                float reach=a.Housing.Reach+Range;
                bool wake=sleeping && !a.IsFacility;
                if(wake && !window.MayReach(a.G,reach))continue;
                if(!a.Root || !a.Root.activeInHierarchy)continue;
                if(wake)a.Rebase(hidden);
                var p=a.Root.transform.InverseTransformPoint(centre);
                if(Mathf.Abs(p.x)>reach || Mathf.Abs(p.z)>reach)continue;
                nearby.Clear();
                a.Housing.Nearby(p,Range,ordinary,nearby);
                foreach(var lot in nearby){
                    if(a.Destroyed.Contains(lot.Stamp) || (a.Rubble.ContainsKey(lot.Stamp) && lot.Shell?.Broken==null))continue;
                    // Modest hysteresis keeps an existing surface stable near the budget boundary.
                    candidates.Add(new Candidate{Lot=lot,Area=a,Local=p,Distance=lot.DistanceSquared(p)*(live.ContainsKey(lot)?.8f:1)});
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
                bool exists=live.TryGetValue(c.Lot,out var face);
                if(exists && (!face.Partial || (face.Anchor-c.Local).sqrMagnitude<Refresh*Refresh))continue;
                bool partial=false;
                Mesh mesh;
                int triangles;
                if(c.Lot.Shell!=null){
                    partial=c.Lot.Shell.ContactGeometry(c.Local,Range+2*Refresh,vertices);
                    if(vertices.Count==0){
                        if(exists){face.Release();live.Remove(c.Lot);}
                        continue;
                    }
                    triangles=vertices.Count/3;
                    for(int j=indices.Count;j<vertices.Count;j++)indices.Add(j);
                    mesh=new Mesh{name="ReCivil structural contact"};
                    if(vertices.Count>=65535)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                    mesh.SetVertices(vertices);
                    mesh.SetTriangles(indices,0,vertices.Count,0);
                }else{
                    var shape=District.SolidSurface(c.Lot);
                    triangles=shape.Triangles;
                    if(triangles==0)continue;
                    mesh=shape.Upload("ReCivil collision",true);
                }
                if(!exists){
                    var go=new GameObject("ReCivil building contact"){layer=15};
                    go.transform.SetParent(c.Area.Root.transform,false);
                    face=go.AddComponent<BuildingSurface>();
                    face.Owner=c.Area;face.Lot=c.Lot;face.Manager=this;
                    face.Contact=go.AddComponent<MeshCollider>();
                    live.Add(c.Lot,face);
                }
                var previous=face.Mesh;
                face.Mesh=mesh;face.Contact.sharedMesh=mesh;
                face.Partial=partial;face.Anchor=c.Local;
                face.Holes=c.Lot.Shell?.Broken?.Revision??0;
                if(previous)Object.Destroy(previous);
                budget-=triangles>1500?4:1;
            }
        }
    }

    // Registered only by the optional solid-building mode.
    public sealed class BuildingSurface:MonoBehaviour {
        internal Area Owner;
        internal Lot Lot;
        internal int Holes;
        internal Mesh Mesh;
        internal MeshCollider Contact;
        internal BuildingContacts Manager;
        void OnCollisionEnter(Collision collision){
            if(isActiveAndEnabled)Manager?.Resolve(this,collision);
        }
        internal Vector3 Anchor;
        internal bool Partial;
        internal void Release(){
            Manager=null;
            gameObject.SetActive(false);
            ReleaseMesh();
            Object.Destroy(gameObject);
        }
        void OnDestroy(){ReleaseMesh();}
        void ReleaseMesh(){
            if(Mesh)Object.Destroy(Mesh);
            Mesh=null;
        }
    }
}
