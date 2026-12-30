using UnityEngine;

namespace ReCivil {
    // A switchable historical skyline. The two centres and grid bearing follow
    // the memorial pool polygons in the WGS84 water layer, not the new tower.
    public sealed class Classic:Form {
        public static readonly Mark[] Towers={
            new Mark("OldNorth","Original WTC · North Tower",40.712140,-74.013176,47,526.7f,-29.3f),
            new Mark("OldSouth","Original WTC · South Tower",40.711030,-74.013082,47,415.1f,-29.3f)
        };
        public static bool InPlaza(Grid grid,Vector2 p){
            if(System.Math.Abs(grid.Lat-40.712)>.025 || System.Math.Abs(grid.Lon+74.013)>.03)return false;
            var v=p-grid.Local(Towers[0].Lat,Towers[0].Lon);
            float x=.87207f*v.x-.48938f*v.y,z=.48938f*v.x+.87207f*v.y;
            return x>=-82 && x<=190 && z>=-168 && z<=100;
        }
        Classic(Batch b,Vector3 p,Mark item):base(b,p,item.Angle){}
        public static void Tower(Batch b,Vector3 p,Mark item,bool far){
            new Classic(b,p,item).Build(item==Towers[0],far);
        }
        public static void BuildPlaza(District district,Vector3 origin){
            district.Icons.Seed=district.FarIcons.Seed=1111;
            new Classic(district.Icons,origin,Towers[0]).Plaza(false);
            new Classic(district.FarIcons,origin,Towers[0]).Plaza(true);
            void annex(string name,float x,float z,float w,float d,float h,bool hotel=false){
                var part=new District.Structure();
                new Classic(part.Near,origin,Towers[0]).PlazaBlock(x,z,w,d,h,false,hotel);
                new Classic(part.Far,origin,Towers[0]).PlazaBlock(x,z,w,d,h,true,hotel);
                district.Register(part,name,origin.y);
            }
            annex("Vista",-22,-104,30,111,73,true);
            annex("OldWTC4",144,-133,78,53,36);
            annex("OldWTC4East",161,-84,44,44,36);
            annex("OldWTC5",147,57,75,65,36);
            annex("OldWTC5East",171,-1,27,50,36);
            annex("OldCustoms",-28,65,90,49,28);
        }
        Vector3[] Plan(float h,float r){
            float t=r-1.52f;
            return new[]{V(-t,h,r),V(t,h,r),V(r,h,t),V(r,h,-t),V(t,h,-r),V(-t,h,-r),V(-r,h,-t),V(-r,h,t)};
        }
        const int silver=0xcdcbc4,metal=0xa29f97,stone=0xc5bbac,seal=0x29363e,lit=0xffd599;
        // Flat flanges over the atlas repeat. The narrow return on either side
        // adds a real recess without modelling tens of thousands of window panes.
        void Flange(float a,float x,float y,float h,float r,float w,float depth,int color){
            Vector3 point(float dx,float dy,float dz)=>Rotate(V(x+dx,dy,r+dz),a);
            var b=point(-w,y,depth);var c=point(w,y,depth);var up=Vector3.up*(h-y);
            var d=point(-w,y,0);var e=point(w,y,0);
            Quad(b,c,c+up,b+up,color);
            Quad(d,b,b+up,d+up,metal);
            Quad(c,e,e+up,c+up,metal);
        }
        void Front(float a,float roof){
            void slab(float x,float z,float w,float d,float y,float h,int col,int kind=0){
                var c=Rotate(V(x,0,z),a);
                Box(w,d,y,h,col,kind,c.x,c.z,a);
            }
            for(int j=-28;j<=28;j++)Flange(a,j*1.0572f,21.36f,roof-.41f,31.6f,.137f,.247f,silver);
            for(int j=-1;j<=1;j+=2)Flange(a,j*30.06f,1,roof,31.24f,.235f,.69f,silver);
            // Three independent glazed entrance bays behind the arcade.
            for(int i=-1;i<=1;i++){
                float x=i*15.86f;
                slab(x,32.2f,9.02f,4.3f,5.12f,5.53f,silver);
                slab(x,34.35f,8.81f,.14f,5.12f,5.27f,lit,5);
                for(int k=-1;k<=1;k++){
                    float c=x+k*3.17f;
                    slab(c,30.87f,2.58f,.42f,1,4.57f,0x788b95,9);
                    slab(c,31.13f,.095f,.11f,1,4.64f,metal);
                    slab(c,31.13f,2.63f,.11f,3.77f,3.91f,silver);
                }
            }
            for(int i=0;i<4;i++)slab(0,30.75f,60,.27f,5.63f+i*3.8f,5.81f+i*3.8f,metal);
            // Thin louvres over the four two-storey mechanical floors.
            foreach(float height in new[]{27.5f,155.1f,282.7f,roof-13.5f})
                for(int j=0;j<6;j++)slab(0,31.81f,60.34f,.088f,height+.54f+j*1.33f,height+.69f+j*1.33f,0x7f827f);
            // Glazing at the restaurant or observation level.
            slab(0,31.69f,59.9f,.15f,roof-18,roof-14,0x445562,9);
            slab(0,31.75f,60.01f,.15f,roof-14.23f,roof-14,lit,5);
        }
        void PlazaBlock(float x,float z,float w,float d,float height,bool far,bool hotel=false){
            int wall=hotel?0xb7ad9f:0x5f5953;
            Box(w-3,d-3,-4,5.1f,0x556777,9,x,z);
            Box(w,d,5.1f,height,wall,hotel?2:4,x,z);
            Box(w+.42f,d+.42f,height-1,height+.18f,wall,0,x,z);
            Box(w-3,d-3,height+.17f,height+.27f,0x706e68,6,x,z);
            if(far)return;
            Box(w+.32f,d+.32f,5.12f,5.37f,lit,5,x,z);
            if(!hotel)for(float y=8.15f;y<height-1;y+=3.88f)
                Box(w+.31f,d+.31f,y,y+1.06f,0x635956,0,x,z);
            for(int side=0;side<4;side++){
                float a=side*Mathf.PI*.5f;
                float along=side%2==0?w:d,across=side%2==0?d:w;
                int bays=Mathf.CeilToInt(along/(hotel?4.2f:7.85f));
                for(int i=0;i<=bays;i++){
                    var c=Rotate(V((along-.74f)*(i/(float)bays-.5f),0,across*.5f-.22f),a);
                    Box(.88f,.88f,0,height,hotel?silver:wall,0,x+c.x,z+c.z);
                }
            }
            Box(w*.51f,d*.33f,height+.23f,height+2.4f,metal,17,x,z);
            for(int i=-2;i<=2;i++){
                float u=x+i*w*.085f;
                Box(w*.071f,3,height+2.4f,height+3.34f,seal,26,u,z);
            }
        }
        // Coordinates are in the North Tower frame. The southern tower is
        // approximately (+67,-104), on a separate, terrain-adjusted footing.
        void Plaza(bool far){
            Box(261,253,-6,.19f,0xbbafa1,15,53,-35);
            const float x=77,z=-13;
            int n=far?16:48;
            // Concentric paving and a shallow pool centred on the bronze sphere.
            for(int k=0;k<3;k++){
                float radius=33-k*7.5f;
                Drum(n,radius,radius,.2f+k*.054f,.25f+k*.054f,0x897e73,0,x,z);
                Drum(n,radius-.72f,radius-.72f,.25f+k*.054f,.263f+k*.054f,stone,15,x,z);
            }
            Drum(n,14,14,.35f,1.13f,0x918779,0,x,z);
            Drum(n,13.15f,13.15f,1.13f,1.21f,0x659297,0,x,z);
            Drum(n,4.9f,4.2f,1.21f,1.9f,0x454646,0,x,z);
            Ball(x,5.48f,z,3.85f,3.81f,0x997748,0,far?6:12);
            if(far)return;
            for(int j=0;j<16;j++){
                float a=j*Mathf.PI/8;
                var c=V(x,0,z);
                var b=c+Polar(11.85f,1.22f,a);
                var mid=c+Polar(8.46f,2.56f,a);
                Beam(b,mid,.088f,0xb8dee4,0,3);
                Beam(mid,c+Polar(5.72f,1.22f,a),.081f,0xb8dee4,0,3);
                Drum(5,.23f,.23f,1.22f,1.35f,lit,5,b.x,b.z);
                var prior=c+Polar(.38f,1.82f,a);
                for(int k=1;k<=8;k++){
                    float u=k*Mathf.PI/8;
                    var next=c+Polar(3.87f*Mathf.Sin(u),5.48f-3.81f*Mathf.Cos(u),a+.19f*u);
                    Beam(prior,next,.057f,0x655036,0,3);prior=next;
                }
                var p=c+Polar(36,.23f,a);
                Beam(p,p+V(0,4.21f,0),.088f,seal,0,4);
                Drum(6,.23f,.39f,4.43f,4.82f,lit,5,p.x,p.z);
                if(j%2==1)Box(4.5f,1.35f,.23f,.87f,stone,15,p.x,p.z,a+Mathf.PI/2);
            }
        }
        void Build(bool north,bool far){
            float roof=north?417:415.1f;
            const int alloy=0xc1beb6,rim=0xbab8b0,slate=0x333e46;
            m.Seed=north?1111:2222;

            Box(76,76,-4,.53f,0xb6ac9e,15);
            Box(68,68,.52f,1.03f,0xd1cdc1,15);
            Loft(Plan(1,30.6f),Plan(21.7f,30.6f),0x414e57,9,false);
            Loft(Plan(21.6f,31.65f),Plan(roof,31.65f),alloy,25,true,21.6f);
            foreach(float y in new[]{27.5f,155.1f,282.7f,roof-13.5f}){
                Loft(Plan(y,31.79f),Plan(y+8.22f,31.79f),slate,26,false,y);
                Loft(Plan(y+8.22f,31.84f),Plan(y+8.72f,31.84f),rim,0,false);
            }
            Loft(Plan(roof-1.4f,31.89f),Plan(roof,31.89f),alloy,0,false);
            Box(59,59,roof-.05f,roof+.05f,0x464951,6);
            for(int side=0;side<4;side++)
                m.ObstructionHead(World(Rotate(V(29,roof+.21f,29),side*Mathf.PI*.5f)));
            if(!far){
                for(int side=0;side<4;side++){
                    float a=side*Mathf.PI*.5f;
                    Front(a,roof);
                    for(int col=-9;col<=9;col++){
                        float x=col*3.19f;
                        var lo=Rotate(V(x,1,31.23f),a);var hi=Rotate(V(x,12.1f,31.23f),a);
                        Flange(a,x,lo.y,hi.y,30.45f,.52f,1.22f,alloy);
                        for(int branch=-1;branch<=1;branch++) {
                            var u=Rotate(V(x+branch*1.065f,17.2f,31.51f),a);
                            var joint=Rotate(V(x+branch*.72f,13.92f,31.43f),a);
                            Beam(hi,joint,.324f,silver,0,4);
                            Beam(joint,u,.249f,alloy,0,4);
                            Beam(u,u+Vector3.up*4.75f,.245f,alloy,0,4);
                        }
                    }
                    for(int s=-1;s<=1;s+=2){
                        var corner=Rotate(V(s*30.1f,1,31.61f),a);
                        Beam(corner,corner+Vector3.up*(roof-1),.34f,rim,0,4);
                    }
                    var lamp=Rotate(V(29,roof,29),a);
                    Beam(lamp,lamp+Vector3.up*.42f,.35f,0x71221d,0,4);
                }
                for(int sign=-1;sign<=1;sign+=2)for(int i=-2;i<=2;i++){
                    Box(5.2f,3.5f,roof,roof+1.37f,0x999795,26,i*7f,25*sign);
                    Drum(8,1.33f,1.33f,roof+1.37f,roof+1.53f,seal,0,i*7f,25*sign);
                }
            }
            if(north){
                Drum(12,5.1f,3.4f,roof,roof+5,0x6a6761);
                Drum(10,1.94f,.93f,roof+5,490,0xaaa79c);
                Drum(8,.84f,.38f,490,526.7f,0xdcd9d5);
                if(!far){
                    for(int j=0;j<12;j++){
                        float h=roof+4.7f+j*5.54f;
                        float radius=3.32f-j*.12f;
                        Drum(8,radius,radius,h,h+.39f,slate);
                        for(int k=0;k<4;k++){
                            float t=k*Mathf.PI*.5f;
                            var p=Polar(radius,h,t);
                            var q=Polar(radius-.12f,h+5.54f,t+Mathf.PI*.5f);
                            Beam(p,q,.11f,silver,0,3);
                            Beam(p,Polar(radius-.12f,h+5.54f,t),.15f,silver,0,4);
                        }
                    }
                    for(int i=0;i<4;i++){
                        float angle=i*Mathf.PI*.5f;
                        Beam(Polar(15,roof,angle),Polar(1.4f,roof+36,angle),.105f,rim,0,3);
                    }
                    for(int i=0;i<7;i++)Drum(8,1.6f,1.4f,475+i*7,475.56f+i*7,0xff5534,5);
                }
                Drum(8,.45f,.42f,526.25f,526.7f,0x71221d,0);
                m.ObstructionHead(World(V(0,526.475f,0)),2);
            }else{
                Box(42,42,roof,roof+2.34f,Steel,26);
                Box(42.3f,42.3f,roof+2.34f,roof+2.54f,0xbeb7a6,15);
                Box(23,21,roof+2.54f,roof+4.62f,Dark,9);
                Box(24,22,roof+4.62f,roof+4.93f,Steel);
                if(!far)for(int s=-1;s<=1;s+=2){
                    Box(42,.16f,roof+3.61f,roof+3.78f,Steel,0,0,s*21);
                    Box(.16f,42,roof+3.61f,roof+3.78f,Steel,0,s*21,0);
                    for(int j=-7;j<=7;j++){
                        Box(.13f,.13f,roof+2.54f,roof+3.61f,Steel,0,j*3,s*21);
                        Box(.13f,.13f,roof+2.54f,roof+3.61f,Steel,0,s*21,j*3);
                    }
                }
            }
        }
    }
}
