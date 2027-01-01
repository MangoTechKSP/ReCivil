using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        // Measurements in metres. The four local plan axes were checked against the z14
        // Lujiazui building parts. Preserve one curtain-wall UV origin through a stack.
        const int PdSilver=0xb6c3cb, PdGlass=0x638294, PdDark=0x354654, PdChampagne=0xe3bf87;
        void PdSkin(Vector3[] a,Vector3[] b,int colour,int style,bool cap=false,float[] widths=null) {
            float u=0;
            for(int i=0;i<a.Length;i++){
                int j=(i+1)%a.Length;
                float w=widths==null?(a[j]-a[i]).magnitude:widths[i];
                m.Face(World(a[i]),World(a[j]),World(b[j]),World(b[i]),colour,style,w,b[i].y-a[i].y,a[i].y,u);
                u+=w;
            }
            if(cap)PdRoof(b,0x8d999d);
        }
        void PdRoof(Vector3[] rim,int col) {
            Vector3 p=Vector3.zero;
            foreach(var v in rim)p+=v;
            p/=rim.Length;
            for(int i=0;i<rim.Length;i++)
                m.Tri(World(p),World(rim[i]),World(rim[(i+1)%rim.Length]),col);
        }
        void PdRail(Vector3[] rim,float r,int col,int style=0) {
            for(int i=0;i<rim.Length;i++)Beam(rim[i],rim[(i+1)%rim.Length],r,col,style,3);
        }

        // The notch stays at index 1 at both LODs. The drawing defines the
        // initial mouth 50 degrees clockwise from south, with 120 degrees of
        // clockwise rotation between the 45 m and 605 m reference sections.
        Vector3[] PuProfile(float h,int n,float extra=0) {
            // Gensler reference plates at 45 and 605 m. Similar plans
            // retain their corner radii relative to the broad arcs.
            float turn=-StTurn(h)*Mathf.Deg2Rad;
            float radius=52.1f*StScale(h);
            var ring=new Vector3[3*n];
            for(int side=0;side<3;side++){
                float corner=turn-side*2.094395f;
                for(int i=0;i<n;i++){
                    // Sample the narrow returns explicitly before following the
                    // broad arc to the next rounded corner on the floor plate.
                    float angle=StAngle(i,n);
                    float arc=Mathf.Sin(angle*1.5f*Mathf.Deg2Rad);
                    const float taper=.223f;
                    // Rounding the absolute sine gives zero slope at each apex.
                    float curve=(Mathf.Sqrt(arc*arc+.0225f)-.15f)/.8611874f;
                    float r=radius*(1-taper*curve);
                    if(side==2 && i==1)r-=5.4f*radius/54.4f;
                    ring[side*n+i]=Polar(r+extra,h,corner+(90-angle)*Mathf.Deg2Rad);
                }
            }
            return ring;
        }
        // Shanghai Tower / zone 9, based on the L118–L129 section in the CTBUH
        // structural paper. A rising return at the curtain-wall fold closes the two
        // ends of the sloping rain collector. There is no flat lid over the crown.
        void PuCrown(int n,Vector3[] rim) {
            int count=3*n,split=2*n+1;
            var at561=rim;
            var at580=PuProfile(580,n);
            PdSkin(at561,at580,0x314857,18);
            PdRoof(at580,0x4e5c62);
            foreach(float y in new[]{546.8f,558.8f,578.1f}){
                int first=m.V.Count;
                PdSkin(PuProfile(y,n,.16f),PuProfile(y+.32f,n,.16f),0xc5e6f5,5);
                StGain(first,143);
            }
            if(!far) {
                // Wind collectors occupy the service belt above the observation floors.
                for(int i=0;i<count;i++){
                    var a=at561[i];var b=at580[i];
                    Beam(a,b,.125f,0x7d9399,0,3);
                    if(i%3==0)Beam(a,at580[(i+2)%count],.093f,0xa9b5b9,0,3);
                }
                for(int k=1;k<7;k++) {
                    float h=561+k*2.7f;
                    PdSkin(PuProfile(h,n,.14f),PuProfile(h+.26f,n,.14f),0x8398a6,41);
                }
            }
            // The mouth looks toward Jin Mao. Looking north from the tower,
            // the tall wing is west (left), the low one east. The plan is
            // sampled clockwise so the high point is the END of the walk.
            var rim605=PuProfile(605,n);
            var points=new Vector3[count+1];
            var top=new Vector3[count+1];
            var lip=new Vector3[count+1];
            for(int k=0;k<=count;k++) {
                int i=(k+split)%count;
                float t=k/(float)count;
                float y=611.8f+19.98f*(.46f*t+.54f*t*t)-2.2f*Mathf.Sin(Mathf.PI*t);
                points[k]=at580[i];
                var radial=V(rim605[i].x,0,rim605[i].z).normalized;
                // Separate ends slightly so the sloping rail has a straight
                // vertical return. Keep the notch on both sides of the split.
                float offset=k==0?-2.2f:k==count?2.2f:0;
                radial=Rotate(radial,offset*Mathf.Deg2Rad);
                float radius=V(rim605[i].x,0,rim605[i].z).magnitude;
                top[k]=radial*(radius-.018f*(y-605))+Vector3.up*y;
                lip[k]=top[k]-radial*1.78f-Vector3.up*.47f;
            }
            // Recessed service drum, perimeter truss and circular damper cover.
            Drum(far?12:32,11.4f,10.8f,580,597,0x36444c,18);
            Drum(far?12:32,10.8f,10.8f,597,597.53f,0x65747a);
            Drum(8,7.5f,7.5f,597.5f,598.1f,0x586568,18);
            Drum(16,2.22f,2.22f,598.1f,598.36f,PdSilver);
            Drum(16,1.92f,1.92f,598.36f,598.49f,0x172b34);
            // The visible damper head is set in a dark square maintenance
            // grille inside an octagonal frame. The flood ring faces inward.
            Box(12.3f,12.3f,598.08f,598.48f,0x26323b,40,0,0,.32f);
            Drum(16,1.58f,1.58f,598.48f,598.67f,0xb5934a,41);
            int lamp=m.V.Count;
            Drum(16,1.24f,1.24f,598.67f,598.76f,0xffc350,5);
            StGain(lamp,114);
            for(int k=0;k<24;k++){
                float a=k*Mathf.PI/12;
                StLight(Polar(13.44f,596.77f,a),Polar(13.44f,596.77f,a+.192f),.235f,0xc9edff,183);
            }
            if(!far) {
                for(int i=-5;i<=5;i++){
                    var a=Rotate(V(i*1.03f,598.52f,-5.87f),.32f);
                    var b=Rotate(V(i*1.03f,598.52f,5.87f),.32f);
                    if(Mathf.Abs(i)>=2)Beam(a,b,.056f,0x71838c,41,3);
                    else {
                        Beam(a,Rotate(V(i*1.03f,598.52f,-1.65f),.32f),.056f,0x71838c,41,3);
                        Beam(Rotate(V(i*1.03f,598.52f,1.65f),.32f),b,.056f,0x71838c,41,3);
                    }
                }
                for(int k=0;k<24;k++) {
                    float a=k*Mathf.PI/12;
                    var hub=Polar(10.75f,597,a);
                    var edge=Polar(13.2f,596,a);
                    var next=Polar(13.2f,596,a+Mathf.PI/12);
                    Beam(hub,edge,.15f,PdSilver,0,3);
                    Beam(hub,next,.16f,Steel,0,3);
                    Beam(edge,next,.15f,PdSilver,0,3);
                    if(k%3==0){
                        var fan=Polar(8.55f,0,a);
                        Box(1.8f,2.3f,597.52f,598.3f,0x858788,0,fan.x,fan.z,a);
                        Drum(8,.72f,.67f,598.3f,598.46f,0x293942,0,fan.x,fan.z);
                    }
                }
            }
            for(int k=0;k<count;k++) {
                var a=points[k];var b=points[k+1];var p=top[k];var q=top[k+1];
                var u=lip[k];var v=lip[k+1];
                var down=Vector3.up;
                if(far){
                    Quad(a,b,q,p,0x64849a,18);
                    Quad(p,q,v,u,0x99acb3,41);
                    StCollector(StRad(a)*13.2f+down*596,StRad(b)*13.2f+down*596,u,v,k);
                    for(int tier=1;tier<=2;tier++){
                        float t=tier*15.8f;
                        var l=Vector3.Lerp(a,p,t/(p.y-580));
                        var r=Vector3.Lerp(b,q,t/(q.y-580));
                        var g=StRad(l+r)*.24f;
                        int j=m.V.Count;
                        Quad(l+g,r+g,r+g+down*.32f,l+g+down*.32f,0x9bcbe0,5);StGain(j,151);
                    }
                    StLight(p,q,.213f,0xbedee6,151);
                    continue;
                }
                // Blue exterior glass, a second sloped liner over the fan deck, and
                // pin-thin silver fins between. Radial kickers leave a real central void.
                GlassQuad(a,b,q,p,0x86a9bc);
                Quad(p,q,v,u,0x99acb3);
                var footA=V(a.x,0,a.z).normalized*13.2f+down*596;
                var footB=V(b.x,0,b.z).normalized*13.2f+down*596;
                StCollector(footA,footB,u,v,k);
                StLight(p,q,.213f,0xbedee6,151);
                Beam(u,v,.164f,PdSilver,0,3);
                Beam(a,p,.115f,0xaec5ce,0,3);
                if(k%2==0 && k+2<=count) {
                    Beam(footA,u,.231f,0x93acb7,0,3);
                    Beam(a,points[k+2]+down*16,.134f,0x93abb8,0,3);
                    Beam(a+down*16,p,.185f,PdSilver,0,3);
                }
                if(k%5==0)Beam(footA,p,.162f,0xbec7c9,0,3);
                // All the service floors continue horizontally to the rising
                // edge. The lower wing has fewer rows than the high wing.
                var inset=V(a.x+b.x,0,a.z+b.z).normalized*.1f;
                for(int j=1;580+j*3.95f<Mathf.Min(p.y,q.y)-.46f;j++){
                    float rise=j*3.95f;
                    var left=Vector3.Lerp(a,p,rise/(p.y-580))-inset;
                    var right=Vector3.Lerp(b,q,rise/(q.y-580))-inset;
                    bool light=j==4 || j==8;
                    var band=down*(light?.34f:.25f);
                    Quad(left,right,right+band,left+band,light?0x9bcbe0:0xb3c3ca,light?5:0);
                }
            }
            // Bed each bracket in the rolled outer rim, retaining the original
            // mounting height and the 632 m limit on the highest red lens.
            foreach(int k in new[]{n,2*n,count}){
                var head=StY(top[k]+StRad(top[k])*.14f,(top[k].y+lip[k].y)*.5f);
                Drum(8,.215f,.215f,head.y-.12f,head.y+.18f,0x4a585e,41,head.x,head.z);
                float cap=Mathf.Min(632,head.y+.48f);
                Drum(8,.17f,.17f,head.y+.18f,cap,0x71221d,0,head.x,head.z);
                m.ObstructionHead(World(StY(head,(head.y+.18f+cap)*.5f)),2);
            }
            // Close the rise with flat returns rather than a single diagonal spike.
            Quad(top[count],top[0],lip[0],lip[count],PdSilver);
            Beam(top[count],top[0],.18f,0x9fe1e8,5,3);
            m.Tri(World(points[0]),World(top[0]),World(top[count]),0x677a86,18);
            var baseLip=StRad(points[0])*13.2f+Vector3.up*596;
            m.Tri(World(baseLip),World(lip[count]),World(lip[0]),0x656d74,18);
            if(!far){
                Beam(points[0],top[count],.29f,0xc7dce1,5,3);
                Beam(baseLip,lip[count],.27f,PdSilver,0,3);
            }
        }

        // SWFC: start with a 58 m square on its diagonal, shave two opposite corners
        // with a pair of long curves and carry the two remaining edges to the crest.
        const float FHalf=41.0122f;
        float FDepth(float h) {
            float t=Mathf.Clamp01(h/492);
            float taper=Mathf.Clamp01((h-481)/11);
            return FHalf-.25f-36.65f*t*(.31f+.69f*t)-2.08f*taper*taper;
        }
        Vector3[] FSection(float y) {
            float z=FDepth(y),w=FHalf-z;
            return new[]{V(-FHalf,y,0),V(-w,y,z),V(w,y,z),V(FHalf,y,0),V(w,y,-z),V(-w,y,-z)};
        }
        Vector3[] FShoulder(int side,float y,float halfGap) {
            float z=FDepth(y),w=FHalf-z;
            var a=new[]{V(halfGap,y,z),V(w,y,z),V(FHalf,y,0),V(w,y,-z),V(halfGap,y,-z)};
            if(side<0)for(int k=0;k<a.Length;k++)a[k]=Rotate(a[k],Mathf.PI);
            return a;
        }
        void SWFC() {
            yaw=50*Mathf.Deg2Rad;
            int steps=far?10:31;
            Vector3[] baseRing=FSection(-5);
            for(int k=1;k<=steps;k++) {
                float h=423f*k/steps;
                var top=FSection(h);
                PdSkin(baseRing,top,0x597991,3,k==steps);
                for(int j=0;j<6;j++) {
                    bool point=j==0||j==3;
                    if(!point || !far)Beam(baseRing[j],top[j],point?.55f:.7f,point?PdSilver:0xc5d9d9,point?0:5,4);
                }
                baseRing=top;
            }
            FPortal();
            // The tower is set back from the commercial plinth.
            float angle=-45*Mathf.Deg2Rad;
            Box(79,77,-5,16,0x8c999d,4,0,0,angle);
            Box(80,78,16,18,Steel,0,0,0,angle);
            if(far)return;
            Box(72,72,18,22,0x587384,3,0,0,angle);
            for(int j=0;j<4;j++) {
                float a=j*1.5707963f+angle;
                Vector3 cp=Rotate(V(0,0,41),a);
                Box(37,7,8,8.8f,Steel,0,cp.x,cp.z,a);
                for(int i=-2;i<=2;i++) {
                    Vector3 p=Rotate(V(8*i,0,43),a);
                    Beam(p,p+Vector3.up*8,.27f,PdSilver);
                }
            }
        }

        // Estimates from the transverse section in KPF's SWFC project drawings.
        // The 55 m gallery is set inside the wider lintel. Use one continuous
        // slope for both jambs. The lower gallery sits in the shoulder of
        // the tower. Its service terraces continue beneath the whole gallery.
        const float PortalSill=438.35f,PortalSoffit=471.75f;
        static float PortalHalf(float y) {
            return Mathf.Lerp(24.47f,30.10f,(y-PortalSill)/(PortalSoffit-PortalSill));
        }
        void FPortal() {
            const float low=PortalSill,high=PortalSoffit;
            const int trim=0xced9dc;
            var belt=FSection(423);var ledge=FSection(low);
            var plant=FSection(431.1f);
            PdSkin(belt,plant,0x4b6a81,4);
            PdSkin(plant,ledge,0x466478,3,true);
            PdRail(plant,.12f,0x667e8b);
            for(int i=0;i<6;i++){
                bool edge=i==0 || i==3;
                if(far && edge)continue;
                Beam(belt[i],plant[i],edge?.45f:.55f,edge?PdSilver:trim,edge?0:5,4);
                Beam(plant[i],ledge[i],edge?.45f:.55f,edge?PdSilver:trim,edge?0:5,4);
            }
            if(!far){
                // Drainage joints and edge flashings on the two narrow terraces.
                float z=FDepth(low)-.18f;
                for(int i=-11;i<=11;i++){
                    var p=V(i*1.96f,low+.012f,-z);
                    Beam(p,p+Vector3.forward*(2*z),.042f,0x647681,0,3);
                }
            }
            PdRail(ledge,.20f,0x6d889b,18);
            for(int side=-1;side<=1;side+=2){
                var baseR=FShoulder(side,low,PortalHalf(low));
                int steps=far?1:8;
                for(int k=1;k<=steps;k++){
                    float u=(float)k/steps;
                    float h=Mathf.Lerp(low,high,u);
                    var top=FShoulder(side,h,PortalHalf(h));
                    for(int j=0;j<5;j++){
                        int next=(j+1)%5;
                        bool inner=j==4;
                        Quad(baseR[j],baseR[next],top[next],top[j],inner?0x526b7f:0x4d758b,inner?18:3,baseR[j].y);
                        if(j==0 || j==4){
                            Beam(baseR[j],top[j],.565f,trim,0,4);
                            Beam(baseR[j]-Vector3.right*(side*.55f),top[j]-Vector3.right*(side*.55f),.205f,0x76d4fb,5,3);
                        }else if(j!=2)Beam(baseR[j],top[j],.49f,trim,5,4);
                        else Beam(baseR[j],top[j],.35f,PdSilver,0,3);
                    }
                    if(!far) {
                        Beam(top[0],top[4],.092f,trim,0,3);
                        Beam((baseR[0]+top[0])*.5f,(baseR[4]+top[4])*.5f,.046f,0x79949e,0,3);
                        for(int j=1;j<9;j++) {
                            float f=j/9f;
                            var a=Vector3.Lerp(baseR[0],baseR[4],f);
                            var b=Vector3.Lerp(top[0],top[4],f);
                            Beam(a,b,.12f,0xa8b6bb,0,3);
                        }
                        for(int j=0;j<2;j++){
                            int x=j==0?0:4,y=j==0?1:3;
                            var a=Vector3.Lerp(baseR[x],baseR[y],.21f);var b=Vector3.Lerp(top[x],top[y],.21f);
                            Beam(a,b,.224f,PdSilver,0,3);
                            var v=Vector3.up*.145f;
                            Quad(top[x],top[y],top[y]+v,top[x]+v,0x85a5b6);
                        }
                    }
                    baseR=top;
                }
            }
            // The 97th-floor floorplate bears directly on the full-width
            // sill. Its glazed lantern is recessed from both curtain walls.
            const float floor=439,ceiling=443.4f;
            float sill=PortalHalf(floor),lintel=PortalHalf(ceiling);
            Box(2*sill,6.6f,low-.08f,floor,0x334855);
            if(far)Box(2*lintel,6.5f,ceiling,ceiling+.31f,0x86a5b8,18);
            else {
                // Three glazed tracks and two fixed rails across the sliding roof.
                for(int bay=-1;bay<=1;bay++){
                    float z=bay*2.12f,y=ceiling+.14f-(bay==0?0:.09f);
                    Quad(V(-lintel,y,z-1.06f),V(-lintel,y,z+1.06f),
                         V(lintel,y,z+1.06f),V(lintel,y,z-1.06f),0x9ebecd,18);
                }
                for(int i=-3;i<=3;i+=2)
                    Beam(V(-lintel,ceiling+.125f,i*1.06f),V(lintel,ceiling+.125f,i*1.06f),.117f,trim,0,4);
                for(int i=-14;i<=14;i++){
                    float x=1.7f*i;
                    Beam(V(x,ceiling+.15f,-3.23f),V(x,ceiling+.15f,3.23f),.093f,0x465865,0,4);
                }
            }
            for(int s=-1;s<=1;s+=2){
                var p=V(-sill*s,floor,s*3.18f);var q=V(sill*s,floor,s*3.18f);
                var r=V(lintel*s,ceiling,s*3.18f);var t=V(-lintel*s,ceiling,s*3.18f);
                GlassQuad(p,q,r,t,0x84adbf);
                Beam(p,q,.16f,0x99e1fd,5,3);
                if(far)continue;
                // Maintain the original mullion pitch as the span increases.
                for(int j=-14;j<=14;j++){
                    var a=V(1.7f*j,floor,s*3.21f);
                    Beam(a,a+Vector3.up*(ceiling-floor),.085f,trim,0,3);
                }
                Beam(t,r,.135f,trim,0,4);
                for(int i=1;i<=2;i++){
                    float h=i==1?.29f:.51f;
                    Beam(Vector3.Lerp(p,t,h),Vector3.Lerp(q,r,h),.063f,0x425663,0,3);
                }
                var handrail=V(0,1.12f,-.32f*s);
                Beam(p+handrail,q+handrail,.052f,trim,0,4);
                for(int j=-7;j<=7;j++){
                    var foot=V(j*3.4f,floor,s*2.86f);
                    Beam(foot,foot+Vector3.up*1.12f,.041f,trim,0,3);
                    var lamp=V(j*3.4f-1.22f,ceiling-.08f,s*2.63f);
                    Beam(lamp,lamp+Vector3.right*2.44f,.055f,0xe4f3ff,5,3);
                }
                Beam(p,t,.10f,trim,0,3);
                Beam(q,r,.10f,trim,0,3);
            }
            // Deep underside with a glass viewing strip, a recessed room and double skin.
            var bottom=FSection(high);var gallery=FSection(474);
            PdSkin(bottom,gallery,0x557687,18);
            // The soffit is viewed from below.
            System.Array.Reverse(bottom);
            PdRoof(bottom,0x536975);
            PdRail(bottom,.4f,0x91d3ec,5);
            var head=FSection(478.7f);
            if(!far) {
                for(int j=0;j<6;j++){
                    int k=(j+1)%6;
                    if(j!=1 && j!=4){Quad(gallery[j],gallery[k],head[k],head[j],0x809aa8,18);continue;}
                    int s=j==1?1:-1;
                    var a=V(-27.5f*s,474,FDepth(474)*s);var b=V(27.5f*s,474,FDepth(474)*s);
                    var c=V(27.5f*s,478.7f,FDepth(478.7f)*s);var d=V(-27.5f*s,478.7f,FDepth(478.7f)*s);
                    Quad(gallery[j],a,d,head[j],0x548398,3,474);
                    Quad(b,gallery[k],head[k],c,0x548398,3,474);
                    GlassQuad(a,b,c,d,0x8db1c4);
                    var back=Vector3.forward*(3.9f*s);
                    Quad(a-back,b-back,c-back,d-back,0x304959,4,474);
                    // Fold both ends, floor and ceiling back to the inner skin
                    // so oblique views through the glazing cannot see the sky.
                    Quad(a,a-back,d-back,d,0x495d69,18);
                    Quad(b,c,c-back,b-back,0x495d69,18);
                    Quad(a,b,b-back,a-back,0x798794,18);
                    Quad(d,d-back,c-back,c,0x657786,18);
                    for(int n=0;n<=32;n++){
                        float t=n/32f;
                        Beam(Vector3.Lerp(a,b,t),Vector3.Lerp(d,c,t),n%4==0?.12f:.061f,trim,0,3);
                    }
                    Beam(a,b,.205f,0x7bc0f1,5,3);
                    Beam(d,c,.285f,PdSilver,0,3);
                    if(s==1)for(int n=-2;n<=2;n++){
                        float z=n*2.03f;
                        Beam(V(-27.5f,high-.09f,z),V(27.5f,high-.09f,z),.103f,0x374a58,0,4);
                    }
                    if(s==1)for(int n=-12;n<=12;n++){
                        var start=V(n*2.19f,high-.07f,-5.9f);
                        Beam(start,start+Vector3.forward*11.8f,.097f,Steel,0,3);
                    }
                }
            }else PdSkin(gallery,head,0x304a64,9);
            // Continuous glazed cap above the darker observation strip.
            var truss=FSection(487.7f);
            var ridge=FSection(491.75f);
            PdSkin(head,truss,0x42617a,18);
            PdSkin(truss,ridge,0x8297a0,18,true);
            PdRail(head,.34f,PdSilver);
            PdRail(truss,.28f,0x87d0fb,5);
            const float rail=.215f;
            PdRail(ridge,rail,trim);
            // The upper vertex of each triangular rail sits half a radius off
            // its axis. Use both ends of the ridge, even on the simpler span.
            for(int k=0;k<=3;k+=3){
                var axis=(ridge[k+1]-ridge[k]).normalized;
                var seat=ridge[k]-Vector3.Cross(axis,Vector3.up)*(.5f*rail);
                Drum(6,.10f,.08f,491.78f,492,0x71221d,0,seat.x,seat.z);
                // Clear the two diagonal braces that meet immediately below the end.
                m.ObstructionHead(World(V(seat.x,492.16f,seat.z)),2);
            }
            if(far)return;
            for(int j=0;j<6;j++) {
                Beam(head[j],truss[j],.29f,trim,0,3);
                Beam(truss[j],ridge[j],.29f,trim,0,3);
            }
            for(int s=-1;s<=1;s+=2){
                int a=s==1?1:4,b=a+1;
                for(int i=1;i<40;i++) {
                    float t=i/40f;
                    var p=Vector3.Lerp(head[a],head[b],t);
                    var q=Vector3.Lerp(truss[a],truss[b],t);
                    var r=Vector3.Lerp(ridge[a],ridge[b],t);
                    Beam(p,q,.067f,0x344f61,0,3);
                    Beam(q,r,.067f,0x344f61,0,3);
                }
                for(int k=1;k<=3;k++){
                    float t=k*.25f;
                    Beam(Vector3.Lerp(head[a],truss[a],t),Vector3.Lerp(head[b],truss[b],t),.07f,0x516a76,0,3);
                }
                Box(58,.63f,491.72f,491.96f,0x637784,0,0,s*.97f);
            }
            foreach(float h in new[]{82f,155,228,304,371,413,422}){
                PdSkin(FSection(h-.3f),FSection(h+.3f),0x324555,0);
                PdRail(FSection(h),.32f,Steel);
            }
        }

        void PearlGlobe(float y,float r,int n,bool deck) {
            int segments=n*2;
            for(int j=0;j<n;j++) {
                float p=(j/(float)n-.5f)*Mathf.PI,q=((j+1f)/n-.5f)*Mathf.PI;
                int colour=j%3==0?0xae415e:0xc44c6a;
                float bottom=y+Mathf.Sin(p)*r,top=y+Mathf.Sin(q)*r;
                var a=Ring(segments,Mathf.Max(.01f,r*Mathf.Cos(p)),bottom);
                var b=Ring(segments,Mathf.Max(.01f,r*Mathf.Cos(q)),top);
                for(int i=0;i<segments;i++){
                    int k=(i+1)%segments;
                    Quad(a[i],a[k],b[k],b[i],(i+j)%4==1?0x9e3956:colour);
                }
            }
            if(deck){
                Drum(segments,r+.4f,r+.4f,y-4,y+3.5f,0x536e7b,3);
                Drum(segments,r+.78f,r+.78f,y-4.9f,y-4,White);
                Drum(segments,r+.65f,r+.65f,y+3.5f,y+4,0xff6d8d,5);
                if(!far) {
                    for(int i=0;i<segments;i++) {
                        float a=Mathf.PI*2*i/segments;
                        Beam(Polar(r+.53f,y-4,a),Polar(r+.53f,y+3.5f,a),.15f,PdSilver,0,3);
                    }
                    Drum(segments,r*.913f,r*.919f,y-11,y-9,0x8494a0);
                    Drum(segments,r*.92f,r*.918f,y-10,y-9.4f,0xf996ac,5);
                }
            }
        }
        void OrientalPearl() {
            int n=far?10:24;
            Drum(n,26,25,-4,7,0xb0a7a1,15);
            Drum(n,23,19,7,12,0x6f8290,3);
            Drum(n,22,21,12,13,PdSilver);
            for(int i=0;i<3;i++) {
                float a=1.1938f+i*2.094395f;
                var leg=Polar(55,-4,a);var shoulder=Polar(7,86,a);
                Beam(leg,shoulder,3.5f,0xd8d7cf,0,far?6:12);
                var axis=Polar(8.85f,0,a+1.047197f);
                Beam(axis,axis+Vector3.up*275,4.5f,0xe6e2da,0,far?8:14);
                if(!far) {
                    var edge=Polar(13.3f,0,a+1.047197f);
                    Beam(edge,edge+Vector3.up*255,.27f,0xa2bcd7,5,3);
                    var c=Polar(53,0,a);Drum(12,6,5,-4,6,Pale,15,c.x,c.z);
                }
            }
            PearlGlobe(93,25,far?8:20,true);
            for(int i=0;i<5;i++){
                float h=122+i*22.4f;
                Drum(n,13,13,h-1,h+1,0xdcd6ce);
                var p=Polar(6,h+10,-.842f);
                if(!far) {
                    Ball(p.x,p.y,p.z,6.7f,6.9f,0xb44863,0,8);
                    Drum(14,6.9f,6.9f,h+9,h+11,Glass,3,p.x,p.z);
                }else Drum(6,11,11,h+8,h+13,0xb44863);
            }
            Drum(n,13,13,232,237,0xd4cec6,0);
            Drum(n,4.5f,4.5f,271,352,0xe6dfd4);
            PearlGlobe(269,22.5f,far?8:20,true);
            if(!far){
                // Radio galleries above the upper sphere. Thin horizontal loops
                // are polygonal tubes so they read from below as well as above.
                for(int level=0;level<3;level++){
                    float h=298+level*17,r=7.3f-.54f*level;
                    Drum(24,r-.4f,r,h-.62f,h,PdSilver);
                    for(int i=0;i<24;i++){
                        float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                        Beam(Polar(r-.15f,h,a),Polar(r-.15f,h+1.36f,a),.072f,Steel,0,4);
                        Beam(Polar(r-.15f,h+1.36f,a),Polar(r-.15f,h+1.36f,b),.08f,Pale,0,4);
                        if(i%3==0){
                            Beam(Polar(4.34f,h-3,a),Polar(r-.32f,h-.42f,a),.17f,Steel);
                            Beam(Polar(r-.68f,h,a),Polar(r-.68f,h+3.7f,a),.15f,White);
                        }
                    }
                }
            }
            PearlGlobe(350,7,far?6:12,false);
            Drum(n,7.2f,7.2f,349,351,Glass,3);
            // Keep the painted stripes fixed as the camera passes the LOD boundary.
            const int stripes=13;
            for(int i=0;i<stripes;i++) {
                float t=i/(float)stripes,u=(i+1f)/stripes;
                float end=i==stripes-1?467.46f:355+113*u;
                Drum(far?5:10,2.9f-2.6f*t,2.9f-2.6f*u,355+113*t,end,
                    i%2==0?0xe6ded6:0xbe5253);
            }
            MastLantern(468,.30f);
        }
    }
}
