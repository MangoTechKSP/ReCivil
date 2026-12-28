using UnityEngine;

namespace ReCivil
{
    // Local +Z runs from the low-numbered threshold to the high-numbered one.
    // Paint and lamps share one vertex-coloured mesh with the structures.
    public sealed class AirfieldArt : Form
    {
        const int Asphalt=0x45484b, Concrete=0x898c8b, Yellow=0xeeb733;
        readonly bool near;
        AirfieldArt(Batch b,bool detail):base(b,Vector3.zero){near=detail;}

        public static void Build(Batch b,float length,float width,string low,string high,
                                 bool lighted,bool primary,bool detail,string ident)
        {
            var art=new AirfieldArt(b,detail);
            art.Strip(length,width,low,high,lighted);
            if(primary)art.Concourse(length,width,ident);
        }

        void Patch(float x,float z,float w,float d,int color,float y=.036f,int style=0)
        {
            float a=x-w/2,b=x+w/2,c=z-d/2,e=z+d/2;
            m.Face(V(a,y,c),V(a,y,e),V(b,y,e),V(b,y,c),color,style);
        }

        void Strip(float length,float width,string low,string high,bool lighted)
        {
            float end=length/2,edge=width/2;
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,Asphalt,0);
            for(int s=-1;s<=1;s+=2){
                Patch(s*(edge-.55f),0,.85f,length,White);
                if(near){
                    // Rubber deposits run along the two main gear paths.
                    for(int j=0;j<4;j++)
                        for(int t=-1;t<=1;t+=2)
                            Patch(t*(width*.105f+j*.42f),s*(end*.53f+j*8),.38f,
                                end*(.44f-.035f*j),j==1?0x2c2e30:0x37393b,.014f);
                    if(lighted)for(float z=0;z<end-12;z+=60){
                        if(z==0 && s<0)continue;
                        for(int t=-1;t<=1;t+=2)
                            Patch(t*(edge+1.2f),s*z,.92f,.92f,z>end-500?0xffcb64:White,.17f,5);
                    }
                }
                int count=width>=55?8:width>=40?6:width>=28?4:3;
                float pitch=(edge-1.5f)/(count+.5f);
                for(int t=-1;t<=1;t+=2){
                    if(near)for(int i=0;i<count;i++)
                        Patch(t*pitch*(i+1),s*(end-21),pitch*.58f,29,White);
                    float aim=Mathf.Min(length*.21f,328);
                    Patch(t*width*.23f,s*(end-aim),Mathf.Min(6,width*.13f),43,White);
                    if(near)for(int k=1;k<=5;k++){
                        float mark=150*k;
                        if(mark>end-100 || Mathf.Abs(mark-aim)<62)continue;
                        for(int j=0;j<3-(k-1)/2;j++)
                            Patch(t*width*(.17f+.052f*j),s*(end-mark),width*.032f,22,White);
                    }
                }
                if(near){
                    Designator(s<0?low:high,-s,end,width);
                    if(lighted)for(int j=-5;j<=5;j++){
                        Patch(j*width*.085f,s*(end-2),.85f,.9f,0x65ff96,.13f,5);
                        Patch(j*width*.085f,s*(end-.4f),.85f,.9f,0xff3822,.13f,5);
                    }
                } else Patch(0,s*(end-18),width*.83f,23,0xc0bfba);
            }
            for(float z=0;z<end-111;z+=60){
                Patch(0,z,.92f,30,White);
                if(z>0)Patch(0,-z,.92f,30,White);
            }
        }

        // Seven strokes numbered clockwise from the top with a central crossbar.
        static readonly int[] Digits={63,6,91,79,102,109,125,7,127,111};
        void Designator(string id,int dir,float end,float width)
        {
            float scale=Mathf.Min(1,width/22);
            if(string.IsNullOrEmpty(id))return;
            if(id.Length==1 || !char.IsDigit(id[1]))id="0"+id;
            for(int i=0;i<id.Length;i++){
                char c=id[i];
                if((c<'0' || c>'9') && c!='L' && c!='R' && c!='C')continue;
                int mask=c=='L'?56:c=='C'?57:c=='R'?115:Digits[c-'0'];
                float x=i==2?0:(i==0?-4.3f:4.3f)*scale;
                float z=i==2?52:76;
                for(int j=0;j<7;j++){
                    if((mask & (1<<j))==0)continue;
                    bool horizontal=j==0 || j==3 || j==6;
                    float dx=horizontal?0:(j<=2?2.55f:-2.55f);
                    float dz=j==0?8:j==3?-8:j==6?0:j==1||j==5?4:-4;
                    Patch(dir*(x+dx*scale),dir*(z+dz-end),(horizontal?6.5f:1.4f)*scale,
                          horizontal?1.65f:6.35f,White);
                }
                if(c=='R')for(int j=0;j<8;j++)
                    Patch(dir*(j*.36f)*scale,dir*(z-j-1-end),1.4f*scale,1f,White,.052f);
            }
        }

        // Hub-specific silhouettes, compressed to the procedural apron footprint.
        bool HubRoof(string id,float span,int bays)
        {
            switch(id){
                case "KDEN":
                    // Paired saddle membranes taper to steel mast caps.
                    for(int i=0;i<bays;i++)for(int side=-1;side<=1;side+=2){
                        float z=44*(i+.5f)-span/2,x=264+side*16;
                        float top=36+((i==0 || i==bays-1)?-5:i%2*3);
                        var rim=Rect(32,44,17.02f,x,z);
                        var waist=Rect(11,14,21.6f,x,z);
                        var cap=Rect(1.3f,1.3f,top,x,z);
                        Loft(rim,waist,0xe4e6df,0,false);
                        Loft(waist,cap,0xf4f2e6);
                        if(near){
                            Beam(V(x,top-.3f,z),V(x,top+3,z),.18f,Dark,0,4);
                            for(int k=0;k<4;k++){
                                Beam(rim[k],waist[k],.14f,Steel,0,4);
                                Beam(waist[k],cap[k],.12f,Steel,0,4);
                            }
                        }
                    }
                    return true;
                case "ZBAD":
                    // Six copper lobes rise to a central glazed oculus.
                    int sides=near?72:24;
                    var edge=Ring(sides,1,17.1f);
                    var shoulder=Ring(sides,1,25);
                    var well=Ring(sides,9,33,0,2.3f,264);
                    for(int i=0;i<sides;i++){
                        float angle=-2*Mathf.PI*i/sides;
                        float lobe=Mathf.Pow(.5f+.5f*Mathf.Cos(6*angle),2);
                        Vector3 d=V(42*Mathf.Cos(angle),0,span*.49f*Mathf.Sin(angle));
                        edge[i]=V(264,17.1f,0)+d*(.52f+.48f*lobe);
                        shoulder[i]=V(264,24+4*lobe,0)+d*(.36f+.29f*lobe);
                    }
                    Loft(edge,shoulder,0xc59360,0,false);
                    Loft(shoulder,well,0xe1b377,0,false);
                    Loft(well,Ring(sides,7,34,0,2.3f,264),0x547a87,3);
                    if(near)for(int i=0;i<sides;i+=12){
                        Beam(edge[i],shoulder[i],.9f,0x6593a4,0,6);
                        Beam(shoulder[i],well[i],.9f,0x6593a4,0,6);
                    }
                    return true;
                case "EGLL":
                    // Shallow T5 vault, exposed arch ends and forked outriggers.
                    int steps=near?16:8;
                    float end=span/2+2;
                    for(int j=0;j<steps;j++){
                        float u=2f*j/steps-1,v=2f*(j+1)/steps-1;
                        var a=V(264+34*u,29-11*u*u,-end);
                        var b=V(264+34*v,29-11*v*v,-end);
                        var dz=V(0,0,2*end);
                        Quad(a,a+dz,b+dz,b,j==steps/2 || j==steps/2-1?Glass:0xc4cfd5);
                        Quad(V(a.x,16.8f,-end),a,b,V(b.x,16.8f,-end),Glass,3);
                        Quad(V(b.x,16.8f,end),b+dz,a+dz,V(a.x,16.8f,end),Glass,3);
                        if(near)for(int k=0;k<=bays;k++){
                            Vector3 offset=V(0,.18f,2*end*k/bays);
                            Beam(a+offset,b+offset,.28f,White,0,4);
                        }
                    }
                    if(near)for(int k=0;k<bays;k++)for(int side=-1;side<=1;side+=2){
                        float z=44*(k+.5f)-span/2;
                        var foot=V(264+side*36,0,z);
                        Beam(foot,foot+V(-side*2,18,10),.55f,White);
                        Beam(foot,foot+V(-side*2,18,-10),.55f,White);
                    }
                    return true;
                case "OMDB":
                    // Tapered silver shell with a recessed longitudinal skylight.
                    int count=near?40:12;
                    float radius=span*.495f;
                    var shell=Ring(count,34,17.1f,0,radius/34,264);
                    for(int j=1;j<=4;j++){
                        float a=j*.31f,r=34*Mathf.Cos(a);
                        var next=Ring(count,r,17.1f+18*Mathf.Sin(a),0,radius/34,264);
                        Loft(shell,next,j==1?0x476979:0xc7ccce,0,false);
                        if(near)for(int k=0;k<count;k+=2)
                            Beam(shell[k],next[k],.32f,White,0,5);
                        shell=next;
                    }
                    Loft(shell,Ring(count,8,33,0,radius/34,264),0x507689,3);
                    return true;
                default:return false;
            }
        }

        void Concourse(float length,float width,string ident)
        {
            int key=0;
            foreach(char c in ident ?? string.Empty)key=(key*31+c)%997;
            int bays=length>=3000?8:length>=1900?6:4;
            float span=bays*44,edge=width/2;
            int shell=key%3==0?0xc7b49b:key%3==1?0xbccbd0:White;
            Patch(105,0,24,length-80,0x5a5c5b,-.02f);
            Patch(218,0,202,span+32,Concrete,-.025f);
            Patch(105,0,.37f,length-80,Yellow);
            for(int side=-1;side<=1;side+=2){
                float exit=side*(length/2-53);
                Patch((edge+93)/2,exit,93-edge,26,0x5a5c5b,-.019f);
                Patch((edge+105)/2,exit,105-edge,.4f,Yellow,.05f);
                if(near){
                    Patch(edge+21,exit,.4f,22,Yellow);
                    Patch(edge+22,exit,.4f,22,Yellow);
                    for(int i=-5;i<=5;i++)Patch(edge+24,exit+i*2,1.8f,1,Yellow);
                }
            }

            // Arrivals, departure glazing and projecting eaves.
            Box(56,span,-3,5,Dark,0,264);
            Box(56,span,5,16,0x507480,3,264);
            Box(65,span+6,16,17,shell,0,264);
            Box(26,span*.7f,-2,9,Glass,3,304.8f);
            Box(29,span*.7f+3,9,10,Steel,0,305);
            bool hub=HubRoof(ident,span,bays);
            if(!hub && key%3==1)Drum(near?24:10,31,26,16.95f,25,Glass,3,263,0,1.5f);
            for(int i=0;i<bays;i++){
                float z=44*(i+.5f)-span/2;
                if(!hub && key%3==0)Loft(Rect(64,42,17,264,z),Rect(48,9,24,264,z),shell);
                else if(!hub && key%3==2)Box(43,8,17,18,Glass,0,265,z);
                if(!near)continue;
                for(int j=-2;j<=2;j++){
                    float p=z+j*8.8f;
                    Beam(V(233,0,p),V(233,16,p),.42f,White,0,5);
                    Beam(V(233,11,p),V(233,16,p+4),.23f,Steel,0,4);
                }
                // A telescoping bridge, support bogie and docking hood at each stand.
                Box(16,4,4,7.7f,Steel,0,228,z+9);
                Box(12,3.5f,4.2f,7.4f,Glass,3,215,z+9);
                Box(4,5,3.9f,7.8f,Dark,0,209,z+9);
                Drum(6,.7f,.7f,0,4.2f,Steel,0,213,z+9);
                Box(2.5f,3.2f,0,.9f,Dark,0,213,z+9);
                Patch(155,z,100,.38f,Yellow,.048f);
                for(int j=0;j<3;j++)Patch(204-j*3,z,.32f,4+j,Yellow,.059f);
                Patch(181,z-21,93,.22f,White);
                if(hub)continue;
                Box(8,6,17,19,Steel,0,284,z+14);
                Box(7,5,19,19.2f,Dark,0,284,z+14);
            }

            float h=24+4*bays,zTower=span/2+23;
            int n=near?16:8;
            Drum(n,7,4,-4,h,Pale,0,263,zTower);
            Drum(n,4,11,h,h+5,Steel,0,263,zTower);
            Drum(n,11,13,h+5,h+11,0x34525e,3,263,zTower);
            Drum(n,14,12,h+11,h+12,White,0,263,zTower);
            if(!near)return;
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n;
                Vector3 c=V(263,h,zTower);
                Beam(c+Polar(11.1f,5,a),c+Polar(13.1f,11,a),.18f,Dark,0,4);
            }
            Drum(6,.35f,.2f,h+12,h+24,Steel,0,263,zTower);
            Drum(6,.5f,.5f,h+24,h+25,0xff4030,5,263,zTower);
            Ball(269,h+15,zTower,3.3f,3.3f,White,0,6);
        }
    }
}
