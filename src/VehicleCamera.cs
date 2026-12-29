using System;
using System.Reflection;

namespace ReCivil {
    // Bind once per flight. The vehicle plugin is optional and owns its camera.
    internal sealed class VehicleCamera {
        readonly Func<bool> available,active;
        const BindingFlags PublicStatic=BindingFlags.Public|BindingFlags.Static;
        internal VehicleCamera(Type type){
            if(type==null)return;
            available=Getter(type,"Available");
            active=Getter(type,"CabinActive");
        }
        static Func<bool> Getter(Type type,string key){
            var method=type.GetProperty(key,PublicStatic)?.GetGetMethod() ??
                type.GetMethod(key,PublicStatic,null,Type.EmptyTypes,null);
            if(method!=null && method.ReturnType==typeof(bool) && method.GetParameters().Length==0 && !method.ContainsGenericParameters)
                return (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),method);
            var field=type.GetField(key,PublicStatic);
            if(field!=null && field.FieldType==typeof(bool))return ()=> (bool)field.GetValue(null);
            return null;
        }
        internal bool Active{
            get{
                try{return active!=null && (available==null || available()) && active();}
                catch(Exception){return true;} // A broken camera owner cannot authorize a transfer.
            }
        }
    }
}
