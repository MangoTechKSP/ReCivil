using UnityEngine;

namespace ReCivil
{
    // Local +Z runs from the low-numbered threshold to the high-numbered one.
    // Paint and lamps share one vertex-coloured mesh with the structures.
    public sealed partial class AirfieldArt : Form
    {
        const int Asphalt=0x45484b, Concrete=0x898c8b, Yellow=0xeeb733;
        readonly bool near;
        AirfieldArt(Batch b,bool detail):base(b,Vector3.zero){near=detail;}

        public static void Build(Batch b,float length,float width,string low,string high,
                                 bool lighted,bool primary,bool detail,string ident,
                                 float lowOffset=0,float highOffset=0,bool concrete=false)
        {
            var art=new AirfieldArt(b,detail);
            if(!(lowOffset>=0 && highOffset>=0 && length-lowOffset-highOffset>=400))
                throw new System.ArgumentException("Invalid runway thresholds");
            art.Strip(length,width,low,high,lighted,lowOffset,highOffset,concrete);
            if(lighted)art.Approach(length,width,lowOffset,highOffset);
            if(primary)art.Concourse(length,width,ident);
        }

        void Patch(float x,float z,float w,float d,int color,float y=.036f,int style=0)
        {
            float a=x-w/2,b=x+w/2,c=z-d/2,e=z+d/2;
            m.Face(V(a,y,c),V(a,y,e),V(b,y,e),V(b,y,c),color,style);
        }

        static float Aim(float usable)=>Mathf.Min(usable*.21f,328);

        // Chevron arms on the portion of pavement before the landing threshold.
        void Arrows(int s,float limit,float offset,float width)
        {
            if(offset<6)return;
            Patch(0,s*(limit-offset),width-2,2.1f,White,.055f);
            if(!near || offset<19)return;
            int count=Mathf.Max(1,Mathf.FloorToInt(offset/62));
            float step=(offset-4)/count,head=Mathf.Min(8,step*.38f);
            float w=Mathf.Min(2.25f,width*.12f);
            for(int i=0;i<count;i++){
                float tip=s*(limit-offset+3+i*step);
                float baseZ=tip+s*head;
                Chevron(-1);Chevron(1);
                void Chevron(int t){
                    Vector3 aa=V(-.39f,.051f,tip),bb=V(t*w-.39f,.051f,baseZ),dx=Vector3.right*.78f;
                    if(s>0)m.Face(aa,bb,bb+dx,aa+dx,White);
                    else m.Face(bb,aa,aa+dx,bb+dx,White);
                }
                if(step>26){
                    float shaft=Mathf.Min(30,step-head-4);
                    Patch(0,baseZ+s*shaft/2,.7f,shaft,White,.05f);
                }
            }
        }

        void Strip(float length,float width,string low,string high,bool lighted,
                   float lowOffset,float highOffset,bool concrete)
        {
            float limit=length/2,edge=width/2,usable=length-lowOffset-highOffset;
            float aim=Aim(usable);
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,concrete?0x878681:Asphalt,0);
            if(near && concrete){
                // Saw-cut panel joints remain in the shared runway batch.
                for(float x=0;x<edge-1;x+=7.5f){
                    Patch(x,0,.075f,length,0x61605c,.007f);
                    if(x>0)Patch(-x,0,.075f,length,0x61605c,.007f);
                }
                for(float z=-limit+8;z<limit-.2f;z+=12)
                    Patch(0,z,width,.08f,0x66645f,.008f);
            }
            for(int s=-1;s<=1;s+=2){
                float offset=s<0?lowOffset:highOffset,end=limit-offset;
                Arrows(s,limit,offset,width);
                Patch(s*(edge-.55f),0,.85f,length,White);
                if(near){
                    for(int j=0;j<4;j++)
                        for(int t=-1;t<=1;t+=2)
                            Patch(t*(width*.105f+j*.42f),s*(end-aim-usable*.075f+j*6),.38f,
                                usable*(.22f-.0175f*j),j==1?0x2c2e30:0x37393b,.014f);
                    if(lighted)for(float z=0;z<limit-12;z+=60){
                        if(z==0 && s<0)continue;
                        for(int t=-1;t<=1;t+=2)
                            Patch(t*(edge+1.2f),s*z,.92f,.92f,z>limit-500?0xffcb64:White,.17f,5);
                    }
                }
                int count=width>=55?8:width>=40?6:width>=28?4:3;
                float pitch=(edge-1.5f)/(count+.5f);
                for(int t=-1;t<=1;t+=2){
                    if(near)for(int i=0;i<count;i++)
                        Patch(t*pitch*(i+1),s*(end-21),pitch*.58f,29,White);
                    Patch(t*width*.23f,s*(end-aim),Mathf.Min(6,width*.13f),43,White);
                    if(near)for(int k=1;k<=5;k++){
                        float mark=150*k;
                        if(mark>usable*.5f-100 || Mathf.Abs(mark-aim)<62)continue;
                        for(int j=0;j<3-(k-1)/2;j++)
                            Patch(t*width*(.17f+.052f*j),s*(end-mark),width*.032f,22,White);
                    }
                }
                if(near){
                    Designator(s<0?low:high,-s,end,width);
                    if(lighted)for(int j=-5;j<=5;j++){
                        Patch(j*width*.085f,s*(end-2),.85f,.9f,0x65ff96,.13f,5);
                        Patch(j*width*.085f,s*(limit-.4f),.85f,.9f,0xff3822,.13f,5);
                    }
                }else Patch(0,s*(end-18),width*.83f,23,0xc0bfba);
            }
            for(float z=-limit+lowOffset+115;z<limit-highOffset-100;z+=60)
                Patch(0,z,.92f,30,White);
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
                    Jeppesen(span);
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
                    // Feathered light strips and swept supports beneath the six radial tips.
                    for(int i=0;i<sides;i+=sides/6){
                        var outer=edge[i];var inner=well[i];var bend=shoulder[i];
                        var cross=Vector3.Cross(Vector3.up,outer-inner).normalized;
                        var lift=Vector3.up*.44f;
                        Quad(outer+lift+cross*.33f,bend+lift+cross*1.75f,
                             bend+lift-cross*1.75f,outer+lift-cross*.33f,0x4b7e89);
                        Quad(bend+lift+cross*1.75f,inner+lift+cross*.81f,
                             inner+lift-cross*.81f,bend+lift-cross*1.75f,0x4b7e89);
                        if(!near)continue;
                        for(int side=-1;side<=1;side+=2){
                            Beam(outer+lift+side*cross*.33f,bend+lift+side*cross*1.75f,.17f,White,0,4);
                            Beam(bend+lift+side*cross*1.75f,inner+lift+side*cross*.81f,.17f,White,0,4);
                            var root=outer+cross*(side*2.7f);
                            var knee=root+V((264-root.x)*.09f,-7,-.04f*root.z);
                            Beam(root,knee,.72f,White,0,6);
                            Beam(knee,V(root.x,0,root.z),.51f,Pale,0,6);
                        }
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
                case "KJFK": FlightCenter(span);return true;
                case "WSSS": Jewel(span);return true;
                case "RJTT": WaveHall(span,bays);return true;
                case "LFPG": BoardingPier(span,bays);return true;
                case "YSSY": NorthLights(span,bays);return true;
                case "VHHH": ChekLapKok(span,bays);return true;
                case "ZBAA": CapitalDragon(span);return true;
                case "KLAX": PacificGateway(span,bays);return true;
                case "EDDF": FrankfurtRailHall(span);return true;
                case "RKSI": IncheonWings(span);return true;
                case "LTFM": IstanbulVaults(span,bays);return true;
                case "KIAD": DullesCanopy(span,bays);return true;
                case "LEMD": BarajasBays(span,bays);return true;
                case "OTHH": HamadShell(span);return true;
                case "VTBS": BangkokPier(span,bays);return true;
                default:return false;
            }
        }

        // Denver: 34 mast locations, with scalloped seams halfway between
        // neighboring caps. Each ridge runs through two tension stations.
        void Jeppesen(float span)
        {
            float pitch=span/17;
            for(int i=0;i<17;i++)for(int side=-1;side<=1;side+=2){
                float x=264+side*16,z=(i-8)*pitch;
                float peak=33+6*Mathf.Cos((i-8)*.42f)+((i&1)==0?2:0);
                var baseLoop=Rect(32,pitch,18,x,z);
                var neck=Rect(7,pitch*.23f,22+(peak-30)*.4f,x,z);
                var cap=Rect(.78f,.78f,peak,x,z);
                if(near){
                    // Insert four raised saddles between the corners.
                    Vector3[] Saddle(Vector3[] ring,float rise){
                        var loop=new Vector3[8];
                        for(int k=0;k<4;k++){
                            loop[2*k]=ring[k];
                            loop[2*k+1]=(ring[k]+ring[(k+1)%4])*.5f+Vector3.up*rise;
                        }
                        return loop;
                    }
                    var rim=Saddle(baseLoop,1.6f);var mid=Saddle(neck,1.05f);
                    for(int k=0;k<8;k++){
                        int edge=k/2;
                        if((edge==0 && i==16) || (edge==2 && i==0) ||
                           (edge==1 && side==1) || (edge==3 && side==-1))
                            Skirt(rim[k],rim[(k+1)%8]);
                    }
                    Loft(rim,mid,0xe5e7e2,0,false);
                    Loft(mid,Saddle(cap,0),0xf7f6ec,0,false);
                    Beam(V(x,peak-.2f,z),V(x,peak+2.7f,z),.135f,Dark,0,4);
                    for(int j=0;j<4;j+=2){
                        Beam(baseLoop[j],neck[j],.12f,Steel,0,3);
                        Beam(neck[j],cap[j],.12f,Steel,0,3);
                    }
                }else{
                    int outerSide=side==1?1:3;
                    Skirt(baseLoop[outerSide],baseLoop[(outerSide+1)%4]);
                    if(i==0)Skirt(baseLoop[2],baseLoop[3]);
                    if(i==16)Skirt(baseLoop[0],baseLoop[1]);
                    Loft(baseLoop,neck,0xe5e7e2,0,false);
                    Loft(neck,cap,White);
                }
            }
        }

        // A four-part shell with pointed wing tips and narrow glazed seams.
        static Vector3 Wing(float u,float v,float span)
        {
            float tip=Mathf.Abs(v);
            float crown=14*(1-u*u)*(1-v*v);
            return V(264+u*(36-24*tip*tip),18+crown+17*tip*tip*(1-.55f*u*u),
                     v*span*.36f);
        }

        void FlightCenter(float span)
        {
            int steps=near?16:8;
            for(int i=0;i<steps;i++)for(int j=0;j<steps;j++){
                float u=2f*i/steps-1,v=2f*j/steps-1,d=2f/steps;
                Vector3 a=Wing(u,v,span),b=Wing(u,v+d,span);
                Vector3 c=Wing(u+d,v+d,span),e=Wing(u+d,v,span);
                Quad(a,b,c,e,0xf0eee5);
                if(near){
                    if(i==steps/2)Beam(a,b,.68f,0x437183,0,5);
                    if(j==steps/2)Beam(a,e,.68f,0x437183,0,5);
                }
                if(i==0)Skirt(a,b);
                if(i==steps-1)Skirt(c,e);
                if(j==0)Skirt(e,a);
                if(j==steps-1)Skirt(b,c);
            }
            for(int sign=-1;sign<=1;sign+=2){
                float z=sign*span*.427f;
                Loft(Rect(17,span*.11f,17.04f,264,z),Rect(12,span*.1f,21,264,z),0xb5362b);
            }
        }

        void Skirt(Vector3 a,Vector3 b)
        {
            Quad(V(b.x,16.85f,b.z),b,a,V(a.x,16.85f,a.z),0x446271,3);
        }

        // Offset oculus and triangulated gridshell over a dark cylindrical well.
        void Jewel(float span)
        {
            int sectors=near?32:12,steps=near?8:4;
            float aspect=Mathf.Min(2.45f,span/96);
            var outer=Ring(sectors,37,17.1f,0,aspect,264);
            for(int j=1;j<=steps;j++){
                float phase=j*Mathf.PI/steps;
                float radius=21+16*Mathf.Cos(phase);
                var inner=Ring(sectors,radius,17.1f+24*Mathf.Sin(phase),0,aspect,264,5*j/(float)steps);
                Loft(outer,inner,j==steps?0x275266:0x70a2ae,3,false);
                if(near)for(int i=0;i<sectors;i++){
                    int k=(i+1)%sectors;
                    Beam(outer[i],inner[k],.12f,White,0,3);
                    if((i&1)==0)Beam(outer[i],inner[i],.16f,Steel,0,3);
                }
                outer=inner;
            }
            // Dark catchment and narrowing rain curtain below the offset oculus.
            Drum(sectors,5.02f,5.02f,17.03f,17.14f,0x23414b,0,264,5,aspect);
            Drum(sectors,1.33f,3.65f,17.14f,25,0x84b8c5,0,264,5,aspect);
            if(near)for(int k=0;k<16;k++){
                float a=k*Mathf.PI/8;
                Vector3 Fall(float y,float r)=>V(264+r*Mathf.Cos(a),y,5+r*aspect*Mathf.Sin(a));
                Beam(Fall(17.15f,1.4f),Fall(25,3.72f),.085f,0xb6dbe7,0,3);
            }
            // Stepped planted terraces at the ends of the glazed atrium.
            for(int side=-1;side<=1;side+=2)for(int i=0;i<3;i++){
                float z=side*(37*aspect+9+i*10);
                Box(40-i*5,8,17,18+i*1.45f,0x456a54,0,264,z);
                if(near)for(int j=-2;j<=2;j++){
                    float x=264+(7-i)*j,y=18+i*1.45f;
                    Drum(5,1.06f,1.9f,y,y+1.9f,0x3b6144,0,x,z);
                    Drum(5,1.9f,.42f,y+1.9f,y+3.43f,0x557851,0,x,z);
                }
            }
        }

        void WaveHall(float span,int bays)
        {
            // A long ribbon of paired crests above the Haneda gate line.
            int steps=bays*(near?8:3);
            for(int i=0;i<steps;i++){
                float z=span*((float)i/steps-.5f),next=z+span/steps;
                float a=26+5*Mathf.Sin(i*4*Mathf.PI/steps);
                float b=26+5*Mathf.Sin((i+1)*4*Mathf.PI/steps);
                var p=V(229,a,z);var q=V(229,b,next);
                var r=V(262,25,next);var s=V(262,25,z);
                Quad(p,q,r,s,White);
                Quad(s,r,V(268,24,next),V(268,24,z),Glass);
                Quad(V(268,24,z),V(268,24,next),V(296,17.1f,next),V(296,17.1f,z),Steel);
                Skirt(p,q);
                if(i==0){Skirt(s,p);Skirt(V(268,24,z),s);Skirt(V(296,17.1f,z),V(268,24,z));}
                if(i==steps-1){Skirt(q,r);Skirt(r,V(268,24,next));Skirt(V(268,24,next),V(296,17.1f,next));}
                if(near && (i&1)==0){
                    Beam(p,s,.26f,White);
                    Beam(p,V(236,7,z),.33f,Steel);
                }
            }
        }

        void BoardingPier(float span,int bays)
        {
            // Paris 2E: ribbed half-ellipse, warm soffit and slotted roof lights.
            int segments=near?16:8;
            float end=span*.5f;
            for(int i=0;i<segments;i++){
                float u=Mathf.PI*i/segments,v=Mathf.PI*(i+1)/segments;
                var a=V(264-32*Mathf.Cos(u),17.2f+22*Mathf.Sin(u),-end);
                var b=V(264-32*Mathf.Cos(v),17.2f+22*Mathf.Sin(v),-end);
                var d=V(0,0,span);
                Quad(a,a+d,b+d,b,i%4==1?0x628698:0xc4b298);
                Skirt(b,a);Skirt(a+d,b+d);
                if(near)for(int j=0;j<=bays;j++){
                    var offset=V(0,.12f,j*44-end*.03f*(2f*j/bays-1));
                    Beam(a+offset,b+offset,.43f,White,0,4);
                }
            }
        }

        void NorthLights(float span,int bays)
        {
            for(int i=0;i<2*bays;i++){
                float z=22*i-span/2;
                var a=V(232,17.1f,z);var b=V(232,25,z+16);var c=V(232,17.1f,z+22);
                var d=V(64,0,0);
                Quad(a,b,b+d,a+d,White);
                Quad(b,c,c+d,b+d,0x508197,3);
                m.Tri(c,b,a,Steel);
                m.Tri(a+d,b+d,c+d,Steel);
                if(near){
                    Beam(b,b+d,.23f,White,0,4);
                    for(int j=0;j<=8;j++)Beam(b+d*(j/8f),c+d*(j/8f),.11f,Steel,0,3);
                }
            }
        }

        // Segment endpoints follow the front and rear eaves, in increasing Z.
        // The edges share vertices geometrically, without overlapping fascia faces.
        void RoofPanel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,
                       bool left,bool right,bool start,bool end)
        {
            Quad(a,b,c,d,tint);
            if(left)Skirt(a,b);
            if(right)Skirt(c,d);
            if(start)Skirt(d,a);
            if(end)Skirt(b,c);
        }

        void ChekLapKok(float span,int bays)
        {
            // Continuous transverse silver vaults with inset linear roof lights.
            int cuts=near?10:4;
            for(int k=0;k<bays;k++){
                float edge=k*44-span/2;
                Vector3 Point(int i,float x){
                    float t=(float)i/cuts;
                    return V(x,18+26*t*(1-t),edge+44*t);
                }
                for(int j=0;j<cuts;j++){
                    var a=Point(j,230);var b=Point(j+1,230);
                    var c=Point(j+1,297);var d=Point(j,297);
                    bool light=j==cuts/2;
                    RoofPanel(a,b,c,d,light?0x6194a7:0xdde2df,true,true,
                              j==0 && k==0,j==cuts-1 && k==bays-1);
                    if(!near)continue;
                    Beam(a,b,.28f,White,0,4);
                    Beam(d,c,.28f,White,0,4);
                    if(light)for(int q=1;q<10;q++){
                        var shift=V(q*6.7f,.09f,0);
                        Beam(a+shift,b+shift,.14f,Steel,0,4);
                    }
                }
                if(!near)continue;
                for(int side=-1;side<=1;side+=2){
                    float x=side<0?230:297;
                    var foot=V(x-side*.75f,0,edge+4);
                    Beam(foot,V(x,18,edge),.42f,White);
                    Beam(foot,V(x,22,edge+9),.36f,White);
                }
            }
        }

        void CapitalDragon(float span)
        {
            // A tapered gold carapace, vermilion eaves and diagonal daylight scales.
            int n=near?24:8;
            Vector3 Point(int i,float side){
                float t=(float)i/n;
                float envelope=1-Mathf.Abs(2*t-1);
                float w=10+27*Mathf.Pow(Mathf.Abs(2*t-1),1.55f);
                return V(264+w*side,19+9*envelope+(1-Mathf.Abs(side))*8,
                         (t-.5f)*span*.98f);
            }
            for(int i=0;i<n;i++){
                for(int j=0;j<4;j++){
                    float u=-1+j*.5f;
                    var a=Point(i,u);var b=Point(i+1,u);
                    var c=Point(i+1,u+.5f);var d=Point(i,u+.5f);
                    RoofPanel(a,b,c,d,j==0 || j==3?0xc68936:0xe7b957,j==0,j==3,i==0,i==n-1);
                    if(j==0 || j==3){
                        var p=j==0?a:d;var q=j==0?b:c;
                        Beam(p,q,.68f,0xb73221,0,4);
                        if(near && i%3==0)Beam(p,V(p.x,16.86f,p.z),.48f,0xac3023,0,5);
                    }else if(near){
                        Vector3 up=V(0,.34f,0);
                        var centre=(a+b+c+d)*.25f+up;
                        var half=(d-a)*.36f;var run=(b-a)*.34f;
                        var p=centre-run-half;var q=centre-run+half;
                        var tip=centre+run;var lift=Vector3.up*1.42f;
                        Quad(p,p+lift,q+lift,q,0x477784);
                        m.Tri(World(p+lift),World(tip),World(q+lift),0xf6cd71);
                        m.Tri(World(p),World(tip),World(p+lift),0xa76a32);
                        m.Tri(World(q),World(q+lift),World(tip),0xc88935);
                        Beam(p+lift,q+lift,.13f,White,0,3);
                    }
                }
            }
        }

        void PacificGateway(float span,int bays)
        {
            // LAX's intersecting white arches and suspended saucer framed by wave roofs.
            int n=near?24:10;
            for(int side=-1;side<=1;side+=2){
                for(int k=0;k<n;k++){
                    Vector3 Tip(int j){
                        float t=Mathf.PI*j/n;
                        return V(264+31*Mathf.Cos(t),16.95f+32*Mathf.Sin(t),side*35*Mathf.Cos(t));
                    }
                    Beam(Tip(k),Tip(k+1),1.23f,White,0,near?8:4);
                }
                for(int j=0;j<bays/2;j++){
                    float pitch=(span/2-42)/(bays/2);
                    float z=side*(42+pitch*(j+.5f));
                    var a=V(232,17.2f,z-pitch*.49f);var b=V(232,19,z+pitch*.49f);
                    var peak=V(232,26,z+pitch*.24f);var d=V(64,0,0);
                    RoofPanel(a,peak,peak+d,a+d,0xd2dcde,true,true,true,false);
                    RoofPanel(peak,b,b+d,peak+d,0x4b8193,true,true,false,true);
                }
            }
            Drum(n,4,3,17,30,Steel,0,264);
            Drum(n,6,15,30,32,White,0,264);
            Drum(n,13,13,32,36,0x315368,3,264);
            Drum(n,16,10,36,37.5f,White,0,264);
            Drum(n,10,3,37.5f,40,Steel,0,264);
            if(near)for(int k=0;k<24;k++){
                float a=k*Mathf.PI/12;
                Beam(Polar(13,32,a)+V(264,0,0),Polar(13,36,a)+V(264,0,0),.18f,White,0,4);
            }
        }

        void FrankfurtRailHall(float span)
        {
            // The long station-side building has rounded ends and horizontal ribbons.
            int n=near?40:16;
            Vector3[] Hull(float width,float depth,float y){
                var points=Ring(n,1,y);
                for(int i=0;i<n;i++){
                    var p=points[i];
                    float Shape(float t)=>(t<0?-1:1)*(float)System.Math.Sqrt(Mathf.Abs(t));
                    points[i]=V(264+width*Shape(p.x),y,span*depth*Shape(p.z));
                }
                return points;
            }
            var last=Hull(23,.41f,17.05f);
            for(int k=0;k<6;k++){
                float spread=1-Mathf.Pow((k-2.5f)*.32f,2);
                var next=Hull(27+5*spread,.45f+.04f*spread,21+k*2.8f);
                Loft(last,next,k%2==0?0x607e8a:0xc8cdca,0,false);
                if(near)for(int i=0;i<n;i+=2)Beam(last[i],next[i],.16f,White,0,4);
                last=next;
            }
            Loft(last,Hull(19,.40f,37),0xc9d0d0);
            for(int i=-1;i<=1;i++)
                Box(19,span*.18f,37,37.32f,0x4e7584,0,264,i*span*.246f);
        }

        void IncheonWings(float span)
        {
            // Two swept metallic wings flank a blue glazed transport hall.
            int n=near?18:6;
            for(int side=-1;side<=1;side+=2){
                Vector3 Point(int k,float u){
                    float t=(float)k/n;
                    float x=248+28*t+(18-10*t)*u;
                    return V(x,18+11*(1-t*t)+6*(1-u*u),side*(21+t*(span*.49f-21)));
                }
                for(int k=0;k<n;k++)for(int j=0;j<4;j++){
                    float u=j*.5f-1;
                    int p=side==1?k:k+1,q=side==1?k+1:k;
                    var a=Point(p,u);var b=Point(q,u);
                    var c=Point(q,u+.5f);var d=Point(p,u+.5f);
                    RoofPanel(a,b,c,d,j==1?0x7098a7:0xd0dadd,j==0,j==3,p==0 || p==n,q==0 || q==n);
                    if(near && k%2==0)Beam(a,d,.26f,White,0,4);
                }
            }
            var bottom=Ring(n*2,33,17.12f,0,.61f,264);
            var rim=Ring(n*2,25,30,0,.53f,264);
            Loft(bottom,rim,0x487887,3,false);
            Loft(rim,Ring(n*2,8,37,0,.59f,264),0xb8cdd6);
        }

        void IstanbulVaults(float span,int bays)
        {
            // Paired shallow domes on square spring lines, with glazed crown lanterns.
            int n=near?12:8;
            for(int k=0;k<bays;k++)for(int side=-1;side<=1;side+=2){
                float x=264+16*side,z=k*44+22-span/2;
                var spring=Ring(n,1,17.08f,Mathf.PI/4);
                for(int j=0;j<n;j++){
                    var d=spring[j];
                    float r=1/Mathf.Max(Mathf.Abs(d.x),Mathf.Abs(d.z));
                    spring[j]=V(x+15.95f*r*d.x,17.08f,z+21.95f*r*d.z);
                }
                var crown=Ring(n,10,24,Mathf.PI/4,1.4f,x,z);
                var light=Ring(n,4,26,Mathf.PI/4,1.4f,x,z);
                Loft(spring,crown,0xbcc2be,0,false);
                Loft(crown,light,White,0,false);
                Loft(light,Ring(n,2,27,Mathf.PI/4,1.4f,x,z),0x528192,3);
                if(near)for(int j=0;j<n;j+=3){
                    Beam(spring[j],crown[j],.25f,Steel,0,4);
                    Beam(crown[j],light[j],.19f,Gold,0,4);
                }
            }
        }

        // Dulles: a suspended asymmetric cross-section between outward-leaning
        // concrete pylons. Keep the end glass and the dip visible at distance.
        void DullesCanopy(float span,int bays)
        {
            int cuts=near?14:6;
            float end=span*.5f;
            Vector3 Section(int i,float z){
                float t=(float)i/cuts;
                return V(232+64*t,34-44*t+37*t*t,z);
            }
            for(int i=0;i<cuts;i++){
                var a=Section(i,-end);var b=Section(i,end);
                var c=Section(i+1,end);var d=Section(i+1,-end);
                RoofPanel(a,b,c,d,0xd8d2be,i==0,i==cuts-1,true,true);
                if(near){
                    Beam(a,d,.34f,White,0,4);
                    Beam(b,c,.34f,White,0,4);
                }
            }
            for(int i=0;i<=(near?2*bays:bays);i++){
                float z=-end+44*i*(near?.5f:1);
                for(int side=-1;side<=1;side+=2){
                    var peak=Section(side<0?0:cuts,z);
                    var foot=V(264+side*28.4f,0,z);
                    var tip=peak+V(.55f*side,2.3f,0);
                    Beam(foot,tip,.78f,0xbdb9ae,0,4);
                    if(near)Beam(tip,Section(side<0?2:cuts-2,z),.16f,Steel,0,3);
                }
            }
        }

        // Madrid T4: warm scalloped soffits and a sequence of coloured forks.
        static readonly int[] BarajasColours={
            0x385897,0x2878a3,0x319c9b,0x719940,0xd6ad22,0xdb7c21,0xd75231,0xb43343
        };
        void BarajasBays(float span,int bays)
        {
            int cuts=near?8:4;
            for(int k=0;k<bays;k++){
                float z=k*44-span*.5f;
                int colour=BarajasColours[k*7/(bays-1)];
                Vector3 Eave(int i,float x){
                    float t=(float)i/cuts;
                    return V(x,23-4.6f*Mathf.Cos(2*Mathf.PI*t),z+44*t);
                }
                for(int i=0;i<cuts;i++){
                    var a=Eave(i,232);var b=Eave(i+1,232);
                    var c=Eave(i+1,296);var d=Eave(i,296);
                    RoofPanel(a,b,c,d,0xd8c69d,true,true,
                              k==0 && i==0,k==bays-1 && i==cuts-1);
                    var drop=V(0,.98f,0);
                    var lip=V(-.09f,0,0);
                    Quad(a-drop+lip,b-drop+lip,b+lip,a+lip,0xbe7d42);
                    if(near)Beam(a,b,.23f,White,0,3);
                }
                for(int j=0;j<(near?2:1);j++){
                    float x=near?250+28*j:264;
                    Drum(near?8:5,3.5f,2.6f,26.95f,28.3f,0x63818a,3,x,z+22);
                }
                var fork=V(231.55f,13,z+22);
                Beam(V(231.55f,0,z+22),fork,.62f,colour,0,4);
                Beam(fork,Eave(cuts/4,231.55f),.48f,colour,0,4);
                Beam(fork,Eave(3*cuts/4,231.55f),.48f,colour,0,4);
            }
        }

        // Doha: a long crest rolls toward the apron. The glazed band follows
        // the shifting ridge and the roof tapers to a low lip at either end.
        void HamadShell(float span)
        {
            int n=near?20:8;
            Vector3 Skin(int j,int k){
                float t=(float)j/n,u=k/6f;
                float rise=Mathf.Sin(Mathf.PI*t);
                float crest=.4f+.18f*Mathf.Sin(2*Mathf.PI*t);
                // Shift the intermediate panels while keeping the two edges fixed.
                u+=(crest-.4f)*4*u*(1-u);
                float a=u-crest;
                float y=18+rise*(17-27*a*a)+2.5f*Mathf.Cos(2*Mathf.PI*u)*rise;
                return V(264+(u-.5f)*(52+12*rise),y,(t-.5f)*span);
            }
            for(int i=0;i<n;i++){
                const int band=2;
                for(int k=0;k<6;k++){
                    var a=Skin(i,k);var b=Skin(i+1,k);
                    var c=Skin(i+1,k+1);var d=Skin(i,k+1);
                    RoofPanel(a,b,c,d,k==band?0x608597:0xc0cdd2,
                              k==0,k==5,i==0,i==n-1);
                    if(near && i%4==2)Beam(a,d,.24f,White,0,4);
                    if(near && k==0)Beam(a,b,.36f,Steel,0,4);
                }
            }
        }

        // Bangkok: exposed elliptical steel arches over alternating membrane
        // and glass bays, each membrane dipping between adjacent arches.
        void BangkokPier(float span,int bays)
        {
            int n=near?10:6;
            Vector3 Cross(int i,int j){
                float angle=Mathf.PI*i/n;
                float r=(j&1)==0?1:.87f;
                return V(264-31*r*Mathf.Cos(angle),17.45f+18*r*Mathf.Sin(angle),22*j-span*.5f);
            }
            for(int i=0;i<n;i++){
                for(int j=0;j<2*bays;j++){
                    var a=Cross(i,j);var b=Cross(i,j+1);
                    var c=Cross(i+1,j+1);var d=Cross(i+1,j);
                    bool window=(j/2)%3==1;
                    RoofPanel(a,b,c,d,window?0x618897:0xebe7d9,
                              i==0,i==n-1,j==0,j==2*bays-1);
                    if((j&1)==0 && (near || j%4==0))
                        Beam(a,d,.43f,0x53606a,0,3);
                }
                Beam(Cross(i,2*bays),Cross(i+1,2*bays),.43f,Steel,0,3);
            }
        }

        void Axle(float x,float z,float radius,float track)
        {
            // A single dark axle drum with closed outer wheel faces.
            int sides=6;
            var left=new Vector3[sides];var right=new Vector3[sides];
            for(int i=0;i<sides;i++){
                float a=i*2*Mathf.PI/sides;
                var offset=V(radius*Mathf.Cos(a),radius*(1+Mathf.Sin(a))-.02f,0);
                left[i]=V(x,0,z-track/2)+offset;
                right[i]=V(x,0,z+track/2)+offset;
            }
            Loft(left,right,0x252829);
            var center=V(x,radius-.02f,z-track/2);
            for(int i=0;i<sides;i++)m.Tri(center,left[(i+1)%sides],left[i],0x252829);
        }

        // Only occupied stands receive a final articulated bridge section,
        // an electric service vehicle and wingtip clearance cones.
        void OccupiedStand(float z,int accent){
            // Forward aircraft door is at (197.84, 3.72, z+1.96).
            const float angle=.494f;
            Box(11.2f,2.36f,3.68f,6.37f,0xbac4c9,0,203,z+6.1f,angle);
            Box(11.28f,2.48f,6.37f,6.58f,White,0,203,z+6.1f,angle);
            Box(2.7f,2.11f,3.52f,6.2f,0x313841,0,197.88f,z+3.01f);
            for(int i=-2;i<=2;i++){
                var p=V(203,0,z+6.1f)+Rotate(V(i*1.74f,0,-1.19f),angle);
                Box(1.35f,.09f,4.67f,5.83f,0x48687a,3,p.x,p.z,angle);
            }
            float lane=z-6;
            Axle(210,lane,.44f,2.52f);Axle(215.8f,lane,.44f,2.52f);
            Box(8.67f,2.37f,.43f,1.34f,White,0,213,lane);
            Box(8.72f,2.42f,1.34f,1.66f,accent,0,213,lane);
            Box(8.62f,2.35f,1.66f,2.75f,0x314750,0,213,lane);
            Box(8.76f,2.44f,2.75f,2.97f,White,0,213,lane);
            Box(2.48f,1.87f,2.97f,3.23f,Steel,0,214.51f,lane);
            for(int i=0;i<5;i++)
                Box(.14f,2.41f,1.66f,2.75f,White,0,210.64f+i*1.45f,lane);
            for(int side=-1;side<=1;side+=2){
                Box(.12f,.45f,.79f,1.03f,0xffe8af,5,208.64f,lane+side*.78f);
                for(int j=0;j<2;j++){
                    float x=j==0?182:194,p=z+side*(j==0?18.6f:7.35f);
                    Box(.54f,.54f,0,.07f,0x34373b,0,x,p);
                    Drum(5,.22f,.06f,.07f,.84f,0xe15e27,0,x,p);
                    Drum(5,.155f,.123f,.41f,.57f,White,0,x,p);
                }
            }
        }

        void RampEquipment(int gate,float z)
        {
            // Tow tractor and coupled baggage trailer in a marked service bay.
            float lane=z-14;
            Patch(213,lane,20,5,0x686f70,.009f);
            for(int j=-1;j<=1;j+=2)Patch(213,lane+j*2.4f,20,.15f,White,.028f);
            Patch(223,lane,.16f,4.6f,White,.028f);
            for(int j=0;j<4;j++)Patch(203.3f+j*.67f,lane,.21f,4.45f,Yellow,.025f);
            Axle(207,lane,.36f,2);Axle(209.4f,lane,.36f,2);
            Box(3.9f,1.77f,.39f,1.04f,Yellow,0,208.2f,lane);
            Loft(Rect(1.8f,1.73f,1.04f,208.5f,lane),Rect(1.47f,1.7f,1.95f,208.6f,lane),0x344a57);
            Box(1.7f,1.96f,1.95f,2.06f,White,0,208.6f,lane);
            Box(.28f,.28f,2.06f,2.28f,0xff8a20,5,208.6f,lane);
            Box(1.9f,.16f,.49f,.62f,Dark,0,211,lane);
            Axle(212.4f,lane,.28f,2.1f);Axle(214.6f,lane,.28f,2.1f);
            Box(3.4f,1.98f,.35f,.61f,Steel,0,213.5f,lane);
            for(int k=0;k<2;k++){
                float x=212.7f+1.6f*k;
                Loft(Rect(1.46f,1.5f,.61f,x,lane),Rect(1.46f,1.9f,1.12f,x,lane),Steel,0,false);
                Box(1.46f,1.9f,1.12f,2.24f,(k+gate)%2==0?0xc6cac8:0x526e84,0,x,lane);
                Box(1.5f,1.94f,2.24f,2.3f,White,0,x,lane);
            }
            // Stand number faces the incoming aircraft along +X.
            Patch(188,z+4.2f,6,4,0x303639,.023f);
            for(int k=0;k<7;k++){
                if((Digits[gate] & (1<<k))==0)continue;
                bool cross=k==0 || k==3 || k==6;
                float x=k==0?2:k==3?-2:k==6?0:k==1 || k==5?1:-1;
                float offset=cross?0:k<=2?-1:1;
                Patch(188+x,z+4.2f+offset,cross?.36f:1.64f,cross?2.36f:.36f,Yellow,.046f);
            }
            if((gate&1)!=0)return;
            float p=z+18;
            Drum(6,.38f,.16f,0,21,Steel,0,225,p);
            Box(1.1f,5,20.3f,21.4f,Dark,0,225,p);
            for(int j=-1;j<=1;j++){
                float q=p+1.55f*j;
                Quad(V(224.38f,20.35f,q-.61f),V(224.38f,20.35f,q+.61f),
                     V(224.14f,21.3f,q+.61f),V(224.14f,21.3f,q-.61f),0xffefc8,5);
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
                // Continuous sunshades with braced mullions and landside louvers.
                Box(3.6f,43.88f,10.18f,10.48f,White,0,234.45f,z);
                Box(2.2f,43.88f,14,14.28f,Steel,0,235.05f,z);
                for(int k=0;k<8;k++){
                    float p=z-19.25f+k*5.5f;
                    Beam(V(235.82f,5,p),V(235.82f,16,p),.145f,Steel,0,4);
                    Quad(V(292.08f,9.4f,p),V(292.08f,15.9f,p),V(293,15.9f,p+.72f),V(293,9.4f,p+.72f),Pale);
                }
                RampEquipment(i+1,z);
                if(i==1 || (bays>=6 && i==bays-2)){
                    new ApronJet(m,z,(key+i)%4).Build();
                    OccupiedStand(z,i==1?0x3e7fa3:0xd49f29);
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
