using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // Stored endpoints differ slightly from CAAC declared distances.
        // Match the supplied frame without changing guidance or wheel support.
        static bool CapitalPair(string a,string b,float length,float width,bool concrete){
            if(a=="01" && b=="19")return concrete && Mathf.Abs(length-3798.62f)<.25f && Mathf.Abs(width-60)<.1f;
            if(concrete)return false;
            return (a=="18L" && b=="36R" && Mathf.Abs(length-3789.22f)<.25f && Mathf.Abs(width-60)<.1f) ||
                   (a=="18R" && b=="36L" && Mathf.Abs(length-3206.48f)<.25f && Mathf.Abs(width-50)<.1f);
        }

        // Paved extensions observed in the imagery. None is a declared stopway.
        internal static float CapitalPad(string end)=>end=="01" || end=="19"?120:60;

        // Coarse terrain through 18L/36R can vary by over 64 m. Extend only
        // the hidden skirt, rack feet and bank bases below the existing datum.
        static float CapitalFoot(string end)=>end=="18L" || end=="36R"?-96:-32;

        static PapiGuide CapitalGuide(string end)=>new PapiGuide{
            Count=4,Side='L',Degrees=end=="19"?3.2f:3,Station=end=="01"?438:end=="19"?414:end=="18L"?423:420
        };

        void CapitalStrip(float length,float width,string low,string high,bool lit,PapiGuide from,PapiGuide to){
            bool east=low=="01" || high=="01",west=low=="18R" || high=="18R";
            float half=length*.5f,edge=west?40:east?37.5f:39,limit=half+CapitalPad(low),foot=CapitalFoot(low);
            int slab=east?0xc1bfaf:0xc8c2ad,tar=west?0x424a4c:0x363d40;
            Box(width+7,length,-2,-.045f,0x696864);
            // Capital Airports Holdings describes two 400 m concrete ends
            // after the 2020 overhaul. Retain the stored length in the asphalt core.
            if(west)Patch(0,0,width,length-800,tar,0,55);
            else Patch(0,0,width,length,east?slab:tar,0,east?56:55);
            for(int t=-1;t<=1;t+=2){
                float side=t*edge,x=t*(edge+2),z=t*limit,v=t*(limit+2);
                float shoulder=edge-width*.5f;
                Patch(t*(edge-shoulder*.5f),0,shoulder,length,east?0xaaa895:0xb5af9e,-.025f);
                if(west)Patch(t*36,0,8,length,0x696e66,-.021f);
                Patch(t*(width*.5f-.45f),0,.9f,length,White);
                m.Face(V(x,foot,v),V(x,foot,-v),V(side,-.025f,-z),V(side,-.025f,z),0x716e62);
                m.Face(V(-x,foot,v),V(x,foot,v),V(side,-.012f,z),V(-side,-.012f,z),0x716e62);
                if(near && !east){
                    for(float s=-half+9;s<half;s+=15)
                        Patch(t*(west?28.5f:34.5f),s,west?7:9,.083f,0x838279,-.016f);
                }
            }
            if(east && near)CapitalJoints(0,length,width);
            // Shorter legends on the centre runway and no suffix on the east.
            float first=west?119:east?92:85;
            int n=Mathf.RoundToInt((length-2*first)/60);
            for(int i=0;i<=n;i++)Patch(0,(i-n*.5f)*(length-2*first)/n,.9f,30,White);
            CapitalEnd(low,1,half,width,edge,east,west,slab,tar,lit,from);
            CapitalEnd(high,-1,half,width,edge,east,west,slab,tar,lit,to);
            if(lit)PrecisionRows(length,width,15);
        }

        void CapitalJoints(float z,float depth,float width){
            for(int k=-3;k<=3;k++)Patch(k*7.5f,z,.065f,depth,0x999587,.006f);
            for(float s=8;s<depth-.1f;s+=12)Patch(0,z+s-depth*.5f,width,.07f,0x9c9a8b,.007f);
        }

        void CapitalEnd(string id,int dir,float half,float width,float edge,bool east,bool west,
                        int slab,int tar,bool lit,PapiGuide guide){
            float Z(float s)=>dir*(s-half);
            float pad=CapitalPad(id),concrete=400;
            bool centre=!east && !west;
            if(west){
                Patch(0,Z(concrete*.5f),width,concrete,slab,0,56);
                if(near)CapitalJoints(Z(concrete*.5f),concrete,width);
            }
            Patch(0,Z(-pad*.5f),edge*2,pad,east?0xb3ae9c:west?0x85867b:0x626b6a,-.012f);
            for(int t=-1;t<=1;t+=2){
                // No visible chevrons on the central asphalt runway's dark end pads.
                if(!centre){
                    Vector3 C(float x,float s)=>V(dir*x,.036f,Z(-s));
                    for(float s=-13;s<pad;s+=30){
                        float l=Mathf.Max(0,-s),r=Mathf.Min(west?24.5f:22,pad-1.45f-s);
                        float x=t<0?-r:l,y=t<0?-l:r;
                        m.Face(C(x,s+Mathf.Abs(x)+1.4f),C(x,s+Mathf.Abs(x)),
                               C(y,s+Mathf.Abs(y)),C(y,s+Mathf.Abs(y)+1.4f),0xe4c961);
                    }
                }
                float pitch=west?3.65f:3.4f;
                for(int j=0;j<(west?6:8);j++)Patch(t*(.75f+j)*pitch,Z(21),pitch*.5f,30,White);
                float aim=id=="01"?438:id=="19"?415:id=="36R"?426:420;
                Patch(t*(west?12:15),Z(aim+(west?22.5f:30)),west?6:9,west?45:60,White);
                for(int j=1;j<=6;j++){
                    if(j==3)continue;
                    int bars=j<=2?3:j==4?2:1;
                    float x=west?10:10.5f;
                    if(near)for(int k=0;k<bars;k++)Patch(t*(x+3.5f*k),Z(j*150+11.25f),1.8f,22.5f,White);
                    else Patch(t*(x+1.75f*(bars-1)),Z(j*150+11.25f),1.8f*bars,22.5f,White);
                }
            }
            CapitalLegend(id,dir,half,centre);
            CapitalWear(dir,half,east,west,concrete,slab,tar,id=="36L");
            if(!lit)return;
            if(near && guide.Station>0 && guide.Station<half){
                for(int bank=-1;bank<=1;bank+=2)if(guide.Bank(bank)){
                    float b=guide.Lateral(width,guide.Count-1)+1.4f;
                    Box(b-edge,3.4f,CapitalFoot(id),-.07f,0x797769,0,-dir*bank*(edge+b)*.5f,Z(guide.Station));
                }
            }
            // AD 2.14. Only northbound arrivals see TDZL and the inner red rows.
            PrecisionArray(dir,half,pad,id=="01" || id=="36L" || id=="36R",width,!centre,CapitalFoot(id));
        }

        void CapitalLegend(string id,int dir,float half,bool small){
            float scale=small?.5f:1;
            void Mark(char c,float x,float s){
                Vector3 P(float u,float v)=>V(dir*(x+u)*scale,.036f,dir*(s+v*scale-half));
                void B(float a,float b,float w,float h,float lean=0)=>
                    m.Face(P(a,b),P(a+lean,b+h),P(a+lean+w,b+h),P(a+w,b),White);
                if(c=='1'){B(2.9f,0,1.7f,18);B(1.65f,14,1.25f,3);return;}
                if(c=='L'){B(0,0,6,3);B(0,3,1.6f,15);return;}
                B(0,15,6,3);
                if(c=='R'){
                    B(0,0,1.6f,15);B(1.6f,7.5f,4.4f,3);
                    B(4.4f,10.5f,1.6f,4.5f);B(4.4f,0,1.6f,7.5f,-2.5f);return;
                }
                if(c=='9'){
                    B(0,9,6,3);B(0,12,1.6f,3);B(4.4f,12,1.6f,3);
                    B(4.4f,4,1.6f,5);B(.8f,0,1.6f,4,3.6f);return;
                }
                B(0,0,6,3);
                if(c=='0'){B(0,3,1.6f,12);B(4.4f,3,1.6f,12);return;}
                B(c=='3'?1.7f:0,7.5f,c=='3'?4.3f:6,3);B(4.4f,3,1.6f,4.5f);
                if(c!='3'){B(0,3,1.6f,4.5f);B(0,10.5f,1.6f,4.5f);}
                if(c!='6')B(4.4f,10.5f,1.6f,4.5f);
            }
            if(id.Length==3)Mark(id[2],-3,48);
            float start=id.Length==2?48:small?63:72;
            Mark(id[0],-8.5f,start);Mark(id[1],2.5f,start);
        }

        void CapitalWear(int dir,float half,bool east,bool west,float change,int slab,int tar,bool south){
            // The deepest rubber deposits occur on the pale eastern approach ends.
            // Break the west tracks at each concrete/asphalt joint.
            float peak=east?380:west?305:366,end=east?1310:west?960:1140;
            int floor=east || west?slab:tar,ink=east?0x233032:west?0x273134:0x252c2f;
            int mid=west?0x2a3336:ink;
            for(int t=-1;t<=1;t+=2){
                int count=near?10:1;
                for(int k=0;k<count;k++){
                    float x=k==0?0:.75f+k*(west?.4f:.84f),w=k==0?(east?11.8f:west?south?6.3f:4.8f:8):.085f+.054f*(k%3);
                    float start=(west && south?80:east?173:143)+(k*47+13*t+17)%83;
                    float hi=k==0?.012f:.016f;
                    int dark=k==0?ink:k%3==0?ink+0x0c0c0c:ink-0x080808;
                    Vector3 P(float u,float s)=>V(dir*t*(x+u*w),hi,dir*(s-half));
                    void Band(float a,float b,float f,float g,int c,int d){
                        float l=k==0?0:-1;
                        int i=m.V.Count;
                        var A=P(l*f,a);var B=P(l*g,b);var C=P(g,b);var D=P(f,a);
                        if(t>0)m.Face(A,B,C,D,c);
                        else m.Face(D,C,B,A,c);
                        m.SetTint(i+1,d);m.SetTint(i+2,d);
                    }
                    Band(start,peak,.76f,1,floor,dark);
                    float split=west?change:east?745:660;
                    Band(peak,split,1,1,dark,k==0?mid:dark);
                    Band(split,end+(k*37+9*t)%111,1,.53f,west?0x2c3538:k==0?mid:dark,east?slab:tar);
                }
            }
        }
    }
}
