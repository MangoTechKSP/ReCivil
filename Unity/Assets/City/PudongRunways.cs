using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // Gate on the shipped endpoints, retaining the existing deck and apron frame.
        static bool PudongPair(string a,string b,float length)=>
            (a=="17L" && b=="35R" && Mathf.Abs(length-4009.64f)<1) ||
            (a=="17R" && b=="35L" && Mathf.Abs(length-3408.06f)<1) ||
            (a=="16L" && b=="34R" && Mathf.Abs(length-3809.28f)<1) ||
            (a=="16R" && b=="34L" && Mathf.Abs(length-3800.67f)<1);

        // The chevron aprons in the imagery are not declared stopways.
        internal static float PudongPad(string id)=>id=="17L" || id=="35R"?60:120;

        // CAAC ZSPD AD 2.14 gives distances directly from each threshold.
        static PapiGuide PudongGuide(string id)=>new PapiGuide{
            Count=4,Side='L',Degrees=3,Station=id=="16L"?454:id=="34R"?455:id=="17L" || id=="35R"?464:452
        };

        void PudongStrip(float length,float width,string low,string high,bool lit,PapiGuide from,PapiGuide to){
            bool old=low=="17L" || high=="17L",east=low=="16L" || high=="16L";
            bool west=low=="17R" || high=="17R",inner=!east && !west;
            float half=length*.5f,edge=old?32:37.5f,end=half+PudongPad(low);
            int slab=old?0xaaa698:east?0xc3bead:west?0x959587:0xadaea4;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,slab,0,56);
            if(near){
                for(int i=-3;i<=3;i++)Patch(i*7.5f,0,.065f,length,slab-0x242424,.006f);
                for(float z=-half+8;z<half-1;z+=12)Patch(0,z,width,.07f,slab-0x202020,.007f);
            }
            for(int t=-1;t<=1;t+=2){
                Patch(t*(30+edge)*.5f,0,edge-30,length,slab-0x161611,-.025f);
                Patch(t*(width*.5f-.45f),0,.9f,length,White);
                float x=t*edge,z=t*end,u=x+2*t,v=z+2*t;
                m.Face(V(u,-32,v),V(u,-32,-v),V(x,-.025f,-z),V(x,-.025f,z),0x777667);
                m.Face(V(-u,-32,v),V(u,-32,v),V(x,-.025f,z),V(-x,-.025f,z),0x777667);
            }
            int n=Mathf.RoundToInt((length-244)/60);
            for(int i=0;i<=n;i++)Patch(0,(i-n*.5f)*(length-244)/n,.9f,30,White);
            PudongEnd(low,1,half,edge,slab,inner,east,lit,from);
            PudongEnd(high,-1,half,edge,slab,inner,east,lit,to);
            if(lit)PrecisionRows(length,width,west?30:15);
        }

        void PrecisionRows(float length,float width,int pitch){
            float half=length*.5f;
            // 17R/35L alone has a 30 m centreline. Both directions share
            // each optical face, with independent colours over the last 900 m.
            int n=Mathf.FloorToInt(length/pitch);
            for(int i=0;i<n;i++){
                float z=(i-(n-1)*.5f)*pitch,remain=half-Mathf.Abs(z);
                bool stop=remain<300 || (remain<900 && (Mathf.Min(i,n-1-i)&1)==0);
                RunwayLamp(0,z,stop?0xff3120:White,z>=0?1:-1,stop?2:3);
            }
            n=Mathf.FloorToInt(length/60);
            for(int i=0;i<n;i++){
                float z=(i-(n-1)*.5f)*60;
                bool caution=half-Mathf.Abs(z)<600;
                for(int t=-1;t<=1;t+=2)
                    RunwayLamp(t*(width*.5f+1.1f),z,caution?0xffc555:White,z>=0?1:-1,caution?2:3);
            }
        }

        void PudongEnd(string id,int dir,float half,float edge,int slab,bool inner,bool east,bool lit,PapiGuide guide){
            float Z(float s)=>dir*(s-half);
            float pad=PudongPad(id);
            int surface=pad==60?0x303a3e:inner?0x575957:east?0x999d8f:0x777f7e;
            Patch(0,Z(-pad*.5f),edge*2,pad,surface,-.012f);
            for(int t=-1;t<=1;t+=2){
                // Partial vees meet both boundaries of each blast pad.
                Vector3 C(float x,float s)=>V(dir*x,.036f,Z(-s));
                for(float s=-15;s<pad;s+=30){
                    float a=Mathf.Max(0,-s),b=Mathf.Min(29.4f,pad-1.48f-s);
                    float x=t<0?-b:a,y=t<0?-a:b;
                    m.Face(C(x,s+Mathf.Abs(x)+1.42f),C(x,s+Mathf.Abs(x)),
                           C(y,s+Mathf.Abs(y)),C(y,s+Mathf.Abs(y)+1.42f),0xeac45f);
                }
                for(int j=0;j<8;j++)Patch(t*(2.55f+j*3.4f),Z(21),1.7f,30,White);
                // Narrower aiming blocks and closer TDZ groups on 16L/34R.
                Patch(t*(east?15:16),Z((east?455:465)+30),east?8:10,60,White);
                for(int j=1;j<=6;j++){
                    if(j==3)continue;
                    int bars=j<=2?3:j==4?2:1;
                    float x=east?10:12;
                    if(near)for(int k=0;k<bars;k++)Patch(t*(x+3.5f*k),Z(j*150+11.25f),1.8f,22.5f,White);
                    else Patch(t*(x+1.75f*(bars-1)),Z(j*150+11.25f),1.8f*bars,22.5f,White);
                }
            }
            SchipholDigits(id,dir,half,51);
            PudongWear(dir,half,slab,inner,east);
            if(!lit)return;
            if(near && guide.Station>0 && guide.Station<half){
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float b=guide.Lateral(60,guide.Count-1)+1.4f;
                    Box(b-edge,3.4f,-32,-.07f,0x797769,0,-dir*bank*(edge+b)*.5f,Z(guide.Station));
                }
            }
            PrecisionArray(dir,half,pad,inner,60,true);
        }

        void PudongWear(int dir,float half,int slab,bool inner,bool east){
            // Imagery shows a light central band on the inner pair and
            // a much darker, broadening arrival track on both outer strips.
            int core=inner?slab+0x11100e:east?0x303b40:0x222d31;
            int rim=inner?slab-0x151411:east?0x454c4b:0x333837;
            float peak=inner?180:east?356:330;
            for(int t=-1;t<=1;t+=2){
                Vector3 P(float x,float s,float y)=>V(dir*t*x,y,dir*(s-half));
                void Fade(float x,float s,float end,float w,float v,int a,int b,int c,int d,float h){
                    var p=P(x,s,h);var q=P(x,end,h);var r=P(v,end,h);var u=P(w,s,h);
                    int i=m.V.Count;
                    if(t>0)m.Face(p,q,r,u,a);
                    else m.Face(p,u,r,q,a);
                    m.SetTint(i+1,t>0?b:d);m.SetTint(i+2,c);m.SetTint(i+3,t>0?d:b);
                }
                float start=inner?34:156;
                Fade(0,start,peak,inner?5:7.6f,10.5f,slab,core,rim,slab,.012f);
                Fade(0,peak,705,10.5f,11.6f,core,core,rim,rim,.012f);
                Fade(0,705,half-2,11.6f,1.4f,core,slab,slab,rim,.012f);
                if(!near)continue;
                for(int j=0;j<9;j++){
                    float x=.95f+j*1.12f,w=.1f+.062f*(j%3);
                    float s=start+(j*37+13*t+21)%91,end=790+(j*41+23*t)%267;
                    int ink=j%3==1?core+0x070707:core-0x0a0a0a;
                    Fade(x-w,s,peak,x+w,x+w,slab,ink,ink,slab,.016f);
                    Fade(x-w,peak,end,x+w,x+w*.3f,ink,core,core,ink,.016f);
                }
            }
        }

        // Metric CAT I and CAT II/III arrays shared by Pudong, Beijing Capital and Taoyuan.
        void PrecisionArray(int dir,float half,float pad,bool inner,float runwayWidth,bool wings,float foot=-32,
                            float displacement=0,bool sequence=true){
            const int red=0xff3120,green=0x64ff93;
            float Z(float s)=>dir*(s-half);
            void Lamp(float x,float s,int colour,int mode=1)=>
                RunwayLamp(dir*x,Z(s),colour,dir,mode,s< -pad-.5f?.82f:.145f);
            void Bar(float x,float s,int colour){
                if(near)for(int i=-1;i<=1;i++)Lamp(x+1.4f*i,s,colour);
                else Lamp(x,s,colour);
            }
            int n=runwayWidth<55?17:20;
            for(int j=0;j<n;j++)Lamp((j-(n-1)*.5f)*(runwayWidth/n),1.5f,green);
            for(int t=-1;t<=1;t+=2){
                if(wings)for(int j=0;j<5;j++)Lamp(t*(runwayWidth*.5f+2+1.5f*j),1.5f,green);
                for(int j=0;j<4;j++)RunwayLamp(t*(j+.5f)*(runwayWidth/8),Z(.4f-displacement),red,-dir,1,.12f);
                if(inner)for(int j=1;j<=15;j++)Bar(t*11.5f,60*j,White);
            }
            // CAT I has a single 300 m crossbar. Only CAT II/III
            // approaches have the inner red rows and a second crossbar at 150 m.
            void Rack(float x,float s,float width,bool flash){
                float z=Z(s+(flash?.4f:0));
                Box(width,flash?1.22f:.38f,.52f,.72f,0x95755c,0,dir*x,z);
                for(int t=-1;t<=1;t+=2)
                    Box(.18f,.18f,foot,.52f,0x736e68,0,dir*x+t*width*.36f,z);
            }
            for(int j=1;j<=30;j++){
                float s=-30*j;
                bool sides=inner && j<10,cross=inner && j==5;
                if(near && -s>pad){
                    Rack(0,s,j==10?30.6f:cross?18.6f:3.6f,sequence && j>10);
                    if(sides)for(int t=-1;t<=1;t+=2)Rack(t*11.5f,s,3.6f,false);
                }
                Bar(0,s,White);
                if(sides)for(int t=-1;t<=1;t+=2)Bar(t*11.5f,s,red);
                if(cross || j==10)for(int t=-1;t<=1;t+=2)
                    for(int k=0;k<(cross?5:9);k++)Lamp(t*(3+1.5f*k),s,White);
                if(sequence && j>10)Lamp(0,s+.8f,White,40-j);
            }
        }
    }
}
