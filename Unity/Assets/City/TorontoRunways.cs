using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        const int TorontoAsphalt=59;

        // The CFS declared lengths differ slightly from this stored frame.
        // Keep the original deck and the physical takeoff ends.
        static bool TorontoPair(string a,string b,float length,float x,float y){
            bool Fit(float l,float p,float q)=>Mathf.Abs(length-l)<.25f &&
                Mathf.Abs(x-p)<.04f && Mathf.Abs(y-q)<.04f;
            return (a=="05"  && b=="23"  && Fit(3384.70f,41.15f,209.09f)) ||
                   (a=="06L" && b=="24R" && Fit(2953.46f,0,60.05f)) ||
                   (a=="06R" && b=="24L" && Fit(2740.98f,0,0)) ||
                   (a=="15L" && b=="33R" && Fit(3367.13f,0,0)) ||
                   (a=="15R" && b=="33L" && Fit(2766.35f,179.22f,179.22f));
        }
        internal static float TorontoPad(string id)=>id=="05" || id=="23"?45:
            id=="06L"?45:id=="15R"?12:id=="33L"?0:30;
        static float TorontoSpan(string id)=>id=="23"?0:(id=="24R"?1400:2400)*BayFoot;
        static PapiGuide TorontoGuide(string id)=>new PapiGuide{
            Count=4,Side=id=="15R"?'R':'L',Degrees=3,
            Station=id=="05"?492:id=="23"?393:id=="06L"?435:id=="24R"?483:
                    id=="06R"?462:id=="24L"?461:id=="15L"?453:id=="33R"?396:id=="15R"?493:462
        };

        void TorontoStrip(float length,float width,string low,string high,float a,float b,bool lit,PapiGuide from,PapiGuide to){
            float half=length*.5f,edge=width*.5f;
            bool north=low=="05" || high=="05",west=low=="15R" || high=="15R";
            bool crossing=west || low=="15L" || high=="15L";
            bool inner=low=="06L" || high=="06L";
            int forward=low[0]=='3' || low[0]=='2'?-1:1;
            float z1=forward*((north?1574:west?328.1f:349.8f)-half),z2=forward*(2638.1f-half);
            bool Cross(float z,float halfGap)=>((north || crossing) && Mathf.Abs(z-z1)<halfGap) ||
                                               (north && Mathf.Abs(z-z2)<halfGap);
            int tar=north?0x4e5456:west?0x595659:crossing?0x707375:inner?0x757977:0x686b69;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,tar,crossing?-.012f:0,TorontoAsphalt);
            // 05/23 keeps its markings through both intersections. Interrupt
            // the other course at grade and keep vertical skirts out of both.
            float bottom=-half-TorontoPad(low),top=half+TorontoPad(high);
            for(int t=-1;t<=1;t+=2){
                float x=t*edge;
                void Side(float p,float q){
                    float start=t>0?p:q,end=t>0?q:p;
                    m.Face(V(x+t*2,-64,end),V(x+t*2,-64,start),V(x,0,start),V(x,0,end),0x716c62);
                }
                if(north){
                    float left=Mathf.Min(z1,z2),right=Mathf.Max(z1,z2);
                    Side(bottom,left-36);Side(left+36,right-36);Side(right+36,top);
                }else if(crossing){Side(bottom,z1-36);Side(z1+36,top);}
                else Side(bottom,top);
                float z=t>0?top:bottom;
                m.Face(V(-x-2*t,-64,z+t*2),V(x+2*t,-64,z+t*2),V(x,0,z),V(-x,0,z),0x716c62);
                if(!crossing)Patch(t*(edge-.45f),0,.9f,length,White);
                else{
                    Patch(t*(edge-.45f),(-half+z1-32)*.5f,.9f,half+z1-32,White);
                    Patch(t*(edge-.45f),(half+z1+32)*.5f,.9f,half-z1-32,White);
                    float hold=z1+t*91;
                    for(int j=0;j<2;j++){
                        Patch(0,hold+t*(.3f+.6f*j),width,.3f,Yellow,.042f);
                        for(int k=-9;k<=9;k++)Patch(k*3,hold-t*(.3f+.6f*j),1.5f,.3f,Yellow,.042f);
                    }
                }
            }
            float first=a-half+(north?84:98),last=half-b-(north?84:98);
            int n=Mathf.RoundToInt((last-first)/60);
            for(int j=0;j<=n;j++){
                float z=first+(last-first)*j/n;
                if(crossing && Mathf.Abs(z-z1)<47)continue;
                Patch(0,z,.92f,30,White);
            }
            TorontoEnd(low,1,half,width,a,tar,lit,from);
            TorontoEnd(high,-1,half,width,b,tar,lit,to);
            if(!lit)return;
            // CFS lighting code A is absent only on 15R/33L.
            if(!west){
                n=Mathf.FloorToInt(length/(50*BayFoot));
                for(int j=0;j<n;j++){
                    float z=(j-(n-1)*.5f)*(50*BayFoot);
                    if(crossing && Cross(z,32))continue;
                    float remain=half-Mathf.Abs(z);
                    bool stop=remain<1000*BayFoot || (remain<3000*BayFoot && (Mathf.Min(j,n-1-j)&1)==0);
                    // Before a displaced threshold only the reciprocal rollout sees these lamps.
                    bool blank=remain<(z<0?a:b);
                    RunwayLamp(0,z,stop?0xff3120:White,z>=0?1:-1,blank?1:stop?2:3);
                }
            }
            n=Mathf.FloorToInt(length/(200*BayFoot));
            for(int j=0;j<n;j++){
                float z=(j-(n-1)*.5f)*(200*BayFoot);
                if(Cross(z,35))continue;
                bool starter=half+z<a || half-z<b,amber=half-Mathf.Abs(z)<2000*BayFoot;
                int dir=z>=0?1:-1;
                for(int t=-1;t<=1;t+=2)RunwayLamp(t*(edge+1.1f),z,
                    starter?0xff3120:amber?0xffc555:White,starter?-dir:dir,starter?4:amber?2:3);
            }
        }

        void TorontoEnd(string id,int dir,float half,float width,float shift,int tar,bool lit,PapiGuide guide){
            float limit=half-shift,pad=TorontoPad(id);
            float Z(float s)=>dir*(s-limit);
            bool north=id.Length==2,east=id=="06R" || id=="24L",west=id=="15R" || id=="33L";
            if(pad>0){
                int shade=east || id=="23"?0xb5ad9d:west?0x706b63:0x656763;
                Patch(0,Z(-shift-pad*.5f),width,pad,shade,0);
                Vector3 C(float x,float s)=>V(dir*x,.036f,Z(-shift-s));
                for(int t=-1;t<=1;t+=2)for(float s=-12;s<pad-1.5f;s+=15){
                    float l=Mathf.Max(0,-s),r=Mathf.Min(23,pad-1.45f-s);
                    if(r<=l)continue;
                    float x=t<0?-r:l,y=t<0?-l:r;
                    m.Face(C(x,s+Mathf.Abs(x)+1.4f),C(x,s+Mathf.Abs(x)),
                           C(y,s+Mathf.Abs(y)),C(y,s+Mathf.Abs(y)+1.4f),0xf1d279);
                }
                Patch(0,Z(-shift-.25f),width,.5f,Yellow,.041f);
            }
            for(float s=shift<50?15:31;s<=shift-20;s+=60){
                Patch(0,Z(-s-10),.82f,20,White);
                for(int t=-1;t<=1;t+=2){
                    Vector3 A(float x,float y)=>V(dir*t*x,.036f,Z(-s+y));
                    if(t>0)m.Face(A(1.6f,0),A(0,9),A(.65f,9),A(2.25f,0),White);
                    else m.Face(A(2.25f,0),A(.65f,9),A(0,9),A(1.6f,0),White);
                }
            }
            Patch(0,Z(.9f),width,1.8f,White);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<8;j++)Patch(t*(.75f+j)*3.6f,Z(21),2,30,White);
                Patch(t*14.5f,Z(422.5f),6.5f,45,White);
                for(int j=1;j<=6;j++){
                    if(j==3 || (id=="15R" && j==1))continue;
                    float depth=id=="15L" && j==2?16:22.5f;
                    Patch(t*13,Z(150*j+depth*.5f),3.2f,depth,White);
                }
            }
            SchipholDigits(id,dir,limit,48,.5f,15);
            TorontoWear(dir,limit,tar,north || east,id=="15L" || id=="15R",id=="23");
            if(!lit)return;
            if(near && guide.Station>0 && guide.Station<limit)
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float x=guide.Lateral(width,guide.Count-1)+1.4f;
                    Box(x-width*.5f,3.4f,-64,-.07f,0x797769,0,-dir*bank*(width*.5f+x)*.5f,Z(guide.Station));
                }
            TorontoLights(id,dir,half,width,shift,pad);
        }


        void TorontoWear(int dir,float limit,int pavement,bool heavy,bool beyondCrossing,bool shortTrack){
            float start=beyondCrossing?391:heavy?90:180;
            float peak=shortTrack?365:heavy?445:505;
            int ink=heavy?0x252732:beyondCrossing?0x55565b:0x35363c;
            for(int t=-1;t<=1;t+=2)for(int k=0;k<(near?7:1);k++){
                float x=k==0?0:.65f+k*1.13f,w=k==0?8:.075f+.07f*(k%3);
                float begin=start+(k*19+7*t+7)%62,end=(shortTrack?850:1080)-(k*33+11*t+11)%108;
                int shade=k==0?ink:k%3==0?ink+0x0d0d0d:ink-0x0b0b0b;
                Vector3 P(float u,float s)=>V(dir*t*(x+w*u),k==0?.012f:.016f,dir*(s-limit));
                void Fade(float a,float b,float l,float r,int tone,int outTone){
                    float side=k==0?0:-1;
                    int i=m.V.Count;
                    if(t>0)m.Face(P(side*l,a),P(side*r,b),P(r,b),P(l,a),tone,TorontoAsphalt);
                    else m.Face(P(l,a),P(r,b),P(side*r,b),P(side*l,a),tone,TorontoAsphalt);
                    m.SetTint(i+1,outTone);m.SetTint(i+2,outTone);
                }
                Fade(begin,peak,.69f,1,pavement,shade);
                Fade(peak,peak+185,1,.90f,shade,shade);
                Fade(peak+185,end,.90f,.45f,shade,pavement);
            }
        }

        // NAV CANADA, CFS CYYZ and CAP GEN, effective 24 December 2026.
        // AL and AN are not interchangeable. AW on 24R ends at 1400 ft.
        void TorontoLights(string id,int dir,float half,float width,float shift,float pad){
            const float ft=BayFoot;
            float end=half-shift,clear=pad+shift+2;
            bool alsf=id=="05" || id=="06L";
            int count=alsf?41:21;
            for(int i=0;i<count;i++)
                RunwayLamp((i-(count-1)*.5f)*(alsf?5:10)*ft,dir*(1.5f-end),0x64ff93,dir,1,.145f);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<4;j++)RunwayLamp(t*(j+.5f)*width/8,dir*(.4f-half),0xff3120,-dir,1,.12f);
                if(id=="24R")RunwayLamp(t*(width*.5f+10),-dir*end,White,dir,6,.145f);
            }
            if(id=="23")return;
            if(alsf){
                FaaApproach(-dir,end,true,clear/ft);
                if(near)LosAngelesFrames(dir,end,clear,true,-64);
                return;
            }
            int rows=id=="24R"?7:12;
            for(int j=1;j<=rows;j++){
                // The 33R extension intersects 06L/24R and 06R/24L at
                // 293 m and 599 m. Never put an approach rack on those decks.
                if(id=="33R" && (j==5 || j==10))continue;
                float distance=j*200*ft,z=-dir*(end+distance);
                bool raised=distance>=clear;
                void Lamp(float x,int mode=1)=>RunwayLamp(x,z,White,dir,mode,raised?.78f:.145f);
                if(j<=7){
                    if(near)for(int i=-2;i<=2;i++)Lamp(i*.8f);
                    else Lamp(0);
                    if(j==5)for(int t=-1;t<=1;t+=2)for(int i=0;i<5;i++)Lamp(t*(6.6f+i*.85f));
                }else Lamp(0,42-j);
                if(near && raised){
                    float breadth=j==5?20.7f:j<=7?3.6f:.56f;
                    Box(breadth,.32f,.52f,.72f,0x95755c,0,0,z);
                    if(j<=7)for(int t=-1;t<=1;t+=2)Box(.14f,.16f,-64,.52f,0x736e68,0,t*breadth*.37f,z);
                    else Box(.14f,.16f,-64,.52f,0x736e68,0,0,z);
                }
            }
        }
    }
}
