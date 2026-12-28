using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] OrientSet={
            new Mark("AngkorWat","Angkor Wat",13.41250,103.86690,125,65),
            new Mark("Borobudur","Borobudur",-7.607874,110.203751,63,35.4f),
            new Mark("Shwedagon","Shwedagon Pagoda",16.798354,96.149705,64,112),
            new Mark("Himeji","Himeji Castle",34.83944,134.69389,45,46.4f),
            new Mark("Dayan","Giant Wild Goose Pagoda",34.219842,108.959354,26,64.1f),
            new Mark("Boudha","Boudhanath Stupa",27.72139,85.36194,41,36)
        };
        bool BuildOrient(){
            switch(l.Id){
                case "AngkorWat": KhmerCourt(); break;
                case "Borobudur": JavaMandala(); break;
                case "Shwedagon": YangonStupa(); break;
                case "Himeji": WhiteHeron(); break;
                case "Dayan": GoosePagoda(); break;
                case "Boudha": KathmanduStupa(); break;
                default: return false;
            }
            return true;
        }
        const int SandKh=0xa68c70, ShadeKh=0x654e40, GiltOr=0xe8aa3e, SunOr=0xffda76, GapOr=0x302924;
        const float QuarterOr=Mathf.PI/2;

        // Local X runs along a facade and local Z points outward.
        void OrientPanel(Vector3 p,float a,float w,float h,int c){
            var u=Rotate(V(w*.5f,0,0),a);
            var v=V(0,h,0);
            Quad(p-u,p+u,p+u+v,p-u+v,c);
        }
        void OrientFlight(float nearEdge,float run,float bottom,float rise,float width,int count,int col){
            if(far)count=Mathf.Min(count,4);
            for(int side=0;side<4;side++){
                float a=side*QuarterOr;
                for(int i=0;i<count;i++){
                    float d=run/count;
                    var p=Rotate(V(0,0,nearEdge+d*(i+.5f)),a);
                    Box(width,d+.04f,bottom-.15f,bottom+rise*(count-i)/count,col,0,p.x,p.z,a);
                }
            }
        }
        void KhmerCourt(){
            // Three nested precincts. The west half of the first court is longer.
            for(int level=0;level<3;level++){
                float w=new[]{187f,115,58}[level],d=new[]{215f,100,58}[level];
                float x=level==0?-16:0, baseY=level==0?-2:level==1?3:10, y=level==0?3:level==1?10:23;
                Loft(Rect(w+10,d+10,baseY,x),Rect(w+6,d+6,y,x),SandKh);
                Box(w+8,d+8,y-.5f,y-.06f,ShadeKh,0,x);
                for(int side=0;side<4;side++){
                    float a=side*QuarterOr,length=side%2==0?w:d;
                    Vector3 p=V(x,0,0)+Rotate(V(0,0,(side%2==0?d:w)*.5f),a);
                    KhmerHall(p,length,a,y);
                    KhmerGate(p.x,p.z,y);
                    var q=p+Rotate(V(length*.5f,0,0),a);
                    if(level<2)KhmerGate(q.x,q.z,y);
                    else KhmerLotus(q.x,q.z,y,51,6.6f);
                }
                if(level==2)OrientFlight(31,14,10,13,6,20,0xb9a181);
            }
            KhmerHall(Vector3.zero,56,0,23);
            KhmerHall(Vector3.zero,56,QuarterOr,23);
            for(int j=-1;j<=1;j++)KhmerHall(V(-83,0,j*22),51,0,3);
            Box(24,15,-1,3,SandKh,0,-118);
            KhmerLotus(0,0,23,65,9.2f);
        }
        void KhmerGate(float x,float z,float y){
            Box(10,10,y,y+7,SandKh,0,x,z);
            Loft(Rect(12,12,y+7,x,z),Rect(5,5,y+11,x,z),ShadeKh);
            Loft(Rect(6,6,y+11,x,z),Rect(2,2,y+14,x,z),SandKh);
            for(int i=0;i<4;i++)OrientPanel(V(x,y,z)+Rotate(V(0,0,5.04f),i*QuarterOr),i*QuarterOr,3,5,GapOr);
        }
        void KhmerHall(Vector3 p,float length,float a,float y){
            Box(length,3,y,y+4,ShadeKh,0,p.x,p.z,a);
            Loft(Rect(length,8,y+4,p.x,p.z,a),Rect(length,2,y+7,p.x,p.z,a),0x78513c);
            if(far)return;
            int bays=(int)(length/4);
            for(int i=0;i<bays;i++){
                var q=p+Rotate(V((i+.5f-bays*.5f)*length/bays,0,3),a);
                Box(.85f,.85f,y,y+4,SandKh,0,q.x,q.z);
            }
            Box(length,.7f,y+7,y+7.6f,SandKh,0,p.x,p.z,a);
        }
        void KhmerLotus(float x,float z,float y,float top,float r){
            float h=top-y;
            Box(2*r,2*r,y,y+.36f*h,SandKh,0,x,z);
            for(int i=0;i<4;i++){
                float a=i*QuarterOr;
                var p=V(x,y,z)+Rotate(V(0,0,r),a);
                Box(r,3,y,y+.32f*h,ShadeKh,0,p.x,p.z,a);
                OrientPanel(p+Rotate(V(0,0,1.53f),a),a,r*.5f,h*.26f,GapOr);
            }
            // Fluted prangs with recessed joints between ascending lotus tiers.
            int n=far?12:32;
            for(int j=0;j<6;j++){
                float b=y+h*(.36f+.10f*j),u=r*(1.12f-.095f*j-.013f*j*j);
                var rim=Ring(n,u,b,0,1,x,z);
                var crown=Ring(n,u*.7f,b+.10f*h,0,1,x,z);
                for(int k=1;k<n;k+=2)rim[k]=V(x,b,z)+(rim[k]-V(x,b,z))*.78f;
                Loft(rim,crown,j%2==0?0xb69f83:SandKh);
                if(!far)Drum(12,u*.84f,u*.9f,b-.6f,b,ShadeKh,0,x,z);
            }
            Drum(10,r*.16f,.12f,top-.05f*h,top,0xceba96,0,x,z);
        }

        // Stepped corners join the four cardinal projections of each terrace.
        Vector3[] OrientTerrace(float r,float y){
            var v=new Vector3[20];
            for(int k=0;k<4;k++){
                float a=-k*QuarterOr;
                v[k*5]=Rotate(V(-.56f*r,y,r),a);
                v[k*5+1]=Rotate(V(.56f*r,y,r),a);
                v[k*5+2]=Rotate(V(.56f*r,y,.83f*r),a);
                v[k*5+3]=Rotate(V(.83f*r,y,.83f*r),a);
                v[k*5+4]=Rotate(V(.83f*r,y,.56f*r),a);
            }
            return v;
        }
        void JavaMandala(){
            const int ash=0x736e68,basalt=0x514e50;
            for(int i=0;i<6;i++){
                float y=3*(i+1),r=60-5*i;
                Loft(OrientTerrace(r,i==0?-2:y-3),OrientTerrace(r-.75f,y),basalt);
                Loft(OrientTerrace(r,y-.45f),OrientTerrace(r,y+.04f),ash);
                if(far)continue;
                for(int k=0;k<4;k++)for(int j=-5;j<=5;j++){
                    if(j==0)continue;
                    var p=Rotate(V(j*r*.1f,0,r-1.4f),k*QuarterOr);
                    Box(2,2,y,y+1.15f,basalt,0,p.x,p.z);
                    Drum(5,1.25f,.22f,y+1.15f,y+2.7f,ash,0,p.x,p.z);
                }
            }
            OrientFlight(29,33,0,18,5,27,0x978e7f);
            int n=far?6:12;
            for(int i=0;i<3;i++){
                float r=30-7*i,h=19.5f+1.5f*i;
                Drum(32,r,r-.3f,h-1.5f,h,ash);
                int count=32-8*i;
                for(int j=0;j<count;j++){
                    var p=Polar(r-3.4f,h,2*Mathf.PI*j/count);
                    Drum(n,1.85f,.78f,h,h+2.35f,basalt,0,p.x,p.z);
                    Drum(n,.66f,.16f,h+2.35f,h+3.85f,ash,0,p.x,p.z);
                    if(far)continue;
                    for(int t=0;t<8;t++){
                        float a=t*Mathf.PI/4;
                        var b=p+Rotate(V(0,.97f,1.43f),a);
                        var u=Rotate(V(.29f,0,0),a);
                        var v=Rotate(V(0,.58f,-.26f),a);
                        Quad(b-v,b+u,b+v,b-u,0x262322);
                    }
                }
            }
            Drum(24,8,7.4f,22.5f,24,basalt);
            Drum(24,7.4f,5.8f,24,28.3f,ash);
            Drum(24,5.8f,3.4f,28.3f,31.5f,basalt);
            Box(5,5,31.5f,33,ash);
            Drum(8,1.85f,1.3f,33,35.4f,basalt);
        }

        void YangonStupa(){
            int n=far?20:48;
            Drum(16,64,64,-2,1.5f,0xd5cabe);
            for(int j=0;j<9;j++){
                float r=48-2.3f*j,y=1.5f+j*2;
                var v=Ring(8,r,y,Mathf.PI/8);
                Loft(v,Ring(8,r-3,y+2,Mathf.PI/8),j%2==0?GiltOr:0xbd6c23);
                if(!far)Loft(Ring(8,r,y,Mathf.PI/8),Ring(8,r,y+.4f,Mathf.PI/8),SunOr);
            }
            float[] radii={25,21,20,18,14,12,10,8,6,4,1.2f};
            float[] levels={19,25,29,34,41,51,54,61,73,82,101};
            for(int i=1;i<levels.Length;i++)
                Drum(n,radii[i-1],radii[i],levels[i-1],levels[i],i==4?SunOr:GiltOr);
            for(int j=0;j<11;j++){
                float y=41+j*2,r=15-.7f*j;
                Drum(n,r,r-.3f,y,y+.85f,j%2==0?SunOr:0xbf7724);
            }
            for(int j=0;j<6;j++)
                Drum(n,2.3f-.29f*j,1.15f-.17f*j,101+j*1.5f,102.5f+j*1.5f,SunOr);
            Drum(8,.59f,.12f,110,112,SunOr,5);
            int count=far?32:64;
            for(int k=0;k<count;k++){
                var p=Polar(52,0,k*2*Mathf.PI/count);
                float h=k%(count/8)==0?26:12;
                Drum(8,2.5f,2,1.5f,h*.38f,White,0,p.x,p.z);
                Drum(8,2.35f,.19f,h*.38f,h,GiltOr,0,p.x,p.z);
                if(!far)Drum(8,1.85f,1.42f,h*.6f,h*.68f,SunOr,0,p.x,p.z);
            }
        }
        const int HeronTile=0x454d56,HeronWall=0xf1efe6;
        void WhiteHeron(){
            Loft(Rect(58,53,-2,-8,7),Rect(47,41,12,-8,7),0x847866);
            Loft(Rect(30,27,11),Rect(27,24,14.8f),0x9d9081);
            for(int i=0;i<3;i++){
                int x=i==0?6:-23,z=i==2?-5:20;
                float w=i==0?8:32,d=i==0?24:7;
                Box(w,d,12,16,HeronWall,0,i==0?-23:-8,i==0?8:i==1?20:-5);
                Loft(Rect(w+2,d+2,16,i==0?-23:-8,i==0?8:i==1?20:-5),
                     Rect(w-5,d-5,19,i==0?-23:-8,i==0?8:i==1?20:-5),HeronTile);
                HeronKeep(x,z,12,4,11,10,3);
            }
            HeronKeep(0,0,14.8f,6.254f,25,21,5);
        }
        void HeronKeep(float x,float z,float bottom,float step,float w,float d,int count){
            for(int i=0;i<count;i++){
                float y=bottom+i*step,r=y+.57f*step,t=y+step;
                Box(w,d,y-.6f,r,HeronWall,0,x,z);
                Box(w+3,d+3,r-.3f,r,HeronTile,0,x,z);
                Loft(Rect(w+3,d+3,r,x,z),Rect(w*.74f,i==count-1?.45f:d*.61f,t,x,z),HeronTile);
                if(i==count-1)Box(w*.84f,.85f,t-.4f,t+.33f,HeronTile,0,x,z);
                for(int s=0;s<4;s++){
                    float a=QuarterOr*s,span=s%2==0?w:d;
                    var p=V(x,y,z)+Rotate(V(0,0,(s%2==0?d:w)*.5f+.05f),a);
                    int windows=(int)(span/2);
                    for(int k=0;k<windows;k++){
                        if(far&&k%2==1)continue;
                        var b=p+Rotate(V((k+.5f-windows*.5f)*2,step*.17f,0),a);
                        OrientPanel(b,a,.85f,step*.28f,GapOr);
                        if(!far)OrientPanel(b+Rotate(V(0,0,.04f),a),a,.11f,step*.28f,HeronWall);
                    }
                    if(!far){
                        // Raised tile ridges sweep up at the eave corners.
                        var eave=p+Rotate(V(0,r-y,1.5f),a);
                        for(int j=-1;j<=1;j+=2){
                            var inner=eave+Rotate(V(j*span*.33f,0,0),a);
                            var end=eave+Rotate(V(j*(span*.5f+1.65f),.49f,0),a);
                            Beam(inner,end,.19f,HeronTile);
                            Beam(end,p+Rotate(V(j*span*.37f,step,-2.1f),a),.14f,HeronTile);
                        }
                        if(i==count-1 && s%2==1){
                            Vector3 crest=V(x,t,z)+Rotate(V(0,0,w*.39f),a);
                            Beam(crest,crest+Rotate(V(0,.33f,.32f),a),.18f,HeronTile);
                        }
                    }
                    if(i==0||i==count-1)continue;
                    int g=i==2&&count==5?2:1;
                    float half=.28f*span/g;
                    for(int k=0;k<g;k++){
                        var q=p+Rotate(V((k-.5f*(g-1))*span*.51f,r-y,1.3f),a);
                        var left=q+Rotate(V(-half,0,0),a);
                        var right=q+Rotate(V(half,0,0),a);
                        var peak=q+V(0,step*.53f,0);
                        m.Tri(World(left),World(right),World(peak),HeronWall);
                        Vector3 back=Rotate(V(0,0,-4),a);
                        Quad(left,peak,peak+back,left+back,HeronTile);
                        Quad(peak,right,right+back,peak+back,HeronTile);
                        Beam(left,peak,.24f,HeronTile);
                        Beam(peak,right,.24f,HeronTile);
                    }
                }
                w*=.85f; d*=.85f;
            }
        }
        void GoosePagoda(){
            const int clay=0xc3a17f,edge=0x917256;
            Box(48,48,-2,4.2f,edge);
            OrientFlight(23,5,0,4.2f,7,10,clay);
            float[] y={4.2f,13.9f,22,29.6f,37,44.2f,51.3f,58.2f};
            for(int i=0;i<7;i++){
                float w=25-1.84f*i,h=y[i+1],b=y[i];
                Box(w,w,b,h-1.3f,clay);
                Loft(Rect(w,w,h-1.3f),Rect(w+1.8f,w+1.8f,h-.65f),edge);
                Loft(Rect(w+1.8f,w+1.8f,h-.65f),Rect(w-1,w-1,h),0xb08f64);
                for(int s=0;s<4;s++){
                    float a=s*QuarterOr;
                    var p=Rotate(V(0,b+.14f,w*.5f+.05f),a);
                    OrientPanel(p,a,2.2f,2.7f,GapOr);
                    Vector3 hub=p+V(0,2.7f,0);
                    for(int k=0;k<8;k++)
                        m.Tri(World(hub),World(hub+Rotate(V(1.1f*Mathf.Cos(k*Mathf.PI/8),1.1f*Mathf.Sin(k*Mathf.PI/8),0),a)),
                            World(hub+Rotate(V(1.1f*Mathf.Cos((k+1)*Mathf.PI/8),1.1f*Mathf.Sin((k+1)*Mathf.PI/8),0),a)),GapOr);
                    if(far)continue;
                    for(int k=-3;k<=3;k++){
                        if(k==0)continue;
                        var t=p+Rotate(V((k-Mathf.Sign(k)*.5f)*w*.188f,0,0),a);
                        Box(.42f,.28f,b,h-1.15f,0xd2b48f,0,t.x,t.z,a);
                    }
                }
            }
            Loft(Rect(13,13,58.2f),Rect(3,3,60.9f),edge);
            Drum(12,1.56f,.43f,60.9f,64.1f,clay);
            Drum(12,1.26f,1.1f,62.4f,62.96f,edge);
        }
        void KathmanduStupa(){
            int n=far?20:48;
            for(int i=0;i<3;i++){
                float r=36-i*5.5f,y=i*2.5f;
                Loft(OrientTerrace(r,i==0?-2:y),OrientTerrace(r,y+2.4f),White);
                Loft(OrientTerrace(r,y+2.4f),OrientTerrace(r,y+2.5f),0xab887b);
            }
            OrientFlight(20,16,0,7.5f,4,18,White);
            for(int j=0;j<10;j++){
                float a=j*.14f,b=a+.14f;
                Loft(Ring(n,18*Mathf.Cos(a),7.5f+13*Mathf.Sin(a)),
                     Ring(n,18*Mathf.Cos(b),7.5f+13*Mathf.Sin(b)),j==0?0xdfd1ac:0xf6f4ed,0,false);
            }
            Box(9,9,19.7f,24.5f,GiltOr);
            Box(10,10,24.5f,25,0xb77528);
            for(int i=0;i<13;i++){
                float r=4.4f-.28f*i,y=25+.65f*i;
                Loft(Rect(r*2,r*2,y),Rect(r*1.6f,r*1.6f,y+.65f),i%2==0?SunOr:GiltOr);
            }
            Drum(n,.61f,2.1f,33.45f,34,GiltOr);
            Drum(n,2.1f,.58f,34,34.7f,SunOr);
            Drum(n,.58f,.1f,34.7f,36,GiltOr);
            int[] hues={0x315aaa,White,0xad322e,0x378463,0xe5ba42};
            for(int s=0;s<4;s++){
                float a=s*QuarterOr;
                for(int k=-1;k<=1;k+=2){
                    var p=Rotate(V(k*1.85f,21.8f,4.54f),a);
                    OrientPanel(p,a,2.5f,.76f,White);
                    OrientPanel(p+Rotate(V(0,-.1f,.045f),a),a,.9f,1,0x19232c);
                    Beam(p+Rotate(V(-k*1.2f,1.1f,0),a),p+Rotate(V(k*1.45f,1.6f,0),a),.16f,0x173255);
                }
                int rows=far?1:4;
                for(int row=0;row<rows;row++){
                    float angle=a+QuarterOr*.5f+(row-(rows-1)*.5f)*.063f;
                    Vector3 prev=V(0,34,0);
                    for(int j=1;j<=32;j++){
                        float t=j/32f;
                        var p=Polar(39*t,34-31.52f*t-2*Mathf.Sin(t*Mathf.PI),angle);
                        Vector3 down=V(0,-.85f,0);
                        Quad(prev,p,p+down,prev+down,hues[(j+row)%5]);
                        Quad(p,prev,prev+down,p+down,hues[(j+row)%5]);
                        prev=p;
                    }
                }
            }
        }
    }
}
