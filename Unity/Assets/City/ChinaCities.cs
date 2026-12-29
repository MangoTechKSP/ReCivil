using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // The Bund elevations look toward the river. The two temple axes follow
        // the courtyards, not grid north. Positions are WGS84, dimensions in m.
        static readonly Mark[] ChinaCitiesSet={
            new Mark("SHOneITC","One ITC, Shanghai",31.199667587,121.433386767,87,41.25f,114.914999f),
            new Mark("SHTwoITC","Two ITC, Shanghai",31.198543014,121.431828261,37,86.5f,12.787041f),
            new Mark("SHITCB","Three ITC Tower B",31.195169,121.429121,45,369.7f,25.071585f),
            new Mark("SHITCA","Three ITC Tower A",31.195590,121.430173,39,220f,25.071585f),
            new Mark("SHITCAndaz","Andaz Shanghai ITC",31.194832595,121.428330006,54,76.2f,25.071585f),
            new Mark("SHITCMall","ITC Maison, Shanghai",31.196397541,121.429957998,166,56.5f,25.071585f),
            new Mark("SHGateway1","Grand Gateway 66 Tower 1",31.196788642,121.433181215,29,262f,14.5f),
            new Mark("SHGateway2","Grand Gateway 66 Tower 2",31.195933025,121.432626530,29,262f,14.5f),
            new Mark("SHGateway66","Grand Gateway 66",31.1965,121.4325,128,76.5f,14.5f),
            new Mark("SHMetroCity","Metro City, Xujiahui",31.194920,121.435120,116,46.95f,30),
            new Mark("SHMetroTower","Metro Tower, Xujiahui",31.194863891,121.435909732,28,104.5f,30),
            new Mark("SHMuseum","Shanghai Museum",31.230191,121.471034,72,29.5f,36.6f),
            new Mark("SHGrandTheatre","Shanghai Grand Theatre",31.231479,121.467312,79,40,127.5f),
            new Mark("SHParkHotel","Park Hotel Shanghai",31.235596,121.466995,42,83.8f,-139.3f),
            new Mark("SHShimao","Shimao International Plaza",31.236368,121.471206,83,333,-164.1f),
            new Mark("SHTomorrow","Tomorrow Square",31.232351,121.464979,73,284.6f,30),
            // Jing’an Temple Square. Clearance envelope around the model at OSM node 11842008839.
            new SurveyMark("SHAppleJingan","Apple Jing’an","Shanghai",31.224265,121.4414536,54,14.29f,2,Skin.Curtain,0,0,0,6,
                new short[]{-1120,-3547,-2817,-2422,-4721,-596,-5317,417,-5328,578,-5285,887,-5114,1602,-4920,2124,-4622,2713,-4275,3233,-3884,3692,-3792,3778,-1468,5149,-761,5306,-7,5360,796,5300,1639,5103,2074,4942,2210,4854,2807,3841,3483,1292,3646,-737,3274,-1042,-674,-3369},new byte[]{3,5,2,5,3,4,8,2,7,9,2,8,11,9,10,20,11,12,19,13,14,19,15,16,16,17,18,13,19,20,20,21,22,1,23,0,6,2,5,7,2,6,1,9,11,19,14,15,19,16,18,23,20,22,2,9,1,20,12,13,1,20,23,11,20,1}),
            new Mark("SHJingan","Jing'an Temple",31.225235,121.440785,70,63,-151.5f),
            new Mark("SHJade","Jade Buddha Temple",31.243278,121.440484,52,21,-148.7f),
            new Mark("SHXujiahui","Saint Ignatius Cathedral",31.193056,121.431620,45,50,-95),
            new Mark("SHCustoms","Shanghai Custom House",31.238560,121.485131,46,79.2f,-76),
            new Mark("SHHSBC","Former HSBC Building, Shanghai",31.237991,121.485299,56,60,-75.8f),
            new Mark("SHPeace","Peace Hotel, Sassoon House",31.241063,121.484918,48,77,-78),
            new Mark("SHBankChina","Bank of China Building, Shanghai",31.241489,121.485066,39,74,-96.9f),
            new Mark("SHInternationalConvention","Shanghai International Convention Center",31.241495,121.492444,92,50,30.4f),
            new Mark("SHChinaPavilion","China Art Museum",31.186484,121.489926,105,63,-169.6f),
            new Mark("SHMercedesArena","Mercedes-Benz Arena, Shanghai",31.190980,121.488741,95,40.5f,15.4f),
            new Mark("SHPlaza66","Plaza 66 Tower One",31.229902,121.449511,39,288,43.1f)
        };
        bool BuildChinaCities(){
            switch(l.Id){
                case "SHOneITC":case "SHTwoITC":NorthITC();break;
                case "SHITCB":case "SHITCA":case "SHITCAndaz":case "SHITCMall":ThreeITC();break;
                case "SHGateway1":case "SHGateway2":case "SHGateway66":GrandGateway();break;
                case "SHMetroCity":case "SHMetroTower":MetroCentre();break;
                case "SHMuseum":SHBronze();break;
                case "SHGrandTheatre":SHTheatre();break;
                case "SHParkHotel":SHPark();break;
                case "SHShimao":SHShimao();break;
                case "SHTomorrow":SHTomorrow();break;
                case "SHJingan":SHCourts(true);break;
                case "SHJade":SHCourts(false);break;
                case "SHXujiahui":SHCathedral();break;
                case "SHCustoms":SHCustoms();break;
                case "SHHSBC":SHBank();break;
                case "SHPeace":SHSassoon();break;
                case "SHBankChina":SHChinaBank();break;
                case "SHInternationalConvention":SHGlobes();break;
                case "SHChinaPavilion":SHCrown();break;
                case "SHMercedesArena":SHDisc();break;
                case "SHPlaza66":SHPlaza();break;
                default:return false;
            }
            return true;
        }
        const int SHStone=0xc2b8a9, SHBlue=0x577f91, SHDark=0x394753, SHTeal=0x528981;
        // The square base, circular bronze vessel and two sets of upright handles.
        void SHBronze(){
            int n=far?20:48;
            Box(99,92,-2,2.2f,SHStone,15);
            Box(89,83,2.2f,11,0x998579,15);
            Box(91,85,11,12,Pale);
            Drum(n,40,42,12,22,0xb39a86,15);
            Drum(n,42.6f,43,22,23.5f,SHStone);
            Drum(n,38,29,23.5f,25.4f,0x706c62);
            Drum(n,25,18,25.4f,26.4f,SHBlue,3);
            for(int s=-1;s<=1;s+=2){
                for(int t=-1;t<=1;t+=2){
                    Box(16,14,2,15,0xbca38e,15,36*s,33*t);
                    Box(17,15,15,15.6f,SHStone,0,36*s,33*t);
                    Box(3,3.5f,23,29,0xcbbaa6,0,15*t,s*34);
                }
                Box(33,3.6f,27.4f,29.5f,SHStone,0,0,s*34);
                Box(42,2,2.2f,10,SHDark,3,0,s*41);
                Box(48,7,10,10.65f,Pale,0,0,s*43);
                for(int j=-4;j<=4;j++)Box(1.15f,1.2f,2,10,SHStone,0,j*5,s*44);
                if(!far)for(int j=0;j<12;j++)Box(34,1,-.2f,(j+1)*.19f,Pale,0,0,s*(56-j*.83f));
            }
            if(far)return;
            for(int i=0;i<48;i++){
                float a=i*Mathf.PI/24;
                Beam(Polar(40.2f,12,a),Polar(42.2f,22,a),.42f,SHStone);
                Beam(Polar(25,25.45f,a),Polar(18,26.53f,a),.13f,Steel);
            }
            Drum(n,42.4f,42.5f,20.6f,21.1f,0x665744);
        }
        // Paired splayed portal frames support a two-way curved white canopy.
        void SHTheatre(){
            Box(97,93,-2,3,Pale,15);
            Box(88,84,3,30,SHBlue,3);
            Box(52,55,27,31,White,0,0,-9);
            for(int s=-1;s<=1;s+=2){
                Box(9,88,3,31,White,0,s*41,0);
                for(int j=-1;j<=1;j++){
                    Beam(V(s*38,3,41*j),V(s*49,35,41*j),1.35f,White,0,6);
                    Beam(V(s*38,3,41*j),V(s*28,31.5f,41*j),1.1f,White,0,6);
                }
                for(int j=-6;j<=6;j++)Box(.52f,.78f,3,30,Steel,0,5.6f*j,s*42);
                if(!far)for(int j=1;j<8;j++)Box(75,.54f,3+j*3.36f,3.24f+j*3.36f,White,0,0,s*42);
            }
            int n=far?8:24;
            Vector3 P(int i,int j){
                float x=2f*i/n-1,z=2f*j/n-1;
                return V(x*58,32+6*x*x+2*z*z,z*51);
            }
            var down=Vector3.down*1.75f;
            for(int i=0;i<n;i++){
                for(int j=0;j<n;j++){
                    var a=P(i,j);var b=P(i,j+1);var c=P(i+1,j+1);var d=P(i+1,j);
                    Quad(a,b,c,d,White);
                    Quad(d+down,c+down,b+down,a+down,Steel);
                }
                for(int k=0;k<4;k++){
                    Vector3 Edge(int j)=>k==0?P(j,n):k==1?P(n,n-j):k==2?P(n-j,0):P(0,j);
                    var a=Edge(i);var b=Edge(i+1);
                    Quad(a+down,b+down,b,a,White);
                    if(!far)Beam(a+down,b+down,.23f,Gold,5,4);
                }
            }
            Box(48,9,8.8f,9.4f,White,0,0,45);
        }
        void SHCrown(){
            const int vermilion=0xbd291e,shade=0x7d1918;
            Box(142,138,-3,3,SHStone,15);
            for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                float x=s*21,z=t*21;
                Loft(Rect(15,15,3,x,z),Rect(19,19,35,x,z),vermilion,15);
                for(int j=0;j<4;j++)Box(21+j*5,21+j*5,22+j*3,24+j*3,shade,0,x,z);
                if(!far)for(int i=-3;i<=3;i++){
                    Beam(V(x+i*2,3,z+7.55f*t),V(x+i*2,24,z+9*t),.36f,0xdb3d23,0,4);
                    Beam(V(x+7.55f*s,3,z+i*2),V(x+9*s,24,z+i*2),.36f,0xdb3d23,0,4);
                }
            }
            Loft(Rect(64,64,29),Rect(130,130,61),shade);
            for(int j=0;j<11;j++){
                float w=73+j*6.3f,y=29+3*j;
                int col=j%3==0?0xa4221b:j%3==1?vermilion:0xcd3425;
                Box(w,w,y,y+2.15f,col);
                if(far)continue;
                int n=j<4?12:16;
                for(int k=0;k<n;k++){
                    float v=(k+.5f-n*.5f)*w/n;
                    Box(1.86f,w+3,y+.21f,y+2.96f,col,0,v,0);
                    Box(w+3,1.86f,y+.21f,y+2.96f,col,0,0,v);
                }
            }
            Box(140,140,61,63,vermilion);
            if(!far)for(int i=-7;i<=7;i++)Box(6.83f,121,63,63.16f,0x504748,0,i*8,0);
        }
        void SHDisc(){
            int n=far?24:60;
            Drum(n,72,68,-3,10,SHDark,3);
            float[] r={68,78,88,92,93,93,91,84,72,49,24};
            float[] h={10,12,16.5f,20,22.5f,24,27.5f,32,36.5f,39,40.5f};
            for(int i=1;i<r.Length;i++){
                int c=i==5?SHDark:i<5?Steel:i==6?0x677985:0xcfd1cd;
                Loft(Ring(n,r[i-1],h[i-1]),Ring(n,r[i],h[i]),c,i==5?3:0,i==r.Length-1);
                if(!far && i>=6)for(int j=0;j<n;j++){
                    float a=2*j*Mathf.PI/n;
                    Beam(Polar(r[i-1],h[i-1],a),Polar(r[i],h[i],a),.12f,Steel,0,4);
                }
            }
            for(int i=0;i<24;i++){
                float a=i*Mathf.PI/12;
                Beam(Polar(72,0,a),Polar(79,12.7f,a),.72f,White);
                if(i%4!=0)continue;
                var p=Polar(76,0,a);
                Box(16,18,0,4.8f,Steel,0,p.x,p.z,a);
                Box(18,20,4.8f,5.25f,White,0,p.x,p.z,a);
            }
        }
        void SHGlobes(){
            Box(133,71,-2,5,SHStone,15);
            Box(125,68,5,28,0xc29482,2);
            Box(89,64,28,36,SHTeal,3);
            Loft(Rect(95,69,36),Rect(79,51,41),0x608376,17);
            for(int s=-1;s<=1;s+=2){
                float x=58*s,r=s<0?23:19;
                Ball(x,27,24,r,r,0x447e87,3,far?8:16);
                Drum(16,r*.68f,r*.72f,0,10,SHStone,15,x,24);
                if(far)continue;
                Vector3 P(int i,int j){
                    float a=i*Mathf.PI/12,b=j*Mathf.PI/12;
                    return V(x,27+r*Mathf.Sin(b),24)+Polar((r+.16f)*Mathf.Cos(b),0,a);
                }
                for(int i=0;i<24;i++)for(int j=-4;j<=5;j++){
                    Beam(P(i,j),P(i,j+1),.13f,0xa9c6bf,0,4);
                    if(j%2==0)Beam(P(i,j),P(i+1,j),.14f,Steel,0,4);
                }
            }
            for(int i=-6;i<=6;i++)Box(1.4f,2,5,26,Pale,0,5*i,34);
            Box(70,12,12,13.2f,Pale,0,0,38);
        }
    }
}
