using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] NYModernSet={
            new Mark("Verre","53 West 53, Tower Verre",40.761821,-73.978156,22,320,-28.9f),
            new Mark("Vessel","Vessel, Hudson Yards",40.753804,-74.002161,24,46,-28.9f),
            new Mark("Shed","The Shed, Hudson Yards",40.75328,-74.00271,26,36.6f,-28.9f),
            new Mark("NYTimes","The New York Times Building",40.755787,-73.989391,40,318.8f,-28.9f),
            new Mark("WinterGarden","Winter Garden at Brookfield Place",40.71309,-74.01527,32,37,82)
        };
        bool BuildNYModern(){
            switch(l.Id){
                case "Verre":TowerVerre();break;
                case "Vessel":CopperStairs();break;
                case "Shed":ShedHall();break;
                case "NYTimes":TimesBuilding();break;
                case "WinterGarden":WinterAtrium();break;
                default:return false;
            }
            return true;
        }
        const int NyAmber=0xffcf86,NySteel=0xb8bcbd,NyFrame=0x38454c;
        // Irregular diagrid. Each sloping bay ends at a different ridge.
        void TowerVerre(){
            Box(38,59,-4,12,0x394754,3);
            float[] tops={221,273,320,296,247};
            for(int k=0;k<5;k++){
                float top=tops[k],x=(k-2)*7.45f;
                var low=Rect(7.45f,59,10,x,0);
                var waist=Rect(7.45f,49-k%2*3,96,x,-1);
                var head=Rect(7.45f,17+k,top-45,x,3);
                var peak=Rect(7.45f,1.8f,top,x,7);
                for(int i=0;i<4;i++)peak[i].y-=(i==0 || i==3)==(k<3)?0:7.4f;
                Vector3[][] plans={low,waist,head,peak};
                for(int p=0;p<3;p++){
                    var a=plans[p];var b=plans[p+1];
                    Loft(a,b,k%2==0?0x4b6370:0x5b7181,3,p==2,a[0].y);
                    for(int side=0;side<4;side++){
                        if(side==1 && k!=4 && p<2 || side==3 && k!=0 && p<2)continue;
                        int next=(side+1)%4;
                        var off=Vector3.Cross(a[next]-a[side],Vector3.up).normalized*.16f;
                        var bl=a[side]+off;var br=a[next]+off;var tl=b[side]+off;var tr=b[next]+off;
                        int n=Mathf.Max(1,Mathf.RoundToInt((tl.y-bl.y)/(side%2==1?42:28)));
                        Beam(bl,tl,.43f,0x383437,0,4);
                        for(int j=0;j<n;j++){
                            bool flip=(k+p+j+side)%2==0;
                            var u=Vector3.Lerp(flip?bl:br,flip?tl:tr,j/(float)n);
                            var v=Vector3.Lerp(flip?br:bl,flip?tr:tl,(j+1f)/n);
                            Beam(u,v,side%2==0?.41f:.64f,0x403c3a,0,4);
                            if(!far){
                                Beam(u+off*2,v+off*2,.112f,0xb5a58e,0,3);
                                if((k+p+j)%3==0){
                                    float f=(j+.3f)/n;
                                    var l=Vector3.Lerp(bl,tl,f);var r=Vector3.Lerp(br,tr,f);
                                    NYStripe(Vector3.Lerp(l,r,.22f),Vector3.Lerp(l,r,.61f),0,1.1f,NyAmber,5);
                                }
                            }
                        }
                        if(!far && side%2==1)for(int j=1;j<5;j++)
                            Beam(Vector3.Lerp(bl,br,j*.2f),Vector3.Lerp(tl,tr,j*.2f),.14f,0x403e3a,0,3);
                        if(p==2)Beam(tl,tr,.24f,0xe0c79a,0,4);
                    }
                }
            }
            for(int j=-2;j<=2;j++){
                Box(.93f,60,0,12,0x3d3936,0,7.45f*j,0);
                if(!far)Box(5.9f,59.25f,3.65f,4.19f,NyAmber,5,7.45f*j,0);
            }
        }
        // V-shaped stair flights on a flared hexagon. The central well
        // remains empty at every level, including the distant model.
        void CopperStairs(){
            const int copper=0xb87552,under=0x79452e;
            Drum(24,11,10.5f,-2,1.25f,0xaaa59e);
            void span(Vector3 a,Vector3 b,float w,bool stairs){
                var u=Vector3.up;
                var h=Vector3.Cross(b-a,u).normalized*w*.5f;
                var d=u*.81f;
                var left=a+h;var right=b+h;
                Quad(a-h-d,b-h-d,b+h-d,a+h-d,under);
                Quad(a-h,b-h,b-h-d,a-h-d,copper);
                Quad(left-d,right-d,right,left,copper);
                if(!far && stairs){
                    int n=12;
                    for(int j=0;j<n;j++){
                        var p=Vector3.Lerp(a,b,j/(float)n);var q=Vector3.Lerp(a,b,(j+1f)/n);
                        var r=V(p.x,q.y,p.z);
                        Quad(p-h,p+h,r+h,r-h,0x8d5e4a);
                        Quad(r+h,q+h,q-h,r-h,0x6e6661);
                    }
                }else Quad(a+h,b+h,b-h,a-h,0x6e6560);
                for(int s=-1;s<=1;s+=2){
                    var p=a+h*s;var q=b+h*s;
                    GlassQuad(p,q,q+u*1.23f,p+u*1.23f,0x94a8ab);
                    if(!far){
                        Beam(p+u*1.23f,q+u*1.23f,.068f,NyFrame,0,3);
                        Beam(p-u*.17f,q-u*.17f,.041f,NyAmber,5,3);
                    }
                }
            }
            for(int level=0;level<8;level++){
                float r=10.15f+level*1.7f,y=2.6f+level*5.6f;
                for(int k=0;k<6;k++){
                    float a=k*Mathf.PI/3;
                    var p=Polar(r,y+2.8f,a);var q=Polar(r,y+2.8f,a+Mathf.PI/3);
                    var middle=(p+q)*.5f-Vector3.up*2.8f;
                    var l=Vector3.Lerp(p,middle,.68f);l.y=y;
                    var t=Vector3.Lerp(q,middle,.68f);t.y=y;
                    span(l,p,2.9f,true);span(l,t,2.9f,false);span(t,q,2.9f,true);
                    if(level<7){
                        var upper=Polar((r+1.7f)*.8660254f,y+5.6f,a+Mathf.PI/6);
                        var inner=p-Polar(2.1f,0,a);
                        span(inner,upper,1.9f,true);
                    }
                    if(level==0){
                        var anchor=Polar(7.7f,1.19f,a+Mathf.PI/6);
                        Beam(anchor,middle,1.38f,under,0,6);
                    }
                }
            }
        }
        // The Shed in its parked configuration. Tessellate each inflated
        // ETFE cushion independently, keeping the perimeter on its steel seam.
        void ShedHall(){
            Box(44,39,-2,33,0x495e64,3);
            void pillow(Vector3 a,Vector3 b,Vector3 c,Vector3 normal,int tint){
                var centre=(a+b+c)/3+normal*.89f;
                var p=new[]{a,b,c};
                for(int j=0;j<3;j++){
                    var u=p[j];var v=p[(j+1)%3];
                    if(Vector3.Dot(Vector3.Cross(v-u,centre-u),normal)<0){var temp=u;u=v;v=temp;}
                    if(far)m.Tri(World(u),World(v),World(centre),tint);
                    else{
                        var q=Vector3.Lerp(u,centre,.32f)+normal*.33f;
                        var r=Vector3.Lerp(v,centre,.32f)+normal*.33f;
                        Quad(u,v,r,q,tint);
                        m.Tri(World(q),World(r),World(centre),tint);
                        Beam(u,v,.074f,0x93989a,0,3);
                    }
                }
            }
            var points=Rect(46,41,0);
            for(int s=0;s<4;s++){
                var u=points[s];var v=points[(s+1)%4];
                var normal=Vector3.Cross(v-u,Vector3.up).normalized;
                Vector3 pt(float t,float h)=>Vector3.Lerp(u,v,t)+Vector3.up*h;
                for(int k=0;k<6;k++){
                    var a=pt(k/6f,9);var b=pt((k+1)/6f,9);
                    var c=pt(k/6f,36.6f);var d=pt((k+1)/6f,36.6f);
                    var mid=(a+d)*.5f+normal*.18f;
                    pillow(a,b,mid,normal,0xc4c7c3);
                    pillow(b,d,mid,normal,0xe4e4da);
                    pillow(c,d,mid,normal,0xcdd1cc);
                    pillow(a,c,mid,normal,0xd5d7d2);
                    if(s%2==0){
                        var foot=pt((k+k%2)/6f,1.85f);
                        pillow(a,b,foot,normal,0xc8ccc9);
                    }
                    var lower=pt(k/6f,0);
                    GlassQuad(lower,pt((k+1)/6f,0),b,a,0x89a5ab);
                    Beam(lower,a,.17f,NyFrame,0,4);
                    if(!far)Beam(a,b,.092f,NyAmber,5,4);
                }
            }
            Box(46,41,34.5f,36.6f,0xc2c8c4);
            foreach(int sign in new[]{-1,1}){
                Box(60,.43f,-.35f,.09f,NyFrame,0,2,sign*20.5f);
                for(int j=-1;j<=1;j++){
                    var hub=V(15.333f*j,.99f,20.5f*sign);
                    for(int t=-1;t<=1;t+=2){
                        var wheel=hub+Vector3.right*t*1.06f;
                        Beam(wheel-Vector3.forward*.53f,wheel+Vector3.forward*.53f,.94f,NySteel,0,far?6:16);
                        Beam(wheel-Vector3.forward*.58f,wheel+Vector3.forward*.58f,.36f,NyFrame,0,8);
                    }
                }
            }
        }
        void TimesBuilding(){
            const int ceramic=0xd3d5d3,post=0x787f82;
            // West newsroom podium and a separate, cruciform tower. Screens
            // extend past the roof. Consolidate the many individual ceramic
            // rods into opaque spandrels at this scale to limit aliasing.
            Box(60,55,-2,26.4f,0x667985,3,-59);
            Box(60.8f,55.8f,26.4f,27.1f,post,0,-59);
            Box(36,42,27.1f,30.8f,0x99a5a5,0,-58);
            Box(58,40,-3,228,0x667a85,3);
            Box(42,56,-3,227.7f,0x83969e,3);
            Box(29,27,228,235.6f,post);
            for(int side=0;side<4;side++){
                float a=side*Mathf.PI*.5f;
                var normal=Rotate(Vector3.forward,a);
                float z=side%2==0?28.6f:29.6f,w=side%2==0?21.6f:20.6f;
                Vector3 pos(float x,float y,float depth=0)=>Rotate(V(x,y,z+depth),a);
                // Exposed corner steel frames. Deeper diagonals survive
                // distance, while the narrow cross-ties drop out at far LOD.
                float sign=side%2==0?1:-1;
                for(int s=-1;s<=1;s+=2){
                    var baseP=pos(s*(w+.69f),0,-1.7f);
                    Beam(baseP,baseP+Vector3.up*229,.61f,post,0,4);
                    Beam(pos(w*s,8),pos(w*s,256),.48f,ceramic,0,4);
                    for(int j=0;j<8;j++){
                        var p=pos(s*(w+.62f),6+27.7f*j,j%2==0?-8.8f:-1.51f);
                        var q=pos(s*(w+.62f),6+27.7f*(j+1),j%2==0?-1.51f:-8.8f);
                        Beam(p,q,.42f,post,0,4);
                    }
                }
                if(!far){
                    for(int j=0;j<50;j++){
                        float y=9+j*4.33f;
                        NYStripe(pos(-w,y),pos(w,y),0,1.58f,ceramic);
                        if((j+side)%4==0){
                            float x=sign*((j*7)%28-16);
                            NYStripe(pos(x,y+1.7f,-.11f),pos(x+6,y+1.7f,-.11f),0,.85f,NyAmber,5);
                        }
                    }
                    for(int j=-2;j<=2;j++){
                        Beam(pos(w*j/3,0),pos(w*j/3,256),.174f,NySteel,0,4);
                        Beam(pos(w*j/3,0,-.84f),pos(w*j/3,7.5f,-.84f),.39f,post,0,4);
                    }
                }else{
                    Quad(pos(-w,9),pos(w,9),pos(w,228),pos(-w,228),0xc1cacc,3);
                }
                for(int j=0;j<11;j++){
                    var a1=pos(-w,227+j*2.5f);var b1=pos(w,227+j*2.5f);
                    NYStripe(a1,b1,0,j==10?.95f:1.46f,NySteel);
                }
                for(int j=-2;j<=2;j++)
                    Beam(pos(w*j/3,226),pos(w*j/3,256),.26f,post,0,4);
                Beam(pos(-w,256),pos(w,256),.24f,ceramic,0,4);
                Beam(pos(-w,7.5f),pos(w,7.5f),.28f,NyAmber,5,4);
                Beam(pos(0,253,-z),pos(w*.45f,235,-z+.25f*w),.38f,post,0,4);
            }
            Drum(10,1.95f,1.06f,235,264,post);
            Drum(10,1.06f,.54f,264,295,NySteel);
            Drum(8,.54f,.2f,295,318.45f,ceramic);
            Drum(6,.41f,.32f,318.45f,318.8f,0x71221d,0);
            m.ObstructionHead(World(V(0,318.625f,0)));
        }
        void WinterAtrium(){
            const int frame=0x42575f,stone=0x886f67;
            const float spring=20;
            int n=far?12:24;
            Vector3 point(int i,float r,float z){
                float a=Mathf.PI*i/n;
                return V(r*Mathf.Cos(a),spring+r*Mathf.Sin(a),z);
            }
            Box(42,66,-2,.44f,0x998d80);
            // Barrel vault with a projecting glass collar and a recessed
            // semicircular window. Keep a view through to the palms.
            for(int i=0;i<n;i++){
                var a=point(i,16.8f,32);var b=point(i+1,16.8f,32);
                var c=point(i+1,16.8f,-31);var d=point(i,16.8f,-31);
                GlassQuad(a,b,c,d,0x869fae);
                Beam(a,d,.108f,frame,0,4);
                var u=point(i,13.1f,32);var v=point(i+1,13.1f,32);
                var p=point(i,13.1f,26);var q=point(i+1,13.1f,26);
                GlassQuad(u,a,b,v,0x6f929f);
                GlassQuad(u,v,q,p,0x97b4bf);
                Beam(u,v,.2f,frame,0,4);
                Beam(u,a,.12f,frame,0,4);
                var mid=V(0,spring,26);
                if(far || glass==null)m.Tri(World(mid),World(p),World(q),0x82a4b3,3);
                else glass.Tri(World(mid),World(p),World(q),0x82a4b3);
                if(i%2==0)Beam(mid,p,.098f,frame,0,4);
                m.Tri(World(V(0,spring,-31)),World(c),World(d),0x6d8996,3);
                if(!far)for(int k=1;k<4;k++)
                    Beam(point(i,k*3.3f,26),point(i+1,k*3.3f,26),.073f,frame,0,4);
            }
            for(int j=0;j<=10;j++){
                float z=32-6.3f*j;
                for(int i=0;i<n;i++)Beam(point(i,16.8f,z),point(i+1,16.8f,z),j%3==0?.2f:.132f,frame,0,4);
            }
            Box(33.6f,.42f,0,20,0x6d8996,3,0,-31);
            foreach(int s in new[]{-1,1}){
                Box(10,56,-1,16.3f,stone,0,s*21.8f,-2);
                Box(10.3f,56.3f,16.3f,17.1f,0xc2bbb4,0,s*21.8f,-2);
                var p=V(s*16.8f,0,32);var q=V(s*13.1f,0,32);
                var r=V(s*13.1f,0,26);
                var h=Vector3.up*spring;
                GlassQuad(p,q,q+h,p+h,0x74949e);
                GlassQuad(q,r,r+h,q+h,0x869faa);
                GlassQuad(p,p+h,p+h-Vector3.forward*63,p-Vector3.forward*63,0x74949e);
                Beam(q,q+h,.18f,frame,0,4);
                Beam(p,p+h,.18f,frame,0,4);
                for(int j=0;j<4;j++)
                    Box(7.8f,.21f,1+j*3.6f,3.45f+j*3.6f,frame,3,s*21.8f,26.08f);
                if(!far)for(int j=0;j<8;j++){
                    float z=18-5.8f*j,x=s*8.1f;
                    var head=V(x+.51f*Mathf.Sin(j),12+j%3,z);
                    Beam(V(x,.44f,z),head,.31f,0x806856,0,6);
                    Beam(V(x,.55f,z),V(x,1.2f,z),.82f,NyAmber,5,6);
                    for(int k=0;k<8;k++){
                        float angle=(k+j*.44f)*Mathf.PI/4;
                        var off=Polar(.54f,0,angle+Mathf.PI*.5f);
                        var bend=head+Polar(1.91f,1.7f,angle);
                        var tip=head+Polar(3.8f,k%2==0?-.65f:.26f,angle);
                        Quad(head,bend-off,tip,bend+off,k%2==0?0x48644b:0x5d7741);
                    }
                }
            }
            for(int k=-5;k<=5;k++){
                var a=V(k*2.62f,0,26);
                Beam(a,a+Vector3.up*spring,.094f,frame,0,4);
                if(k==5)break;
                var b=a+Vector3.right*2.62f;
                GlassQuad(a,b,b+Vector3.up*spring,a+Vector3.up*spring,0x89a6b1);
            }
            for(int k=1;k<=8;k++)Beam(V(-13.1f,k*2.5f,26),V(13.1f,k*2.5f,26),.09f,frame,0,4);
            Beam(V(-12,4,26.12f),V(12,4,26.12f),.11f,NyAmber,5,4);
        }
    }
}
