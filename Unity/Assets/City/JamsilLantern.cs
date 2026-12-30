using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void Lotte(){
            new JamsilLantern(m,origin,yaw,glass,far).Build();
        }

        // Lotte World Tower, Seoul. Elevation stations are fitted in metres
        // to the two principal elevations. Seam widths, panels, stair flights
        // and equipment are estimates. The bridge spans the two open tips.
        sealed class JamsilLantern:Form {
            const int Alloy=0xc8d0d0,Return=0x395567,Ceramic=0xdfdfd2,Ink=0x223a4b,
                      Blue=0x618ca1,Tin=0x92a7b4,Slate=0x556a74;
            const float Pi=Mathf.PI,Floor=23.4f,Roof=497.6f,Deck=541;
            const int Rows=118,Quads=12;
            const float Rise=(Roof-Floor)/Rows;
            static readonly Vector3 Up=Vector3.up;
            readonly bool near;
            readonly Batch clear;
            public JamsilLantern(Batch b,Vector3 pos,float a,Batch windows,bool far):base(b,pos,a){
                near=!far;clear=windows;
            }

            static float Radius(float h){
                float t=h/555;
                return 37.3f-1.6f*t-23.9f*t*t;
            }
            // Mirror in the centre of the two main slots. Half an elevation
            // includes the curved side return, with its own optical normal.
            static Vector3 Plan(float h,int i,int face,float offset=0){
                float t=h/555;
                float a=i*Pi/(2*Quads);
                float x=Mathf.Sin(a),z=Mathf.Cos(a);
                float n=2.01f+2.95f*(1-t)*(1-t);
                float r=Radius(h)*Mathf.Pow(Mathf.Pow(Mathf.Abs(x),n)+Mathf.Pow(Mathf.Abs(z),n),-1/n)+offset;
                var v=V(x*r,h,z*r);
                switch(face&3){
                    case 0:return v;
                    case 1:return V(v.z,h,-v.x);
                    case 2:return V(-v.x,h,-v.z);
                    default:return V(-v.z,h,v.x);
                }
            }
            void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint){
                if(near && clear!=null)clear.Face(World(a),World(b),World(c),World(d),tint,18);
                else Quad(a,b,c,d,tint,18);
            }
            void Strip(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int power){
                Quad(a,b,c,d,tint,5);
                for(int j=m.V.Count-4;j<m.V.Count;j++)m.SetLamp(j,(byte)power);
            }
            void Occupied(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int style,int key,int width,int row,int levels){
                m.Face(World(a),World(b),World(c),World(d),tint,style,
                       1.65f*width,3.9f*levels,3.9f*row,1.65f*key);
            }
            // A row is a physical glass course, not a numbered guest floor.
            static int Finish(int row){
                switch(row){
                    case 16:case 17:case 33:case 34:case 54:case 55:
                    case 77:case 78:case 95:case 96:case 108:case 109:
                    case 117:return 40;
                }
                if(row>=110)return 47;
                return row>=56 && row<95?4:3;
            }

            void Shell(int face){
                int rows=0;
                while(rows<Rows){
                    int style=Finish(rows);
                    int count=1;
                    if(!near)while(count<5 && rows+count<Rows && Finish(rows+count)==style)count++;
                    float y=Floor+rows*Rise,h=Floor+(rows+count)*Rise;
                    float top=h-.30f*count;
                    int pitch=rows<56?3:rows<97?2:1;
                    int tone=style==4?0x7294a2:style==47?0x486b85:0x6a91a5;
                    int module=face*40;
                    for(int i=0;i<Quads;i++){
                        var a=Plan(y,i,face);var b=Plan(y,i+1,face);
                        var c=Plan(top,i+1,face);var d=Plan(top,i,face);
                        var cap=Plan(h,i+1,face);var end=Plan(h,i,face);
                        bool seam=((face&1)==0?i==0:i==Quads-1);
                        bool grille=style==40 && (i>=4 && i<=9);
                        int outside=style==40?4:style;
                        if(seam){
                            // Pale calligraphic line with deep horizontal
                            // openings where the mechanical zones meet it.
                            Quad(a,b,c,d,style==40?Ink:0x8fa7b2,style==40?40:18);
                        }else if(grille)Quad(a,b,c,d,Return,40);
                        else Occupied(a,b,c,d,tone,outside,module,pitch,rows+5,count);
                        Quad(d,c,cap,end,style==40?Alloy:0x526b7a,41);
                        if(near){
                            if(grille){
                                for(int k=1;k<=2;k++){
                                    float z0=.333f*k;
                                    var p=Vector3.Lerp(a,d,z0);var q=Vector3.Lerp(b,c,z0);
                                    var n=Vector3.Cross(b-a,d-a).normalized*.055f;
                                    Quad(p+n,q+n,q+n+Up*.13f,p+n+Up*.13f,Alloy,41);
                                }
                            }else if(!seam){
                                for(int j=1;j<pitch;j++){
                                    var p=Vector3.Lerp(a,b,(float)j/pitch);
                                    var q=Vector3.Lerp(d,c,(float)j/pitch);
                                    var n=Vector3.Cross(b-a,d-a).normalized*.024f;
                                    var t=(b-a).normalized*.056f;
                                    Quad(p+n-t,p+n+t,q+n+t,q+n-t,Tin,41);
                                }
                            }
                        }
                        module+=pitch;
                    }
                    rows+=count;
                }
                // Full-height ceramic fins. Major lines continue past the
                // mechanical rows. The small cap face takes the highlight.
                int slices=near?30:10;
                for(int i=0;i<Quads;i++){
                    bool slot=(face%2==0?i==0:false);
                    if(!near && !slot && i%3!=0)continue;
                    for(int k=0;k<slices;k++){
                        float lo=Floor+(Roof-Floor)*k/slices;
                        float hi=Floor+(Roof-Floor)*(k+1)/slices;
                        var a=Plan(lo,i,face,.03f);var b=Plan(hi,i,face,.03f);
                        var u=Plan(lo,i,face,slot?.58f:.32f);
                        var v=Plan(hi,i,face,slot?.58f:.32f);
                        var t=Vector3.Cross(Up,u-a).normalized*(slot?.37f:.105f);
                        if(near){
                            Quad(a-t,u-t,v-t,b-t,Slate,41);
                            Quad(a+t,b+t,v+t,u+t,Tin,41);
                        }
                        Quad(u-t,u+t,v+t,v-t,slot?Alloy:Ceramic,41);
                        if(slot && k>1){
                            var n=(u-a).normalized*.018f;
                            Strip(u+n-t*.16f,u+n+t*.16f,v+n+t*.16f,v+n-t*.16f,0xffebcb,95);
                        }
                    }
                }
            }

            void Lobby(){
                // Set the four corner piers in front of the recessed lobby.
                for(int face=0;face<4;face++)for(int i=0;i<Quads;i++){
                    var a=Plan(.12f,i,face,-1.35f);var b=Plan(.12f,i+1,face,-1.35f);
                    var d=Plan(Floor,i,face);var c=Plan(Floor,i+1,face);
                    var u=Plan(.12f,i,face);var v=Plan(.12f,i+1,face);
                    Quad(u-Up*2.7f,v-Up*2.7f,v,u,Slate);
                    Quad(u,v,b,a,Tin);
                    int count=near?5:1;
                    for(int j=0;j<count;j++){
                        var x=Vector3.Lerp(a,d,(float)j/count);
                        var z=Vector3.Lerp(b,c,(float)j/count);
                        var l=Vector3.Lerp(a,d,(float)(j+1)/count);
                        var r=Vector3.Lerp(b,c,(float)(j+1)/count);
                        Occupied(x,z,r,l,j==0?Blue:Return,47,40*face+3*i,3,j,near?1:5);
                        if(near){
                            var t=Vector3.Cross(b-a,Up).normalized*.05f;
                            Quad(l+t-Up*.18f,r+t-Up*.18f,r+t,l+t,Alloy,41);
                            for(int k=1;k<3;k++){
                                var o=Vector3.Lerp(x,z,k/3f)+t;
                                var p=Vector3.Lerp(l,r,k/3f)+t;
                                var q=(z-x).normalized*.06f;
                                Quad(o-q,o+q,p+q,p-q,Tin,41);
                            }
                        }
                    }
                    if(near || i%3==0)Beam(u,d+Vector3.ProjectOnPlane(u,Up).normalized*.15f,
                        i==6?.67f:.245f,i==6?Ceramic:Alloy,41,near?8:4);
                }
                // Glass canopies cantilever from the lower curtain. The
                // shallow ridge sheds water to two continuous edge channels.
                for(int sign=-1;sign<=1;sign+=2){
                    int spans=near?16:4;
                    for(int j=0;j<spans;j++){
                        float x=-13+26f*j/spans,w=26f/spans;
                        float h=6.15f-.047f*Mathf.Abs(x);
                        float h1=6.15f-.047f*Mathf.Abs(x+w);
                        var p=V(x*sign,h,36.2f*sign);var q=V((x+w)*sign,h1,36.2f*sign);
                        var r=q+V(0,-.5f,6.4f*sign);var s=p+V(0,-.5f,6.4f*sign);
                        Pane(p,s,r,q,0x73909f);
                        Beam(s,r,.108f,Alloy,41,4);
                        if(near){
                            Beam(p,s,.086f,Tin,41,4);
                            if(j%4==0)Beam(p+Up*2.5f,s,.045f,Slate,41,4);
                            Strip(s-Up*.15f,r-Up*.15f,r-Up*.09f,s-Up*.09f,0xffdfae,128);
                        }
                    }
                    if(near)for(int k=-1;k<=1;k++){
                        float x=k*6.2f;
                        Drum(16,1.62f,1.62f,.14f,3.35f,Blue,18,x,37*sign);
                        Drum(16,1.68f,1.68f,3.35f,3.58f,Alloy,41,x,37*sign);
                        for(int j=0;j<8;j++){
                            float a=j*Pi/4;
                            Box(.08f,.08f,.14f,3.35f,Alloy,41,x+1.63f*Mathf.Sin(a),37*sign+1.63f*Mathf.Cos(a));
                        }
                    }
                }
            }
            static Vector3 Wing(float h,float u,int side,float offset=0){
                float f=(h-Roof)/(Deck-Roof);
                float gap=.36f+5.14f*Mathf.Sin(Mathf.Min(1,f)*Pi*.5f);
                float r=Radius(h);
                float start=Mathf.Asin(gap/r);
                float angle=start+(Pi-2*start)*u;
                return V(side*(r+offset)*Mathf.Sin(angle),h,side*(r+offset)*Mathf.Cos(angle));
            }
            // The two halves have no flat glass closing the slot. Their
            // exposed inner chords carry stairs, ladders and service decks.
            void Lantern(int side){
                const int slices=18;
                const float crest=553.4f;
                int bays=near?16:8;
                int levels=near?slices:6;
                for(int i=0;i<bays;i++)for(int row=0;row<levels;row++){
                    float y=Roof+(crest-Roof)*row/levels;
                    float h=Roof+(crest-Roof)*(row+1)/levels;
                    float u=(float)i/bays,v=(float)(i+1)/bays;
                    var a=Wing(y,u,side);var b=Wing(y,v,side);var c=Wing(h,v,side);var d=Wing(h,u,side);
                    if(y<511 || (i%4!=1 && i%4!=2))Pane(a,b,c,d,0x6b8695);
                    // Wash the outside of the blade, leaving the stair behind
                    // it in shadow. Choose the same wash at both distances.
                    var rail=Wing(y,u,side,.327f);
                    var head=Wing(h,u,side,.327f);
                    var w=(b-a).normalized*(near?.124f:.233f);
                    int wash=y<516?0x869abe:y<536?0xb2c6ed:0xbdd9ee;
                    Strip(rail-w,rail+w,head+w,head-w,wash,74+(int)(84f*(y-Roof)/(crest-Roof)));
                    if(near){
                        var l=Wing(y,u,side,.31f); var r=Wing(h,u,side,.31f);
                        var t=(b-a).normalized*(i==0?.38f:.141f);
                        Quad(l-t,l+t,r+t,r-t,Ceramic,41);
                        Quad(a-t,l-t,r-t,d-t,Slate,41);
                        Quad(a+t,d+t,r+t,l+t,Tin,41);
                        if(row%3==0 || row==levels-1){
                            var m0=Wing(h,u,side,-.12f);var m1=Wing(h,v,side,-.12f);
                            Beam(m0,m1,.15f,Tin,41,4);
                        }
                        var x=Wing(y,u,side,-.09f);var z=Wing(y,v,side,-.09f);
                        Quad(z,x,x+Up*.105f,z+Up*.105f,Slate,41);
                    }else if(i%2==0)Beam(a,d,.17f,Ceramic,41,4);
                    if(row==levels-1)Beam(d,c,.255f,Alloy,41,5);
                }
                for(int k=0;k<6;k++){
                    float y=Roof+(crest-Roof)*k/6,h=Roof+(crest-Roof)*(k+1)/6;
                    for(int edge=0;edge<=1;edge++){
                        var a=Wing(y,edge,side);var b=Wing(h,edge,side);
                        Beam(a,b,.46f,Alloy,41,6);
                        var front=V(0,0,side*(edge==0?1:-1));
                        var rim=Vector3.Cross(Up,front)*.225f;
                        var c0=a+front*.49f;var c1=b+front*.49f;
                        Strip(c0-rim,c0+rim,c1+rim,c1-rim,0xb9d3fb,132);
                        var c=Wing(h,edge==0?.22f:.78f,side,-1.1f);
                        if(near){
                            var d=Wing(y,edge==0?.22f:.78f,side,-1.1f);
                            Beam(d,c,.18f,Slate,41,4);
                            Beam(a,c,.125f,Tin,41,5);
                            Beam(d,b,.105f,Alloy,41,4);
                            Beam(a,d,.21f,Tin,41,4);
                        }
                    }
                    if(near)for(int j=0;j<4;j++){
                        float u=.25f+.125f*j;
                        var a=Wing(y,u,side,-.75f);var b=Wing(h,u+.125f,side,-.75f);
                        var c=Wing(y,u+.125f,side,-.75f);var d=Wing(h,u,side,-.75f);
                        Beam(a,d,.18f,Slate,41,4);
                        if(((k+j)&1)==0)Beam(a,b,.139f,Alloy,41,4);
                        else Beam(c,d,.139f,Alloy,41,4);
                    }
                }
                // Stair pairs stop at each landing. The cross-passage at
                // 541 m is reached from either side without sealing the void.
                const float step=(Deck-Roof)/12;
                for(int j=0;j<15;j++){
                    float h=Roof+j*step;
                    float x=side*7.72f;
                    int s=(j&1)==0?1:-1;
                    Box(3.8f,2.24f,h-.23f,h,Slate,41,x,-s*3.15f);
                    if(near){
                        float x1=x+.94f*s*side;
                        var a=V(x1,h,-s*2.1f);var b=V(x1,h+step,s*2.1f);
                        for(int t=-1;t<=1;t+=2){
                            var off=Vector3.right*t*.73f;
                            Beam(a+off,b+off,.10f,Slate,41,4);
                            Beam(a+off+Up,b+off+Up,.036f,Alloy,41,4);
                            for(int post=0;post<=3;post++){
                                var p=Vector3.Lerp(a,b,post/3f)+off;
                                Beam(p,p+Up,.033f,Alloy,41,4);
                            }
                        }
                        for(int tread=1;tread<=18;tread++){
                            var p=Vector3.Lerp(a,b,tread/18f);
                            Box(1.46f,.252f,p.y-.064f,p.y,Tin,41,p.x,p.z-s*.117f);
                        }
                        if(j%2==0){
                            Box(3.86f,.08f,h-.19f,h-.11f,0xf8cf96,5,x,-s*4.29f);
                        }
                    }else Beam(V(x,h,-s*2.1f),V(x,h+step,s*2.1f),.42f,Slate,41,4);
                }
                Box(1.86f,4.06f,Deck-.23f,Deck,Slate,41,6.75f*side);
                Box(3.8f,2.24f,Deck-.23f,Deck,Slate,41,7.72f*side,3.15f);
                Box(3.8f,2.24f,Roof+15*step-.23f,Roof+15*step,Slate,41,7.72f*side,3.15f);
                for(int e=-1;e<=1;e+=2){
                    Box(.42f,.42f,Roof,553.1f,Tin,41,5.97f*side,4.24f*e);
                    Box(.34f,.34f,Roof,553.1f,Alloy,41,9.45f*side,4.24f*e);
                    Box(4.16f,2.1f,552.7f,553.12f,Slate,41,7.72f*side,3.15f*e);
                    var p=Wing(crest,e>0?.155f:.845f,side);
                    Beam(p,p+Up*1.36f,.064f,Alloy,41,6);
                    Drum(8,.14f,.13f,554.69f,555,0x71221d,0,p.x,p.z);
                    m.ObstructionHead(World(V(p.x,554.845f,p.z)));
                }
            }
            void Bridge(){
                Box(11.7f,1.71f,Deck-.18f,Deck,Slate,41);
                if(near)for(int j=0;j<73;j++)
                    Box(.094f,1.68f,Deck,Deck+.023f,Tin,41,-5.76f+j*.16f);
                for(int s=-1;s<=1;s+=2){
                    float z=s*.84f;
                    Box(11.74f,.1f,Deck-.29f,Deck,Alloy,41,0,z);
                    Box(11.74f,.082f,Deck+1.24f,Deck+1.31f,Alloy,41,0,z);
                    Box(11.74f,.09f,Deck+1.19f,Deck+1.236f,0xe2c49c,5,0,z);
                    int count=near?12:4;
                    for(int i=0;i<=count;i++)
                        Box(.069f,.069f,Deck,Deck+1.29f,Slate,41,11.64f*i/count-5.82f,z);
                    if(near)for(int i=1;i<=5;i++)
                        Box(11.72f,.025f,Deck+.2f*i,Deck+.2f*i+.023f,Tin,41,0,z);
                }
            }
            public void Build(){
                Lobby();
                for(int f=0;f<4;f++)Shell(f);
                Drum(48,Radius(Roof)+.03f,Radius(Roof)+.03f,Roof-.08f,Roof+.04f,Slate,41);
                Lantern(1);
                Lantern(-1);
                Bridge();
            }
        }
    }
}
