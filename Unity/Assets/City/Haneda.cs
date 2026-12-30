using UnityEngine;

namespace ReCivil
{
    public sealed partial class AirfieldArt
    {
        // AIP Japan RJTT AD 2.12-14. Canonical order is independent of the
        // terminal's side. The dataset uses 61 m for a nominal 60 m runway.
        static bool HanedaPair(string a,string b,float length,float start,float stop){
            if(a=="16L" && b=="34R")return Mathf.Abs(length-3360)<8 &&
                Mathf.Abs(start-390)<1 && Mathf.Abs(stop-360)<1;
            if(a=="16R" && b=="34L")return Mathf.Abs(length-3000)<8 &&
                Mathf.Abs(start-480)<1 && stop==0;
            return ((a=="04" && b=="22") || (a=="05" && b=="23")) &&
                Mathf.Abs(length-2500)<8 && start==0 && stop==0;
        }

        void HanedaStrip(float length,float width,string low,string high,bool lit,
                         float a,float b){
            bool normal=HanedaPair(low,high,length,a,b);
            int dir=normal?1:-1;
            string first=normal?low:high,last=normal?high:low;
            float start=normal?a:b,finish=normal?b:a,half=length*.5f;
            bool main=first=="16R",cross=first=="04";
            // The physical deck, width, profile and spawn endpoints stay unchanged.
            Box(width+7,length,-2,-.045f,0x696864);
            // Only the central 40 m is grooved (RJTT AD 2.12). Use the
            // shared filtered asphalt on this quad, plain outer lanes on each side.
            Patch(0,0,40,length,0x3d4346,0,55);
            for(int t=-1;t<=1;t+=2){
                Patch(t*(width*.25f+10),0,width*.5f-20,length,0x40464a,0);
                if(near)for(int j=1;j<=3;j++)Patch(t*5*j,0,.067f,length,0x343a3e,.006f);
                // The 16R pre-threshold crosses 04/22. Break both shoulders
                // and the edge lines through the intersection. No raised fittings.
                void Side(float begin,float end){
                    float z=dir*((begin+end)*.5f-half);
                    float left=t<0?-40:30.5f,right=t<0?-30.5f:40;
                    Vector3 Q(float x,float s)=>V(dir*x,-.012f,dir*(s-half));
                    float entry=begin>1?8:0,exit=end<length-1?8:0;
                    m.Face(Q(left,begin+(t<0?entry:0)),Q(left,end-(t<0?exit:0)),
                           Q(right,end-(t>0?exit:0)),Q(right,begin+(t>0?entry:0)),
                           first=="05"?0x686b6b:0x525758);
                    Patch(dir*t*29.55f,z,.9f,end-begin,White);
                }
                if(main || cross){
                    float centre=main?133.3f+t*13.9f:1347.4f-t*13.9f;
                    Side(0,centre-53);Side(centre+53,length);
                }else Side(0,length);
            }
            // A triple transverse midpoint marking on BOTH halves of the
            // physical deck, even on C where both thresholds are displaced.
            for(int t=-1;t<=1;t+=2)for(int j=-1;j<=1;j++)
                Patch(t*17.85f,j*3.5f,22.5f,2,White);
            HanedaAxis(first,dir,length,start,finish);
            HanedaEnd(first,dir,half,start,lit);
            HanedaEnd(last,-dir,half,finish,lit);
            if(lit)HanedaLights(first,dir,length,start,finish);
        }

        // Only the ordinary 3 degree bank is active here. The additional
        // 3.25 degree banks on 16L/16R serve specific RNP procedures.
        static PapiGuide HanedaGuide(string id,PapiGuide g,bool lit){
            if(id=="05")return new PapiGuide{Side='-'};
            if(g.Known || !lit)return g;
            return new PapiGuide{Count=4,Side=id=="34R"?'R':'L',Degrees=3,
                Station=id=="16L"?412:id=="34R"?416:id=="16R"?434:
                        id=="34L"?449:id=="04"?369:id=="22"?438:452};
        }

        void HanedaAxis(string first,int dir,float length,float start,float finish){
            // The single-number ends begin their dashes 24 m earlier.
            // Match the field's shorter early intervals on 16L/16R and the
            // longer first dashes on 34L. Spread residuals across the centre.
            bool east=first=="16L",west=first=="16R";
            float a=start+(east || west?102:78),b=length-finish-(east?102:west?96:78);
            void Mark(float station,float size){
                float s=station+size*.5f;
                bool worn=near && ((s-start>225 && s-start<950 && first!="04" && first!="05") ||
                    (length-finish-s>250 && length-finish-s<1030));
                Patch(0,dir*(s-length*.5f),.9f,size,worn?0xb0b1ae:White);
            }
            if(east || west){
                Mark(a,30);Mark(a+50,30);a+=100;
                if(east){Mark(a,30);a+=50;}
            }
            if(west){
                Mark(b-35,35);Mark(b-105,35);Mark(b-175,35);b-=205;
            }
            int count=Mathf.RoundToInt((b-a+30)/60);
            float slack=(b-a+30-count*60)/6;
            for(int j=0;j<count;j++){
                Mark(a,30);
                a+=60+(j>=(count-7)/2 && j<(count-7)/2+6?slack:0);
            }
        }

        void HanedaEnd(string id,int dir,float half,float shift,bool lit){
            float threshold=half-shift;
            float Z(float s)=>dir*(s-threshold);
            if(shift>0){
                Patch(0,Z(-1),58,2,White);
                // Japan uses spaced centre arrows, no row of threshold heads.
                for(float tip=-15;tip>=-shift;tip-=60){
                    Vector3 P(float x,float z)=>V(dir*x,.036f,Z(tip+z));
                    m.Face(P(-1.75f,-10),P(0,0),P(-.225f,-5.5f),P(-.92f,-10),White);
                    m.Face(P(.92f,-10),P(.225f,-5.5f),P(0,0),P(1.75f,-10),White);
                    m.Tri(P(-.225f,-5.5f),P(0,0),P(.225f,-5.5f),White);
                    float tail=Mathf.Max(-shift,tip-30);
                    if(tip-5.5f>tail)Patch(0,Z((tip-5.5f+tail)*.5f),.45f,tip-5.5f-tail,White);
                }
            }
            // The 05 end carries the painted groups despite its lack of a
            // declared landing distance. Aim marks are not the PAPI stations.
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<8;j++)Patch(t*(2.55f+3.4f*j),Z(21),1.70f,30,White);
                Patch(t*14,Z(430),10,60,White);
                if(near)for(int k=1;k<=6;k++){
                    if(k==3)continue;
                    int n=k<=2?3:k==4?2:1;
                    for(int j=0;j<n;j++){
                        bool faded=k>=4 && (id=="34L" || id=="34R" || id=="22");
                        Patch(t*(n==1?10.5f:9.9f+3.3f*j),Z(k*150+11.25f),n==1?3:1.8f,22.5f,
                              faded?0xb2b5b1:White);
                    }
                }
            }
            HanedaNumbers(id,dir,threshold);
            HanedaPad(id,dir,half);
            if(near)HanedaWear(id,dir,threshold);
            if(lit)HanedaApproach(id,dir,threshold,shift);
        }


        // MLIT airfield installation standards, 3.12.3. Dimensions below
        // are in the 9 m construction grid, doubled for the 18 m markings.
        void HanedaNumbers(string id,int dir,float threshold){
            void Glyph(char ch,float left,float station){
                Vector3 P(float x,float z)=>V(dir*(left+x*2),.036f,dir*(station+z*2-threshold));
                void Band(float x,float z,float w,float h,float dx=0)=>
                    m.Face(P(x,z),P(x+dx,z+h),P(x+dx+w,z+h),P(x+w,z),White);
                switch(ch){
                    case '0':
                        Band(0,0,3,1.5f);Band(0,7.5f,3,1.5f);
                        Band(0,1.5f,.8f,6);Band(2.2f,1.5f,.8f,6);break;
                    case '1':
                        Band(2.2f,0,.8f,9);Band(1.9f,7.5f,.3f,1.2f);
                        m.Tri(P(1.9f,8.7f),P(2.2f,9),P(2.2f,8.7f),White);break;
                    case '2':
                        Band(0,0,3,1.5f);Band(0,1.5f,.8f,1.1f);
                        Band(0,2.6f,.8f,3.4f,2.2f);Band(2.2f,6,.8f,1.5f);
                        Band(0,6.6f,.8f,.9f);Band(0,7.5f,3,1.5f);break;
                    case '3':
                        Band(0,0,3,1.5f);Band(2.2f,1.5f,.8f,2.5f);
                        Band(2.2f,4,.8f,1.4f,-1.1f);Band(1.1f,5.4f,.8f,1.4f,1.1f);
                        Band(2.2f,6.8f,.8f,.7f);Band(0,7.5f,3,1.5f);break;
                    case '4':
                        Band(2.3f,0,.8f,1.9f);Band(0,1.9f,3.9f,1.5f);
                        Band(.32f,3.4f,.95f,5.6f,1.18f);Band(2.3f,3.4f,.8f,2.9f);break;
                    case '5':
                        Band(0,0,3,1.5f);Band(2.2f,1.5f,.8f,3.3f);
                        Band(0,4.8f,3,1.5f);Band(0,6.3f,.8f,1.2f);Band(0,7.5f,3,1.5f);break;
                    case '6':
                        Band(0,0,3,1.5f);Band(0,1.5f,.8f,2.5f);
                        Band(2.2f,1.5f,.8f,2.5f);Band(0,4,3,1.5f);
                        Band(0,5.5f,.8f,2);Band(0,7.5f,.8f,1.5f,1.4f);break;
                    case 'L':
                        Band(0,0,3,1.5f);Band(0,1.5f,.8f,7.5f);break;
                    case 'R':
                        Band(0,0,.8f,3.7f);Band(2.2f,0,.8f,3.7f,-.8f);
                        Band(0,3.7f,3,1.5f);Band(0,5.2f,.8f,2.3f);
                        Band(2.2f,5.2f,.8f,2.3f);Band(0,7.5f,3,1.5f);break;
                }
            }
            if(id.Length==3)Glyph(id[2],-3,48);
            float digits=id.Length==3?72:48;
            Glyph(id[0],-8.2f,digits);Glyph(id[1],2.2f,digits);
        }

        void HanedaPad(string id,int dir,float half){
            // The 16R takeoff end feeds the A/B junction. At the far end
            // of that roll, beyond 34L, is the pale 84.5 x 62.8 m EMAS.
            // All overruns here are visual. None changes the physical deck.
            if(id=="16R")return;
            bool bed=id=="34L";
            float span=bed?94.5f:60;
            Patch(0,-dir*(half+span*.5f),80,span,id=="05"?0x5f6364:0x41464a,-.012f);
            if(bed){
                Patch(0,-dir*(half+52.25f),62.8f,84.5f,0x9fa9a8,0);
                if(near){
                    for(int j=1;j<12;j++)Patch(0,-dir*(half+10+j*84.5f/12),62.8f,.08f,0x858d8b,.009f);
                    for(int j=-2;j<=2;j++)Patch(10.46f*j,-dir*(half+52.25f),.08f,84.5f,0x87918f,.011f);
                }
            }
            Vector3 P(float x,float d)=>V(dir*x,.036f,-dir*(half+d));
            for(int i=-1;i<(bed?3:2);i++){
                float d=15+30*i,a=Mathf.Max(0,-d),b=Mathf.Min(30,span-d-1.3f);
                m.Face(P(a,d+a),P(b,d+b),P(b,d+b+1.3f),P(a,d+a+1.3f),Yellow);
                m.Face(P(-b,d+b),P(-a,d+a),P(-a,d+a+1.3f),P(-b,d+b+1.3f),Yellow);
            }
        }

        void HanedaWear(string id,int dir,float threshold){
            bool fast=id=="05" || id=="04";
            bool heavy=id=="34R" || id=="34L" || id=="22";
            void Tread(float x,float s,float width,float run,float h,int ink){
                Vector3 P(float dx,float along)=>V(dir*(x+dx),h,dir*(s+along-threshold));
                float first=run*.22f,last=run*.58f;
                Vector3 a=P(-width,first),b=P(width,first);
                Vector3 c=P(-width*.84f,last),d=P(width*.84f,last);
                m.Tri(P(0,0),a,b,ink);m.Face(a,c,d,b,ink);m.Tri(c,P(.17f,run),d,ink);
            }
            float length=heavy?995:fast?685:845;
            Tread(0,62,10.5f,length,.009f,heavy?0x30363a:fast?0x3d4346:0x373d41);
            for(int s=-1;s<=1;s+=2){
                Tread(s*5.1f,145,2.5f,length*.86f,.012f,heavy?0x272d31:fast?0x383e41:0x2d3437);
                for(int j=0;j<6;j++){
                    float x=3.45f+.69f*j;
                    Tread(s*x,165+(49*j+s*12+19)%98,.19f+.055f*(j%3),
                        length*(.72f-.024f*j),.015f,heavy?0x1b2125:fast?0x33373b:0x232a2d);
                }
            }
        }


        // Reuse the existing directional face and shader, including reciprocal
        // colour changes. C has 15 m centreline lights. C and D have 30 m edges.
        void HanedaLights(string first,int forward,float length,float start,float finish){
            const int red=0xff3120,amber=0xffc555;
            float half=length*.5f;
            int count=Mathf.RoundToInt(length/(first=="16L"?15:30));
            for(int i=0;i<count;i++){
                float z=(i-(count-1)*.5f)*(first=="16L"?15:30);
                float distance=half-Mathf.Abs(z);
                bool caution=distance<300 || (distance<900 && (Mathf.Min(i,count-1-i)&1)==0);
                RunwayLamp(0,forward*z,caution?red:White,z>0?forward:-forward,caution?2:3);
            }
            float pitch=first=="16L" || first=="05"?30:60;
            count=Mathf.RoundToInt(length/pitch);
            for(int i=0;i<count;i++){
                float z=(i-(count-1)*.5f)*pitch;
                float remaining=half-Mathf.Abs(z);
                int approaching=z<0?forward:-forward;
                bool displaced=remaining<(z<0?start:finish);
                bool caution=remaining<600;
                int ink=displaced?red:caution?amber:White;
                int mode=displaced?4:caution?2:3;
                for(int t=-1;t<=1;t+=2)
                    RunwayLamp(t*30.5f,forward*z,ink,displaced?approaching:-approaching,mode);
            }
        }

        void HanedaApproach(string id,int dir,float threshold,float shift){
            const int red=0xff3120,green=0x64ff93;
            float Z(float d)=>-dir*(threshold+d);
            int rows=(int)ApproachSpan(Layout.Haneda,id)/30;
            bool approach=rows>0;
            // 05 is unusable for landing but does have green threshold lights.
            // Only displaced thresholds need a separate red physical end row.
            for(int j=0;j<20;j++){
                float x=(j-9.5f)*3;
                RunwayLamp(x,Z(-1),green,dir,shift>0?1:5);
                if(shift>0)RunwayLamp(x,Z(shift-.7f),red,-dir,1);
            }
            for(int t=-1;t<=1;t+=2){
                if(approach)for(int j=0;j<5;j++)
                    RunwayLamp(t*(32+1.35f*j),Z(-1),green,dir,1);
                if(id=="04" || id=="22" || id=="16L")
                    RunwayLamp(t*41,Z(-1),White,dir,6,.29f);
                // End-relative overrun lamps. RWY 16R rollout ends at 34L.
                float beyond=id=="34L"?77:60;
                for(int i=1;i<=2;i++)
                    RunwayLamp(t*30.5f,Z(shift+i*beyond*.5f),red,-dir,1);
            }
            if(!approach)return;

            void Group(float x,float d,int colour,int count,float height){
                int n=near?count:1;
                for(int j=0;j<n;j++)
                    RunwayLamp(x+(j-(n-1)*.5f)*1.35f,Z(d),colour,dir,1,height);
            }
            // All six PALS ends, including 22 and 23, have 900 m of RTZL.
            for(int row=1;row<=30;row++)
                for(int t=-1;t<=1;t+=2)Group(t*10.35f,-row*30,White,3,.115f);

            // AIP Japan RJTT AD 2.14 and ADC-1. White bar stations at 30 m,
            // a crossbar at 300 m, and CAT III side rows on 34R only.
            float pier=id=="34L"?210:id=="34R"?600:id=="22" || id=="23"?300:0;
            for(int row=1;row<=rows;row++){
                float d=row*30;
                bool jetty=pier>0 && d>=pier;
                float h=jetty?.79f:d>shift+90?.59f:.14f;
                Group(0,d,White,5,h);
                if(row==10)for(int t=-1;t<=1;t+=2)for(int j=0;j<8;j++)
                    RunwayLamp(t*(5.15f+1.4f*j),Z(d),White,dir,1,h);
                if(id=="34R" && row<10)
                    for(int t=-1;t<=1;t+=2)Group(t*10.35f,d,red,3,h);
                // Only the outer approach has sequenced flashers. Use the
                // existing 0.04-cycle steps below the five-strobe mode range.
                if(d>Mathf.Max(300,shift+60))
                    RunwayLamp(0,Z(d-.86f),White,dir,10+rows-row,h);
                if(near && !jetty && d>shift+95){
                    Box(row==10?30.4f:6.3f,.31f,.24f,.51f,0xb16747,0,0,Z(d));
                    for(int t=-1;t<=1;t+=2)Box(.15f,.23f,-2,.24f,0x6a6e6e,0,t*2.4f,Z(d));
                }
            }
            if(pier>0)HanedaTrestle(dir,threshold,pier,rows*30);
        }

        // Four approach arrays extend into Tokyo Bay. Approximate coast
        // transitions and service platforms from aerial views. Footings are
        // decorative. No extra launch pavement or collision is introduced.
        void HanedaTrestle(int dir,float threshold,float first,float last){
            float Z(float d)=>-dir*(threshold+d);
            const int oxide=0xa95539,beam=0x714634,steel=0x464f54;
            float length=last-first+5,centre=Z((first+last)*.5f);
            Box(2.55f,length,-.52f,.06f,beam,0,0,centre);
            Box(2.1f,length,.06f,.17f,0x8d796b,0,0,centre);
            for(int t=-1;t<=1;t+=2)
                Box(.19f,length,.06f,.48f,oxide,0,t*1.16f,centre);
            for(float d=first;d<=last;d+=30){
                float z=Z(d);
                bool wide=d==300,end=d==last;
                float span=wide?31:end?9:6.4f;
                if(near || wide || end)Box(span,end?2.5f:.92f,.49f,.67f,oxide,0,0,z);
                if(near){
                    // Offset service landings at every third support and a
                    // wider maintenance head at the seaward end.
                    if(end || (last-d)%90==0)
                        Box(end?8:3.2f,3.7f,-.03f,.42f,0x928a7c,0,end?0:dir*2.92f,Z(d-2.5f));
                    for(int t=-1;t<=1;t+=2){
                        Box(.48f,.58f,-22,-.52f,steel,0,t*.94f,z);
                        if(wide)Box(.52f,.57f,-22,.49f,steel,0,t*13.8f,z);
                    }
                }
            }
        }
    }
}
