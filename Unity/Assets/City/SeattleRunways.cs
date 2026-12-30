using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // KSEA, FAA NW Chart Supplement p.267, 24 Dec 2026. Each lane has
        // grooved concrete and full declared distances despite the PAV tag.
        static bool SeattlePair(string a,string b,float length){
            return (a=="16L" && b=="34R" && Mathf.Abs(length-3625)<4) ||
                   (a=="16C" && b=="34C" && Mathf.Abs(length-2869)<4) ||
                   (a=="16R" && b=="34L" && Mathf.Abs(length-2591)<4);
        }

        // FAA AD 2.12 threshold elevations (ft). Only the approved layouts
        // reach this point. This is a signed endpoint difference, not a profile.
        internal static double SeattleRise(string id){
            double feet=id=="16L" || id=="34R"?432.3-346.7:
                        id=="16C" || id=="34C"?429.4-362.9:414.8-356.2;
            return (id[0]=='1'?-1:1)*feet*.3048;
        }

        internal static PapiGuide SeattleOnPlane(string id,PapiGuide guide,bool lit,double grade){
            guide=SiteGuide(Layout.Seattle,id,guide,lit);
            // Optical cutoffs are evaluated in the tilted mesh frame.
            guide.Degrees+=(float)(System.Math.Atan(grade)*180/System.Math.PI);
            return guide;
        }

        static PapiGuide SeattleGuide(string id){
            float s=id=="16L"?462.69f:id=="16C"?444.40f:id=="16R"?441.66f:
                    id=="34R"?438.30f:id=="34C"?365.76f:381.61f;
            return new PapiGuide{Count=4,Side=id=="16R"?'R':'L',Degrees=id=="34R"?2.75f:3,Station=s};
        }

        // Visible asphalt only. Two chevrons on the west lane and four
        // on each of the others, from Washington NAIP, 7 October 2023.
        internal static float SeattlePad(string id)=>(id=="16R" || id=="34L"?200:400)*BayFoot;

        void SeattleStrip(float length,float width,string low,string high,bool lit,PapiGuide from,PapiGuide to){
            float half=length*.5f,edge=width*.5f;
            bool west=low=="16R" || high=="16R",centre=low=="16C" || high=="16C";
            int slab=west?0xaaa9a3:centre?0xb4b2aa:0xaaa8a0;
            Box(width+7,length,-2,-.045f,0x696864);
            // The Port's centre runway reconstruction used eight 18.75 ft
            // panels across, 20 ft along. Scale the slab shader's row UV too.
            float row=centre?20*BayFoot:12,first=centre?0:8;
            m.Face(V(-edge,0,-half),V(-edge,0,half),V(edge,0,half),V(edge,0,-half),
                   slab,56,length*12/row,width,0,8-first);
            if(near){
                int n=centre?4:3;
                for(int i=1-n;i<n;i++)Patch(i*(centre?width/8:7.5f),0,.058f,length,0x817f78,.006f);
                for(float z=-half+(centre?row:first);z<half-.2f;z+=row)
                    Patch(0,z,width,.063f,0x888680,.007f);
            }
            float shoulder=west?7:10;
            SeattleFill(edge+shoulder,half+SeattlePad(low),west);
            for(int side=-1;side<=1;side+=2){
                Patch(side*(edge+shoulder*.5f),0,shoulder,length,west?0x89877f:0x938e83,0);
                Patch(side*(edge-.46f),0,.91f,length,White);
            }
            // Keep the surveyed bank attached on heightfields that predate
            // the runway expansion. Its plinth is below the running surface.
            if(near)for(int side=-1;side<=1;side+=2){
                var guide=side<0?from:to;
                if(guide.Count<1 || guide.Station<=0 || guide.Station>=half)continue;
                float x0=edge+shoulder,x1=guide.Lateral(width,guide.Count-1)+1.4f;
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank))
                    Box(x1-x0,3.4f,-58,-.07f,0x807d72,0,bank*side*(x0+x1)*.5f,side*(half-guide.Station));
            }
            SeattleEnd(low,1,half,width,shoulder,slab,lit);
            SeattleEnd(high,-1,half,width,shoulder,slab,lit);
            BayCentreline(-half,half,low,high);
            if(lit)LosAngelesAxis(length,width,0,0);
        }

        // Close the visual underside over coarse or pre-expansion terrain.
        // The west embankment has four tiers in the civil design. These
        // compact skirts stop inside the clearance, with no collision role.
        void SeattleFill(float w,float d,bool west){
            void Band(float a,float y,float b,float h,int ink){
                Vector3 Corner(int i,float t,float level)=>V((i<2?-1:1)*(w+t),level,
                    (i==1 || i==2?1:-1)*(d+t*.48f));
                for(int i=0;i<4;i++){
                    int j=(i+1)%4;
                    m.Face(Corner(i,b,h),Corner(j,b,h),Corner(j,a,y),Corner(i,a,y),ink);
                }
            }
            Band(0,-.02f,2,-.32f,0x767962);
            if(!west || !near){Band(2,-.32f,6,-58,0x78756d);return;}
            for(int i=0;i<4;i++){
                float y=-.32f-i*10;
                Band(2+i,y,2.4f+i,i==3?-58:y-9.75f,i%2==0?0x817e75:0x77766d);
                if(i<3)Band(2.4f+i,y-9.75f,3+i,y-10,0x777963);
            }
        }

        void SeattleEnd(string id,int dir,float half,float width,float shoulder,int slab,bool lit){
            const float ft=BayFoot;
            float depth=SeattlePad(id),extent=width*.5f+shoulder;
            bool alsf=id[0]=='1';
            Vector3 P(float x,float z)=>V(dir*x*ft,.036f,dir*(z*ft-half));
            void Stroke(float x,float z,float w,float h,float shift=0){
                m.Face(P(x,z),P(x+shift,z+h),P(x+w+shift,z+h),P(x+w,z),White);
            }
            Patch(0,-dir*(half+depth/2),2*extent,depth,depth<100?0x716f70:0x817f7a,0);
            Vector3 Q(float x,float z)=>V(dir*x,.036f,-dir*(half+z));
            for(float d=-50*ft;d<depth-2;d+=100*ft){
                float x=Mathf.Max(-d,0),w=Mathf.Min(extent-1,depth-d-1.4f);
                m.Face(Q(x,d+x),Q(w,d+w),Q(w,d+w+1.25f),Q(x,d+x+1.25f),Yellow);
                m.Face(Q(-w,d+w),Q(-x,d+x),Q(-x,d+x+1.25f),Q(-w,d+w+1.25f),Yellow);
            }
            // AC 150/5340-1M figures A-1, A-6, A-7. Pairs of groups
            // flank the 150 ft centre field. Distances below are feet.
            Stroke(-72,0,144,10);
            for(int side=-1;side<=1;side+=2){
                for(int j=0;j<6;j++)Stroke(side*(8.625f+11.5f*j)-2.875f,20,5.75f,150);
                Stroke(side*46-10,1020,20,150);
                if(near)for(int i=1;i<=6;i++){
                    if(i==2)continue;
                    for(int j=0;j<3-(i-1)/2;j++)Stroke(side*(39+j*11)-3,500*i+20,6,75);
                }
            }
            Stroke(-10,210,5,60);
            if(id[2]!='R')Stroke(-5,210,15,10);
            if(id[2]!='L')Stroke(-5,260,15,10);
            if(id[2]=='R'){
                Stroke(-5,235,15,10);Stroke(5,245,5,15);Stroke(5,210,5,25,-5);
            }else if(id[2]=='C'){
                Stroke(5,220,5,6);Stroke(5,254,5,6);
            }
            if(alsf){
                Stroke(-19,290,5,60);Stroke(-21,340,2,8);
                m.Tri(P(-21,348),P(-19,350),P(-19,348),White);
                Stroke(1,290,20,10);Stroke(1,300,5,18);Stroke(16,300,5,18);
                Stroke(1,318,20,10);Stroke(1,328,5,6);
                m.Face(P(1,334),P(18,350),P(21,350),P(6,334),White);
            }else{
                Stroke(-27.5f,290,20,10);Stroke(-27.5f,300,5,6);Stroke(-12.5f,300,5,14);
                Stroke(-21.5f,314,14,10);Stroke(-21.5f,324,5,16,9);Stroke(-27.5f,340,20,10);
                Stroke(20,290,5,60);Stroke(7.5f,304,12.5f,10);Stroke(25,304,2.5f,10);
                Stroke(7.5f,314,5,36,7.5f);
            }
            SeattleWear(id,dir,half,slab);
            if(!lit)return;
            int count=alsf?49:18;
            for(int j=0;j<count;j++){
                float x=(j-(count-1)*.5f)*(alsf?5:10);
                float inset=75-Mathf.Abs(x);
                bool stop=inset>=0 && inset<=30 && inset%10==0;
                RunwayLamp(x*ft,-dir*(half+5*ft),0x64ff93,dir,stop?5:1);
            }
            // All three 16 approaches have ALSF-2 with touchdown lights.
            // Of the MALSR approaches only 34R also has TDZL.
            FaaApproach(-dir,half,alsf,(depth+2)/ft);
            if(id=="34R")for(int i=1;i<=30;i++)
                for(int t=-1;t<=1;t+=2)for(int j=0;j<3;j++)
                    RunwayLamp(t*(36+j*5)*ft,dir*(i*100*ft-half),White,dir,1,.145f);
            if(near)LosAngelesFrames(dir,half,depth+2,alsf,-64);
        }

        void SeattleWear(string id,int dir,float half,int slab){
            // The strongest paired streaks in NAIP start just beyond 16R.
            // Fade both ends of each deposit into the concrete.
            bool heavy=id=="16R",light=id[2]=='C';
            int tint=heavy?0x57585b:light?0x98958e:0x81807b;
            float start=heavy?106:light?246:190,len=heavy?900:light?580:735;
            void Track(float x,float w,float offset,float span,float y,int colour,int fade){
                Vector3 P(float u,float d)=>V(dir*(x+u*w),y,dir*(start+offset+d*span-half));
                int i=m.V.Count;
                m.Face(P(-.29f,0),P(-.50f,.17f),P(.50f,.17f),P(.29f,0),colour);
                m.Face(P(-.50f,.17f),P(-.39f,.64f),P(.43f,.64f),P(.50f,.17f),colour);
                m.Face(P(-.39f,.64f),P(-.28f,1),P(.31f,1),P(.43f,.64f),colour);
                m.SetTint(i,fade);m.SetTint(i+3,fade);m.SetTint(i+9,fade);m.SetTint(i+10,fade);
            }
            Track(0,heavy?15:17,0,len,.012f,tint,slab);
            if(!near)return;
            for(int side=-1;side<=1;side+=2)for(int j=0;j<(heavy?6:3);j++){
                int ink=heavy?0x34373b:light?0x838077:0x686868;
                Track(side*(1.75f+j*.94f),.42f+(j%3)*.13f,20+(43*j+16*side+21)%113,
                      len*(.38f+.056f*j),.016f,ink,tint);
            }
        }
    }
}
