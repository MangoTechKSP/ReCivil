using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    internal sealed partial class Starbase {
        // Approximate local placements from FAA figure 1. The assembly yard has
        // its own geographic anchor, well outside the footprint of the pads.
        internal const float PadBearing=86;
        internal Destruction Damage;
        enum FacilityKind { Farm, SecondPad, Factory }
        static readonly (FacilityKind Kind,double Lat,double Lon,float Bearing)[] placement={
            (FacilityKind.Farm,Lat+106/111195.0,Lon-78/100120.0,10),
            (FacilityKind.SecondPad,Lat+52/111195.0,Lon-369/100120.0,176),
            (FacilityKind.Factory,25.98635,-97.18834,44)
        };
        readonly Facility[] facilities=Array.ConvertAll(placement,p=>new Facility(p.Kind,p.Lat,p.Lon,p.Bearing));
        static void ReserveFacilities(Grid grid){
            if(grid.Clearances==null)grid.Clearances=new List<Grid.Clearance>();
            foreach(var p in placement)Facility.Reserve(grid,p.Kind,p.Lat,p.Lon,p.Bearing);
        }
        void UpdateFacilities(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite){
            foreach(var area in facilities){
                try{area.Tick(earth,material,lat,lon,active,lite,Damage);}
                catch(Exception ex){
                    area.Dispose();area.Failed=true;
                    Debug.LogWarning("[ReCivil] Starbase "+area.Kind+" scenery suspended: "+ex.Message);
                }
            }
        }

        // A decorative yard can be culled or rebuilt independently of the live
        // catch tower. No rigid bodies, triggers or additional launch entries.
        sealed class Facility : IDisposable {
            readonly FacilitySurface contact=new FacilitySurface();
            internal readonly FacilityKind Kind;
            internal bool Failed;
            internal readonly double latitude,longitude;
            internal readonly float bearing;
            GameObject root;
            Mesh mesh;
            double ground;
            bool detailed;
            internal Facility(FacilityKind kind,double lat,double lon,float angle){
                Kind=kind;latitude=lat;longitude=lon;bearing=angle;
            }
            PadGrade grade;
            internal static void Reserve(Grid grid,FacilityKind kind,double lat,double lon,float angle){
                ClearWorks(grid,grid.Local(lat,lon),angle,WorksExtent(kind.ToString()));
            }
            internal void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite,Destruction damage){
                if(Failed)return;
                double x=(lon-longitude)*100120,z=(lat-latitude)*111195;
                double d=x*x+z*z,limit=(lite?5200:7800)+(root?550:0);
                if(!active || !earth || !material || !(d<limit*limit)){
                    if(root){
                        if(d>limit*limit)Dispose();
                        else if(root.activeSelf)root.SetActive(false);
                    }
                    return;
                }
                bool near=!lite && d<(detailed?1800*1800:1500*1500);
                if(!root){
                    if(grade==null)grade=new PadGrade(WorksExtent(Kind.ToString()));
                    if(!ReadGrade(grade,earth,latitude,longitude,bearing,5))return;
                    ground=grade.Level;
                    root=new GameObject("ReCivil Starbase "+Kind,typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
                    var r=root.GetComponent<MeshRenderer>();
                    r.sharedMaterial=material;
                    r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
                }
                if(!mesh || detailed!=near && !contact.Busy){
                    string key="Starbase/"+Kind;
                    var batch=new SiteWorks(near).Build(Kind);
                    int stop=batch.Triangles;
                    grade.Foundation(batch,!near);
                    var sections=new FacilitySections(batch,key,74,0,stop);
                    var next=sections.Model.Upload("Starbase "+Kind);
                    if(mesh)Object.Destroy(mesh);
                    mesh=next;detailed=near;
                    root.GetComponent<MeshFilter>().sharedMesh=mesh;
                    contact.Bind(damage,key,root,sections);
                    root.GetComponent<MeshRenderer>().shadowCastingMode=near?ShadowCastingMode.On:ShadowCastingMode.Off;
                }
                var up=earth.GetSurfaceNVector(latitude,longitude);
                var north=earth.GetSurfaceNVector(latitude+.001,longitude)-up;
                root.transform.SetPositionAndRotation(
                    (Vector3)earth.GetWorldSurfacePosition(latitude,longitude,ground),
                    Quaternion.LookRotation((Vector3)north.normalized,(Vector3)up)*Quaternion.Euler(0,bearing,0));
                if(!root.activeSelf)root.SetActive(true);
            }
            internal void Hide(){
                if(root && root.activeSelf)root.SetActive(false);
            }
            public void Dispose(){
                if(root){root.SetActive(false);Object.Destroy(root);}
                if(mesh)Object.Destroy(mesh);
                contact.Dispose();root=null;mesh=null;detailed=false;grade=null;
            }
        }

        // The shoe slides only at the inboard stop. It withdraws before the
        // boom slews. The existing hoist interlock stays closed until it parks.
        internal static void ServiceStep(bool requested,bool centred,float dt,ref float swivel,ref float travel){
            if(!(dt>0 && dt<=.1f))return;
            bool engage=requested && centred && swivel<=-12;
            travel=Mathf.MoveTowards(travel,engage?1.35f:0,dt*(engage?.88f:6.75f));
            if(travel==0)swivel=Mathf.MoveTowards(swivel,requested?-12:90,dt*(requested?12:38));
        }

        sealed partial class Steelwork {
            public Batch ServicePlate(){
                origin=V(.46f,0,0);
                Box(.34f,2.65f,-.36f,2.52f,Iron,41,.06f,24.5f);
                Box(.19f,2.43f,-.19f,2.35f,Steel,41,-.18f,24.5f);
                for(int i=-1;i<=1;i++)for(int j=0;j<2;j++){
                    float z=24.5f+i*.75f,y=.53f+1.09f*j;
                    Beam(V(-.28f,y,z),V(1.64f,y,z),.31f,Iron,41,16);
                    Beam(V(-.32f,y,z),V(-.22f,y,z),.23f,Ochre,42,16);
                    var c=V(-.313f,y,z);
                    for(int k=0;k<16;k++){
                        float a=k*Mathf.PI/8,b=(k+1)*Mathf.PI/8;
                        m.Tri(World(c),World(c+V(0,.23f*Mathf.Sin(a),.23f*Mathf.Cos(a))),
                            World(c+V(0,.23f*Mathf.Sin(b),.23f*Mathf.Cos(b))),Dark,41);
                    }
                }
                return m;
            }
            void ServiceLines(){
                // Four return lines, swing cylinder, protective hood and pivot collars.
                for(int j=0;j<4;j++){
                    float x=-.84f+.56f*j,y=.36f+.23f*(j&1);
                    Beam(V(x,y,1.6f),V(x,y,23.2f),.18f,j<2?Steel:White,0,6);
                    Beam(V(x,y,1.6f),V(x,3.3f,-.7f),.18f,Steel,41,6);
                }
                for(int i=0;i<=5;i++)Box(i==0?2.48f:2.9f,.17f,.01f,.27f,Iron,41,0,3+i*3.7f);
                for(int s=-1;s<=1;s+=2){
                    float x=1.12f*s;
                    Beam(V(x,2.39f,2),V(x,6.28f,1.1f),.21f,Frame,41,6);
                    Beam(V(x,6.28f,1.1f),V(x,2.35f,15),.105f,Steel,41,4);
                    Beam(V(x,6.28f,1.1f),V(x,2.35f,21),.115f,Steel,41,4);
                    Drum(14,1.53f,1.53f,3.18f*s-.18f,3.18f*s+.18f,Iron);
                }
                Box(2.36f,2.9f,2.5f,2.84f,Iron,41,.4f,24.31f);
                Loft(Rect(1.56f,2.69f,-.59f,1,24.47f),Rect(1.19f,2.48f,2.5f,1,24.47f),Frame,41);
                for(int i=0;i<6;i++)Box(.31f,.16f,-.39f,2.37f,Steel,41,1.68f,23.4f+.43f*i);
                for(int j=0;j<3;j++)
                    Beam(V(.68f,.45f+j*.62f,23.12f),V(.68f,.45f+j*.62f,25.99f),.17f,Steel,41,8);
            }
            void BoosterInterface(){
                // Shielded mount-side service cabinet, pipe riser and
                // triangular brackets. These stop outside the central bore.
                Box(5.95f,3.3f,10.4f,15.7f,Iron,41,0,-9.58f);
                Loft(Rect(5.78f,4.22f,15.7f,0,-9.34f),Rect(5.16f,2.46f,18.14f,0,-8.62f),Frame,41);
                Box(5.25f,2.57f,18.14f,18.31f,Brace,41,0,-8.62f);
                for(int s=-1;s<=1;s+=2){
                    Beam(V(s*2.54f,4,-10),V(s*2.54f,11.2f,-10),.32f,Frame,41,6);
                    Beam(V(s*2.54f,4,-10),V(s*2.54f,11.2f,-7.4f),.27f,Iron,41,6);
                    for(int j=0;j<3;j++){
                        float x=s*(.45f+j*.68f);
                        Beam(V(x,1.42f,-18),V(x,1.42f,-10.7f),.28f,Steel,41,8);
                        Beam(V(x,1.42f,-10.7f),V(x,10.41f,-10.7f),.28f,Steel,41,8);
                        Beam(V(x,16.74f,-7.5f),V(x,16.74f,-6.54f),.26f,Ochre,42,8);
                    }
                }
                for(int j=0;j<3;j++)Box(5.68f,1.34f,0,1.2f,Concrete,43,0,-13-j*2);
            }
            void ArmRigging(){
                for(int i=0;i<3;i++){
                    float z=3.6f+i*4.2f;
                    Beam(V(-1.07f,1.81f,z),V(1.07f,1.81f,z),.16f,Frame,41,6);
                    Beam(V(-1.39f,-1.31f,z),V(1.39f,-1.31f,z),.29f,Ochre,42,8);
                }
                for(int s=-1;s<=1;s+=2){
                    float x=1.17f*s;
                    Beam(V(x,-1.55f,1),V(x,-1.55f,13.1f),.14f,Steel,41,6);
                    Beam(V(x,-1.55f,13.1f),V(x,-1.55f,31),.095f,Iron,41,6);
                    Beam(V(x,1.65f,28),V(x,-1.65f,34.7f),.21f,Iron,41,4);
                }
                for(int i=0;i<10;i++)
                    Beam(V(-.91f,-1.78f,3.5f*i),V(.91f,-1.78f,3.5f*(i+1)),.128f,Frame,41,4);
                Box(2.33f,.29f,.55f,.74f,Frame,41,0,35.02f);
            }
        }
    }
}
