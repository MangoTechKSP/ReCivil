using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // Hong Kong CAD AD 2.12–14 and ADC-1/3. Match the three surveyed
        // pairs, including the projected offsets on the older centre deck.
        static bool HongKongPair(string low,string high,float length,float a,float b){
            if(low=="07L" && high=="25R")return Mathf.Abs(length-3798)<6 &&
                Mathf.Abs(a-174)<.5f && Mathf.Abs(b-174)<.5f;
            if(low=="07R" && high=="25L")return Mathf.Abs(length-3793)<8 &&
                Mathf.Abs(a-160)<.5f && b==0;
            return low=="07C" && high=="25C" && Mathf.Abs(length-3809)<4 &&
                Mathf.Abs(a-329.47f)<.5f && Mathf.Abs(b-449.75f)<.5f;
        }

        // Same flat-deck eye-height conversion as the catalogue generator.
        static PapiGuide HongKongGuide(string id){
            return new PapiGuide{Count=4,Side=id=="07C"?'L':'B',Degrees=id=="25R"?3.1f:3,
                Station=id=="07L"?387.61f:id=="25R"?374.38f:
                        id=="07R"?423.95f:id=="25L"?462.13f:430.72f};
        }

        // The centre thresholds are 3033 m apart on WGS84. A 3629 m LDA
        // places each outer painted end 596 m past the opposite threshold.
        // The four other ends have separate blast pads. No extra collider.
        internal static float HongKongPad(string id,float shift)=>id[2]=='C'?596-shift:300;

        void HongKongStrip(float length,float width,string low,string high,float a,float b,bool lit){
            bool normal=low[0]=='0';
            int dir=normal?1:-1;
            string first=normal?low:high,last=normal?high:low;
            float start=normal?a:b,stop=normal?b:a,half=length*.5f;
            bool centre=first=="07C",north=first=="07L";
            int road=north?0x434d53:centre?0x50585b:0x6a6b69;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,road,0,55);
            for(int t=-1;t<=1;t+=2){
                Patch(t*35,0,10,length,centre?0x656864:0x52575a,-.012f);
                Patch(t*29.55f,dir*(start-stop)*.5f,.9f,length-start-stop,White);
                if(near)for(int i=1;i<=3;i++)Patch(t*i*6,0,.065f,length,0x393f41,.004f);
            }
            float axis=length-start-stop-200;
            int spans=Mathf.RoundToInt(axis/50);
            for(int i=0;i<=spans;i++){
                float z=100+i*(axis/spans);
                bool worn=near && Mathf.Min(z,length-start-stop-z)>315 &&
                                  Mathf.Min(z,length-start-stop-z)<985;
                Patch(0,dir*(start+z-half),.9f,30,worn?0xa9aeae:White);
            }
            HongKongEnd(first,dir,half,start,lit,road);
            HongKongEnd(last,-dir,half,stop,lit,road);
            if(lit)HongKongRoll(first,dir,length,start,stop);
        }

        void HongKongEnd(string id,int dir,float half,float shift,bool lit,int road){
            float threshold=half-shift;
            bool centre=id[2]=='C',south=id=="07R" || id=="25L";
            float paved=centre?596:id=="25R"?344:shift;
            float Z(float d)=>dir*(d-threshold);
            if(paved>shift)Patch(0,Z(-(paved+shift)*.5f),60,paved-shift,road,0);
            if(!centre){
                float pad=HongKongPad(id,shift)-(paved-shift);
                if(id=="25R")for(int t=-1;t<=1;t+=2)
                    Patch(t*52.5f,Z(-(paved+shift)*.5f),45,paved-shift,0x535d60,-.012f);
                float middle=Z(-paved-pad*.5f);
                Patch(0,middle,150,pad,south?0x797975:0x535d60,-.012f);
                if(near)for(int t=-1;t<=1;t+=2)
                    Patch(t*52.5f,middle,45,pad,south?0x84827d:0x586265,-.007f);
                // Truncate the first and last chevrons at the photograph's
                // pavement limits. Point the yellow arms towards the runway.
                Vector3 Q(float x,float d)=>V(dir*x,.036f,Z(-paved-d));
                for(float d=-15;d<pad-5;d+=30){
                    float a=Mathf.Max(0,-d),b=Mathf.Min(22.5f,pad-d-1.2f);
                    if(b<=a)continue;
                    m.Face(Q(a,d+a),Q(b,d+b),Q(b,d+b+1.2f),Q(a,d+a+1.2f),Yellow);
                    m.Face(Q(-b,d+b),Q(-a,d+a),Q(-a,d+a+1.2f),Q(-b,d+b+1.2f),Yellow);
                }
            }
            // The 25R photograph shows white arrows farther back than its
            // declared threshold displacement. Keep the end lights at the AIP end.
            for(float tip=-15;tip-10>=-paved;tip-=50){
                Vector3 A(float x,float d)=>V(dir*x,.036f,Z(tip+d));
                m.Face(A(-2.25f,-10),A(0,0),A(-.24f,-6),A(-1.15f,-10),White);
                m.Tri(A(-.24f,-6),A(0,0),A(.24f,-6),White);
                m.Face(A(1.15f,-10),A(.24f,-6),A(0,0),A(2.25f,-10),White);
                float tail=Mathf.Max(-paved,tip-30);
                Patch(0,Z((tail+tip-6)*.5f),.48f,tip-6-tail,White);
            }
            if(paved>0)for(int t=-1;t<=1;t+=2)
                Patch(t*29.80f,Z(-paved*.5f),.18f,paved,Yellow,.029f);
            // An undisturbed transverse stripe is visible at 25L as well.
            Patch(0,Z(shift==0?1:-1),shift==0?58.2f:60,2,White);
            float aim=south?400:id=="25R"?408:423;
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<8;j++)Patch(t*(2.55f+3.4f*j),Z(21),1.7f,30,White);
                Patch(t*14,Z(aim+30),10,60,White);
                if(near)for(int j=1;j<=6;j++){
                    if(j==3)continue;
                    int rows=j<=2?3:j==4?2:1;
                    for(int k=0;k<rows;k++)Patch(t*(rows==1?10.5f:9.9f+3.6f*k),
                        Z(150*j+11.25f),rows==1?3:1.8f,22.5f,j>=4?0xb1b2ab:White);
                }
            }
            HongKongID(id,dir,threshold);
            if(near)HongKongWear(dir,threshold,south,centre);
            if(lit)HongKongApproach(id,dir,threshold,shift);
        }

        // HKIA uses compact designators. A 9 m suffix precedes the digits.
        // Both the lateral and longitudinal axes reverse at the opposite end.
        void HongKongID(string id,int dir,float threshold){
            void Glyph(char code,float left,float station){
                Vector3 Q(float x,float z)=>V(dir*(left+x),.036f,dir*(station+z-threshold));
                void Bar(float x,float z,float w,float depth,float lean=0)=>
                    m.Face(Q(x,z),Q(x+lean,z+depth),Q(x+w+lean,z+depth),Q(x+w,z),White);
                switch(code){
                case '0':
                    Bar(0,0,3,1.5f);Bar(0,7.5f,3,1.5f);
                    Bar(0,1.5f,.8f,6);Bar(2.2f,1.5f,.8f,6);break;
                case '2':
                    Bar(0,0,3,1.5f);Bar(0,1.5f,.8f,1.1f);Bar(0,2.6f,.8f,3.4f,2.2f);
                    Bar(2.2f,6,.8f,1.5f);Bar(0,7.5f,3,1.5f);Bar(0,6.6f,.8f,.9f);break;
                case '5':
                    Bar(0,0,3,1.5f);Bar(2.2f,1.5f,.8f,3.3f);Bar(0,4.8f,3,1.5f);
                    Bar(0,6.3f,.8f,1.2f);Bar(0,7.5f,3,1.5f);break;
                case '7':
                    Bar(.4f,0,.8f,7.5f,1.8f);Bar(0,7.5f,3,1.5f);break;
                case 'L':
                    Bar(0,0,3,1.5f);Bar(0,1.5f,.8f,7.5f);break;
                case 'C':
                    Bar(0,0,3,1.5f);Bar(0,7.5f,3,1.5f);Bar(0,1.5f,.8f,6);
                    Bar(2.2f,1.5f,.8f,.85f);Bar(2.2f,6.65f,.8f,.85f);break;
                case 'R':
                    Bar(0,0,.8f,3.7f);Bar(2.2f,0,.8f,3.7f,-.8f);Bar(0,3.7f,3,1.5f);
                    Bar(0,5.2f,.8f,2.3f);Bar(2.2f,5.2f,.8f,2.3f);Bar(0,7.5f,3,1.5f);break;
                }
            }
            Glyph(id[2],-1.5f,48);
            Glyph(id[0],-4,63);Glyph(id[1],1,63);
        }

        void HongKongWear(int dir,float threshold,bool south,bool centre){
            // Different construction ages on the north, centre and south strips.
            // Taper each rubber streak instead of drawing a solid black rectangle.
            void Mark(float x,float a,float length,float half,float h,int shade){
                Vector3 Q(float dx,float s)=>V(dir*(x+dx),h,dir*(a+s*length-threshold));
                Vector3 p=Q(-half,.25f),q=Q(half,.25f),r=Q(-half*.83f,.65f),s0=Q(half*.83f,.65f);
                m.Tri(Q(0,0),p,q,shade);
                m.Face(p,r,s0,q,shade);
                m.Tri(r,Q(.07f,1),s0,shade);
            }
            int grey=south?0x555557:centre?0x41494b:0x30383b;
            Mark(0,35,1110,10,.009f,grey);
            for(int t=-1;t<=1;t+=2){
                Mark(t*5.8f,142,915,2.9f,.012f,south?0x444546:centre?0x343a3f:0x252b30);
                for(int i=0;i<6;i++)Mark(t*(3.56f+i*.77f),154+(i*119+t*21)%186,
                    708+(i*49)%155,.14f+(i%3)*.038f,.015f,south?0x303335:0x202426);
            }
        }

        // All stations in the Hong Kong lighting table start at the respective
        // TORA. On C the first 425 m of the visual strip are for the opposite
        // rollout only. Bind both bearings to the common directional aperture.
        void HongKongRoll(string first,int dir,float length,float a,float b){
            const int red=0xff3120,amber=0xffc555;
            bool north=first=="07L",centre=first=="07C";
            float left=centre?596-a:0,right=centre?596-b:0;
            float span=length+left+right,origin=-length*.5f-left;
            float gate=centre?425:0;
            float Z(float s)=>dir*(origin+s);
            float pitch=first=="07R"?30:15;
            int count=Mathf.RoundToInt(span/pitch);
            for(int i=0;i<count;i++){
                float s=span*.5f+(i-(count-1)*.5f)*pitch,d=Mathf.Min(s,span-s);
                bool closed=d<gate;
                bool danger=d<(north?309:300) ||
                    (d<(north?909:900) && (Mathf.Min(i,count-1-i)&1)==0);
                RunwayLamp(0,Z(s),danger?red:White,s<span*.5f?-dir:dir,closed?1:danger?2:3);
            }
            // Give the 58–60 m layouts one additional interval. Keep the
            // nominal 60 m on the south and absorb the excess at its ends.
            count=Mathf.CeilToInt(span/60);
            pitch=first=="07R"?60:span/count;
            for(int i=0;i<count;i++){
                float s=span*.5f+(i-(count-1)*.5f)*pitch,d=Mathf.Min(s,span-s);
                int inbound=s<span*.5f?dir:-dir;
                float limit=north?176:centre?180:s<span*.5f?160:0;
                bool displaced=d<gate+limit && d>=gate;
                bool amberEnd=d<(north?654:600);
                for(int t=-1;t<=1;t+=2)
                    RunwayLamp(t*30.6f,Z(s),displaced?red:amberEnd?amber:White,
                        displaced?inbound:-inbound,d<gate?1:displaced?4:amberEnd?2:3);
            }
            // The 18 RETIL groups follow the magenta station symbols on
            // ADC-3. First triplet stations are rounded to the nearest 5 m.
            void Exit(int bearing,int side,float at){
                for(int step=0;step<3;step++)for(int j=1;j<=3-step;j++)
                    RunwayLamp(dir*side*j*2,Z(at+bearing*step*100),amber,dir*bearing,1);
            }
            if(north){
                Exit(1,1,1620);Exit(1,1,2020);Exit(1,1,2420);
                Exit(-1,1,1375);Exit(-1,1,1775);Exit(-1,1,2175);
            }else if(centre){
                Exit(1,1,1990);Exit(1,1,2460);Exit(1,1,2930);
                Exit(1,-1,2045);Exit(1,-1,2445);
                Exit(-1,1,1475);Exit(-1,1,1945);Exit(-1,1,2415);
                Exit(-1,-1,1775);Exit(-1,-1,2230);
            }else{
                Exit(1,1,2145);Exit(-1,1,1820);
            }
        }

        void HongKongApproach(string id,int dir,float threshold,float shift){
            const int green=0x64ff93,red=0xff3120;
            float Z(float distance)=>-dir*(threshold+distance);
            bool centre=id[2]=='C';
            float end=centre?596:shift;
            for(int j=0;j<20;j++){
                float x=(j-9.5f)*3;
                RunwayLamp(x,Z(-1),green,dir,end==0?5:1);
                if(end>0)RunwayLamp(x,Z(end-.7f),red,-dir,1);
            }
            for(int t=-1;t<=1;t+=2)for(int j=0;j<5;j++)
                RunwayLamp(t*(32+1.35f*j),Z(-1),green,dir,1);
            // The lighting plan shows the inner fittings on 25R too.
            // Its declared operational category remains CAT I (AD 2.14 note 1).
            float shore=centre?0:id=="25L"?780:600;
            void Bar(float x,float d,int ink,int n,float h){
                // On the displacement, a single centre aperture would lie
                // on top of the runway centreline lamp. Keep its inner pair.
                if(!near)n=x==0 && d<=end?2:1;
                for(int i=0;i<n;i++)RunwayLamp(x+(i-(n-1)*.5f)*1.5f,Z(d),ink,dir,1,h);
            }
            for(int j=1;j<=30;j++){
                float d=30*j;
                bool offshore=shore>0 && d>=shore;
                float h=offshore?.88f:.14f;
                for(int t=-1;t<=1;t+=2){
                    Bar(t*10.5f,-d,White,3,.113f);
                    if(j<10)Bar(t*10.5f,d,red,3,h);
                    int cross=j==5?4:j==10?9:0;
                    for(int k=0;k<cross;k++)RunwayLamp(t*(3.8f+1.5f*k),Z(d),White,dir,1,h);
                }
                Bar(0,d,White,4,h);
                if(j>=10){
                    // Twenty-one 30 m stations including 900 and 300. Mode 31
                    // supplies the intermediate 0.14-cycle phase between the
                    // existing 0.12 and 0.16 steps, with no change to the shader.
                    int step=30-j,mode=step<4?10+step:step==4?31:9+step;
                    RunwayLamp(0,Z(d-.8f),White,dir,mode,h);
                }
            }
            if(shore>0)HongKongPier(dir,threshold,shore);
        }

        // A narrow walkway with discrete service platforms and a pair of
        // piles at each bar. The shorter 25L trestle starts past the roads.
        void HongKongPier(int dir,float threshold,float shore){
            float Z(float d)=>-dir*(threshold+d);
            const int light=0xb7b9b4,steel=0x59616a;
            float mid=Z((900+shore)*.5f),span=900-shore+5;
            Box(1.7f,span,-.4f,.21f,steel,0,0,mid);
            if(near)for(int t=-1;t<=1;t+=2)
                Box(.125f,span,.21f,.59f,light,0,t*.76f,mid);
            for(float d=shore;d<=900;d+=30){
                float z=Z(d);
                if(near || d==900 || d==shore)Box(6.5f,3.5f,.21f,.68f,light,0,0,z);
                if(!near)continue;
                for(int t=-1;t<=1;t+=2){
                    Box(.66f,.66f,-23,.21f,steel,0,t*2.15f,z);
                    Box(.18f,3.5f,.68f,.86f,0xdcab56,0,t*3.15f,z);
                }
            }
        }
    }
}
