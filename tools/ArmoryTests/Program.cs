// Isolated API fixture for the optional patch. No real game or BDA execution.
// Only the test executable is named BDArmory, so discovery follows the shipping path.
using System;
using System.Runtime.CompilerServices;
using ReCivil;
using UnityEngine;
using Settings=BDArmory.Settings.BDArmorySettings;

namespace UnityEngine {
    public struct Vector3 {
        public float x;
        public Vector3(float x){this.x=x;}
        public float sqrMagnitude=>x*x;
        public Vector3 normalized=>new Vector3(Math.Sign(x));
        public static float Dot(Vector3 a,Vector3 b)=>a.x*b.x;
        public static Vector3 operator +(Vector3 a,Vector3 b)=>new Vector3(a.x+b.x);
        public static Vector3 operator -(Vector3 a,Vector3 b)=>new Vector3(a.x-b.x);
        public static Vector3 operator *(Vector3 a,float f)=>new Vector3(a.x*f);
    }
    public struct RaycastHit {public Vector3 point;}
    public class LineRenderer {
        public int positionCount=2;
        public bool useWorldSpace;
        public LineRenderer transform=>this;
        public Vector3 TransformPoint(Vector3 p)=>new Vector3(p.x+3);
        public static bool operator !(LineRenderer l)=>l==null;
        public Vector3 GetPosition(int i)=>new Vector3(50*i);
    }
    public static class Mathf {
        public static float Clamp01(float x)=>Math.Min(1,Math.Max(0,x));
        public static float Max(float a,float b)=>Math.Max(a,b);
    }
    public static class Debug {
        public static void Log(string v)=>Console.WriteLine(v);
        public static void LogWarning(string v)=>Console.Error.WriteLine(v);
    }
}
public static class TimeWarp {public static float fixedDeltaTime=.02f;}
namespace BDArmory.Settings {
    public static class BDArmorySettings {
        public static bool PAINTBALL_MODE;
        public static float DMG_MULTIPLIER=100,BUILDING_DMG_MULTIPLIER=1,BALLISTIC_DMG_FACTOR=1.55f,EXP_DMG_MOD_ROCKET=2;
    }
}
namespace BDArmory.FX {
    public enum Source {Rocket,Other}
    public sealed class NukeFX {
        public Vector3 Position{get;set;}
        public float thermalRadius{get;set;}=750;
        public float yield{get;set;}=.05f;
        public bool isEMP=true;
        public int Calls,Pulses;
        bool fired;
        public void Reset(){fired=false;}
        public void Tick(bool delayed){
            if(delayed || fired)return;
            fired=true;CalculateBlastEvents();
            if(isEMP)Pulses++;
        }
        // No stock collider or event list entry is required.
        [MethodImpl(MethodImplOptions.NoInlining)] void CalculateBlastEvents(){Calls++;}
    }
    public sealed class ExplosionFx {
        public Source ExplosionSource{get;set;}
        public Vector3 Position{get;set;}
        public float Range{get;set;}=12;
        public float Power{get;set;}=2;
        public float dmgMult{get;set;}=1;
        public bool isFX{get;set;}
        public int Calls;
        [MethodImpl(MethodImplOptions.NoInlining)] void CalculateBlastEvents(){Calls++;}
        public void Run()=>CalculateBlastEvents();
    }
}
namespace BDArmory.Bullets {
    public class BulletHit {public RaycastHit hit{get;set;}}
    public sealed class PooledBullet {
        public Vector3 currentPosition{get;set;}
        public Vector3 currentVelocity=new Vector3(1000);
        public float bulletMass=.1f,bulletDmgMult=1;
        public BulletHit wall;
        public int Calls;
        [MethodImpl(MethodImplOptions.NoInlining)] public void OnEnable(){Calls++;}
        [MethodImpl(MethodImplOptions.NoInlining)] bool BulletHitAnalysis(BulletHit item,float period){return item!=null;}
        [MethodImpl(MethodImplOptions.NoInlining)] public bool CheckBulletCollisions(float period){
            Calls++;return wall!=null && BulletHitAnalysis(wall,period);
        }
    }
    public sealed class PooledRocket {
        public Vector3 currentPosition{get;set;}
        public Vector3 currentVelocity=new Vector3(100);
        public float rocketMass=.01f,bulletDmgMult=1;
        public int Calls;
        [MethodImpl(MethodImplOptions.NoInlining)] public void OnEnable(){Calls++;}
        [MethodImpl(MethodImplOptions.NoInlining)] bool HitAnalysis(RaycastHit item)=>item.point.x<0;
        [MethodImpl(MethodImplOptions.NoInlining)] public bool CheckCollisions(){Calls++;return HitAnalysis(default);}
    }
}
namespace BDArmory.Weapons {
    public sealed class ModuleWeapon {
        public bool pulseLaser,useRippleFire=true,HeatRay,electroLaser;
        public float laserDamage=100;
        public int Calls;
        #pragma warning disable 414
        LineRenderer[] laserRenderers={new LineRenderer(),new LineRenderer()};
        int barrelIndex=1;
        string[] fireState={"left","right"};
        #pragma warning restore 414
        [MethodImpl(MethodImplOptions.NoInlining)] public void LaserBeam(string vesselname){Calls++;}
    }
}
static class Check {
    static void Require(bool ok,string reason){if(!ok)throw new Exception(reason);}
    static void Main(){
        int rays=0,blasts=0,nuclear=0;bool active=true;
        float at=0,range=0,scale=0;
        float dmg=0,end=0,blast=0;
        var gun=new BDArmory.Bullets.PooledBullet();
        var rocket=new BDArmory.Bullets.PooledRocket();
        var light=new BDArmory.Weapons.ModuleWeapon();
        var fx=new BDArmory.FX.ExplosionFx();
        var nuke=new BDArmory.FX.NukeFX();
        void Fire(){nuke.Reset();nuke.Tick(false);}
        using(var bridge=new ArmoryBridge(()=>active,(a,b,v,h)=>{rays++;dmg=h;end=b.x;return true;},
            (p,r,h)=>{blast=h;blasts++;},(p,r,s)=>{nuclear++;at=p.x;range=r;scale=s;})){
            Require(bridge.Available,"hooks");
            nuke.Tick(true);
            Require(nuclear==0,"delay");
            nuke.Position=new Vector3(-72);
            nuke.Tick(false);nuke.Tick(false);
            Require(nuclear==1 && at==-72 && range==750 && scale==1 && blasts==0 &&
                nuke.Calls==1 && nuke.Pulses==1,"one rebased blast with additional EMP");
            nuke.isEMP=false;nuke.Position=new Vector3(39);nuke.thermalRadius=120;
            Settings.DMG_MULTIPLIER=25;Settings.BUILDING_DMG_MULTIPLIER=2;Fire();
            Require(nuclear==2 && range==120 && at==39 && scale==.5f,"pool reuse and difficulty");
            Settings.DMG_MULTIPLIER=0;Fire();Settings.DMG_MULTIPLIER=100;
            Settings.BUILDING_DMG_MULTIPLIER=0;Fire();Settings.BUILDING_DMG_MULTIPLIER=1;
            active=false;Fire();active=true;
            Settings.PAINTBALL_MODE=true;Fire();Settings.PAINTBALL_MODE=false;
            nuke.yield=0;Fire();nuke.yield=float.NaN;Fire();nuke.yield=1;
            nuke.thermalRadius=float.PositiveInfinity;Fire();nuke.thermalRadius=-1;Fire();nuke.thermalRadius=100;
            nuke.Position=new Vector3(float.NaN);Fire();nuke.Position=default;
            Require(nuclear==2 && nuke.Calls==11 && nuke.Pulses==1,"invalid or suppressed blasts");
            gun.OnEnable();
            Require(!gun.CheckBulletCollisions(.02f) && !gun.CheckBulletCollisions(.02f) && gun.Calls==3,"result preservation");
            Require(rays==1 && Math.Abs(dmg-77.5f)<.001f && end==20,"one hit per pooled round");
            gun.OnEnable();gun.wall=new BDArmory.Bullets.BulletHit{hit=new RaycastHit{point=new Vector3(4)}};
            Require(gun.CheckBulletCollisions(.02f) && rays==2 && end==4,"stop at native obstruction");
            Settings.PAINTBALL_MODE=true;gun.OnEnable();gun.CheckBulletCollisions(.02f);fx.Run();
            Settings.PAINTBALL_MODE=false;Settings.BUILDING_DMG_MULTIPLIER=0;
            rocket.OnEnable();rocket.CheckCollisions();fx.Run();
            Settings.BUILDING_DMG_MULTIPLIER=1;active=false;fx.Run();light.LaserBeam("demo");
            active=true;fx.isFX=true;fx.Run();
            Require(rays==2 && blasts==0,"paintball, disabled, zero damage and FX");
            fx.isFX=false;Settings.DMG_MULTIPLIER=50;fx.Run();
            Require(blasts==1 && blast==320 && fx.Calls==5,"game difficulty, source modifier");
            Settings.DMG_MULTIPLIER=100;rocket.CheckCollisions();
            Require(rays==3 && end==2 && Math.Abs(dmg-77.5f)<.001f,"rocket mass");
            light.pulseLaser=true;light.LaserBeam("demo");
            Require(rays==4 && dmg==100 && end==53,"local alternating beam");
            light.pulseLaser=false;light.LaserBeam("demo");
            Require(rays==6 && dmg==2,"continuous beams");
            light.electroLaser=true;light.LaserBeam("demo");Require(rays==6,"EMP excluded");
        }
        gun.OnEnable();gun.CheckBulletCollisions(.02f);fx.Run();
        Fire();
        Require(nuclear==2 && nuke.Calls==12 && blasts==1 && rays==6 && fx.Calls==6,"clean unpatch");
        Console.WriteLine("Armory adapter checks passed");
    }
}
