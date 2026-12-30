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
                bool white=mark.Id=="WTC" || mark.Id=="Burj";
                if(far.Triangles>0)foreach(var p in far.Heads ?? authored)far.Flash(p.Centre,phase,p.Depth,white);
                if(part.Near.Triangles>0)foreach(var p in part.Near.Heads ?? authored)part.Near.Flash(p.Centre,phase,p.Depth,white);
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
            var crest=CrownLight(far,ground,phase);
            CrownLight(part.Near,ground,phase,crest);
        }

        static Vector3? CrownLight(Batch m,float ground,int phase,Vector3? crest=null){
            if(m.V.Count==0)return null;
            var point=m.V[0];
            for(int i=1;i<m.V.Count;i++)if(m.V[i].y>point.y)point=m.V[i];
            if(!(point.y-ground>=95))return null;
            // Extra trim can move the highest vertex to the opposite end of
            // a roof. Keep the far seat only where the near mesh supports it.
            if(crest.HasValue && (point-crest.Value).sqrMagnitude>.25f &&
                Mathf.Abs(point.y-crest.Value.y)<.25f){
                float baseY=point.y-.24f,best=.12f*.12f;
                for(int i=0;i<m.Triangles;i++){
                    var face=new LandmarkShell.Face{A=m.V[m.Index(3*i)],
                        B=m.V[m.Index(3*i+1)],C=m.V[m.Index(3*i+2)]};
                    if(face.High<baseY)continue;
                    var seat=LandmarkShell.Nearest(crest.Value,face);
                    float gap=(seat-crest.Value).sqrMagnitude;
                    if(seat.y<baseY || !(gap<best))continue;
                    point=seat;best=gap;
                    if(best<1e-8f)break;
                }
            }
            m.Flash(point+Vector3.up*.25f,phase);
            return point;
        }

        // Only the ordinary roof batches participate. Resolve overlaps after
        // the upper parcels have been added, using the same lots at both LODs.
        List<int> roofGroups;
        void SeatRoofLights(){
            var groups=roofGroups;
            roofGroups=null;
            var m=Buildings;
            if(groups==null || groups.Count==0 || m==null || Housing?.All==null)return;
            bool Valid(Lot lot){
                if(lot==null || lot.Shell!=null || lot.Rings==null || lot.Rings.Length==0)return false;
                foreach(var ring in lot.Rings)if(ring==null || ring.Length<3)return false;
                return true;
            }
            var nearby=new List<Lot>();
            var used=new HashSet<Vector3>();
            Vector3 Centre(int i)=>(m.V[i]+m.V[i+2])*.5f;
            bool Covered(int id,Vector3 p,bool margin){
                nearby.Clear();
                Housing.Nearby(p,margin?1f:0,true,nearby);
                foreach(var lot in nearby){
                    if(lot.Id==id)continue;
                    if(!Valid(lot)){if(margin)return true;continue;}
                    if(margin){
                        if(lot.InRange(p,1f,out _))return true;
                    }else if(lot.Top>p.y+.25f && lot.Floor<p.y-.25f &&
                        lot.Contains(new Vector2(p.x,p.z)))return true;
                }
                return false;
            }
            foreach(int first in groups){
                if(first<0 || first>m.V.Count-4)continue;
                float seed=m.SurfaceSeed(first);
                if(!(seed>=1 && seed<=Housing.All.Count))continue;
                int key=(int)seed,end=first;
                var owner=Housing.All[key-1];
                if(seed!=key || !Valid(owner) || owner.Id!=key)continue;
                while(end<=m.V.Count-4 && m.Surface(end)==Batch.BeaconStyle && m.SurfaceSeed(end)==key)end+=4;
                for(int i=first;i<end;i+=4){
                    var old=Centre(i);
                    if(!used.Contains(old) && !Covered(key,old,false)){used.Add(old);continue;}
                    // Stay within one normal spacing of the original seat,
                    // on a real exterior edge and clear of all other heads.
                    float best=16*16;
                    var target=old;
                    var ring=owner.Rings[0];
                    var a=ring[ring.Length-1];
                    foreach(var b in ring){
                        for(int k=1;k<=4;k++){
                            var p=Batch.P(Vector2.Lerp(a,b,.25f*k),old.y);
                            float sq=(p-old).sqrMagnitude;
                            if(sq<1 || sq>=best)continue;
                            bool clear=true;
                            for(int j=first;j<end;j+=4)if(j!=i && (Centre(j)-p).sqrMagnitude<16*16){clear=false;break;}
                            if(!clear || used.Contains(p) || Covered(key,p,true))continue;
                            best=sq;target=p;
                        }
                        a=b;
                    }
                    if(best<16*16){
                        var delta=target-old;
                        for(int k=i;k<i+4;k++)m.V[k]+=delta;
                    }
                    used.Add(Centre(i));
                }
            }
        }

        // Matched halves of a clipped high-rise need one clock. The source
        // tile buffers can differ, but both share the cut through the roof.
        // Leave interior roofs, tile corners and point contacts unchanged.
        static int BorderPhase(List<Vector2> ring,Vector2 min,Vector2 max,float size,float height){
            float edge=size*.5f-.01f;
            int sides=(min.x<=-edge?1:0)+(max.x>=edge?1:0)+(min.y<=-edge?1:0)+(max.y>=edge?1:0);
            if(sides!=1)return -1;
            bool vertical=min.x<=-edge || max.x>=edge;
            float low=float.MaxValue,high=float.MinValue;
            foreach(var p in ring){
                if(Mathf.Abs(vertical?p.x:p.y)<edge)continue;
                float t=vertical?p.y:p.x;
                low=Mathf.Min(low,t);high=Mathf.Max(high,t);
            }
            if(!(high>low+.01f))return -1;
            // Adjacent rows have different widths in metres. Snap both
            // endpoints first so opposite sides agree at half-cell ties.
            int a=Mathf.RoundToInt(low*32768/size),b=Mathf.RoundToInt(high*32768/size);
            // Use 32 bands along the edge so a multipart cut or a slightly
            // different vector simplification need not change the clock.
            int station=(a+b)>>11;
            return (station*13 ^ Mathf.RoundToInt(height*2)*7 ^ (vertical?0:21))&63;
        }

        internal static void RoofLights(Batch m,List<Vector2> ring,float top){
            EmitRoofLights(m,ring,top,-1);
        }
        static void EmitRoofLights(Batch m,List<Vector2> ring,float top,int phase){
            // The exterior vertices sit on the real wall, including concave
            // footprints. Keep the phase independent of load order and LOD.
            var a=ring[0];var b=a;var c=a;var d=a;
            foreach(var p in ring){
                if(p.x+p.y<a.x+a.y)a=p;
                if(p.x+p.y>b.x+b.y)b=p;
                if(p.x-p.y<c.x-c.y)c=p;
                if(p.x-p.y>d.x-d.y)d=p;
            }
            if(phase<0)phase=(Mathf.RoundToInt(a.x*7)^Mathf.RoundToInt(a.y*13))&63;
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
