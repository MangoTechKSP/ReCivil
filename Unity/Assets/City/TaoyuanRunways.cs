using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // Taiwan CAA RCTP AD 2.12–14. Use the catalogue's measured wheel
        // endpoints and insets for all art, including the displaced south pair.
        static bool TaoyuanPair(string low,string high,float length,float a,float b){
            return (low=="05L" && high=="23R" && Mathf.Abs(length-3654.43f)<.25f && a==0 && b==0) ||
                   (low=="05R" && high=="23L" && Mathf.Abs(length-3805.46f)<.25f &&
                    Mathf.Abs(a-105.77f)<.04f && Mathf.Abs(b-355.70f)<.04f);
        }

        // The angle and side are published. Stations are approximate imagery
        // readings relative to the stored thresholds, outside the aid catalogue.
        static PapiGuide TaoyuanGuide(string id)=>new PapiGuide{
            Side='L',Count=4,Degrees=3,Station=id=="05L"?404:id=="05R"?393:394
        };

        internal const float TaoyuanPad=120;
        void TaoyuanStrip(float length,float width,string low,string high,float a,float b,bool lit,PapiGuide from,PapiGuide to){
            bool south=a>0;
            float half=length*.5f;
            int tar=south?0x555451:0x484c49;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,tar,0,Batch.AsphaltStyle);
            for(int t=-1;t<=1;t+=2){
                float x=30*t,end=t*(half+TaoyuanPad);
                m.Face(V(x+t*2,-64,end),V(x+t*2,-64,-end),V(x,0,-end),V(x,0,end),0x716c62);
                m.Face(V(-x-2*t,-64,end+t*2),V(x+2*t,-64,end+t*2),V(x,0,end),V(-x,0,end),0x716c62);
                Patch(t*29.55f,0,.9f,length,White);
            }
            float first=102+a-half,last=half-b-102;
            int n=Mathf.RoundToInt((last-first)/50);
            for(int j=0;j<=n;j++)Patch(0,first+(last-first)*j/n,.92f,30,White);
            TaoyuanEnd(low,1,half,a,tar,lit,from);
            TaoyuanEnd(high,-1,half,b,tar,lit,to);
            if(!lit)return;

            // Keep the pre-threshold centreline dark to arrivals. Rollout
            // distance and colours always refer to the physical end.
            n=Mathf.FloorToInt(length/15);
            for(int j=0;j<n;j++){
                float z=(j-(n-1)*.5f)*15,remain=half-Mathf.Abs(z);
                bool stop=remain<300 || (remain<900 && (Mathf.Min(j,n-1-j)&1)==0);
                bool blank=remain<(z<0?a:b);
                RunwayLamp(0,z,stop?0xff3120:White,z>=0?1:-1,blank?1:stop?2:3);
            }
            n=Mathf.FloorToInt(length/30);
            for(int j=0;j<n;j++){
                float z=(j-(n-1)*.5f)*30;
                bool starter=half+z<a || half-z<b,amber=half-Mathf.Abs(z)<600;
                int d=z>=0?1:-1;
                for(int t=-1;t<=1;t+=2)RunwayLamp(t*31.1f,z,
                    starter?0xff3120:amber?0xffc555:White,starter?-d:d,starter?4:amber?2:3);
            }
        }

        void TaoyuanEnd(string id,int d,float half,float shift,int tar,bool lit,PapiGuide guide){
            float limit=half-shift;
            float Z(float s)=>d*(s-limit);
            // Each tip has a chevron overrun. The light south starter slabs
            // are inside the wheel plane and the chevrons are outside it.
            Patch(0,Z(-shift-TaoyuanPad*.5f),60,TaoyuanPad,0x77756e,0);
            for(int t=-1;t<=1;t+=2){
                for(int j=0;j<=4;j++){
                    float u=j*30-7,v=Mathf.Max(0,-u),w=Mathf.Min(29,TaoyuanPad-u-1.5f);
                    Vector3 P(float x,float y)=>V(d*t*x,.036f,Z(-shift-u-x-y));
                    if(t>0)m.Face(P(v,0),P(w,0),P(w,1.5f),P(v,1.5f),Yellow);
                    else m.Face(P(v,1.5f),P(w,1.5f),P(w,0),P(v,0),Yellow);
                }
                for(int j=0;j<8;j++)Patch(t*(.75f+j)*3.6f,Z(21),1.8f,30,White);
                Patch(t*16.5f,Z(430),9.5f,60,White);
                for(int j=1;j<=6;j++){
                    if(j==3)continue;
                    int stripes=j<=2?3:j==4?2:1;
                    for(int k=0;k<stripes;k++)Patch(t*(11.5f+k*3),Z(j*150+11.25f),1.8f,22.5f,White);
                }
            }
            if(shift>0){
                float slab=id=="05R"?shift:100;
                Patch(0,Z(-shift+slab*.5f),60,slab,0xb8b1a1,.004f,56);
                Patch(0,Z(1),60,2,White);
                for(float s=26;s+19<shift;s+=50){
                    Patch(0,Z(-s-9),.84f,18,White);
                    for(int t=-1;t<=1;t+=2){
                        Vector3 A(float x,float y)=>V(d*t*x,.036f,Z(-s+y));
                        if(t>0)m.Face(A(1.6f,0),A(0,9),A(.65f,9),A(2.25f,0),White);
                        else m.Face(A(2.25f,0),A(.65f,9),A(0,9),A(1.6f,0),White);
                    }
                }
            }
            SchipholDigits(id,d,limit,48,.5f,15);
            MadridWear(d,limit,tar,false,id[0]=='0');
            if(!lit)return;
            if(near && guide.Station>0 && guide.Station<limit){
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float x=guide.Lateral(60,guide.Count-1)+1.4f;
                    Box(x-30,3.4f,-64,-.07f,0x797769,0,-d*bank*(30+x)*.5f,Z(guide.Station));
                }
            }
            PrecisionArray(d,limit,shift+TaoyuanPad,true,60,false,-64,shift,false);
        }
    }
}
