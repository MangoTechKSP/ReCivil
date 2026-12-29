using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // OSM ways 1136937509 and 532818902, © OpenStreetMap contributors,
        // ODbL 1.0. This union is wider than a signed centimetre pair.
        // Store decimetres and expand them when constructing the two plans.
        internal static SurveyMark MallParcel(Mark mark,bool frontage=false) {
            // Keep traffic clear of the arcades and canopy posts.
            // The boundary includes a kerb margin beyond the outer columns.
            if(frontage)return MallSurvey(mark,new short[]{
                    -2746,-1195,-2785,-1153,-3473,-180,-3529,-161,-3756,176,-3639,249,-3653,320,-3586,419,
                    -3501,416,-3432,467,-3468,520,-3336,618,-3292,565,-3382,694,-2712,1194,-2616,1067,
                    -2436,1179,-2454,1211,-2331,1299,-2263,1264,-2046,1420,-2062,1461,-1880,1535,-1796,1325,
                    -1542,1352,-1544,1410,-1043,1459,-1057,1606,-938,1750,-768,1751,-688,1853,-679,1897,
                    -634,1919,-633,1955,-307,1955,-306,1919,-255,1888,-252,1811,-189,1827,-69,1716,
                    -63,1636,-22,1640,-7,1618,-39,1549,207,1570,186,1824,343,1838,332,1983,
                    644,2008,655,1887,698,1877,997,1902,989,1998,1076,2006,1070,2124,1481,2132,
                    1491,2010,1630,2023,1633,2040,1816,2039,2132,2067,2137,2037,2208,2037,2259,1435,
                    2978,1496,2983,1449,3365,1497,3392,1638,3405,1645,3677,1511,3681,1405,3713,1409,
                    3726,1394,3463,429,3246,410,3258,267,3306,270,3322,70,3201,50,3169,-41,
                    3045,-110,2907,-87,2833,-8,2786,-11,2811,-41,2905,-978,2527,-1713,2454,-1720,
                    2457,-1752,468,-1942,436,-1950,439,-1986,402,-1991,163,-2013,147,-1972,-2232,-2198,
                    -2233,-2181,-2281,-2183,-2298,-1697,-2670,-1142,
                },new int[]{
                    99,1,2,5,3,4,8,6,7,9,10,11,15,13,14,16,17,18,20,21,22,
                    24,25,26,29,27,28,30,31,32,35,33,34,35,36,37,37,38,39,40,41,42,
                    44,45,46,49,47,48,51,52,53,53,54,55,57,58,59,59,60,61,61,62,63,
                    63,64,65,66,67,68,66,69,70,70,71,72,66,73,74,75,76,77,78,79,80,
                    80,81,82,83,84,85,85,86,87,87,88,89,90,91,92,92,93,94,94,95,96,
                    96,97,98,1,99,0,3,5,2,6,8,5,9,11,12,13,15,12,16,18,19,
                    23,20,22,27,29,26,37,32,35,33,35,32,37,39,40,40,42,43,47,49,46,
                    56,53,55,63,57,59,59,61,63,69,66,68,73,70,72,75,77,78,78,80,82,
                    83,85,87,90,92,94,94,96,98,8,2,5,2,8,9,23,16,19,20,23,19,
                    32,37,30,37,40,43,46,49,44,53,56,51,57,63,56,73,66,70,82,75,78,
                    74,82,83,83,87,89,89,90,94,24,98,99,12,2,9,16,23,15,98,24,94,
                    30,37,29,44,49,50,51,56,63,66,74,65,82,74,75,43,89,94,2,12,99,
                    15,99,12,43,29,37,44,50,51,65,74,63,44,83,89,15,23,99,29,43,26,
                    44,51,63,83,63,74,24,99,23,94,26,43,83,44,63,26,94,24,89,43,44,
                });
            return MallSurvey(mark,new short[]{
                    2774,-56,2866,-971,2503,-1677,-2244,-2155,-2260,-1685,-2660,-1088,-2737,-1143,-3422,-186,
                    -3300,-123,-3333,-76,-3436,-153,-3505,-129,-3704,164,-3597,231,-3613,312,-3566,380,
                    -3427,376,-3449,408,-3380,457,-3416,511,-3343,565,-3305,510,-3239,556,-3330,686,
                    -2719,1141,-2625,1016,-2384,1166,-2404,1200,-2328,1254,-2262,1218,-1998,1407,-2013,1440,
                    -1900,1486,-1821,1284,-1503,1318,-1505,1376,-1001,1425,-1018,1594,-920,1712,-749,1713,
                    -665,1821,-465,1837,-356,1744,-200,1785,-106,1698,-98,1594,-58,1598,-101,1506,
                    248,1535,227,1790,384,1803,372,1948,610,1967,619,1856,695,1839,1038,1867,
                    1030,1964,1117,1971,1108,2087,1446,2093,1459,1939,1674,1957,1670,2002,2173,1999,
                    2224,1394,2944,1455,2948,1408,3183,1428,3398,1464,3422,1594,3640,1487,3644,1363,
                    3679,1367,3433,465,3205,445,3223,226,3271,230,3281,102,3172,84,3138,-15,
                    3038,-70,2926,-52,2849,31,2711,23,
                },new int[]{
                    83,1,2,2,3,4,8,6,7,9,10,11,11,12,13,13,14,15,16,17,18,
                    21,19,20,25,23,24,26,27,28,30,31,32,34,35,36,39,37,38,39,40,41,
                    42,43,44,45,46,47,48,49,50,53,51,52,55,56,57,57,58,59,61,62,63,
                    64,65,66,68,69,70,71,72,73,75,76,77,78,79,80,78,81,82,1,83,0,
                    34,4,5,6,8,5,9,11,13,13,15,16,19,21,18,23,25,22,26,28,29,
                    30,32,33,37,39,36,39,41,42,42,44,45,51,53,50,60,57,59,61,63,64,
                    71,68,70,67,71,73,75,77,78,81,78,80,47,2,4,9,13,16,16,18,21,
                    33,26,29,29,30,33,47,39,42,42,45,47,50,53,48,57,60,55,60,61,64,
                    71,67,68,82,75,78,74,82,83,9,22,8,21,9,16,9,21,22,26,33,25,
                    5,33,34,39,47,36,48,53,54,55,60,64,74,67,73,82,74,75,25,8,22,
                    5,25,33,48,2,47,48,54,55,67,74,66,4,34,36,8,25,5,83,48,64,
                    48,55,64,66,74,64,4,36,47,2,48,83,83,64,74,
                });
        }
        static SurveyMark MallSurvey(Mark mark,short[] vertices,int[] triangles){
            var plan=new SurveyMark(mark.Id,mark.Name,"Dubai",mark.Lat,mark.Lon,mark.Radius,mark.Height,3,
                Skin.Office,0,0,0,0,vertices,triangles);
            for(int i=0;i<plan.Plan.Length;i++)plan.Plan[i]*=10;
            return plan;
        }

        sealed class EmiratesMall:Form {
            const int Sand=0xd2b18b,Cream=0xefd8b1,Terra=0xb47659,Amber=0xffbd69,
                Pane=0x416470,Ice=0x98dfff,Frame=0x475259,Clad=0xc2c6c5;
            readonly bool near;
            // Construction axes are east and north of 25.118,55.200.
            public EmiratesMall(Batch b,Vector3 p,bool far):base(b,p-V(56,0,6.2f)){near=!far;}
            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 H(Vector3 a,float h)=>V(a.x,h,a.z);
            static Vector3 Left(Vector3 a)=>P(-a.z,a.x);
            static Vector3 Dir(float a)=>P(Mathf.Cos(a),Mathf.Sin(a));
            static readonly Vector3 Up=Vector3.up;
            void Strip(Vector3 a,Vector3 b,float lo,float hi,int colour,int style){
                Quad(H(b,lo),H(a,lo),H(a,hi),H(b,hi),colour,style);
            }
            void Block(Vector3 a,Vector3 b,float depth,float lo,float hi,int col,int style=42) {
                var c=(a+b)*.5f;
                Box((b-a).magnitude,depth,lo,hi,col,style,c.x,c.z,Mathf.Atan2(b.z-a.z,b.x-a.x));
            }
            public void Build(SurveyMark lot) {
                // The podium uses the very same concave outline as the road mask.
                var ring=lot.Plan;
                Vector3 Roof(int j)=>V(ring[j].x+56,19.5f,ring[j].y+6.2f);
                for(int i=0;i<ring.Length;i++){
                    var a=Roof(i);var b=Roof((i+1)%ring.Length);
                    // Leave the west ramp group, east car park and north
                    // pedestrian landing open at their mapped elevations.
                    if(i==3)ReceivingBay(a,b,.27f,21,5.70f);
                    else if(i==0)ReceivingBay(a,b,65,80,5.70f);
                    else if(i==49)ReceivingBay(a,b,1.6f,9,5.68f);
                    else Quad(H(a,-4),H(b,-4),b,a,Sand,34);
                    if(near){
                        var n=Left((b-a).normalized)*.16f;
                        Quad(H(a+n,16.8f),H(b+n,16.8f),H(b+n,18.5f),H(a+n,18.5f),Terra,42);
                    }
                }
                var t=lot.Cap;
                for(int j=0;j<t.Length;j+=3)m.Tri(World(Roof(t[j])),World(Roof(t[j+1])),World(Roof(t[j+2])),0xbeb8aa,43);
                Ski();
                Parking();
                Galleria();
                Hotel();
                // Public arrival on the south face. The upper arches are smaller
                // and have twice the cadence of the ground floor arcade.
                var a0=P(-163,-208.8f);var d=Dir(.095f);
                Arcade(a0,d,19,12.3f,true);
                Arcade(a0+d*265,d,16,12.3f,true);
                Portal(a0+d*249.4f,d,29,29);
                Arcade(P(-284,-15),Dir(-.952f),9,12,true);
                Arcade(P(-169,128),Dir(3.77f),10,11,true);
                Portal(P(9,193),P(-1,0),36,31);
                Arcade(P(265,208),Dir(3.23f),6,10,false);
            }
            void ReceivingBay(Vector3 a,Vector3 b,float start,float end,float y){
                var t=(b-a).normalized;var n=Left(t);
                var p=a+t*start;var q=a+t*end;
                var r=p-n*4.6f;var s=q-n*4.6f;
                Quad(H(a,-4),H(p,-4),p,a,Sand,34);
                Quad(H(q,-4),H(b,-4),b,q,Sand,34);
                Quad(H(p,-4),H(q,-4),H(q,y),H(p,y),Sand,34);
                Quad(H(p,12),H(q,12),q,p,Sand,34);
                Quad(H(r,y),H(s,y),H(s,12),H(r,12),Frame,44);
                Quad(H(p,y),H(r,y),H(r,12),H(p,12),Sand,43);
                Quad(H(s,y),H(q,y),H(q,12),H(s,12),Sand,43);
                Quad(H(p,12),H(r,12),H(s,12),H(q,12),Dark,43);
                Quad(H(p+n,y),H(q+n,y),H(s,y),H(r,y),0x737675,43);
                if(near)Beam(H(r+n,11.6f),H(s+n,11.6f),.17f,Amber,5,4);
            }
            // Elliptical crown and separate rounded soffit. One station frame
            // is shared across each bend so neither skin can split at the knee.
            struct Section {
                public Vector3 c,n;
                public float width,h,depth;
                public Section(float x,float z,float angle,float half,float y,float top,float bottom){
                    c=V(x,y,z);n=Left(Dir(angle));width=half;h=top;depth=bottom;
                }
                public Vector3 At(float a){
                    float s=Mathf.Sin(a);
                    return c+n*(width*Mathf.Cos(a))+Up*(s>0?h*s:depth*s);
                }
            }
            void Ski(){
                var s=new[]{
                    new Section(-240,3,-.95f,39,24,11,9),
                    new Section(-212,-37,-.95f,41,30,12,10),
                    new Section(-180,-81,-.88f,39,39,13,12),
                    new Section(-160,-110,-.59f,36,45,13,13),
                    new Section(-143,-126,-.30f,34,48,13,13),
                    new Section(-121,-133,.015f,32,50,13,13),
                    new Section(-81,-130,.095f,31,51,13,13),
                    new Section(28,-119.6f,.095f,30,70,15,14),
                    new Section(39,-118.55f,.095f,29,71,14,13),
                    new Section(43,-118.17f,.095f,23,71,11,10)
                };
                int n=near?28:12;
                for(int i=0;i<s.Length;i++){
                    var k=s[i];
                    for(int j=0;j<n;j++){
                        float a=2*Mathf.PI*j/n,b=2*Mathf.PI*(j+1)/n;
                        var p=k.At(a);var q=k.At(b);
                        if(i==0)m.Tri(World(k.c),World(p),World(q),Clad,42);
                        else {
                            var h=s[i-1];
                            Quad(h.At(a),p,q,h.At(b),j>=n/2?0xa7aaab:Clad,42);
                            if(i==s.Length-1)m.Tri(World(k.c),World(q),World(p),Clad,42);
                        }
                    }
                    if(i==0)continue;
                    var v=s[i-1];
                    foreach(int side in new[]{-1,1}){
                        var a=v.c+v.n*((v.width+.23f)*side);
                        var b=k.c+k.n*((k.width+.23f)*side);
                        if(side<0){var tmp=a;a=b;b=tmp;}
                        Quad(a-Up*.63f,b-Up*.63f,b+Up*.63f,a+Up*.63f,Ice,5);
                        if(near)Beam(a+Up*.9f,b+Up*.9f,.29f,Frame,41,4);
                    }
                }
                var last=s[s.Length-1];
                var end=last.c+Dir(.095f)*.16f;
                Quad(end+last.n*23-Up*.63f,end-last.n*23-Up*.63f,end-last.n*23+Up*.63f,end+last.n*23+Up*.63f,Ice,5);
                // A solid transfer core stands under the change of direction.
                Box(66,64,19,23,0xa4adae,42,-226,-18,-.95f);
                Block(P(-244,7),P(-180,-82),54,19,25,0xaeb2af,40);
                Block(P(-207,-43),P(-170,-98),48,19,33,0x959892,42);
                Box(42,39,19,41,0x988779,43,-151,-115,-.44f);
                Box(49,37,19,33,0xb0a99b,43,-183,-77,-.9f);
                var t=Dir(.095f);var u=Left(t);
                Vector3 Spine(float x)=>s[6].c+t*x+Up*(.174f*x);
                foreach(float station in new[]{0f,102f}){
                    var a=Spine(station);
                    for(int r=-1;r<=1;r+=2){
                        var p=a+u*(r*22);
                        Box(5.4f,5.8f,19,a.y-16,Cream,43,p.x,p.z,.095f);
                        if(near)Box(6.7f,7,19.4f,21.7f,Terra,43,p.x,p.z,.095f);
                    }
                    Box(8,50,a.y-16.4f,a.y-12.3f,0xa59b8d,43,a.x,a.z,.095f);
                    if(near)Quad(a-t*4-u*25-Up*16.4f,a+t*4-u*25-Up*16.4f,a+t*4+u*25-Up*16.4f,a-t*4+u*25-Up*16.4f,0x756e65,43);
                }
                for(int r=-1;r<=1;r+=2){
                    Vector3 Chord(float x,float y)=>Spine(x)+u*(r*16)+Up*y;
                    Beam(Chord(-1,-16),Chord(109,-16),.65f,Frame,41,4);
                    if(!near)continue;
                    Beam(Chord(-1,-11),Chord(109,-11),.72f,Frame,41,4);
                    for(int j=0;j<18;j++){
                        float x=6*j;
                        Beam(Chord(x,j%2==0?-16:-11),Chord(x+6,j%2==0?-11:-16),.35f,Frame,41,4);
                        if(r>0 && j%2==0)Beam(Chord(x,-15),Chord(x,-15)-u*32,.45f,Frame,41,4);
                    }
                }
            }


            void Parking(){
                if(!near)return;
                // Cross aisles interrupt the parking rows beneath the high span.
                var t=Dir(.095f);var n=Left(t);
                var a=P(-151,-191);
                for(int row=0;row<8;row++){
                    for(int k=0;k<4;k++){
                        var p=a+t*(k*59)+n*(row*16);
                        if((k==0 && row>0) || (k==1 && row>5) || (k>=2 && row>=6))continue;
                        var q=p+t*47;
                        Quad(p+Up*19.53f,p+n*10.6f+Up*19.53f,q+n*10.6f+Up*19.53f,q+Up*19.53f,0x868789,43);
                        for(int j=0;j<18;j++){
                            var f=p+t*(j*2.75f)+Up*19.58f;
                            Quad(f,f+n*10.6f,f+n*10.6f+t*.12f,f+t*.12f,White,42);
                        }
                        Block(p+n*5.3f,q+n*5.3f,.32f,19.56f,19.77f,Cream,43);
                    }
                }
                for(int j=0;j<10;j++){
                    var p=a+t*(j*24)+n*9;
                    Box(.28f,.28f,19.5f,25,Steel,41,p.x,p.z,.095f);
                    Block(p-t*.95f,p+t*.95f,.44f,24.82f,25.1f,Amber,5);
                }
                for(int j=0;j<6;j++){
                    var p=P(84,-172)+t*(j*38);
                    Block(p,p+t*34,.55f,19.5f,20.4f,Cream,34);
                }
            }
            void Galleria(){
                // Two intersecting retail streets, a glazed oval and a second
                // rotunda. The south-east car park has paired solar shade roofs.
                var t=Dir(.095f);var n=Left(t);var c=P(0,69);
                Box(393,114,19,25,0xcdbba5,35,69,78,.095f);
                Box(126,64,19,23,0xd2c1ae,35,335,108,.095f);
                Box(110,63,19,25,0xcdbba5,35,-105,37,.095f);
                Vault(c-t*151,t,130,10,25,9);
                Vault(c+t*22,t,237,10,25,9);
                Vault(c-n*100,n,49,8,20,7);
                Dome(P(0,54),22,46,25,22);
                Dome(P(17,-54),22,22,20,14);
                Dome(P(270,92),13,13,23,12);
                for(int k=0;k<8;k++){
                    var a=P(89,-169)+t*(k*25);
                    if(k==0)a+=n*3;
                    var b=a+n*136;
                    Block(a,b,19,22.7f,23.15f,0x40505b,40);
                    if(!near)continue;
                    for(int j=0;j<=4;j++){
                        var r=a+n*(3+32*j);
                        Box(1,1,19.4f,22.8f,Steel,41,r.x,r.z,.095f);
                        Block(r-t*9.5f,r+t*9.5f,.32f,23.16f,23.29f,Steel,41);
                    }
                    Block(a,b,.55f,23.16f,23.29f,Steel,41);
                }
                if(!near)return;
                // Plant rooms sit in banks on either side of the arcade roof.
                for(int k=-3;k<8;k++)for(int j=-1;j<=1;j+=2){
                    if(k==0 || (j<0 && k<=-2))continue;
                    var x=c+t*(k*32)+n*(j*33);
                    Box(24,12,24.7f,28,0xbcb2a2,40,x.x,x.z,.095f);
                    Box(25,13,28,28.7f,0xe1dbcd,42,x.x,x.z,.095f);
                    for(int i=-1;i<=1;i++){
                        var y=x+t*(7*i);
                        Drum(8,2.5f,2.5f,28.6f,29.3f,Frame,41,y.x,y.z);
                    }
                }
            }
            void Vault(Vector3 a,Vector3 t,float len,float w,float baseY,float h){
                int count=near?12:6;
                Vector3 At(float u,float v)=>a+t*u+Left(t)*(Mathf.Cos(v)*w)+Up*(baseY+Mathf.Sin(v)*h);
                for(int k=0;k<count;k++){
                    float x=Mathf.PI*k/count,y=Mathf.PI*(k+1)/count;
                    var p=At(0,x);var q=At(0,y);var r=At(len,y);var s=At(len,x);
                    Quad(p,s,r,q,Pane,48);
                    m.Tri(World(H(a,baseY)),World(p),World(q),Pane,48);
                    m.Tri(World(H(a+t*len,baseY)),World(r),World(s),Pane,48);
                    if(!near)continue;
                    for(int j=0;j<=len/11;j++)Beam(At(j*11,x),At(j*11,y),.23f,Steel,41,4);
                }
            }
            void Dome(Vector3 c,float rx,float rz,float baseY,float h){
                int count=near?24:12,rows=near?7:4;
                Vector3 At(int i,int j){
                    float a=2*Mathf.PI*i/count,b=1.45f*j/rows;
                    return c+P(rx*Mathf.Cos(a),rz*Mathf.Sin(a))*Mathf.Cos(b)+Up*(baseY+Mathf.Sin(b)*h);
                }
                Drum(count,rx+.9f,rx+.9f,baseY-1,baseY+.18f,Cream,42,c.x,c.z,rz/rx);
                for(int i=0;i<count;i++){
                    for(int j=0;j<rows;j++){
                        var p=At(i,j);var q=At(i,j+1);var r=At(i+1,j+1);var s=At(i+1,j);
                        Quad(p,q,r,s,Pane,48);
                        if(!near)continue;
                        Beam(p,q,.26f,Cream,41,4);
                        if(j%2==0)Beam(p,s,.18f,j==0?Amber:Steel,j==0?5:41,4);
                    }
                    m.Tri(World(H(c,baseY+h)),World(At(i+1,rows)),World(At(i,rows)),Gold,39);
                }
            }
            void Hotel(){
                // Kempinski's two perpendicular room wings, corner lanterns,
                // projecting cornices and the entrance rotunda to the west.
                var t=Dir(.633f);var n=Left(t);
                var a=P(-258,59);var b=a+t*69;var d=b-n*53;
                Block(a,b,24,19,62,0xddb795,1);
                Block(b,d,23,19,51,0xe7c29e,1);
                Block(a+t*40,b+t*20,30,19,73,0xe8c7a4,1);
                Block(P(142,178),P(209,184),29,19,66,0xc18c69,2);
                Block(P(139,178),P(212,185),31,61,62,Cream,34);
                Block(P(139,178),P(212,185),32,65,66,Cream,34);
                Block(P(137,178),P(214,185),34,19,26,Sand,34);
                Block(P(-266,55),P(-205,99),39,19,27,Cream,34);
                foreach(var x in new[]{a,b+t*9,d,P(185,183)}){
                    float h=x.x>0?70:x.x<-230?66:x.z<71?55:76;
                    float theta=x.x>0?.095f:.633f;
                    Box(21,21,19,h,0xe1bc97,1,x.x,x.z,theta);
                    Box(22,22,h-2,h,0xeed0a6,42,x.x,x.z,theta);
                    Box(13,13,h,h+4,Pane,44,x.x,x.z,theta);
                    Loft(Rect(16,16,h+4,x.x,x.z,theta),Rect(5,5,h+6,x.x,x.z,theta),0xbb764c,39);
                    if(!near)continue;
                    for(int k=0;k<4;k++){
                        var p=x+Dir(theta+.7854f+1.5708f*k)*9;
                        Box(1.35f,1.35f,h,h+4.2f,Cream,34,p.x,p.z,theta);
                    }
                    Box(22.1f,22.1f,h-1.7f,h-1.25f,Amber,5,x.x,x.z,theta);
                }
                Drum(near?20:12,14,14,19,34,Pane,47,-287,31);
                Drum(near?20:12,15,14,34,35,Cream,34,-287,31);
                Dome(P(-287,31),10,10,35,4);
                if(!near)return;
                foreach(float h in new[]{25f,50,60}){
                    Block(a,b,25,h,h+1.3f,Cream,34);
                    if(h<51)Block(b,d,24,h,h+1.3f,Cream,34);
                }
                for(int side=-1;side<=1;side+=2){
                    for(int i=1;i<=6;i++){
                        var pier=b-n*(i*7)+t*(side*11.5f);
                        Box(1.07f,1.7f,20,51,Cream,34,pier.x,pier.z,.633f);
                    }
                    for(int i=0;i<=5;i++){
                        var pier=P(143,178)+Dir(.095f)*(i*13)+Left(Dir(.095f))*(side*14.5f);
                        Box(1.37f,1.7f,24,65,Sand,34,pier.x,pier.z,.095f);
                    }
                }
                for(int i=0;i<=8;i++){
                    var p=a+t*(i*8.4f)+n*12;
                    Box(1.4f,1.7f,20,62,Cream,34,p.x,p.z,.633f);
                }
            }
            void Arch(Vector3 p,Vector3 t,float r,float bottom,float spring,float rise,bool large){
                var n=-Left(t);
                float rim=large?1.1f:.41f;
                int count=large?16:6;
                var mid=H(p,spring);
                Strip(p-t*r,p+t*r,bottom,spring,Pane,47);
                for(int i=0;i<count;i++){
                    float a=Mathf.PI*i/count,b=Mathf.PI*(i+1)/count;
                    Vector3 C(float k,float f)=>mid+t*((r+f)*Mathf.Cos(k))+Up*((rise+f)*Mathf.Sin(k));
                    var x=C(a,0);var y=C(b,0);
                    m.Tri(World(mid),World(y),World(x),Pane,48);
                    Quad(y+n*.25f,C(b,rim)+n*.25f,C(a,rim)+n*.25f,x+n*.25f,Cream,34);
                    if(!large && rise>3)Quad(y+n*.3f,C(b,.15f)+n*.3f,C(a,.15f)+n*.3f,x+n*.3f,Amber,5);
                    if(large && near)Beam(x+n*.44f,y+n*.44f,.18f,Amber,5,4);
                }
                if(!near)return;
                for(int k=-1;k<=1;k+=2){
                    var foot=p+t*(k*(r+rim*.5f))+n*.22f;
                    Strip(foot-t*rim*.5f,foot+t*rim*.5f,bottom,spring,Cream,34);
                }
            }
            void Arcade(Vector3 p,Vector3 t,int bays,float spacing,bool upper){
                var q=p+t*(bays*spacing);var n=-Left(t);
                Block(p-n*2,q-n*2,4,-3,19.9f,Terra,35);
                Strip(p+n*.18f,q+n*.18f,10.8f,11.55f,Cream,34);
                Strip(p+n*.71f,q+n*.71f,11.46f,11.73f,Amber,5);
                Strip(p+n*.72f,q+n*.72f,4.4f,4.62f,Amber,5);
                Strip(p+n*.23f,q+n*.23f,18.75f,19.25f,Amber,5);
                if(!near){
                    Strip(p+n*.13f,q+n*.13f,1,9,Pane,47);
                    Strip(p+n*.13f,q+n*.13f,12,17,Pane,44);
                    return;
                }
                for(int k=0;k<bays;k++){
                    var a=p+t*((k+.5f)*spacing)+n*.38f;
                    Arch(a,t,spacing*.41f,.3f,6.5f,3.74f,false);
                    if(upper)for(int j=-1;j<=1;j+=2)Arch(a+t*(j*.25f*spacing),t,spacing*.188f,12,15.4f,2.3f,false);
                    var b=a-t*(spacing*.5f);
                    Block(b-t*.5f,b+t*.5f,1,-1,18.6f,Sand,34);
                }
            }
            void Portal(Vector3 p,Vector3 t,float w,float h){
                var n=-Left(t);var edge=t*(w*.5f);
                Block(p-edge-n*5,p+edge-n*5,11,-3,h,Sand,34);
                Block(p-edge-n*5,p+edge-n*5,12,h,h+.81f,Cream,42);
                Block(p-edge*.87f,p+edge*.87f,2,3,h-2,Terra,35);
                Arch(p+n*1.32f,t,w*.31f,0,h*.44f,h*.39f,true);
                Block(p-edge*.7f+n*2,p+edge*.7f+n*2,5.7f,6,6.8f,Frame,41);
                Strip(p-edge*.7f+n*4.91f,p+edge*.7f+n*4.91f,6.21f,6.67f,Amber,5);
                if(!near)return;
                for(int j=-1;j<=1;j+=2){
                    var x=p+edge*(.82f*j);
                    Block(x-t,x+t,2.7f,-2,h-1,Cream,34);
                    var b=p+edge*(.62f*j)+n*3.8f;
                    Block(b-t*.4f,b+t*.4f,1,-1,6,Gold,41);
                }
                // Abstract stepped gate in a circular setting above the canopy.
                var centre=H(p+n*1.87f,h*.56f);
                Vector3 Crest(float a)=>centre+(t*Mathf.Cos(a)+Up*Mathf.Sin(a))*4;
                for(int i=0;i<20;i++)Beam(Crest(i*.3141593f),Crest((i+1)*.3141593f),.2f,Amber,5,4);
                for(int k=-1;k<=1;k++){
                    var v=centre+t*(k*1.33f);
                    Beam(v-Up*2,v+Up*(k==0?2.7f:1.5f),.46f,Amber,5,4);
                }
            }
        }
    }
}
