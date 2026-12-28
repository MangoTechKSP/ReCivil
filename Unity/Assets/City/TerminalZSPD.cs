using System;
using UnityEngine;

namespace ReCivil {
    // The first terminal lives in the 17L strip frame in AirfieldArt. Everything
    // here uses one rotated metre grid through the centre of the T2 gallery.
    // Gate origins and stand centre lines © OpenStreetMap contributors, ODbL.
    // See docs/pudong.md for the sources and the reconstructed portions.
    public sealed partial class TerminalZSPD : Form {
        public const double Lat=31.1535973,Lon=121.8059271;
        const float Yaw=.3136847655f,East=.95120304f,North=.30856568f;
        const float Seam=-418.05f,Crossing=-1863.2f,West=-855.35f,EastArm=32.9f;
        const int Pearl=0xe4e7e5,Al=0xb5bfc2,Rib=0x79878e,Dusk=0x263b46,Glaze=0x537586,
            Limestone=0xbfb9ac,Ink=0x293033,Lantern=0xffc675,Rail=0xd6dcdc;
        readonly bool fine;
        TerminalZSPD(Batch b,Vector3 p,float a,bool f):base(b,p,a+Yaw){fine=f;}
        public static Vector2 SatelliteOffset=>new Vector2(Seam*East-Crossing*North,Seam*North+Crossing*East);
        public static void Build(Batch b,Vector3 p,float a,bool detail){
            var t=new TerminalZSPD(b,p,a,detail);
            t.Paving(GateTaxiDeck,0x7c8280,.005f);
            t.Paving(GateConcrete,0x9ea19f);t.Paving(GateService,0x777d7d);
            t.Routes(GateTaxi,false);t.Routes(GateLines,true);
            t.CheckIn();
            t.Viaduct();
            t.Gallery();
            t.Bridges(MainGates);
        }
        public static void Satellites(Batch b,Vector3 p,float a,bool detail){
            var t=new TerminalZSPD(b,p,a,detail);
            t.Paving(IslandTaxiDeck,0x7c8280,.005f);
            t.Paving(IslandConcrete,0x9ea19f);t.Paving(IslandService,0x777d7d);
            t.Routes(IslandTaxi,false);t.Routes(IslandLines,true);
            t.Lobe(West,1,-2355,-1376.4f);
            t.Lobe(EastArm,-1,-2353.2f,-1374.8f);
            t.Bridges(IslandGates);
        }
        static Vector3 At(float x,float z)=>V(x,0,z);
        static Vector3 Up(float h)=>V(0,h,0);
        static Vector3 Along(Vector3 a,Vector3 b){
            var d=b-a;
            return V(d.x,0,d.z).normalized;
        }
        static Vector3 Side(Vector3 d)=>V(-d.z,0,d.x);
        static float Blend(float a,float b,float t)=>a+(b-a)*t;
        static bool Near(Vector3 p,Vector3 a,Vector3 b,float margin){
            var d=b-a;
            float k=Mathf.Clamp01(Vector3.Dot(p-a,d)/Mathf.Max(.01f,d.sqrMagnitude));
            return (p-a-d*k).sqrMagnitude<=margin*margin;
        }
        public static bool Covers(float east,float north){
            float x=east*East+north*North,z=north*East-east*North;
            if(x< -1248 || x>406 || z< -2502 || z>1025)return false;
            if(z> -1100){
                if(OnPaving(GateConcrete,x,z) || OnPaving(GateService,x,z) || OnPaving(GateTaxiDeck,x,z))return true;
                if(x< -180 && z> -722 && z<823){
                    var p=At(x,z);
                    for(int k=1;k<Piers.Length;k++){
                        var a=Piers[k-1];var b=Piers[k];a.y=b.y=0;
                        if(Near(p,a,b,Mathf.Max(DeckHalf[k-1],DeckHalf[k])+1))return true;
                    }
                }
            }else if(OnPaving(IslandConcrete,x,z) || OnPaving(IslandService,x,z) || OnPaving(IslandTaxiDeck,x,z))return true;
            if(x< -985 || x>165 || z< -2470 || z>760)return false;
            if(z> -950){
                if(x> -245 && x<5 && z> -203 && z<217)return true;
                if(x> -32 && x<5 && z> -268 && z< -198)return true;
                if(z> -729 && z<706 && Mathf.Abs(x-35)<GalleryHalf(z)+2.5f)return true;
            }else{
                float u=x<Seam?x-West:EastArm-x;
                float t=Mathf.Abs(z-Crossing);
                if(u>= -23 && t<493){
                    float dx=Mathf.Max(0,243.65f-u)/222,dz=Mathf.Max(0,252-t)/225;
                    if(dx*dx+dz*dz>=.984f)return true;
                }
            }
            var point=At(x,z);
            foreach(var g in z> -950?MainGates:IslandGates){
                if(Mathf.Abs(g.Body.x-x)>115 || Mathf.Abs(g.Body.z-z)>140)continue;
                if(Near(point,g.Body,g.Post,3.6f))return true;
                foreach(var d in g.Cabs)if(Near(point,g.Post,d,2.6f))return true;
            }
            return false;
        }
        void Lid(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int paint,int style=41){
            if(Vector3.Cross(b-a,d-a).y>0)Quad(a,b,c,d,paint,style);
            else Quad(d,c,b,a,paint,style);
        }
        void Leaf(Vector3 a,Vector3 b,Vector3 c,int paint,int style=41){
            if(Vector3.Cross(b-a,c-a).y>0)m.Tri(World(a),World(b),World(c),paint,style);
            else m.Tri(World(c),World(b),World(a),paint,style);
        }
        // The vertical section is preserved on sloping deck runs and moving bridges.
        void Girder(Vector3 a,Vector3 b,float w,float height,int paint,int style=41,bool shut=true){
            var u=Side(Along(a,b))*(w*.5f);
            var y=Up(height);
            Quad(a+u,b+u,b+u+y,a+u+y,paint,style);
            Quad(b-u,a-u,a-u+y,b-u+y,paint,style);
            Quad(a+u+y,b+u+y,b-u+y,a-u+y,paint,style);
            if(!shut)return;
            Quad(a-u,b-u,b+u,a+u,paint,style);
            Quad(a-u,a+u,a+u+y,a-u+y,paint,style);
            Quad(b+u,b-u,b-u+y,b+u+y,paint,style);
        }
        // A complete sill, plinth, service floor and glazed stack along each apron.
        void Curtain(Vector3 a,Vector3 b,Vector3 outside,float ta,float tb,int floor=0){
            if(Vector3.Dot(Side(b-a),outside)<0){
                var p=a;a=b;b=p;float h=ta;ta=tb;tb=h;
            }
            var n=Side(Along(a,b));
            Quad(a-Up(3.8f),b-Up(3.8f),b+Up(5.4f),a+Up(5.4f),floor==0?0xaaa99e:Limestone,43);
            Quad(a+Up(5.4f),b+Up(5.4f),b+Up(tb),a+Up(ta),Glaze,18,5.4f);
            if(!fine)return;
            var p0=a+Up(ta);var p1=b+Up(tb);
            Girder(p0-Up(.62f),p1-Up(.62f),1.7f,.72f,Pearl);
            Girder(a+Up(5.16f),b+Up(5.16f),1.12f,.57f,Rail);
            Girder(a+Up(9.75f),b+Up(9.75f),.85f,.4f,Rib);
            Girder(a+Up(14.05f),b+Up(14.05f),.92f,.43f,Al);
            int count=Math.Max(1,Mathf.RoundToInt((b-a).magnitude/4.5f));
            for(int i=0;i<count;i++){
                float f=(i+.5f)/count;
                var e=a+(b-a)*f+n*.085f;
                float end=Blend(ta,tb,f);
                bool frame=i%4==0;
                Beam(e+Up(frame?0:5.5f),e+Up(end-.24f),frame?.19f:.093f,frame?Al:Rib,41,4);
                if(frame && (b-a).magnitude>12){
                    var step=Along(a,b)*1.62f;
                    Girder(e-step+Up(.08f),e+step+Up(.08f),.13f,3.62f,0x64747a,43);
                    Girder(e-step+Up(3.7f),e+step+Up(3.7f),.58f,.24f,Rail);
                }
            }
        }

        const float Apex=-135.75f,South=-199.5f,Northern=214.5f,Depart=12.6f;
        static float Wave(float x){
            // The glass end rises above the middle span and dips over the two
            // secondary supports. The surveyed eave is 32.2 m above the apron.
            float t=(x-Apex)*(Mathf.PI/54.25f);
            return 28.85f+4.55f*Mathf.Cos(t)+1.2f*Mathf.Cos(t*.5f);
        }
        static Vector3 Crest(float x,float z)=>V(x,Wave(x),z);
        void CheckIn(){
            int n=fine?96:32;
            for(int i=0;i<n;i++){
                float a=Apex-108.5f+217f*i/n,b=Apex-108.5f+217f*(i+1)/n;
                var sw=Crest(a,South);var nw=Crest(a,Northern);
                var se=Crest(b,South);var ne=Crest(b,Northern);
                int metal=i%4==0?0xd2d9da:0xdbe0e1;
                Lid(sw,nw,ne,se,metal);
                Quad(se-Up(.7f),ne-Up(.7f),nw-Up(.7f),sw-Up(.7f),0xa69b8e,41);
                Quad(sw,se,se-Up(.7f),sw-Up(.7f),Al,41);
                Quad(ne,nw,nw-Up(.7f),ne-Up(.7f),Al,41);
                if(fine && i%3==0)Girder(sw,nw,.082f,.079f,0xc7d0d1,41,false);
            }
            // The entrance hall below the canopy is 138 m wide. The west upper
            // glazing leans out over the pavement, leaving the traffic deck open.
            Box(138,408,-4,Depart,Limestone,43,-123,7.5f);
            for(int side=-1;side<=1;side+=2){
                float x=Apex+108.5f*side;
                var p=Crest(x,South);var q=Crest(x,Northern);
                Girder(p-Up(.74f),q-Up(.74f),.54f,.79f,Al);
                EndGlass(side);
                if(fine)Plinth(side);
                float u=side<0?-192:-54;
                float head=side<0?-198:-48;
                for(int k=0;k<23;k++){
                    float z=South+18*k;
                    var a=V(u,Depart,z+3);var b=V(u,Depart,z+21);
                    if(k==22)b.z=Northern-3;
                    var a1=Crest(head,a.z)-Up(.68f);var b1=Crest(head,b.z)-Up(.68f);
                    if(side<0)Quad(a,b,b1,a1,0x456271,18);
                    else Quad(b,a,a1,b1,0x587783,18);
                    if(!fine)continue;
                    Beam(a,a1,.27f,Al,41,6);
                    for(int j=1;j<=4;j++){
                        float t=j*.194f;
                        Girder(a+(a1-a)*t,b+(b1-b)*t,.21f,.115f,Rail);
                    }
                    if(side>0)continue;
                    for(int j=1;j<8;j++){
                        float k1=j/8f;
                        var offset=At(-.043f,0);
                        var step=a+(b-a)*k1;var tip=a1+(b1-a1)*k1;
                        Beam(step+offset,tip+offset,j==4?.095f:.042f,j==4?Rail:Al,41,4);
                    }
                    if(k%2==0)Vestibule(z+9);
                }
            }
            for(int k=0;k<=23;k++){
                float z=South+k*18;
                // Each truss bears on two Y frames and a raked pair at the kerbs.
                foreach(float x in new[]{Apex-91.35f,Apex-44.5f,Apex+44.5f,Apex+91.35f}){
                    var root=V(x,Depart,z);
                    bool road=x< -220;
                    if(road || x> -53){
                        float bottom=road?x-4.3f:x-6;
                        Beam(V(bottom,road?Depart:-3,z),Crest(x+(road?-10:5),z)-Up(.7f),.39f,Rail,41,fine?9:5);
                    }else if(fine && (k==0 || k==23)){
                        root.z+=k==0?3.27f:-3.27f;
                        var fork=root+Up(5.25f);
                        Beam(root,fork,.41f,Al,41,8);
                        for(int s=-1;s<=1;s+=2)Beam(fork,Crest(x+7*s,root.z)-Up(.7f),.26f,Al,41,7);
                    }
                }
                if(!fine)continue;
                for(int i=0;i<18;i++){
                    float a=-243+3.05f*i,b=a+3.05f;
                    var p=Crest(a,z)-Up(.81f);var q=Crest(b,z)-Up(.81f);
                    var pad=Up(.92f+1.7f*Mathf.Sin(Mathf.PI*i/18));
                    var next=Up(.92f+1.7f*Mathf.Sin(Mathf.PI*(i+1)/18));
                    Beam(p,q,.122f,Rail,41,5);
                    Beam(p-pad,q-next,.095f,Al,41,5);
                    Beam(p,q-next,.06f,Al,41,4);
                    Beam(q-next,q,.054f,Al,41,4);
                    if(k<23 && i%3==0)Girder(p,p+At(0,18),.138f,.13f,Al);
                }
            }
            // Five expansion fields, three at 90 m and two at 72 m.
            foreach(float z in new[]{South+72,South+162,South+252,South+342}){
                for(int i=0;i<n;i++){
                    float x=Apex-108.5f+217f*i/n;
                    Girder(Crest(x,z)-Up(.015f),Crest(x+217f/n,z)-Up(.015f),.41f,.14f,Rib,41,false);
                }
            }
        }
        void EndGlass(int sign){
            float z=sign>0?Northern-3:South+3;
            int count=fine?60:24;
            var shift=At(0,.22f*sign);
            for(int i=0;i<count;i++){
                float t=(float)i/count,u=(float)(i+1)/count;
                var a=V(Blend(-192,-54,t),Depart,z);var b=V(Blend(-192,-54,u),Depart,z);
                var p=Crest(Blend(-198,-48,t),z)-Up(.63f);var q=Crest(Blend(-198,-48,u),z)-Up(.63f);
                int glass=i%5==0?0x517485:i%5==2?0x668692:0x597988;
                if(sign>0)Quad(a,b,q,p,glass,18);
                else Quad(b,a,p,q,glass,18);
                if(!fine)continue;
                Beam(a+shift,p+shift,i%4==0?.166f:.083f,i%4==0?Al:Dusk,41,5);
                if(i%4==0){
                    Beam(a+shift+Up(.6f),p+shift-At(0,sign*.15f),.083f,Al,41,4);
                    var end=V(b.x,Depart,z);var post=p+shift;
                    Beam(end+shift,post,.068f,Rib,41,4);
                }
                int bars=Math.Max(2,(int)((Math.Min(p.y,q.y)-Depart)/1.65f));
                for(int j=1;j<=bars;j++){
                    float drop=1.62f*j;
                    var l=a+(p-a)*(drop/(p.y-a.y));var r=b+(q-b)*(drop/(q.y-b.y));
                    Girder(l+shift*.41f,r+shift*.41f,.17f,.09f,0x344958,41,false);
                }
                if(i%3==1)Girder(a+shift-Up(.51f),b+shift-Up(.51f),.26f,.32f,Lantern,5);
            }
            Girder(V(-192,Depart-.4f,z),V(-54,Depart-.4f,z),1.3f,.41f,Al);
        }

        void Plinth(int sign){
            float z=7.5f+sign*204.06f;
            int c=0x9b9487;
            for(int i=0;i<=46;i++){
                float x=-192+i*3;
                Box(.054f,.115f,.01f,Depart-.47f,c,43,x,z);
                if(i%3==1){
                    Box(.224f,.22f,9.14f,10.7f,Ink,41,x,z);
                    Box(.176f,.26f,9.33f,10.54f,Lantern,5,x,z);
                }
            }
            for(int i=1;i<10;i++)Box(138,.136f,1.22f*i,1.22f*i+.052f,c,43,-123,z);
            for(int i=0;i<4;i++){
                float x=-177.5f+34.5f*i;
                Box(9.1f,.39f,0,4.54f,Dusk,41,x,z);
                Box(9.86f,1.74f,4.52f,4.89f,Al,41,x,z+.74f*sign);
                for(int j=-3;j<=3;j++)Box(.117f,.46f,.11f,4.47f,Rib,41,x+1.16f*j,z);
                for(int j=1;j<6;j++)Box(9.11f,.491f,.61f*j,.61f*j+.086f,Rib,41,x,z);
            }
            for(int k=0;k<24;k++){
                float x=-195.5f+6.26f*k;
                var top=Crest(x,z+2.75f*sign)-Up(.8f);
                var a=V(x,Depart+.29f,z+sign*.47f);
                Beam(a,top,.118f,Al,41,5);
                Beam(a+Up(4.05f),top+At(4.6f,0)-Up(1.7f),.077f,Rib,41,4);
            }
        }

        // Main deck centres follow the departing northbound carriageway.
        // The two merges use the separate kerbside lane to taper the pavement.
        static readonly Vector3[] Piers={
            V(-222.7f,.04f,-706.5f),V(-214,2.14f,-646.2f),V(-216.4f,9.5f,-476),
            V(-218.3f,Depart,-337.1f),V(-216,Depart,-289.5f),V(-212.1f,Depart,-201.7f),
            V(-212.1f,Depart,216.4f),V(-212,Depart,272.8f),V(-210.1f,Depart,330),
            V(-209.4f,11.8f,414.9f),V(-209.4f,10.9f,443.2f),V(-220,8.2f,502.1f),
            V(-239.4f,5.6f,559.1f),V(-261.5f,4.15f,601.9f),V(-330.6f,2.4f,690.3f),
            V(-351.7f,1.83f,723.1f),V(-365.6f,1.12f,757.6f),V(-374.5f,.04f,810.4f)
        };
        static readonly float[] DeckHalf={6.84f,6.84f,6.84f,7.58f,12.16f,20.3f,20.3f,13,7.74f,7.34f,
            7.34f,7.34f,7.34f,7.34f,7.34f,7.34f,7.34f,7.34f};
        static Vector3 HalfDeck(int i){
            var a=Side(Along(Piers[Math.Max(0,i-1)],Piers[i]));
            var b=Side(Along(Piers[i],Piers[Math.Min(Piers.Length-1,i+1)]));
            if(i==0)return b*DeckHalf[i];
            if(i==Piers.Length-1)return a*DeckHalf[i];
            var n=(a+b).normalized;
            return n*(DeckHalf[i]/Vector3.Dot(n,a));
        }
        public static RoadFloor BridgeFloor(Vector2 origin){
            var deck=new RoadFloor.Deck();
            Vector3 EastNorth(Vector3 v)=>V(East*v.x-North*v.z,0,North*v.x+East*v.z);
            for(int i=1;i<Piers.Length;i++){
                var a=Piers[i-1];var b=Piers[i];
                var u=HalfDeck(i-1);var v=HalfDeck(i);
                deck.Quad(EastNorth(a+u),EastNorth(b+v),EastNorth(b-v),EastNorth(a-u));
            }
            return deck.Build(origin);
        }
        void Vestibule(float z){
            // Recessed sliding leaves and solid reveals at the kerb. Keeping
            // the sills above the pavement avoids coplanar flicker on approach.
            float y=Depart+.19f;
            Box(3.49f,10,y,y+3.64f,0x3c5865,18,-193.5f,z);
            Box(4.92f,11.4f,y+3.58f,y+3.86f,Pearl,41,-194,z);
            Box(5.16f,11.65f,y+3.83f,y+3.96f,0x89979d,41,-194,z);
            for(int j=-2;j<=2;j++){
                Box(.136f,.12f,y+.01f,y+3.64f,Al,41,-195.27f,z+j*2);
            }
            for(int side=-1;side<=1;side+=2){
                Box(.105f,.19f,y,y+3.64f,Al,41,-195.28f,z+side*4.93f);
                Box(3.31f,.18f,y+.04f,y+.23f,Rib,41,-193.56f,z+side*4.95f);
                for(int k=0;k<3;k++)
                    Box(.084f,.205f,y+.19f,y+3.6f,Rail,41,-194.82f+1.28f*k,z+side*4.95f);
                Box(3.38f,.167f,y+2.75f,y+2.88f,Al,41,-193.6f,z+side*4.98f);
                Box(.15f,1.95f,y+.07f,y+2.74f,side<0?0x4c6a76:0x445e68,18,-195.38f,z+side);
                Box(.203f,.107f,y+.06f,y+2.77f,Dusk,41,-195.43f,z+side*.055f);
                Beam(V(-195.61f,y+.84f,z+side*.19f),V(-195.61f,y+1.78f,z+side*.19f),.032f,Pale,41,7);
                for(int k=0;k<2;k++)
                    Box(.19f,.058f,y+.82f+.94f*k,y+.87f+.94f*k,Al,41,-195.53f,z+side*.19f);
                Box(.66f,2.63f,y+3.51f,y+3.58f,0xffedc3,5,-195.8f,z+side*3);
                for(int k=0;k<3;k++){
                    float zz=z+side*(1.73f+k*1.46f);
                    Drum(10,.133f,.108f,y,y+.78f,0x909c9f,41,-197.91f,zz);
                    Drum(10,.119f,.121f,y+.58f,y+.66f,Lantern,5,-197.91f,zz);
                    Drum(10,.114f,.088f,y+.779f,y+.846f,Rail,41,-197.91f,zz);
                }
            }
            Box(.141f,9.87f,y+.04f,y+.216f,Rib,41,-195.3f,z);
            Box(.235f,9.92f,y+2.74f,y+2.9f,Rail,41,-195.29f,z);
            Box(.256f,4.3f,y+2.89f,y+3.12f,Dusk,41,-195.36f,z);
            for(int j=-2;j<=2;j++)Box(.033f,1.83f,y+1.28f,y+1.36f,0xb6ceca,41,-195.53f,z+1.99f*j);
            Box(.67f,10.52f,y+3.48f,y+3.58f,0xa2a9aa,41,-196.09f,z);
            for(int j=-2;j<=2;j++)
                Box(.324f,1.49f,y+3.464f,y+3.49f,0xfff7d6,5,-196.12f,z+2*j);
        }
        void DrivePaint(){
            // Interpolate the actual slip-road boundaries rather than drawing
            // hatching against a fixed rectangle as the turn narrows.
            for(int j=6;j<=7;j++){
                var a=Piers[j];var b=Piers[j+1];var u=HalfDeck(j);var v=HalfDeck(j+1);
                for(int side=-1;side<=1;side+=2){
                    var p=a+u*side;var q=b+v*side;
                    var inward=Side(Along(p,q))*(-side);
                    var edge=p+inward*.39f;var end=q+inward*.39f;
                    var h=Up(.024f);
                    float d=side<0?9.7f:3.34f;
                    var x=edge+inward*(j==6?d:d*.56f);
                    var y=end+inward*(j==6?d*.56f:.28f);
                    Girder(x+h,y+h,.164f,.011f,Pearl,43,false);
                    Girder(edge+h,end+h,.097f,.011f,Pearl,43,false);
                    for(int i=0;i<25;i++){
                        float f=(i+.24f)/25;
                        float shift=(side<0?1.87f:.89f)/(end-edge).magnitude;
                        float width=(side<0?.41f:.27f)/(end-edge).magnitude;
                        if(f+width+shift>1)continue;
                        var lift=Up(.022f);
                        var a1=edge+(end-edge)*f+lift;
                        var b1=x+(y-x)*(f+shift)+lift;
                        Lid(a1,b1,b1+(y-x)*width,a1+(end-edge)*width,Pearl,43);
                    }
                }
            }
        }
        void Viaduct(){
            var drop=Up(1.21f);
            for(int k=1;k<Piers.Length;k++){
                var a=Piers[k-1];var b=Piers[k];
                var l=HalfDeck(k-1);var r=HalfDeck(k);
                Lid(a+l,b+r,b-r,a-l,0x555b5d,43);
                Quad(a+l-drop,a-l-drop,b-r-drop,b+r-drop,0x868a87,43);
                for(int side=-1;side<=1;side+=2){
                    var p=a+l*side;var q=b+r*side;
                    if(side>0)Quad(p-drop,q-drop,q,p,Al,43);
                    else Quad(q-drop,p-drop,p,q,Al,43);
                    Girder(p,q,.39f,.66f,0xbfc1ba,43);
                    if(!fine)continue;
                    Beam(p+Up(1.03f),q+Up(1.03f),.077f,Al,41,8);
                    Girder(p+Up(.613f),q+Up(.613f),.449f,.072f,Rail,43);
                    var inward=Side(Along(p,q))*(-side);
                    var low=p+inward*.303f;var high=q+inward*.303f;
                    Girder(low,high,.25f,.126f,0x979894,43);
                    float len=(q-p).magnitude;
                    int steps=Math.Max(1,(int)(len/3.85f));
                    for(int j=0;j<steps;j++){
                        var post=p+(q-p)*((float)j/steps);
                        Beam(post+Up(.59f),post+Up(1.05f),.057f,Rib,41,4);
                        if(j%2==0){
                            var lamp=post+inward*.222f;
                            var along=Along(p,q);
                            Girder(lamp-along*.41f+Up(.244f),lamp+along*.41f+Up(.244f),.115f,.282f,Al);
                            lamp+=inward*.061f;
                            Girder(lamp-along*.32f+Up(.308f),lamp+along*.32f+Up(.308f),.042f,.15f,Lantern,5);
                        }
                    }
                }
                int bays=Math.Max(1,Mathf.RoundToInt((b-a).magnitude/29));
                for(int i=0;i<bays;i++){
                    float f=(i+.5f)/bays;
                    var centre=a+(b-a)*f;
                    if(centre.y<1.75f)continue;
                    var arm=(l+(r-l)*f)*.76f;
                    Girder(centre-arm-Up(2.35f),centre+arm-Up(2.35f),2.7f,1.17f,Limestone,43);
                    for(int side=-1;side<=1;side+=2){
                        var foot=centre+arm*(side*.78f);
                        if(foot.y<=2.4f)continue;
                        Drum(fine?10:6,.76f,.99f,-3,foot.y-2.26f,Limestone,43,foot.x,foot.z);
                        if(fine)Drum(10,1.02f,1.62f,foot.y-3.34f,foot.y-2.32f,Al,43,foot.x,foot.z);
                    }
                }
                if(!fine || k==6)continue;
                for(int mark=-1;mark<=1;mark++){
                    if((k==7 || k==8) && mark!=0)continue;
                    var p=a+l*(mark*.53f)+Up(.035f);
                    var q=b+r*(mark*.53f)+Up(.035f);
                    int slots=Math.Max(1,(int)((q-p).magnitude/8.3f));
                    for(int i=0;i<slots;i++){
                        var d=(q-p)/slots;var f=p+d*i;
                        Girder(f,f+d*.48f,.145f,.013f,Pearl,43,false);
                    }
                }
            }
            Box(6.68f,410,Depart-.1f,Depart+.19f,0xb4b1a7,43,-195.08f,7.5f);
            if(!fine)return;
            for(int i=-1;i<4;i++)for(int j=0;j<53;j++){
                float x=-220.4f+3.72f*i;
                if(i==3)continue;
                float z= -200+j*7.85f;
                Box(.155f,3.6f,Depart+.042f,Depart+.058f,Pearl,43,x,z);
            }
            for(int i=0;i<23;i++){
                float z=South+9+18*i;
                if(i%2==0)for(int j=-4;j<=4;j++)Box(7.2f,.37f,Depart+.058f,Depart+.073f,Pearl,43,-201.95f,z+.79f*j);
                // The kerbside bay has a lit upright and a slender guard at the nose.
                var island=At(-207.21f,z+4.5f);
                Box(1.83f,6.02f,Depart+.015f,Depart+.233f,Limestone,43,island.x,island.z);
                for(int s=-1;s<=1;s+=2){
                    float end=island.z+s*3.01f;
                    Drum(14,.921f,.915f,Depart+.022f,Depart+.218f,Rail,43,island.x,end);
                    Box(.124f,5.99f,Depart+.223f,Depart+.309f,Rail,43,island.x+.873f*s,island.z);
                    Box(.094f,5.56f,Depart+.035f,Depart+.059f,0xffd67c,43,island.x+1.24f*s,island.z);
                }
                Box(.16f,2.27f,Depart,Depart+3.45f,Ink,41,-207.21f,z+4.5f);
                Box(.183f,1.96f,Depart+1.3f,Depart+3.34f,0xffe7aa,5,-207.21f,z+4.5f);
                Drum(8,.106f,.104f,Depart,Depart+.93f,Al,41,-207.21f,z+2.98f);
                Beam(V(-226.5f,Depart+.062f,z-8),V(-226.5f,Depart+.062f,z+10),.079f,Pale,43,4);
            }
            DrivePaint();
            for(int i=0;i<49;i++){
                float z= -333+i*2.55f,f=Mathf.Clamp01((z+337)/128);
                Beam(V(-217+8*f,Depart+.057f,z),V(-215+10.6f*f,Depart+.057f,z+1.08f),.145f,Pearl,43,4);
            }
        }

        // The roof extends over departure traffic. Restrict road clipping
        // to the actual ground halls, including the flared gate gallery.
        internal static RoadFloor GroundFloor(Vector2 origin){
            var ground=new System.Collections.Generic.List<Vector2>();
            var index=new System.Collections.Generic.List<int>();
            void Point(float x,float z)=>ground.Add(new Vector2(East*x-North*z,North*x+East*z));
            void Base(float a,float b,float l,float r,float ll,float rr){
                int start=ground.Count;
                Point(l,a);Point(r,a);Point(rr,b);Point(ll,b);
                index.Add(start);index.Add(start+1);index.Add(start+2);
                index.Add(start);index.Add(start+2);index.Add(start+3);
            }
            Base(-196.5f,211.5f,-192,-54,-192,-54);
            Base(-153,153,-54,6,-54,6);
            Base(-258,-227,-14,4.5f,-23.7f,4.5f);
            Base(-227,-151,-30.15f,4.5f,-30.15f,4.5f);
            for(int i=1;i<GallerySections.Length;i++){
                float a=GallerySections[i-1],b=GallerySections[i];
                float u=GalleryHalf(a),v=GalleryHalf(b);
                Base(a,b,35-u,35+u,35-v,35+v);
            }
            return new RoadFloor(origin,ground.ToArray(),index.ToArray());
        }
        static float GalleryHalf(float z){
            if(z< -557)return Blend(32.4f,44.1f,Mathf.Clamp01((-z-557)/55));
            return Blend(32.4f,44.6f,Mathf.Clamp01((z-533)/55));
        }
        static Vector3 Span(float z,float u){
            return V(35+u*GalleryHalf(z),18.32f+4.25f*(1-u*u),z);
        }
        static readonly float[] GallerySections={-724.7f,-612,-557,-258,-153,153,533,588,702.3f};
        void Gallery(){
            // A shallow barrel with flared ends carries a line of individual
            // northlights. Keep the 1,404 m central run continuous at both LODs.
            float[] cuts=GallerySections;
            int steps=fine?24:10;
            for(int j=1;j<cuts.Length;j++){
                float a=cuts[j-1],b=cuts[j];
                for(int i=0;i<steps;i++){
                    float u=-1+2f*i/steps,v=-1+2f*(i+1)/steps;
                    var p=Span(a,u);var q=Span(a,v);var r=Span(b,v);var s=Span(b,u);
                    Lid(p,q,r,s,i%3==0?0xced6d8:0xdce1df);
                    if(fine)Girder(p-Up(.01f),s-Up(.01f),.105f,.12f,Al,41,false);
                    if(j==1)Curtain(At(p.x,a),At(q.x,a),At(0,-1),p.y,q.y);
                    if(j==cuts.Length-1)Curtain(At(s.x,b),At(r.x,b),At(0,1),s.y,r.y);
                }
                foreach(int side in new[]{-1,1}){
                    Curtain(At(35+side*GalleryHalf(a),a),At(35+side*GalleryHalf(b),b),At(side,0),18.32f,18.32f);
                }
            }
            if(fine){
                for(int i=0;i<78;i++){
                    float z=-713.2f+i*18;
                    for(int s=-1;s<=1;s+=2){
                        var a=V(35+s*9.25f,22.04f,z);
                        var b=V(35+s*9.25f,22.04f,z+13.9f);
                        var c=V(35,23.64f,z+13.9f);
                        var d=V(35,23.64f,z);
                        Lid(a,b,c,d,0x8ca5af,18);
                        Girder(a,b,.33f,.26f,Al);
                        Girder(a,d,.3f,.21f,Pearl);
                        Girder(b,c,.3f,.21f,Pearl);
                        for(int r=1;r<4;r++)Girder(a+At(0,r*3.47f),d+At(0,r*3.47f),.088f,.11f,Al);
                        var e=V(35,22.13f,z);
                        var f=e+At(0,13.9f);
                        if(s<0){Quad(a,d,e-Up(.34f),a-Up(.34f),Rib);Quad(c,b,b-Up(.34f),f-Up(.34f),Rib);}
                        else{Quad(d,a,a-Up(.34f),e-Up(.34f),Rib);Quad(b,c,f-Up(.34f),b-Up(.34f),Rib);}
                    }
                }
            }else Box(15.1f,1404,22.12f,22.85f,0x809ca6,41,35,-11.2f);
            // The central transfer wing steps down to an asymmetric baggage spur.
            Box(60,306,-3.7f,16.6f,Glaze,18,-24,0);
            Box(60.65f,307,16.6f,17.33f,Al,41,-24,0);
            Vector3[] foot={At(-30.15f,-151),At(4.5f,-151),At(4.5f,-257),At(-13.3f,-263.3f),
                At(-17.9f,-239.1f),At(-21.3f,-240),At(-23.7f,-227.2f),At(-30.15f,-228.8f)};
            var centre=V(-12,15.4f,-213);
            for(int i=0;i<foot.Length;i++){
                var a=foot[i];var b=foot[(i+1)%foot.Length];
                Quad(a-Up(3.6f),b-Up(3.6f),b+Up(15.4f),a+Up(15.4f),0xb3b7b4,43);
                Leaf(centre,a+Up(15.4f),b+Up(15.4f),0xc1c8c8);
            }
            if(fine)for(int j=-7;j<=7;j++){
                float z=j*18.76f;
                Box(17.75f,6.75f,17.32f,18.08f,Rib,41,-12.5f,z);
                Box(16.96f,6.12f,18.07f,18.15f,Glaze,18,-12.5f,z);
                for(int i=-2;i<=2;i++)Box(.19f,6.52f,18.11f,18.28f,Al,41,-12.5f+i*3.22f,z);
            }
        }

        // Build the two arms in reflected local frames. Distance u runs inwards
        // from the long axis, t runs from the middle of the cross passage.
        // The four re-entrant quarter ellipses are part of the same continuous
        // eave as the fingers and the transfer hall. No cylinder intersections.
        static Vector3 DeckPoint(float x,int sign,int end,float u,float t){
            float dx=Mathf.Max(0,243.65f-u)/222,dz=Mathf.Max(0,252-t)/225;
            float clearance=Mathf.Min(21.65f+u,222*(Mathf.Sqrt(dx*dx+dz*dz)-1));
            float f=Mathf.Clamp01(clearance/21.65f);
            return V(x+sign*u,19.12f+3.22f*f*(2-f),Crossing+end*t);
        }
        void Lobe(float gx,int sign,float south,float north){
            float last=Mathf.Abs(gx-Seam);
            for(int end=-1;end<=1;end+=2){
                float cap=Mathf.Abs((end<0?south:north)-Crossing);
                Vector3 Roof(float u,float t)=>DeckPoint(gx,sign,end,u,t);
                Vector3 Slab(float u,float t)=>At(gx+u*sign,Crossing+end*t);
                // Joint geometry is shared from one row to the next. A chord
                // at t = 27 is also the outer wall of the central connector.
                int arc=fine?36:12,divisions=fine?32:12,bands=fine?12:5;
                float span=21.65f,from=cap;
                for(int s=0;s<=arc+bands;s++){
                    float a=Mathf.PI*.5f*Mathf.Min(1,(float)s/arc);
                    float to=s>arc?27f*(arc+bands-s)/bands:252-225*Mathf.Sin(a);
                    float width=21.65f+222*(1-Mathf.Cos(a));
                    for(int j=0;j<divisions;j++){
                        float f=(float)j/divisions,g=(float)(j+1)/divisions;
                        float u0=Blend(-21.65f,span,f),u1=Blend(-21.65f,span,g);
                        float v0=Blend(-21.65f,width,f),v1=Blend(-21.65f,width,g);
                        var p=Roof(u0,from);var q=Roof(u1,from);var r=Roof(v1,to);var v=Roof(v0,to);
                        Lid(p,q,r,v,(j%6==1)?0xdce0de:0xe4e7e5);
                        if(s==0)Curtain(Slab(u0,cap),Slab(u1,cap),At(0,end),p.y,q.y);
                    }
                    // The outside edge stays straight, even at the interchange.
                    if(s<=arc){
                        var a0=Slab(span,from);var b0=Slab(width,to);
                        Curtain(a0,b0,At(sign,end),19.12f,19.12f);
                        if(fine && s>0){
                            var a1=Roof(span-5.1f,from-4.25f);var b1=Roof(width-5.1f,to-4.25f);
                            Girder(a1-Up(.14f),b1-Up(.14f),1.12f,.38f,0xc7d2d4);
                        }
                    }
                    from=to;span=width;
                }
                Curtain(Slab(-21.65f,cap),Slab(-21.65f,0),At(-sign,0),19.12f,19.12f);
                Curtain(Slab(243.65f,27),Slab(last,27),At(0,end),19.12f,19.12f);
                for(int i=0;i<bands;i++){
                    float a=27f*i/bands,b=27f*(i+1)/bands;
                    Lid(Roof(243.65f,a),Roof(last,a),Roof(last,b),Roof(243.65f,b),Pearl);
                }
                // Clerestories taper into the triangular lantern. Vertical
                // returns and single-span standing seams hold up in side view.
                var main=Slab(-7.98f,86);var tip=Slab(-.9f,cap-32);
                LanternRun(main,tip,7.5f);
                if(fine){
                    for(int i=0;i<19;i++){
                        float t=102+19*i;
                        for(int flank=-1;flank<=1;flank+=2){
                            var p=Roof(5*flank,t)+Up(.036f);
                            var q=Roof(18*flank,t)+Up(.036f);
                            var r=Roof(12*flank,t)+Up(.036f);
                            Girder(p,r,.14f,.145f,Al);
                            Girder(r,q,.14f,.145f,Al);
                        }
                    }
                    // Emergency access doors at the spoke tips.
                    for(int side=-1;side<=1;side+=2){
                        float x=gx+side*8.3f,z=Crossing+end*cap;
                        Box(3.7f,.52f,.08f,4.19f,Dusk,41,x,z);
                        Box(4.3f,2.34f,4.19f,4.44f,Rail,41,x,z+end*.88f);
                        Box(1.7f,.22f,3.19f,3.84f,Lantern,5,x,z+end*.28f);
                    }
                }
            }
            LanternRun(At(gx+sign*119.1f,Crossing),At(Seam-sign*8,Crossing),7.86f);
            Crown(gx,sign);
            if(sign==1){
                Box(16.22f,7.5f,22.19f,23.24f,0xb3c3c9,41,Seam,Crossing);
                if(fine)for(int i=-3;i<=3;i++)Box(.16f,7.78f,23.23f,23.45f,Al,41,Seam+i*2.21f,Crossing);
            }
        }
        void LanternRun(Vector3 a,Vector3 b,float width){
            var side=Side(Along(a,b));
            Girder(a+Up(21.91f),b+Up(21.91f),width,.87f,0x748a96,41);
            for(int i=-1;i<=1;i+=2){
                var u=side*(width*.5f*i);
                Lid(a+u+Up(22.79f),b+u+Up(22.79f),b+Up(23.63f),a+Up(23.63f),0x86a3ae,18);
                if(fine)Girder(a+u+Up(22.68f),b+u+Up(22.68f),.39f,.27f,Al,41);
                if(!fine)continue;
                int n=Math.Max(1,Mathf.RoundToInt((b-a).magnitude/4.65f));
                for(int j=0;j<=n;j++){
                    var p=a+(b-a)*((float)j/n);
                    Girder(p+u+Up(22.76f),p+Up(23.6f),j%4==0?.22f:.095f,.12f,Rail,41,false);
                }
            }
        }

        // Tip spacing is 180 m along the pier. The third tip is 132.29 m
        // inland so that the other two chords are 160 m. The arched edges
        // follow a ruled lower curb and climb towards a double-curved centre.
        void Crown(float x,int sign){
            Vector3 Node(float v,float u){
                float t=90*v;
                float baseU=-8-4.4f*(1-v*v);
                float nip=Mathf.Abs(v);
                float tip=124.29f-132.29f*nip-45*nip*(1-nip);
                float f=(tip-baseU)*u+baseU;
                float h=23.25f+(1-nip*nip)*(1.52f+6.08f*4*u*(1-u))+.95f*u*(1-nip);
                return V(x+f*sign,h,Crossing+t);
            }
            int length=fine?48:16,bands=fine?19:7;
            for(int i=0;i<length;i++){
                float v=-1+2f*i/length,w=-1+2f*(i+1)/length;
                for(int j=0;j<bands;j++){
                    float u=(float)j/bands,k=(float)(j+1)/bands;
                    var a=Node(v,u);var b=Node(v,k);var c=Node(w,k);var d=Node(w,u);
                    int shade=j==0 || j==bands-1?0xb9c6ca:(i+j)%4==0?0x668395:0x72909e;
                    if(i!=0)Leaf(a,b,c,shade,18);
                    if(i!=length-1)Leaf(a,c,d,shade,18);
                    if(fine){
                        if(i!=0 && i%3==0)Beam(a,b,.097f,Al,41,5);
                        if(j>0 && j%2==1)Beam(a,d,.081f,0x94a8ae,41,4);
                    }
                }
                for(int j=0;j<=1;j++){
                    var a=Node(v,j);var b=Node(w,j);
                    var lo=V(a.x,21.88f,a.z);var hi=V(b.x,21.88f,b.z);
                    if((j==1)==(sign>0))Quad(hi,lo,a,b,Glaze,18);
                    else Quad(lo,hi,b,a,Glaze,18);
                    Girder(a-Up(.22f),b-Up(.22f),fine?.94f:1.34f,.47f,Pearl);
                    if(fine){
                        if(i!=0 || j==0)Beam(a,lo,.131f,Rib,41,6);
                        Girder(a-Up(.46f),b-Up(.46f),1.23f,.21f,Al);
                    }
                }
            }
        }

        void Bridges(Gate[] plan){
            foreach(var g in plan){
                var a=g.Body;var b=g.Post;var outwards=Along(a,b);
                var side=Side(outwards);
                Girder(a+Up(6.12f),b+Up(6.12f),4.25f,3.69f,Glaze,18);
                Girder(a+Up(9.78f),b+Up(9.78f),4.54f,.41f,Al);
                Drum(fine?10:6,.82f,1.22f,-.85f,6.32f,Limestone,43,b.x,b.z);
                Drum(fine?16:7,2.64f,2.64f,5.93f,10.4f,0x8299a3,18,b.x,b.z);
                if(fine){
                    Drum(16,2.85f,2.81f,10.36f,10.71f,Pearl,41,b.x,b.z);
                    Drum(12,1.26f,1.23f,10.7f,11.04f,Rib,41,b.x,b.z);
                    Girder(a+Up(6),b+Up(6),4.44f,.51f,Rib);
                    Girder(a+Up(8.92f),b+Up(8.92f),4.35f,.13f,Rail);
                    int count=Math.Max(2,(int)((b-a).magnitude/3.7f));
                    for(int j=1;j<count;j++){
                        var p=a+(b-a)*((float)j/count);
                        for(int s=-1;s<=1;s+=2){
                            var l=p+side*(s*2.164f);
                            Beam(l+Up(6.37f),l+Up(9.81f),.094f,Al,41,4);
                        }
                        if(j%4==0)Girder(p-side*2.21f+Up(10.14f),p+side*2.21f+Up(10.14f),.17f,.16f,Rib);
                    }
                    if((b-a).sqrMagnitude>31*31){
                        var p=(a+b)*.5f;
                        Drum(8,.55f,.76f,-.45f,6.15f,Al,43,p.x,p.z);
                    }
                    // A pair of obstruction lights on the fixed rotunda.
                    for(int j=-1;j<=1;j+=2){
                        var p=b+side*(j*2.43f);
                        Drum(6,.102f,.097f,10.53f,10.95f,0xff9b54,5,p.x,p.z);
                    }
                }
                for(int j=0;j<g.Cabs.Length;j++)Sleeve(b,g.Cabs[j],g.Number+j);
            }
        }
        void Sleeve(Vector3 pivot,Vector3 head,int number){
            var d=Along(pivot,head);var s=Side(d);
            float distance=(head-pivot).magnitude;
            // The longer paired positions fork off a secondary fixed gallery.
            // The moving portion still has room to retract around its turntable.
            if(distance>34){
                var branch=head-d*28.8f;
                Girder(pivot+Up(6.16f),branch+Up(6.16f),3.32f,3.07f,Glaze,18);
                Girder(pivot+Up(9.2f),branch+Up(9.2f),3.63f,.32f,Pearl);
                Drum(fine?8:5,.56f,.7f,-.7f,6.4f,Al,43,branch.x,branch.z);
                Drum(fine?10:5,1.97f,1.97f,6.02f,9.67f,Al,41,branch.x,branch.z);
                pivot=branch;
                distance=28.8f;
            }
            var start=pivot+Up(6.35f);var end=head+Up(4.05f);
            if(!fine){
                Girder(start,end,2.69f,2.96f,0x9caeb4);
                Girder(end-d*1.56f,end+d*1.27f,3.37f,3.06f,Dusk);
                return;
            }
            for(int j=0;j<3;j++){
                var p=start+(end-start)*(j/3f)-d*.055f;
                var q=start+(end-start)*((j+1)/3f);
                float wide=3.12f-.21f*j,top=3.22f-.108f*j;
                Girder(p,q,wide,top,0x6b8894,18);
                Girder(p-Up(.115f),q-Up(.115f),wide+.067f,.49f,Al);
                Girder(p+Up(top-.33f),q+Up(top-.33f),wide+.11f,.47f,Pearl);
                Girder(p+Up(1.36f),q+Up(1.36f),wide+.024f,.1f,Rib,41,false);
                for(int k=0;k<4;k++){
                    var v=p+(q-p)*(k*.25f);
                    for(int flank=-1;flank<=1;flank+=2){
                        var root=v+s*(flank*wide*.5f);
                        Beam(root+Up(.31f),root+Up(top-.29f),k==0?.118f:.066f,k==0?Rail:Al,41,4);
                    }
                }
            }
            var axle=head-d*3.65f;
            var lift=Up(4.05f+2.3f*3.65f/distance);
            Girder(axle-s*1.66f+Up(.52f),axle+s*1.66f+Up(.52f),1.04f,.44f,Rib);
            for(int flank=-1;flank<=1;flank+=2){
                var jack=axle+s*(flank*1.15f);
                Drum(7,.183f,.171f,.85f,lift.y+.03f,Rib,41,jack.x,jack.z);
                Drum(7,.252f,.245f,.83f,2.53f,Al,41,jack.x,jack.z);
                var hub=jack+s*(flank*.17f)+Up(.504f);
                // Axles are horizontal. Orient the tread around the wheel axis.
                Vector3 Rim(int i)=>hub+d*(.5f*Mathf.Cos(i*Mathf.PI*.25f))+Up(.5f*Mathf.Sin(i*Mathf.PI*.25f));
                for(int i=0;i<8;i++){
                    var a=Rim(i);var b=Rim(i+1);var u=s*.315f;
                    Quad(a-u,b-u,b+u,a+u,Ink,41);
                    m.Tri(World(hub+u),World(a+u),World(b+u),Rib,41);
                    m.Tri(World(hub-u),World(b-u),World(a-u),Rib,41);
                }
            }
            DockingHead(end,d,s);
            // Equipment tray, service steps and paired handrail on the cab side.
            var step=head-d*1.25f+s*2.12f;
            Girder(step-d*1.24f+Up(3.97f),step+d*.86f+Up(3.97f),1.32f,.19f,Rail);
            var toe=step-d*6.7f;
            Girder(toe+Up(.07f),step-d*1.22f+Up(3.97f),1.11f,.134f,Al);
            for(int i=0;i<15;i++){
                var a=toe+d*(5.48f*i/15)+Up(.19f+3.9f*i/15);
                Girder(a,a+d*.34f,1.07f,.09f,Rail,41,false);
            }
            for(int j=-1;j<=1;j+=2){
                var p=toe+s*(.52f*j);var q=step-d*1.22f+s*(.52f*j);
                Beam(p+Up(1.03f),q+Up(4.97f),.039f,Rail,41,4);
                Beam(q+Up(3.96f),q+Up(4.97f),.043f,Rail,41,4);
                Beam(p+Up(.09f),p+Up(1.03f),.043f,Rail,41,4);
            }
            DockSign(pivot+Up(10.74f),d,number);
        }
        // In front of the circular cab the weather seal has a curved crown
        // and an open throat. Successive sections describe the folds, rather
        // than a set of intersecting sleeves with a flat black end.
        static readonly Vector2[] Bow={
            new Vector2(-1.37f,.04f),new Vector2(1.37f,.04f),new Vector2(1.51f,.22f),
            new Vector2(1.51f,1.72f),new Vector2(1.43f,2.19f),new Vector2(1.23f,2.54f),
            new Vector2(.91f,2.78f),new Vector2(.47f,2.92f),new Vector2(0,2.96f),
            new Vector2(-.47f,2.92f),new Vector2(-.91f,2.78f),new Vector2(-1.23f,2.54f),
            new Vector2(-1.43f,2.19f),new Vector2(-1.51f,1.72f),new Vector2(-1.51f,.22f)
        };
        void DockingHead(Vector3 centre,Vector3 d,Vector3 s){
            float x=centre.x,z=centre.z;
            Drum(20,1.91f,1.98f,3.82f,4.32f,Rib,41,x,z);
            Drum(20,1.98f,1.98f,4.28f,5.13f,0x98a5a7,41,x,z);
            Drum(20,1.98f,1.98f,5.13f,6.74f,0x355669,18,x,z);
            Drum(20,2.05f,2.11f,6.74f,7.04f,Pearl,41,x,z);
            Drum(20,2.11f,1.89f,7.04f,7.25f,Al,41,x,z);
            Vector3 Cab(float front,float side,float y)=>centre+d*front+s*side+Up(y);
            for(int j=-1;j<=1;j+=2){
                for(int k=-2;k<=2;k++){
                    float v=k*.435f;
                    var rail=Cab(1.99f*Mathf.Sin(v),1.99f*j*Mathf.Cos(v),1.06f);
                    Beam(rail,rail+Up(1.68f),.049f,Rail,41,5);
                }
                var edge=Cab(1.34f,j*1.55f,-.216f);
                Beam(edge,edge+Up(2.18f),.079f,Al,41,6);
                var lamp=Cab(.87f,j*1.42f,3.18f);
                Drum(7,.128f,.104f,lamp.y-.07f,lamp.y+.097f,Ink,41,lamp.x,lamp.z);
                Drum(7,.089f,.066f,lamp.y+.097f,lamp.y+.225f,0xffb149,5,lamp.x,lamp.z);
                var strut=Cab(-1.5f,j*1.03f,-.15f);
                Beam(strut,Cab(-3.62f,j*1.12f,-.97f),.082f,Al,41,5);
                Beam(Cab(.65f,j*1.14f,-.16f),Cab(-1.4f,j*1.03f,-.13f),.107f,Rib,41,5);
            }
            Vector3 Profile(int i,int k){
                var p=Bow[i];
                bool ridge=(k&1)!=0;
                float scale=k<9?(ridge?1.027f:.971f):.814f;
                float t=k<9?1.28f+.168f*k:(k==9?2.611f:1.995f);
                return Cab(t+.151f*p.y/3,p.x*scale,1.5f+(p.y-1.5f)*scale);
            }
            for(int i=0;i<Bow.Length;i++){
                int j=(i+1)%Bow.Length;
                Vector3 a=Profile(i,0),b=Profile(j,0);
                for(int k=1;k<=10;k++){
                    var p=Profile(i,k);var q=Profile(j,k);
                    Quad(a,p,q,b,k==9?0x41464a:k==10?0x20282c:(k&1)!=0?0x30373c:0x515659,41);
                    a=p;b=q;
                }
                m.Tri(World(Cab(1.99f,0,1.52f)),World(b),World(a),0x1b272e,41);
            }
            Girder(Cab(2.08f,-1.17f,.17f),Cab(2.08f,1.17f,.17f),.137f,2.03f,0x39464a);
            Girder(Cab(2.18f,-1.22f,.11f),Cab(2.18f,1.22f,.11f),1.08f,.17f,Al);
            Girder(Cab(2.716f,-1.14f,.245f),Cab(2.716f,1.14f,.245f),.066f,.052f,0xffc158);
            for(int j=-1;j<=1;j+=2){
                float p=j*.54f;
                Girder(Cab(2.17f,p-.307f,1.09f),Cab(2.17f,p+.307f,1.09f),.044f,.72f,0x152732);
                Beam(Cab(2.161f,j*.052f,.25f),Cab(2.161f,j*.052f,2.22f),.027f,Al,41,4);
            }
        }
        static readonly int[] Digit={63,6,91,79,102,109,125,7,127,111};
        void DockSign(Vector3 centre,Vector3 dir,int number){
            // Face the stand. Numbers are geometric strokes on the visible side.
            var s=Side(dir);
            var p=centre+dir*1.93f;
            Beam(p-Up(1.24f),p+Up(.28f),.14f,Rib,41,5);
            Girder(p-s*1.28f,p+s*1.28f,.186f,1.39f,0x202b2c);
            Vector3 AtSign(float u,float h)=>p+dir*.105f+s*u+Up(h);
            void Stroke(float l,float r,float y,float h){
                Quad(AtSign(r,y),AtSign(l,y),AtSign(l,y+h),AtSign(r,y+h),0xffd46d,5);
            }
            int count=number<100?2:3;
            for(int i=0;i<count;i++){
                int bits=Digit[number%10];number/=10;
                float x=(.5f*(count-1)-i)*.705f;
                if((bits&1)!=0)Stroke(x-.228f,x+.228f,1.096f,.107f);
                if((bits&2)!=0)Stroke(x+.176f,x+.28f,.733f,.39f);
                if((bits&4)!=0)Stroke(x+.176f,x+.28f,.259f,.39f);
                if((bits&8)!=0)Stroke(x-.228f,x+.228f,.182f,.107f);
                if((bits&16)!=0)Stroke(x-.28f,x-.176f,.259f,.39f);
                if((bits&32)!=0)Stroke(x-.28f,x-.176f,.733f,.39f);
                if((bits&64)!=0)Stroke(x-.228f,x+.228f,.64f,.107f);
            }
        }

        // Signed decimetres keep the shared apron outlines and painted lead-ins
        // to four bytes per control point. They do not constrain mesh sizes.
        static Vector3 PlanPoint(short[] plan,int i)=>At(.1f*plan[i],.1f*plan[i+1]);
        static bool OnPaving(short[] data,float x,float z){
            x*=10;z*=10;
            for(int i=0;i<data.Length;i+=6){
                float ax=data[i],az=data[i+1],bx=data[i+2],bz=data[i+3],cx=data[i+4],cz=data[i+5];
                if((x<ax && x<bx && x<cx)||(x>ax && x>bx && x>cx)||
                   (z<az && z<bz && z<cz)||(z>az && z>bz && z>cz))continue;
                float l=(bx-ax)*(z-az)-(bz-az)*(x-ax);
                float r=(cx-bx)*(z-bz)-(cz-bz)*(x-bx);
                float s=(ax-cx)*(z-cz)-(az-cz)*(x-cx);
                if(l>=0 && r>=0 && s>=0 || l<=0 && r<=0 && s<=0)return true;
            }
            return false;
        }
        void Paving(short[] data,int col,float level=.015f){
            var lift=Up(level);
            for(int i=0;i<data.Length;i+=6)
                Leaf(PlanPoint(data,i)+lift,PlanPoint(data,i+2)+lift,PlanPoint(data,i+4)+lift,col,43);
        }
        void Paint(Vector3 a,Vector3 b,float w,int shade,float h){
            var s=Side(Along(a,b))*(w*.5f);
            a.y=b.y=h;
            Quad(a+s,b+s,b-s,a-s,shade,43);
        }
        void Routes(short[] data,bool stand){
            for(int i=0;i<data.Length;){
                int n=data[i++];
                var p=PlanPoint(data,i);
                var d=Along(p,PlanPoint(data,i+2));
                var s=Side(d);
                if(stand){
                    // Nose-wheel stops at successive aircraft reference lengths.
                    for(int k=0;k<4;k++){
                        var station=p+d*(1.44f*k);
                        Paint(station-s*1.24f,station+s*1.24f,.18f,0xf5c258,.076f);
                    }
                    if(fine)for(int j=-1;j<=1;j+=2){
                        var stop=p+s*(4.52f*j)-d*1.33f;
                        Paint(stop,stop+d*4.67f,.16f,0xc16952,.059f);
                        Paint(stop,stop+s*(j*3.15f),.16f,0xc16952,.059f);
                        for(int k=0;k<3;k++){
                            var q=stop+s*(j*(.64f+.68f*k));
                            Paint(q,q+d*.68f,.14f,Pearl,.06f);
                        }
                    }
                }
                for(int j=1;j<n;j++){
                    var q=PlanPoint(data,i+j*2);
                    if((p-q).sqrMagnitude>.035f){
                        if(fine)Paint(p,q,stand?.37f:.48f,0x464946,.034f);
                        Paint(p,q,stand?.179f:.243f,0xecc053,stand?.064f:.053f);
                    }
                    p=q;
                }
                i+=2*n;
            }
        }

        struct Gate {
            public readonly int Number;
            public readonly Vector3 Body,Post;
            public readonly Vector3[] Cabs;
            public Gate(int number,float x,float z,float hx,float hz,params float[] ends){
                Number=number;Body=At(x,z);Post=At(hx,hz);
                Cabs=new Vector3[ends.Length/2];
                for(int j=0;j<Cabs.Length;j++)Cabs[j]=At(ends[j*2],ends[j*2+1]);
            }
        }
        // One entry per surveyed gate sign. Ranges share the first fixed gallery.
        // The stand set supplies one docking point per aircraft, even where an
        // unnumbered near segment continues the parking line across an apron.
        static readonly Gate[] MainGates={
            new Gate(50,-9.39f,699.96f,-12.08f,730.67f,-34.09f,727.66f),
            new Gate(51,46.52f,699.95f,46.52f,717.69f,28.53f,735.56f),
            new Gate(52,-7.25f,689.97f,-15.15f,689.97f,-41.53f,689.84f),
            new Gate(53,78.76f,699.95f,78.76f,712.18f,70.8f,734.89f),
            new Gate(54,-7.25f,670.3f,-18.78f,670.3f,-25.63f,644.9f),
            new Gate(55,77.25f,688.77f,112.86f,688.77f,114.21f,712.32f),
            new Gate(56,-7.25f,610.72f,-19.45f,610.72f,-29.46f,585.32f),
            new Gate(57,77.25f,628.91f,98.65f,628.91f,107.5f,654.42f),
            new Gate(58,4.37f,535.87f,-17.9f,530.93f,-24.5f,505.07f),
            new Gate(59,71.48f,562.23f,96.1f,556.77f,105.31f,581.97f),
            new Gate(60,4.95f,467.39f,-18.21f,467.39f,-25.46f,445.6f),
            new Gate(61,65.05f,466.25f,96.09f,466.25f,103.53f,494.33f),
            new Gate(62,4.95f,409.47f,-16.43f,409.47f,-30.11f,385.87f),
            new Gate(63,65.05f,394.78f,95.68f,394.78f,99.78f,421.1f),
            new Gate(64,4.95f,351.54f,-17.12f,351.54f,-29.36f,326.34f),
            new Gate(65,65.05f,321.83f,95.61f,321.83f,100.06f,347.4f),
            new Gate(67,65.05f,250.03f,95.36f,250.03f,99.78f,274.56f),
            new Gate(69,65.05f,177.17f,95.04f,177.17f,101.29f,202.26f),
            new Gate(71,65.05f,96.04f,93.96f,96.04f,102.51f,122.66f),
            new Gate(73,65.05f,-4.39f,94.03f,-4.39f,96.04f,26.47f),
            new Gate(75,65.05f,-83.94f,94.01f,-83.94f,101.17f,-52.65f),
            new Gate(77,65.05f,-165.7f,95.75f,-165.7f,96.45f,-133.77f),
            new Gate(79,65.05f,-230.07f,96.26f,-230.07f,104.05f,-206.04f),
            new Gate(80,4.95f,-295.87f,-30.7f,-295.87f,-36.7f,-318.87f),
            new Gate(81,65.05f,-301.94f,96.27f,-301.94f,104.2f,-278.68f),
            new Gate(82,4.95f,-350.43f,-19.87f,-350.43f,-25.7f,-377.5f),
            new Gate(83,65.05f,-374.08f,96.19f,-374.08f,103.55f,-351.04f),
            new Gate(84,4.95f,-410.17f,-20.87f,-410.17f,-25.55f,-438.11f),
            new Gate(85,65.05f,-447.44f,95.71f,-447.44f,105.91f,-424.38f),
            new Gate(86,4.95f,-474.38f,-20.85f,-474.38f,-23.96f,-495.72f),
            new Gate(87,65.05f,-519.74f,95.3f,-519.74f,108.45f,-497.35f),
            new Gate(88,4.95f,-529.83f,-19.9f,-529.83f,-24.04f,-555.86f),
            new Gate(89,73.42f,-596.59f,98.43f,-591.27f,101.67f,-568.98f),
            new Gate(90,-3f,-594.6f,-19.99f,-590.99f,-29.15f,-616.28f),
            new Gate(91,76.75f,-678.4f,99.79f,-678.4f,103.2f,-657.96f),
            new Gate(92,-6.75f,-664.94f,-21.21f,-664.94f,-25.69f,-691.23f),
            new Gate(93,76.82f,-724.11f,96.24f,-729.11f,118.63f,-715.52f),
            new Gate(94,-6.75f,-721.35f,-26.62f,-721.35f,-39.12f,-738.94f),
            new Gate(95,78.89f,-722.36f,82.65f,-763.38f,107.89f,-766.84f),
            new Gate(96,-8.15f,-722.55f,-21.17f,-751.93f,-29.93f,-775.6f),
            new Gate(97,49.01f,-722.35f,49.01f,-757.13f,63.75f,-774.33f),
            new Gate(98,19.12f,-722.35f,19.12f,-754.57f,32.06f,-773.67f),
        };
        static readonly Gate[] IslandGates={
            new Gate(101,-782.41f,-1757.85f,-774.09f,-1716.17f,-768.8f,-1689.69f),
            new Gate(102,-834.82f,-1630.85f,-803.75f,-1606.82f,-782.39f,-1590.29f),
            new Gate(103,-835.98f,-1527.52f,-792.29f,-1516.44f,-766.11f,-1509.81f),
            new Gate(104,-835.96f,-1491.66f,-794.88f,-1479.99f,-768.9f,-1472.62f),
            new Gate(105,-835.92f,-1454.63f,-790.3f,-1438.61f,-763.99f,-1429.36f),
            new Gate(106,-835.9f,-1412.12f,-792.63f,-1396.06f,-767.32f,-1386.67f),
            new Gate(107,-835.32f,-1397.65f,-801.91f,-1362.7f,-765.16f,-1346.55f,-769.06f,-1306.07f),
            new Gate(109,-854.37f,-1378.55f,-867.43f,-1348.62f,-860.59f,-1324.2f,-895.86f,-1323.54f),
            new Gate(111,-874.03f,-1376.99f,-898.79f,-1370.53f,-921.61f,-1344.41f,-928.22f,-1383.01f),
            new Gate(113,-875.28f,-1411.95f,-892.03f,-1427.51f,-911.81f,-1445.88f),
            new Gate(114,-875.37f,-1484.07f,-892.43f,-1501.87f,-911.11f,-1521.37f),
            new Gate(115,-875.55f,-1552.86f,-892.78f,-1574.73f,-909.49f,-1595.94f),
            new Gate(116,-875.6f,-1626.33f,-892.77f,-1649.54f,-908.82f,-1671.25f),
            new Gate(117,-875.53f,-1702.49f,-893.95f,-1725.58f,-910.79f,-1746.68f),
            new Gate(118,-875.25f,-1788.18f,-892.92f,-1804.05f,-913.01f,-1822.09f),
            new Gate(119,-875.28f,-1862.19f,-906.68f,-1891.35f,-926.46f,-1909.73f),
            new Gate(120,-875.58f,-1938.29f,-901.95f,-1973.17f,-918.23f,-1994.71f),
            new Gate(121,-875.42f,-2028.31f,-899.56f,-2054.93f,-917.7f,-2074.93f),
            new Gate(122,-875.16f,-2116.57f,-906.74f,-2141.81f,-927.83f,-2158.67f),
            new Gate(123,-874.76f,-2206.8f,-918.42f,-2220.85f,-944.12f,-2229.12f),
            new Gate(124,-874.74f,-2280.47f,-909.95f,-2290.5f,-950.9f,-2271.36f,-920.93f,-2324.42f),
            new Gate(126,-875.52f,-2336.35f,-906.06f,-2373.84f,-944.65f,-2398.56f,-936.16f,-2433.42f),
            new Gate(128,-869.7f,-2352.69f,-863.41f,-2386.1f,-858.42f,-2412.63f),
            new Gate(129,-843.17f,-2353.2f,-818.99f,-2381.92f,-822.59f,-2413.78f,-780.6f,-2391.37f),
            new Gate(131,-836.05f,-2329.25f,-814.72f,-2330.17f,-795.25f,-2331.02f),
            new Gate(132,-835.35f,-2298.03f,-813.07f,-2275.48f,-794.1f,-2256.27f),
            new Gate(133,-835.43f,-2191.73f,-815.6f,-2173.54f,-795.7f,-2155.3f),
            new Gate(134,-835.23f,-2118.3f,-807.22f,-2085.81f,-789.59f,-2065.37f),
            new Gate(135,-786.71f,-1973.94f,-758.52f,-1972.68f,-731.54f,-1971.47f),
            new Gate(136,-688.56f,-1823.98f,-700.37f,-1800.02f,-712.3f,-1775.8f),
            new Gate(137,-672.01f,-1896.86f,-644.95f,-1914.5f,-622.33f,-1929.25f),
            new Gate(138,-564.27f,-1837.73f,-582.95f,-1821.7f,-603.44f,-1804.12f),
            new Gate(139,-566.53f,-1888.37f,-550.38f,-1908.42f,-533.45f,-1929.45f),
            new Gate(140,-496.27f,-1837.95f,-510.48f,-1822.03f,-526.78f,-1803.77f),
            new Gate(141,-472.4f,-1887.87f,-466.15f,-1933.81f,-462.51f,-1960.56f),
            new Gate(142,-434.85f,-1838.27f,-444.87f,-1819.42f,-455.09f,-1800.2f),
            new Gate(143,-425.7f,-1887.85f,-423.14f,-1935.21f,-421.67f,-1962.17f),
            new Gate(144,-395.4f,-1838.47f,-406.42f,-1797.61f,-413.46f,-1771.55f),
            new Gate(145,-385.01f,-1887.85f,-382.5f,-1934.06f,-381.05f,-1961.02f),
            new Gate(146,-369.23f,-1838.54f,-371.77f,-1801.62f,-373.63f,-1774.68f),
            new Gate(147,-344.79f,-1887.89f,-336.42f,-1934f,-331.6f,-1960.57f),
            new Gate(148,-255.1f,-1837.53f,-283.14f,-1818.36f,-305.43f,-1803.12f),
            new Gate(149,-313.2f,-1888.53f,-290.79f,-1911.14f,-271.78f,-1930.32f),
            new Gate(150,-181.06f,-1836.18f,-200.61f,-1811.47f,-217.35f,-1790.29f),
            new Gate(151,-218.15f,-1888.38f,-200.34f,-1910.32f,-183.33f,-1931.29f),
            new Gate(152,-87.9f,-1925.62f,-84.68f,-1957.01f,-81.92f,-1983.87f),
            new Gate(153,-9.46f,-2016.48f,-22.8f,-2053.85f,-31.88f,-2079.28f),
            new Gate(154,12.98f,-2130.19f,-9.83f,-2151.24f,-29.67f,-2169.55f),
            new Gate(155,13.02f,-2226.26f,-13.74f,-2249.6f,-34.09f,-2267.34f),
            new Gate(156,12.93f,-2296.52f,-13.7f,-2322.66f,-32.97f,-2341.58f),
            new Gate(157,12.59f,-2336.72f,-14.95f,-2376.45f,-34.99f,-2405.36f),
            new Gate(158,23.32f,-2350.88f,17.64f,-2387.27f,-2.67f,-2415.27f,29.62f,-2412.63f),
            new Gate(160,44.76f,-2351.98f,86.12f,-2377.03f,102.53f,-2413.97f,120f,-2396.95f,114.33f,-2367.72f),
            new Gate(163,52.21f,-2315.08f,95.6f,-2311.02f,123.2f,-2329.45f,121.77f,-2287.54f),
            new Gate(165,52.21f,-2246.95f,97.93f,-2243.77f,124.86f,-2241.9f),
            new Gate(166,52.7f,-2224.98f,83.12f,-2201.11f,104.36f,-2184.44f),
            new Gate(167,52.81f,-2153.29f,79.34f,-2129.18f,99.33f,-2111.03f),
            new Gate(168,52.74f,-2065.99f,78.99f,-2044.2f,99.77f,-2026.95f),
            new Gate(169,52.72f,-1989.82f,83.72f,-1964.69f,104.69f,-1947.69f),
            new Gate(170,52.62f,-1902.64f,80.58f,-1883.17f,102.73f,-1867.73f),
            new Gate(171,52.21f,-1793.51f,93.84f,-1789.31f,120.71f,-1786.6f),
            new Gate(172,52.21f,-1717.91f,95.08f,-1713.11f,131.56f,-1741.17f,112.26f,-1679.04f),
            new Gate(174,52.57f,-1614.95f,77.67f,-1598.96f,100.43f,-1584.44f),
            new Gate(175,52.67f,-1547.84f,91.35f,-1518.84f,113.75f,-1502.04f),
            new Gate(176,52.62f,-1486.82f,92.4f,-1459.35f,123.59f,-1437.81f),
            new Gate(177,52.94f,-1437.79f,86f,-1402.51f,112.16f,-1374.6f),
            new Gate(178,53.43f,-1377.07f,73.27f,-1340.47f,105.48f,-1314.22f,66.79f,-1319.23f),
            new Gate(180,37.87f,-1377.14f,34.81f,-1343.67f,32.35f,-1316.78f),
            new Gate(181,13.92f,-1375.97f,-28.05f,-1351.96f,-56.5f,-1320.99f,-53.56f,-1352.05f),
            new Gate(183,13.59f,-1399.01f,-28.6f,-1395.47f,-55.51f,-1393.22f),
            new Gate(184,13.44f,-1409.75f,-31.65f,-1427f,-56.87f,-1436.64f),
            new Gate(185,13.39f,-1452.71f,-30.69f,-1472.56f,-56.27f,-1484.07f),
            new Gate(186,13.47f,-1500.26f,-30.88f,-1515.88f,-56.35f,-1524.84f),
            new Gate(187,13.21f,-1542.66f,-11.63f,-1559.13f,-34.13f,-1574.05f),
            new Gate(188,13.44f,-1578.59f,-31.59f,-1596.19f,-56.94f,-1606.09f),
            new Gate(189,10.79f,-1641.82f,-21.25f,-1667.04f,-42.47f,-1683.74f),
            new Gate(190,-58.23f,-1777.07f,-91.18f,-1774.57f,-118.1f,-1772.52f),
        };
    }
}
