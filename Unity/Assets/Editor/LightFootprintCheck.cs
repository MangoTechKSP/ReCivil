using System;
using System.Collections.Generic;
using ReCivil;
using UnityEngine;
using Grid=ReCivil.Grid;

public static class LightFootprintCheck {
    static void Check(bool valid,string description){
        if(!valid)throw new InvalidOperationException("Mirage footprint "+description);
    }
    static List<Vector2> Rect(float x,float y,float r){
        return new List<Vector2>{
            new Vector2(x-r,y-r),new Vector2(x+r,y-r),
            new Vector2(x+r,y+r),new Vector2(x-r,y+r)
        };
    }
    static Lot House(Housing h,float x,float y,float r,float hole=0){
        var outline=Rect(x,y,r);
        var paths=new List<List<Vector2>>{outline};
        if(hole>0)paths.Add(Rect(x,y,hole));
        int i=h.Add(paths,outline[0],outline[2],0,12,0,4*r*r,0,0,0);
        return h.All[i-1];
    }
    static int Read(byte[] pixels,int x,int y){
        int n=(int)Math.Sqrt(pixels.Length);
        return pixels[(y+n/2)*n+x+n/2];
    }
    static void SmallImage(Grid g,LightFootprint.Buffers storage){
        // A source beyond the old 512-pixel padding must still reach the
        // visible border, even when the image is much smaller than the fade.
        foreach(int sign in new[]{-1,1})foreach(bool north in new[]{false,true}){
            int edge=sign>0?31:-32,source=edge+sign*515;
            var h=new Housing(g.Size);
            House(h,(north?0:source)+.5f,(north?source:0)+.5f,.05f);
            var mask=new LightFootprint(64,g.Lat,g.Lon,64,storage);
            mask.Draw(g,h,null,true);
            var data=mask.Finish();
            Check(Math.Abs(Read(data,north?0:edge,north?edge:0)-128)<=1 && Read(data,0,0)==0,
                "outside seed, 1 m texel, "+(north?"north/south":"east/west")+" edge "+sign);
        }
        var inside=new Housing(g.Size);
        House(inside,.5f,.5f,.05f);
        var small=new LightFootprint(64,g.Lat,g.Lon,64,storage);
        small.Draw(g,inside,null,true);
        Check(Array.TrueForAll(small.Finish(),b=>b==255),"small image fully covered");
    }
    public static void Run(){
        Check(LightFootprint.Solid==500 && LightFootprint.Outer==530,"500 m radius, 30 m fade");
        var g=new Grid(7621,6123);
        var f=new LightFootprint(1536,g.Lat,g.Lon,1536);
        var h=new Housing(g.Size);
        House(h,0,0,12);
        var gone=House(h,-605,601,14);
        House(h,1286,300,4);
        var destroyed=new HashSet<int>{gone.Stamp};
        var empty=f.Finish();
        Check(Array.TrueForAll(empty,b=>b==0),"empty texture");
        f.Draw(g,h,destroyed,false);
        Check(Array.TrueForAll(f.Finish(),b=>b==0),"ordinary buildings hidden");
        f.Draw(g,h,destroyed,true);
        var data=f.Finish();
        var storage=new LightFootprint.Buffers();
        var populated=new LightFootprint(1536,g.Lat,g.Lon,1536,storage);
        populated.Draw(g,h,destroyed,true);
        var reused=populated.Finish();
        Check(Read(reused,0,0)==255,"first snapshot");
        var reset=new LightFootprint(1536,g.Lat,g.Lon,1640,storage);
        Check(ReferenceEquals(reused,reset.Finish()) && Array.TrueForAll(reused,b=>b==0),"clear recycled image");
        var separate=new Housing(g.Size);
        House(separate,660,0,4);
        reset.Draw(g,separate,null,true);
        Check(Read(reset.Finish(),0,0)==0 && Read(reused,618,0)==255,"no stale seeds");
        Check(ReferenceEquals(data,empty)&&ReferenceEquals(data,f.Finish()),"R8 buffer reuse");
        Check(Read(data,0,0)==255&&Read(data,510,0)==255&&Read(data,544,0)==0,"500 m solid, 530 m clear");
        Check(Read(data,519,0)>Read(data,527,0)&&Read(data,527,0)>Read(data,536,0)&&Read(data,536,0)>0,"soft falloff");
        Check(Read(data,360,360)==255&&Read(data,395,395)==0,"Euclidean corner distances");
        Check(Read(data,-605,601)==0,"destroyed lot");
        Check(Read(data,767,300)>0&&Read(data,767,300)<255&&Read(data,767,-300)==0,"exterior bleed and north");
        SmallImage(g,storage);
        var tiny=new Housing(g.Size);
        House(tiny,122.33f,-117.2f,.05f);
        var stamp=new LightFootprint(1536,g.Lat,g.Lon,1536,storage);
        stamp.Draw(g,tiny,null,true);
        var sub=stamp.Finish();
        Check(Read(sub,122,-118)==255,"subpixel lot");
        foreach(int dx in new[]{-1,1})foreach(int dy in new[]{-1,1}){
            Check(Read(sub,122+300*dx,-118+400*dy)==255 &&
                Read(sub,122+318*dx,-118+424*dy)==0,"diagonal boundary at 500 and 530 m");
            for(int r=500;r<=530;r++){
                double t=(530-r)/30d;
                int expected=(int)(255*t*t*(3-2*t)+.5);
                Check(Read(sub,122+dx*r,-118)==expected && Read(sub,122,-118+dy*r)==expected,
                    "1 m smoothstep sample at "+r+" m");
            }
        }
        var court=new Housing(g.Size);
        House(court,0,0,710,610);
        var enclosure=new LightFootprint(1536,g.Lat,g.Lon,1536,storage);
        enclosure.Draw(g,court,null,true);
        var lawn=enclosure.Finish();
        Check(Read(lawn,0,0)==0 && Read(lawn,95,0)>0 && Read(lawn,95,0)<255 &&
            Read(lawn,120,0)==255 && Read(lawn,650,0)==255,"wide open courtyard and inner-wall fringe");
        // Two disjoint horizontal roofs and a narrow vertical wall. No
        // footprint is allowed in the middle of their broad-phase box.
        var mesh=new Batch();
        mesh.Tri(new Vector3(-690,0,12),new Vector3(-610,1,12),new Vector3(-690,1,70),0);
        mesh.Tri(new Vector3(610,1,12),new Vector3(690,1,12),new Vector3(690,1,70),0);
        mesh.Tri(new Vector3(610,1,-150),new Vector3(690,1,-150),new Vector3(690,50,-150),0);
        var towers=new Housing(g.Size);
        towers.AddLandmark(new LandmarkShell("split",mesh,new Batch(),new Batch()),0);
        var shell=new LightFootprint(1536,g.Lat,g.Lon,1536,storage);
        shell.Draw(g,towers,null,false);
        data=shell.Finish();
        Check(Read(data,-672,22)==255&&Read(data,672,22)==255&&Read(data,0,22)==0,"mesh projection");
        Check(Read(data,650,-150)==255&&Read(data,650,-645)==255&&Read(data,650,-685)==0,"vertical face buffer");
        f.Draw(g,towers,null,false);
        data=f.Finish();
        Check(Read(data,650,-150)==255&&Read(data,0,0)==255&&Read(data,-157,-672)==0,"merged draws keep seeds only");
        var off=new LightFootprint(1536,g.Lat,g.Lon,1536,storage);
        off.Draw(g,towers,new HashSet<int>{towers.All[0].Stamp},false);
        Check(Array.TrueForAll(off.Finish(),b=>b==0),"destroyed landmark");
        var west=new Grid(Grid.N-1,5901);
        var east=new Grid(0,west.Y);
        var left=new Housing(west.Size);
        var right=new Housing(east.Size);
        House(left,west.Size*.5f-603,42,2);
        House(right,-east.Size*.5f+624,-99,2);
        var wrap=new LightFootprint(1536,west.Lat,180,1536,storage);
        wrap.Draw(west,left,null,true);
        wrap.Draw(east,right,null,true);
        var map=wrap.Finish();
        Check(Read(map,-603,42)==255&&Read(map,624,-99)==255&&Read(map,0,0)==0,"date line");
        // A small neighbouring parcel straddles the date line at high latitude.
        // Moving the view east and west must not mirror the projection.
        var polar=new Grid(0,880);
        var edge=new Housing(polar.Size);
        House(edge,-polar.Size*.5f+5,0,1);
        foreach(double meridian in new[]{180d,-180d}){
            var cap=new LightFootprint(1536,polar.Lat,meridian,1536,storage);
            cap.Draw(polar,edge,null,true);
            var shade=cap.Finish();
            Check(Read(shade,-491,0)==255 && Read(shade,501,0)==255 && Read(shade,540,0)==0,"polar seam");
            Check(Read(shade,521,0)>90 && Read(shade,521,0)<170,"polar fade");
        }
        // A long-lens mask may cover many tiles. Even a single tiny building
        // seeds a pixel several kilometres away from the mask origin.
        var distant=new Grid(g.X+5,g.Y);
        var hut=new Housing(distant.Size);
        House(hut,0,0,.05f);
        var landscape=new LightFootprint(1024,g.Lat,g.Lon,22528);
        landscape.Draw(distant,hut,null,true);
        var region=landscape.Finish();
        int projected=512+(int)Math.Floor(Grid.R*g.Cos*Math.Sin((distant.Lon-g.Lon)*Grid.Rad)/22);
        Check(region[512*1024+projected]==255 && region[512*1024+projected+22]==255 &&
            region[512*1024+projected+23]>0 && region[512*1024+projected+23]<255 &&
            region[512*1024+projected+25]==0 && region[512*1024+512]==0,"distant subpixel coverage");
        var opposite=new LightFootprint(512,-g.Lat,g.Lon+180,512);
        opposite.Draw(g,h,null,true);
        Check(Array.TrueForAll(opposite.Finish(),b=>b==0),"antipodal rejection");
    }
}
