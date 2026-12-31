using System;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        public static readonly Mark[] Harbor={
            new Mark("Liberty","Statue of Liberty",40.689251,-74.044531,49,93,32.7f),
            new Mark("Oculus","World Trade Center Oculus",40.711545,-74.011413,57,47,-40.7f),
            new Mark("Woolworth","Woolworth Building",40.712388,-74.008190,33,241.4f,-31.6f),
            new Mark("Wall40","40 Wall Street",40.706965,-74.009692,25,283,-37),
            new Mark("Spruce8","8 Spruce Street (New York by Gehry)",40.710909,-74.005664,32,265.2f,38.7f),
            new Mark("BrooklynTower","The Brooklyn Tower",40.690553,-73.982249,22,315.3f,26.1f),
            new Mark("Williamsburgh","Williamsburgh Savings Bank Tower",40.685493,-73.977743,27,156,6.8f),
            new Mark("Hudson30","Goldman Sachs Tower, Jersey City",40.713014,-74.033788,43,238,-6)
        };
        public static bool HarborModel(Batch b,Vector3 p,Mark item,bool far,Batch glazing=null) {
            bool known=false;
            for(int i=0;i<Harbor.Length;i++)if(Harbor[i].Id==item.Id){known=true;break;}
            if(!known)return false;
            var a=new Landmark(b,p,item,far,glazing);
            b.Seed=(int)(item.Lat*10000)%9997;
            switch(item.Id){
                case "Liberty":a.LadyLiberty();break;
                case "Oculus":a.WtcOculus();break;
                case "Woolworth":a.Woolworth();break;
                case "Wall40":a.BankManhattan();break;
                case "Spruce8":a.Spruce();break;
                case "BrooklynTower":a.DimeTower();break;
                case "Williamsburgh":a.BankClock();break;
                case "Hudson30":a.Jersey();break;
                default:return false;
            }
            return true;
        }

        const int Verdigris=0x76a991,ShadowPatina=0x447d70,LimeStone=0xc2b69f,SlateNY=0x36404a;
        // A tapered rod oriented normal to its circular section, also used for the
        // folds in the copper drapery and for the antennae on the Gothic roofs.
        void NYTaper(Vector3 a,Vector3 b,float r,float s,int col,int n=6,int kind=0) {
            var axis=(b-a).normalized;
            var u=Vector3.Cross(axis,Math.Abs(axis.y)>.91f?Vector3.right:Vector3.up).normalized;
            var v=Vector3.Cross(axis,u);
            Vector3 radial(int i)=>u*Mathf.Cos(i*2*Mathf.PI/n)+v*Mathf.Sin(i*2*Mathf.PI/n);
            for(int i=0;i<n;i++){
                var c=radial(i);var d=radial(i+1);
                Quad(a+c*r,a+d*r,b+d*s,b+c*s,col,kind);
            }
        }
        void LadyLiberty(){
            const int granite=0xb4a489,stone=0xcabca2,copper=0x87b69d;
            int n=far?6:12;
            // Fort Wood and Hunt's granite pedestal.
            Vector3[] fort(float height,float r) {
                var p=new Vector3[22];
                for(int i=0;i<p.Length;i++)p[i]=Polar((i%2==0?1:.75f)*r,height,-(i+5.5f)*Mathf.PI/11);
                return p;
            }
            Loft(fort(-6,49),fort(9.6f,47),0x847666);
            if(!far)Loft(fort(9.6f,47.3f),fort(10.1f,47.3f),stone);
            Box(33,33,9.6f,13,granite);
            Loft(Rect(29,29,13),Rect(23,23,17.5f),stone);
            Box(24,24,17.5f,19.4f,granite);
            Loft(Rect(22,22,19.4f),Rect(16.1f,16.1f,35.7f),stone);
            Box(17.4f,17.4f,35.7f,37,granite);
            Box(15.4f,15.4f,37,42.8f,0x5f5a51);
            for(int i=0;i<4;i++){
                float a=i*Mathf.PI*.5f;
                for(int j=-3;j<=3;j++){
                    var c=Rotate(V(j*2.5f,0,-7.8f),a);
                    Box(1.27f,1.18f,37,42.8f,stone,0,c.x,c.z,a);
                }
                if(far)continue;
                for(int j=-2;j<=2;j++){
                    var c=Rotate(V(j*3.6f,0,-9.54f),a);
                    Box(1.1f,1.6f,24.5f,27.4f,SlateNY,0,c.x,c.z,a);
                }
                if(i==0)for(int j=0;j<7;j++){
                    float y=20+j*2.23f,w=22-(y-19.4f)*.365f+.08f;
                    Box(w,w,y,y+.11f,granite);
                }
            }
            Box(18,18,42.8f,43.9f,stone);
            Box(17.7f,17.7f,43.9f,44.15f,0xffdfab,5);
            Box(15.5f,15.5f,44.15f,46.94f,granite);
            Drum(12,7.45f,6.95f,46.94f,48,ShadowPatina);
            // Offset the hips, knee, rib cage and shoulders independently. The
            // long radial creases converge at the waist instead of a vertical tube.
            Vector3[] robe(float y,float x,float z,float w,float depth,float phase,float fold){
                int count=far?16:52;
                var points=new Vector3[count];
                for(int i=0;i<count;i++){
                    float a=-2*Mathf.PI*i/count;
                    float dr=fold*(Mathf.Sin(11*a+phase)+.48f*Mathf.Cos(7*a-phase));
                    float knee=Mathf.Max(0,-Mathf.Sin(a))*Mathf.Max(0,1-Math.Abs(y-55)/6f);
                    points[i]=V(x+(w+dr)*Mathf.Cos(a),y,z+(depth+dr)*Mathf.Sin(a)-1.06f*knee);
                }
                return points;
            }
            var hem=robe(47.8f,.3f,0,6.05f,5.37f,.1f,.49f);
            void pleat(float y,float x,float z,float w,float depth,float phase,float fold,int color){
                var ring=robe(y,x,z,w,depth,phase,fold);
                Loft(hem,ring,color,0,y>73);hem=ring;
            }
            pleat(50.1f,.3f,.05f,5.95f,5.15f,.16f,.5f,ShadowPatina);
            pleat(55,.18f,.24f,5.2f,4.1f,.64f,.48f,Verdigris);
            pleat(60,.49f,0,4.65f,3.83f,1.59f,.44f,Verdigris);
            pleat(64,.72f,.05f,4.82f,3.72f,2.8f,.39f,Verdigris);
            pleat(67,.27f,-.2f,3.88f,3.13f,3.7f,.31f,ShadowPatina);
            pleat(70,-.12f,-.38f,4.79f,3.57f,4.91f,.24f,copper);
            pleat(72.5f,-.22f,-.11f,5.2f,2.88f,5.34f,.29f,Verdigris);
            pleat(74.2f,-.32f,-.22f,1.7f,1.9f,5.58f,.18f,copper);
            if(!far)for(int j=0;j<6;j++){
                var last=V(-4.1f,67.7f-j*2.06f,.12f);
                for(int k=1;k<=9;k++){
                    float t=k/9f;
                    var u=V(-4.1f+8.76f*t,67.7f-j*2.06f+(5.1f+1.05f*j)*t*t,
                        -.12f-(3.87f+.19f*Mathf.Sin(j))*Mathf.Sin(t*Mathf.PI));
                    Beam(last,u,.29f,j%2==0?copper:Verdigris,0,5);last=u;
                }
            }
            // Head framed by the veil, chin and nose projecting beyond the hair.
            Drum(n,1.69f,1.31f,73.5f,76.7f,Verdigris,0,-.43f,-.82f);
            Ball(-.4f,77.54f,.22f,2.35f,3.1f,ShadowPatina,0,n,1.12f);
            Ball(-.4f,78.08f,-1.3f,1.65f,2.64f,copper,0,n,1.17f);
            if(!far){
                for(int side=-1;side<=1;side+=2){
                    float x=-.4f+side*.75f;
                    Ball(x,78.29f,-2.91f,.46f,.17f,ShadowPatina,0,4,.46f);
                    Beam(V(x-.48f,78.59f,-2.94f),V(x+.48f,78.59f,-2.94f),.145f,copper);
                    for(int i=0;i<4;i++){
                        var a=V(-.4f+side*.09f,79.92f+.09f*i,-2.87f+.17f*i);
                        var b=V(-.4f+side*(1.49f+.17f*i),78.9f,-2.13f+.21f*i);
                        Beam(a,b,.28f,Verdigris);Beam(b,b+V(.12f*side,-3,2),.37f,Verdigris);
                    }
                }
                NYTaper(V(-.4f,78.62f,-3),V(-.4f,77.45f,-3.54f),.13f,.31f,copper);
                Beam(V(-.8f,76.94f,-3.06f),V(0,76.94f,-3.06f),.079f,ShadowPatina);
            }
            Drum(n*2,2.55f,2.39f,79.71f,80.71f,Verdigris,0,-.4f,-.64f,1.17f);
            Drum(n*2,2.61f,2.59f,80.71f,80.99f,copper,0,-.4f,-.64f,1.17f);
            if(!far)for(int i=0;i<25;i++){
                float a=(i-12)*.133f;
                Box(.21f,.24f,79.9f,80.52f,0xeeb868,5,-.4f+2.48f*Mathf.Sin(a),-.64f-2.89f*Mathf.Cos(a),a);
            }
            for(int i=-3;i<=3;i++){
                float a=i*.48f;
                Vector3 ray=V(Mathf.Sin(a),Mathf.Cos(a),0);
                NYTaper(V(-.4f,79.83f,-.75f)+ray*1.05f,V(-.4f,79.83f,-.75f)+ray*5.72f,.54f,.034f,copper,5);
            }
            // Raised right arm and flared sleeve. A band of windows surrounds the flame.
            var elbow=V(-6.71f,77.2f,-2.31f);
            NYTaper(V(-3.4f,70.2f,-.48f),elbow,2.34f,3.25f,Verdigris,n);
            NYTaper(elbow,elbow+V(0,.16f,0),3.25f,1.6f,ShadowPatina,n);
            NYTaper(elbow,V(-7.63f,84,-3.7f),1.66f,1.16f,copper,n);
            const float tx=-7.9f,tz=-4;
            Ball(tx,84.24f,tz,1.53f,2.02f,Verdigris,0,n,1.08f);
            Drum(n,.65f,.68f,80.25f,86.41f,ShadowPatina,0,tx,tz);
            Drum(n,.96f,2.15f,85.92f,87.61f,copper,0,tx,tz);
            Drum(n,2.36f,2.36f,87.6f,88,ShadowPatina,0,tx,tz);
            if(!far)for(int i=0;i<18;i++){
                var a=V(tx,88,tz)+Polar(2.24f,0,i*Mathf.PI/9);
                Beam(a,a+V(0,.85f,0),.062f,Verdigris,0,4);
                Beam(a+V(0,.85f,0),V(tx,88.85f,tz)+Polar(2.24f,0,(i+1)*Mathf.PI/9),.08f,Verdigris,0,4);
            }
            Ball(tx,89.28f,tz,1.44f,1.5f,0xffb937,5,n);
            NYTaper(V(tx,89.64f,tz),V(tx+.64f,93,tz),1.33f,.045f,0xffcf51,n,5);
            NYTaper(V(tx-1,89.34f,tz),V(tx-1.68f,91.91f,tz),.62f,.03f,0xffa53c,n,5);
            // The tablet is inclined against the figure's left arm.
            NYTaper(V(3.4f,72,-.4f),V(6.2f,64,-.4f),2.34f,2.68f,Verdigris,n);
            NYTaper(V(6.2f,64,-.4f),V(7,69.4f,-4.46f),1.72f,1.27f,copper,n);
            Loft(Rect(4.23f,.61f,64.51f,4.23f,-4.16f,.53f),Rect(4.23f,.61f,71.48f,5.5f,-4.95f,.53f),ShadowPatina);
            Ball(7,68.49f,-4.23f,1,1.47f,copper,0,n);
            if(!far)for(int j=0;j<4;j++){
                Beam(V(7.5f,69.3f-j*.47f,-4.52f),V(5.87f,69.7f-j*.47f,-5.17f),.22f,copper);
                Beam(V(tx-1,85.36f-j*.71f,tz-1.03f),V(tx+.81f,85.23f-j*.71f,tz-1.36f),.36f,copper);
            }
        }
        void WtcOculus(){
            const int snow=0xf3f3ec,shadow=0xd8e0e1,lamp=0xffd39c;
            int count=far?26:72;
            var plaza=Ring(36,55,0,0,.325f);
            Loft(Ring(36,55,-3,0,.325f),plaza,0xcacac2);
            Loft(Ring(32,49,.01f,0,.298f),Ring(32,49,1.18f,0,.298f),SlateNY);
            // Matching arches and paired, outward-swept ribs. The ridge is glazed
            // separately so that light can pass through the length of the station.
            Vector3 section(int index,int side,int k){
                float t=2f*index/count-1;
                float x=53.35f*t;
                float h=Mathf.Sqrt(Mathf.Max(.012f,1-t*t));
                switch(k){
                    case 0:return V(x,1,side*(1.2f+15.6f*h));
                    case 1:return V(x*1.015f,5.9f+4.2f*h,side*(1.8f+15.5f*h));
                    case 2:return V(x*1.035f,9.31f+13.1f*h,side*(2.5f+11.51f*h));
                    case 3:return V(x*.999f,11.24f+20.2f*h,side*(1.61f+7.3f*h));
                    case 4:return V(x*.971f,12.26f+25.8f*h,side*(.52f+3.24f*h));
                    default:return V(x*(1.23f+.092f*t*t),43.68f+3.32f*t*t,side*(11.9f+15.6f*h));
                }
            }
            for(int s=-1;s<=1;s+=2)for(int i=0;i<=count;i++){
                for(int k=0;k<4;k++){
                    var a=section(i,s,k);var b=section(i,s,k+1);
                    Beam(a,b,far?.81f:(k<2?.58f:.49f),snow,0,far?3:5);
                    if(i==count)continue;
                    var c=section(i+1,s,k+1);var d=section(i+1,s,k);
                    if(s>0)GlassQuad(a,d,c,b,0x7896a0);
                    else GlassQuad(d,a,b,c,0x7896a0);
                    if(k==3 || k==0)Beam(b,c,k==3?.92f:.41f,shadow,0,4);
                    if(!far && (k==0 || k==3))Beam(a,d,.175f,lamp,5,4);
                }
                var hip=section(i,s,2);var tip=section(i,s,5);
                var elbow=hip+(tip-hip)*.25f+V(0,.81f,-1.1f*s);
                NYTaper(hip,elbow,far?.84f:.57f,far?.81f:.54f,snow,far?3:5);
                NYTaper(elbow,tip,far?.81f:.54f,.066f,snow,far?3:5);
                if(s<0 && i<count){
                    var a=section(i,1,4);var b=section(i,-1,4);
                    GlassQuad(a,section(i+1,1,4),section(i+1,-1,4),b,0x8eaeb9);
                    if(!far)Beam(a,b,.13f,snow,0,4);
                }
            }
            for(int i=0;i<=count;i+=count){
                for(int k=0;k<4;k++){
                    var a=section(i,-1,k);var b=section(i,1,k);
                    GlassQuad(a,b,section(i,1,k+1),section(i,-1,k+1),0x7396ac);
                    Beam(a,b,.31f,White,0,4);
                }
            }
        }
        void Spruce(){
            // School podium and the stepped T plan of the Gehry tower.
            NYTier(55,51,-3,19.5f,0x9b543f,11,3,0,2);
            Box(47,40,19.5f,23,0x628293,3,1);
            Vector3[] profile(float y)=>new[]{
                V(3.6f,y,18.5f),V(3.6f,y,9.3f),V(23.7f,y,9.3f),V(23.7f,y,-9.3f),
                V(2.3f,y,-9.3f),V(2.3f,y,-18.5f),V(-16.9f,y,-18.5f),V(-16.9f,y,18.5f)};
            var p=profile(23);
            const float h=262;
            for(int i=0;i<8;i++){
                var a=p[i];var end=p[(i+1)%8];
                var tangent=(end-a).normalized;
                var normal=Vector3.Cross(tangent,Vector3.up);
                float width=(end-a).magnitude;
                bool ripple=i!=5 && i!=6 && i!=0;
                int n=ripple?Mathf.CeilToInt(width/(far?4.85f:1.28f)):1;
                int rows=ripple?(far?9:37):1;
                float spans=Mathf.Round(width/1.55f)*1.65f;
                // A single UV grid per elevation maintains continuous window rows
                // across the changing reflectance of the corrugated metal.
                Vector3 node(int k,int j){
                    float t=k/(float)n;
                    float y=23+(h-23)*j/rows;
                    float wave=0;
                    if(ripple && k!=0 && k!=n){
                        float x=t*width;
                        float phi=x*.68f+1.48f*Mathf.Sin(y*.057f+i)+.62f*Mathf.Cos(.17f*x-y*.039f);
                        float curl=Mathf.Max(0,Mathf.Cos(phi));
                        wave=(.21f+1.73f*curl*curl+.4f*Mathf.Sin(.5f*phi+y*.075f))*
                            Mathf.Clamp01((h-y)/6)*Mathf.Clamp01((y-23)/6);
                    }
                    return V(a.x,y,a.z)+tangent*(width*t)+normal*wave;
                }
                for(int j=0;j<rows;j++)for(int k=0;k<n;k++){
                    var bottom=node(k,j);var top=node(k,j+1);
                    var next=node(k+1,j);var nextTop=node(k+1,j+1);
                    m.Face(World(bottom),World(next),World(nextTop),World(top),
                        0xc7d3d7,4,spans/n,72*3.9f/rows,72*3.9f*j/rows,k*spans/n);
                    if(!far && j>0 && ripple)
                        Quad(bottom+normal*.068f,next+normal*.068f,next+normal*.068f+V(0,.33f,0),
                            bottom+normal*.068f+V(0,.33f,0),0xb7c4ca,17);
                }
            }
            Box(20.5f,37,h,265.2f,Steel,17,-6.65f);
            Box(21.4f,18.6f,h,265.2f,Steel,17,13);
            for(int i=0;i<8;i+=2){
                var c=p[i]+V(0,241.8f,0);
                Drum(6,.27f,.27f,c.y,c.y+.4f,0x71221d,0,c.x,c.z);
                // The drums end flush with the roof. Keep the aperture above both slabs.
                m.ObstructionHead(World(c+Vector3.up*.58f));
            }
        }
        void DimeTower(){
            const int ebony=0x27292c,bronze=0xb68753,ebonyGlass=0x3d444c;
            // Long and short facets correspond to the six corners on DeKalb.
            // Coordinates are in east/north, so remove the instance rotation once.
            Vector3[] shell(float y,float s){
                var pts=new[]{V(-16.8f,0,5.6f),V(-9.1f,0,16),V(6.2f,0,15.6f),
                    V(16.6f,0,-3.8f),V(9,0,-16.5f),V(-6.4f,0,-15.6f)};
                for(int i=0;i<6;i++)pts[i]=Rotate(pts[i]*s,-yaw)+V(0,y,0);
                return pts;
            }
            void band(float lo,float hi,float size,int mat,int color){
                var a=shell(lo,size);var b=shell(hi,size);
                Loft(a,b,color,mat);
                for(int i=0;i<6;i++){
                    var length=a[(i+1)%6]-a[i];
                    int count=far?1:Mathf.CeilToInt(length.magnitude/1.63f);
                    for(int j=0;j<count;j++){
                        var offset=length*(j/(float)count);
                        bool edge=j==0;
                        var shoulder=a[i]+offset;
                        Beam(shoulder,b[i]+offset,edge?.47f:.19f,edge?ebony:bronze,0,4);
                        if(!far && edge){
                            var shift=length.normalized*.72f;
                            Beam(shoulder+shift,b[i]+shift,.19f,Gold,0,4);
                        }
                    }
                }
            }
            band(-4,19,1.33f,25,LimeStone);
            band(19,50,1.19f,4,ebonyGlass);
            band(50,118,1.11f,4,ebonyGlass);
            band(118,182,1.04f,4,ebonyGlass);
            band(182,186,1,26,ebony);
            band(186,237,1,4,ebonyGlass);
            band(237,244,.94f,26,ebony);
            band(244,285,.92f,4,ebonyGlass);
            band(285,298,.84f,4,ebonyGlass);
            band(298,306,.66f,26,ebony);
            var crown=shell(298,.849f);
            for(int i=0;i<6;i++){
                int n=far?2:8;
                for(int j=0;j<n;j++){
                    float t=j/(float)n;
                    var a=crown[i]+(crown[(i+1)%6]-crown[i])*t;
                    var top=a+V(0,17.3f-(i%3)*1.22f-Mathf.Sin(t*Mathf.PI)*5.6f,0);
                    float radius=far?.63f:.38f;
                    if(i==0 && j==0){
                        // Seal the first high fin at the radius of its amber collar.
                        BeaconPost(a,top,radius,.38f,.41f,4,bronze);
                        CrestBeacon(top-Vector3.right*.24f,.36f,3);
                    }else Beam(a,top,radius,j%2==0?bronze:ebony,0,4);
                    if(j==0)Beam(top-V(0,.45f,0),top,.41f,0xffbb79,5,4);
                }
            }
            Loft(shell(296.91f,.86f),shell(297.61f,.86f),0xffc083,5);
        }
        void BankClock(){
            const int ashlar=0xc7b89f,brick=0xb5a18a,brass=0x877456;
            NYTier(28,56,-4,18,ashlar,6);
            NYTier(25,54,18,79,brick,6);
            NYTier(22,43,79,91,brick,5);
            NYTier(17,26,91,111,brick,4);
            NYTier(15,19,111,119,ashlar,4);
            Box(12,12,119,138.1f,ashlar,26);
            Box(13.3f,13.3f,137.4f,138.8f,ashlar);
            for(int i=0;i<4;i++){
                float a=i*Mathf.PI*.5f;
                Vector3 dial(float radius,float t,float z)=>Rotate(V(radius*Mathf.Sin(t),128+radius*Mathf.Cos(t),z),a);
                int n=far?12:36;
                for(int j=0;j<n;j++){
                    float t=j*2*Mathf.PI/n,u=(j+1)*2*Mathf.PI/n;
                    m.Tri(World(dial(0,0,6.11f)),World(dial(3.91f,u,6.11f)),World(dial(3.91f,t,6.11f)),0xffe8bc,5);
                    Beam(dial(4,t,6.2f),dial(4,u,6.2f),.26f,brass,0,4);
                }
                for(int j=0;j<12;j++) {
                    float t=j*Mathf.PI/6;
                    Beam(dial(3.02f,t,6.29f),dial(3.62f,t,6.29f),.137f,SlateNY,0,4);
                }
                Beam(dial(0,0,6.48f),dial(2.22f,-.96f,6.48f),.18f,SlateNY,0,4);
                Beam(dial(0,0,6.48f),dial(2.92f,1.047f,6.48f),.14f,SlateNY,0,4);
            }
            Drum(12,6.11f,5.53f,138.8f,144.5f,brass,25);
            Drum(16,5.79f,5.77f,144.5f,145.53f,ashlar);
            for(int k=0;k<5;k++){
                float a=k*.303f,b=(k+1)*.303f;
                Drum(16,5.55f*Mathf.Cos(a),5.55f*Mathf.Cos(b),145.53f+6.33f*Mathf.Sin(a),145.53f+6.33f*Mathf.Sin(b),brass);
            }
            Drum(8,.42f,.09f,151.8f,156,Gold);
            if(far)return;
            for(int s=-1;s<=1;s+=2)for(int j=-2;j<=2;j++){
                var c=V(14.09f*s,9,j*10.4f);
                Box(.15f,6.7f,.1f,9,SlateNY,0,c.x,c.z);
                for(int k=0;k<8;k++){
                    Vector3 edge(int t)=>c+V(0,4.3f*Mathf.Sin(t*Mathf.PI/8),3.35f*Mathf.Cos(t*Mathf.PI/8));
                    m.Tri(World(c),World(edge(k)),World(edge(k+1)),SlateNY);
                    Beam(edge(k),edge(k+1),.43f,ashlar);
                }
                for(int k=-1;k<2;k++)Beam(c+V(0,-8.8f,k*1.7f),c+V(0,3.71f,k*1.7f),.12f,brass,0,4);
            }
        }
        void Jersey(){
            const int ocean=0x638698,seaGlass=0x4b728e;
            // Softly bowed elevations and a telescoping crown above the broad
            // riverfront trading floors. The basement extends west under the annex.
            Vector3[] plan(float y,float w,float d){
                int steps=far?2:6;
                var p=new Vector3[4*steps];
                for(int side=0;side<4;side++)for(int j=0;j<steps;j++){
                    float t=2*j/(float)steps-1;
                    var v=Rotate(V(t,0,1+.112f*(1-t*t)),side*(-.5f*Mathf.PI));
                    p[side*steps+j]=V(v.x*w,y,v.z*d);
                }
                return p;
            }
            void stories(float y,float h,float w,float d,int col){
                var start=plan(y,w,d);var roof=plan(h,w,d);
                Loft(start,roof,col,3);
                Loft(plan(h-1.4f,w+.41f,d+.41f),plan(h,w+.41f,d+.41f),Steel,17);
                for(int i=0;i<start.Length;i++){
                    if(far && i%2!=0)continue;
                    Beam(start[i],roof[i],.31f,Steel,0,4);
                }
            }
            Box(36,58,-3,32,seaGlass,4,-37,0);
            Box(36.7f,58.7f,31.85f,33,Steel,17,-37,0);
            stories(-4,43,31,30,ocean);
            stories(43,145,29,27.87f,seaGlass);
            stories(145,180,28.1f,26.94f,ocean);
            stories(180,210,27.1f,26.2f,seaGlass);
            stories(210,224,26.2f,25,ocean);
            Loft(plan(224,25.69f,24.7f),plan(237.35f,25.69f,24.7f),0x8aabb8,26);
            Loft(plan(237.35f,25.84f,24.8f),plan(238,25.84f,24.8f),0xc8e4ff,5);
            if(!far)for(int i=0;i<4;i++){
                float a=i*Mathf.PI/2;
                for(int j=-5;j<=5;j++){
                    float t=j/6f;
                    var c=Rotate(V(t,0,1+.112f*(1-t*t)),a);
                    c=V(c.x*25.84f,224,c.z*24.85f);
                    Beam(c,c+V(0,13.46f,0),.28f,Steel,0,4);
                }
            }
        }
        // Recessed facade with a cap moulding, pilasters and a light under the
        // cornice. The window material chooses lit rooms on a per-bay basis.
        void NYTier(float w,float d,float y,float roof,int stone,int bays,float cx=0,float cz=0,int mat=2){
            Box(w,d,y,roof,stone,mat,cx,cz);
            Box(w+.85f,d+.85f,roof-.81f,roof,stone,0,cx,cz);
            if(far)return;
            Box(w+.49f,d+.49f,roof-1.21f,roof-.98f,0xffcd86,5,cx,cz);
            for(int side=0;side<4;side++){
                float u=(side&1)==0?w:d,v=(side&1)==0?d:w;
                float a=side*Mathf.PI*.5f;
                for(int k=0;k<=bays;k++){
                    var p=Rotate(V(u*(k/(float)bays-.5f),0,v*.5f),a);
                    float r=k==0 || k==bays?.88f:.48f;
                    Box(r,r,y,roof-.2f,stone,0,p.x+cx,p.z+cz);
                }
            }
        }
        void Woolworth(){
            const int ivory=0xd3c7af,tan=0xbca687,malachite=0x689386;
            // U-plan podium, flanking Broadway's narrower projecting shaft.
            NYTier(55,43,-3,18,tan,10,-11);
            NYTier(28,43,18,116.5f,ivory,7,1.9f);
            for(int s=-1;s<=1;s+=2){
                NYTier(26.7f,13.4f,18,113,ivory,6,-25.23f,s*14.79f);
                NYTier(24.8f,11.8f,113,121,ivory,5,-25.23f,s*14.79f);
                if(!far)for(int i=0;i<=4;i++){
                    float x=-37+i*5.92f;
                    Drum(6,1.14f,.12f,120,127,tan,0,x,s*20.5f);
                }
            }
            NYTier(29.1f,29.1f,116.5f,169,ivory,7);
            NYTier(24,24,169,194,ivory,6);
            NYTier(21.3f,21.3f,194,211,tan,5);
            Loft(Rect(21.8f,21.8f,211),Rect(5,5,232),malachite);
            Drum(8,3.45f,2.3f,232,236,tan);
            Drum(8,2.61f,.22f,236,241.4f,malachite);
            for(int side=0;side<4;side++){
                float a=side*Mathf.PI*.5f;
                var p=Rotate(V(13.86f,0,13.86f),a);
                Drum(6,1.81f,1.81f,116,169.4f,ivory,0,p.x,p.z);
                Drum(6,1.91f,.18f,169.4f,181,tan,0,p.x,p.z);
                p=Rotate(V(10.5f,0,10.5f),a);
                Drum(6,1.83f,1.63f,194,211.7f,ivory,0,p.x,p.z);
                Drum(6,1.8f,.12f,211.7f,222,tan,0,p.x,p.z);
                if(far)continue;
                for(int j=-2;j<=2;j++){
                    p=Rotate(V(j*3.81f,211,11),a);
                    var tip=Rotate(V(j*.88f,232,2.48f),a);
                    Beam(p,tip,.29f,tan);
                    var peak=p+V(0,8.41f-Math.Abs(j)*1.34f,0);
                    for(int s=-1;s<=1;s+=2)
                        Beam(p+Rotate(V(s*1.86f,0,0),a),peak,.31f,ivory);
                    Beam(p,peak,.21f,0xffd591,5);
                }
            }
        }
        void BankManhattan(){
            const int brick=0xb9a992,cream=0xd9d0be,patina=0x4e8977;
            // NYC polygon 77845, already in the mark's -37 degree frame.
            // Pine Street is the long north edge. Split the roof at the
            // re-entrant corner so the light court stays open at both LODs.
            void BankWing(Vector3[] ring,float low,float high,int wall){
                for(int i=0;i<6;i++){
                    var a=ring[i];var b=ring[(i+1)%6];
                    var tangent=(b-a).normalized;
                    var outwards=Vector3.Cross(tangent,Vector3.up);
                    float span=(b-a).magnitude;
                    float angle=Mathf.Atan2(tangent.z,tangent.x);
                    Quad(a+Vector3.up*low,b+Vector3.up*low,b+Vector3.up*high,a+Vector3.up*high,wall,2);
                    var lip=(a+b)*.5f+outwards*.11f;
                    Box(span+.35f,.54f,high-.89f,high,cream,0,lip.x,lip.z,angle);
                    if(far)continue;
                    int count=Mathf.RoundToInt(span/4.15f);
                    for(int j=0;j<count;j++){
                        var p=Vector3.Lerp(a,b,j/(float)count)+outwards*.09f;
                        float w=j==0?.91f:.51f;
                        Box(w,.51f,low,high-.84f,wall,0,p.x,p.z,angle);
                        Box(w+.31f,.72f,high-1.97f,high-.85f,cream,0,p.x,p.z,angle);
                    }
                }
                Vector3 Top(int i)=>World(ring[i]+Vector3.up*high);
                m.Tri(Top(0),Top(1),Top(2),LimeStone);
                m.Tri(Top(0),Top(2),Top(3),LimeStone);
                m.Tri(Top(0),Top(3),Top(5),LimeStone);
                m.Tri(Top(3),Top(4),Top(5),LimeStone);
            }
            BankWing(new[]{V(18,0,30),V(23,0,-30),V(-22,0,-28),
                           V(-24,0,10),V(-45,0,9),V(-46,0,31)},-4,28,cream);
            BankWing(new[]{V(16.8f,0,27),V(20,0,-24),V(-20,0,-23),
                           V(-21,0,12),V(-42,0,11),V(-43,0,28)},28,87,brick);
            NYTier(36.7f,31,87,129,brick,7,0,-5);
            NYTier(32,28,129,148,brick,7,0,-2);
            NYTier(26.2f,26.2f,148,225,brick,6);
            NYTier(24,24,225,231,cream,5);
            NYTier(22.8f,22.8f,231,238,cream,4);
            Loft(Rect(23.7f,23.7f,238),Rect(3.65f,3.65f,262),patina);
            Box(4,4,262,266,0x896e4e);
            Box(4.28f,4.28f,266,267,Gold,5);
            Drum(8,1.05f,.19f,267,282.5f,Steel);
            Drum(6,.38f,.28f,282.5f,283,0x71221d,0);
            m.ObstructionHead(World(V(0,282.75f,0)));
            if(far)return;
            for(int i=0;i<4;i++){
                float a=i*Mathf.PI*.5f;
                for(int j=-2;j<3;j++){
                    var start=Rotate(V(j*5.86f,238,11.92f),a);
                    var end=Rotate(V(j*.9f,262,1.91f),a);
                    Beam(start,end,.135f,0x8ab6a6,0,4);
                    if(j!=0)continue;
                    for(int k=1;k<=3;k++){
                        var p=start+(end-start)*(.17f*k);
                        Box(3.45f,1.37f,p.y-1.18f,p.y+1.18f,cream,0,p.x,p.z,a);
                        p+=Rotate(V(0,0,.52f),a);
                        Box(2.82f,.45f,p.y-.76f,p.y+.76f,SlateNY,0,p.x,p.z,a);
                    }
                }
            }
        }
    }
}
