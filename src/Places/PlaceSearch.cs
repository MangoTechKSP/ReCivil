using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace ReCivil
{
    // A deliberate button press is the only network entry point. No live geocoding.
    internal sealed class PlaceSearch : IDisposable
    {
        [Serializable] sealed class Reply { public Feature[] features=null; }
        [Serializable] sealed class Feature { public Shape geometry=null; public Labels properties=null; }
        [Serializable] sealed class Shape { public string type=null; public double[] coordinates=null; }
        [Serializable] sealed class Labels { public string name=null,city=null,countrycode=null; }
        static float next;
        UnityWebRequest request;
        string pending,term;
        bool waitingForIndex;
        Place within;
        System.Threading.Tasks.Task<DestinationIndex> destinations;
        readonly Dictionary<string,List<Place>> cache=new Dictionary<string,List<Place>>();
        public readonly List<Place> Results=new List<Place>();
        public bool Online {get;private set;}
        public bool Failed {get;private set;}
        public bool Busy => request!=null;
        public bool CanSend(string query) => !Busy && Time.realtimeSinceStartup>=next && !string.IsNullOrWhiteSpace(query);

        public void Offline(string query,Place city=null)
        {
            if(term==query && city==within && !Online &&
               (destinations==null || destinations==DestinationIndex.Read() &&
                (!waitingForIndex || !destinations.IsCompleted)))return;
            // Keep local hits while the same overlay is pending. A completed
            // or replaced task refreshes this query on the next layout.
            destinations=null;waitingForIndex=false;
            Dispose();Online=Failed=false;
            term=query;within=city;
            Results.Clear();
            var ready=PlaceBook.Offline.Value;
            if(ready.IsFaulted){Debug.LogError("[ReCivil] Place data: "+ready.Exception);Failed=true;}
            else if(ready.IsCompleted)
            {
                if(city==null){
                    ready.Result.Search(query,Results);
                    if(!string.IsNullOrWhiteSpace(query)){
                        var locations=destinations=DestinationIndex.Read();
                        if(locations.Status==System.Threading.Tasks.TaskStatus.RanToCompletion)locations.Result.Append(query,Results);
                        else if(!locations.IsFaulted && !locations.IsCanceled)waitingForIndex=true;
                        else Failed=true;
                    }
                }
                else foreach(var p in ready.Result.All)if(p.City==city)Results.Add(p);
            }
            else term=null;
        }
        public void Begin(string query)
        {
            if(!CanSend(query))return;
            Online=true;Failed=false;Results.Clear();
            string lang=PositionText.Locale.Split('-')[0];
            string text=query.Trim();
            pending=lang+"\n"+text;
            if(cache.TryGetValue(pending,out var known)){Results.AddRange(known);return;}
            next=Time.realtimeSinceStartup+5f;
            try
            {
                // Photon rejects unsupported languages. Default OSM names are local.
                string locale=lang=="en"||lang=="de"||lang=="fr"||lang=="it"?"&lang="+lang:"";
                request=UnityWebRequest.Get("https://photon.komoot.io/api/?limit=12"+locale+"&q="+Uri.EscapeDataString(text));
                request.timeout=10;request.redirectLimit=0;
                request.SetRequestHeader("User-Agent","MangoTech-ReCivil/1.2.3 (+https://github.com/MangoTechKSP/ReCivil)");
                request.SendWebRequest();
            }
            catch(Exception){Failed=true;Dispose();}
        }
        static string Plain(string text)
        {
            text=(text??"").Replace("<","").Replace(">","").Replace('\n',' ').Replace('\r',' ').Trim();
            return text.Length>110?text.Substring(0,109)+"…":text;
        }
        internal static List<Place> Parse(string json)
        {
            var rows=new List<Place>();
            var response=JsonUtility.FromJson<Reply>(json);
            if(response?.features==null)throw new FormatException();
            foreach(var feature in response.features)
            {
                var p=feature?.properties;
                var loc=feature?.geometry;
                var xy=loc?.coordinates;
                if(p==null || loc?.type!="Point" || xy==null || xy.Length<2 || !Coordinates.Valid(xy[1],xy[0]))continue;
                string name=Plain(p.name),city=Plain(p.city);
                if(name.Length==0)continue;
                if(city!="" && city!=name)name+=" · "+city;
                rows.Add(new Place(xy[1],xy[0],name,Plain(p.countrycode).ToUpperInvariant()));
                if(rows.Count>=12)break;
            }
            return rows;
        }
        public void Tick()
        {
            if(!Busy || !request.isDone)return;
            try
            {
                if(request.isHttpError || request.isNetworkError || request.responseCode!=200 || request.downloadedBytes>524288)
                { Failed=true;return; }
                var list=Parse(request.downloadHandler.text);
                if(cache.Count>=32)cache.Clear();
                cache[pending]=list;
                Results.AddRange(list);
            }
            catch(Exception){Failed=true;}
            finally{Dispose();}
        }
        public void Dispose()
        {
            if(request==null)return;
            if(!request.isDone)request.Abort();
            request.Dispose();request=null;
        }
    }
}
