using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Centroids fitted to the local z14 footprints in WGS84. Towers A
        // and B sit on different blocks, with B crossing the x tile seam.
        static readonly Mark[] BeijingCBDSet={
            new Mark("GuomaoA","China World Trade Center Tower 3A",39.910975,116.452366,41,330),
            new Mark("GuomaoB","China World Trade Center Tower 3B",39.911523,116.454590,45,296,-.8f),
            new Mark("Yintai","Beijing Yintai Centre",39.905920,116.453060,115,250),
            new Mark("JingGuang","Jing Guang Centre",39.918888,116.454395,41,208),
            new Mark("Fortune","Beijing Fortune Financial Center",39.916441,116.454297,40,265,-.7f)
        };
        bool BuildBeijingCBD(){
            switch(l.Id){
                case "GuomaoA": Guomao(false); break;
                case "GuomaoB": Guomao(true); break;
                case "Yintai": Yintai(); break;
                case "JingGuang": JingGuang(); break;
                case "Fortune": Fortune(); break;
                default:return false;
            }
            return true;
        }

        // A narrow, outward-facing metal strip takes two triangles. The
        // curtain behind it stays continuous and carries the glass shader.
        void BeijingStrip(Vector3 a,Vector3 b,Vector3 normal,float width,int color,float stand=.13f,int style=0){
            var side=Vector3.Cross(b-a,normal).normalized*(width*.5f);
            a+=normal*stand;b+=normal*stand;
            Quad(a-side,a+side,b+side,b-side,color,style);
        }
        void Guomao(bool hotel){
            // A has tall planar flanks and a silver screened crown. On B the
            // rounded corners follow shallow outward pleats, ending in a
            // recessed, open truss above the hotel/office stack.
            float h=l.Height, top=hotel?272:302;
            Vector3[] ring(float y,float inset){
                float w=hotel?30.3f-y*.017f:26.3f-y*.010f;
                float d=hotel?w:29.2f-y*.015f;
                float round=hotel?5.4f:1.5f;
                int parts=hotel&&!far?4:1;
                var v=new Vector3[(parts+1)*4];
                for(int k=0;k<4;k++){
                    float a=-k*Mathf.PI*.5f;
                    var corner=V((k==0||k==3?-1:1)*(w-round),y,(k<2?1:-1)*(d-round));
                    for(int j=0;j<=parts;j++)
                        v[k*(parts+1)+j]=corner+Polar(round+inset,0,Mathf.PI+a-j*Mathf.PI*.5f/parts);
                }
                return v;
            }
            int steps=far?1:hotel?11:3;
            var start=ring(-4,0);
            for(int k=0;k<steps;k++){
                float y=k==0?-4:top*k/steps, end=top*(k+1)/steps;
                var high=ring(end,hotel&&!far?.91f:0);
                Loft(start,high,hotel?0x6992a0:0x637d94,3,k==steps-1,y);
                if(!far){
                    for(int side=0;side<4;side++){
                        int j=(side+1)*start.Length/4-1, next=(j+1)%start.Length;
                        var n=Rotate(Vector3.forward,-side*Mathf.PI*.5f);
                        int bars=hotel?16:20;
                        for(int t=0;t<=bars;t++){
                            float f=(float)t/bars;
                            BeijingStrip(Vector3.Lerp(start[j],start[next],f),Vector3.Lerp(high[j],high[next],f),n,
                                t==0||t==bars?.52f:.24f,hotel?0xaabac2:0xc0c5c7);
                        }
                        if(hotel)BeijingStrip(high[j],high[next],n,.57f,0xd6ddd8,.21f);
                    }
                    if(hotel && k<steps-1){
                        var reset=ring(end,0);
                        Loft(high,reset,Steel,0,false);
                        high=reset;
                    }else if(k<steps-1){
                        Loft(ring(end-5,.19f),ring(end+5,.19f),0x7b8a96,0,false);
                        for(int t=-4;t<=4;t+=2)
                            Loft(ring(end+t,.24f),ring(end+t+.55f,.24f),0xb1b9be,0,false);
                    }
                }
                start=high;
            }
            Box(39,39,top,h-2,0x354858,16);
            Box(25,25,h-2,h-.8f,0x566571);
            // Leave room for the lamp and its weather cover above the truss.
            float frame=h-(hotel?.55f:.40f);
            for(int k=0;k<4;k++){
                float a=-k*Mathf.PI*.5f;
                float span=hotel?45:43;
                Vector3 post(float x,float y)=>Rotate(V(span*(x-.5f),y,span*.5f),a);
                int bays=hotel?4:far?6:15;
                var n=Rotate(Vector3.forward,a);
                for(int j=0;j<bays;j++){
                    float f=(float)j/bays;
                    var p=post(f,top);
                    if(hotel){
                        Beam(p,post(f+.5f/bays,frame),1.1f,0xdee0d9,0,4);
                        Beam(post(f+.5f/bays,frame),post(f+1f/bays,top),1.1f,0xdee0d9,0,4);
                    }else{
                        Beam(p,post(f,frame),far && j!=0?1.1f:.62f,0xcfd4d3,0,4);
                        if(!far)BeijingStrip(post(f,top+1),post(f,frame),n,.26f,0xffc478,.69f,5);
                    }
                }
                Beam(post(0,frame-.5f),post(1,frame-.5f),.5f,Steel,0,4);
                // Pick the actual corner upright or the first truss apex.
                // The coarser screen has wider beams, but shares this axis.
                var mount=post(hotel?.125f:0,frame);
                float seat=frame+(hotel?1.02f:.84f);
                int sides=far?5:10;
                Drum(sides,.244f,.213f,frame-.07f,frame+.14f,0x636e74,0,mount.x,mount.z);
                Drum(sides,.108f,.097f,frame+.14f,seat,0x9ba3a9,0,mount.x,mount.z);
                Drum(sides,.175f,.245f,seat,seat+.07f,0x636e74,0,mount.x,mount.z);
                if(!far){
                    Drum(14,.257f,.263f,seat+.07f,seat+.111f,0xbfc5c6,0,mount.x,mount.z);
                    for(int bolt=0;bolt<4;bolt++){
                        var lug=mount+Polar(.21f,0,bolt*Mathf.PI*.5f);
                        Drum(6,.019f,.018f,seat+.11f,seat+.135f,0x445059,0,lug.x,lug.z);
                    }
                }
                MastOptics(mount.x,mount.z,seat+(far?.07f:.111f),seat+.42f,.152f);
                m.ObstructionHead(World(V(mount.x,seat+.25f,mount.z)),3);
            }
            if(!far){
                Box(hotel?61:53,hotel?61:59,-4,9,0x445461,3);
                Box(hotel?62:54,hotel?62:60,9,9.7f,Steel);
            }
        }
        void Yintai(){
            // Two matching office wings sit 55 m south of the taller hotel.
            // The square lantern is hollow, with illuminated inner screens.
            const int stone=0xc0b9ac;
            Box(204,98,-5,19,stone,1,0,-2);
            Box(204.5f,98.5f,19,20,0x847d73,0,0,-2);
            for(int i=-1;i<=1;i++){
                bool middle=i==0;
                float x=middle?-1.7f:i*80.4f+1.3f,z=middle?29.5f:-26;
                float h=middle?250:186,w=middle?38:42,baseY=h-(middle?32:12);
                Box(w,w,19.8f,baseY,stone,1,x,z);
                Box(w-6,w-6,baseY,h-1.5f,0x404d5c,3,x,z);
                Box(w-11,w-11,h-1.5f,h-.3f,Dark,0,x,z);
                for(int k=0;k<4;k++){
                    float a=k*Mathf.PI*.5f;
                    var n=Rotate(Vector3.forward,a);
                    Vector3 p(float u,float y)=>V(x,0,z)+Rotate(V(w*u,y,w*.5f),a);
                    if(!far){
                        for(int j=-6;j<=6;j++)
                            BeijingStrip(p(j/12f,20),p(j/12f,baseY),n,j%3==0?.95f:.48f,0xd6cdbd);
                        for(int j=1;j<12;j++)
                            BeijingStrip(p(-.5f,Mathf.Lerp(20,baseY,j/12f)),p(.5f,Mathf.Lerp(20,baseY,j/12f)),n,.57f,stone);
                    }
                    for(int j=-4;j<4;j++){
                        if(j==0 || (far && j%2!=0))continue;
                        Beam(p(j*.125f,baseY),p(j*.125f,h),j%2==0?1.17f:.57f,0xdad0bc,0,4);
                    }
                    for(int j=0;j<=6;j++){
                        float y=Mathf.Lerp(baseY,h-.63f,j/6f);
                        if(j==3 && middle)continue;
                        Beam(p(-.5f,y),p(.5f,y),j%2==0?.7f:.43f,stone,0,4);
                        if(!far&&j%2==0)
                            BeijingStrip(p(-.5f,y),p(.5f,y),n,.47f,0xffb963,.79f,5);
                    }
                }
            }
            if(!far){
                for(int i=-1;i<=1;i+=2){
                    Box(24,16,20,25,0x79949d,3,i*53,21);
                    for(int j=-2;j<=2;j++)Box(.54f,16,25,25.45f,Steel,0,i*53+j*4,21);
                    Box(11,11,-4,28,stone,0,i*87,39);
                    Box(11.3f,11.3f,28,34,0xc4ae8a,4,i*87,39);
                }
            }
        }
        void JingGuang(){
            // The arc runs from the east edge, around the southeast corner
            // to the south edge. The rear is clipped on the northwest.
            int count=far?7:19;
            Vector3[] section(float y,float r){
                var p=new Vector3[count+3];
                p[0]=V(-25,y,4);p[1]=V(-3,y,25);
                for(int i=0;i<=count;i++)
                    p[i+2]=V(-25,y,25)+Polar(53,0,-i*Mathf.PI*.5f/count);
                // Stand the belt courses off the straight rear walls too.
                for(int i=0;i<p.Length;i++){
                    p[i].x*=r/53;p[i].z*=r/53;
                }
                return p;
            }
            Loft(section(-5,55),section(21,55),0x817369,1);
            Loft(section(21,53),section(207,53),0x77909a,3,false,21);
            foreach(float y in new[]{82f,145f,207f}){
                Loft(section(y-2,53.57f),section(y+.6f,53.57f),0x30404a,0,false);
                Loft(section(y+.6f,53.71f),section(y+1,53.71f),0xc4c9cb,0,y>200);
            }
            if(!far){
                for(int i=0;i<=count;i++){
                    var n=Polar(1,0,-i*Mathf.PI*.5f/count);
                    var p=V(-25,0,25)+n*53;
                    BeijingStrip(p+Vector3.up*21,p+Vector3.up*207,n,.24f,Steel);
                }
                for(int i=0;i<3;i++)
                    Box(2,19,22,207,0x65717a,0,-24.5f+i*2,2+i*2);
            }
        }
        void Fortune(){
            // Split curtain walls, with the two blades raked up at the ends.
            var outline=new[]{V(-21,0,29),V(-1,0,31),V(21,0,30),V(21,0,0),
                V(20,0,-33),V(0,0,-29),V(-20,0,-33),V(-21,0,0)};
            Vector3[] section(float y,float rise=0){
                var v=new Vector3[outline.Length];
                for(int i=0;i<v.Length;i++){
                    var p=outline[i];p.y=y+Mathf.Abs(p.z)/33*rise;v[i]=p;
                }
                return v;
            }
            Loft(section(-5),section(242),0x7e97a8,3,false);
            Loft(section(242),section(253,12),0x526574,4,true,242);
            for(int i=0;i<outline.Length;i++){
                int j=(i+1)%outline.Length;
                var a=outline[i];var b=outline[j];
                var n=Vector3.Cross(b-a,Vector3.up).normalized;
                Vector3 cap(Vector3 p)=>p+Vector3.up*(253+Mathf.Abs(p.z)/33*12);
                BeijingStrip(cap(a),cap(b),n,1.4f,Steel);
                Beam(a,cap(a),i==3||i==7?1.2f:.49f,Dark,0,4);
                if(far)continue;
                for(int f=1;f<9;f++){
                    var p=Vector3.Lerp(a,b,f*.111111f);
                    BeijingStrip(p,cap(p),n,.31f,0xbac4cd);
                }
                foreach(float y in new[]{79f,156,239})
                    BeijingStrip(a+Vector3.up*y,b+Vector3.up*y,n,3,Dark,.22f);
            }
        }
    }
}
