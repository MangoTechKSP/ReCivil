using System;
using System.Collections.Generic;
using UnityEngine;
using static ReCivil.WildlifeArt;

namespace ReCivil {
    internal sealed partial class Wildlife {
        // A passage owns the temporary members of a tile. Their identities follow
        // the route across cells. A fallen member stays in its original cell.
        const int PassageSlots=16;
        readonly Dictionary<Area,Passage> passages=new Dictionary<Area,Passage>();

        sealed class Passage {
            internal readonly Animal[] Previous=new Animal[PassageSlots];
            internal readonly Candidate[] Nearest=new Candidate[PassageSlots];
            internal double Time=double.NegativeInfinity;
            internal float Radius;
            internal Vector2 Focus;
            internal int Count;

            internal void Offer(Candidate c){
                int i=Count;
                if(i==PassageSlots && c.Range>=Nearest[i-1].Range)return;
                while(i>0 && Nearest[i-1].Range>c.Range){
                    if(i<PassageSlots)Nearest[i]=Nearest[i-1];
                    i--;
                }
                Nearest[i]=c;
                if(Count<PassageSlots)Count++;
            }
        }

        struct Candidate {
            internal long Key;
            internal int Kind,Group;
            internal Vector2 Point,Axis,Velocity;
            internal float Range,Scale;
        }

        static long Tile(Grid g)=>(long)g.Y*Grid.N+g.X;

        void RestoreTravellers(Grid g,List<Animal> herd){
            long tile=Tile(g);
            foreach(var pair in fallen)
                if(pair.Key<0 && pair.Value.RestingTile==tile)herd.Add(pair.Value);
        }

        // Border cells use one owner in continuous tile coordinates. Only a
        // loaded neighbour can certify the portion of the footprint it owns.
        List<Area> passageAreas;
        bool PassageClear(Area owner,Vector2 p,double tx,double ty){
            const float margin=3.6f;
            var grid=owner.G;
            float half=grid.Size*.5f;
            float edge=margin+1.65f+grid.Size/District.Pixels;
            if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.y))<half-edge)
                return Open(owner,p,margin,false);
            if(passageAreas==null)return false;
            float ground=grid.H(p);
            double pad=edge/grid.Size;
            int x0=(int)Math.Floor(tx-pad),x1=(int)Math.Floor(tx+pad);
            int y0=(int)Math.Floor(ty-pad),y1=(int)Math.Floor(ty+pad);
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                Area tile=null;
                if(grid.X==x && grid.Y==y)tile=owner;
                else foreach(var other in passageAreas){
                    if(other.G.X==x && other.G.Y==y && !other.G.Distant){
                        tile=other;break;
                    }
                }
                if(tile==null || tile.Flags==null)return false;
                var g=tile.G;
                var q=new Vector2((float)((tx-x-.5)*g.Size),(float)((y+.5-ty)*g.Size));
                if(!Clearing(g,tile.Flags,q,margin,false,true,ground) || !ClearOfTrees(tile,q,margin))return false;
            }
            return true;
        }

        void Collect(Area area,Passage pass,MigrationRoute route,double lat,double lon,double time){
            var grid=area.G;
            double front=route.Front(time,out int direction);
            if(!route.Near(lat,lon,front,out int row,out int lane))return;
            // Sample velocity once for the whole band. Resynchronise with UT
            // at least once a second, including on reversal and time warp.
            float travel=(float)(route.Front(time+.5,out _)-route.Front(time-.5,out _));
            int kind=route.Species==MigrationRoute.Herd.Zebra?Zebra:
                     route.Species==MigrationRoute.Herd.Caribou?Caribou:Pronghorn;
            float size=kind==Zebra?1.31f:kind==Caribou?1.18f:.88f;
            float limit=pass.Radius+48;
            for(int r=Math.Max(-route.Rows,row-2);r<=Math.Min(route.Rows,row+2);r++)
                for(int l=Math.Max(-route.Lanes,lane-3);l<=Math.Min(route.Lanes,lane+3);l++){
                    var group=route.At(front,r,l);
                    var centre=grid.Local(group.Lat,group.Lon);
                    if((centre-pass.Focus).sqrMagnitude>(limit+40)*(limit+40))continue;
                    double gx=Grid.TileX(group.Lon),gy=Grid.TileY(group.Lat);
                    double metres=group.Scale*360/Grid.N;
                    var slope=new Vector2((float)group.East,(float)group.North);
                    var axis=slope.normalized;
                    var across=new Vector2(-axis.y,axis.x);
                    for(int i=0;i<group.Count;i++){
                        long key=MigrationRoute.MemberKey(group.Key,i);
                        if(fallen.ContainsKey(key))continue;
                        // Stagger both flanks. Do not swap the flanks when turning south.
                        var offset=axis*(5.6f*(i-3))+across*((i%2==0?1:-1)*(3+(group.Key+i*3)%7));
                        double tx=gx+offset.x/metres,ty=gy-offset.y/metres;
                        if((int)tx!=grid.X || (int)ty!=grid.Y)continue;
                        var p=new Vector2((float)((tx-grid.X-.5)*grid.Size),(float)((grid.Y+.5-ty)*grid.Size));
                        float d=(p-pass.Focus).sqrMagnitude;
                        if(d>limit*limit || (pass.Count==PassageSlots && d>=pass.Nearest[PassageSlots-1].Range))continue;
                        if(!PassageClear(area,p,tx,ty))continue;
                        pass.Offer(new Candidate{Key=key,Kind=kind,Group=group.Key,Point=p,Range=d,Scale=size,
                            Axis=direction<0?-axis:axis,Velocity=slope*travel});
                    }
                }
        }

        void RefreshPassage(Area area,List<Animal> herd,Vector3 local,float radius,double time){
            var grid=area.G;
            var focus=new Vector2(local.x,local.z);
            if(!passages.TryGetValue(area,out var pass)){
                bool regional=MigrationRoute.Covers(grid.Lat,grid.Lon,grid.Size);
                passages.Add(area,pass=regional?new Passage():null);
            }
            // Use one epoch on both sides even if a tile loaded mid-second.
            time=Math.Floor(time);
            if(pass==null || (time==pass.Time && radius==pass.Radius &&
                (focus-pass.Focus).sqrMagnitude<32*32))return;
            pass.Time=time;pass.Focus=focus;pass.Radius=radius;pass.Count=0;
            double lat=Grid.Latitude(grid.Y+.5-focus.y/grid.Size);
            double lon=grid.Lon+focus.x*360.0/(Grid.N*grid.Size);
            foreach(var route in MigrationRoute.All)Collect(area,pass,route,lat,lon,time);
            int previous=0;
            for(int k=herd.Count-1;k>=0;k--){
                var a=herd[k];
                if(a.Key>=0 || a.Dead)continue;
                pass.Previous[previous++]=a;
                herd.RemoveAt(k);
            }
            for(int i=0;i<pass.Count;i++){
                var c=pass.Nearest[i];
                Animal a=null;
                for(int j=0;j<previous;j++){
                    if(pass.Previous[j].Key!=c.Key)continue;
                    a=pass.Previous[j];break;
                }
                if(a==null){
                    float phase=(float)((-c.Key*43)%113)/113;
                    a=new Animal{Key=c.Key,Group=c.Group,Kind=c.Kind,Size=c.Scale*(.87f+phase*.18f),
                        Phase=phase*6.28f,Clock=phase*12,Stride=phase*5,Excluded=true};
                }
                a.Centre=c.Point;a.Route=c.Axis;a.Velocity=c.Velocity;a.Epoch=time;
                herd.Add(a);
            }
            Array.Clear(pass.Previous,0,previous);
        }
    }
}
