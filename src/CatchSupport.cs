using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    internal sealed partial class Starbase {
        // No persisted state, joints, position corrections, throttle or attitude commands.
        bool requestSupport;
        Vessel supported;
        float load,contactHeight,requestedLift;
        readonly HashSet<Rigidbody> bodies=new HashSet<Rigidbody>();
        public bool Supporting=>!ReferenceEquals(supported,null);
        public bool SupportRequested=>requestSupport || Supporting;

        public void ReleaseSupport(){
            if(SupportRequested){
                armed=false;alignedTime=0;targetAngle=Open;targetHeight=Park;
                state="star.park";
            }
            supported=null;requestSupport=false;requestedLift=height;load=0;bodies.Clear();
        }

        // A compressive spring. At one Earth gravity the load settles about 27 cm
        // below first contact. The rail can never pull a departing craft down.
        public static double Compression(double displacement,double velocity){
            if(!(Math.Abs(displacement)<=1.25 && Math.Abs(velocity)<=3))return 0;
            return Math.Max(0,Math.Min(22,-36*displacement-11*velocity));
        }
        public static double LiftStep(double here,double requested,double dt){
            if(!(here>=24 && here<=132 && requested>=24 && requested<=132 && dt>0 && dt<=.05))return 0;
            return Math.Max(-.3*dt,Math.Min(.3*dt,requested-here));
        }
        public static double Centering(double offset,double velocity){
            if(!(Math.Abs(offset)<=2 && Math.Abs(velocity)<=3))return 0;
            return Math.Max(-3,Math.Min(3,-4*offset-4*velocity));
        }
        public static bool Contact(bool loaded,double offset,double delta,double speed,double rise,double upright){
            return offset>=0 && offset<=(loaded?2:.75) && delta>=(loaded?-1.25:-.35) &&
                delta<=(loaded?.65:.35) && speed>=0 && speed<=(loaded?3:.8) &&
                Math.Abs(rise)<=speed+.01 && rise<=(loaded?1.2:.35) &&
                upright>=(loaded?.94:.985) && upright<=1.001;
        }

        public void Physics(CelestialBody earth,bool transferring){
            var v=FlightGlobals.ActiveVessel;
            if(Offline || !requestSupport || !tracking || !armed || service || transferring || !earth || !root ||
                !v || observed!=v || (Supporting && supported!=v) || v.mainBody!=earth || v.isEVA ||
                v.packed || !v.loaded || !v.ReferenceTransform || v.LandedOrSplashed || !v.rootPart ||
                v.state==Vessel.State.DEAD || TimeWarp.CurrentRate!=1 || !(Time.fixedDeltaTime>0 && Time.fixedDeltaTime<=.05f)){
                ReleaseSupport();return;
            }
            if(angle>.1f || alignedTime<.65f || state!="star.hold" || swivel<89.9f){
                if(Supporting)ReleaseSupport();
                return;
            }

            // Recompute in the current physics frame, even between two rendered frames.
            Vector3 up=earth.GetSurfaceNVector(Lat,Lon);
            Vector3 east=earth.GetSurfaceNVector(0,Lon+90);
            var north=Vector3.Cross(up,east).normalized;
            var p=v.transform.position-(Vector3)earth.GetWorldSurfacePosition(Lat,Lon,altitude);
            Vector3 velocity=v.srf_velocity;
            float y=Vector3.Dot(p,up)+pinHeight,vy=Vector3.Dot(velocity,up);
            float x=Vector3.Dot(p,east),z=Vector3.Dot(p,north);
            float offset=Mathf.Sqrt(x*x+z*z);
            float delta=y-(Supporting?contactHeight:height+Rail);
            if(!Contact(Supporting,offset,delta,velocity.magnitude,vy,Vector3.Dot(v.ReferenceTransform.up,up))){
                if(Supporting)ReleaseSupport();
                return;
            }
            bodies.Clear();
            foreach(var part in v.parts){
                if(!part || part.vessel!=v || part.PermanentGroundContact || part.GroundContact){
                    ReleaseSupport();return;
                }
                var rb=part.rb;
                if(rb && !rb.isKinematic)bodies.Add(rb);
            }
            if(bodies.Count==0){ReleaseSupport();return;}
            if(!Supporting){supported=v;contactHeight=y;requestedLift=height;delta=0;}
            float travel=(float)LiftStep(height,requestedLift,Time.fixedDeltaTime);
            height+=travel;contactHeight+=travel;targetHeight=height;
            load=(float)Compression(delta-travel,vy-travel/Time.fixedDeltaTime);
            var acceleration=up*load+east*(float)Centering(x,Vector3.Dot(velocity,east))+
                north*(float)Centering(z,Vector3.Dot(velocity,north));
            // Multiple physicsless parts may share a parent body. Accelerate it once.
            foreach(var rb in bodies)rb.AddForce(acceleration,ForceMode.Acceleration);
            bodies.Clear();
        }
    }
}
