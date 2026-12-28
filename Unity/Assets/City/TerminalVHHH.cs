using System;
using UnityEngine;

namespace ReCivil {
    // Chek Lap Kok T1 and the north satellite. Survey geometry adapted from
    // OpenStreetMap contributors (ODbL). See docs/hongkong.md for references.
    public sealed class TerminalVHHH : Form {
        public const double Lat=22.3138638,Lon=113.9297787;
        // The entire building shares one 36 m grid. Parallel vaults continue
        // into the diagonal arms rather than rotating with each pier.
        const float Axis=.33528216f,C=.9443175f,S=.32903564f,Spine=-6.4f;
        const int Silver=0xcacfcf, Shell=0xe4e5df, Edge=0xf1efe5, Shade=0x52616a,
            GlassBlue=0x477182, Sky=0x6996a1, Lagoon=0x375564, Window=0x304653,
            BeamGrey=0x99a8ac, Rib=0x7d8d90, Cement=0xa4a7a4, Night=0x2d3941;
        readonly bool near;
        TerminalVHHH(Batch b,Vector3 origin,float radians,bool detail):base(b,origin,radians+Axis){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var t=new TerminalVHHH(target,origin,radians,detail);
            t.Terminal();
            t.Satellite();
            t.SkyBridge();
            t.Rail();
            for(int i=0;i<Paths.Length;i++)t.Board(Paths[i],i>=Fixed);
        }

        // Resolve the footprint in the airport frame. Keep the open areas
        // inside the Y clear, and test boarding arms as individual segments.
        public static bool Covers(float east,float north){
            float x=C*east+S*north,z=C*north-S*east;
            if(x< -686 || x>849 || z< -450 || z>477)return false;
            float s=Math.Abs(z-Spine);
            if(s<21.5f && x>= -334 && x<=686)return true;
            if(s<=(z>Spine?345.9f:309.9f) && x>=Tail(s)-2 && x<=Fork(s)+2)return true;
            if(s<=346 && x>=Shoulder(s)-3 && x<=(s<(z>Spine?201.2f:165.2f)?686:528))return true;
            if(x>121 && x<211 && z>=275 && z<=399)return true;
            if(x>230 && x<257 && z>12 && z<263)return true;
            if(x>180 && x<255 && z>249 && z<282)return true;
            if(x>671 && x<700 && z> -244 && z<208)return true;
            if(x>693 && x<=751 && z>= -184 && z<=159)return true;
            if(x>=747 && x<=815 && Math.Abs(z+17)<111)return true;
            if(x>815 && x<=847 && (Math.Abs(z+89)<6 || Math.Abs(z+17)<6 || Math.Abs(z-55)<6))return true;
            if(x>535)return false;
            for(int i=0;i<Paths.Length;i++){
                var p=Paths[i];
                if(Math.Abs(p[0]-x)>130 || Math.Abs(p[1]-z)>141)continue;
                for(int j=2;j<p.Length;j+=2){
                    float dx=x-p[j-2],dz=z-p[j-1],u=p[j]-p[j-2],v=p[j+1]-p[j-1];
                    float f=Mathf.Clamp01((dx*u+dz*v)/(u*u+v*v));
                    dx-=u*f;dz-=v*f;
                    if(dx*dx+dz*dz<14)return true;
                }
            }
            return false;
        }
        static float Fork(float t)=>-234-(t-20.5f);
        static float Tail(float t)=>-333-Mathf.Max(0,t-52);
        static float Shoulder(float t){
            if(t<=20.5f)return 368;
            if(t<38.5f)return 368-(t-20.5f)*.69f;
            return Mathf.Min(475,355.58f+t-38.5f);
        }
        static Vector3 Y(Vector3 p,float y){p.y=y;return p;}
        static float Ease(float t){t=Mathf.Clamp01(t);return t*t*(3-2*t);}
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tone,int style,bool reverse){
            if(reverse)Quad(d,c,b,a,tone,style);
            else Quad(a,b,c,d,tone,style);
        }
        void Span(Vector3 a,Vector3 b,float width,float thick,int tone,int style,bool close=true){
            var along=b-a;along.y=0;
            var n=Vector3.Cross(along.normalized,Vector3.up)*(.5f*width);
            var h=Vector3.up*thick;
            Quad(a+n,b+n,b-n,a-n,tone,style);
            Quad(a-n-h,b-n-h,b+n-h,a+n-h,Shade,style);
            Quad(a+n-h,b+n-h,b+n,a+n,tone,style);
            Quad(b-n-h,a-n-h,a-n,b-n,tone,style);
            if(close){
                Quad(a-n-h,a+n-h,a+n,a-n,tone,style);
                Quad(b+n-h,b-n-h,b-n,b+n,tone,style);
            }
        }
        void Pillar(Vector3 p,float foot,float top,float r,int col,int style=43,int sides=6){
            Beam(Y(p,foot),Y(p,top),r,col,style,sides);
        }
        // Height above the apron. The departure hall swells up from the low
        // gate vaults and flattens to a shallow projecting lip over the curb.
        static float Eave(float x,float z){
            float t=Mathf.Abs(z-Spine);
            float west=15.85f+2.38f*Ease((x+615)/357);
            float transition=Ease((x-247)/318)*(1-Ease((t-110)/94));
            float crown=14.52f-5.86f*Ease((x-568)/117);
            return west+transition*crown-1.1f*Ease((t-215)/128);
        }
        static float Rise(float x,float z){
            return 4.65f-3.42f*Ease((x-552)/133)*(1-Ease((Mathf.Abs(z-Spine)-131)/66));
        }
        static Vector3 Roof(float x,float z,float t){
            float shape=(1-t*t)*(1+.065f*t*t);
            return V(x,Eave(x,z)+Rise(x,z)*shape,z);
        }
        static readonly float[] Fine={-1,-.78f,-.52f,-.27f,-.126f,-.028f,.028f,.126f,.27f,.52f,.78f,1};
        static readonly float[] Coarse={-1,-.5f,0,.5f,1};
        static readonly float[] CentreFine={-333,-329,-234,-138,-36,77,181,251,303,337,368,404,439,475,525,566,602,632,659,668,672};
        static readonly float[] CentreLow={-333,-234,247,368,475,525,568,627,672};
        static readonly float[] HallFine={475,525,566,602,632,659,668,672};
        static readonly float[] HallLow={475,525,568,627,672};
        static readonly float[] WingFine={475,479,522,526};
        static readonly float[] WingLow={475,526};
        void Terminal(){
            Vault(0,Spine-20.5f,Spine+20.5f,0);
            for(int s=-1;s<=1;s+=2){
                int last=s>0?9:8;
                int main=s>0?5:4;
                for(int i=1;i<=9;i++){
                    float a=Spine+s*(20.5f+(i-1)*36),b=a+s*36;
                    float z0=Math.Min(a,b),z1=Math.Max(a,b);
                    if(i<=last)Vault(1,z0,z1,i);
                    Vault(i<=main?2:3,z0,z1,i);
                    if(i==last)End(Tail(Math.Abs(b-Spine)),Fork(Math.Abs(b-Spine)),b,s);
                    if(i==main)End(526,672,b,s);
                    if(i==9)End(475,526,b,s);
                }
                End(-234,368,Spine+s*20.5f,s);
            }
        }
        // Build matched cross-sections. Crown glazing is part of the skin,
        // with two narrow panes on either side of a raised ridge mullion.
        void Vault(int type,float z0,float z1,int band){
            float[] arc=near?Fine:Coarse;
            float[] core=type==0?(near?CentreFine:CentreLow):type==2?(near?HallFine:HallLow):(near?WingFine:WingLow);
            int n=type==1?(near?4:2):core.Length;
            int add=type==2?(band<=3?(near?2:1):(near?1:0)):0;
            int count=n+add;
            var a=new Vector3[count];var b=new Vector3[count];
            for(int i=0;i<arc.Length;i++){
                float t=arc[i],z=Mathf.Lerp(z0,z1,.5f+.5f*t),s=Mathf.Abs(z-Spine);
                float x0=type==1?Tail(s):type==2?Shoulder(s):core[0];
                float x1=type==1?Fork(s):core[core.Length-1];
                for(int j=0;j<count;j++){
                    float x;
                    if(type==1)x=j==0?x0:j==count-1?x1:j==1?x0+4:x1-4;
                    else if(j<add)x=x0+(j==0?0:Mathf.Min(3.5f,(475-x0)*.4f));
                    else x=core[j-add];
                    // At a shoulder's last arch, the first through station
                    // is the wing edge. Continue it back to the diagonal.
                    if(type==2 && band>=4){
                        if(j==0)x=x0;
                        if(j==1 && near)x=x0+4;
                    }
                    b[j]=Roof(x,z,t);
                    if(near && j>0 && j<count-1 && Math.Abs(t)<.13f)b[j].y+=Math.Abs(t)<.04f?.37f:.07f;
                }
                if(i==0 || i==arc.Length-1){
                    // Fold the sheet down into the valley. These returns
                    // close the small steps where a girder line terminates
                    // against a coarser station on a neighbouring shell.
                    var lip=V(0,-.85f,i==0?.09f:-.09f);
                    for(int j=1;j<count;j++)Face(b[j-1]+lip,b[j]+lip,b[j],b[j-1],Rib,41,i==0);
                }
                if(i!=0){
                    bool pane=near && (i==5 || i==7);
                    for(int j=1;j<count;j++){
                        bool glazed=pane && j>1 && j<count-1;
                        int tone=glazed?GlassBlue:(near && i==6?Silver:Shell);
                        Quad(b[j-1],b[j],a[j],a[j-1],tone,glazed?18:40);
                        if(glazed){
                            // Widely spaced transverse caps avoid a field of
                            // sub-pixel bars in the overhead view.
                            int bars=Mathf.Max(1,Mathf.RoundToInt((b[j]-b[j-1]).magnitude/12));
                            for(int k=0;k<bars;k++){
                                var p=Vector3.Lerp(b[j-1],b[j],(k+.5f)/bars)+Vector3.up*.07f;
                                var q=Vector3.Lerp(a[j-1],a[j],(k+.5f)/bars)+Vector3.up*.07f;
                                var w=Vector3.right*.16f;
                                Quad(p-w,p+w,q+w,q-w,Edge,41);
                            }
                        }
                    }
                    Wall(a[0],b[0],i==1);
                    Wall(b[count-1],a[count-1],i==1);
                }
                var hold=a;a=b;b=hold;
            }
        }
        void End(float x0,float x1,float z,int s){
            int count=near?Mathf.Max(3,Mathf.RoundToInt((x1-x0)/9)):Mathf.Max(1,Mathf.RoundToInt((x1-x0)/55));
            for(int i=0;i<count;i++){
                var a=Roof(Mathf.Lerp(x0,x1,(float)i/count),z,1);
                var b=Roof(Mathf.Lerp(x0,x1,(float)(i+1)/count),z,1);
                if(s>0)Wall(a,b,i%3==1);else Wall(b,a,i%3==1);
            }
        }
        void Wall(Vector3 a,Vector3 b,bool pier){
            var tangent=b-a;tangent.y=0;tangent.Normalize();
            var outwards=Vector3.Cross(tangent,Vector3.up);
            var up=Vector3.up;
            var c=a-up*.77f;var d=b-up*.77f;
            if(!near){
                Quad(c,d,b,a,Edge,42);
                Quad(Y(a,-1),Y(b,-1),d,c,GlassBlue,16);
                return;
            }
            // Extruded, rolled white roof edge. The shaded soffit returns
            // behind the nose to the glass and the open apron colonnade.
            var toe=outwards*2.16f;
            var p=a+toe-up*.13f;var q=b+toe-up*.13f;
            var u=p+outwards*.24f-up*.32f;var v=q+outwards*.24f-up*.32f;
            var r=p-up*.65f;var w=q-up*.65f;
            Quad(p,q,b,a,Silver,42);
            Quad(u,v,q,p,Edge,42);
            Quad(r,w,v,u,Silver,42);
            Quad(c,d,w,r,BeamGrey,41);
            Quad(c-up*.34f,d-up*.34f,d,c,Night,41);
            var g=Y(a,5.74f);var h=Y(b,5.74f);
            Quad(g,h,d-up*.33f,c-up*.33f,GlassBlue,16);
            var shade=outwards*.28f;
            Quad(g+shade-up*.58f,h+shade-up*.58f,h+shade,g+shade,Silver,41);
            var back=outwards*3.12f;
            Quad(g-back-up*.58f,h-back-up*.58f,h+shade-up*.58f,g+shade-up*.58f,Shade,43);
            Quad(Y(g-back,-1.24f),Y(h-back,-1.24f),h-back-up*.58f,g-back-up*.58f,Window,43);
            if((a-b).sqrMagnitude>2.1f){
                var j=tangent*.16f;
                var toeGlass=outwards*.105f;
                Quad(g+toeGlass,g+j+toeGlass,c+j+toeGlass,c+toeGlass,Silver,41);
                for(int k=0;k<(c.y>23?3:2);k++){
                    float y=8.85f+k*4.6f;
                    if(Math.Min(c.y,d.y)<y+.45f)break;
                    var aa=Y(g+outwards*.129f,y);var bb=Y(h+outwards*.129f,y);
                    Quad(aa,bb,bb+up*.155f,aa+up*.155f,k==1?Rib:BeamGrey,41);
                }
            }
            if(pier){
                var basepoint=(g+h)*.5f-outwards*.77f;
                Pillar(basepoint,-1.32f,5.68f,.8f,Cement,43,5);
                var head=(c+d)*.5f;
                Beam(basepoint+outwards*1.1f,head+outwards*.34f,.175f,Silver,41,4);
                Beam(head-up*.68f,head+toe*.82f,.14f,BeamGrey,41,4);
            }
        }


        // The smaller T1S has two cylindrical spans perpendicular to the
        // main terminal's barrel roof, with a dark, elevated centre strip.
        void Satellite(){
            int steps=near?10:4;
            float lo=277.3f,hi=397.1f;
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<steps;i++){
                    float t0=(float)i/steps,t1=(float)(i+1)/steps;
                    float x0=166+s*(3.7f+39.2f*t0),x1=166+s*(3.7f+39.2f*t1);
                    float y0=20.92f-5.74f*t0*t0,y1=20.92f-5.74f*t1*t1;
                    var a=V(x0,y0,hi);var b=V(x1,y1,hi);
                    var c=V(x1,y1,lo);var d=V(x0,y0,lo);
                    Face(a,b,c,d,Silver,40,s<0);
                    if(s>0){Wall(a,b,i%3==0);Wall(c,d,i%3==0);}
                    else{Wall(b,a,i%3==0);Wall(d,c,i%3==0);}
                }
                int cells=near?13:2;
                for(int i=0;i<cells;i++){
                    var a=V(166+s*42.9f,15.18f,Mathf.Lerp(lo,hi,(float)i/cells));
                    var b=V(a.x,a.y,Mathf.Lerp(lo,hi,(i+1f)/cells));
                    if(s>0)Wall(b,a,i%2==0);else Wall(a,b,i%2==0);
                }
            }
            for(int side=-1;side<=1;side+=2){
                float z=side>0?hi:lo;
                var a=V(162.3f,-1.18f,z);var b=V(169.7f,-1.18f,z);
                Face(a,b,Y(b,20.8f),Y(a,20.8f),Lagoon,18,side<0);
            }
            Span(V(166,22.2f,lo),V(166,22.2f,hi),7.7f,2.4f,Night,40);
        }
        // The central opening leaves a clear transfer path under the full
        // width of the bridge. The deck and the wave of the fascia differ.
        static float BridgeTop(float f){
            float a=(f-.51f)*6;
            return 36.9f+5.6f*Mathf.Exp(-a*a)+.56f*Mathf.Pow(2*f-1,4);
        }
        void SkyBridge(){
            const float x=243.4f,z0=54,z1=254;
            Span(V(x,30.14f,z0),V(x,30.14f,z1),20,1.84f,BeamGrey,41);
            int cells=near?36:12;
            for(int i=0;i<cells;i++){
                float f=(float)i/cells,g=(float)(i+1)/cells;
                float a=Mathf.Lerp(z0,z1,f),b=Mathf.Lerp(z0,z1,g);
                float h0=BridgeTop(f),h1=BridgeTop(g);
                var p=V(x-10.8f,h0,a);var q=V(x+10.8f,h0,a);
                var r=V(x+10.8f,h1,b);var w=V(x-10.8f,h1,b);
                Quad(w,r,q,p,Silver,40);
                for(int s=-1;s<=1;s+=2){
                    var u=V(x+s*9.86f,h0-.56f,a);var v=V(x+s*9.86f,h1-.56f,b);
                    var da=V(x+s*10.8f,h0,a);var db=V(x+s*10.8f,h1,b);
                    Face(Y(u,30.07f),Y(v,30.07f),v,u,i%4==1?0x457e90:0x386e84,18,s>0);
                    Face(u,v,db,da,Shell,42,s>0);
                    if(!near)continue;
                    var cap=Vector3.right*s*.16f;
                    Beam(Y(u+cap,30),u+cap,.096f,Silver,41,4);
                    for(int j=1;j<=2;j++){
                        var m=Vector3.Lerp(Y(u,30.07f),u,j/3f)+cap;
                        var n=Vector3.Lerp(Y(v,30.07f),v,j/3f)+cap;
                        Face(m,n,n+Vector3.up*.092f,m+Vector3.up*.092f,BeamGrey,41,s>0);
                    }
                }
            }
            for(int side=-1;side<=1;side+=2){
                float z=154+side*75;
                Box(18.3f,38,-1.2f,28.27f,Shade,40,x,z);
                for(int s=-1;s<=1;s+=2){
                    var foot=V(x+s*9.44f,-1.12f,z-side*12.4f);
                    var node=Y(foot,17.4f);
                    var a=V(x+s*9.38f,5.5f,z+side*16);
                    var b=V(x+s*9.38f,5.5f,z-side*9);
                    Face(a,b,Y(b,24.8f),Y(a,24.8f),Lagoon,16,side*s<0);
                    if(!near)continue;
                    Loft(Rect(2.75f,5.16f,-1.26f,foot.x,foot.z),
                        Rect(2.08f,3.84f,17.6f,foot.x,foot.z),Silver,42);
                    Beam(node,foot+V(0,29.76f,-side*15.8f),1.11f,Edge,42,5);
                    Beam(node,foot+V(0,29.76f,side*9.8f),1.05f,Edge,42,5);
                    for(int i=0;i<=7;i++){
                        var p=Vector3.Lerp(a,b,i/7f);
                        Pillar(p,5,24.9f,.136f,BeamGrey,41,4);
                    }
                }
            }
            // T1 escalator gallery and the offset T1S landing.
            Span(V(x,14.1f,10),V(x,14.1f,28),17.1f,8.56f,Lagoon,18);
            Span(V(x,14.1f,28),V(x,27.65f,61),17.1f,8.56f,GlassBlue,18);
            Span(V(x,14.56f,27.8f),V(x,28.11f,61),17.8f,.58f,Edge,42);
            Span(V(x,26.4f,246),V(x,22.24f,257),18.6f,9.1f,Lagoon,18);
            var turn=V(213.2f,14.18f,257.3f);
            Span(V(x+1,22.24f,257),turn,10.06f,8.18f,GlassBlue,18);
            Span(turn,V(189,14.18f,279.9f),10.06f,8.18f,Lagoon,18);
            Pillar(turn,-.92f,6.3f,1.37f,Cement);
            if(!near)return;
            for(int s=-1;s<=1;s+=2){
                var a=V(x+s*8.63f,14.1f,28);var b=V(a.x,27.65f,61);
                for(int k=0;k<9;k++){
                    var p=Vector3.Lerp(a,b,k/9f);
                    Pillar(p,p.y-8.55f,p.y,.139f,Shell,42,4);
                }
                Beam(a-Vector3.up*8.47f,b-Vector3.up*8.47f,.22f,Silver,41,4);
            }
        }
        // Rail hall and the two-level roadside edge. Slender platform
        // canopies and enclosed transfer links leave the lower curb open.
        void Rail(){
            const float z0=-182.1f,z1=157.1f;
            // Keep Cheong Tat Road open below the departure deck. The two
            // layer-three roads run on opposite sides of this column line.
            const float stem=684.74f;
            float begin=-242;
            foreach(float end in new[]{-95.04f,-23.04f,48.96f,205f}){
                Span(V(685.54f,23.41f,begin),V(685.54f,23.41f,end),26.95f,.86f,Silver,42);
                if(near){
                    for(int s=-1;s<=1;s+=2){
                        float x=685.54f+s*11.17f;
                        Span(V(x,23.58f,begin),V(x,23.58f,end),1.77f,.21f,Lagoon,18);
                    }
                }
                begin=end+12.08f;
            }
            Span(V(725,8.83f,z0),V(725,8.83f,z1),53.1f,1.25f,Silver,43);
            Span(V(725,16.83f,z0),V(725,16.83f,z1),52.1f,1.16f,Silver,43);
            Box(40,331,-1.21f,7.98f,Shade,43,725,-12.5f);
            int steps=near?12:4;
            for(int i=0;i<steps;i++){
                float f=-1+2f*i/steps,g=-1+(2f*i+2)/steps;
                float a=725+f*27.4f,b=725+g*27.4f;
                float h=26.25f-3.68f*f*f,k=26.25f-3.68f*g*g;
                Quad(V(a,h,z1),V(b,k,z1),V(b,k,z0),V(a,h,z0),near && (i==5||i==6)?GlassBlue:Silver,40);
                for(int s=-1;s<=1;s+=2){
                    float z=s>0?z1:z0;
                    Face(V(a,8.65f,z),V(b,8.65f,z),V(b,k,z),V(a,h,z),Lagoon,18,s<0);
                }
            }
            for(int s=-1;s<=1;s+=2){
                float x=725+s*25.8f;
                Face(V(x,8.6f,z1),V(x,8.6f,z0),V(x,23.06f,z0),V(x,23.06f,z1),Sky,18,s<0);
            }
            if(near){
                // An articulated cover over the enclosed connection to T2.
                for(int i=0;i<10;i++){
                    float z=-124.4f+i*21.41f;
                    var p=V(750.7f,16.65f,z);var q=V(814.3f,16.65f,z);
                    var mid=V(0,1.22f,9.47f);var mid2=V(0,1.23f,11.94f);
                    var next=Vector3.forward*21.41f;
                    Quad(p+mid,q+mid,q,p,Silver,40);
                    Quad(p+mid2,q+mid2,q+mid,p+mid,Lagoon,18);
                    Quad(p+next,q+next,q+mid2,p+mid2,Silver,40);
                    Quad(Y(q+next,14.56f),Y(q,14.56f),q,q+next,BeamGrey,41);
                }
            }else{
                Span(V(781,17.33f,-124.4f),V(781,17.33f,89.7f),66.6f,2.61f,Silver,42);
                for(int i=0;i<12;i++)Pillar(V(stem,0,-237+i*39.7f),-1.2f,22.66f,.72f,Cement,43,4);
                for(int i=0;i<7;i++)Pillar(V(809.5f,0,-117+i*33.1f),-1.2f,7.42f,1.38f,Cement,43,4);
            }
            Span(V(781,14.8f,-123.3f),V(781,14.8f,88.6f),63.4f,7.4f,Lagoon,18);
            foreach(float z in new[]{-89f,-17f,55f}){
                Span(V(671.8f,25.05f,z),V(716,25.05f,z),12.1f,3.18f,GlassBlue,18);
                Span(V(671.8f,22.17f,z),V(716,22.17f,z),12.38f,.55f,BeamGrey,41);
                Span(V(807,16.09f,z),V(846,16.09f,z),9.9f,6.72f,GlassBlue,18);
                if(!near)continue;
                Span(V(671.8f,25.39f,z),V(716,25.39f,z),12.78f,.45f,Shell,42);
                for(int s=-1;s<=1;s+=2)
                    for(int k=0;k<8;k++)Pillar(V(673.44f+k*3.49f,0,z+s*6.08f),22.14f,25.02f,.089f,Silver,42,4);
                Span(V(807,16.45f,z),V(846,16.45f,z),10.57f,.54f,Silver,42);
            }
            if(!near)return;
            for(int i=0;i<23;i++){
                float z=-237.4f+i*19.9f;
                var p=V(stem,21.87f,z);
                bool crossing=Math.Abs(z+89)<6.5f || Math.Abs(z+17)<6.5f || Math.Abs(z-55)<6.5f;
                Pillar(p,-1.25f,crossing?21.76f:22.67f,.72f,Cement);
                if(crossing)continue;
                for(int s=-1;s<=1;s+=2){
                    var elbow=p+V(s*1.53f,.36f,0);
                    Beam(p,elbow,.33f,Silver,41);
                    Beam(elbow,p+V(s*9.16f,.83f,0),.31f,Silver,41);
                }
            }
            for(int i=0;i<31;i++){
                float z=z0+(z1-z0)*(i+.5f)/31;
                for(int s=-1;s<=1;s+=2){
                    float x=725+s*26.03f;
                    Pillar(V(x,0,z),8.6f,22.78f,.213f,Shell,42,4);
                    if(i%2==0)Pillar(V(x-s*2.05f,0,z),-1.21f,8.21f,.91f,Cement);
                }
            }
            for(int i=0;i<9;i++){
                float z=-116.2f+24*i;
                Pillar(V(778,0,z),-1.16f,7.46f,.95f,Cement);
                Pillar(V(810,0,z),-1.16f,7.46f,.95f,Cement);
                Span(V(750,16.6f,z),V(813,16.6f,z),.72f,1.91f,BeamGrey,41);
            }
        }
        void Board(float[] points,bool movable){
            int last=points.Length-2;
            float width=movable?3.38f:4.76f;
            for(int i=2;i<=last;i+=2){
                var a=V(points[i-2],10.64f,points[i-1]);
                var b=V(points[i],movable?9.16f:10.64f,points[i+1]);
                var axis=b-a;axis.y=0;axis.Normalize();
                var n=Vector3.Cross(axis,Vector3.up);
                Span(a,b,width,3.47f,movable?Silver:BeamGrey,40,near || i==last);
                if(near){
                    for(int s=-1;s<=1;s+=2){
                        var off=n*(s*(width*.5f+.04f));
                        var p=a+off-Vector3.up*.51f;var q=b+off-Vector3.up*.51f;
                        Face(p-Vector3.up*1.9f,q-Vector3.up*1.9f,q,p,movable?Lagoon:GlassBlue,18,s<0);
                        Face(p-Vector3.up*2.44f,q-Vector3.up*2.44f,q-Vector3.up*2.18f,p-Vector3.up*2.18f,Shell,42,s<0);
                        if(movable){
                            for(int k=1;k<=2;k++){
                                var v=Vector3.Lerp(p,q,k/3f);
                                var w=axis*.099f;
                                Face(v-w-Vector3.up*2.08f,v+w-Vector3.up*2.08f,v+w,v-w,Silver,41,s<0);
                            }
                        }
                    }
                }
                if(!movable){
                    if(near && (b-a).sqrMagnitude>40*40)Pillar((a+b)*.5f,-.89f,7.33f,.6f,Cement);
                    if(near || i==last)Pillar(b,-.89f,7.33f,.62f,Cement,43,near?5:3);
                    if(near && i==last)Drum(6,2.68f,2.68f,7.06f,10.87f,BeamGrey,41,b.x,b.z);
                    continue;
                }
                if(!near)continue;
                float angle=Mathf.Atan2(axis.z,axis.x);
                var nose=b+axis*1.46f;
                Box(2.93f,3.91f,5.48f,9.49f,BeamGrey,40,b.x,b.z,angle);
                Box(1.08f,3.66f,5.71f,9.27f,Night,40,nose.x,nose.z,angle);
                var post=b-axis*1.33f;
                Pillar(post,.64f,5.84f,.57f,Rib,41,5);
                var axle=Y(post,.64f);
                Beam(axle-n*1.36f,axle+n*1.36f,.65f,Night,42,5);
            }
        }


        // Fixed corridors and movable arms are in separate runs. The ID
        // suffixes refer to OSM ways 772098396 through 772098560.
        // Way 772098470 is tagged by bridge function at gate 35.
        const int Fixed=58;
        static readonly float[][] Paths={
            new float[]{491.1f,-344.6f,489.8f,-406.3f,454.5f,-414.8f,441.1f,-414.7f}, // 396
            new float[]{482.4f,-342.1f,440.6f,-341.7f}, // 399
            new float[]{482.7f,-269.6f,442.6f,-269.4f}, // 402
            new float[]{483.0f,-197.1f,443.0f,-197.1f}, // 405
            new float[]{348.1f,-21.1f,345.9f,-79.9f,371.7f,-106.2f,362.1f,-116.8f}, // 408
            new float[]{249.6f,-19.5f,247.0f,-74.2f}, // 411
            new float[]{484.1f,142.7f,444.9f,143.7f,428.4f,132.9f,417.3f,143.9f}, // 414
            new float[]{484.2f,238.8f,440.5f,239.6f}, // 417
            new float[]{484.2f,311.6f,442.9f,312.1f}, // 420
            new float[]{498.4f,332.1f,498.1f,370.0f,483.5f,385.1f,443.4f,385.6f}, // 423
            new float[]{516.1f,331.8f,515.6f,370.8f,459.5f,457.1f,443.6f,457.6f}, // 426
            new float[]{346.5f,8.1f,345.9f,44.2f,359.1f,59.4f,351.4f,69.2f}, // 429
            new float[]{302.1f,6.7f,301.5f,44.6f}, // 431
            new float[]{229.2f,6.7f,229.7f,44.7f}, // 434
            new float[]{158.7f,6.8f,158.3f,45.9f}, // 437
            new float[]{177.4f,-19.4f,175.2f,-74.5f}, // 440
            new float[]{105.4f,-19.3f,103.5f,-73.6f}, // 443
            new float[]{86.7f,6.9f,86.5f,46.0f}, // 446
            new float[]{5.7f,6.9f,4.1f,47.1f}, // 449
            new float[]{6.1f,-19.1f,4.3f,-74.3f}, // 452
            new float[]{-65.6f,-19.0f,-67.5f,-74.3f}, // 455
            new float[]{-66.5f,7.0f,-67.2f,45.9f}, // 458
            new float[]{-138.2f,7.1f,-138.7f,45.2f}, // 461
            new float[]{-209.4f,8.1f,-211.2f,45.9f,-238.6f,74.4f,-252.1f,60.4f}, // 464
            new float[]{-138.5f,-18.9f,-140.7f,-74.9f}, // 467
            new float[]{-208.7f,-18.8f,-211.9f,-74.5f}, // 470
            new float[]{-351.9f,-87.2f,-379.5f,-60.7f}, // 473
            new float[]{-405.7f,-141.9f,-432.8f,-115.5f}, // 476
            new float[]{-347.8f,-130.2f,-313.9f,-166.8f}, // 479
            new float[]{-400.5f,-182.0f,-364.7f,-219.0f}, // 482
            new float[]{-459.6f,-196.8f,-491.7f,-166.0f}, // 485
            new float[]{-455.1f,-236.8f,-421.4f,-270.5f}, // 488
            new float[]{-512.5f,-250.7f,-545.2f,-219.9f}, // 491
            new float[]{-509.1f,-290.9f,-472.7f,-328.2f}, // 494
            new float[]{-533.7f,-308.8f,-536.2f,-369.0f,-521.7f,-383.4f}, // 497
            new float[]{-566.3f,-305.5f,-597.6f,-275.3f}, // 500
            new float[]{-551.8f,-309.1f,-553.7f,-341.1f,-635.3f,-341.0f,-649.2f,-326.5f}, // 503
            new float[]{-377.7f,103.3f,-413.1f,68.5f}, // 506
            new float[]{-328.4f,99.1f,-297.3f,132.3f}, // 509
            new float[]{-389.1f,160.3f,-358.1f,192.3f}, // 512
            new float[]{-429.5f,155.7f,-462.5f,122.8f}, // 515
            new float[]{-483.1f,209.8f,-515.9f,177.0f}, // 518
            new float[]{-530.3f,257.5f,-563.7f,223.9f}, // 521
            new float[]{-580.1f,307.8f,-614.4f,274.4f}, // 524
            new float[]{-452.9f,224.7f,-421.4f,258.1f}, // 527
            new float[]{-513.2f,285.5f,-482.6f,319.2f}, // 531
            new float[]{-566.8f,332.2f,-566.7f,367.8f,-562.4f,373.8f,-572.7f,389.1f}, // 534
            new float[]{-595.5f,336.0f,-628.4f,357.0f,-633.2f,355.9f,-650.6f,367.2f,-660.6f,382.3f}, // 537
            new float[]{-593.0f,309.1f,-633.3f,321.7f,-635.6f,325.3f,-645.3f,328.4f,-658.2f,322.2f}, // 540
            new float[]{128.7f,385.5f,112.8f,385.8f}, // 543
            new float[]{129.1f,344.9f,111.7f,345.1f}, // 545
            new float[]{129.5f,301.6f,111.2f,302.1f}, // 547
            new float[]{132.6f,277.4f,132.2f,270.6f,108.7f,270.9f,80.2f,266.2f}, // 549
            new float[]{138.0f,277.4f,137.1f,266.0f,122.7f,265.7f,122.6f,258.5f}, // 551
            new float[]{166.5f,277.5f,166.2f,253.1f}, // 553
            new float[]{204.2f,280.2f,223.8f,279.6f}, // 555
            new float[]{204.1f,315.2f,224.0f,315.4f}, // 557
            new float[]{204.1f,356.3f,223.9f,356.9f}, // 559
            // Movable passenger boarding bridges
            new float[]{446.0f,-414.7f,439.0f,-442.1f}, // 397
            new float[]{452.4f,-414.8f,451.3f,-443.5f}, // 398
            new float[]{445.4f,-341.7f,441.4f,-370.3f}, // 400
            new float[]{453.3f,-341.8f,452.9f,-370.5f}, // 401
            new float[]{454.1f,-269.4f,452.4f,-296.5f}, // 403
            new float[]{446.3f,-269.4f,439.6f,-295.0f}, // 404
            new float[]{454.6f,-197.1f,454.7f,-218.7f}, // 406
            new float[]{446.3f,-197.1f,445.5f,-218.4f}, // 407
            new float[]{368.6f,-109.6f,386.9f,-129.4f}, // 409
            new float[]{364.3f,-114.3f,376.9f,-136.4f}, // 410
            new float[]{247.5f,-63.7f,276.1f,-65.2f}, // 412
            new float[]{247.2f,-70.1f,273.4f,-76.5f}, // 413
            new float[]{425.1f,136.2f,404.6f,115.6f}, // 415
            new float[]{420.0f,141.2f,397.4f,123.4f}, // 416
            new float[]{456.0f,239.3f,455.5f,211.1f}, // 418
            new float[]{447.3f,239.5f,446.2f,212.2f}, // 419
            new float[]{455.8f,312.0f,455.3f,285.5f}, // 421
            new float[]{448.9f,312.1f,443.1f,286.4f}, // 422
            new float[]{455.5f,385.5f,454.8f,362.2f}, // 424
            new float[]{448.7f,385.6f,447.9f,362.9f}, // 425
            new float[]{455.7f,457.2f,456.3f,430.6f}, // 427
            new float[]{448.7f,457.4f,444.9f,432.3f}, // 428
            new float[]{356.1f,63.1f,338.7f,55.6f}, // 430
            new float[]{301.5f,42.4f,287.0f,53.2f}, // 432
            new float[]{229.6f,42.9f,206.6f,41.9f}, // 435
            new float[]{229.5f,35.3f,206.6f,33.8f}, // 436
            new float[]{158.3f,43.3f,134.8f,41.9f}, // 438
            new float[]{158.4f,36.1f,133.2f,33.8f}, // 439
            new float[]{175.7f,-63.3f,200.9f,-62.8f}, // 441
            new float[]{175.4f,-70.3f,199.5f,-75.4f}, // 442
            new float[]{103.8f,-63.8f,124.3f,-63.1f}, // 444
            new float[]{103.6f,-71.1f,123.4f,-70.5f}, // 445
            new float[]{86.5f,43.2f,63.2f,42.2f}, // 447
            new float[]{86.6f,35.6f,63.2f,33.5f}, // 448
            new float[]{4.5f,36.4f,-21.8f,34.8f}, // 450
            new float[]{4.2f,43.6f,-21.0f,43.9f}, // 451
            new float[]{4.6f,-64.0f,29.4f,-63.3f}, // 453
            new float[]{4.4f,-70.3f,28.9f,-75.6f}, // 454
            new float[]{-67.1f,-62.1f,-41.7f,-62.9f}, // 456
            new float[]{-67.3f,-68.8f,-43.3f,-74.1f}, // 457
            new float[]{-67.0f,35.4f,-91.0f,33.3f}, // 459
            new float[]{-67.1f,42.9f,-89.7f,41.8f}, // 460
            new float[]{-138.6f,36.3f,-162.9f,34.2f}, // 462
            new float[]{-138.7f,43.1f,-162.4f,42.0f}, // 463
            new float[]{-244.8f,68.0f,-257.2f,91.7f}, // 465
            new float[]{-249.3f,63.3f,-267.9f,83.9f}, // 466
            new float[]{-140.3f,-64.1f,-116.8f,-62.1f}, // 468
            new float[]{-140.5f,-70.7f,-118.1f,-76.7f}, // 469
            new float[]{-211.2f,-63.1f,-191.1f,-62.0f}, // 471
            new float[]{-211.7f,-70.9f,-191.2f,-69.7f}, // 472
            new float[]{-375.4f,-64.6f,-390.4f,-80.5f}, // 474
            new float[]{-370.3f,-69.4f,-384.3f,-85.5f}, // 475
            new float[]{-429.4f,-118.8f,-447.6f,-134.3f}, // 477
            new float[]{-424.9f,-123.2f,-439.6f,-140.3f}, // 478
            new float[]{-320.7f,-159.4f,-301.3f,-137.9f}, // 480
            new float[]{-316.3f,-164.1f,-293.9f,-147.0f}, // 481
            new float[]{-373.0f,-210.4f,-359.7f,-193.7f}, // 483
            new float[]{-368.4f,-215.2f,-354.8f,-199.2f}, // 484
            new float[]{-486.6f,-170.9f,-508.2f,-183.5f}, // 486
            new float[]{-480.0f,-177.3f,-499.3f,-193.9f}, // 487
            new float[]{-429.6f,-262.3f,-413.1f,-245.3f}, // 489
            new float[]{-425.1f,-266.8f,-406.6f,-252.2f}, // 490
            new float[]{-542.2f,-222.7f,-557.5f,-239.1f}, // 492
            new float[]{-534.4f,-230.1f,-549.0f,-246.3f}, // 493
            new float[]{-483.6f,-317.1f,-467.7f,-300.9f}, // 495
            new float[]{-476.8f,-324.0f,-461.2f,-308.0f}, // 496
            new float[]{-532.5f,-372.7f,-515.7f,-354.5f}, // 498
            new float[]{-526.8f,-378.3f,-509.8f,-360.6f}, // 499
            new float[]{-585.6f,-286.9f,-605.1f,-305.5f}, // 501
            new float[]{-592.1f,-280.7f,-611.7f,-296.9f}, // 502
            new float[]{-638.2f,-338.0f,-653.0f,-353.4f}, // 504
            new float[]{-643.8f,-332.2f,-658.7f,-348.3f}, // 505
            new float[]{-403.5f,77.9f,-387.3f,59.6f}, // 507
            new float[]{-409.3f,72.3f,-397.5f,52.1f}, // 508
            new float[]{-305.7f,123.3f,-327.3f,141.3f}, // 510
            new float[]{-301.8f,127.5f,-319.6f,148.1f}, // 511
            new float[]{-362.4f,187.9f,-383.1f,206.7f}, // 513
            new float[]{-366.7f,183.4f,-387.2f,202.8f}, // 514
            new float[]{-455.1f,130.2f,-439.3f,112.3f}, // 516
            new float[]{-459.9f,125.3f,-446.9f,103.7f}, // 517
            new float[]{-509.0f,184.0f,-490.6f,164.9f}, // 519
            new float[]{-513.5f,179.4f,-498.6f,156.8f}, // 520
            new float[]{-555.9f,231.7f,-540.0f,215.0f}, // 522
            new float[]{-560.9f,226.7f,-548.7f,206.3f}, // 523
            new float[]{-606.9f,281.6f,-591.7f,267.0f}, // 525
            new float[]{-611.5f,277.2f,-598.6f,257.6f}, // 526
            new float[]{-431.2f,247.7f,-453.6f,260.8f}, // 528
            new float[]{-425.9f,253.3f,-443.9f,270.4f}, // 529
            new float[]{-423.1f,256.3f,-437.7f,275.6f}, // 530
            new float[]{-490.9f,310.0f,-514.6f,326.5f}, // 532
            new float[]{-486.2f,315.1f,-506.4f,332.7f}, // 533
            new float[]{-565.7f,378.8f,-584.3f,363.5f}, // 535
            new float[]{-569.3f,384.1f,-588.8f,374.0f}, // 536
            new float[]{-654.2f,372.7f,-672.7f,356.8f}, // 538
            new float[]{-657.7f,377.9f,-678.7f,367.3f}, // 539
            new float[]{-648.0f,327.1f,-635.9f,309.0f}, // 541
            new float[]{-654.5f,323.9f,-644.6f,302.8f}, // 542
            new float[]{126.0f,385.6f,116.9f,375.0f}, // 544
            new float[]{126.6f,345.0f,118.4f,334.9f}, // 546
            new float[]{126.7f,301.7f,119.1f,290.9f}, // 548
            new float[]{87.0f,267.3f,100.0f,260.2f}, // 550
            new float[]{122.7f,262.3f,138.4f,258.7f}, // 552
            new float[]{166.5f,265.9f,172.2f,252.4f}, // 554
            new float[]{209.8f,279.9f,220.4f,283.0f}, // 556
            new float[]{207.1f,315.3f,220.1f,319.0f}, // 558
            new float[]{206.9f,356.5f,217.4f,365.6f}, // 560
        };
    }
}
