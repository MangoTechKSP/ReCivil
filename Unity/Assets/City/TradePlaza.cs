using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        // NYC survey footprint centroids, z14 / 4823 / 6160. Each parcel
        // follows its own street alignment, including the Greenwich Street skew.
        public static readonly Mark[] TradePlaza={
            new Mark("WTC3","3 World Trade Center",40.7109781,-74.0116604,49,328.88f,-27),
            new Mark("WTC4","4 World Trade Center",40.7103162,-74.0119941,43,297.79f,-29.7f),
            new Mark("WTC7","7 World Trade Center",40.7134134,-74.0120753,36,225.86f,-30.4f)
        };
        public static bool TradeModel(Batch b,Vector3 p,Mark item,bool far)
        {
            if(item.Id!="WTC3" && item.Id!="WTC4" && item.Id!="WTC7")return false;
            var t=new Landmark(b,p,item,far);
            b.Seed=(int)(item.Height*10);
            if(item.Id=="WTC3")t.TradeThree();
            else if(item.Id=="WTC4")t.TradeFour();
            else t.TradeSeven();
            return true;
        }

        // Vertices go clockwise from the northwest corner. Independent corner
        // offsets retain the acute and obtuse ends of the actual floor plates.
        void TradeSkin(Vector3[] plan,float lo,float hi,int tint,int style,
                       float scale=1,bool ribs=false,bool capped=true)
        {
            var lower=new Vector3[plan.Length];var upper=new Vector3[plan.Length];
            for(int i=0;i<plan.Length;i++){
                lower[i]=plan[i]*scale+Vector3.up*lo;
                upper[i]=plan[i]*scale+Vector3.up*hi;
            }
            Loft(lower,upper,tint,style,capped,lo);
            if(far || !ribs)return;
            for(int i=0;i<plan.Length;i++){
                var a=plan[i]*scale;var b=plan[(i+1)%plan.Length]*scale;
                var face=Vector3.Cross(b-a,Vector3.up).normalized;
                int n=Mathf.RoundToInt((b-a).magnitude/3.25f);
                for(int j=0;j<n;j++){
                    var at=Vector3.Lerp(a,b,(float)j/n)+face*.072f;
                    Beam(at+Vector3.up*lo,at+Vector3.up*hi,j==0?.23f:.072f,
                         j==0?0xc1ccd0:0x99aeb9,0,4);
                }
            }
        }
        void TradeCrown(Vector3[] plan,float height,int tint)
        {
            TradeSkin(plan,height-9.2f,height-1.2f,tint,16);
            TradeSkin(plan,height-1.2f,height-.75f,0xd2e2e6,5,1.004f);
            TradeSkin(plan,height-.75f,height,0xaebdc3,0);
            if(far)return;
            for(int i=0;i<plan.Length;i++){
                var a=plan[i];var b=plan[(i+1)%plan.Length];
                var outwards=Vector3.Cross(b-a,Vector3.up).normalized;
                for(int j=0;j<6;j++){
                    var d=Vector3.up*(height-8.65f+j*1.28f)+outwards*.12f;
                    Quad(a+d,b+d,b+d+Vector3.up*.2f,a+d+Vector3.up*.2f,0x546976);
                }
            }
        }
        void TradeThree()
        {
            var basePlan=new[]{V(-50,0,27.5f),V(-12,0,27.5f),V(41,0,29.5f),V(45,0,16),
                               V(45,0,-16),V(41,0,-30),V(-39,0,-29)};
            // RSHP's three parallel planes. The two shoulders end at different
            // levels on the Cortlandt (south) and Dey Street (north) sides.
            const float podium=62.48f,south=218.85f,north=284.99f,cx=-1.5f;
            const int steel=0xc7d1d4;
            TradeSkin(basePlan,-7,18.29f,0x506e80,9,.973f,true,false);
            TradeSkin(basePlan,18.29f,54,0x7795a5,4,1,true,false);
            TradeSkin(basePlan,54,podium-.92f,0x536773,16,1,false,false);
            TradeSkin(basePlan,podium-.92f,podium,0xaab9be,0);
            var middle=Rect(64,36.4f,0,cx);
            TradeSkin(middle,podium,l.Height-9.2f,0x7192a3,3,1,true,false);
            TradeCrown(middle,l.Height,0x6d8390);
            for(int s=-1;s<=1;s+=2){
                float roof=s<0?south:north,z=26.95f*s;
                var shoulder=Rect(60,8.45f,0,cx,22.175f*s);
                TradeSkin(shoulder,podium,roof-3.4f,0x638698,3,1,true,false);
                TradeSkin(shoulder,roof-3.4f,roof-.64f,0x536976,16,1,false,false);
                TradeSkin(shoulder,roof-.64f,roof,0xb4c2c5,0);
                // A K at each end of each shoulder. Keep the middle bays open
                // and return the steel frame around the sides of the corner.
                for(int k=-1;k<=1;k+=2){
                    float post=cx+k*15.8f,edge=cx+k*30.4f;
                    Box(1.03f,.96f,podium,roof,steel,0,post,z);
                    Box(.88f,.97f,podium,l.Height,steel,0,cx+k*31.88f,s*18.26f);
                    int count=s<0?4:6;
                    for(int j=0;j<count;j++){
                        float lo=Mathf.Lerp(podium,roof,(float)j/count);
                        float hi=Mathf.Lerp(podium,roof,(j+1f)/count);
                        float mid=(lo+hi)*.5f;
                        var knee=V(post,mid,z);
                        Beam(knee,V(edge,lo+.5f,z),.62f,steel,0,4);
                        Beam(knee,V(edge,hi-.5f,z),.62f,0xe0e5e4,0,4);
                        Beam(V(edge,lo+.5f,z),V(edge,mid,s*18.35f),.49f,steel,0,4);
                        Beam(V(edge,hi-.5f,z),V(edge,mid,s*18.35f),.49f,steel,0,4);
                        if(far)continue;
                        Box(1.66f,1.27f,mid-.86f,mid+.86f,0xadbcc2,0,post,z);
                        Box(14.8f,.77f,lo+.11f,lo+.91f,steel,0,cx+23.1f*k,z);
                    }
                }
                // Planted edges on the trading floor roof and on each setback.
                Box(4.65f,34,podium,podium+.48f,0x526b47,0,cx+s*36.35f);
                Box(52,2.4f,roof,roof+.46f,0x637955,0,cx,s*24.46f);
                if(far)continue;
                for(int j=-5;j<=5;j++){
                    Box(.64f,.31f,podium,l.Height-9.2f,0xb5c2c7,0,cx+s*32.23f,j*3.12f);
                    Drum(6,1.21f,.74f,roof+.4f,roof+1.43f+.28f*(j&1),0x698650,0,cx+4.66f*j,s*24.43f);
                }
                for(int j=-6;j<=6;j++)
                    Box(1.36f,1.71f,podium+.47f,podium+1.35f,0x698657,0,cx+s*36.54f,j*2.56f);
                Box(59.7f,.24f,roof+.96f,roof+1.12f,steel,0,cx,s*26.51f);
            }
        }
        void TradeFour()
        {
            var basePlan=new[]{V(-45,0,25),V(-31.9f,0,29.6f),V(36.4f,0,29.7f),
                               V(39.7f,0,-30.3f),V(-31.2f,0,-30.5f)};
            var shaft=new[]{V(-37,0,28.8f),V(33.6f,0,28.8f),V(39.1f,0,-29.3f),V(-31.5f,0,-29.3f)};
            var upper=new[]{V(-19.4f,0,28.8f),V(30,0,28.8f),V(39.1f,0,-29.3f),V(-31.5f,0,-29.3f)};
            TradeSkin(basePlan,-7,14.4f,0x465c68,9,.973f,true,false);
            TradeSkin(basePlan,14.4f,15.2f,0xffdeb2,5,1,false,false);
            TradeSkin(basePlan,15.2f,55,0x87a5af,3,1,true);
            // Flush, reflective blue glass. The triangular terrace cuts into
            // the north edge at the change of floor plate on the 57th floor.
            TradeSkin(shaft,55,218,0x8ba5b3,3,1,false,false);
            TradeSkin(shaft,218,226,0x708891,16);
            TradeSkin(upper,226,l.Height-9.2f,0x86a4b5,3,1,false,false);
            TradeCrown(upper,l.Height,0x8fa5ae);
            if(far)return;
            for(int i=0;i<4;i++){
                var corner=shaft[i];
                Beam(corner+Vector3.up*55,corner+Vector3.up*226,.172f,0xc5d4d9,0,4);
                var a=upper[i];var b=upper[(i+1)%4];
                Beam(a+Vector3.up*226,a+Vector3.up*l.Height,.2f,0xd2dfe1,0,4);
                var n=Vector3.Cross(b-a,Vector3.up).normalized;
                for(int j=1;j<=3;j++){
                    var d=Vector3.up*(226+15.6f*j)+n*.07f;
                    Quad(a+d,b+d,b+d+Vector3.up*.13f,a+d+Vector3.up*.13f,0xa3b8c0);
                }
                Beam(corner+Vector3.up*226.94f,shaft[(i+1)%4]+Vector3.up*226.94f,.085f,Steel,0,4);
            }
            Box(3.9f,18,226,226.62f,0x677b5c,0,-30,17);
            Box(8,29,9.4f,10,0x9eb3b7,0,-39,-.3f,.242f);
        }
        void TradeSeven()
        {
            var floor=new[]{V(-35.6f,0,29.2f),V(16.6f,0,29.2f),V(35.6f,0,-29.2f),V(-16.6f,0,-29.2f)};
            TradeSkin(floor,-6,11.4f,0x435764,9,.958f,true,false);
            // The solid utility base has a perforated screen rather than offices.
            TradeSkin(floor,11.4f,45.5f,0x687c8a,16,1,true,false);
            TradeSkin(floor,45.5f,46.05f,0xaabfd1,5,1.004f,false,false);
            TradeSkin(floor,46.05f,l.Height-9.2f,0x7192a7,3,1,true,false);
            TradeCrown(floor,l.Height,0x7b9099);
            if(far)return;
            for(int i=0;i<4;i++){
                var a=floor[i];var b=floor[(i+1)%4];
                var n=Vector3.Cross(b-a,Vector3.up).normalized;
                for(int j=0;j<25;j++){
                    var d=n*.193f+Vector3.up*(12.3f+j*1.32f);
                    Quad(a+d,b+d,b+d+Vector3.up*.33f,a+d+Vector3.up*.33f,0xa0b1bb);
                }
                for(int k=1;k<6;k++){
                    var d=Vector3.up*(46.05f+27.3f*k)+n*.046f;
                    Quad(a+d,b+d,b+d+Vector3.up*.21f,a+d+Vector3.up*.21f,0x546a77);
                }
            }
            Box(25,6.1f,8.6f,9.25f,0x9fb0b9,0,8,-30);
            Box(23,.28f,8.58f,8.82f,0xffd298,5,8,-32.89f);
        }
    }
}
