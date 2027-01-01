using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Independent of Housing. Streets are rendered only in the near tile.
    // Preserve normalized damage across a distant tile with no street mesh.
    internal sealed partial class Destruction {
        readonly Dictionary<string,Dictionary<ulong,float>> roadHistory=new Dictionary<string,Dictionary<ulong,float>>();
        readonly HashSet<Area> roadDirty=new HashSet<Area>();
        readonly List<int> roadBlastHits=new List<int>();
        internal bool RoadsEnabled;
        internal bool TryRoadTrace(Area area,Vector3 a,Vector3 b,out float fraction,out int span){
            fraction=2;span=0;
            return area.RoadIndex!=null && area.RoadIndex.Trace(a,b,out fraction,out span);
        }
        internal bool StrikeRoad(Area area,int span,Vector3 point,float hp){
            var roads=area.RoadIndex;
            if(roads==null || span<1 || span>roads.Count || roads.Broken(span) || !(hp>0 && hp<float.PositiveInfinity))return false;
            if(!roadHistory.TryGetValue(area.DamageKey,out var hits)){
                hits=new Dictionary<ulong,float>();roadHistory.Add(area.DamageKey,hits);
            }
            ulong key=roads.Key(span);
            hits.TryGetValue(key,out float before);
            float capacity=roads.Capacity(span)*(ContactOptions.StrongRoads?4f:1f);
            float after=hits[key]=Mathf.Min(1,before+hp/capacity);
            Maximum=capacity;Remaining=capacity*(1-after);
            Target=roads.IsLamp(span)?"Street lamp":"Road";
            if(after>=1){
                roads.Remove(span);roadDirty.Add(area);MeshRevision=unchecked(MeshRevision+1);
            }
            return true;
        }
        internal void RoadBlast(Area area,Vector3 centre,float radius,float hp){
            var roads=area.RoadIndex;
            if(roads==null || !(radius>0 && radius<float.PositiveInfinity && hp>0 && hp<float.PositiveInfinity))return;
            roads.Nearby(centre,radius,roadBlastHits);
            foreach(int span in roadBlastHits){
                var p=roads.Contact(span,centre);
                float gain=Mathf.Clamp01(1-(p-centre).magnitude/radius);
                StrikeRoad(area,span,p,hp*gain*gain);
            }
            roadBlastHits.Clear();
        }
        void RestoreRoads(Area area){
            var roads=area.RoadIndex;
            if(roads==null || !roadHistory.TryGetValue(area.DamageKey,out var hits))return;
            for(int id=1;id<=roads.Count;id++)
                if(hits.TryGetValue(roads.Key(id),out var amount) && amount>=1)roads.Remove(id);
            if(roads.Missing!=null)area.UploadRoadHoles();
        }
        void FlushRoads(){
            if(roadDirty.Count==0)return;
            foreach(var area in roadDirty)if(area.Root)area.UploadRoadHoles();
            roadDirty.Clear();
        }
        // Use the same part-centre samples as the vessel sweep. The normal
        // closing speed protects rolling wheels, takeoff and gentle landings.
        bool RoadImpact(Area area,Matrix4x4 local,Vector3 point,Vector3 delta,Vector3 speed,float energy){
            var index=area.RoadIndex;
            if(!RoadsEnabled || index==null || energy<=24)return false;
            var a=local.MultiplyPoint3x4(point);
            var b=a+local.MultiplyVector(delta);
            float dt=delta.magnitude/Mathf.Max(.01f,speed.magnitude);
            if(dt<=0 || !index.Trace(a,b,out float t,out int id,dt))return false;
            if(!index.IsLamp(id)){
                var normalSpeed=local.MultiplyVector(speed).y;
                energy*=normalSpeed*normalSpeed/Mathf.Max(1,speed.sqrMagnitude);
            }
            return StrikeRoad(area,id,Vector3.Lerp(a,b,t),energy);
        }
    }
    internal sealed partial class Area {
        internal readonly RoadSpans RoadIndex;
        Texture2D roadHoles;
        internal void UploadRoadHoles(){
            if(!roads || RoadIndex==null || RoadIndex.Missing==null)return;
            if(!roadHoles){
                roadHoles=new Texture2D(256,RoadIndex.Rows,TextureFormat.R8,false,true){filterMode=FilterMode.Point};
                var props=new MaterialPropertyBlock();
                props.SetFloat("_HasDamage",3);props.SetTexture("_Missing",roadHoles);
                props.SetFloat("_RoadRows",RoadIndex.Rows);
                roads.SetPropertyBlock(props);
            }
            roadHoles.LoadRawTextureData(RoadIndex.Missing);roadHoles.Apply(false,false);
        }
        void RepairRoads(){
            if(RoadIndex!=null)RoadIndex.Missing=null;
            if(roadHoles){
                if(roads)roads.SetPropertyBlock(null);
                UnityEngine.Object.Destroy(roadHoles);roadHoles=null;
            }
        }
    }
}
