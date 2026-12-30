using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // FAA Northeast Chart Supplement, 24 Dec 2026, p.225. The game lists
        // all four strips as PAV. Retain its actual endpoints and displacements.
        static bool KennedyPair(string a,string b,float length,float start,float stop){
            bool Fit(float span,float a0,float b0)=>Mathf.Abs(length-span)<5 &&
                Mathf.Abs(start-a0)<.1f && Mathf.Abs(stop-b0)<.1f;
            return (a=="04L" && b=="22R" && Fit(3685,141.12f,1043.64f)) ||
                   (a=="04R" && b=="22L" && Fit(2557,0,0)) ||
                   (a=="13L" && b=="31R" && Fit(3042,275.84f,313.94f)) ||
                   (a=="13R" && b=="31L" && Fit(4436,622.71f,994.56f));
        }

        // Chart Supplement Northeast p.225, December 2026. 13R has two
        // differently aimed banks and only one surveyed station in the data.
        static int KennedySector(string id)=>id=="13L"?1:id=="22L"?2:id=="22R"?3:0;

        static PapiGuide KennedyGuide(string id){
            // Duplicate only the eight pinned stations for catalogue-free loads.
            float s=id=="04L"?438:id=="04R"?397.76f:id=="13L"?424.89f:id=="13R"?455.07f:
                    id=="22L"?384.66f:id=="22R"?450.49f:id=="31L"?427.94f:313.64f;
            return new PapiGuide{Count=4,Side=id=="31R"?'R':'L',Degrees=3,Station=s};
        }

        static bool KennedyAlsf(string id)=>id=="13L" || id=="04R" || id=="22L";
        internal static float KennedyPadLength(string id)=>id=="04R"?131:id=="22L"?158:
            id=="04L"?65:id=="31R"?73:id=="31L"?153:122;

        void KennedyStrip(float length,float width,string low,string high,float a,float b,bool lit){
            float half=length*.5f;
            bool asphalt=low=="04R" || high=="04R";
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,asphalt?0x686971:0xa4a4a3,0,asphalt?55:56);
            if(near && !asphalt){
                for(int i=-3;i<=3;i++)Patch(i*7.5f,0,.065f,length,0x80817f,.006f);
                for(float z=-half+8;z<half-.2f;z+=12)Patch(0,z,width,.075f,0x858684,.007f);
            }
            // Geometric centres from the two nearly perpendicular intersections.
            // In NAIP the active stripe continues across the other strip's arrows.
            bool along04=low=="04L" || high=="04L";
            bool along13=low=="13R" || high=="13R";
            int order=low[0]=='0' || low[0]=='1'?1:-1;
            float cross=along04?half-474:along13?half-681:0;
            for(int t=-1;t<=1;t+=2){
                void Segment(float left,float finish){
                    float z=order*(left+finish)*.5f;
                    Patch(t*37.5f,z,14,finish-left,asphalt?0x56585b:0x77797e,0);
                    Patch(t*30,z,.915f,finish-left,White);
                }
                float start=-half;
                if(along04){
                    float priority=-half+1169;
                    Segment(start,priority-31);
                    Patch(t*30,order*priority,.915f,62,White);
                    start=priority+31;
                }else if(low=="13L" || high=="13L"){
                    float priority=half-678;
                    Segment(start,priority-31);
                    Patch(t*30,order*priority,.915f,62,White);
                    start=priority+31;
                }
                if(along04 || along13){
                    Segment(start,cross-31);
                    start=cross+31;
                }
                Segment(start,half);
            }
            KennedyEnd(low,1,half,a,lit);
            KennedyEnd(high,-1,half,b,lit);
            BayCentreline(-half+a,half-b,low,high);
            if(lit)KennedyAxis(length,a,b);
        }

        void KennedyEnd(string id,int dir,float half,float offset,bool lit){
            const float ft=BayFoot;
            float end=half-offset;
            Vector3 P(float x,float z)=>V(dir*x*ft,.036f,dir*(z*ft-end));
            void Bar(float x,float z,float w,float d,float shift=0){
                m.Face(P(x,z),P(x+shift,z+d),P(x+shift+w,z+d),P(x+w,z),White);
            }
            if(offset>0){
                void Arrow(float x,float z){
                    m.Face(P(x-9,z-45),P(x,z),P(x,z-18),P(x-6,z-45),White);
                    m.Face(P(x+6,z-45),P(x,z-18),P(x,z),P(x+9,z-45),White);
                }
                for(int j=-3;j<=3;j+=2)Arrow(j*25,-5);
                float crossing=id=="31L"?681:id=="22R"?474:-1000;
                for(float z=-100;z-120>=-offset/ft;z-=200){
                    if(Mathf.Abs(offset+(z-60)*ft-crossing)<51)continue;
                    Arrow(0,z);Bar(-.75f,z-120,1.5f,75);
                }
            }
            Bar(-97,0,194,10);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<8;j++)Bar(t*(8.625f+11.5f*j)-2.875f,20,5.75f,150);
                Bar(t*51-15,1020,30,150);
                if(near)for(int k=1;k<=6;k++){
                    if(k==2)continue;
                    for(int j=0;j<3-(k-1)/2;j++)Bar(t*(39+j*11)-3,500*k+20,6,75);
                }
            }
            // FAA figure A-6. Use the single centred 4 on both runway labels
            // numbered 04 in the catalogue. The stacked suffix is closer to the pilot.
            Bar(-10,210,5,60);
            if(id[2]=='L')Bar(-5,210,15,10);
            else{
                Bar(-5,260,15,10);Bar(-5,235,15,10);Bar(5,245,5,15);Bar(5,210,5,25,-5);
            }
            void Digit(char c,float x){
                if(c=='1'){
                    Bar(x+2,290,5,60);Bar(x,340,2,8);
                    m.Tri(P(x,348),P(x+2,350),P(x+2,348),White);
                }else if(c=='2'){
                    Bar(x,290,20,10);Bar(x,300,5,7);Bar(x,307,5,23,15);
                    Bar(x+15,330,5,10);Bar(x,340,20,10);Bar(x,334,5,6);
                }else if(c=='3'){
                    Bar(x,290,20,10);Bar(x,300,5,6);Bar(x+15,300,5,14);
                    Bar(x+6,314,14,10);Bar(x+6,324,5,16,9);Bar(x,340,20,10);
                }else{
                    Bar(x+12.5f,290,5,60);Bar(x,304,12.5f,10);
                    Bar(x+17.5f,304,2.5f,10);Bar(x,314,5,36,7.5f);
                }
            }
            if(id[0]=='0')Digit('4',-10);
            else{
                float start=id[0]=='2'?-27.5f:-21;
                Digit(id[0],start);Digit(id[1],start+(id[0]=='1'?22:35));
            }
            KennedyPad(id,dir,half);
            KennedyWear(id,dir,end);
            if(lit)KennedyLights(id,dir,half,offset);
        }

        void KennedyPad(string id,int dir,float half){
            float length=KennedyPadLength(id);
            bool bed=id=="04R" || id=="22L";
            float w=bed?113*BayFoot:44.5f;
            Patch(0,-dir*(half+length/2),2*w,length,id=="31L"?0x979796:0x73747a,0);
            if(bed){
                // The bed on approach to 04R is the departure end of 22L.
                float d=(id=="04R"?405:393)*BayFoot;
                Patch(0,-dir*(half+length-d/2),2*w,d,0xbbbdbf,.009f);
                if(near)for(int i=-5;i<=5;i++)
                    Patch(i*6,-dir*(half+length-d/2),.055f,d,0x9ea1a3,.014f);
            }
            Vector3 P(float x,float z)=>V(dir*x,.036f,-dir*(half+z));
            float pitch=(id=="04L"?50:100)*BayFoot;
            int ink=bed?0xdbc47c:Yellow;
            for(float z=-pitch*.5f;z<length-4;z+=pitch){
                float a=Mathf.Max(0,-z),b=Mathf.Min(w-1.2f,length-z-1.4f);
                m.Face(P(a,z+a),P(b,z+b),P(b,z+b+1.25f),P(a,z+a+1.25f),ink);
                m.Face(P(-b,z+b),P(-a,z+a),P(-a,z+a+1.25f),P(-b,z+b+1.25f),ink);
            }
        }

        void KennedyWear(string id,int dir,float end){
            bool black=id=="04R" || id=="22L";
            bool pale=id=="13R",busy=black || id=="13L" || id=="31R";
            float first=black?36:busy?120:pale?320:203;
            float span=black?1050:busy?980:pale?655:838;
            int baseInk=black?0x686971:0xa4a4a3;
            int film=black?0x4a4b51:busy?0x696970:pale?0x9a9a98:0x818182;
            void Trace(float x,float w,float z,float d,int ink,int fade,float y,float drift){
                Vector3 P(float u,float v)=>V(dir*(x+u),y,dir*(z+v-end));
                int i=m.V.Count;
                var left=P(-w*.5f,d*.25f);var right=P(w*.5f,d*.25f);
                var a=P(-w*.44f+drift,d*.72f);var b=P(w*.44f+drift,d*.72f);
                m.Face(P(-w*.32f,0),left,right,P(w*.32f,0),ink);
                m.Face(left,a,b,right,ink);
                m.Face(a,P(drift-.25f*w,d),P(drift+.25f*w,d),b,ink);
                m.SetTint(i,fade);m.SetTint(i+3,fade);m.SetTint(i+9,fade);m.SetTint(i+10,fade);
            }
            Trace(0,busy?21:16,first,span,film,baseInk,.012f,.17f);
            if(!near)return;
            for(int t=-1;t<=1;t+=2){
                int core=black?0x36373b:busy?0x49494c:pale?0x898986:0x696968;
                Trace(t*4.8f,6,first+41+13*t,span-96,core,baseInk,.018f,t*.38f);
                for(int j=0;j<(pale?2:6);j++)
                    Trace(t*(1.75f+j*1.29f),.24f+.14f*(j%3),first+85+(43*j+72+t*45)%102,
                          span*(.35f+.047f*j),j%2==0?core:film,film,.022f,t*(j%2==0?.31f:-.28f));
            }
        }

        void KennedyAxis(float length,float a,float b){
            const float ft=BayFoot;
            const int red=0xff3120,amber=0xffc555;
            float half=length/2,span=length+10*ft;
            int gaps=Mathf.CeilToInt(span/(200*ft));
            // Keep uniform edge spacing and separate red edges from the green
            // displaced bars. Each runway has its own threshold stations.
            for(int j=0;j<6;j++){
                float pitch=span/gaps;
                bool Close(float d)=>d>0 && Mathf.Abs(d-pitch*Mathf.Round(d/pitch))<7;
                if(!Close(a) && !Close(b))break;
                gaps++;
            }
            for(int i=1;i<gaps;i++){
                float s=i*span/gaps-5*ft,d=length-s;
                bool displaced=s<a || d<b,amberZone=Mathf.Min(s,d)<2000*ft;
                int dir=s<d?-1:1;
                // Long displacements extend beyond the opposite yellow zone.
                // The same lens then shows red from one side and white from the other.
                int mode=displaced?(amberZone?4:2):amberZone?2:3;
                for(int t=-1;t<=1;t+=2)
                    RunwayLamp(31.7f*t,s-half,displaced?red:amberZone?amber:White,displaced?-dir:dir,mode);
            }
            int count=Mathf.FloorToInt(length/(50*ft));
            for(int i=0;i<count;i++){
                float z=(i-(count-1)*.5f)*50*ft,d=half-Mathf.Abs(z);
                bool blank=d<(z<0?a:b);
                bool stop=d<1000*ft || (d<3000*ft && (Mathf.Min(i,count-1-i)&1)!=0);
                RunwayLamp(0,z,stop?red:White,z>0?1:-1,blank?1:stop?2:3);
            }
        }

        void KennedyLights(string id,int dir,float half,float offset){
            const float ft=BayFoot;
            const int green=0x64ff93,red=0xff3120;
            float end=half-offset;
            bool alsf=KennedyAlsf(id),malsr=id=="31R";
            if(alsf || malsr){
                int n=alsf?29:11;
                for(int j=-n;j<=n;j++){
                    float x=j*(alsf?5:10);
                    bool dual=offset==0 && Mathf.Abs(x)>=70 && Mathf.Abs(x)<=100 && x%10==0;
                    RunwayLamp(x*ft,-dir*(end+5*ft),green,dir,dual?5:1);
                }
                // Keep the 31R MALSR flush through the crossing with 04R/22L.
                // The 22L station spacing is nonstandard. Use nominal stations
                // pending surveyed spacing, with no supports on either arrestor bed.
                float clear=id=="31R"?635:offset+KennedyPadLength(id)+3;
                FaaApproach(-dir,end,alsf,clear/ft);
                if(near)LosAngelesFrames(dir,end,clear,alsf);
                if(id=="04R")KennedyTrestle(dir,end);
            }
            if(offset>0)for(int t=-1;t<=1;t+=2)for(int j=0;j<4;j++){
                RunwayLamp(t*(31.7f-j*10*ft),-dir*(half+5*ft),red,-dir,1);
                if(!alsf && !malsr)RunwayLamp(t*(31.7f+j*10*ft),-dir*(end+5*ft),green,dir,1);
            }
            // 04L has touchdown lighting without an ALS. 31R combines it with MALSR.
            if(id=="04L" || id=="31R")for(int row=1;row<=30;row++)
                for(int t=-1;t<=1;t+=2)for(int j=0;j<3;j++)
                    RunwayLamp(t*(36+j*5)*ft,dir*(row*100*ft-end),White,dir,1,.145f);
        }

        void KennedyTrestle(int dir,float end){
            // Thin access walk across the Jamaica Bay foreshore. Long piles
            // start seaward of the shore road. The first bars remain flush.
            const int steel=0x685654;
            float Z(float d)=>-dir*(end+d);
            float first=214,last=2400*BayFoot+2;
            Box(1.18f,last-first,-.26f,.12f,0x90786d,0,0,Z((first+last)*.5f));
            if(!near)return;
            for(int j=8;j<=24;j++){
                float d=j*100*BayFoot;
                float span=j==10?31:j==8 || j==9?28:4.8f;
                Box(span,.93f,.12f,.33f,steel,0,0,Z(d));
                for(int t=-1;t<=1;t+=2)
                    Box(.32f,.34f,-8,.12f,steel,0,t*(span*.5f-.65f),Z(d));
            }
        }
    }
}
