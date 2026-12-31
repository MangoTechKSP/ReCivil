using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // E and N are local axes on the published tower plans, before yaw.
        // The eight glass planes oversail the occupied footprint. The narrow
        // recesses between them contain the sheltered winter gardens.
        sealed class ShardFacade : Form {
            const float Deck=244.3f,Tip=309.6f,Ground=9.05f;
            const int Rail=0xbac9cd,WhiteSteel=0xd5ddde,Frame=0x617884;
            const int Edge=0x374853,Vent=0x445762,Warm=0xffdfa4;
            const int Cool=0xc6e9ff,Red=0xac3d35;
            readonly bool near;
            readonly Batch clear;
            static readonly Vector3 Up=Vector3.up;
            public ShardFacade(Batch target,Vector3 site,float angle,Batch glazing,bool distant)
                :base(target,site,angle){clear=glazing;near=!distant;}

            // Independent glass edges read from the architect's plans, in
            // clockwise order. X is east and Z is north. The northwest and
            // second south plane taper into the returns below the sky deck.
            struct Plane {
                public readonly Vector3 a,b,c,d;
                public readonly int tint;
                public Plane(float x,float z,float x1,float z1,float X,float Z,float X1,float Z1,int colour){
                    a=V(x,Ground,z);b=V(x1,Ground,z1);
                    c=V(X,Deck,Z);d=V(X1,Deck,Z1);
                    tint=colour;
                }
                public Vector3 End(bool right,float h){
                    var p=right?b:a;var q=right?d:c;
                    return p+(q-p)*((h-Ground)/(Deck-Ground));
                }
            }
            static readonly Plane[] Faces={
                new Plane(-28.9f,31.76f,-3.76f,37.83f,-9.02f,6.99f,-6.45f,7.61f,0x92adb8),
                new Plane(-5.70f,31.72f,22.89f,31.72f,-7.25f,8.98f,7.48f,8.98f,0x829faa),
                new Plane(25.61f,25.12f,33.07f,-.89f,8.21f,8.45f,11.58f,-3.30f,0x7897a8),
                new Plane(33.91f,-3.20f,27.39f,-23.80f,11.54f,-3.91f,10.22f,-8.08f,0x94b0bd),
                new Plane(24.29f,-23.63f,-8.14f,-27.55f,6.89f,-8.54f,-5.09f,-9.99f,0x7a9daa),
                new Plane(-4.95f,-25.51f,-24.29f,-27.69f,-4.28f,-6.72f,-6.56f,-6.98f,0x92abba),
                new Plane(-25.46f,-24.52f,-28.38f,.31f,-6.95f,-7.71f,-7.47f,-3.25f,0x688895),
                new Plane(-32.45f,-1.41f,-29.87f,28.16f,-10.15f,-3.94f,-9.13f,7.76f,0x879fae)
            };
            static readonly float[] Lead={1.82f,.34f,1.44f,1.14f,2.69f,.68f,1.44f,1.94f};
            static readonly float[] Tail={2.34f,2.93f,.92f,2.33f,1.45f,2.49f,.34f,1.68f};
            static float Level(int f){
                if(f<=29)return Ground+3.75f*(f-4);
                if(f<=31)return 102.8f+3.5f*(f-29);
                if(f<=34)return 109.8f+3.75f*(f-31);
                if(f<=40)return 121.05f+(143.5f-121.05f)*(f-34)/6;
                if(f<=69)return 143.5f+3.1f*(f-40);
                return Mathf.Lerp(233.4f,Deck,(f-69)/3f);
            }
            static Vector3 At(Vector3 a,float h){a.y=h;return a;}
            static Vector3 Direction(Vector3 a,Vector3 b)=>Vector3.Cross(b-a,Up).normalized;
            static Vector3 EdgePoint(int i,bool right,float h){
                var face=Faces[i];
                var a=face.End(false,h);var b=face.End(true,h);
                var v=b-a;
                float k=Mathf.Min(.205f,(right?Tail[i]:Lead[i])/v.magnitude);
                return right?b-v*k:a+v*k;
            }
            void Clear(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col=0x90adb9){
                if(near && clear!=null)clear.Face(World(a),World(b),World(c),World(d),col,18);
                else Quad(a,b,c,d,col,18);
            }
            void Room(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int f,int id,int kind=3,int floors=1){
                int count=Mathf.Max(1,Mathf.RoundToInt(((b-a).magnitude+(c-d).magnitude)/3f));
                // One horizontal shader period per physical bay, and one
                // vertical period per actual storey, including the hotel.
                // Keep each plane on its own part of the occupancy grid.
                int u=id*32+(26-count)/2;
                m.Face(World(a),World(b),World(c),World(d),col,kind,
                    count*1.65f,floors*3.9f,f*3.9f,u*1.65f);
            }
            void Strip(Vector3 a,Vector3 b,float h,int colour,int kind=41){
                Quad(a,b,b+Up*h,a+Up*h,colour,kind);
            }
            void FrameLine(Vector3 a,Vector3 b,Vector3 v,int col){
                Quad(a-v,a+v,b+v,b-v,col,41);
            }
            void Wing(int i,int f,bool right,Vector3 low,Vector3 high){
                var face=Faces[i];
                var a=face.End(right,low.y);var b=face.End(right,high.y);
                if(right)Clear(low,a,b,high,0x8aa9b8);
                else Clear(a,low,high,b,0x8aa9b8);
                if(!near)return;
                var v=(low-a).normalized;
                var outwards=Direction(face.a,face.b);
                var back=outwards*.305f;
                FrameLine(a,b,v*(right?-.042f:.042f),Rail);
                Quad(a,a-back,b-back,b,Frame,41);
                var c=low-back;var d=a-back;
                if(right)Strip(c,d,.19f,Edge);else Strip(d,c,.19f,Edge);
                var mark=a-outwards*.023f+Up*.12f;
                var end=low-outwards*.023f+Up*.12f;
                if(right)Strip(end,mark,.053f,Red);else Strip(mark,end,.053f,Red);
                if((a-low).magnitude>1.78f)
                    FrameLine((a+low)*.5f,(b+high)*.5f,v*(right?-.025f:.025f),Frame);
                if(f%2==0)Beam(c+Up*.21f,d+Up*.21f,.057f,Frame,41,4);
            }
            void Floor(int i,int f){
                float y=Level(f),top=Level(f+1);
                var face=Faces[i];int j=(i+1)%8;
                var a=EdgePoint(i,false,y);var b=EdgePoint(i,true,y);
                var c=EdgePoint(i,true,top);var d=EdgePoint(i,false,top);
                var next=EdgePoint(j,false,y);var above=EdgePoint(j,false,top);
                var normal=Direction(a,b);var tangent=(b-a).normalized;
                bool plant=f==29 || f==30 || f==66 || f==67;
                bool viewing=f>=69;
                bool garden=f<=28 && (i==0 || i==4 || i==6);
                if(plant)Quad(a,b,c,d,0x76919e,18);
                else if(viewing)Clear(a,b,c,d,0x81a6b7);
                else Room(a,b,c,d,face.tint,f,i);
                if(viewing)Clear(b,next,above,c,0x6e8e9e);
                else if(plant)Quad(b,next,above,c,0x627a86,18);
                else if(garden && near){
                    // Shallow glazed edge and a second leaf onto the offices.
                    var inside=Direction(b,next)*1.18f;
                    Room(b-inside,next-inside,above-inside,c-inside,0x61818e,f,i+8);
                    Quad(b,b-inside,c-inside,c,Frame,41);
                    Quad(next-inside,next,above,above-inside,Frame,41);
                    Quad(b,next,next-inside,b-inside,Rail,41);
                    Clear(b,next,above,c,0x82a5b1);
                    Beam(b+Up*1.11f,next+Up*1.11f,.048f,Rail,41,4);
                }else Room(b,next,above,c,0x4a6371,f,i+8,garden?3:4);
                Wing(i,f,false,a,d);Wing(i,f,true,b,c);
                if(!near){
                    if(viewing){
                        var start=a+normal*.086f;
                        var end=b+normal*.086f;
                        if(f==71)Strip(d+normal*.086f-Up*.37f,c+normal*.086f-Up*.37f,.18f,0xcba479,5);
                        if(f==70)Strip(start+Up*1.53f,end+Up*1.53f,.088f,0x92745c,5);
                    }
                    return;
                }
                var out1=normal*.024f;
                if(!viewing || f==69)Strip(a+out1,b+out1,.126f,Frame);
                if(!viewing && f<53)Strip(a+out1+Up*.137f,b+out1+Up*.137f,.037f,Red);
                FrameLine(a+out1,d+out1,tangent*.059f,Rail);
                FrameLine(b+out1,c+out1,tangent*.059f,Rail);
                int count=Mathf.Max(1,Mathf.RoundToInt(((b-a).magnitude+(c-d).magnitude)/3f));
                if(plant){
                    for(int n=1;n<9;n++){
                        var p=Vector3.Lerp(a,d,n/9f)+out1;
                        var q=Vector3.Lerp(b,c,n/9f)+out1;
                        Strip(p,q,.049f,0x9daeb5);
                    }
                }
                for(int k=1;k<count;k++){
                    float t=k/(float)count;
                    var lo=Vector3.Lerp(a,b,t)+out1;
                    var hi=Vector3.Lerp(d,c,t)+out1;
                    FrameLine(lo,hi,tangent*(viewing?.042f:.024f),k%4==0?Rail:Frame);
                    if(viewing && k%3==0)Beam(lo-normal*.35f,hi-normal*.35f,.101f,WhiteSteel,41,5);
                }
                if(viewing && f!=69)Strip(a+out1,b+out1,.067f,Frame);
                var front=Direction(b,next)*.032f;
                Strip(b+front,next+front,.161f,Edge);
            }
            void Cap(float h,int colour){
                var center=V(0,h,0);
                for(int i=0;i<8;i++){
                    var p=EdgePoint(i,false,h);var q=EdgePoint(i,true,h);
                    var r=EdgePoint((i+1)%8,false,h);
                    m.Tri(World(center),World(p),World(q),colour,41);
                    m.Tri(World(center),World(q),World(r),colour,41);
                }
            }

            // The upper screens finish at different heights. Terminate the
            // inclined edges separately and leave the space above the stairs
            // open to the sky, including in the distant mesh.
            void Blade(int i,float left,float right,Vector3 x,Vector3 z){
                float height=Mathf.Max(left,right);
                var face=Faces[i];
                Vector3 Point(float y,bool end){
                    float t=(y-Deck)/(Tip-Deck);
                    var a=Vector3.Lerp(face.c,x,t);var b=Vector3.Lerp(face.d,z,t);
                    float cut=.958f*Mathf.InverseLerp(Mathf.Min(left,right),height,y);
                    return end?Vector3.Lerp(b,a,right<left?cut:0):Vector3.Lerp(a,b,left<right?cut:0);
                }
                int n=near?Mathf.CeilToInt((height-Deck)/2.91f):5;
                for(int k=0;k<n;k++){
                    float lo=Mathf.Lerp(Deck,height,k/(float)n),hi=Mathf.Lerp(Deck,height,(k+1)/(float)n);
                    var a=Point(lo,false);var b=Point(lo,true);var c=Point(hi,true);var d=Point(hi,false);
                    var normal=Direction(a,b);
                    Clear(a,b,c,d,(k%3==1)?0x91acb6:face.tint);
                    if(k==n-1 && height>303){
                        // Register against the terminal chord. The lower chord
                        // rotates with the number of segments in the blade.
                        var centre=(d+c)*.5f;
                        var marker=centre-Direction(d,c)*.39f;
                        Beam(At(centre,hi-.22f),At(marker,hi-.22f),.055f,WhiteSteel,41,4);
                        Drum(near?8:4,.074f,.062f,hi-.22f,hi+.056f,WhiteSteel,0,marker.x,marker.z);
                        float cap=hi+.316f;
                        Drum(near?12:5,.148f,.141f,cap-.26f,cap-.202f,Frame,0,marker.x,marker.z);
                        Drum(near?12:5,.115f,.106f,cap-.202f,cap-.034f,0x862620,0,marker.x,marker.z);
                        Drum(near?12:5,.131f,.085f,cap-.034f,cap,WhiteSteel,0,marker.x,marker.z);
                        if(near)for(int ring=1;ring<=3;ring++){
                            float y=cap-.202f+ring*.041f;
                            Drum(12,.118f,.119f,y,y+.009f,0xb5392c,0,marker.x,marker.z);
                        }
                        m.ObstructionHead(World(At(marker,cap-.119f)),3);
                    }
                    if(!near){
                        var front=Direction(a,b);
                        var lead=a+front*.05f;var following=d+front*.05f;
                        var second=b+front*.05f;var last=c+front*.05f;
                        var t=(b-a).normalized*Mathf.Min(.205f,(b-a).magnitude*.21f);
                        var t1=(c-d).normalized*Mathf.Min(.205f,(c-d).magnitude*.21f);
                        Quad(lead,lead+t,following+t1,following,0x7e9cad,5);
                        Quad(second-t,second,last,last-t1,0x728e9d,5);
                        Strip(lead,second,.127f,0x708c9d,5);
                        if(k<4)Strip((lead+following)*.5f,(second+last)*.5f,.079f,0x5d7b89,5);
                        continue;
                    }
                    // Stainless edge rails and the parallel inner chords are
                    // set behind the oversailing skin. Alternate the braces.
                    if(k==n-1){d-=Up*.18f;c-=Up*.18f;}
                    var inset=normal*.39f;
                    var back=normal*1.08f;
                    var unit=(b-a).normalized;
                    float width=(b-a).magnitude;
                    Beam(a-inset,b-inset,.088f,Frame,41,4);
                    Beam(a-inset,d-inset,.105f,WhiteSteel,41,4);
                    Beam(b-inset,c-inset,.105f,WhiteSteel,41,4);
                    Beam(a-back,d-back,.112f,0x7291a6,5,4);
                    if(width>2.3f){
                        Beam(b-back,c-back,.095f,0x506d80,5,4);
                        Beam(b-inset,b-back,.078f,Rail,41,4);
                    }
                    Beam(a-inset,a-back,.087f,WhiteSteel,41,4);
                    if(k%2==0)Beam(a-inset,d-back,.071f,Rail,41,4);
                    else Beam(a-back,d-inset,.071f,Rail,41,4);
                    if(k%3==0)Beam(a-inset+Up*.127f,b-inset+Up*.127f,.042f,0x86a4b9,5,4);
                    if(hi<285 && (k%2==0)){
                        var center=Vector3.Lerp(a,b,.5f)-inset;
                        var inner=V(Mathf.Clamp(center.x,-2.36f,2.36f),lo,Mathf.Clamp(center.z,-2.16f,2.16f));
                        Beam(inner,center,.086f,WhiteSteel,41,4);
                    }
                    int bays=Mathf.Max(1,Mathf.RoundToInt(width/1.5f));
                    for(int j=1;j<bays;j++){
                        var p=Vector3.Lerp(a,b,j/(float)bays);var q=Vector3.Lerp(d,c,j/(float)bays);
                        FrameLine(p-normal*.069f,q-normal*.069f,unit*.028f,Frame);
                    }
                    Strip(a-normal*.083f,b-normal*.083f,.044f,Red);
                    if(k==n-1){
                        Beam(d-inset,c-inset,.062f,WhiteSteel,41,4);
                    }
                }
            }
            void Spire(){
                Blade(1,Tip,282.9f,V(-3.24f,Tip,2.99f),V(3.27f,Tip,2.99f));
                Blade(2,304.2f,277.2f,V(3.64f,Tip,2.82f),V(5.21f,Tip,-2.65f));
                Blade(3,261.1f,276.6f,V(5.24f,Tip,-3.45f),V(4.64f,Tip,-5.34f));
                Blade(4,305.4f,279.6f,V(2.55f,Tip,-3.95f),V(-3.85f,Tip,-4.725f));
                Blade(6,274.1f,256.8f,V(-4.21f,Tip,-4.36f),V(-4.54f,Tip,-1.57f));
                Blade(7,281.7f,306.8f,V(-4.13f,Tip,-2.89f),V(-3.67f,Tip,2.35f));
                Cap(Deck,0x95816c);
                if(!near){
                    Box(4.56f,4.21f,Deck,283.7f,0x738892,41);
                    return;
                }
                Cap(Level(69),0x99a5aa);
                for(int s=-1;s<=1;s+=2){
                    Box(2.85f,7.67f,Level(69),Deck-.24f,0xb4bab8,41,s*3.81f);
                    for(int j=-1;j<=1;j+=2){
                        Box(2.35f,.086f,Level(69)+.04f,Level(69)+2.64f,Edge,41,s*3.81f,j*3.84f);
                        Box(2.44f,.094f,Level(69)+2.68f,Level(69)+2.75f,Warm,5,s*3.81f,j*3.84f);
                        Box(.16f,2.89f,Deck-1.06f,Deck-.77f,0xaf946d,5,s*5.27f,j*1.61f);
                    }
                    Box(2.6f,4.7f,Deck,Deck+3.28f,0x9eaaad,41,s*3.69f);
                    Box(2.76f,4.85f,Deck+3.28f,Deck+3.48f,WhiteSteel,41,s*3.69f);
                    for(int j=-1;j<=1;j+=2){
                        Box(1.79f,.14f,Deck,Deck+2.34f,Edge,41,s*3.69f,j*2.35f);
                        Box(2.06f,.14f,Deck+2.36f,Deck+2.42f,Warm,5,s*3.69f,j*2.37f);
                        Beam(V(s*2.35f,Deck,j*2.18f),V(s*2.35f,284.2f,j*2.18f),.147f,0x7b99ab,5,6);
                    }
                }
                // Open stairs, intermediate landings and steel transfer rails.
                for(int k=0;k<14;k++){
                    float a=Deck+2.8f*k,b=a+2.8f;
                    for(int side=-1;side<=1;side+=2){
                        float z=side*2.18f,x=side*2.35f;
                        Beam(V(-2.35f,a,z),V(2.35f,a,z),.104f,0x556d7b,5,4);
                        Beam(V(x,a,-2.18f),V(x,a,2.18f),.104f,0x556d7b,5,4);
                        Beam(V(x,a,side*((k&1)==0?-2.18f:2.18f)),V(x,b,side*((k&1)==0?2.18f:-2.18f)),.071f,Rail,41,4);
                        float y=a+(side+1)*.7f;
                        var p=V(-side*1.31f,y,side*.73f);var q=V(side*1.31f,y+1.4f,side*.73f);
                        var offset=V(0,0,.57f);
                        if(side>0)Quad(p-offset,p+offset,q+offset,q-offset,Frame,41);
                        else Quad(p+offset,p-offset,q-offset,q+offset,Frame,41);
                        Beam(p+Up*.91f+offset*side,q+Up*.91f+offset*side,.039f,Rail,41,4);
                        Box(.74f,3.41f,y+1.30f,y+1.4f,Rail,41,side*1.68f);
                    }
                    if(k%4==3){
                        Box(6.16f,5.68f,b-.41f,b-.23f,Frame,41);
                        Box(6.18f,5.71f,b-.23f,b-.19f,0x7394a7,5);
                    }
                }
                Box(5.79f,5.02f,283.5f,284.21f,Frame,41);
                Box(3.6f,3.28f,284.21f,285.45f,0x8a999e,41,.27f);
                for(int k=0;k<7;k++)
                    Box(3.67f,3.4f,284.27f+k*.16f,284.31f+k*.16f,Edge,41,.27f);
                for(int i=0;i<8;i++){
                    int j=(i+1)%8;
                    var a=EdgePoint(i,false,Deck);var b=EdgePoint(i,true,Deck);
                    var c=EdgePoint(j,false,Deck);
                    Beam(a+Up*1.22f,b+Up*1.22f,.044f,Rail,41,4);
                    Beam(b+Up*1.22f,c+Up*1.22f,.044f,Rail,41,4);
                    Beam(a,a+Up*1.22f,.045f,WhiteSteel,41,4);
                    Beam(b,b+Up*1.22f,.045f,WhiteSteel,41,4);
                    Clear(b,c,c+Up*1.18f,b+Up*1.18f,0x9cbcc0);
                    Beam(a-Up*.3f,b-Up*.3f,.103f,0xd6a979,5,4);
                    Beam(a-Up*5.7f,b-Up*5.7f,.061f,0xad8865,5,4);
                }
            }
            void Entry(Vector3 a,Vector3 b,bool station){
                var span=(b-a).normalized;var front=Direction(a,b);
                var mid=At((a+b)*.5f,0);
                Vector3 P(float x,float y,float z)=>mid+span*x+Up*y+front*z;
                float half=station?10.44f:10.92f,depth=station?6.26f:5.42f;
                const float roof=7.52f;
                // Stone apron from the interior threshold to the public
                // footway, including the support line and both door sweeps.
                float width=half+.87f,lip=depth+.87f;
                var leftApron=P(-width,.244f,lip);var rightApron=P(width,.244f,lip);
                Quad(leftApron,rightApron,P(width,.244f,-.36f),P(-width,.244f,-.36f),0xbabbb9,34);
                Quad(At(leftApron,-.86f),At(rightApron,-.86f),rightApron,leftApron,0x8e928f,41);
                Quad(P(-width,-.86f,-.36f),At(leftApron,-.86f),leftApron,P(-width,.244f,-.36f),0x8e928f,41);
                Quad(At(rightApron,-.86f),P(width,-.86f,-.36f),P(width,.244f,-.36f),rightApron,0x8e928f,41);
                if(near){
                    for(int k=0;k<2;k++){
                        float y=.164f-k*.08f,z=lip+.42f*k;
                        var left=P(-width,y,z+.42f);var right=P(width,y,z+.42f);
                        Quad(left,right,P(width,y,z),P(-width,y,z),0xbabcb9,34);
                        Quad(At(left,-.71f),At(right,-.71f),right,left,0x949895,41);
                    }
                    for(int k=-3;k<=3;k++){
                        float x=width*k/4;
                        Quad(P(x-.01f,.25f,lip),P(x+.01f,.25f,lip),P(x+.01f,.25f,.12f),P(x-.01f,.25f,.12f),0x798385,41);
                    }
                    for(int side=-1;side<=1;side+=2){
                        var mat=P(side*2.74f,.258f,3.36f);
                        var v=span*1.83f;
                        Quad(mat-v,mat+v,mat+v-front*3.33f,mat-v-front*3.33f,Frame,41);
                        for(int k=0;k<3;k++){
                            var foot=P(side*(half-.53f),.25f,lip-.41f-k*1.38f);
                            Drum(8,.084f,.084f,.25f,.57f,Frame,41,foot.x,foot.z);
                            Drum(8,.085f,.085f,.57f,.608f,0xd4c49e,5,foot.x,foot.z);
                            Drum(8,.087f,.079f,.608f,.66f,Rail,41,foot.x,foot.z);
                        }
                    }
                    // The round doors cut through the recessed lobby glazing.
                    // Their axes stand 0.78 m outside the glazing plane.
                    void Leaf(Vector3 start,Vector3 end){
                        Clear(start,end,At(end,Ground),At(start,Ground),0x7295a4);
                    }
                    Leaf(a,P(-4.06f,.23f,0));
                    Leaf(P(-1.42f,.23f,0),P(1.42f,.23f,0));
                    Leaf(P(4.06f,.23f,0),b);
                    for(int side=-1;side<=1;side+=2){
                        float x=side*2.74f;
                        Leaf(P(x-1.32f,3.69f,0),P(x+1.32f,3.69f,0));
                    }
                }else Clear(a,b,At(b,Ground),At(a,Ground),0x7295a4);
                for(int k=0;k<4;k++){
                    float u=-half+k*half*.5f,v=u+half*.5f;
                    var p=P(u,roof,depth);var q=P(v,roof,depth);
                    var r=P(v,roof,-.22f);var s=P(u,roof,-.22f);
                    Clear(p,q,r,s,0xb3ccd1);
                    Strip(p,q,.24f,Rail);
                    if(!near)continue;
                    for(int j=0;j<6;j++){
                        float x=Mathf.Lerp(u,v,j/6f);
                        var p0=P(x,roof+.1f,depth);var p1=P(x,roof+.1f,-.22f);
                        Quad(p0,p0+span*.19f,p1+span*.19f,p1,WhiteSteel,41);
                        Strip(p0,p1,.088f,Rail);
                    }
                    for(int t=0;t<5;t++){
                        float z=.41f+t*(depth-.44f)*.2f;
                        Beam(P(u,roof-.07f,z),P(v,roof-.07f,z),.063f,WhiteSteel,41,4);
                    }
                }
                for(int j=0;j<=4;j++){
                    float x=-half+j*half*.5f;
                    // The station colonnade angles towards the glass line.
                    var foot=P(x,.15f,station?2.87f:2.06f);
                    var head=P(x,Ground+.11f,1.15f);
                    Beam(foot,head,.311f,WhiteSteel,41,4);
                    Beam(P(x,roof-.11f,-.65f),P(x,roof-.11f,depth),.232f,Rail,41,4);
                    if(near && j<4){
                        for(int k=0;k<4;k++){
                            float u=x+half*(k+.5f)*.125f;
                            var light=P(u,roof-.137f,depth-.41f);
                            Beam(light,light-front*(depth-.76f),.029f,0xbeaf96,5,4);
                        }
                    }
                    if(!near)continue;
                    Beam(P(x-.176f,roof-.24f,.06f),P(x-.176f,roof-.24f,depth-.18f),.041f,Warm,5,4);
                    Beam(P(x,roof-.28f,depth-1.35f),P(x,Ground,.12f),.072f,WhiteSteel,41,4);
                }
                if(!near)return;
                // Inside the double-height hall, with low marble reception,
                // slatted ceiling, lift doors and a pair of glazed vestibules.
                for(int k=0;k<8;k++){
                    float x=-9.8f+k*2.8f;
                    Beam(P(x,Ground-.43f,-.9f),P(x,Ground-.43f,-6.84f),.071f,Warm,5,4);
                    if(k%2==0){
                        var basePoint=P(x,.23f,-2.71f);
                        Drum(14,.291f,.274f,.23f,Ground-.18f,0xc7c8c5,41,basePoint.x,basePoint.z);
                    }
                    var panel=P(x-1.32f,3.87f,-7.07f);
                    Strip(panel,panel+span*2.68f,4.38f,station?0x837665:0x8c8275,5);
                }
                for(int k=-1;k<=1;k++){
                    float x=k*4.36f;
                    var left=P(x-1.45f,.23f,-6.89f);var right=P(x+1.45f,.23f,-6.89f);
                    Strip(left,right,3.06f,Frame);
                    Strip(left+Up*3.12f,right+Up*3.12f,.085f,Warm,5);
                    Beam((left+right)*.5f,(left+right)*.5f+Up*3.06f,.044f,Edge,41,4);
                }
                var p0a=P(-3.8f,.23f,-4.22f);var p0b=P(3.8f,.23f,-4.22f);
                Strip(p0a,p0b,1.06f,0xd1cabe,41);
                Strip(p0a+Up*1.06f,p0b+Up*1.06f,.071f,0x997864,41);
                for(int j=-2;j<=2;j++){
                    var left=P(j*2.67f-.57f,.245f,-2.74f);
                    var right=left+span*1.14f;
                    Strip(left,right,.9f,0x899193,41);
                    Strip(left+Up*.89f,right+Up*.89f,.054f,Cool,5);
                }
                for(int side=-1;side<=1;side+=2){
                    float x=side*2.74f;
                    var center=P(x,.27f,.78f);
                    Drum(20,1.63f,1.63f,3.48f,3.72f,WhiteSteel,41,center.x,center.z);
                    Drum(20,1.55f,1.55f,3.42f,3.48f,Warm,5,center.x,center.z);
                    Beam(center,At(center,3.51f),.058f,Frame,41,6);
                    Vector3 Gate(float angle)=>center+1.53f*(front*Mathf.Cos(angle)+span*Mathf.Sin(angle));
                    for(int j=0;j<20;j++){
                        float t=j*Mathf.PI*.1f;
                        var p=Gate(t);var q=Gate(t+Mathf.PI*.1f);
                        if(j%5==0){
                            var leaf=Gate(t+.37f);
                            Clear(center,leaf,At(leaf,3.45f),At(center,3.45f));
                            Beam(leaf,At(leaf,3.45f),.038f,Rail,41,4);
                            Beam(At(center,1.36f),At(leaf,1.36f),.032f,Rail,41,4);
                        }
                        if(j%10<2 || j%10>=8)continue;
                        Clear(p,q,At(q,3.45f),At(p,3.45f));
                        if(j%10==2)Beam(p,At(p,3.45f),.051f,WhiteSteel,41,4);
                        if(j%10==7)Beam(q,At(q,3.45f),.051f,WhiteSteel,41,4);
                    }
                }
            }
            void Lobby(){
                for(int i=0;i<8;i++){
                    int j=(i+1)%8;
                    var x=EdgePoint(i,false,Ground);var z=EdgePoint(i,true,Ground);
                    var end=EdgePoint(j,false,Ground);
                    var a=At(x*.887f,.23f);var b=At(z*.887f,.23f);var next=At(end*.887f,.23f);
                    var c=At(b,Ground);var d=At(a,Ground);
                    var front=Direction(a,b);
                    var low=At(a*1.054f,.22f);var high=At(b*1.054f,.22f);
                    var nextLow=At(next*1.054f,.22f);
                    var corner=V(0,.22f,0);
                    m.Tri(World(corner),World(low),World(high),0xb2b4b3,34);
                    m.Tri(World(corner),World(high),World(nextLow),0xb2b4b3,34);
                    Quad(At(low,-2.55f),At(high,-2.55f),high,low,Frame,41);
                    Quad(At(high,-2.55f),At(nextLow,-2.55f),nextLow,high,Frame,41);
                    Quad(d,c,z,x,Frame,41);
                    Quad(c,At(next,Ground),end,z,Frame,41);
                    Quad(b,next,At(next,Ground),c,0x628290,18);
                    bool entrance=i==1 || i==4;
                    if(entrance){
                        Entry(a,b,i==1);
                        if(near)Strip(a-front*7.16f,b-front*7.16f,Ground-.24f,0xb6aba0,41);
                    }else Room(a,b,c,d,0x698e9e,2,i,3,2);
                    if(!near)continue;
                    int count=Mathf.Max(2,Mathf.RoundToInt((b-a).magnitude/1.62f));
                    Beam(a,At(a,Ground),.21f,WhiteSteel,41,6);
                    Beam(b,At(b,Ground),.21f,WhiteSteel,41,6);
                    for(int k=1;k<count;k++){
                        var p=Vector3.Lerp(a,b,k/(float)count)+front*.041f;
                        float bottom=entrance && Mathf.Abs(k/(float)count-.5f)<.25f?3.79f:.23f;
                        Beam(At(p,bottom),At(p,Ground),.058f,Rail,41,4);
                    }
                    Strip(At(a,3.78f)+front*.064f,At(b,3.78f)+front*.064f,.113f,Rail);
                    Strip(At(a,7.17f)+front*.064f,At(b,7.17f)+front*.064f,.106f,Rail);
                    Beam(At(x,Ground-.27f),At(z,Ground-.27f),.187f,WhiteSteel,41,4);
                }
            }
            // East office wing and its plant roof. The extremity of the
            // lower annex is abbreviated to respect the registered site.
            void EastWing(){
                var p=new[]{V(18,0,16.34f),V(36.21f,0,16.34f),V(36.21f,0,-1.41f),
                    V(39.86f,0,-1.41f),V(39.86f,0,-16.87f),V(36.14f,0,-23.19f),V(18,0,-22.94f)};
                float roof=Level(20);
                for(int k=0;k<p.Length-1;k++){
                    var a=p[k];var b=p[k+1];var out1=Direction(a,b)*.042f;
                    Quad(At(a,-2.4f),At(b,-2.4f),At(b,.24f),At(a,.24f),Frame,41);
                    Room(At(a,.24f),At(b,.24f),At(b,Ground),At(a,Ground),0x6a8390,2,16+k,3,2);
                    if(near){
                        var u=out1.normalized;
                        float length=(b-a).magnitude;
                        int count=Mathf.Max(1,Mathf.RoundToInt(length/3.84f));
                        for(int j=0;j<count;j++){
                            var column=Vector3.Lerp(a,b,j/(float)count)+u*.21f;
                            Beam(At(column,.17f),At(column,Ground),.117f,WhiteSteel,41,4);
                            if(k==0 || (k==5 && j>0)){
                                var start=At(column,4.65f);
                                var end=At(Vector3.Lerp(a,b,(j+1)/(float)count)+u*.21f,4.65f);
                                var proj=u*2.17f;
                                Clear(start+proj,end+proj,end,start,0xb2c4c9);
                                Beam(start,start+proj,.081f,WhiteSteel,41,4);
                                Strip(start+proj,end+proj,.114f,Rail);
                                Beam(start+proj*.86f,start+Up*1.3f,.041f,Frame,41,4);
                            }
                        }
                    }
                    for(int f=4;f<20;f++){
                        float lo=Level(f),hi=Level(f+1);
                        Room(At(a,lo),At(b,lo),At(b,hi),At(a,hi),0x81a3b1,f,16+k);
                        if(near){
                            Strip(At(a,lo)+out1,At(b,lo)+out1,.176f,Rail);
                            int panes=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/1.5f));
                            for(int j=1;j<panes;j++){
                                var p0=Vector3.Lerp(a,b,j/(float)panes)+out1;
                                FrameLine(At(p0,lo),At(p0,hi),(b-a).normalized*.034f,Frame);
                            }
                        }
                    }
                    Strip(At(a,roof),At(b,roof),6.04f,Vent);
                    if(near){
                        for(int j=0;j<19;j++)
                            Strip(At(a,roof+.16f+j*.3f)+out1,At(b,roof+.16f+j*.3f)+out1,.106f,Frame);
                        Beam(At(a,Ground),At(a,roof+6.04f),.097f,Rail,41,4);
                        Beam(At(a,roof+6.04f),At(b,roof+6.04f),.096f,WhiteSteel,41,4);
                    }
                    var mid=V(28,roof+6.04f,-5);
                    m.Tri(World(mid),World(At(a,mid.y)),World(At(b,mid.y)),0x7c8586,41);
                }
                if(near){
                    for(int k=-1;k<=1;k++){
                        Box(4.84f,6.1f,roof+6.04f,roof+7.11f,0x8c989b,41,31.15f,k*8.4f-2);
                        for(int s=-1;s<=1;s+=2){
                            float z=k*8.4f-2+s*1.43f;
                            Drum(12,1.19f,1.19f,roof+7.11f,roof+7.27f,Edge,41,31.15f,z);
                            for(int j=-2;j<=2;j++)
                                Beam(V(30.28f,roof+7.31f,z+j*.34f),V(32.02f,roof+7.31f,z+j*.34f),.049f,Rail,41,4);
                        }
                    }
                }
            }
            public void Build(){
                Lobby();EastWing();
                for(int f=4;f<72;f++)for(int i=0;i<8;i++)Floor(i,f);
                Spire();
            }
        }
    }
}
