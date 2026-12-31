using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // LVNL EHAM AD 2.9, 2.12-14 and the 2026 Dutch orthophotos.
        // Gate on the shipped baselines. In particular the retained 06/24
        // line is longer than the current declared distance.
        static bool SchipholPair(string a,string b,float length,float width,float start,float stop){
            if(a=="18R" && b=="36L")return Mathf.Abs(width-60.4f)<.1f && Mathf.Abs(length-3797.51f)<1 &&
                                              Mathf.Abs(start-270.05f)<.1f && stop==0;
            if(Mathf.Abs(width-45.1f)>=.1f)return false;
            if(a=="18C" && b=="36C")return Mathf.Abs(length-3296.09f)<1 && start==0 && Mathf.Abs(stop-449.88f)<.1f;
            if(a=="06" && b=="24")return Mathf.Abs(length-3492.79f)<1 &&
                Mathf.Abs(start-255.83f)<.1f && Mathf.Abs(stop-49.16f)<.1f;
            if(stop!=0)return false;
            return (a=="09" && b=="27" && Mathf.Abs(length-3441.13f)<1 && Mathf.Abs(start-89.61f)<.1f) ||
                   (a=="18L" && b=="36R" && Mathf.Abs(length-3396.35f)<1 && Mathf.Abs(start-575.16f)<.1f) ||
                   (a=="04" && b=="22" && Mathf.Abs(length-2012.84f)<1 && start==0);
        }

        static float SchipholSpan(string id)=>id=="04" || id=="22"?450:id=="27"?750:
            id=="18L" || id=="36L" || id=="09" || id=="24"?0:900;
        // The existing wheel deck extends beyond both AIP runway ends.
        // The 06 displacement starts at the published south-west end.
        // At 24 the threshold and runway end coincide.
        static float SchipholBacking(string id)=>id=="06"?11.63f:id=="24"?49.16f:0;
        static float SchipholPad(string id)=>id=="24"?49.16f:id=="36C" || id=="09" || id=="27"?40:
            id=="18L" || id=="36L" || id=="36R"?32:id=="06"?24:id=="04" || id=="22"?9:0;
        static PapiGuide SchipholGuide(string id)=>new PapiGuide{
            Count=4,Side=id=="24"?'B':'L',Degrees=id=="22"?3.1f:3,
            Station=id=="04"?293.38f:id=="22"?271.47f:id=="09"?379.61f:
                    id=="27"?398.08f:id=="18C"?404.24f:416.56f
        };

        void SchipholStrip(float length,float width,string low,string high,float a,float b,bool lit,
                           PapiGuide from,PapiGuide to){
            float half=length*.5f,edge=width*.5f;
            bool east=low=="04" || high=="04",cross=low=="18L" || high=="18L";
            bool west=width>50,kaag=low=="06" || high=="06",baan=low=="09" || high=="09";
            int tone=east?0x525560:baan?0x434955:kaag?0x3e4250:cross?0x555963:west?0x575961:0x505461;
            float outer=edge+(east || west?7.5f:15);
            Box(width+7,length,-2,-.045f,0x696864);
            float fromPad=SchipholBacking(low),toPad=SchipholBacking(high);
            float origin=(fromPad-toPad)*.5f,active=length-fromPad-toPad;
            Patch(0,origin,width,active,tone,cross?-.007f:0);
            // At the 09/27 crossing the continuous east-west pavement takes
            // priority. Only the displaced starter of 18L passes through it.
            int dir=low=="18L"?1:-1;
            float z0=-half+fromPad-SchipholPad(low),z1=half-toPad+SchipholPad(high);
            for(int t=-1;t<=1;t+=2){
                float x=t*(edge-.45f);
                void Border(float start,float stop){
                    float z=dir*((start+stop)*.5f-half);
                    Patch(x,z,.9f,stop-start,White);
                    Patch(t*(outer+edge)*.5f,z,outer-edge,stop-start,east?0x6e7071:0x73747b,-.025f);
                }
                if(cross){
                    float hit=390.9f+.11085f*dir*x;
                    Border(0,hit-23.2f);Border(hit+23.2f,length);
                }else if(dir>0)Border(fromPad,length-toPad);else Border(toPad,length-fromPad);
                // Keep both skirts out of the 09/27 and 18L/36R intersection.
                void Side(float start,float stop){
                    float p=t>0?stop:start,q=t>0?start:stop;
                    m.Face(V(t*(outer+2),-32,p),V(t*(outer+2),-32,q),
                           V(t*outer,-.025f,q),V(t*outer,-.025f,p),0x6d7068);
                }
                if(cross || baan){
                    float mid=cross?dir*(390.9f-half):(low=="09"?1:-1)*(2268-half);
                    Side(z0,mid-48);Side(mid+48,z1);
                }else Side(z0,z1);
                float end=t>0?z1:z0;
                m.Face(V(-t*(outer+2),-32,end+t*2),V(t*(outer+2),-32,end+t*2),
                       V(t*outer,-.025f,end),V(-t*outer,-.025f,end),0x6d7068);
            }
            float first=a+(low.Length==2?101:131),last=length-b-(high.Length==2?101:131);
            int count=Mathf.RoundToInt((last-first)/60);
            for(int j=0;j<=count;j++)Patch(0,first+j*(last-first)/count-half,.9f,30,White);
            SchipholEnd(low,1,half-fromPad,width,a-fromPad,outer,tone,lit,from);
            SchipholEnd(high,-1,half-toPad,width,b-toPad,outer,tone,lit,to);
            if(lit)SchipholAxis(active,width,low,high,a-fromPad,b-toPad,east,baan,kaag || west,origin);
        }

        void SchipholEnd(string id,int dir,float half,float width,float shift,float outer,int tone,bool lit,PapiGuide guide){
            float limit=half-shift,edge=width*.5f,pad=SchipholPad(id);
            float Z(float s)=>dir*(s-limit);
            bool depart=id=="18L" || id=="36L",shortLane=id=="04" || id=="22";
            if(pad>0){
                float z=Z(-shift-pad*.5f);
                Patch(0,z,id=="36L"?outer*2:width,pad,0x585962,-.012f);
                if(id!="36L")for(int t=-1;t<=1;t+=2)
                    Patch(t*(edge+outer)*.5f,z,outer-edge,pad,0x6d7068,-.025f);
            }
            // Pale repairs end at distinct stations on the Buitenveldertbaan
            // and Kaagbaan. They overlay the retained flexible surface record.
            float light=id=="09"?210:id=="27"?300:id=="24"?165:0;
            if(light>0){
                Patch(0,Z((light-shift)*.5f),width,light+shift,0xadaea8,.003f);
                if(near)for(int k=0;k<5;k++)for(int j=0;j<6;j++){
                    float begin=5+(j*47+k*23)%(int)(light+shift-18)-shift;
                    Patch((k-2)*8.8f,Z(begin+6),8.72f,11.9f,
                          (j+k)%2==0?0xc1c0b7:0xa1a29c,.006f);
                }
            }
            if(shift>0){
                Patch(0,Z(1),width,2,White);
                int n=id=="09"?2:Mathf.FloorToInt((shift-41)/50)+1;
                for(int j=0;j<n;j++){
                    float head=-(id=="18L"?27:20)-50*j;
                    // Maintain the 09/27 lane through the crossing and the
                    // accompanying gap in 18L arrows visible on the orthophoto.
                    if(id=="18L" && Mathf.Abs(shift+head-14-390.9f)<41)continue;
                    Vector3 P(float u,float s)=>V(dir*u,.043f,Z(s));
                    m.Face(P(-2,head-9),P(0,head),P(0,head-3.5f),P(-1.2f,head-9),White);
                    m.Face(P(1.2f,head-9),P(0,head-3.5f),P(0,head),P(2,head-9),White);
                    float body=Mathf.Min(20,shift+head-6);
                    if(body>0)Patch(0,Z(head-5-body*.5f),.45f,body,White,.043f);
                }
            }
            float h=width>50?45:30;
            for(int t=-1;t<=1;t+=2)for(int j=0;j<(width>50?8:6);j++)
                Patch(t*(2.7f+j*3.6f),Z(6+h*.5f),1.8f,h,White);
            SchipholDigits(id,dir,limit,h+12);
            if(!depart){
                float aim=id=="04"?305:id=="22"?288:id=="09"?398:id=="27"?423:
                          id=="06"?420:id=="24"?433:id=="18R"?419:id=="36R"?421:427;
                for(int t=-1;t<=1;t+=2){
                    Patch(t*14,Z(aim+30),10,60,White);
                    for(int j=1;j<=(shortLane?4:6);j++){
                        float s=150*j;
                        if(s+23>=aim && s<=aim+60)continue;
                        Patch(t*10.5f,Z(s+11.25f),3,22.5f,White);
                    }
                }
                SchipholWear(dir,limit,tone,light,shortLane || id=="09" || id=="24");
            }
            if(!lit)return;
            if(near && guide.Station>0 && guide.Station<limit)for(int t=-1;t<=1;t+=2)if(guide.Bank(t)){
                float reach=guide.Lateral(width,guide.Count-1)+1.4f;
                Box(reach-outer,3.3f,-32,-.07f,0x79796d,0,-dir*t*(outer+reach)*.5f,Z(guide.Station));
            }
            SchipholLights(id,dir,limit,width,shift,pad);
        }

        void SchipholDigits(string id,int dir,float limit,float start,float scale=1,float gap=24){
            void Mark(char c,float x,float z){
                Vector3 P(float u,float s)=>V(dir*(x+u)*scale,.036f,dir*(s*scale+z-limit));
                void B(float l,float d,float w,float h,float lean=0)=>
                    m.Face(P(l,d),P(l+lean,d+h),P(l+lean+w,d+h),P(l+w,d),White);
                if(c=='1'){B(3,0,1.6f,18);B(1.4f,13,1.6f,3);return;}
                if(c=='L'){B(0,0,6,3);B(0,3,1.6f,15);return;}
                if(c=='4'){B(0,6,6,3);B(4.4f,0,1.6f,6);B(4.4f,9,1.6f,9);B(0,9,1.6f,9,2.8f);return;}
                B(0,15,6,3);
                if(c=='7'){B(.3f,0,1.6f,15,4.1f);return;}
                if(c=='R'){
                    B(0,0,1.6f,15);B(1.6f,7.5f,4.4f,3);
                    B(4.4f,10.5f,1.6f,4.5f);B(4.4f,0,1.6f,7.5f,-2.5f);return;
                }
                B(0,0,6,3);
                if(c=='2'){
                    B(0,3,1.6f,2);B(0,5,1.6f,7,4.4f);B(4.4f,12,1.6f,3);B(0,13,1.6f,2);return;
                }
                if(c=='C'){B(0,3,1.6f,12);B(4.4f,3,1.6f,2);B(4.4f,13,1.6f,2);return;}
                if(c=='0'){B(0,3,1.6f,12);B(4.4f,3,1.6f,12);return;}
                B(c=='3'?1.7f:0,7.5f,c=='3'?4.3f:6,3);
                B(c=='3'?4.4f:0,10.5f,1.6f,4.5f);B(4.4f,3,1.6f,4.5f);
                if(c=='6' || c=='8')B(0,3,1.6f,4.5f);
                if(c=='8' || c=='9')B(4.4f,10.5f,1.6f,4.5f);
            }
            if(id.Length==3){Mark(id[2],-3,start);start+=gap;}
            Mark(id[0],-8.5f,start);Mark(id[1],2.5f,start);
        }

        void SchipholWear(int dir,float limit,int surface,float pale,bool light){
            int n=near?7:1;
            for(int t=-1;t<=1;t+=2)for(int j=0;j<n;j++){
                float x=t*(j==0?5:1.1f+1.12f*j),w=j==0?4.15f:.13f+.08f*(j%3);
                float start=Mathf.Max(pale+1,122+(j*37+t*13+14)%112);
                float peak=363+(j*13+t*23)%89,end=(light?717:956)+j*16+t*21;
                int ink=surface-(light?0x070708:0x19191a)+(j%2)*0x050505;
                Vector3 Q(float a,float z)=>V(dir*(x+a*w),j==0?.011f:.016f,dir*(z-limit));
                int i=m.V.Count;
                m.Face(Q(-.12f,start),Q(-1,peak),Q(1,peak),Q(.12f,start),ink);
                m.Face(Q(-1,peak),Q(-.43f,end),Q(.43f,end),Q(1,peak),ink);
                m.SetTint(i,surface);m.SetTint(i+3,surface);
                m.SetTint(i+5,surface);m.SetTint(i+6,surface);
            }
        }

        void SchipholAxis(float length,float width,string low,string high,float a,float b,bool east,bool baan,bool wideSpacing,float origin){
            float half=length*.5f;
            bool cross=low=="18L" || high=="18L";
            int forward=low=="18L" || low=="09"?1:-1;
            const int red=0xff3120,amber=0xffc555;
            // No centreline lights on Oostbaan. The opposite views of 09/27
            // have distinct 15 and 30 m intervals. Intermediate fittings are
            // unidirectional. 36R ends at the displaced 18L threshold.
            if(!east){
                int n=Mathf.FloorToInt(length/15);
                for(int j=0;j<n;j++){
                    float z=(j-(n-1)*.5f)*15;
                    float d=half+(cross || baan?forward:1)*z;
                    if(cross && Mathf.Abs(d-390.9f)<42)continue;
                    int k=forward>0?j:n-1-j;
                    bool extra=baan && (k&1)!=0;
                    bool starter=cross && d<(forward>0?a:b);
                    float lo=half+z-(low=="18L"?a:0),hi=half-z-(high=="18L"?b:0);
                    int dir=extra || starter?forward:lo<hi?-1:1;
                    float remaining=dir>0?hi:lo;
                    int index=dir>0?n-1-j:j;
                    if(cross && dir!=forward)index=Mathf.FloorToInt(remaining/15);
                    if(baan && dir!=forward)index/=2;
                    bool stop=remaining<300 || (remaining<900 && (index&1)==0);
                    RunwayLamp(0,z+origin,stop?red:White,dir,extra || starter?1:stop?2:3);
                }
            }
            float step=east?50:wideSpacing?60:30;
            int count=Mathf.FloorToInt(length/step);
            for(int j=0;j<count;j++){
                float z=(j-(count-1)*.5f)*step;
                float dl=z+half,dh=half-z;
                if(cross && Mathf.Abs((forward>0?dl:dh)-390.9f)<42)continue;
                bool starter=dl<a || dh<b;
                int dir=starter?(dl<a?1:-1):(dl-(low=="18L"?a:0)<dh-(high=="18L"?b:0)?-1:1);
                bool caution=(dir>0?dh-(high=="18L"?b:0):dl-(low=="18L"?a:0))<600;
                for(int t=-1;t<=1;t+=2)
                    RunwayLamp(t*(width*.5f+1.1f),z+origin,starter?red:caution?amber:White,dir,
                               starter?(cross?1:4):caution?2:3);
            }
        }

        void SchipholLights(string id,int dir,float limit,float width,float shift,float pad){
            const int red=0xff3120,green=0x64ff93;
            float Z(float s)=>dir*(s-limit);
            int count=width>50?20:15;
            for(int j=0;j<count;j++)RunwayLamp((j-(count-1)*.5f)*3,Z(1.6f),green,dir,1,.145f);
            for(int t=-1;t<=1;t+=2)for(int j=0;j<4;j++)
                RunwayLamp(t*(width*.5f-1)*(j+.5f)/4,Z(.4f-(id=="18L"?0:shift)),red,-dir,1,.12f);
            float reach=SchipholSpan(id);
            if(reach==0)return;
            bool simple=reach==450;
            void Lamp(float x,float s,int colour)=>
                RunwayLamp(dir*x,Z(s),colour,dir,1,s< -shift-pad-.5f?.82f:.145f);
            void Bar(float x,float s,int colour){
                if(near)for(int i=-1;i<=1;i++)Lamp(x+1.4f*i,s,colour);
                else Lamp(x,s,colour);
            }
            if(!simple)for(int t=-1;t<=1;t+=2)for(int j=1;j<=15;j++)Bar(t*11.5f,60*j,White);
            void Rack(float x,float s,float w){
                float z=Z(s);
                Box(w,.38f,.52f,.72f,0x95755c,0,dir*x,z);
                for(int t=-1;t<=1;t+=2)
                    Box(.18f,.18f,-32,.52f,0x736e68,0,dir*x+t*w*.36f,z);
            }
            // Compact SALS on 04 and 22. The precision arrays have two
            // crossbars and red inner side rows. No invented sequencers.
            for(int j=1;j<=reach/30;j++){
                float s=-30*j;
                bool sides=!simple && j<10;
                bool crossbar=j==10 || (!simple && j==5);
                if(near && s< -shift-pad-.5f){
                    Rack(0,s,crossbar?(j==5?18.6f:30.6f):3.6f);
                    if(sides)for(int t=-1;t<=1;t+=2)Rack(t*11.5f,s,3.6f);
                }
                if(simple)Lamp(0,s,White);else Bar(0,s,White);
                if(sides)for(int t=-1;t<=1;t+=2)Bar(t*11.5f,s,red);
                if(crossbar)for(int t=-1;t<=1;t+=2)for(int k=0;k<(j==5?5:9);k++)
                    Lamp(t*(3+1.5f*k),s,White);
            }
        }
    }
}
