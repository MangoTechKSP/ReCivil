using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace ReCivil
{
    public sealed partial class Source:IDisposable
    {
        readonly string atlas;
        readonly TileCache cache;
        readonly object state=new object();
        readonly Grid.PlantRule[] zones;
        readonly Func<string,CancellationToken,byte[]> request;
        // Flight and prefetch share two HTTP slots and the same per-tile locks.
        readonly SemaphoreSlim http=new SemaphoreSlim(2,2),endpoint=new SemaphoreSlim(1,1);
        readonly SemaphoreSlim[] lanes=new SemaphoreSlim[32];
        CancellationTokenSource session=new CancellationTokenSource();
        volatile CancellationTokenSource prefetch;
        volatile Func<string> progress;
        static Func<string> Message(string key,params object[] args)=>()=>Texts.T(key,args);
        volatile bool disposed;
        volatile string template;
        const int FailureLimit=5;
        internal const int RetrySeconds=30;
        readonly Func<long> clock;
        CancellationTokenSource cooldown;
        long due;
        bool probing,retryImage,retryEndpoint;
        int retryX,retryY;
        int consecutiveFailures;
        public bool Paused {get{lock(state)return consecutiveFailures>=FailureLimit;}}
        internal bool RetryInProgress {get{lock(state)return probing;}}
        public int Failures {get{lock(state)return consecutiveFailures;}}
        public Source(string path):this(path,Download){}
        internal Source(string path,Func<string,CancellationToken,byte[]> request,Func<long> monotonicMilliseconds=null){
            clock=monotonicMilliseconds??(()=>System.Diagnostics.Stopwatch.GetTimestamp()*1000/System.Diagnostics.Stopwatch.Frequency);
            this.request=request;
            atlas=Path.Combine(path,"Atlas");cache=new TileCache(Path.Combine(path,"Cache"));
            for(int i=0;i<lanes.Length;i++)lanes[i]=new SemaphoreSlim(1,1);
            var rules=new List<Grid.PlantRule>();
            var file=Path.Combine(path,"zones.csv");
            if(File.Exists(file))foreach(string line in File.ReadAllLines(file)) {
                var v=line.Split(',');
                if(v.Length!=4 || line.TrimStart().StartsWith("#"))continue;
                if(!double.TryParse(v[0],NumberStyles.Float,CultureInfo.InvariantCulture,out var lat) ||
                   !double.TryParse(v[1],NumberStyles.Float,CultureInfo.InvariantCulture,out var lon) ||
                   !float.TryParse(v[2],NumberStyles.Float,CultureInfo.InvariantCulture,out var radius))continue;
                if(!(Math.Abs(lat)<85 && Math.Abs(lon)<=180 && radius>0 && radius<=5000))continue;
                int kind=Array.IndexOf(new[]{"clear","broadleaf","pine","palm"},v[3].Trim());
                if(kind>=0)rules.Add(new Grid.PlantRule{Lat=lat,Lon=lon,Radius=radius,Flag=(byte)(kind*32)});
            }
            zones=rules.ToArray();
        }

        public long CapacityMiB {get=>cache.CapacityMiB;set=>cache.CapacityMiB=value;}
        public long CachedBytes=>cache.Bytes;
        public int CachedTiles=>cache.Count;
        public string CacheError=>cache.Error;
        public bool Prefetching=>prefetch!=null;
        public string PrefetchStatus=>progress?.Invoke()??"";
        public bool Online {
            get{lock(state)return session!=null;}
            set{
                CancellationTokenSource stop=null;
                lock(state){
                    if(disposed || (cooldown==null && value==(session!=null)))return;
                    stop=session??cooldown;
                    cooldown=null;probing=false;consecutiveFailures=0;
                    session=value?new CancellationTokenSource():null;
                }
                // Old requests keep the old, cancelled session even if toggled back on.
                stop?.Cancel();
            }
        }
        public void Dispose(){
            CancellationTokenSource stop;
            lock(state){
                disposed=true;stop=session??cooldown;session=cooldown=null;probing=false;
            }
            stop?.Cancel();
        }
        static byte[] Download(string url,CancellationToken cancel) {
            cancel.ThrowIfCancellationRequested();
            var req=(HttpWebRequest)WebRequest.Create(url);
            req.UserAgent="ReCivil-KSP/1.2.3";req.Timeout=12000;req.ReadWriteTimeout=12000;
            req.AllowAutoRedirect=false;req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
            using(cancel.Register(()=>ThreadPool.QueueUserWorkItem(_=>req.Abort())))
            using(var response=(HttpWebResponse)req.GetResponse())
            using(var stream=response.GetResponseStream())
            using(var buf=new MemoryStream()) {
                if(response.StatusCode!=HttpStatusCode.OK)throw new IOException(Texts.T("status.http",(int)response.StatusCode));
                var bytes=new byte[32768];int n;
                while((n=stream.Read(bytes,0,bytes.Length))>0) {
                    cancel.ThrowIfCancellationRequested();
                    if(buf.Length+n>TileCache.MaxTileBytes)throw new InvalidDataException(Texts.T("status.oversize"));
                    buf.Write(bytes,0,n);
                }
                return buf.ToArray();
            }
        }
        string Template(CancellationToken token) {
            if(template!=null)return template;
            endpoint.Wait(token);
            try{
                if(template!=null)return template;
                token.ThrowIfCancellationRequested();
                string json=Encoding.UTF8.GetString(request("https://tiles.openfreemap.org/planet",token)).Replace("\\/","/");
                token.ThrowIfCancellationRequested();
                var m=Regex.Match(json,@"https://tiles\.openfreemap\.org/planet/[A-Za-z0-9_/-]+/\{z\}/\{x\}/\{y\}\.pbf");
                if(!m.Success)throw new InvalidDataException(Texts.T("status.endpoint"));
                return template=m.Value;
            }finally{

                endpoint.Release();
            }
        }
        // Count network attempts at completion, before releasing the HTTP slot.
        // A cancelled request from a previous session cannot affect a new one.
        void CompleteRequest(CancellationToken token,bool success,Grid tile,bool image=false){
            CancellationTokenSource stop=null;
            lock(state){
                if(session==null || token.IsCancellationRequested)return;
                consecutiveFailures=success?0:consecutiveFailures+1;
                if(consecutiveFailures>=FailureLimit){
                    stop=session;session=null;
                    retryImage=image;retryEndpoint=!image && template==null;
                    retryX=tile.X;retryY=tile.Y;
                    cooldown=new CancellationTokenSource();
                    due=clock()+RetrySeconds*1000L;
                }
            }
            stop?.Cancel();
        }
        // Keep the stream permission separate from the temporary network gate.
        // A single probe owns its own token. Old flight jobs and prefetch workers
        // cannot bypass the cooldown, and local reads never count as recovery.
        internal void PollRetry(){
            lock(state){
                if(disposed || cooldown==null || probing || clock()<due)return;
                var owner=cooldown;
                int x=retryX,y=retryY;
                bool image=retryImage,lookup=retryEndpoint;
                probing=true;
                Task.Run(()=>Probe(owner,x,y,image,lookup));
            }
        }
        void Probe(CancellationTokenSource owner,int x,int y,bool image,bool lookup){
            bool success=false;
            var token=owner.Token;
            try{
                token.ThrowIfCancellationRequested();
                if(lookup)Template(token);
                else if(image){
                    // A disabled imagery provider must not be contacted again.
                    if(EnableRoofs)FetchRoofs(new Grid(x,y),token);
                }
                else ReadCore(new Grid(x,y),token,false);
                success=true;
            }
            catch(Exception){ /* keep serving bundled and cached data until the next attempt */ }
            finally{
                lock(state){
                    if(cooldown==owner && !disposed && !token.IsCancellationRequested){
                        probing=false;
                        if(success){
                            consecutiveFailures=0;
                            session=owner;cooldown=null;
                        }else due=clock()+RetrySeconds*1000L;
                    }
                }
            }
        }
        bool Installed(Grid g)=>Landmark.HasModel(g,Path.Combine(Path.GetDirectoryName(atlas),"Models"));
        public List<Feature> Read(Grid g,bool online) {
            CancellationToken token;
            lock(state){
                if(disposed)return null;
                token=online && session!=null?session.Token:CancellationToken.None;
            }
            try{
                List<Feature> features;
                // Towns beyond the bundled vector atlas can consist solely of
                // landmark packages. Keep those models on a failed network read.
                try{features=ReadCore(g,token,false);}
                catch(Exception ex)when(!token.IsCancellationRequested &&
                    (ex is IOException || ex is System.Net.WebException || ex is InvalidDataException ||
                     ex is TimeoutException) && Installed(g)){features=new List<Feature>();}
                if(features==null && (g.Sites!=null || Installed(g)))features=new List<Feature>();
                if(features!=null && g.Imagery && EnableRoofs)AppendRoofs(g,features);
                return features;
            }
            catch(Exception)when(token.IsCancellationRequested){
                // A failed endpoint can cancel the session in CompleteRequest.
                // Only disposal should remove a locally installed district.
                return !disposed && Installed(g)?new List<Feature>():null;
            }
        }
        List<Feature> ReadCore(Grid g,CancellationToken token,bool requireCache){
            token.ThrowIfCancellationRequested();
            g.Rules=zones;
            string id=g.Id,local=Path.Combine(atlas,id+".rcz");
            if(File.Exists(local)){
                g.ReadLidar(Path.GetDirectoryName(atlas));
                return Map.Read(File.ReadAllBytes(local),g);
            }
            var lane=lanes[(g.X*17+g.Y)&31];
            // TileCache serializes disk access itself. Offline readers must never
            // wait for the HTTP owner of this lane during an outage probe.
            if(token.CanBeCanceled)lane.Wait(token);
            try {
                var raw=cache.Read(id);
                if(raw!=null){
                    try{return Map.Read(raw,g);}
                    catch(Exception ex)when(ex is InvalidDataException || ex is ArgumentException ||
                        ex is OverflowException || ex is IndexOutOfRangeException || ex is IOException){
                        if(!token.CanBeCanceled)throw new InvalidDataException(Texts.T("status.corrupt",id));
                    }
                }
                // CancellationToken.None is the explicit offline path. No endpoint lookup.
                if(!token.CanBeCanceled)return null;
                http.Wait(token);
                List<Feature> map;
                try{
                    string url=Template(token).Replace("{z}","14").Replace("{x}",g.X.ToString(CultureInfo.InvariantCulture))
                        .Replace("{y}",g.Y.ToString(CultureInfo.InvariantCulture));
                    token.ThrowIfCancellationRequested();
                    raw=request(url,token);
                    token.ThrowIfCancellationRequested();
                    if(raw.Length==0 || raw.Length>TileCache.MaxTileBytes)throw new InvalidDataException(Texts.T("status.size",id));
                    map=Map.Read(raw,g);
                    CompleteRequest(token,true,g);
                }catch(Exception)when(!token.IsCancellationRequested){
                    CompleteRequest(token,false,g);
                    throw;
                }finally{http.Release();}
                token.ThrowIfCancellationRequested();
                if(!cache.Store(id,raw) && requireCache)throw new IOException(cache.Error);
                return map;
            }finally{if(token.CanBeCanceled)lane.Release();}
        }
        public bool Prefetch(double lat,double lon,int radius){
            lock(state){
                if(prefetch!=null || disposed)return false;
                if(session==null){progress=Message("status.online");return false;}
                if(!(Math.Abs(lat)<84.9 && Math.Abs(lon)<=180 && (radius==1 || radius==2))){
                    progress=Message("status.region");return false;
                }
                var job=CancellationTokenSource.CreateLinkedTokenSource(session.Token);
                prefetch=job;progress=Message("status.prep");
                Task.Run(()=>PrefetchArea(lat,lon,radius,job));
                return true;
            }
        }
        public void CancelPrefetch(){lock(state)prefetch?.Cancel();}
        void PrefetchArea(double lat,double lon,int radius,CancellationTokenSource job){
            var token=job.Token;
            int total=(2*radius+1)*(2*radius+1),processed=0,local=0,failed=0;
            string last="";
            var disk=new List<string>();
            try {
                int x=(int)Grid.TileX(lon),y=(int)Grid.TileY(lat);
                for(int ring=0;ring<=radius;ring++)
                for(int j=-ring;j<=ring;j++)for(int i=-ring;i<=ring;i++){
                    if(Math.Max(Math.Abs(i),Math.Abs(j))!=ring)continue;
                    token.ThrowIfCancellationRequested();
                    var g=new Grid(x+i,y+j);
                    bool bundled=File.Exists(Path.Combine(atlas,g.Id+".rcz"));
                    try{
                        // One background download at a time, paced even if flight is fetching.
                        if(!bundled && !cache.Contains(g.Id) && token.WaitHandle.WaitOne(500))
                            token.ThrowIfCancellationRequested();
                        ReadCore(g,token,true);
                        if(bundled)local++;else disk.Add(g.Id);
                        if(EnableRoofs)FetchRoofs(g,token);
                    }catch(Exception ex)when(!token.IsCancellationRequested){
                        failed++;last=g.Id+" "+ex.GetBaseException().Message;
                        if(Paused)return;
                    }
                    processed++;progress=Message("status.count",processed,total,failed);
                }
            }catch(Exception ex){
                if(!token.IsCancellationRequested)last=ex.GetBaseException().Message;
            }finally{
                int ready=local;
                foreach(var id in disk)if(cache.Contains(id))ready++;
                string note=token.IsCancellationRequested?"status.cancel":ready==total?"status.done":"status.partial";
                bool grow=ready<disk.Count+local;
                progress=()=>Texts.T(note,ready,total)+(grow?" · "+Texts.T("status.grow"):"")+(last==""?"":" · "+last);
                lock(state){prefetch=null;job.Dispose();}
            }
        }
    }
}
