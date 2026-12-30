using System;
using static ReCivil.WildlifeArt;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // All transforms are relative to the terrain tile. Floating-origin shifts
    // never change an animal's trail, its gait, or a recorded resting position.
    internal sealed partial class Wildlife : IDisposable {
        const int DrawLimit=24;
        readonly Dictionary<Area,List<Animal>> herds=new Dictionary<Area,List<Animal>>();
        readonly List<Area> expired=new List<Area>();
        readonly Dictionary<long,Animal> fallen=new Dictionary<long,Animal>();
        readonly Mesh[] models=new Mesh[MeshCount];
        readonly Matrix4x4[][] matrices=new Matrix4x4[MeshCount][];
        readonly int[] counts=new int[MeshCount];
        readonly List<Animal> shownLocalAnimals=new List<Animal>();
        readonly Material material;
        public int Visible {get;private set;}
        public int Killed=>fallen.Count;
        public Wildlife(Material fleet){material=fleet;}

        sealed class Animal : PoseState {
            public long Key;
            public int Group;
            public float Phase,Travel,Speed,Radius;
            public Vector2 Centre,Route;
            public float Offset,Progress,Drive;
            public int Escape;
            public float Delay,Duration;
            public Vector3 Origin;
            // The entire corridor is validated during placement. Turning back
            // along it keeps a startled herd out of water and off the road.
            public void Warn(Vector3 source,float radius,float duration=4) {
                if(Dead || (Feet-source).sqrMagnitude>radius*radius)return;
                if(Alert<=0)Brace=StartleDelay(Kind);
                Alert=Math.Max(Alert,duration);
                var to=source-Feet;
                var right=Vector3.Cross(Vector3.up,Forward);
                Attention=Mathf.Clamp(Mathf.Atan2(Vector3.Dot(to,right),Vector3.Dot(to,Forward))*Mathf.Rad2Deg,-33,33);
                if(Route.sqrMagnitude>0)
                    Escape=Vector2.Dot(new Vector2(Feet.x-source.x,Feet.z-source.z),Route)<0?-1:1;
            }
            public bool Dead,Excluded;
            public long RestingTile;
            public double Epoch;
            public Vector2 Velocity;

            void FollowFront(Grid g,float dt,double time){
                Alert=Mathf.Max(0,Alert-dt);
                Brace=Mathf.Max(0,Brace-dt);
                float alarm=Brace>0?0:Mathf.Clamp01(Alert);
                // A short swerve stays inside the clearing validated around
                // the route. Ease back after the warning without teleporting.
                float old=Drive;
                Drive=Mathf.MoveTowards(Drive,2.1f*Escape*alarm,dt*(alarm>0?3.2f:.55f));
                var p=Centre+Velocity*(float)(time-Epoch)+Route*Drive;
                float travel=Velocity.magnitude;
                float shift=Drive-old;
                Rest=(1-Mathf.Clamp01(travel*12))*(1-Mathf.Clamp01(Alert))*
                    Mathf.SmoothStep(0,1,.5f+.55f*Mathf.Sin(Clock*.43f+Phase));
                Stride+=Mathf.Abs(travel*dt+shift)*(Mathf.PI*2/(1.32f*Size));
                var heading=shift < -travel*dt?-Route:Route;
                Feet=Batch.P(p,g.H(p));
                var look=Batch.P(heading,g.H(p+heading*.5f)-g.H(p-heading*.5f)).normalized;
                Forward=Forward==Vector3.zero?look:Vector3.RotateTowards(Forward,look,dt*4,0);
            }

            // One low, winding run inside a checked meadow. Distance controls
            // the stride so the bound length is independent of frame rate.
            void Bound(Grid g,float dt){
                float length=Route.magnitude;
                Vector2 along=Route/length;
                Vector2 across=new Vector2(-along.y,along.x);
                bool alarm=Alert>0;
                if(Progress<.08f)Escape=1;
                if(Progress>length-.08f)Escape=-1;
                var tangent=along+across*(.3525f*Mathf.Cos(Progress*.47f+Phase));
                float yaw=Mathf.Atan2(tangent.x,tangent.y)+(Escape<0?Mathf.PI:0);
                float heading=Forward==Vector3.zero?yaw:Mathf.Atan2(Forward.x,Forward.z);
                float turn=Mathf.DeltaAngle(heading*Mathf.Rad2Deg,yaw*Mathf.Rad2Deg);
                heading+=Mathf.Clamp(turn,-690*dt,690*dt)*Mathf.Deg2Rad;
                bool pause=Brace>0 || Mathf.Abs(turn)>40 || (!alarm && Mathf.Sin(.95f*Clock+Phase)>.05f);
                Drive=Mathf.MoveTowards(Drive,pause?0:alarm?7.5f:1.15f,dt*(pause?32:18));
                float before=Progress;
                if(Mathf.Abs(turn)<=40)Progress=Mathf.Clamp(Progress+Escape*Drive*dt,0,length);
                float hop=Mathf.Abs(Progress-before);
                Stride+=hop*(2*Mathf.PI/(Size*Mathf.Lerp(.68f,2.32f,Mathf.Clamp01((Drive-1)/6.5f))));
                Rest=1-Mathf.Clamp01(Drive/1.15f);
                float curve=Progress*.47f+Phase;
                var p=Centre+along*Progress+across*(.75f*Mathf.Sin(curve));
                var aim=new Vector2(Mathf.Sin(heading),Mathf.Cos(heading));
                Feet=Batch.P(p,g.H(p));
                Forward=Batch.P(aim,g.H(p+aim*.5f)-g.H(p-aim*.5f)).normalized;
            }

            public void Step(Grid g,float dt,double time){
                if(Dead){
                    Roll=Mathf.Min(1,Roll+dt*1.6f);
                    return;
                }
                if(Duration>0 && dt>0){
                    Delay-=dt;
                    if(Delay<=0){Warn(Origin,Mathf.Infinity,Duration);Duration=0;}
                }
                Clock+=dt;
                if(Key<0){FollowFront(g,dt,time);return;}
                if(Kind>=Elephant && Kind<=Sheep){WalkResident(this,g,dt);return;}
                if(Kind==Hare){
                    Alert=Mathf.Max(0,Alert-dt);
                    Brace=Mathf.Max(0,Brace-dt);
                    Bound(g,dt);return;
                }
                // Pause to graze between walks. Ramp speed before moving the hooves.
                float grazing=Mathf.Sin(Clock*.31f+Phase);
                Rest=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.33f,.75f,grazing));
                Alert=Mathf.Max(0,Alert-dt);
                Brace=Mathf.Max(0,Brace-dt);
                float panic=Mathf.Clamp01(Alert);
                float freeze=Brace>0?1:0;
                float flee=panic*(1-freeze);
                float distance=Route.magnitude;
                float movement=0;
                if(distance>0){
                    // Follow the herd to the other feeding ground and rest
                    // at either end. Time is universal, not tied to frame rate.
                    float target=RouteTarget(time,distance,Offset);
                    if(panic>0)target=Escape<0?0:distance;
                    float delta=target-Progress;
                    float wanted=Mathf.Clamp(delta,-1,1)*(1.15f+flee*Burst(Kind));
                    Drive=freeze>0?0:Mathf.MoveTowards(Drive,wanted,dt*5);
                    float next=Mathf.Clamp(Progress+Drive*dt,0,distance);
                    movement=next-Progress;
                    Progress=next;
                }
                float commute=Mathf.Clamp01(Mathf.Abs(Drive));
                Rest*=1-Mathf.Max(panic,commute);
                float step=(Speed+flee*Burst(Kind))*dt*(1-Rest)*(1-freeze)*(1-.89f*commute);
                Travel+=step;
                Stride+=(step+Mathf.Abs(movement))*(Mathf.PI*2/((Kind==Moose?1.68f:Kind==Bison?1.12f:1.32f)*Size));
                float a=Phase+Travel/Radius;
                var radial=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                Vector2 p=Centre+radial*Radius;
                Vector2 tangent=new Vector2(-radial.y,radial.x);
                if(distance>0){
                    p+=Route*(Progress/distance);
                    if(Mathf.Abs(movement)>.00001f)tangent=(Route*(movement/distance)+tangent*step).normalized;
                }
                Feet=Batch.P(p,g.H(p));
                var look=Batch.P(tangent,g.H(p+tangent*.5f)-g.H(p-tangent*.5f)).normalized;
                Forward=Forward==Vector3.zero?look:Vector3.RotateTowards(Forward,look,dt*4,0);
            }
        }

        // Regional approximations. The land-cover mask selects the actual
        // openings. The more densely sampled parks have long-established herds.
        // With a nonzero margin this is an overlap query. Park windows
        // stay first because they allow trials beyond the general budget.
        static int Species(double lat,double lon,out bool park,double dy=0,double dx=0){
            double south=lat-dy,north=lat+dy,west=lon-dx,east=lon+dx;
            park=false;
            if(Math.Abs(lat-34.685)<.011+dy && Math.Abs(lon-135.843)<.016+dx){
                park=true;
                return Doe;
            }
            if(Math.Abs(lat-51.445)<.014+dy && Math.Abs(lon+.271)<.022+dx){
                park=true;
                return Buck;
            }
            if(Math.Abs(lat-38.962)<.029+dy && Math.Abs(lon+77.047)<.009+dx){
                park=true;
                return Buck;
            }
            // Herd ranges within the northern Great Plains and Rockies.
            if((north>=44.1 && south<45.2 && east>=-111.2 && west<=-109.9) ||
               (north>=43.3 && south<44 && east>=-103.65 && west<=-102.0) ||
               (north>=47.5 && south<48.1 && east>=-108.7 && west<=-107.4) ||
               (north>=34.65 && south<34.83 && east>=-98.88 && west<=-98.5))return Bison;
            if((north>=46 && south<56 && east>=-95 && west<=-66) ||
               (north>=53 && south<59 && east>=-132 && west<=-101) ||
               (north>=59 && south<63 && east>=-153 && west<=-145) ||
               (north>=56 && south<63 && east>=12 && west<=28))return Moose;
            if(north>=-29 && south< -18 && east>=14 && west<=24)return Oryx;
            if(north>=56 && south<73 && ((east>=-168 && west<=-59) || (east>=11 && west<=39)))return Caribou;
            if(north>=30 && south<=51 && east>=-115 && west< -95)return Pronghorn;
            if(north>=-22 && south<=-8 && east>=21 && west<=36)return Zebra;
            if(north>=26 && south<=49 && east>=-95 && west<=-69)return Buck;
            if(north>=41 && south<=45.6 && east>=139 && west<=146)return Doe;
            if(north>=-4.5 && south<=-1 && east>=34 && west<=37)return Impala;
            if(north>=-25.6 && south<=-22.3 && east>=31 && west<=32)return Impala;
            return -1;
        }

        static int HerdTrials(Grid grid,bool featured){
            // The first 80 featured points can be outside the normal square.
            // For other tiles the half-width includes the 20 m edge margin.
            if(featured)return 384;
            double dy=grid.Size*.5/111195.0;
            return Species(grid.Lat,grid.Lon,out bool park,dy,dy/grid.Cos)<0?0:park?384:128;
        }

        // Longer wilderness corridors use a slower cycle to avoid sprinting between pastures.
        static float RouteTarget(double time,float length,float phase){
            double period=length>180?1800:720;
            double fraction=.5+.76*Math.Sin(time%period*(2*Math.PI/period)+phase);
            return (float)Math.Max(0,Math.Min(1,fraction))*length;
        }
        static float Burst(int kind)=>kind==Bison?2.7f:kind==Moose?3.8f:kind==Oryx?5.2f:3.3f;
        static float StartleDelay(int kind)=>kind==Elephant?.63f:kind==Hippo?.48f:
            kind==Sheep?.18f:kind==Lion || kind==Lioness?.33f:kind==Hare?.24f:kind==Bison?.83f:kind==Moose?.49f:kind==Oryx?.16f:0;
        static bool Relay(int group,int otherGroup,float separation2,bool down,bool excluded)=>
            !down && !excluded && group==otherGroup && separation2<36*36;

        // Keep the migratory members of a group on the shortest validated
        // corridor. Local grazers have no safe corridor and stay in their clearing.
        static int SharedRoute(int length,int common)=>length<28?common:Math.Min(length,common);
        static float Response(float distance,bool total){
            float range=total?210:78;
            return distance>=0 && distance<range?(total?3:1.5f)+(1-distance/range)*(total?4:2):0;
        }
        public void Disturb(Vector3 world,bool total){
            foreach(var pair in herds){
                var a=pair.Key;
                if(!a.Root || pair.Value.Count==0)continue;
                Vector3 source=a.Root.transform.InverseTransformPoint(world);
                float reach=a.G.Size*.5f+210;
                if(Mathf.Abs(source.x)>reach || Mathf.Abs(source.z)>reach)continue;
                foreach(var animal in pair.Value){
                    if(animal.Dead || animal.Excluded)continue;
                    float distance=(animal.Feet-source).magnitude;
                    float duration=Response(distance,total);
                    if(duration<=0 || duration<=animal.Duration)continue;
                    float travel=distance/343f;
                    if(animal.Duration<=0 || travel<animal.Delay)animal.Delay=travel;
                    animal.Duration=duration;animal.Origin=source;
                }
            }
        }

        // Standalone check for the assembly probe. No Unity engine calls.
        public static void CheckBehavior(){
            Grid At(double lat,double lon)=>new Grid((int)Grid.TileX(lon),(int)Grid.TileY(lat));
            // A centre outside a park can still supply an eligible candidate.
            if(HerdTrials(At(1.29,103.86),false)!=0 || HerdTrials(At(1.29,103.86),true)!=384 ||
                HerdTrials(At(44.61,-110.54),false)!=128 ||
                HerdTrials(At(38.962,-77.039),false)!=384 ||
                HerdTrials(At(51.445,-.25),false)!=384 ||
                HerdTrials(At(34.685,135.858),false)!=384 ||
                Species(-8.001,36.005,out _,.01,.01)!=Zebra ||
                Species(56.005,-90,out _,.01,.01)!=Moose)
                throw new InvalidOperationException("Herd search limits or habitat margins");
            if(!GrazingCountry(52.4,-3.8) || !GrazingCountry(-45.7,169.3) ||
                GrazingCountry(51.445,-.271) || !RiverCountry(-15.73,29.31) ||
                !Savanna(-1.47,35.02) || Savanna(1.29,103.86) || StartleDelay(Elephant)<=StartleDelay(Sheep))
                throw new InvalidOperationException("Resident ranges or reaction timing");
            if(!HareRange(52.1,.4) || !HareRange(50,10) || HareRange(35,140) ||
                HareRange(61,12) || StartleDelay(Hare)<=0 || Relay(-1,0,1,false,false))
                throw new InvalidOperationException("Hare range or alarm");
            if(SharedRoute(0,480)!=480 || SharedRoute(27,180)!=180 || SharedRoute(148,480)!=148 ||
                SharedRoute(280,148)!=148 || Response(0,true)!=7 || Response(210,true)!=0 ||
                Response(78,false)!=0 || Response(165,true)<=0 || Response(10,true)<=Response(60,true) ||
                Response(float.NaN,false)!=0)throw new InvalidOperationException("Group passage or disturbance");
            if(Species(44.61,-110.54,out _)!=Bison || Species(43.75,-103.4,out _)!=Bison ||
                Species(61.24,-149.88,out _)!=Moose || Species(58.3,14.8,out _)!=Moose ||
                Species(-24.2,20.1,out _)!=Oryx || Species(40,-104,out _)!=Pronghorn ||
                Species(65,-147,out _)!=Caribou || Species(1.29,103.86,out _)!=-1 ||
                Species(34.685,135.843,out bool park)!=Doe || !park)
                throw new InvalidOperationException("Wildlife regional assignment");
            if(RouteTarget(450,480,0)!=480 || RouteTarget(1350,480,0)!=0 ||
                Math.Abs(RouteTarget(1827,480,1)-RouteTarget(27,480,1))>.0001 ||
                RouteTarget(180,150,0)!=150 || RouteTarget(540,150,0)!=0)
                throw new InvalidOperationException("Herd route timing");
            if(!Relay(5,5,35*35,false,false) || Relay(5,6,1,false,false) ||
                Relay(5,5,37*37,false,false) || Relay(5,5,0,true,false) || Relay(5,5,0,false,true))
                throw new InvalidOperationException("Herd alert isolation");
            if(!(Burst(Bison)<Burst(Moose) && Burst(Moose)<Burst(Oryx) &&
                StartleDelay(Bison)>StartleDelay(Moose) && StartleDelay(Moose)>StartleDelay(Oryx)))
                throw new InvalidOperationException("Species reaction timing");
        }

        static bool Clearing(Grid grid,byte[] mask,Vector2 middle,float radius,bool park,bool clipped=false,float datum=0){
            // Check every mask cell in the walk including the length of the head.
            float density=District.Pixels/grid.Size;
            int x=(int)((middle.x+grid.Size*.5f)*density);
            int z=(int)((middle.y+grid.Size*.5f)*density);
            int reach=Mathf.CeilToInt((radius+1.65f)*density);
            if(!clipped && (x<reach || z<reach || x+reach>=District.Pixels || z+reach>=District.Pixels))return false;
            for(int j=Math.Max(0,z-reach);j<=Math.Min(District.Pixels-1,z+reach);j++){
                int row=j*District.Pixels;
                for(int i=Math.Max(0,x-reach);i<=Math.Min(District.Pixels-1,x+reach);i++){
                    int flags=mask[row+i];
                    if((flags&District.Meadow)==0 || (flags&(District.Block|District.Water|District.Verge|District.Forest))!=0)return false;
                    if(!park && (flags&District.Urban)!=0)return false;
                }
            }
            float ground=clipped?datum:grid.H(middle);
            if(!(ground>.05f))return false;
            for(int k=0;k<8;k++){
                float a=k*Mathf.PI*.25f;
                float height=grid.H(middle+radius*new Vector2(Mathf.Cos(a),Mathf.Sin(a)));
                if(!(height>0) || Mathf.Abs(height-ground)>radius*.19f)return false;
            }
            return true;
        }

        static bool Open(Area area,Vector2 p,float radius,bool park){
            return Clearing(area.G,area.Flags,p,radius,park) && ClearOfTrees(area,p,radius);
        }
        static bool ClearOfTrees(Area area,Vector2 p,float radius){
            var point=Batch.P(p,area.G.H(p));
            float range=radius+1.6f;
            foreach(var group in area.Canopy.Groups){
                if(group.Bounds.SqrDistance(point)>range*range+9)continue;
                foreach(var tree in group.Items){
                    var d=tree.Centre-point;
                    if(d.x*d.x+d.z*d.z<range*range)return false;
                }
            }
            return true;
        }

        List<Animal> Populate(Area area){
            var grid=area.G;
            var herd=new List<Animal>();
            double now=Planetarium.GetUniversalTime();
            long baseId=((long)grid.Y*Grid.N+grid.X)*32;
            // Probe the principal clearings first in the three bundled parks.
            // Every candidate still passes exactly the same terrain checks.
            var focus=grid.Local(34.685,135.843);
            if(focus.magnitude>grid.Size)focus=grid.Local(51.445,-.271);
            if(focus.magnitude>grid.Size)focus=grid.Local(-1.47,35.02);
            bool featured=focus.magnitude<grid.Size;
            int trials=HerdTrials(grid,featured);
            var rng=trials==0?null:new System.Random((int)(baseId/32));
            for(int trial=0;trial<trials && herd.Count<12;trial++){
                float span=grid.Size-40;
                var centre=new Vector2((float)rng.NextDouble()-.5f,(float)rng.NextDouble()-.5f)*span;
                if(featured && trial<80){
                    float angle=trial*2.39996f;
                    centre=focus+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*Mathf.Sqrt(trial)*24;
                }
                int kind=Species(grid.Lat+centre.y/111195.0,grid.Lon+centre.x/(111195*grid.Cos),out bool park);
                if(kind<0)continue;
                if(!park && trial>=128)continue;
                bool separated=true;
                foreach(var other in herd)
                    if((centre-other.Centre).sqrMagnitude<45*45){separated=false;break;}
                if(!separated)continue;
                int members=kind==Moose?rng.Next(1,3):rng.Next(2,5);
                if(kind==Impala && rng.Next(3)==0)kind=Zebra;
                float bearing=(float)rng.NextDouble()*6.283185f;
                var axis=new Vector2(Mathf.Sin(bearing),Mathf.Cos(bearing));
                float cycle=(float)rng.NextDouble()*6.283185f;
                int first=herd.Count,common=480;
                for(int member=0;member<members && herd.Count<12;member++){
                    var p=centre+new Vector2(-axis.y,axis.x)*(14*member);
                    float radius=3.5f+(float)rng.NextDouble()*2.5f;
                    float margin=kind==Bison || kind==Moose?.72f:0;
                    if(!Open(area,p,radius+margin,park))continue;
                    // Extra two metres of mask overlap cover the gap
                    // between successive samples, including diagonal travel.
                    int length=0;
                    int maxRoute=grid.Climate!=0 && !grid.SparseHabitat?480:180;
                    for(int i=0;i<=maxRoute;i+=4){
                        if(!Open(area,p+axis*i,radius+margin+2,park))break;
                        length=i;
                    }
                    long key=baseId+herd.Count;
                    var animal=new Animal{
                        Route=length>=28?axis*length:Vector2.zero,Offset=cycle,Group=trial,
                        Kind=kind==Buck && member>0?Doe:kind,Key=key,Centre=p,Radius=radius,
                        Phase=(float)rng.NextDouble()*6.28f,Size=.83f+(float)rng.NextDouble()*.23f,
                        Clock=(float)rng.NextDouble()*18,Speed=.72f+(float)rng.NextDouble()*.64f
                    };
                    animal.Size*=kind==Bison?1.53f:kind==Moose?1.47f:kind==Oryx?1.12f:kind==Zebra?1.31f:kind==Caribou?1.18f:kind==Pronghorn?.88f:1;
                    common=SharedRoute(length,common);
                    herd.Add(fallen.TryGetValue(key,out var previous)?previous:animal);
                }
                for(int k=first;k<herd.Count;k++){
                    var animal=herd[k];
                    if(animal.Dead)continue;
                    if(animal.Route.sqrMagnitude>0)animal.Route=axis*common;
                    animal.Progress=RouteTarget(now,animal.Route.magnitude,animal.Offset);
                    animal.Step(grid,0,now);
                }
            }
            Residents(area,herd,baseId);
            TryHare(area,herd,baseId);
            RestoreTravellers(grid,herd);
            return herd;
        }

        // Illustrative brown-hare country. The meadow, slope and canopy
        // checks below decide whether a location is actually usable.
        static bool HareRange(double lat,double lon)=>
            (lat>=50.7 && lat<=54.7 && lon>=-3 && lon<=1.8) ||
            (lat>=47 && lat<=54.5 && lon>=-1.8 && lon<=20);

        void TryHare(Area area,List<Animal> herd,long baseId){
            var g=area.G;
            if(!HareRange(g.Lat,g.Lon) || g.Distant)return;
            // An independent stream and ID keep the other populations stable.
            var random=new System.Random(unchecked((int)(baseId/32)^0x52414242));
            if(random.Next(4)!=0)return;
            long key=baseId+28;
            for(int trial=0;trial<48;trial++){
                float span=g.Size-60;
                var p=new Vector2((float)random.NextDouble()-.5f,(float)random.NextDouble()-.5f)*span;
                if(g.H(p)>550 || !Open(area,p,3,false))continue;
                float angle=(float)random.NextDouble()*(2*Mathf.PI);
                var axis=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle));
                // Four-metre steps overlap even at the extremes of the curved run.
                int length=0;
                while(length<40 && Open(area,p+axis*(length+4),3,false))length+=4;
                if(length<24)continue;
                if(!fallen.TryGetValue(key,out var animal)){
                    animal=new Animal{Kind=Hare,Key=key,Group=-1,Centre=p,Route=axis*length,
                        Phase=(float)random.NextDouble()*6.28f,Size=.94f+.12f*(float)random.NextDouble(),
                        Clock=(float)random.NextDouble()*12,Progress=length*.5f,Escape=1};
                    animal.Step(g,0,0);
                }
                animal.Excluded=true;
                herd.Add(animal);
                return;
            }
        }

        void Pose(int id,Matrix4x4 model){
            if(!models[id]){
                models[id]=Sculpt.Build(id).Upload("ReCivil wildlife "+id);
                matrices[id]=new Matrix4x4[DrawLimit*(id>=Shin?4:1)];
            }
            matrices[id][counts[id]++]=model;
        }
        readonly Matrix4x4[] rig=new Matrix4x4[10];
        void DrawAnimal(Animal a,Matrix4x4 map){
            Articulate(a,map,rig);
            for(int i=0;i<rig.Length;i++)Pose(Segment(a.Kind,i),rig[i]);
        }

        public void Draw(List<Area> areas,ViewCone view,bool lite,float dt,float night,VegetationBridge.Site site,CelestialBody earth){
            Visible=0;
            // Clear eligibility first, even if this tile is culled entirely.
            foreach(var previous in shownLocalAnimals)previous.Excluded=true;
            shownLocalAnimals.Clear();
            expired.Clear();
            foreach(var item in herds)if(!areas.Contains(item.Key))expired.Add(item.Key);
            foreach(var item in expired){herds.Remove(item);passages.Remove(item);}
            if(!SystemInfo.supportsInstancing)return;
            passageAreas=areas;
            float radius=lite?175:350;
            int budget=lite?8:DrawLimit;
            double time=Planetarium.GetUniversalTime();
            var spaceCentre=site.Enabled?site.Centre(earth):Vector3.zero;
            foreach(var area in areas){
                if(area.G.Distant)continue;
                var root=area.Root.transform;
                var local=root.InverseTransformPoint(view.Focus);
                var grid=area.G;
                if(Mathf.Max(Mathf.Abs(local.x),Mathf.Abs(local.z))>grid.Size*.5f+radius)continue;
                if(Mathf.Abs(local.y-grid.H(new Vector2(local.x,local.z)))>radius+90)continue;
                if(!herds.TryGetValue(area,out var herd)){
                    herd=Populate(area);
                    herds.Add(area,herd);
                }
                RefreshPassage(area,herd,local,radius,time);
                var map=root.localToWorldMatrix;
                var ksc=site.Enabled?root.InverseTransformPoint(spaceCentre):Vector3.zero;
                foreach(var a in herd){
                    a.Step(grid,Mathf.Clamp(dt,0,.12f),time);
                    bool hare=a.Kind==Hare;
                    bool localAnimal=a.Kind>=Hare || a.Key<0;
                    bool blocked=site.Excludes(ksc,a.Feet,a.Kind==Elephant?4:2);
                    a.Excluded=localAnimal || blocked;
                    float limit=hare?(lite?55:95):radius;
                    if(blocked || Visible>=budget || (a.Feet-local).sqrMagnitude>limit*limit)continue;
                    Vector3 point=map.MultiplyPoint3x4(a.Feet);
                    if(!view.Contains(point,hare?1:a.Kind==Elephant?5:a.Kind==Moose?4:3) || !view.Near(point,limit))continue;
                    DrawAnimal(a,map);
                    if(localAnimal){a.Excluded=false;shownLocalAnimals.Add(a);}
                    Visible++;
                }
            }
            passageAreas=null;
            for(int i=0;i<counts.Length;i++){
                if(counts[i]==0)continue;
                Graphics.DrawMeshInstanced(models[i],0,material,matrices[i],counts[i],null,
                    ShadowCastingMode.On,true,15,null,LightProbeUsage.Off,null);
                counts[i]=0;
            }
        }

        static bool Strike(Animal animal,Vessel vessel,Matrix4x4 local,Vector3 movement){
            Body(animal,out var centre,out var body);
            var rotation=Quaternion.Inverse(Quaternion.LookRotation(animal.Forward,Vector3.up));
            var relative=Matrix4x4.Rotate(rotation)*local;
            foreach(var part in vessel.parts){
                if(!part || !part.collider || !part.collider.enabled || part.collider.isTrigger)continue;
                var bounds=part.collider.bounds;
                var size=bounds.extents;
                var half=body;
                for(int i=0;i<3;i++)
                    half[i]+=Mathf.Abs(relative[i,0])*size.x+Mathf.Abs(relative[i,1])*size.y+Mathf.Abs(relative[i,2])*size.z;
                var start=rotation*(local.MultiplyPoint3x4(bounds.center)-centre-movement*.4f);
                var path=rotation*movement;
                var target=new Bounds(Vector3.zero,2*half);
                if(target.Contains(start) || (target.IntersectRay(new Ray(start,path),out float t) && t<=path.magnitude))return true;
            }
            return false;
        }
        public void Sweep(List<Area> areas,CelestialBody earth){
            if(herds.Count==0 || FlightGlobals.VesselsLoaded==null)return;
            foreach(var v in FlightGlobals.VesselsLoaded){
                if(!v || !v.loaded || v.packed || v.mainBody!=earth || v.heightFromTerrain>120)continue;
                Vector3 delta=(Vector3)v.srf_velocity*Mathf.Min(Time.fixedDeltaTime,.1f);
                float reach=v.vesselSize.magnitude+delta.magnitude+3;
                foreach(var area in areas){
                    if(!herds.TryGetValue(area,out var herd) || herd.Count==0)continue;
                    var local=area.Root.transform.worldToLocalMatrix;
                    var centre=local.MultiplyPoint3x4((Vector3)v.CoM);
                    var travel=local.MultiplyVector(delta);
                    foreach(var a in herd){
                        if(a.Dead || a.Excluded)continue;
                        bool calm=a.Alert<=0;
                        a.Warn(centre,v.isEVA?12:Mathf.Min(90,17+reach+(float)v.srfSpeed*.5f));
                        // One hop per new scare. Indirect warnings do not
                        // propagate again or refresh the source's timer.
                        if(calm && a.Alert>0)foreach(var peer in herd){
                            if(peer==a || peer.Alert>0 || !Relay(a.Group,peer.Group,
                                (peer.Feet-a.Feet).sqrMagnitude,peer.Dead,peer.Excluded))continue;
                            peer.Warn(centre,Mathf.Infinity,2.6f);
                        }
                        float extent=a.Kind==Elephant?reach+1:reach;
                        if(v.isEVA || v.srfSpeed<3 || (a.Feet-centre).sqrMagnitude>extent*extent)continue;
                        if(!Strike(a,v,local,travel))continue;
                        a.Side=Vector3.Dot(travel,Vector3.Cross(Vector3.up,a.Forward))>0?-1:1;
                        a.Dead=true;
                        if(a.Key<0)a.RestingTile=Tile(area.G);
                        fallen[a.Key]=a;
                    }
                }
            }
        }
        public void Reset(){
            shownLocalAnimals.Clear();
            herds.Clear();
            passages.Clear();passageAreas=null;
            fallen.Clear();
            Visible=0;
        }
        public void Dispose(){
            Reset();
            foreach(var mesh in models)if(mesh)Object.Destroy(mesh);
        }

    }
}
