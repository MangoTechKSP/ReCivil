using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // Fraport C2.1 section 1.2.1 and the exported runway records. The
        // EDDF 07R surface tag predates the present flexible pavement.
        static bool FrankfurtPair(string a,string b,float length,float width,bool concrete){
            if(Mathf.Abs(width-60)<.1f && !concrete)
                return a=="07C" && b=="25C" && Mathf.Abs(length-3988.73f)<1;
            if(Mathf.Abs(width-45.1f)>=.1f || !concrete)return false;
            return (a=="07R" && b=="25L" && Mathf.Abs(length-3993.58f)<1) ||
                   (a=="07L" && b=="25R" && Mathf.Abs(length-2789.61f)<1) ||
                   (a=="18" && b=="36" && Mathf.Abs(length-3965.41f)<1);
        }

        // Nominal PAPI optics, independent of the available ILS procedures.
        // As in the catalogue use MEHT on the level deck, not the position
        // of the paint on the real sloping strips.
        static PapiGuide FrankfurtGuide(string id)=>new PapiGuide{
            Count=4,Side=id=="25R"?'R':'L',Degrees=3,
            Station=id=="07L" || id=="25R"?361.13f:id[2]=='C'?398.08f:404.24f
        };

        // Approximate visible paved tails in the Hessian DOP20 imagery
        // (19 August 2025). No change to thresholds or contact length.
        internal static float FrankfurtPad(string id)=>id=="25L"?550:id=="25C"?290:
            id=="07C" || id=="07R"?70:id=="36"?60:30;

        void FrankfurtStrip(float length,float width,string low,string high,bool lit,PapiGuide from,PapiGuide to){
            float half=length*.5f;
            bool departure=low=="18" || high=="18",north=low=="07L" || high=="07L";
            int dir=low=="18" || low=="07L" || low=="07C" || low=="07R"?1:-1;
            const int pale=0xb5b5ad;
            int tone=north?0x828383:width>50?0x62636a:0x595d62;
            Box(width+7,length,-2,-.045f,0x696864);
            void Deck(float a,float b,int ink,bool slab){
                Patch(0,dir*((a+b)*.5f-half),width,b-a,ink,0,slab?56:0);
                if(!slab || !near)return;
                for(int j=-2;j<=2;j++)
                    Patch(j*7.5f,dir*((a+b)*.5f-half),.068f,b-a,0x93928b,.006f);
                for(float s=dir>0?a+8:b-8;s>a+.1f && s<b-.1f;s+=dir*12)
                    Patch(0,dir*(s-half),width,.065f,0x94928c,.007f);
            }
            if(departure){
                Deck(0,1425,0x666d72,false);Deck(1425,length,pale,true);
            }else if(north){
                Deck(0,210,tone,false);Deck(210,length-250,pale,true);Deck(length-250,length,tone,false);
            }else Deck(0,length,tone,false);
            for(int t=-1;t<=1;t+=2){
                if(width<50)
                    Patch(t*(width*.5f+3.75f),0,7.5f,length,north?0x888883:0x777674,-.012f);
                Patch(t*(width*.5f-.45f),0,.9f,length,White);
            }
            float first=departure?94:north?108:124;
            float run=length-first-(departure?18:first)-30;
            int count=Mathf.RoundToInt(run/60);
            for(int j=0;j<=count;j++){
                float station=first+15+run*j/count,remaining=Mathf.Min(station,length-station);
                int ink=near && !departure && remaining>210 && remaining<1140?
                    (north?0x787877:width>50?0xa6a6a3:0x838483):White;
                Patch(0,dir*(station-half),.9f,30,ink);
            }
            // Compact visual fill closes the underside on coarse heightfields.
            // The two optical bank foundations remain outside the pavement.
            float left=-half-FrankfurtPad(low),right=half+FrankfurtPad(high);
            void Fill(float x,float z,float w,float lengthZ){
                Vector3 Corner(int i,bool lower){
                    float margin=lower?2.8f:0;
                    return V(x+(i<2?-1:1)*(w*.5f+margin),lower?-32:-.025f,
                             z+(i==1 || i==2?1:-1)*(lengthZ*.5f+margin));
                }
                for(int k=0;k<4;k++){
                    int j=(k+1)%4;
                    m.Face(Corner(k,true),Corner(j,true),Corner(j,false),Corner(k,false),0x747369);
                }
            }
            Fill(0,(left+right)*.5f,60,right-left);
            if(near && lit && !departure)for(int side=-1;side<=1;side+=2){
                var guide=side<0?from:to;
                if(guide.Count<1 || !(guide.Station>0 && guide.Station<half))continue;
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float a=30,b=guide.Lateral(width,guide.Count-1)+1.4f;
                    Box(b-a,3.5f,-32,-.07f,0x797766,0,side*bank*(a+b)*.5f,side*(half-guide.Station));
                }
            }
            FrankfurtEnd(low,1,half,width,north,tone,lit);
            FrankfurtEnd(high,-1,half,width,north,tone,lit);
            if(!lit)return;

            // AD 2.14 lists white edges and 15 m centreline lights.
            // Runway 18 operates southbound for departures only. The data
            // uses "36" for the far endpoint. It has no arrival system.
            int n=Mathf.FloorToInt(length/15);
            for(int j=0;j<n;j++){
                float s=(j-(n-1)*.5f)*15,remain=half-(departure?s:Mathf.Abs(s));
                int index=departure?n-1-j:Mathf.Min(j,n-1-j);
                bool stop=remain<300 || (remain<900 && (index&1)==0);
                RunwayLamp(0,dir*s,stop?0xff3120:White,departure || s>=0?dir:-dir,
                           departure?1:stop?2:3);
            }
            n=Mathf.FloorToInt(length/60);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<n;j++)
                    RunwayLamp(t*(width*.5f+1.1f),dir*(j-(n-1)*.5f)*60,White,dir,departure?1:3);
                if(!departure)continue;
                for(int j=0;j<4;j++)
                    RunwayLamp(t*(width*.5f-1)*(j+.5f)/4,dir*(half-.4f),0xff3120,dir,1,.12f);
            }
        }

        void FrankfurtEnd(string id,int dir,float half,float width,bool north,int tone,bool lit){
            float Z(float s)=>dir*(s-half);
            float pad=FrankfurtPad(id);
            bool longTail=id=="25C" || id=="25L",west=id=="07C" || id=="07R";
            int colour=longTail?0xa19e92:id=="18"?0xa7a49b:0x636567;
            Patch(0,Z(-pad*.5f),60,pad,colour,-.012f);
            if(longTail || west){
                // 07C has wider chevrons than 07R. The two eastern tails
                // keep different numbers of repeats and different centre bands.
                float reach=id=="07R" || id=="25L"?15:22;
                if(id=="25C")Patch(0,Z(-182),15,214,0x858276,.002f);
                if(id=="25L" && near)for(int k=1;k<=4;k++)
                    Patch(0,Z(-120*k),55,1.6f,0x797770,.002f);
                Vector3 P(float x,float d)=>V(dir*x,.036f,Z(-d));
                for(float s=west?-9:14;s<pad-3;s+=30){
                    float a=Mathf.Max(0,-s),b=Mathf.Min(reach,pad-s-1.5f);
                    if(a>=b)continue;
                    int paint=longTail?0xe7cc7d:0xf2c55d;
                    m.Face(P(a,s+a),P(b,s+b),P(b,s+b+1.25f),P(a,s+a+1.25f),paint);
                    m.Face(P(-b,s+b),P(-a,s+a),P(-a,s+a+1.25f),P(-b,s+b+1.25f),paint);
                }
            }
            if(id=="36")return;
            float h=north?30:45;
            for(int t=-1;t<=1;t+=2)for(int j=0;j<(width>50?8:6);j++)
                Patch(t*(2.7f+j*3.6f),Z(6+h*.5f),1.8f,h,White);
            FrankfurtDigits(id,dir,half);
            if(id=="18"){
                Patch(0,Z(1),width-1,2,White);
                return;
            }

            // Leading edges and single touchdown bars in the DOP20 imagery.
            float aim=id=="07L"?346:id=="25R"?452:id=="07C"?414:
                      id=="25C"?458:id=="07R"?426:466;
            for(int t=-1;t<=1;t+=2){
                Patch(t*12,Z(aim+22.5f),6,45,White);
                if(near)for(int j=1;j<=6;j++){
                    float s=j*150;
                    if(s+22.5f>aim-1 && s<aim+46)continue;
                    Patch(t*10.5f,Z(s+11.25f),3,22.5f,White);
                }
            }
            FrankfurtWear(dir,half,north,width>50,tone);
            if(lit)FrankfurtLights(id,dir,half,width,pad);
        }

        void FrankfurtDigits(string id,int dir,float half){
            void Mark(char c,float x,float s){
                Vector3 Q(float u,float v)=>V(dir*(x+u),.036f,dir*(s+v-half));
                void Bar(float a,float b,float w,float d,float lean=0)=>
                    m.Face(Q(a,b),Q(a+lean,b+d),Q(a+lean+w,b+d),Q(a+w,b),White);
                if(c=='1'){Bar(3,0,1.6f,18);Bar(1.4f,13,1.6f,3,0);return;}
                if(c=='L'){Bar(0,0,6,3);Bar(0,3,1.6f,15);return;}
                Bar(0,15,6,3);
                if(c=='7'){Bar(.4f,0,1.6f,15,4);return;}
                if(c=='R'){
                    Bar(0,0,1.6f,15);Bar(1.6f,7.5f,4.4f,3);
                    Bar(4.4f,10.5f,1.6f,4.5f);Bar(4.4f,0,1.6f,7.5f,-2.5f);return;
                }
                Bar(0,0,6,3);
                if(c=='2'){
                    Bar(0,3,1.6f,2);Bar(0,5,1.6f,7,4.4f);
                    Bar(4.4f,12,1.6f,3);Bar(0,13,1.6f,2);return;
                }
                if(c=='C'){Bar(0,3,1.6f,12);Bar(4.4f,3,1.6f,2);Bar(4.4f,13,1.6f,2);return;}
                if(c=='0'){Bar(0,3,1.6f,12);Bar(4.4f,3,1.6f,12);return;}
                Bar(0,7.5f,6,3);Bar(0,10.5f,1.6f,4.5f);Bar(4.4f,3,1.6f,4.5f);
                if(c=='8'){Bar(0,3,1.6f,4.5f);Bar(4.4f,10.5f,1.6f,4.5f);}
                else Bar(0,3,1.6f,1.75f);
            }
            float start=id=="07L" || id=="25R"?48:63;
            if(id!="18"){Mark(id[2],-3,start);start+=30;}
            Mark(id[0],-8.5f,start);Mark(id[1],2.5f,start);
        }

        void FrankfurtWear(int dir,float half,bool north,bool centre,int slab){
            // The pale landing strip carries two conspicuous dark tracks
            // through the junctions with its darker threshold pavement.
            int n=near?(centre?5:8):1;
            for(int t=-1;t<=1;t+=2)for(int j=0;j<n;j++){
                float x=t*(j==0?4.6f:1.26f+j*.94f),w=j==0?4.53f:.17f+.063f*(j%3);
                float start=(north?113:152)+(j*37+t*16+17)%116;
                float a=start+(north?130:210),b=(centre?634:954)+(j*29+t*23)%110;
                int end=north?0xb5b5ad:slab;
                int rubber=centre?0x444549:north?0x35373a:0x383940;
                int ink=j==0?rubber:j%2==0?0x242629:0x303238;
                Vector3 Q(float u,float s)=>V(dir*(x+u*w),j==0?.012f:.017f,dir*(s-half));
                int index=m.V.Count;
                m.Face(Q(-.22f,start),Q(-1,a),Q(1,a),Q(.22f,start),ink);
                m.Face(Q(-1,a),Q(-.91f,b),Q(.91f,b),Q(1,a),ink);
                m.Face(Q(-.91f,b),Q(-.32f,b+240),Q(.32f,b+240),Q(.91f,b),ink);
                m.SetTint(index,slab);m.SetTint(index+3,slab);
                m.SetTint(index+9,j==0?end:rubber);m.SetTint(index+10,j==0?end:rubber);
            }
        }

        void FrankfurtLights(string id,int dir,float half,float width,float depth){
            const int red=0xff3120,green=0x64ff93;
            float Z(float s)=>dir*(s-half);
            void Light(float x,float s,int ink,int mode=1)=>
                RunwayLamp(dir*x,Z(s),ink,dir,mode,s< -depth-.5f?.82f:.145f);
            void Bar(float x,float s,int ink){
                if(near)for(int i=0;i<4;i++)Light(x+i-1.5f,s,ink);
                else Light(x,s,ink);
            }
            // Visual crossheads and posts. The same station survey that
            // adjusts each bar also raises the upper ends of these supports.
            void Rack(float x,float s,float span,bool sequence){
                float z=Z(s+(sequence?.4f:0));
                Box(span,sequence?1.22f:.38f,.52f,.72f,0x95755c,0,dir*x,z);
                for(int t=-1;t<=1;t+=2)
                    Box(.18f,.18f,-32,.52f,0x736e68,0,dir*x+t*span*.36f,z);
            }
            int count=width>50?20:16;
            for(int i=0;i<count;i++)Light((i-(count-1)*.5f)*(width-2)/(count-1),1.5f,green);
            for(int t=-1;t<=1;t+=2){
                Light(t*(width*.5f+11),1.5f,White,6);
                for(int j=0;j<4;j++)
                    RunwayLamp(t*(width*.5f-1)*(j+.5f)/4,Z(.4f),red,-dir,1,.12f);
                for(int j=1;j<=15;j++)Bar(t*11.5f,60*j,White);
            }
            // Nominal precision approach. The 07C and 07R axes cross the
            // independent runway 18 deck 659 and 621 m from the thresholds.
            // Leave its pavement and shoulders clear at both detail levels.
            for(int j=1;j<=30;j++){
                if((id=="07C" && j>=21 && j<=23) || (id=="07R" && j>=20 && j<=22))continue;
                float s=-30*j;
                if(near && s< -depth-.5f){
                    Rack(0,s,j==10?30.6f:j==5?18.6f:3.6f,j>10);
                    if(j<10)for(int t=-1;t<=1;t+=2)Rack(t*11.5f,s,3.6f,false);
                }
                Bar(0,s,White);
                if(j<10)for(int t=-1;t<=1;t+=2)Bar(t*11.5f,s,red);
                if(j==5 || j==10)for(int t=-1;t<=1;t+=2)
                    for(int k=0;k<(j==5?5:9);k++)Light(t*(3+1.5f*k),s,White);
                if(j>10)Light(0,s+.8f,White,40-j);
            }
        }
    }
}
