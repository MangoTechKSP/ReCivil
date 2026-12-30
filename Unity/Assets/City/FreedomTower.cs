using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // The eight faces of the tower are planar. The long edges alternately
        // meet a corner of the 200 ft podium and one of the 150 ft roof square.
        void FreedomTower(){
            const float baseY=56.69f, parapet=417.0f, half=30.48f;
            const int silver=0xc4d3d9, paleBlue=0xb9e4fc, fin=0x8aafbf;
            var low=Rect(half*2,half*2,baseY);
            var high=Rect(45.72f,45.72f,parapet,0,0,Mathf.PI*.25f);
            Box(60.1f,60.1f,-5,baseY,0x536c76,16);
            Box(61.32f,61.32f,54.95f,56.17f,0x384851,16);
            Box(61.12f,61.12f,56.17f,baseY,silver);
            for(int i=0;i<4;i++){
                int j=(i+1)%4;
                var a=low[i];var b=low[j];var c=high[j];var d=high[i];
                var right=(b-a).normalized;
                var normal=Vector3.Cross(right,Vector3.up);
                Vector3 At(float u,float y,float depth=0)=>right*u+normal*(half+depth)+Vector3.up*y;
                float entrance=i%2==0?10.55f:8.76f;
                // Recessed portal, laminated pleated skin and floor louvers.
                Quad(At(-half,0,-.21f),At(half,0,-.21f),At(half,55,-.21f),At(-half,55,-.21f),0x73929f,18);
                Quad(At(-entrance,0),At(entrance,0),At(entrance,15.24f),At(-entrance,15.24f),0x335463,3);
                if(!far){
                    const int fins=88;
                    for(int k=0;k<fins;k++){
                        float u=-half+(k+.5f)*(half*2/fins),y=Mathf.Abs(u)<entrance?15.4f:.65f;
                        float tilt=.144f*Mathf.Sin(u*.36f+i*.57f);
                        Quad(At(u-.09f,y,-.23f),At(u+tilt,y,.49f),At(u+tilt,54.95f,.49f),
                            At(u-.09f,54.95f,-.23f),k%3==0?0xa9cbd2:fin,18);
                        Quad(At(u+tilt-.045f,y,.49f),At(u+tilt+.045f,y,.49f),
                            At(u+tilt+.045f,54.95f,.49f),At(u+tilt-.045f,54.95f,.49f),silver,k%7==0?5:0);
                    }
                    for(int k=0;k<11;k++){
                        float y=15.4f+k*3.78f;
                        Quad(At(-half,y,.51f),At(half,y,.51f),At(half,y+.21f,.51f),At(-half,y+.21f,.51f),silver);
                    }
                    for(int k=-5;k<=5;k++){
                        float u=k*entrance/5;
                        Beam(At(u,0,.07f),At(u,15.25f,.07f),k%5==0?.24f:.085f,Steel,0,4);
                        if(k<5){
                            float v=u+entrance/5;
                            Quad(At(u,.1f,.12f),At(v,.1f,.12f),At(v,3.44f,.12f),At(u,3.44f,.12f),0x35414a,18);
                            Beam(At(u+.26f,1,.17f),At(u+.26f,2,.17f),.042f,silver,0,4);
                        }
                        Beam(At(u,4.6f,0),At(u,5.1f,4.73f),.125f,silver,0,4);
                        if(k%2==0)Beam(At(u,5.1f,4.73f),At(u,9.17f,0),.047f,Steel,0,3);
                    }
                    GlassQuad(At(-entrance,4.63f),At(-entrance,5.13f,4.72f),
                        At(entrance,5.13f,4.72f),At(entrance,4.63f),0x89b6c8);
                    Beam(At(-entrance,5.13f,4.72f),At(entrance,5.13f,4.72f),.16f,0xffe0a3,5,4);
                    Beam(At(-entrance,3.53f,.14f),At(entrance,3.53f,.14f),.15f,0xffdb99,5,4);
                }
                // One UV chart per triangle avoids the pinching from lofting
                // rows of successively narrower quads toward the vertices.
                Curtain(a,b,c,0x769aaf,113+i*53);
                Curtain(c,d,a,0x91b0c0,137+i*53);
                Beam(a,c,far?.56f:.33f,silver,0,4);
                Beam(a,d,far?.56f:.33f,silver,0,4);
                Beam(c,d,.44f,paleBlue,5,4);
                WorldTradePane(a,b,c);
                WorldTradePane(c,d,a);
            }
            Box(45.12f,45.12f,413,416.6f,0x5a656b,6,0,0,Mathf.PI*.25f);
            FreedomAntenna();
            // Single optical proxy for the aviation strobe, separate from
            // the decorative illumination along the communications mast.
            m.ObstructionHead(World(V(0,l.Height+.25f,0)),0);

            void Curtain(Vector3 a,Vector3 b,Vector3 tip,int tint,int seed){
                m.Seed=seed;
                int first=m.V.Count;
                m.Tri(World(a),World(b),World(tip),tint,3);
                // A roof-based triangle points down, but all rooms face up.
                // Follow the centres of the 4.24 m floor bands on every face.
                float Level(Vector3 p)=>(p.y-baseY-.061f)*(3.9f/4.24f);
                float width=(b-a).magnitude;
                bool up=a.y<tip.y;
                m.SetFacadeUV(first,up?0:width,Level(a));
                m.SetFacadeUV(first+1,up?width:0,Level(b));
                m.SetFacadeUV(first+2,width*.5f,Level(tip));
            }
        }
        void WorldTradePane(Vector3 a,Vector3 b,Vector3 tip){
            bool upright=a.y<tip.y;
            var normal=Vector3.Cross(b-a,tip-a).normalized;
            Vector3 Edge(Vector3 e,float y)=>Vector3.Lerp(e,tip,(y-e.y)/(tip.y-e.y))+normal*.132f;
            void Band(float y,float h,int col,int style){
                var p=Edge(a,y);var q=Edge(b,y);var r=Edge(b,y+h);var s=Edge(a,y+h);
                if(upright)Quad(p,q,r,s,col,style);
                else Quad(q,p,s,r,col,style);
            }
            // Dark mechanical levels and the continuous ribbon of observation glass.
            Band(57,4.15f,0x546877,16);
            Band(354.16f,8.8f,0x526774,16);
            Band(365.88f,8.12f,0x617786,16);
            Band(396.2f,4.21f,0x577283,16);
            Band(402,14.7f,0x859da9,18);
            Band(400.5f,1.04f,0xb8cfdf,5);
            if(far)return;
            for(int k=0;k<10;k++){
                Band(354.3f+k*.83f,.18f,0xc2c8c6,0);
                Band(366+k*.79f,.17f,0xabbec5,0);
            }
            // Floor edges line up across the diagonal chamfers. Each mullion
            // stops where the corresponding level intersects the sloping arris.
            for(int k=1;k<85;k++)Band(56.69f+k*4.24f,.122f,0x9fb8c3,0);
            float half=(b-a).magnitude*.5f;
            var right=(b-a).normalized;
            for(int k=-8;k<=8;k++){
                var p=(a+b)*.5f+right*(half*k/9f);
                var q=Vector3.Lerp(tip,k<0?a:b,Mathf.Abs(k)/9f);
                var off=normal*.09f;var w=right*.059f;
                Quad(p+off-w,p+off+w,q+off+w,q+off-w,0xb0c6cf,0);
            }
        }
        void FreedomAntenna(){
            // Three perforated broadcast rings with radial gantries and stays.
            int n=far?12:36;
            Drum(n,11,10,416,425,0x66757a,16);
            for(int k=0;k<3;k++){
                float y=418.2f+k*6.42f,r=22.04f-.57f*k;
                for(int j=0;j<n;j++){
                    float a=j*2*Mathf.PI/n,b=(j+1)*2*Mathf.PI/n;
                    var p=Polar(r,y,a);var q=Polar(r,y,b);
                    Quad(p,q,q+Vector3.up*1.09f,p+Vector3.up*1.09f,0x9eabaf,16);
                    Quad(p,q,Polar(r-4.2f,y,b),Polar(r-4.2f,y,a),0x5a656d,6);
                    if(far)continue;
                    if(k==2)Beam(p+Vector3.up,q+Vector3.up,.18f,0xbbe5ff,5,4);
                    if(j%3==0)Beam(Polar(3,y,a),p,.42f,Steel,0,4);
                    if(k<2){
                        Beam(p,Polar(r-.57f,y+6.42f,a),.25f,Steel,0,4);
                        Beam(p,Polar(r-.57f,y+6.42f,b),.17f,Dark,0,3);
                    }
                    if(j%4==1)Box(1.6f,1.32f,y+1,y+3.6f,White,16,p.x,p.z,a);
                }
            }
            float[] h={416,425,435,451,470,485,504,519,531,536,540,l.Height};
            float[] rads={4.32f,4.23f,3.33f,2.99f,2.42f,1.97f,1.69f,1.36f,1.14f,1.43f,.84f,.37f};
            for(int i=0;i<h.Length-1;i++){
                float a=h[i],b=h[i+1],r=rads[i],u=rads[i+1];
                Drum(far?6:12,r,u,a,b,i>=9?0xe1f6ff:0x93a5b1,i>=9?5:16);
                if(far)continue;
                Drum(12,r+.42f,r+.42f,a,a+.64f,i%3==0?0xff4a37:Steel,i%3==0?5:0);
                for(int j=0;j<6;j++){
                    float t=j*Mathf.PI/3;
                    var p=Polar(r,a,t);var q=Polar(u,i==10?b-.16f:b,t);
                    Beam(p,q,.143f,0xc7dbf3,j%2==0?5:0,3);
                    if(i<8)Beam(p,Polar(u,b,t+Mathf.PI/3),.126f,Steel,0,3);
                }
            }
            for(int j=0;j<8;j++){
                float a=(j+.5f)*Mathf.PI/4;
                Beam(Polar(20.29f,431.5f,a),Polar(2.38f,476,a),far?.17f:.105f,Steel,0,3);
            }
        }
    }
}
