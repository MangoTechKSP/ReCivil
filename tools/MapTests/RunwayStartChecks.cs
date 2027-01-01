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
            public enum Layout { Generic,Sydney,Seattle }
            public static double SeattleRise(string id)=>0;
            // AirfieldTests checks the supplied layout dimensions separately.
            public static Layout LayoutFor(string code,string a,string b,float len,float width,float lo,float hi,bool concrete)
                =>code=="YSSY"?Layout.Sydney:Layout.Generic;
        }
        static class Airfields {
            /* DATUM */
        }
        sealed class Closure {
            internal bool Block;
            internal bool Closed(Runway row,bool apron)=>Block;
        }
        readonly Closure fields=new Closure();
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
                Try(crossing,reverse,true,6.4,true,22);
                Try(crossing,reverse,true,9,false,22);
                Try(crossing,reverse,true,double.NaN,false,22);
                Try(crossing,reverse,true,-12001,false,22);
                Try(crossing,reverse,true,-10,true,22);
                Try(crossing,reverse,false,9,true,1);
                Try(main,reverse,true,9,true,14);
                Try(other,reverse,true,9,true,14);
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
        }
    }
}
#endif
