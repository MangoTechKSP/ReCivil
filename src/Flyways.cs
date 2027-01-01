using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReCivil {
    // No dependence on Area lifetimes. Every draw reconstructs the formation
    // and its Earth-relative frame from universal time, including after warp.
    internal sealed partial class Flyways : IDisposable {
        readonly Material material;
        readonly Mesh[] meshes=new Mesh[4];
        readonly Matrix4x4[][] poses=new Matrix4x4[4][];
        readonly int[] counts=new int[4];
        struct HeightSample {
            public Flyway Route;
            public int Index;
            public double Ground;
        }
        readonly HeightSample[] samples=new HeightSample[128];

        public Flyways(Material fleet) {
            material=fleet;
            for(int i=0;i<4;i++)poses[i]=new Matrix4x4[52];
        }

        // Cache terrain, never floating-origin coordinates. Compute the same
        // clearance after reloading a tile or traversing a station boundary.
        double Ground(CelestialBody body,Flyway route,int index,int divisions){
            index=(index+divisions)%divisions;
            int key=index% samples.Length;
            ref var s=ref samples[key];
            if(s.Route==route && s.Index==index)return s.Ground;
            var p=route.Sample(index*(route.Circuit/divisions));
            double ground=body.TerrainAltitude(p.Lat,p.Lon,true);
            if(!(ground<12000 && ground> -15000))return double.NaN;
            s=new HeightSample{Route=route,Index=index,Ground=Math.Max(0,ground)};
            return s.Ground;
        }
        double Elevation(CelestialBody body,Flyway route,double station){
            int divisions=(int)Math.Ceiling(route.Circuit/64);
            double f=station*divisions/route.Circuit;
            int i=(int)f;
            f-=i;
            double middle=Math.Max(Ground(body,route,i,divisions),Ground(body,route,i+1,divisions));
            double a=Math.Max(middle,Ground(body,route,i-1,divisions));
            double b=Math.Max(middle,Ground(body,route,i+2,divisions));
            return route.Height+a+(b-a)*f*f*(3-2*f);
        }
        void Submit(int part,Matrix4x4 transform){
            if(!meshes[part])meshes[part]=Flyway.Model(part).Upload("ReCivil goose "+part);
            poses[part][counts[part]++]=transform;
        }
        static float Cycle(double time,double frequency,double offset)=>
            (float)(2*Math.PI*((time*frequency+offset)%1));
        void Formation(Flyway route,Matrix4x4 frame,double time,int flock,bool close,int size,float alarm){
            for(int i=0;i<size;i++){
                int slot=flock*16+i;
                if(Gone(route,slot))continue;
                float phase=Cycle(time,3.14+.021*i,flock*.131+i*.293);
                float beat=Mathf.Sin(phase);
                float stroke=Mathf.Max(alarm,Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.48f,.25f,
                    Mathf.Sin(Cycle(time,.14,flock*.17+i*.016)))));
                Vector3 p=Flyway.Slot(i,Cycle(time,.11,flock)/.74f);
                p.y+=.055f*beat*stroke;
                var pose=frame*Matrix4x4.TRS(p,Quaternion.Euler(2*stroke*beat,0,0),Vector3.one);
                activeBirds[birdCount++]=new BirdContact{Route=route,Slot=slot,
                    Centre=pose.MultiplyPoint3x4(Vector3.zero),Basis=frame.rotation,
                    Travel=frame.MultiplyVector(Vector3.forward*16)};
                if(!close){Submit(Flyway.Silhouette,pose);continue;}
                Submit(Flyway.Body,pose);
                for(int side=-1;side<=1;side+=2){
                    var arm=pose*Matrix4x4.TRS(new Vector3(side*.073f,.032f,0),
                        Quaternion.AngleAxis(side*(6+beat*32*stroke),Vector3.forward),new Vector3(side,1,1));
                    Submit(Flyway.Arm,arm);
                    Submit(Flyway.Hand,arm*Matrix4x4.TRS(new Vector3(.445f,0,0),
                        Quaternion.Euler(0,0,-4-19*stroke*Mathf.Cos(phase)),Vector3.one));
                }
            }
        }
        public void Draw(CelestialBody earth,ViewCone view,bool lite,double lat,double lon,Vessel vessel){
            ClearBirds();
            if(!SystemInfo.supportsInstancing || !material || !earth || !earth.pqsController)return;
            drawOrigin=earth.position;
            Array.Clear(counts,0,counts.Length);
            int budget=lite?1:2;
            double time=Planetarium.GetUniversalTime();
            float range=lite?1050:1850;
            foreach(var route in Flyway.Routes){
                if(budget==0)break;
                if(route.Distance2(lat,lon,out _)>2400*2400)continue;
                for(int i=0;i<route.Count && budget>0;i++){
                    double station=route.Station(time,i);
                    var p=route.Sample(station);
                    double dy=(p.Lat-lat)*Grid.R*Grid.Rad;
                    double dx=(p.Lon-lon)*Grid.R*Grid.Rad*Math.Cos(lat*Grid.Rad);
                    if(dx*dx+dy*dy>range*range)continue;
                    double height=Elevation(earth,route,station);
                    if(double.IsNaN(height))continue;
                    Vector3 point=(Vector3)earth.GetWorldSurfacePosition(p.Lat,p.Lon,height);
                    if(!view.Contains(point,85) || !view.Near(point,range))continue;
                    Vector3d normal=earth.GetSurfaceNVector(p.Lat,p.Lon);
                    Vector3 up=(Vector3)normal;
                    Vector3 north=(Vector3)(earth.GetSurfaceNVector(p.Lat+.001,p.Lon)-normal).normalized;
                    Vector3 right=Vector3.Cross(up,north).normalized;
                    Vector3 heading=north*(float)p.North+right*(float)p.East;
                    float alarm=0;
                    if(vessel && vessel.mainBody==earth){
                        Vector3 delta=point-(Vector3)vessel.CoM;
                        Vector3 speed=(Vector3)vessel.srf_velocity-heading*16;
                        float ahead=Mathf.Clamp(Vector3.Dot(delta,speed)/(speed.sqrMagnitude+1),0,1.3f);
                        alarm=Mathf.SmoothStep(0,1,Mathf.InverseLerp(155,28,(delta-speed*ahead).magnitude));
                        point+=up*(48*alarm);
                    }
                    var frame=Matrix4x4.TRS(point,Quaternion.LookRotation(heading,up),Vector3.one);
                    Formation(route,frame,time,i,view.Near(point,lite?180:380),lite?9:13,alarm);
                    budget--;
                }
            }
            for(int i=0;i<4;i++)if(counts[i]>0)
                Graphics.DrawMeshInstanced(meshes[i],0,material,poses[i],counts[i],null,
                    ShadowCastingMode.Off,true,15,null,LightProbeUsage.Off,null);
        }
        public void Dispose(){
            ResetBirds();
            foreach(var mesh in meshes)if(mesh)UnityEngine.Object.Destroy(mesh);
        }
    }
}
