using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;

namespace ReCivil {
    public sealed partial class Source {
        readonly SemaphoreSlim imagerySlot=new SemaphoreSlim(1,1);
        public volatile bool EnableRoofs;
        volatile string imageryService="";
        public string ImageryService=>imageryService;

        internal static string ImageUrl(Grid g,out string service){
            // Coordinates are Web Mercator metres. Requests always match one complete map tile.
            const double span=40075016.68557849/Grid.N;
            double west=(g.X-Grid.N/2)*span,north=(Grid.N/2-g.Y)*span;
            string bounds=string.Format(CultureInfo.InvariantCulture,"{0:F3},{1:F3},{2:F3},{3:F3}",west,north-span,west+span,north);
            double x=g.Lon,y=g.Lat;
            service="";
            if(y< -60 || y>83)return null;
            if(y>24.3 && y<49 && x> -125 && x< -66.8 &&
                (x< -95 || y<41 || (x> -83 && y<45) || x> -72)){
                service="USGS";
                return "https://basemap.nationalmap.gov/arcgis/rest/services/USGSImageryOnly/MapServer/export?bbox="+
                    bounds+"&bboxSR=3857&imageSR=3857&size=1024,1024&format=jpg&f=image";
            }
            string host,layer;
            if(x> -4.9 && x<7.55 && y>43 && y<50.9 && !(x>5.8 && y<47.5)){
                service="IGN · BD ORTHO";
                host="https://data.geopf.fr/wms-r";
                layer="ORTHOIMAGERY.ORTHOPHOTOS";
            }else if(x> -9.3 && x<3.3 && y>36 && y<43.7 && (x> -6.8 || y>42.2)){
                service="IGN · PNOA";
                host="https://www.ign.es/wms-inspire/pnoa-ma";
                layer="OI.OrthoimageCoverage";
            }else if(x>6.1 && x<10.46 && y>45.86 && y<47.75){
                service="swisstopo";
                host="https://wms.geo.admin.ch/";
                layer="ch.swisstopo.swissimage";
            }else{
                service="ESA · Sentinel-2";
                host="https://titiler.terrascope.be/wms";
                layer="esa-worldcover-s2rgbnir-10m-2021-v2_tcc";
            }
            string format=host.Contains("terrascope")?
                "&WIDTH=512&HEIGHT=512&FORMAT=image/png&TIME=2021-01-01":
                "&WIDTH=1024&HEIGHT=1024&FORMAT=image/jpeg";
            return host+"?SERVICE=WMS&VERSION=1.3.0&REQUEST=GetMap&LAYERS="+layer+
                "&STYLES=&CRS=EPSG:3857&BBOX="+bounds+format;
        }
        List<Feature> CachedRoofs(Grid g){
            var data=cache.Read("roof-"+g.Id);
            if(data==null)return null;
            try{return OrthoCodec.Unpack(data);}
            catch(InvalidDataException){return null;}
        }
        void AppendRoofs(Grid g,List<Feature> features){
            var roofs=CachedRoofs(g);
            if(roofs==null)return;
            foreach(var roof in roofs)roof.StreamedRoof=true;
            features.AddRange(roofs);
            g.SatelliteChecked=true;
        }
        public int DownloadRoofs(Grid g){
            CancellationToken token;
            lock(state){
                if(disposed || session==null || !EnableRoofs)return 0;
                token=session.Token;
            }
            try{return FetchRoofs(g,token);}
            catch(Exception)when(token.IsCancellationRequested){return 0;}
        }
        int FetchRoofs(Grid g,CancellationToken token){
            string url=ImageUrl(g,out var service);
            if(url==null)return 0;
            imagerySlot.Wait(token);
            try{
                var saved=CachedRoofs(g);
                if(saved!=null)return saved.Count;
                if(!EnableRoofs || Environment.OSVersion.Platform!=PlatformID.Win32NT)return 0;
                imageryService=service;
                byte[] rgb;
                int size;
                http.Wait(token);
                try{
                    token.ThrowIfCancellationRequested();
                    var bytes=request(url,token);
                    token.ThrowIfCancellationRequested();
                    rgb=OrthoCodec.Decode(bytes,out size);
                    if(size<512)throw new InvalidDataException("Unexpected map resolution");
                    CompleteRequest(token,true,g,true);
                }catch(Exception)when(!token.IsCancellationRequested){
                    CompleteRequest(token,false,g,true);
                    throw;
                }finally{http.Release();}
                token.ThrowIfCancellationRequested();
                List<Feature> roofs;
                if(service=="ESA · Sentinel-2"){
                    var imageGrid=new Grid(g.X,g.Y);
                    imageGrid.ReadCover(Path.GetDirectoryName(atlas));
                    roofs=RoofDetector.DetectSatellite(imageGrid,rgb,size);
                }else roofs=RoofDetector.Detect(g,rgb,size);
                token.ThrowIfCancellationRequested();
                if(!cache.Store("roof-"+g.Id,OrthoCodec.Pack(roofs)))throw new IOException(cache.Error);
                return roofs.Count;
            }finally{imagerySlot.Release();}
        }
    }
}
