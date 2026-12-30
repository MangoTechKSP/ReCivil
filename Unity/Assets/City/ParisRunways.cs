using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // SIA France LFPG AD 2.12-14, ADC 01 and IGN orthophotography.
        // Guard the actual exported records, including the historical CON
        // classification of 08R. The current AIP lists bituminous surfacing.
        static bool ParisPair(string a,string b,float length,float width,float start,float stop,bool concrete){
            if(start!=0)return false;
            if(!concrete && Mathf.Abs(width-45.1f)<.1f && Mathf.Abs(stop-600.15f)<.1f)
                return (a=="08L" && b=="26R" && Mathf.Abs(length-4204.63f)<1) ||
                       (a=="09R" && b=="27L" && Mathf.Abs(length-4187.33f)<1);
            if(Mathf.Abs(width-60)>=.1f || stop!=0)return false;
            if(concrete)return a=="08R" && b=="26L" && Mathf.Abs(length-2691.92f)<1;
            return a=="09L" && b=="27R" && Mathf.Abs(length-2692.40f)<1;
        }

        // ADC 01 locates the banks on the south side of the 08/26 pair
        // and north of 09/27. Convert MEHT to this model's level deck.
        static PapiGuide ParisGuide(string id)=>new PapiGuide{
            Count=4,Degrees=3,Side=id[1]=='8' || id[1]=='7'?'R':'L',
            Station=id=="08L" || id=="26R" || id=="27L"?391.92f:373.45f
        };

        // The source 26R endpoint is about 75 m beyond today's end. The
        // displaced threshold itself projects to within 2 m of its record.
        static float ParisInset(string id)=>id=="26R"?74.15f:0;
        internal static float ParisPad(string id)=>id=="26R"?60:id=="27L"?66:
            id=="09R"?60:id=="27R"?68:150;

        void ParisStrip(float length,float width,string low,string high,float a,float b,bool lit){
            float half=length*.5f,west=ParisInset(low),east=ParisInset(high);
            float start=-half+west,finish=half-east,span=finish-start;
            bool outer=width>50,south=low[1]=='8' || low[1]=='6';
            int tone=outer?(south?0x696d6d:0x626669):south?0x565a5d:0x5e6265;
            // The 7.5 m or 15 m shoulders make both runway classes 75 m overall.
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,(start+finish)*.5f,width,span,tone,0);
            for(int t=-1;t<=1;t+=2){
                float w=(75-width)*.5f;
                Patch(t*(37.5f-w*.5f),(start+finish)*.5f,w,span,0x747777,-.012f);
                Patch(t*(width*.5f-.45f),(start+finish)*.5f,.9f,span,White);
                if(near)for(int j=1;j<(outer?2:4);j++)
                    Patch(t*(width*.5f+3.75f*j),(start+finish)*.5f,.08f,span,0x5e6262,-.005f);
            }
            // The southern doublet has a longer gap after each designation.
            float first=south?126:108,run=length-a-b-first*2-30;
            int n=Mathf.RoundToInt(run/60);
            for(int j=0;j<=n;j++){
                float s=first+15+run*j/n;
                float edge=Mathf.Min(s,length-a-b-s);
                int paint=!near || edge<230 || edge>1100?White:
                    outer?(edge<390?0xaeaeab:0x838787):0xb8b8b2;
                Patch(0,-half+a+s,.9f,30,paint);
            }
            ParisEnd(low,1,half,a,width,lit,tone);
            ParisEnd(high,-1,half,b,width,lit,tone);
            if(lit)ParisAxis(start,finish,width,a-west,b-east);
        }

        void ParisEnd(string id,int dir,float half,float offset,float width,bool lit,int tone){
            float limit=half-offset,inset=ParisInset(id),displaced=offset-inset;
            float Z(float s)=>dir*(s-limit);
            Vector3 P(float x,float s)=>V(dir*x,.036f,Z(s));
            bool outer=width>50;
            int count=outer?8:6;
            for(int t=-1;t<=1;t+=2){
                for(int i=0;i<count;i++)Patch(t*(2.7f+3.6f*i),Z(21),1.8f,30,White);
                // Painted stations measured in orthophoto, independently of
                // the level-deck optical reference on these sloping runways.
                float aim=id=="08L"?422:id=="26R"?419:id=="09R"?405:id=="27L"?460:
                          id=="09L"?376:id=="27R"?455:id=="08R"?408:411;
                Patch(t*13.5f,Z(aim+22.5f),9,45,White);
                if(!near)continue;
                for(int j=1;j<=6;j++){
                    if(j==3)continue;
                    int k=j<3?3:j==4?2:1;
                    for(int i=0;i<k;i++)Patch(t*(9.9f+3.3f*i),Z(j*150+11.25f),1.8f,22.5f,
                        outer && j>3?0xc4c4be:White);
                }
            }
            ParisDigits(id,dir,limit);
            if(near)ParisWear(dir,limit,outer,tone);
            if(displaced>0){
                Patch(0,Z(1),width-1,2,White);
                int heads=id=="26R"?8:10;
                for(int i=0;i<heads;i++){
                    float s=-25-60*i;
                    m.Face(P(-2.1f,s-10),P(0,s),P(0,s-4),P(-1.25f,s-10),White);
                    m.Face(P(1.25f,s-10),P(0,s-4),P(0,s),P(2.1f,s-10),White);
                    Patch(0,Z(s-17.5f),.42f,25,White);
                }
                if(near && id=="27L")Patch(0,Z(-displaced+135),width-1,270,0x484d50,.007f);
            }
            float depth=ParisPad(id)+inset;
            // No declared stopways. The varying paved tails and the chevron
            // counts are visual features, separate from the runway collider.
            float pad=id=="08L"?width:id=="26R"?60:75;
            Patch(0,Z(-displaced-depth*.5f),pad,depth,0x676b6d,-.012f);
            if(id=="08R" || id=="26L" || id=="09R"){
                float pale=id=="09R"?30:90;
                Patch(0,Z(-displaced-depth+pale*.5f),width,pale,0x949694,.003f);
                if(id!="09R")Patch(0,Z(-39),75,42,0x4b5054,.003f);
            }
            if(id=="26R")for(int t=-1;t<=1;t+=2)
                Patch(t*15.6f,Z(-displaced+.45f),12,.9f,White);
            if(id!="09R" && id!="27L"){
                // IGN shows a partial chevron against the threshold edge,
                // narrow marks on 09L/27R and three faded arrows beyond 26R.
                float reach=id=="08L" || id=="26R"?22:id=="09L" || id=="27R"?14:29;
                for(float s=id=="26R"?50:-8;s<depth-2;s+=30){
                    float a=Mathf.Max(0,1.3f-s),x=Mathf.Min(reach,depth-s-1.25f);
                    if(x<=a)continue;
                    float z=-displaced-s;
                    int colour=id=="26R" || id=="08R" || id=="26L"?0xd4bf83:0xe7c367;
                    m.Face(P(-x,z-x),P(-a,z-a),P(-a,z-a-1.2f),P(-x,z-x-1.2f),colour);
                    m.Face(P(x,z-x-1.2f),P(a,z-a-1.2f),P(a,z-a),P(x,z-x),colour);
                }
            }
            if(lit)ParisLights(dir,limit,width,displaced,depth);
        }

        void ParisDigits(string id,int dir,float limit){
            void Glyph(char code,float left,float station){
                Vector3 P(float x,float z)=>V(dir*(left+x),.036f,dir*(station+z-limit));
                void Band(float x,float z,float w,float h,float lean=0)=>
                    m.Face(P(x,z),P(x+lean,z+h),P(x+lean+w,z+h),P(x+w,z),White);
                if(code=='L'){Band(0,0,6,3);Band(0,3,1.6f,15);return;}
                if(code=='R'){
                    Band(0,0,1.6f,7.4f);Band(4.4f,0,1.6f,7.4f,-1.75f);
                    Band(0,7.4f,6,3);Band(0,10.4f,1.6f,4.6f);Band(4.4f,10.4f,1.6f,4.6f);Band(0,15,6,3);return;
                }
                if(code!='6')Band(0,15,6,3);
                if(code=='7'){Band(.4f,0,1.6f,15,4);return;}
                if(code=='2'){
                    Band(0,0,6,3);Band(0,3,1.6f,2);Band(0,5,1.6f,7,4.4f);
                    Band(4.4f,12,1.6f,3);Band(0,13.2f,1.6f,1.8f);return;
                }
                if(code=='0'){Band(0,0,6,3);Band(0,3,1.6f,12);Band(4.4f,3,1.6f,12);return;}
                Band(0,7.5f,6,3);
                if(code!='9'){Band(0,0,6,3);Band(0,3,1.6f,4.5f);Band(4.4f,3,1.6f,4.5f);}
                else{Band(.8f,0,1.6f,5,3.6f);Band(4.4f,5,1.6f,2.5f);}
                if(code=='6'){
                    Band(0,10.5f,1.6f,2.5f);Band(0,13,1.6f,5,3.6f);
                }else{Band(0,10.5f,1.6f,4.5f);Band(4.4f,10.5f,1.6f,4.5f);}
            }
            Glyph(id[2],-3,48);Glyph(id[0],-8.5f,78);Glyph(id[1],2.5f,78);
        }

        void ParisWear(int dir,float limit,bool outer,int tone){
            // The terminal-side departure runways are much lighter than the
            // two short landing runways in the IGN orthophotos.
            for(int t=-1;t<=1;t+=2)for(int j=0;j<10;j++){
                float x=t*(1.05f+.79f*j),w=.29f+.05f*(j%3);
                float a=150+(j*83+t*21)%159,b=354+(j*23)%93;
                float c=(outer?891:650)+(j*29+t*17)%112,d=c+(outer?290:205);
                int ink=outer?(j%3==0?0x282c30:0x313539):j%3==1?0x404347:0x484b4d;
                Vector3 P(float u,float s)=>V(dir*(x+u),.014f,dir*(s-limit));
                int k=m.V.Count;
                m.Face(P(-w*.26f,a),P(-w,b),P(w,b),P(w*.26f,a),ink);
                m.Face(P(-w,b),P(-w*.91f,c),P(w*.91f,c),P(w,b),ink);
                m.Face(P(-w*.91f,c),P(-w*.31f,d),P(w*.31f,d),P(w*.91f,c),ink);
                m.SetTint(k,tone);m.SetTint(k+3,tone);m.SetTint(k+9,tone);m.SetTint(k+10,tone);
            }
        }

        void ParisAxis(float start,float finish,float width,float a,float b){
            const int red=0xff3120,amber=0xffc555;
            float span=finish-start;
            for(int line=0;line<2;line++){
                int pitch=line==0?15:60,n=Mathf.FloorToInt(span/pitch);
                for(int i=0;i<n;i++){
                    float z=(start+finish)*.5f+(i-(n-1)*.5f)*pitch;
                    int dir=z>(start+finish)*.5f?1:-1;
                    float remaining=Mathf.Min(z-start,finish-z),shift=dir>0?b:a;
                    if(line==0){
                        bool caution=remaining<300 || (remaining<900 && (Mathf.Min(i,n-1-i)&1)==0);
                        RunwayLamp(0,z,caution?red:White,dir,remaining<shift?1:caution?2:3);
                    }else for(int t=-1;t<=1;t+=2){
                        float x=t*(width*.5f+1.1f);
                        // AD 2.14 specifies 600 m of red inbound at both
                        // displaced ends, even though 26R's DTHR is 526 m.
                        if(shift>0 && remaining<600)RunwayLamp(x,z,red,-dir,4);
                        else RunwayLamp(x,z,remaining<600?amber:White,dir,remaining<600?2:3);
                    }
                }
            }
        }

        void ParisLights(int dir,float limit,float width,float shift,float depth){
            const int red=0xff3120,green=0x64ff93;
            float Z(float s)=>dir*(s-limit);
            // LFPG AD 20.3.2.1.2, segregated parallel operation. The inner
            // approach system and touchdown lights are off. AD 2.14 lists
            // threshold identifiers with the approach, separate from green
            // runway thresholds. Retain the installed hardware and its UVs.
            void Light(float x,float s,int ink,int mode=1,bool runway=false)=>
                RunwayLamp(dir*x,Z(s),ink,dir,mode,s< -shift-depth?.82f:.145f,width>50 || runway);
            void Bar(float x,float s,int ink){
                if(near)for(int i=0;i<4;i++)Light(x+i-1.5f,s,ink);
                else Light(x,s,ink);
            }
            int count=width>50?20:16;
            for(int j=0;j<count;j++)Light((j-(count-1)*.5f)*(width-2)/(count-1),1.5f,green,runway:true);
            for(int t=-1;t<=1;t+=2){
                Light(t*(width*.5f+11),1.5f,White,6);
                for(int j=0;j<4;j++)
                    RunwayLamp(t*(width*.5f-1)*(j+.5f)/4,Z(.4f-shift),red,-dir,1,.12f);
                for(int j=1;j<=15;j++)Bar(t*11.5f,60*j,White);
            }
            // Distance-coded CAT III, reinforced inner 300 m. Only the
            // long pair has published sequenced flashes over the first 600 m.
            for(int j=1;j<=30;j++){
                float s=-30*j;
                if(j<10){
                    Bar(0,s,White);
                    for(int t=-1;t<=1;t+=2)Bar(t*11.5f,s,red);
                }else{
                    int n=j<=20?2:3;
                    for(int i=0;i<n;i++)Light((i-(n-1)*.5f)*1.5f,s,White);
                }
                if(j%5==0 && j<30)for(int t=-1;t<=1;t+=2){
                    int n=j==5?5:j/5+4;
                    float reach=j==5?9:7.5f+j*.75f;
                    for(int i=0;i<n;i++)Light(t*(3+i*(reach-3)/(n-1)),s,White);
                }
                if(width<50 && j>10)Light(0,s+.8f,White,40-j);
            }
        }
    }
}
