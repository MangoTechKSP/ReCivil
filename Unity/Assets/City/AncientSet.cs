using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] AncientSet={
            new Mark("ElJem","Amphitheatre of El Jem",35.29639,10.70694,76,36,-32),
            new Mark("Djenne","Great Mosque of Djenné",13.90528,-4.55556,39,16,-86),
            new Mark("Axum","Obelisk of Axum",14.13222,38.71972,6,24,177),
            new Mark("Khazneh","Al-Khazneh, Petra",30.32208,35.45154,24,39.1f,-59),
            new Mark("Stonehenge","Stonehenge",51.17886,-1.82618,19,6.6f,-49),
            new Mark("BlueMosque","Blue Mosque, Istanbul",41.005385,28.976825,82,64,32)
        };
        bool BuildAncient(){
            switch(l.Id){
                case "ElJem":Jem();break;
                case "Djenne":MudMosque();break;
                case "Axum":Stele();break;
                case "Khazneh":Treasury();break;
                case "Stonehenge":Sarsens();break;
                case "BlueMosque":Sultan();break;
                default:return false;
            }
            return true;
        }
        // Recessed vaults with open soffits. The two fallen sections face
        // different ends of the arena and expose the rake of the seating.
        void Jem(){
            const int sand=0xc38c58;
            Drum(48,35,35,-1,.18f,0xd5ab78,0,0,0,.63f);
            Box(57,3,.18f,.24f,0x48352a);
            int n=far?32:64;
            for(int k=0;k<n;k++){
                float a=(k+.5f)*2*Mathf.PI/n;
                Vector3 Point(float f,float inset,float y){
                    float ang=a+f*2*Mathf.PI/n;
                    return V((74-inset)*Mathf.Cos(ang),y,(61-inset)*Mathf.Sin(ang));
                }
                int idx=k*64/n;
                int tiers=idx<3 || idx>60 || idx>=27&&idx<39 ? 0 :
                    idx<5 || idx>57 || idx>=24&&idx<42 ? 1 : idx%11==0?2:3;
                int seats=far?2:10;
                float h=tiers==0?6+idx%3:tiers==1?10:18;
                for(int i=0;i<seats;i++){
                    float d=41-i*27f/seats,e=d-27f/seats,y=3+h*i/seats;
                    int c=i%3==1?0xb47e4e:0xc49463;
                    Quad(Point(-.5f,d,y),Point(.5f,d,y),Point(.5f,e,y),Point(-.5f,e,y),c);
                    float b=i==0?-1:y-h/seats;
                    Quad(Point(.5f,d,y),Point(-.5f,d,y),Point(-.5f,d,b),Point(.5f,d,b),0x9e6740);
                }
                float top=3+h*(seats-1)/seats;
                Quad(Point(-.5f,14,top),Point(.5f,14,top),Point(.5f,5,top),Point(-.5f,5,top),sand);
                Quad(Point(-.5f,5,top),Point(.5f,5,top),Point(.5f,5,-1),Point(-.5f,5,-1),0x805033);
                for(int j=0;j<tiers;j++){
                    float y=j*12;
                    int rock=(j+k)%4==0?0xd4a271:sand;
                    void Band(float left,float right,float lo,float hi){
                        Vector3[] Row(float t)=>new[]{Point(right,0,t),Point(left,0,t),Point(left,4,t),Point(right,4,t)};
                        Loft(Row(lo),Row(hi),rock);
                    }
                    Band(-.5f,-.31f,y-.35f,y+10);
                    Band(.31f,.5f,y-.35f,y+10);
                    Band(-.5f,.5f,y+9.95f,y+12);
                    if(far)continue;
                    Vector3 Arc(int i,float d)=>Point(.31f*Mathf.Cos(i*Mathf.PI/6),d,y+7.45f+2.55f*Mathf.Sin(i*Mathf.PI/6));
                    for(int i=0;i<6;i++){
                        var p=Arc(i,0);var q=Arc(i+1,0);
                        Quad(p,q,Arc(i+1,4),Arc(i,4),0x99603c);
                        Quad(p,q,V(q.x,y+10.1f,q.z),V(p.x,y+10.1f,p.z),rock);
                    }
                    Beam(Point(-.5f,-.24f,y+11.4f),Point(.5f,-.24f,y+11.4f),.42f,0xd9ae7e,0,4);
                }
            }
        }
        void MudMosque(){
            const int clay=0xbc8c65, earth=0xa97551;
            Box(56,50,-1,1.8f,earth);Box(51,26,1.8f,10.5f,clay,0,0,6);
            Box(51,1.5f,1.8f,6,clay,0,0,-22);
            for(int s=-1;s<=1;s+=2){
                Box(2,17,1.8f,6,clay,0,24*s,-14);
                Box(23,1,1.8f,3.5f,clay,0,16*s,24);
                for(int i=0;i<10;i++)Drum(6,.64f,.1f,6,7.3f,clay,0,s*24,-22+i*1.58f);
            }
            for(int i=0;i<7;i++)Box(6,1,-1,1.85f-i*.28f,clay,0,0,25+i*.58f);
            for(int i=-12;i<=12;i++){
                float x=i*2.05f;
                bool tower=i%10==0; if(!tower&&(i%10==1||i%10==-1))continue;
                float w=tower?6:1.46f,z=tower?20.5f:19,top=tower?13.6f:10.85f;
                Loft(Rect(w,3.6f,1.8f,x,z),Rect(w*.76f,1.94f,top,x,z),i%2==0?clay:earth);
                Drum(8,tower?1.4f:.64f,.09f,top,tower?15.72f:12.2f,clay,0,x,z);
                if(tower){
                    Ball(x,15.8f,z,.15f,.2f,Ivory,0,4);
                    for(int s=-1;s<=1;s+=2)Drum(6,.53f,.15f,top,14.56f,earth,0,x+s*1.85f,z);
                }
                if(!far)for(int j=0;j<(tower?8:4);j++){
                    float y=top-1-j*1.17f;
                    int count=tower?3:0;
                    for(int k=-count;k<=count;k++){
                        float u=x+k*.67f;
                        Beam(V(u,y,z+.9f),V(u,y+.09f,z+2.26f+.18f*Mathf.Sin(i+k+j)),.128f,0x523422,0,4);
                    }
                }
            }
        }
        void Treasury(){
            const int rose=0xd99875,cut=0xa76248,bright=0xf1b18a;
            // Backing rock, flanking fissures and a recessed portal.
            Box(31,7,-1,38.5f,cut,0,0,-5);
            for(int i=-5;i<=5;i++){
                float x=i*3;
                Box(3.4f,6,-1,37+.94f*Mathf.Cos(i*5),i%2==0?cut:0xb57253,0,x,-7.2f,.16f*Mathf.Sin(i));
            }
            for(int i=0;i<6;i++)Box(26-i*.4f,9-i*.71f,-1,.26f+i*.31f,rose,0,0,2);
            Box(5.7f,1.1f,1.68f,12.9f,rose,0,0,-.95f);
            Box(4.28f,.24f,1.71f,11.8f,0x291812,0,0,-.31f);
            for(int s=-1;s<=1;s+=2){
                for(int k=0;k<4;k++){
                    float x=s*(14.1f+k*1.33f),z=2+Mathf.Sin(k*2);
                    Loft(Ring(7,2.5f,-1,0,2,x,z),Ring(7,2.28f,34+Mathf.Sin(k)*4,0,2,x,z-3),k%2==0?cut:0xc37d61);
                }
                Box(7,3,1,15,rose,0,s*9,.01f);
                Box(4,.3f,3,11,cut,0,s*9,1.4f);
                Box(7,4,20,31,rose,0,s*9,.75f);
                Box(4,.23f,21,29,cut,0,s*9,2.77f);
                Beam(V(5*s,30.9f,3.4f),V(13*s,35.6f,3.4f),.67f,bright);
                Beam(V(0,19.8f,5),V(10*s,16.8f,5),.48f,bright);
                for(int i=0;i<2;i++){
                    float y=i==0?4:22,z=i==0?1.63f:3;
                    Drum(7,.79f,.53f,y,y+4,rose,0,s*9,z);
                    Ball(s*9,y+4.4f,z,.47f,.58f,bright,0,far?4:8);
                }
            }
            Box(26,7,14.5f,16.6f,rose,0,0,1.5f);
            Loft(Rect(19,6,16.6f,0,1.6f),Rect(.2f,6,19.83f,0,1.6f),rose);
            Box(26,6,19.4f,20.3f,rose,0,0,1.5f);
            Drum(20,3.65f,3.65f,20,31,cut,0,0,.56f);
            Drum(20,4.56f,4.61f,30.6f,31.74f,bright,0,0,.56f);
            Drum(20,4.38f,.69f,31.74f,36,rose,0,0,.56f);
            Drum(10,.46f,.58f,36,39.1f,bright,0,0,.56f);
            Ball(0,37.5f,.56f,1.13f,1.21f,rose,0,far?4:8);
            void Column(float x,float z,float y,float end,float r){
                Drum(far?6:12,r,r*.79f,y,end,rose,0,x,z);
                Drum(8,r*.85f,r*1.36f,end-1.1f,end,bright,0,x,z);
                Box(2.36f*r,2.36f*r,y,y+.57f,bright,0,x,z);
                if(!far)for(int j=0;j<8;j++){
                    var p=Polar(r,end-.58f,j*Mathf.PI/4);
                    Ball(x+p.x,p.y,z+p.z,.22f,.41f,rose,0,4);
                }
            }
            foreach(float x in new[]{-12,-6,-3.4f,3.4f,6,12}){
                Column(x,3.64f,1.7f,14.5f,.83f);
                Column(x,Mathf.Abs(x)<4?2.58f:3.45f,20.3f,31,.57f);
            }
            if(!far)for(int j=-21;j<=21;j++)Box(.29f,.65f,15.7f,16.26f,bright,0,j*.58f,4.97f);
        }
        void Sarsens(){
            // Irregular, chipped sarsens, surviving lintels, fallen stones
            // and a smaller bluestone ring. Axis opens towards summer sunrise.
            int serial=0;
            void Rock(float x,float z,float y,float w,float d,float top,float angle){
                int seed=++serial;
                float noise(int i)=>Mathf.Sin(i*2.34f+seed*7.1f);
                Vector3[] Cut(float t,float size){
                    var ring=Ring(far?6:9,1,0);
                    // Taper the cap from the same outline as the shoulder.
                    // Keep the chips below the cap even on short lintels.
                    int band=Mathf.RoundToInt((!far && t==1?.91f:t)*12);
                    float relief=Mathf.Min(.11f,(top-y)*(1-t)*.5f);
                    for(int i=0;i<ring.Length;i++){
                        float n=size*(.98f+.12f*noise(i+band));
                        float h=y+(top-y)*t;
                        float f(float p)=>Mathf.Clamp(p*1.54f,-1,1)*n*.5f;
                        ring[i]=V(x,h,z)+Rotate(V(w*f(ring[i].x)+.1f*t*noise(1),relief*noise(i),d*f(ring[i].z)),angle);
                    }
                    return ring;
                }
                int c=seed%3==1?0x807d70:seed%3==2?0x928e81:0x74736c;
                var a=Cut(0,1);var b=Cut(.91f,.96f);
                if(far)Loft(a,Cut(1,.87f),c);
                else{
                    var mid=Cut(.52f,1.02f);
                    Loft(a,mid,c,0,false);Loft(mid,b,c,0,false);Loft(b,Cut(1,.78f),0x99988a);
                }
                if(y>0)for(int i=1;i<a.Length-1;i++)m.Tri(World(a[0]),World(a[i+1]),World(a[i]),0x5d584c);
            }
            const float pi=Mathf.PI;
            for(int i=0;i<30;i++){
                float a=i*pi/15,b=a+pi/30;
                var p=Polar(14.85f,0,a);var q=Polar(14.85f,0,b);
                bool up=i<=5||i>=24||i==9||i==10||i==15||i==18||i==21;
                if(up)Rock(p.x,p.z,-.4f,1.48f,2.2f,4.18f,a);
                else if(i%2==0)Rock(.89f*p.x,.89f*p.z,-.5f,4.2f,1.76f,.72f,a+.36f);
                if(i==0||i==1||i==3||i==9||i==25||i>=28)Rock(q.x,q.z,4.1f,1.37f,3.14f,4.98f,b);
                if(!far && i%3!=1)Rock(.71f*p.x,.71f*p.z,-.3f,.83f,1.17f,1.49f+.63f*Mathf.Sin(i),a);
            }
            for(int i=-2;i<=2;i++){
                float a=pi+i*.96f;
                var p=Polar(7.24f,0,a);
                float y=i==0?6.6f:6-.48f*Mathf.Abs(i);
                for(int s=-1;s<=1;s+=2){
                    var b=p+Rotate(V(0,0,s*1.21f),a);
                    if(i==0&&s==-1||i==-2)Rock(b.x+1,b.z,-.36f,5.8f,2,1.31f,a+.18f);
                    else Rock(b.x,b.z,-.55f,1.88f,2.05f,y,a);
                }
                if(i!=0&&i!=-2)Rock(p.x,p.z,y-.04f,1.72f,4.83f,y+.91f,a);
            }
        }
        void Sultan(){
            const int limestone=0xd9cabc,lead=0x747f88;
            void Dome(float x,float z,float y,float r,int n,int tiers){
                Drum(n,r,r,y-.31f*r,y,limestone,0,x,z);
                for(int i=0;i<tiers;i++){
                    float a=i*1.567f/tiers,b=(i+1)*1.567f/tiers;
                    Vector3[] Section(float t)=>Ring(n,r*Mathf.Cos(t),y+r*.89f*Mathf.Sin(t),0,1,x,z);
                    Loft(Section(a),Section(b),lead,0,false);
                }
                if(!far&&r>=4){
                    for(int i=0;i<n;i++){
                        float a=2*Mathf.PI*i/n;
                        var p=Polar(r*.99f,0,a);
                        Box(.3f,.68f,y-r*.27f,y-.23f,0x47494c,0,x+p.x,z+p.z,a);
                    }
                    Drum(6,.24f,.05f,y+.88f*r,y+.89f*r+1.84f,Gold,0,x,z);
                }
            }
            Box(68,129,-1,1,limestone);
            Box(65,66,.9f,15,limestone,0,0,-31);
            Box(47,46,14.9f,23,limestone,0,0,-31);
            Drum(8,17,15,22,30,limestone,0,0,-31);
            Dome(0,-31,31.8f,12.58f,far?12:24,far?4:6);
            for(int i=0;i<4;i++){
                var p=Polar(15,0,i*Mathf.PI*.5f);
                Dome(p.x,p.z-31,23.74f,11.86f,far?10:16,far?3:5);
                for(int j=0;j<3;j++){
                    var q=Rotate(V(j==1?25:20,0,(j-1)*10.8f),i*Mathf.PI*.5f);
                    Dome(q.x,q.z-31,16.63f,6.47f,far?6:10,far?2:4);
                }
            }
            for(int s=-1;s<=1;s+=2){
                Box(1.5f,60,1,9,limestone,0,s*32,32);
                Box(8,60,8,9,limestone,0,s*29,32);
                for(int i=0;i<3;i++){
                    float x=s*32,z=-62+i*61;
                    int n=far?6:12;
                    float top=i==2?53:64;
                    Drum(n,2.58f,2,0,13,limestone,0,x,z);
                    Drum(n,1.83f,.89f,13,top-11,limestone,0,x,z);
                    Drum(n,1.33f,.06f,top-11,top-.7f,lead,0,x,z);
                    Drum(6,.16f,.08f,top-.86f,top,Gold,0,x,z);
                    for(int k=0;k<(i==2?2:3);k++){
                        float h=21+k*10.7f;
                        Drum(n,1.47f,2.58f,h,h+1.9f,limestone,0,x,z);
                        Drum(n,2.56f,2.56f,h+1.9f,h+2.8f,lead,0,x,z);
                    }
                }
                for(int j=0;j<8;j++){
                    float d=6+j*7.4f;
                    Drum(6,.59f,.44f,1,8,limestone,0,s*25,d);
                    Dome(29*s,d,9.2f,3.58f,far?5:8,far?2:3);
                }
                if(!far)for(int j=-10;j<=10;j++)for(int t=0;t<2;t++){
                    Box(.4f,1.3f,5+t*5,7.65f+t*5,0x525356,0,s*32.49f,-31+j*2.72f);
                    Box(1.35f,.4f,5+t*5,7.65f+t*5,0x525356,0,j*2.72f,-31+s*33);
                }
            }
            Box(62,1,1,9,limestone,0,0,63);
            Box(54,7,8,9,limestone,0,0,60);
            for(int j=-3;j<=3;j++){
                Drum(6,.59f,.44f,1,8,limestone,0,j*7,56);
                Dome(j*7,60,9.2f,3.44f,far?5:8,far?2:3);
            }
            Drum(6,4,4,1,4,limestone,0,0,31);
            Dome(0,31,4.55f,4,8,3);
        }
        void Stele(){
            int stone=0xb39d7d;
            Box(5.5f,4,-1,.4f,0x857660);
            Loft(Rect(3.18f,1.46f,.4f),Rect(2.41f,1.22f,22.9f),stone);
            Ball(0,22.91f,0,1.22f,1.09f,stone,0,far?6:12,.52f);
            for(int i=0;i<10;i++){
                float y=i*2.05f+2.3f,d=.73f-y*.005f;
                Box(3.35f-y*.034f,2*d+.16f,y,y+.18f,0x806c55);
                for(int s=-1;s<=1;s+=2){
                    if(i==0)Box(1.4f,.09f,.45f,2.27f,0x786550,0,0,d*s);
                    for(int j=-1;j<=1;j++){
                        float x=j*.79f;
                        Box(.58f,.12f,y+.48f,y+1.78f,0x786450,0,x,s*d);
                        if(!far){
                            Box(.4f,.12f,y+.58f,y+1.67f,stone,0,x,s*(d+.024f));
                            Box(.52f,.2f,y+1.21f,y+1.32f,0xd0bb95,0,x,s*d);
                            Box(.15f,.76f,y+.48f,y+1.78f,0x776754,0,s*(1.59f-y*.017f));
                        }
                    }
                }
            }
        }
    }
}
