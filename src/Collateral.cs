using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    internal sealed partial class Destruction {
        struct Fall {
            internal Area Area;
            internal Lot Source;
            internal Vector3 Heading;
            internal float Due;
        }
        struct Neighbour {
            internal Area Area;
            internal Lot Lot;
            internal Vector3 Point,Speed;
            internal float Damage,Rank;
        }
        // Scratch lists are shared between bursts. Never retain transforms in
        // world coordinates across a floating origin shift or a tile unload.
        readonly List<Fall> falls=new List<Fall>();
        readonly List<Lot> nearbyLots=new List<Lot>(64);
        readonly List<Neighbour> exposed=new List<Neighbour>(32);
        // An elevated crown can be well above the street-level debris wave.
        // Accept only a local, low cap with one unambiguous supporting volume.
        static bool LosesRoofSupport(Housing housing,Lot source,Lot cap,float half,List<Lot> supports){
            if(cap==source || cap.Shell!=null || cap.Floor<=Mathf.Max(source.Floor+.5f,cap.Base+.75f) ||
                cap.Floor>source.Top+.75f || cap.Top<=source.Top || cap.Top>source.Top+2 ||
                cap.Min.x<=-half || cap.Min.y<=-half || cap.Max.x>=half || cap.Max.y>=half ||
                !cap.Contains(cap.Centre) || !source.Contains(cap.Centre))return false;
            // Constrain the projection to the supporting slab, allowing a
            // small projecting eave. A bridge can have support in another tile.
            if(cap.Min.x<source.Min.x-2 || cap.Min.y<source.Min.y-2 ||
                cap.Max.x>source.Max.x+2 || cap.Max.y>source.Max.y+2)return false;
            supports.Clear();
            housing.Nearby(Batch.P(cap.Centre,cap.Floor),.5f*(cap.Max-cap.Min).magnitude+.8f,true,supports);
            foreach(var lot in supports){
                if(lot==source || lot==cap || lot.Floor>=cap.Floor-.5f || lot.Top<cap.Floor-.75f)continue;
                if(lot.Max.x>=cap.Min.x && lot.Min.x<=cap.Max.x &&
                    lot.Max.y>=cap.Min.y && lot.Min.y<=cap.Max.y)return false;
            }
            return true;
        }
        void ReleaseRoof(Area area,Lot source){
            var housing=area.Housing;
            nearbyLots.Clear();
            housing.Nearby(Batch.P(source.Centre,source.Top),.5f*(source.Max-source.Min).magnitude+.8f,true,nearbyLots);
            List<Lot> supports=null;
            foreach(var cap in nearbyLots){
                if(cap.Floor<=cap.Base || cap.Top<=source.Top || area.Destroyed.Contains(cap.Stamp))continue;
                if(supports==null)supports=new List<Lot>();
                if(!LosesRoofSupport(housing,source,cap,area.G.Size*.5f-.01f,supports))continue;
                Strike(area,cap,Batch.P(cap.Centre,cap.Floor),Vector3.down*8,
                    StructureHealth.Capacity(cap),Quality==0,true,secondary:true);
            }
            nearbyLots.Clear();
        }

        void ScheduleFall(Area area,Lot lot,Vector3 speed){
            float height=lot.Top-lot.Base;
            if(Ordinary && !area.IsFacility && height>=100 && lot.Shell==null)ReleaseRoof(area,lot);
            if(height<3 || falls.Count>=32)return;
            speed.y=0;
            falls.Add(new Fall{Area=area,Source=lot,Heading=speed.normalized,
                Due=Time.time+Mathf.Clamp(.15f*Mathf.Sqrt(height),.33f,3.5f)});
        }
        void DropFalls(Area area){
            for(int i=falls.Count-1;i>=0;i--)if(falls[i].Area==area)falls.RemoveAt(i);
        }
        void AdvanceFalls(bool lite){
            for(int i=0;i<falls.Count;i++){
                var wave=falls[i];
                if(Time.time<wave.Due)continue;
                falls.RemoveAt(i);
                if(wave.Area.Root && wave.Area.Destroyed.Contains(wave.Source.Stamp))Distribute(wave,lite);
                break;
            }
        }
        void Distribute(Fall wave,bool lite){
            var lot=wave.Source;
            float height=lot.Top-lot.Base,foot=CollapseReach.Foot(lot);
            float limit=foot+CollapseReach.Radius(height);
            var frame=wave.Area.Root.transform;
            var centre=frame.TransformPoint(Batch.P(lot.Centre,lot.Base+Mathf.Min(5,.31f*height)));
            var heading=frame.TransformDirection(wave.Heading);
            const int maxHits=24;
            exposed.Clear();
            for(int i=0;i<AreaCount;i++){
                var area=At(i);
                if(!area.Root || !area.Root.activeInHierarchy || area.Housing.All.Count==0)continue;
                var local=area.Root.transform.worldToLocalMatrix;
                var p=local.MultiplyPoint3x4(centre);
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))>area.Housing.Reach+limit)continue;
                var course=local.MultiplyVector(heading);
                nearbyLots.Clear();area.Housing.Nearby(p,limit,Ordinary,nearbyLots);
                foreach(var other in nearbyLots){
                    if(other==lot || area.Destroyed.Contains(other.Stamp))continue;
                    if(!CollapseReach.Front(other,p,limit,out var hit))continue;
                    var ray=hit-p;
                    float gap=Mathf.Max(0,ray.magnitude-foot);
                    ray.y=0;ray.Normalize();
                    float energy=CollapseReach.Work(height,foot,gap,Vector3.Dot(ray,course));
                    if(energy<6)continue;
                    float rank=energy/Mathf.Sqrt(StructureHealth.Capacity(other));
                    int index=exposed.Count;
                    if(index==maxHits && rank<=exposed[index-1].Rank)continue;
                    while(index>0 && exposed[index-1].Rank<rank)index--;
                    if(exposed.Count==maxHits)exposed.RemoveAt(maxHits-1);
                    exposed.Insert(index,new Neighbour{Area=area,Lot=other,Point=hit,
                        Speed=(ray-Vector3.up*.46f)*Mathf.Clamp(Mathf.Sqrt(9.81f*height),6,60),
                        Rank=rank,Damage=energy});
                }
            }
            for(int i=0;i<exposed.Count;i++){
                var n=exposed[i];
                Strike(n.Area,n.Lot,n.Point,n.Speed,n.Damage,lite,true,secondary:true);
            }
            nearbyLots.Clear();exposed.Clear();
        }
    }
}
