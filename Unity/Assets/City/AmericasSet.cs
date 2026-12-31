using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        static readonly Mark[] AmericasSet={
            new Mark("Corcovado","Christ the Redeemer",-22.95194,-43.21056,16,38,-87),
            new Mark("USCapitol","United States Capitol",38.8898,-77.0091,124,88,90),
            new Mark("Pentagon","The Pentagon",38.871000,-77.055962,242,23.5f,8.16f),
            new Mark("Kukulkan","Temple of Kukulcán",20.682988,-88.568641,41,30,-23.62f),
            new Mark("Costanera","Gran Torre Santiago",-33.41694,-70.60667,40,300,13),
            new Mark("Biosphere","Montreal Biosphere",45.5140917,-73.5314944,39,62,24),
            new Mark("BAObelisco","Obelisk of Buenos Aires",-34.60361,-58.38167,6,67.5f,7),
            new Mark("Latino","Torre Latinoamericana",19.43389,-99.14056,26,182,7),
            new Mark("CairoTower","Cairo Tower",30.04583,31.22444,17,187),
            new Mark("HassanII","Hassan II Mosque",33.6085,-7.6327,135,210,-31),
            new Mark("KICC","Kenyatta International Convention Centre",-1.28861,36.82306,70,105,12),
            new Mark("Maqam","Martyrs' Memorial",36.74583,3.06972,40,92),
            new Mark("Brasilia","National Congress of Brazil",-15.79972,-47.86417,112,100,83)
        };
        bool BuildAmericas() {
            switch(l.Id) {
                case "Corcovado": AmRedeemer();break;
                case "USCapitol": AmCapitol();break;
                case "Pentagon": AmPentagon();break;
                case "Kukulkan": Castillo();break;
                case "Costanera": AmCostanera();break;
                case "Biosphere": AmBiosphere();break;
                case "BAObelisco": AmObelisco();break;
                case "Latino": AmLatino();break;
                case "CairoTower": AmCairo();break;
                case "HassanII": AmHassan();break;
                case "KICC": AmKicc();break;
                case "Maqam": AmMaqam();break;
                case "Brasilia": AmBrasilia();break;
                default:return false;
            }
            return true;
        }

        const int AmStone=0xcfcab9, AmLamp=0xffcc87;
        void AmRedeemer() {
            Drum(8,7,6,-2,1,Dark);
            Drum(8,5.5f,4,1,7,0x615f57);
            Drum(8,4.6f,4.6f,7,8,AmStone);
            Drum(12,4.1f,2.45f,8,26,0xabae9f,15,0,0,.72f);
            Drum(12,2.45f,3.1f,26,31.6f,AmStone,0,0,0,.72f);
            Drum(12,3.1f,1.22f,31.6f,33,AmStone,0,0,0,.75f);
            Drum(8,1,1,32,34,AmStone);
            Ball(0,35.58f,.34f,1.54f,2.42f,0x969a8c,0,far?6:10);
            Ball(0,35.35f,.99f,1.19f,1.83f,AmStone,0,8);
            for(int s=-1;s<=1;s+=2) {
                // Broad hanging sleeves narrow toward the wrists.
                var a=Rect(1,4,29,2*s);
                var b=Rect(1,1.62f,31,11.9f*s);
                for(int i=0;i<4;i++) {
                    float k=i==0||i==3?-1:1;
                    a[i]=V(1.85f*s,28+4.1f*k,a[i].z);
                    b[i]=V(11.9f*s,30.6f+1.32f*k,b[i].z);
                }
                if(s>0){System.Array.Reverse(a);System.Array.Reverse(b);}
                Loft(a,b,AmStone);
                Ball(12.8f*s,31.12f,0,1.2f,.59f,AmStone,0,6,.23f);
                Drum(6,.24f,.21f,8,8.18f,AmLamp,5,3*s,2.9f);
                if(far)continue;
                for(int j=0;j<4;j++)
                    Beam(V(s*2,31.4f-j*1.59f,2),V(s*11.6f,31.4f-j*.52f,.79f),.105f,0xe4e0ce,0,4);
                Beam(V(0,28,2),V(2.4f*s,32,1.5f),.26f,White);
                Beam(V(.18f*s,35.93f,2.07f),V(.87f*s,36,1.8f),.12f,Dark);
            }
            if(far)return;
            for(int i=0;i<14;i++){
                float t=i*Mathf.PI/7;
                var p=Polar(4,8,t);p.z*=.72f;
                var q=Polar(2.45f,26,t+.13f);q.z*=.72f;
                Beam(p,q,.2f,AmStone);
            }
            Beam(V(0,36.06f,2),V(0,35.25f,2.38f),.17f,AmStone);
        }

        void AmCapitol() {
            int n=far?12:26;
            Box(221,63,-2,7,AmStone,15);
            Box(206,48,7,24,Pale,1);
            for(int s=-1;s<=1;s+=2) {
                Box(54,76,5,25,White,1,87*s);
                Box(56,78,24,26,Pale,0,87*s);
                Box(38,42,26,28,Steel,0,87*s);
                for(int j=-1;j<=1;j++) {
                    float x=87*j,z=41*s,w=j==0?40:34;
                    Box(w,18,0,8,Pale,15,x,z);
                    Box(w+2,17,23,25,White,0,x,z);
                    Loft(Rect(w+2,17,25,x,z),Rect(.1f,17,30,x,z),Pale);
                    if(far){Box(w,10,8,23,White,1,x,z);continue;}
                    for(int i=0;i<10;i++) {
                        float u=x+w*(i-4.5f)/10;
                        Drum(7,.94f,.75f,8,22,White,0,u,z+6*s);
                        Box(2,2,22,23,Pale,0,u,z+6*s);
                    }
                    for(int i=0;i<10;i++)Box(w-4,2,-1,8-i*.78f,AmStone,0,x,z+s*(10+i*1.85f));
                }
            }
            Drum(n,18,17,24,34,White,1);
            Drum(n,15,15,34,47,AmStone,1);
            Drum(n,17,17,46,48,White);
            Drum(n,15,15,48,52,White,1);
            if(!far)for(int i=0;i<36;i++) {
                var p=Polar(16,34,i*Mathf.PI/18);
                Drum(6,.68f,.52f,34,46,White,0,p.x,p.z);
            }
            for(int i=0;i<7;i++) {
                float a=i*.19f,b=a+.19f;
                Drum(n,15*Mathf.Cos(a),15*Mathf.Cos(b),52+21*Mathf.Sin(a),52+21*Mathf.Sin(b),White);
                if(!far)for(int j=0;j<18;j++)Beam(Polar(15*Mathf.Cos(a),52+21*Mathf.Sin(a),j*.349066f),Polar(15*Mathf.Cos(b),52+21*Mathf.Sin(b),j*.349066f),.21f,AmStone);
            }
            if(!far){
                // Deep shadows behind the drum colonnade, a ring of projecting
                // capitals, and a balustrade beneath the ribbed dome.
                for(int i=0;i<36;i++){
                    float a=i*Mathf.PI/18;
                    var p=Polar(16,0,a);
                    Drum(8,.91f,.78f,34,34.8f,Pale,0,p.x,p.z);
                    Drum(8,.59f,.94f,45.1f,45.96f,White,0,p.x,p.z);
                    var bay=Polar(15.11f,0,a+Mathf.PI/36);
                    Box(.23f,1.27f,36,43.8f,0x50575a,18,bay.x,bay.z,a+Mathf.PI/36);
                    for(int j=0;j<3;j++){
                        var post=Polar(16.63f,0,a+j*Mathf.PI/54);
                        Box(.22f,.22f,47.97f,49.13f,White,0,post.x,post.z);
                    }
                    Beam(Polar(16.63f,49.15f,a),Polar(16.63f,49.15f,a+Mathf.PI/18),.17f,White,0,4);
                }
                for(int i=0;i<12;i++){
                    var p=Polar(3.11f,0,i*Mathf.PI/6);
                    Drum(6,.24f,.19f,72.97f,79.25f,White,0,p.x,p.z);
                }
            }
            Drum(12,4,4,72,73,Pale);
            Drum(12,2.7f,2.7f,73,79,AmLamp,5);
            Drum(12,3.7f,1.2f,79,82,White);
            Drum(7,1.2f,.64f,82,87,0x51655e);
            Ball(0,87.3f,0,.54f,.7f,0x51655e,0,6);
        }
        // Corner chamfers broaden approaching the crown.
        static Vector3[] AmOct(float r,float c,float h) {
            return new[]{V(-c,h,r),V(c,h,r),V(r,h,c),V(r,h,-c),V(c,h,-r),V(-c,h,-r),V(-r,h,-c),V(-r,h,c)};
        }
        void AmCostanera() {
            var bottom=AmOct(28,22,-2);
            var middle=AmOct(25,18,184);
            var top=AmOct(22,9,267);
            var rim=AmOct(19,5,300);
            Loft(bottom,middle,0x6696a7,3);
            Loft(middle,top,0x6696a7,3);
            Box(21,21,267,283,Dark,4);
            for(int i=0;i<8;i++){
                int j=(i+1)%8;
                GlassQuad(top[i],top[j],rim[j],rim[i],0x738e99);
                Beam(rim[i],rim[j],.28f,White,5);
                if(far)continue;
                for(int k=0;k<5;k++){
                    float t=k*.2f;
                    var a=Vector3.Lerp(bottom[i],bottom[j],t);
                    var b=Vector3.Lerp(middle[i],middle[j],t);
                    var c=Vector3.Lerp(top[i],top[j],t);
                    var d=Vector3.Lerp(rim[i],rim[j],t);
                    Beam(a,b,.19f,Steel);Beam(b,c,.19f,Steel);Beam(c,d,.19f,Steel);
                }
            }
        }

        void AmBiosphere() {
            Box(35,28,-1,11,Glass,3);
            Box(42,23,11,20,White,2);
            Box(24,22,20,29,0x5997af,3);
            Box(25,23,29,29.4f,AmLamp,5);
            // Stagger every second ring to keep the shell open between struts.
            int n=far?12:30, levels=far?6:13;
            Vector3[] prev=null;
            for(int k=0;k<=levels;k++) {
                float a=Mathf.Lerp(-.684f,Mathf.PI/2,(float)k/levels);
                var row=Ring(n,38*Mathf.Cos(a),24+38*Mathf.Sin(a),(k%2)*Mathf.PI/n);
                for(int i=0;i<n;i++){
                    if(k<levels)Beam(row[i],row[(i+1)%n],far?.42f:.15f,White,0,3);
                    if(prev==null)continue;
                    Beam(row[i],prev[i],far?.42f:.15f,White,0,3);
                    if(k<levels)Beam(row[i],prev[(i+1-2*(k%2)+n)%n],far?.42f:.15f,White,0,3);
                }
                prev=row;
            }
        }

        void AmObelisco() {
            Box(8,8,-1,.36f,AmStone);
            Loft(Rect(6.8f,6.8f,.36f),Rect(3.5f,3.5f,63),White,15);
            Loft(Rect(3.5f,3.5f,63),Rect(.4f,.4f,67.5f),Pale);
            Box(3.62f,1.1f,60.6f,62.35f,Dark);
            Box(1.1f,3.62f,60.6f,62.35f,Dark);
            Box(1.55f,.28f,.36f,3.3f,Dark,0,0,3.4f);
            if(!far)for(int j=1;j<32;j++){
                float w=6.85f-3.3f*j/32;
                Box(w,w,j*1.96f,j*1.96f+.036f,AmStone);
            }
            Box(3.61f,3.61f,62.8f,63,AmLamp,5);
        }

        void AmLatino() {
            Box(34,35,-1,33,0x6291a1,4);
            Box(24,25,33,106,0x5b869b,4);
            Box(20,21,106,126,Glass,4);
            Box(16,16,126,139,Glass,4);
            Box(17,17,139,140,White);
            Box(13,13,140,143,Dark,3);
            Box(15,15,143,143.6f,AmLamp,5);
            if(!far)for(int j=1;j<=42;j++){
                float y=j*3.3f,w=j<=10?34.5f:j<=32?24.5f:j<=38?20.5f:16.5f;
                Box(w,w+1,y-.52f,y,Steel);
            }
            for(int j=0;j<4;j++){
                float a=j*Mathf.PI/2;
                Beam(Polar(7,143,a),Polar(.8f,166,a),.47f,Steel);
                if(!far)for(int k=0;k<7;k++)Beam(Polar(7-k*.88f,143+3*k,a),Polar(6.12f-k*.88f,146+3*k,a+Mathf.PI/2),.18f,White);
            }
            Spire(165,182,1);
        }
        void AmCairo() {
            int n=far?10:20;
            Drum(n,16,12,-2,6,AmStone);
            Drum(n,11,7,6,81,0x785948,3);
            Drum(n,7,11,81,145,0x785948,3);
            int rows=far?5:13;
            for(int k=0;k<rows;k++){
                float t=(float)k/rows,u=(float)(k+1)/rows;
                float r=7.6f+17*(t-.5f)*(t-.5f),q=7.6f+17*(u-.5f)*(u-.5f);
                for(int i=0;i<n;i++) {
                    float a=(i+.5f*k)*Mathf.PI*2/n;
                    for(int s=-1;s<=1;s+=2)Beam(Polar(r,6+139*t,a),Polar(q,6+139*u,a+s*Mathf.PI/n),.51f,0xd4b391,0,4);
                }
            }
            Drum(n,12,14,145,149,AmStone);
            Drum(n,12,12,149,156,Glass,3);
            Drum(n,14,14,156,157,AmLamp,5);
            Drum(n,9,8,157,160,Pale);
            Spire(160,187,2);
        }

        void AmHassan() {
            const int tile=0x388678;
            Box(184,96,-2,29,0xe0c9a5,15);
            for(int i=-1;i<=1;i++){
                int h=i==0?45:35;
                // The side roofs spring directly from the main hall at 29 m.
                if(i==0)Box(184,31,29,h-6,Pale,15,0,i*32);
                Loft(Rect(185,32,h-6,0,i*32),Rect(163,1,h,0,i*32),tile,16);
            }
            for(int s=-1;s<=1;s+=2)for(int j=-7;j<=7;j++){
                Box(9,1,0,17,Dark,0,j*12,48*s);
                if(far)continue;
                // Recessed pointed arches. Only the profile is needed against the wall.
                float zFace=s*48.54f;
                var prev=V(j*12-4.5f*s,17,zFace);
                for(int k=1;k<=8;k++){
                    float t=k*Mathf.PI/8;
                    var next=V(j*12-4.5f*s*Mathf.Cos(t),17+6*(1-Mathf.Abs(Mathf.Cos(t))*.46f)*Mathf.Sin(t),zFace);
                    m.Tri(World(V(j*12,17,zFace)),World(next),World(prev),Dark);
                    Beam(prev,next,.31f,White,0,4);
                    prev=next;
                }
                Box(2,3,-1,29,White,0,j*12+6,48*s);
                Box(4,1,2,12,AmLamp,5,j*12,48.2f*s);
            }
            const int x=-80,z=-57;
            Box(25,25,-2,154,0xdbc69d,15,x,z);
            Box(27,27,153,157,Pale,0,x,z);
            Box(16,16,157,186,AmStone,15,x,z);
            Loft(Rect(18,18,186,x,z),Rect(2,2,197,x,z),tile);
            Drum(8,.49f,.24f,197,210,Gold,0,x,z);
            for(int j=0;j<3;j++)Ball(x,199+4*j,z,2-j*.52f,2-j*.52f,Gold,0,8);
            for(int j=0;j<4;j++) {
                float a=j*Mathf.PI/2;
                var p=Rotate(V(0,0,12.57f),a);
                Box(15,.35f,60,146,tile,0,x+p.x,z+p.z,a);
                Box(13,.55f,132,144,AmLamp,5,x+p.x,z+p.z,a);
                if(far)continue;
                for(int k=0;k<7;k++)for(int s=-1;s<=1;s+=2)
                    Beam(V(x,61+10*k,z)+Rotate(V(7*s,0,12.9f),a),V(x,71+10*k,z)+Rotate(V(-7*s,0,12.9f),a),.6f,AmStone,0,4);
            }
        }

        void AmKicc() {
            int n=far?24:72;
            const int tile=0xbb774d,shadow=0x774937,trim=0xe0bd97;
            Drum(n,19,19,-1,87,0xa66e4e,2);
            if(!far){
                for(int i=1;i<=25;i++){
                    float y=i*3.4f;
                    Drum(n,20,20,y,y+.52f,0xc18b65);
                    Drum(n,19.95f,20,y-.17f,y,shadow);
                }
                for(int i=0;i<36;i++){
                    float a=Mathf.PI*i/18;
                    Beam(Polar(19.05f,4,a),Polar(19.05f,87,a),.15f,tile,0,5);
                }
            }
            // End the service shaft inside the concrete flare, below the glass.
            Box(9,11,-1,91.9f,0xb68361,15,0,-19);
            Drum(n,20,26,87,92,0xb37650);
            Drum(n,23.2f,23.2f,92,97,0x3d5051,3);
            for(int i=0;i<n;i++){
                float a=-Mathf.PI*2*i/n,b=-Mathf.PI*2*(i+1)/n;
                GlassQuad(Polar(24.7f,92,a),Polar(24.7f,92,b),Polar(25,97,b),Polar(25,97,a),0x69838c);
                if(far)continue;
                Beam(Polar(24.7f,92,a),Polar(25,97,a),.095f,trim,0,4);
                Beam(Polar(20,87,a),Polar(26,92,a),.142f,trim,0,5);
            }
            Drum(n,26,26,97,98,AmLamp,5);
            // Set the deck below the overall height to retain a full-height guardrail.
            const float deck=104.25f;
            Drum(n,14,14,98,deck-1f,Dark);
            Drum(n,18,18,deck-1f,deck,Steel);
            // Keep all posts outboard of the public helipad.
            Drum(n,18.23f,18.23f,deck-0.34f,deck-0.04f,shadow);
            Drum(n,17.96f,17.96f,deck,deck+0.031f,0x696f70);
            for(int j=0;j<n;j++){
                float a=-2*Mathf.PI*j/n,b=-2*Mathf.PI*(j+1)/n;
                Quad(Polar(11.15f,deck+0.048f,a),Polar(11.15f,deck+0.048f,b),
                    Polar(10.78f,deck+0.048f,b),Polar(10.78f,deck+0.048f,a),0xe1d4b3);
                if(far)continue;
                Beam(Polar(18.1f,deck-0.28f,a),Polar(18.1f,deck+1.08f,a),.045f,Steel,0,4);
                for(int k=0;k<2;k++){
                    float y=deck+0.51f+.57f*k;
                    Beam(Polar(18.1f,y,a),Polar(18.1f,y,b),.038f,Steel,0,4);
                }
            }
            for(int j=-1;j<=1;j+=2)Box(.76f,6.3f,deck+0.04f,deck+0.057f,White,0,j*1.86f);
            Box(2.96f,.72f,deck+0.04f,deck+0.057f,White);
            for(int j=0;j<4;j++){
                var seat=Polar(18.125f,deck+1.08f,Mathf.PI*j*.5f);
                Drum(far?5:9,.118f,.104f,deck-0.16f,seat.y,Steel,0,seat.x,seat.z);
                CrestBeacon(seat,.36f,2);
            }
            // Leave a service gap under the neighbouring canopy eave.
            const float hall=45;
            // The full eave cap also closes the auditorium below.
            Loft(Ring(n,17.5f,-1,0,1,hall),Ring(n,19.5f,13,0,1,hall),0xb78158,1,false,-1);
            Drum(n,22.7f,22.7f,12.55f,13,shadow,0,hall);
            Drum(n,23,3,13,31,0x996049,0,hall);
            Drum(n,3,1.67f,31,32.3f,0x634137,0,hall);
            if(!far)for(int i=0;i<48;i++){
                float theta=i*Mathf.PI/24;
                var centre=V(hall,0,0);
                Beam(Polar(23,13,theta)+centre,Polar(3,31,theta)+centre,.174f,trim,0,5);
                Beam(Polar(18.84f,-1,theta)+centre,Polar(21.08f,13.08f,theta)+centre,.223f,tile,0,5);
            }
        }

        void AmMaqam() {
            Drum(24,38,38,-1,1,AmStone);
            Drum(12,4,2,1,4,Dark);
            Drum(8,1,.08f,4,6,0xff984e,5);
            for(int i=0;i<3;i++){
                float a=i*Mathf.PI*2/3;
                Vector3[] last=null;
                int count=far?6:18;
                for(int j=0;j<=count;j++){
                    float t=(float)j/count,u=1-t;
                    float r=3+26*u*u*u+5*t*t*t;
                    var p=Polar(r,0,a);
                    var row=Rect(9-6*t,17-11*t,1+91*t,p.x,p.z,a);
                    if(last!=null)Loft(last,row,AmStone,15,j==count);
                    if(!far && j>0)Beam(last[1],row[1],.29f,White);
                    last=row;
                }
            }
            Drum(12,5,5,51,67,Gold,1);
            Drum(12,5,1,67,73,Pale);
        }

        void AmBrasilia() {
            Box(192,69,-2,10,White,1);
            Box(196,72,10,11,Pale);
            int n=far?12:32;
            for(int i=0;i<6;i++) {
                float a=i/6f,b=(i+1)/6f;
                Drum(n,18*Mathf.Sqrt(1-a*a),18*Mathf.Sqrt(1-b*b)+.01f,11+10*a,11+10*b,White,0,54,-7);
                float r=12+18*Mathf.Sqrt(a),q=12+18*Mathf.Sqrt(b);
                Loft(Ring(n,r,11+10*a,0,1,-59,-5),Ring(n,q,11+10*b,0,1,-59,-5),White,0,false);
                Loft(Ring(n,q-.8f,12+9*b,0,1,-59,-5),Ring(n,r-.8f,12+9*a,0,1,-59,-5),Pale,0,false);
            }
            Loft(Ring(n,30,21,0,1,-59,-5),Ring(n,29.2f,21,0,1,-59,-5),White,0,false);
            Drum(n,12,12,11,12,Pale,0,-59,-5);
            for(int s=-1;s<=1;s+=2) {
                Box(14,39,11,100,Glass,4,s*14,22);
                Box(14.6f,1,11,100,White,0,s*14,2);
                Box(14.6f,1,11,100,White,0,s*14,42);
                if(!far)for(int j=0;j<15;j++)Box(.7f,.36f,11,100,Steel,0,s*21,4+j*2.6f);
            }
            Box(14,8,48,54,Glass,3,0,22);
            Box(14,9,54,54.5f,AmLamp,5,0,22);
        }
    }
}
