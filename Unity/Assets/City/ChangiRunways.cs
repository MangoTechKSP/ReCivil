using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // Singapore AIP WSSS AD 2.9, 2.12-14 and ADC-2. These are the permanent
        // installations. Operational restrictions are independent of the artwork.
        // Compare the source endpoints' lengths, retaining the existing transforms.
        static bool ChangiPair(string a,string b,float length,float start,float stop){
            if(start!=0)return false;
            if(a=="02L" && b=="20R")return Mathf.Abs(length-4030.91f)<1 && Mathf.Abs(stop-740.36f)<.1f;
            if(stop!=0)return false;
            if(a=="02C" && b=="20C")return Mathf.Abs(length-4019.64f)<1;
            return a=="02R" && b=="20L" && Mathf.Abs(length-4015.54f)<1;
        }

        static PapiGuide ChangiGuide(string id)=>new PapiGuide{
            Count=4,Side=id=="20C"?'L':'B',Degrees=3,
            Station=id=="02L"?422:id=="20R"?410:id[2]=='C'?418:415
        };

        void ChangiStrip(float length,float width,string low,string high,float a,float b,bool lit){
            float half=length*.5f;
            int order=low[0]=='0'?1:-1;
            bool east=low=="02R" || high=="02R";
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,east?0x43484b:0x474c4e,0,55);
            for(int t=-1;t<=1;t+=2){
                Patch(t*37.5f,0,15,length,0x5b605f,-.012f);
                Patch(t*29.55f,0,.9f,length,White);
                if(near)for(int i=1;i<=3;i++)Patch(t*(30+3.75f*i),0,.075f,length,0x4b504e,-.005f);
            }
            float range=length-a-b-200;
            int n=Mathf.RoundToInt((range-35)/60);
            for(int i=0;i<=n;i++){
                float s=i*(range-35)/n;
                bool stained=near && !east && (Mathf.Abs(s-340)<175 || Mathf.Abs(range-s-375)<175);
                Patch(0,-half+a+117.5f+s,.9f,35,stained?0xc1c1b9:White);
            }
            ChangiEnd(low,1,half,a,lit);
            ChangiEnd(high,-1,half,b,lit);
            if(!lit)return;
            const int red=0xff3120,amber=0xffc555;
            // Symmetric 30 m and 60 m pitches absorb the coordinate residual at
            // both ends. Inside 20R's displacement only departing 02L sees CL.
            int count=Mathf.FloorToInt(length/30);
            for(int j=0;j<count;j++){
                float z=(j-(count-1)*.5f)*30,d=half-Mathf.Abs(z);
                int dir=z>0?1:-1;
                bool warn=d<300 || (d<900 && (Mathf.Min(j,count-1-j)&1)==0);
                RunwayLamp(0,z,warn?red:White,dir,d<(dir>0?b:a)?1:warn?2:3);
            }
            count=Mathf.FloorToInt(length/60);
            for(int j=0;j<count;j++){
                float z=(j-(count-1)*.5f)*60,d=half-Mathf.Abs(z);
                int dir=z>0?1:-1;
                for(int t=-1;t<=1;t+=2){
                    if(dir==order && d<a+b)RunwayLamp(t*32.5f,z,red,-dir,d<600?4:2);
                    else RunwayLamp(t*32.5f,z,d<600?amber:White,dir,d<600?2:3);
                }
            }
        }

        void ChangiEnd(string id,int dir,float half,float shift,bool lit){
            float threshold=half-shift;
            float Z(float s)=>dir*(s-threshold);
            Vector3 P(float x,float s)=>V(dir*x,.036f,Z(s));
            void Band(float x,float s,float w,float h,float dx=0)=>
                m.Face(P(x,s),P(x+dx,s+h),P(x+dx+w,s+h),P(x+w,s),White);
            // ADC-2 shows 40 m keys and compact stacked numerals. The long
            // white arrows are on take-off pavement, never on the stopway.
            if(shift>0){
                Patch(0,Z(0),58,2,White);
                for(int j=0;j<14;j++){
                    float tip=-6-j*50;
                    m.Face(P(-2.65f,tip-11),P(0,tip),P(0,tip-4),P(-1.7f,tip-11),White);
                    m.Face(P(1.7f,tip-11),P(0,tip-4),P(0,tip),P(2.65f,tip-11),White);
                    Band(-.22f,tip-30,.44f,25);
                }
            }
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<8;j++)Patch(t*(2.7f+3.6f*j),Z(26),1.8f,40,White);
                // Narrow longitudinal paint gaps on the aiming rectangles
                // follow the operator's runway photograph. Merge them at range.
                if(near)for(int j=0;j<22;j++)Patch(t*(9.18f+.38f*j),Z(422.5f),.30f,45,White);
                else Patch(t*13.17f,Z(422.5f),8.34f,45,0xdadbd3);
                if(near)for(int j=1;j<=6;j++){
                    if(j==3)continue;
                    int bars=j<3?3:j==4?2:1;
                    for(int i=0;i<bars;i++)Patch(t*(10.05f+i*3.3f),Z(j*150+11.25f),1.8f,22.5f,White);
                }
            }
            char letter=id[2];
            Band(-2,60,1,12);
            if(letter!='R')Band(-1,60,3,2);
            if(letter!='L')Band(-1,70,3,2);
            if(letter=='R'){
                Band(-1,65,3,2);Band(1,67,1,3);Band(1,60,1,5,-1.65f);
            }
            float zero=id[0]=='0'?-5.8f:1.8f,two=-4-zero;
            Band(zero,76,4,2);Band(zero,86,4,2);Band(zero,78,1,8);Band(zero+3,78,1,8);
            Band(two,76,4,2);Band(two,78,1,1);Band(two,79,1,5,3);Band(two+3,84,1,2);
            Band(two,86,4,2);Band(two,85,1,1);
            // Inactive military hookwire cuts remain flush on the eastern strip.
            bool east=id=="02R" || id=="20L";
            if(east && near)Patch(0,Z(490),58,.18f,0x292f32,.009f);
            if(near)ChangiWear(dir,threshold,east);
            // Each stopway is 60 m. The chevron paving on the northwestern
            // strip continues a further 60 m beyond its red stopway end row.
            int depth=id=="20R"?120:60;
            Patch(0,-dir*(half+depth*.5f),60,depth,0x595b5b,-.009f);
            if(id=="20R")for(int j=0;j<4;j++){
                float s=-shift-20-30*j,x=j==3?8:22;
                m.Face(P(-x,s-x),P(0,s),P(0,s-1.45f),P(-x,s-x-1.45f),Yellow);
                m.Face(P(x,s-x-1.45f),P(0,s-1.45f),P(0,s),P(x,s-x),Yellow);
            }
            if(letter=='C')ChangiScreen(dir,half,lit);
            if(lit)ChangiLights(dir,threshold,shift);
        }

        void ChangiWear(int dir,float threshold,bool light){
            for(int t=-1;t<=1;t+=2)for(int j=0;j<10;j++){
                float x=t*(1.36f+j*.82f),w=.24f+(j%3)*.067f;
                float a=153+(j*71+t*19)%167,b=390+(j*17)%89,c=759+(j*59+t*37)%207;
                int ink=light?0x393e40:j%3==1?0x2c3033:0x34383a;
                int fade=light?0x43484b:0x474c4e;
                Vector3 P(float u,float s)=>V(dir*(x+u),.013f,dir*(s-threshold));
                int k=m.V.Count;
                m.Face(P(-.08f,a),P(-w,b),P(w,b),P(.08f,a),ink);
                m.Face(P(-w,b),P(-.13f,c),P(.13f,c),P(w,b),ink);
                m.SetTint(k,fade);m.SetTint(k+3,fade);m.SetTint(k+5,fade);m.SetTint(k+6,fade);
            }
        }

        // ADC-2 shows a shallow step in each striped screen before K and L.
        // Height and panel divisions are illustrative. Keep the centre low
        // between the 570 and 600 m rows, away from the stopway and RESA.
        void ChangiScreen(int dir,float half,bool lit){
            void Panel(float x,float d,float w,float height){
                float z=-dir*(half+d);
                Box(w,.32f,-.36f,height,0xe1ded6,0,x,z);
                if(near)for(int face=-1;face<=1;face+=2){
                    Vector3 P(float u,float y)=>V(x+face*u,y,z-face*.18f);
                    for(float u=-w*.5f+1;u<w*.5f-4;u+=5)
                        m.Face(P(u,0),P(u+1.65f,height),P(u+4.1f,height),P(u+2.45f,0),0xc84030);
                }
                if(lit)for(int j=-1;j<=1;j++)RunwayLamp(x+j*(w*.5f-1),z,0xff3120,dir,3,height+.14f);
            }
            Panel(0,586,68,1.35f);
            for(int t=-1;t<=1;t+=2)Panel(t*100,572,132,2.15f);
        }

        void ChangiLights(int dir,float threshold,float shift){
            const int red=0xff3120,green=0x64ff93;
            float Z(float s)=>dir*(s-threshold);
            void Light(float x,float s,int ink,int mode=1){
                RunwayLamp(dir*x,Z(s),ink,dir,mode,s< -shift-(shift>0?120:60)?.82f:.145f);
            }
            void Bar(float x,float s,int ink){
                if(near)for(int j=0;j<4;j++)Light(x+j-1.5f,s,ink);
                else Light(x,s,ink);
            }
            for(int j=0;j<20;j++)Light((j-9.5f)*2.9f,1.3f,green);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<5;j++)Light(t*(31+1.65f*j),1.3f,green);
                Light(t*44,1.3f,White,6);
                for(int j=0;j<5;j++){
                    float x=t*(3+j*6);
                    RunwayLamp(x,Z(.35f-shift),red,-dir,1,.12f);
                    RunwayLamp(x,Z(-59.65f-shift),red,-dir,1,.12f);
                }
                RunwayLamp(t*32.5f,Z(-30-shift),red,-dir,1,.12f);
            }
            // 20R uses a five-crossbar distance code and has no TDZ lights.
            if(shift>0){
                for(int j=1;j<=30;j++){
                    int n=j<=10?1:j<=20?2:3;
                    for(int k=0;k<n;k++)Light((k-(n-1)*.5f)*1.5f,-30*j,White);
                    if(j%5!=0 || j==30)continue;
                    for(int t=-1;t<=1;t+=2)for(int k=0;k<3+j/5;k++)
                        Light(t*(4.5f+3*k),-30*j,White);
                }
                return;
            }
            for(int t=-1;t<=1;t+=2)for(int j=1;j<=15;j++)Bar(t*11.5f,j*60,White);
            for(int j=1;j<=30;j++){
                float s=-j*30;
                Bar(0,s,White);
                if(j<=9)for(int t=-1;t<=1;t+=2)Bar(t*11.5f,s,red);
                if(j==5 || j==10)for(int t=-1;t<=1;t+=2)
                    for(int k=0;k<(j==5?5:9);k++)Light(t*(3+1.5f*k),s,White);
                // One pulse per outer station. Use a small axial offset to
                // avoid co-located apertures when the far LOD reduces each group.
                if(j>10)Light(0,s+.8f,White,40-j);
            }
        }
    }
}
