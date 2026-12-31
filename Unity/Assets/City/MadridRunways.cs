using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // ENAIRE AD 2 LEMD 12–14, 23. The stored deck includes additional
        // pavement before two of the declared takeoff ends. Keep wheel coordinates.
        static bool MadridPair(string a,string b,float length,float x,float y){
            bool Fit(float l,float p,float q)=>Mathf.Abs(length-l)<.25f &&
                Mathf.Abs(x-p)<.04f && Mathf.Abs(y-q)<.04f;
            return (a=="18R" && b=="36L" && Fit(4358.89f,985.11f,0)) ||
                   (a=="18L" && b=="36R" && Fit(3502.88f,499.87f,0)) ||
                   (a=="14R" && b=="32L" && Fit(4101.90f,0,1050.04f)) ||
                   (a=="14L" && b=="32R" && Fit(3498.58f,0,499.87f));
        }
        static bool MadridArrival(string id)=>id=="18L" || id=="18R" || id=="32L" || id=="32R";
        internal static float MadridPad(string id)=>id=="14L"?292.3f:id=="14R"?188.15f:
            id=="36L"?64:id=="36R"?132:id=="18L" || id=="32R"?240:0;
        static PapiGuide MadridGuide(string id)=>new PapiGuide{
            Count=4,Side='B',Degrees=3,Station=id=="18R"?422:id=="18L"?416:id=="32L"?381:386
        };

        internal const float MadridRamp=120;
        void MadridStrip(float length,float width,string low,string high,float a,float b,bool lit,PapiGuide from,PapiGuide to,float rise){
            int d=MadridArrival(low)?1:-1;
            string id=d>0?low:high,other=d>0?high:low;
            float shift=d>0?a:b,half=length*.5f,limit=half-shift,usable=length-shift;
            float inset=id=="18R"?814:id=="32L"?928:shift;
            float Z(float s)=>d*(s-limit);
            bool concrete=other=="36L",light=id=="18L" || id=="32R";
            int baseTone=light?(id=="18L"?0xb2aa97:0xa59f90):concrete?0x545a57:0x444948;
            int pale=0xbdb6a5;
            float before=MadridPad(id),after=MadridPad(other);
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,baseTone,0,Batch.AsphaltStyle);
            if(concrete){
                Patch(0,Z(usable-136.75f),width,273.5f,pale,.004f);
                Patch(0,Z(-(shift+40)*.5f),width,shift-40,0xa59e8e,.004f);
                if(near)for(int j=1;j<46;j++)Patch(0,Z(usable-6*j),width,.06f,0x928f81,.008f);
            }
            if(before>0)Patch(0,Z(-shift-before*.5f),width,before,pale,0);
            bool arrestor=other[0]=='1';
            // Only the painted tail outside the departure end may follow
            // rising terrain. Its join is fixed to the unchanged wheel plane.
            if(!lit || !arrestor || !(rise>0 && rise<=MadridRamp*.03f))rise=0;
            if(rise>0){
                Vector3 Corner(int t,float s,float y)=>V(d*t*30,y,d*(half+s));
                var left=Corner(-1,0,0);var right=Corner(1,0,0);
                var back=Corner(-1,MadridRamp,rise);var front=Corner(1,MadridRamp,rise);
                m.Face(left,back,front,right,0xaaa38f);
                Patch(0,d*(half+(MadridRamp+after)*.5f),width,after-MadridRamp,0xaaa38f,rise);
                // The EMAS box closes the far end. Close both rising sides
                // down to the same continuous skirt as the ungraded version.
                for(int t=-1;t<=1;t+=2){
                    var join=Corner(t,0,0);var foot=Corner(t,MadridRamp,0);var top=Corner(t,MadridRamp,rise);
                    var far=Corner(t,after,rise);var bottom=Corner(t,after,0);
                    if(t>0){m.Tri(join,top,foot,0x716c62);m.Face(foot,top,far,bottom,0x716c62);}
                    else{m.Tri(join,foot,top,0x716c62);m.Face(foot,bottom,far,top,0x716c62);}
                }
            }else Patch(0,Z(usable+after*.5f),width,after,concrete?pale:arrestor?0xaaa38f:0x88877d,0);
            if(arrestor){
                // The two visual EMAS beds end 78 m and 9 m short of the localizers.
                float end=usable+after;
                Box(69.2f,63.1f,-64,rise+.005f,0xd3cfc4,0,0,Z(end-31.55f));
                if(near)for(int j=1;j<21;j++)Patch(0,Z(end-3*j),69.2f,.055f,0xb4b1a6,rise+.009f);
            }
            for(int t=-1;t<=1;t+=2){
                float start=t>0?-half-MadridPad(low):half+MadridPad(high);
                float end=t>0?half+MadridPad(high):-half-MadridPad(low);
                float x=t*30;
                m.Face(V(x+t*2,-64,end),V(x+t*2,-64,start),V(x,0,start),V(x,0,end),0x716c62);
                m.Face(V(-x-2*t,-64,end+t*2),V(x+2*t,-64,end+t*2),V(x,0,end),V(-x,0,end),0x716c62);
                Patch(t*29.55f,Z((usable-inset)*.5f),.9f,usable+inset,White);
                Patch(t*29.55f,Z(-(inset+shift+before)*.5f),.45f,shift+before-inset,Yellow,.032f);
                for(int j=0;j<8;j++){
                    float x0=t*(.75f+j)*3.6f;
                    Patch(x0,Z(21),2,30,White);
                    Patch(x0,Z(usable-21),2,30,concrete?0x393f3f:White);
                }
                Patch(t*14.5f,Z(422.5f),6.5f,45,White);
                for(int j=1;j<=6;j++){
                    if(j==3)continue;
                    int stripes=j<=2?3:j==4?2:1;
                    for(int k=0;k<stripes;k++)Patch(t*(11.5f+k*3),Z(j*150+11.25f),1.8f,22.5f,White);
                }
            }
            // Chevrons stay outside the published takeoff distance. The 32L
            // extra starter pavement in the imagery has a plain yellow limit.
            void Chevrons(float edge,int sign,float tail){
                for(float j=3;j+24<tail;j+=30)for(int t=-1;t<=1;t+=2){
                    // The 120 m break falls between chevrons.
                    Vector3 Q(float x,float s)=>V(d*t*x,.036f+(sign>0?rise*Mathf.Min(1,(j+s)/MadridRamp):0),
                                                   Z(edge+sign*(j+s)));
                    if(t*sign>0)m.Face(Q(0,1.5f),Q(22,23.5f),Q(22,22),Q(0,0),0xf1d279);
                    else m.Face(Q(0,0),Q(22,22),Q(22,23.5f),Q(0,1.5f),0xf1d279);
                }
            }
            if(id!="32L")Chevrons(-inset,-1,before+shift-inset);
            if(arrestor)Chevrons(usable,1,after);
            Patch(0,Z(-inset),width,.6f,Yellow,.041f);
            for(float s=24;s+27<inset;s+=50){
                Patch(0,Z(-s-9),.84f,18,White);
                for(int t=-1;t<=1;t+=2){
                    Vector3 A(float x,float y)=>V(d*t*x,.036f,Z(-s+y));
                    if(t>0)m.Face(A(1.6f,0),A(0,9),A(.65f,9),A(2.25f,0),White);
                    else m.Face(A(2.25f,0),A(.65f,9),A(0,9),A(1.6f,0),White);
                }
            }
            Patch(0,Z(1),width,2,White);
            SchipholDigits(id,d,limit,48,.5f,15);
            int first=m.V.Count;
            SchipholDigits(other,-d,half,48,.5f,15);
            if(concrete)for(int j=first;j<m.V.Count;j++)m.SetTint(j,0x393f3f);
            int n=Mathf.RoundToInt((usable-204)/50);
            for(int j=0;j<=n;j++){
                float s=102+(usable-204)*j/n;
                Patch(0,Z(s),.95f,30,White);
            }
            MadridWear(d,limit,baseTone,light,id=="32L");
            if(!lit)return;
            var guide=d>0?from:to;
            if(near && guide.Station>0 && guide.Station<limit)
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float x=guide.Lateral(width,guide.Count-1)+1.4f;
                    Box(x-width*.5f,3.4f,-64,-.07f,0x797769,0,-d*bank*(width*.5f+x)*.5f,Z(guide.Station));
                }
            MadridLights(d,limit,usable,inset,shift+before);
        }


        void MadridWear(int d,float limit,int baseTone,bool pale,bool left){
            // Broad faded touchdown stains remain at distance. Shorter dark
            // streaks break them up on the inner tracks at close range.
            int rubber=pale?0x4e514e:left?0x252828:0x292e30;
            for(int t=-1;t<=1;t+=2)for(int j=0;j<(near?8:1);j++){
                float x=j==0?0:j*1.02f,w=j==0?8:.05f+.07f*(j%3);
                float a=(left?115:75)+(13*j+9*t+9)%64,b=(left?386:426)+11*j;
                float end=1170-(47*j+33*t+33)%178;
                int dark=j==0?rubber:j%3==1?rubber+0x101010:rubber-0x0c0c0c;
                Vector3 P(float u,float s)=>V(d*t*(x+u*w),j==0?.012f:.016f,d*(s-limit));
                void Fade(float p,float q,float leftWidth,float rightWidth,int start,int finish){
                    int i=m.V.Count;
                    float l=j==0?0:-1;
                    if(t>0)m.Face(P(l*leftWidth,p),P(l*rightWidth,q),P(rightWidth,q),P(leftWidth,p),start,Batch.AsphaltStyle);
                    else m.Face(P(leftWidth,p),P(rightWidth,q),P(l*rightWidth,q),P(l*leftWidth,p),start,Batch.AsphaltStyle);
                    m.SetTint(i+1,finish);m.SetTint(i+2,finish);
                }
                Fade(a,b,.62f,1,baseTone,dark);
                Fade(b,b+142,1,.93f,dark,dark);
                Fade(b+142,end,.93f,.48f,dark,baseTone);
            }
        }

        // One axis per pair, increasing from the displaced landing threshold.
        // Departure-only ends have no green row, PAPI, TDZ or approach lights.
        void MadridLights(int d,float limit,float usable,float inset,float paved){
            const int red=0xff3120,green=0x64ff93,amber=0xffc555;
            float Z(float s)=>d*(s-limit);
            float full=usable+inset;
            int n=Mathf.FloorToInt(full/15);
            for(int j=0;j<n;j++){
                float s=(usable-inset+(2*j+1-n)*15)*.5f;
                float left=s+inset,right=usable-s,remain=Mathf.Min(left,right);
                bool stop=remain<300 || (remain<900 && (Mathf.Min(j,n-1-j)&1)==0);
                RunwayLamp(0,Z(s),stop?red:White,right<left?d:-d,s<0?1:stop?2:3);
            }
            n=Mathf.FloorToInt(full/60);
            for(int j=0;j<n;j++){
                float s=(usable-inset+(2*j+1-n)*60)*.5f;
                bool back=s+inset<600,front=usable-s<600;
                for(int t=-1;t<=1;t+=2)
                    RunwayLamp(t*31.1f,Z(s),s<0?red:back || front?amber:White,s<0 || front?d:-d,
                        s<0?(back?4:2):back || front?2:3);
            }
            void Lamp(float x,float s,int colour)=>RunwayLamp(d*x,Z(s),colour,d,1,s< -paved-.5f?.82f:.145f);
            void Bar(float x,float s,int colour){
                if(near)for(int i=-1;i<=1;i++)Lamp(x+1.4f*i,s,colour);
                else Lamp(x,s,colour);
            }
            for(int j=0;j<20;j++)Lamp((j-9.5f)*3,1.5f,green);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<5;j++)Lamp(t*(32+1.5f*j),1.5f,green);
                for(int j=0;j<4;j++){
                    float x=t*(j+.5f)*7.5f;
                    RunwayLamp(x,Z(.4f-inset),red,-d,1,.12f);
                    RunwayLamp(x,Z(usable-.4f),red,d,1,.12f);
                }
                for(int j=1;j<=15;j++)Bar(t*11.5f,60*j,White);
            }
            // The outer stations of 18R and 32L are still on the wheel deck.
            // All crossbars and lateral rows are inset on all four strips.
            for(int j=1;j<=30;j++){
                float s=-30*j;
                if(near && -s>paved+.5f){
                    Box(3.6f,.38f,.52f,.72f,0x95755c,0,0,Z(s));
                    for(int t=-1;t<=1;t+=2)Box(.18f,.18f,-64,.52f,0x736e68,0,t*1.3f,Z(s));
                }
                Bar(0,s,White);
                if(j<10)for(int t=-1;t<=1;t+=2)Bar(t*11.5f,s,red);
                if(j==5 || j==10)for(int t=-1;t<=1;t+=2)
                    for(int k=0;k<(j==5?5:9);k++)Lamp(t*(3+1.5f*k),s,White);
            }
        }
    }
}
