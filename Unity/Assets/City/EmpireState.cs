using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        const int EsStone=0xd7cbb7,EsTrim=0x98958e,EsRoof=0x716c64,EsMetal=0xb6b5ae;
        const float EsTurn=Mathf.PI*.5f;

        void EmpireState(){
            // Local +X points to Fifth Avenue. Keep the surveyed street angle
            // on the Mark so that collision, culling and the mesh agree.
            Box(128.4f,58,-5,5.6f,0x3c4143,3);
            // NYC Landmarks Preservation Commission, LP-2000, pp. 16-17.
            // Fifth-storey attic above the monumental three-storey bays.
            EsCourse(128.4f,58,5.6f,18,3);
            EsCourse(128.4f,58,18,22,1);
            EsCourse(94,51,22,81,16,5,4.8f,27,4.6f);
            EsCourse(76,47,81,96,4,5,4,27,2.8f);
            EsCourse(67,43,96,114,5,4,3.5f,27,.85f);
            // The middle three bays stay in one plane through the shoulder.
            // Projecting triplets step back first at 72 and again at 81.
            EsCourse(56.4f,41.2f,114,269,42,0,0,17.4f,5.6f);
            EsCourse(50.6f,36.8f,269,302,9,0,0,17.4f,3.4f,true);
            EsCourse(43.6f,30,302,316,4,1.75f,1.75f,0,0,true,true);
            EsCourse(39.6f,27.4f,316,320,1,1.75f,1.75f,0,0,true,true);
            if(!far)EsEntrance();
            EsDeck();
            EsMast();
        }

        // Each course is one closed plan. The corners can step in or turn
        // diagonally. A notch on each street elevation cuts the light court.
        static Vector3[] EsPlan(float w,float d,float u,float v,float court,float recess,bool bevel){
            var p=new System.Collections.Generic.List<Vector3>(16);
            for(int i=0;i<2;i++){
                float k=i==0?1:-1;
                p.Add(V((-w*.5f+u)*k,0,d*.5f*k));
                if(court>0){
                    p.Add(V(-court*.5f*k,0,d*.5f*k));
                    p.Add(V(-court*.5f*k,0,(d*.5f-recess)*k));
                    p.Add(V(court*.5f*k,0,(d*.5f-recess)*k));
                    p.Add(V(court*.5f*k,0,d*.5f*k));
                }
                p.Add(V((w*.5f-u)*k,0,d*.5f*k));
                if(u>0){
                    if(!bevel)p.Add(V((w*.5f-u)*k,0,(d*.5f-v)*k));
                    p.Add(V(w*.5f*k,0,(d*.5f-v)*k));
                    p.Add(V(w*.5f*k,0,(-d*.5f+v)*k));
                    if(!bevel)p.Add(V((w*.5f-u)*k,0,(-d*.5f+v)*k));
                }
            }
            return p.ToArray();
        }
        void EsCourse(float w,float d,float lo,float hi,int floors,float u=0,float v=0,float court=0,
                      float recess=0,bool lit=false,bool bevel=false){
            var plan=EsPlan(w,d,u,v,court,recess,bevel);
            float cap=hi-(lit?.62f:.82f);
            for(int j=0;j<plan.Length;j++){
                Vector3 a=plan[j],b=plan[(j+1)%plan.Length];
                bool wide=Mathf.Abs(a.x-b.x)>Mathf.Abs(a.z-b.z);
                bool centre=wide && court>0 && Mathf.Abs(a.x+b.x)<.01f;
                int bays=wide?(court==0?(bevel?9:21):centre?(lo<114?5:3):lo==22?5:3)
                    :lo<22?9:lo<96?9:lo<269?7:lo<302?6:5;
                EsWall(a,b,lo,cap,floors,lit,bevel,j,bays,wide,centre);
                Quad(a+V(0,cap,0),b+V(0,cap,0),b+V(0,hi,0),a+V(0,hi,0),lit?0xe1cdb1:EsStone,lit?31:0);
                // Triangulate the roof over the main rectangle separately
                // from the projections of a re-entrant plan.
                if(court==0&& (u==0||bevel)){
                    m.Tri(World(V(0,hi,0)),World(a+V(0,hi,0)),World(b+V(0,hi,0)),EsRoof);
                }
            }
            if(court>0||(!bevel&&u>0)){
                float core=d-2*Mathf.Max(v,recess);
                EsRoofPanel(0,0,w,core,hi);
                for(int k=-1;k<=1;k+=2){
                    float z=(core+d)*.25f*k;
                    if(court>0&&v>recess)EsRoofPanel(0,(core+d-2*recess)*.25f*k,court,v-recess,hi);
                    float wing=(w-court)*.5f-u;
                    for(int s=-1;s<=1;s+=2)
                        EsRoofPanel(s*(court+wing)*.5f,z,wing,(d-core)*.5f,hi);
                }
            }
        }
        void EsRoofPanel(float x,float z,float w,float d,float y){
            var p=Rect(w,d,y,x,z);
            Quad(p[0],p[1],p[2],p[3],EsRoof,6);
        }
        // Recessed ribbons and solid limestone piers tile the elevation.
        // No transparent coplanar overlays. UV metres give whole floors and
        // whole pairs of windows, preserving the city's derivative filtering.
        void EsWall(Vector3 a,Vector3 b,float lo,float hi,int floors,bool lit,bool bevel,int side,
                    int n,bool wide,bool centre){
            float span=(b-a).magnitude;
            Vector3 u=(b-a)/span,up=V(0,hi-lo,0);
            Vector3 start=a+V(0,lo,0);
            int pier=lit?0xf3dfbe:EsStone;
            if(span<7){
                Quad(start,start+u*span,start+u*span+up,start+up,pier,lit?31:0);
                return;
            }
            if(far&&!lit){
                m.Face(World(start),World(start+u*span),World(start+u*span+up),World(start+up),
                       EsStone,25,n*1.06f,floors*3.68f,Mathf.Round(lo/3.68f)*3.68f,side*10.6f);
                return;
            }
            float pitch=(span-1.15f)/n;
            Vector3 outwards=Vector3.Cross(u,Vector3.up);
            Vector3 inset=outwards*(far?0:-.16f);
            Vector3 previous=start;
            for(int j=0;j<n;j++){
                int edge=Mathf.Min(j,n-j-1);
                int strips=!wide && lo>=22 && (lo<96 || lit) && edge==0?1:
                    wide && n==3 && !centre && j==1?3:
                    wide && lo>=22 && lo<96 && n==5 && !centre && j!=2?1:2;
                float gap=strips==1?.38f:strips==3?.77f:bevel?.59f:(centre?.55f:.58f);
                Vector3 c=start+u*(.575f+(j+.5f)*pitch);
                Vector3 p=c-u*(pitch*.5f*gap),q=c+u*(pitch*.5f*gap);
                Quad(previous,p,p+up,previous+up,pier,lit?31:15);
                if(!far){
                    Quad(p,p+inset,p+up+inset,p+up,EsTrim);
                    Quad(q+inset,q,q+up,q+up+inset,EsTrim);
                    Quad(p,q,q+inset,p+inset,EsTrim);
                    Quad(p+up+inset,q+up+inset,q+up,p+up,EsTrim);
                }
                float head=bevel&&floors>1?1.6f:0;
                Vector3 rise=up-V(0,head,0);
                m.Face(World(p+inset),World(q+inset),World(q+inset+rise),World(p+inset+rise),
                       0x777d80,4,strips*1.65f,floors*3.9f,Mathf.Round(lo/3.68f)*3.9f,(side*17+j*2)*1.65f);
                if(!far){
                    // Nickel-chrome jambs and mullions. Use vertical strips
                    // instead of duplicating the frame geometry per storey.
                    for(int k=0;k<=strips;k++){
                        Vector3 v=Vector3.Lerp(p,q,k/(float)strips)+outwards*.044f;
                        Vector3 offset=u*(k>0 && k<strips?.087f:.055f);
                        Quad(v-offset,v+offset,v+offset+rise,v-offset+rise,EsMetal,16);
                    }
                    Vector3 h=rise+outwards*.052f;
                    Quad(p+h-V(0,.31f,0),q+h-V(0,.31f,0),q+h,p+h,EsTrim,16);
                    if(bevel && wide && head>0 && edge>=3){
                        Vector3 fin=c+h;
                        Quad(fin-u*.68f,fin+u*.68f,fin+u*.26f+V(0,2,0),fin-u*.26f+V(0,2,0),0xaf9b7c,16);
                    }
                }
                if(head>0){
                    Quad(p+inset+rise,q+inset+rise,q+inset+up,p+inset+up,0xebdac1,31);
                }
                previous=q;
            }
            Quad(previous,start+u*span,start+u*span+up,previous+up,pier,lit?31:15);
        }

        void EsEntrance(){
            Box(2.3f,15.8f,0,20.6f,EsStone,15,65);
            Box(.45f,11.6f,0,18.8f,0x514b45,3,66.3f);
            Box(2.8f,12,5.5f,6.1f,0xd0a766,16,67);
            for(int k=-2;k<=2;k++)
                Box(.55f,.45f,0,18.8f,0xdab679,16,66.7f,k*2.7f);
            // Fifth Avenue: twin carved piers and the stepped transom.
            for(int s=-1;s<=1;s+=2){
                Box(2.6f,1.75f,0,21.5f,EsStone,15,65.3f,6.9f*s);
                for(int k=0;k<3;k++)
                    Box(1.3f-k*.2f,1.85f-k*.35f,20+k*.56f,20.57f+k*.56f,EsTrim,16,66.42f,6.9f*s);
            }
            for(int k=-1;k<=1;k++){
                float z=k*3.54f;
                for(int j=1;j<4;j++)Beam(V(66.6f,6.1f+j*2.8f,z-1.75f),V(66.6f,6.1f+j*2.8f,z+1.75f),.072f,EsMetal,16,4);
                for(int s=-1;s<=1;s+=2)Beam(V(66.66f,14.5f,z+1.75f*s),V(66.66f,18.75f,z),.083f,0xc7a368,16,4);
            }
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                Box(10,3,4.8f,5.4f,EsMetal,16,i*33,j*30);
                Box(8,.45f,0,4.8f,0x6e706f,9,i*33,j*29.3f);
            }
        }

        void EsDeck(){
            var p=EsPlan(39.6f,27.4f,1.75f,1.75f,0,0,true);
            for(int j=0;j<p.Length;j++){
                var a=p[j]+V(0,320,0);
                var b=p[(j+1)%p.Length]+V(0,320,0);
                Quad(a,b,b+V(0,.98f,0),a+V(0,.98f,0),0xc4b9a2,31);
                Beam(a+V(0,1,0),b+V(0,1,0),.14f,0x534b44,0,4);
                if(far)continue;
                Vector3 crownA=V(a.x*.956f,323.75f,a.z*.94f),crownB=V(b.x*.956f,323.75f,b.z*.94f);
                Beam(crownA,crownB,.059f,EsMetal,16,4);
                Beam(a+V(0,2.63f,0),b+V(0,2.63f,0),.05f,EsMetal,16,4);
                int bays=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/1.65f));
                for(int k=0;k<bays;k++){
                    Vector3 post=a+(b-a)*(k/(float)bays);
                    Beam(post+V(0,1,0),post+V(0,2.63f,0),.053f,EsMetal,16,3);
                    Beam(post+V(0,2.63f,0),Vector3.Lerp(crownA,crownB,k/(float)bays),.053f,EsMetal,16,3);
                }
            }
            // Glazed visitor room within the open promenade, then the
            // receding steel plinth at the foot of the mooring mast.
            Box(29,17,320,324.6f,0x88857c,3);
            for(int i=0;i<4;i++){
                float w=30-i*4.65f,d=18-i*1.55f,y=324.6f+2.1f*i;
                Box(w,d,y,y+1.72f,0xc8c6bc,31);
                Box(w+.29f,d+.29f,y+1.72f,y+2.1f,EsMetal,16);
                if(!far)Box(w+.1f,d+.1f,y+.43f,y+.65f,0x626468,16);
            }
            if(far)return;
            for(int side=0;side<4;side++){
                float a=side*EsTurn;
                int n=side%2==0?7:4;
                for(int k=0;k<n;k++){
                    float x=(k-(n-1)*.5f)*3.6f;
                    if(side%2==0 && Mathf.Abs(x)<8.9f)continue;
                    var c=Rotate(V(x,302,side%2==0?16.7f:23.5f),a);
                    var outwards=Rotate(V(0,0,1),a);
                    Beam(c,c+V(0,1.2f,0),.16f,EsMetal);
                    Beam(c+V(0,1,0),c+V(0,1.22f,0)+outwards*.48f,.46f,0xc8c5bf,0,8);
                    Beam(c+V(0,1.22f,0)+outwards*.48f,c+V(0,1.29f,0)+outwards*.61f,.4f,White,5,8);
                }
            }
        }
        void EsMast(){
            int n=far?12:24;
            // Glazed light chambers between vertical aluminium flutes.
            // The restored mast is clear of pre-restoration dish antennas.
            Drum(n,6.12f,5.95f,333,368,0x84909a,9);
            for(int i=0;i<(far?8:24);i++){
                float a=2*Mathf.PI*i/(far?8:24),w=far?.072f:i%3==0?.081f:.031f;
                Quad(Polar(6.19f,333,a+w),Polar(6.19f,333,a-w),
                     Polar(6.02f,368,a-w),Polar(6.02f,368,a+w),0xdddcd4,31);
            }
            if(!far)for(int i=1;i<=9;i++){
                float y=333+3.48f*i,r=6.21f-.017f*i;
                Loft(Ring(n,r,y),Ring(n,r,y+.28f),EsMetal,16,false);
            }
            for(int j=0;j<4;j++){
                float a=EsTurn*j+Mathf.PI*.25f;
                // Three nested nickel-chrome fins on each diagonal.
                for(int k=-1;k<=1;k++){
                    if(far&&k!=0)continue;
                    float shift=k*.85f;
                    float cut=Mathf.Abs(k);
                    var low=Rotate(V(shift,0,8.1f-cut*.75f),a);
                    var high=Rotate(V(shift,0,6.09f),a);
                    var middle=Rotate(V(shift,0,6.92f-cut*.27f),a);
                    var elbow=Rect(far?2:.83f,3.15f-cut*.57f,340-cut,middle.x,middle.z,a);
                    Loft(Rect(far?2.4f:.83f,6.1f-cut,332.6f,low.x,low.z,a),elbow,0xcac8be,31,false);
                    Loft(elbow,Rect(far?1.45f:.74f,1.1f,355-3*cut,high.x,high.z,a),
                         k==0?0xb4b1a5:0xddd8ca,31);
                }
                var p=Rotate(V(0,0,5.86f),a);
                Box(1.24f,1.55f,332.9f,369.1f,0xd0cfc5,31,p.x,p.z,a);
            }
            Drum(n,5.99f,6.7f,368,369.8f,EsMetal,16);
            Drum(n,6.7f,6.7f,369.8f,370.7f,0x433e39);
            Drum(n,6.3f,6.3f,370.7f,374,0x777775,9);
            Drum(n,6.9f,6.9f,374,374.7f,0xffedd4,5);
            Drum(n,5.18f,5.18f,374.7f,376.6f,0x46515b,9);
            Drum(n,5.88f,5.88f,376.6f,377.2f,EsMetal,16);
            Drum(n,5.78f,4.1f,377.2f,381,0xd9d8ce,31);
            if(!far){
                for(int j=0;j<n;j++){
                    float a=j*Mathf.PI*2/n;
                    Beam(Polar(6.34f,370.7f,a),Polar(6.34f,374,a),.093f,EsMetal,16,4);
                    Beam(Polar(6.63f,374.7f,a),Polar(6.63f,375.8f,a),.047f,EsMetal,16,3);
                }
                Loft(Ring(n,6.69f,375.73f),Ring(n,6.69f,375.91f),EsMetal,16,false);
                for(int j=0;j<8;j++){
                    float a=j*Mathf.PI*.25f;
                    Vector3 c=Polar(5.22f,378.8f,a);
                    Vector3 side=Polar(.44f,0,a+EsTurn),up=Polar(-.18f,.4f,a);
                    for(int k=0;k<8;k++){
                        float p=k*Mathf.PI*.25f,q=p+Mathf.PI*.25f;
                        m.Tri(World(c),World(c+side*Mathf.Cos(p)+up*Mathf.Sin(p)),World(c+side*Mathf.Cos(q)+up*Mathf.Sin(q)),0x34383a);
                    }
                }
            }
            // Narrowing broadcast truss above the 102nd-floor lantern.
            Drum(n,4.6f,4.6f,381,382.1f,0x625e5a);
            Drum(8,1.64f,1.06f,382.1f,400,0x64615d,16);
            Drum(8,1.06f,.67f,400,423,0x999793,16);
            Drum(8,.73f,.34f,423,442.55f,0xa09c91);
            for(int j=0;j<4;j++){
                float a=j*EsTurn+Mathf.PI*.25f;
                Beam(Polar(4.4f,382,a),Polar(1.3f,424,a),far?.4f:.24f,0xc4c3bc,16,4);
                if(far)continue;
                for(int k=0;k<8;k++){
                    float h=382+k*5.25f,r=4.4f-.3875f*k;
                    Beam(Polar(r,h,a),Polar(r-.3875f,h+5.25f,a+EsTurn),.115f,EsMetal,16,4);
                    Beam(Polar(r,h,a+EsTurn),Polar(r-.3875f,h+5.25f,a),.097f,EsMetal,16,3);
                    Beam(Polar(r,h,a),Polar(r,h,a+EsTurn),.14f,EsMetal,16,4);
                    if(k>=4){
                        Vector3 feed=Polar(r+.24f,h+.55f,a);
                        Beam(feed,feed+V(0,3.87f,0),.26f,0xb4b1a5,16,5);
                    }
                }
            }
            if(!far){
                for(int j=0;j<4;j++){
                    float h=425+j*4.3f,r=.81f-j*.078f;
                    Drum(8,r,r,h,h+.47f,0x685951,16);
                }
                Drum(16,3.35f,3.35f,397.8f,398.58f,0x747879,16);
                Drum(16,2.54f,2.54f,413.18f,413.82f,0x96928d,16);
            }
            Drum(8,2.95f,2.95f,403,403.6f,0xcbe5f2,5);
            Drum(8,1.71f,1.71f,423,423.58f,0xe7dbc5,5);
            Drum(8,.51f,.31f,442.55f,443.2f,0x71221d,0);
            m.ObstructionHead(World(V(0,442.875f,0)),2);
        }
    }
}
