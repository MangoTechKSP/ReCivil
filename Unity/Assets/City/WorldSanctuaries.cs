using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // The north stair meets the serpent heads. Rotation follows the
        // surveyed plan rather than magnetic north.
        void Castillo(){
            const int stone=0xc6b79c,shadow=0x6a5c4c,edge=0xdbccb1;
            Box(55.5f,55.5f,-2,.08f,0x978873);
            for(int band=0;band<9;band++){
                float y=band*2.6666667f,w=55.5f-band*4.59f;
                var a=Rect(w,w,y);
                var b=Rect(w-1.66f,w-1.66f,y+2.36f);
                Loft(a,b,band%3==0?0xb4a488:stone,34,false);
                Box(w-1.34f,w-1.34f,y+2.36f,y+2.6666667f,edge,34);
                if(far)continue;
                // Shallow recessed relief panels and the projecting coping.
                for(int side=0;side<4;side++){
                    float angle=side*Mathf.PI*.5f;
                    var dir=Rotate(Vector3.right,angle);
                    var norm=Rotate(Vector3.forward,angle);
                    for(int sign=-1;sign<=1;sign+=2){
                        float run=w/2-6;
                        int n=Math.Max(1,Mathf.RoundToInt(run/3.9f));
                        for(int k=0;k<n;k++){
                            float u=sign*(4.85f+run*(k+.5f)/n);
                            float half=run*.415f/n;
                            Vector3 P(float x,float lift,float inset){
                                return dir*(u+x)+norm*(w*.5f-lift*.35169f+inset)+Vector3.up*(y+lift);
                            }
                            Quad(P(-half,.38f,.025f),P(half,.38f,.025f),P(half,1.95f,.025f),P(-half,1.95f,.025f),0x96866c);
                            Quad(P(-half+.16f,.54f,.05f),P(half-.16f,.54f,.05f),P(half-.16f,1.82f,.05f),P(-half+.16f,1.82f,.05f),0xb8a78b);
                        }
                    }
                }
            }
            // The two balustrades project out of the stepped platform.
            for(int side=0;side<4;side++){
                float angle=side*Mathf.PI*.5f;
                Vector3 Local(float x,float y,float z)=>Rotate(V(x,y,z),angle);
                int steps=far?13:91;
                for(int k=0;k<steps;k++){
                    float z=30.8f-21.77f*k/steps,back=z-21.77f/steps;
                    float h=24f*(k+1)/steps;
                    int col=k%4==0?0xb7aa91:0xcdbf9f;
                    Quad(Local(-3.26f,h,z),Local(3.26f,h,z),Local(3.26f,h,back),Local(-3.26f,h,back),col);
                    Quad(Local(-3.26f,h-24f/steps,z),Local(3.26f,h-24f/steps,z),
                         Local(3.26f,h,z),Local(-3.26f,h,z),0x8e7e67);
                }
                Quad(Local(-3.26f,24,9.04f),Local(3.26f,24,9.04f),
                     Local(3.26f,24,8.65f),Local(-3.26f,24,8.65f),edge);
                for(int sign=-1;sign<=1;sign+=2){
                    float mid=sign*3.83f;
                    var a=Local(mid-.61f,1.18f,31.1f);
                    var b=Local(mid+.61f,1.18f,31.1f);
                    var c=Local(mid+.61f,25.1f,9.03f);
                    var d=Local(mid-.61f,25.1f,9.03f);
                    Quad(a,b,c,d,edge);
                    var drop=Vector3.up*4.9f;
                    Quad(a-Vector3.up*1.76f,b-Vector3.up*1.76f,b,a,stone);
                    Quad(a-drop,b-drop,b-Vector3.up*1.76f,a-Vector3.up*1.76f,0x978873);
                    Quad(b-drop,c-drop,c,b,stone);
                    Quad(d-drop,a-drop,a,d,stone);
                    Quad(c-drop,d-drop,d,c,stone);
                    // A horizontal landing carries the stair through the upper coping.
                    Quad(c,d,Local(mid-.61f,25.1f,7.28f),Local(mid+.61f,25.1f,7.28f),edge);
                    if(!far){
                        for(int k=1;k<31;k++){
                            float t=k/31f;
                            var u=Vector3.Lerp(a,d,t)+Vector3.up*.012f;
                            var v=Vector3.Lerp(b,c,t)+Vector3.up*.012f;
                            var lip=(d-a)*.0011f;
                            Quad(u,v,v+lip,u+lip,0x9e8e72);
                        }
                    }
                    if(side!=0)continue;
                    var basePoint=Local(mid,0,32);
                    Box(1.8f,3.36f,-.36f,.55f,0xa8997e,0,mid,32);
                    Box(1.62f,2.54f,.5f,.96f,shadow,0,mid,31.88f);
                    Loft(Rect(1.86f,3.03f,.94f,mid,31.98f),Rect(1.46f,2.12f,1.64f,mid,31.53f),edge);
                    if(far)continue;
                    // Rounded upper jaw, eye sockets, nostrils and projecting lower lip.
                    Loft(Rect(1.72f,2.31f,.27f,mid,32.69f),Rect(1.66f,2.15f,.56f,mid,32.75f),stone,34);
                    Loft(Rect(1.78f,1.6f,.99f,mid,32.55f),Rect(1.47f,1.1f,1.34f,mid,32.69f),stone,34);
                    for(int s=-1;s<=1;s+=2){
                        Ball(mid+s*.44f,1.265f,33.19f,.135f,.093f,shadow,34,4);
                        Drum(6,.046f,.136f,.58f,1.055f,edge,34,mid+s*.52f,33.05f);
                        var p=basePoint+V(s*.93f,1.33f,-.45f);
                        Beam(p,p+V(s*.07f,0,0),.23f,shadow,0,8);
                        for(int t=0;t<4;t++)
                            Drum(5,.045f,.12f,.6f,.99f,edge,0,mid+s*.73f,31.5f+t*.5f);
                    }
                }
            }
            // Sanctuary with a three-bay portico and two feathered columns.
            Box(14.22f,14.22f,23.83f,24.45f,0x9c896e,34);
            Box(12.7f,10.62f,24.41f,28.72f,stone,34,0,-.74f);
            Box(13.26f,12.7f,28.72f,29.04f,shadow);
            Box(13.71f,13.08f,29.04f,29.56f,stone);
            Box(13.98f,13.39f,29.56f,30,edge);
            if(!far)for(int k=0;k<4;k++){
                float a=k*Mathf.PI*.5f,span=(k&1)==0?13.44f:12.76f;
                for(int n=0;n<18;n++){
                    float x=-span*.5f+span*(n+.5f)/18;
                    var tile=Rotate(V(x,0,(k&1)==0?6.58f:6.88f),a);
                    Box(span/18-.035f,.15f,29.13f,29.48f,n%7==0?0xb3a283:0xc9ba9d,34,tile.x,tile.z,a);
                }
            }
            for(int sign=-1;sign<=1;sign+=2){
                Box(2.66f,2.01f,24.43f,28.72f,stone,0,sign*5.04f,5.41f);
                Drum(far?6:12,.47f,.42f,24.43f,28.36f,0xb5a386,0,sign*1.36f,5.94f);
                Box(1.31f,1.2f,28.36f,28.72f,edge,0,sign*1.36f,5.94f);
                if(!far){
                    for(int n=0;n<7;n++)Drum(10,.5f,.5f,24.64f+n*.48f,24.78f+n*.48f,0xa18b69,0,sign*1.36f,5.94f);
                }
            }
            for(int k=0;k<4;k++){
                float a=k*Mathf.PI*.5f;
                float z=k==0?4.59f:k==2?6.08f:6.39f;
                float half=k==0?3.8f:1.09f;
                Quad(Rotate(V(-half,24.46f,z),a),Rotate(V(half,24.46f,z),a),
                     Rotate(V(half,28.51f,z),a),Rotate(V(-half,28.51f,z),a),0x372f26);
            }
        }

        const int Andesite=0x736e65,Weathered=0x998f7d,Basalt=0x514f49;

        // The setbacks of the three principal temples repeat around four axes.
        // Corners remain clipped at both distances.
        static Vector3[] CandiPlan(float x,float z,float width,float h,bool simple){
            float r=width*.5f;
            var ring=new Vector3[simple?12:20];
            for(int s=0;s<4;s++){
                float a=-s*Mathf.PI*.5f;
                int i=s*(simple?3:5);
                Vector3 P(float u,float v)=>V(x,h,z)+Rotate(V(u*r,0,v*r),a);
                ring[i++]=P(-.55f,1);ring[i++]=P(.55f,1);
                if(!simple)ring[i++]=P(.55f,.78f);
                ring[i++]=P(.78f,.78f);
                if(!simple)ring[i]=P(.78f,.55f);
            }
            return ring;
        }
        void Candi(float x,float z,float w,float h,int order){
            bool plain=far || order>1;
            void Stage(float bottom,float top,float baseSize,float size,int colour,bool lid=true){
                Loft(CandiPlan(x,z,w*baseSize,h*bottom,plain),CandiPlan(x,z,w*size,h*top,plain),colour,34,lid);
            }
            Stage(-.065f,.095f,1,.97f,Basalt);
            Stage(.095f,.164f,.9f,.89f,Andesite);
            Stage(.164f,.184f,.94f,.94f,Weathered);
            Stage(.184f,.425f,.657f,.6f,Andesite);
            Stage(.425f,.459f,.72f,.70f,Weathered);
            // Narrowing square terraces carry a bell-like ratna above the sanctum.
            int courses=plain?3:5;
            for(int i=0;i<courses;i++){
                float p=i/(float)courses,q=(i+1f)/courses;
                float wb=.694f-.48f*p,wt=.694f-.48f*q;
                float a=.459f+.366f*p,b=.459f+.366f*q;
                Stage(a,b,wb,wt-.054f,i%2==0?Andesite:0x827a6c);
                if(!plain)Stage(b-.015f,b+.003f,wt+.026f,wt+.026f,0xa09781);
            }
            void Ratna(float u,float v,float root,float radius,float tall,int n){
                Drum(n,radius*.76f,radius,root,root+tall*.41f,0x8b8275,0,u,v);
                Drum(n,radius,radius*.47f,root+tall*.41f,root+tall*.74f,Andesite,0,u,v);
                Drum(n,radius*.47f,radius*.13f,root+tall*.74f,root+tall,Weathered,0,u,v);
            }
            Ratna(x,z,.824f*h,.104f*w,.176f*h,plain?6:12);
            for(int s=0;s<4;s++){
                float angle=s*Mathf.PI*.5f;
                Vector3 P(float u,float lift,float v)=>V(x,0,z)+Rotate(V(u*w,h*lift,v*w),angle);
                // Recessed gallery and pointed entrance frame on each exposed side.
                var centre=P(0,0,.329f);
                Box(.238f*w,.15f*w,.177f*h,.386f*h,Basalt,0,centre.x,centre.z,angle);
                Quad(P(-.071f,.184f,.406f),P(.071f,.184f,.406f),P(.071f,.342f,.406f),P(-.071f,.342f,.406f),0x292927);
                m.Tri(World(P(-.115f,.386f,.406f)),World(P(.115f,.386f,.406f)),World(P(0,.471f,.352f)),Weathered);
                if(order==0 || (order==1 && s==3) || (order==2 && s==1)){
                    // The broad outer stair sits on a pair of stone cheeks. Stretch
                    // the rear bearing through the projecting gallery foundation.
                    for(int sign=-1;sign<=1;sign+=2){
                        float u=sign*.075f,v=sign*.105f;
                        var toe=P(u,.033f,.661f);var tip=P(v,.033f,.661f);
                        var head=P(u,.216f,.407f);var heel=P(v,.216f,.407f);
                        Quad(toe,tip,heel,head,Weathered);
                        Quad(P(v,-.021f,.661f),tip,heel,P(v,-.021f,.407f),Basalt,34);
                        Quad(P(u,-.021f,.407f),head,toe,P(u,-.021f,.661f),Andesite,34);
                        Quad(P(u,-.021f,.661f),P(v,-.021f,.661f),tip,toe,Andesite);
                        if(!far){
                            // Fluted horizontal courses, paired makara feet and a curled coping.
                            var foot=P(sign*.091f,0,.661f);
                            Box(.05f*w,.057f*w,-.018f*h,.035f*h,Basalt,34,foot.x,foot.z,angle);
                            var snout=P(sign*.091f,.043f,.666f);
                            Ball(snout.x,snout.y,snout.z,w*.023f,.024f*h,Andesite,34,4,1.35f);
                            for(int k=0;k<9;k++){
                                var a=Vector3.Lerp(tip,heel,k/9f);
                                var b=Vector3.Lerp(tip,heel,(k+1)/9f);
                                Beam(a,b,.067f,k%3==0?Basalt:Andesite,34,4);
                            }
                        }
                    }
                    int n=far?4:Mathf.RoundToInt(h*.184f/.26f);
                    for(int k=0;k<n;k++){
                        float a=.184f*k/n,b=.184f*(k+1)/n;
                        float front=.655f-.245f*k/n,back=.655f-.245f*(k+1)/n;
                        if(far){
                            Quad(P(-.076f,a,front),P(.076f,a,front),P(.076f,b,back),P(-.076f,b,back),Andesite);
                            continue;
                        }
                        Quad(P(-.076f,b,front),P(.076f,b,front),P(.076f,b,back),P(-.076f,b,back),Weathered);
                        Quad(P(-.076f,a,front),P(.076f,a,front),P(.076f,b,front),P(-.076f,b,front),Basalt);
                    }
                }
                if(!plain){
                    for(int sign=-1;sign<=1;sign+=2){
                        var pier=P(sign*.094f,0,.405f);
                        Box(w*.039f,w*.034f,.185f*h,.389f*h,Weathered,0,pier.x,pier.z,angle);
                        for(int k=0;k<4;k++){
                            var q=P(sign*.21f,0,.317f);
                            Box(.067f*w,.053f*w,(.202f+k*.05f)*h,(.24f+k*.05f)*h,0x867e6d,0,q.x,q.z,angle);
                        }
                    }
                    // The entrance surround narrows through successive corbelled offsets.
                    for(int k=0;k<5;k++){
                        float t=k*.2f;
                        var a=P(0,0,.408f-t*.021f);
                        Box(w*(.264f-t*.203f),w*.043f,h*(.37f+t*.084f),h*(.386f+t*.084f),
                            (k&1)==0?Andesite:Weathered,34,a.x,a.z,angle);
                    }
                    // Three projecting relief bays on each shoulder. The base and
                    // lintel depths remain readable from a grazing approach.
                    for(int sign=-1;sign<=1;sign+=2){
                        for(int k=0;k<3;k++){
                            var p=P(sign*(.143f+.051f*k),0,.465f);
                            Box(.043f*w,.023f*w,h*.105f,h*.156f,Basalt,34,p.x,p.z,angle);
                            var q=P(sign*(.143f+.051f*k),0,.48f);
                            Box(.022f*w,.012f*w,h*.117f,h*.145f,Weathered,34,q.x,q.z,angle);
                        }
                    }
                    for(int row=0;row<3;row++){
                        float offset=.277f-row*.046f;
                        var q=P(offset,0,offset);
                        Ratna(q.x,q.z,h*(.453f+.074f*row),w*(.058f-.006f*row),h*.116f,6);
                    }
                }
                if(!far && order<=2){
                    // Exterior parapets continue around the base in short, staggered courses.
                    for(int sign=-1;sign<=1;sign+=2){
                        for(int k=0;k<3;k++){
                            var cap=P(sign*(.16f+k*.047f),0,.435f);
                            float height=h*(k==0?.237f:.224f);
                            Box(w*.04f,w*.063f,h*.161f,height,Andesite,34,cap.x,cap.z,angle);
                            Drum(5,w*.029f,w*.006f,height,height+.035f*h,Weathered,34,cap.x,cap.z);
                        }
                    }
                    var q=P(.358f,0,.358f);
                    Ratna(q.x,q.z,h*.177f,w*.05f,h*.137f,5);
                }
            }
        }
        void PrambananCompound(){
            // Ground centroids of the principal, vehicle and flanking shrines.
            Candi(-35.2f,-.15f,34,47,0);
            Candi(-36.35f,36.65f,21.9f,33,1);
            Candi(-35.45f,-37.25f,21.9f,33,1);
            Candi(13,-.4f,14,25,2);
            Candi(13.75f,-37.55f,13.3f,22,2);
            Candi(13.35f,37.25f,13.1f,22,2);
            // Keep the open passages of the inner wall aligned to the central axis.
            for(int k=0;k<4;k++){
                float a=k*Mathf.PI*.5f;
                for(int s=-1;s<=1;s+=2){
                    var p=V(-9,0,-1)+Rotate(V(s*30,0,54),a);
                    Box(49,1.8f,-2.2f,1.73f,Andesite,0,p.x,p.z,a);
                    Box(49,2.06f,1.72f,1.98f,Weathered,0,p.x,p.z,a);
                    var gate=V(-9,0,-1)+Rotate(V(s*6,0,54),a);
                    Loft(Rect(4,4,-1,gate.x,gate.z),Rect(3.4f,3.4f,4,gate.x,gate.z),Basalt);
                    Loft(Rect(3.9f,3.9f,4,gate.x,gate.z),Rect(1.2f,1.2f,7.4f,gate.x,gate.z),Andesite);
                }
            }
            for(int s=-1;s<=1;s+=2){
                float z=s*46.15f-1.35f;
                Box(7.1f,7.1f,-1,3,Basalt,0,-9.15f,z);
                Box(5.68f,5.68f,3,8,Andesite,0,-9.15f,z);
                for(int j=0;j<4;j++){
                    float w=6-j*1.21f;
                    Loft(Rect(w,w,8+j*1.55f,-9.15f,z),Rect(w-1.51f,w-1.51f,9.55f+j*1.55f,-9.15f,z),Weathered);
                }
                Drum(6,.7f,.14f,14.2f,15.4f,Andesite,0,-9.15f,z);
            }
        }
    }
}
