using System;
namespace ReCivil {
    static class VehicleChecks {
        static class Bridge {
            public static bool Available {get;set;}
            public static bool CabinActive {get;set;}
        }
        static class Methods {
            public static bool Available()=>true;
            public static bool CabinActive()=>true;
        }
        static class Unavailable {
            public static bool Available=false;
            public static bool CabinActive()=>throw new Exception("Unavailable plugin queried");
        }
        static class Fault {public static bool CabinActive=>throw new Exception("Camera error");}
        static class Legacy {public static bool CabinActive=true;}
        static class Wrong {public static int CabinActive=>1;}
        internal static void Run(){
            BindingChecks.Run();
            var c=new VehicleCamera(typeof(Bridge));
            Bridge.Available=false;Bridge.CabinActive=true;
            if(c.Active || new VehicleCamera(null).Active || new VehicleCamera(typeof(Unavailable)).Active ||
                new VehicleCamera(typeof(Wrong)).Active)throw new Exception("Vehicle integration fallback");
            Bridge.Available=true;
            if(!c.Active || !new VehicleCamera(typeof(Methods)).Active || !new VehicleCamera(typeof(Legacy)).Active ||
               !new VehicleCamera(typeof(Fault)).Active)throw new Exception("Camera owner ignored");
            Bridge.CabinActive=false;
            if(c.Active)throw new Exception("Camera state cached across frames");
            Console.WriteLine("PASS optional vehicle camera absent, unavailable, active, returned and faulted");
        }
    }
}
