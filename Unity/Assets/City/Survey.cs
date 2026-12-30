using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    internal enum Skin { Curtain, Residential, Office, Brick }

    // The source ring is clockwise in metres east/north, with its own constrained
    // roof triangulation. No fan through a courtyard or across a concave return.
    internal sealed class SurveyMark : Mark {
        internal readonly string City;
        internal readonly int Floors,Tint;
        internal readonly Vector2[] Plan;
        internal readonly int[] Cap;
        internal readonly Skin Finish;
        internal readonly Vector2 Service;
        internal readonly float Clearance;
        internal SurveyMark(string id,string name,string city,double lat,double lon,float radius,float height,int floors,
                            Skin finish,int tint,float x,float z,float clearance,short[] pairs,byte[] cap)
            :this(id,name,city,lat,lon,radius,height,floors,finish,tint,x,z,clearance,pairs,
                  Array.ConvertAll(cap,n=>(int)n)){}
        internal SurveyMark(string id,string name,string city,double lat,double lon,float radius,float height,int floors,
                            Skin finish,int tint,float x,float z,float clearance,short[] pairs,int[] cap)
            :base(id,name,lat,lon,radius,height){
            City=city;Finish=finish;Floors=floors;Tint=tint;Cap=cap;Service=new Vector2(x,z);Clearance=clearance;
            Plan=new Vector2[pairs.Length/2];
            for(int i=0;i<Plan.Length;i++)Plan[i]=new Vector2(pairs[2*i]*.01f,pairs[2*i+1]*.01f);
        }
        public override bool Contains(Vector2 p){
            if(p.sqrMagnitude>Radius*Radius)return false;
            bool inside=false;
            Vector2 a=Plan[Plan.Length-1];
            foreach(var b in Plan){
                if((a.y>p.y)!=(b.y>p.y) && p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
                a=b;
            }
            return inside;
        }
    }

    public sealed partial class Landmark {
        static readonly int[] MetalGlass={0x76929c,0x7796a7,0x56818b,0x82949e,0x628191,0x718891};
        static readonly int[] Apartments={0xdbc5a9,0xcbccc7,0xdfd2bf,0xceac91,0xcec1b4,0xd5cfc4};
        static readonly int[] Brickwork={0xa0735b,0x975f51,0xc2a38c,0xa68068,0x9f665a,0xa39483};

        void SurveyBuilding(SurveyMark b){
            if(b==FifthAvenue.Cube || b==FifthAvenue.Offices){new FifthAvenue(m,origin,glass,far,b).Build();return;}
            if(b==OrchardComplex.Site || b==ColumbusCircle.Site){
                float seed=m.Seed;
                try {
                    if(b==OrchardComplex.Site)new OrchardComplex(m,origin,glass,far).Build();
                    else new ColumbusCircle(m,origin,glass,far).Build();
                } finally { m.Seed=seed; }
                return;
            }
            if(BuildManhattanWest(b))return;
            if(BuildCantonReview(b) || BuildUSReview(b) || BuildChannelReview(b) || BuildRioReview(b) || BuildAsiaReview(b))return;
            int key=17;
            foreach(char ch in b.Id)key=unchecked((key*31+ch)&0x7fffffff);
            var finish=b.Finish;
            bool stone=finish==Skin.Brick,home=finish==Skin.Residential,curtain=finish==Skin.Curtain;
            int kind=stone?2:home?1:curtain?3:4;
            int paint=b.Tint>0?b.Tint:(stone?Brickwork:home?Apartments:MetalGlass)[key%6];
            int frame=stone?0xb9a58d:home?0xe2d8c6:(key&1)==0?0x9aa9ac:0x43535c;
            int dark=stone?0x5c524c:0x3c454b;
            m.Seed=key%4000;
            float h=b.Height;
            float equipment=Mathf.Clamp(h*.037f,1.65f,4.9f);
            float roof=h-equipment,baseLine=Mathf.Min(5.5f,roof/b.Floors*1.24f);
            float rise=(roof-baseLine)/(b.Floors-1);
            var plan=b.Plan;
            int best=0;
            float widest=0,total=0;
            for(int i=0;i<plan.Length;i++){
                float w=Vector2.Distance(plan[i],plan[(i+1)%plan.Length]);
                if(w>widest){widest=w;best=i;}
                total+=w;
            }
            // Continuous perimeter coordinates preserve window rhythm around
            // cylindrical corners. UV height follows the known storey count.
            float perimeter=0,unit=stone?2.55f:home?2.9f:1.65f;
            float pitch=kind<=2?3.25f:3.9f;
            float bayScale=unit*Mathf.Round(total/unit)/total;
            for(int i=0;i<plan.Length;i++){
                var a=Batch.P(plan[i],0);
                var end=Batch.P(plan[(i+1)%plan.Length],0);
                var d=end-a;
                float w=d.magnitude;
                d/=w;
                var n=Vector3.Cross(d,Vector3.up);
                var mid=(a+end)*.5f;
                float angle=Mathf.Atan2(d.z,d.x);
                m.Face(origin+a,origin+end,origin+end+Vector3.up*baseLine,origin+a+Vector3.up*baseLine,
                       dark,stone?2:4,w,3.9f,0,perimeter);
                m.Face(origin+a+Vector3.up*baseLine,origin+end+Vector3.up*baseLine,
                       origin+end+Vector3.up*roof,origin+a+Vector3.up*roof,paint,kind,
                       w*bayScale,pitch*(b.Floors-1),0,perimeter);
                perimeter+=w*bayScale;
                if(far)continue;
                // Rolled metal coping, a shadow reveal at the retail plinth and
                // stone piers or projecting fins aligned to each facade span.
                var lip=mid+n*.05f;
                Box(w+.04f,.34f,roof-.15f,roof+.21f,frame,0,lip.x,lip.z,angle);
                Box(w,.49f,baseLine-.22f,baseLine+.13f,frame,0,lip.x,lip.z,angle);
                if(w>2.8f){
                    int count=Mathf.Max(1,Mathf.RoundToInt(w/(unit*(curtain?2:1))));
                    for(int j=0;j<count;j++){
                        var p=a+d*(w*j/count)+n*.074f;
                        Box(stone?.42f:home?.25f:.135f,curtain?.36f:.22f,baseLine+.12f,roof,frame,0,p.x,p.z,angle);
                        if((j&1)==0){
                            var post=p+n*.16f;
                            Box(.33f,.5f,0,baseLine-.15f,frame,0,post.x,post.z,angle);
                        }
                    }
                }
                if(w>1.05f){
                    int rhythm=stone?3:home?4:curtain && b.Floors<40?1:2;
                    for(int j=rhythm;j<b.Floors-1;j+=rhythm){
                        float y=baseLine+j*rise;
                        float depth=home?.48f:stone?.39f:.19f;
                        var v=mid+n*(depth*.42f);
                        Box(w+.03f,depth,y-.1f,y+.09f,frame,0,v.x,v.z,angle);
                    }
                }
                if(i!=best)continue;
                // A paired entrance under a suspended canopy, with separate
                // bronze or steel reveals and stainless pull bars.
                float door=Mathf.Min(w*.38f,4.8f),lintel=baseLine*.78f;
                var pos=mid+n*.21f;
                Box(door+.45f,.38f,0,lintel+.23f,dark,0,pos.x,pos.z,angle);
                for(int j=-1;j<=1;j+=2){
                    var pane=pos+d*(j*door*.25f)+n*.21f;
                    Box(door*.48f,.055f,.1f,lintel,0x66808a,3,pane.x,pane.z,angle);
                    var rail=pos+d*(j*.18f)+n*.3f;
                    Beam(rail+Vector3.up*(lintel*.29f),rail+Vector3.up*(lintel*.69f),.028f,White);
                    var hanger=mid+d*(door*.53f*j);
                    Beam(hanger+n*2.12f+Vector3.up*(lintel+.15f),hanger+n*.1f+Vector3.up*(baseLine+.15f),.04f,Steel);
                }
                var shade=mid+n*1.24f;
                Box(door*1.44f,2.48f,lintel+.08f,lintel+.21f,frame,0,shade.x,shade.z,angle);
                if(home && h<46 && h>=15 && w>=16 && w<=52 && b.Lat>=19 && b.Lat<=43 && b.Lon>=105 && b.Lon<=142){
                    var profile=(PhotoDistrict.Profile)(key%4);
                    PhotoDistrict.Add(m,origin+mid+n*.42f,angle,w,roof,key,profile);
                }
            }
            for(int i=0;i<b.Cap.Length;i+=3){
                m.Tri(origin+Batch.P(plan[b.Cap[i]],roof),origin+Batch.P(plan[b.Cap[i+1]],roof),
                      origin+Batch.P(plan[b.Cap[i+2]],roof),0x858886);
            }
            var core=b.Service;
            float size=Mathf.Min(13,b.Clearance*.9f);
            var axis=(plan[(best+1)%plan.Length]-plan[best]).normalized;
            float rotation=Mathf.Atan2(axis.y,axis.x);
            Box(size,size*.58f,roof-.1f,h,0x909698,0,core.x,core.y,rotation);
            if(h>=100)m.ObstructionHead(origin+Batch.P(core,h+.23f));
            if(far)return;
            Box(size+.31f,size*.58f+.32f,h-.2f,h,0xb5b7af,0,core.x,core.y,rotation);
            var across=new Vector2(-axis.y,axis.x);
            for(int side=-1;side<=1;side+=2){
                var bank=core+across*(size*.3f*side);
                for(int i=0;i<6;i++){
                    float y=roof+equipment*(.18f+i*.11f);
                    Box(size*.76f,.1f,y,y+.065f,dark,0,bank.x,bank.y,rotation);
                }
                if(size<4.3f)continue;
                for(int j=-1;j<=1;j++){
                    var unitAt=core+axis*(size*.29f*j)+across*(size*.56f*side);
                    float r=size*.1f;
                    Box(r*2.47f,r*2.48f,roof,roof+.86f,Steel,0,unitAt.x,unitAt.y,rotation);
                    Drum(12,r,r,roof+.85f,roof+.97f,dark,0,unitAt.x,unitAt.y);
                    Drum(8,r*.26f,r*.26f,roof+.96f,roof+1.02f,Steel,0,unitAt.x,unitAt.y);
                }
            }
        }
    }
}
