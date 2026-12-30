using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // AIP China ZBAD AD 2.12-2.14. The four deck limits are the surveyed
        // thresholds. Intersection takeoff runs are not displaced thresholds.
        static bool DaxingPair(string a,string b,float length,float width){
            bool narrow=a=="17R" && b=="35L";
            bool shortStrip=a=="01L" && b=="19R";
            return (narrow || shortStrip || (a=="17L" && b=="35R") || (a=="11L" && b=="29R")) &&
                Mathf.Abs(width-(narrow?45:60))<.4f && Mathf.Abs(length-(shortStrip?3400:3800))<35;
        }

        void DaxingStrip(float length,float width,string low,string high,bool lit,PapiGuide from,PapiGuide to){
            float limit=length*.5f,edge=width*.5f;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,0x878681,0,56);
            if(near){
                for(float x=0;x<edge-1;x+=7.5f){
                    Patch(x,0,.075f,length,0x61605c,.007f);
                    if(x>0)Patch(-x,0,.075f,length,0x61605c,.007f);
                }
                for(float z=-limit+8;z<limit-.2f;z+=12)
                    Patch(0,z,width,.08f,0x66645f,.008f);
            }
            for(int s=-1;s<=1;s+=2){
                Patch(s*(edge+3.75f),0,7.5f,length,0x686a67,0);
                Patch(s*(edge-.5f),0,.9f,length,White);
                if(lit)for(float z=0;z<limit-12;z+=60){
                    if(z==0 && s<0)continue;
                    for(int t=-1;t<=1;t+=2)
                        RunwayLamp(t*(edge+1.2f),s*z,z>limit-600?0xffcb64:White,s,z>limit-600?2:3,.17f);
                }
            }
            // Keep the 108 m first stroke and 30/20 m rhythm from both ends.
            // Adjust the eight middle gaps for the actual endpoint separation.
            int count=Mathf.RoundToInt((length-216+20)/50);
            float slack=(length-216+20-50*count)/8;
            float z0=108-limit;
            for(int i=0;i<count;i++){
                Patch(0,z0+15,.9f,30,White);
                int j=i-(count-9)/2;
                z0+=50+(j>=0 && j<8?slack:0);
            }

            DaxingEnd(low,1,limit,width,lit,from);
            DaxingEnd(high,-1,limit,width,lit,to);
            Approach(length,width,0,0,false,from,to);
        }

        // AD 2.14 metres from threshold. Used for unlit paint and callers
        // without the optional PAPI catalogue. Observed aim-paint leading edges
        // agree with these stations to within a few metres on the imagery.
        static float DaxingStation(string id)=>id=="01L"?452:id=="19R"?463:id=="29R"?455:
            id=="35R"?449:id=="35L"?448:450;

        void DaxingEnd(string id,int dir,float limit,float width,bool lit,PapiGuide guide){
            bool landing=id!="11L";
            float edge=width*.5f;
            int bars=width>50?8:6;
            float pitch=3.4f;
            if(id!="29R")DaxingStop(id,dir,limit,width);
            DaxingNumber(id,dir,limit);
            if(landing && near)DaxingWear(id,dir,limit);
            float aim=guide.Count>0 && guide.Station>390 && guide.Station<500?
                guide.Station:DaxingStation(id);
            for(int t=-1;t<=1;t+=2){
                for(int i=1;i<=bars;i++)
                    Patch(t*pitch*i,dir*(21-limit),pitch*.5f,30,White);
                if(landing){
                    Patch(t*12,dir*(aim+22.5f-limit),6,45,White);
                    if(near)for(int k=1;k<=6;k++){
                        if(k==3)continue;
                        int n=k<=2?3:k==4?2:1;
                        for(int j=0;j<n;j++)
                            Patch(t*(9.9f+3.4f*j),dir*(150*k+11.25f-limit),1.8f,22.5f,White);
                    }
                }
                if(lit && landing)for(int j=0;j<5;j++)
                    RunwayLamp(t*(edge+2.7f+j*1.13f),dir*(1.7f-limit),0x7bff9d,dir,1,.17f);
            }
            if(lit)for(int j=-5;j<=5;j++){
                if(landing)RunwayLamp(j*width*.085f,dir*(2-limit),0x65ff96,dir,1,.13f);
                RunwayLamp(j*width*.085f,dir*(.4f-limit),0xff3822,-dir,1,.13f);
            }
        }

        // Approximate blast-pad appearance from airborne imagery. Decorative
        // mesh only. There is no extension of the launch or collision deck.
        void DaxingStop(string id,int dir,float limit,float width){
            int c=id=="17L"?0x696e6b:id=="17R"?0x455354:id=="11L"?0x343a3b:0x424849;
            Patch(0,-dir*(limit+60),width+15,120,c,0);
            if(id=="11L")return;
            Vector3 P(float x,float z)=>V(dir*x,.036f,-dir*(limit+z));
            for(int i=-1;i<4;i++){
                float tip=i*30+15,lo=Mathf.Max(0,-tip),hi=Mathf.Min(width*.5f,118.5f-tip);
                if(hi<=lo)continue;
                m.Face(P(lo,tip+lo),P(hi,tip+hi),P(hi,tip+hi+1.5f),P(lo,tip+lo+1.5f),Yellow);
                m.Face(P(-hi,tip+hi),P(-lo,tip+lo),P(-lo,tip+lo+1.5f),P(-hi,tip+hi+1.5f),Yellow);
            }
        }

        void DaxingWear(string id,int dir,float limit){
            bool heavy=id=="35L" || id=="35R" || id=="01L" || id=="17R";
            bool light=id=="29R";
            float span=heavy?920:light?660:765;
            void Track(float x,float start,float half,float len,float h,int ink){
                Vector3 P(float x0,float z)=>V(dir*(x+x0),h,dir*(start+z-limit));
                float a=len*.19f,b=len*.63f;
                var l=P(-half,a);var r=P(half,a);
                var u=P(-half*.8f,b);var v=P(half*.8f,b);
                m.Tri(P(0,0),l,r,ink);
                m.Face(l,u,v,r,ink);
                m.Tri(u,P(.23f,len),v,ink);
            }
            Track(0,114,9.7f,span,.011f,heavy?0x6e6e6c:light?0x81817c:0x797975);
            for(int side=-1;side<=1;side+=2){
                Track(side*5.1f,167,2.54f,span*.86f,.013f,heavy?0x565858:light?0x7a7a76:0x6c6e6c);
                for(int i=0;i<5;i++)
                    Track(side*(3.4f+i*.84f),186+(i*37+side*11+43)%87,.22f+.07f*(i%3),
                        span*(.73f-.035f*i),.016f,heavy?0x3f4244:light?0x72736f:0x5d5f5f);
            }
        }

        // Approach-facing local frame. The 18 m suffix starts at 48 m,
        // followed by a 12 m space, then the two separate 18 m figures.
        void DaxingNumber(string id,int dir,float limit){
            Vector3 Point(float x,float z)=>V(dir*x,.036f,dir*(z-limit));
            void Stroke(float x,float z,float w,float h,float dx=0){
                m.Face(Point(x,z),Point(x+dx,z+h),Point(x+w+dx,z+h),Point(x+w,z),White);
            }
            void Glyph(char ch,float cx,float z){
                float x=cx-3;
                void Bar(float left,float bottom,float w,float h,float shift=0)=>
                    Stroke(x+left,z+bottom,w,h,shift);
                switch(ch){
                    case '0':
                        Bar(0,0,6,2);Bar(0,16,6,2);
                        Bar(0,2,1.5f,14);Bar(4.5f,2,1.5f,14);break;
                    case '1':
                        Bar(2.25f,0,1.5f,18);Bar(.75f,15,1.5f,1.5f);
                        m.Tri(Point(x+.75f,z+16.5f),Point(x+2.25f,z+18),Point(x+2.25f,z+16.5f),White);break;
                    case '2':
                        Bar(0,0,6,2);Bar(0,2,1.5f,2);Bar(0,4,1.5f,9,4.5f);
                        Bar(4.5f,13,1.5f,3);Bar(0,16,6,2);Bar(0,14,1.5f,2);break;
                    case '3':
                        Bar(0,0,6,2);Bar(0,2,1.5f,1.5f);Bar(4.5f,2,1.5f,7);
                        Bar(2,9,4,2);Bar(2,11,1.5f,5,2.5f);Bar(0,16,6,2);break;
                    case '5':
                        Bar(0,0,6,2);Bar(0,2,1.5f,1.5f);Bar(4.5f,2,1.5f,7);
                        Bar(0,9,6,2);Bar(0,11,1.5f,5);Bar(0,16,6,2);break;
                    case '7':
                        Bar(0,0,1.65f,16,4.35f);Bar(0,16,6,2);break;
                    case '9':
                        Bar(0,0,6,2);Bar(0,2,1.5f,1.5f);Bar(4.5f,2,1.5f,6);
                        Bar(0,8,6,2);Bar(0,10,1.5f,6);Bar(4.5f,10,1.5f,6);
                        Bar(0,16,6,2);break;
                    case 'L':
                        Bar(0,0,6,2);Bar(0,2,1.5f,16);break;
                    case 'R':
                        Bar(0,0,1.5f,8);Bar(4.5f,0,1.5f,8,-2.5f);
                        Bar(0,8,6,2);Bar(0,10,1.5f,6);Bar(4.5f,10,1.5f,6);Bar(0,16,6,2);break;
                }
            }
            Glyph(id[2],0,48);Glyph(id[0],-5.6f,78);Glyph(id[1],5.6f,78);
        }
    }
}
