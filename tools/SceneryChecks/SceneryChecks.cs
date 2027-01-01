using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace ReCivil {
    internal static class SceneryChecks {
        static int Main(string[] args){
            AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{
                foreach(string folder in args){
                    var path=Path.Combine(folder,new AssemblyName(e.Name).Name+".dll");
                    if(File.Exists(path))return Assembly.LoadFrom(path);
                }
                return null;
            };
            try{Run(args[2]);return 0;}
            catch(Exception e){Console.WriteLine(e);return 1;}
        }
        [MethodImpl(MethodImplOptions.NoInlining)]
        static void Run(string data){
            RoadChecks.Run();
            Console.WriteLine("PASS bridge deck, lower road, path, lamp ownership, replay and repair");
            ActorImpactChecks.Run();
            Console.WriteLine("PASS swept actor contact, resistance and serial protection");
            LodContacts.Check();
            Console.WriteLine("PASS near and distant power, glazing, missing contacts and collapse");
            Destruction.CheckArmory();
            ForestChecks.Run(data);
        }
    }
}
