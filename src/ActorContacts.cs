using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        internal struct ActorContact {
            internal float Fraction;
            internal Area Owner;
            internal Driver Car;
            internal Walker Person;
            internal object Creature;
            internal int Serial,Bird;
        }
        bool OnRoad(Area area)=>roads && traffic && !transfer.Busy && area.TrafficActive && area.Flow!=null;
        bool WithPeople(Area area)=>OnRoad(area) && walk && area.WalkingActive && area.Walkers!=null;
        bool ActorArea(Area area){
            if(!area.Root || !area.Root.activeInHierarchy || area.G.Distant)return false;
            return (OnRoad(area) && (area.Flow.Drivers.Count!=0 ||
                   (WithPeople(area) && area.Walkers.People.Count!=0))) ||
                   (animals && wildlife!=null && wildlife.HasResidents(area));
        }
        // Called once per world trace, even in an otherwise empty district.
        // Equal time leaves the existing (e.g. enclosing wall) contact intact.
        bool TryActorTrace(Vector3 start,Vector3 end,float maxFraction,out ActorContact hit){
            hit=new ActorContact{Fraction=maxFraction};
            if(!(maxFraction>0) || !ActorGeometry.Finite(start) || !ActorGeometry.Finite(end))return false;
            int frame=Time.frameCount;
            float now=Time.fixedTime;
            foreach(var area in areas){
                if(!ActorArea(area))continue;
                var local=area.WeaponFrame(frame,now);
                var a=local.MultiplyPoint3x4(start);var b=local.MultiplyPoint3x4(end);
                float edge=area.G.Size*.5f+40;
                if(Mathf.Min(a.x,b.x)>edge || Mathf.Max(a.x,b.x)<-edge ||
                   Mathf.Min(a.z,b.z)>edge || Mathf.Max(a.z,b.z)<-edge)continue;
                if(OnRoad(area))foreach(var d in area.Flow.Drivers){
                    if(d.Fallen)continue;
                    ActorGeometry.Shape(d,out var centre,out var half,out var rotation);
                    if(ActorGeometry.Box(a,b,centre,half,rotation,out float t) && t<hit.Fraction)
                        hit=new ActorContact{Owner=area,Car=d,Serial=d.Serial,Fraction=t};
                }
                if(WithPeople(area))foreach(var person in area.Walkers.People){
                    if(!person.Down && ActorGeometry.Capsule(a-person.Position,b-person.Position,.68f*person.Scale,.235f*person.Scale,out float t) &&
                       t<hit.Fraction)
                        hit=new ActorContact{Owner=area,Person=person,Serial=person.Occupant,Fraction=t};
                }
                if(animals)wildlife?.FindResident(area,a,b,ref hit);
            }
            if(animals)flyways?.FindBird(earth,start,end,ref hit);
            return hit.Fraction<maxFraction;
        }
        bool CommitActorHit(ActorContact hit,Vector3 velocity,float hp=float.MaxValue){
            if(!ActorGeometry.Finite(velocity) || !(hp>0 && hp<float.PositiveInfinity))return false;
            if(hit.Bird!=0)return animals && flyways!=null && flyways.MarkBird(hit.Bird,hit.Serial);
            Area area=hit.Owner;
            if(area==null || !areas.Contains(area) || !ActorArea(area))return false;
            var v=area.WeaponFrame(Time.frameCount,Time.fixedTime).MultiplyVector(velocity);
            if(v.sqrMagnitude<1)v=Vector3.up*3;
            if(hit.Car!=null){
                var car=hit.Car;
                return OnRoad(area) && car.Serial==hit.Serial && area.Flow.Drivers.Contains(car) &&
                       ActorGeometry.Drop(car,v,ContactOptions.StrongVehicles,hp);
            }
            if(hit.Person!=null){
                var p=hit.Person;
                if(!WithPeople(area) || p.Down || p.Occupant!=hit.Serial || !area.Walkers.People.Contains(p))return false;
                Walkers.Topple(p,v);return true;
            }
            return animals && wildlife!=null && wildlife.MarkResident(area,hit.Creature,v);
        }
        void ActorBlast(Vector3 centre,float radius,float hp){
            if(!ActorGeometry.Finite(centre) || !(radius>0 && radius<float.PositiveInfinity && hp>0 && hp<float.PositiveInfinity))return;
            int frame=Time.frameCount;float now=Time.fixedTime;
            foreach(var area in areas){
                if(!ActorArea(area))continue;
                var p=area.WeaponFrame(frame,now).MultiplyPoint3x4(centre);
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))>area.G.Size*.5f+40+radius)continue;
                if(OnRoad(area))foreach(var d in area.Flow.Drivers){
                    if(d.Fallen)continue;
                    ActorGeometry.Shape(d,out var at,out var half,out var rotation);
                    float gain=1-ActorGeometry.Distance(p,at,half,rotation)/radius;
                    if(gain>0)ActorGeometry.Drop(d,ActorGeometry.Push(p,at,gain),ContactOptions.StrongVehicles,hp*gain);
                }
                if(WithPeople(area))foreach(var person in area.Walkers.People){
                    if(person.Down)continue;
                    var d=p-person.Position;
                    d.y-=Mathf.Clamp(d.y,-.68f*person.Scale,.68f*person.Scale);
                    float gap=Mathf.Max(0,d.magnitude-.235f*person.Scale);
                    if(gap<radius)Walkers.Topple(person,ActorGeometry.Push(p,person.Position,1-gap/radius));
                }
                if(animals)wildlife?.ResidentBlast(area,p,radius);
            }
            if(animals)flyways?.BirdBlast(earth,centre,radius);
        }
    }

    internal sealed partial class Wildlife {
        internal bool HasResidents(Area area)=>herds.TryGetValue(area,out var herd) && herd.Count>0;
        internal void FindResident(Area area,Vector3 a,Vector3 b,ref Flight.ActorContact hit){
            if(!herds.TryGetValue(area,out var herd))return;
            foreach(var animal in herd){
                if(animal.Dead || animal.Excluded)continue;
                Body(animal,out var centre,out var half);
                if(ActorGeometry.Box(a,b,centre,half,Quaternion.LookRotation(animal.Forward,Vector3.up),out float t) && t<hit.Fraction)
                    hit=new Flight.ActorContact{Owner=area,Creature=animal,Fraction=t};
            }
        }
        internal bool MarkResident(Area area,object creature,Vector3 movement){
            var a=creature as Animal;
            if(a==null || a.Dead || a.Excluded || !herds.TryGetValue(area,out var herd) || !herd.Contains(a))return false;
            a.Side=Vector3.Dot(movement,Vector3.Cross(Vector3.up,a.Forward))>0?-1:1;
            a.Dead=true;
            if(a.Key<0)a.RestingTile=Tile(area.G);
            fallen[a.Key]=a;
            return true;
        }
        internal void ResidentBlast(Area area,Vector3 p,float radius){
            if(!herds.TryGetValue(area,out var herd))return;
            foreach(var a in herd){
                if(a.Dead || a.Excluded)continue;
                Body(a,out var centre,out var half);
                if(ActorGeometry.Distance(p,centre,half,Quaternion.LookRotation(a.Forward,Vector3.up))<radius)
                    MarkResident(area,a,centre-p);
            }
        }
    }
}
