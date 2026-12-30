using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class District {
        // Keep visual apertures out of site reservations, contact and debris.
        // Register snapshots those meshes before this pass runs on the tile worker.
        static void TowerLights(Structure part,Mark mark,float ground){
            var far=part.Far;
            int phase=17;
            foreach(char c in mark.Id)phase=(phase*31+c)&63;
            // RCM1 stores mesh attributes only. Its procedural distance model
            // still supplies the authored fixtures for the packed near model.
            var authored=far.Heads ?? part.Near.Heads;
            if(authored!=null){
                if(far.Triangles>0)foreach(var p in far.Heads ?? authored)far.Flash(p.Centre,phase,p.Depth);
                if(part.Near.Triangles>0)foreach(var p in part.Near.Heads ?? authored)part.Near.Flash(p.Centre,phase,p.Depth);
                return;
            }
            if(mark.Height<100)return;
            // Never infer a modern installation on historic monuments, wheels,
            // or bridge and temple outlines just from their bounding height.
            switch(mark.Id){
                case "Khufu":case "Khafre":case "Obelisk":case "Clock":case "Eye":case "Atomium":
                case "Gateway":case "Liberty":case "BrooklynBridge":case "Sagrada":case "Florence":
                case "Cologne":case "StPauls":case "Campanile":case "Monas":case "HassanII":
                case "Maqam":case "Shwedagon":case "StPatrickNY":case "NotreDameParis":
                case "SingaporeFlyer":case "MilanDuomo":case "Potala":return;
            }
            CrownLight(far,ground,phase);
            CrownLight(part.Near,ground,phase);
        }

        static void CrownLight(Batch m,float ground,int phase){
            // Use an actual vertex on the highest occupied roof. A bounding
            // box centre may fall in a courtyard or between unrelated towers.
            if(m.V.Count==0)return;
            var point=m.V[0];
            for(int i=1;i<m.V.Count;i++)if(m.V[i].y>point.y)point=m.V[i];
            if(point.y-ground>=95)m.Flash(point+Vector3.up*.25f,phase);
        }

        internal static void RoofLights(Batch m,List<Vector2> ring,float top){
            // The exterior vertices sit on the real wall, including concave
            // footprints. Keep the phase independent of load order and LOD.
            var a=ring[0];var b=a;var c=a;var d=a;
            foreach(var p in ring){
                if(p.x+p.y<a.x+a.y)a=p;
                if(p.x+p.y>b.x+b.y)b=p;
                if(p.x-p.y<c.x-c.y)c=p;
                if(p.x-p.y>d.x-d.y)d=p;
            }
            int phase=(Mathf.RoundToInt(a.x*7)^Mathf.RoundToInt(a.y*13))&63;
            const float gap=16*16;
            float y=top+.68f;
            m.Flash(Batch.P(a,y),phase);
            bool useB=(b-a).sqrMagnitude>=gap;
            if(useB)m.Flash(Batch.P(b,y),phase);
            bool useC=(c-a).sqrMagnitude>=gap && (!useB || (c-b).sqrMagnitude>=gap);
            if(useC)m.Flash(Batch.P(c,y),phase);
            if((d-a).sqrMagnitude>=gap && (!useB || (d-b).sqrMagnitude>=gap) &&
               (!useC || (d-c).sqrMagnitude>=gap))m.Flash(Batch.P(d,y),phase);
        }
    }
}
