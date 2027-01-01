using static ReCivil.Batch;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class District {
        // The mapped east and west courtyards have hundreds of individual
        // footprints. Reserve the main halls and the surrounding walls separately.
        static bool PalaceGroup(Mark l) => l.Id=="ForbiddenCity" || l.Id=="MeridianGate" || l.Id=="InnerCourt";
        readonly bool oldBeijing;
        readonly Vector2 palaceOrigin;
        static readonly Vector2 eastPalace=new Vector2(.999263f,.038388f);
        static readonly Vector2 northPalace=new Vector2(-.038388f,.999263f);

        float SiteGround(Mark l,Vector2 p){
            if(l is HelsinkiSite site)return site.Ground(G,p);
            // The Fifth Avenue plaza and the office colonnade meet at a shared sill.
            if(l.Id=="NYGM")return G.H(G.Local(40.763842559,-73.972964062));
            if(l==Landmark.Brooklyn || l==SingaporeBay.Dome || l==SingaporeBay.Crystal)return 0;
            // Continuous podium and promenade share a datum across the three
            // fan roofs, independent of the two waterborne pavilions.
            if(l==SingaporeBay.Expo || l==SingaporeBay.Casino || l==SingaporeBay.Theatre || l==SingaporeBay.Galleria)
                return G.H(G.Local(SingaporeBay.Galleria.Lat,SingaporeBay.Galleria.Lon));
            if(l.Id=="Potala")return RedHillDatum(G,p);
            if(l.Id=="Neuschwanstein")return SwanRidgeDatum(G,p);
            if(EmiratesPlot(l))return EmiratesGrade();
            if(l.Id=="SHGateway1" || l.Id=="SHGateway2" || l.Id=="SHGateway66")
                return G.H(G.Local(31.1965,121.4325));
            if(l.Id=="SHMetroCity" || l.Id=="SHMetroTower")return G.H(G.Local(31.194920,121.435120));
            if(ITCPlot(l))return ITCGrade();
            if(!PalaceGroup(l))return G.H(p);
            // All three anchors are in the same z14 tile. Sampling a shared
            // datum prevents a step between the two ends of each corridor.
            return PalaceLevel();
        }
        float? palaceLevel;
        float PalaceLevel(){
            if(palaceLevel.HasValue)return palaceLevel.Value;
            float datum=G.H(palaceOrigin);
            for(int i=-1;i<=1;i++)for(int j=-2;j<=2;j++)
                datum=Mathf.Max(datum,G.H(palaceOrigin+eastPalace*(i*330)+northPalace*(j*237)));
            palaceLevel=datum;
            return datum;
        }
        static bool BeijingFootprint(Mark l) => l.Lat>=39.87 && l.Lat<=40.01 && l.Lon>=116.37 && l.Lon<=116.48
            && l.Id!="BeijingNest" && l.Id!="Heaven";
        bool ReserveBeijing(Mark l,Vector2 p,Batch far) {
            if(!BeijingFootprint(l))return false;
            Vector2 east=new Vector2(Mathf.Cos(l.Angle),Mathf.Sin(l.Angle));
            Vector2 north=new Vector2(-east.y,east.x);
            void ZoneBox(Vector2 centre, float x,float z, float w,float d) {
                var mid=centre+east*x+north*z;
                reservations.Add(new SitePlan(mid,l.Angle,0,null,new Vector2(w,d)));
                if(G.Distant)return;
                var a=east*(w+2);var b=north*(d+2);
                Fill(new List<List<Vector2>>{new List<Vector2>{mid-a+b,mid+a+b,mid+a-b,mid-a-b}},Block);
            }
            if(PalaceGroup(l)){
                // The auxiliary parcels end inside the walls. Each reservation
                // belongs to one section so a player's site edit can remove it.
                float south=l.Id=="MeridianGate"?-483:l.Id=="ForbiddenCity"?-125:200;
                float top=l.Id=="MeridianGate"?-125:l.Id=="ForbiddenCity"?200:587;
                float mid=(south+top)*.5f,d=(top-south)*.5f;
                ZoneBox(palaceOrigin,0,mid,135,d);
                ZoneBox(palaceOrigin,-369,mid,19,d);
                ZoneBox(palaceOrigin,369,mid,19,d);
                if(l.Id=="InnerCourt")ZoneBox(palaceOrigin,0,563,372,24);
                if(l.Id=="MeridianGate")ZoneBox(palaceOrigin,0,-370,372,25);
                return true;
            }
            // Reserve the projected model, not its view radius. In particular,
            // an enclosing circle around the Great Hall also erases its neighbours.
            var lo=new Vector2(float.PositiveInfinity,float.PositiveInfinity);
            var hi=-lo;
            foreach(var v in far.V){
                var q=new Vector2(v.x-p.x,v.z-p.y);
                var pt=new Vector2(Vector2.Dot(q,east),Vector2.Dot(q,north));
                lo=Vector2.Min(lo,pt);hi=Vector2.Max(hi,pt);
            }
            if(far.V.Count==0)return false;
            var extent=(hi-lo)*.5f;var offset=(lo+hi)*.5f;
            ZoneBox(p,offset.x,offset.y,extent.x,extent.y);
            return true;
        }

        // Upper parts of mapped palace buildings often have their own footprint.
        // Treat them as traditional buildings too, never as glazed office blocks.
        bool ImperialParcel(Vector2 ctr){
            var p=ctr-palaceOrigin;
            float x=Mathf.Abs(Vector2.Dot(p,eastPalace)),z=Vector2.Dot(p,northPalace);
            return x<356 && z>=-354 && z<547;
        }
        // Subdivide the stone square at ground sampling scale. Its north and
        // south ends are separate from the Chang'an and Qianmen traffic lanes.
        void BeijingSquare(){
            if(G.X!=13489 || G.Y!=6208)return;
            var anchor=G.Local(39.903192,116.391428);
            var east=new Vector2(.999507f,.0314108f);var north=new Vector2(-east.y,east.x);
            Vector2 Point(float x,float z)=>anchor+east*x+north*z;
            Vector3 Ground(Vector2 point) => P(point,G.H(point)+.125f);
            // Keep the entire plaza clear of autogenerated kiosks at both LODs.
            reservations.Add(new SitePlan(Point(0,-10.5f),1.8f*Mathf.Deg2Rad,0,null,new Vector2(134,317.5f)));
            if(G.Distant)return;
            var flag=Point(0,285);
            if(!PlacedSite.Cleared(G,flag-Vector2.one*10,flag+Vector2.one*10))
                new SquareMast(Details,Ground(flag));
            var bounds=new List<Vector2>{Point(-134,-328),Point(-134,307),Point(134,307),Point(134,-328)};
            Fill(new List<List<Vector2>>{bounds},Block);
            for(int row=0;row<40;row++)for(int col=0;col<16;col++){
                float x=-134+16.75f*col,z=-328+15.875f*row;
                var a=Point(x,z);var b=Point(x,z+15.875f);
                var c=Point(x+16.75f,z+15.875f);var d=Point(x+16.75f,z);
                if(PlacedSite.Cleared(G,Vector2.Min(a,b),Vector2.Max(c,d)))continue;
                int color=col==0 || col==15 || row==0 || row==39?0x897f70:
                    col==7 || col==8?0xc3b6a0:0xab9f90;
                Roads.Face(Ground(a),Ground(b),Ground(c),Ground(d),color,15,15.875f,16.75f,x,z);
            }
        }

        sealed class SquareMast:Form {
            public SquareMast(Batch batch, Vector3 ground):base(batch,ground,1.8f*Mathf.Deg2Rad){
                Box(14,14,-2,.47f,0xa49a8c,15);
                Box(12,12,.45f,.86f,0xd2cabb,15);
                Box(10,10,.84f,1.11f,0xc0baa9,15);
                Drum(10,.31f,.14f,1.1f,30,0xc3c7c6);
                for(int i=0;i<12;i++){
                    float a=i*.42f,b=a+.42f;
                    Quad(Cloth(a,0),Cloth(b,0),Cloth(b,3.36f),Cloth(a,3.36f),0xbf241c);
                }
                Star(.84f,.84f,.504f,0);
                foreach(var p in new[]{new Vector2(10,2),new Vector2(12,4),new Vector2(12,7),new Vector2(10,9)})
                    Star(p.x*.168f,p.y*.168f,.168f,Mathf.Atan2(5-p.x,p.y-5));
            }
            Vector3 Cloth(float x,float down) => V(.15f+x,29.96f-down-.073f*x,.25f*Mathf.Sin(1.48f*x));
            void Star(float x,float y,float r,float angle){
                Vector3 Knot(int i){
                    float a=angle+i*Mathf.PI*.2f,d=i%2==0?r:r*.382f;
                    return Cloth(x+d*Mathf.Sin(a),y-d*Mathf.Cos(a));
                }
                for(int i=0;i<10;i++)foreach(int s in new[]{-1,1}){
                    var offset=Vector3.forward*(s*.023f);
                    m.Tri(World(Cloth(x,y)+offset),World(Knot(i)+offset),World(Knot(i+1)+offset),0xfad560);
                }
            }
        }
        void ImperialGarden(Mark site) {
            if(G.X!=13489 || G.Y!=6207)return;
            var origin=G.Local(site.Lat,site.Lon);
            var random=new System.Random(612);
            float level=PalaceLevel()+.67f;
            // Four open beds on each side, leaving the central walk, pavilions
            // and gate clear. Only tree centres are released from the block mask.
            foreach(int sign in new[]{-1,1})
                for(int x=14;x<=78;x+=10)for(int z=83;z<=156;z+=11){
                    if((x>30 && x<64 && z<99) || (x>38 && x<70 && z>=101 && z<130) ||
                       (x>19 && x<54 && z>135) || (x<25 && z>=103 && z<140))continue;
                    var p=origin+eastPalace*(sign*x)+northPalace*z;
                    if(PlacedSite.Cleared(G,p-Vector2.one*3,p+Vector2.one*3))continue;
                    bool clear=false;
                    if(G.Rules!=null)foreach(var rule in G.Rules)if(rule.Flag==0 &&
                        (p-G.Local(rule.Lat,rule.Lon)).sqrMagnitude<rule.Radius*rule.Radius){clear=true;break;}
                    if(clear)continue;
                    int u=(int)((p.x+half)*scale),v=(int)((p.y+half)*scale);
                    if(u<0 || v<0 || u>=Pixels || v>=Pixels)continue;
                    Mask[v*Pixels+u]=Meadow;
                    Plants.Add(new Plant{Position=P(p,level),Kind=random.Next(4)==0?0:1,
                        Size=.62f+.32f*(float)random.NextDouble(),Yaw=random.Next(360)});
                }
        }

        // Preserve source parcels, high-rises, podiums, parks and modern retail.
        // Only give small, nearly rectangular houses a pitched roof. The long
        // walls determine the direction, including streets angled off the axis.
        bool TraditionalLot(Feature f,List<Vector2> ring,Vector2 ctr,float area,float height,
                            out bool imperial,out int first,out float rise) {
            imperial=false;first=0;rise=0;
            if(!oldBeijing || f.Survey || ElevatedSpan(f) || area<22)return false;
            var p=ctr-palaceOrigin;
            float x=Mathf.Abs(Vector2.Dot(p,eastPalace)),z=Vector2.Dot(p,northPalace);
            if(z< -4200 || z>3700 || x>3320)return false;
            imperial=ImperialParcel(ctr);
            bool royal=imperial || (x<576 && z>=-913 && z<=-352) || (x<345 && z>650 && z<1170);
            if(!royal && (f.Min!=0 || area>680 || (height>10 && f.H!=5) || (z< -790 && z> -1980)))return false;
            if(royal && (height>35 || (height-f.Min)<2.8f))return false;
            if(!royal && (area<32 || f.Class=="industrial" || f.Class=="commercial"))return false;
            if(ring.Count!=4 || area>2200)return false;
            var u=ring[1]-ring[0];var v=ring[2]-ring[1];
            if(u.sqrMagnitude<v.sqrMagnitude){first=1;u=v;v=ring[3]-ring[2];}
            float w=u.magnitude,d=v.magnitude;
            if(d<3 || d>(royal?29:13) || w<5 || w>95 || area<.85f*w*d ||
               Mathf.Abs(Vector2.Dot(u,v))>.19f*w*d ||
               (ring[0]+ring[2]-ring[1]-ring[3]).sqrMagnitude>Mathf.Min(4,d*d*.06f))return false;
            rise=Mathf.Clamp(d*(royal?.27f:.215f),.8f,Mathf.Min(royal?5:3.3f,(height-f.Min)*.45f));
            imperial=royal;
            return true;
        }
        void CourtyardRoof(List<Vector2> r,int first,float eaves,float peak,int tint,bool imperial){
            Vector2 a=r[first],b=r[first+1],c=r[first+2],d=r[(first+3)%4];
            var along=(b-a).normalized;
            var across=(d-a).normalized;
            float lip=imperial?.58f:.22f;
            var x0=P(a-lip*(along+across),eaves);var x1=P(b+lip*(along-across),eaves);
            var x2=P(c+lip*(along+across),eaves);var x3=P(d-lip*(along-across),eaves);
            float inset=imperial?Mathf.Min((b-a).magnitude*.18f,(d-a).magnitude*.39f):0;
            Vector2 m0=(a+d)*.5f+inset*along,m1=(b+c)*.5f-inset*along;
            var left=P(m0,peak);var right=P(m1,peak);
            int end=imperial?tint:0x706d68;
            Buildings.Face(x0,x1,right,left,tint,17);
            Buildings.Face(x2,x3,left,right,tint,17);
            Buildings.Tri(x1,x2,right,end);Buildings.Tri(x3,x0,left,end);
            if(G.Distant || G.Complexity==0)return;
            float halfWidth=imperial?.27f:.14f;
            var ridge=across*halfWidth;
            var lo=m0-along*lip;var hi=m1+along*lip;
            Buildings.Face(P(lo+ridge,peak),P(hi+ridge,peak),P(hi-ridge,peak),P(lo-ridge,peak),
                imperial?0xe5b253:0x88847b);
        }
    }
}
