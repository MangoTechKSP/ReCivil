using System;
using UnityEngine;

namespace ReCivil {
    // Measurements are relative to the lower approach. The central summit of
    // Marpo Ri is already present in some terrain packs.
    public sealed partial class District {
        internal static float RedHillDatum(Grid g,Vector2 centre){
            // Sample the low court in front of the hill. Reject an isolated
            // depression, road embankment or roof in a high-resolution DEM.
            float low=float.PositiveInfinity,second=low;
            for(int i=-3;i<=3;i++){
                float h=g.H(centre+new Vector2(i*36,-170+Mathf.Abs(i)*5));
                if(h<low){second=low;low=h;}
                else if(h<second)second=h;
            }
            return Mathf.Min(g.H(centre),second);
        }
    }

    public sealed partial class Landmark {
        const int Limewash=0xe8dfcc,Maroon=0x792f26,RedClay=0x963f32,BlackLintel=0x302526;
        const int GiltTile=0xc99537,GiltEdge=0xf1c35c,Ocher=0xda9d4b,Penma=0x572520;
        // Wall planes taper inwards. Each window follows the batter of its
        // supporting wall, including the upper courses on the north side.
        void TibetanBlock(float x,float z,float width,float depth,float baseY,float roof,
                          int color,int levels,int bays,float degrees=0,int sides=1){
            float a=degrees*Mathf.Deg2Rad;
            float inset=Mathf.Min(Mathf.Min(width,depth)*.085f,(roof-baseY)*.048f);
            float crown=roof-Mathf.Min(1.6f,(roof-baseY)*.08f);
            var lo=Rect(width+2*inset,depth+2*inset,baseY,x,z,a);
            var hi=Rect(width,depth,crown,x,z,a);
            for(int face=0;face<4;face++){
                if(!far && levels>0 && (sides&(1<<face))!=0)continue;
                int i=(face+2)%4,j=(i+1)%4;
                Quad(lo[i],lo[j],hi[j],hi[i],color,35);
            }
            Box(width+.24f,depth+.24f,crown,roof,Penma,0,x,z,a);
            Box(width+.62f,depth+.62f,roof-.15f,roof+.08f,0xb6956a,0,x,z,a);
            if(!far)Box(width+.56f,depth+.56f,crown+.13f,crown+.29f,0xe9debd,0,x,z,a);
            if(levels==0)return;
            float floor=Mathf.Min(4.25f,(crown-baseY-.7f)/levels);
            for(int side=0;side<4;side++){
                if((sides&(1<<side))==0)continue;
                int k=(side+2)%4,j=(k+1)%4;
                var along=(hi[j]-hi[k]).normalized;
                var outward=Vector3.Cross(along,Vector3.up);
                int n=side%2==0?bays:Math.Max(2,Mathf.RoundToInt(bays*depth/width));
                float pitch=(hi[j]-hi[k]).magnitude/n;
                Vector3 At(float u,float h,float outwards){
                    float v=(h-baseY)/(crown-baseY);
                    return Vector3.Lerp(lo[k],hi[k],v)+along*(u+(1-v)*inset)+outward*outwards;
                }
                void Sash(float u,float y,float half,float tall,float lip,int tint,float flare=0){
                    Quad(At(u-half-flare,y,lip),At(u+half+flare,y,lip),
                         At(u+half,y+tall,lip),At(u-half,y+tall,lip),tint);
                }
                // Far elevations use a merged mark. Close work has an open wall,
                // a splayed reveal and a recessed timber shutter in every aperture.
                if(!far){
                    float length=n*pitch;
                    float D(float y)=>inset*(crown-y)/(crown-baseY);
                    void Course(float bottom,float top,int tone){
                        if(top-bottom<.002f)return;
                        Quad(At(-D(bottom),bottom,0),At(length+D(bottom),bottom,0),
                             At(length+D(top),top,0),At(-D(top),top,0),tone,35);
                    }
                    float last=crown;
                    bool red=color==Maroon || color==RedClay;
                    for(int r=0;r<levels;r++){
                        bool state=red && r==0;
                        bool service=r==levels-1 && levels>3;
                        float sill=crown-floor*(r+1)+(service?.34f:.19f)*floor;
                        float head=sill+(state?.688f:service?.348f:red?.515f:.55f)*floor;
                        Course(head,last,color);
                        float begin=-D(sill),upper=-D(head);
                        for(int c=0;c<n;c++){
                            float u=pitch*(c+.5f);
                            float w=pitch*(state?.321f:service?.145f:(c==0 || c==n-1)?.189f:.224f);
                            float taper=Mathf.Min(.15f,w*.171f);
                            float bottom=w+taper,top=w;
                            int frame=red?0xc7ab78:BlackLintel;
                            // The white or dark painted stripe broadens towards the sill.
                            float trim=Mathf.Min(.36f,pitch*.079f);
                            Quad(At(begin,sill,0),At(u-bottom-trim,sill,0),
                                 At(u-top-trim,head,0),At(upper,head,0),color,35);
                            begin=u+bottom+trim;upper=u+top+trim;
                            float recess=service?.28f:state?.64f:.46f;
                            int shutter=(c*7+r*11+bays)%13==0?0x775c42:(c+3*r)%7==1?0x433031:0x231e1d;
                            for(int sign=-1;sign<=1;sign+=2){
                                var outerFoot=At(u+bottom*sign,sill,0);
                                var b=At(u+top*sign,head,0);
                                var backFoot=At(u+sign*(w-.066f),sill,-recess);
                                var t=At(u+sign*(w-.066f),head,-recess);
                                if(sign>0){
                                    Quad(outerFoot,At(begin,sill,0),At(upper,head,0),b,frame);
                                    Quad(outerFoot,b,t,backFoot,red?0x694336:0x413435);
                                }else{
                                    Quad(At(u-bottom-trim,sill,0),outerFoot,b,At(u-top-trim,head,0),frame);
                                    Quad(b,outerFoot,backFoot,t,red?0x694336:0x413435);
                                }
                            }
                            float r0=w-.066f;
                            Quad(At(u-bottom,sill,0),At(u+bottom,sill,0),
                                 At(u+r0,sill,-recess),At(u-r0,sill,-recess),0x9d7b58,34);
                            Quad(At(u+top,head,0),At(u-top,head,0),
                                 At(u-r0,head,-recess),At(u+r0,head,-recess),0x362324);
                            Sash(u,sill,r0,head-sill,-recess,shutter);
                            if(service)continue;
                            Sash(u,sill,.046f,head-sill,-recess+.046f,red?0xb38a50:0x705043);
                            Sash(u,sill+(head-sill)*.7f,r0,.065f,-recess+.04f,0x926d4e);
                            // Carved timber hood and a projecting sill. Alternate short
                            // and long cornices at the state rooms, with outerFoot dark soffit.
                            if(r==0 || (red && side==0)){
                                float span=top+trim+.13f;
                                float reach=state?.57f:.34f;
                                var l=At(u-span,head,.012f);
                                var right=At(u+span,head,.012f);
                                var lip=outward*reach;
                                Quad(l,right,right+lip,l+lip,0x39211e);
                                Quad(l+lip,right+lip,right+lip+Vector3.up*.21f,l+lip+Vector3.up*.21f,state?GiltTile:Penma,39);
                                Quad(l+lip+Vector3.up*.21f,right+lip+Vector3.up*.21f,
                                     right+Vector3.up*.26f,l+Vector3.up*.26f,0x886247);
                                if(state){
                                    Sash(u,sill+.22f,r0,.075f,-.13f,0xb99155);
                                    for(int sign=-1;sign<=1;sign+=2){
                                        Sash(u+sign*.52f*r0,sill,.046f,head-sill,-recess+.044f,0xc7a35f);
                                        var bracket=At(u+sign*.78f*span,head-.36f,0);
                                        Beam(bracket,bracket+lip*.75f+Vector3.up*.36f,.085f,Maroon,0,4);
                                    }
                                }
                            }else Sash(u,head,top+trim,.127f,.012f,frame);
                        }
                        Quad(At(begin,sill,0),At(length+D(sill),sill,0),
                             At(length+D(head),head,0),At(upper,head,0),color,35);
                        last=sill;
                    }
                    Course(baseY,last,color);
                    // Narrow, deep ventilation openings vary with the height of
                    // exposed retaining walls. They are absent from covered wings.
                    if(last-baseY>12 && (side==0||side==2)){
                        for(int k0=1;k0<n;k0+=2){
                            float y=last-3.4f-k0%3*.4f;
                            Sash(k0*pitch,y,.23f,1.03f,.03f,0x564136,.065f);
                        }
                    }
                    continue;
                }
                for(int r=0;r<levels;r++){
                    float sill=crown-(r+1)*floor+floor*.22f;
                    bool ceremonial=(color==RedClay || color==Maroon) && r==0;
                    if(far && r>1 && (r&1)!=0)continue;
                    if(far && n>6){
                        for(int w=0;w<n;w+=3){
                            int span=Math.Min(3,n-w);
                            Sash((w+span*.5f)*pitch,sill,(span-.36f)*pitch*.5f,floor*.48f,.09f,0x433330);
                        }
                        continue;
                    }
                    for(int c=0;c<n;c++){
                        float u=(c+.5f)*pitch;
                        float half=pitch*(ceremonial?.36f:.237f),height=floor*(ceremonial?.66f:.5f);
                        Sash(u,sill,half,height,.112f,((r*5+c*7)%13==0)?0x7c6042:0x271f20);
                    }
                }
            }
        }

        // Hipped copper roofs with upturned corners, a recessed upper tier,
        // individual ridge ornaments and a tapering vase at the peak.
        void PotalaChapel(float x,float z,float width,float depth,float top,bool two){
            float y=top-(two?10.8f:7.5f);
            Box(width*.79f,depth*.78f,y-5,y,Maroon,0,x,z);
            for(int k=0;k<(two?2:1);k++){
                float eave=y+3.3f*k,w=width-k*3.2f,d=depth-k*2.6f;
                var baseRing=Rect(w,d,eave,x,z);
                var inner=Rect(w-3,d-3,eave+.35f,x,z);
                var ridge=Rect(w*.52f,1.2f,eave+2.45f,x,z);
                Box(w*.81f,d*.8f,eave-1,eave-.08f,0x5a3621,0,x,z);
                for(int i=0;i<4;i++){
                    int j=(i+1)%4;
                    int segments=far?2:6;
                    Vector3 Wave(float t,float lift){
                        float u=t*2-1;
                        return V(0,u*u*u*u*lift,0);
                    }
                    for(int n=0;n<segments;n++){
                        float a=n/(float)segments,b=(n+1)/(float)segments;
                        var p=Vector3.Lerp(baseRing[i],baseRing[j],a)+Wave(a,1.06f);
                        var q=Vector3.Lerp(baseRing[i],baseRing[j],b)+Wave(b,1.06f);
                        var r=Vector3.Lerp(inner[i],inner[j],b)+Wave(b,.45f);
                        var s=Vector3.Lerp(inner[i],inner[j],a)+Wave(a,.45f);
                        var ra=Vector3.Lerp(ridge[i],ridge[j],a);
                        var rb=Vector3.Lerp(ridge[i],ridge[j],b);
                        Quad(p,q,r,s,GiltEdge,39);
                        Quad(s,r,rb,ra,n%2==0?GiltTile:0xdba441,39);
                        Quad(p-Vector3.up*.3f,q-Vector3.up*.3f,q,p,0x995f24);
                        if(!far && n==0)Beam(p,ra,.17f,GiltEdge,0,4);
                    }
                }
                Box(w*.53f,1.28f,eave+2.37f,eave+2.81f,GiltEdge,0,x,z);
                if(two && k==0)Box(w*.57f,d*.52f,eave+1.74f,eave+3.3f,0x76341c,0,x,z);
            }
            float neck=top-4.83f;
            for(int side=-1;side<=1;side++){
                float tx=x+side*width*.184f;
                float end=side==0?top:top-1.92f;
                int n=far?4:6;
                if(!far){
                    Drum(n,.93f,.51f,neck,neck+.57f,GiltEdge,0,tx,z);
                    Drum(n,.46f,.91f,neck+.57f,neck+1.14f,0xb67925,0,tx,z);
                    Drum(n,.91f,.42f,neck+1.14f,neck+1.78f,GiltEdge,0,tx,z);
                }
                Drum(n,.48f,.07f,far?neck:neck+1.78f,end,GiltEdge,0,tx,z);
            }
        }

        void PotalaApproach(Vector3 start,Vector3 end,float width){
            // Always climb from the lower landing. A descending input gives
            // negative step counts and folds the inner face of the parapet.
            if(start.y>end.y){var high=start;start=end;end=high;}
            var lateral=Vector3.Cross(Vector3.up,end-start).normalized;
            var u=lateral*(width*.5f);
            int steps=far?1:Mathf.CeilToInt((end.y-start.y)/.27f);
            for(int s=0;s<steps;s++){
                var a=Vector3.Lerp(start,end,s/(float)steps);
                var b=Vector3.Lerp(start,end,(s+1f)/steps);
                var c=V(a.x,far?a.y:b.y,a.z);
                Quad(c-u,b-u,b+u,c+u,0xb9a388);
                if(!far)Quad(a-u,c-u,c+u,a+u,0x776350);
            }
            // Parapets step horizontally between landings. Do not incline an
            // entire half of the wall as one long triangular slab.
            int count=Math.Max(2,Mathf.CeilToInt((end.y-start.y)/(far?3.9f:1.12f)));
            for(int sign=-1;sign<=1;sign+=2){
                var inner=lateral*(-sign*.69f);
                for(int i=0;i<count;i++){
                    var a=Vector3.Lerp(start,end,i/(float)count)+u*sign;
                    var b=Vector3.Lerp(start,end,(i+1f)/count)+u*sign;
                    var l0=V(a.x,-2,a.z);var l1=V(b.x,-2,b.z);
                    var p=V(a.x,b.y+1.14f,a.z);
                    var q=V(b.x,b.y+1.14f,b.z);
                    var cap=Vector3.up*.41f;
                    if(sign>0)Quad(l0,p,q,l1,Limewash,35);
                    else Quad(l1,q,p,l0,Limewash,35);
                    // The two rails mirror each other. Both top faces must
                    // point up and both inner returns must face the stair.
                    if(sign>0)Quad(p,p+inner,q+inner,q,0x915437);
                    else Quad(q,q+inner,p+inner,p,0x915437);
                    if(far)continue;
                    if(sign>0){
                        Quad(p-cap,p,q,q-cap,Penma);
                        Quad(a+inner,b+inner,q+inner,p+inner,0xdfd4c2,35);
                        Quad(p-cap,p-cap+inner,p+inner,p,0x8d573e);
                    }else{
                        Quad(q-cap,q,p,p-cap,Penma);
                        Quad(p+inner,q+inner,b+inner,a+inner,0xdfd4c2,35);
                        Quad(p,p+inner,p-cap+inner,p-cap,0x8d573e);
                    }
                }
            }
        }

        // These walls are the exposed south face of the podium. Their line
        // follows successive turns of the scarp, independently of the roofs.
        void RetainingRange(Vector3 west,Vector3 east,float foot,int windows,int floors,int color){
            var axis=(east-west).normalized;
            var normal=Vector3.Cross(Vector3.up,axis);
            float H=west.y-foot,W=(east-west).magnitude;
            Vector3 At(float u,float y,float outwards){
                float t=(west.y-y)/H;
                return west+axis*(u+(u/W-.5f)*t*3.4f)+normal*(outwards+t*H*.156f)+Vector3.up*(y-west.y);
            }
            var low=At(0,foot,0);var high=At(W,foot,0);var back=normal*(-19);
            Quad(low,west,east,high,color,35);
            Quad(low+back,west+back,west,low,0xd9d1c0,35);
            Quad(high,east,east+back,high+back,Limewash,35);
            Quad(west,west+back,east+back,east,0xac9274,34);
            void Band(float left,float right,float bottom,float top,int col,float reach){
                Quad(At(left,bottom,reach),At(left,top,reach),At(right,top,reach),At(right,bottom,reach),col);
            }
            Band(0,W,west.y-1.21f,west.y-.11f,Penma,.12f);
            Band(0,W,west.y-.18f,west.y+.17f,0xb48754,.19f);
            if(windows==0)return;
            float step=W/windows;
            for(int i=0;i<windows;i++){
                float u=step*(i+.5f);
                for(int r=0;r<floors;r++){
                    float y=west.y-5-r*3.91f;
                    float width=step*(r==floors-1 && floors>2?.13f:.258f);
                    float tall=r==floors-1 && floors>2?1.53f:2.86f;
                    Band(u-width,u+width,y,y+tall,0x332727,.15f);
                    if(!far){
                        Band(u-width-.21f,u+width+.21f,y+tall,y+tall+.32f,0x583027,.35f);
                        Band(u-.068f,u+.068f,y,y+tall,0x8b6752,.23f);
                        if(r==0){
                            var l=At(u-width-.2f,y+tall,.12f);
                            var a=At(u+width+.2f,y+tall,.12f);
                            Quad(l,a,a+normal*.42f,l+normal*.42f,Penma);
                        }
                    }
                }
                if(!far && H>floors*4+9){
                    for(int row=0;row<2;row++){
                        float y=west.y-floors*4-4.45f-row*3.84f;
                        Band(u-.2f,u+.2f,y,y+.92f,0x635147,.09f);
                    }
                }
            }
        }

        void PalaceTerraces(){
            RetainingRange(V(-46,66,-35),V(27,66,-25.3f),13,15,3,Limewash);
            RetainingRange(V(27,73,-27),V(54,73,-23),11,6,5,0xeee7d8);
            RetainingRange(V(-59,76,-37),V(-43,76,-35),16,4,4,Limewash);
            RetainingRange(V(-81,55,-50),V(-57,55,-38),2,6,3,Limewash);
            RetainingRange(V(-126,44,-51),V(-81,44,-50),-1,10,2,0xece3d3);
            RetainingRange(V(54,57,-21),V(124,57,-21),-2,16,3,Limewash);
            RetainingRange(V(124,67,-21),V(147,67,-14),-2,5,4,Limewash);
            RetainingRange(V(147,52,-14),V(172,52,4),-2,5,3,Limewash);
            RetainingRange(V(172,43,4),V(218,43,25),-2,12,3,Limewash);
            RetainingRange(V(-109,29,-60),V(-71,29,-63),1,7,1,Limewash);
            // Low walls are interrupted by changes in bearing and small landings.
            RetainingRange(V(-116,8,-97),V(-78,8,-114),-2,0,0,0xe5d9bd);
            RetainingRange(V(-79,8,-114),V(-21,8,-109),-2,0,0,Limewash);
            RetainingRange(V(-21,8,-109),V(42,8,-129),-2,0,0,0xe7d9be);
            // A stack of carved projecting oriels connects the ceremonial floors.
            var dir=Rotate(Vector3.right,7.6f*Mathf.Deg2Rad);
            var face=Vector3.Cross(Vector3.up,dir);
            Vector3 P(float u,float y,float d)=>V(-6,y,-23.06f)+dir*u+face*(d+(98-y)*.047f);
            void Strip(float l,float r,float b,float t,float deep,int c,int style=0){
                Quad(P(l,b,deep),P(l,t,deep),P(r,t,deep),P(r,b,deep),c,style);
            }
            for(int i=0;i<5;i++){
                float y=69+5.41f*i,w=5.92f-i*.19f;
                Strip(-w,w,y,y+4.57f,1.57f,0x673324);
                Strip(-w-.64f,w+.64f,y+4.35f,y+4.97f,2.38f,0xdea84c,39);
                Strip(-w-.37f,w+.37f,y-.47f,y+.48f,1.93f,0x9b5223);
                Quad(P(-w-.64f,y+4.97f,2.38f),P(w+.64f,y+4.97f,2.38f),
                     P(w+.64f,y+5.33f,-.54f),P(-w-.64f,y+5.33f,-.54f),GiltTile,39);
                for(int side=-1;side<=1;side+=2){
                    float u=side*w;
                    Quad(P(u,y,-1.18f),P(u,y,1.57f),P(u,y+4.6f,1.57f),P(u,y+4.6f,-1.18f),0x8a4722);
                }
                if(far)continue;
                for(int n=-3;n<=3;n++){
                    float u=n*2*w/7;
                    Strip(u-.61f,u+.61f,y+.66f,y+3.93f,1.63f,0x3b2a26);
                    Strip(u-.063f,u+.063f,y+.66f,y+3.93f,1.81f,GiltTile,39);
                    Strip(u-.69f,u+.69f,y+2.99f,y+3.13f,1.79f,GiltTile,39);
                    Beam(P(u,y+3.55f,1.62f),P(u,y+4.43f,2.35f),.105f,0xbc8134,39,4);
                }
            }
            // Skylight lanterns and upper galleries break up the long flat roofs.
            for(int k=0;k<6;k++){
                float x=k<3?-105+k*19:61+(k-3)*33;
                float z=k<3?-16:22;
                float y=k==0?43:k==1?48:k==2?58:k==3?77:k==4?71:70;
                var center=V(x,0,z);
                Box(14.4f,9.4f,y-6.5f,y+3.29f,k%3==2?Ocher:Limewash,35,x,z);
                Box(15.3f,10.1f,y+3.29f,y+4,Penma,0,x,z);
                if(far)continue;
                for(int j=-2;j<=2;j++){
                    var p=center+V(j*2.62f,y+.3f,-4.76f);
                    Quad(p,p+V(0,2.4f,0),p+V(1.55f,2.4f,0),p+V(1.55f,0,0),BlackLintel);
                }
                for(int sign=-1;sign<=1;sign+=2){
                    var p=center+V(6.05f*sign,y+4,-4);
                    Beam(p,p+Vector3.up*2.7f,.059f,0x594336,0,4);
                }
            }
        }

        // Granite breaks follow the slope, with smaller scree on the warm
        // southern face. Keep the three main contours shared across sectors.
        void RedHill(Vector3[] foot,Vector3[] ledge,Vector3[] shelf){
            int sides=foot.Length;
            void Band(Vector3[] lower,Vector3[] upper,int n,int seed){
                var a=lower;
                for(int k=1;k<=n;k++){
                    var b=k==n?upper:new Vector3[sides];
                    if(k<n)for(int i=0;i<sides;i++){
                        float theta=i*2*Mathf.PI/sides;
                        var p=Vector3.Lerp(lower[i],upper[i],k/(float)n);
                        float channel=Mathf.Sin(23*theta+.55f*k)+.43f*Mathf.Cos(11*theta+seed);
                        p.y+=channel*1.32f+.94f*Mathf.Sin(i*13.41f+5.26f*k);
                        b[i]=p+V(Mathf.Cos(theta),0,-Mathf.Sin(theta))*(channel*1.25f);
                    }
                    for(int i=0;i<sides;i++){
                        int j=(i+1)%sides;
                        int f=(i*31+seed+k*17)%9;
                        int light=f<2?0x867660:f<4?0x8e7f69:f<7?0x776a56:0x706557;
                        m.Tri(World(a[i]),World(a[j]),World(b[j]),light,38);
                        m.Tri(World(a[i]),World(b[j]),World(b[i]),f%4==0?0x827361:light,38);
                    }
                    a=b;
                }
            }
            Band(foot,ledge,far?1:4,11);
            Band(ledge,shelf,far?1:3,19);
            for(int i=0;i<sides;i++)m.Tri(World(V(13,54,10)),World(shelf[i]),World(shelf[(i+1)%sides]),0x83684e,38);
            if(far)return;

            // Groups of juniper and scrub occupy the bare ledges between the
            // two flights, with gaps for their landings and the ochre houses.
            int serial=0;
            void Scrub(int section,float gap,float t,float size,bool tall){
                float angle=section+gap;
                int i=(int)angle,j=(i+1)%sides;
                var a=Vector3.Lerp(foot[i],foot[j],angle-i);
                var b=Vector3.Lerp(ledge[i],ledge[j],angle-i);
                var p=Vector3.Lerp(a,b,t);
                int tag=++serial;
                float h=(tall?2.14f:1.22f)*size;
                var belt=Ring(6,size,p.y+h*.38f,tag,.87f,p.x,p.z);
                var toe=Ring(6,size*.64f,p.y-2.35f,tag,.87f,p.x,p.z);
                var peak=p+V(.24f*size,h,.17f*size);
                for(int k=0;k<6;k++){
                    belt[k]+=V(.23f*Mathf.Cos(tag+k),.28f*size*Mathf.Sin(4*tag+7*k),.23f*Mathf.Sin(8*tag+k));
                }
                for(int k=0;k<6;k++){
                    int q=(k+1)%6;
                    var s=World(belt[k]);var r=World(belt[q]);
                    int col=tall?(k%3==1?0x465641:0x364938):(k%3==2?0x626743:0x505638);
                    m.Tri(World(toe[k]),World(toe[q]),r,col);
                    m.Tri(World(toe[k]),r,s,col);
                    m.Tri(s,r,World(peak),tag%3==0?0x66714a:tall?0x516345:0x71714f);
                }
            }
            void Bed(int start,int end,float t,float size,int seed){
                for(int j=start;j<=end;j++){
                    float f=.25f+.19f*Mathf.Sin(j*3.45f+seed);
                    float d=t+.044f*Mathf.Cos(j*4.91f+seed);
                    float s=size*(1+.17f*Mathf.Sin(j*2.1f+seed));
                    Scrub(j,f,d,s,(j+seed)%3==0);
                    if((j+seed)%4!=0)Scrub(j,f+.38f,d-.052f,s*.68f,false);
                }
            }
            Bed(23,28,.91f,2.38f,7);
            Bed(24,28,.704f,2.74f,2);
            Bed(26,29,.535f,1.87f,3);
            Bed(30,33,.875f,2.35f,5);
            Bed(17,19,.60f,2.42f,9);
            Bed(16,18,.46f,1.65f,1);
        }

        void PotalaPalace(){
            var saved=origin;
            // Coordinates below follow the east/north survey at 29.6578,91.1170.
            origin=World(V(-45,0,0));
            // Partial red granite buttresses under the walls. The base is
            // buried by existing terrain wherever the terrain resolves the hill.
            int sides=far?28:96;
            var foot=Ring(sides,187,-3,0,.56f,43,-6);
            var ledge=Ring(sides,145,21,0,.427f,25,6);
            var shelf=Ring(sides,94,48,0,.309f,13,20);
            for(int i=0;i<sides;i++){
                ledge[i].y+=1.24f*Mathf.Sin(6.28f*5*i/sides)+.76f*Mathf.Sin(6.28f*8*i/sides);
                ledge[i].x+=Mathf.Sin(i*1.17f)*1.35f;
                ledge[i].z+=Mathf.Sin(i*1.71f)*1.27f;
                shelf[i].y+=(i*13%5)-2;
                foot[i].z-=2.32f*Mathf.Sin(i*1.1f);
            }
            RedHill(foot,ledge,shelf);
            // Lower retaining courses, monastery, western return and upper chapel range.
            TibetanBlock(-103,-25,61,35,-3,43,Limewash,4,12,6,3);
            TibetanBlock(-77,-14,31,57,22,58,Limewash,5,6,13,5);
            TibetanBlock(-66,12,45,22,19,59,Limewash,4,9,15,4);
            TibetanBlock(-44,17,26,47,28,75,Limewash,5,5,9,3);
            TibetanBlock(-25,41,33,30,30,81,Limewash,5,7,11,6);
            TibetanBlock(18,49,71,34,31,84,Limewash,5,15,-6,4);
            // Tall, stepped red mass with a projecting central sanctuary.
            TibetanBlock(-2,14,81,63,26,78,Limewash,3,16,7.6f,1);
            TibetanBlock(-2,12,77,60,63,95,RedClay,5,13,7.6f,15);
            TibetanBlock(-7,-10,44,25,65,98,Maroon,5,9,7.6f,1);
            TibetanBlock(-27,15,21,25,92,100,RedClay,1,4,7.6f,6);
            TibetanBlock(14,32,33,21,91,99,Maroon,1,7,7.6f,12);
            // White Palace and the East Main Hall around the open eastern approach.
            TibetanBlock(63,24,57,50,17,77,Limewash,6,12,-1.5f,1);
            TibetanBlock(107,22,42,53,15,71,Limewash,7,9,-1.5f,5);
            TibetanBlock(116,2,25.8f,27.8f,28,79,Limewash,6,6,-1.5f,9);
            TibetanBlock(85,26,30,27,72,84,Limewash,2,7,-1.5f,15);
            TibetanBlock(144,17,29,31,9,57,Limewash,5,6,-2.5f,9);
            TibetanBlock(182,40,46,23,-2,44,Limewash,4,10,10,5);
            TibetanBlock(217,42,28,21,-2,33,Limewash,3,6,1,9);
            TibetanBlock(133,-39,68,24,-2,41,Limewash,3,12,8,9);
            TibetanBlock(124,-76,38,31,-2,25,Limewash,2,7,14,9);
            TibetanBlock(76,-83,49,26,-2,16,Ocher,2,9,14,1);
            TibetanBlock(-66,-76,37,27,-2,14,Limewash,2,8,14,1);
            TibetanBlock(9,-88,28,11,.5f,13.8f,Ocher,2,6,6,1);
            TibetanBlock(32,-77,17,12,3,19.4f,0xbb7931,2,4,3,1);
            TibetanBlock(-9,-99,14,9,-2,8.8f,0xe4ab57,1,3,9,1);
            // Yellow curtain bay, upper sunrooms and corner watch towers.
            PalaceTerraces();
            TibetanBlock(56,24,17,20,75,82,Ocher,1,4,-1,15);
            Drum(far?8:16,6.5f,5.2f,-2,48,Limewash,0,-125,-41);
            Drum(far?8:16,5.6f,4.3f,5,57,Limewash,0,155,9);
            for(int i=0;i<2;i++){
                float x=i==0?-125:155,z=i==0?-41:9,top=i==0?48:57;
                Drum(far?8:16,5.34f-i*.85f,5.34f-i*.85f,top,top+1.25f,Penma,0,x,z);
            }
            PotalaChapel(-24,12,17,13,110,true);
            PotalaChapel(-9,-10,17,12,106,false);
            PotalaChapel(12,29,19,14,109,true);
            PotalaChapel(17,5,15,10,105,false);
            PotalaChapel(-12,34,16,12,105,false);
            PotalaChapel(30,47,13,10,102,false);
            PotalaChapel(-31,-8,11,9,103,false);
            for(int i=0;i<6;i++){
                float x=-33+i*12;
                float z=-16+(x+33)*.133f;
                float h=i==1||i==2||i==3?98:95;
                Beam(V(x,h,z),V(x,h+6.8f,z),.12f,0x573425,0,4);
                if(!far)for(int k=0;k<4;k++){
                    var p=V(x,h+5.8f-k*.83f,z);
                    var q=p+V(.7f+.15f*k,-.1f,.13f);
                    int colour=k==0?0xe6dbb6:k==1?0xd69c42:k==2?0x8b392b:0x385b62;
                    Quad(p,q,q-Vector3.up*.74f,p-Vector3.up*.74f,colour);
                    Quad(q,p,p-Vector3.up*.74f,q-Vector3.up*.74f,colour);
                }
            }
            PotalaApproach(V(43,.7f,-140),V(150,20,-102),6.5f);
            PotalaApproach(V(150,20,-102),V(55,39,-61),5.4f);
            PotalaApproach(V(55,39,-61),V(126,50,-52),5.4f);
            PotalaApproach(V(126,50,-52),V(56,58,-25),5.4f);
            PotalaApproach(V(-76,25,-67),V(-5,11,-105),4.7f);
            PotalaApproach(V(-76,25,-67),V(-43,47,-46),4.8f);
            origin=saved;
        }
    }
}
