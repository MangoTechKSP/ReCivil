using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Stadium coordinates use the long axis of the pitch as local X. Constant
        // angular spacing lets the facade, terraces and roof share support lines.
        const float Turn=2*Mathf.PI;
        static Vector3 Oval(float a,float x,float z,float h,float power=2){
            float u=Mathf.Cos(a),v=Mathf.Sin(a);
            float e=power==2?1:Mathf.Pow(Mathf.Pow(Mathf.Abs(u),power)+Mathf.Pow(Mathf.Abs(v),power),-1/power);
            return V(x*u*e,h,z*v*e);
        }
        static Vector3[] Track(int n,float x,float z,float h,float power=2,float dip=0){
            var ring=new Vector3[n];
            for(int i=0;i<n;i++){
                float a=-Turn*i/n;
                ring[i]=Oval(a,x,z,h-dip*Mathf.Cos(a)*Mathf.Cos(a),power);
            }
            return ring;
        }
        // Outer skins and upward-facing tiers require opposite winding.
        void JoinRings(Vector3[] a,Vector3[] b,int color,int kind=0,bool reverse=false){
            for(int i=0;i<a.Length;i++){
                int j=(i+1)%a.Length;
                if(reverse)Quad(a[j],a[i],b[i],b[j],color,kind);
                else Quad(a[i],a[j],b[j],b[i],color,kind);
            }
        }
        void Strip(Vector3 a,Vector3 b,float width,int color,int kind=0){
            var dir=b-a;
            var u=Vector3.Cross(dir,Vector3.up);
            if(u.sqrMagnitude<.00001f)u=Vector3.right;
            u=u.normalized*(width*.5f);
            Quad(a+u,b+u,b-u,a-u,color,kind);
        }
        void Pitch(float baseY){
            const int line=0xe7ebd8;
            float h=baseY;
            Box(112,74,.4f,h,0x3e7738);
            if(far)return;
            for(int i=0;i<16;i+=2)Box(6.56f,68,h,h+.042f,0x568847,0,-49.22f+6.5625f*i);
            h+=.065f;
            void Marking(float w,float d,float x,float z){
                Quad(V(x-w,h,z+d),V(x+w,h,z+d),V(x+w,h,z-d),V(x-w,h,z-d),line);
            }
            Marking(.093f,34,0,0);
            JoinRings(Track(32,9.05f,9.05f,h),Track(32,9.24f,9.24f,h),line,0,true);
            Marking(.22f,.22f,0,0);
            foreach(int s in new[]{-1,1}){
                Marking(52.5f,.1f,0,s*34);Marking(.1f,34,s*52.5f,0);
                Marking(.1f,20.16f,s*36,0);Marking(.1f,9.16f,s*47,0);
                Marking(.25f,.25f,s*41.5f,0);
                for(int k=-1;k<=1;k+=2){
                    Marking(8.25f,.1f,s*44.25f,k*20.16f);Marking(2.75f,.1f,s*49.75f,k*9.16f);
                    Beam(V(s*52.5f,h,k*3.66f),V(s*52.5f,h+2.44f,k*3.66f),.09f,White,0,4);
                    Beam(V(s*52.5f,h+2.44f,k*3.66f),V(s*54.35f,h,k*3.66f),.057f,White,0,3);
                }
                Beam(V(s*52.5f,h+2.44f,-3.66f),V(s*52.5f,h+2.44f,3.66f),.1f,White,0,4);
                for(int k=0;k<10;k++){
                    float a=(k-5)*.183f;
                    Strip(V(s*(41.5f-9.15f*Mathf.Cos(a)),h,9.15f*Mathf.Sin(a)),
                        V(s*(41.5f-9.15f*Mathf.Cos(a+.183f)),h,9.15f*Mathf.Sin(a+.183f)),.17f,line);
                }
            }
        }
        void Stadium(){
            bool nest=l.Id=="BeijingNest",wem=l.Id=="Wembley",jp=l.Id=="JapanStadium",br=l.Id=="Maracana",
                cape=l.Id=="CapeStadium",fnb=l.Id=="FNB",allianz=l.Id=="Allianz",madrid=l.Id=="Bernabeu";
            int n=far?28:80;
            float x=nest?166.5f:wem?146:jp?175:br?147.5f:cape?145:fnb?151:allianz?129:110;
            float z=nest?147:wem?132:jp?130:br?129:cape?132.5f:fnb?144:allianz?113.5f:121;
            float h=wem?52:l.Height;
            float power=madrid?4.45f:wem?2.68f:allianz?3.35f:nest || br || cape || fnb?2:2.32f;
            float slope=nest?25:cape?12:br?2:0;
            int seats=br?0x70b3d0:jp?0x747762:fnb?0xcd7034:cape?0x84919a:madrid?0x2b4d94:0xa4282b;
            float rim=h-(nest?16:jp?7:allianz?7:cape?10:6);
            bool athletics=nest||jp;
            float ox=athletics?95:br?77:64,oz=athletics?52:br?58:45;
            var foundation=Track(n,x-5,z-5,.85f,power);
            Loft(Track(n,x-4,z-4,-9,power),foundation,0x83898b);
            if(athletics){
                float ground=.995f;
                JoinRings(Track(n,80,36,ground,2.6f),Track(n,89,45,ground,2.6f),0xa55143,0,true);
                if(!far)for(int k=0;k<9;k++)
                    JoinRings(Track(n,80+k*1.1f,36+k*1.1f,ground+.024f,2.6f),Track(n,80.12f+k*1.1f,36.12f+k*1.1f,ground+.024f,2.6f),White,0,true);
            }
            Pitch(1.14f);
            float sx=x-(nest?19:allianz?12:8),sz=z-(nest?19:allianz?12:8);
            float steps=far?1:12;
            Vector3[] Tier(float t)=>Track(n,Mathf.Lerp(ox,sx,t),Mathf.Lerp(oz,sz,t),Mathf.Lerp(1.45f,rim-4,t),
                Mathf.Lerp(athletics?2.45f:3.7f,power,t),slope*t*.72f);
            var prev=Tier(0);
            for(int i=1;i<=steps;i++){
                var next=Tier(i/steps);int col=seats;
                if(!far && (i==5 || i==9))col=0x676467;
                else if(br && i<6)col=0xe4b954;
                else if(jp)col=i<5?0x88765e:i>8?0x788264:0xb5a68a;
                else if(allianz && i>8)col=0xc5beb5;
                JoinRings(prev,next,col,0,true);
                if(!far && (i==5 || i==9)){
                    var lip=Tier((i-.2f)/steps);
                    JoinRings(lip,next,0xfad39c,5,true);
                }
                prev=next;
            }
            if(!far){
                var foot=Tier(0);
                for(int i=0;i<n;i+=2)Strip(foot[i]+Vector3.up*.22f,prev[i]+Vector3.up*.33f,1.32f,0xc8bfb1);
            }
            JoinRings(prev,Track(n,sx-1,sz-1,1,power),nest?0xd84427:0x4b4547,nest?8:0,true);
            var edge=Track(n,x,z,h,power,slope);
            var mouth=Track(n,ox+4,oz+5,h-(nest?11:5),athletics?2.5f:3.7f,slope*.59f);
            if(nest){
                // The red inner bowl and the independent saddle-shaped steel envelope.
                JoinRings(Track(n,sx-1,sz-1,1),Track(n,sx+1,sz+1,h-10,2,slope*.9f),0xbd3725,8);
                var apron=Track(n,x-21,z-21,1);
                JoinRings(edge,mouth,0xbbab9c,8);
                NestLacing(apron,edge,mouth);
            }else if(allianz){
                PillowSkin(x,z,h,power);
                JoinRings(Track(far?28:96,x-4.14f,z-4.14f,h,power),
                    Track(far?28:96,ox+4,oz+5,h-5,3.7f),0xd0cfd2);
            }else if(madrid){
                SteelVeil(x,z,h,power);
                JoinRings(Track(n,x-3,z-3,h,power),mouth,0xa5adb4);
            }else if(jp){
                TimberTiers(n,x,z,h,power);
                JoinRings(edge,mouth,0xe0e4df);
            }else if(fnb){
                ClayPattern(x,z,h);
                JoinRings(edge,mouth,0xaaa4a0);
            }else{
                var under=Track(n,x-3,z-3,h-4,power,slope);
                JoinRings(foundation,under,cape?0xc2cbce:0x536475,wem?3:0);
                JoinRings(under,edge,0xdcdde0);
                if(cape && !far){
                    var band=Track(n,x-6,z-6,12,power,4);
                    JoinRings(Track(n,x-3,z-3,.88f,power),band,0x7a939e,3);
                    JoinRings(band,edge,0xe4e1da);
                }
                var peak=Track(n,x*.72f+ox*.28f,z*.72f+oz*.28f,h-1,power,slope*.78f);
                JoinRings(edge,peak,White);
                JoinRings(peak,mouth,wem?0xbcc2c9:0xeceeea);
                if(wem)WembleyArch();
                if(!far){
                    for(int i=0;i<n;i++){
                        if(br || wem || i%2==0)Beam(foundation[i],edge[i]-Vector3.up*.62f,br?1.41f:.44f,
                            br?0xc9c5b6:White,0,4);
                        if(br && i%10==0) {
                            var a=foundation[i];var b=a*1.34f;
                            Vector3 w=Vector3.Cross(a.normalized,Vector3.up)*3.7f;
                            var p=a+Vector3.up*13;
                            Quad(p-w,p+w,b+w,b-w,0xb7b2a9);
                        }
                    }
                    if(br)for(int j=0;j<3;j++)JoinRings(Track(n,x-3,z-3,7+j*6),Track(n,x-1,z-1,8+j*6),Pale);
                }
            }
            if(!far){
                // The ring carries roof ribs and individual lights over the stands.
                for(int i=0;i<n;i++){
                    if(!nest && i%2==0)Strip(edge[i]+Vector3.up*.09f,mouth[i]+Vector3.up*.09f,.7f,0x9da8ac);
                    var a=mouth[i];var b=mouth[(i+1)%n];
                    Quad(a,b,b-Vector3.up*1.4f,a-Vector3.up*1.4f,i%4==1?Dark:0xe5edff,i%4==1?0:5);
                }
            }
        }
        void NestLacing(Vector3[] apron,Vector3[] edge,Vector3[] mouth){
            int n=edge.Length;
            // A bent primary ribbon continues over the roof and crosses a separate
            // counterwound family. Each intermediate node lies on the curved shell.
            int bands=far?24:116;
            Vector3 Trim(Vector3 p){p.y=Mathf.Min(p.y,69);return p;}
            Vector3 Strand(float f,float t) {
                int j=Mathf.FloorToInt(f);float a=f-j;
                int i=(j%n+n)%n,k=(i+1)%n;
                Vector3 e=Vector3.Lerp(edge[i],edge[k],a);
                if(t<1){
                    var p=Vector3.Lerp(Vector3.Lerp(apron[i],apron[k],a),e,t);
                    return p+V(p.x,0,p.z).normalized*(4*Mathf.Sin(t*Mathf.PI));
                }
                return Vector3.Lerp(e,Vector3.Lerp(mouth[i],mouth[k],a),t-1)+Vector3.up*(.23f*Mathf.Sin(Mathf.PI*t));
            }
            for(int b=0;b<bands;b++) {
                float phase=b*2.39996f,f=b*n/(float)bands;
                float skew=n*(.032f+.062f*Mathf.Abs(Mathf.Sin(phase)))*(b%2==0?1:-1);
                float width=b%5==0?2.66f:1.45f;
                int steps=far?2:6;
                for(int j=0;j<steps*2;j++){
                    float t=j/(float)steps,s=(j+1f)/steps;
                    float start=f+skew*t,end=f+skew*s;
                    var p=Strand(start,t);var q=Strand(end,s);
                    var nrm=j<steps?V(p.x,0,p.z).normalized:Vector3.up;
                    var cross=Vector3.Cross(q-p,nrm).normalized*width*.5f;
                    int col=b%3==0?0x9fa3a3:b%3==1?0xe4dfdb:0xbdbfbf;
                    Quad(Trim(p-cross),Trim(p+cross),Trim(q+cross),Trim(q-cross),col,8);
                    if(!far && b%3==0)Quad(Trim(p-cross),Trim(p-cross-nrm*.62f),Trim(q-cross-nrm*.62f),Trim(q-cross),0x727d84);
                    if(!far && b%9==0 && j<steps)Strip(p+nrm*.36f,q+nrm*.36f,.48f,0xff5831,5);
                }
            }
        }
        void WembleyArch(){
            int count=far?24:48,sections=far?3:8;
            Vector3 Point(int i,int j){
                float t=i*Mathf.PI/count,a=j*Turn/sections;
                var centre=V(157.5f*Mathf.Cos(t),129.3f*Mathf.Sin(t),38+52*Mathf.Sin(t));
                var normal=V(Mathf.Cos(t),Mathf.Sin(t),0);
                return centre+(normal*Mathf.Cos(a)+Vector3.forward*Mathf.Sin(a))*3.36f;
            }
            for(int i=0;i<count;i++)for(int j=0;j<sections;j++){
                var p=Point(i,j);var q=Point(i+1,j);
                // Seat the socket in the top chord at the midpoint of the span.
                if(i==count/2 && j==0)CrestBeacon(p+Vector3.forward*.08f,.67f);
                if(far){ Quad(p,q,Point(i+1,j+1),Point(i,j+1),White);continue;}
                Beam(p,q,.29f,White,j%3==0?5:0,4);
                Beam(p,Point(i+1,j+1),.162f,0xc8cfd4,0,3);
                if(i%2==0)Beam(p,Point(i,j+1),.25f,Steel,0,3);
                if(j==2 && i>=8 && i<count-7 && i%2==0){
                    var hook=Point(i,j);
                    Beam(hook,V(hook.x*.88f,51,101),.19f,White,0,3);
                    Beam(hook,V(hook.x*.75f,50,-91),.2f,0xaab1b4,0,3);
                }
            }
        }
        void PillowSkin(float x,float z,float h,float power){
            int n=far?28:96,rows=far?4:10;
            Vector3 Point(float i,float t){
                float f=Mathf.Sin(t*2.18f),d=23*(1-f);
                return Oval(i*Turn/n,x-d,z-d,h*t,power);
            }
            for(int j=0;j<rows;j++)for(int i=0;i<n;i++){
                float a=j/(float)rows,b=(j+1f)/rows,k=i+.5f*(j%2);
                var p=Point(k,a);var q=Point(k+1,a);
                var s=Point(k+.5f,b);var t=Point(k-.5f,b);
                if(far){Quad(p,q,s,t,j==1?0xe7545b:White,j==1?5:0);continue;}
                var mid=(p+q+s+t)*.25f;
                mid+=V(mid.x,0,mid.z).normalized*.85f;
                int tint=(j*3+i)%4==0?0xeeeae5:0xdfe1e1;
                m.Tri(World(p),World(mid),World(q),tint);
                m.Tri(World(q),World(mid),World(s),0xd2d6d7);
                m.Tri(World(s),World(mid),World(t),0xc9ced1);
                m.Tri(World(t),World(mid),World(p),tint);
                Quad(p,q,Vector3.Lerp(q,mid,.1f),Vector3.Lerp(p,mid,.1f),0xf32c37,5);
            }
        }
        void SteelVeil(float x,float z,float h,float power){
            int n=far?24:88,rows=far?3:20;
            Vector3[] RingAt(float t,float bias){
                var arr=new Vector3[n];
                for(int i=0;i<n;i++){
                    float a=-Turn*i/n;
                    float w=Mathf.Sin(t*Mathf.PI),bulge=w*(3+3*Mathf.Cos(a*3+t*5));
                    var p=Oval(a,x-3+bulge+bias,z-3+bulge+bias,h*t-w*(3+Mathf.Cos(3*a-t*3)*3),power);
                    arr[i]=p+V(0,0,w*6);
                }
                return arr;
            }
            for(int j=0;j<rows;j++){
                float t=j/(float)rows,s=(j+1f)/rows;
                var next=RingAt(s,0);
                JoinRings(RingAt(t,0),next,far?0xc2c7cc:0x495364,j<2?3:0);
                if(!far){
                    JoinRings(RingAt(Mathf.Lerp(t,s,.16f),1.08f),next,j%4==2?0xc3c6c8:0xe0dfda);
                    if(j==3 || j==18)JoinRings(RingAt(t,.08f),RingAt(Mathf.Lerp(t,s,.075f),.08f),0x95c5ff,5);
                }
            }
        }
        void TimberTiers(int n,float x,float z,float h,float power){
            float d=(h-2)/4;
            for(int j=0;j<4;j++){
                float y=2+j*d,over=6-j;
                JoinRings(Track(n,x-10,z-10,y-2,power),Track(n,x-8,z-8,y+d-1,power),0x595149,3);
                JoinRings(Track(n,x-over,z-over,y+d-3,power),Track(n,x,z,y+d-1.25f,power),0xa67f59);
                JoinRings(Track(n,x,z,y+d-1.25f,power),Track(n,x,z,y+d,power),White);
                if(!far){
                    if(j<3)JoinRings(Track(n,x-1,z-1,y+d,power),Track(n,x-1.8f,z-1.8f,y+d+2,power),0x567448);
                    for(int i=0;i<n;i++){
                        var a=Oval(-i*Turn/n,x-over,z-over,y,power);
                        var b=Oval(-(i+1)*Turn/n,x-1,z-1,y+d-.8f,power);
                        Beam(a,b,.51f,Pale,0,3);
                    }
                }
            }
        }
        void ClayPattern(float x,float z,float h){
            int n=far?28:112,rows=far?3:12;
            int[] tones={0x844a32,0xaf5934,0x8b4630,0xd77840,0xac6f47,0xa34725,0xc55925};
            Vector3 Vertex(int j,int i){
                float t=j/(float)rows,delta=24*(1-Mathf.Sin(t*Mathf.PI*.6f));
                return Oval(-Turn*i/n,x-delta,z-delta,h*t);
            }
            for(int j=0;j<rows;j++)for(int i=0;i<n;i++){
                int k=(j*107+i*59+j*i*8)%879;
                var p=Vertex(j,i);var q=Vertex(j,i+1);var r=Vertex(j+1,i+1);var s=Vertex(j+1,i);
                Quad(p,q,r,s,k%23==0?0xf3bf77:tones[k%7],k%23==0?5:0);
                if(!far && i%13==0) {
                    var d=V(p.x,0,p.z).normalized*.09f;
                    Quad(p+d,Vector3.Lerp(p,q,.21f)+d,Vector3.Lerp(s,r,.21f)+d,s+d,0x393c3e);
                }
            }
        }
    }
}
