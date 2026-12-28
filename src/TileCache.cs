using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ReCivil
{
    // Only canonical z14 filenames in PluginData/Cache are managed. LastWriteTimeUtc
    // persists LRU order across flights. All file I/O runs on workers, never in GUI getters.
    internal sealed class TileCache
    {
        sealed class Entry
        {
            public string Id;
            public long Bytes;
            public LinkedListNode<Entry> Order;
        }
        internal const int MaxTileBytes=12000000;
        readonly string folder;
        readonly object disk=new object();
        readonly LinkedList<Entry> lru=new LinkedList<Entry>();
        readonly Dictionary<string,Entry> files=new Dictionary<string,Entry>();
        volatile int tiles;
        long capacity=8192; // MiB. Zero selects no quota.
        volatile Func<string> error;
        static Func<string> Message(string key,params object[] args)=>()=>Texts.T(key,args);
        long bytes;
        int started,scheduled;
        bool scanned;

        public TileCache(string folder){this.folder=folder;}
        public string Error=>error?.Invoke()??"";
        public long Bytes {get{Start();return Interlocked.Read(ref bytes);}}
        public int Count {get{Start();return tiles;}}
        public long CapacityMiB {
            get=>Interlocked.Read(ref capacity);
            set {
                if(value<0)throw new ArgumentOutOfRangeException(nameof(value));
                if(Interlocked.Exchange(ref capacity,value)==value){Start();return;}
                Schedule();
            }
        }

        // Coalesce rapid size changes. Lock contention in the file index must not stall KSP.
        void Start(){if(Interlocked.CompareExchange(ref started,1,0)==0)Schedule();}
        void Schedule(){
            Interlocked.Exchange(ref started,1);
            if(Interlocked.Exchange(ref scheduled,1)!=0)return;
            Task.Run(()=>{
                lock(disk){
                    Interlocked.Exchange(ref scheduled,0);
                    if(Index())Trim(0,null);
                }
            });
        }
        static bool Managed(string id){
            if(id.StartsWith("roof-",StringComparison.Ordinal))id=id.Substring(5);
            int split=id.IndexOf('-'),x,y;
            return split>0 && split<=5 && id.Length<=11 &&
                int.TryParse(id.Substring(0,split),NumberStyles.None,CultureInfo.InvariantCulture,out x) &&
                int.TryParse(id.Substring(split+1),NumberStyles.None,CultureInfo.InvariantCulture,out y) &&
                x<Grid.N && y<Grid.N && id==x+"-"+y;
        }
        static bool DiskError(Exception e)=>e is IOException || e is UnauthorizedAccessException ||
            e is System.Security.SecurityException || e is NotSupportedException;
        void Report(Exception e){error=Message("status.cacheError",e.GetBaseException().Message);}
        string PathOf(string id)=>Path.Combine(folder,id+".pbf");

        bool Index(){
            if(scanned)return true;
            Interlocked.Exchange(ref started,1);
            try{
                if(Directory.Exists(folder)){
                    var dir=new DirectoryInfo(folder);
                    var entries=dir.GetFiles().Where(f=>(f.Attributes&FileAttributes.ReparsePoint)==0);
                    foreach(var file in entries.OrderBy(f=>f.LastWriteTimeUtc).ThenBy(f=>f.Name,StringComparer.Ordinal)){
                        if(file.Extension==".pbf"){
                            string id=Path.GetFileNameWithoutExtension(file.Name);
                            if(Managed(id))Put(id,file.Length);
                        }else if(file.Extension==".rcpart"){
                            // Only discard our own interrupted write, never arbitrary temporary files.
                            var parts=file.Name.Split('.');
                            if(parts.Length==3 && Managed(parts[0]) && Guid.TryParseExact(parts[1],"N",out _) &&
                                file.LastWriteTimeUtc<DateTime.UtcNow.AddMinutes(-10)){
                                try{file.Delete();}catch(Exception ex)when(DiskError(ex)){Report(ex);}
                            }
                        }
                    }
                }
                scanned=true;
                Trim(0,null);
                return true;
            }catch(Exception ex)when(DiskError(ex)){
                Report(ex);
                files.Clear();lru.Clear();Interlocked.Exchange(ref bytes,0);tiles=0;
                return false;
            }
        }
        void Put(string id,long size){
            Entry current;
            if(files.TryGetValue(id,out current))Forget(current);
            var item=new Entry{Id=id,Bytes=size};
            item.Order=lru.AddLast(item);files[id]=item;
            Interlocked.Add(ref bytes,size);tiles=files.Count;
        }
        void Forget(Entry item){
            files.Remove(item.Id);lru.Remove(item.Order);
            Interlocked.Add(ref bytes,-item.Bytes);tiles=files.Count;
        }
        bool Trim(long extra,Entry keep){
            long quota=CapacityMiB;
            if(quota==0 || quota>=long.MaxValue/1048576L)return true;
            long limit=quota*1048576L;
            if(extra+(keep?.Bytes??0)>limit){error=Message("status.tooBig");return false;}
            var node=lru.First;
            while(bytes+extra>limit && node!=null){
                Entry victim=node.Value;node=node.Next;
                if(victim==keep)continue;
                try{File.Delete(PathOf(victim.Id));Forget(victim);}
                catch(Exception ex)when(DiskError(ex)){Report(ex);}
            }
            if(bytes+extra<=limit)return true;
            error=Message("status.full");
            return false;
        }
        public bool Contains(string id){
            lock(disk)return Index() && files.ContainsKey(id) && File.Exists(PathOf(id));
        }
        public byte[] Read(string id){
            lock(disk){
                Entry entry;
                if(!Index() || !files.TryGetValue(id,out entry))return null;
                string path=PathOf(id);
                try{
                    var info=new FileInfo(path);
                    if(!info.Exists){Forget(entry);return null;}
                    if(info.Length>MaxTileBytes || info.Length==0){
                        error=Message("status.size",id);return null;
                    }
                    var data=File.ReadAllBytes(path);
                    if(entry.Bytes!=data.Length)Put(id,data.Length);
                    else if(entry.Order!=lru.Last){lru.Remove(entry.Order);lru.AddLast(entry.Order);}
                    try{File.SetLastWriteTimeUtc(path,DateTime.UtcNow);}
                    catch(Exception ex)when(DiskError(ex)){Report(ex);}
                    return data;
                }catch(Exception ex)when(DiskError(ex)){Report(ex);return null;}
            }
        }

        // Only parsed tiles may be committed. The staging file and destination share
        // a directory so a power loss can't expose a partially written tile.
        public bool Store(string id,byte[] raw){
            if(!Managed(id) || raw.Length==0 || raw.Length>MaxTileBytes)throw new InvalidDataException(Texts.T("status.invalid"));
            lock(disk){
                if(!Index())return false;
                Entry old;
                files.TryGetValue(id,out old);
                string path=PathOf(id),part=Path.Combine(folder,id+"."+Guid.NewGuid().ToString("N")+".rcpart");
                try{
                    Directory.CreateDirectory(folder);
                    var drive=new DriveInfo(Path.GetPathRoot(Path.GetFullPath(folder)));
                    if(drive.AvailableFreeSpace<raw.LongLength+64L*1024*1024){
                        error=Message("status.disk");return false;
                    }
                    if(!Trim(raw.LongLength-(old?.Bytes??0),old))return false;
                    using(var output=new FileStream(part,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                        output.Write(raw,0,raw.Length);output.Flush(true);
                    }
                    if(File.Exists(path))File.Replace(part,path,null);
                    else File.Move(part,path);
                    Put(id,raw.Length);error=null;
                    return true;
                }catch(Exception ex)when(DiskError(ex)){Report(ex);return false;}
                finally{
                    if(File.Exists(part))try{File.Delete(part);}catch(Exception ex)when(DiskError(ex)){Report(ex);}
                }
            }
        }
    }
}
