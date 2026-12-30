using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // RKSI AD 2.12 and AD CHART 2-2. Gate on the stored end pairs,
        // not the nominal declared lengths. Do not move either threshold.
        internal const float IncheonStopway=120;
        static bool IncheonPair(string a,string b,float length)=>
            (a=="15L" && b=="33R" && Mathf.Abs(length-3770.08f)<1) ||
            (a=="15R" && b=="33L" && Mathf.Abs(length-3779.80f)<1) ||
            (a=="16L" && b=="34R" && Mathf.Abs(length-3989.23f)<1) ||
            (a=="16R" && b=="34L" && Mathf.Abs(length-3739.70f)<1);

        // AD 2.14 MEHT projected onto the level deck at the lower on-slope boundary.
        static PapiGuide IncheonGuide(string id)=>new PapiGuide{
            Count=4,Side='L',Degrees=3,Station=id[1]=='5' || id[1]=='3'?383.55f:398.94f
        };

        void IncheonStrip(float length,float width,string low,string high,bool lit,PapiGuide from,PapiGuide to){
            float half=length*.5f;
            bool east=low[1]=='5' || low[1]=='3',outer=low=="16R" || high=="16R";
            float concrete=east?300:outer?842:700;
            int slab=east?0xb9b8af:outer?0xc9c5b6:0xaaa99d,tar=east?0x44494c:0x53595b;
            // Paved shoulders continue past the threshold. Keep the stopway
            // outside the runway material and leave the contact deck unchanged.
            const float edge=42;
            float end=half+IncheonStopway;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length-2*concrete,tar,0,55);
            for(int side=-1;side<=1;side+=2){
                Patch(side*36,0,12,length,east?0x888982:0x787c79,-.025f);
                Patch(side*(width*.5f-.45f),0,.9f,length,White);
                if(near){
                    // Diagonal shoulder strokes face away from the nearer end.
                    // Leave space around the exits shown on AD CHART 2-2.
                    for(int d=-1;d<=1;d+=2)for(float s=86;s<half-120;s+=30){
                        if(Mathf.Abs(s-660)<62 || Mathf.Abs(s-1030)<62)continue;
                        float x=side*36,z=d*(s-half),dz=d*side*5.3f;
                        m.Face(V(x-5.3f,.021f,z-dz),V(x-5.3f,.021f,z-dz+1.1f),
                               V(x+5.3f,.021f,z+dz+1.1f),V(x+5.3f,.021f,z+dz),0xedcc75);
                    }
                }
                // Close the underside of the level visual deck on uneven coastal terrain.
                float x0=edge*side,x1=(edge+2)*side,z0=end*side,z1=(end+2)*side;
                m.Face(V(x1,-32,z1),V(x1,-32,-z1),V(x0,-.025f,-z0),V(x0,-.025f,z0),0x74756a);
                m.Face(V(-x1,-32,z1),V(x1,-32,z1),V(x0,-.012f,z0),V(-x0,-.012f,z0),0x74756a);
            }
            // One continuous pitch through the middle, clear of both numerals.
            int n=Mathf.RoundToInt((length-272)/60);
            for(int j=0;j<=n;j++)Patch(0,(j-n*.5f)*(length-272)/n,.9f,30,White);
            IncheonEnd(low,1,half,width,concrete,slab,tar,east,outer,lit,from);
            IncheonEnd(high,-1,half,width,concrete,slab,tar,east,outer,lit,to);
            if(!lit)return;

            const int red=0xff3120,amber=0xffc555;
            n=Mathf.FloorToInt(length/15);
            for(int j=0;j<n;j++){
                float z=(j-(n-1)*.5f)*15,remain=half-Mathf.Abs(z);
                bool stop=remain<300 || (remain<900 && (Mathf.Min(j,n-1-j)&1)==0);
                RunwayLamp(0,z,stop?red:White,z>=0?1:-1,stop?2:3);
            }
            n=Mathf.FloorToInt(length/60);
            for(int j=0;j<n;j++){
                float z=(j-(n-1)*.5f)*60;
                bool warning=half-Mathf.Abs(z)<600;
                for(int t=-1;t<=1;t+=2)
                    RunwayLamp(t*(width*.5f+1.1f),z,warning?amber:White,z>=0?1:-1,warning?2:3);
            }
        }

        void IncheonEnd(string id,int dir,float half,float width,float concrete,int slab,int tar,
                        bool east,bool outer,bool lit,PapiGuide guide){
            float Z(float s)=>dir*(s-half);
            Patch(0,Z(concrete*.5f),width,concrete,slab,0,56);
            Patch(0,Z(-60),84,120,east?0x717d79:0xb3b0a2,-.012f);
            Patch(0,Z(.9f),width,1.8f,White);
            if(near){
                for(int k=-3;k<=3;k++)Patch(k*7.5f,Z(concrete*.5f),.062f,concrete,0x88897f,.005f);
                for(float s=8;s<concrete;s+=12)Patch(0,Z(s),width,.065f,0x8e8e84,.006f);
            }
            for(int t=-1;t<=1;t+=2){
                for(int k=0;k<8;k++)Patch(t*(2.7f+3.6f*k),Z(28.5f),1.8f,45,White);
                // Chevron points face the runway. Clip the partial repeats to
                // the 120 m stopway, including the leading one at the threshold.
                Vector3 C(float x,float s)=>V(dir*x,.036f,Z(-s));
                for(float s=-10;s<120;s+=30){
                    float a=Mathf.Max(0,-s),b=Mathf.Min(22.5f,118.4f-s);
                    float x=t<0?-b:a,y=t<0?-a:b;
                    m.Face(C(x,s+Mathf.Abs(x)+1.42f),C(x,s+Mathf.Abs(x)),
                           C(y,s+Mathf.Abs(y)),C(y,s+Mathf.Abs(y)+1.42f),0xf1ca57);
                }
                Patch(t*16,Z((east?400:427)+30),10,60,White);
                for(int j=1;j<=6;j++){
                    if(j==3)continue;
                    int bars=j<=2?3:j==4?2:1;
                    if(near)for(int k=0;k<bars;k++)Patch(t*(12+4*k),Z(j*150+11.25f),1.8f,22.5f,White);
                    else Patch(t*(10+2*bars),Z(j*150+11.25f),1.8f*bars,22.5f,White);
                }
            }
            IncheonDigits(id,dir,half);
            IncheonRubber(dir,half,concrete,slab,tar,east,outer);
            if(!lit)return;
            if(near && guide.Station>0 && guide.Station<half){
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float a=42,b=guide.Lateral(width,guide.Count-1)+1.4f;
                    Box(b-a,3.4f,-32,-.07f,0x797769,0,-dir*bank*(a+b)*.5f,Z(guide.Station));
                }
            }
            IncheonLights(dir,half);
        }

        void IncheonDigits(string id,int dir,float half){
            void Mark(char c,float x,float s){
                Vector3 Q(float u,float v)=>V(dir*(x+u),.036f,dir*(s+v-half));
                void B(float a,float b,float w,float d,float lean=0)=>
                    m.Face(Q(a,b),Q(a+lean,b+d),Q(a+lean+w,b+d),Q(a+w,b),White);
                if(c=='1'){B(3,0,1.6f,18);B(1.4f,13,1.6f,3);return;}
                if(c=='L'){B(0,0,6,3);B(0,3,1.6f,15);return;}
                if(c=='4'){B(0,6,6,3);B(4.4f,0,1.6f,6);B(4.4f,9,1.6f,9);B(0,9,1.6f,9,2.8f);return;}
                B(0,15,6,3);
                if(c=='R'){
                    B(0,0,1.6f,15);B(1.6f,7.5f,4.4f,3);
                    B(4.4f,10.5f,1.6f,4.5f);B(4.4f,0,1.6f,7.5f,-2.5f);return;
                }
                B(0,0,6,3);B(c=='3'?1.7f:0,7.5f,c=='3'?4.3f:6,3);
                B(c=='3'?4.4f:0,10.5f,1.6f,4.5f);B(4.4f,3,1.6f,4.5f);
                if(c=='6')B(0,3,1.6f,4.5f);
            }
            Mark(id[2],-3,61);Mark(id[0],-8.5f,88);Mark(id[1],2.5f,88);
        }

        void IncheonRubber(int dir,float half,float concrete,int slab,int tar,bool east,bool outer){
            // Heavier touchdown deposits on the outer western pair, faint
            // tracks on 16L/34R. Break the fade at the pavement transition.
            int n=near?8:1;
            for(int t=-1;t<=1;t+=2)for(int j=0;j<n;j++){
                float x=t*(j==0?5.35f:1.04f+j*1.23f),w=j==0?4.85f:.18f+.071f*(j%3);
                float start=(outer?96:142)+(j*43+t*11+13)%101;
                int dark=outer?0x2e373b:east?0x33383b:0x898c83;
                int ink=j==0?dark:j%2==0?dark-0x111111:dark+0x070707;
                Vector3 Q(float a,float s)=>V(dir*(x+a*w),j==0?.012f:.015f,dir*(s-half));
                void Band(float a,float b,float u,float v,int first,int last){
                    int i=m.V.Count;
                    m.Face(Q(-u,a),Q(-v,b),Q(v,b),Q(u,a),first);
                    m.SetTint(i+1,last);m.SetTint(i+2,last);
                }
                // Feather each main tyre track into the local pavement colour.
                void Shoulder(float a,float b,float u,float v,int first,int last,int floor){
                    int i=m.V.Count;
                    float l=t<0?-1.35f:1,r=t<0?-1:1.35f;
                    m.Face(Q(l*u,a),Q(l*v,b),Q(r*v,b),Q(r*u,a),floor);
                    m.SetTint(i+(t<0?3:0),first);m.SetTint(i+(t<0?2:1),last);
                }
                float peak=east?294:outer?370:490;
                Band(start,peak,.17f,1,slab,ink);
                Band(peak,concrete,1,.91f,ink,outer || east?ink:slab);
                float finish=1160+(j*37+t*19)%139;
                Band(concrete,finish,.91f,.24f,outer || east?ink:tar-0x090909,tar);
                if(j==0){
                    Shoulder(start,peak,.17f,1,slab,ink,slab);
                    Shoulder(peak,concrete,1,.91f,ink,outer || east?ink:slab,slab);
                    Shoulder(concrete,finish,.91f,.24f,outer || east?ink:tar-0x090909,tar,tar);
                }
            }
        }

        void IncheonLights(int dir,float half){
            const int red=0xff3120,green=0x64ff93;
            float Z(float s)=>dir*(s-half);
            void Lamp(float x,float s,int colour,int mode=1)=>
                RunwayLamp(dir*x,Z(s),colour,dir,mode,s< -IncheonStopway-.5f?.82f:.145f);
            void Bar(float x,float s,int colour){
                if(near)for(int i=-1;i<=1;i++)Lamp(x+1.4f*i,s,colour);
                else Lamp(x,s,colour);
            }
            for(int j=0;j<20;j++)Lamp((j-9.5f)*3,1.5f,green);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<5;j++)Lamp(t*(32+1.5f*j),1.5f,green);
                for(int j=0;j<4;j++)RunwayLamp(t*(3.75f+7.5f*j),Z(.4f),red,-dir,1,.12f);
                for(int j=1;j<=15;j++)Bar(t*11.5f,60*j,White);
                // Stopway lights face departing traffic. Never show red side
                // or transverse end lamps to traffic approaching this threshold.
                for(int j=1;j<=2;j++)RunwayLamp(t*31.1f,Z(-60*j),red,-dir,1,.145f);
                for(int j=0;j<4;j++)RunwayLamp(t*(3.75f+7.5f*j),Z(-120),red,-dir,1,.145f);
            }
            // Nominal metric ALSF-II rows. Do not place posts on the stopway.
            void Rack(float x,float s,float width,bool flash){
                float z=Z(s+(flash?.4f:0));
                Box(width,flash?1.22f:.38f,.52f,.72f,0x95755c,0,dir*x,z);
                for(int t=-1;t<=1;t+=2)
                    Box(.18f,.18f,-32,.52f,0x736e68,0,dir*x+t*width*.36f,z);
            }
            for(int j=1;j<=30;j++){
                float s=-30*j;
                if(near && j>4){
                    Rack(0,s,j==10?30.6f:j==5?18.6f:3.6f,j>10);
                    if(j<10)for(int t=-1;t<=1;t+=2)Rack(t*11.5f,s,3.6f,false);
                }
                Bar(0,s,White);
                if(j<10)for(int t=-1;t<=1;t+=2)Bar(t*11.5f,s,red);
                if(j==5 || j==10)for(int t=-1;t<=1;t+=2)
                    for(int k=0;k<(j==5?5:9);k++)Lamp(t*(3+1.5f*k),s,White);
                if(j>10)Lamp(0,s+.8f,White,40-j);
            }
        }
    }
}
