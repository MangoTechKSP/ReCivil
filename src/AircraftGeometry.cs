using System;
using System.Reflection;
using UnityEngine;

namespace ReCivil {
    // Optional read-only queries. Bind on scene entry, never retain a vessel,
    // model transform or world-space door location across frames.
    internal sealed class AircraftGeometry {
        internal struct Envelope {
            internal readonly string Variant;
            internal readonly float Length,Span,Height;
            internal Envelope(string variant,float length,float span,float height){
                Variant=variant;Length=length;Span=span;Height=height;
            }
            // Circumscribe a centred aircraft, allowing three metres of
            // horizontal margin. This is a warning, never a parking clearance.
            internal bool Exceeds(int radius)=>radius>0 &&
                (Height>23 || Math.Sqrt((double)Length*Length+(double)Span*Span)*.5+3>radius);
            internal string Advisory(int radius){
                if(!Known)return "";
                string span=Texts.T("air.estimatedSpan",Span);
                string note=radius>0?Texts.T(Exceeds(radius)?"air.apronTight":"air.apronBound",radius):
                    Texts.T("air.apronUnknown");
                return Variant+"   ·   "+span+"   ·   "+note;
            }
            internal bool Known=>!string.IsNullOrWhiteSpace(Variant) && Length>0 && Span>0 &&
                Height>0 && !float.IsInfinity(Length+Span+Height);
        }
        delegate bool ReadEnvelope(Vessel vessel,out string variant,out float length,out float span,out float height);
        delegate bool ReadDoor(Vessel vessel,string entry,out Vector3 sill,out Vector3 outboard);
        readonly ReadEnvelope envelope;
        readonly ReadDoor door;

        static T Read<T>(Type owner,string name,params Type[] args) where T:class {
            try {
                var method=owner?.GetMethod(name,BindingFlags.Public|BindingFlags.Static,null,args,null);
                if(method==null || method.ContainsGenericParameters || method.ReturnType!=typeof(bool))return null;
                var parameters=method.GetParameters();
                for(int i=0;i<args.Length;i++)if(parameters[i].IsOut!=args[i].IsByRef)return null;
                return Delegate.CreateDelegate(typeof(T),method) as T;
            }catch(Exception){return null;}
        }
        internal AircraftGeometry(Type api){
            var scalar=typeof(float).MakeByRefType();
            var point=typeof(Vector3).MakeByRefType();
            envelope=Read<ReadEnvelope>(api,"TryGetEnvelope",typeof(Vessel),typeof(string).MakeByRefType(),
                                        scalar,scalar,scalar);
            door=Read<ReadDoor>(api,"TryGetDoor",typeof(Vessel),typeof(string),point,point);
        }

        internal bool TryEnvelope(Vessel vessel,out Envelope result){
            result=default;
            if(!vessel || envelope==null)return false;
            try{
                if(!envelope(vessel,out var title,out float length,out float span,out float height))return false;
                var dimensions=new Envelope(title,length,span,height);
                if(!dimensions.Known)return false;
                result=dimensions;
                return true;
            }catch(Exception){return false;}
        }

        internal bool TryDoor(Vessel vessel,string entry,out Vector3 sill,out Vector3 outboard){
            sill=outboard=default;
            if(!vessel || string.IsNullOrWhiteSpace(entry) || door==null)return false;
            try{
                if(!door(vessel,entry,out var p,out var n))return false;
                float norm=n.sqrMagnitude;
                if(!(p.sqrMagnitude<float.PositiveInfinity) || !(norm>.0001f && norm<float.PositiveInfinity))return false;
                sill=p;outboard=n.normalized;
                return true;
            }catch(Exception){return false;}
        }
    }
}
