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
            var tower=Rect(61,48,0,-1.5f);
            TradeSkin(basePlan,-7,12,0x566c79,9, .973f,true,false);
            TradeSkin(basePlan,12,55,0x7795a5,4,1,true,false);
            TradeSkin(basePlan,55,65,0x536773,16,1,false,false);
            TradeSkin(basePlan,65,68,0x95a7ac,0);
            TradeSkin(basePlan,68,68.62f,0xffdeae,5,1.002f,false,false);
            TradeSkin(tower,68,280,0x638698,3,1,true);
            var pent=Rect(50,42,0,-2);
            TradeSkin(pent,280,300,0x7f9aa9,4,1,true);
            var top=Rect(43,36,0,-2);
            TradeSkin(top,300,l.Height-9.2f,0x7192a3,3,1,true,false);
            TradeCrown(top,l.Height,0x6d8390);
            for(int s=-1;s<=1;s+=2){
                float z=24.69f*s;
                // The exposed stainless-steel load path on the two long faces.
                for(int i=0;i<4;i++){
                    float y=68+i*53;
                    var bottom=V(-1.5f,y,z);var peak=V(-1.5f,y+53,z);
                    for(int k=-1;k<=1;k+=2){
                        var knee=V(-1.5f+29.9f*k,y+26.5f,z);
                        Beam(bottom,knee,.79f,0xbfc9cd,0,4);
                        Beam(knee,peak,.79f,0xe0e3dc,0,4);
                        if(!far)Box(1.95f,1.56f,y+25.47f,y+27.53f,0x9faeb3,0,knee.x,z);
                    }
                    if(!far)Box(60.9f,.81f,y+.28f,y+1.4f,0xb0c0c5,0,-1.5f,z);
                }
                for(int k=-1;k<=1;k+=2){
                    float x=-1.5f+k*30;
                    Box(1.43f,1.61f,68,282,0xc6d1d2,0,x,z);
                    if(far)continue;
                    Box(1.65f,2.7f,68,280,0x435967,16,x+k*.24f,s*21.3f);
                    Box(.75f,1.1f,280,300.65f,0xd3d9d6,0,-2+k*24.55f,s*20.86f);
                    Box(.87f,.92f,300,l.Height,0xc7cfd0,0,-2+k*21.15f,s*17.86f);
                }
                if(far)continue;
                // Mechanical fins and planted setback above the trading floors.
                for(int j=-4;j<=4;j++)
                    Box(.74f,.43f,68.55f,279.7f,0xb5c2c7,0,-1.5f+s*30.65f,j*4);
                Box(5.7f,32,68,68.52f,0x536749,0,s*36);
                Box(5.6f,30,280,280.48f,0x687c60,0,-1.5f+s*27.8f);
                Box(49,2.4f,300,300.41f,0x859093,0,-2,s*19.5f);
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
