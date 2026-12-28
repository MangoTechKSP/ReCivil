using System;
using System.IO;
using System.Collections.Generic;
using Vector2=UnityEngine.Vector2;
using System.Text;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ReCivil;

internal static class CacheTest
{
    const int MB=1024*1024;
    static string fixture,root;
    static int calls,endpoints;
    static byte[] tile;
    static void Check(bool ok,string purpose){if(!ok)throw new Exception("FAILED "+purpose);}
    static void Await(Func<bool> f,string purpose,int ms=5000){Check(SpinWait.SpinUntil(f,ms),purpose);}
    static byte[] Mock(string url,CancellationToken cancel){
        if(url.EndsWith("/planet")){
            Interlocked.Increment(ref endpoints);
            return Encoding.UTF8.GetBytes("https://tiles.openfreemap.org/planet/test/{z}/{x}/{y}.pbf");
        }
        Check(url.Contains("/test/14/"),"template");
        Interlocked.Increment(ref calls);Thread.Sleep(15);
        return tile;
    }
    static void Budget(){
        string dir=Path.Combine(root,"quota");Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir,"manual.pbf"),"ignored");
        var c=new TileCache(dir);
        Check(c.CapacityMiB==8192,"default quota");
        c.CapacityMiB=16;
        byte[] large=new byte[6*MB];
        Check(c.Store("5-5",large) && c.Store("5-6",large),"fill");
        File.SetLastWriteTimeUtc(Path.Combine(dir,"5-6.pbf"),DateTime.UtcNow.AddDays(-1));
        Check(c.Read("5-5").Length==large.Length,"read");
        c=new TileCache(dir){CapacityMiB=16};
        Check(c.Store("5-7",large) && c.Contains("5-5") && !c.Contains("5-6"),"LRU after restart");
        Check(c.Count==2 && c.Bytes==12*MB,"accounting");
        c.CapacityMiB=9999;
        Check(c.CapacityMiB==9999 && c.Store("5-8",large) && c.Bytes==18*MB,"large quota");
        c.CapacityMiB=long.MaxValue;
        Check(c.Contains("5-8"),"quota overflow");
        c.CapacityMiB=0;
        Check(c.CapacityMiB==0 && c.Contains("5-8"),"unlimited quota");
        c.CapacityMiB=16;
        Await(()=>c.Bytes<=16*MB,"evict after shrinking");
        Check(c.Contains("5-8") && c.Count==2,"lru shrink");
        string filename=Path.Combine(dir,"5-8.pbf");
        using(var locked=new FileStream(filename,FileMode.Open,FileAccess.Read,FileShare.None)){
            Check(!c.Store("5-8",tile) && c.Error.Length>0,"failed commit");
        }
        Check(new FileInfo(filename).Length==large.Length,"previous file intact");
        Check(c.Store("5-8",tile) && c.Bytes==large.Length+tile.Length && c.Error=="","replace");
        Check(File.Exists(Path.Combine(dir,"manual.pbf")) && Directory.GetFiles(dir,"*.rcpart").Length==0,"clean staging");
        Console.WriteLine("Default 8192 MiB, custom 9999, unlimited, overflow, persisted LRU, accounting, shrinking, blocked atomic replacement and recovery passed");
    }
    static void Offline(){
        string dir=Path.Combine(root,"offline");
        Directory.CreateDirectory(Path.Combine(dir,"Atlas"));
        File.Copy(fixture,Path.Combine(dir,"Atlas","41-40.rcz"));
        string cached=Path.Combine(dir,"Cache","40-40.pbf");
        using(var s=new Source(dir,Mock)){
            s.Online=false;
            Check(s.Read(new Grid(41,40),true).Count>0,"atlas");
            Check(s.Read(new Grid(40,40),true)==null && !s.Prefetch(0,0,1),"offline gate");
            s.Online=true;
            Check(s.Read(new Grid(39,40){Sites=new[]{new PlacedSite()}},false)?.Count==0 && calls==0 && endpoints==0,"offline site in an unmapped tile");
            Check(s.Read(new Grid(40,40),false)==null && calls==0 && endpoints==0,"offline request");
            Parallel.For(0,8,i=>Check(s.Read(new Grid(40,40),true).Count>0,"shared tile"));
            Check(calls==1 && endpoints==1 && s.CachedTiles==1 && s.CachedBytes==tile.Length,"deduplication");
            File.WriteAllBytes(cached,new byte[]{26,255});
            Check(s.Read(new Grid(40,40),true).Count>0 && calls==2 && s.CachedBytes==tile.Length,"corruption recovery");
        }
        using(var s=new Source(dir,Mock){Online=false}){
            Check(s.Read(new Grid(40,40),true).Count>0 && calls==2 && endpoints==1,"offline across sessions");
        }
        Console.WriteLine("Offline atlas, strict offline networking, eight parallel readers, corruption recovery and restart passed");
    }
    static void Areas(){
        string dir=Path.Combine(root,"prefetch");
        var center=new Grid(16383,7654);
        int before=calls;
        using(var s=new Source(dir,Mock)){
            Check(s.Prefetch(center.Lat,center.Lon,1) && !s.Prefetch(center.Lat,center.Lon,2),"start 3x3");
            Await(()=>!s.Prefetching,"end 3x3",15000);
            Check(s.PrefetchStatus.Contains("9/9") && s.CachedTiles==9 && calls-before==9,"3x3 "+s.PrefetchStatus);
            Check(File.Exists(Path.Combine(dir,"Cache","0-7654.pbf")),"longitude wrap");
            Directory.CreateDirectory(Path.Combine(dir,"Atlas"));
            for(int i=-2;i<=2;i++)for(int j=-2;j<=2;j++){
                if(Math.Max(Math.Abs(i),Math.Abs(j))!=2)continue;
                var g=new Grid(center.X+i,center.Y+j);
                File.Copy(fixture,Path.Combine(dir,"Atlas",g.Id+".rcz"));
            }
            Check(s.Prefetch(center.Lat,center.Lon,2),"start 5x5");
            Await(()=>!s.Prefetching,"end 5x5",15000);
            Check(s.PrefetchStatus.Contains("25/25") && calls-before==9,"5x5 local "+s.PrefetchStatus);
            Check(s.Prefetch(0,0,2),"area cancellation");
            s.CancelPrefetch();Await(()=>!s.Prefetching,"cancel complete");
            Check(s.PrefetchStatus.Contains("已取消") && calls-before==9,"cancel status");
        }
        Console.WriteLine("3x3 and 5x5 offline regions, wrap at 180 degrees, duplicate request suppression and cancellation passed");
    }
    static void Cancel(){
        var sent=new ManualResetEventSlim();
        using(var s=new Source(Path.Combine(root,"cancel"),(url,token)=>{
            sent.Set();
            token.WaitHandle.WaitOne(8000);
            token.ThrowIfCancellationRequested();
            throw new Exception("request not cancelled");
        })){
            var read=Task.Run(()=>s.Read(new Grid(42,41),true));
            Check(sent.Wait(2000),"download started");
            s.Online=false;
            Check(read.Wait(2000) && read.Result==null && s.CachedTiles==0,"cancel live request");
        }
        using(var s=new Source(Path.Combine(root,"unavailable"),(url,token)=>{throw new System.Net.WebException("test unavailable");})){
            Check(s.Prefetch(10,20,2),"offline prefetch error");
            Await(()=>!s.Prefetching,"failure complete");
            Check(s.Paused && !s.Online && s.PrefetchStatus.Contains("0/25"),"failure reported");
        }
        Console.WriteLine("Switching offline aborts in-flight requests and reports prefetch transport failure");
    }
    static void ConsecutiveFailures(){
        bool fail=true;
        int downloads=0;
        using(var s=new Source(Path.Combine(root,"pause"),(url,token)=>{
            if(url.EndsWith("planet"))return Mock(url,token);
            downloads++;
            if(fail)throw new System.Net.WebException("test");
            return tile;
        })){
            Action attempt=()=>{
                try{s.Read(new Grid(101,101),true);}
                catch(System.Net.WebException){}
            };
            Check(s.Online,"default streaming");
            for(int i=0;i<4;i++)attempt();
            Check(s.Failures==4 && s.Online,"four network failures");
            fail=false;
            s.Read(new Grid(102,101),true);
            Check(s.Failures==0,"successful download resets streak");
            fail=true;
            for(int i=0;i<5;i++){
                attempt();
                Check(s.Read(new Grid(102,101),true)!=null,"cache during outage");
            }
            int count=downloads;
            attempt();
            Check(s.Paused && !s.Online && s.Failures==5 && downloads==count,"latched pause");
            s.Online=true;
            fail=false;
            attempt();
            Check(s.Online && !s.Paused && s.Failures==0 && downloads==count+1,"manual restart");
        }
        Console.WriteLine("Streaming default, five failures, cached access, reset and manual restart passed");
    }
    static void RetryWindow(){
        long now=0;
        int count=0;
        bool fail=true;
        using(var gate=new ManualResetEventSlim())
        using(var s=new Source(Path.Combine(root,"retry"),(url,token)=>{
            if(url.EndsWith("planet"))return Mock(url,token);
            int n=Interlocked.Increment(ref count);
            if(n==6)Check(gate.Wait(3000,token),"probe must not block offline read");
            if(fail)throw new System.Net.WebException("simulated outage");
            return tile;
        },()=>Interlocked.Read(ref now))){
            Action attempt=()=>{try{s.Read(new Grid(112,101),true);}catch(System.Net.WebException){}};
            for(int i=0;i<5;i++)attempt();
            Check(s.Paused && count==5,"backoff entered");
            Interlocked.Exchange(ref now,29999);s.PollRetry();attempt();
            Check(count==5,"no traffic before 30 seconds");
            Interlocked.Exchange(ref now,30000);
            for(int i=0;i<100;i++)s.PollRetry();
            Await(()=>count==6,"probe at 30 seconds");
            attempt();Check(count==6 && s.Paused && !s.Prefetch(0,0,1),"one retry, other requests blocked");
            gate.Set();
            Await(()=>!s.RetryInProgress,"failed probe finished");
            Interlocked.Exchange(ref now,59999);s.PollRetry();Check(count==6,"cooldown renewed");
            fail=false;
            Interlocked.Exchange(ref now,60000);s.PollRetry();
            Await(()=>s.Online && s.Failures==0,"automatic recovery");
            Check(count==7 && s.Read(new Grid(112,101),false)!=null,"recovery tile cached");
            fail=true;
            for(int i=0;i<5;i++)try{s.Read(new Grid(113,101),true);}catch(System.Net.WebException){}
            Check(s.Paused,"second outage");
            s.Online=false;
            Interlocked.Exchange(ref now,120000);s.PollRetry();
            Check(!s.Online && !s.Paused && s.Read(new Grid(113,101),true)==null && count==12,"explicit opt-out cancels timer");
        }
        now=0;count=0;
        using(var s=new Source(Path.Combine(root,"retry-cancel"),(url,token)=>{
            if(Interlocked.Increment(ref count)==6){
                token.WaitHandle.WaitOne(3000);
                if(token.IsCancellationRequested)Interlocked.Increment(ref count);
                return Mock(url,token);
            }
            throw new System.Net.WebException();
        },()=>now)){
            for(int i=0;i<5;i++)try{s.Read(new Grid(113,103),true);}catch(System.Net.WebException){}
            now=30000;s.PollRetry();
            Await(()=>count==6,"retry endpoint");
            s.Online=false;
            Await(()=>count==7,"aborted in-flight retry");
            Check(!s.Online && !s.Paused,"late result cannot restore permission");
        }
        Console.WriteLine("30 s timer, one concurrent retry, repeated outage, recovery, cancel and offline permission passed");
    }
    static void RoofShapes(){
        const int n=1024;
        var g=new Grid(9000,8000);
        byte[] Scene(int angle,bool missing=false,bool court=false){
            byte[] pixels=new byte[3*n*n];
            if(!missing)for(int i=0;i<pixels.Length;i++)pixels[i]=42;
            double c=Math.Cos(angle*Math.PI/180),s=Math.Sin(angle*Math.PI/180);
            for(int y=-30;y<=30;y++)for(int x=-30;x<=30;x++){
                double u=(x+.5)*c+(y+.5)*s,v=(y+.5)*c-(x+.5)*s;
                if(Math.Abs(u)>19 || Math.Abs(v)>9)continue;
                if(court && Math.Abs(u)<9 && Math.Abs(v)<4)continue;
                int p=3*((n/2+y)*n+n/2+x);
                pixels[p]=167;pixels[p+1]=161;pixels[p+2]=155;
            }
            return pixels;
        }
        foreach(int angle in new[]{0,13,37,72,88}){
            var roofs=RoofDetector.Detect(g,Scene(angle),n);
            Check(roofs.Count==1,"single image roof at "+angle);
            var r=OrthoCodec.Unpack(OrthoCodec.Pack(roofs)).Single().Paths[0];
            var u=r[1]-r[0];
            double degrees=Math.Atan2(-u.y,u.x)*180/Math.PI;
            Check(Math.Abs(Math.IEEERemainder(degrees-angle,90))<=1.01,"roof bearing "+angle);
            Check((r[2]+r[0]).magnitude<.1f,"roof center");
        }
        Check(RoofDetector.Detect(g,Scene(13,true),n).Count==0,"transparent image margin");
        Check(RoofDetector.Detect(g,Scene(0,false,true),n).Count==0,"courtyard kept open");
        var satellite=Scene(0);
        g.Cover=Enumerable.Repeat((byte)50,65536).ToArray();
        Check(RoofDetector.DetectSatellite(g,satellite,n).Count==1,"large built-up roof");
        g.Cover[128*256+128]=80;
        Check(RoofDetector.DetectSatellite(g,satellite,n).Count==0,"open water veto");
        int stamp=0;
        foreach(bool distant in new[]{false,true}){
            var grid=new Grid(9000,8000){Distant=distant,Complexity=2};
            Feature Box(float x){
                var f=new Feature{Layer="building",H=9,FromImage=true,StreamedRoof=true,Type=3};
                f.Paths.Add(new List<Vector2>{new Vector2(x-7,-6),new Vector2(x-7,6),
                    new Vector2(x+7,6),new Vector2(x+7,-6)});
                return f;
            }
            var mapped=Box(0);mapped.StreamedRoof=mapped.FromImage=false;
            var district=new District(grid);
            district.Build(new List<Feature>{Box(0),Box(50),mapped,Box(50)});
            Check(district.Count==2 && district.StreamedBuildings==1,"mapped priority and duplicate suppression");
            var roof=district.Housing.All.Single(l=>l.Centre.x>45);
            Check(roof.Top==9 && (stamp==0 || stamp==roof.Stamp),"identical near/far peak and damage key");
            stamp=roof.Stamp;
            Check(district.Buildings.Triangles==24,"four-sided ridge with fixed mesh cost");

            // A single forbidden mask cell between the old 3 m probes.
            var narrow=new Grid(9000,4000){Distant=distant,Complexity=2,Ortho=new byte[1024*1024]};
            narrow.Ortho[513*1024+512]=2;
            var clear=new District(narrow);clear.Build(new List<Feature>{Box(0)});
            Check(clear.Count==0,"one-pixel road exclusion");
        }
        Console.WriteLine("Roof bearings, missing data, courtyards, land cover, parcel priority and LOD passed");
    }
    static void Imagery(){
        RoofShapes();
        string dir=Path.Combine(root,"imagery");
        var grid=new Grid(4824,6157);
        var roof=new Feature{Layer="building",FromImage=true,Type=3};
        roof.Paths.Add(new List<Vector2>{new Vector2(-8,-8),new Vector2(-8,8),new Vector2(8,8),new Vector2(8,-8)});
        var data=OrthoCodec.Pack(new List<Feature>{roof});
        Check(OrthoCodec.Unpack(data).Single().Paths[0].Count==4,"roof round trip");
        var cache=new TileCache(Path.Combine(dir,"Cache"));
        Check(cache.Store(grid.Id,tile) && cache.Store("roof-"+grid.Id,data),"store mixed tiles");
        int requests=0;
        using(var source=new Source(dir,(url,token)=>{requests++;throw new System.Net.WebException("test");}){
            Online=false,EnableRoofs=true
        }){
            var features=source.Read(grid,true);
            Check(grid.SatelliteChecked && features.Last().StreamedRoof && requests==0,"offline image layer");
            Check(source.CachedBytes==data.Length+tile.Length,"shared roof and vector quota");
            var off=source.Read(new Grid(4824,6157){Imagery=false},true);
            Check(off.Count+1==features.Count && !off.Any(f=>f.StreamedRoof),"image disabled");
            source.Online=true;
            for(int i=0;i<6;i++){
                try{source.DownloadRoofs(new Grid(4825,6157));}
                catch(System.Net.WebException){}
            }
            Check(source.Paused && requests==5,"satellite requests share stream pause");
        }
        data[9]^=1;
        try{OrthoCodec.Unpack(data);throw new Exception("accepted damaged roofs");}catch(InvalidDataException){}
        var empty=RoofDetector.DetectSatellite(grid,new byte[512*512*3],512);
        Check(empty.Count==0,"blank satellite tile");
        Check(Source.ImageUrl(grid,out var service).StartsWith("https://") && service=="USGS","US service");
        Check(Source.ImageUrl(new Grid(13721,6694),out service).Contains("terrascope"),"China service");
        Console.WriteLine("Roof cache, shared quota, offline restart, imagery switch, pause, providers and integrity passed");
    }
    static void Main(string[] args){
        root=args[0];fixture=args[1];tile=File.ReadAllBytes(fixture);
        try{Budget();Offline();Areas();Cancel();ConsecutiveFailures();RetryWindow();Imagery();Console.WriteLine("CACHE TESTS PASSED");}
        finally{
            var parent=Directory.GetParent(Path.GetFullPath(root));
            Guid id;
            if(parent!=null && parent.Name=="cache-tests" && Guid.TryParseExact(Path.GetFileName(root),"N",out id) && Directory.Exists(root))
                Directory.Delete(root,true);
        }
    }
}
