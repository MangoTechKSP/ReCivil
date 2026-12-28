using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ReCivil {
    // Sample the field on the main thread, then give the worker only immutable
    // vertical offsets. Every part of a rigid hall, including its bridge wheels,
    // gets one offset. Splitting by vertex would twist roofs and detach doors.
    internal sealed class TerminalGrade {
        internal readonly TerminalAtlas.Site Data;
        readonly List<Vector2> probes=new List<Vector2>{Vector2.zero};
        readonly Dictionary<string,int> groups=new Dictionary<string,int>(StringComparer.Ordinal);
        readonly float[] offsets;
        int cursor;
        internal double Altitude { get; private set; }
        internal int Count=>probes.Count;

        internal TerminalGrade(TerminalAtlas.Site data){
            Data=data;
            var e=data.Field;
            foreach(var site in e.Outlying){
                groups.Add(site.Id,probes.Count);
                probes.Add(site.Centre);
            }
            // First reserve the major structures. Small glazed bridge footprints
            // pick the height of their nearest supporting building, not a new
            // level for each short piece. Replaced features use the art datum.
            for(int pass=0;pass<2;pass++){
                for(int i=0;i<data.Buildings.Length;i++){
                    var part=data.Buildings[i];
                    bool bridge=part.Kind=='B';
                    if(bridge!=(pass==1) || groups.ContainsKey(part.Id))continue;
                    int owner=0;
                    if(!TerminalMesh.Replaced(e.Code,part)){
                        var z=e.Zones[i];
                        var p=e.Local(z.Lat,z.Lon);
                        float d2=p.sqrMagnitude;
                        for(int j=1;j<probes.Count;j++){
                            float d=(p-probes[j]).sqrMagnitude;
                            if(d<d2){d2=d;owner=j;}
                        }
                        float span=bridge?245:78;
                        if(d2>span*span){
                            owner=probes.Count;
                            probes.Add(p);
                        }
                    }
                    groups.Add(part.Id,owner);
                }
            }
            offsets=new float[probes.Count];
        }
        // The sample allowance is per rendered frame, not per building.
        internal bool Advance(int allowance,double radius,Func<double,double,double> ground){
            if(!(radius>1000) || allowance<1)throw new ArgumentOutOfRangeException();
            var origin=Data.Field;
            double extent=111195*Math.Cos(origin.Lat*Math.PI/180);
            if(extent<1)throw new InvalidDataException("Invalid airport latitude");
            while(cursor<probes.Count && allowance-->0){
                var p=probes[cursor];
                double lat=origin.Lat+p.y/111195.0;
                double lon=Runway.Delta(origin.Lon+p.x/extent);
                double alt=ground(lat,lon);
                if(!(alt>=-12000 && alt<20000)){
                    if(cursor==0)throw new InvalidDataException("Terminal terrain unavailable");
                    // A partially unavailable PQS must not hide a whole hub.
                    alt=Altitude-.15;
                }
                alt=Math.Max(0,alt)+.15;
                if(cursor==0)Altitude=alt;
                // A tangent plane at the origin lies above the surface at all
                // other points. Subtract that separation once per rigid group.
                double r=radius+alt;
                double sag=p.sqrMagnitude/(r+Math.Sqrt(r*r-p.sqrMagnitude));
                offsets[cursor++]=(float)(alt-Altitude-sag);
            }
            return cursor==probes.Count;
        }
        internal float Offset(string id){
            if(cursor!=probes.Count)throw new InvalidOperationException("Airport ground samples are incomplete");
            return offsets[groups[id]];
        }
        internal void Align(Batch batch,int first,string owner){
            float dy=Offset(owner);
            batch.RecordGround(first,dy);
            if(dy==0)return;
            for(int i=first;i<batch.V.Count;i++){
                var p=batch.V[i];p.y+=dy;batch.V[i]=p;
            }
        }
    }
}
