using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // All three references were interpreted by eye. No image data or textures
    // are needed. Local +Z points from the outer wall toward the street.
    public sealed class PhotoDistrict:Form {
        public enum Profile { SalmonCourt, RelayOffice, DormerFlats, StairCourt }
        const int Frame=0x292f36,Stone=0xd2b39e,Salmon=0xab625e,Aluminium=0xb2b5b3,Enamel=0xe2dbcf;
        readonly int seed;
        readonly bool complete;
        PhotoDistrict(Batch b,Vector3 p,float angle,int stamp,bool full):base(b,p,angle){seed=stamp;complete=full;}
        void Sheet(float x,float y,float width,float height,float z,int col,int style=0){
            float l=x-width*.5f,r=x+width*.5f;
            Quad(V(l,y,z),V(r,y,z),V(r,y+height,z),V(l,y+height,z),col,style);
        }
        void Bar(Vector3 a,Vector3 b,float r,int c)=>Beam(a,b,r,c,0,4);
        void Sash(float x,float y,float half,float h,float z,float swing){
            // Top hinge, tilted glass, black perimeter and two restraint arms.
            Vector3 left=V(x-half,y+h,z),right=V(x+half,y+h,z);
            Vector3 travel=V(0,-h*Mathf.Cos(swing),h*Mathf.Sin(swing));
            Vector3 a=left+travel,b=right+travel;
            Quad(a,b,right,left,0x7f969f,18);
            Bar(left,right,.028f,Frame);Bar(a,b,.037f,Frame);
            Bar(a,left,.03f,Frame);Bar(b,right,.03f,Frame);
            Bar(left-Vector3.up*h*.81f,left+travel*.68f,.018f,Aluminium);
            Bar(right-Vector3.up*h*.81f,right+travel*.68f,.018f,Aluminium);
        }
        void FrameSet(float x,float y,float w,float h,float z,int count,int ix,bool transom=true){
            int salt=unchecked(seed*113+ix*4099);
            float a=x-w*.5f,b=x+w*.5f;
            float lip=.095f,back=z-lip;
            Sheet(x,y,w,h,back,Frame);
            // Four plaster returns, dark sill and transom. Each pane is a
            // separate reflecting or illuminated surface behind the wall line.
            Quad(V(a,y,z),V(b,y,z),V(b,y,back),V(a,y,back),0xb6aba4);
            Quad(V(b,y+h,z),V(a,y+h,z),V(a,y+h,back),V(b,y+h,back),0x625953);
            Quad(V(a,y,z),V(a,y,back),V(a,y+h,back),V(a,y+h,z),0x857d76);
            Quad(V(b,y,back),V(b,y,z),V(b,y+h,z),V(b,y+h,back),0x938881);
            float pitch=(w-.08f)/count;
            bool lit=((salt>>2)&7)==2 || (salt&47)==17;
            float span=transom?h*.77f:h;
            for(int i=0;i<count;i++){
                int variation=(salt*17+i*21+(salt>>5))&7;
                int tint=variation<=1?0x35414a:variation==2?0x839297:variation<5?0x556169:0x46515e;
                float cx=a+.04f+pitch*(i+.5f);
                Sheet(cx,y+.067f,pitch-.066f,span-.124f,back+.012f,lit?0xa59576:tint,lit?9:18);
                if(transom)Sheet(cx,y+span+.023f,pitch-.067f,h-span-.084f,back+.015f,0x42494d,18);
                uint key=unchecked((uint)(salt*971+i*1367));
                key=(key^(key>>15))*0x2c1b3c6dU;
                key^=key>>12;
                if(!lit && h>1.12f && (key%17)==0 && pitch>.68f){
                    Sheet(cx,y+.064f,pitch-.071f,span-.12f,back+.017f,0x171d23);
                    Sash(cx,y+.063f,pitch*.48f,span-.13f,back+.046f,.24f+.09f*(key%4));
                }else if((key&7)<3){
                    float drop=span*(.19f+.083f*((key>>5)%8));
                    float lo=y+span-drop-.055f;
                    int blind=(key&8)==0?0xb5a48c:0x746b65;
                    Sheet(cx,lo,pitch-.078f,drop,back+.025f,blind);
                    Sheet(cx,lo,pitch-.078f,.031f,back+.034f,0x423f3e);
                    int lines=complete?Mathf.Min(13,(int)(drop/.087f)):2;
                    for(int k=1;k<=lines;k++)
                        Sheet(cx,lo+k*drop/(lines+1),pitch-.079f,.011f,back+.033f,0x595854);
                }
                if(complete && i>0)Box(.049f,.042f,y+.035f,y+h-.03f,Frame,0,cx-.5f*pitch,back+.028f);
            }
            if(complete && transom)Box(w,.046f,y+span-.043f,y+span+.02f,Frame,0,x,back+.026f);
        }
        void Pipe(float x,float y,float end,float z){
            Bar(V(x,y,z),V(x,end,z),.054f,0xc8a692);
            for(float k=y+.68f;k<end-.08f;k+=3.11f)Box(.13f,.17f,k,k+.06f,0x997869,0,x,z-.017f);
        }
        void Cooler(float x,float y,float z){
            Box(.87f,.34f,y,y+.55f,Enamel,0,x,z+.17f);
            float cx=x-.11f,cy=y+.276f;
            Vector3 o=V(cx,cy,z+.349f);
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6,d=(i+1)*Mathf.PI/6;
                Vector3 u=V(Mathf.Cos(a),Mathf.Sin(a),0),v=V(Mathf.Cos(d),Mathf.Sin(d),0);
                m.Tri(World(o),World(o+u*.228f),World(o+v*.228f),0x484a4d);
                if(i%2==0)m.Tri(World(o+V(0,0,.008f)),World(o+u*.2f+V(0,0,.008f)),World(o+v*.151f+V(0,0,.008f)),0x777b7d);
            }
            Sheet(cx,cy-.04f,.08f,.08f,z+.37f,Aluminium);
            Sheet(x+.29f,y+.39f,.13f,.048f,z+.347f,0x8c3c35);
            for(int i=-1;i<=1;i+=2){
                float p=x+.31f*i;
                Bar(V(p,y-.32f,z-.04f),V(p,y-.013f,z+.318f),.023f,0x575b5b);
                Bar(V(p,y-.014f,z-.04f),V(p,y-.014f,z+.372f),.024f,Steel);
                Bar(V(p,y-.34f,z-.012f),V(p,y+.065f,z-.012f),.022f,Dark);
            }
            if(!complete)return;
            for(int i=-4;i<=4;i++)Sheet(cx,cy+i*.044f,2*Mathf.Sqrt(.052f-i*i*.001936f),.009f,z+.373f,0x959592);
            Bar(V(x+.42f,y+.1f,z+.14f),V(x+.58f,y-.14f,z+.06f),.023f,0x746657);
        }
        void Laundry(float x,float y){
            for(int i=-1;i<=1;i+=2){
                float u=x+.85f*i;
                Bar(V(u,y,.17f),V(u,y,1.28f),.023f,Aluminium);
                Bar(V(u,y-.57f,.17f),V(u,y,1.17f),.022f,Aluminium);
            }
            for(int j=0;j<3;j++){
                float z=.62f+j*.29f;
                Bar(V(x-.94f,y,z),V(x+.94f,y,z),.022f,Aluminium);
                float u=x-.51f+.52f*j;
                int c=j==0?0xbec3bb:j==1?0x394456:0x9f5b55;
                Bar(V(u,y,z),V(u-.23f,y-.14f,z),.013f,Enamel);
                Bar(V(u,y,z),V(u+.23f,y-.14f,z),.013f,Enamel);
                for(int k=0;k<4;k++){
                    float a=u-.233f+k*.117f;
                    Vector3 v=V(a,y-.136f,z+(k%2)*.046f);
                    Vector3 w=V(a+.117f,y-.136f,z+((k+1)%2)*.046f);
                    Quad(v,w,w+V(.11f,-.58f-j*.055f,.085f),v+V(.11f,-.58f-j*.055f,.085f),c);
                }
            }
        }
        void ProjectingBay(float x,float y,float w,float h,int n){
            float sill=Mathf.Clamp(h*.426f,1.17f,1.48f);
            Box(w,1.56f,y,y+sill,Stone,0,x,.819f);
            Quad(V(x-w*.5f,y,.05f),V(x+w*.5f,y,.05f),V(x+w*.5f,y,1.6f),V(x-w*.5f,y,1.6f),0x5a4c46);
            Sheet(x,y,w,.067f,1.603f,0x8e7163);
            if(n==46){
                for(int side=-1;side<=1;side+=2){
                    float u0=x+side*(w*.5f-.34f);
                    Box(.17f,1.44f,y-.21f,y,0x99816f,0,u0,.78f);
                    Bar(V(u0,y-.6f,.08f),V(u0,y-.2f,1.02f),.067f,0x99816f);
                }
            }
            Sheet(x,y+sill,w,.055f,1.48f,0x4f4643);
            Box(w,1.4f,y+h-.14f,y+h,0xc0a18e,0,x,.745f);
            Box(.115f,1.32f,y+sill,y+h-.14f,Stone,0,x-w*.5f+.058f,.71f);
            Box(.115f,1.32f,y+sill,y+h-.14f,Stone,0,x+w*.5f-.058f,.71f);
            FrameSet(x,y+sill,w-.22f,h-sill-.13f,1.446f,Mathf.Max(4,Mathf.RoundToInt(w/1.13f)),n);
            float u=x+w*.5f+.4f;
            Box(.8f,1.19f,y,y+.14f,Stone,0,u,.63f);
            Sheet(u,y+.17f,.7f,.91f,1.11f,0x554b45);
            for(int i=0;i<8;i++){
                float a=y+.18f+i*.114f;
                Quad(V(u-.36f,a,1.236f),V(u+.36f,a,1.236f),V(u+.36f,a+.078f,1.17f),V(u-.36f,a+.078f,1.17f),0xc1ac9d);
            }
            Box(.055f,.071f,y+.14f,y+1.1f,Enamel,0,u+.37f,1.2f);
        }
        void Ladder(float x,float h){
            float y0=Mathf.Max(3.8f,h-11.6f);
            for(int k=-1;k<=1;k+=2){
                float p=x+k*.287f;
                Bar(V(p,y0,.45f),V(p,h+1.25f,.45f),.03f,Dark);
                for(float y=y0+.3f;y<h;y+=2.38f)Bar(V(p,y,.1f),V(p,y,.45f),.024f,Dark);
            }
            for(float y=y0+.17f;y<h+.1f;y+=.318f)Bar(V(x-.29f,y,.45f),V(x+.29f,y,.45f),.02f,Dark);
            for(float y=h-2.9f;y<h+1.28f;y+=.825f){
                for(int j=0;j<8;j++){
                    float a=j*Mathf.PI/8,d=(j+1)*Mathf.PI/8;
                    Bar(V(x+.39f*Mathf.Cos(a),y,.43f+.57f*Mathf.Sin(a)),V(x+.39f*Mathf.Cos(d),y,.43f+.57f*Mathf.Sin(d)),.019f,Dark);
                }
            }
            for(int j=1;j<4;j++){
                float a=j*Mathf.PI/4;
                Vector3 v=V(x+.39f*Mathf.Cos(a),h-2.91f,.43f+.57f*Mathf.Sin(a));
                Bar(v,v+Vector3.up*4.17f,.018f,Dark);
            }
        }
        void Radio(float x,float h){
            var org=V(x,h,-2.44f);
            for(int i=0;i<3;i++){
                Vector3 a=org+Polar(.31f,0,i*2.0944f),b=org+Polar(.31f,0,(i+1)*2.0944f);
                Bar(a,a+Vector3.up*6.6f,.038f,Steel);
                for(int k=0;k<7;k++){
                    var u=a+Vector3.up*(k*.9f);
                    Bar(u,b+Vector3.up*(k*.9f),.024f,Steel);
                    Bar(u,b+Vector3.up*((k+1)*.9f),.019f,Steel);
                }
                float angle=i*2.0944f;
                for(int k=0;k<2;k++){
                    Vector3 q=org+Polar(.85f,3.37f+1.89f*k,angle);
                    Bar(a+Vector3.up*(3.37f+1.89f*k),q,.046f,Steel);
                    Box(.17f,.44f,q.y-.68f,q.y+.68f,Enamel,0,q.x,q.z,angle);
                }
                Bar(a+Vector3.up*4.3f,org+Polar(2.11f,0,angle),.014f,Steel);
            }
            Bar(org,org+Vector3.up*7.92f,.03f,Enamel);
        }
        void Office(float w,float h,int n){
            float axis=-w*.386f,core=w*.207f,from=axis+core*.5f;
            float pitch=(h-.55f)/n;
            int bays=Mathf.Clamp(Mathf.FloorToInt((w*.5f-from)/3.04f),4,15);
            float span=(w*.5f-from)/bays;
            Box(core,.49f,-.23f,h+.12f,0x383f47,0,axis,.28f);
            for(int i=0;i<6;i++){
                float x=axis+core*(i-2.5f)/6;
                Sheet(x,.12f,core/6-.055f,h-.11f,.542f,0x273945,18);
                Box(.052f,.12f,.06f,h+.12f,Aluminium,0,x+core/12,.56f);
            }
            for(int j=0;j<n;j++){
                float y=j*pitch;
                if(j>0)Box(w*.5f-from,.44f,y-.113f,y+.055f,0xc4c5c1,0,(from+w*.5f)*.5f,.257f);
                for(int k=0;k<bays;k++){
                    float x=from+span*(k+.5f);
                    if(j==0 && Math.Abs(x)<4.9f)continue;
                    FrameSet(x,y+pitch*.44f,span*.79f,pitch*.346f,.247f,2,j*49+k,false);
                    int key=unchecked((j*719+k*197+seed)*113);
                    if(j>0 && ((key^(key>>7))&7)==0)
                        Cooler(x+((key&1)==0?-.43f:.27f),y+.39f+.094f*((key>>2)&3),.084f);
                }
            }
            for(int i=2;i<bays;i+=2)Box(.178f,.185f,0,h,0x999da0,0,from+i*span,.23f);
            Box(w,.38f,h-.66f,h+.08f,0xb4b7bb,0,0,.2f);
            Box(3.22f,3.13f,h,h+2.81f,0x9c9fa2,0,axis,-1.92f);
            Sheet(axis,h+.95f,1.32f,.69f,-.34f,Frame);
            for(int j=0;j<2;j++)Box(4.13f-j*.92f,3.93f-j*.72f,h+2.71f+j*.47f,h+2.86f+j*.47f,Aluminium,0,axis,-1.92f);
            Box(2.22f,2.26f,h+2.8f,h+3.2f,Dark,0,axis,-1.92f);
            Radio(-.116f*w,h);
        }
         void Dormers(float w,float h){
            float edge=w*.5f;
            Box(w+.22f,.52f,h-.18f,h+.03f,Enamel,0,0,.17f);
            Quad(V(-edge,h,.3f),V(edge,h,.3f),V(edge,h+1.83f,-1.68f),V(-edge,h+1.83f,-1.68f),0x712e31,17);
            Box(w,.12f,h+1.8f,h+1.89f,0x592529,0,0,-1.64f);
            for(int k=-1;k<=1;k++){
                float x=w*.306f*k;
                Box(2.09f,1.72f,h+.07f,h+1.4f,Enamel,0,x,-.74f);
                FrameSet(x,h+.19f,1.59f,1.04f,.243f,2,k+81,false);
                m.Tri(World(V(x-1.09f,h+1.4f,.13f)),World(V(x+1.09f,h+1.4f,.13f)),World(V(x,h+2.13f,.13f)),Enamel);
                for(int side=-1;side<=1;side+=2){
                    var basePt=V(x+1.21f*side,h+1.36f,.27f);
                    var ridge=V(x,h+2.19f,.27f);
                    Quad(basePt,ridge,ridge+Vector3.back*2.22f,basePt+Vector3.back*2.22f,0x953e3c);
                }
            }
        }
        void Apartments(float w,float h,Profile type){
            bool stair=type==Profile.StairCourt;
            bool dorm=type==Profile.DormerFlats;
            int floors=Mathf.Clamp(Mathf.RoundToInt(h/3.12f),4,14);
            int bays=Mathf.Clamp(Mathf.RoundToInt(w/4.12f),4,12);
            float pitch=h/floors,span=(w-.87f)/bays;
            float end=w*.5f-.51f;
            for(int j=0;j<floors;j++){
                float y=j*pitch;
                if(j%3==0 && !dorm)Sheet(0,y+.03f,w,.38f,.081f,Salmon);
                for(int k=0;k<bays;k++){
                    float x=(k-(bays-1)*.5f)*span;
                    if(j==0 && Math.Abs(x)<3.59f)continue;
                    if(!dorm && !stair && j>=2 && k>=bays-2)continue;
                    if(stair && k==bays-1)continue;
                    float glass=span*(stair && k==0?.35f:.59f);
                    FrameSet(x,y+.87f,glass,pitch*.546f,.216f,2,j*15+k);
                    if(dorm && (j*5+k)%4==2){
                        for(int bar=-5;bar<=5;bar++)Sheet(x+bar*glass/11,y+.79f,.031f,pitch*.596f,.279f,0xa29b86);
                    }
                    int unit=unchecked((j*449+k*157+seed)*127);
                    if(j>0 && ((unit^(unit>>7))&7)<2){
                        bool side=(unit&4)==0 && span-glass>1.73f;
                        float offset=side?-.5f*(glass+1.04f):.46f*((unit&3)-1.5f);
                        Cooler(x+offset,y+(side?1.17f:.21f)+((unit>>4)&3)*.031f,.084f);
                    }
                }
                if(!dorm && !stair && j>=2){
                    float width=Mathf.Min(9.1f,2*span-.95f);
                    ProjectingBay(end-width*.5f-.91f,y,width,pitch,j*23);
                    if(j%4==3)Laundry(end-width-2.32f,y+2.05f);
                }
            }
            if(stair){
                Box(w,.46f,h-.59f,h+.48f,Salmon,0,0,.203f);
                Ladder(end-.67f,h);
            }else if(dorm)Dormers(w,h);
            else Box(w,.52f,h-.15f,h+.23f,Stone,0,0,.22f);
            Pipe(-end,.16f,h,.176f);Pipe(end,.08f,h,.19f);
            if(!stair && !dorm)Pipe(end-.27f,.18f,h,.189f);
        }
        void Front(float w,float h,Profile type){
            bool office=type==Profile.RelayOffice;
            int c=office?0xa7abb0:type==Profile.DormerFlats?0xbfb299:Stone;
            Sheet(0,-.45f,w,h+.45f,.047f,c);
            if(office)Office(w,h,Mathf.Clamp(Mathf.RoundToInt(h/3.97f),4,12));
            else Apartments(w,h,type);
        }
        // Keep the complete facade or none. Every vertex retains the lot's damage ID.
        public static bool Add(Batch target,Vector3 basePoint,float angle,float width,float height,
                               int stamp,Profile profile,int budget){
            if(width<16 || height<13 || height>46 || width>52 || budget<1800)return false;
            int start=target.V.Count,tri=target.Triangles;
            new PhotoDistrict(target,basePoint,angle,stamp,false).Front(width,height,profile);
            if(target.Triangles-tri<=budget)return true;
            target.UndoFacade(start,tri);
            return false;
        }
        public static Batch Preview(string id){
            var type=(Profile)Enum.Parse(typeof(Profile),id);
            bool office=type==Profile.RelayOffice;
            float w=office?38:24,h=office?25:type==Profile.DormerFlats?15.6f:24.8f,d=14;
            var b=new Batch();
            var model=new PhotoDistrict(b,Vector3.zero,0,3,true);
            int tint=office?0xa6abb0:type==Profile.DormerFlats?0xbfb299:Stone;
            model.Box(w,d,0,h,tint,0,0,-d*.5f);
            model.Front(w,h,type);
            model.Box(w-.14f,d-.16f,h,h+.035f,0x858585,6,0,-d*.5f);
            model.Box(w,.19f,h,h+.52f,tint,0,0,-d+.09f);
            for(int side=-1;side<=1;side+=2)model.Box(.19f,d,h,h+.51f,tint,0,side*(w*.5f-.09f),-d*.5f);
            model.Box(3.9f,3.1f,h+.03f,h+2.26f,tint,0,w*.27f,-9);
            model.Box(4.25f,3.36f,h+2.26f,h+2.39f,0x847b72,0,w*.27f,-9);
            model.FrameSet(w*.27f,h+.65f,2,.94f,-7.31f,3,196,false);
            for(int k=0;k<3;k++){
                float cx=-4+k*1.65f;
                model.Box(1.36f,2.1f,h+.03f,h+1.1f,0xadb3b4,0,cx,-9);
                model.Drum(10,.56f,.56f,h+1.1f,h+1.18f,Dark,0,cx,-9);
                for(int j=0;j<4;j++)model.Sheet(cx,h+.21f+.19f*j,1.12f,.097f,-7.94f,0x5c686b);
            }
            model.Bar(V(-4,h+.47f,-7.7f),V(w*.27f,h+.47f,-7.7f),.104f,Steel);
            model.Box(5,.46f,0,3.01f,Frame,0,0,.18f);
            model.FrameSet(0,.12f,4.79f,2.83f,.528f,4,91);
            model.Box(5.81f,1.53f,3.03f,3.2f,Dark,0,0,.65f);
            for(int s=-1;s<=1;s+=2){
                var side=new PhotoDistrict(b,V(w*.5f*s,0,-d*.5f),-s*Mathf.PI*.5f,53,true);
                int floors=Mathf.RoundToInt(h/(office?4:3.16f));
                for(int j=0;j<floors;j++){
                    if(!office && j%3==0)side.Sheet(0,j*h/floors,d,.38f,.037f,Salmon);
                    for(int k=-1;k<2;k++){
                        float x=3.62f*k,y=j*h/floors;
                        side.FrameSet(x,y+.86f,k==1?1.32f:2.13f,1.63f,.17f,2,31*j+k);
                        if((k+j+3)%4==0)side.Cooler(x,y+.17f,.032f);
                    }
                }
                if(s>0 && type!=Profile.StairCourt)side.Ladder(-5.69f,h);
                side.Pipe(5.5f,.07f,h,.15f);
            }
            return b;
        }
        public static void Check(){
            foreach(Profile p in Enum.GetValues(typeof(Profile))){
                var b=Preview(p.ToString());
                if(b.Triangles<1000 || b.Triangles>19000)throw new Exception(p+" preview budget");
                foreach(var v in b.V)if(!(v.sqrMagnitude<4000))throw new Exception(p+" preview bounds");
                var target=new Batch{Seed=17};
                if(!Add(target,Vector3.zero,0,24,24.8f,29,p,12000))throw new Exception(p+" full detail");
                if(Add(target,Vector3.zero,0,50,44,63,p,1800))throw new Exception(p+" budget");
            }
        }
    }
    public sealed partial class Batch {
        internal void UndoFacade(int start,int tri){
            int n=V.Count-start;
            V.RemoveRange(start,n);Normals.RemoveRange(start,n);uv.RemoveRange(start,n);
            paramsUV.RemoveRange(start,n);colours.RemoveRange(start,n);
            indices.RemoveRange(3*tri,indices.Count-3*tri);
        }
    }
    public sealed partial class District {
        int photoAttempts;
        public int PhotoFacades{get;private set;}
        bool PhotoFront(Feature f,List<Vector2> plan,Vector2 center,Vector2 normal,float heading,float width,
                        float height,float ground,bool apartments,int stamp){
            if(photoAttempts>=10 || StreetTriangles+1800>StreetBudget || width<16 || width>52 ||
               height<13 || height>46 || (f.Year>0 && f.Year<1960))return false;
            bool region=G.Lat>=21.5 && G.Lat<=45.9 && G.Lon>=107.5 && G.Lon<123.9 ||
                        G.Lat>=33 && G.Lat<39 && G.Lon>125 && G.Lon<130;
            if(!region)return false;
            bool office=f.Class=="office" || f.Sub=="office" || f.Class=="commercial" || f.Sub=="commercial" ||
                        f.Class=="university" || f.Class=="school" || f.Sub=="school";
            bool general=(f.Class=="" || f.Class=="building") && f.Sub=="";
            if(!apartments && !office && (!general || (stamp&3)==0))return false;
            if(general && width>28 && (stamp&1)==0)office=true;
            var axis=new Vector2(normal.y,-normal.x);
            for(int i=-4;i<=4;i++){
                var x=center+axis*(width*.111f*i);
                if(!Fits(plan,x-normal*.49f,0) || Fits(plan,x+normal*1.62f,0))return false;
            }
            var profile=office?PhotoDistrict.Profile.RelayOffice:
                (stamp&7)==3?PhotoDistrict.Profile.StairCourt:
                (stamp&3)==2 && height<24?PhotoDistrict.Profile.DormerFlats:PhotoDistrict.Profile.SalmonCourt;
            if(office && !Fits(plan,center-axis*width*.35f-normal*2.5f,2.06f))return false;
            if(profile==PhotoDistrict.Profile.DormerFlats && !Fits(plan,center-normal*2.5f,2))return false;
            photoAttempts++;
            int old=Details.Triangles;
            if(!PhotoDistrict.Add(Details,new Vector3(center.x,ground,center.y),heading,width-.05f,height,
                    stamp,profile,StreetBudget-StreetTriangles))return false;
            PhotoFacades++;StreetTriangles+=Details.Triangles-old;return true;
        }
    }
}
