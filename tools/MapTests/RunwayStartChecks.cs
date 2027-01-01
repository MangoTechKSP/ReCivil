// AirfieldsChecks.ps1 inserts the live registration, fit and flight preview methods.
#if AIRFIELDS_OFFLINE
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace ReCivil.MapTests {
    public sealed class RunwayStartChecks {
        sealed class PSystemSetup {}
        enum EditorFacility { SPH }
        sealed class CelestialBody {
            public double Radius=6371010;
            public Func<double,double,double> Read;
            public int Calls;
            public double TerrainAltitude(double lat,double lon,bool ocean){Calls++;return Read(lat,lon);}
        }
        static class AirfieldArt {
            public enum Layout { Generic,Sydney,Seattle,HongKong }
            public static double SeattleRise(string id)=>-4;
            public static float HongKongPad(string id,float shift)=>596-shift;
            // AirfieldTests checks the supplied layout dimensions separately.
            public static Layout LayoutFor(string code,string a,string b,float len,float width,float lo,float hi,bool concrete)
                =>code=="YSSY"?Layout.Sydney:code=="VHHH"?Layout.HongKong:code=="KSEA"?Layout.Seattle:Layout.Generic;
        }
        sealed class Airfields {
            /* EXTENSIONS */
            /* DATUM */
            /* DEPARTUREDATUM */
            internal readonly List<(Runway Row,Runway.Profile Alt)> live=new List<(Runway,Runway.Profile)>();
            internal bool Block;
            internal bool Closed(Runway row,bool apron)=>Block;
        }
        readonly Airfields fields=new Airfields();
        readonly CelestialBody earth=new CelestialBody();
        static bool DeckEnabled,TaxiEnabled;
        bool airVisible=true,airDeck=true;
        static double? accepted;
        double hover;
        static void Create(PSystemSetup setup,CelestialBody body,string key,double lat,double lon,double height,
            double heading,EditorFacility facility,string label,string choice){accepted=height;}
        void OpenDeparture(double lat,double lon,double bearing,double height,bool descend){hover=Math.Ceiling(height);}
        /* REGISTER */
        /* DEPARTURE */
        public static void Run(string file){
            var rows=Runway.Read(file);
            var crossing=rows.Find(q=>q.Code=="YSSY" && q.Low=="07" && q.High=="25");
            var main=rows.Find(q=>q.Code=="YSSY" && q.Low=="16R");
            var other=rows.Find(q=>q.Code=="CYYZ" && q.Low=="05");
            var preview=new RunwayStartChecks();
            var body=preview.earth;
            void Check(bool ok,string msg){if(!ok)throw new Exception("Runway start "+msg);}
            void Try(Runway r,bool reverse,bool physical,double edge,bool allowed,int maxCalls){
                r.Spawn(reverse,out double lat,out double lon);
                double east=lon+4/(111195*Math.Cos(lat*Math.PI/180));
                // Valid centre over lower ground. A narrow rise 4 m east can pierce the deck.
                body.Read=(y,x)=>Math.Abs(y-lat)<1e-9 && Math.Abs(x-east)<1e-9?edge:6.4;
                DeckEnabled=physical;TaxiEnabled=false;accepted=null;body.Calls=0;
                Register(null,body,r,"",reverse,"",0);
                Check(accepted.HasValue==allowed && body.Calls<=maxCalls,r.Code+" "+r.Bearing(reverse)+" guard");
                double expected=physical?r.DeckAltitude(body.Radius,6.64,lat,lon):6.4;
                if(allowed)Check(Math.Abs(accepted.Value-expected)<1e-6,"changed support");
            }
            foreach(bool reverse in new[]{true,false}){
                Try(crossing,reverse,true,6.4,true,62);
                Try(crossing,reverse,true,9,false,62);
                Try(crossing,reverse,true,double.NaN,false,62);
                Try(crossing,reverse,true,-12001,false,62);
                Try(crossing,reverse,true,-10,true,62);
                Try(crossing,reverse,false,9,true,1);
                Try(main,reverse,true,9,true,54);
                Try(other,reverse,true,9,true,54);
            }
            // A high 11/12 sample invalidates the 07 editor start. Its independent
            // flight preview still requests at least 18 m above the projected deck.
            crossing.At(11/12.0,out double crest,out _);
            body.Read=(y,x)=>Math.Abs(y-crest)<1e-9?92.57:6.9;
            DeckEnabled=true;accepted=null;
            Register(null,body,crossing,"",false,"",0);
            Check(!accepted.HasValue,"elevated editor start");
            preview.fields.Block=true;
            preview.Departure(crossing,false);
            Check(preview.hover==0,"failed strip offered a start");
            preview.fields.Block=false;
            preview.Departure(crossing,false);
            Check(preview.hover==105,"07 preview over high deck");
            preview.airDeck=false;body.Calls=0;preview.Departure(crossing,false);
            Check(preview.hover==18 && body.Calls==0,"terrain preview");
            Console.WriteLine("PASS Sydney wheel area, rejected starts, unaffected controls and flight hover");
            body.Read=(y,x)=>6.4;
            int ends=0;
            foreach(var r in rows)foreach(bool reverse in new[]{false,true}){
                accepted=null;body.Calls=0;
                Register(null,body,r,"",reverse,"",0);
                r.Spawn(reverse,out double lat,out double lon);
                Check(body.Calls<=62 && accepted.HasValue &&
                    Math.Abs(accepted.Value-r.DeckAltitude(body.Radius,6.64,lat,lon))<1e-6,
                    r.Code+" "+r.Low+" flat wheel support");
                ends++;
            }
            Console.WriteLine("PASS flat wheel support for "+ends+" registered ends");
            // Recover the radius independently from the local right triangle.
            // Exercise both grade signs and an oblique axis crossing longitude 180.
            var polar=new Runway{Lat=83,Lon=179.999,Heading=56};
            foreach(double slope in new[]{-.02,.02}){
                var plane=new Runway.Profile(140,slope);
                polar.DeckPoint(body.Radius,plane,35,1800,out double lat,out double lon);
                double y=body.Radius+plane.Height+1800*slope/Math.Sqrt(1+slope*slope);
                double expect=Math.Sqrt(y*y+35*35+1800*1800/(1+slope*slope))-body.Radius;
                Check(lon<0 && lon>=-180 && Math.Abs(polar.DeckAltitude(body.Radius,plane,lat,lon)-expect)<1e-6,
                    "tilted deck projection across date line");
                polar.ClearTerrain(body.Radius,ref plane,lat,lon,expect+1);
                Check(plane.Slope==slope && Math.Abs(polar.DeckAltitude(body.Radius,plane,lat,lon)-expect-1.24)<1e-5,
                    "edge lift changed the measured grade");
            }
            preview.airDeck=true;
            void Ridge(Runway r,double x,double z){
                r.DeckPoint(body.Radius,new Runway.Profile(6.64),x,z,out double lat,out double lon);
                body.Read=(y,e)=>Math.Abs(y-lat)<1e-9 && Math.Abs(e-lon)<1e-9?7.6:6.4;
                var plane=Airfields.Datum(body,r);
                Check(Math.Abs(r.DeckAltitude(body.Radius,plane,lat,lon)-7.84)<1e-5,r.Code+" missed ridge");
                accepted=null;Register(null,body,r,"",false,"",0);
                r.Spawn(false,out lat,out lon);
                Check(accepted.HasValue && Math.Abs(accepted.Value-r.DeckAltitude(body.Radius,plane,lat,lon))<1e-6,
                    "inconsistent deck start");
            }
            Ridge(other,-other.Width*.5,-other.Length*.25);
            Ridge(other,other.Width*.5,other.Length*.25);
            Ridge(other,0,other.Length/24);
            var hong=rows.Find(r=>r.Code=="VHHH" && r.Low=="07C");
            Ridge(hong,0,-hong.Length*.5-AirfieldArt.HongKongPad(hong.Low,hong.LowOffset));
            foreach(bool reverse in new[]{false,true}){
                hong.Spawn(reverse,out double y,out double x);
                body.Read=(lat,lon)=>Math.Abs(lat-y)<1e-9 && Math.Abs(lon-x)<1e-9?10:6.4;
                accepted=null;Register(null,body,hong,"",reverse,"",0);
                Check(accepted.HasValue && Math.Abs(accepted.Value-10.24)<1e-5,"displaced start crest");
                accepted=null;Register(null,body,hong,"",!reverse,"",0);
                Check(!accepted.HasValue,"opposite start gap above 3 m");
            }
            body.Read=(y,x)=>6.4;
            preview.fields.live.Add((new Runway{Code=main.Code,Low=main.Low,High=main.High},new Runway.Profile(12)));
            preview.Departure(main,true);
            Check(preview.hover==24,"preview ignored live correction");
            Console.WriteLine("PASS edge, midpoint and rollout crests, shared registration and live preview");
        }
    }
}
#endif
