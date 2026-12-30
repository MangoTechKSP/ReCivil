using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void BatterseaWorks(){
            float seed=m.Seed;
            m.Seed=953;new SwitchHouse(m,glass,origin,far).Build();m.Seed=seed;
        }
        // Local X runs from Switch House West to East. Positive Z is the Thames frontage.
        sealed class SwitchHouse:Form {
            const int Brick=0xaf6951,Course=0xca8666,Recess=0x834d40,Shade=0x623d35,Clay=0xb9775b;
            const int Iron=0x374044,Lead=0x596467,Copper=0x857262,Shell=0xded6bf;
            const int Glaze=0x4c6671,Amber=0xffc486,Leaf=0x556e40,Grass=0x677847;
            const float Pi=Mathf.PI;
            static readonly Vector3 X=Vector3.right,U=Vector3.up,Z=Vector3.forward;
            readonly Batch panes;
            readonly bool far;
            public SwitchHouse(Batch b,Batch g,Vector3 o,bool distant):base(b,o,-12.47f*Mathf.Deg2Rad){panes=g;far=distant;}
            void Gain(int first,int value){for(int i=first;i<m.V.Count;i++)m.SetLamp(i,(byte)value);}
            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 H(Vector3 p,float y){p.y=y;return p;}
            void Wall(Vector3 a,Vector3 b,float low,float top,int tint,int style=37,int supply=255){
                int k=m.V.Count;Quad(H(a,low),H(b,low),H(b,top),H(a,top),tint,style);
                if(supply!=255)Gain(k,supply);
            }
            void Plate(float x,float z,float w,float d,float y,int tint,int kind=41){
                var p=Rect(w,d,y,x,z);Quad(p[0],p[1],p[2],p[3],tint,kind);
            }
            void Block(float x,float z,float w,float d,float bottom,float top,int tint,int style=37){
                var corners=Rect(w,d,0,x,z);
                for(int i=0;i<4;i++)Wall(corners[i],corners[(i+1)%4],bottom,top,tint,style);
                Plate(x,z,w,d,top,tint,style);
            }
            void Strip(Vector3 p,Vector3 n,float width,float depth,float bottom,float top,int c,int style=41){
                bool edge=Mathf.Abs(n.x)>.5f;
                Block(p.x,p.z,edge?depth:width,edge?width:depth,bottom,top,c,style);
            }
            void Front(Vector3 p,Vector3 n,float width,float low,float hi,int tint,int style=37,int gain=255){
                var u=Vector3.Cross(U,n)*(width*.5f);Wall(p-u,p+u,low,hi,tint,style,gain);
            }
            void GlassBay(Vector3 p,Vector3 n,float width,float low,float high,int bays,int levels,int index,int row,int tint,int gain,bool outer=false){
                var v=Vector3.Cross(U,n);var a=p-v*(width*.5f);var b=p+v*(width*.5f);
                int first=m.V.Count;
                m.Face(World(H(a,low)),World(H(b,low)),World(H(b,high)),World(H(a,high)),tint,3,1.65f*bays,3.9f*levels,3.9f*row,1.65f*index);
                Gain(first,gain);
                if(far)return;
                if(outer && panes!=null){
                    a+=n*.15f;b+=n*.15f;
                    panes.Face(World(H(a,low)),World(H(b,low)),World(H(b,high)),World(H(a,high)),0x82a7bc,18);
                }
                for(int i=1;i<bays;i++)Front(Vector3.Lerp(a,b,(float)i/bays)+n*.054f,n,.077f,low,high,Iron,41);
                for(int i=1;i<levels;i++){
                    float y=Mathf.Lerp(low,high,(float)i/levels);
                    Front((a+b)*.5f+n*.069f,n,width,y-.093f,y+.093f,Iron,41);
                }
            }
            void Band(Vector3 p,Vector3 n,float w,float y,float hi,int tint=Amber,int gain=116){
                Front(p,n,w,y,hi,tint,5,gain);
            }
            // Brick returns and dark sill course around the original factory lights.
            void Light(Vector3 p,Vector3 n,float width,float y,float hi,int bays,int floors,int id,int row,int gain){
                var t=Vector3.Cross(U,n);
                Front(p+n*.017f,n,width+.20f,y-.17f,hi+.11f,Shade);
                GlassBay(p+n*.05f,n,width,y,hi,bays,floors,id,row,0x3a4d55,gain);
                if(far)return;
                foreach(int sign in new[]{-1,1}){
                    var q=p+t*(sign*(width*.5f+.066f));
                    var a=q-t*sign*.043f;
                    Wall(a+n*(sign>0?.05f:.27f),a+n*(sign>0?.27f:.05f),y,hi,Recess);
                    Front(q+n*.27f,n,.108f,y,hi,Clay);
                }
                Front(p+n*.34f,n,width+.3f,y-.18f,y-.028f,Copper,41);
            }
            void CapLight(Vector3 p,float y){
                Block(p.x,p.z,.27f,.27f,y,y+.17f,0x71221d,0);
                m.ObstructionHead(World(V(p.x,y+.085f,p.z)));
            }

            // The reconstructed concrete rises from a shoulder at 51.8 m. Outer
            // diameters of 9.054 m and 6.94 m include the fluted concrete profile.
            void Stack(float x,float z,bool lift){
                int facets=far?16:48;
                const int Stone=0xeee7d4;
                Vector3 At(int j,float y,float r)=>P(x,z)+Polar(r,y,-2*Pi*j/facets);
                float prior=4.82f;
                void ShellCourse(float y,float top,float a,float b,int c,bool wash=false,bool corrugated=false){
                    // Spaced floodlights wash the shaft from below. Bake their falloff
                    // into the normal lamp stream so fragments can disconnect cleanly.
                    int Relief(float angle,float height){
                        float t=Mathf.Clamp01((height-52)/50);
                        float beam=.5f+.5f*Mathf.Cos(angle*6+.53f);
                        return Mathf.RoundToInt(135-52*t+beam*(33-21*t)+13*Mathf.Sin(angle+.9f));
                    }
                    for(int k=0;k<facets;k++){
                        float u=!far && corrugated && (k&1)!=0?.049f:0,v=!far && corrugated && (k&1)==0?.049f:0;
                        int first=m.V.Count;
                        if(Mathf.Abs(prior-a)>.001f)
                            Quad(At(k,y,prior),At(k+1,y,prior),At(k+1,y,a-v),At(k,y,a-u),Copper,41);
                        Quad(At(k,y,a-u),At(k+1,y,a-v),At(k+1,top,b-v),At(k,top,b-u),c,wash?5:41);
                        if(wash)for(int j=first;j<m.V.Count;j++){
                            float angle=2*Pi*(j-first==1 || j-first==2?k+1:k)/facets;
                            m.SetLamp(j,(byte)Relief(angle,j-first<2?y:top));
                        }
                    }
                    prior=b;
                }
                Drum(facets,5.31f,5.31f,50.74f,51.26f,Copper,41,x,z);
                Drum(facets,5.10f,4.82f,51.26f,51.79f,Iron,41,x,z);
                ShellCourse(51.79f,52.26f,4.69f,4.66f,Stone,true);
                ShellCourse(52.26f,52.52f,4.71f,4.71f,Copper);
                ShellCourse(52.52f,96.33f,4.527f,3.59f,Stone,true,true);
                ShellCourse(96.33f,96.64f,3.68f,3.68f,0xfff7df,true);
                ShellCourse(96.64f,97.79f,3.58f,3.56f,Shell,true,true);
                ShellCourse(97.79f,98.09f,3.74f,3.72f,0xfff9ed,true);
                ShellCourse(98.09f,100.35f,3.55f,3.51f,Stone,true,true);
                ShellCourse(100.35f,100.61f,3.75f,3.75f,0xfff9ed,true);
                ShellCourse(100.61f,102.6f,3.5f,3.47f,Stone,true);
                for(int i=0;i<facets;i++){
                    var a=At(i,102.6f,3.47f);var b=At(i+1,102.6f,3.47f);
                    var l=At(i,102.6f,3.13f);var r=At(i+1,102.6f,3.13f);
                    Quad(a,b,r,l,0xe6dac6,41);
                    Quad(l,r,H(r,96),H(l,96),0x514842,41);
                }
                Drum(far?12:24,3.13f,3.13f,95.7f,96,0x262323,41,x,z);
                if(lift){
                    // Lift 109, shown parked just inside the north-west rim.
                    Drum(16,3.05f,3.05f,100.63f,101.9f,0x334956,41,x,z);
                    Drum(16,3.10f,3.10f,101.9f,102.08f,Iron,41,x,z);
                    for(int j=0;j<8;j++)Beam(V(x,102.11f,z),P(x,z)+Polar(3,102.11f,j*Pi/4),.055f,Steel,41,3);
                }
                CapLight(P(x,z+3.29f),102.6f);
            }
            void Wash(float x,float z,int s,bool lift){
                var outwards=Z*s;var p=P(x,z);var face=p+outwards*5.75f;
                Block(x,z,23.78f,11.5f,-1.5f,44.6f,Brick);
                Block(x,z,23.98f,11.77f,44.6f,45.1f,Recess);
                Block(x,z,23.01f,11.13f,45.1f,46.81f,Clay);
                Block(x,z,22.84f,11.03f,46.81f,47.06f,Copper,41);
                Block(x,z,11.73f,11.3f,46.9f,50.79f,Recess);
                Block(x,z,12.21f,11.7f,50.79f,51.02f,Lead,41);
                foreach(int j in new[]{-1,1}){
                    var outer=face+X*(j*8.53f);
                    for(int i=-1;i<=1;i++){
                        var a=outer+X*(1.14f*i)+outwards*.04f;
                        Front(a,outwards,.58f,36.3f,43.59f,Shade);
                        Band(a+outwards*.032f,outwards,.32f,37.04f,43.28f,Amber,103);
                    }
                    Strip(outer+outwards*.26f,outwards,5.87f,.75f,43.79f,44.16f,Course,37);
                    Band(outer+outwards*.655f,outwards,5.69f,43.8f,44.12f,Amber,160);
                    foreach(float h in new[]{5.8f,11.19f}){
                        var b=face+X*(j*h);
                        Strip(b+outwards*.19f,outwards,1.24f,.64f,1.35f,44.6f,Clay,37);
                        Strip(b+outwards*.53f,outwards,.69f,.19f,3.14f,42.69f,Course,37);
                    }
                    var side=p+X*(j*11.89f);
                    Strip(side+X*(j*.08f),X*j,3.4f,.31f,1.03f,43.65f,Clay,37);
                    if(!far)for(int k=-2;k<=2;k++)Front(side+Z*(k*.59f)+X*(j*.246f),X*j,.111f,2.13f,43.1f,Recess);
                }
                Strip(face+outwards*.17f,outwards,9.58f,.54f,1.17f,46.39f,Recess,37);
                for(int j=-2;j<=2;j++){
                    var a=face+X*(j*1.68f);
                    Strip(a+outwards*.44f,outwards,1.18f,.62f,1.21f,46.74f,Clay,37);
                    Front(a+outwards*.763f,outwards,.87f,34.13f,44.27f,Shade);
                    Band(a+outwards*.77f,outwards,.42f,35.51f,43.98f,Amber,158);
                    Front(a-outwards*.069f,outwards,1.17f,47.25f,50.14f,Shade);
                    Band(a-outwards*.045f,outwards,.89f,47.59f,49.95f,Amber,174);
                    Band(a+outwards*.79f,outwards,.23f,3.32f,13.8f,0xeb954b,70);
                    if(!far)for(int q=-1;q<=1;q+=2)
                        Front(a+X*(q*.287f)+outwards*.767f,outwards,.119f,3.26f,33.8f,Recess);
                }
                for(int j=-1;j<=1;j++)Light(face+X*(j*3.09f)+outwards*.82f,outwards,2.53f,.17f,3.12f,2,1,j+6,1,134);
                foreach(float h in new[]{1.34f,33.17f,44.31f})
                    Strip(face+outwards*.41f,outwards,10.42f,1.15f,h,h+.24f,Course,37);
                Stack(x,z,lift);
            }

                        // The north entrance is brick up to the deep balcony. Two small side
            // doors flank the recessed glazed gate. The white surround carries
            // the sign, independently of the luminous strip on the canopy.
            void GateTitle(Vector3 p,Vector3 n,string text){
                var right=Vector3.Cross(n,U);
                for(int i=0;i<text.Length;i++){
                    var left=p+right*((i-text.Length*.5f)*.48f);
                    void Stroke(params int[] line){
                        Vector3 Q(int q)=>H(left+right*(line[q]*.103f),4.03f+line[q+1]*.075f);
                        for(int k=2;k<line.Length;k+=2){
                            var a=Q(k-2);var b=Q(k);
                            var side=Vector3.Cross(n,b-a).normalized*.031f;
                            Quad(a-side,b-side,b+side,a+side,Iron,41);
                        }
                    }
                    switch(text[i]){
                        case 'N':Stroke(0,0,0,6,3,0,3,6);break;
                        case 'O':Stroke(0,1,0,5,1,6,2,6,3,5,3,1,2,0,1,0,0,1);break;
                        case 'R':Stroke(0,0,0,6,2,6,3,5,3,4,2,3,0,3);Stroke(1,3,3,0);break;
                        case 'T':Stroke(0,6,4,6);Stroke(2,6,2,0);break;
                        case 'H':Stroke(0,0,0,6);Stroke(3,0,3,6);Stroke(0,3,3,3);break;
                        case 'E':Stroke(3,6,0,6,0,0,3,0);Stroke(0,3,2,3);break;
                        case 'A':Stroke(0,0,2,6,4,0);Stroke(1,2,3,2);break;
                        case 'C':Stroke(3,5,2,6,1,6,0,5,0,1,1,0,2,0,3,1);break;
                        case 'S':Stroke(3,6,1,6,0,5,0,4,3,2,3,1,2,0,0,0);break;
                        case 'U':Stroke(0,6,0,1,1,0,2,0,3,1,3,6);break;
                    }
                }
            }
            void Access(int sign){
                var n=Z*sign;
                float x=sign>0?-1.28f:-1.94f,z=sign>0?78.65f:-73.35f;
                var face=P(x,z);
                Block(x,z-sign*1.1f,25.86f,2.2f,3.88f,43.2f,Brick);
                Front(face-n*2.49f,n,8.42f,-1.4f,4.02f,Iron,41);
                GlassBay(face-n*2.43f,n,8.36f,.09f,3.86f,6,1,21,0,Glaze,219,true);
                foreach(int side in new[]{-1,1}){
                    var cheek=face+X*(side*8.55f);
                    Strip(cheek-n*1.27f,n,8.74f,2.54f,-1.34f,3.88f,Brick,37);
                    Light(cheek,n,2.08f,.09f,3.42f,2,1,8+side,0,111);
                    Strip(face+X*(side*4.87f)+n*.17f,n,1.38f,.49f,0,4.78f,Shell,43);
                    if(!far)for(int k=0;k<3;k++){
                        var p=face+X*(side*4.87f)+n*.44f;
                        Beam(H(p,1.13f+k*.39f),H(p-X*.42f, .82f+k*.39f),.085f,Iron,41,3);
                        Beam(H(p,1.13f+k*.39f),H(p+X*.42f, .82f+k*.39f),.085f,Iron,41,3);
                    }
                    // Paired blind round heads between the central and outer lights.
                    var axis=face+X*(side*6.01f)+n*.12f;
                    foreach(int q in new[]{-1,1})Front(axis+X*(q*1.24f),n,.28f,10.31f,30.63f,Recess);
                    int steps=far?7:12;
                    for(int k=0;k<steps;k++){
                        Vector3 At(int j)=>H(axis,30.63f)+X*(Mathf.Cos(j*Pi/steps)*1.24f)+U*(Mathf.Sin(j*Pi/steps)*1.24f);
                        Beam(At(k),At(k+1),.14f,Recess,37,3);
                    }
                }
                Strip(face+n*.17f,n,11.12f,.49f,3.78f,4.81f,Shell,43);
                Band(face+n*.435f,n,11.11f,3.9f,4.74f,0xf1e5d3,105);
                if(!far)GateTitle(face+n*.475f,n,sign>0?"NORTH ENTRANCE":"SOUTH ENTRANCE");
                for(int j=-2;j<=2;j++){
                    var p=face+X*(Mathf.Abs(j)==2?j*4.43f:j*2.38f);
                    for(int i=0;i<6;i++){
                        float y=i==0?5.16f:11.67f+(i-1)*5.22f;
                        float high=y+(i==0?3.1f:i==5?3.37f:4.25f);
                        if(i==3 && Mathf.Abs(j)<2){
                            if(j==0)Light(p,n,7.04f,y+.61f,high-.48f,4,1,21,6,179);
                            continue;
                        }
                        Light(p,n,1.84f,y,high,1,1,18+j,i+1,182);
                        if(!far){
                            Front(p+n*.151f,n,.065f,y,high,Iron,41);
                            for(int k=1;k<4;k++){
                                float yy=Mathf.Lerp(y,high,k*.25f);
                                Front(p+n*.158f,n,1.84f,yy,yy+.062f,Iron,41);
                            }
                        }
                    }
                    Strip(p+n*1.77f,n,.34f,4.01f,9.14f,9.73f,Iron);
                }
                for(int j=-12;j<=12;j++){
                    var u=face+X*(j*.948f);
                    Front(u+n*.043f,n,.59f,37.52f,42.21f,Shade);
                    Band(u+n*.062f,n,.27f,37.85f,41.72f,Amber,115);
                }
                Strip(face+n*2.12f,n,25.76f,4.43f,9.63f,10.34f,0x49545b);
                Strip(face+n*4.31f,n,25.98f,.54f,9.27f,10.36f,Iron);
                Band(face+n*4.61f,n,25.32f,9.98f,10.16f,0xeacb99,180);
                Front(face+n*4.44f,n,25.78f,10.36f,11.51f,0x60747f,41);
                Strip(face+n*4.44f,n,25.94f,.25f,11.49f,11.62f,Steel);
                if(!far)for(int j=-10;j<=10;j++)Strip(face+n*2.24f+X*(j*1.15f),n,.095f,4.28f,9.44f,9.68f,Copper);
                Strip(face+n*2.31f,n,25.78f,10.43f,-.13f,.068f,0xb0a89c,43);
                if(!far)for(int i=0;i<8;i++){
                    var a=face+n*(.14f+i*.9f);
                    foreach(int side in new[]{-1,1}){
                        var b=a+X*(side*11.75f)+n*1.04f;
                        var d=n*(-side*sign*.065f);
                        Quad(H(a,.081f),H(b,.081f),H(b+d,.081f),H(a+d,.081f),0x8e897f,41);
                    }
                }
            }

            void Boiler(){
                Block(0,1.16f,60.7f,143.38f,-1.45f,6.48f,Brick);
                Block(0,0,60.7f,145.7f,6.48f,43.22f,Brick);
                Block(0,0,61.1f,145.9f,42.93f,43.39f,Copper,41);
                Block(0,0,60.24f,145.36f,43.4f,43.62f,Lead,41);
                // Recess the gate at both ends, leaving a walkable canopy.
                Block(-1.28f,74.68f,25.91f,3.59f,3.78f,43.19f,Recess);
                Access(1);Access(-1);
                foreach(int j in new[]{-1,1}){
                    var n=X*j;
                    for(int i=0;i<23;i++){
                        var a=P(j*30.35f,(i-11)*6.1f);
                        var c=a-Z*2.82f;
                        Strip(c+n*.16f,n,.93f,.72f,24.61f,42.95f,Clay,37);
                        Light(a,n,4.57f,25.02f,40.55f,3,4,j>0?4+i*3:92+i*3,7,151);
                        if(!far)for(int k=0;k<4;k++)Front(a+n*.155f,n,4.56f,26.91f+3.86f*k,26.98f+3.86f*k,Iron,41);
                    }
                    Front(P(30.406f*j,0),n,145.38f,41.53f,41.88f,Course);
                }
                Wash(-26.11f,78.15f,1,true);Wash(23.45f,78.71f,1,false);
                Wash(-26.12f,-77.57f,-1,false);Wash(22.17f,-78.22f,-1,false);
            }
            void Turbine(int side){
                bool east=side>0;var n=X*side;
                float x=east?43.86f:-42.94f,outer=east?57.12f:-55.67f;
                float start=east?-79.46f:-72.34f,end=east?72.85f:72.84f,mid=(start+end)*.5f;
                float width=east?26.52f:25.46f;
                Block(x,mid,width,end-start,-1.26f,24.44f,east?Clay:Brick);
                Block(x,mid,width+.28f,end-start+.33f,24.44f,24.86f,Copper,41);
                Plate(x,mid,width-.5f,end-start-.44f,24.89f,Grass);
                foreach(int j in new[]{-1,1}){
                    var u=Z*j;
                    float z=j>0?end:start;
                    var f=P(x,z);
                    for(int k=0;k<3;k++){
                        var h=f+X*(side*(k*3.21f+1.6f));
                        if(east && j>0 || !east && j<0){
                            for(int r=0;r<4;r++)Light(h,u,1.63f,5.91f+r*4.07f,8.32f+r*4.07f,1,1,k+21,r+2,132);
                        }else Light(h,u,2.13f,4.16f,21.78f,1,4,27+k,2,130);
                    }
                    Front(f+u*.057f,u,width,3.29f,3.58f,Course);
                    Front(f+u*.057f,u,width,22.71f,22.94f,Course);
                }
                // The east and west switch houses terminate at different bays.
                float left=east?-60.9f:-51.1f,right=east?72.55f:61.53f;
                float farSide=east?76.38f:-81.21f;
                float w=Mathf.Abs(farSide-outer),xx=(farSide+outer)*.5f,c=(left+right)*.5f,depth=right-left;
                Block(xx,c,w,depth,-1.36f,28.61f,Brick);
                Block(xx,c,w+.18f,depth+.23f,28.6f,28.98f,Course);
                Block(xx,c,w+.28f,depth+.32f,28.98f,29.25f,Copper,41);
                var wall=P(farSide,c);
                Front(wall+n*.02f,n,depth,1.29f,2.38f,Recess);
                Front(wall+n*.05f,n,depth,3.72f,4.01f,Course);
                Front(wall+n*.05f,n,depth,27.12f,27.52f,Course);
                int slots=east?21:18;
                for(int i=0;i<slots;i++){
                    var f=P(farSide,left+(i+.5f)*depth/slots);
                    Light(f,n,east?2.04f:2.38f,6.06f,25.84f,1,5,(east?103:42)+i,1,157);
                    Front(f+n*.042f,n,1.56f,2.54f,3.45f,Shade);
                    if(!far)for(int k=0;k<5;k++)Front(f+n*.16f,n,2.05f,8.02f+3.96f*k,8.12f+3.96f*k,Iron,41);
                }
                foreach(int j in new[]{-1,1}){
                    var u=Z*j;var a=P(xx,j>0?right:left);
                    for(int k=-1;k<=1;k++)Light(a+X*(k*4.84f),u,2.64f,5.69f,25.49f,2,5,53+k*2,1,141);
                    Front(a+u*.04f,u,w-.1f,3.1f,3.42f,Course);
                }
                if(east){
                    Block(60.08f,-70.17f,7.45f,18.31f,-.6f,24.4f,Brick);
                    for(int i=0;i<3;i++)Light(P(58.01f+i*2,-79.325f),-Z,1.15f,4.81f,21.97f,1,4,12+i,1,151);
                    Block(58.45f,70.92f,9.82f,5.4f,-1.2f,34.48f,Recess);
                    Front(P(58.45f,73.65f),Z,7.05f,29.13f,33.42f,Iron,41);
                    for(int k=0;k<5;k++)Light(P(55.68f+k*1.41f,73.62f),Z,.77f,11.28f,25.04f,1,4,4+k,2,147);
                }
                Homes(xx,c,w-2.13f,depth-4.8f,29.24f,east?43:109);
                Gardens(x,mid,width,end-start,24.92f,east);
            }

            void Homes(float x,float z,float w,float d,float y,int circuit){
                float roof=y+6.94f;
                Block(x,z,w,d,y,y+.35f,Iron,41);
                Block(x,z,w+.30f,d+.18f,y+3.55f,y+3.82f,Lead,41);
                Block(x,z,w+.29f,d+.31f,roof-.19f,roof+.14f,Lead,41);
                foreach(var n in new[]{X,-X,Z,-Z}){
                    bool side=Mathf.Abs(n.x)>.9f;
                    float len=side?d:w;
                    var f=P(x,z)+n*((side?w:d)*.5f);
                    var h=Vector3.Cross(U,n);
                    int count=Mathf.Max(2,Mathf.RoundToInt(len/1.63f));
                    GlassBay(f,n,len,y+.35f,roof-.19f,count,2,circuit,12,0x446373,171);
                    circuit+=count;
                    if(!far){
                        for(int k=1;k<count;k+=4)Strip(f+h*((float)k/count-.5f)*len+n*.18f,n,.14f,.43f,y+.34f,roof-.18f,Iron);
                        for(int level=0;level<2;level++)Front(f+n*.36f,n,len,y+level*3.39f+1.14f,y+level*3.39f+1.23f,Copper,41);
                    }
                }
                foreach(int k in new[]{-1,1}){
                    Block(x+k*(w*.5f-.17f),z,.22f,d,roof+.12f,roof+.59f,Lead,41);
                    Block(x,z+k*(d*.5f-.09f),w,.19f,roof+.12f,roof+.59f,Lead,41);
                }
                Plate(x,z,w-.59f,d-.55f,roof+.29f,0xb6785d,39);
                int repeats=Mathf.Max(1,Mathf.RoundToInt(d/12.5f));
                for(int i=0;i<repeats;i++){
                    float zz=z+d*((i+.5f)/repeats-.5f);
                    Block(x,zz,w*.62f,5.15f,roof+.28f,roof+.52f,0xb5aaa0,41);
                    Plate(x,zz,w*.53f,4.41f,roof+.66f,0x57656b);
                    if(!far)for(int j=-1;j<=1;j++)Plate(x+w*.13f*j,zz,.14f,4.41f,roof+.8f,Steel,41);
                }
            }
            void Tree(float x,float z,float y,float h,int j){
                if(!far)Drum(5,.126f,.15f,y,y+h*.49f,Copper,41,x,z);
                float r=h*.38f;
                int c=j%3==0?0x687e45:j%3==1?0x465f3b:0x71844b;
                int sides=far?4:5;
                var a=Ring(sides,r*.47f,y+.21f*h,0,.79f,x,z);
                var b=Ring(sides,r,y+.56f*h,0,.79f,x,z);
                var d=Ring(sides,r*.63f,y+.90f*h,0,.79f,x+.14f,z);
                Loft(a,b,c,0,false);Loft(b,d,c,0,false);
                for(int k=0;k<sides;k++)m.Tri(World(d[k]),World(d[(k+1)%sides]),World(V(x+.16f,y+h,z-.15f)),c);
            }
            void Gardens(float x,float z,float w,float d,float y,bool east){
                float sign=east?1:-1;
                Block(x,z+d*.5f-1.15f,w-.12f,.34f,y-.09f,y+.77f,Recess);
                Block(x,z-d*.5f+1.15f,w-.12f,.34f,y-.09f,y+.77f,Recess);
                foreach(int side in new[]{-1,1}){
                    var o=P(x+(east?1.53f:side*4.36f),z+side*25.4f);
                    Block(o.x,o.z,4.38f,5.54f,y-.09f,y+2.59f,Lead,41);
                    Block(o.x,o.z,4.56f,5.79f,y+2.59f,y+2.83f,Copper,41);
                    Front(o+Z*2.795f,Z,1.69f,y+.09f,y+2.47f,Iron,41);
                    Band(o+Z*2.84f,Z,1.42f,y+2.13f,y+2.32f,Amber,117);
                }
                Plate(x,z,w*.83f,d-4,y,Grass,0);
                Plate(x+sign*3,z,2.41f,d-4.21f,y+.127f,0xc2b299,43);
                // The light wells of Turbine Hall B remain legible among the roof gardens.
                if(east){
                    Block(x-sign*4.3f,z,9.28f,d-22,y,y+.61f,Lead,41);
                    Plate(x-sign*4.3f,z,8.68f,d-22.6f,y+.73f,Glaze);
                    for(int i=0;i<28;i++)Block(x-sign*4.3f,z+(i-13.5f)*(d-23)/28,8.78f,.14f,y+.71f,y+.95f,Iron,41);
                }
                for(int j=0;j<17;j++){
                    float a=z+(j-8)*7.92f;
                    var p=P(x+sign*(j%2==0?7.3f:5.8f),a);
                    Block(p.x,p.z,3.43f,5.5f,y,y+.39f,j%2==0?Leaf:Grass,0);
                    Tree(p.x,p.z,y+.38f,3.72f+j%4*.49f,j);
                    if(!far && j%3!=0){
                        Tree(p.x-sign*1.09f,a+2.41f,y+.39f,1.84f+j%3*.39f,j+1);
                        Tree(p.x+sign*1.47f,a-2.28f,y+.39f,2.22f+j%3*.46f,j+2);
                    }
                    if(!east && j%2==0)Tree(x-5.22f*sign,a+1.6f,y,4.05f,j+1);
                }
            }
            void Crown(){
                Homes(-23.82f,0,12.32f,138.8f,43.48f,2);
                Homes(23.82f,0,12.32f,138.8f,43.48f,143);
                foreach(int s in new[]{-1,1})Homes(0,s*65.58f,34.83f,9.46f,43.49f,s>0?55:87);
                Plate(0,0,35.6f,121.81f,43.78f,Grass,0);
                foreach(int s in new[]{-1,1}){
                    float z=s*29.8f;
                    Block(0,z,21.25f,49.23f,43.68f,44.11f,Iron,41);
                    foreach(int sign in new[]{-1,1}){
                        var a=V(0,44.93f,z+sign*24.61f);
                        var b=V(sign*10.63f,44.14f,z+sign*24.61f);
                        var c=Z*(sign*49.22f);
                        Quad(a,b,b-c,a-c,0x728995,41);
                        if(!far)for(int i=0;i<14;i++)Beam(a+U*.13f-c*(i/14f),b+U*.13f-c*(i/14f),.096f,Steel,41,3);
                    }
                    Block(s*11.67f,0,1.69f,115.21f,43.75f,43.92f,0xc9b293,43);
                    for(int k=0;k<16;k++){
                        Block(s*14.7f,(k-7.5f)*7.31f,3.14f,6.72f,43.78f,44.32f,k%2==0?Grass:Leaf,0);
                        if(k%2==0)Band(P(s*13.11f,(k-7.5f)*7.31f),-X*s,2.41f,44.05f,44.17f,Amber,120);
                    }
                    for(int k=0;k<15;k++)Tree(s*(k%2==0?14.5f:15.4f),(k-7)*7.61f,43.66f,2.91f+k%4*.37f,k);
                }
            }
            public void Build(){
                Boiler();Turbine(-1);Turbine(1);Crown();
            }
        }
    }
}
