using System;
using System.Collections.Generic;
using UnityEngine;
using static ReCivil.WildlifeArt;

namespace ReCivil {
    internal sealed partial class Wildlife {
        // Population windows are illustrative. A matching coordinate never
        // bypasses the cover, terrain, transport and tree checks.
        static bool GrazingCountry(double lat,double lon)=>
            (lat>=51.76 && lat<=53.31 && lon>=-5.29 && lon<=-3.15) || // Wales
            (lat>=53.94 && lat<=55.92 && lon>=-3.72 && lon<=-1.92) || // Pennines and Borders
            (lat>=52.08 && lat<=53.2 && lon>=-10.1 && lon<=-8.6) || // West of Ireland
            (lat>=-44.87 && lat<=-43.15 && lon>=170.12 && lon<=172.48) || // Canterbury
            (lat>=-46.46 && lat<=-44.96 && lon>=167.64 && lon<=170.64); // Southland and Otago

        static bool Savanna(double lat,double lon)=>
            (lat>=-2.45 && lat<=-1.31 && lon>=34.4 && lon<=35.38) || // Mara and Serengeti
            (lat>=-19.14 && lat<=-17.82 && lon>=23.77 && lon<=25.45) || // Chobe
            (lat>=-25.4 && lat<=-22.56 && lon>=31.28 && lon<=31.96) || // Kruger
            (lat>=-16.03 && lat<=-15.42 && lon>=29.08 && lon<=30.17); // Lower Zambezi

        static bool RiverCountry(double lat,double lon)=>
            (lat>=-.35 && lat<=-.05 && lon>=29.7 && lon<=30.1) || // Kazinga
            (lat>=-18.12 && lat<=-17.65 && lon>=25.3 && lon<=25.95) ||
            (lat>=-25.3 && lat<=-24.7 && lon>=31.35 && lon<=32.05) ||
            (lat>=-16.1 && lat<=-15.3 && lon>=28.9 && lon<=30.3);

        // The general meadow mask also covers lawns. Restrict flocks to
        // extensive mapped grass outside settlement and climate-only tiles.
        static bool Pasture(Area area,Vector2 p){
            var g=area.G;
            if(g.Climate!=0 || g.H(p)>1250)return false;
            const int n=District.Pixels;
            float scale=n/g.Size;
            int cx=(int)((p.x+g.Size*.5f)*scale),cz=(int)((p.y+g.Size*.5f)*scale);
            int step=Mathf.CeilToInt(10*scale),grass=0;
            if(cx<step*6 || cx>=n-step*6 || cz<step*6 || cz>=n-step*6)return false;
            for(int z=-6;z<=6;z++)for(int x=-6;x<=6;x++){
                int f=area.Flags[(cz+step*z)*n+cx+step*x];
                if((f&District.Urban)!=0)return false;
                if((f&District.Meadow)!=0 && (f&(District.Block|District.Verge|District.Forest|District.Water))==0)grass++;
            }
            return grass>=121;
        }

        // Each species owns its own block of the tile's 32 IDs and its own
        // random stream. The first twelve slots and the hare are unchanged.
        void Residents(Area area,List<Animal> herd,long baseId){
            var g=area.G;
            if(g.Distant || area.Flags==null)return;
            int tile=(int)(baseId/32);
            if(GrazingCountry(g.Lat,g.Lon) && g.Climate==0)
                FieldGroup(area,herd,baseId+21,Sheep,new System.Random(tile^0x35d0ac1));
            if(Savanna(g.Lat,g.Lon)){
                FieldGroup(area,herd,baseId+12,Elephant,new System.Random(tile^0x229e41b));
                FieldGroup(area,herd,baseId+16,Lion,new System.Random(tile^0x501a3e7));
            }
            if(RiverCountry(g.Lat,g.Lon)){
                var random=new System.Random(tile^0x6e2c4b1);
                if(random.Next(3)!=0 && FindBank(area,random,out var p,out var axis,out float length))
                    Resident(herd,area,baseId+20,Hippo,520,p,axis*length,1.22f,1,.5f,random);
            }
        }

        void FieldGroup(Area area,List<Animal> herd,long first,int kind,System.Random random){
            bool sheep=kind==Sheep,elephant=kind==Elephant;
            if(random.Next(sheep?3:elephant?5:8)!=0)return;
            int count=sheep?random.Next(3,8):random.Next(2,5);
            bool male=kind==Lion && random.Next(3)!=0;
            float spacing=sheep?3.6f:elephant?7.8f:5.1f;
            float margin=sheep?2.1f:elephant?4.8f:3.1f;
            float wander=sheep?.55f:elephant?1.07f:.86f;
            float max=area.G.SparseHabitat?33:elephant?72:sheep?39:54;
            for(int trial=0;trial<48;trial++){
                float span=area.G.Size-94;
                var p=new Vector2((float)random.NextDouble()-.5f,(float)random.NextDouble()-.5f)*span;
                if(!Open(area,p,margin,false) || (sheep && !Pasture(area,p)))continue;
                float yaw=(float)random.NextDouble()*2*Mathf.PI;
                var axis=new Vector2(Mathf.Sin(yaw),Mathf.Cos(yaw));
                var side=new Vector2(-axis.y,axis.x);
                // Adjacent three-metre samples protect the entire path,
                // including lateral motion, shoulder width and turns.
                float length=-3;
                for(int d=0;d<=max;d+=3){
                    bool valid=true;
                    for(int j=0;j<count;j++){
                        var point=p+axis*d+side*(spacing*(j-(count-1)*.5f));
                        if(!Open(area,point,margin,false) ||
                           (d>0 && Mathf.Abs(area.G.H(point)-area.G.H(point-axis*3))>.5f)){
                            valid=false;break;
                        }
                    }
                    if(!valid)break;
                    length=d;
                }
                if(length<(sheep?12:elephant?24:18))continue;
                float cycle=(float)random.NextDouble()*6.28f;
                int sense=random.Next(2)*2-1;
                for(int j=0;j<count;j++){
                    int type=kind==Lion && (!male || j>0)?Lioness:kind;
                    var origin=p+side*(spacing*(j-(count-1)*.5f));
                    Resident(herd,area,first+j,type,500+kind,origin,axis*length,wander,sense,cycle,random);
                }
                return;
            }
        }

        void Resident(List<Animal> herd,Area area,long key,int kind,int group,Vector2 p,
                      Vector2 route,float wander,int sense,float cycle,System.Random random){
            // Consume the same samples for a lost member so the rest of the
            // group keeps its size, position and gait across tile reloads.
            float sample=(float)random.NextDouble();
            float phase=(float)random.NextDouble()*6.28f;
            float progress=route.magnitude*(.33f+.34f*(float)random.NextDouble());
            if(fallen.TryGetValue(key,out var previous)){
                // A rebuilt district can move the safe route. Check the actual
                // resting place and keep its ID reserved even when hidden.
                var at=new Vector2(previous.Feet.x,previous.Feet.z);
                // Open adds at least 1.6 m for the mask and tree checks.
                if(!Open(area,at,previous.Kind==Elephant?2.4f:.4f,false))return;
                previous.Feet=Batch.P(at,area.G.H(at));
                herd.Add(previous);
                return;
            }
            var a=new Animal{
                Key=key,Kind=kind,Group=group,Excluded=true,Centre=p,Route=route,
                Size=kind==Elephant?.79f+.21f*sample:.94f+.10f*sample,
                Speed=(kind==Elephant?1.12f:kind==Hippo?.81f:kind==Sheep?.61f:.99f)*(.92f+.16f*sample),
                Radius=wander,Phase=phase,Offset=cycle,Escape=sense,
                Progress=progress,Rest=1
            };
            a.Step(area.G,0,0);
            herd.Add(a);
        }

        // Keep the same stable phase over the shared corridor. Each member
        // gets a different lane and a slight offset in walking and rest times.
        static void WalkResident(Animal a,Grid grid,float dt){
            a.Alert=Mathf.Max(0,a.Alert-dt);
            a.Brace=Mathf.Max(0,a.Brace-dt);
            float alarm=Mathf.Clamp01(a.Alert);
            bool elephant=a.Kind==Elephant,hippo=a.Kind==Hippo,sheep=a.Kind==Sheep;
            float length=a.Route.magnitude;
            var along=a.Route/length;
            var across=new Vector2(-along.y,along.x);
            bool edge=(a.Escape<0 && a.Progress<=.01f) || (a.Escape>0 && a.Progress>=length-.01f);
            if(edge && alarm<=0)a.Escape=-a.Escape;
            float phase=a.Phase+a.Progress*(hippo?.27f:.14f);
            var tangent=along+across*(a.Radius*(hippo?.27f:.14f)*Mathf.Cos(phase));
            float bearing=Mathf.Atan2(tangent.x,tangent.y)+(a.Escape<0?Mathf.PI:0);
            float heading=a.Forward==Vector3.zero?bearing:Mathf.Atan2(a.Forward.x,a.Forward.z);
            float turn=Mathf.DeltaAngle(heading*Mathf.Rad2Deg,bearing*Mathf.Rad2Deg);
            float limit=dt*(elephant?67:hippo?87:sheep?176:210);
            if(a.Brace<=0)heading+=Mathf.Clamp(turn,-limit,limit)*Mathf.Deg2Rad;
            float cycle=a.Clock*(elephant?.18f:hippo?.14f:sheep?.27f:.21f)+a.Offset+a.Phase*.14f;
            bool feed=alarm==0 && Mathf.Sin(cycle)>(elephant?.39f:sheep?.03f:-.16f);
            bool hold=a.Brace>0 || Mathf.Abs(turn)>34 || (edge && alarm>0);
            float burst=elephant?3.65f:hippo?3.1f:sheep?3.25f:6.6f;
            float speed=feed || hold?0:Mathf.Lerp(a.Speed,burst,alarm);
            a.Drive=hold?0:Mathf.MoveTowards(a.Drive,speed,dt*(elephant?1.65f:hippo?2.6f:5.4f));
            float last=a.Progress;
            a.Progress=Mathf.Clamp(last+a.Escape*a.Drive*dt,0,length);
            float old=a.Radius*Mathf.Sin(phase);
            float side=a.Radius*Mathf.Sin(a.Phase+a.Progress*(hippo?.27f:.14f));
            float run=a.Progress-last,drift=side-old;
            float stride=elephant?2.1f:hippo?1.24f:sheep?.96f:
                a.Kind==Lioness?Mathf.Lerp(1.23f,1.95f,alarm):Mathf.Lerp(1.4f,2.22f,alarm);
            a.Stride+=Mathf.Sqrt(run*run+drift*drift)*(Mathf.PI*2/(stride*a.Size));
            a.Rest=Mathf.MoveTowards(a.Rest,1-Mathf.Clamp01(a.Drive/a.Speed),dt*3.5f);
            var p=a.Centre+along*a.Progress+across*side;
            var facing=new Vector2(Mathf.Sin(heading),Mathf.Cos(heading));
            a.Feet=Batch.P(p,grid.H(p));
            a.Forward=Batch.P(facing,grid.H(p+facing*.5f)-grid.H(p-facing*.5f)).normalized;
        }

        static void Body(Animal a,out Vector3 centre,out Vector3 half){
            float size=a.Size,up=.72f,forward=0;
            switch(a.Kind){
                case Elephant:up=1.72f;half=new Vector3(.79f,1.3f,1.93f);break;
                case Lion:case Lioness:
                    if(a.Kind==Lioness)size*=.88f;
                    forward=.12f;half=new Vector3(.27f,.33f,.97f);break;
                case Hippo:up=.87f;forward=.06f;half=new Vector3(.56f,.61f,1.37f);break;
                case Sheep:up=.55f;half=new Vector3(.21f,.25f,.49f);break;
                case Hare:up=HareLift(a);half=new Vector3(.104f,.135f,.272f);break;
                case Bison:half=new Vector3(.4f,.56f,.9f);break;
                case Moose:half=new Vector3(.33f,.69f,.91f);break;
                default:half=new Vector3(.33f,.48f,.79f);break;
            }
            half*=size;
            centre=a.Feet+(Vector3.up*up+a.Forward*forward)*size;
        }
    }
}
