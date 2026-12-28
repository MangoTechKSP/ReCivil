using System;
using System.Collections.Generic;
using System.IO;

namespace ReCivil
{
    // Read-only height hint from the installed ReCivil manifest. Never position a craft on a model roof
    // or treat an approximate point of interest as a terrain collider.
    internal sealed class ModelHeights
    {
        struct Roof { public double Lat,Lon,Height; }
        readonly List<Roof> roofs=new List<Roof>();
        bool loaded;
        double previousLat=double.NaN,previousLon,last;
        void Load()
        {
            loaded=true;
            try
            {
                string file=Path.Combine(KSPUtil.ApplicationRootPath,"GameData","ReCivil","PluginData","landmarks.csv");
                if(!File.Exists(file))return;
                foreach(string line in File.ReadLines(file))
                {
                    var f=line.Split(',');
                    // Six trailing numeric fields are independent of quoted commas in the site name.
                    int i=f.Length-6;
                    if(i<2 || !Coordinates.Number(f[i],out var lat) || !Coordinates.Number(f[i+1],out var lon) ||
                       !Coordinates.Valid(lat,lon) || !Coordinates.Number(f[i+2],out var height) || height<=0 || height>2000)continue;
                    roofs.Add(new Roof{Lat=lat,Lon=lon,Height=height});
                    if(roofs.Count==10000)break;
                }
            }
            catch(IOException) { }
            catch(UnauthorizedAccessException) { }
        }
        internal double Near(double lat,double lon)
        {
            if(!loaded)Load();
            if(lat==previousLat && lon==previousLon)return last;
            previousLat=lat;previousLon=lon;last=0;
            foreach(var roof in roofs)
                if(Math.Abs(roof.Lat-lat)<.001 && Coordinates.Distance(lat,lon,roof.Lat,roof.Lon,6371010)<65)
                    last=Math.Max(last,roof.Height);
            return last;
        }
    }
}
