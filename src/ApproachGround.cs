using System;
using System.Collections.Generic;

namespace ReCivil {
    // A short-lived survey of the authored EGLL, WSSS, LFPG, KSEA, EDDF, RKSI, EHAM, ZSPD, ZBAA, YSSY and CYYZ approach arrays. The same
    // record is reused by both LODs for the lifetime of a visible strip.
    internal sealed class ApproachGround {
        const double Rad=Math.PI/180;
        const int Limit=128;
        internal const int Budget=8;
        sealed class Station {
            internal float Z,Edge,Lift;
            internal bool Flush;
        }
        struct Probe {
            internal readonly Station Row;
            internal readonly float X;
            internal Probe(Station row,float x){Row=row;X=x;}
        }
        readonly Dictionary<int,Station> stations=new Dictionary<int,Station>();
        readonly List<Probe> probes=new List<Probe>(96);
        readonly double lat,lon,heading,datum,pitchCos=1,pitchSin;
        readonly float half;
        readonly float lowInset,highInset;
        readonly float lowStep=30,highStep=30;
        readonly float metricMargin=20;
        int cursor;
        bool changed;
        internal int Count=>probes.Count;
        internal bool Ready=>cursor==probes.Count;
        internal bool Changed=>Ready && changed;

        // Public BuildRunway stays independent of KSP and of the height reader.
        // Recover the same centre as the aperture shader. Never match PAPI,
        // apron or on-deck lights, even on the displaced 09 approaches.
        readonly bool grouped,innerParis,feetRows,metricRacks,precisionTips,toronto;
        int Row(Batch b,int i,float half,out float x,out float z){
            x=z=0;
            // Inactive LFPG fittings use plain metal, with the same signed
            // aperture metadata and survey stations as their powered form.
            int style=b.Surface(i);
            if((style!=5 && !(innerParis && style==0)) || b.FacadeUV(i).x!=-82 || b.FacadeUV(i+2).x!=-80 ||
               b.FacadeUV(i+2).y!=b.FacadeUV(i).y+2)return 0;
            float mode=Math.Abs(b.FacadeUV(i).y+1)*.25f;
            bool sequence=grouped && mode>=10 && mode<=29;
            if(mode!=1 && !sequence && !(feetRows && mode>=10 && mode<=34))return 0;
            var c=(b.V[i]+b.V[i+2])*.5f;
            if(Math.Abs(c.z)>half+950)return 0;
            if(feetRows){
                // The FAA flash is 2.5 ft farther out than its steady bar.
                // MALSR flashers occupy their own stations. A coarse heightfield
                // can rise through the flush inset fittings outside the threshold.
                if(Math.Abs(c.z)<=half+(toronto?.3f:20) || Math.Abs(c.x)>16 || c.y<.13f)return 0;
                if(mode>=10 && mode<=24)c.z-=Math.Sign(c.z)*.762f;
            }else if(grouped){
                // Paved tails can run into rising
                // terrain. Survey their inset lamps as well as the outer bars.
                if(Math.Abs(c.z)<=half+(metricRacks?metricMargin:60) || Math.Abs(c.x)>(metricRacks?32:27) ||
                   c.y<(metricRacks?.13f:.8f))return 0;
                // Match each flash to its steady bar in both levels of detail.
                if(sequence)c.z+=Math.Sign(c.z)*.8f;
            }else if(Math.Abs(c.z)<=half || Math.Abs(c.x)>24)return 0;
            x=c.x;z=c.z;
            return (int)Math.Round(c.z*10);
        }

        internal static ApproachGround Create(Runway r,Runway.Profile alt,bool reversed,Batch art){
            if(!r.Lit || (r.Code!="EGLL" && r.Code!="WSSS" && r.Code!="LFPG" && r.Code!="KSEA" && r.Code!="EDDF" && r.Code!="RKSI" && r.Code!="EHAM" && r.Code!="ZSPD" && r.Code!="ZBAA" && r.Code!="YSSY" && r.Code!="CYYZ") ||
               (alt.Slope!=0 && r.Code!="KSEA"))return null;
            var layout=AirfieldArt.LayoutFor(r.Code,r.Low,r.High,(float)r.Length,r.Width,
                                             r.LowOffset,r.HighOffset,r.Concrete);
            if(layout!=AirfieldArt.Layout.Heathrow && layout!=AirfieldArt.Layout.Changi &&
               layout!=AirfieldArt.Layout.Paris && layout!=AirfieldArt.Layout.Seattle &&
               layout!=AirfieldArt.Layout.Toronto &&
               (layout!=AirfieldArt.Layout.Sydney || r.Low=="07" || r.Low=="25") &&
               layout!=AirfieldArt.Layout.Capital && layout!=AirfieldArt.Layout.Pudong &&
               layout!=AirfieldArt.Layout.Incheon && layout!=AirfieldArt.Layout.Schiphol &&
               (layout!=AirfieldArt.Layout.Frankfurt || r.Low=="18" || r.Low=="36"))return null;
            return new ApproachGround(r,alt,reversed,art);
        }
        ApproachGround(Runway r,Runway.Profile alt,bool reversed,Batch art){
            precisionTips=r.Code=="ZSPD" || r.Code=="ZBAA" || r.Code=="YSSY";
            metricRacks=r.Code=="EDDF" || r.Code=="RKSI" || r.Code=="EHAM" || precisionTips;
            if(r.Code=="YSSY"){
                metricMargin=3;
                lowStep=AirfieldArt.SydneyPitch(reversed?r.High:r.Low);
                highStep=AirfieldArt.SydneyPitch(reversed?r.Low:r.High);
            }
            toronto=r.Code=="CYYZ";
            if(r.Code=="EHAM" || r.Code=="YSSY" || toronto){
                // The first off-deck 06 bar is 14.17 m beyond the wheel deck.
                if(r.Low=="06" || r.High=="06")metricMargin=12;
                lowInset=reversed?r.HighOffset:r.LowOffset;
                highInset=reversed?r.LowOffset:r.HighOffset;
            }
            feetRows=r.Code=="KSEA" || toronto;
            if(feetRows && alt.Slope!=0){
                double slope=alt.Slope*(reversed?-1:1);
                pitchCos=1/Math.Sqrt(1+slope*slope);pitchSin=slope*pitchCos;
            }
            innerParis=r.Code=="LFPG" && r.Width<50;
            grouped=r.Code=="WSSS" || r.Code=="LFPG" || metricRacks;
            lat=r.Lat*Rad;lon=r.Lon;heading=r.Bearing(reversed)*Rad;
            datum=alt.Height;half=(float)r.Length*.5f;
            // Both LODs share the longitudinal stations. During a detail
            // change a short four-lamp bar becomes one centred aperture.
            for(int i=0;i+3<art.V.Count;i++){
                int key=Row(art,i,half,out float x,out float z);
                if(key==0)continue;
                if(!stations.TryGetValue(key,out Station s)){
                    s=new Station{Z=z,Flush=(feetRows || metricRacks) && art.V[i].y<.2f};
                    stations.Add(key,s);
                }
                s.Edge=Math.Max(s.Edge,Math.Abs(x));
                i+=3;
            }
            // Sample a complete row at its centre. Check the two wings too
            // for the lateral red rows and broader Calvert crossbars.
            foreach(var s in stations.Values){
                // Preserve the same probe locations at both detail levels.
                if(!feetRows && s.Edge>=10 && s.Edge<=13)s.Edge=grouped?13:11.5f;
                probes.Add(new Probe(s,0));
                // The Incheon stopway side lights share two rows with
                // the inner approach. Include both intermediate widths so
                // a crest between the centre and 31 m edge is not missed.
                if(s.Edge>30){
                    probes.Add(new Probe(s,-13));probes.Add(new Probe(s,13));
                    probes.Add(new Probe(s,-18.75f));probes.Add(new Probe(s,18.75f));
                }
                // Include the two flush wing lamps on the CAT I pads even
                // when the low-detail mesh draws only the central aperture.
                if(precisionTips && s.Flush && s.Edge<3)s.Edge=1.4f;
                // Cover the tips of Toronto's 13.5 ft AL bars and reduced
                // detail SSALR centre rows with the same two wing probes.
                if(toronto && s.Edge<3)s.Edge=2.1f;
                if(s.Edge>3 || toronto || (precisionTips && s.Flush)){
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
                    double z=s.Z*pitchCos,centre=radius+datum,r=centre+s.Z*pitchSin;
                    double e=z*sh+x*ch,n=z*ch-x*sh;
                    double a=r*cs-n*sn,b=r*sn+n*cs;
                    double h=ground(context,Math.Atan2(b,Math.Sqrt(a*a+e*e))/Rad,Runway.Delta(lon+Math.Atan2(e,a)/Rad));
                    if(!(h>=-12000 && h<=20000))continue;
                    // Intersect the tilted local vertical with the sample sphere.
                    double along=s.Z+centre*pitchSin;
                    double y=Math.Sqrt((radius+h)*(radius+h)-x*x-along*along)-centre*pitchCos;
                    // Maintain 0.12 m for flush fittings. Elevated light clearance
                    // is at least 0.36 m. Reject spikes high above the strip.
                    double limit=s.Flush?.145-.12:(feetRows?.78:.82)-.36;
                    // The short raised precision racks use one central probe.
                    // Allow for lateral terrain relief at their 1.4 m tips.
                    if(precisionTips && !s.Flush && s.Edge<=3)limit-=.36;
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
                if((feetRows || metricRacks) && art.Surface(i)==0){
                    // The approach supports share the bar's lift. Their lower
                    // ends stay buried. Keep deck markings and PAPI separate.
                    var p=art.V[i];
                    if(p.y>.50f && p.y<.74f && Math.Abs(p.z)>half+(metricRacks?metricMargin:toronto?.3f:60) &&
                       (art.Tint(i)==0x95755c || art.Tint(i)==0x736e68)){
                        double step=metricRacks?(p.z<0?lowStep:highStep):30.48;
                        // Displaced systems measure stations from each
                        // landing threshold, including displaced ends.
                        double origin=half-(p.z<0?lowInset:highInset);
                        double station=origin+Math.Round((Math.Abs(p.z)-origin)/step)*step;
                        int rack=(int)Math.Round(Math.Sign(p.z)*station*10);
                        if(stations.TryGetValue(rack,out Station support)){
                            p.y+=support.Lift;art.V[i]=p;
                        }
                    }
                    continue;
                }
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
