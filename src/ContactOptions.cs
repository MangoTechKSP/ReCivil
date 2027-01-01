namespace ReCivil {
    // Only the Flight window writes these preferences. They are sampled by
    // the damage paths on the main thread, never by the tile builders.
    internal static class ContactOptions {
        internal const int Buildings=1,Trees=2,ResistStructures=4,ResistTrees=8,ResistRoads=16,ResistVehicles=32;
        internal const int Mask=Buildings|Trees|ResistStructures|ResistTrees|ResistRoads|ResistVehicles;
        static int current;
        internal static int Flags {
            get=>current;
            set=>current=value<0 || value>Mask?0:value;
        }
        internal static bool SolidBuildings=>(current&Buildings)!=0;
        internal static bool SolidTrees=>(current&Trees)!=0;
        internal static bool StrongBuildings=>(current&ResistStructures)!=0;
        internal static bool StrongTrees=>(current&ResistTrees)!=0;
        internal static bool StrongRoads=>(current&ResistRoads)!=0;
        internal static bool StrongVehicles=>(current&ResistVehicles)!=0;

        // Keep HP and already recorded damage stable across mode changes.
        // Filter after incidence and leverage, before any hit is recorded.
        internal static float StructuralWork(float applied,float capacity){
            if(!StrongBuildings)return applied;
            float threshold=System.Math.Min(400f,System.Math.Max(20f,.032f*capacity));
            return applied<=threshold?0:(applied-threshold)*.25f;
        }
    }
}
