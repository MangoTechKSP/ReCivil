using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    public sealed class Walker {
        // Centre of the hips in tile coordinates. No colliders or rigidbodies touch the vessel.
        public Vector3 Position,Velocity;
        public Quaternion Rotation;
        public bool Down,Resting;
        internal float Distance,Speed,Travel,Scale,Age,Pitch,Spin,Roll;
        internal int Route,Sign,Shirt,Occupant;
        internal Quaternion Facing;
    }

    public sealed class Walkers {
        struct Walk {
            public Vector2 Start,Axis;
            public float Length;
            public Vector2 At(float s)=>Start+Axis*s;
        }
        const int Limit=18;
        const float Spawn=255,Despawn=295;
        readonly Grid grid;
        readonly Housing buildings;
        readonly System.Random rand;
        readonly List<Walk> routes=new List<Walk>();
        readonly Stack<Walker> spare=new Stack<Walker>();
        public HashSet<int> Destroyed;
        internal System.Func<Vector3,bool> RoadGap;
        public readonly List<Walker> People=new List<Walker>();
        int cursor;
        float delay;

        // Bake unobstructed stretches alongside streets while the district mask is
        // available. Never keep the district, its large mask or vector features.
        public Walkers(District district,List<Feature> data){
            grid=district.G;
            buildings=district.Housing;
            if(grid.Distant)return;
            rand=new System.Random(unchecked(grid.X*61543+grid.Y*991));
            int seen=0;
            float half=grid.Size*.5f-1;
            foreach(var f in data){
                if(f.Layer!="transportation" || f.Level!=0 || f.Bridge=="bridge" || f.Bridge=="tunnel")continue;
                if(f.Class!="minor" && f.Class!="service" && f.Class!="tertiary" && f.Class!="primary" && f.Class!="secondary")continue;
                float offset=District.Width(f.Class)*.5f+1.9f;
                foreach(var path in f.Paths)for(int i=1;i<path.Count;i++){
                    var a=path[i-1];var line=path[i]-a;
                    float len=line.magnitude;
                    if(len<12 || len>grid.Size*2)continue;
                    var dir=line/len;
                    if(grid.NearBridge && Traffic.BrooklynLane(grid,f,a,path[i]))continue;
                    for(int side=-1;side<=1;side+=2){
                        var begin=a+new Vector2(-dir.y,dir.x)*(offset*side);
                        float start=-1,previous=0;
                        for(float s=2;s<=len-1;s+=1){
                            Vector2 p=begin+dir*s;
                            bool ok=Mathf.Abs(p.x)<half && Mathf.Abs(p.y)<half &&
                                (district.Zone(p)&(District.Block|District.Water|District.Forest))==0 &&
                                !PlacedSite.Cleared(grid,p,p);
                            float y=ok?grid.H(p):0;
                            if(ok && start>=0 && Mathf.Abs(y-previous)>.32f)ok=false;
                            previous=y;
                            if(ok && start<0)start=s;
                            if(start<0 || (ok && s<len-2 && s-start<85))continue;
                            float length=s-start-(ok?0:1);
                            if(length>=8){
                                var route=new Walk{Start=begin+dir*start,Axis=dir,Length=length};
                                // Keep a representative sample even in a dense downtown tile.
                                int index=++seen<=768?seen-1:rand.Next(seen);
                                if(index==routes.Count && index<768)routes.Add(route);
                                else if(index<routes.Count)routes[index]=route;
                            }
                            start=-1;
                        }
                    }
                }
            }
            if(routes.Count>0)cursor=rand.Next(routes.Count);
        }
        public void Reset(){
            foreach(var p in People)spare.Push(p);
            People.Clear();delay=0;
        }
        Vector3 Hip(Vector2 point,float scale)=>Batch.P(point,grid.H(point)+.014f+.867f*scale);
        static Quaternion Along(Vector2 axis)=>Quaternion.LookRotation(Batch.P(axis,0),Vector3.up);
        void SpawnNearby(Vector3 focus){
            int tries=Math.Min(96,routes.Count),budget=3;
            while(tries-->0 && People.Count<Limit && budget>0){
                int id=cursor;
                if(++cursor==routes.Count)cursor=0;
                var route=routes[id];
                float t=route.Length*(.1f+.8f*(float)rand.NextDouble());
                Vector2 point=route.At(t);
                if(Mathf.Abs(point.x-focus.x)>Spawn || Mathf.Abs(point.y-focus.z)>Spawn)continue;
                float scale=.92f+.15f*(float)rand.NextDouble();
                Vector3 centre=Hip(point,scale);
                if(RoadGap!=null && RoadGap(centre-Vector3.up*.8f))continue;
                if((centre-focus).sqrMagnitude>Spawn*Spawn)continue;
                bool busy=false;
                foreach(var other in People)if(other.Route==id || (other.Position-centre).sqrMagnitude<16){busy=true;break;}
                if(busy)continue;
                var p=spare.Count==0?new Walker():spare.Pop();
                p.Occupant=unchecked(p.Occupant+1);
                p.Route=id;p.Speed=1.08f+(float)rand.NextDouble()*.61f;
                p.Distance=t;p.Sign=rand.Next(2)*2-1;p.Position=centre;
                p.Scale=scale;p.Shirt=rand.Next(4);
                p.Rotation=Along(route.Axis*p.Sign);
                p.Velocity=Vector3.zero;
                p.Down=p.Resting=false;p.Age=p.Pitch=p.Roll=p.Travel=0;
                People.Add(p);budget--;
            }
        }
        void Stride(Walker p,float dt){
            var route=routes[p.Route];
            var face=Along(route.Axis*p.Sign);
            p.Rotation=Quaternion.RotateTowards(p.Rotation,face,dt*285);
            if(Mathf.Abs(Quaternion.Dot(p.Rotation,face))<.999f)return;
            float move=p.Speed*dt;
            p.Distance=Mathf.Clamp(p.Distance+p.Sign*move,0,route.Length);
            p.Travel+=move/p.Scale;
            p.Position=Hip(route.At(p.Distance),p.Scale);
            if(p.Distance<=0 || p.Distance>=route.Length)p.Sign=-p.Sign;
        }
        void Fall(Walker p,float dt){
            // Fixed maximum substep for low frame rates. Bounce, tumble and slide on
            // sampled terrain, stopping at walls instead of crossing a building.
            const float step=.02f;
            for(float remain=dt;remain>0 && !p.Resting;remain-=step){
                float h=Mathf.Min(step,remain);
                p.Velocity.y-=9.81f*h;
                var next=p.Position+p.Velocity*h;
                if(buildings.First(p.Position,next,Destroyed,out _)!=null){
                    next.x=p.Position.x;next.z=p.Position.z;
                    p.Velocity.x*=-.16f;p.Velocity.z*=-.16f;
                }
                p.Pitch=Mathf.Min(90,p.Pitch+p.Spin*h);
                // A body resting on a shoulder rolls onto its front or back.
                if(p.Pitch>=90 && p.Spin<100)
                    p.Roll=Mathf.MoveTowards(p.Roll,Mathf.Round(p.Roll/180)*180,h*180);
                else p.Roll+=h*p.Spin*.55f;
                p.Rotation=p.Facing*Quaternion.AngleAxis(p.Pitch,Vector3.right)*Quaternion.AngleAxis(p.Roll,Vector3.up);
                float shoulder=Mathf.Abs(Mathf.Sin(p.Roll*Mathf.Deg2Rad))*Mathf.Sin(p.Pitch*Mathf.Deg2Rad);
                // The backpack and shoe tips set different rest heights on either side.
                bool back=Mathf.Cos(p.Roll*Mathf.Deg2Rad)<0;
                float depth=back?((p.Shirt&1)==1?.207f:.144f):.17f;
                float extent=depth+(.867f-depth)*Mathf.Cos(p.Pitch*Mathf.Deg2Rad)+.18f*shoulder;
                float floor=grid.H(new Vector2(next.x,next.z))+.014f+extent*p.Scale;
                if(next.y<=floor){
                    next.y=floor;
                    float drag=Mathf.Exp(-h*5);
                    p.Velocity.x*=drag;p.Velocity.z*=drag;
                    p.Velocity.y=p.Velocity.y< -1.6f?-.19f*p.Velocity.y:0;
                    if(p.Pitch>=90){
                        p.Spin*=drag;
                        if(p.Velocity.sqrMagnitude<.008f && p.Spin<8 && shoulder<.01f){
                            p.Resting=true;p.Velocity=Vector3.zero;
                        }
                    }
                }
                p.Position=next;
            }
        }
        public void Step(float dt,Vector3 focus){
            if(routes.Count==0 || !(dt>0))return;
            dt=Mathf.Min(.2f,dt);
            for(int i=People.Count-1;i>=0;i--){
                Walker p=People[i];
                if(!p.Down && RoadGap!=null && RoadGap(p.Position-Vector3.up*.8f)){People.RemoveAt(i);spare.Push(p);continue;}
                if((focus-p.Position).sqrMagnitude>Despawn*Despawn || (p.Down && (p.Age+=dt)>14)){
                    People.RemoveAt(i);spare.Push(p);continue;
                }
                if(!p.Down)Stride(p,dt);
                else if(!p.Resting)Fall(p,dt);
            }
            delay-=dt;
            if(delay<=0 && People.Count<Limit){delay=.24f;SpawnNearby(focus);}
        }
        static bool Hit(Vector3 a,Vector3 b,float half,float radius){
            // Squared minimum distance between a swept sphere and a vertical capsule.
            // Check both end spheres as well as the closest approach to the axis.
            var v=b-a;
            float horizontal=v.x*v.x+v.z*v.z;
            float t=horizontal>1e-7f?Mathf.Clamp01(-(a.x*v.x+a.z*v.z)/horizontal):0;
            var nearest=a+v*t;
            nearest.y-=Mathf.Clamp(nearest.y,-half,half);
            if(nearest.sqrMagnitude<=radius*radius)return true;
            if(v.sqrMagnitude<1e-7f)return false;
            for(int side=-1;side<=1;side+=2){
                var q=a+Vector3.up*(half*side);
                if((q+v*Mathf.Clamp01(-Vector3.Dot(q,v)/v.sqrMagnitude)).sqrMagnitude<=radius*radius)return true;
            }
            return false;
        }
        internal static void Topple(Walker p,Vector3 velocity){
            Vector3 dir=new Vector3(velocity.x,0,velocity.z);
            dir=dir.sqrMagnitude>.01f?dir.normalized:p.Rotation*Vector3.forward;
            float speed=Mathf.Clamp(velocity.magnitude*.48f,1.4f,10);
            p.Down=true;p.Age=p.Pitch=p.Roll=0;
            // A standing walker only turns about the vertical axis.
            float yaw=.5f*Mathf.Atan2(dir.x,dir.z);
            p.Facing=new Quaternion(0,Mathf.Sin(yaw),0,Mathf.Cos(yaw));
            p.Spin=130+speed*25;
            p.Velocity=dir*speed+Vector3.up*(.6f+.29f*speed);
        }
        public int Sweep(Vector3 start,Vector3 end,float radius,Vector3 velocity){
            if(People.Count==0 || !(radius>=0 && radius<float.PositiveInfinity) ||
               !(velocity.sqrMagnitude>=1 && velocity.sqrMagnitude<float.PositiveInfinity) ||
               !(start.sqrMagnitude<float.PositiveInfinity && end.sqrMagnitude<float.PositiveInfinity))return 0;
            var pad=new Vector3(radius+.26f,radius+1,radius+.26f);
            var min=Vector3.Min(start,end)-pad;var max=Vector3.Max(start,end)+pad;
            int hits=0;
            foreach(var p in People){
                Vector3 at=p.Position;
                if(p.Down || at.x<min.x || at.x>max.x || at.z<min.z || at.z>max.z || at.y<min.y || at.y>max.y)continue;
                if(!Hit(start-at,end-at,.68f*p.Scale,radius+.235f*p.Scale))continue;
                Topple(p,velocity);
                hits++;
            }
            return hits;
        }
    }
}
