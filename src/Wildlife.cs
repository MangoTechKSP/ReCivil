using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCity {
    // All transforms are relative to the terrain tile. Floating-origin shifts
    // never change an animal's trail, its gait, or a recorded resting position.
    internal sealed class Wildlife : IDisposable {
        const int DrawLimit=24;
        const int Doe=0, Buck=1, Impala=2, Shin=6, Thigh=7;
        readonly Dictionary<Area,List<Animal>> herds=new Dictionary<Area,List<Animal>>();
        readonly List<Area> expired=new List<Area>();
        readonly Dictionary<long,Animal> fallen=new Dictionary<long,Animal>();
        readonly Mesh[] models=new Mesh[8];
        readonly Matrix4x4[][] matrices=new Matrix4x4[8][];
        readonly int[] counts=new int[8];
        readonly Material material;
        public int Visible {get;private set;}
        public int Killed=>fallen.Count;
        public Wildlife(Material fleet){material=fleet;}

        sealed class Animal {
            public long Key;
            public int Kind;
            public float Size,Phase,Travel,Stride,Clock,Speed,Radius,Rest,Roll,Side;
            public Vector2 Centre;
            public Vector3 Feet,Forward;
            public bool Dead,Excluded;

            public void Step(Grid g,float dt){
                if(Dead){
                    Roll=Mathf.Min(1,Roll+dt*1.6f);
                    return;
                }
                Clock+=dt;
                // Pause to graze between walks. Ramp speed before moving the hooves.
                float grazing=Mathf.Sin(Clock*.31f+Phase);
                Rest=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.33f,.75f,grazing));
                float step=Speed*dt*(1-Rest);
                Travel+=step;
                Stride+=step*(Mathf.PI*2/(1.32f*Size));
                float a=Phase+Travel/Radius;
                var radial=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                Vector2 p=Centre+radial*Radius;
                Vector2 tangent=new Vector2(-radial.y,radial.x);
                Feet=Batch.P(p,g.H(p));
                Forward=Batch.P(tangent,g.H(p+tangent*.5f)-g.H(p-tangent*.5f)).normalized;
            }
        }

        // Regional approximations. The land-cover mask selects the actual
        // openings. The more densely sampled parks have long-established herds.
        static int Species(double lat,double lon,out bool park){
            park=false;
            if(Math.Abs(lat-34.685)<.011 && Math.Abs(lon-135.843)<.016){
                park=true;
                return Doe;
            }
            if(Math.Abs(lat-51.445)<.014 && Math.Abs(lon+.271)<.022){
                park=true;
                return Buck;
            }
            if(Math.Abs(lat-38.962)<.029 && Math.Abs(lon+77.047)<.009){
                park=true;
                return Buck;
            }
            if(lat>=26 && lat<=49 && lon>=-95 && lon<=-69)return Buck;
            if(lat>=41 && lat<=45.6 && lon>=139 && lon<=146)return Doe;
            if(lat>=-4.5 && lat<=-1 && lon>=34 && lon<=37)return Impala;
            if(lat>=-25.6 && lat<=-22.3 && lon>=31 && lon<=32)return Impala;
            return -1;
        }

        static bool Clearing(Grid grid,byte[] mask,Vector2 middle,float radius,bool park){
            // Check every mask cell in the walk including the length of the head.
            float density=District.Pixels/grid.Size;
            int x=(int)((middle.x+grid.Size*.5f)*density);
            int z=(int)((middle.y+grid.Size*.5f)*density);
            int reach=Mathf.CeilToInt((radius+1.65f)*density);
            if(x<reach || z<reach || x+reach>=District.Pixels || z+reach>=District.Pixels)return false;
            for(int j=z-reach;j<=z+reach;j++){
                int row=j*District.Pixels;
                for(int i=x-reach;i<=x+reach;i++){
                    int flags=mask[row+i];
                    if((flags&District.Meadow)==0 || (flags&(District.Block|District.Water|District.Verge|District.Forest))!=0)return false;
                    if(!park && (flags&District.Urban)!=0)return false;
                }
            }
            float ground=grid.H(middle);
            if(!(ground>.05f))return false;
            for(int k=0;k<8;k++){
                float a=k*Mathf.PI*.25f;
                float height=grid.H(middle+radius*new Vector2(Mathf.Cos(a),Mathf.Sin(a)));
                if(!(height>0) || Mathf.Abs(height-ground)>radius*.19f)return false;
            }
            return true;
        }

        static bool Open(Area area,Vector2 p,float radius,bool park){
            if(!Clearing(area.G,area.Flags,p,radius,park))return false;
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
            long baseId=((long)grid.Y*Grid.N+grid.X)*32;
            var rng=new System.Random((int)(baseId/32));
            // Probe the principal clearings first in the three bundled parks.
            // Every candidate still passes exactly the same terrain checks.
            var focus=grid.Local(34.685,135.843);
            if(focus.magnitude>grid.Size)focus=grid.Local(51.445,-.271);
            if(focus.magnitude>grid.Size)focus=grid.Local(-1.47,35.02);
            bool featured=focus.magnitude<grid.Size;
            for(int trial=0;trial<384 && herd.Count<12;trial++){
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
                int members=rng.Next(2,5);
                for(int member=0;member<members && herd.Count<12;member++){
                    var p=centre+new Vector2(14*(member%2),14*(member/2));
                    float radius=3.5f+(float)rng.NextDouble()*2.5f;
                    if(!Open(area,p,radius,park))continue;
                    long key=baseId+herd.Count;
                    var animal=new Animal{
                        Kind=kind==Buck && member>0?Doe:kind,Key=key,Centre=p,Radius=radius,
                        Phase=(float)rng.NextDouble()*6.28f,Size=.83f+(float)rng.NextDouble()*.23f,
                        Clock=(float)rng.NextDouble()*18,Speed=.72f+(float)rng.NextDouble()*.64f
                    };
                    animal.Step(grid,0);
                    herd.Add(fallen.TryGetValue(key,out var previous)?previous:animal);
                }
            }
            return herd;
        }

        void Pose(int id,Matrix4x4 model){
            if(!models[id]){
                models[id]=Sculpt.Build(id).Upload("ReCity wildlife "+id);
                matrices[id]=new Matrix4x4[DrawLimit*(id>=Shin?4:1)];
            }
            matrices[id][counts[id]++]=model;
        }
        void Limb(Matrix4x4 world,int id,Vector3 start,Vector3 end){
            Vector3 axis=end-start;
            Pose(id,world*Matrix4x4.TRS(start,Quaternion.FromToRotation(Vector3.up,axis),new Vector3(1,axis.magnitude,1)));
        }
        void DrawAnimal(Animal a,Matrix4x4 map){
            float fall=Mathf.SmoothStep(0,1,a.Roll);
            float bounce=a.Roll>.8f?Mathf.Sin((a.Roll-.8f)*Mathf.PI*5)*.04f:0;
            float gait=(1-fall)*(1-a.Rest);
            float lift=.865f+.023f*Mathf.Sin(2*a.Stride)*gait;
            var anchor=a.Feet+Vector3.up*(Mathf.Lerp(lift,.232f,fall)+bounce)*a.Size;
            var attitude=Quaternion.LookRotation(a.Forward,Vector3.up)*Quaternion.AngleAxis(a.Side*fall*90,Vector3.forward);
            var world=map*Matrix4x4.TRS(anchor,attitude,Vector3.one*a.Size);
            Pose(a.Kind,world);
            float bow=Mathf.Lerp(114*a.Rest+3*Mathf.Sin(a.Clock*1.8f),42,fall);
            var neck=Quaternion.Euler(bow,10*Mathf.Sin(a.Clock*.79f)*(1-fall),0);
            Pose(a.Kind+3,world*Matrix4x4.TRS(new Vector3(0,.055f,.387f),neck,Vector3.one));
            for(int side=-1;side<=1;side+=2){
                for(int front=-1;front<=1;front+=2){
                    float phase=a.Stride+(side<0?Mathf.PI:0)+(front<0?2.13f:0);
                    float swing=Mathf.Sin(phase)*gait;
                    var hip=new Vector3(.117f*side,-.028f,front*.395f);
                    var foot=new Vector3(.127f*side,-lift+.118f*Mathf.Max(0,Mathf.Cos(phase))*gait,
                        front*.414f-.233f*swing+.16f*front*fall);
                    var joint=(hip+foot)*.5f;
                    joint.z+=front*(.062f+.134f*Mathf.Max(0,Mathf.Cos(phase))*gait+.11f*fall);
                    Limb(world,Thigh,hip,joint);
                    Limb(world,Shin,joint,foot);
                }
            }
        }

        public void Draw(List<Area> areas,ViewCone view,bool lite,float dt,float night,VegetationBridge.Site site,CelestialBody earth){
            Visible=0;
            expired.Clear();
            foreach(var item in herds)if(!areas.Contains(item.Key))expired.Add(item.Key);
            foreach(var item in expired)herds.Remove(item);
            if(!SystemInfo.supportsInstancing)return;
            float radius=lite?175:350;
            int budget=lite?8:DrawLimit;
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
                var map=root.localToWorldMatrix;
                var ksc=site.Enabled?root.InverseTransformPoint(spaceCentre):Vector3.zero;
                foreach(var a in herd){
                    a.Step(grid,Mathf.Clamp(dt,0,.12f));
                    a.Excluded=site.Excludes(ksc,a.Feet,2);
                    if(a.Excluded || Visible>=budget || (a.Feet-local).sqrMagnitude>radius*radius)continue;
                    Vector3 point=map.MultiplyPoint3x4(a.Feet);
                    if(!view.Contains(point,2) || !view.Near(point,radius))continue;
                    DrawAnimal(a,map);
                    Visible++;
                }
            }
            for(int i=0;i<counts.Length;i++){
                if(counts[i]==0)continue;
                Graphics.DrawMeshInstanced(models[i],0,material,matrices[i],counts[i],null,
                    ShadowCastingMode.On,true,15,null,LightProbeUsage.Off,null);
                counts[i]=0;
            }
        }

        static bool Strike(Animal animal,Vessel vessel,Matrix4x4 local,Vector3 movement){
            var centre=animal.Feet+Vector3.up*(.72f*animal.Size);
            var body=new Vector3(.33f,.48f,.79f)*animal.Size;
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
                if(!v || !v.loaded || v.packed || v.isEVA || v.mainBody!=earth || v.heightFromTerrain>120 || v.srfSpeed<3)continue;
                Vector3 delta=(Vector3)v.srf_velocity*Mathf.Min(Time.fixedDeltaTime,.1f);
                float reach=v.vesselSize.magnitude+delta.magnitude+3;
                foreach(var area in areas){
                    if(!herds.TryGetValue(area,out var herd) || herd.Count==0)continue;
                    var local=area.Root.transform.worldToLocalMatrix;
                    var centre=local.MultiplyPoint3x4((Vector3)v.CoM);
                    var travel=local.MultiplyVector(delta);
                    foreach(var a in herd){
                        if(a.Dead || a.Excluded || (a.Feet-centre).sqrMagnitude>reach*reach)continue;
                        if(!Strike(a,v,local,travel))continue;
                        a.Side=Vector3.Dot(travel,Vector3.Cross(Vector3.up,a.Forward))>0?-1:1;
                        a.Dead=true;
                        fallen[a.Key]=a;
                    }
                }
            }
        }
        public void Reset(){
            herds.Clear();
            fallen.Clear();
            Visible=0;
        }
        public void Dispose(){
            Reset();
            foreach(var mesh in models)if(mesh)Object.Destroy(mesh);
        }

        // Coat markings and the head move with their own mesh. All four
        // articulated legs share one upper and one lower mesh per herd.
        sealed class Sculpt : Form {
            const int Fur=0x95603b,Light=0xe7d2ad,DarkCoat=0x593824,Hoof=0x251d1b;
            Sculpt(Batch batch):base(batch,Vector3.zero){}
            public static Batch Build(int id){
                var batch=new Batch();
                var art=new Sculpt(batch);
                if(id<3)art.Body(id);
                else if(id<6)art.Head(id-3);
                else if(id==Thigh)art.Drum(6,.094f,.042f,-.09f,1.06f,Fur);
                else{
                    art.Drum(5,.042f,.024f,-.04f,.91f,DarkCoat);
                    art.Drum(5,.032f,.047f,.87f,1,Hoof);
                }
                return batch;
            }
            void Body(int kind){
                int coat=kind==Impala?0xbc7638:Fur;
                Ball(0,0,0,.223f,.236f,coat,0,6,2.85f);
                Ball(0,-.111f,.045f,.175f,.145f,Light,0,4,2.75f);
                Ball(0,.01f,-.446f,.184f,.21f,coat,0,4,1.2f);
                Ball(0,.02f,-.584f,.128f,.133f,Light,0,4,.92f);
                Beam(V(0,.13f,-.583f),V(0,-.049f,-.72f),.039f,DarkCoat);
                for(int side=-1;side<=1;side+=2){
                    if(kind==Impala){
                        Beam(V(.124f,.12f,-.561f),V(.123f,-.121f,-.581f),.017f,DarkCoat);
                    }else if(kind==Doe){
                        for(int i=0;i<9;i++){
                            float z=i*.084f-.335f;
                            float x=(.211f-.064f*Mathf.Abs(z))*side;
                            float y=.04f+.036f*(i%2);
                            m.Tri(V(x,y,z-.016f),V(x,y,z+.016f),V(x-side*.016f,y+.027f,z),Light);
                        }
                    }
                }
            }
            void Head(int kind){
                int coat=kind==Impala?0xbc7638:Fur;
                Loft(Ring(7,.16f,-.08f,0,1.13f),Ring(7,.09f,.47f,0,1.23f,0,.235f),coat);
                Ball(0,.487f,.279f,.114f,.127f,coat,0,4,1.47f);
                Beam(V(0,.48f,.326f),V(0,.385f,.56f),.073f,coat,0,7);
                Ball(0,.394f,.556f,.071f,.045f,Hoof,0,4,.68f);
                Beam(V(0,.409f,.297f),V(0,.337f,.527f),.035f,Light);
                for(int side=-1;side<=1;side+=2){
                    Ball(.104f*side,.508f,.316f,.021f,.023f,Hoof,0,4,1.1f);
                    var ear=V(.064f*side,.555f,.204f);
                    var tip=V(.23f*side,.736f,.115f);
                    var mid=(ear+tip)*.5f;
                    var right=V(.042f*side,-.044f,0);
                    m.Face(ear,mid+right,tip,mid-right,coat);
                    m.Tri(ear,mid+.7f*right,tip+Vector3.forward*.004f,Light);
                    if(kind==Doe)continue;
                    var root=V(.065f*side,.56f,.26f);
                    var bend=V(.183f*side,.799f,.144f);
                    var peak=V(.244f*side,.983f,.246f);
                    int horn=kind==Impala?Hoof:0xc3a478;
                    Beam(root,bend,.022f,horn);
                    Beam(bend,peak,.014f,horn);
                    Beam(peak,V(.181f*side,1.06f,.333f),.008f,horn);
                    if(kind==Buck){
                        Beam(bend,V(.164f*side,.929f,.393f),.012f,horn);
                        Beam(peak,V(.303f*side,1.09f,.205f),.011f,horn);
                    }
                }
            }
        }
    }
}
