using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Centres are the individual towers, not the postal addresses. In local space
        // positive X runs east down a numbered street, positive Z uptown.
        public static readonly Mark[] Midtown={
            new Mark("Vanderbilt","One Vanderbilt",40.752974,-73.978543,37,427,-28.9f),
            new Mark("Park432","432 Park Avenue",40.761616,-73.971843,24,425.5f,-28.9f),
            new Mark("CentralPark","Central Park Tower",40.766393,-73.980782,31,472.4f,-28.9f),
            new Mark("Steinway","Steinway Tower, 111 West 57th Street",40.764854,-73.977532,14,435.3f,-28.9f),
            new Mark("Rockefeller","30 Rockefeller Plaza",40.758995,-73.979270,40,260,-28.9f),
            new Mark("MetLife","MetLife Building",40.753416,-73.976718,44,246.3f,-28.9f),
            new Mark("GrandCentral","Grand Central Terminal",40.752730,-73.977235,45,46,-28.9f),
            new Mark("UNHQ","UN Secretariat Building",40.748928,-73.968101,23,154,-28.9f),
            new Mark("Flatiron","Flatiron Building",40.741016,-73.989652,16,87,-28.9f),
            new Mark("Citigroup","Citigroup Center",40.758421,-73.970230,32,279,-28.9f),
            new Mark("Bryant","Bank of America Tower, One Bryant Park",40.755414,-73.984409,38,365.8f,-28.9f),
            new Mark("Hearst","Hearst Tower",40.766573,-73.983642,24,182,-28.9f)
        };
        public static bool MidtownModel(Batch b,Vector3 p,Mark item,bool far){
            Landmark Site(){
                b.Seed=(int)(item.Lat*10000)%3000;
                return new Landmark(b,p,item,far);
            }
            switch(item.Id){
                case "Vanderbilt":Site().Vanderbilt();break;
                case "Park432":Site().Park432();break;
                case "CentralPark":Site().CentralPark();break;
                case "Steinway":Site().Steinway();break;
                case "Rockefeller":Site().Rockefeller();break;
                case "MetLife":Site().MetLife();break;
                case "GrandCentral":Site().GrandCentral();break;
                case "UNHQ":Site().Secretariat();break;
                case "Flatiron":Site().Flatiron();break;
                case "Citigroup":Site().Citigroup();break;
                case "Bryant":Site().Bryant();break;
                case "Hearst":Site().Hearst();break;
                default:return false;
            }
            return true;
        }
        const int Mirror=0x779eb2, Limestone=0xdacdba, Bronze=0xb28b61;
        // Extruded corner rails, window reveals and stone pilasters. Single strips
        // are used instead of boxes for the repeated narrow spandrels.
        void NYStripe(Vector3 a,Vector3 b,float y,float h,int color,int style=0){
            var up=Vector3.up;
            Quad(a+up*y,b+up*y,b+up*(y+h),a+up*(y+h),color,style);
        }
        void NYFrame(float w,float d,float lo,float hi,int bays,int color,float gap=.31f,float x=0,float z=0){
            var a=Rect(w+.15f,d+.15f,0,x,z);
            for(int s=0;s<4;s++){
                var p=a[s];var q=a[(s+1)%4];
                int n=s%2==0?bays:Mathf.Max(2,Mathf.RoundToInt(bays*d/w));
                var v=(q-p).normalized*gap*.5f;
                for(int k=0;k<n;k++){
                    var r=Vector3.Lerp(p,q,(k+.5f)/n);
                    NYStripe(r-v,r+v,lo,hi-lo,color);
                }
            }
        }
        void Vanderbilt(){
            // Four interlocking, inclined wedges. Their inner edges line up with the
            // telescoping crown while the outer faces climb past the lower roofs.
            Box(55,51,-4,32,0x658999,3);
            var mast=V(7,0,9);
            for(int i=0;i<4;i++){
                float a=i*Mathf.PI*.5f;
                float top=new float[]{350,315,330,397}[i];
                float e=i==3?8:17;
                Vector3[] Plan(float y,float t){
                    var ring=Rect(Mathf.Lerp(42,e*2,t),Mathf.Lerp(36,e*2,t),y);
                    for(int j=0;j<4;j++){
                        var delta=V(Mathf.Lerp(10,8,t),0,Mathf.Lerp(12,8,t));
                        ring[j]=Rotate(ring[j]+delta,a)+mast*t;
                    }
                    return ring;
                }
                var low=Plan(23,0);var high=Plan(top,1);
                int color=i==1?0x6a8ba3:i==2?0x7897aa:0x89afbe;
                Loft(low,high,color,3,true,23);
                Loft(Plan(top-2.3f,1),Plan(top+.8f,1),Steel,16);
                for(int k=0;k<3;k++){
                    Beam(low[k],high[k],far?.88f:.53f,White,16,4);
                    if(far)continue;
                    int j=(k+1)%4;
                    for(int s=1;s<7;s++){
                        float t=s/7f;
                        Beam(Vector3.Lerp(low[k],low[j],t),Vector3.Lerp(high[k],high[j],t),.126f,0xccdad9,0,3);
                    }
                    for(float h=36;h<top-1;h+=4.6f){
                        float t=(h-23)/(top-23);
                        var p=Vector3.Lerp(low[k],high[k],t);var q=Vector3.Lerp(low[j],high[j],t);
                        var outwards=Vector3.Cross(q-p,Vector3.up).normalized*.16f;
                        NYStripe(p+outwards,q+outwards,0,.66f,0xd9e0db,16);
                    }
                }
                Beam(high[0],high[1],.63f,0xcfedff,5,4);
                Beam(high[1],high[2],.63f,0xcfedff,5,4);
            }
            // Summit glass terraces, lifts and beacon.
            Box(41,41,318,325,0x4f6877,4,3,3);
            Box(42,42,325,326,0xbbdef0,5,3,3);
            Box(19,16,346,397,0x668a9c,16,7,9);
            for(int s=-1;s<=1;s+=2){
                float x=7+s*9.73f;
                for(int j=0;j<5;j++){
                    float y=347+9.8f*j;
                    float z=9+(j%2==0?8:-8);
                    Beam(V(x,y,z),V(x,y+9.8f,18-z),.44f,0xcedeeb,5,4);
                    if(!far)Beam(V(x,y,1),V(x,y,17),.53f,White,16,4);
                }
            }
            Drum(8,1.81f,.49f,394,427,0xc9eaff,5,7,9);
            if(!far){
                for(int i=0;i<3;i++)Box(5,3,306,315,0x50728b,18,14+i*5,-15);
                for(int i=0;i<7;i++)Beam(V(-26+i*8,0,-24),V(-30+i*9,23,-30),1.13f,Steel);
                NYFrame(55,51,0,23,16,Steel);
            }
        }
        void Park432(){
            // 93 ft square, six square windows per face. Five double-height
            // mechanical zones have recessed cores and genuinely open corners.
            const int porcelain=0xf1ebde;
            float step=l.Height/90f;
            int low=0;
            for(int j=0;j<6;j++){
                int top=j==5?90:13+15*j;
                float y=low*step,h=top*step;
                var p=Rect(27.42f,27.42f,y);var q=Rect(27.42f,27.42f,h);
                for(int s=0;s<4;s++){
                    int k=(s+1)%4;
                    m.Face(World(p[s]),World(p[k]),World(q[k]),World(q[s]),Mirror,3,6*1.65f,(top-low)*3.9f,low*3.9f);
                }
                if(!far){
                    for(int k=0;k<=6;k++)for(int s=-1;s<=1;s+=2){
                        float x=(k-3)*4.51f;
                        Box(1.05f,1,y,h,porcelain,0,x,s*13.67f);
                        if(k>0 && k<6)Box(1,1.05f,y,h,porcelain,0,s*13.67f,x);
                    }
                    for(int k=low;k<top;k++)Box(28.24f,28.24f,k*step,k*step+1.23f,porcelain);
                }else NYFrame(27.5f,27.5f,y,h,6,porcelain,1.08f);
                Box(28.4f,28.4f,h-1.18f,h,porcelain);
                if(j<5){
                    Box(14,14,h,h+step*2,Dark,16);
                    if(far)NYFrame(26,26,h,h+step*2,3,porcelain,1.4f);
                    else for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k++){
                            Box(.92f,.92f,h,h+step*2,porcelain,0,s*13,k*12);
                            Box(.92f,.92f,h,h+step*2,porcelain,0,k*12,s*13);
                        }
                    Box(14.3f,14.3f,h+1,h+1.54f,0xffdf9b,5);
                }
                low=top+2;
            }
        }
        void CentralPark(){
            // The shaft cantilevers east over the edge of the retail podium.
            Box(58,58,-5,37,0x91acbb,3,-15,-5);
            Box(28,32,37,87,Mirror,4,-7);
            Box(38,32,87,332,Mirror,4,-2);
            Box(32,31,332,433,0x89a7ba,4,1);
            Box(22,29,433,l.Height,0x6c96ac,18);
            Box(8,12,88,433,0x6393af,3,13,-6);
            Box(7,6,37,346,0x6597aa,3,-8,-16);
            for(int i=0;i<4;i++){
                float lo=new float[]{37,87,332,433}[i],hi=new float[]{87,332,433,l.Height}[i];
                float w=new float[]{28,38,32,22}[i],d=new float[]{32,32,31,29}[i],x=new float[]{-7,-2,1,0}[i];
                Box(w+.46f,d+.46f,hi-2,hi,0xd2e7ef,i==3?5:16,x);
                if(far)continue;
                NYFrame(w,d,lo,hi,12,0xadc3cd,.17f,x);
                for(float h=lo+21;h<hi-6;h+=63){
                    Box(w+.39f,d+.39f,h,h+4,0x526873,16,x);
                    Box(w+.52f,d+.52f,h+4,h+4.72f,White,0,x);
                }
            }
            if(!far)for(int k=0;k<20;k++){
                float x=-43+k*2.85f;
                float r=.9f*Mathf.Sin(k*1.15f);
                Box(2.84f,2,1,36,Mirror,18,x,-34+r);
                Box(.18f,1.8f,1,36,White,0,x-1.33f,-34+r-.35f);
            }
        }
        void Steinway(){
            Box(18.3f,40,-5,51,Limestone,2,0,-1);
            Box(16,35,51,63,Pale,2,0,1);
            float[] levels={45,248,283,308,328,343,358,373,383,393,405,417,435.3f};
            for(int j=0;j<levels.Length-1;j++){
                float lo=levels[j],hi=levels[j+1],depth=23-1.73f*j,z=20-depth*.5f;
                Box(17.75f,depth,lo,hi,0x698a9c,3,0,z);
                Box(18,depth+.32f,hi-.71f,hi,0xffd895,5,0,z);
                if(far){
                    for(int s=-1;s<=1;s+=2)Box(.51f,depth,lo,hi,Limestone,0,s*9,z);
                    continue;
                }
                for(int s=-1;s<=1;s+=2){
                    for(int k=0;k<6;k++){
                        Box(.21f,.38f,lo,hi,Bronze,0,(k-2.5f)*2.86f,z+s*.5f*depth);
                    }
                }
            }
            // Each fluted terracotta pier terminates at a different south setback.
            if(!far)for(int s=-1;s<=1;s+=2)for(int j=0;j<13;j++){
                float z=-2.15f+j*1.727f,hi=levels[Mathf.Min(j+1,12)];
                Vector3 Edge(float y,float dz){
                    float q=Mathf.Sin(y*.047f+j*.68f);
                    return V(s*(9.06f+.24f*q),y,z+dz*(.57f+.24f*q));
                }
                for(float y=48;y<hi;y+=9){
                    float end=Mathf.Min(y+9,hi);
                    Quad(Edge(y,-1),Edge(y,1),Edge(end,1),Edge(end,-1),j%2==0?0xf3e6d4:0xd7c9b1,15);
                }
                Box(.2f,.14f,46,hi,Bronze,0,s*9,z-.8f);
            }
        }
        void Rockefeller(){
            // Radio City: the west annex, blind studio section, narrow observation slab.
            Box(158,55,-5,21,Limestone,2,-34);
            Box(34,48,21,64,0xcbbca6,2,-95);
            Box(36,43,21,44,0xb8a78b,15,-61);
            float[] sides={21,39,122,174,208,235,245,255};
            float[] widths={94,92,90,88,85,81,71};
            float[] depth={48,31,29,27,25,22,19};
            for(int j=0;j<widths.Length;j++){
                float w=widths[j],d=depth[j],a=sides[j],b=sides[j+1],x=(71-w)*.36f;
                Box(w,d,a,b,0xc4b7a3,2,x);
                Box(w+.51f,d+.51f,b-1.12f,b,0xdac9aa,15,x);
                if(!far)NYFrame(w,d,a,b,Mathf.RoundToInt(w/2.62f),0xd6c9b3,.65f,x);
                if(j>=4)Box(w+.63f,d+.63f,b-1.62f,b-1.23f,0xffd58a,5,x);
            }
            Box(52,14,255,258,0xad9d8a,15);
            Box(34,9,258,260,0xe2d1ae,15);
            if(far)return;
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<4;j++){
                    float z=s*(14+j*2.8f);
                    Box(3,2,0,20,White,15,44,z);
                }
                for(int j=0;j<8;j++){
                    float x=32-j*9.6f;
                    Box(.85f,.81f,39,122,White,15,x,s*15.7f);
                }
                Box(58,.45f,255.5f,257.8f,0x8db1bf,18,0,s*8.1f);
            }
            Box(1,21,0,20,0x524237,16,45.21f,0);
            for(int j=-3;j<4;j++){
                Box(2,.63f,0,20,Gold,0,46,j*3);
            }
        }
        void MetLife(){
            Box(89,94,-4,32,0xbaa995,2,0,5);
            Box(90,95,32,35,0xbdb6a8,15,0,5);
            Vector3[] Oct(float y,float k=1){
                return new[]{V(-20*k,y,21*k),V(22*k,y,21*k),V(45*k,y,14*k),V(45*k,y,-14*k),
                    V(22*k,y,-21*k),V(-20*k,y,-21*k),V(-45*k,y,-14*k),V(-45*k,y,14*k)};
            }
            Loft(Oct(35),Oct(234),0x786e62,4);
            Loft(Oct(234,1.005f),Oct(l.Height,1.005f),0xbbad97,15);
            foreach(float a in new float[]{35,80,156,229}){
                Loft(Oct(a,1.013f),Oct(a+4,1.013f),0x524e49,16);
                Loft(Oct(a+4,1.018f),Oct(a+4.8f,1.018f),0xcdbaa4);
            }
            var ring=Oct(0,1.009f);
            for(int j=0;j<8;j++){
                var a=ring[j];var b=ring[(j+1)%8];
                int n=Mathf.RoundToInt((a-b).magnitude/(far?4.3f:2.15f));
                for(int k=0;k<n;k++){
                    var p=Vector3.Lerp(a,b,k/(float)n);
                    Beam(p+Vector3.up*35,p+Vector3.up*234,far?.79f:.43f,0xcdbfae,0,4);
                }
            }
            for(int s=-1;s<=1;s+=2){
                NYStripe(V(-19,0,21.14f*s),V(21,0,21.14f*s),236.5f,7.5f,0x454547,16);
                if(far)continue;
                // Hand-laid luminous block lettering along the roof sign.
                int[][] word={new[]{17,27,21,21,17,17,17},new[]{0,0,14,17,31,16,15},
                    new[]{4,4,31,4,4,4,3},new[]{16,16,16,16,16,16,31},new[]{4,0,4,4,4,4,4},
                    new[]{3,4,14,4,4,4,4},new[]{0,0,14,17,31,16,15}};
                for(int k=0;k<7;k++)for(int row=0;row<7;row++)for(int c=0;c<5;c++){
                    if((word[k][row]&(16>>c))==0)continue;
                    float x=1-s*(6*k+c-20)*.83f;
                    NYStripe(V(x-.44f,0,s*21.26f),V(x+.44f,0,s*21.26f),242.7f-.89f*row,.95f,0xe8f2fc,5);
                }
            }
        }
        void GrandCentral(){
            // Beaux-Arts concourse and roof lantern. The three south windows use
            // actual circular upper lights, bronze ribs and freestanding columns.
            const int brass=0x73624d;
            Box(89,84,-4,21,0xcfc1a9,2);
            Box(87,85,20,22,White,15);
            Box(72,53,22,32,Limestone,15,0,-16);
            Box(75,54,31,33.3f,Pale,15,0,-16);
            Loft(Rect(70,48,33.3f,0,-15),Rect(59,34,42,0,-15),0x59736f,16);
            Box(58,33,42,43,0x677577,6,0,-15);
            Box(49,18,43,46,0x56756f,18,0,-15);
            Box(70,2,-2,32,0xd8cbb6,15,0,-42);
            int n=far?9:28;
            for(int k=-1;k<=1;k++){
                float x=k*21;
                NYStripe(V(x-8,0,-43.12f),V(x+8,0,-43.12f),9,12,0x415158,18);
                NYStripe(V(x-8,0,-43.12f),V(x+8,0,-43.12f),.5f,6,0x453c33,4);
                Vector3 Arch(int i,float r)=>V(x+r*Mathf.Cos(i*Mathf.PI/n),21+r*Mathf.Sin(i*Mathf.PI/n),-43.12f);
                for(int i=0;i<n;i++){
                    var a=Arch(i,8);var b=Arch(i+1,8);
                    m.Tri(World(V(x,21,-43.12f)),World(a),World(b),0x415158,18);
                    Quad(a,b,Arch(i+1,9),Arch(i,9),White,15);
                    if(!far)Beam(a,b,.22f,brass,0,4);
                }
                if(!far)for(int j=-5;j<=5;j++){
                    float d=j*1.39f;
                    Beam(V(x+d,9,-43.34f),V(x+d,21+Mathf.Sqrt(64-d*d),-43.34f),j%3==0?.29f:.095f,brass,0,4);
                    if(j%2==0)Beam(V(x+d,0,-43.6f),V(x+d,6,-43.6f),.23f,brass);
                }
                for(int s=-1;s<=1;s+=2){
                    float u=x+s*9.45f;
                    Drum(far?5:12,.98f,.77f,6,29,Pale,15,u,-43.48f);
                    Box(2.4f,2.4f,29,30.5f,White,15,u,-43.48f);
                    Box(2.35f,2.5f,0,8,Limestone,15,u,-43.48f);
                }
            }
            Box(68,3,6.8f,7.45f,0x82745a,0,0,-43);
            // Tiffany dial and sculptural silhouette.
            Ball(0,34,-44,2.55f,2.55f,Bronze,0,far?5:10,.38f);
            Ball(0,34,-44.59f,2.14f,2.14f,0xffe0a8,5,far?5:10,.29f);
            if(far)return;
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6;
                Beam(V(Mathf.Cos(a)*1.65f,34+Mathf.Sin(a)*1.65f,-45.25f),
                    V(Mathf.Cos(a)*2,34+Mathf.Sin(a)*2,-45.25f),.084f,Dark,0,4);
            }
            Beam(V(0,34,-45.31f),V(-1.24f,34.73f,-45.31f),.11f,Dark);
            Beam(V(0,34,-45.31f),V(.83f,35.55f,-45.31f),.091f,Dark);
            for(int j=-1;j<=1;j++){
                float y=j==0?38.6f:34.8f;
                Ball(j*4,y,-43.4f,.9f,2.44f,Pale,0,5);
                Ball(j*4,y+2.68f,-43.4f,.62f,.72f,White,0,5);
                Beam(V(j*4,y+1,-43.5f),V(j*5+1.33f,y-.68f,-43.6f),.33f,White);
                Beam(V(j*4,y+1,-43.5f),V(j*4-1.5f,y+1.34f,-43.6f),.31f,White);
            }
            for(int i=-6;i<=6;i++)Beam(V(i*5,33.32f,-39),V(i*4.21f,42.14f,-32),.23f,Steel);
        }
        void Flatiron(){
            // Fifth Avenue is the straight west face. Round off the acute corner
            // following Broadway and carry the projecting cornices around it.
            Vector3[] Wedge(float y,float k){
                int segments=far?3:10;
                var p=new Vector3[segments+3];
                p[0]=V(-10*k,y,-22*k);p[segments+2]=V(18*k,y,-22*k);
                for(int j=0;j<=segments;j++){
                    float a=Mathf.PI-j*2.697f/segments;
                    p[j+1]=V((-8.28f+1.72f*Mathf.Cos(a))*k,y,(36+1.72f*Mathf.Sin(a))*k);
                }
                return p;
            }
            Loft(Wedge(-4,1),Wedge(13,1),0xd4c2a1,2);
            Loft(Wedge(13,1),Wedge(72,1),0xb8a485,2);
            Loft(Wedge(72,1),Wedge(84,1),0xc9b595,2);
            Loft(Wedge(84,.958f),Wedge(l.Height,.958f),0x958876,6);
            foreach(float y in new float[]{5,13,18,71,74,82,83.4f}){
                float k=y>81?1.08f:1.04f;
                Loft(Wedge(y,k),Wedge(y+.66f,k),0xead8b7,15);
            }
            if(far)return;
            var ring=Wedge(0,1.013f);int n=ring.Length;
            foreach(int s in new int[]{0,n-2,n-1}){
                var a=ring[s];var b=ring[(s+1)%n];int count=Mathf.RoundToInt((b-a).magnitude/3.3f);
                for(int j=1;j<count;j++){
                    var p=Vector3.Lerp(a,b,j/(float)count);
                    Beam(p+Vector3.up*74,p+Vector3.up*82,.34f,Pale,15,6);
                    if(j%2==1)Beam(p,p+Vector3.up*13,.42f,Limestone,15,6);
                    if(j%3==1)Beam(p+Vector3.up*18,p+Vector3.up*71,.18f,Limestone,15,4);
                }
                NYStripe(a,b,13.71f,.31f,0xffd18a,5);
            }
        }
        void Secretariat(){
            const int marble=0xf1ebd9;
            Box(21.4f,85,-4,151,0x669c9c,3);
            for(int s=-1;s<=1;s+=2){
                Box(22,.91f,-4,152,marble,15,0,s*42.87f);
                Box(.67f,80,0,4,0x577573,4,s*10.85f);
                for(int k=-5;k<=5;k++)Box(.49f,.33f,0,151,Steel,16,s*10.71f,k*8.46f);
                if(!far){
                    for(int k=-29;k<=29;k++){
                        float z=k*1.41f;
                        NYStripe(V(s*10.78f,0,z-.057f),V(s*10.78f,0,z+.057f),4,147,0xb6c6c0);
                    }
                    for(int k=1;k<39;k++){
                        float y=3.87f*k;
                        NYStripe(V(s*10.83f,0,-42.5f),V(s*10.83f,0,42.5f),y,.37f,0xb4c3bb);
                    }
                }
            }
            Box(17,72,151,154,0xb8b8ab,16);
            foreach(float y in new float[]{20,59,106,146}){
                Box(21.87f,85,y,y+3.9f,0x405656,16);
                Box(22,85,y+3.72f,y+4,0xcbe2cf,5);
                if(!far)for(int j=1;j<6;j++)Box(22,85,y+.55f*j,y+.55f*j+.17f,Steel);
            }
        }
        void Citigroup(){
            // Four mid-face stilts leave the corners clear, including the church
            // on Lexington Avenue. The great sloping roof faces south.
            const int alu=0xddded5;
            Box(16,16,-4,35,0x626f73,16);
            for(int s=-1;s<=1;s+=2){
                Box(7,7,-4,35,alu,16,20*s);
                Box(7,7,-4,35,alu,16,0,20*s);
            }
            Box(48,45,34,234,0x4b6573,3);
            for(int k=0;k<50;k++){
                float y=34+4*k;
                if(far && k%2==1)continue;
                var p=Rect(48.32f,45.32f,0);
                for(int j=0;j<4;j++)NYStripe(p[j],p[(j+1)%4],y,far?3.64f:1.94f,alu,16);
            }
            var low=Rect(48,45,234);var high=Rect(48,45,234.36f);
            high[0].y=high[1].y=l.Height;
            Loft(low,high,alu,16);
            Beam(high[0]-Vector3.up*.46f,high[1]-Vector3.up*.46f,.46f,0xeaf8fe,5);
            if(!far){
                NYFrame(48.4f,45.4f,34,234,22,0x9caaaa,.091f);
                for(int k=1;k<24;k++){
                    float t=k/24f;
                    Beam(Vector3.Lerp(high[0],high[1],t)-Vector3.up*.18f,Vector3.Lerp(high[3],high[2],t),.18f,Steel,0,4);
                }
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<6;j++){
                        float y=240+5*j;
                        NYStripe(V(s*24.13f,0,y-252),V(s*24.13f,0,20),y,.65f,Steel,16);
                    }
                }
            }
        }
        void Bryant(){
            // The chamfer towards Bryant Park grows upward from the rectangular
            // base, opposite the ridge running to the tip of the screen wall.
            Box(119,58,-4,32,0x718d96,3,-29);
            Vector3[] Plan(float y,float k){
                return new[]{V(-29,y,28),V(28,y,28),V(28,y,-27+29*k),V(27-29*k,y,-28),
                    V(-30,y,-28),V(-30,y,-27+36*k)};
            }
            var rings=new[]{Plan(32,0),Plan(85,.018f),Plan(189,.55f),Plan(239,1)};
            for(int k=0;k<3;k++){
                var a=rings[k];var b=rings[k+1];
                Loft(a,b,0x80a5b4,3,k==2,a[0].y);
                for(int s=0;s<6;s++){
                    Beam(a[s],b[s],.63f,Steel,16,4);
                    if(far)continue;
                    int j=(s+1)%6;
                    int count=Mathf.Max(1,Mathf.RoundToInt((b[s]-b[j]).magnitude/3.15f));
                    for(int i=1;i<count;i++){
                        float t=i/(float)count;
                        Beam(Vector3.Lerp(a[s],a[j],t),Vector3.Lerp(b[s],b[j],t),.14f,0xb7c9cf,0,3);
                    }
                }
            }
            var lower=rings[3];var upper=Plan(240,1.32f);
            float[] height={255,249,245,279,264,257};
            for(int j=0;j<6;j++)upper[j].y=height[j];
            Loft(lower,upper,0x879eaa,18,false);
            for(int j=0;j<6;j++){
                int k=(j+1)%6;
                Beam(upper[j],upper[k],.52f,0xe1eff7,5);
                Beam(lower[j],upper[j],.42f,White);
                if(!far)for(int i=1;i<=6;i++){
                    float t=i/7f;
                    Beam(Vector3.Lerp(upper[j],upper[k],t),Vector3.Lerp(lower[j],lower[k],t),.16f,White,0,4);
                }
            }
            Box(30,23,239,249,0x74828a,16,-5);
            Drum(8,3,.33f,239,l.Height,0xf6fcfe,5,-5,-5);
            if(!far)for(int i=0;i<3;i++){
                float a=i*Mathf.PI*2/3;
                Beam(V(-5,246,-5)+Polar(4.1f,0,a),V(-5,363,-5),.32f,White);
            }
        }
        void Hearst(){
            const int alloy=0xd4dfe5;
            Box(51,39,-4,24,Limestone,2);
            Box(52,40,24,25,Pale,15);
            Box(41,30,25,41,0x526873,3);
            if(!far)for(int s=-1;s<=1;s+=2){
                for(int j=-2;j<=2;j++){
                    Box(1.86f,2,0,25,Pale,15,j*11.9f,s*19.4f);
                    if(j%2==0)Box(3.5f,3,19,27,0xdeceb8,15,j*11.9f,s*19.1f);
                }
                for(int j=-1;j<=1;j++)Box(2,1.71f,0,25,Pale,15,s*25.5f,j*9.36f);
            }
            // Eight alternating four-floor courses. At odd nodes the diagrid
            // folds inwards to form the characteristic triangular bird's mouths.
            Vector3[] Course(int k){
                float y=41+17.625f*k,d=k%2==0?.14f:7.75f;
                return new[]{V(-23+d,y,17),V(23-d,y,17),V(23,y,17-d),V(23,y,-17+d),
                    V(23-d,y,-17),V(-23+d,y,-17),V(-23,y,-17+d),V(-23,y,17-d)};
            }
            for(int k=0;k<8;k++){
                var a=Course(k);var b=Course(k+1);
                Loft(a,b,0x587f96,3,k==7,a[0].y);
                for(int j=0;j<8;j++){
                    int next=(j+1)%8;
                    Beam(a[j],b[j]-Vector3.up*.59f,.59f,alloy,0,far?3:5);
                    if(j%2!=0)continue;
                    int n=j%4==0?3:2;
                    void Rib(Vector3 from,Vector3 to){
                        if(k==7){
                            if(from.y>181)from.y-=.72f;
                            if(to.y>181)to.y-=.72f;
                        }
                        if(!far){Beam(from,to,.53f,alloy,0,5);return;}
                        var normal=Vector3.Cross(a[next]-a[j],Vector3.up).normalized;
                        var offset=Vector3.Cross(normal,(to-from).normalized)*.66f;
                        from+=normal*.19f;to+=normal*.19f;
                        Quad(from-offset,from+offset,to+offset,to-offset,alloy);
                    }
                    for(int i=0;i<n;i++){
                        float u=i/(float)n,v=(i+1f)/n;
                        var p=Vector3.Lerp(a[j],a[next],u);var q=Vector3.Lerp(b[j],b[next],u);
                        var r=Vector3.Lerp(a[j],a[next],v);var t=Vector3.Lerp(b[j],b[next],v);
                        if(k%2==0){
                            Rib(p,Vector3.Lerp(q,t,.5f));
                            Rib(r,Vector3.Lerp(q,t,.5f));
                        }else{
                            Rib(q,Vector3.Lerp(p,r,.5f));
                            Rib(t,Vector3.Lerp(p,r,.5f));
                        }
                    }
                    if(k==7 || !far)Beam(b[j]-Vector3.up*.33f,b[next]-Vector3.up*.33f,.33f,k==7?White:alloy,k==7?5:0,4);
                }
            }
        }
    }
}
