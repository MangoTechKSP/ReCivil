using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // FAA Chart Supplement Southwest, 24 Dec 2026, p.198 and airport diagram 00237.
        // Keep the catalogue's endpoints and offsets. Names omit the leading zero.
        internal static bool LosAngelesPair(string first,string last,float length,float width,float a,float b){
            bool reverse=first=="24L" || first=="24R" || first=="25L" || first=="25R";
            string west=reverse?last:first,east=reverse?first:last;
            bool Fits(float feet,float metres,float low,float high)=>
                Mathf.Abs(length-feet*BayFoot)<14 && Mathf.Abs(width-metres)<.2f &&
                Mathf.Abs((reverse?b:a)-low)<.1f && Mathf.Abs((reverse?a:b)-high)<.1f;
            return (west=="6L" && east=="24R" && Fits(8926,45.7f,0,0)) ||
                   (west=="6R" && east=="24L" && Fits(10885,45.7f,161.54f,243.84f)) ||
                   (west=="7L" && east=="25R" && Fits(12923,45.7f,252.98f,289.56f)) ||
                   (west=="7R" && east=="25L" && Fits(11095,61,0,0));
        }

        // FAA VGSI, 26 November 2026, with a second check on 24 December.
        // 06L has no station in either snapshot. Keep the flat-deck fallback.
        static PapiGuide LosAngelesGuide(string id){
            if(id=="6L")return default;
            float station=id=="6R"?390.45f:id=="7L" || id=="7R"?447.75f:
                id=="24L"?409.65f:id=="24R"?404.16f:id=="25L"?396.54f:408.43f;
            return new PapiGuide{Count=4,Side=id=="24L" || id=="25L"?'R':'L',Degrees=3,Station=station};
        }

        // Approximate visible blast protection from the 6 May 2024 NAIP frames.
        // 6L has a short plain paved lip. 25R ends against the service road.
        internal static float LosAngelesOverrun(string id)=>id=="6L"?27:id=="25R"?64:id=="24R"?94:122;

        void LosAngelesStrip(float length,float width,string low,string high,float a,float b,bool lit){
            float half=length*.5f,edge=width*.5f;
            bool wide=width>55,north=low=="6L" || high=="6L";
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,0xa5a298,0,56);
            if(near){
                for(float x=0;x<edge-1;x+=7.5f){
                    Patch(x,0,.072f,length,0x79766f,.006f);
                    if(x>0)Patch(-x,0,.072f,length,0x79766f,.006f);
                }
                for(float z=-half+8;z<half-.2f;z+=12)
                    Patch(0,z,width,.078f,0x827f78,.007f);
            }
            // The outer arrival runways have a dark centre between paler margins.
            // The northern band runs into 24R's threshold stripes.
            if(north || wide){
                float west=north?565:855,east=north?48:410;
                Patch(0,(low.Length==2?1:-1)*(west-east)*.5f,north?18.3f:22.8f,
                      length-west-east,north?0x57565a:0x5c5b5d,.009f,wide?55:57);
            }
            for(int side=-1;side<=1;side+=2){
                Patch(side*(edge+7.5f),0,15,length,wide?0x797770:0x88867f,0);
                Patch(side*(edge-.46f),0,.91f,length,White);
            }
            LosAngelesEnd(low,1,half,width,a,lit);
            LosAngelesEnd(high,-1,half,width,b,lit);
            BayCentreline(-half+a,half-b,low,high);
            if(lit)LosAngelesAxis(length,width,a,b);
        }

        void LosAngelesEnd(string id,int dir,float half,float width,float offset,bool lit){
            const float ft=BayFoot;
            float end=half-offset,edge=width*.5f,depth=LosAngelesOverrun(id);
            bool alsf=id=="24R" || id=="25L",wide=width>55;
            Vector3 P(float x,float z)=>V(dir*x*ft,.036f,dir*(z*ft-end));
            void Stroke(float x,float station,float w,float height,float shift=0){
                m.Face(P(x,station),P(x+shift,station+height),P(x+shift+w,station+height),P(x+w,station),White);
            }
            if(offset>0){
                void Head(float x,float z){
                    m.Face(P(x-9,z-45),P(x,z),P(x,z-18),P(x-6,z-45),White);
                    m.Face(P(x+6,z-45),P(x,z-18),P(x,z),P(x+9,z-45),White);
                }
                for(int i=-3;i<=3;i+=2)Head(i*width/(8*ft),-5);
                for(float station=-100;station-120>=-offset/ft;station-=200){
                    Head(0,station);
                    Stroke(-.75f,station-120,1.5f,75);
                }
            }
            Patch(0,dir*(5*ft-end),width-2,10*ft,White);
            for(int side=-1;side<=1;side+=2){
                for(int j=0;j<(wide?8:6);j++)Stroke(side*(8.625f+11.5f*j)-2.875f,20,5.75f,150);
                Stroke(side*(wide?51:46)-(wide?15:10),1020,wide?30:20,150);
                if(near)for(int k=1;k<=6;k++){
                    if(k==2)continue;
                    for(int j=0;j<3-(k-1)/2;j++)Stroke(side*(39+j*11)-3,k*500+20,6,75);
                }
            }

            // Stacked FAA letter and numeral strokes in feet. Single-digit
            // approaches carry a centred 6 or 7 without a preceding zero.
            Stroke(-10,210,5,60);
            if(id[id.Length-1]=='L')Stroke(-5,210,15,10);
            else{
                Stroke(-5,260,15,10);Stroke(-5,235,15,10);
                Stroke(5,245,5,15);Stroke(5,210,5,25,-5);
            }
            if(id[0]=='2'){
                Stroke(-27.5f,290,20,10);Stroke(-27.5f,300,5,7);Stroke(-27.5f,307,5,23,15);
                Stroke(-12.5f,330,5,10);Stroke(-27.5f,340,20,10);Stroke(-27.5f,334,5,6);
                if(id[1]=='4'){
                    Stroke(20,290,5,60);Stroke(7.5f,304,12.5f,10);Stroke(25,304,2.5f,10);
                    Stroke(7.5f,314,5,36,7.5f);
                }else{
                    Stroke(7.5f,340,20,10);Stroke(7.5f,322,5,18);
                    Stroke(7.5f,312,20,10);Stroke(22.5f,300,5,12);
                    Stroke(7.5f,290,20,10);Stroke(7.5f,300,5,5);
                }
            }else if(id[0]=='7'){
                Stroke(-10,340,20,10);Stroke(-10,290,5,50,15);
            }else{
                Stroke(-10,290,20,10);Stroke(-10,300,5,18);Stroke(5,300,5,18);
                Stroke(-10,318,20,10);Stroke(-10,328,5,6);
                m.Face(P(-10,334),P(7,350),P(10,350),P(-5,334),White);
            }
            LosAngelesPad(id,dir,half,width,depth);
            LosAngelesTracks(id,dir,end);
            if(!lit)return;

            // Use one reversible lens wherever the green row and physical
            // red end row coincide. Displaced bars have separate fittings.
            int count=alsf?(wide?59:49):(wide?23:18);
            for(int j=0;j<count;j++){
                float x=(j-(count-1)*.5f)*(alsf?5:10);
                float inset=(wide?100:75)-Mathf.Abs(x);
                bool reverse=offset==0 && inset>=0 && inset<=30 && inset%10==0;
                RunwayLamp(dir*x*ft,-dir*(end+5*ft),0x64ff93,dir,reverse?5:1);
            }
            if(offset>0)for(int t=-1;t<=1;t+=2)for(int j=0;j<4;j++)
                RunwayLamp(t*(edge+1.2f-10*j*ft),-dir*(half+5*ft),0xff3120,-dir,1);
            FaaApproach(-dir,end,alsf,(offset+depth+2)/ft);
            // The other two touchdown zones pair with MALSR, not ALSF-2.
            if(id=="6R" || id=="7L")for(int i=1;i<=30;i++)
                for(int side=-1;side<=1;side+=2)for(int j=0;j<3;j++)
                    RunwayLamp(side*(36+j*5)*ft,dir*(i*100*ft-end),White,dir,1,.145f);
            if(near)LosAngelesFrames(dir,end,offset+depth+2,alsf);
        }

        void LosAngelesPad(string id,int dir,float half,float width,float depth){
            bool shortPad=id=="25R",wide=width>55;
            int tone=id=="24R" || wide?0x585759:id=="7L" || id=="6R"?0xaca89e:0x8b8984;
            float edge=width*.5f+15;
            Patch(0,-dir*(half+depth*.5f),2*edge,depth,tone,0);
            if(id=="6L")return;
            Vector3 P(float x,float z)=>V(dir*x,.036f,-dir*(half+z));
            float pitch=(shortPad?50:100)*BayFoot;
            // Clip the outside points at the edge of the pad. The first
            // pair of tails reaches the runway before its apex is visible.
            for(float z=-pitch*.5f;z<depth-3;z+=pitch){
                float w=Mathf.Min(edge-1.1f,depth-z-1.5f),x=Mathf.Max(0,-z);
                m.Face(P(x,z+x),P(w,z+w),P(w,z+w+1.25f),P(x,z+x+1.25f),Yellow);
                m.Face(P(-w,z+w),P(-x,z+x),P(-x,z+x+1.25f),P(-w,z+w+1.25f),Yellow);
            }
            // Shoulder stripes visible outside 7R/25L. Leave the taxi entries open.
            if(wide && near)for(int t=-1;t<=1;t+=2){
                float length=id=="25L"?(t<0?345:770):520;
                for(float d=30;d<length;d+=100*BayFoot){
                    float x=t*(edge-14.6f),y=t*(edge-2);
                    Vector3 p=P(x,-d),q=P(y,12.6f-d),h=Vector3.forward*dir*.95f;
                    if(t>0)m.Face(p,p+h,q+h,q,Yellow);
                    else m.Face(q,q+h,p+h,p,Yellow);
                }
            }
        }

        void LosAngelesTracks(string id,int dir,float end){
            // Relative intensity and onset follow the 2024 approach views.
            // All distances here are metres into the landing direction.
            bool heavy=id=="24R" || id=="25L",light=id=="7L" || id=="24L";
            float first=id=="24R"?7:id=="25L"?128:id=="6R"?100:id=="24L"?15:
                        id=="6L"?143:id=="25R"?250:265;
            float length=id=="24L"?490:id=="7L"?720:heavy?1150:850;
            // Tint individual vertices to fade the rubber back into the slab.
            // Irregular, narrow tyre paths sit over a wider, softer deposit.
            int asphalt=id=="24R" || id=="6L"?0x57565a:0x5c5b5d;
            int baseInk=id=="24R"?asphalt:0xa5a298;
            int tail=heavy || id=="6L" || id=="7R"?asphalt:0xa5a298;
            void Track(float x,float w,float a,float d,float shift,float y,int ink,int start,int finish){
                Vector3 P(float dx,float dz)=>V(dir*(x+dx),y,dir*(a+dz-end));
                var p=P(-w*.31f,0);var q=P(w*.31f,0);
                var r=P(-w*.5f,d*.17f);var s=P(w*.5f,d*.17f);
                var t=P(shift-w*.42f,d*.69f);var u=P(shift+w*.42f,d*.69f);
                var v=P(shift-w*.27f,d);var h=P(shift+w*.27f,d);
                int index=m.V.Count;
                m.Face(p,r,s,q,ink);m.Face(r,t,u,s,ink);m.Face(t,v,h,u,ink);
                m.SetTint(index,start);m.SetTint(index+3,start);
                m.SetTint(index+9,finish);m.SetTint(index+10,finish);
            }
            int deposit=heavy?0x595859:light?0x938f88:0x7b7976;
            Track(0,heavy?22:18,first,length,-.18f,.012f,deposit,baseInk,tail);
            if(!near)return;
            for(int t=-1;t<=1;t+=2){
                int core=heavy?0x44444a:light?0x88857f:0x605f60;
                Track(t*4.1f,heavy?7.5f:5.2f,first+34+t*17,length-89,t*.36f,.016f,core,baseInk,tail);
                for(int j=0;j<(light?3:7);j++){
                    float start=first+32+(j*49+83+t*27)%127;
                    int ink=j%2==0?(heavy?0x37373d:light?0x787773:0x48494d):
                                   (heavy?0x4d4e51:light?0x8c8a83:0x656565);
                    Track(t*(1.5f+j*1.14f),.26f+.16f*(j%3),start,length*(.37f+j*.047f),
                          t*(j%2==0?.28f:-.34f),.021f,ink,deposit,core);
                }
            }
        }

        void LosAngelesAxis(float length,float width,float a,float b){
            const float ft=BayFoot;
            const int red=0xff3120,amber=0xffc555;
            float half=length/2,span=length+10*ft;
            int gaps=Mathf.CeilToInt(span/(200*ft));
            // Keep the two red edge rows clear of the displaced green bars.
            if(Mathf.Abs(Mathf.Max(a,b)-243.84f)<.1f)gaps+=3;
            for(int j=1;j<gaps;j++){
                float start=j*span/gaps-5*ft,finish=length-start;
                bool displaced=start<a || finish<b,caution=Mathf.Min(start,finish)<2000*ft;
                int ink=displaced?red:caution?amber:White;
                int dir=start<finish?-1:1;
                for(int side=-1;side<=1;side+=2)
                    RunwayLamp(side*(width*.5f+1.2f),start-half,ink,displaced?-dir:dir,displaced?4:caution?2:3);
            }
            // The physical end governs the red rollout interval, while
            // approach lighting takes priority before each displaced bar.
            int count=Mathf.FloorToInt(length/(50*ft));
            for(int j=0;j<count;j++){
                float z=(j-(count-1)*.5f)*50*ft,d=half-Mathf.Abs(z);
                bool blank=d<(z<0?a:b);
                bool stop=d<1000*ft || (d<3000*ft && (Mathf.Min(j,count-1-j)&1)!=0);
                RunwayLamp(0,z,stop?red:White,z>0?1:-1,blank?1:stop?2:3);
            }
        }

        void LosAngelesFrames(int dir,float end,float clear,bool alsf,float baseY=-2,bool alignment=true){
            // Low frangible frames only beyond the paved overrun. These are
            // visual supports at the local runway datum, with no colliders.
            void Rack(float x,float z,float span){
                Box(span,.32f,.52f,.72f,0x95755c,0,x,z);
                int count=span>1?2:1;
                for(int j=0;j<count;j++)
                    Box(.14f,.16f,baseY,.52f,0x736e68,0,x+(2*j+1-count)*span*.37f,z);
            }
            for(int j=alsf?1:2;j<=(alignment?24:14);j+=alsf?1:2){
                float d=j*100*BayFoot;
                if(d<clear)continue;
                float z=-dir*(end+d);
                if(alsf){
                    Rack(0,z,j==10?31:j==5?18.3f:4.65f);
                    if(j>=10)Rack(0,z-dir*.762f,.56f);
                    else for(int t=-1;t<=1;t+=2)Rack(t*41*BayFoot,z,3.6f);
                }else Rack(0,z,j==10?20.7f:j<=14?3.6f:.56f);
            }
        }
    }
}
