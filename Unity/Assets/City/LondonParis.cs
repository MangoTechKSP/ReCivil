using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] LondonParisSet={
            new Mark("Fenchurch20","20 Fenchurch Street",51.51128,-.08353,35,160.1f,-12),
            new Mark("Leadenhall122","The Leadenhall Building",51.513794,-.082281,34,224,-6),
            new Mark("LloydsLondon","Lloyd’s Building",51.513060,-.082361,35,95.1f,-6),
            // Power Station Road. OSM way 4965216, contributors under ODbL 1.0.
            new SurveyMark("Battersea","Battersea Power Station","London",51.48178,-0.14455,110,103,16,Skin.Brick,0,0,0,15,
                new short[]{-6606,7791,-4109,7238,-3861,8349,-2144,7954,-1881,9066,-722,8798,433,8519,307,7989,2806,7477,2928,8034,5837,7392,5582,6236,6800,5957,6817,6036,7785,5835,7764,5737,9041,5448,8044,885,8064,741,7470,-2190,7136,-3925,6378,-7393,6268,-7375,6206,-7649,4997,-7389,4607,-9168,1638,-8514,1532,-9004,-796,-8503,-554,-7381,-2963,-6797,-3225,-7898,-5603,-7375,-5324,-6251,-6991,-5864,-6645,-4295,-7760,-4013,-7664,-3556,-9066,-3238,-7909,1827},new byte[]{1,2,3,3,4,5,5,6,7,8,9,10,12,13,14,15,16,17,17,18,19,22,20,21,22,23,24,24,25,26,26,27,28,33,31,32,33,34,35,35,36,37,37,38,39,39,0,1,3,5,7,8,10,11,12,14,15,8,17,19,24,20,22,29,26,28,31,33,30,35,37,39,7,1,3,29,7,8,17,12,15,29,20,24,26,29,24,30,33,35,1,7,39,17,8,11,17,11,12,20,29,19,39,30,35,7,30,39,7,29,30,29,8,19}),
            new Mark("Orsay","Musée d’Orsay",48.859972,2.326527,86,32,-20),
            new Mark("NotreDameParis","Notre-Dame de Paris",48.853000,2.349800,68,96,67),
            new Mark("PantheonParis","Panthéon, Paris",48.846198,2.346105,58,82,77)
        };
        bool BuildLondonParis(){
            switch(l.Id){
                case "Fenchurch20":LPTower();break;
                case "Leadenhall122":LPWedge();break;
                case "LloydsLondon":LPExchange();break;
                case "Orsay":LPStation();break;
                case "NotreDameParis":LPCathedral();break;
                case "PantheonParis":LPDome();break;
                default:return false;
            }
            return true;
        }
        const int LPStone=0xd5c7ad,LPLead=0x586470,LPTint=0x456878,LPShadow=0x373d47;

        void LPTower(){
            Box(39,32,-3,12,LPShadow,3);
            // Two outward-curving curtain walls with the southern overhang
            // carried through into the garden. The fins turn over its crown.
            Vector3 Rib(float u,float t,int s){
                float swell=t*t*(2-t);
                return V(u*(21+9*swell),7+141*t,s*(17+6*swell+2*(1-u*u))-3*swell);
            }
            int n=far?6:22,k=far?5:14;
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<k;j++){
                    float a=(float)j/k,b=(j+1f)/k;
                    for(int i=0;i<n;i++){
                        float u=s*(2f*i/n-1),v=s*(2f*(i+1)/n-1);
                        Quad(Rib(u,a,s),Rib(v,a,s),Rib(v,b,s),Rib(u,b,s),0x74909b,4);
                        if(!far)Beam(Rib(u,a,s),Rib(u,b,s),.22f,White,0,4);
                    }
                    Quad(Rib(s,a,s),Rib(s,a,-s),Rib(s,b,-s),Rib(s,b,s),0xafbfc3,3);
                    if(!far)for(int i=0;i<=10;i++){
                        float t=i*.1f;
                        Beam(Vector3.Lerp(Rib(s,a,s),Rib(s,a,-s),t),
                             Vector3.Lerp(Rib(s,b,s),Rib(s,b,-s),t),.44f,White,0,4);
                    }
                }
                if(!far)for(int j=-4;j<=4;j++)Drum(8,.8f,.61f,-2,8,Steel,0,j*4.7f,s*16);
            }
            Vector3 Roof(float u,float a)=>V(30*u,148+12.1f*Mathf.Sin(a),-3+(25-2*u*u)*Mathf.Cos(a));
            int steps=far?4:12;
            for(int i=0;i<steps;i++){
                float a=Mathf.PI*i/steps,b=Mathf.PI*(i+1)/steps;
                for(int j=0;j<n;j++){
                    float u=2f*j/n-1,v=2f*(j+1)/n-1;
                    Quad(Roof(u,a),Roof(v,a),Roof(v,b),Roof(u,b),LPTint,18);
                    if(!far)Beam(Roof(u,a),Roof(u,b),.225f,White,0,4);
                }
                for(int s=-1;s<=1;s+=2){
                    var p=Roof(s,a);var q=Roof(s,b);
                    m.Tri(World(V(30*s,148,-3)),World(s>0?q:p),World(s>0?p:q),Steel);
                }
            }
        }

        void LPWedge(){
            // The south wall recedes toward a straight northern service spine.
            float Front(float h)=>-29+.196f*h;
            Box(38,10,-3,221,LPLead,4,0,24);
            Loft(Rect(47,19-Front(19),19,0,(19+Front(19))/2),
                 Rect(47,19-Front(224),224,0,(19+Front(224))/2),0x577582,3);
            for(int s=-1;s<=1;s+=2){
                float x=24*s;
                Beam(V(x,-2,Front(-2)),V(x,223,Front(223)),.85f,Steel);
                Beam(V(x,-2,19),V(x,223,19),.85f,Steel);
                for(int j=0;j<7;j++){
                    float h=j*32,k=h+31;
                    var a=V(x,h,Front(h));var b=V(x,k,19);
                    Beam(a,b,.69f,White);Beam(V(x,h,19),V(x,k,Front(k)),.68f,White);
                    Beam(a,V(x,h,19),.59f,Steel);
                    Beam(a,V(0,k,Front(k)),.56f,Steel);
                    Beam(V(0,h,Front(h)),V(x,k,Front(k)),.56f,Steel);
                    if(!far){
                        Beam(V(x,k,Front(k)),V(-x,k,Front(k)),.37f,Steel);
                        for(int f=1;f<8;f++){
                            float y=h+4*f;
                            if(y<20)continue;
                            Box(.5f,19-Front(y),y,y+.35f,Steel,0,x,(19+Front(y))/2);
                        }
                    }
                }
            }
            if(far)return;
            for(int j=-4;j<=4;j++){
                float x=j*4.1f;
                Box(1.28f,1.3f,0,220,0xe2ae31,0,x,29.22f);
                Box(2.39f,1.8f,31+j*4,39+j*4,LPShadow,18,x,30);
                Beam(V(x,19,Front(19)),V(x,223,Front(223)),.115f,Steel,0,4);
            }
            for(int j=0;j<7;j++)Box(39,1.6f,28+32*j,29+32*j,Steel,0,0,29);
            Box(47,43,18,19,0x8598a0,0,0,-3);
        }

        void LPExchange(){
            Box(36,48,-3,58,LPShadow,4);
            for(int i=0;i<14;i++){
                float y=i*4.08f+1;
                Box(37.6f,49.6f,y,y+.58f,Steel);
            }
            // Exposed services alternate with the three larger circulation towers.
            for(int j=0;j<6;j++){
                int side=j<3?-1:1;
                float x=side*21,z=(j%3-1)*19,h=88-j*5.8f;
                bool stair=j%2==0;
                Box(8,10,-3,h-4,Steel,15,x,z);
                Drum(far?7:14,3.2f,3.2f,-3,h,stair?0x8b989e:LPTint,stair?0:3,x+side*4,z);
                Drum(8,3.5f,2.7f,h-1,h,White,0,x+side*4,z);
                Beam(V(x,h-5,z),V(x,h+6.86f,z),.24f,Dark);
                Box(1,12,h+6.38f,h+7.1f,0xd4b04b,0,x,z+2);
                if(far)continue;
                for(int k=0;k<3;k++){
                    float p=z+4.8f-k*.67f;
                    Beam(V(x+side*5,0,p),V(x+side*5,h-7,p),.3f,White,0,6);
                    Beam(V(x+side*5,h-7,p),V(x,h-3,p),.32f,Steel);
                }
                for(float y=2;y<h-4;y+=4.08f){
                    if(stair)Drum(12,3.38f,3.38f,y,y+.51f,White,0,x+side*4,z);
                    else Box(8.5f,10.45f,y,y+.47f,White,0,x,z);
                }
            }
            for(int j=0;j<12;j++){
                float a=Mathf.PI*j/12,b=Mathf.PI*(j+1)/12;
                Vector3 Point(float t,float z)=>V(12*Mathf.Cos(t),58+10*Mathf.Sin(t),z);
                Quad(Point(a,-22),Point(b,-22),Point(b,22),Point(a,22),Glass,18);
                if(!far)for(int t=-3;t<=3;t++)Beam(Point(a,7*t),Point(b,7*t),.2f,White,0,4);
                for(int s=-1;s<=1;s+=2)
                    m.Tri(World(V(0,58,s*22)),World(Point(s>0?a:b,s*22)),World(Point(s>0?b:a,s*22)),Glass,18);
            }
        }

        void LPWindow(float x,float y,float z,float r,bool clock){
            int n=far?12:36;
            var centre=V(x,y,z);
            Vector3 Pt(int i,float scale)=>centre+V(Mathf.Cos(i*2*Mathf.PI/n),Mathf.Sin(i*2*Mathf.PI/n),0)*scale*r;
            for(int i=0;i<n;i++){
                m.Tri(World(centre),World(Pt(i,1)),World(Pt(i+1,1)),clock?LPShadow:LPTint);
                if(far)continue;
                Beam(Pt(i,1),Pt(i+1,1),.22f,LPStone);
                Beam(Pt(i,.76f),Pt(i+1,.76f),.09f,clock?Gold:White);
                if(i%3==0)Beam(Pt(i,.93f),Pt(i,clock?.78f:.04f),.102f,clock?Gold:Pale);
            }
            if(clock && !far){
                var c=centre+Vector3.forward*.15f;
                Beam(c,c+V(-2.2f,1.34f,0),.12f,White);
                Beam(c,c+V(1.3f,2.88f,0),.1f,White);
            }
        }

        void LPStation(){
            Box(158,56,-3,19,LPStone,1);
            int n=far?10:24;
            Vector3 Arch(float a,float x)=>V(x,19+13*Mathf.Sin(a),20*Mathf.Cos(a));
            for(int i=0;i<n;i++){
                float a=Mathf.PI*i/n,b=Mathf.PI*(i+1)/n;
                Quad(Arch(a,-69),Arch(a,69),Arch(b,69),Arch(b,-69),i%4==0?LPLead:Glass,18);
                for(int s=-1;s<=1;s+=2)
                    m.Tri(World(V(69*s,19,0)),World(Arch(s>0?b:a,69*s)),World(Arch(s>0?a:b,69*s)),LPLead);
                if(!far)for(int j=-9;j<=9;j++)Beam(Arch(a,j*7.55f),Arch(b,j*7.55f),.157f,White,0,4);
            }
            for(int s=-1;s<=1;s+=2){
                float x=55*s;
                Box(20,11,15,28,LPStone,0,x,24);
                Loft(Rect(21,12,28,x,24),Rect(17,7,31,x,24),LPLead);
                LPWindow(x,22.1f,29.65f,4.2f,true);
                Box(11,55,18,24,LPStone,2,s*75);
                Loft(Rect(12,56,24,s*75),Rect(7,53,28,s*75),LPLead);
            }
            if(far)return;
            for(int i=-11;i<=11;i++){
                float x=i*6;
                Box(4.3f,.31f,1,13,LPTint,18,x,28.25f);
                Box(.96f,.91f,0,18,White,0,x+3,28.38f);
                for(int j=0;j<8;j++){
                    float a=Mathf.PI*j/8,b=Mathf.PI*(j+1)/8;
                    Beam(V(x+2.3f*Mathf.Cos(a),13+3*Mathf.Sin(a),28.46f),
                         V(x+2.3f*Mathf.Cos(b),13+3*Mathf.Sin(b),28.46f),.22f,LPStone);
                }
            }
            Box(143,1.6f,17.5f,18.36f,Pale,0,0,28.41f);
        }
        // Build the reveal as a folded stone ribbon. The glass and central
        // mullion sit behind the outer arris on any wall orientation.
        void LPLancet(Vector3 basePoint,Vector3 outwards,float r,float h,bool bell){
            var across=V(outwards.z,0,-outwards.x);
            Vector3 P(float x,float y,float depth)=>basePoint+across*x+Vector3.up*y+outwards*depth;
            int tint=bell?0x303039:0x3b5367;
            float rise=1.68f*r, spring=h-rise;
            Quad(P(-r,0,0),P(r,0,0),P(r,spring,0),P(-r,spring,0),tint);
            int n=far?2:6;
            // A pair of arcs meeting at a cusp.
            Vector3 Tip(int i,float extra,float d){
                float u=i*2f/n-1;
                return P(u*(r+extra),spring+(rise+extra)*(1-.56f*Mathf.Abs(u)-.44f*u*u),d);
            }
            for(int i=0;i<n;i++){
                var a=Tip(i,0,0);var b=Tip(i+1,0,0);
                m.Tri(World(P(0,spring-.01f,0)),World(b),World(a),tint);
                if(far)continue;
                Quad(a,b,Tip(i+1,.17f,.34f),Tip(i,.17f,.34f),Pale);
                if(bell)Beam(Tip(i,.17f,.34f),Tip(i+1,.17f,.34f),.12f,White,0,4);
            }
            if(far)return;
            for(int side=-1;side<=1;side+=2){
                float x=side*r;
                if(side>0)Quad(P(x,0,0),P(x+.17f,0,.34f),P(x+.17f,spring,.34f),P(x,spring,0),LPStone);
                else Quad(P(x-.17f,0,.34f),P(x,0,0),P(x,spring,0),P(x-.17f,spring,.34f),LPStone);
                Beam(P(x,.01f,.29f),P(x,spring,.29f),.15f,Pale,0,4);
                Beam(P(0,spring-.52f*r,.11f),P(x*.8f,spring+.41f*r,.11f),.084f,Pale,0,4);
            }
            Beam(P(0,0,.11f),P(0,spring-.47f*r,.11f),.115f,Pale,0,4);
            if(bell){
                for(int i=1;i<8;i++){
                    float y=spring*i/8;
                    Quad(P(-r,y,.055f),P(r,y,.055f),P(r,y+.27f,.018f),P(-r,y+.27f,.018f),LPLead);
                }
            }else{
                Beam(P(-r,spring*.54f,.08f),P(r,spring*.54f,.08f),.07f,Steel,0,4);
            }
        }

        void LPApse(){
            var centre=V(0,0,-41);
            // Radiating chapels and stepped, double-tier flying buttresses.
            for(int j=0;j<9;j++){
                float a=-(j+.5f)*Mathf.PI/9;
                var ray=Polar(1,0,a);
                var p=centre+ray*17;
                Drum(6,3.18f,3.18f,-2,12,LPStone,0,p.x,p.z);
                Drum(6,3.33f,.26f,12,16.2f,LPLead,0,p.x,p.z);
                LPLancet(centre+ray*10.09f+Vector3.up*20,ray,1.22f,12,false);
                if(!far)LPLancet(centre+ray*20.23f+Vector3.up*2,ray,1.26f,9,false);
                if(j==8)continue;
                Vector3 Wall(float r,float y)=>centre+Polar(r,y,-(j+1)*Mathf.PI/9);
                var foot=Wall(22,0);
                Drum(6,1.13f,.95f,-1,18,LPStone,0,foot.x,foot.z);
                Beam(Wall(22,16),Wall(10,31),.71f,Pale,0,5);
                if(far)continue;
                Beam(Wall(22,14),Wall(13,23),.43f,LPStone,0,4);
                Drum(6,1.23f,.08f,18,23,Pale,0,foot.x,foot.z);
                Beam(Wall(11,35),Wall(.17f,46),.16f,Steel,0,4);
            }
        }

        void LPCathedral(){
            Box(38,102,-3,16,LPStone,15,0,10);
            Box(18,102,16,35,LPStone,15,0,10);
            Loft(Rect(20,101,35,0,10),Rect(.22f,101,46,0,10),LPLead);
            Box(48,17,-3,35,LPStone,15,0,-8);
            Loft(Rect(49,19,35,0,-8),Rect(49,.25f,46,0,-8),LPLead);
            Drum(16,19,19,-3,17,LPStone,15,0,-41);
            Drum(16,10,10,17,35,LPStone,15,0,-41);
            Drum(16,11,.17f,35,46,LPLead,0,0,-41);
            LPApse();
            Box(43,14,-3,45,LPStone,15,0,56);
            LPWindow(0,30,63.35f,5.3f,false);
            for(int j=-1;j<=1;j++){
                Box(8,.7f,0,9,LPShadow,0,13*j,63.1f);
                Loft(Rect(8,.7f,9,13*j,63.1f),Rect(.2f,.7f,16,13*j,63.1f),LPShadow);
                if(!far)for(int s=-1;s<=1;s+=2)for(int step=0;step<4;step++){
                    float x=13*j+(4.2f+step*.38f)*s;
                    Box(.32f,1.6f,.1f,9,White,0,x,63);
                    Beam(V(x,9,63.68f),V(13*j,16+step*.48f,63.68f),.24f,Pale);
                }
            }
            for(int s=-1;s<=1;s+=2){
                float x=s*14;
                Box(14.5f,17,44,68,LPStone,15,x,55);
                Box(15.4f,18,67.3f,69,Pale,0,x,55);
                Box(15.3f,17.7f,45,46,Pale,0,x,55);
                for(int k=-1;k<=1;k+=2){
                    LPLancet(V(x+k*3,47,63.59f),V(0,0,1),2.02f,19,true);
                    LPLancet(V(x+k*3,47,46.41f),V(0,0,-1),2.02f,19,true);
                    for(int side=-1;side<=1;side+=2)
                        LPLancet(V(x+side*7.34f,47,55+k*3.55f),V(side,0,0),2.17f,19,true);
                    if(far)continue;
                    for(int side=-1;side<=1;side+=2){
                        float u=x+side*6.94f,z=55+k*8.19f;
                        Box(1.45f,1.6f,43.8f,67.7f,LPStone,0,u,z);
                        Drum(6,.89f,.73f,65.6f,69.7f,Pale,0,u,z);
                        Drum(6,.77f,.07f,69.7f,72.6f,LPStone,0,u,z);
                    }
                    for(int i=-3;i<=3;i++){
                        Box(.46f,.53f,68.8f,69.6f,Pale,0,x+i*2,55+k*8.71f);
                        Box(.53f,.46f,68.8f,69.6f,Pale,0,x+k*7.39f,55+i*2.28f);
                    }
                    LPLancet(V(s*21.61f,23,56+k*3.23f),V(s,0,0),2.04f,14,false);
                }
                if(!far){
                    Box(15.6f,18.2f,66.4f,66.84f,LPStone,0,x,55);
                    Box(1.16f,15,20,21,Pale,0,s*21.55f,56);
                    Box(.96f,15,37,37.84f,Pale,0,s*21.55f,56);
                    for(int j=-2;j<=2;j++)
                        LPLancet(V(s*24.08f,18,-8+j*3.17f),V(s,0,0),1.16f,14,false);
                }
                for(int j=0;j<13;j++){
                    float z=45-j*7;
                    if(Mathf.Abs(z+8)<10)continue;
                    Box(2.2f,1.85f,-2,20,LPStone,0,24*s,z);
                    Beam(V(24*s,16,z),V(9*s,30,z),.83f,Pale);
                    if(far)continue;
                    Drum(6,1.3f,.08f,20,26,Pale,0,24*s,z);
                    Beam(V(24*s,13,z),V(15*s,25,z),.49f,LPStone);
                    float bay=z-3.5f;
                    if(Mathf.Abs(bay+8)>10){
                        LPLancet(V(9.08f*s,19,bay),V(s,0,0),1.92f,14,false);
                        LPLancet(V(19.08f*s,2,bay),V(s,0,0),1.78f,11,false);
                    }
                }
            }
            if(!far)for(int j=-13;j<=13;j++){
                Drum(7,.36f,.36f,37.6f,44,Pale,0,j*1.56f,63.55f);
                Drum(6,.31f,.13f,17,20,White,0,j*1.56f,63.51f);
            }
            Box(44,1.9f,20,21,Pale,0,0,63);
            if(!far)for(int j=0;j<8;j++){
                float a=j*Mathf.PI/4;
                var root=V(0,0,-8);
                Beam(root+Polar(5,42,a),root+Polar(3.5f,61,a),.18f,Steel,0,4);
                Beam(root+Polar(4,61,a),root+Polar(.21f,94,a),.15f,Steel,0,4);
                var cap=root+Polar(4.45f,59,a);
                Drum(5,.55f,.06f,56,66,LPLead,0,cap.x,cap.z);
            }
            Drum(8,5,3.5f,42,61,LPLead,0,0,-8);
            Drum(8,4,.21f,61,94,LPLead,0,0,-8);
            Drum(6,.19f,.14f,93,96,Gold,0,0,-8);
            Box(1.7f,.18f,95,95.25f,Gold,0,0,-8);
        }

        void LPDome(){
            Box(41,85,-3,25,LPStone,15,0,-6);
            Box(82,37,-3,25,LPStone,15);
            Loft(Rect(42,87,25,0,-6),Rect(35,81,30,0,-6),LPLead);
            Loft(Rect(83,38,25),Rect(78,32,30),LPLead);
            Box(43,19,-2,3,Pale,0,0,40);
            for(int i=0;i<11;i++)Box(41,.69f,-2,2.9f-i*.26f,LPStone,0,0,49.7f+i*.66f);
            for(int i=0;i<22;i++){
                float x=i<12?(i-5.5f)*3.56f:(i-16.5f)*3.9f,z=i<12?47:40;
                Drum(far?6:14,1,.87f,3,23,White,0,x,z);
                if(!far){
                    Box(2.5f,2.5f,22,23,LPStone,0,x,z);
                    Drum(12,1.2f,1.03f,3,3.89f,LPStone,0,x,z);
                    for(int k=0;k<8;k++){
                        var p=Polar(.96f,4,k*Mathf.PI/4);
                        Beam(V(x+p.x,4,z+p.z),V(x+p.x*.89f,22,z+p.z*.89f),.07f,Pale,0,4);
                    }
                }
            }
            // Recessed side panels, engaged pilasters and a projecting entablature.
            for(int side=-1;side<=1;side+=2){
                Box(1.35f,38,22.2f,23.2f,Pale,0,41*side);
                Box(1.6f,38.5f,24.35f,25.1f,White,0,41*side);
                for(int i=-3;i<=3;i++){
                    float z=i*5;
                    Box(.7f,1.45f,2,22.2f,White,0,side*41.24f,z);
                    if(far || i==3)continue;
                    Box(.94f,1.93f,20.85f,22.12f,Pale,0,side*41.32f,z);
                    Box(.21f,2.86f,5,17,0x9f9381,0,side*41.04f,z+2.5f);
                    Box(.33f,2.39f,5.37f,16.64f,LPStone,0,side*41.12f,z+2.5f);
                    Box(.51f,3.05f,17,17.47f,White,0,side*41.22f,z+2.5f);
                }
                if(far)continue;
                for(int j=0;j<6;j++){
                    float z=-46+j*4.86f;
                    Box(1.32f,1.32f,2,23,Pale,0,20.51f*side,z);
                    Box(1.8f,1.86f,21.55f,23,White,0,20.54f*side,z);
                }
            }
            Box(43,17,23,26,LPStone,0,0,41);
            Loft(Rect(44,18,26,0,41),Rect(.13f,18,34,0,41),Pale);
            int n=far?16:40;
            Drum(n,20,19,29,36,LPStone);
            Drum(n,14,14,36,51,LPStone,1);
            for(int j=0;j<32;j++){
                var p=Polar(16,0,j*Mathf.PI/16);
                Drum(far?5:10,.85f,.72f,36,51,White,0,p.x,p.z);
                if(!far)Drum(9,1.06f,1.06f,49.96f,51,Pale,0,p.x,p.z);
            }
            Drum(n,18,18,51,53,Pale);
            Drum(n,14,14,53,56,LPStone,1);
            for(int j=0;j<8;j++){
                float a=j*.169f,b=a+.169f;
                Drum(n,14*Mathf.Cos(a),14*Mathf.Cos(b),56+18*Mathf.Sin(a),56+18*Mathf.Sin(b),LPLead);
                if(!far)for(int k=0;k<16;k++)
                    Beam(Polar(14*Mathf.Cos(a),56+18*Mathf.Sin(a),k*Mathf.PI/8),
                         Polar(14*Mathf.Cos(b),56+18*Mathf.Sin(b),k*Mathf.PI/8),.16f,Steel);
            }
            Drum(12,3.33f,3,73,78,LPStone,2);Drum(12,3.6f,.24f,78,80,LPLead);
            Box(.27f,.28f,80,82,Gold);Box(1.54f,.28f,81,81.24f,Gold);
        }
    }
}
