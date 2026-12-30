using System;
using System.Collections.Generic;

namespace ReCivil {
    // A short-lived survey of the authored EGLL, WSSS and LFPG approach arrays. The same
    // record is reused by both LODs for the lifetime of a visible strip.
    internal sealed class ApproachGround {
        const double Rad=Math.PI/180;
        const int Limit=128;
        internal const int Budget=8;
        sealed class Station {
            internal float Z,Edge,Lift;
        }
        struct Probe {
            internal readonly Station Row;
            internal readonly float X;
            internal Probe(Station row,float x){Row=row;X=x;}
        }
        readonly Dictionary<int,Station> stations=new Dictionary<int,Station>();
        readonly List<Probe> probes=new List<Probe>(96);
        readonly double lat,lon,heading,datum;
        readonly float half;
        int cursor;
        bool changed;
        internal int Count=>probes.Count;
        internal bool Ready=>cursor==probes.Count;
        internal bool Changed=>Ready && changed;

        // Public BuildRunway stays independent of KSP and of the height reader.
        // Recover the same centre as the aperture shader. Never match PAPI,
        // apron or on-deck lights, even on the displaced 09 approaches.
        readonly bool grouped,innerParis;
        int Row(Batch b,int i,float half,out float x,out float z){
            x=z=0;
            // Inactive LFPG fittings use plain metal, with the same signed
            // aperture metadata and survey stations as their powered form.
            int style=b.Surface(i);
            if((style!=5 && !(innerParis && style==0)) || b.FacadeUV(i).x!=-82 || b.FacadeUV(i+2).x!=-80 ||
               b.FacadeUV(i+2).y!=b.FacadeUV(i).y+2)return 0;
            float mode=Math.Abs(b.FacadeUV(i).y+1)*.25f;
            bool sequence=grouped && mode>=10 && mode<=29;
            if(mode!=1 && !sequence)return 0;
            var c=(b.V[i]+b.V[i+2])*.5f;
            if(Math.Abs(c.z)>half+950)return 0;
            if(grouped){
                if(Math.Abs(c.z)<=half+60 || Math.Abs(c.x)>27 || c.y<.8f)return 0;
                // Match each flash to its steady bar in both levels of detail.
                if(sequence)c.z+=Math.Sign(c.z)*.8f;
            }else if(Math.Abs(c.z)<=half || Math.Abs(c.x)>24)return 0;
            x=c.x;z=c.z;
            return (int)Math.Round(c.z*10);
        }

        internal static ApproachGround Create(Runway r,Runway.Profile alt,bool reversed,Batch art){
            if(!r.Lit || (r.Code!="EGLL" && r.Code!="WSSS" && r.Code!="LFPG") || alt.Slope!=0)return null;
            var layout=AirfieldArt.LayoutFor(r.Code,r.Low,r.High,(float)r.Length,r.Width,
                                             r.LowOffset,r.HighOffset,r.Concrete);
            if(layout!=AirfieldArt.Layout.Heathrow && layout!=AirfieldArt.Layout.Changi &&
               layout!=AirfieldArt.Layout.Paris)return null;
            return new ApproachGround(r,alt,reversed,art);
        }
        ApproachGround(Runway r,Runway.Profile alt,bool reversed,Batch art){
            innerParis=r.Code=="LFPG" && r.Width<50;
            grouped=r.Code=="WSSS" || r.Code=="LFPG";
            lat=r.Lat*Rad;lon=r.Lon;heading=r.Bearing(reversed)*Rad;
            datum=alt.Height;half=(float)r.Length*.5f;
            // Both LODs share the longitudinal stations. During a detail
            // change a short four-lamp bar becomes one centred aperture.
            for(int i=0;i+3<art.V.Count;i++){
                int key=Row(art,i,half,out float x,out float z);
                if(key==0)continue;
                if(!stations.TryGetValue(key,out Station s)){
                    s=new Station{Z=z};
                    stations.Add(key,s);
                }
                s.Edge=Math.Max(s.Edge,Math.Abs(x));
                i+=3;
            }
            // Sample a complete row at its centre. Check the two wings too
            // for the lateral red rows and broader Calvert crossbars.
            foreach(var s in stations.Values){
                // Preserve the same probe locations at both detail levels.
                if(s.Edge>=10 && s.Edge<=13)s.Edge=grouped?13:11.5f;
                probes.Add(new Probe(s,0));
                if(s.Edge>3){
                    probes.Add(new Probe(s,-s.Edge));
                    probes.Add(new Probe(s,s.Edge));
                }
            }
            if(probes.Count>Limit)probes.Clear();
        }

        // Advance only while pending, on the game thread. There is one short
        // survey per strip, no terrain queries from the mesh or shader.
        internal bool Advance<T>(double radius,T context,Func<T,double,double,double> ground){
            if(Ready)return false;
            int stop=Math.Min(probes.Count,cursor+Budget);
            double sn=Math.Sin(lat),cs=Math.Cos(lat),sh=Math.Sin(heading),ch=Math.Cos(heading);
            try{
                while(cursor<stop){
                    var probe=probes[cursor++];
                    var s=probe.Row;
                    double x=probe.X;
                    // Invert the same spherical tangent frame as Strip.Rebase.
                    // Convert back to local Y with the radial curvature term.
                    double e=s.Z*sh+x*ch,n=s.Z*ch-x*sh,r=radius+datum;
                    double a=r*cs-n*sn,b=r*sn+n*cs;
                    double h=ground(context,Math.Atan2(b,Math.Sqrt(a*a+e*e))/Rad,Runway.Delta(lon+Math.Atan2(e,a)/Rad));
                    if(!(h>=-12000 && h<=20000))continue;
                    double y=Math.Sqrt((radius+h)*(radius+h)-x*x-(double)s.Z*s.Z)-r;
                    // Retain the original aperture at 0.82 m unless clearance
                    // drops below 0.36 m. Reject spikes high above the strip.
                    const double limit=.82-.36;
                    if(!(y>limit && y<=8))continue;
                    s.Lift=Math.Max(s.Lift,(float)(y-limit));
                    changed=true;
                }
            }catch(Exception){
                // A failed optional survey must not interfere with a deck.
                cursor=probes.Count;changed=false;
            }
            return Changed;
        }

        internal void Apply(Batch art){
            if(!Changed)return;
            for(int i=0;i+3<art.V.Count;i++){
                int key=Row(art,i,half,out _,out _);
                if(key==0 || !stations.TryGetValue(key,out Station s) || s.Lift<=0)continue;
                for(int j=i;j<i+4;j++){
                    var v=art.V[j];v.y+=s.Lift;art.V[j]=v;
                }
                i+=3;
            }
        }
    }
}
