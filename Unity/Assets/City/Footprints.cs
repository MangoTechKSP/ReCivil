using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class District
    {
        // Project a landmark onto eight local axes. The resulting convex outline
        // catches protruding wings and footings without clearing a whole bounding
        // circle around narrow structures such as the Brooklyn Bridge.
        sealed class SitePlan
        {
            const int Axes=8;
            readonly Vector2 centre;
            readonly Vector2[] normals=new Vector2[Axes];
            readonly float[] left=new float[Axes],right=new float[Axes];
            readonly float disk;
            readonly SurveyMark survey;
            Vector2 min,max;

            public SitePlan(Vector2 p,float angle,float radius,Batch model,Vector2 box=default(Vector2),SurveyMark survey=null)
            {
                centre=p;disk=radius;this.survey=survey;
                min=p-Vector2.one*radius;max=p+Vector2.one*radius;
                for(int i=0;i<Axes;i++) {
                    float a=angle+i*Mathf.PI/Axes;
                    var n=normals[i]=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                    float extent=Mathf.Abs(Mathf.Cos(a-angle))*box.x+Mathf.Abs(Mathf.Sin(a-angle))*box.y;
                    left[i]=-extent;right[i]=extent;
                }
                if(box!=Vector2.zero){min=p-Vector2.one*box.magnitude;max=p+Vector2.one*box.magnitude;}
                if(model!=null)foreach(var v in model.V){
                    var point=new Vector2(v.x,v.z);
                    min=Vector2.Min(min,point);max=Vector2.Max(max,point);
                    var offset=point-p;
                    for(int i=0;i<Axes;i++){
                        float t=Vector2.Dot(offset,normals[i]);
                        if(t<left[i])left[i]=t;
                        if(t>right[i])right[i]=t;
                    }
                }
                // Allow for map quantization and the extra facade detail in the near mesh.
                for(int i=0;i<Axes;i++){left[i]-=1.25f;right[i]+=1.25f;}
                min-=Vector2.one*1.25f;max+=Vector2.one*1.25f;
            }

            // Reject only actual overlaps for long, curved and concave surveyed plans.
            static float Cross(Vector2 u,Vector2 v)=>u.x*v.y-u.y*v.x;
            bool Footprint(Vector2 a,Vector2 b){
                if(survey.Contains(a) || survey.Contains(b))return true;
                Vector2 d=b-a,p=survey.Plan[survey.Plan.Length-1];
                foreach(var q in survey.Plan){
                    Vector2 v=q-p;
                    float det=Cross(d,v);
                    if(Math.Abs(det)>1e-6f){
                        float along=Cross(p-a,v)/det,across=Cross(p-a,d)/det;
                        if(along>0 && along<1 && across>0 && across<1)return true;
                    }
                    p=q;
                }
                return false;
            }
            bool Crosses(Vector2 a,Vector2 b){
                Vector2 d=b-a;
                if(disk>0) {
                    float t=Mathf.Clamp01(-Vector2.Dot(a,d)/Mathf.Max(.000001f,d.sqrMagnitude));
                    if((a+d*t).sqrMagnitude<=disk*disk)return true;
                }
                float lo=0,hi=1;
                for(int i=0;i<Axes;i++){
                    float start=Vector2.Dot(a,normals[i]),delta=Vector2.Dot(d,normals[i]);
                    if(Mathf.Abs(delta)<.00001f){
                        if(start<left[i] || start>right[i])return false;
                        continue;
                    }
                    float enter=(left[i]-start)/delta,exit=(right[i]-start)/delta;
                    if(enter>exit){float tmp=enter;enter=exit;exit=tmp;}
                    lo=Mathf.Max(lo,enter);hi=Mathf.Min(hi,exit);
                    if(lo>hi)return false;
                }
                return survey==null || Footprint(a,b);
            }

            public bool Hits(List<List<Vector2>> paths,int first,int end,Vector2 low,Vector2 high){
                if(high.x<min.x || low.x>max.x || high.y<min.y || low.y>max.y)return false;
                bool inside=false;
                var test=survey==null?Vector2.zero:survey.Service;
                for(int i=first;i<end;i++){
                    var ring=paths[i];
                    if(ring.Count<3)continue;
                    var a=ring[ring.Count-1]-centre;
                    foreach(var p in ring){
                        var b=p-centre;
                        if(Crosses(a,b))return true;
                        if((a.y>test.y)!=(b.y>test.y) && (a.x-b.x)*(a.y-test.y)/(b.y-a.y)+a.x>test.x)inside=!inside;
                        a=b;
                    }
                }
                // The entire site may lie inside the parcel, or inside an open court.
                return inside;
            }
        }

        static float SiteReach(Mark l)=>l.Id=="White"?145:Mathf.Max(l.Radius+30,l.Radius*1.5f);
        readonly List<SitePlan> reservations=new List<SitePlan>();
        Structure[] PrepareSites(){
            var prepared=new Structure[localMarks.Count];
            for(int i=0;i<localMarks.Count;i++){
                var l=localMarks[i];
                var p=G.Local(l.Lat,l.Lon);
                var anchor=Batch.P(p,SiteGround(l,p));
                var part=new Structure();
                if(l==Classic.Towers[0] || l==Classic.Towers[1])Classic.Tower(part.Far,anchor,l,true);
                else if(l.Id=="JobsPavilion" || l.Id=="NYApple"){
                    // Keep one transparent shell through both distances. A
                    // nearby tile supplies the detailed pane batch later.
                    part.KeepGlass=true;
                    new Landmark(part.Far,anchor,l,true,G.Distant?part.Glass:new Batch()).Build();
                }else new Landmark(part.Far,anchor,l,true).Build();
                var survey=l as SurveyMark ?? Landmark.MetroStreet(l);
                float radius=survey!=null || l.HalfSize.x>0 || l==Landmark.Brooklyn || SingaporeBay.Owns(l) || l.Id=="ESB" || l.Id=="Oculus"?0:l.Radius;
                if(!ReserveDubai(l,p) && !ReserveITC(l,p) && !ReserveBeijing(l,p,part.Far))reservations.Add(new SitePlan(p,l.Angle,radius,part.Far,survey:survey ?? SingaporeBay.Footprint(l)));
                if((int)Grid.TileX(l.Lon)==G.X && (int)Grid.TileY(l.Lat)==G.Y)prepared[i]=part;
            }
            var north=Classic.Towers[0];
            var centre=G.Local(north.Lat,north.Lon);
            if(Mathf.Max(Mathf.Abs(centre.x),Mathf.Abs(centre.y))<half+340){
                if(G.Historic){
                    var x=new Vector2(Mathf.Cos(north.Angle),Mathf.Sin(north.Angle));
                    reservations.Add(new SitePlan(centre+54*x-34*new Vector2(-x.y,x.x),north.Angle,0,null,new Vector2(136,134)));
                }else foreach(var t in Classic.Towers){
                    var p=G.Local(t.Lat,t.Lon);
                    if(!PlacedSite.Cleared(G,p-Vector2.one*34,p+Vector2.one*34))
                        reservations.Add(new SitePlan(p,t.Angle,0,null,Vector2.one*32.5f));
                }
            }
            return prepared;
        }

        void BuildParcels(List<Feature> data){
            List<Feature> upper=null,images=null;
            foreach(var f in data)if(f.Layer=="building"){
                if(f.FromImage){
                    // Mapped ground and upper volumes always own their footprint.
                    // Preserve detector ranking between imagery candidates.
                    if(images==null)images=new List<Feature>();
                    images.Add(f);
                }else if(f.Min>0){
                    if(upper==null)upper=new List<Feature>();
                    upper.Add(f);
                }else Parcels(f);
            }
            if(upper!=null){
                // Resolve podiums before testing elevated support.
                upper.Sort((a,b)=>a.Min.CompareTo(b.Min));
                foreach(var f in upper)Parcels(f);
            }
            if(images!=null)foreach(var f in images)Parcels(f);
        }

        void Parcels(Feature f){
            var paths=f.Paths;
            for(int i=0;i<paths.Count;){
                int first=i++;
                var outer=paths[first];
                if(outer.Count<3 || Area(outer)<=0)continue;
                while(i<paths.Count && (paths[i].Count<3 || Area(paths[i])<=0))i++;
                // Test each polygon with its holes BEFORE tile clipping. One feature can
                // contain hundreds of independent houses with the same height tags.
                if(reservations.Count>0){
                    var low=outer[0];var high=low;
                    foreach(var p in outer){low=Vector2.Min(low,p);high=Vector2.Max(high,p);}
                    bool blocked=false;
                    foreach(var site in reservations)
                        if(site.Hits(paths,first,i,low,high)){blocked=true;break;}
                    if(blocked)continue;
                }
                var clipped=Clip(outer);
                if(clipped.Count<3)continue;
                var rings=new List<List<Vector2>>{clipped};
                for(int j=first+1;j<i;j++){
                    var hole=Clip(paths[j]);
                    if(hole.Count>=3)rings.Add(hole);
                }
                Building(f,rings);
            }
        }

        static bool ElevatedSpan(Feature f)=>f.Bridge=="bridge" || f.Class=="bridge" || f.Class=="skybridge"
            || f.Class=="roof" || f.Class=="canopy" || f.Sub=="bridge" || f.Sub=="skybridge" || f.Sub=="roof";

        float Foundation(List<List<Vector2>> paths,float low){
            foreach(var ring in paths){
                var a=ring[ring.Count-1];
                foreach(var b in ring){
                    int n=Mathf.CeilToInt((b-a).magnitude*2*Grid.Steps/G.Size);
                    for(int k=1;k<n;k++)low=Mathf.Min(low,G.H(Vector2.Lerp(a,b,k/(float)n)));
                    low=Mathf.Min(low,G.H(b));a=b;
                }
            }
            return low-2.5f;
        }

        // Extend only the bottom edges of load-bearing walls. No solid slab through
        // open arches, tower legs, bridge decks or the Apple Park courtyard.
        void Footings(Batch model,float ground){
            int end=3*model.Triangles;
            float Bottom(Vector3 v){
                float margin=Mathf.Max(Mathf.Abs(v.x),Mathf.Abs(v.z))>=half?12:2.5f;
                return G.H(new Vector2(v.x,v.z))-margin;
            }
            for(int i=0;i<end;i+=3){
                int index=model.Index(i);
                if(Mathf.Abs(model.Normals[index].y)>.75f)continue;
                Vector3 a=model.V[index],b=model.V[model.Index(i+1)],c=model.V[model.Index(i+2)];
                if(a.y>ground+.05f){var tmp=a;a=b;b=c;c=tmp;}
                else if(b.y>ground+.05f){var tmp=b;b=a;a=c;c=tmp;}
                if(a.y>ground+.05f || b.y>ground+.05f || c.y<=ground+.05f || Mathf.Abs(a.y-b.y)>.1f)continue;
                float bottom=Mathf.Min(Bottom(a),Bottom(b));
                int n=Mathf.CeilToInt((b-a).magnitude*2*Grid.Steps/G.Size);
                for(int k=1;k<n;k++)bottom=Mathf.Min(bottom,Bottom(Vector3.Lerp(a,b,k/(float)n)));
                if(bottom>=Mathf.Min(a.y,b.y)-.05f)continue;
                var u=a;var v=b;u.y=v.y=bottom;
                model.Face(u,v,b,a,model.Tint(index));
            }
        }
    }
}
