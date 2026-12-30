using UnityEngine;

namespace ReCivil
{
    public sealed partial class AirfieldArt
    {
        // NATS EGLL AD 2.9, 2.12-14 and Heathrow Aerodrome Manual 6.1, 6.3.
        // Stations are scenery approximations on the existing runway transform.
        static bool LondonPair(string west,string east,float length,float a,float b)
        {
            if(b!=0 || a<305 || a>311)return false;
            if(west=="09L" && east=="27R")return Mathf.Abs(length-3901)<18;
            if(west=="09R" && east=="27L")return Mathf.Abs(length-3658)<18;
            return false;
        }

        void HeathrowStrip(float length,float width,string low,string high,bool lit,
                           float a,float b,PapiGuide from,PapiGuide to)
        {
            float half=length*.5f;
            int east=a>0?1:-1;
            bool north=(a>0?low:high)=="09L";
            // Runway shoulder transition at A11 or N7, approximated from the
            // respective 09 intersection take-off runs. The deck stays 50 m wide.
            float narrow=north?1063:806;
            Box(width+7,length,-2,-.045f,0x696864);
            for(int t=-1;t<=1;t+=2){
                Patch(t*31.25f,east*(narrow-length)*.5f,12.5f,narrow,0x757577,-.012f);
                Patch(t*35.25f,east*narrow*.5f,20.5f,length-narrow,0x757577,-.012f);
                Patch(t*24.55f,0,.90f,length,White);
                if(near)for(int j=0;j<3;j++)
                    Patch(t*(27.4f+j*3.3f),0,.064f,length,0x676769,-.006f);
            }
            Patch(0,0,width,length,0x64686b,0,57);
            float first=-half+a+110,last=half-b-110;
            int dashes=Mathf.FloorToInt((last-first+30)/60);
            float pitch=(last-first-30)/(dashes-1);
            for(int j=0;j<dashes;j++)Patch(0,first+15+j*pitch,.9f,30,White);

            for(int dir=-1;dir<=1;dir+=2){
                string id=dir>0?low:high;
                float shift=dir>0?a:b,threshold=half-shift;
                var guide=(dir>0?from:to).Resolve(lit,length-a-b);
                float aim=guide.Station>=400 && guide.Station<=490?guide.Station:400;
                LondonEnd(id,dir,threshold,shift,aim);
                if(lit)LondonApproach(id,dir,threshold,half);
            }
            if(lit)LondonAxis(half,east);
        }

        void LondonEnd(string id,int dir,float threshold,float shift,float aim)
        {
            float Z(float s)=>dir*(s-threshold);
            Vector3 P(float x,float s)=>V(dir*x,.036f,Z(s));
            void Block(float x,float s,float w,float d)=>Patch(dir*(x+w/2),Z(s+d/2),w,d,White);
            void Slope(float x,float s,float d,float dx,float w)=>
                m.Face(P(x,s),P(x+dx,s+d),P(x+dx+w,s+d),P(x+w,s),White);
            if(shift>0){
                Block(-24.1f,0,48.2f,2);
                // White displaced-threshold indications. This pavement is usable
                // for take-off. No blast-pad markings belong in the 09 run.
                void Head(float x,float s){
                    m.Face(P(x-2.7f,s-12),P(x,s),P(x,s-4),P(x-1.8f,s-12),White);
                    m.Face(P(x+1.8f,s-12),P(x,s-4),P(x,s),P(x+2.7f,s-12),White);
                }
                for(int j=-3;j<=3;j+=2)Head(6.25f*j,-3);
                for(int j=0;j<4;j++){
                    float tip=-35-70*j;
                    Head(0,tip);Block(-.26f,tip-38,.52f,28);
                }
            }
            for(int t=-1;t<=1;t+=2){
                for(int i=0;i<6;i++)Block(t*(2.75f+3.66f*i)-.915f,6,1.83f,30);
                Block(t*13.5f-3.5f,aim,7,45);
                if(near)for(int j=1;j<=6;j++){
                    if(Mathf.Abs(j*150-aim)<=50)continue;
                    for(int k=0;k<3-(j-1)/2;k++)Block(t*(10.9f+k*3.3f)-.9f,j*150,1.8f,22.5f);
                }
            }

            // Stacked 18 m glyphs, with open diagonal strokes instead of digital numerals.
            Block(-3,45,1.5f,18);
            if(id[2]=='L')Block(-1.5f,45,4.5f,3);
            else{
                Block(-1.5f,60,4.5f,3);Block(-1.5f,52.5f,4.5f,3);
                Block(1.5f,55.5f,1.5f,4.5f);Slope(1.5f,45,7.5f,-1.5f,1.5f);
            }
            const float l=-8.25f,r=2.25f,z=70;
            Block(l,z+15,6,3);
            if(id[0]=='0'){
                Block(l,z,6,3);Block(l,z+3,1.5f,12);Block(l+4.5f,z+3,1.5f,12);
                Block(r,z+15,6,3);Block(r,z+8,6,3);
                Block(r,z+11,1.5f,4);Block(r+4.5f,z+5,1.5f,10);
                Slope(r+1,z,5,3.5f,1.5f);
            }else{
                Block(l,z,6,3);Block(l,z+3,1.5f,2);Slope(l,z+5,7,4.5f,1.5f);
                Block(l+4.5f,z+12,1.5f,3);Block(l,z+13,1.5f,2);
                Block(r,z+15,6,3);Slope(r+.3f,z,15,4.2f,1.5f);
            }
            if(!near)return;
            // Restrained, tapered wheel deposits. Their exact distribution varies
            // as landing directions alternate and pavement is resurfaced.
            for(int t=-1;t<=1;t+=2)for(int j=0;j<7;j++){
                float x=t*(1.25f+1.24f*j),a=132+(j*79+t*17)%154,b=aim+24+j*8;
                float w=.28f+.11f*(j%3),c=805+(j*41-t*21)%131;
                Vector3 Q(float u,float s)=>V(dir*u,.013f,Z(s));
                int colour=j==0 || j==6?0x5d6164:j%2==1?0x505458:0x494d51;
                m.Face(Q(x-.04f,a),Q(x-w,b),Q(x+w,b),Q(x+.04f,a),colour);
                m.Face(Q(x-w,b),Q(x-.12f,c),Q(x+.12f,c),Q(x+w,b),colour);
            }
        }

        // Keep one face per installed light. UVs encode the aperture corners, the
        // optical direction and whether the reciprocal view is dark, white or equal.
        void RunwayLamp(float x,float z,int ink,int dir,int mode,float y=.095f,bool active=true)
        {
            const float r=.24f;
            m.Face(V(x-r,y,z-r),V(x-r,y,z+r),V(x+r,y,z+r),V(x+r,y,z-r),
                   active?ink:0x41484b,active?5:0,2,2,dir*mode*4-1,-82);
        }

        void LondonAxis(float half,int east)
        {
            const int red=0xff3120;
            int count=Mathf.FloorToInt(half*2/15);
            for(int j=0;j<count;j++){
                float z=(j-(count-1)*.5f)*15,remaining=half-Mathf.Abs(z);
                int dir=z>0?1:-1;
                bool caution=remaining<300 || (remaining<900 && (Mathf.Min(j,count-1-j)&1)==0);
                RunwayLamp(0,z,caution?red:White,dir,caution?2:3);
            }
            for(int j=0;j*60<half*2-10;j++){
                float d=10+j*60;
                for(int t=-1;t<=1;t+=2)RunwayLamp(t*25,east*(d-half),d<300?red:White,east,d<300?2:3);
            }
        }

        void LondonApproach(string id,int dir,float threshold,float half)
        {
            const int red=0xff3120,green=0x64ff93;
            float span=ApproachSpan(Layout.Heathrow,id);
            void Light(float x,float s,int ink){
                float z=dir*(s-threshold);
                RunwayLamp(dir*x,z,ink,dir,1,Mathf.Abs(z)>half?.82f:.145f);
            }
            for(int j=0;j<16;j++){
                float x=(j-7.5f)*3.1f;
                Light(x,1.65f,green);
                RunwayLamp(dir*x,dir*(.46f-half),red,-dir,1,.12f);
            }
            for(int t=-1;t<=1;t+=2)for(int j=0;j<5;j++)Light(t*(27.7f+1.13f*j),1.65f,green);
            void Group(float x,float s,int ink){
                if(near)for(int j=0;j<4;j++)Light(x+j-1.5f,s,ink);
                else Light(x,s,ink);
            }
            for(int t=-1;t<=1;t+=2)for(int j=1;j<=12;j++)Group(t*11.5f,75*j,White);
            for(int j=1;j<=9;j++){
                Group(0,-30*j,White);
                for(int t=-1;t<=1;t+=2)Group(11.5f*t,-30*j,red);
            }
            // Five Calvert crossbars at 150 m steps, with coded outer centreline.
            for(int j=1;j<=5;j++){
                float s=-150*j;
                for(int t=-1;t<=1;t+=2)for(int k=1;k<=4+j;k++)
                    Light(t*(2.3f+k*(j==1?1.25f:2.1f)),s,White);
            }
            int rows=Mathf.RoundToInt((span-300)/30);
            for(int j=0;j<=rows;j++){
                float d=300+j*(span-300)/rows;
                int count=d>600?3:2;
                for(int k=0;k<count;k++)Light((k-(count-1)*.5f)*1.5f,-d,White);
            }
        }
    }
}
