using System;
using System.Threading.Tasks;

namespace ReCivil {
    // One reader per editor. The worker only sees immutable file inputs.
    // The editor owns the completion callback and consumes it on Update.
    internal sealed class SiteValidation {
        Task<Exception> reader;
        Action commit;
        internal bool Active=>commit!=null;

        internal bool Start(string path,float scale,Action<string,float> validate,Action apply){
            // A cancelled scan may still be releasing a large temporary buffer.
            if(Active || (reader!=null && !reader.IsCompleted))return false;
            if(apply==null)throw new ArgumentNullException(nameof(apply));
            reader=Task.Run<Exception>(()=>{
                try{validate(path,scale);return null;}
                catch(Exception ex){return ex.GetBaseException();}
            });
            commit=apply;
            return true;
        }

        internal bool Cancel(){
            bool pending=Active;
            commit=null;
            return pending;
        }

        internal bool Poll(out Exception error){
            error=null;
            if(!Active || !reader.IsCompleted)return false;
            var apply=commit;
            error=reader.Result;
            commit=null;
            reader=null;
            if(error==null)apply();
            return true;
        }
    }
}
