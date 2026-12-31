using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // Match the shipped physical endpoints. ERSA declared distances are
        // different and must not move the starts or wheel deck.
        static bool SydneyPair(string a,string b,float length,float low,float high){
            bool Fit(float l,float x,float y)=>Mathf.Abs(length-l)<.25f &&
                Mathf.Abs(low-x)<.04f && Mathf.Abs(high-y)<.04f;
            return (a=="16R" && b=="34L" && Fit(3972.21f,85.04f,0)) ||
                   (a=="07" && b=="25" && Fit(2533.04f,0,98.76f)) ||
                   (a=="16L" && b=="34R" && Fit(2447.27f,231.04f,38.1f));
        }

        // Approximate image stations measured from the stored landing threshold.
        // Each 07/25 pair shares the midpoint of the staggered banks.
        static PapiGuide SydneyGuide(string id)=>new PapiGuide{
            Count=4,Side='B',Degrees=3,
            Station=id=="07"?436:id=="25"?464:id=="16L"?350:id=="34R"?352:id=="16R"?415:412
        };

        internal static float SydneyPad(string id)=>id=="16R"?200:id=="34L"?300:id=="07"?165:id=="25"?60:90;
        // Contain the visible fill and support feet through deep coastal DEM
        // troughs. This cannot correct high terrain or change the wheel datum.
        static float SydneyFoot(string id)=>id.Length==2?-128:id=="16R" || id=="34L"?-64:-32;
        static float SydneySpan(string id)=>id=="16R"?816:id=="16L"?951:id=="34L"?415:id=="34R"?346.8f:0;
        static int SydneyRows(string id)=>id=="16R"?27:id=="16L"?32:id=="34L"?14:id=="34R"?12:0;
        internal static float SydneyPitch(string id)=>SydneyRows(id)==0?0:SydneySpan(id)/SydneyRows(id);

        void SydneyStrip(float length,float width,string low,string high,float a,float b,bool lit,PapiGuide from,PapiGuide to){
            float half=length*.5f;
            bool transverse=low.Length==2,main=low=="16R" || high=="16R";
            int forward=low=="16R" || low=="07"?1:-1;
            float cross=forward*((main?1340.9f:1060.1f)-half);
            const int tar=0x363d42;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,tar,transverse?-.009f:0,55);
            float foot=SydneyFoot(low);
            for(int t=-1;t<=1;t+=2){
                // Break both shoulder skirts at the oblique intersection. The
                // 16R/34L priority stripe remains visible across 07/25.
                float edge=width*.5f+(main || transverse?15:7.5f),x=t*edge;
                float breadth=edge-width*.5f;
                Patch(t*(edge-breadth*.5f),0,breadth,length,0x545b5c,transverse?-.031f:-.025f);
                void Side(float z0,float z1){
                    m.Face(V(x+2*t,foot,t>0?z1:z0),V(x+2*t,foot,t>0?z0:z1),
                           V(x,-.025f,t>0?z0:z1),V(x,-.025f,t>0?z1:z0),0x686a5d);
                }
                if(main || transverse){Side(-half,cross-43);Side(cross+43,half);}
                else Side(-half,half);
                float side=t*(width*.5f-.45f);
                if(transverse){
                    float mid=cross-.066f*side;
                    Patch(side,(-half+mid-25)*.5f,.9f,mid-25+half,White);
                    Patch(side,(half+mid+25)*.5f,.9f,half-mid-25,White);
                    float z=cross+t*110;
                    for(int j=0;j<2;j++){
                        Patch(0,z+t*(.3f+.6f*j),width,.3f,Yellow,.042f);
                        for(int i=-7;i<=7;i++)Patch(i*3,z-t*(.3f+.6f*j),1.5f,.3f,Yellow,.042f);
                    }
                }else Patch(side,0,.9f,length,White);
            }
            float first=a-half+(transverse?85:101),end=half-b-(transverse?85:101);
            int n=Mathf.RoundToInt((end-first)/60);
            for(int i=0;i<=n;i++){
                float z=first+i*(end-first)/n;
                if(!transverse || Mathf.Abs(z-cross)>41)Patch(0,z,.9f,30,White);
            }
            SydneyEnd(low,1,half,width,a,tar,lit,from);
            SydneyEnd(high,-1,half,width,b,tar,lit,to);
            if(!lit)return;
            if(!transverse){
                n=Mathf.FloorToInt(length/15);
                for(int i=0;i<n;i++){
                    float z=(i-(n-1)*.5f)*15,remain=half-Mathf.Abs(z);
                    bool red=remain<300 || (remain<900 && (Mathf.Min(i,n-1-i)&1)==0);
                    RunwayLamp(0,z,red?0xff3120:White,z>=0?1:-1,red?2:3);
                }
            }
            int pitch=transverse?57:59;
            n=Mathf.FloorToInt(length/pitch);
            for(int i=0;i<n;i++){
                float z=(i-(n-1)*.5f)*pitch;
                if((main || transverse) && Mathf.Abs(z-cross)<34)continue;
                bool starter=half+z<a || half-z<b,amber=half-Mathf.Abs(z)<600;
                int dir=z>=0?1:-1;
                for(int t=-1;t<=1;t+=2)
                    RunwayLamp(t*(width*.5f+1.1f),z,starter?0xff3120:amber?0xffc555:White,
                               starter?-dir:dir,starter?4:amber?2:3);
            }
        }

        void SydneyEnd(string id,int dir,float half,float width,float shift,int tar,bool lit,PapiGuide guide){
            float Z(float s)=>dir*(s+shift-half);
            float pad=SydneyPad(id);
            bool main=id=="16R" || id=="34L",shortPair=id=="16L" || id=="34R";
            float aim=shortPair?340:main?400:id=="07"?430:455;
            float shoulder=main?45:id=="25"?37.55f:30,tip=id=="07"?45:shoulder;
            float head=Z(-shift),foot=SydneyFoot(id);
            if(id=="07"){
                Patch(0,head-dir*30,60,60,0x4f5659,-.012f);
                Patch(0,head-dir*(60+pad)*.5f,90,pad-60,0xb7b29e,-.012f);
            }else Patch(0,head-dir*pad*.5f,2*shoulder,pad,0x505759,-.012f);
            // Close every change of width, including the wider concrete
            // extension at 07. The exposed normals point away from the pad.
            void Wall(float x,float z,float u,float v,float dx,float dz){
                Vector3 P(float p,float d,float h)=>V(dir*p,h,head-dir*d);
                m.Face(P(x+dx,z+dz,foot),P(u+dx,v+dz,foot),P(u,v,-.012f),P(x,z,-.012f),0x686a5d);
            }
            float split=id=="07"?60:pad,edge=width*.5f+(shortPair?7.5f:15);
            Wall(shoulder,0,shoulder,split,2,0);
            Wall(-shoulder,split,-shoulder,0,-2,0);
            Wall(tip,pad,-tip,pad,0,2);
            if(Mathf.Abs(edge-shoulder)>.1f){
                float dy=shoulder>edge?-2:2;
                Wall(edge,0,shoulder,0,0,dy);
                Wall(-shoulder,0,-edge,0,0,dy);
            }
            if(split<pad){
                Wall(shoulder,split,tip,split,0,-2);
                Wall(-tip,split,-shoulder,split,0,-2);
                Wall(tip,split,tip,pad,2,0);
                Wall(-tip,pad,-tip,split,-2,0);
            }
            float pale=id=="07"?152:id=="16R"?68:0;
            if(pale>0 || (shift>0 && id!="34R")){
                float first=pale>0?40:-shift;
                Patch(0,Z((first+pale)*.5f),width,pale-first,0xb5b3a6,.003f,56);
                if(near)for(float s=first+8;s<pale;s+=8)Patch(0,Z(s),width,.075f,0x81827b,.006f);
                if(id=="16R")Patch(0,Z(-shift*.5f),width,shift,0xa6a597,.003f,56);
            }
            // 34R has a short, dark undershoot. Keep its inset lights flush.
            if(shift>50)for(float s=25;s<shift-20;s+=50){
                Patch(0,Z(-s-10),.7f,20,White);
                for(int t=-1;t<=1;t+=2){
                    Vector3 A(float x,float y)=>V(dir*t*x,.036f,Z(-s+y));
                    if(t>0)m.Face(A(1.4f,0),A(0,10),A(.65f,10),A(2.05f,0),White);
                    else m.Face(A(2.05f,0),A(.65f,10),A(0,10),A(1.4f,0),White);
                }
            }
            Patch(0,Z(.8f),width,1.6f,White);
            for(int t=-1;t<=1;t+=2){
                float extent=id=="16R"?90:id=="07"?150:id=="34L"?210:pad;
                Vector3 C(float x,float s)=>V(dir*x,.036f,head-dir*s);
                for(float s=-13;s<extent;s+=30){
                    float l=Mathf.Max(0,-s),r=Mathf.Min(15,extent-1.45f-s);
                    float x=t<0?-r:l,y=t<0?-l:r;
                    m.Face(C(x,s+Mathf.Abs(x)+1.4f),C(x,s+Mathf.Abs(x)),C(y,s+Mathf.Abs(y)),
                           C(y,s+Mathf.Abs(y)+1.4f),id=="25"?0xc3ac66:0xe4c961);
                }
                for(int i=0;i<6;i++)Patch(t*(.75f+i)*3.5f,Z(21),1.75f,30,White);
                Patch(t*16,Z(aim+22.5f),9,45,White);
                for(int j=1;j<=6;j++){
                    if(Mathf.Abs(150*j-aim)<70)continue;
                    Patch(t*13,Z(150*j+11.25f),3,22.5f,White);
                }
            }
            SydneyLegend(id,dir,half-shift,pale>0);
            SydneyWear(dir,half-shift,tar,aim,id=="07"?885:shortPair?1000:1130);
            if(!lit)return;
            if(near && guide.Station>0 && guide.Station<half-shift)
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float b=guide.Lateral(width,guide.Count-1)+1.4f;
                    Box(b-30,3.4f,foot,-.07f,0x797769,0,-dir*bank*(30+b)*.5f,Z(guide.Station));
                }
            SydneyLights(id,dir,half,width,shift,pad);
        }


        void SydneyLegend(string id,int dir,float limit,bool backed){
            if(backed)Patch(0,dir*(52.5f-limit),id=="07"?11:5,12,0x30383a,.009f);
            SchipholDigits(id,dir,limit,48,.5f,15);
        }

        void SydneyWear(int dir,float limit,int tar,float aim,float end){
            for(int t=-1;t<=1;t+=2)for(int i=0;i<(near?8:1);i++){
                float x=i==0?0:1.1f+i*.89f,w=i==0?8:.085f+.051f*(i%3);
                float start=158+(i*43+19*t+19)%93;
                int dark=i==0?0x1b2328:i%3==0?0x31383b:0x121c20;
                Vector3 P(float width,float s)=>V(dir*t*(x+width*w),i==0?.012f:.016f,dir*(s-limit));
                void Fade(float a,float b,float l,float r,int ink,int outInk){
                    float edge=i==0?0:-1;
                    int k=m.V.Count;
                    if(t>0)m.Face(P(edge*l,a),P(edge*r,b),P(r,b),P(l,a),ink);
                    else m.Face(P(l,a),P(r,b),P(edge*r,b),P(edge*l,a),ink);
                    m.SetTint(k+1,outInk);m.SetTint(k+2,outInk);
                }
                Fade(start,aim,.65f,1,tar,dark);
                Fade(aim,aim+160,1,.98f,dark,dark);
                Fade(aim+160,end-(i*37+8*t+8)%127,.98f,.52f,dark,tar);
            }
        }

        void SydneyLights(string id,int dir,float half,float width,float shift,float pad){
            const int red=0xff3120,green=0x64ff93;
            float Z(float s)=>dir*(s+shift-half);
            void Lamp(float x,float s,int ink,int mode=1)=>
                RunwayLamp(dir*x,Z(s),ink,dir,mode,s< -shift-pad?.82f:.145f);
            void Bar(float x,float s,int ink){
                if(near)for(int i=-1;i<=1;i++)Lamp(x+i*1.4f,s,ink);
                else Lamp(x,s,ink);
            }
            for(int i=-8;i<=8;i++)Lamp(i*width/17,1.5f,green);
            for(int t=-1;t<=1;t+=2){
                for(int i=0;i<4;i++)RunwayLamp(t*(i+.5f)*width/8,Z(.4f-shift),red,-dir,1,.12f);
                if(id=="07")Lamp(t*33,0,White,6);
                if(id=="16R" || id=="34L" || id=="34R")
                    for(int j=1;j<=15;j++)Bar(t*11.5f,j*60,White);
            }
            // ERSA YSSY, November 2026. Only 34R supplies individual station
            // distances. Fit the other nominal patterns to the listed lengths.
            bool coded=id=="16L";
            float pitch=SydneyPitch(id);
            void Rack(float x,float s,float breadth,bool sequence=false){
                if(!near || -s<=shift+pad)return;
                Box(breadth,sequence?1.22f:.38f,.52f,.72f,0x95755c,0,dir*x,Z(s+(sequence?.4f:0)));
                for(int t=-1;t<=1;t+=2)Box(.18f,.18f,SydneyFoot(id),.52f,0x736e68,0,dir*x+t*breadth*.36f,Z(s));
            }
            for(int j=1;j<=SydneyRows(id);j++){
                float s=-pitch*j;
                if(coded){
                    int lights=Mathf.Min(3,(j-1)/10+1);
                    for(int i=0;i<lights;i++)Lamp((i-(lights-1)*.5f)*1.4f,s,White);
                    int arms=j%5==0 && j<=25?4+j/5*2:0;
                    if(arms>0)for(int t=-1;t<=1;t+=2)
                        for(int k=0;k<arms;k++)Lamp(t*(3+1.5f*k),s,White);
                    Rack(0,s,arms==0?3.6f:3*arms+3.6f);
                }else{
                    Bar(0,s,White);
                    bool sequence=j>10 && (id=="16R" || id=="34L");
                    Rack(0,s,j==5?18.6f:j==10?30.6f:3.6f,sequence);
                    if(sequence)Lamp(0,s+.8f,White,10+SydneyRows(id)-j);
                    for(int t=-1;t<=1;t+=2){
                        if(j<10){Bar(t*11.5f,s,red);Rack(t*11.5f,s,3.6f);}
                        if(j==5 || j==10)
                            for(int k=0;k<(j==5?5:9);k++)Lamp(t*(3+1.5f*k),s,White);
                    }
                }
            }
        }
    }
}
