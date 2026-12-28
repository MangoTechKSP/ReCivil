using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace ReCivil {
    // Route data is independent of city tiles. Adjacent sections keep the same
    // endpoint object so the join direction and sampled elevation agree across LODs.
    public static class GreatWall {
        public const double Metres=Grid.R*Grid.Rad;
        public static bool InRegion(double lat,double lon)=>lat>40.1 && lat<40.9 && lon>115.65 && lon<117.73;
        public sealed class Knot {
            public readonly double Lat,Lon;
            public readonly bool Tower;
            public Vector2 Right;
            public float Elevation=float.NaN;
            public Knot(double lat,double lon,bool tower){Lat=lat;Lon=lon;Tower=tower;}
            public Vector2 From(double lat,double lon){
                return new Vector2((float)((Lon-lon)*Metres*Math.Cos(lat*Grid.Rad)),(float)((Lat-lat)*Metres));
            }
        }
        public sealed class Section {
            public readonly Knot[] Path;
            public readonly bool Start,End;
            public readonly double Lat,Lon;
            public Section(Knot[] path,bool start,bool end){
                Path=path;Start=start;End=end;
                Lat=(path[0].Lat+path[path.Length-1].Lat)*.5;
                Lon=(path[0].Lon+path[path.Length-1].Lon)*.5;
            }
            public float Distance2(double lat,double lon){
                double x=(lon-Lon)*Metres*Math.Cos(Lat*Grid.Rad),z=(lat-Lat)*Metres;
                return (float)(x*x+z*z);
            }
            public Batch MeshData(bool close){
                var b=new Batch();
                var builder=new Mason(b,close);
                for(int i=0;i<Path.Length;i++){
                    var a=Path[i];var p=Batch.P(a.From(Lat,Lon),a.Elevation);
                    if(i<Path.Length-1){
                        var next=Path[i+1];var q=Batch.P(next.From(Lat,Lon),next.Elevation);
                        builder.Course(p,q,Batch.P(a.Right,0),Batch.P(next.Right,0),
                            Start && i==0,End && i+2==Path.Length);
                    }
                    if(a.Tower && (i!=0 || Start))builder.Watchtower(p,a.Right,a.Lat,a.Lon);
                }
                return b;
            }
        }
        static void Split(List<Knot> route,List<Section> result){
            if(route.Count==0)return;
            if(route.Count<2)throw new InvalidDataException("Isolated Great Wall node");
            float run=0;
            int first=0;
            for(int i=0;i<route.Count;i++){
                var a=route[i];
                Vector2 back=i==0?Vector2.zero:-route[i-1].From(a.Lat,a.Lon);
                Vector2 front=i==route.Count-1?Vector2.zero:route[i+1].From(a.Lat,a.Lon);
                run+=back.magnitude;
                var direction=back.normalized+front.normalized;
                if(direction.sqrMagnitude<.001f)direction=front;
                direction.Normalize();
                float projection=Vector2.Dot(direction,(i==0?front:back).normalized);
                a.Right=new Vector2(direction.y,-direction.x)/Mathf.Max(.76f,projection);
                if(i>first && (run>=212 || i-first>=28 || i==route.Count-1)){
                    result.Add(new Section(route.GetRange(first,i-first+1).ToArray(),first==0,i==route.Count-1));
                    first=i;run=0;
                }
            }
            route.Clear();
        }
        public static List<Section> Read(string file){
            var sections=new List<Section>();
            var route=new List<Knot>();
            foreach(string line in File.ReadLines(file)){
                if(line.Length==0){Split(route,sections);continue;}
                if(line[0]=='#')continue;
                var v=line.Split('\t');
                if(v.Length!=3 || v[2]!="0" && v[2]!="1")throw new InvalidDataException("Bad Great Wall row");
                double lat=double.Parse(v[0],CultureInfo.InvariantCulture);
                double lon=double.Parse(v[1],CultureInfo.InvariantCulture);
                if(!InRegion(lat,lon))throw new InvalidDataException("Bad Great Wall coordinate");
                var next=new Knot(lat,lon,v[2]=="1");
                if(route.Count>0){
                    var prev=route[route.Count-1];
                    float distance=prev.From(lat,lon).magnitude;
                    if(distance<.1f || distance>125)throw new InvalidDataException("Broken wall chain");
                    int steps=(int)Math.Ceiling(distance/12);
                    for(int i=1;i<steps;i++){
                        double f=(double)i/steps;
                        route.Add(new Knot(prev.Lat+(lat-prev.Lat)*f,prev.Lon+(lon-prev.Lon)*f,false));
                    }
                }
                route.Add(next);
            }
            Split(route,sections);
            return sections;
        }

        sealed class Mason:Form {
            const int Brick=0x918b7d,BaseStone=0x6d675e,Lip=0xb7ac95,Pavers=0xa69c89,Shade=0x34322e;
            readonly bool detail;
            public Mason(Batch b,bool close):base(b,Vector3.zero){detail=close;}
            public void Course(Vector3 p,Vector3 q,Vector3 a,Vector3 b,bool start,bool end){
                var up=Vector3.up;
                // Buried, battered footings close the downhill edge on steep terrain.
                var lo=p-up*4.8f;var hi=q-up*4.8f;
                p+=up*6.3f;q+=up*6.3f;
                float rise=q.y-p.y;
                float run=Vector3.ProjectOnPlane(q-p,up).magnitude;
                int n=detail && Mathf.Abs(rise)>.15f*run?
                    Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(rise)/.21f),1,Mathf.Min(36,Mathf.Max(1,(int)(run/.24f)))):1;
                // Sloped coping follows the ridge while the walkway breaks into steps.
                for(int i=0;i<n;i++){
                    float u=(float)i/n,v=(float)(i+1)/n;
                    var left=Vector3.Lerp(p,q,u);var right=Vector3.Lerp(p,q,v);
                    var ca=Vector3.Lerp(a,b,u)*2.65f;var cb=Vector3.Lerp(a,b,v)*2.65f;
                    var top=right;
                    if(n>1)top.y=left.y;
                    Quad(left-ca,top-cb,top+cb,left+ca,Pavers,15);
                    if(n>1){
                        if(rise>0)Quad(top+cb,top-cb,right-cb,right+cb,Brick);
                        else Quad(top-cb,top+cb,right+cb,right-cb,Brick);
                    }
                }
                if(start)Quad(lo+3.4f*a,lo-3.4f*a,p-2.72f*a,p+2.72f*a,Brick,15);
                if(end)Quad(hi-3.4f*b,hi+3.4f*b,q+2.72f*b,q-2.72f*b,Brick,15);
                for(int s=-1;s<=1;s+=2){
                    Vector3 u=s>0?q:p,v=s>0?p:q;
                    var ra=(s>0?b:a)*s;var rb=(s>0?a:b)*s;
                    var x=u+ra*2.72f;var y=v+rb*2.72f;
                    var i0=u+ra*2.16f;var i1=v+rb*2.16f;
                    var l=(s>0?hi:lo)+ra*3.4f;var r=(s>0?lo:hi)+rb*3.4f;
                    var m0=Vector3.Lerp(l,x,.56f);var m1=Vector3.Lerp(r,y,.56f);
                    Quad(l,r,m1,m0,BaseStone,15);
                    Quad(m0,m1,y,x,Brick,15);
                    var high=up*(detail?.8f:1.19f);
                    Quad(x,y,y+high,x+high,Brick,15);
                    Quad(i1-up*.35f,i0-up*.35f,i0+high,i1+high,Brick,15);
                    Quad(x+high,y+high,i1+high,i0+high,Lip);
                    if(!detail)continue;
                    Quad(x+ra*.04f-up*.21f,y+rb*.04f-up*.21f,y+rb*.04f,x+ra*.04f,Lip);
                    int teeth=Mathf.Max(1,Mathf.RoundToInt(run/2.18f));
                    for(int k=0;k<teeth;k++){
                        float t=(k+.18f)/teeth,w=(k+.82f)/teeth;
                        var c=Vector3.Lerp(x,y,t)+high;var d=Vector3.Lerp(x,y,w)+high;
                        var e=Vector3.Lerp(i0,i1,t)+high;var f=Vector3.Lerp(i0,i1,w)+high;
                        var h=up*.81f;
                        Quad(c,d,d+h,c+h,Brick,15);Quad(f,e,e+h,f+h,Brick,15);
                        Quad(e,c,c+h,e+h,Brick);Quad(d,f,f+h,d+h,Brick);
                        Quad(c+h,d+h,f+h,e+h,Lip);
                    }
                }
            }
            void Arch(float x,float z,float y,float r,float h){
                Box(2*r,.27f,y,y+h,Shade,0,x,z);
                var centre=V(x,y+h,z+.14f);
                for(int j=0;j<8;j++){
                    var a=V(Mathf.Cos(j*Mathf.PI/8),Mathf.Sin(j*Mathf.PI/8),0);
                    var b=V(Mathf.Cos((j+1)*Mathf.PI/8),Mathf.Sin((j+1)*Mathf.PI/8),0);
                    m.Tri(World(centre),World(centre+r*a),World(centre+r*b),Shade);
                    Quad(centre+r*a,centre+(r+.22f)*a,centre+(r+.22f)*b,centre+r*b,Lip);
                }
                for(int s=-1;s<=1;s+=2)Box(.21f,.31f,y,y+h,Pale,0,x+s*(r+.12f),z);
            }
            public void Watchtower(Vector3 p,Vector2 across,double lat,double lon){
                origin=p;yaw=Mathf.Atan2(across.y,across.x);
                int variant=(int)(lat*100000+lon*100000)%5;
                float r=variant==0?6.2f:5.4f;
                Loft(Rect(2*r+2.8f,2*r+2.8f,-6.4f),Rect(2*r,2*r,6.24f),BaseStone,15);
                Box(2*r+.4f,2*r+.4f,6.24f,6.62f,Lip);
                Box(2*r,2*r,6.62f,11.68f,Brick,15);
                Box(2*r+.45f,2*r+.45f,11.68f,12.05f,Lip);
                for(int i=0;i<4;i++){
                    yaw+=Mathf.PI*.5f;
                    Box(2*r,.65f,12,detail?12.65f:13.11f,Brick,15,0,r-.32f);
                    if(!detail)continue;
                    for(int j=-1;j<=1;j++){
                        bool door=j==0 && i%2==1;
                        Arch(j*3.04f,r+.019f,door?6.52f:8,door?1.06f:.62f,door?2.63f:1.61f);
                    }
                    for(int j=0;j<5;j++)Box(1.31f,.65f,12.62f,13.43f,Brick,15,(j-2)*r*.39f,r-.32f);
                    Box(.44f,.54f,6.63f,11.67f,Lip,0,r-.34f,r-.21f);
                }
                if(variant==0 || variant==2){
                    Box(6.8f,5.5f,12,14.73f,Brick,15);
                    Loft(Rect(8.2f,7,14.7f),Rect(4.2f,.27f,16.85f),0x4c4c48,17);
                    Box(4.56f,.42f,16.75f,17.06f,Dark);
                    if(detail)Arch(0,2.78f,12,.72f,1.53f);
                }
                origin=Vector3.zero;yaw=0;
            }
        }

        public static void Validate(string file){
            var sections=Read(file);
            int towers=0,examples=0,chains=0;
            double length=0;
            foreach(var s in sections){
                if(s.Start)chains++;
                var path=s.Path;
                bool tower=false;
                for(int i=0;i<path.Length;i++){
                    var p=path[i];
                    if(p.Tower && (i>0 || s.Start)){towers++;tower=true;}
                    if(i>0){
                        float distance=p.From(path[i-1].Lat,path[i-1].Lon).magnitude;
                        if(!(distance>0 && distance<12.1f))throw new InvalidDataException("Bad Great Wall spacing");
                        length+=distance;
                    }
                    p.Elevation=545+Mathf.Sin((float)((p.Lon-116)*1024))*24;
                }
                if(!tower || examples>=24)continue;
                examples++;
                var near=s.MeshData(true);var far=s.MeshData(false);
                if(near.Triangles<=far.Triangles || near.Triangles>32000 || far.Triangles>5000)
                    throw new InvalidDataException("Wall detail budget");
                foreach(var p in near.V)if(!(p.sqrMagnitude<1000000))throw new InvalidDataException("Invalid wall mesh");
            }
            if(towers!=1214 || chains!=410 || examples<24 || Math.Abs(length-411138)>50)
                throw new InvalidDataException("Great Wall data coverage");
        }
    }
}
