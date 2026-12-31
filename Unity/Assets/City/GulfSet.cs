using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] GulfSet={
            new Mark("Kingdom","Kingdom Centre",24.711428,46.67441,44,302.3f,18),
            new Mark("Faisaliah","Al Faisaliah Centre",24.690253,46.68508,46,267,18),
            new Mark("Kuwait","Kuwait Towers",29.39000,48.00306,55,187),
            new Mark("Bahrain","Bahrain World Trade Center",26.23917,50.58139,77,240,-17),
            new Mark("Torch","Aspire Tower 路 The Torch Doha",25.262472,51.444833,33,300),
            new Mark("EmiratesOffice","Emirates Office Tower",25.2176177,55.283633533,34,354.6f),
            new Mark("EmiratesHotel","Jumeirah Emirates Towers Hotel",25.217581576,55.282375894,34,309f),
            new Mark("EmiratesBoulevard","The Boulevard at Emirates Towers",25.21755,55.28294,178,18.86f),
            new Mark("EmiratesMall","Mall of the Emirates and Ski Dubai",25.118056,55.200556,412,85),
            new Mark("CapitalGate","Capital Gate",24.418637,54.434692,47,160,6)
        };
        bool BuildGulf() {
            switch(l.Id) {
                case "Kingdom": Kingdom();break;
                case "Faisaliah": Faisaliah();break;
                case "Kuwait": Kuwait();break;
                case "Bahrain": Bahrain();break;
                case "Torch": Torch();break;
                case "EmiratesOffice":case "EmiratesHotel":case "EmiratesBoulevard":Emirates();break;
                case "EmiratesMall":new EmiratesMall(m,origin,far).Build(MallParcel(l));break;
                case "CapitalGate": CapitalGate();break;
                default:return false;
            }
            return true;
        }
        // Elliptical shell cut by a parabola. Bridge spans a genuine void.
        void Kingdom(){
            int n=far?16:48;
            Drum(n,41,41,-4,190,0x63889e,4,0,0,.49f);
            for(int i=0;i<n;i++){
                float a=-2*Mathf.PI*i/n,b=-2*Mathf.PI*(i+1)/n;
                // Close the ellipse exactly where the two sides of the saddle meet.
                var p=V(41*Mathf.Cos(a),190,i==0 || i==n/2?0:20.09f*Mathf.Sin(a));
                var q=V(41*Mathf.Cos(b),190,i+1==n || i+1==n/2?0:20.09f*Mathf.Sin(b));
                var c=V(q.x,192+109*Mathf.Pow(q.x/41,2),q.z);
                var d=V(p.x,192+109*Mathf.Pow(p.x/41,2),p.z);
                Quad(p,q,c,d,0x6288a2,4,190);
                Beam(c,d,1.1f,Steel);
                if(i<n/2){
                    var oppositeC=V(c.x,c.y,-c.z);var oppositeD=V(d.x,d.y,-d.z);
                    if(i==0)m.Tri(World(d),World(c),World(oppositeC),0x677789);
                    else if(i+1==n/2)m.Tri(World(d),World(c),World(oppositeD),0x677789);
                    else Quad(d,c,oppositeC,oppositeD,0x677789);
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
            // Concrete diameters at grade are 20, 18 and 12 m. The
            // observation galleries interrupt the enamel on the main shaft.
            const int concrete=0xe2e1cf;
            int[] tile={0x26617a,0x3b7c90,0x5b8b97,0x347588,0x539190,0x487889,0x729299,0x4d8495};
            void Globe(float x,float y,float z,float radius,float lo,float hi){
                bool deck=hi>lo;
                int count=far?20:radius>10?96:56,rows=far?8:radius>10?36:22;
                float Width(float dy)=>Mathf.Sqrt(Mathf.Max(.01f,radius*radius-dy*dy));
                float edge=radius*.992f;
                float a=-edge;
                var lower=Ring(count,Width(a),y+a,0,1,x,z);
                void Row(float b,int row,bool pane){
                    var upper=Ring(count,Width(b),y+b,0,1,x,z);
                    for(int j=0;j<count;j++){
                        int k=(j+1)%count;
                        if(pane){
                            GlassQuad(lower[j],lower[k],upper[k],upper[j],0x5d8390);
                            if(!far && (j&1)==0)Beam(lower[j],upper[j],.057f,0xe3e4db,0,5);
                        }else{
                            // Interleaved cool and muted panels on a single skin.
                            int hash=unchecked(j*73856093 ^ row*19349663);
                            int tint=far?0x467c8b:tile[(hash^(hash>>6)^(hash>>11))&7];
                            if(far)Quad(lower[j],lower[k],upper[k],upper[j],tint);
                            else{
                                // Shared scalloped seams avoid a coplanar decal layer.
                                // The next row uses the exact same edge as this one.
                                Vector3 Edge(Vector3 u,Vector3 v,float t){
                                    var midpoint=(u+v)*.5f;
                                    if(Mathf.Abs(t)>=edge-.001f || deck && (t==lo || t==hi))return midpoint;
                                    float h=t-.042f-.145f*(1-t*t/(radius*radius));
                                    return Polar(Width(h)+.032f,y+h,-2*Mathf.PI*(j+.5f)/count)+V(x,0,z);
                                }
                                var p=Edge(lower[j],lower[k],a);var q=Edge(upper[j],upper[k],b);
                                Quad(lower[j],p,q,upper[j],tint);
                                Quad(p,lower[k],upper[k],q,tint);
                            }
                        }
                    }
                    lower=upper;a=b;
                }
                for(int r=1;r<=rows;r++){
                    float b=edge*Mathf.Sin(Mathf.PI*(r/(float)rows-.5f));
                    if(deck && a<lo && b>=lo){
                        if(lo-a>.001f)Row(lo,r,false);
                        Row(hi,r,true);
                    }
                    if(b>a+.001f)Row(b,r,false);
                }
                if(!deck)return;
                // Recess the opaque inner wall from the breakable gallery.
                Drum(count/2,Width(lo)*.82f,Width(hi)*.82f,y+lo-.19f,y+hi+.15f,0x324e5c,3,x,z);
                foreach(float t in new[]{lo,hi}){
                    float r=Width(t);
                    Drum(count,r+.21f,r+.18f,y+t-.095f,y+t+.095f,concrete,0,x,z);
                    if(!far)Drum(count,r+.11f,r+.11f,y+t-.23f,y+t-.19f,0xc1d2ce,0,x,z);
                }
            }
            for(int i=0;i<3;i++){
                float x=i==0?0:i==1?-35:25,z=i==0?0:i==1?19:26,h=i==0?187:i==1?147:113;
                float toe=i==0?10:i==1?9:6;
                int n=far?12:36;
                Drum(n,toe,toe,-5,0,concrete,0,x,z);
                Drum(n,toe,.42f,0,h-.46f,concrete,0,x,z);
                Drum(n,.42f,.32f,h-.46f,h-.11f,0xa6aeaf,0,x,z);
                CrestBeacon(V(x,h-.11f,z),.43f,3);
                if(!far){
                    Drum(n,toe+.51f,toe+.36f,.02f,.43f,0xb0afa6,0,x,z);
                    for(int k=0;k<12;k++){
                        float u=k*Mathf.PI/6;
                        var basePoint=Polar(toe,.43f,u)+V(x,0,z);
                        var neck=Polar(toe-(toe-.42f)*8/(h-.46f),8,u)+V(x,0,z);
                        Beam(basePoint,neck,.084f,0xc9c9bf,0,5);
                    }
                }
                if(i==2)continue;
                if(i==1)Globe(x,75,z,16.2f,0,0);
                else{
                    Globe(0,76,0,18,3.5f,8.2f);
                    Globe(0,123,0,8,-1.27f,1.83f);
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
                var foot=Polar(15,241,a);
                var tip=Polar(19,278+22*Mathf.Cos(a),a);
                float radius=far?.9f:.55f;
                if(j!=0){Beam(foot,tip,radius,Steel);continue;}
                BeaconPost(foot,tip,radius,.55f,.55f,5,Steel);
                CrestBeacon(tip+Vector3.right*.21f,.43f,3);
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
