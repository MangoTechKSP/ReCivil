using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Batch {
        // Static near geometry. The shader handles the flash separately, so
        // a dark lens still has a weather cover, socket and mounting stem.
        internal void RoofFixture(){
            const int sides=10;
            int baseCentre=V.Count,first=baseCentre+1;
            Add(Vector3.down*.695f,Vector3.down,0,0,0x343738,0);
            void Ring(float y,float radius,int tint,float slope=0){
                int start=V.Count;
                var axis=Vector3.up*y;
                float horizontal=Mathf.Sqrt(1-slope*slope);
                for(int j=0;j<sides;j++){
                    float angle=j*(2*Mathf.PI/sides);
                    var radial=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                    Add(axis+radial*radius,radial*horizontal+Vector3.up*slope,0,0,tint,0);
                    int a=start+j,b=start+(j+1)%sides;
                    if(start==first){
                        indices.Add(baseCentre);indices.Add(a);indices.Add(b);
                        continue;
                    }
                    indices.Add(a-sides);indices.Add(a);indices.Add(b-sides);
                    indices.Add(b-sides);indices.Add(a);indices.Add(b);
                }
            }
            // At the roof corner the underside of the shoe can be visible.
            // Narrow the socket below the lens to leave a clear sightline
            // to the aperture from up to 60 degrees below horizontal.
            Ring(-.695f,.101f,0x42464a,-.68f);
            Ring(-.667f,.101f,0x535d64);
            Ring(-.658f,.095f,0xa6a8a7,.87f);
            Ring(-.649f,.037f,0x879295,.76f);
            Ring(-.607f,.031f,0x494f53,.22f);
            Ring(-.602f,.019f,0x9ca4aa,.48f);
            Ring(-.092f,.019f,0x84929c);
            Ring(-.074f,.025f,0x303840,-.26f);
            Ring(-.052f,.027f,0x636b6e);
            Ring(-.039f,.039f,0x8f9698,-.45f);
            Ring(-.031f,.039f,0x422728);
            Ring(-.026f,.036f,0xa42216,.12f);
            Ring(.019f,.036f,0xd43d29,.09f);
            Ring(.026f,.038f,0x611915,-.12f);
            Ring(.031f,.038f,0x444a50);
            Ring(.041f,.030f,0xa6b1b7,.76f);
            int top=V.Count;
            Add(Vector3.up*.052f,Vector3.up,0,0,0xb1b1ae,0);
            for(int j=0;j<sides;j++){
                indices.Add(top);indices.Add(top-sides+(j+1)%sides);indices.Add(top-sides+j);
            }
        }
    }

    public sealed partial class Landmark {
        // On the two open-ended posts the low-detail shaft is thicker.
        // Taper to the visible collar and close the joint under the light.
        void BeaconPost(Vector3 foot,Vector3 tip,float lower,float upper,float collar,int sides,int ink){
            var axis=(tip-foot).normalized;
            var u=Vector3.Cross(axis,Vector3.right).normalized;
            var v=Vector3.Cross(axis,u);
            var a=u;
            for(int i=1;i<=sides;i++){
                float angle=i*(2*Mathf.PI/sides);
                var b=i==sides?u:u*Mathf.Cos(angle)+v*Mathf.Sin(angle);
                Quad(foot+a*lower,foot+b*lower,tip+b*upper,tip+a*upper,ink);
                m.Tri(World(tip),World(tip+a*collar),World(tip+b*collar),ink);
                a=b;
            }
        }

        // Closed unlit hardware. The normal obstruction circuit supplies
        // the flash and the same optical centre at both detail levels.
        void CrestBeacon(Vector3 seat,float rise,int depth=1){
            int n=far?4:8;
            float y=seat.y+rise;
            var ring=Ring(n,.14f,seat.y-.10f,0,1,seat.x,seat.z);
            var basePoint=World(seat-Vector3.up*.10f);
            for(int i=0;i<n;i++)m.Tri(basePoint,World(ring[(i+1)%n]),World(ring[i]),0x42494e);
            void Sleeve(float top,float radius,int tint,bool close=false){
                var next=Ring(n,radius,top,0,1,seat.x,seat.z);
                Loft(ring,next,tint,0,close);
                ring=next;
            }
            if(!far){
                Sleeve(seat.y+.042f,.14f,0x586067);
                Sleeve(seat.y+.073f,.059f,0xa2adb2);
                Sleeve(y-.12f,.052f,0x738087);
                Sleeve(y-.096f,.106f,0x42494e);
            }
            Sleeve(y-.073f,.102f,0x8d9699);
            Sleeve(y+.067f,.102f,0x71221d);
            if(!far)Sleeve(y+.083f,.109f,0x3f4447);
            Sleeve(y+.109f,.078f,0x9da9ac,true);
            m.ObstructionHead(World(V(seat.x,y,seat.z)),depth);
        }
    }


    public sealed partial class District {
        // Keep visual apertures out of site reservations, contact and debris.
        // Register snapshots those meshes before this pass runs on the tile worker.
        static Vector3? TowerLights(Structure part,Mark mark,float ground){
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
                return null;
            }
            if(mark.Height<100)return null;
            // Never infer a modern installation on historic monuments, wheels,
            // or bridge and temple outlines just from their bounding height.
            switch(mark.Id){
                case "Khufu":case "Khafre":case "Obelisk":case "Clock":case "Eye":case "Atomium":
                case "Gateway":case "Liberty":case "BrooklynBridge":case "Sagrada":case "Florence":
                case "Cologne":case "StPauls":case "Campanile":case "Monas":case "HassanII":
                case "Maqam":case "Shwedagon":case "StPatrickNY":case "NotreDameParis":
                case "SingaporeFlyer":case "MilanDuomo":case "Potala":return null;
            }
            var crest=CrownLight(far,ground,phase);
            // Authored lanterns already include their hardware. Return a
            // mount only for a generic light on an occupied near mesh.
            var seat=CrownLight(part.Near,ground,phase,crest);
            return seat.HasValue ? seat.Value+Vector3.up*.68f : (Vector3?)null;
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
            m.Flash(point+Vector3.up*.68f,phase,-1);
            return point;
        }

        // Only the ordinary roof batches participate. Resolve overlaps after
        // the upper parcels have been added, using the same lots at both LODs.
        // Only the centres and owner IDs vary. Keep small local groups on
        // the worker so the renderer can reject entire streets at once.
        internal sealed class MountGroup {
            internal readonly List<Vector4> Seats=new List<Vector4>();
            internal Vector3 Low,High;
            internal void Add(Vector3 p,int key){
                if(Seats.Count==0)Low=High=p;
                else {Low=Vector3.Min(Low,p);High=Vector3.Max(High,p);}
                Seats.Add(new Vector4(p.x,p.y,p.z,key));
            }
            internal bool Near(Vector3 eye,float range){
                return eye.x>=Low.x-range && eye.x<=High.x+range &&
                    eye.z>=Low.z-range && eye.z<=High.z+range &&
                    eye.y>=Low.y-range && eye.y<=High.y+range;
            }
            internal static bool Visible(Vector4 seat,Vector3 eye,float square,byte[] hidden){
                return (new Vector3(seat.x,seat.y,seat.z)-eye).sqrMagnitude<square &&
                    (hidden==null || hidden[(int)seat.w]==0);
            }
        }
        internal Dictionary<int,MountGroup> Mounts;
        void AddMount(Vector3 p,int key){
            if(Mounts==null)Mounts=new Dictionary<int,MountGroup>();
            int cell=(Mathf.FloorToInt(p.x/160)<<16) | (Mathf.FloorToInt(p.z/160)&65535);
            if(!Mounts.TryGetValue(cell,out var group))Mounts.Add(cell,group=new MountGroup());
            group.Add(p,key);
        }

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
            var used=new Dictionary<Vector3,int>();
            // An unmovable shared corner needs one clock for both complete roofs.
            // Link only exact final positions. Keep lot keys and damage independent.
            Dictionary<int,int> clocks=null;
            int Root(int i){
                while(clocks.TryGetValue(i,out int next))i=next;
                return i;
            }
            int Clock(int first){
                int phase=Mathf.RoundToInt(m.FacadeUV(first).x*.25f);
                var lot=Housing.All[(int)m.SurfaceSeed(first)-1];
                float edge=G.Size*.5f-.01f;
                foreach(var p in lot.Rings[0])
                    if(Mathf.Abs(p.x)>=edge || Mathf.Abs(p.y)>=edge)return phase;
                return 64+phase;
            }
            void Link(int a,int b){
                if(clocks==null)clocks=new Dictionary<int,int>();
                a=Root(a);b=Root(b);
                if(a==b)return;
                // A clipped roof keeps its neighbour's clock. Do not merge two
                // incompatible seams. Otherwise prefer the lower existing phase.
                int x=Clock(a),y=Clock(b);
                if(x<64 && y<64 && x!=y)return;
                if(x<=y)clocks[b]=a;else clocks[a]=b;
            }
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
                    if(!used.ContainsKey(old) && !Covered(key,old,false)){used.Add(old,first);continue;}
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
                            if(!clear || used.ContainsKey(p) || Covered(key,p,true))continue;
                            best=sq;target=p;
                        }
                        a=b;
                    }
                    if(best<16*16){
                        var delta=target-old;
                        for(int k=i;k<i+4;k++)m.V[k]+=delta;
                    }
                    var seat=Centre(i);
                    if(used.TryGetValue(seat,out int other))Link(other,first);
                    else used.Add(seat,first);
                }
                if(!G.Distant && G.Complexity>=2)
                    for(int i=first;i<end;i+=4)AddMount(Centre(i),key);
            }
            if(clocks!=null)foreach(var pair in clocks){
                int first=pair.Key;
                float shift=m.FacadeUV(Root(pair.Value)).x-m.FacadeUV(first).x;
                if(shift==0)continue;
                float key=m.SurfaceSeed(first);
                for(int i=first;i<m.V.Count && m.Surface(i)==Batch.BeaconStyle && m.SurfaceSeed(i)==key;i++){
                    var uv=m.FacadeUV(i);
                    m.SetFacadeUV(i,uv.x+shift,uv.y);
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
            // Offset cuts by one sixteenth of a band away from the
            // tile centre. This keeps adjacent wings together when their
            // shared return sits just short of a regular grid division.
            int span=a+b;
            int station=(span+(span<0?-128:128))>>11;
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
            // Depth -1 selects the compact aperture at close range.
            m.Flash(Batch.P(a,y),phase,-1);
            bool useB=(b-a).sqrMagnitude>=gap;
            if(useB)m.Flash(Batch.P(b,y),phase,-1);
            bool useC=(c-a).sqrMagnitude>=gap && (!useB || (c-b).sqrMagnitude>=gap);
            if(useC)m.Flash(Batch.P(c,y),phase,-1);
            if((d-a).sqrMagnitude>=gap && (!useB || (d-b).sqrMagnitude>=gap) &&
               (!useC || (d-c).sqrMagnitude>=gap))m.Flash(Batch.P(d,y),phase,-1);
        }
    }
}
