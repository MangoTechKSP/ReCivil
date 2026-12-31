using UnityEngine;

namespace ReCivil
{
    public sealed partial class AirfieldArt
    {
        // FAA Chart Supplement SW, 24 Dec 2026, p.275. This gate is deliberately
        // narrower than the artwork gate and leaves the crossing 1/19 lanes alone.
        static bool BaySystems(float length,float width,string low,string high,float a,float b)
        {
            if(Mathf.Abs(width-61)>.2f)return false;
            bool west=BayPair(low,high,a,b);
            if(!west && !BayPair(high,low,b,a))return false;
            return Mathf.Abs(length-((west?low:high)=="10L"?3618:3469))<18;
        }

        void BayLighting(float length,float width,int east,bool north,float displacement)
        {
            const int red=0xff3120,green=0x64ff93,amber=0xffc555;
            float half=length/2,edge=width/2+1.2f,ft=BayFoot;
            float z10=-east*(half+5*ft),z28=east*(half-displacement+5*ft);

            // AC 150/5340-30J, 2.3.2 and figs. A-3 / A-79. Two groups of four
            // at the west threshold show green into the approach and red on rollout.
            for(int side=-1;side<=1;side+=2){
                for(int j=0;j<4;j++){
                    float x=side*(edge-10*j*ft);
                    RunwayLamp(x,z10,green,east,5);
                    RunwayLamp(x,east*(half+5*ft),red,east,1);
                }
                if(north){
                    float post=side*(width/2+40*ft);
                    RunwayLamp(post,z10,White,east,6,.66f);
                    if(near){
                        Box(.19f,.19f,-1.2f,.44f,0x756e61,0,post,z10);
                        Box(.56f,.45f,.44f,.62f,0x555856,0,post,z10);
                    }
                }
            }
            // 200 ft runway. ALSF-2 extends 45 ft either side on 5 ft centres.
            // MALSR extends 10 ft either side on 10 ft centres.
            int n=north?29:11;
            for(int j=-n;j<=n;j++)RunwayLamp(j*(north?5:10)*ft,z28,green,-east,1);

            // Runway edge light spacing never exceeds 200 ft. Show yellow on
            // the last 2,000 ft, red instead of white to the displaced approach.
            // Use the two physical end bars as the spacing anchors. A half-step
            // offset would put a red edge fitting across the green threshold row.
            float span=length+10*ft;
            int gaps=Mathf.CeilToInt(span/(200*ft));
            for(int j=1;j<gaps;j++){
                float start=j*span/gaps-5*ft,finish=length-start;
                bool displaced=finish<displacement;
                bool caution=Mathf.Min(start,finish)<2000*ft;
                int ink=displaced?red:caution?amber:White;
                int mode=displaced?4:caution?2:3;
                int dir=!displaced && finish<start?east:-east;
                for(int side=-1;side<=1;side+=2)RunwayLamp(side*edge,east*(start-half),ink,dir,mode);
            }
            // Centreline colours are measured from the physical rollout end.
            // The short displacement is blank to the incoming 28 approach.
            int count=Mathf.FloorToInt(length/(50*ft));
            for(int j=0;j<count;j++){
                float z=(j-(count-1)*.5f)*50*ft,d=half-Mathf.Abs(z);
                bool blank=east*z>0 && d<displacement;
                bool stop=d<1000*ft || (d<3000*ft && (Mathf.Min(j,count-1-j)&1)!=0);
                RunwayLamp(0,z,stop?red:White,z>0?1:-1,blank?1:stop?2:3);
            }

            float end=half-displacement;
            FaaApproach(east,end,north,700);
            BayServicePier(east,end,north);
        }

        // FAA Order 6850.2C, figs. 2-1 and 2-4. Stations increase outwards
        // from the landing threshold. Use flush fittings on paved surfaces.
        void FaaApproach(int outward,float end,bool alsf,float elevatedFeet,bool alignment=true)
        {
            const int red=0xff3120;
            const float ft=BayFoot;
            void Lamp(float x,float along,int colour,int mode=1){
                float z=outward*(end+along*ft);
                RunwayLamp(x*ft,z,colour,-outward,mode,along>=elevatedFeet?.78f:.145f);
            }
            void WhiteBar(float x,float d,float pitch){
                for(int j=-2;j<=2;j++)Lamp(x+j*pitch,d,White);
            }
            if(alsf){
                for(int row=1;row<=24;row++){
                    WhiteBar(0,100*row,40.5f/12);
                    if(row>=10)Lamp(0,row*100+2.5f,White,10+24-row);
                }
                for(int t=-1;t<=1;t+=2){
                    for(int j=0;j<4;j++)Lamp(t*(14+5*j),500,White);
                    for(int j=0;j<8;j++)Lamp(t*(15+5*j),1000,White);
                    // Red side rows align with the 30 three-lamp touchdown bars.
                    for(int j=0;j<3;j++){
                        float x=t*(36+j*5);
                        for(int i=1;i<=9;i++)Lamp(x,i*100,red);
                        for(int i=1;i<=30;i++)Lamp(x,-i*100,White);
                    }
                }
            }else{
                // JO 6850.2C specifies a 66 ft crossbar, with the side groups
                // centred 28 ft off axis. Each five-light group spans 10 ft.
                for(int j=1;j<=7;j++)WhiteBar(0,j*200,2.5f);
                WhiteBar(-28,1000,2.5f);WhiteBar(28,1000,2.5f);
                if(alignment)for(int j=0;j<5;j++)Lamp(0,2400-j*200,White,30+j);
            }
        }

        void BayServicePier(int east,float end,bool north)
        {
            // Two distinct bay trestles visible on 2022 and 2024 NAIP frames.
            // The wider legacy arms are structures, not extra light stations.
            const int spine=0x685f56,steel=0x524f4d,tread=0x948878;
            float Z(float d)=>east*(end+d);
            float first=300*BayFoot+100,last=2400*BayFoot+1.2f;
            Box(1.34f,last-first,-.24f,.12f,tread,0,0,Z((first+last)/2));
            if(near)for(int t=-1;t<=1;t+=2)
                Box(.12f,last-first,-.39f,.18f,spine,0,t*.65f,Z((first+last)/2));
            for(int j=7;j<=24;j++){
                float z=Z(j*100*BayFoot);
                bool wide=north?j<=13:j==10 || j==13;
                float span=wide?(north || j==13?32:24):north?5.4f:j<=14 && j%2==0?6.2f:1.55f;
                if(near || wide){
                    Box(span,1.02f,near?.18f:.12f,.50f,spine,0,0,z);
                    if(near){
                        Box(span,.61f,.50f,.74f,tread,0,0,z);
                        if(north && j>=10)Box(.52f,.53f,.12f,.74f,steel,0,0,z+east*.762f);
                    }
                }
                if(!near)continue;
                for(int t=-1;t<=1;t+=2){
                    Box(.31f,.35f,-8,.20f,steel,0,t*.52f,z);
                    if(wide){
                        Box(.38f,.42f,-8,.20f,steel,0,t*(span*.5f-1),z);
                        Box(.32f,.36f,-8,.20f,steel,0,t*span*.24f,z);
                    }
                }
            }
            if(north && near){
                // Small side landing and a widened service platform on the spine.
                Box(9.2f,8.6f,-.25f,.12f,tread,0,-east*5.29f,Z(1150*BayFoot));
                for(int t=-1;t<=1;t+=2)
                    Box(.4f,.4f,-8,-.21f,steel,0,-east*9.1f,Z(1150*BayFoot+t*3.6f));
                Box(2.78f,9,-.34f,.17f,spine,0,0,Z(1400*BayFoot));
            }
        }
    }
}
