using UnityEngine;

namespace ReCivil {
    public sealed partial class Collapse {
        public int CoreSegments {get;private set;}
        public float CoreReleaseDelay(float elevation){
            return ReleaseDelay(elevation)+Mathf.Clamp(.78f+.038f*Mathf.Sqrt(lot.Top-lot.Base),.9f,1.8f);
        }

        // Only uninterrupted occupied towers. A bounding box around an arch,
        // multiple towers, an open truss or a stadium cannot stand in for a shaft.
        static bool EnclosedTower(string id){
            switch(id){
                case "OldNorth":case "OldSouth":case "WTC":case "WTC3":case "WTC4":case "WTC7":
                case "ESB":case "Chrysler":case "Vanderbilt":case "Park432":case "CentralPark":
                case "Steinway":case "Rockefeller":case "MetLife":case "UNHQ":case "Citigroup":
                case "Bryant":case "Hearst":case "Woolworth":case "Wall40":case "Spruce8":
                case "BrooklynTower":case "Williamsburgh":case "Hudson30":case "Flatiron":
                case "NYTimes":case "Verre":case "Seagram":case "GraceNY":case "Madison550":
                case "Fenchurch20":case "Leadenhall122":
                case "SHMetroTower":case "SHGateway1":case "SHGateway2":
                case "Shanghai":case "JinMao":case "SWFC":case "Burj":case "EmiratesOffice":case "101":case "PingAn":
                case "ChinaZun":case "ICC":case "BOC":case "Cocoon":case "Bitexco":case "Costanera":
                case "Latino":case "KICC":case "Glories":case "Shard":case "Gherkin":
                case "Willis":case "Hancock":case "Lotte":case "Transamerica":case "Merdeka":
                case "Eureka":case "Kingdom":case "Faisaliah":return true;
                default:return false;
            }
        }
        static float EdgeDistance2(Vector2 p,Vector2 a,Vector2 b){
            var d=b-a;
            float t=Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(1e-8f,d.sqrMagnitude));
            return (p-a-t*d).sqrMagnitude;
        }
        // The entire core, including corner details, fits inside a disc clear
        // of every edge. Search off-centre when the plan contains an atrium.
        float PlanClearance(out Vector2 point){
            point=lot.Centre;
            float best=0;
            for(int i=-3;i<=3;i++)for(int j=-3;j<=3;j++){
                var p=lot.Centre+Vector2.Scale(lot.Max-lot.Min,new Vector2(i/8f,j/8f));
                if(!lot.Contains(p))continue;
                float clearance=float.MaxValue;
                foreach(var loop in lot.Rings){
                    var a=loop[loop.Length-1];
                    foreach(var b in loop){
                        clearance=Mathf.Min(clearance,EdgeDistance2(p,a,b));
                        a=b;
                    }
                }
                if(clearance>best || (clearance==best && (p-lot.Centre).sqrMagnitude<(point-lot.Centre).sqrMagnitude)){
                    best=clearance;point=p;
                }
            }
            return Mathf.Sqrt(best);
        }
        static Vector2 AtHeight(Vector3 a,Vector3 b,float y){
            return Flat(a+(b-a)*((y-a.y)/(b.y-a.y)));
        }
        // Intersect the actual debris envelope with horizontal planes. Stop
        // below the first open or narrow section (e.g. mast, SWFC aperture).
        float SectionClearance(Vector2 point,float y){
            float nearest=float.MaxValue;
            int sides=0;
            foreach(var f in lot.Shell.Debris){
                if(y<f.Low || y>=f.High)continue;
                var a=f.A;var b=f.B;var c=f.C;
                // Put the vertex on the lone side of the plane first.
                if((a.y>y)==(b.y>y)){var tmp=a;a=c;c=tmp;}
                else if((a.y>y)==(c.y>y)){var tmp=a;a=b;b=tmp;}
                var u=AtHeight(a,b,y)-point;var v=AtHeight(a,c,y)-point;
                nearest=Mathf.Min(nearest,EdgeDistance2(Vector2.zero,u,v));
                if((u.x>0)!=(v.x>0))sides|=u.y-u.x*(v.y-u.y)/(v.x-u.x)>0?1:2;
                if((u.y>0)!=(v.y>0))sides|=u.x-u.y*(v.x-u.x)/(v.y-u.y)>0?4:8;
            }
            return sides==15?Mathf.Sqrt(nearest):0;
        }
        void BuildTowerCore(){
            bool landmark=lot.Shell!=null;
            if(landmark && !EnclosedTower(lot.Shell.Name))return;
            float floor=Mathf.Max(lot.Base,lot.Floor);
            float top=lot.Top-.45f;
            // The towers' architectural heights include unoccupied crowns.
            if(landmark){
                if(lot.Shell.Name=="SWFC")top=Mathf.Min(top,floor+375);
                if(lot.Shell.Name=="SHGateway1" || lot.Shell.Name=="SHGateway2")
                    top=Mathf.Min(top,floor+224.9f);
                if(lot.Shell.Name=="OldNorth")top=Mathf.Min(top,floor+416);
            }
            if(top-floor<48)return;
            var point=lot.Centre;
            float radius=landmark?float.MaxValue:PlanClearance(out point);
            int count=Mathf.Clamp(Mathf.CeilToInt((top-floor)/9),5,quality==0?10:quality==1?20:36);
            float step=(top-floor)/count;
            for(int n=0;n<count;n++){
                float low=floor+n*step,high=low+step;
                if(landmark){
                    radius=Mathf.Min(radius,SectionClearance(point,low+step*.12f));
                    radius=Mathf.Min(radius,SectionClearance(point,low+step*.53f));
                    radius=Mathf.Min(radius,SectionClearance(point,low+step*.98f));
                }
                if(radius<2.2f)break;
                float w=Mathf.Min(19,radius*.77f),d=w*.76f;
                float t=Mathf.Min(.52f,.14f*w);
                int first=m.V.Count;
                if(quality==0)Box(w,d,low,high,0x878178,0,point.x,point.y);
                else{
                    // Cast walls with an open lift well and a connecting lintel.
                    float x=point.x,z=point.y;
                    for(int sign=-1;sign<=1;sign+=2)
                        Box(t,d,low,high,0x9c978b,0,x+sign*(w-t)*.5f,z);
                    Box(w-2*t,t,low,high,0x817c75,0,x,z-(d-t)*.5f);
                    Box(w-2*t,t,high-.68f,high,0x8c877e,0,x,z+(d-t)*.5f);
                    if(quality==2){
                        Box(t*.74f,d-2*t,low,high,0x6e6961,0,x,z);
                        Box(w+.16f,d+.16f,high-.22f,high-.04f,0x676257,0,x,z);
                    }
                }
                CoreSegments++;
                Break(first,false,4);
            }
        }
    }
}
