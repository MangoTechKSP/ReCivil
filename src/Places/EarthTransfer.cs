using System;
using UnityEngine;

namespace ReCivil
{
    // Commands are owned by one flight scene and one vessel. No debug toolbar,
    // persistent cheats, scene reload, or change of celestial body.
    internal sealed class EarthTransfer
    {
        internal sealed class Target
        {
            public Vessel Craft;
            public double Lat,Lon,Height,Heading,Pitch;
            public bool Descend;
        }
        public Target Pending {get;private set;}
        public string Message {get;private set;}
        Target arriving;
        double targetAsl;
        Vector3 localCentre;
        float settle;
        int samples,corrections;
        bool landing,focusGuard;
        public bool Landing => landing && arriving!=null && !focusGuard;
        public bool Busy => Pending!=null || arriving!=null;
        public void ClearMessage(){if(!Busy)Message=null;}
        void ReleaseFocus(){
            if(!focusGuard)return;
            focusGuard=false;
            TransferFocus.End();
        }
        public void Stop(){
            ReleaseFocus();
            Pending=null;arriving=null;landing=false;Message=null;
        }
        public void Queue(Target target){Pending=target;Message="Moving…";}
        internal static bool OnEarth(Vessel v) => v && v.mainBody && v.mainBody.pqsController &&
            v.mainBody==FlightGlobals.GetBodyByName("Earth");
        internal static bool Ready(Vessel v) => FlightGlobals.ready && v && FlightGlobals.ActiveVessel==v &&
            v.state!=Vessel.State.DEAD && v.loaded && !v.packed && v.rootPart && v.ReferenceTransform &&
            !v.isEVA && !FlightDriver.Pause && TimeWarp.CurrentRate==1 && Time.timeScale>0f;
        static bool Occupied(Target t,double asl)
        {
            Vessel v=t.Craft;
            var body=v.mainBody;
            foreach(var other in FlightGlobals.Vessels)
            {
                if(!other || other==v || other.state==Vessel.State.DEAD || other.mainBody!=body)continue;
                double clearance=10+v.vesselSize.magnitude*.5+Math.Max(10,other.vesselSize.magnitude*.5);
                if((!t.Descend || other.altitude>asl) && Math.Abs(other.altitude-asl)>clearance)continue;
                if(Coordinates.Distance(t.Lat,t.Lon,other.latitude,other.longitude,body.Radius)<clearance)return true;
            }
            return false;
        }

        internal static Quaternion Attitude(Vessel v,Target t)
        {
            // Reference +Y points along the nose, -Z through the top of the cockpit.
            // Longitude + 90 on the equator gives east even at either pole.
            var body=v.mainBody;
            Vector3 up=body.GetSurfaceNVector(t.Lat,t.Lon);
            Vector3 east=body.GetSurfaceNVector(0,t.Lon+90);
            Vector3 north=Vector3.Cross(east,up).normalized;
            float h=(float)t.Heading*Mathf.Deg2Rad,p=(float)t.Pitch*Mathf.Deg2Rad;
            var forward=north*Mathf.Cos(h)+east*Mathf.Sin(h);
            var nose=forward*Mathf.Cos(p)+up*Mathf.Sin(p);
            var roof=up*Mathf.Cos(p)-forward*Mathf.Sin(p);
            return Quaternion.LookRotation(-roof,nose)*Quaternion.Inverse(v.ReferenceTransform.rotation)*v.transform.rotation;
        }

        // Project each part's current bounds onto the requested vertical in craft space.
        // This accounts for a high centre of mass, pitched aircraft and extended gear.
        internal static double Clearance(Target t,Quaternion attitude)
        {
            var v=t.Craft;
            Vector3 up=v.mainBody.GetSurfaceNVector(t.Lat,t.Lon);
            var axis=v.transform.rotation*Quaternion.Inverse(attitude)*up;
            float below=0;
            foreach(var part in v.parts)
            {
                if(!part)continue;
                var c=part.collider;
                var bounds=c && c.enabled && !c.isTrigger?c.bounds:new Bounds(part.transform.position,Vector3.one);
                var e=bounds.extents;
                float span=Mathf.Abs(axis.x)*e.x+Mathf.Abs(axis.y)*e.y+Mathf.Abs(axis.z)*e.z;
                below=Mathf.Max(below,Vector3.Dot((Vector3)v.CoM-bounds.center,axis)+span);
            }
            return Math.Max(1.5,below+.75);
        }

        static void Rest(Vessel v,double down=0)
        {
            var body=v.mainBody;
            Vector3d vel=body.inverseRotation?Vector3d.zero:body.getRFrmVel(v.CoMD);
            v.SetWorldVelocity(vel-Krakensbane.GetFrameVelocity()-(v.CoMD-body.position).normalized*down);
            v.angularVelocity=Vector3.zero;
            v.angularMomentum=Vector3.zero;
            foreach(var part in v.parts)
                if(part && part.rb && !part.rb.isKinematic)part.rb.angularVelocity=Vector3.zero;
        }

        void Move(Target t)
        {
            var v=t.Craft;
            if(!Ready(v) || !OnEarth(v)){Message="Resume normal flight first";return;}
            var body=v.mainBody;
            double ground=body.TerrainAltitude(t.Lat,t.Lon,false);
            if(!(ground>=-12000 && ground<20000)){Message="Terrain elevation unavailable";return;}
            Quaternion rot=Attitude(v,t);
            double height=Math.Max(t.Height,Clearance(t,rot));
            double asl=Math.Max(0,ground)+height;
            if(!(asl>=0 && asl<1020000)){Message="Terrain elevation unavailable";return;}
            if(Occupied(t,asl)){Message="Another vessel is nearby. Choose a different destination.";return;}

            var radial=body.GetSurfaceNVector(t.Lat,t.Lon)*(body.Radius+asl);
            Vector3d velocity=Vector3d.Cross(body.angularVelocity,radial);
            // Exactly at a pole a zero horizontal velocity has a degenerate orbit.
            if(velocity.sqrMagnitude<.01)velocity=body.GetSurfaceNVector(0,t.Lon+90)*.1;
            var ut=Planetarium.GetUniversalTime();
            var test=new Orbit();
            test.UpdateFromStateVectors(radial.xzy,velocity.xzy,body,ut);
            test.UpdateFromUT(ut);
            if(!((test.pos-radial.xzy).sqrMagnitude<1 && (test.vel-velocity.xzy).sqrMagnitude<1)){Message="Move failed. Check KSP.log.";return;}

            // Only move the original active vessel, never a same-name neighbour.
            if(v.FindPartModuleImplementing<LaunchClamp>()!=null){Message="Resume normal flight first";return;}
            foreach(var part in v.parts)if(part && part.PermanentGroundContact){Message="Resume normal flight first";return;}
            // KSP cleans up airborne vessels packed in dense atmosphere. Refuse a
            // jump that would take another such vessel outside its physics range.
            Vector3d targetPoint=body.position+radial;
            foreach(var other in FlightGlobals.VesselsLoaded)
            {
                if(!other || other==v || other.mainBody!=body || other.state==Vessel.State.DEAD ||
                    other.LandedOrSplashed || body.GetPressure(other.altitude)<=1)continue;
                float pack=other.vesselRanges.GetSituationRanges(other.BestSituation).pack;
                if((targetPoint-other.transform.position).sqrMagnitude>=pack*pack){Message="Another vessel is airborne nearby. Long jumps are unavailable.";return;}
            }
            if(!TransferFocus.Begin(v)){Message="Wait for Physics Range Extender to finish";return;}
            focusGuard=true;
            // Landed neighbours must be packed before a long floating-origin shift.
            for(int i=FlightGlobals.VesselsLoaded.Count-1;i>=0;i--)
            {
                var other=FlightGlobals.VesselsLoaded[i];
                if(!other || other==v || other.packed || !other.LandedOrSplashed)continue;
                float pack=other.vesselRanges.GetSituationRanges(other.BestSituation).pack;
                if((targetPoint-other.transform.position).sqrMagnitude>=pack*pack)other.GoOnRails();
            }
            targetAsl=asl;
            localCentre=v.localCoM;
            corrections=0;
            arriving=t;
            landing=t.Descend;
            Place(t,rot);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "[ReCivil] Earth transfer requested id={0} {1:F6}, {2:F6}, {3:F1} m AGL ({4:F1} m ASL)",
                v.persistentId,t.Lat,t.Lon,height,asl));
        }

        void Place(Target t,Quaternion rot)
        {
            Vessel v=t.Craft;
            if(!Ready(v) || !OnEarth(v))throw new InvalidOperationException("Original vessel no longer active");
            var body=v.mainBody;
            v.Landed=false;v.Splashed=false;
            v.SetLandedAt("",null,"");
            v.ResetGroundContact();
            v.situation=Vessel.Situations.FLYING;

            // Stay in physical flight. A same-tick pack/unpack destroys wheel colliders
            // before the vehicle controller can finish its update. Shift the frame first,
            // then place the craft once, using coordinates in the NEW frame only.
            Vector3d point=body.GetWorldSurfacePosition(t.Lat,t.Lon,targetAsl);
            if(point.sqrMagnitude>250000)
            {
                FloatingOrigin.SetOffset(point);
                FloatingOrigin.ResetTerrainShaderOffset();
                if(!Ready(v))throw new InvalidOperationException("Vessel changed during origin shift");
            }
            point=body.GetWorldSurfacePosition(t.Lat,t.Lon,targetAsl);
            if(!(point.sqrMagnitude<=250000))throw new InvalidOperationException("Origin did not follow transfer");
            v.SetRotation(rot,false);
            v.SetPosition(point-(Vector3d)(rot*localCentre),true);
            TransferContacts.Reset(v);
            UnityEngine.Physics.SyncTransforms();

            // Seed the orbit without updateFromParameters(), which would write
            // another transform. OrbitDriver fields use world XYZ, Orbit uses XZY.
            Vector3d radial=point-body.position;
            Vector3d velocity=Vector3d.Cross(body.angularVelocity,radial);
            if(velocity.sqrMagnitude<.01)velocity=body.GetSurfaceNVector(0,t.Lon+90)*.1;
            double ut=Planetarium.GetUniversalTime();
            v.orbit.UpdateFromStateVectors(radial.xzy,velocity.xzy,body,ut);
            v.orbit.UpdateFromUT(ut);
            v.orbitDriver.pos=radial;
            v.orbitDriver.vel=velocity;
            v.precalc.preIntegrationVelocityOffset=Vector3d.zero;
            v.precalc.postIntegrationVelocityCorrection=Vector3d.zero;
            v.precalc.CalculatePhysicsStats();
            OrbitPhysicsManager.CheckReferenceFrame();
            Rest(v);
            v.precalc.CalculatePhysicsStats();
            v.UpdatePosVel();
            v.IgnoreGForces(10);
            v.IgnoreSpeed(10);
            settle=.50f;samples=0;
        }

        // The requested coordinates are not an arrival receipt. Check the physical
        // centre after KSP and other mods have had a chance to rebase the scene.
        bool Settling(Vessel v)
        {
            if(settle<=0 && samples>=3)return false;
            var t=arriving;
            Vector3d expected=v.mainBody.GetWorldSurfacePosition(t.Lat,t.Lon,targetAsl);
            double error=(v.CoMD-expected).magnitude;
            if(!(error<=2.0))
            {
                Debug.LogWarning("[ReCivil] Earth transfer position mismatch id="+v.persistentId+
                    " error="+error+" m, actual ASL="+v.mainBody.GetAltitude(v.CoMD)+" m");
                if(!(error>2.0) || double.IsInfinity(error) || corrections>=2 || Occupied(t,targetAsl))
                    throw new InvalidOperationException("Destination could not be verified");
                corrections++;
                Place(t,Attitude(v,t));
                return true;
            }
            Rest(v);
            settle-=Time.fixedDeltaTime;
            if(++samples<3 || settle>0)return true;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "[ReCivil] Earth transfer verified id={0} {1:F6}, {2:F6}, actual ASL={3:F2} m, error={4:F2} m, corrections={5}",
                v.persistentId,v.latitude,v.longitude,v.mainBody.GetAltitude(v.CoMD),error,corrections));
            ReleaseFocus();
            return false;
        }

        public void Physics(bool allowed)
        {
            if(!Busy)return;
            try
            {
                if(!allowed){Stop();Message="Resume normal flight first";return;}
                if(Pending!=null)
                {
                    var target=Pending;Pending=null;
                    Move(target);
                    return;
                }
                var v=arriving.Craft;
                if(!Ready(v) || !OnEarth(v)){
                    Debug.LogWarning("[ReCivil] Earth transfer interrupted, original vessel unavailable");
                    Stop();Message="Move failed. Check KSP.log.";return;
                }
                if(Settling(v))return;
                if(landing && !v.LandedOrSplashed)
                {
                    // Ramp down with terrain clearance. A touch on any wheel releases control.
                    foreach(var part in v.parts)if(part && part.GroundContact){landing=false;break;}
                    if(landing)
                    {
                        double agl=v.radarAltitude;
                        if(!(agl>0))agl=v.mainBody.GetAltitude(v.CoMD)-v.mainBody.TerrainAltitude(v.latitude,v.longitude,false);
                        if(agl>.35)
                        {
                            Rest(v,Math.Max(.45,Math.Min(20,(agl-v.vesselSize.magnitude*.5)*.35)));
                            return;
                        }
                    }
                }
                Stop();Message="Arrived";
            }
            catch(Exception e)
            {
                Stop();Message="Move failed. Check KSP.log.";
                Debug.LogError("[ReCivil] Earth transfer failed: "+e);
            }
        }
    }
}
