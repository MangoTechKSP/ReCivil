using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        // Curved envelope from the four masonry footings to the iron summit.
        // Heights, half width of the outside profile and half width of the clear opening, in metres.
        // Each side consists of two adjacent trussed columns until the piers meet at the third stage.
        const int EMetal=0x76533e, EDark=0x463329, ELit=0xb5814c, EDetail=0x906e55;
        const float QuarterTurn=1.570796327f;
        static readonly float[] ParisY={0,4.2f,12,20,28,36,44,51,57.63f,66,74,82,90,98,106,115.73f,124,133,142,151,160,169,178,187,196,205,214,223,232,241,250,259,268,276.13f};
        static readonly float[] ParisEdge={62.50f,60.1f,55.83f,51.72f,47.8f,44.05f,40.53f,37.65f,35.2f,32.4f,29.94f,27.73f,25.64f,23.74f,21.96f,20.03f,18.50f,16.95f,15.49f,14.20f,12.99f,11.90f,10.93f,10.06f,9.29f,8.6f,7.97f,7.43f,6.94f,6.52f,6.14f,5.82f,5.55f,5.35f};
        static readonly float[] ParisInner={37.12f,35.1f,31.89f,28.95f,26.3f,23.91f,21.80f,20.22f,18.84f,17.37f,16.00f,14.67f,13.32f,12.03f,10.73f,9.04f,7.73f,6.22f,4.77f,3.38f,2.08f,1.01f,0};
        static float ParisAt(float[] values,float h) {
            for(int i=1;i<values.Length;i++)
                if(h<=ParisY[i])return Mathf.Lerp(values[i-1],values[i],(h-ParisY[i-1])/(ParisY[i]-ParisY[i-1]));
            return values[values.Length-1];
        }
        static float ParisWidth(float h)=>ParisAt(ParisEdge,h);
        static float ParisVoid(float h)=>ParisAt(ParisInner,h);
        static Vector3 ParisLift(float h) {
            float center=(ParisWidth(h)+ParisVoid(h))*.5f;
            return V(center,h,center);
        }

        // Double-sided, in-plane steel webs. Only the major load-bearing chords need solid sections.
        void Strap(Vector3 a,Vector3 b,Vector3 normal,float width,int color,int style=0) {
            Vector3 t=Vector3.Cross(b-a,normal).normalized*(width*.5f);
            Quad(a-t,a+t,b+t,b-t,color,style);
        }
        void Truss(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float web,bool fine,int iron) {
            Vector3 n=Vector3.Cross(b-a,d-a).normalized;
            Strap(a,c,n,web,iron);
            Strap(b,d,n,web,iron);
            Strap(a,b,n,web*.84f,EDark);
            if(!fine)return;
            var left=(a+d)*.5f;var right=(b+c)*.5f;
            var top=(c+d)*.5f;var bottom=(a+b)*.5f;
            float thin=web*.47f;
            Strap(left,top,n,thin,EDetail);
            Strap(right,top,n,thin,EDetail);
            Strap(left,bottom,n,thin,EDetail);
            Strap(right,bottom,n,thin,EDetail);
            Strap(top,bottom,n,thin,EMetal);
            Strap(left,right,n,thin,EMetal);
            // Split the large diagonal struts into twin lattice girders.
            for(int i=0;i<2;i++) {
                Vector3 start=i==0?a:b,end=i==0?c:d;
                var side=Vector3.Cross(end-start,n).normalized*web;
                Strap(start+side,end+side,n,thin,EDark);
                Strap(start-side,end-side,n,thin,EDark);
                for(int j=1;j<4;j+=2) {
                    var p=Vector3.Lerp(start,end,j/4f);
                    var q=Vector3.Lerp(start,end,(j+1)/4f);
                    Strap(p+side,q-side,n,thin*.58f,iron);
                }
            }
        }
        static Vector3 Post(int corner,float h) {
            float a=ParisVoid(h),b=ParisWidth(h);
            return V(corner==0 || corner==3?a:b,h,corner<2?b:a);
        }
        void Pylon() {
            Loft(Rect(25.38f,25.38f,-4,49.81f,49.81f),Rect(25,25,3.8f,47.6f,47.6f),0xaca08d);
            if(!far) {
                Box(25.4f,25.4f,3.8f,4.2f,0xd2bf9e,0,47.6f,47.6f);
                Box(10,5,.1f,4.5f,0x59473e,0,47.5f,35);
                Box(11,6,4.45f,4.72f,0x75695a,0,47.5f,35);
            }
            int last=far?15:18;
            for(int i=1;i<last;) {
                int next=far?Mathf.Min(i<8?8:15,i+2):i+1;
                float lo=ParisY[i],hi=ParisY[next];
                float post=lo<55?1.52f:lo<108?1.18f:.92f;
                float web=far?(lo<55?1.52f:1.02f):(lo<55?.59f:lo<110?.50f:.42f);
                for(int j=0;j<4;j++) {
                    var a=Post(j,lo);var b=Post((j+1)%4,lo);
                    var c=Post((j+1)%4,hi);var d=Post(j,hi);
                    Vector3 n=Vector3.Cross(b-a,d-a).normalized;
                    Truss(a,b,c,d,web,!far,lo<64?EMetal:EDetail);
                    if(far) {
                        Strap(a,d,n,post*1.66f,ELit,5);
                        Strap(b,c,n,post*1.66f,EMetal);
                    } else {
                        Beam(a,d,post*.62f,EMetal,0,4);
                        Strap(a+n*post*.64f,d+n*post*.64f,n,post*.39f,ELit,5);
                        Strap(a+n*.08f,b+n*.08f,n,.27f,0xbb894a,5);
                    }
                }
                if(!far && lo<115) {
                    var p=ParisLift(lo);var q=ParisLift(hi);
                    for(int j=-1;j<=1;j+=2) {
                        var offset=V(j*1.55f,0,-j*1.55f);
                        Beam(p+offset,q+offset,.42f,EDark,0,4);
                    }
                    var side=V(1.44f,0,-1.44f);
                    Quad(p-side,p+side,q+side,q-side,0x513628);
                    for(int j=0;j<6;j++){
                        var u=Vector3.Lerp(p,q,j/6f)+V(-.12f,0,-.12f);
                        Strap(u-side,u+side,V(-1,0,-1),.22f,0xb38865);
                    }
                }
                i=next;
            }
            if(!far) {
                var position=ParisLift(78);
                Box(3.5f,4.6f,77,81,0x923828,0,position.x,position.z,.785398f);
                Box(3.65f,4.75f,79,80.4f,0x53737a,3,position.x,position.z,.785398f);
                Box(3.85f,4.9f,81,81.35f,0x63342b,0,position.x,position.z,.785398f);
            }
        }
        static Vector3 ArchPoint(float theta,float rad) {
            float h=2.0f+rad*Mathf.Sin(theta);
            return V(rad*Mathf.Cos(theta),h,ParisWidth(h)-1.2f);
        }
        void Arch() {
            int count=far?12:36;
            var normal=V(0,.44f,1).normalized;
            for(int i=0;i<count;i++) {
                float a=i*Mathf.PI/count,b=(i+1)*Mathf.PI/count;
                Vector3 p=ArchPoint(a,37.1f),q=ArchPoint(b,37.1f);
                Vector3 u=ArchPoint(a,40),v=ArchPoint(b,40);
                if(far) {
                    Quad(q,p,u,v,ELit,5);
                } else {
                    // The two edges of the openwork arch are connected across its depth.
                    var back=Vector3.back*2.15f;
                    Strap(q,p,normal,.83f,ELit,5);
                    Strap(v,u,normal,.86f,EMetal);
                    Strap(q,u,normal,.32f,EDetail);
                    Strap(p,v,normal,.32f,EDetail);
                    Quad(p,q,q+back,p+back,EDark);
                    Quad(u+back,v+back,v,u,EDetail);
                    Strap(p+back,v+back,normal,.53f,EMetal);
                    Strap(q+back,u+back,normal,.53f,EMetal);
                }
                // Fold the spandrel into the sloping outer face, behind the second edge of the arch.
                if(Mathf.Abs((u.x+v.x)*.5f)<34) {
                    var top=V(u.x,50.7f,ParisWidth(50.7f)-1.2f);
                    var end=V(v.x,50.7f,ParisWidth(50.7f)-1.2f);
                    Strap(v,end,normal,far?.95f:.42f,EMetal);
                    Strap(u,end,normal,far?.95f:.4f,EDetail);
                    if(!far) {
                        Strap(v,top,normal,.37f,EDetail);
                        Strap((v+end)*.5f,(u+top)*.5f,normal,.46f,EMetal);
                        var mid=(top+end)*.5f;
                        Strap(mid,(u+top)*.5f,normal,.24f,ELit,5);
                        Strap(mid,(v+end)*.5f,normal,.24f,ELit,5);
                    }
                }
            }
        }
        void Gallery(float floor,float width,bool first) {
            float x=width*.5f,y=floor,z=x+.24f,baseY=y-(first?6.9f:4.9f);
            float depth=first?20:13;
            // Ring platforms with hollow centres and projecting cornices.
            Box(width,depth,y-1.1f,y,0x6b5546,0,0,x-depth/2);
            Box(width+.96f,.8f,y-.82f,y-.36f,0xc69758,5,0,z);
            Box(width,.7f,baseY,baseY+.85f,EMetal,0,0,z-.12f);
            float rear=first?22:13;
            float span=first?35:21;
            Box(span,first?9:6,y,y+4.15f,0x4a5553,3,0,rear);
            Box(span+.65f,first?10:7,y+4.1f,y+4.65f,0x725743,0,0,rear);
            int bays=far?8:first?20:12;
            for(int i=0;i<bays;i++) {
                float a=width*i/bays-x,b=width*(i+1)/bays-x;
                var p=V(a,baseY,z);var q=V(b,baseY,z);
                var u=V(a,y-1,z);var v=V(b,y-1,z);
                Truss(p,q,v,u,far?.93f:.39f,false,EMetal);
                if(!far) {
                    Strap(p,u,Vector3.forward,.38f,EDetail);
                    Strap(q+Vector3.back*1.1f,u+Vector3.back*1.1f,Vector3.forward,.32f,ELit,5);
                    for(int j=0;j<4;j++) {
                        var f=Vector3.Lerp(u,v,j*.25f);
                        Strap(f+Vector3.up,f+Vector3.up*2.27f,Vector3.forward,.095f,EMetal);
                    }
                    if(first) {
                        var middle=(p+q)*.5f+Vector3.up*1.2f;
                        Strap(middle,p+Vector3.up*2.19f,Vector3.forward,.16f,ELit,5);
                        Strap(middle,q+Vector3.up*2.19f,Vector3.forward,.16f,ELit,5);
                    }
                }
            }
            if(far)return;
            for(int j=0;j<3;j++){
                float r=y+.15f+j*.55f;
                Strap(V(-x,r,z),V(x,r,z),Vector3.forward,.16f,EDark);
            }
            if(!first) {
                Box(34,9,y+4.5f,y+5.2f,EDark,0,0,12.5f);
                Box(34,.8f,y+5.1f,y+5.55f,ELit,5,0,16.8f);
            }
        }
        void Shaft() {
            // Four main corner chords, a continuous vertical lattice and compact service core.
            for(int i=15;i<ParisY.Length-1;) {
                int k=far?Mathf.Min(i+2,ParisY.Length-1):i+1;
                float y=ParisY[i],h=ParisY[k],r=ParisEdge[i],s=ParisEdge[k];
                var a=V(-r,y,r);var b=V(r,y,r);var c=V(s,h,s);var d=V(-s,h,s);
                Vector3 normal=Vector3.Cross(b-a,d-a).normalized;
                float web=(far?.86f:.36f)+r*.021f;
                if(far) {
                    Strap(b,c,normal,1.35f,ELit,5);
                    Truss(a,b,c,d,web,false,EMetal);
                    Strap((a+b)*.5f,(c+d)*.5f,normal,1.8f,EDark);
                } else {
                    float inset=i<18?ParisInner[i]:(r*.43f);
                    float topInset=k<18?ParisInner[k]:(s*.43f);
                    if(i>=18) {
                        Beam(b,c,.65f,EMetal,0,4);
                        Strap(b+normal*.68f,c+normal*.68f,normal,.43f,ELit,5);
                    }
                    Vector3 l=V(-inset,y,r),right=V(inset,y,r),lt=V(-topInset,h,s),rt=V(topInset,h,s);
                    if(i>=18) {
                        Truss(a,l,lt,d,web*.71f,i%2==0,EMetal);
                        Truss(right,b,c,rt,web*.71f,i%2==0,EMetal);
                    }
                    Truss(l,right,rt,lt,web,true,EDetail);
                    Strap(l,lt,normal,.69f,EMetal);
                    Strap(right,rt,normal,.69f,EMetal);
                    Strap(a,b,normal,.44f,EMetal);
                    if(i%2==1)Strap(a+normal*.28f,b+normal*.28f,normal,.2f,ELit,5);
                    var rail=V(1.85f,0,2.1f);
                    var halfTravel=V(-rail.x,0,rail.z);
                    Quad(halfTravel+Vector3.up*y,rail+Vector3.up*y,rail+Vector3.up*h,halfTravel+Vector3.up*h,0x443b36);
                    Beam(rail+Vector3.up*y,rail+Vector3.up*h,.22f,0x936544,0,4);
                }
                i=k;
            }
        }
        void Lantern() {
            Box(14.8f,14.8f,271.4f,273.05f,EMetal);
            Box(17.45f,17.45f,273,273.8f,ELit,5);
            Box(16.45f,16.45f,273.8f,278.2f,0x4a5860,3);
            Box(17.65f,17.65f,278.2f,278.9f,EDetail);
            Box(16.85f,16.85f,278.9f,279.45f,ELit,5);
            Loft(Rect(15.7f,15.7f,279.45f),Rect(9.7f,9.7f,283.15f),0x80604d);
            if(!far) {
                float angle=yaw;
                for(int q=0;q<4;q++) {
                    yaw=angle+q*QuarterTurn;
                    for(int i=-5;i<=5;i++){
                        float x=i*1.52f;
                        Strap(V(x,273.8f,8.28f),V(x,278.2f,8.28f),Vector3.forward,.24f,EMetal);
                        Strap(V(x,279.3f,8.3f),V(x,281.6f,8.3f),Vector3.forward,.12f,EMetal);
                    }
                    Strap(V(-8.3f,281.6f,8.3f),V(8.3f,281.6f,8.3f),Vector3.forward,.16f,EDetail);
                    for(int i=0;i<5;i++){
                        float a=4.9f-i*.69f,b=a-.69f;
                        float low=283+i*3.4f,hi=low+3.4f;
                        Truss(V(-a,low,a),V(a,low,a),V(b,hi,b),V(-b,hi,b),.26f,false,EMetal);
                        Beam(V(a,low,a),V(b,hi,b),.19f,EDetail,0,4);
                    }
                }
                yaw=angle;
            }
            Drum(8,far?4.75f:2.3f,1.35f,283,300,0x846855);
            Drum(12,3.3f,3.3f,296,297.2f,ELit,5);
            Drum(8,1.64f,.89f,300,315,0xbab1a2);
            Drum(8,.9f,.54f,315,324,0xa39d92);
            Drum(6,.5f,.36f,324,330,0xebe6d8);
            if(!far)for(int h=301;h<=316;h+=3)Drum(10,1.85f,1.85f,h,h+.53f,EDark);
            Drum(6,.52f,.41f,329.42f,330,0x71221d,0);
            m.ObstructionHead(World(V(0,329.71f,0)),2);
        }
        void Eiffel() {
            float angle=yaw;
            for(int side=0;side<4;side++) {
                yaw=angle+side*QuarterTurn;
                Pylon();Arch();
                Gallery(57.63f,70.69f,true);Gallery(115.73f,40.96f,false);
                Shaft();
            }
            yaw=angle;
            Box(21,21,194.4f,195.72f,EMetal);
            Box(20,20,195.72f,196.07f,ELit,5);
            Lantern();
        }
    }
}
