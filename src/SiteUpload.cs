using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace ReCivil {
    // Imported OBJ sites have no alternate far mesh. Prepare the data on the
    // district worker and publish all the pages together with the district.
    internal sealed class SiteUpload : IDisposable {
        readonly Queue<Batch.Transfer.Prepared> queue=new Queue<Batch.Transfer.Prepared>();
        readonly Dictionary<Batch,Mesh[]> ready=new Dictionary<Batch,Mesh[]>();
        readonly Batch.Transfer transfer=new Batch.Transfer();

        internal static SiteUpload Prepare(District district){
            if(district.G.Sites==null)return null;
            SiteUpload result=null;
            void Include(Batch batch){
                if(batch.V.Count<=Batch.Transfer.PartSize)return;
                if(result==null)result=new SiteUpload();
                result.queue.Enqueue(new Batch.Transfer.Prepared(batch));
            }
            foreach(var part in district.Structures){
                if(part.Far.Triangles!=0)continue;
                Include(part.Near);
                Include(part.Glass);
            }
            return result;
        }

        // The same stopwatch accounts for terrain probes in other jobs.
        internal bool Advance(Stopwatch frame){
            while(queue.Count!=0){
                if(frame.Elapsed.TotalMilliseconds>=1.65)return false;
                var current=queue.Peek();
                if(!transfer.Active)transfer.Begin(current,"ReCivil site");
                var pages=transfer.Step();
                if(pages==null)continue;
                ready.Add(current.Model,pages);
                queue.Dequeue();
            }
            return true;
        }

        internal Mesh[] Take(Batch batch){
            if(!ready.TryGetValue(batch,out var pages))return null;
            ready.Remove(batch);
            return pages;
        }
        public void Dispose(){
            transfer.Cancel();
            foreach(var group in ready.Values)
                foreach(var mesh in group)if(mesh)UnityEngine.Object.Destroy(mesh);
            ready.Clear();
            queue.Clear();
        }
    }
}
