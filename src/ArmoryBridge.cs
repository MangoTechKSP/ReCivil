using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ReCivil {
    // Optional, read-only BDArmory Plus adapter. Never changes a BDA result,
    // spawns a Part, consumes a projectile or sends damage back into BDA.
    internal sealed class ArmoryBridge:IDisposable {
        const string Owner="mangotech.recivil.structurehp";
        const BindingFlags Members=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
        static ArmoryBridge live;
        readonly List<MethodInfo> installed=new List<MethodInfo>();
        readonly HashSet<object> spent=new HashSet<object>();
        readonly Dictionary<object,Vector3> stops=new Dictionary<object,Vector3>();
        readonly Func<bool> enabled;
        readonly Func<Vector3,Vector3,Vector3,float,bool> ray;
        readonly Action<Vector3,float,float> blast,nuclear;
        Harmony harmony;
        bool fault;
        public bool Available=>installed.Count!=0 && !fault;
        Func<object,bool> paint,fx,pulse,ripple,heat,emp;
        Func<object,float> global,building,kinetic,power,range,modifier,laser;
        Func<object,Vector3> centre,nuclearCentre;
        Func<object,float> nuclearRange,nuclearYield;
        Func<object,RaycastHit> hit;
        Func<object,int> barrel,source;
        Func<object,LineRenderer[]> beams;
        Func<object,Array> animations;
        readonly Dictionary<int,Func<object,float>> blastFactors=new Dictionary<int,Func<object,float>>();
        Projectile bullet,rocket;
        sealed class Projectile {
            public Func<object,Vector3> Position,Velocity;
            public Func<object,float> Mass,Multiplier;
            public Projectile(Type type,string mass){
                Position=Read<Vector3>(type,"currentPosition");Velocity=Read<Vector3>(type,"currentVelocity");
                Mass=Read<float>(type,mass);Multiplier=Read<float>(type,"bulletDmgMult");
            }
        }
        // Resolve fields once, including private laser renderer arrays. No
        // reflection, boxing of vector fields, or object[] on the shot path.
        static Func<object,T> Read<T>(Type type,string name){
            var param=Expression.Parameter(typeof(object),"owner");
            var field=type.GetField(name,Members);
            MemberInfo member=(MemberInfo)field??type.GetProperty(name,Members);
            if(member==null)throw new MissingMemberException(type.Name,name);
            bool shared=field!=null?field.IsStatic:((PropertyInfo)member).GetGetMethod(true).IsStatic;
            var access=Expression.MakeMemberAccess(shared?null:Expression.Convert(param,type),member);
            return Expression.Lambda<Func<object,T>>(Expression.Convert(access,typeof(T)),param).Compile();
        }
        public ArmoryBridge(Func<bool> active,Func<Vector3,Vector3,Vector3,float,bool> direct,
                            Action<Vector3,float,float> explosion,Action<Vector3,float,float> detonation){
            enabled=active;ray=direct;blast=explosion;nuclear=detonation;
            foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies()){
                if(assembly.IsDynamic || assembly.GetName().Name!="BDArmory")continue;
                try{Connect(assembly);}
                catch(Exception e){Dispose();Debug.LogWarning("[ReCivil] BDArmory integration unavailable: "+e.Message);}
                break;
            }
        }
        void Patch(Type type,string name,string before,string after,params Type[] args){
            var method=type.GetMethod(name,Members,null,args,null);
            if(method==null || method.IsStatic)throw new MissingMethodException(type.Name,name);
            harmony.Patch(method,prefix:before==null?null:new HarmonyMethod(typeof(ArmoryBridge),before),
                postfix:after==null?null:new HarmonyMethod(typeof(ArmoryBridge),after));
            installed.Add(method);
        }
        void Remove(int start){
            for(int i=installed.Count-1;i>=start;i--){
                try{harmony.Unpatch(installed[i],HarmonyPatchType.All,Owner);}
                catch(Exception e){Debug.LogWarning("[ReCivil] BDArmory detach: "+e.Message);}
                installed.RemoveAt(i);
            }
        }
        void Channel(string name,Action bind){
            int start=installed.Count;
            try{bind();Debug.Log("[ReCivil] BDArmory connected: "+name);}
            catch(Exception e){Remove(start);Debug.LogWarning("[ReCivil] BDArmory skipped "+name+": "+e.Message);}
        }
        void Connect(Assembly a){
            if(live!=null)live.Dispose();
            harmony=new Harmony(Owner);
            var settings=a.GetType("BDArmory.Settings.BDArmorySettings",true);
            paint=Read<bool>(settings,"PAINTBALL_MODE");
            global=Read<float>(settings,"DMG_MULTIPLIER");building=Read<float>(settings,"BUILDING_DMG_MULTIPLIER");
            Channel("explosions",()=>{
                var type=a.GetType("BDArmory.FX.ExplosionFx",true);
                centre=Read<Vector3>(type,"Position");power=Read<float>(type,"Power");range=Read<float>(type,"Range");
                fx=Read<bool>(type,"isFX");modifier=Read<float>(type,"dmgMult");
                var kind=type.GetProperty("ExplosionSource",Members)?.PropertyType;
                if(kind!=null && kind.IsEnum){
                    source=Read<int>(type,"ExplosionSource");
                    void Factor(string key,string field){
                        if(Enum.IsDefined(kind,key) && settings.GetField(field,Members)!=null)
                            blastFactors[Convert.ToInt32(Enum.Parse(kind,key))]=Read<float>(settings,field);
                    }
                    Factor("Bullet","EXP_DMG_MOD_BALLISTIC_NEW");Factor("Rocket","EXP_DMG_MOD_ROCKET");
                    Factor("Missile","EXP_DMG_MOD_MISSILE");Factor("BattleDamage","EXP_DMG_MOD_BATTLE_DAMAGE");
                }
                Patch(type,"CalculateBlastEvents",null,nameof(AfterBlast));
            });
            // NukeFX is a separate pool. The blast pass runs once after the
            // delay and origin shift, even when no stock collider was hit.
            Channel("nuclear explosions",()=>{
                var type=a.GetType("BDArmory.FX.NukeFX",true);
                nuclearCentre=Read<Vector3>(type,"Position");
                nuclearRange=Read<float>(type,"thermalRadius");
                nuclearYield=Read<float>(type,"yield");
                Patch(type,"CalculateBlastEvents",null,nameof(AfterNuclearBlast));
            });
            Channel("bullets",()=>{
                var type=a.GetType("BDArmory.Bullets.PooledBullet",true);
                var info=a.GetType("BDArmory.Bullets.BulletHit",true);
                kinetic=Read<float>(settings,"BALLISTIC_DMG_FACTOR");
                bullet=new Projectile(type,"bulletMass");hit=Read<RaycastHit>(info,"hit");
                Patch(type,"OnEnable",nameof(Reuse),null);
                Patch(type,"BulletHitAnalysis",null,nameof(BulletStop),info,typeof(float));
                Patch(type,"CheckBulletCollisions",nameof(BeforeBullet),nameof(AfterTrace),typeof(float));
            });
            Channel("rockets",()=>{
                var type=a.GetType("BDArmory.Bullets.PooledRocket",true);
                kinetic=Read<float>(settings,"BALLISTIC_DMG_FACTOR");
                rocket=new Projectile(type,"rocketMass");
                Patch(type,"OnEnable",nameof(Reuse),null);
                Patch(type,"HitAnalysis",null,nameof(RocketStop),typeof(RaycastHit));
                Patch(type,"CheckCollisions",nameof(BeforeRocket),nameof(AfterTrace));
            });
            Channel("lasers",()=>{
                var type=a.GetType("BDArmory.Weapons.ModuleWeapon",true);
                beams=Read<LineRenderer[]>(type,"laserRenderers");barrel=Read<int>(type,"barrelIndex");
                animations=Read<Array>(type,"fireState");laser=Read<float>(type,"laserDamage");
                pulse=Read<bool>(type,"pulseLaser");ripple=Read<bool>(type,"useRippleFire");
                emp=Read<bool>(type,"electroLaser");heat=Read<bool>(type,"HeatRay");
                Patch(type,"LaserBeam",null,nameof(AfterLaser),typeof(string));
            });
            live=this;
        }
        public void Dispose(){
            if(live==this)live=null;
            Remove(0);spent.Clear();stops.Clear();
        }
        float Scale(){
            if(fault || !enabled() || paint(null))return 0;
            return Mathf.Max(0,global(null))*.01f*Mathf.Max(0,building(null));
        }
        void Fail(Exception e){
            if(fault)return;
            fault=true;Debug.LogWarning("[ReCivil] BDArmory observation paused: "+e);
        }
        static void AfterBlast(object __instance){
            var b=live;if(b==null)return;
            try{
                float scale=b.Scale();
                if(!(scale>0) || b.fx(__instance))return;
                if(b.source!=null && b.blastFactors.TryGetValue(b.source(__instance),out var factor))scale*=factor(null);
                float hp=b.power(__instance)*scale*b.modifier(__instance)*160;
                if(hp>0 && hp<float.PositiveInfinity)b.blast(b.centre(__instance),b.range(__instance),hp);
            }catch(Exception e){b.Fail(e);}
        }
        static void AfterNuclearBlast(object __instance){
            var b=live;if(b==null)return;
            try{
                float scale=b.Scale();
                if(!(scale>0 && scale<float.PositiveInfinity))return;
                float radius=b.nuclearRange(__instance),power=b.nuclearYield(__instance);
                var p=b.nuclearCentre(__instance);
                if(!(radius>0 && radius*radius<float.PositiveInfinity && power>0 && power<float.PositiveInfinity &&
                    p.sqrMagnitude<float.PositiveInfinity))return;
                // isEMP requests an additional pulse. It does not cancel the blast.
                b.nuclear(p,radius,scale);
            }catch(Exception e){b.Fail(e);}
        }
        struct Shot {
            public Vector3 Start,Delta,Speed;
            public float Damage;
        }
        static void Reuse(object __instance){
            var b=live;if(b==null)return;
            b.spent.Remove(__instance);b.stops.Remove(__instance);
        }
        static void BulletStop(object __instance,object __0,bool __result){
            var b=live;if(b==null || !__result || b.fault)return;
            try{b.stops[__instance]=b.hit(__0).point;}catch(Exception e){b.Fail(e);}
        }
        static void RocketStop(object __instance,RaycastHit __0,bool __result){
            var b=live;if(b!=null && __result && !b.fault)b.stops[__instance]=__0.point;
        }
        static void BeforeBullet(object __instance,float __0,out Shot __state){
            __state=default;
            var b=live;if(b==null)return;
            try{__state=b.Start(__instance,b.bullet,__0,1);}
            catch(Exception e){b.Fail(e);}
        }
        static void BeforeRocket(object __instance,out Shot __state){
            __state=default;
            var b=live;if(b==null)return;
            try{__state=b.Start(__instance,b.rocket,TimeWarp.fixedDeltaTime,1000);}
            catch(Exception e){b.Fail(e);}
        }
        Shot Start(object owner,Projectile data,float dt,float units){
            if(fault || !(dt>0) || spent.Contains(owner))return default;
            float scale=Scale();
            if(!(scale>0))return default;
            Vector3 v=data.Velocity(owner);
            return new Shot{Start=data.Position(owner),Delta=v*dt,Speed=v,
                Damage=.0005f*data.Mass(owner)*units*v.sqrMagnitude*scale*data.Multiplier(owner)*kinetic(null)};
        }
        static void AfterTrace(object __instance,bool __result,Shot __state){
            var b=live;if(b==null || b.fault)return;
            try{
                var d=__state.Delta;
                if(__result){
                    if(!b.stops.TryGetValue(__instance,out var end))return;
                    b.stops.Remove(__instance);
                    // A native collision can shorten a shot, never extend it.
                    float t=Vector3.Dot(end-__state.Start,d)/Mathf.Max(.000001f,d.sqrMagnitude);
                    d*=Mathf.Clamp01(t);
                }
                if(!(__state.Damage>0 && __state.Damage<float.PositiveInfinity && d.sqrMagnitude>.000001f))return;
                if(b.ray(__state.Start,__state.Start+d,__state.Speed,__state.Damage))b.spent.Add(__instance);
            }catch(Exception e){b.Fail(e);}
        }
        static void AfterLaser(object __instance){
            var b=live;if(b==null)return;
            try{
                float scale=b.Scale();
                if(!(scale>0) || b.heat(__instance) || b.emp(__instance))return;
                var lines=b.beams(__instance);if(lines==null)return;
                bool pulsed=b.pulse(__instance);
                bool single=pulsed && b.ripple(__instance) && b.animations(__instance)?.Length!=1;
                float hp=b.laser(__instance)*scale*(pulsed?1:TimeWarp.fixedDeltaTime);
                for(int i=0;i<lines.Length;i++){
                    var line=lines[i];
                    if((single && i!=b.barrel(__instance)) || !line || line.positionCount<2)continue;
                    var a=line.GetPosition(0);var z=line.GetPosition(1);
                    if(!line.useWorldSpace){a=line.transform.TransformPoint(a);z=line.transform.TransformPoint(z);}
                    if((z-a).sqrMagnitude>.001f)b.ray(a,z,(z-a).normalized*18,hp);
                }
            }catch(Exception e){b.Fail(e);}
        }
    }
}
