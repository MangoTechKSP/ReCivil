using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // FAA SE Chart Supplement p.204, 24 Dec 2026. The stored spherical
        // lengths differ from the declared distances. Do not move a wheel end.
        static bool AtlantaPair(string low,string high,float length,float a,float b){
            bool Match(string first,string last,float metres)=>low==first && high==last && Mathf.Abs(length-metres)<.25f;
            if(a!=0)return false;
            if(Match("09L","27R",3770.95f))return Mathf.Abs(b-152.4f)<.04f;
            return b==0 && (Match("08L","26R",2730.89f) || Match("08R","26L",3045.25f) ||
                            Match("09R","27L",2739.93f) || Match("10","28",2741.01f));
        }

        static PapiGuide AtlantaGuide(string id)=>new PapiGuide{
            Count=4,Degrees=3,Side=id=="08L" || id=="08R" || id=="09R" || id=="26L" || id=="26R"?'L':'R',
            Station=id=="08L"?457.20f:id=="08R"?472.14f:id=="09R"?442.57f:id=="10"?441.96f:
                    id=="26L"?393.80f:id=="26R"?441.66f:id=="27L"?419.40f:id=="27R"?402.34f:426.72f
        };
        static bool AtlantaAlsf(string id)=>id=="08L" || id=="09R" || id=="27L" || id=="10" || id=="28";
        internal const float AtlantaPad=400*BayFoot;
        static float AtlantaSpan(string id)=>id=="08R" || id=="09L"?0:(id=="27R"?1400:2400)*BayFoot;

        void AtlantaStrip(float length,float width,string low,string high,float a,float b,bool lit,PapiGuide from,PapiGuide to){
            float half=length*.5f,edge=width*.5f;
            bool north=low[0]=='0' && low[1]=='8' || high[0]=='0' && high[1]=='8';
            bool departure=AtlantaSpan(low)==0 || AtlantaSpan(high)==0;
            float shoulder=(north || low.Length==2?37.5f:50)*BayFoot,extent=edge+shoulder;
            int slab=north?0xb0a995:low.Length==2?0xbdb8a9:0xb4aea0;
            int side=departure?0x878477:north?0x6d6e6d:0x595b60;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,slab,0,56);
            SeattleFill(extent,half+AtlantaPad,false);
            if(near)for(int j=-2;j<=2;j++)Patch(j*width/6,0,.065f,length,0x858176,.005f);
            for(int t=-1;t<=1;t+=2){
                Patch(t*(edge+shoulder*.5f),0,shoulder,length,side,0);
                Patch(t*(edge-.46f),0,.91f,length,White);
            }
            BayCentreline(a-half,half-b,low,high);
            AtlantaEnd(low,1,half,a,extent,slab,lit,from);
            AtlantaEnd(high,-1,half,b,extent,slab,lit,to);
            if(lit)LosAngelesAxis(length,width,a,b);
        }

        void AtlantaEnd(string id,int dir,float half,float offset,float extent,int slab,bool lit,PapiGuide guide){
            const float ft=BayFoot;
            float end=half-offset;
            bool heavy=AtlantaAlsf(id) || id=="26R";
            // The 09L starter is much paler than its reciprocal overrun.
            int tone=id=="09L"?0xa39d92:id=="09R" || id=="27L"?0x676568:0x424853;
            Patch(0,-dir*(half+AtlantaPad*.5f),extent*2,AtlantaPad,tone,0);
            Vector3 Q(float x,float z)=>V(dir*x,.036f,-dir*(half+z));
            for(float z=-50*ft;z<AtlantaPad-2;z+=100*ft){
                float u=Mathf.Max(-z,0),w=Mathf.Min(extent-1,AtlantaPad-z-1.4f);
                m.Face(Q(u,z+u),Q(w,z+w),Q(w,z+w+1.25f),Q(u,z+u+1.25f),Yellow);
                m.Face(Q(-w,z+w),Q(-u,z+u),Q(-u,z+u+1.25f),Q(-w,z+w+1.25f),Yellow);
            }
            // FAA markings use feet. The leading zero in the registry
            // is omitted on the pavement at 8L, 8R, 9L and 9R.
            Vector3 P(float x,float z)=>V(dir*x*ft,.036f,dir*(z*ft-end));
            void B(float x,float z,float w,float h,float lean=0)=>
                m.Face(P(x,z),P(x+lean,z+h),P(x+lean+w,z+h),P(x+w,z),White);
            if(offset>0){
                void Head(float x,float z){
                    m.Face(P(x-9,z-45),P(x,z),P(x,z-18),P(x-6,z-45),White);
                    m.Face(P(x+6,z-45),P(x,z-18),P(x,z),P(x+9,z-45),White);
                }
                for(int i=-3;i<=3;i+=2)Head(i*18.75f,-5);
                for(int z=-100;z>=-300;z-=200){Head(0,z);B(-.75f,z-120,1.5f,75);}
            }
            B(-72,0,144,10);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<6;j++)B(t*(8.625f+11.5f*j)-2.875f,20,5.75f,150);
                B(t*46-10,1020,20,150);
                for(int row=1;row<=6;row++){
                    if(row==2)continue;
                    for(int j=0;j<3-(row-1)/2;j++)B(t*(39+j*11)-3,500*row+20,6,75);
                }
            }
            if(id.Length==3){
                B(-10,210,5,60);
                if(id[2]=='L')B(-5,210,15,10);
                else{B(-5,260,15,10);B(-5,235,15,10);B(5,245,5,15);B(5,210,5,25,-5);}
            }
            float z0=id.Length==3?290:210;
            void Number(char c,float x){
                void Bar(float u,float y,float w,float h,float lean=0)=>B(x+u,z0+y,w,h,lean);
                if(c=='1'){Bar(10,0,5,60);Bar(6,49,4,6);return;}
                Bar(0,50,20,10);
                if(c=='7'){Bar(0,0,5,50,15);return;}
                Bar(0,0,20,10);
                if(c=='2'){Bar(0,10,5,6);Bar(0,16,5,23,15);Bar(15,39,5,11);Bar(0,44,5,6);return;}
                if(c=='0'){Bar(0,10,5,40);Bar(15,10,5,40);return;}
                Bar(0,25,20,10);Bar(0,35,5,15);Bar(15,10,5,15);
                if(c!='6')Bar(15,35,5,15);
                if(c!='9')Bar(0,10,5,15);
            }
            if(id[0]=='0')Number(id[1],-10);
            else{Number(id[0],-27.5f);Number(id[1],7.5f);}
            AtlantaWear(dir,end,slab,heavy,id=="09R" || id=="27L");
            if(!lit)return;
            if(near && guide.Station>0 && guide.Station<end)
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float x=guide.Lateral(45.7f,guide.Count-1)+1.4f;
                    if(x>extent)Box(x-extent,3.4f,-64,-.07f,0x807d72,0,-dir*bank*(extent+x)*.5f,dir*(guide.Station-end));
                }
            AtlantaLights(id,dir,half,offset);
        }

        // The two sides of the 8R and 9L departure strips show separate,
        // lighter tyre tracks. The outer arrival lanes have a dense central band.
        void AtlantaWear(int dir,float end,int slab,bool heavy,bool south){
            float peak=heavy?(south?297:366):222,fade=heavy?1290:955;
            int core=heavy?(south?0x292831:0x2d3138):0x716d62;
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<(near?7:1);j++){
                    float x=j==0?(heavy?0:1.6f):1.15f+j*.96f;
                    float width=j==0?(heavy?8.7f:5):.095f+.068f*(j%3);
                    float start=(heavy?82:22)+(19*j+17*t+17)%74,stop=fade-(51*j+11*t+11)%193;
                    int ink=j==0?core:j%2==0?core+0x101010:core-0x141414;
                    void Band(float a,float b,float w,float v,int first,int last){
                        Vector3 S(float u,float s)=>V(dir*t*(x+u*width),j==0?.012f:.016f,dir*(s-end));
                        int i=m.V.Count;
                        if(t>0)m.Face(S(0,a),S(0,b),S(v,b),S(w,a),first);
                        else m.Face(S(w,a),S(v,b),S(0,b),S(0,a),first);
                        m.SetTint(i+1,last);m.SetTint(i+2,last);
                    }
                    Band(start,peak,.45f,1,slab,ink);
                    Band(peak,peak+261,1,.93f,ink,ink);
                    Band(peak+261,stop,.93f,.52f,ink,slab);
                }
            }
        }

        void AtlantaLights(string id,int dir,float half,float offset){
            const float ft=BayFoot;
            bool alsf=AtlantaAlsf(id),array=AtlantaSpan(id)>0;
            float end=half-offset;
            if(array){
                int count=alsf?49:18;
                for(int j=0;j<count;j++){
                    float x=(j-(count-1)*.5f)*(alsf?5:10),inset=75-Mathf.Abs(x);
                    bool dual=offset==0 && inset>=0 && inset<=30 && inset%10==0;
                    RunwayLamp(x*ft,-dir*(end+5*ft),0x64ff93,dir,dual?5:1);
                }
                float clear=offset+AtlantaPad+2;
                // 27R has a steady MALS. Only the two 26 approaches have
                // the five outer MALSR alignment flashers.
                FaaApproach(-dir,end,alsf,clear/ft,id!="27R");
                if(near)LosAngelesFrames(dir,end,clear,alsf,-64,id!="27R");
            }else for(int t=-1;t<=1;t+=2)for(int j=0;j<4;j++)
                RunwayLamp(t*(75-j*10)*ft,-dir*(end+5*ft),0x64ff93,dir,5);
            if(offset>0)for(int t=-1;t<=1;t+=2)for(int j=0;j<4;j++)
                RunwayLamp(t*(75-j*10)*ft,-dir*(half+5*ft),0xff3120,-dir,1);
            if(id=="26R")for(int i=1;i<=30;i++)for(int t=-1;t<=1;t+=2)for(int j=0;j<3;j++)
                RunwayLamp(t*(36+j*5)*ft,dir*(i*100*ft-end),White,dir,1,.145f);
        }
    }
}
