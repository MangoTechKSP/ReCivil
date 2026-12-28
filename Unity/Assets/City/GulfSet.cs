using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] GulfSet={
            new Mark("Kingdom","Kingdom Centre",24.711428,46.67441,44,302.3f,18),
            new Mark("Faisaliah","Al Faisaliah Centre",24.690253,46.68508,46,267,18),
            new Mark("Kuwait","Kuwait Towers",29.39000,48.00306,55,187),
            new Mark("Bahrain","Bahrain World Trade Center",26.23917,50.58139,77,240,-17),
            new Mark("Torch","Aspire Tower · The Torch Doha",25.262472,51.444833,33,300),
            new Mark("CapitalGate","Capital Gate",24.418637,54.434692,47,160,6)
        };
        bool BuildGulf() {
            switch(l.Id) {
                case "Kingdom": Kingdom();break;
                case "Faisaliah": Faisaliah();break;
                case "Kuwait": Kuwait();break;
                case "Bahrain": Bahrain();break;
                case "Torch": Torch();break;
                case "CapitalGate": CapitalGate();break;
                default:return false;
            }
            return true;
        }
        // East, south and northwest wing axes measured in the local EN frame.
        // Terrace heights are rounded to the stepped sections in the Dubai tile.
        static readonly float[] BurjLevels={
            70,105,130,160,200,235,270,315,360,405,460,520,
            545,560,580,605,625,645,660,680,700
        };
        void Khalifa() {
            int n=far?8:20;
            Drum(n,21.6f,16.6f,-6,405,0x6990a3,4);
            Drum(n,16.6f,12.5f,405,543,0x7393a5,3);
            Drum(n,12.5f,7.2f,543,646,0x8da7b2,3);
            Drum(n,7.2f,5.7f,646,710,Steel,16);
            const float firstAxis=144*Mathf.Deg2Rad;
            for(int arm=0;arm<3;arm++){
                float a=firstAxis-arm*2.0943951f;
                var axis=Polar(1,0,a);
                var across=Polar(1,0,a+Mathf.PI*.5f);
                var foot=axis*53;
                Loft(Rect(62,43,-5,foot.x,foot.z,a),Rect(58,38,13,foot.x,foot.z,a),0x45697b,3);
                Box(60,39,13,14,Steel,0,foot.x,foot.z,a);
                var entry=axis*73;
                Drum(n,18,17,-3,10,0x7998a6,4,entry.x,entry.z);
                Drum(n,18,17,10,11.7f,White,0,entry.x,entry.z);
                for(int tier=0;tier<4;tier++) {
                    int k=tier*3+arm;
                    float h=BurjLevels[k],lo=tier==0?-5:BurjLevels[k-3]-.2f;
                    float length=44.5f-8.9f*tier;
                    float width=13.3f-.58f*tier;
                    var tip=axis*length;
                    int tint=tier%2==0?0x7392a4:0x829eac;
                    // The rounded face returns into two straight strips, with a
                    // single roof band on each terrace and mirrored corner piers.
                    Box(length,2*width,lo,h-1.25f,tint,4,tip.x*.5f,tip.z*.5f,a);
                    Drum(n,width,width,lo,h-1.25f,tint,4,tip.x,tip.z);
                    Drum(n,width+.24f,width+.24f,h-1.25f,h,Steel,0,tip.x,tip.z);
                    Box(length,2*width+.4f,h-1.25f,h,Steel,0,tip.x*.5f,tip.z*.5f,a);
                    if(far)continue;
                    for(int j=-1;j<=1;j+=2){
                        var edge=tip+across*(j*width);
                        Beam(edge+Vector3.up*lo,edge+Vector3.up*h,.46f,White);
                        Beam(edge+Vector3.up*(h-1),edge-axis*8.9f+Vector3.up*(h-1),.23f,0xffe1a0,5);
                        for(float x=length-4;x>12;x-=4.4f){
                            var p=axis*x+across*(width*j);
                            Beam(p+Vector3.up*lo,p+Vector3.up*h,.21f,0xc4d1d7,0,4);
                        }
                    }
                    for(int j=-4;j<=4;j++){
                        var p=tip+Polar(width+.07f,0,a+j*Mathf.PI/10);
                        Beam(p+Vector3.up*lo,p+Vector3.up*h,.2f,0xc7d6dd,0,4);
                    }
                    // The mechanical floors cross both side elevations and the nose.
                    for(float y=68;y<h-6;y+=82)if(y>lo+1){
                        Drum(n,width+.1f,width+.1f,y,y+4.8f,0x405569,18,tip.x,tip.z);
                        Box(length,2*width+.2f,y,y+4.8f,0x405569,18,tip.x*.5f,tip.z*.5f,a);
                        Drum(n,width+.31f,width+.31f,y+4.8f,y+5.35f,White,0,tip.x,tip.z);
                    }
                }
            }
            // Three interleaved lobes continue into the steel pinnacle.
            for(int k=12;k<BurjLevels.Length;k++){
                int tier=(k-12)/3;
                float angle=firstAxis-2.0943951f*(k%3)+(tier==1?0:-Mathf.PI/3);
                float y=BurjLevels[k],r=7.7f-1.65f*tier;
                float lo=tier==0?398:BurjLevels[k-3]-35;
                var p=Polar(13.2f-3.3f*tier,0,angle);
                Drum(n,r,r,lo,y-1,0x90aab8,4,p.x,p.z);
                Drum(n,r+.17f,r+.16f,y-1,y,White,0,p.x,p.z);
                if(!far)for(int j=-2;j<=2;j++){
                    var edge=p+Polar(r,0,angle+j*Mathf.PI/5);
                    Beam(edge+Vector3.up*lo,edge+Vector3.up*y,.21f,Steel,0,4);
                }
            }
            Drum(n,5.7f,3.4f,709,739,Steel,16);
            Drum(n,3.4f,1.9f,738,768,White,16);
            for(int i=0;i<3;i++){
                float y=710+i*16;
                var edge=Polar(5-i,0,firstAxis-i*2.0943951f);
                Drum(n,1.75f,1.15f,y-22,y+11,Steel,16,edge.x,edge.z);
                Drum(n,1.22f,1.22f,y+11,y+11.55f,0xffdcaa,5,edge.x,edge.z);
            }
            Spire(768,828,1.65f);
        }
        // Elliptical shell cut by a parabola. Bridge spans a genuine void.
        void Kingdom(){
            int n=far?16:48;
            Drum(n,41,41,-4,190,0x63889e,4,0,0,.49f);
            for(int i=0;i<n;i++){
                float a=-2*Mathf.PI*i/n,b=-2*Mathf.PI*(i+1)/n;
                var p=V(41*Mathf.Cos(a),190,20.09f*Mathf.Sin(a));
                var q=V(41*Mathf.Cos(b),190,20.09f*Mathf.Sin(b));
                var c=V(q.x,192+109*Mathf.Pow(q.x/41,2),q.z);
                var d=V(p.x,192+109*Mathf.Pow(p.x/41,2),p.z);
                Quad(p,q,c,d,0x6288a2,4,190);
                Beam(c,d,1.1f,Steel);
                if(i<n/2){
                    Quad(d,c,V(c.x,c.y,-c.z),V(d.x,d.y,-d.z),0x677789);
                    if(!far)Beam(c+Vector3.up,d+Vector3.up,.33f,0x729aff,5);
                }
            }
            Box(81,7,295,301,Dark,3);Box(81,8,301,302.3f,Steel);
            Box(81,8,294.5f,295,0x90cbff,5);
            if(!far)for(int i=0;i<4;i++)Drum(n,41.2f,41.2f,41+43*i,43+43*i,Steel,0,0,0,.49f);
        }
        void Faisaliah(){
            for(int i=0;i<8;i++){
                float w=77-5.75f*i,y=i*24;
                Loft(Rect(w,w,y-2),Rect(w-5.75f,w-5.75f,y+22),0x788e9a,3);
                Box(w-4,w-4,y+22,y+24,0xcebd98);
            }
            Ball(0,211,0,12,12,0xe3a343,4,far?6:14);
            Box(32,32,192,196,Steel);
            for(int i=0;i<4;i++){
                float a=Mathf.PI*(.25f+.5f*i);
                var p=Polar(56,-5,a);var q=Polar(23,193,a);
                Beam(p,q,2.5f,0xcac8bb);Beam(q,V(0,267,0),1.25f,White);
                if(!far)Beam(q,V(0,245,0),.65f,Steel);
            }
            Spire(248,267,1);
        }
        void Kuwait(){
            int n=far?6:14;
            for(int i=0;i<3;i++){
                float x=i==0?0:i==1?-35:25,z=i==0?0:i==1?19:26,h=i==0?187:i==1?147:113;
                Drum(2*n,i==2?3:7,.42f,-5,h,0xe2e1cf,0,x,z);
                if(i==2)continue;
                float y=i==0?84:72;
                Ball(x,y,z,18,18,0x467f8e,4,n);
                if(i==0){
                    Drum(n*2,17.8f,16.3f,y+3,y+9,Dark,3);
                    Drum(n*2,18,18,y+2,y+3,White);
                    Ball(0,123,0,8,8,0x488899,4,n);
                    Drum(n*2,8.2f,8,122,125,0xe2eef2,3);
                }
            }
        }
        void Bahrain(){
            int n=far?6:15;
            for(int sign=-1;sign<=1;sign+=2){
                for(int i=0;i<n;i++){
                    float u=i/(float)n,v=(i+1)/(float)n;
                    float a=1+42*(1-Mathf.Pow(u,1.75f)),b=1+42*(1-Mathf.Pow(v,1.75f));
                    float y=u*237-4,z=v*237-4;
                    Loft(Rect(a,8+.76f*a,y,sign*(19+a*.5f)),Rect(b,8+.76f*b,z,sign*(19+b*.5f)),0x6c98ac,4,false,y);
                    for(int j=-1;j<=1;j+=2){
                        Beam(V((19+a)*sign,y,(4+.38f*a)*j),V((19+b)*sign,z,(4+.38f*b)*j),1.1f,White);
                        if(!far)Beam(V((20+a*.50f)*sign,y,(4+.38f*a)*j),V((20+b*.50f)*sign,z,(4+.38f*b)*j),.55f,Steel);
                    }
                }
                Beam(V(sign*19,-4,0),V(sign*19,240,0),2.4f,White);
            }
            for(int i=0;i<3;i++){
                int y=62+40*i;
                Box(41,5,y-2,y+1,Steel);Box(39,5,y+1,y+1.5f,0xffdf99,5);
                Beam(V(0,y,-7),V(0,y,2),2.1f,White);
                for(int j=0;j<3;j++){
                    float a=2.094395f*j+i*.48f;
                    Loft(Rect(2.9f,1,y,0,-6),Rect(.5f,.5f,y+14*Mathf.Sin(a),14*Mathf.Cos(a),-6),White);
                }
            }
        }
        void Torch(){
            int n=far?10:24;
            float[] r={22,21,11,9,11,17,19,18,16,5};
            float[] h={-4,16,82,142,181,208,219,234,242,250};
            for(int i=1;i<h.Length;i++){
                Drum(n,r[i-1],r[i],h[i-1],h[i],i==7?Dark:0x819198,4);
                if(!far)for(int j=0;j<n;j++){
                    float a=j*2*Mathf.PI/n;
                    Beam(Polar(r[i-1],h[i-1],a),Polar(r[i],h[i],a),.27f,Steel);
                }
            }
            for(int i=0;i<4;i++)Drum(n,19.3f,19.3f,219+i*5,220+i*5,0xffb358,5);
            for(int j=0;j<n;j++){
                float a=j*2*Mathf.PI/n;
                Beam(Polar(15,241,a),Polar(19,278+22*Mathf.Cos(a),a),far?.9f:.55f,Steel);
            }
            Drum(n,6,9,249,256,0xffa03d,5);
        }
        void CapitalGate(){
            int n=far?10:24;
            for(int i=0;i<10;i++){
                float u=i*.1f,v=u+.1f,y=i*16;
                var p=Ring(n,23+u*6,y==0?-4:y,i%2*Mathf.PI/n,.79f,17-40*u*u,0);
                var q=Ring(n,23+v*6,y+16,(i+1)%2*Mathf.PI/n,.79f,17-40*v*v,0);
                Loft(p,q,0x55869b,4,i==9,y);
                if(!far)for(int j=0;j<n;j++){
                    Beam(p[j],q[j],.26f,Steel);
                    Beam(p[j],q[(j+n+1-2*(i%2))%n],.26f,Steel);
                }
            }
            Drum(n,31,31,124,126,White,0,-10,0,.84f);
            Drum(n,29.5f,29.5f,159,160,White,0,-23,0,.79f);
        }
    }
}
