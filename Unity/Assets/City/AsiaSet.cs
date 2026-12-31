using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] AsiaSet={
            new Mark("ChinaZun","CITIC Tower · China Zun",39.91150,116.460236,58,528,.3f),
            new Mark("CCTV","CCTV Headquarters",39.91381,116.457965,117,234),
            new Mark("MacauTower","Macau Tower",22.17972,113.53667,35,338),
            new Mark("ICC","International Commerce Centre",22.30338,114.16018,57,484,-17),
            new Mark("IndiaGate","India Gate",28.612864,77.229306,20,42,77),
            new Mark("LotusTemple","Lotus Temple",28.55333,77.25861,52,34.27f,-12),
            new Mark("Cocoon","Mode Gakuen Cocoon Tower",35.69167,139.69694,36,204,-27),
            new Mark("KLTower","Kuala Lumpur Tower",3.15286,101.70376,43,421),
            new Mark("Monas","National Monument · Monas",-6.175389,106.827139,62,132,-7),
            new Mark("Bitexco","Bitexco Financial Tower",10.77167,106.70444,39,262.5f,-19),
            new Mark("Qutb","Qutb Minar",28.524355,77.185248,13,72.5f),
            new Mark("Heaven","Hall of Prayer for Good Harvests",39.88225,116.40660,48,38)
        };
        bool BuildAsia(){
            switch(l.Id){
                case "ChinaZun": AsianZun(); break;
                case "CCTV": AsianCctv(); break;
                case "MacauTower": AsianBroadcast(false); break;
                case "ICC": AsianIcc(); break;
                case "IndiaGate": AsianGate(); break;
                case "LotusTemple": AsianLotus(); break;
                case "Cocoon": AsianCocoon(); break;
                case "KLTower": AsianBroadcast(true); break;
                case "Monas": AsianMonas(); break;
                case "Bitexco": AsianBitexco(); break;
                case "Qutb": AsianMinaret(); break;
                case "Heaven": AsianPrayer(); break;
                default:return false;
            }
            return true;
        }
        void AsianZun()
        {
            new ZunEnvelope(m,glass,origin,yaw,far).Build();
        }

        // The tower is laid out by bay. This keeps the rib axes, glazing and canopy
        // aligned as the square plan narrows, then flares above the 385 m waist.
        sealed class ZunEnvelope:Form
        {
            readonly Batch panes;
            readonly int count,step;
            const int Pearl=0xc1cfce,Aluminium=0x9cafaf,Spandrel=0x516d7a,Stone=0xb6b2a6;
            public ZunEnvelope(Batch solid,Batch clear,Vector3 p,float angle,bool far):base(solid,p,angle)
            {
                panes=far?null:clear;
                count=far?32:128;
                step=128/count;
            }

            // Each half of the profile uses two tangent arcs. The chords pass
            // through the published 78 / 54 / 69 m sections. Radii are fitted.
            static float HalfWidthAt(float y)
            {
                bool upper=y>385;
                float d=Mathf.Abs(y-385), split=upper?80:240, r=upper?2250:7900;
                float s=Mathf.Min(d,split)/r,c=Mathf.Sqrt(1-s*s);
                float half=27+Mathf.Min(d,split)*s/(1+c);
                if(d<=split)return half;
                float dy=(upper?143:385)-split,dx=(upper?34.5f:39)-half;
                float curvature=2*(dx*c-dy*s)/(dx*dx+dy*dy);
                float t=s+(d-split)*curvature;
                return half+(d-split)*(s+t)/(c+Mathf.Sqrt(1-t*t));
            }

            struct Bay
            {
                public Vector3 point,normal;
                public float corner;
                public Bay(int i,int n)
                {
                    // Equal perimeter intervals, starting at the centre of a face.
                    int side=4*i/n;
                    float u=4f*i/n-side;
                    const float radius=.268f, run=1-radius, arc=radius*Mathf.PI*.5f;
                    float d=(2*run+arc)*u;
                    float a=Mathf.Clamp((d-run)/radius,0,Mathf.PI*.5f);
                    normal=V(Mathf.Sin(a),0,Mathf.Cos(a));
                    point=V(Mathf.Min(run,d),0,Mathf.Min(run,2*run+arc-d))+radius*normal;
                    for(int j=0;j<side;j++){
                        point=V(point.z,0,-point.x);
                        normal=V(normal.z,0,-normal.x);
                    }
                    corner=.5f-.5f*Mathf.Cos(2*Mathf.PI*u);
                }
                public Vector3 At(float y,float half,float offset=0)
                {
                    return point*half+Vector3.up*y+normal*offset;
                }
                public Vector3 Across(float distance){return V(normal.z*distance,0,-normal.x*distance);}
            }
            Bay[] bays;

            Vector3[] Section(float y,float half)
            {
                var rim=new Vector3[count];
                for(int i=0;i<count;i++)rim[i]=bays[i].At(y,half);
                return rim;
            }
            void Skin(Vector3[] lo,Vector3[] hi,int tint,int style,float floor=0,float floors=1,Batch target=null)
            {
                // Match the office atlas, clear-pane joints and opaque cladding
                // independently. A clear-pane seam falls on every major rib.
                float bay=(style==3?1.65f:target!=null?1.5f:2.1f)*step;
                float rise=style==3?3.9f:3.4f;
                for(int i=0;i<count;i++){
                    int j=(i+1)%count;
                    (target??m).Face(World(lo[i]),World(lo[j]),World(hi[j]),World(hi[i]),tint,style,
                        bay,rise*floors,rise*floor,bay*i);
                }
            }
            void Rib(int i,Vector3 a,Vector3 b,float half,float depth,int col)
            {
                var bay=bays[i];
                Vector3 across=bay.Across(half),nose=bay.normal*depth;
                // The major rib has an inset track between two folded faces.
                var track=step==1 && half>.15f?across*.19f:Vector3.zero;
                Quad(a-across,a+nose-track,b+nose-track,b-across,col,41);
                Quad(a+nose+track,a+across,b+across,b+nose+track,col,41);
                if(track.sqrMagnitude>0)
                    Quad(a+nose-track,a+nose+track,b+nose+track,b+nose-track,0x657983,41);
            }

            public void Build()
            {
                bays=new Bay[count];
                for(int i=0;i<count;i++)bays[i]=new Bay(i,count);
                const float lobby=24.65f;
                var bottom=Section(lobby,HalfWidthAt(lobby));
                Entrance(bottom);
                // Floor 7 at 43.15 m, floor 19 at 98.65 m. Each panel spans
                // one 1.65 m shader bay, regardless of the changing floorplate.
                int[] levels=step==1?
                    new[]{3,7,11,12,19,24,25,31,37,38,44,50,51,57,63,64,70,76,77,81,85,89,90,94,98,101,102,104}:
                    new[]{3,11,12,24,25,37,38,50,51,63,64,76,77,81,89,90,98,101,102,104};
                for(int k=1;k<levels.Length;k++){
                    int f=levels[k-1],g=levels[k];
                    float y=g<=19?43.15f+(g-7)*4.625f:
                        g<=81?98.65f+(g-19)*(385-98.65f)/62:385+(g-81)*(493.4f-385)/23;
                    var top=Section(y,HalfWidthAt(y));
                    bool plant=g-f==1;
                    Skin(bottom,top,plant?Spandrel:0x7998aa,plant?41:3,f,g-f);
                    if(step==1){
                        for(int i=0;i<count;i++){
                            bool major=i%2==0;
                            Rib(i,bottom[i],top[i],major?.19f:.093f,major?.34f:.17f,major?Pearl:Aluminium);
                        }
                        if(plant){
                            for(int row=1;row<=3;row++){
                                for(int i=0;i<count;i++){
                                    int j=(i+1)%count;
                                    Vector3 a=Vector3.Lerp(bottom[i],top[i],row*.25f)+bays[i].normal*.048f;
                                    Vector3 b=Vector3.Lerp(bottom[j],top[j],row*.25f)+bays[j].normal*.048f;
                                    Quad(a,b,b+Vector3.up*.105f,a+Vector3.up*.105f,Aluminium,41);
                                }
                            }
                        }
                    }
                    bottom=top;
                }
                Crown(bottom);
                // Four corner-access units serve L73. Seat the lamps on the
                // projecting corner ribs, shared by both perimeter samplings.
                const float service=98.65f+(73-19)*(385-98.65f)/62;
                float half=HalfWidthAt(service);
                for(int k=0;k<4;k++)
                    m.ObstructionHead(World(bays[(2*k+1)*count/8].At(service,half,.44f)));
            }

            void Entrance(Vector3[] upper)
            {
                Loft(Section(-4,39),Section(.21f,39),Stone,42);
                var lip=new Vector3[count];
                var bend=new Vector3[count];
                var returnLip=new Vector3[count];
                var line=new Vector3[count];
                var baseLine=Section(.21f,32);
                for(int i=0;i<count;i++){
                    var bay=bays[i];
                    float lift=1-bay.corner;
                    // Corner buttresses anchor a shallow, continuously rolled
                    // canopy. The glass line stays recessed behind its edge.
                    lip[i]=bay.At(1.35f+13.2f*lift,39,7.25f*lift*lift);
                    bend[i]=bay.At(11.8f+5.6f*lift,38.52f,2.08f*lift*lift);
                    returnLip[i]=lip[i]-bay.normal*.24f-Vector3.up*.66f;
                    line[i]=bay.At(8.7f+8.4f*lift,32);
                }
                // Follow a cubic roll into the shaft. The upper tangent follows
                // its narrowing profile, the lower one pitches out over the doors.
                int courses=step==1?5:2;
                var row=lip;
                for(int k=1;k<=courses;k++){
                    var next=k==courses?upper:new Vector3[count];
                    float t=(float)k/courses,s=1-t;
                    for(int i=0;i<count;i++){
                        var control=upper[i]-Vector3.up*5.3f+bays[i].normal*.43f;
                        if(k<courses)next[i]=lip[i]*(s*s*s)+bend[i]*(3*s*s*t)+control*(3*s*t*t)+upper[i]*(t*t*t);
                        if(step>1)continue;
                        bool major=i%2==0;
                        Rib(i,row[i],next[i],major?.19f:.093f,major?.34f:.17f,major?Pearl:Aluminium);
                    }
                    Skin(row,next,0x819fae,18,(k-1)*3f/courses,3f/courses);
                    row=next;
                }
                Skin(returnLip,lip,Pearl,41);
                Skin(baseLine,line,0x8facba,panes==null?3:18,0,4,panes);
                for(int i=0;i<count;i++){
                    int j=(i+1)%count;
                    Quad(returnLip[j],returnLip[i],line[i],line[j],0xb4aba0,17);
                    if(step>1)continue;
                    if(bays[i].corner>.86f && bays[j].corner>.86f){
                        var a=returnLip[i];var b=returnLip[j];
                        Quad(V(a.x,.21f,a.z),V(b.x,.21f,b.z),b,a,Aluminium,41);
                    }
                    var bay=bays[i];
                    bool major=i%2==0;
                    // Folded aluminium baffles follow the canopy into the lobby.
                    var down=Vector3.down*(major?.27f:.13f);
                    Quad(returnLip[i],line[i],line[i]+down,returnLip[i]+down,Pearl,41);
                    for(float y=2.42f;y<Mathf.Min(line[i].y,line[j].y)-.12f;y+=2.18f){
                        var a=bay.At(y,32,.059f);var b=bays[j].At(y,32,.059f);
                        Quad(a,b,b+Vector3.up*.039f,a+Vector3.up*.039f,Steel,41);
                        Vector3 side=bay.Across(.105f),up=Vector3.up*.104f;
                        var p=a+bay.normal*.069f;
                        Quad(p-side-up,p+side-up,p+side+up,p-side+up,Pearl,41);
                    }
                    Beam(baseLine[i],line[i],major?.071f:.033f,Steel,41,4);
                    if(major){
                        var recess=bay.normal*-.85f+Vector3.down*.11f;
                        Beam(returnLip[i]+recess,line[i]+Vector3.down*.135f,.044f,0xe9be82,5,4);
                    }
                }
                if(step>1)return;
                LobbyCeiling(line);
                for(int s=0;s<4;s++){
                    int axis=s*count/4;
                    var bay=bays[axis];
                    float angle=-s*Mathf.PI*.5f;
                    Vector3 pier=bays[axis+count/8].At(0,35);
                    Drum(12,3.85f,3.3f,.21f,12,0xb1afb1,41,pier.x,pier.z);
                    Portal(bay,angle);
                }
            }

            // The glass line turns back behind a splayed, rolled metal portal.
            // Two revolving drums flank a set of narrower swing doors.
            void Portal(Bay bay,float angle)
            {
                float[] edge={10.12f,9.22f,8.93f,8.46f,7.92f};
                float[] rise={.21f,3.39f,3.98f,4.35f,4.49f};
                float[] reveal={8.57f,8.09f,7.89f,7.62f,7.31f};
                float[] arch={.21f,3.08f,3.37f,3.58f,3.64f};
                Vector3 last=Vector3.zero,back=Vector3.zero;
                for(int i=0;i<10;i++){
                    int k=i<5?i:9-i;
                    float sign=i<5?-1:1;
                    var a=bay.At(rise[k],35.22f)+bay.Across(sign*edge[k]);
                    var b=bay.At(arch[k],32.51f)+bay.Across(sign*reveal[k]);
                    if(i>0){
                        Quad(last,back,b,a,0xdedfd9,41);
                        Quad(last,a,a-bay.normal*.19f,last-bay.normal*.19f,Aluminium,41);
                        Beam(back,b,.065f,Steel,41,4);
                    }
                    last=a;back=b;
                }
                var head=bay.At(3.57f,32.67f);
                Beam(head-bay.Across(7.38f),head+bay.Across(7.38f),.046f,0xf0cea6,5,4);
                foreach(float offset in new[]{-4.55f,4.55f}){
                    var p=bay.At(0,32.44f)+bay.Across(offset);
                    Drum(16,1.66f,1.66f,3.34f,3.56f,Pearl,41,p.x,p.z);
                    Drum(16,1.59f,1.59f,.21f,.29f,Dark,41,p.x,p.z);
                    Drum(8,.13f,.13f,.29f,3.34f,Steel,41,p.x,p.z);
                    for(int leaf=0;leaf<4;leaf++){
                        Vector3 a=p+Polar(1.52f,0,angle+leaf*Mathf.PI*.5f+.37f);
                        Beam(a+Vector3.up*.29f,a+Vector3.up*3.34f,.043f,Steel,41,4);
                        if(panes!=null)panes.Face(World(p+Vector3.up*.29f),World(a+Vector3.up*.29f),
                            World(a+Vector3.up*3.34f),World(p+Vector3.up*3.34f),0x9dbec8,18);
                    }
                }
                for(int k=-5;k<=5;k++){
                    if(Mathf.Abs(k)==3)continue;
                    var p=bay.At(0,32.41f)+bay.Across(1.44f*k);
                    Box(.12f,.2f,.21f,3.62f,Pearl,41,p.x,p.z,angle);
                    if(k==0 || Mathf.Abs(k)>2)continue;
                    p+=bay.Across(-Mathf.Sign(k)*.2f)+bay.normal*.18f;
                    Box(.056f,.057f,1.11f,1.94f,Steel,41,p.x,p.z,angle);
                }
                for(int k=-2;k<=2;k++){
                    var p=bay.At(0,16.05f)+bay.Across(k*4.19f);
                    Box(2.46f,.18f,.21f,4.56f,0x6f695e,41,p.x,p.z,angle);
                    p+=bay.normal*.14f;
                    Box(2.16f,.13f,.21f,4.1f,0xa8977e,41,p.x,p.z,angle);
                    p+=bay.normal*.09f;
                    Box(.036f,.09f,.21f,4.1f,Dark,41,p.x,p.z,angle);
                    Box(1.64f,.06f,4.28f,4.41f,0xdab17d,5,p.x,p.z,angle);
                }
                foreach(float offset in new[]{-8.7f,8.7f}){
                    var p=bay.At(0,23.42f)+bay.Across(offset);
                    Box(5.7f,1.41f,.21f,1.34f,0xb09772,40,p.x,p.z,angle);
                    Box(5.94f,1.56f,1.34f,1.53f,Pale,34,p.x,p.z,angle);
                    p+=bay.normal*.72f;
                    Box(5.48f,.04f,.41f,.5f,0xd7b281,5,p.x,p.z,angle);
                }
            }

            void LobbyCeiling(Vector3[] line)
            {
                var plinth=Section(7.55f,16);
                Loft(Section(.21f,16),plinth,0xe6dbc5,42,false);
                var curves=new[]{
                    plinth,Section(11.8f,16.03f),Section(14.64f,16.65f),
                    Section(16.53f,18.33f),Section(17.49f,21.73f),line
                };
                for(int k=1;k<curves.Length;k++){
                    var a=curves[k-1];
                    var b=curves[k];
                    for(int i=0;i<count;i++){
                        int j=(i+1)%count;
                        Quad(a[i],a[j],b[j],b[i],0xbbab8f,17);
                        if(i%2!=0)continue;
                        Vector3 u=bays[i].normal*.06f-Vector3.up*.086f;
                        Beam(a[i]+u,b[i]+u,.069f,0xe6b472,5,4);
                    }
                }
            }

            void Marking(float x,float z,float width,float depth,float angle,int colour)
            {
                var p=Rect(width,depth,526.41f,x,z,angle);
                Quad(p[0],p[1],p[2],p[3],colour,42);
            }

            // The central drum rises out of the service well. The green deck
            // carries painted markings only, with no emissive perimeter.
            void RoofPlant(Vector3[] rim)
            {
                var inner=new Vector3[count];
                var well=new Vector3[count];
                var centre=V(0,520.8f,0);
                for(int i=0;i<count;i++){
                    inner[i]=rim[i]-2.06f*bays[i].normal-Vector3.up*.08f;
                    well[i]=bays[i].At(520.8f,32.35f);
                }
                float[] ducts={23.8f,25.4f,27.1f};
                for(int i=0;i<count;i++){
                    int j=(i+1)%count;
                    Quad(rim[i],rim[j],inner[j],inner[i],0xe2e4e1,41);
                    Quad(well[j],well[i],inner[i],inner[j],0x78848b,41);
                    m.Tri(World(centre),World(well[i]),World(well[j]),0x475d68,42);
                    if(step>1)continue;
                    var a=bays[i].point.normalized;
                    var b=bays[j].point.normalized;
                    foreach(float r in ducts){
                        var p=centre+a*r+Vector3.up*.44f;
                        var q=centre+b*r+Vector3.up*.44f;
                        Quad(q,p,p+a*.32f,q+b*.32f,0x94a6ae,41);
                        Quad(q+b*.32f,p+a*.32f,p+a*.32f-Vector3.up*.44f,q+b*.32f-Vector3.up*.44f,Dark,41);
                    }
                    if(i%4==0)Beam(well[i],inner[i],.14f,Steel,41,4);
                }
                int n=step==1?64:24;
                Drum(n,13.25f,13.25f,520.8f,525.95f,0xadbbbf,41);
                Drum(n,14.06f,14.06f,525.94f,526.18f,0xd2dad9,41);
                Drum(n,13.97f,13.97f,526.18f,526.36f,0x376759,42);
                foreach(float r in new[]{6.44f,11.98f}){
                    var a=Ring(n,r,526.41f);
                    var b=Ring(n,r-(r<10?.97f:.18f),526.41f);
                    for(int i=0;i<n;i++){
                        int j=(i+1)%n;
                        Quad(a[i],a[j],b[j],b[i],r<10?0xe3b142:0xe2e3cd,42);
                    }
                }
                Marking(-.89f,0,.48f,3.46f,0,White);
                Marking(.89f,0,.48f,3.46f,0,White);
                Marking(0,0,1.3f,.52f,0,White);
                if(step>1)return;
                for(int i=0;i<64;i++){
                    float angle=i*Mathf.PI/32;
                    Vector3 p=Polar(13.3f,0,angle);
                    Box(.22f,.31f,520.8f,525.96f,i%4==0?Steel:Dark,41,p.x,p.z,angle);
                    if(i%8==0){
                        var a=Polar(13.5f,521.62f,angle);
                        var b=Polar(28.5f,521.62f,angle);
                        Beam(a,b,.19f,Steel,41,4);
                    }
                    if(i%4!=0)continue;
                    var q=Polar(29.68f,0,angle);
                    Box(2.9f,6.75f,520.8f,521.92f,0x81939a,41,q.x,q.z,angle);
                    for(int k=-3;k<=3;k++){
                        var r=q+Rotate(V(0,0,k*.78f),angle);
                        Box(2.53f,.43f,521.92f,522.02f,0x4e626e,41,r.x,r.z,angle);
                    }
                }
                for(int i=0;i<4;i++){
                    float angle=(i+.5f)*Mathf.PI*.5f;
                    Vector3 p=Polar(25.175f,0,angle);
                    Box(24.15f,2.32f,522.5f,523.25f,0x697b85,41,p.x,p.z,angle);
                    for(int k=0;k<9;k++){
                        var stair=Polar(37.25f+(k+.5f)*.45f,0,angle);
                        Box(.45f,2.32f,520.8f,523.25f-(k+1)*.245f,Steel,41,stair.x,stair.z,angle);
                    }
                    foreach(int side in new[]{-1,1}){
                        var offset=Rotate(V(0,0,side*1.07f),angle);
                        Beam(Polar(13.18f,523.94f,angle)+offset,Polar(37.2f,523.94f,angle)+offset,.061f,Steel,41,4);
                        for(int k=0;k<8;k++){
                            var basePoint=Polar(13.32f+k*3.41f,520.8f,angle)+offset;
                            Beam(basePoint,basePoint+Vector3.up*3.14f,.084f,Steel,41,4);
                        }
                    }
                    if(i>1)continue;
                    for(int k=0;k<8;k++){
                        var q=Polar(6.94f+.89f*k,0,angle);
                        Marking(q.x,q.z,.54f,.96f,angle,0xd5a941);
                    }
                }
            }

            // Opaque fallback for the single-batch distant mesh. Project the
            // interior onto the middle bays only, leaving the rim unlit.
            void DistantCrown(Vector3[] sill,Vector3[] stop)
            {
                var deck=new Vector3[count];
                var top=new Vector3[count];
                for(int i=0;i<count;i++){
                    float spanY=stop[i].y-sill[i].y;
                    deck[i]=Vector3.Lerp(sill[i],stop[i],(503.2f-sill[i].y)/spanY);
                    top[i]=Vector3.Lerp(sill[i],stop[i],(519.8f-sill[i].y)/spanY);
                }
                Skin(sill,deck,0x918a7f,3,104,2);
                Skin(top,stop,0x8098a6,18);
                // The outer boundary of the projected trumpet curves through
                // the second bay to each side of the axis in the 32-bay proxy.
                float[] height={0,.18f,.46f,.68f,.87f,1};
                float[] fraction={.57f,.31f,.24f,.34f,.62f,.97f};
                for(int i=0;i<count;i++){
                    int j=(i+1)%count;
                    float span=(i%(count/4)+.5f)*4/count;
                    float distance=Mathf.Min(span,1-span);
                    if(distance<.125f)Quad(deck[i],deck[j],top[j],top[i],0x997348,5);
                    else if(distance>=.25f)Quad(deck[i],deck[j],top[j],top[i],0x7893a2,18);
                    else{
                        for(int k=1;k<height.Length;k++){
                            var a=Vector3.Lerp(deck[i],top[i],height[k-1]);
                            var b=Vector3.Lerp(deck[j],top[j],height[k-1]);
                            var c=Vector3.Lerp(deck[j],top[j],height[k]);
                            var d=Vector3.Lerp(deck[i],top[i],height[k]);
                            var u=Vector3.Lerp(a,b,span<.5f?fraction[k-1]:1-fraction[k-1]);
                            var v=Vector3.Lerp(d,c,span<.5f?fraction[k]:1-fraction[k]);
                            Quad(a,u,v,d,span<.5f?0x816039:0x7893a2,span<.5f?5:18);
                            Quad(u,b,c,v,span<.5f?0x7893a2:0x816039,span<.5f?18:5);
                        }
                    }
                    Rib(i,sill[i],stop[i],.18f,.26f,Pearl);
                    var offset=bays[i].normal*.085f;
                    for(int k=1;k<=3;k++){
                        float t=k*.25f;
                        var a=Vector3.Lerp(deck[i],deck[j],t)+offset;
                        var b=Vector3.Lerp(top[i],top[j],t)+offset;
                        var half=bays[i].Across(k==2?.11f:.045f);
                        Quad(a-half,a+half,b+half,b-half,Aluminium,41);
                    }
                }
            }

            void Crown(Vector3[] sill)
            {
                // The cable-supported skin above L104 is clear. The smaller ribs
                // stop here. Only the inside of the crown carries warm light.
                var rim=new Vector3[count];
                var stop=new Vector3[count];
                for(int i=0;i<count;i++){
                    var b=bays[i];
                    float y=521.6f+6.4f*b.corner;
                    rim[i]=b.At(y,34.5f);
                    stop[i]=rim[i]-Vector3.up*.58f-b.normal*.065f;
                }
                if(step>1)DistantCrown(sill,stop);
                else Skin(sill,stop,0x8faebb,18,104,6,panes);
                Skin(stop,rim,Pearl,41);
                RoofPlant(rim);
                // At each eighth-turn peak the 32 and 128 bay rings coincide.
                for(int k=0;k<4;k++)m.ObstructionHead(World(rim[(2*k+1)*count/8]+Vector3.up*.16f));
                if(panes==null)return;
                for(int i=0;i<count;i++){
                    int j=(i+1)%count;
                    if(i%2==0){
                        Rib(i,sill[i],stop[i],.19f,.34f,Pearl);
                    }else{
                        Beam(sill[i],stop[i],.043f,Aluminium,41,4);
                    }
                    // Horizontal blades behind the outer panes are level across bays.
                    for(float y=496.3f;y<519;y+=3.15f){
                        Vector3 a=Vector3.Lerp(sill[i],stop[i],(y-sill[i].y)/(stop[i].y-sill[i].y));
                        Vector3 b=Vector3.Lerp(sill[j],stop[j],(y-sill[j].y)/(stop[j].y-sill[j].y));
                        Quad(a,b,b-bays[j].normal*.42f,a-bays[i].normal*.42f,0x90b2bf,18);
                    }
                }

                // A shallow radial soffit hides the plant well when looking up
                // through the outer glass. Reflectors stop short of the facade.
                var edge=new Vector3[count];
                for(int i=0;i<count;i++){
                    edge[i]=Vector3.Lerp(sill[i],stop[i],(520.4f-sill[i].y)/(stop[i].y-sill[i].y));
                }
                for(int i=0;i<count;i++){
                    int j=(i+1)%count;
                    var a=bays[i].point.normalized*24.5f+Vector3.up*520.66f;
                    var b=bays[j].point.normalized*24.5f+Vector3.up*520.66f;
                    Quad(edge[j],edge[i],a,b,0xbba58d,41);
                    if(i%2!=0)continue;
                    Beam(a-Vector3.up*.13f,edge[i]-Vector3.up*.13f,.11f,Pearl,41,4);
                    Beam(a-Vector3.up*.26f,Vector3.Lerp(a,edge[i],.4f)-Vector3.up*.26f,.055f,0xedbf8a,5,4);
                }
                // L105 dining and the 503.2 m viewing floor wrap the inner trumpet.
                Loft(Section(492.95f,29.7f),Section(493.5f,29.7f),Dark,41);
                Loft(Section(497.22f,30.15f),Section(497.78f,30.15f),Stone,41);
                Loft(Section(502.55f,30.45f),Section(503.2f,30.45f),0xbab9ad,41);
                Skin(Section(493.5f,26.25f),Section(497.22f,26.25f),0x837267,3,104,1);
                Skin(Section(497.78f,26.25f),Section(502.55f,26.25f),0xa7957d,3,105,1);
                var rail=Section(503.2f,29.85f);
                for(int i=0;i<count;i++){
                    int j=(i+1)%count;
                    Beam(rail[i]+Vector3.up*1.18f,rail[j]+Vector3.up*1.18f,.065f,Steel,41,4);
                    if(i%2==0)Beam(rail[i],rail[i]+Vector3.up*1.18f,.045f,Steel,41,4);
                    if(i%4!=0)continue;
                    Vector3 a=bays[i].At(497.78f,27),b=bays[i].At(502.55f,27);
                    Beam(a,b,.145f,0xcbb79d,41,6);
                    Beam(a+bays[i].normal*.17f,b+bays[i].normal*.17f,.042f,0xfadba2,5,4);
                    Vector3 p=bays[i].At(503.2f,22);
                    Drum(8,.28f,.28f,p.y,p.y+.72f,0x756b61,41,p.x,p.z);
                    Drum(12,.89f,.89f,p.y+.72f,p.y+.84f,0xb29068,41,p.x,p.z);
                }

                // Curved low benches, consoles and recessed lighting on the
                // viewing floor. No outer ring of lights or perimeter columns.
                for(int s=0;s<4;s++){
                    var bay=bays[s*count/4];
                    float angle=-s*Mathf.PI*.5f;
                    for(int k=-2;k<=2;k++){
                        var p=bay.At(0,26.8f)+bay.Across(k*7.8f);
                        Box(5.2f,.8f,503.24f,503.58f,Dark,41,p.x,p.z,angle);
                        Box(5.47f,.99f,503.58f,503.84f,0xb79e79,40,p.x,p.z,angle);
                        p+=bay.normal*.51f;
                        Box(4.88f,.07f,503.39f,503.51f,0xcf9761,5,p.x,p.z,angle);
                    }
                    for(int k=-1;k<=1;k++){
                        var p=bay.At(0,16.35f)+bay.Across(k*6);
                        Box(5.21f,1.65f,503.2f,504.25f,0x8e7764,40,p.x,p.z,angle);
                        Box(5.5f,1.84f,504.25f,504.45f,0xd5c7b3,40,p.x,p.z,angle);
                        p+=bay.normal*.84f;
                        Box(5.06f,.07f,503.78f,504.13f,0xc08a59,5,p.x,p.z,angle);
                    }
                }
                float[] height={503.2f,505.2f,508.8f,512.1f,515.2f,517.6f,519.1f,520.45f,520.66f};
                float[] radius={14.3f,12.8f,12.05f,12.5f,13.95f,16.5f,20.4f,24.4f,24.5f};
                for(int k=1;k<height.Length;k++){
                    for(int i=0;i<count;i++){
                        int j=(i+1)%count;
                        var u=bays[i].point.normalized;
                        var v=bays[j].point.normalized;
                        Vector3 a=u*radius[k-1]+Vector3.up*height[k-1],b=v*radius[k-1]+Vector3.up*height[k-1];
                        Vector3 c=v*radius[k]+Vector3.up*height[k],d=u*radius[k]+Vector3.up*height[k];
                        int tint=k==1?0x825d3d:(i%4==0?0xa7784c:i%2==0?0xe1ae72:0xc08e55);
                        Quad(a,b,c,d,tint,5);
                        if(i%2==0)Beam(a+u*.12f,d+u*.12f,.094f,0xc6aa86,41,4);
                    }
                }
            }
        }
        void AsianCctv(){
            // Each axis leans by 6 degrees. The podium fills the NE elbow,
            // the cantilever the SW, with two opposite cells carried up
            // continuously as towers. Emit only exposed faces, including the
            // soffit at 161 m. Adjacent cells share exactly the same corners.
            const float lean=.105104f;
            Vector3 point(int x,int z,int level){
                float px=x==0?-80:x==1?-20:x==2?40:80;
                float pz=z==0?-84:z==1?-32:z==2?44:84;
                float dx=x<2?lean:-lean,dz=z<2?lean:-lean;
                // Intersect each inclined corner with the one roof plane.
                const float slope=12f/(164-468*lean);
                float h=level==0?-4:level==1?47:level==2?161:
                    (222+slope*(pz-px))/(1-slope*(dz-dx));
                return V(px+h*dx,h,pz+h*dz);
            }
            bool filled(int i,int j,int k){
                if(i<0||i>2||j<0||j>2||k<0||k>2)return false;
                return k==0?(i==2||j==2):k==1?(i==0&&j==2||i==2&&j==0):(i==0||j==0);
            }
            void face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int level){
                Quad(a,b,c,d,0x6e8391,3,a.y);
                var normal=Vector3.Cross(b-a,d-a).normalized;
                int columns=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/(far?28:14)));
                int rows=level==0?3:level==1?7:4;
                if(far)rows=(rows+1)/2;
                Vector3 grid(int x,int y){
                    float v=(float)y/rows;
                    return Vector3.Lerp(Vector3.Lerp(a,d,v),Vector3.Lerp(b,c,v),(float)x/columns);
                }
                // Strengthen the diagonals approaching the elbows, leave
                // more open diamonds through the middle of each shaft.
                for(int y=0;y<rows;y++){
                    bool edge=level==1?y==rows-1:y==0;
                    for(int x=0;x<columns;x++){
                        bool dense=edge || (!far && (y+2*x+level)%5==0);
                        float width=far?.86f:dense?.73f:.51f;
                        if(dense||(x+y)%2==0)
                            BeijingStrip(grid(x,y),grid(x+1,y+1),normal,width,0x2f404d,.18f);
                        if(dense||(x+y)%2!=0)
                            BeijingStrip(grid(x+1,y),grid(x,y+1),normal,width,0x324551,.22f);
                    }
                }
                if(!far)BeijingStrip(a,d,normal,.72f,0x43515c,.21f);
                if(level==2){
                    BeijingStrip(d,c,normal,.94f,0xb6c1c2,.19f);
                    if(!far)BeijingStrip(a,b,normal,.85f,0x35444b,.22f);
                }
            }
            for(int k=0;k<3;k++)for(int j=0;j<3;j++)for(int i=0;i<3;i++){
                if(!filled(i,j,k))continue;
                var a=point(i,j+1,k);var b=point(i+1,j+1,k);
                var c=point(i+1,j,k);var d=point(i,j,k);
                var e=point(i,j+1,k+1);var f=point(i+1,j+1,k+1);
                var g=point(i+1,j,k+1);var h=point(i,j,k+1);
                if(!filled(i,j+1,k))face(a,b,f,e,k);
                if(!filled(i+1,j,k))face(b,c,g,f,k);
                if(!filled(i,j-1,k))face(c,d,h,g,k);
                if(!filled(i-1,j,k))face(d,a,e,h,k);
                if(!filled(i,j,k+1)){
                    Quad(e,f,g,h,k==2?0x839097:0x999c99);
                    if(!far){
                        var n=Vector3.Cross(f-e,h-e).normalized;
                        for(int r=1;r<9;r++){
                            float t=r/9f;
                            BeijingStrip(Vector3.Lerp(e,f,t),Vector3.Lerp(h,g,t),n,.54f,0x626f79);
                        }
                        if(k==0)Box(15,9,47,48.6f,0x63707a,0,(e.x+g.x)*.5f,(e.z+g.z)*.5f);
                    }
                }
                if(k==2&&!filled(i,j,k-1)){
                    Quad(d,c,b,a,0x77818a,16);
                    var n=Vector3.down;
                    for(int r=0;r<3;r++){
                        float t=r/3f,u=(r+1)/3f;
                        BeijingStrip(Vector3.Lerp(a,b,t),Vector3.Lerp(d,c,u),n,.78f,0x46545c);
                        BeijingStrip(Vector3.Lerp(a,b,u),Vector3.Lerp(d,c,t),n,.78f,0x46545c);
                    }
                    if(!far&&i==0&&j==0){
                        // The public viewing gallery below the overhang.
                        for(int r=0;r<4;r++){
                            float x=d.x+9+r*10;
                            var frame=Rect(7,7,160.75f,x,d.z+12);
                            var light=Rect(6.3f,6.3f,160.68f,x,d.z+12);
                            Quad(frame[3],frame[2],frame[1],frame[0],0x384a54,16);
                            Quad(light[3],light[2],light[1],light[0],0xbba582,5);
                        }
                    }
                }
            }
        }
        void AsianIcc(){
            new HarbourICC(m,origin,yaw,glass,far).Build();
        }
        void AsianBroadcast(bool kl){
            int n=far?12:32;
            float roof=kl?336.5f:233;
            float r=kl?28:21;
            Drum(n,r*1.28f,r,-3,9,0xddd5c3);
            Drum(n,r*.52f,r*.26f,8,roof-36,0xc4c2bc);
            float y=roof-(kl?81:40);
            float[] bands=kl?new float[]{0,15,20,26,30,38,42,55,71,80,81}:new float[]{0,12,16,18,23,26,29,32,36,39,40};
            float[] radius=kl?new float[]{.26f,.82f,.96f,1,.97f,.98f,.88f,.78f,.54f,.28f,.23f}:
                new float[]{.26f,.52f,.79f,.83f,.99f,1,1,.88f,.76f,.72f,.8f};
            for(int k=1;k<bands.Length;k++){
                bool glazed=k==4 || k==6 || k==8;
                Drum(n,r*radius[k-1],r*radius[k],y+bands[k-1],y+bands[k],
                    glazed?0x638297:k==5?0xf4cd8c:0xcececa,glazed?3:k==5?5:0);
            }
            if(!far)for(int i=0;i<n;i++){
                float a=i*2*Mathf.PI/n;
                for(int k=1;k<bands.Length;k++)
                    Beam(Polar(r*radius[k-1],y+bands[k-1],a),Polar(r*radius[k],y+bands[k],a),.19f,0xe7ded1,0,4);
            }
            Drum(n,r*.31f,r*.18f,roof,roof+15,Dark,16);
            for(int i=0;i<10;i++){
                float b=roof+15,delta=(l.Height-b)/10;
                float end=i==9?l.Height-.54f:b+delta*(i+1);
                Drum(far?6:12,3.8f-i*.33f,3.47f-i*.33f,b+delta*i,end,
                    i%2==1?0xc54738:White);
            }
            MastLantern(l.Height,.5f);
        }
        void AsianGate(){
            int stone=0xc99d70;
            for(int s=-1;s<=1;s+=2){
                Box(8.3f,14,-2,18,stone,15,s*10.15f);
                Box(9.2f,15,-2,3,0xaf7455,15,s*10.15f);
                Box(9,15,16.8f,18,0xe4bb87,15,s*10.15f);
                if(!far)for(int j=-1;j<=1;j+=2){
                    for(int k=0;k<2;k++)Box(.78f,.55f,3,29,Pale,15,s*(7.4f+k*5.4f),j*7);
                    Box(5,.3f,6,14,0xbb8962,15,s*10,j*7);
                    Box(4,.33f,5,5.19f,0xffc174,5,s*10,j*7);
                }
            }
            int n=far?8:24;
            for(int side=-1;side<=1;side+=2)
                Box(8.3f,14,18,28,stone,15,10.15f*side);
            for(int i=0;i<n;i++){
                float a=Mathf.PI*i/n,b=Mathf.PI*(i+1)/n;
                Vector3 arc(float t,float z)=>V(Mathf.Cos(t)*6,18+Mathf.Sin(t)*6,z);
                foreach(int s in new[]{-1,1}){
                    var x=arc(a,7*s);var z=arc(b,7*s);
                    if(s<0)Quad(x,z,V(z.x,28,z.z),V(x.x,28,x.z),stone,15);
                    else Quad(z,x,V(x.x,28,x.z),V(z.x,28,z.z),stone,15);
                    Beam(x,z,.28f,Pale,0,4);
                }
                Quad(arc(a,-7),arc(b,-7),arc(b,7),arc(a,7),0x89654b);
            }
            Box(31,15,28,29,0xb67f51,15);Box(28,13,29,35,stone,15);
            Box(30,14,35,36,Pale,15);Box(24,12,36,38,stone,15);
            Drum(16,5,5,38,40,0xad7c5b);Drum(16,5,6,40,42,stone);
        }
        void AsianLotus(){
            int n=far?4:10,cols=far?2:6;
            for(int k=0;k<9;k++){
                float a=k*Mathf.PI*2/9;
                var p=Polar(33,.1f,a);
                Drum(16,11,11,-1,.25f,0x609da2,9,p.x,p.z);
                for(int layer=0;layer<3;layer++){
                    Vector3 petal(int j,int u){
                        float t=(float)j/n,s=2f*u/cols-1;
                        float bow=j==n?0:Mathf.Sin(t*Mathf.PI);
                        float radius=layer==0?24-19*t+4*bow:layer==1?26-4*t+5*bow:38-14*t;
                        float y=layer==0?34.27f*t:layer==1?24*t:14*t+2*bow;
                        float width=Mathf.Pow(1-t,.58f)*(.72f+.49f*bow);
                        float radial=radius+(1-s*s)*bow*3;
                        return Polar(radial,y-Mathf.Abs(s)*bow*2.8f,a+s*.45f*width+(layer==1?.349066f:0));
                    }
                    for(int j=0;j<n;j++){
                        for(int c=0;c<cols;c++){
                            int tint=c<cols/2?0xf6f3e9:0xdbdfe1;
                            // All columns share one tip, including the edge rib.
                            if(j+1==n)m.Tri(World(petal(j,c)),World(petal(n,0)),World(petal(j,c+1)),tint);
                            else Quad(petal(j,c),petal(j+1,c),petal(j+1,c+1),petal(j,c+1),tint);
                        }
                        if(!far)Beam(petal(j,0),petal(j+1,0),.095f,0xffdba4,5,3);
                    }
                }
                var q=Polar(21,0,a);
                Box(2,12,.31f,.5f,Pale,15,q.x,q.z,a+Mathf.PI*.5f);
            }
            Drum(18,18,14,-1,12,Dark,3);Drum(18,6,5,26,32,0x99b4c5,16);
        }
        void AsianCocoon(){
            // Three glazed student lounges interrupt the white diagrid. Two
            // near rows share a three-storey belt and one distant mesh bay.
            int n=far?24:48,steps=far?1:2,rows=17*steps;
            int wing=n/3,first=5*wing/8,last=7*wing/8;
            Vector3[] shell(int k){
                float t=(float)k/rows;
                float r=12+17*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*t)),.59f);
                return Ring(n,r,204*t,0,.83f);
            }
            // Fold each white face across its middle glazing joint. Keep
            // the two crossing strips at different depths above the glass.
            void Truss(Vector3 a,Vector3 mid,Vector3 b,bool over){
                float span=(b-a).magnitude/(b.y-a.y);
                float half=(far?.51f:.32f)*Mathf.Min(1.75f,span);
                float stand=over?.245f:.145f;
                // At distance use the combined colour of glass and steel
                // to soften the contrast of subpixel members.
                int ink=far?(over?0xb7c7d0:0xabbdc7):(over?0xf8f7f1:0xe0e6e9);
                Vector3 Normal(Vector3 p)=>V(p.x,0,p.z/(.83f*.83f)).normalized;
                var na=Normal(a);var qa=Vector3.Cross(Vector3.up,na)*half;
                void Half(Vector3 p,Vector3 q){
                    var nb=Normal(q);var qb=Vector3.Cross(Vector3.up,nb)*half;
                    // At distance a shallow folded strip meets the shell
                    // at each end. The near fitting has recessed returns.
                    var u=p+na*(far && p.y==a.y?0:stand);
                    var v=q+nb*(far && q.y==b.y?0:stand);
                    Quad(u-qa,u+qa,v+qb,v-qb,ink);
                    if(!far){
                        var low=p-na*.06f;var high=q-nb*.06f;
                        Quad(low-qa,u-qa,v-qb,high-qb,0x9daab4);
                        Quad(u+qa,low+qa,high+qb,v+qb,0xbfcbd1);
                    }
                    na=nb;qa=qb;
                }
                Half(a,mid);Half(mid,b);
            }
            var prev=shell(0);
            Drum(n,15,12,-2,0,Dark);
            for(int i=1;i<=rows;i++){
                var next=shell(i);
                int belt=(i-1)/steps;
                bool lounge=belt>=1 && belt<=13;
                if(!far){
                    // Set the occupied floor back from the breakable skin.
                    var inside=new Vector3[n];var above=new Vector3[n];
                    for(int j=0;j<n;j++){
                        inside[j]=V(prev[j].x*.947f,prev[j].y,prev[j].z*.947f);
                        above[j]=V(next[j].x*.947f,next[j].y,next[j].z*.947f);
                    }
                    Loft(inside,above,0x526778,4,false,prev[0].y);
                    if((i&1)==0 && i<rows)for(int j=0;j<n;j++){
                        int k=(j+1)%n;
                        Quad(above[j],next[j],next[k],above[k],0x75848b);
                    }
                }
                for(int j=0;j<n;j++){
                    int k=(j+1)%n,slot=j%wing;
                    bool bay=lounge && slot>=first && slot<last;
                    if(far && !bay){
                        Quad(prev[j],prev[k],next[k],next[j],0x7d9bad,4,prev[0].y);
                    }else if(far){
                        var p=Vector3.Lerp(prev[j],next[j],.06f);
                        var q=Vector3.Lerp(prev[k],next[k],.06f);
                        Quad(prev[j],prev[k],q,p,0xa4b4bc);
                        Quad(p,q,next[k],next[j],0x6b8fa4,4,p.y);
                    }else{
                        var p=Vector3.Lerp(prev[j],next[j],.069f);
                        var q=Vector3.Lerp(prev[k],next[k],.069f);
                        Quad(prev[j],prev[k],q,p,bay && (i&1)==1?0xbecad0:0x435965);
                        GlassQuad(p,q,next[k],next[j],bay?0x6994ad:0x607f96);
                        if(bay){
                            Beam((prev[j]+next[j])*.5f,(prev[k]+next[k])*.5f,.048f,0x9eacb5,0,4);
                            Beam((prev[j]+prev[k])*.5f,(next[j]+next[k])*.5f,.054f,0xb1c2c9,0,4);
                        }
                        if((i&1)==0 && i<rows)
                            Beam(next[j],next[k],bay?.15f:.092f,0xb9ccd3,0,4);
                    }
                    if(slot==0)Beam(prev[j],next[j],.48f,far?0xcdd6d9:Pale,0,far?4:6);
                    else if(lounge && (slot==first || slot==last))
                        Beam(prev[j],next[j],far?.3f:.23f,far?0xb7c6ce:0xd5dfe4,0,4);
                    else if(!far && bay)Beam(prev[j],next[j],.081f,0xc1cdd5,0,4);

                    // Taper the lounge opening back into the lattice above
                    // and below, meeting the central mullion at the point.
                    if(bay && slot==first && (i==steps+1 || i==14*steps)){
                        int centre=j+(last-first)/2;
                        bool top=belt==13;
                        for(int side=-1;side<=1;side+=2){
                            int edge=centre+side*(last-first)/2;
                            var a=prev[top?edge:centre];var b=next[top?centre:edge];
                            int cross=(centre+edge)/2;
                            var join=far?(a+b)*.5f:(prev[cross]+next[cross])*.5f;
                            Truss(a,join,b,side>0);
                        }
                    }
                    // A full cell spans two mesh facets. Distant cells are
                    // twice as wide and tall, with no fine intermediate bars.
                    if((slot&1)!=(first&1) || bay)continue;
                    int finish=(j+2)%n;
                    var middle=(prev[k]+next[k])*.5f;
                    Truss(prev[j],middle,next[finish],true);
                    Truss(prev[finish],middle,next[j],false);
                }
                prev=next;
            }
            Drum(n,12.22f,12,202.7f,204,0xe5e0ce,0,0,0,.83f);
            Drum(n,10.3f,10.3f,204,204.13f,0x555e63,0,0,0,.83f);
            for(int j=0;j<3;j++){
                var p=prev[j*n/3];
                Drum(far?6:12,.43f,.29f,p.y-.24f,p.y+.30f,0xa6b2bd,0,p.x,p.z);
                CrestBeacon(p+Vector3.up*.30f,.52f,3);
            }
        }
        void AsianMonas(){
            Box(80,80,-3,3,0xccc9c0,15);
            Box(45,45,3,9,Dark,3);
            Loft(Rect(43,43,9),Rect(49,49,14),White);
            Loft(Rect(49,49,14),Rect(64,64,17),Pale);
            Box(65,65,17,17.8f,White);
            Loft(Rect(18.3f,18.3f,17.8f),Rect(8.9f,8.9f,111),0xeae6d9);
            Loft(Rect(9,9,111),Rect(17,17,114),Pale);
            Box(17,17,114,117,Dark,16);Box(18,18,117,117.6f,White,5);
            Drum(14,4,2.7f,117.6f,120,Gold);
            for(int k=0;k<(far?4:11);k++){
                float a=k*2.39996f;
                var p=Polar(2.18f,0,a);
                var ring=Ring(6,1.5f,119,0,1,p.x,p.z);
                for(int j=1;j<=4;j++){
                    float f=j*.25f;
                    var q=Polar(2.5f*(1-f),119+(13-k%4)*f,a+f*2);
                    var next=Ring(6,1.8f*(1-f)+.025f,q.y,0,1,q.x+f,q.z);
                    Loft(ring,next,k%2==0?0xf2aa2d:0xefc864,k%3==0?5:0,j==4);
                    ring=next;
                }
            }
        }
        void AsianBitexco(){
            int n=far?12:32,levels=far?8:25;
            Vector3[] section(float t){
                float r=23+7*Mathf.Sin(t*3.14f)-12*t*t*t;
                var points=Ring(n,r,262.5f*t,0,.78f,8*t*t);
                for(int j=0;j<n;j++){
                    var p=points[j];
                    p.y-=Mathf.Pow(t,7)*(19-p.x)*1.5f;
                    points[j]=p;
                }
                return points;
            }
            Drum(n,26,23,-4,0,Steel);
            var last=section(0);
            for(int i=1;i<=levels;i++){
                var next=section((float)i/levels);
                Loft(last,next,0x7899ae,3,i==levels,last[0].y);
                if(!far)for(int j=0;j<n;j++){
                    int u=(j+1)%n;
                    Beam(last[j],next[j],.18f,Steel,0,4);
                    Beam(next[j],next[u],.18f,0xb8ccd2,0,4);
                }
                last=next;
            }
            // The first vertex is the uphill end of the sloping roof seam.
            CrestBeacon(last[0]+Vector3.right*.09f,.52f);
            Drum(n,7,16,185,190,Dark,0,-25);
            Drum(n,16,16,190,191,0x525754,0,-25);
            for(int i=0;i<n;i++)
                Beam(V(-25,0,0)+Polar(12,191.1f,i*2*Mathf.PI/n),
                     V(-25,0,0)+Polar(12,191.1f,(i+1)*2*Mathf.PI/n),.28f,White,0,4);
            Box(1,9,191.1f,191.18f,White,0,-28);Box(1,9,191.1f,191.18f,White,0,-22);
            Box(6,1,191.1f,191.16f,White,0,-25);
            for(int i=0;i<8;i++){
                var p=Polar(15.7f,0,i*Mathf.PI/4);
                Drum(5,.35f,.35f,191,191.35f,0xff6d32,5,p.x-25,p.z);
            }
        }
        void AsianMinaret(){
            float[] h={-2,29,44.4f,56.5f,64.6f,72.5f};
            float[] r={7.2f,5.1f,4,3.2f,2.4f,1.5f};
            for(int k=0;k<5;k++){
                int n=far?16:48;
                var a=Ring(n,r[k],h[k]);var b=Ring(n,r[k+1],h[k+1]-1);
                if(k<3)for(int j=1;j<n;j+=2){
                    a[j]+=Polar(.41f,0,-2*Mathf.PI*j/n);b[j]+=Polar(.35f,0,-2*Mathf.PI*j/n);
                }
                Loft(a,b,k<3?0xb4704c:k==3?0xe6d3b5:0xb77453,15);
                if(!far)for(int i=1;i<4;i++){
                    float t=i*.22f,y=Mathf.Lerp(h[k],h[k+1],t),w=Mathf.Lerp(r[k],r[k+1],t)+.46f;
                    Drum(32,w,w,y-.41f,y,0x804a31);
                }
                float v=r[k+1],e=h[k+1];
                Drum(n,v,v+1.22f,e-1.3f,e-.5f,0xa06241);
                Drum(n,v+1.22f,v+1.22f,e-.5f,e,0xe4c49a,15);
                if(!far)for(int i=0;i<15;i++){
                    var p=Polar(v+1.22f,0,2*Mathf.PI*i/15);
                    Drum(4,.10f,.10f,e-.52f,e-.17f,0xffbf83,5,p.x,p.z);
                }
            }
        }
        void AsianPrayer(){
            int n=far?24:60;
            for(int k=0;k<3;k++){
                float r=43-6*k,h=1.57f*(k+1);
                Drum(n,r,r,k==0?-2:h-1.58f,h,White,15);
                Drum(n,r+.25f,r+.25f,h-.27f,h,Pale);
                if(!far)for(int i=0;i<n;i++){
                    if(i%15==0)continue;
                    float a=i*2*Mathf.PI/n;
                    var p=Polar(r-.28f,h,a);
                    Beam(p,p+Vector3.up*.95f,.14f,White,0,4);
                    if((i+1)%15!=0)Beam(p+Vector3.up*.82f,Polar(r-.28f,h+.82f,a+2*Mathf.PI/n),.099f,White,0,4);
                }
            }
            for(int k=0;k<3;k++){
                float lo=k==0?4.71f:10+7*k,hi=14+7*k,r=12-k*2.5f;
                Drum(n,r,r,lo,hi,0x813127);
                Drum(n,r+1,r+1,hi-.94f,hi,0x31706e);
                for(int i=0;i<(far?12:24);i++){
                    float a=i*Mathf.PI/(far?6:12);
                    var p=Polar(r+.06f,lo,a);
                    Beam(p,Polar(r+.06f,hi,a),.32f,0xb43b2a,0,6);
                    if(!far){
                        float angle=Mathf.PI/12;
                        Quad(Polar(r,lo+.91f,a+.06f),Polar(r,lo+.91f,a+angle-.06f),
                            Polar(r,hi-1.3f,a+angle-.06f),Polar(r,hi-1.3f,a+.06f),0xdda253,i%3==0?5:0);
                    }
                }
                float width=r+3;
                Drum(n,width,width,hi,hi+.36f,0xd8a13e);
                Drum(n,width,width*.76f,hi+.36f,hi+1.21f,0x164368);
                Drum(n,width*.76f,k==2?.63f:r-2.1f,hi+1.21f,k==2?35.7f:hi+3.8f,0x21496e);
                if(!far)for(int i=0;i<n;i++){
                    float a=i*Mathf.PI*2/n;
                    var p=Polar(width*.76f,hi+1.21f,a);
                    Beam(Polar(width,hi+.36f,a),p,.081f,0x2c6392,0,3);
                    Beam(p,Polar(k==2?.63f:r-2.1f,k==2?35.7f:hi+3.8f,a),.068f,0x2c6392,0,3);
                }
            }
            Drum(12,.89f,.63f,35.4f,36.5f,Gold);
            Ball(0,36.86f,0,.82f,.83f,Gold,0,6);
            Drum(12,.35f,.12f,37.35f,38,Gold,5);
        }
    }
}
