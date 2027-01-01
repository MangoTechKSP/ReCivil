using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] HelsinkiCentreSet={
            new HelsinkiSite("HELStation","Helsinki Central Station",60.1717733,24.9413574,61.5f,120,48.5f,2.9f),
            new HelsinkiSite("HELAteneum","Ateneum Art Museum",60.1700251,24.9440713,39.5f,28,27,2.2f),
            new HelsinkiSite("HELTheatre","Finnish National Theatre",60.1724651,24.9438325,20,50,35.5f,2.9f),
            new HelsinkiSite("HELAmos","Lasipalatsi and Amos Rex Courtyard",60.1702335,24.9364938,34,60,24,36.9f),
            new HelsinkiSite("HELStockmann","Stockmann Department Store",60.1682332,24.9419577,46,56,39,2.9f),
            new HelsinkiSite("HELSwedish","Swedish Theatre",60.1673758,24.9435412,40,26,18.5f,2.6f),
            new HelsinkiSite("HELTorni","Hotel Torni",60.1677929,24.9386564,16,16,69.5f,35),
            new HelsinkiSite("HELStudent","Old Student House",60.1691004,24.9407888,20.5f,24.5f,19,-29.5f),
            new HelsinkiSite("HELOodi","Oodi Central Library",60.1736751,24.9379453,23.5f,76,24,2.8f),
        };

        bool BuildHelsinkiCentre(){
            var core=new HelsinkiCentre(m,origin,yaw,glass,far);
            switch(l.Id){
                case "HELStation":core.Station();return true;
                case "HELAteneum":core.Ateneum();return true;
                case "HELTheatre":core.Theatre();return true;
                case "HELAmos":core.Amos();return true;
                case "HELStockmann":core.Stockmann();return true;
                case "HELSwedish":core.Swedish();return true;
                case "HELTorni":core.Torni();return true;
                case "HELStudent":core.Student();return true;
                case "HELOodi":core.Oodi();return true;
                default:return false;
            }
        }

        // In each elevation the observer looks towards local north.
        sealed class HelsinkiCentre:Form {
            readonly Batch glass;
            readonly bool far;
            const int Iron=0x3a4446, Coal=0x293338, Amber=0xffd498, Zinc=0x606b70;
            const float Pi=Mathf.PI;
            public HelsinkiCentre(Batch batch,Vector3 p,float angle,Batch glazing,bool distant):base(batch,p,angle){
                glass=glazing;far=distant;
            }

            void At(float x,float z,float turn,Action draw){
                var start=origin;float angle=yaw;
                origin=World(V(x,0,z));yaw+=turn*Pi/180;
                draw();
                origin=start;yaw=angle;
            }

            void Tri(Vector3 a,Vector3 b,Vector3 c,int colour,int kind=0){
                m.Tri(World(a),World(b),World(c),colour,kind);
            }

            void Clear(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint=0xa8c6ce){
                if(glass!=null && !far)glass.Face(World(a),World(b),World(c),World(d),tint);
                else Quad(a,b,c,d,tint,3);
            }

            // Complete rooms are fitted across each elevation. Corner seams
            // coincide with piers even where street fronts are skewed.
            void Wall(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int kind,int bays,int levels,float start=0){
                if(kind<1 || kind>4){Quad(a,b,c,d,tint,kind);return;}
                float u=kind==1?2.9f:kind==2?2.55f:1.65f,v=kind<3?3.25f:3.9f;
                m.Face(World(a),World(b),World(c),World(d),tint,kind,u*bays,v*levels,0,u*start);
            }

            void Block(float x,float z,float w,float d,float low,float high,int tint,int kind,int nx,int nz,int levels,int roof=Zinc){
                var lo=Rect(w,d,low,x,z);var hi=Rect(w,d,high,x,z);
                for(int i=0;i<4;i++){
                    int j=(i+1)%4;
                    Wall(lo[i],lo[j],hi[j],hi[i],tint,kind,i%2==0?nx:nz,levels);
                }
                Quad(hi[0],hi[1],hi[2],hi[3],roof);
            }

            void Panel(float x,float z,float w,float low,float high,int col,int kind=0,int bays=1,int levels=1,float start=0){
                Wall(V(x+w/2,low,z),V(x-w/2,low,z),V(x-w/2,high,z),V(x+w/2,high,z),col,kind,bays,levels,start);
            }

            void Hip(float x,float z,float w,float d,float low,float high,int col,float cut=.42f,int kind=41){
                float h=Math.Min(w,d)*cut;
                Loft(Rect(w,d,low,x,z),Rect(w-2*h,d-2*h,high,x,z),col,kind);
                if(!far)Box(w+.12f,d+.12f,low-.2f,low+.04f,Iron,41,x,z);
            }

            void Portal(float x,float z,float w,float low,float high,int trim,int count=2){
                float side=w*.065f,lintel=Math.Min(.35f,side);
                Box(w,.27f,low,high,trim,0,x,z-.095f);
                Panel(x,z-.24f,w-2*side,low,high-lintel,0x4d6469,3,count);
                if(far)return;
                Box(w-.14f,.12f,high-lintel-.64f,high-lintel-.51f,Iron,41,x,z-.28f);
                for(int i=0;i<count;i++)
                    Panel(x+w*((i+.5f)/count-.5f),z-.26f,w/count*.62f,high-lintel-.41f,high-lintel-.32f,Amber,5);
            }

            // Round head with projecting stone archivolt and radial joints.
            void Arch(float x,float z,float r,float low,float spring,float rise,float band,int stone,int panes=1){
                Panel(x,z-.025f,2*r,low,spring,0x49606a,3,panes);
                int n=far?6:14;
                Vector3 P(int i,float d,float outwards){
                    float a=i*Pi/n;
                    return V(x+(r+d)*Mathf.Cos(a),spring+(rise+d)*Mathf.Sin(a),z-outwards);
                }
                for(int i=0;i<n;i++){
                    // Continue the same interior coordinates across the fan.
                    // Resetting the UV origin per triangle produces spokes at night.
                    var left=P(i+1,0,.025f);var right=P(i,0,.025f);
                    int first=m.V.Count;
                    Tri(V(x,spring,z-.025f),left,right,0x49606a,3);
                    float pitch=1.65f*panes/(2*r),height=3.9f/(spring-low);
                    m.SetFacadeUV(first,r*pitch,3.9f);
                    m.SetFacadeUV(first+1,(x+r-left.x)*pitch,3.9f+(left.y-spring)*height);
                    m.SetFacadeUV(first+2,(x+r-right.x)*pitch,3.9f+(right.y-spring)*height);
                    Quad(P(i,0,.21f),P(i+1,0,.21f),P(i+1,band,.21f),P(i,band,.21f),i==n/2?Pale:stone,34);
                    if(far)continue;
                    Quad(P(i,0,.21f),P(i,0,0),P(i+1,0,0),P(i+1,0,.21f),Iron);
                    Quad(P(i+1,band,.21f),P(i+1,band,0),P(i,band,0),P(i,band,.21f),stone);
                }
                for(int i=-1;i<=1;i+=2)Box(band,.24f,low,spring,stone,34,x+i*(r+band*.5f),z-.09f);
                if(!far){
                    Box(2*(r+band)+.12f,.34f,spring-.12f,spring+.04f,stone,34,x,z-.12f);
                    Box(2*(r+band)+.22f,.39f,low-.17f,low+.035f,stone,34,x,z-.14f);
                    Beam(V(x,spring,z-.08f),P(n/2,0,.08f),.047f,Iron,0,4);
                    for(int row=1;row<=2;row++){
                        float dy=rise*row/3;
                        float length=2*r*Mathf.Sqrt(1-dy*dy/(rise*rise));
                        Box(length,.084f,spring+dy-.06f,spring+dy+.06f,Iron,41,x,z-.107f);
                    }
                }
            }

            void Disc(float x,float y,float z,float r,int col,int kind=0){
                int n=far?12:24;
                Vector3 P(int i)=>V(x+r*Mathf.Cos(i*2*Pi/n),y+r*Mathf.Sin(i*2*Pi/n),z);
                for(int i=0;i<n;i++)Tri(V(x,y,z),P(i+1),P(i),col,kind);
            }

            void Clock(float x,float y,float z,float r){
                Disc(x,y,z,r,Iron,41);
                Disc(x,y,z-.05f,r*.86f,0xece1c3);
                Vector3 P(float t,float a)=>V(x+r*t*Mathf.Cos(a),y+r*t*Mathf.Sin(a),z-.12f);
                if(!far)for(int i=0;i<12;i++)Beam(P(.69f,i*Pi/6),P(.82f,i*Pi/6),.034f*r,Iron,0,4);
                Beam(P(-.12f,.53f),P(.78f,.53f),r*.045f,Iron,0,4);
                Beam(P(-.09f,2.42f),P(.55f,2.42f),r*.059f,Coal,0,4);
            }

            // Simple metal channel letters, drawn directly on each fascia.
            void Letters(string word,float x,float y,float z,float h,int col,bool lit=false,bool vertical=false){
                if(far)return;
                const string alphabet="ACEIKLMNORSTUVXDP";
                string[] strokes={"MDBFO/GI","CAMO","CAMO/GI","BN","MA/GC/GO","AMO","MAHCO","MAOC","ACOMA","MACIG/HO","CAGIOM","AC/BN","AMOC","ANC","AO/CM","MABFLNM","MACIG"};
                float width=h*.62f;
                for(int i=0;i<word.Length;i++){
                    int k=alphabet.IndexOf(word[i]);if(k<0)continue;
                    float offset=i-(word.Length-1)*.5f;
                    Vector3 P(char glyph){
                        int n=glyph-'A';
                        return V(x+(vertical?0:offset*h*.88f)+(n%3-1)*width*.5f,
                            y-(vertical?offset*h*1.28f:0)+(2-n/3)*h*.25f,z);
                    }
                    var run=strokes[k];
                    for(int j=1;j<run.Length;j++){
                        if(run[j-1]=='/' || run[j]=='/')continue;
                        var a=P(run[j-1]);var b=P(run[j]);
                        var v=(b-a).normalized;var side=V(-v.y,v.x,0)*h*.055f;
                        a-=v*h*.036f;b+=v*h*.036f;
                        Quad(a+side,b+side,b-side,a-side,col,lit?5:0);
                    }
                }
            }

            // The metro portals and facade are measured in the original
            // station grid. The model origin also includes the platform shed.
            public void Station(){
                At(0,-25,0,()=>{
                    const int granite=0x996f63,rose=0xb68a7b,cap=0x628d81;
                    Box(113,47,-.75f,.10f,0x9d9993,35,1,-52.6f);
                    Box(36,18,-.60f,.12f,0xb4afa4,34,2.4f,-85);
                    // Lower wings continue behind the projecting portal.
                    for(int s=-1;s<=1;s+=2){
                        float x=s<0?-35:39;
                        Block(x,-67.5f,38,18.8f,-.4f,13.3f,granite,2,11,5,3);
                        Hip(x,-67.5f,38.5f,19.1f,13.3f,16.3f,cap,.36f);
                        Box(38.45f,.54f,11.8f,12.4f,rose,34,x,-77);
                        if(!far)for(int j=-5;j<=5;j++)
                            Box(.34f,.5f,.12f,12,rose,34,x+j*3.44f+1.47f,-76.96f);
                        Block(s<0?-47:43,-43,20,28,-.45f,14.6f,rose,1,5,7,3);
                        At(s<0?-57:53,-44,s*90,()=>{
                            Box(23,2.3f,0,15,granite,34,0,.21f);
                            Arch(0,-.94f,8.1f,3.9f,8.15f,5.3f,.52f,rose,10);
                            Portal(0,-.95f,11,.08f,3.82f,Iron,6);
                            Box(19,3.8f,3.77f,4.05f,cap,41,0,-2);
                        });
                    }
                    Block(-44,-2,21.6f,55,-.35f,14.5f,granite,2,6,15,3);
                    Block(-44,51,21.4f,52,-.44f,15.3f,rose,2,6,15,3);
                    Block(-48,84.5f,13.8f,15.7f,-.45f,14,rose,2,4,4,3);
                    Hip(-44,23.8f,22,106.7f,15.24f,18.6f,cap);
                    Box(21.8f,53.9f,14.4f,15.28f,rose,34,-44,-1.8f);
                    if(!far)for(int j=0;j<9;j++){
                        Box(2.2f,2.2f,16.8f,19.5f,Zinc,41,-50,-22+j*11.6f);
                        Box(2.4f,2.35f,19.4f,19.8f,Iron,41,-50,-22+j*11.6f);
                    }
                    // Cross hall and longitudinal skylight.
                    Block(2.2f,-45,79,33.2f,-.4f,14.1f,rose,1,19,7,2);
                    Vault(2,-45,18,80,14.08f,5.7f,cap,true);
                    Box(36,32.7f,-.25f,14.3f,granite,34,2.5f,-73);
                    Vault(2.5f,-71,21,36.7f,14.28f,6.9f,cap,false);
                    Box(21.1f,1.1f,13.8f,21.4f,granite,34,2.5f,-89);
                    Arch(2.5f,-89.57f,8.72f,5,11.1f,8.6f,1.08f,rose,12);
                    for(int s=-1;s<=1;s+=2){
                        float x=2.5f+s*14;
                        Box(7.4f,16,-.22f,16.1f,granite,34,x,-83.1f);
                        Box(7.65f,16.24f,15.9f,16.42f,cap,41,x,-83.12f);
                        for(int j=-2;j<=2;j++)
                            Box(.54f,.75f,1.1f,15.75f,rose,34,x+j*1.35f,-91.1f);
                        for(int j=-1;j<=1;j+=2)LanternBearer(x+j*1.5f,-91.89f);
                    }
                    for(int j=-1;j<=1;j++)Portal(2.5f+j*5.5f,-89.36f,5.4f,.12f,4.56f,Iron,3);
                    Box(18.5f,5.8f,4.45f,4.98f,cap,41,2.5f,-91.73f);
                    if(!far){
                        Box(17.7f,.18f,4.58f,4.78f,Amber,5,2.5f,-94.63f);
                        for(int j=-5;j<=5;j++){
                            float x=1.45f*j;
                            float y=11.1f+8.6f*Mathf.Sqrt(1-x*x/76.0384f);
                            Box(.18f,.17f,5,y,Iron,41,2.5f+x,-89.67f);
                        }
                        for(int j=0;j<=5;j++){
                            float dy=j*2.35f-4.7f;
                            float w=dy<0?17.42f:17.42f*Mathf.Sqrt(1-dy*dy/73.96f);
                            Box(w,.16f,11+dy,11.13f+dy,Iron,41,2.5f,-89.71f);
                        }
                    }
                    At(53.3f,-58.2f,0,StationClock);
                    Platforms();
                });
            }

            void Vault(float x,float z,float w,float d,float y,float rise,int col,bool transverse){
                At(x,z,transverse?90:0,()=>{
                    int steps=far?6:16;
                    Vector3 P(int i,float h){
                        float a=i*Pi/steps;
                        return V(w*.5f*Mathf.Cos(a),y+rise*Mathf.Sin(a),h);
                    }
                    for(int i=0;i<steps;i++){
                        var a=P(i,-d/2);var b=P(i+1,-d/2);var c=P(i+1,d/2);var e=P(i,d/2);
                        Quad(a,b,c,e,col,41);
                        Tri(V(0,y,-d/2),b,a,col,41);Tri(V(0,y,d/2),e,c,col,41);
                        if(!far && i>4 && i<=10){
                            var up=Vector3.up*.12f;
                            Wall(a+up,b+up,c+up,e+up,0x829792,3,1,(int)(d/4));
                        }
                    }
                });
            }

            void LanternBearer(float x,float z){
                const int stone=0x977669;
                Box(2.83f,2.6f,.09f,4.6f,stone,34,x,z+.25f);
                Loft(Rect(1.7f,1.38f,4.5f,x,z),Rect(2.46f,1.63f,8.7f,x,z),stone,34);
                Box(1.21f,1.35f,8.67f,9.98f,stone,34,x,z-.16f);
                if(!far){
                    Box(1.3f,1.51f,9.79f,10.14f,0x7f6056,34,x,z-.15f);
                    Box(.39f,.32f,9.1f,9.61f,0xb0907b,34,x,z-.90f);
                    for(int s=-1;s<=1;s+=2){
                        Beam(V(x+s,8.4f,z),V(x+s*.94f,6.98f,z-1),.37f,stone,34,6);
                        Beam(V(x+s*.94f,6.98f,z-1),V(x+s*.38f,7.23f,z-1.85f),.31f,stone,34,6);
                    }
                }
                Box(1.4f,1.44f,6.9f,7.28f,stone,34,x,z-1.29f);
                Ball(x,7.94f,z-1.63f,.79f,.79f,0xf8edce,5,far?4:6);
            }

            void StationClock(){
                const int stone=0xaa7969,verdigris=0x538272;
                Box(10.2f,10.2f,-.3f,39.2f,stone,34);
                for(int s=0;s<4;s++)At(0,0,s*90,()=>{
                    for(int j=-1;j<=1;j+=2){
                        Box(.92f,.83f,14.2f,40.3f,0xc38e7c,34,4.68f*j,-5.14f);
                        Box(.52f,.6f,40.2f,41.77f,verdigris,41,4.68f*j,-5.14f);
                    }
                    Panel(0,-5.14f,4.8f,17.5f,31.6f,0x664f45,1,3,4);
                    if(!far)for(int j=-2;j<=2;j++)Box(.42f,.42f,15.4f,32.3f,0xb48877,34,j*1.6f,-5.14f);
                    Clock(0,35.8f,-5.2f,2.77f);
                });
                Box(10.7f,10.7f,39.12f,39.82f,0x725f51,41);
                Loft(Rect(10,10,39.8f),Rect(8,8,41.5f),verdigris,41);
                Drum(12,4.8f,4.23f,41.45f,44.5f,verdigris,39);
                Drum(12,4.28f,2.58f,44.48f,47.3f,verdigris,41);
                Drum(12,2.6f,.41f,47.25f,48.5f,verdigris,41);
                if(!far)for(int i=0;i<12;i++){
                    float a=i*Pi/6;
                    Beam(Polar(4.82f,41.46f,a),Polar(4.34f,44.56f,a),.105f,0x91aa94,0,4);
                    Beam(Polar(4.34f,44.56f,a),Polar(2.64f,47.34f,a),.095f,0x91aa94,0,4);
                }
            }

            void Platforms(){
                Box(68.8f,169.5f,-.6f,.09f,0x615f5b,35,1.5f,56);
                Box(68.7f,19,.08f,.68f,0xa39f98,35,1.5f,-19.4f);
                // Tracks 4 to 11, paired between five island edges.
                for(int i=0;i<5;i++){
                    float x=-30.5f+16*i;
                    Box(i==0 || i==4?4.6f:7,150.5f,.04f,.68f,0xa5a19b,35,x,65.35f);
                    if(!far)for(int j=-1;j<=1;j+=2)Box(.18f,150,.67f,.72f,0xf4d682,0,x+j*(i==0 || i==4?2:3.13f),65.4f);
                    int spans=far?6:12;
                    for(int j=0;j<spans;j++){
                        float z=-22+160f*j/spans;
                        Box(.42f,.48f,.59f,8.88f,Steel,41,x,z);
                        if(far)continue;
                        for(int sign=-1;sign<=1;sign+=2){
                            if((i==0 && sign<0)||(i==4 && sign>0))continue;
                            Beam(V(x,5.6f,z),V(x+sign*4,9.91f,z),.14f,Steel,0,4);
                            Box(.13f,3.2f,7.74f,7.86f,Amber,5,x+sign*.17f,z);
                        }
                    }
                    Box(.38f,169,8.58f,8.91f,Iron,41,x,56);
                }
                for(int i=0;i<4;i++){
                    float x=-22.5f+16*i;
                    if(!far)for(int j=-1;j<=1;j+=2){
                        for(int s=-1;s<=1;s+=2)Box(.13f,149,.12f,.27f,Zinc,41,x+j*2.22f+s*.76f,66);
                        Box(2.3f,.88f,.18f,1.13f,Iron,41,x+j*2.22f,-8.45f);
                        Box(2.2f,.92f,.98f,1.21f,0xc44332,0,x+j*2.22f,-8.45f);
                    }
                    int ribs=far?2:6;
                    Vector3 P(int k,float z){
                        float u=k*2f/ribs-1;
                        return V(x+8*u,8.82f+1.7f*(1-u*u),z);
                    }
                    for(int k=0;k<ribs;k++){
                        Clear(P(k,-28.5f),P(k,140.5f),P(k+1,140.5f),P(k+1,-28.5f));
                        if(!far && k>0)Beam(P(k,-28.5f),P(k,140.5f),.093f,Steel,0,4);
                    }
                    int n=far?3:25;
                    for(int j=0;j<=n;j++){
                        float z=-28.5f+169f*j/n;
                        for(int k=0;k<ribs;k++)Beam(P(k,z),P(k+1,z),.105f,Steel,0,4);
                    }
                }
            }

            void Pediment(float z,float width,float baseY,float peak,int stone,int infill){
                float x=width*.5f;
                var a=V(-x,baseY,z);var b=V(0,peak,z);var c=V(x,baseY,z);
                Tri(a,b,c,infill,35);
                var back=Vector3.forward*1.08f;
                Quad(a,a+back,b+back,b,Zinc,41);
                Quad(b,b+back,c+back,c,Zinc,41);
                Tri(c+back,b+back,a+back,infill,35);
                Box(width+.5f,1.51f,baseY-.51f,baseY+.11f,stone,34,0,z+.5f);
                Beam(a,b,.31f,stone,34,6);Beam(b,c,.31f,stone,34,6);
            }

            void Relief(float x,float y,float z,float h,int col){
                Loft(Rect(.244f*h,.22f*h,y,x,z),Rect(.15f*h,.16f*h,y+.57f*h,x,z),col,35);
                Loft(Rect(.15f*h,.16f*h,y+.57f*h,x,z),Rect(.29f*h,.19f*h,y+.77f*h,x,z),col,35);
                Ball(x,y+.871f*h,z,.094f*h,.126f*h,col,35,4);
            }

            public void Ateneum(){
                const int plaster=0xd8b995,baseStone=0xb79b7f,limestone=0xecd6ad,metal=0x556568;
                // North front, rear gallery and side galleries enclose the
                // two glazed light courts either side of the main stair.
                Box(76.8f,49.6f,-.72f,1.12f,baseStone,34);
                Block(0,-17,76.6f,15.7f,1,18.92f,plaster,2,19,4,3);
                Hip(0,-17,77,16.1f,18.88f,23.1f,metal);
                Box(76.7f,15.45f,.85f,18.94f,plaster,35,0,16.95f);
                Box(11.9f,1.43f,.43f,13.47f,baseStone,34,0,-24.61f);
                for(int i=-1;i<=1;i++)Arch(i*3.52f,-25.36f,1.17f,1.07f,4.14f,1.36f,.36f,limestone,2);
                Panel(0,-25.37f,10.56f,6.54f,12.57f,0x61747a,3,6,2);
                Box(12.37f,1.46f,13.27f,13.77f,limestone,34,0,-24.89f);
                for(int j=0;j<5;j++)Box(12.67f,2.13f-.33f*j,-.28f,.226f*(j+1),baseStone,34,0,-26.24f+.165f*j);
                Hip(0,16.95f,77.2f,15.79f,18.92f,23.05f,metal);
                Block(0,.04f,19.7f,18.72f,.91f,19.7f,limestone,2,5,4,3);
                Hip(0,1,20.3f,22,19.64f,24,metal);
                for(int s=-1;s<=1;s+=2){
                    float x=31.65f*s;
                    Block(x,0,13.38f,18.58f,1,18.85f,plaster,2,3,5,3);
                    Hip(x,0,14,24,18.8f,22.5f,metal,.32f);
                    Box(3.25f,2.13f,.4f,20.38f,baseStone,34,19*s,-25.41f);
                    Hip(19*s,-25.41f,3.4f,2.26f,20.32f,21.9f,metal);
                    At(x,16.91f,90*s,()=>Panel(0,-6.75f,14.6f,1.3f,18.3f,plaster,2,4,3));
                    At(38.34f*s,0,s*90,()=>{
                        Box(49.8f,.64f,6.71f,7.13f,limestone,34,0,-.05f);
                        Box(49.8f,.69f,12.78f,13.21f,limestone,34,0,-.07f);
                        if(!far)for(int j=-2;j<=2;j++){
                            float u=j*3.716f;
                            Box(2.62f,.51f,7.54f,7.84f,limestone,34,u,-.08f);
                            Box(2.71f,.48f,12.07f,12.33f,limestone,34,u,-.09f);
                        }
                    });
                    float a=9.8f*s,b=25*s;
                    Box(15.27f,18.5f,.93f,11.5f,0x75878a,35,17.4f*s,0);
                    Clear(V(a,12,-9.4f*s),V(a,12,9.4f*s),V(b,16,9.4f*s),V(b,16,-9.4f*s));
                    if(!far)for(int j=-3;j<=3;j++)
                        Beam(V(a,12,j*2.54f),V(b,16,j*2.54f),.09f,metal,0,4);
                }
                for(int s=-1;s<=1;s+=2){
                    Box(77.3f,1.07f,18.55f,19.04f,limestone,34,0,s*24.63f);
                    Box(.86f,48,18.55f,19.04f,limestone,34,s*38.27f,0);
                }
                At(0,0,180,()=>{
                    for(int s=-1;s<=1;s+=2){
                        float x=24.26f*s;
                        Box(28.1f,.54f,1.11f,5.65f,baseStone,34,x,-24.72f);
                        Box(28.4f,.98f,5.59f,6.05f,limestone,34,x,-24.72f);
                        Box(28.44f,.83f,13.4f,13.87f,limestone,34,x,-24.6f);
                        Panel(x,-24.74f,28,13.88f,18.45f,plaster,2,7,1);
                        for(int i=0;i<7;i++){
                            float u=s*(12.3f+3.99f*i);
                            Panel(u,-25.015f,2.13f,1.49f,4.99f,0x66594b,3,2);
                            Arch(u,-24.7f,1.17f,6.7f,11.11f,1.35f,.32f,limestone,2);
                            if(far)continue;
                            Box(.49f,.56f,6.04f,13.35f,limestone,34,u+s*1.83f,-24.81f);
                            Box(.92f,.71f,12.96f,13.42f,baseStone,34,u+s*1.83f,-24.83f);
                        }
                        if(!far){
                            for(int i=0;i<9;i++){
                                float u=s*(11.98f+i*3.044f);
                                Disc(u,17.82f,-24.86f,.49f,baseStone);
                                Disc(u,17.82f,-24.89f,.34f,limestone);
                            }
                            Panel(s*10.99f,-25.29f,1.44f,6.25f,15.8f,s<0?0x286779:0x9c513e);
                            Box(1.6f,.83f,15.72f,15.84f,Iron,0,s*10.99f,-24.99f);
                        }
                    }
                    Box(20.6f,16,0,21.3f,plaster,35,0,-18.1f);
                    Hip(0,-18.1f,20.8f,16.4f,21.29f,26.51f,metal);
                    for(int i=0;i<6;i++)Box(15.8f,1.74f-.25f*i,-.2f,.21f*(i+1),baseStone,34,0,-26.98f+.127f*i);
                    for(int i=-1;i<=1;i++){
                        float x=i*5.05f;
                        Arch(x,-26.11f,1.7f,1.19f,4.16f,1.39f,.45f,limestone,2);
                        Arch(x,-26.11f,1.53f,7,11.04f,1.46f,.29f,limestone,2);
                        Panel(x,-26.16f,2.93f,14.4f,18.93f,0x665647,3,2);
                        if(!far){
                            Disc(x,13.57f,-26.32f,.82f,baseStone);
                            Relief(x,12.87f,-26.49f,1.43f,limestone);
                        }
                    }
                    for(int j=0;j<4;j++){
                        float x=(j-1.5f)*5.05f;
                        Drum(8,.59f,.49f,6.55f,12.72f,limestone,35,x,-26.41f);
                        Box(1.42f,1.4f,12.64f,13.19f,limestone,34,x,-26.4f);
                        Box(1.17f,1.29f,13.1f,14.5f,baseStone,34,x,-26.42f);
                        Relief(x,14.4f,-26.69f,4.49f,limestone);
                        Box(1.33f,1.44f,18.78f,19.46f,limestone,34,x,-26.42f);
                    }
                    Box(20.9f,1.47f,6.01f,6.64f,limestone,34,0,-26.27f);
                    Box(21.15f,1.71f,19.41f,20.95f,limestone,34,0,-26.41f);
                    Letters("ATENEUM",0,20.15f,-27.31f,.91f,0x866137);
                    Pediment(-27.23f,20.9f,21.22f,26.77f,limestone,baseStone);
                    if(!far)for(int j=-4;j<=4;j++)
                        Relief(j*1.64f,21.5f,-27.36f,3.85f-.69f*Math.Abs(j),limestone);
                });
            }

            public void Theatre(){
                const int rock=0xa8a296,edge=0xd1c9b8,red=0x994f3b;
                // The park-facing Small Stage has a light, deeply mullioned foyer
                // to the left of a brown ceramic end wall. The roof screen and
                // the recessed link remain separate from the old fly tower.
                const int tile=0x705345,frame=0xd6d2c7,wood=0x986e4a,shade=0x40484a;
                Box(37.8f,18.5f,-.55f,14.2f,tile,37,0,39.7f);
                Box(38.16f,18.94f,14.17f,14.68f,Zinc,41,0,39.7f);
                Box(37.95f,18.64f,-.21f,.57f,shade,34,0,39.7f);
                Box(22,12,14.49f,18.6f,0x85766c,42,2,37.52f);
                Box(22.36f,12.39f,18.47f,18.84f,Iron,41,2,37.52f);
                Box(21.43f,11.42f,18.81f,18.94f,0x747777,42,2,37.52f);
                for(int s=-1;s<=1;s+=2){
                    At(2,37.52f,s<0?0:180,()=>{
                        for(int j=-2;j<=2;j++){
                            float x=j*4.08f;
                            Panel(x,-6.04f,3.37f,15.26f,17.91f,shade,39);
                            if(!far)for(int r=0;r<6;r++)Box(3.49f,.26f,15.39f+.43f*r,15.5f+.43f*r,Zinc,41,x,-6.06f);
                        }
                    });
                    At(2,37.52f,s*90,()=>{
                        Panel(0,-11.05f,9.72f,15.51f,17.92f,Iron,39);
                        if(!far)for(int i=-3;i<=3;i++)Box(.11f,.32f,15.25f,18.14f,Zinc,41,i*1.52f,-11.04f);
                    });
                }
                Block(0,23.92f,25.37f,14.1f,-.33f,13.98f,rock,2,6,5,3);
                Box(25.7f,14.31f,13.89f,14.17f,shade,41,0,23.92f);
                for(int s=-1;s<=1;s+=2){
                    At(12.69f*s,23.91f,s*90,()=>{
                        Box(13.38f,.41f,.02f,4.11f,0x756555,34,0,-.08f);
                        Portal(0,-.31f,4.21f,0,3.72f,shade);
                        Box(5.69f,1.24f,3.66f,3.91f,Zinc,41,0,-.64f);
                        if(!far)for(int j=0;j<2;j++)Box(13.39f,.49f,8.45f+j*4.53f,8.68f+j*4.53f,edge,34,0,-.06f);
                    });
                    At(18.9f*s,39.7f,s*90,()=>{
                        float x=s*4.98f;
                        Panel(-x,-.045f,6.35f,.74f,12.67f,0x4e6064,3,3,3);
                        Box(7.08f,.48f,12.63f,13.08f,frame,42,-x,-.03f);
                        Box(6.81f,.48f,4.06f,4.47f,frame,42,-x,-.03f);
                        Box(6.81f,.48f,8.29f,8.65f,frame,42,-x,-.03f);
                        for(int j=-2;j<=2;j++)Box(.19f,.53f,.62f,12.85f,frame,42,-x+j*1.59f,-.12f);
                        Portal(x,-.01f,3.41f,0,3.54f,shade);
                        if(!far){
                            Box(4.21f,.94f,3.47f,3.76f,Steel,41,x,-.48f);
                            for(int j=0;j<2;j++){
                                Panel(x,-.04f,5.28f,6.16f+3.12f*j,7.21f+3.12f*j,0x4c646b,3,4);
                                Box(5.61f,.28f,6.02f+3.12f*j,6.19f+3.12f*j,frame,42,x,-.08f);
                            }
                            Box(.28f,.29f,.49f,14.19f,Iron,41,.71f*s,-.04f);
                        }
                    });
                }
                At(0,48.95f,180,()=>{
                    Box(26.03f,.51f,.14f,13.68f,frame,42,-5.32f,.08f);
                    Panel(-5.32f,-.21f,25.54f,.38f,4.11f,0x3e5259,3,12);
                    Panel(-5.32f,-.21f,25.54f,4.91f,12.77f,0x728991,3,12,2);
                    Box(26.14f,.7f,4.04f,4.97f,frame,42,-5.32f,-.04f);
                    Box(26.14f,.74f,12.72f,13.48f,frame,42,-5.32f,-.04f);
                    Box(21.77f,1.12f,3.64f,3.86f,shade,41,-5.1f,-.42f);
                    for(int j=-1;j<=1;j+=2)Portal(-5.32f+2.47f*j,-.23f,4.41f,.05f,3.48f,wood,3);
                    for(int j=-6;j<=6;j++){
                        float x=-5.32f+j*2.12f;
                        Box(.19f,.66f,4.78f,12.94f,frame,42,x,-.28f);
                        if(far)continue;
                        Box(.085f,.18f,4.98f,12.81f,wood,35,x,-.58f);
                        if(Math.Abs(j)>2)Box(.17f,.32f,.08f,3.72f,frame,42,x,-.22f);
                        if(j==6)continue;
                        Clear(V(x+2.07f,5,-.36f),V(x+.05f,5,-.36f),V(x+.05f,12.75f,-.36f),V(x+2.07f,12.75f,-.36f));
                        Box(1.85f,.15f,12.41f,12.5f,Amber,5,x+1.06f,-.27f);
                    }
                    if(!far){
                        for(int j=0;j<3;j++)Box(25.58f,.17f,6.8f+1.96f*j,6.91f+1.96f*j,wood,35,-5.32f,-.35f);
                        for(int j=-1;j<=1;j+=2)Box(.16f,.19f,.08f,3.68f,Iron,41,-5.12f+10.32f*j,-.88f);
                        Box(19.88f,.14f,3.53f,3.68f,Amber,5,-5.11f,-.87f);
                        // Individual tonal changes in the ceramic wall panels.
                        for(int r=0;r<4;r++)for(int j=0;j<3;j++){
                            float x=9.64f+j*3.62f,y=.76f+r*3.3f;
                            Panel(x,-.037f,3.57f,y,y+3.26f,(r+2*j)%3==0?0x7b5d50:0x6b5045,37);
                        }
                    }
                });
                // The 35.5 m fly tower is taller than the two street turrets.
                Block(0,2,37.5f,29.9f,-.49f,17.21f,rock,1,9,7,3);
                Hip(0,2,37.95f,30.2f,17.2f,22.7f,red,.27f,40);
                Box(24.5f,23.2f,17,30.7f,rock,34,0,2);
                Hip(0,2,25.2f,24.3f,30.68f,35.5f,red,.36f,40);
                for(int s=-1;s<=1;s+=2)At(0,2,s*90,()=>{
                    for(int j=-3;j<=3;j++){
                        float x=j*3.04f;
                        Panel(x,-12.29f,1.37f,24.75f,28.46f,0x4d5855,3);
                        if(!far){
                            Box(1.87f,.47f,24.51f,24.84f,edge,34,x,-12.27f);
                            Box(1.76f,.41f,28.4f,28.75f,edge,34,x,-12.3f);
                        }
                    }
                    Box(24.83f,.76f,29.74f,30.82f,edge,34,0,-12.21f);
                    if(!far){
                        Box(29.8f,.64f,4.83f,5.24f,edge,34,0,-18.71f);
                        Box(29.8f,.68f,16.39f,16.96f,edge,34,0,-18.71f);
                        for(int j=-3;j<=3;j++)Box(.55f,.54f,5,16.61f,edge,34,j*4.1f,-18.7f);
                    }
                });
                At(0,13.6f,180,()=>{
                    Box(24.88f,.66f,29.74f,30.82f,edge,34,0,-.09f);
                    Box(24.7f,.51f,22.35f,22.79f,edge,34,0,-.03f);
                    for(int j=-2;j<=2;j++){
                        float u=j*4.32f;
                        Panel(u,-.05f,2.3f,24.61f,28.36f,shade,39);
                        Box(2.76f,.53f,24.4f,24.73f,edge,34,u,-.08f);
                        if(!far)for(int k=0;k<5;k++)Panel(u,-.08f,2.31f,25.1f+.67f*k,25.25f+.67f*k,0x938779,41);
                    }
                });
                Block(0,-22.62f,31.57f,21.22f,-.46f,16.53f,rock,1,8,5,3);
                for(int s=-1;s<=1;s+=2)At(s*15.79f,-22.62f,s*90,()=>{
                    Box(19.44f,.38f,5.23f,5.62f,edge,34,0,-.04f);
                    if(!far)for(int j=-2;j<=2;j++){
                        float x=4.244f*j;
                        Panel(x,-.044f,2.42f,6.24f,10.95f,0x515556,3,2);
                        Box(2.48f,.41f,10.95f,11.15f,edge,34,x,-.09f);
                        Box(2.68f,.43f,6.03f,6.29f,edge,34,x,-.09f);
                    }
                });
                Hip(0,-22.62f,31.93f,23.66f,16.5f,25.89f,red,.38f,40);
                Box(37.28f,12,-.46f,16.82f,rock,34,0,-38.26f);
                Hip(0,-38.26f,37.8f,12.3f,16.8f,22.12f,red,.39f,40);
                Box(18.9f,10.9f,-.46f,17.24f,rock,34,0,-41.58f);
                Hip(0,-40.1f,19.12f,14.3f,17.2f,24.15f,red,.38f,40);
                Pediment(-47.29f,17.2f,17.54f,24.81f,edge,rock);
                Disc(0,20.1f,-47.33f,1.47f,edge);
                Disc(0,20.1f,-47.38f,1.11f,Coal);
                for(int s=-1;s<=1;s+=2){
                    float x=s*12.1f;
                    Box(5.8f,7.84f,-.43f,20.6f,rock,34,x,-43.51f);
                    Box(6.15f,8.15f,20.5f,21.11f,edge,34,x,-43.51f);
                    Loft(Rect(6.21f,8.24f,21.08f,x,-43.51f),Rect(4.28f,5.48f,24.1f,x,-43.51f),red,40);
                    Loft(Rect(4.29f,5.5f,24.09f,x,-43.51f),Rect(.46f,.58f,30.24f,x,-43.51f),red,40);
                    Drum(6,.14f,.09f,30.2f,31.65f,Iron,41,x,-43.51f);
                    Arch(x,-47.45f,1.09f,11.26f,16.63f,1.89f,.36f,edge,2);
                    Panel(x,-47.48f,2.62f,2.2f,9.64f,0x754348,0);
                    Box(2.96f,.44f,9.59f,9.8f,Iron,41,x,-47.46f);
                    Panel(16.86f*s,-44.3f,3.12f,2.25f,15.75f,rock,1,1,3);
                    At(s*18.64f,-38.1f,90*s,()=>{
                        Arch(0,0,1.22f,8.8f,13.69f,1.48f,.32f,edge,2);
                        Portal(0,0,3.7f,0,4.31f,Iron);
                    });
                    if(!far){
                        for(int j=-1;j<=1;j+=2)Box(.53f,.48f,.05f,19.9f,edge,34,x+j*2.37f,-47.37f);
                        for(int i=0;i<4;i++)Panel(x,-47.54f,1.7f-.26f*i,8.1f-.48f*i,8.29f-.48f*i,0xf1ddb2);
                        Disc(x,4.86f,-47.56f,.81f,0xe1ac75);
                    }
                }
                for(int j=0;j<6;j++)Box(30.25f,5.2f-.39f*j,-.26f,.175f*(j+1),0x918a82,34,0,-46.76f+.195f*j);
                for(int i=-1;i<=1;i++)Arch(i*5.67f,-47.06f,2.17f,1.06f,4.22f,2.12f,.56f,edge,3);
                Box(18.35f,1.63f,6.92f,7.51f,edge,34,0,-47.28f);
                for(int j=-2;j<=2;j++)Arch(j*3.16f,-47.05f,1.14f,8.08f,11.21f,1.5f,.32f,edge,2);
                Box(16.3f,.52f,14.29f,15.69f,Iron,41,0,-47.08f);
                if(!far){
                    for(int j=-10;j<=10;j++)Box(.24f,.23f,7.47f,8.25f,edge,34,j*.84f,-47.89f);
                    Box(17.4f,.47f,8.22f,8.46f,edge,34,0,-47.89f);
                    Letters("KANSALLISTEATTERI",0,14.99f,-47.38f,.82f,0xf4e9c4);
                    for(int k=-3;k<=3;k++)Beam(V(.3f*k,19.4f,-47.42f),V(.3f*k,20.78f,-47.42f),.056f,edge,0,4);
                }
            }

            public void Amos(){
                // Lasipalatsi wraps three sides of the old bus square. The
                // long glazed shopfront faces southeast along Mannerheimintie.
                At(4,0,0,()=>{
                    const int render=0xe4e0d1,soot=0x414342;
                    Vector3[] Plaza(float y)=>new[]{V(-37,y,25.7f),V(-27.12f,y,48),V(14.42f,y,24.7f),V(14.43f,y,-47.91f),V(-37,y,-47.85f)};
                    Loft(Plaza(-.51f),Plaza(.105f),0xa9a59a,35);
                    Box(39.7f,11.8f,-.35f,.09f,0x9a9893,35,-6,-53.15f);
                    Block(20.8f,-.45f,13.4f,116.7f,-.62f,3.58f,0x63818a,3,6,44,1);
                    Box(13.68f,116.97f,3.53f,8.19f,render,35,20.8f,-.45f);
                    Box(14.02f,117.32f,8.17f,8.46f,0xbab8aa,42,20.8f,-.45f);
                    Box(12.8f,115.46f,8.42f,8.51f,Zinc,41,20.8f,-.45f);
                    Block(10.68f,-.22f,7.1f,52.84f,-.1f,3.64f,0x586971,3,8,20,1);
                    Box(7.5f,53.3f,3.6f,8.09f,render,35,10.9f,-.22f);
                    At(27.65f,0,90,()=>{
                        Panel(0,-.035f,112,4.26f,6.95f,0x738891,3,51);
                        Box(115,1.37f,3.49f,3.78f,soot,41,0,-.31f);
                        Box(7.2f,2.25f,3.7f,10.45f,render,35,-44.5f,-.66f);
                        Letters("AMOS REX",-44.5f,7.68f,-1.83f,.88f,0x1b1c20);
                        for(int j=-3;j<=3;j++)Portal(j*16.51f,0,3.52f,.07f,3.39f,Iron);
                        Letters("LASIPALATSI",31,7.63f,-.07f,.84f,0xbe4637,true);
                        if(!far)for(int j=-22;j<=22;j++){
                            Box(.18f,.23f,.07f,3.61f,render,35,j*2.51f,.03f);
                            if(j%4==0)Box(.33f,.35f,4.2f,7.14f,render,35,j*2.51f,-.05f);
                        }
                    });
                    At(7.15f,0,-90,()=>{
                        Panel(0,-.04f,51.7f,4.36f,7.22f,0x587076,3,22);
                        Box(53.5f,1.46f,3.41f,3.74f,render,35,0,-.41f);
                        Letters("AMOS REX",0,7.64f,-.11f,.65f,Coal);
                    });
                    Block(-6.13f,-53.24f,40.6f,11.68f,-.34f,3.68f,0x6a7e86,3,16,5,1);
                    Box(40.6f,12.02f,3.61f,8.2f,render,35,-6.13f,-53.24f);
                    Box(40.78f,12.17f,8.16f,8.55f,Zinc,41,-6.13f,-53.24f);
                    Panel(-6,-59.29f,36.9f,4.51f,7.29f,0x61737c,3,14);
                    At(-6,-47.22f,180,()=>{
                        Panel(0,-.05f,36.68f,4.48f,7.18f,0x567680,3,14);
                        Portal(0,0,4,.07f,3.49f,Iron);
                    });
                    // Diagonal cinema forms the north edge.
                    Vector3[] Bio(float h)=>new[]{V(-27.4f,h,48),V(-24.5f,h,57.8f),V(14.8f,h,58.68f),V(14.8f,h,22)};
                    Loft(Bio(-.5f),Bio(10.64f),render,35);
                    Loft(Bio(10.61f),Bio(11.03f),Zinc,41);
                    At(-6.3f,35,-31.64f,()=>{
                        Panel(0,-.17f,47.8f,.23f,3.81f,0x60727c,3,19);
                        Box(47.2f,2.06f,3.79f,4.18f,soot,41,0,-.74f);
                        Panel(-4,-.17f,29.53f,4.94f,7.59f,0x667b85,3,14);
                        Portal(-8,-.19f,5,.07f,3.67f,Iron);
                        Letters("REX",-3,9.12f,-.23f,1.56f,0xe05141,true);
                    });
                    At(-5,58.25f,181.28f,()=>{
                        Panel(0,-.12f,35.7f,.54f,3.93f,0x576b7c,3,15);
                        Panel(0,-.14f,29.4f,5.23f,7.78f,0x5e7482,3,12);
                    });
                    // Offset, tilted roof lanterns over column-free galleries.
                    Mound(-19.5f,-25.6f,15.92f,4.69f,31);
                    Mound(-24.3f,1.85f,11.65f,3.79f,139);
                    Mound(-2.13f,8.27f,8.15f,2.67f,69);
                    Mound(-22.95f,20.23f,3.85f,1.37f,-72);
                    Mound(-9.37f,20.12f,4.18f,1.67f,174);
                    At(-6.05f,-7.15f,0,()=>{
                        Drum(12,2.38f,2.34f,.03f,3.31f,soot,41);
                        Drum(12,1.79f,1.46f,3.27f,23.3f,render,35);
                        Drum(12,1.51f,1.54f,23.27f,24,Iron,39);
                        for(int s=0;s<4;s++)At(0,0,s*90,()=>{
                            Box(.29f,.48f,3.29f,21.16f,0xe6dfcd,35,0,-1.63f);
                            Box(.71f,.52f,18.24f,18.41f,Amber,5,0,-1.8f);
                        });
                    });
                });
            }

            void Mound(float x,float z,float radius,float height,float turn){
                At(x,z,turn,()=>{
                    int n=far?12:28,layers=far?2:6;
                    const int paving=0xc2c2b9;
                    Vector3 P(int i,float t){
                        float r=radius*(1-.767f*t),a=-2*Pi*i/n;
                        return V(r*Mathf.Cos(a)+t*radius*.21f,.06f+height*t*t*(2-t),r*Mathf.Sin(a));
                    }
                    for(int j=0;j<layers;j++)for(int i=0;i<n;i++){
                        float lo=(float)j/layers,hi=(j+1f)/layers;
                        Quad(P(i,lo),P(i+1,lo),P(i+1,hi),P(i,hi),i%5==1?0xbbbab1:paving,35);
                    }
                    Vector3 Rim(int i,float inset){
                        var p=P(i,1);float a=-2*Pi*i/n;
                        return p+V(-inset*Mathf.Cos(a),height*(.34f-.29f*Mathf.Cos(a)),-inset*Mathf.Sin(a));
                    }
                    for(int i=0;i<n;i++){
                        var a=Rim(i,.19f);var b=Rim(i+1,.19f);
                        Quad(P(i,1),P(i+1,1),Rim(i+1,0),Rim(i,0),0xf0eee0,35);
                        Quad(Rim(i,0),Rim(i+1,0),b,a,0x747f80,41);
                        var centre=V(.21f*radius,height*1.34f+.06f,0);
                        if(glass!=null && !far)glass.Tri(World(centre),World(a),World(b),0x7a99a4);
                        else Tri(centre,a,b,0x60777c,41);
                        Tri(V(.21f*radius,height*.83f,0),P(i,1),P(i+1,1),Iron,41);
                        if(!far && i%7==0)Beam(a,centre,.043f,Zinc,0,4);
                    }
                });
            }

            public void Stockmann(){
                // The long diagonal is Mannerheimintie. The separate southern
                // bays step down towards the Esplanade and return around the block.
                const int brick=0x8b5042,trim=0xa36550,bronze=0x64513d,brass=0xbc9156,
                          canopy=0x41483f,patina=0x546f67,cream=0xffedca;
                var outline=new[]{V(-44.83f,0,30.95f),V(-14.72f,0,51.12f),V(-2.52f,0,52.26f),
                    V(.8f,0,55),V(44.85f,0,55),V(44.85f,0,-12.14f),V(44.85f,0,-54.98f),
                    V(12.22f,0,-54.98f),V(-7.75f,0,-24.9f)};
                var join=V(13.82f,0,-11.14f);
                var old=new[]{outline[0],outline[1],outline[2],outline[3],outline[4],outline[5],join,outline[8]};
                var south=new[]{join,outline[5],outline[6],outline[7],outline[8]};
                var centre=V(9,0,17);
                Vector3[] Shape(Vector3[] loop,float h,float scale=1){
                    var a=new Vector3[loop.Length];
                    for(int i=0;i<a.Length;i++)a[i]=centre+(loop[i]-centre)*scale+Vector3.up*h;
                    return a;
                }
                Loft(Shape(outline,-.68f),Shape(outline,.31f),0x796f63,34,false);
                Loft(Shape(outline,4.82f),Shape(outline,26.72f),brick,37,false);
                Loft(Shape(old,26.72f),Shape(old,31.45f),brick,37,false);
                Loft(Shape(old,31.38f,1.004f),Shape(old,31.97f,1.004f),bronze,41);
                Loft(Shape(old,31.92f,.923f),Shape(old,35.12f,.923f),0x795649,37,false);
                Loft(Shape(old,35.08f,.931f),Shape(old,35.61f,.931f),patina,41);
                Loft(Shape(old,35.59f,.911f),Shape(old,35.72f,.911f),0x747a78,42);
                Loft(Shape(south,26.68f),Shape(south,27.51f),patina,41);
                Loft(Shape(south,27.47f),Shape(south,27.74f),0x888983,42);

                // A display bay has a separate inner wall, shelves, spotlit
                // plinths and a clear shopfront. Light falls inside the recess.
                void Shop(float x,float size,int bay){
                    float r=size*.5f;
                    if(far){
                        Panel(x,0,size,.28f,4.88f,0x806d56,3,2,1,bay*2);
                        Panel(x,-.06f,size*.84f,3.57f,3.76f,0xe9b773,5);
                        return;
                    }
                    float a=x-r+.17f,b=x+r-.17f;
                    int tint=bay%3==0?0x675747:bay%3==1?0x7e6d60:0x59554b;
                    Panel(x,1.07f,size,.28f,4.88f,tint,3,2,1,2*bay);
                    Quad(V(a,.31f,0),V(a,.31f,1.08f),V(b,.31f,1.08f),V(b,.31f,0),0x97816a);
                    Quad(V(a,4.86f,1.08f),V(a,4.86f,0),V(b,4.86f,0),V(b,4.86f,1.08f),bronze,41);
                    Box(.36f,1.27f,.24f,4.86f,0x67564b,34,x-r,.43f);
                    Panel(x-r,-.24f,.13f,.41f,4.36f,brass,41);
                    Panel(x,1.02f,size-.38f,2.63f,2.71f,0xd5a769,5);
                    Box(size-.29f,.34f,3.61f,3.84f,bronze,41,x,.55f);
                    Panel(x,.353f,size-.41f,3.65f,3.81f,0xffdb9c,5);
                    Box(size-.44f,.69f,.32f,.69f,0xa38b67,42,x,.58f);
                    Panel(x,.199f,size-.54f,.52f,.61f,0xe3a058,5);
                    float offset=(bay%2==0?.17f:-.17f)*size;
                    Box(size*.33f,.57f,.67f,1.24f,0xd1b580,42,x+offset,.56f);
                    Box(size*.27f,.49f,.67f,.94f,0xa38961,42,x-offset,.54f);
                    if(bay%3==0){
                        // Widened shoulders and tapered waist of a dress form.
                        float u=x+offset;
                        Loft(Rect(.84f,.43f,1.23f,u,.55f),Rect(.39f,.29f,1.94f,u,.55f),0xad5546,35);
                        Loft(Rect(.39f,.29f,1.93f,u,.55f),Rect(.68f,.33f,2.36f,u,.55f),0x994636,35);
                        Drum(6,.12f,.08f,2.35f,2.52f,0xd8b698,35,u,.55f);
                    }else{
                        Box(size*.22f,.36f,1.21f,1.73f,bay%2==0?0x8e3e35:0x39555c,35,x+offset,.51f);
                    }
                    Panel(x-offset,.29f,size*.2f,.94f,1.27f,0xe7c18b,5);
                    Clear(V(b,.34f,0),V(a,.34f,0),V(a,4.72f,0),V(b,4.72f,0),0xb4c3c1);
                    Box(size-.29f,.19f,3.34f,3.49f,brass,41,x,-.028f);
                    Box(.075f,.12f,.42f,3.36f,brass,41,x,-.026f);
                }

                void Entrance(float w,int doors,bool principal){
                    Box(w,.38f,.05f,4.83f,bronze,41,0,.155f);
                    Panel(0,-.063f,w-.53f,.23f,4.32f,0x645c45,3,doors);
                    Box(w+.34f,.56f,3.46f,3.79f,brass,41,0,-.11f);
                    Panel(0,-.078f,w-.34f,3.85f,4.19f,0xffda90,5);
                    for(int j=0;j<=doors;j++){
                        float x=w*(j/(float)doors-.5f);
                        float width=(j==0 || j==doors)?.32f:.144f;
                        Box(width,.34f,.17f,4.28f,brass,41,x,-.135f);
                        if(far || j==doors)continue;
                        float u=x+w/(2*doors);
                        Panel(u,-.087f,w/doors-.24f,.31f,.72f,brass,41);
                        Panel(u,-.094f,w/doors-.27f,2.79f,2.88f,brass,41);
                        Box(.089f,.14f,1.23f,2.21f,Gold,41,u-.22f,-.15f);
                    }
                    float span=principal?19.9f:13.84f;
                    Box(span,.77f,4.91f,principal?7.67f:6.95f,canopy,41,0,-.28f);
                    Box(span+.18f,.82f,principal?7.59f:6.87f,principal?7.74f:7.02f,brass,41,0,-.29f);
                    Letters("STOCKMANN",0,principal?6.32f:5.98f,-.73f,principal?2.2f:1.49f,cream,true);
                }

                void Marquee(float w,float depth,bool main){
                    float d=depth*.5f;
                    Box(w,.19f,4.27f,4.66f,canopy,41,0,-depth+.095f);
                    Box(w,.13f,4.58f,4.72f,brass,41,0,-depth+.033f);
                    Panel(0,-depth-.024f,w-.18f,4.33f,4.413f,0xffd79e,5);
                    Clear(V(-w*.5f,4.62f,-depth+.06f),V(-w*.5f,4.76f,0),V(w*.5f,4.76f,0),V(w*.5f,4.62f,-depth+.06f));
                    if(far)return;
                    int ribs=Math.Max(2,Mathf.RoundToInt(w/2.85f));
                    for(int j=0;j<=ribs;j++){
                        float x=w*(j/(float)ribs-.5f);
                        Box(.107f,depth,4.46f,4.75f,bronze,41,x,-d);
                        if(j%2==0 && (main || depth>1.45f))
                            Beam(V(x,5.96f,-.14f),V(x,4.63f,-depth+.32f),.044f,bronze,41,4);
                    }
                }

                void HangingClock(){
                    // The meeting-place clock is suspended below the glass
                    // canopy. A square illuminated face reads from both streets.
                    At(0,-3.82f,0,()=>{
                        Box(.45f,.45f,4.11f,4.67f,bronze,41);
                        Box(1.97f,1.97f,4.05f,4.22f,brass,41);
                        Box(1.85f,1.85f,2.27f,4.08f,canopy,41);
                        Box(1.94f,1.94f,2.22f,2.34f,bronze,41);
                        for(int side=0;side<4;side++)At(0,0,90*side,()=>{
                            Panel(0,-.947f,1.71f,2.36f,4.04f,0xbd975c,41);
                            Panel(0,-.962f,1.54f,2.43f,3.97f,0xffe1aa,5);
                            Vector3 Hand(float r,float a)=>V(Mathf.Sin(a)*r,3.2f+Mathf.Cos(a)*r,-1.009f);
                            if(!far)for(int j=0;j<12;j++){
                                float a=Pi*j/6;
                                Beam(Hand(j%3==0?.498f:.572f,a),Hand(.695f,a),j%3==0?.054f:.032f,Coal,0,4);
                            }
                            Beam(Hand(-.08f,1.037f),Hand(.575f,1.037f),.044f,Coal,0,4);
                            Beam(Hand(-.077f,-.948f),Hand(.437f,-.948f),.065f,Iron,0,4);
                            if(!far)Disc(0,3.2f,-1.075f,.071f,bronze,41);
                        });
                    });
                }

                for(int i=0;i<outline.Length;i++){
                    var a=outline[i];var b=outline[(i+1)%outline.Length];var mid=(a+b)*.5f;
                    float angle=Mathf.Atan2(a.z-b.z,a.x-b.x)*180/Pi;
                    float w=(b-a).magnitude;
                    bool main=i==0,modern=i>=5 && i<=7;
                    float head=modern?26.76f:31.41f;
                    int n=Math.Max(1,Mathf.RoundToInt(w/4.24f));
                    bool entrance=w>29;
                    if(entrance && n%2==0)n++;
                    float pitch=w/n;
                    At(mid.x,mid.z,angle,()=>{
                        float lintel=head-.93f;
                        Box(w,.71f,4.65f,5.24f,bronze,41,0,-.18f);
                        Box(w,.37f,lintel,head-.29f,modern?patina:trim,modern?41:37,0,-.04f);
                        Box(w,.48f,head-.28f,head+.03f,bronze,41,0,-.07f);
                        if(i==1 || i==2){
                            Panel(0,0,w,.29f,4.79f,0x877762,3,n*2);
                            Panel(0,-.055f,w*.68f,6.1f,30.31f,0x6f7573,4,n,5);
                            Marquee(w-.21f,.85f,false);
                            return;
                        }
                        for(int j=0;j<n;j++){
                            float x=(j+.5f)*pitch-w*.5f;
                            bool passage=entrance && Math.Abs(j-n/2)<=(main?1:0);
                            if(!passage)Shop(x,pitch,j+i*3);
                            bool sign=(main && (j==0 || j==n-1)) || (i==4 && j==n-1) || (i==8 && j==0);
                            if(sign){
                                Box(2.98f,.56f,6.17f,30.18f,canopy,41,x,-.21f);
                                for(int s=-1;s<=1;s+=2)Box(.089f,.14f,6.33f,30.02f,brass,41,x+1.36f*s,-.48f);
                                Letters("STOCKMANN",x,18.2f,-.58f,2.01f,cream,true,true);
                            }else{
                                bool behindSign=entrance && Math.Abs(x)<(main?10.5f:7.75f);
                                float baseY=behindSign?(main?7.89f:7.18f):5.61f;
                                int rows=modern?4:5;
                                if(modern){
                                    Panel(x,-.14f,pitch*.86f,baseY,lintel-.17f,0x587072,4,2,rows,2*j);
                                }else{
                                    Box(pitch*.801f,.22f,baseY-.16f,lintel-.09f,0x604438,37,x,-.05f);
                                    Panel(x,-.207f,pitch*.71f,baseY,lintel-.31f,0x576260,4,2,rows,2*j);
                                }
                                if(!far)for(int r=1;r<rows;r++){
                                    float y=baseY+(lintel-.26f-baseY)*r/rows;
                                    Panel(x,-.25f,pitch*(modern?.89f:.74f),y-.47f,y+.45f,modern?patina:0x724636,modern?41:37);
                                }
                            }
                            if(!far){
                                Box(.34f,.53f,5.14f,head-.48f,modern?Zinc:trim,modern?41:37,x-pitch*.45f,-.09f);
                                if(main || (i==8 && j<4)){
                                    Panel(x-pitch*.45f,-.39f,.071f,5.38f,head-.82f,0xeab47c,5);
                                }
                            }
                        }
                        if(entrance)Entrance(main?pitch*3+.05f:pitch+.05f,main?7:3,main);
                        if(main){
                            Marquee(24.33f,4.44f,true);
                            HangingClock();
                        }else{
                            // Keep the drip line inside tight eastern and
                            // southern lot limits. The diagonal has a deeper ledge.
                            bool diagonal=i==7 || i==8;
                            Marquee(w-(diagonal?5.49f:1.28f),diagonal?1.83f:.865f,false);
                        }
                    });
                }

                // Recessed upper floor and copper coping return around the
                // light court, including the exposed step above the south wing.
                for(int i=0;i<old.Length;i++){
                    var a=old[i];var b=old[(i+1)%old.Length];var mid=(a+b)*.5f;
                    float angle=Mathf.Atan2(a.z-b.z,a.x-b.x)*180/Pi;
                    float w=(b-a).magnitude;
                    int n=Math.Max(1,Mathf.RoundToInt(w/2.18f));
                    var up=centre+(mid-centre)*.923f;
                    At(up.x,up.z,angle,()=>{
                        Panel(0,-.051f,w*.892f,32.26f,34.84f,0x666f69,3,n,1);
                        Box(w*.916f,.25f,34.8f,34.99f,brass,41,0,-.066f);
                        if(!far)for(int k=1;k<n;k+=3)
                            Box(.15f,.26f,32.17f,34.92f,bronze,41,w*.892f*(k/(float)n-.5f),-.071f);
                    });
                    if(i==5 || i==6)At(mid.x,mid.z,angle,()=>{
                        Panel(0,-.05f,w*.93f,28.32f,30.53f,0x525c59,4,n,1);
                        Box(w-.16f,.52f,30.51f,30.79f,patina,41,0,-.15f);
                    });
                }

                // The principal light court is one barrel of glazed panels.
                Box(19.2f,33.36f,35.66f,36.27f,canopy,41,15.5f,14);
                Box(18.22f,32.57f,36.23f,36.35f,0x657677,42,15.5f,14);
                int parts=far?4:10;
                Vector3 Skylight(int k,float z){
                    float u=2f*k/parts-1;
                    return V(15.5f+9.19f*u,36.49f+2.34f*(1-u*u),z);
                }
                for(int i=0;i<parts;i++){
                    var a=Skylight(i,-2.28f);var b=Skylight(i,30.28f);
                    var c=Skylight(i+1,30.28f);var d=Skylight(i+1,-2.28f);
                    Clear(a,b,c,d,0x75969f);
                    Quad(V(d.x,36.22f,d.z),V(a.x,36.22f,a.z),a,d,0x789193,3);
                    Quad(V(b.x,36.22f,b.z),V(c.x,36.22f,c.z),c,b,0x789193,3);
                    if(!far){
                        Beam(a,b,.072f,0x647777,41,4);
                        for(int j=0;j<=8;j++){
                            float z=-2.28f+4.07f*j;
                            Beam(Skylight(i,z),Skylight(i+1,z),.103f,Steel,41,4);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    Box(.42f,32.91f,36.19f,36.65f,bronze,41,15.5f+s*9.21f,14);
                    if(!far){
                        Box(.22f,32,36.33f,36.43f,0xe2be8d,5,15.5f+s*7.5f,14);
                        for(int j=0;j<8;j++)
                            Box(1.24f,2.44f,36.31f,36.41f,0x455355,41,15.5f+s*5.04f,.21f+4.02f*j);
                    }
                }

                // Restaurant pavilion and open timber deck behind a glass
                // windbreak. Parapets, equipment screens and service roof.
                Box(22.74f,21.4f,35.66f,35.97f,0x9b8064,35,-7.47f,26.23f);
                Block(-9.06f,20.19f,17.89f,7.34f,35.92f,38.59f,0x63817e,3,8,3,1);
                Box(18.54f,7.96f,38.53f,38.92f,patina,41,-9.06f,20.19f);
                Box(17.82f,7.18f,38.88f,39,0x77857d,42,-9.06f,20.19f);
                if(!far){
                    At(-7.47f,36.72f,180,()=>{
                        Clear(V(11.19f,35.96f,0),V(-11.19f,35.96f,0),V(-11.19f,37.08f,0),V(11.19f,37.08f,0));
                        Box(22.5f,.11f,37.02f,37.14f,bronze,41);
                        for(int i=-4;i<=4;i++)Box(.11f,.1f,35.94f,37.11f,canopy,41,i*2.77f,0);
                    });
                    for(int s=-1;s<=1;s+=2){
                        float x=-7.47f+11.18f*s;
                        Box(.21f,20.83f,35.87f,36.81f,canopy,41,x,26.34f);
                        Box(.28f,20.88f,36.76f,36.96f,brass,41,x,26.34f);
                        Box(2.44f,.38f,35.93f,38.36f,bronze,41,-9.06f+7.64f*s,24.61f);
                    }
                    for(int j=0;j<5;j++){
                        float x=-15.74f+3.89f*j;
                        Box(2.93f,.94f,35.96f,36.49f,0xc9b99b,35,x,33.9f);
                        Box(2.93f,.23f,36.37f,36.87f,0xbb9668,35,x,34.28f);
                        Drum(6,.16f,.16f,35.94f,36.54f,bronze,41,x,32.25f);
                        Drum(8,.73f,.74f,36.5f,36.61f,White,35,x,32.25f);
                    }
                    for(int i=0;i<9;i++){
                        float x=-16.51f+i*1.87f;
                        Box(.17f,4.07f,38.19f,38.4f,0x957a57,35,x,25.25f);
                    }
                    Box(15.38f,.18f,38.01f,38.21f,bronze,41,-9,27.18f);
                    for(int i=-1;i<=1;i+=2)Box(.16f,.17f,35.9f,38.08f,bronze,41,-9+7.45f*i,27.18f);
                    Box(14.69f,.13f,37.96f,38.04f,0xe9ba82,5,-9,27.22f);
                }
                Box(9.55f,42.9f,35.68f,38.01f,0x66706d,39,34.37f,18.43f);
                Box(9.94f,43.25f,37.98f,38.31f,canopy,41,34.37f,18.43f);
                for(int i=0;i<4;i++){
                    float z=3.16f+i*10.27f;
                    Box(7.88f,8.62f,38.26f,38.49f,0x88908b,42,34.37f,z);
                    if(!far)for(int j=-1;j<=1;j+=2){
                        Drum(10,1.62f,1.62f,38.47f,38.75f,Iron,41,34.37f,z+j*1.94f);
                        Drum(10,1.35f,1.37f,38.68f,38.83f,0x758181,39,34.37f,z+j*1.94f);
                    }
                }
                // The southern roof is lower, with a glazed service corridor
                // and a shallow folded copper roof over the plant.
                Block(32.45f,-30.2f,12.47f,27.03f,27.66f,30.44f,0x667778,4,6,12,1);
                Hip(32.45f,-30.2f,13.17f,27.77f,30.43f,31.64f,patina,.28f);
                Box(15.27f,12.43f,27.64f,28.25f,canopy,41,15.68f,-23.41f);
                for(int i=0;i<4;i++)Hip(10.33f+i*3.55f,-23.41f,3.48f,11.81f,28.24f,29.51f,0x789392,.43f);
                if(!far){
                    Box(.38f,41.63f,27.61f,28.19f,patina,41,44.48f,-33.88f);
                    Box(31.23f,.39f,27.61f,28.17f,patina,41,28.92f,-54.55f);
                    for(int s=-1;s<=1;s+=2){
                        Box(4.73f,4.09f,27.69f,28.54f,0x727b75,39,29.25f+s*3.33f,-48.61f);
                        Box(4.86f,4.21f,28.51f,28.79f,0x525c58,41,29.25f+s*3.33f,-48.61f);
                    }
                }
            }

            public void Swedish(){
                const int chalk=0xe8e6de,rail=0x4a5053,blue=0x528081;
                // Rounded west foyer and its concentric parapets.
                At(-20.72f,1.11f,-90,()=>{
                    int n=far?14:30;
                    Vector3 P(int i,float r,float y)=>V(r*Mathf.Cos(i*Pi/n),y,-r*Mathf.Sin(i*Pi/n));
                    void Course(float r,float lo,float hi,int col,int kind,bool cap=false){
                        for(int j=0;j<n;j++){
                            var a=P(j,r,lo);var b=P(j+1,r,lo);var c=P(j+1,r,hi);var d=P(j,r,hi);
                            Wall(a,b,c,d,col,kind,1,1,j);
                            if(cap)Tri(V(0,hi,0),d,c,kind==3?Zinc:col);
                        }
                    }
                    Course(17.36f,-.41f,.37f,rail,34);
                    Course(17.32f,.33f,4.59f,0x466269,3);
                    Course(17.42f,4.58f,11.31f,chalk,35);
                    Course(17.63f,11.28f,11.68f,White,35,true);
                    Course(12.32f,11.62f,14.75f,chalk,35);
                    Course(12.56f,14.71f,15.11f,Zinc,41,true);
                    for(int j=-6;j<=6;j++)At(0,0,j*13,()=>{
                        if(j==0){
                            Box(11.26f,.77f,4.44f,5.74f,rail,41,0,-17.15f);
                            Letters("SVENSKA TEATERN",0,5.11f,-17.58f,.73f,0xf6e3ca,true);
                            Portal(0,-17.29f,5.26f,.18f,4.14f,rail,4);
                        }
                        Panel(0,-17.45f,1.24f,6.31f,10.13f,0x51656b,3);
                        if(!far){
                            Box(1.44f,.48f,6.17f,6.35f,chalk,34,0,-17.37f);
                            Box(.16f,.38f,.18f,4.44f,chalk,35,1.88f,-17.19f);
                            Panel(0,-17.48f,1.26f,6.41f,6.51f,0x6ce1c2,5);
                            Panel(0,-12.36f,1.65f,12.12f,14.21f,blue,3);
                        }
                    });
                    for(int i=0;i<n;i++){
                        Quad(P(i,18.57f,4.61f),P(i+1,18.57f,4.61f),P(i+1,17.3f,4.65f),P(i,17.3f,4.65f),rail,41);
                        Quad(P(i,18.57f,4.36f),P(i+1,18.57f,4.36f),P(i+1,18.57f,4.61f),P(i,18.57f,4.61f),rail,41);
                    }
                });
                Box(40.5f,49.61f,-.47f,11.28f,chalk,35,-.59f,0);
                Box(40.88f,50.06f,11.25f,11.58f,Zinc,41,-.59f,0);
                Block(28.81f,0,18.92f,47.34f,-.46f,8.36f,chalk,2,5,12,2);
                Box(43.92f,25.73f,11.49f,14.81f,chalk,35,1.08f,.65f);
                Box(44.34f,26.07f,14.8f,15.23f,Zinc,41,1.08f,.65f);
                Box(20.42f,24.04f,15.16f,18.23f,0xd6d8d3,42,11.65f,.7f);
                Box(20.94f,24.48f,18.18f,18.5f,rail,41,11.65f,.7f);
                for(int s=-1;s<=1;s+=2)At(-.58f,s*24.8f,s<0?0:180,()=>{
                    Panel(0,-.06f,39.68f,.34f,4.41f,0x516565,3,17);
                    Box(40.75f,.73f,4.39f,4.74f,rail,41,0,-.19f);
                    Portal(-10,0,4.65f,.09f,4.28f,Iron);
                    for(int j=-5;j<=5;j++){
                        float u=j*3.59f;
                        if(j!=2 && j!=3)Panel(u,-.081f,1.6f,5.91f,10.32f,blue,3);
                        else{
                            Box(3.37f,.32f,5.11f,10.91f,rail,41,u,-.04f);
                            Panel(u,-.24f,3.06f,5.34f,10.69f,j==2?0x854f62:0x40778b);
                            Disc(u,8.75f,-.26f,.93f,j==2?0xeeb578:0xc8d8b4);
                        }
                    }
                });
                At(38.37f,0,90,()=>{
                    Box(32.62f,9.39f,.02f,5.07f,0xe0ddcf,35,0,4.47f);
                    Panel(0,-.29f,31.85f,.36f,4.28f,0x608185,3,17);
                    Portal(0,-.31f,4.48f,.02f,4.26f,Iron);
                    Box(32.87f,1.32f,4.3f,4.55f,rail,41,0,-.43f);
                });
            }

            public void Torni(){
                const int stucco=0xe2cfaa,cream=0xf3e1c5,baseWall=0x8a715e;
                Box(29.86f,29.98f,-.5f,4.91f,baseWall,34);
                Block(0,0,29.74f,29.81f,4.83f,18.88f,stucco,2,9,9,4);
                Box(30.19f,30.04f,18.83f,19.3f,cream,35);
                Block(-.92f,.07f,27.48f,26.07f,19.24f,21.21f,0xbaa584,4,15,14,1);
                Box(27.83f,26.48f,21.14f,21.53f,Zinc,41,-.92f,.07f);
                Block(.11f,.15f,18.47f,19.63f,21.47f,24.18f,stucco,2,6,6,1);
                Box(18.78f,19.93f,24.12f,24.46f,Zinc,41,.11f,.15f);
                for(int j=0;j<4;j++)At(0,0,j*90,()=>{
                    for(int i=-4;i<=4;i++){
                        if(i==0 && (j==1 || j==2))continue;
                        Panel(3.32f*i,-15.01f,2.43f,.58f,4.19f,0x526362,3,2);
                    }
                    Box(30.06f,.51f,4.59f,5.01f,cream,34,0,-14.92f);
                    if(j==1 || j==2){
                        Portal(0,-15,3.24f,.01f,4.03f,Iron);
                        Box(5.24f,.98f,3.74f,4.34f,Iron,41,0,-15.42f);
                        Letters("TORNI",0,4.03f,-15.94f,.45f,Amber,true);
                    }
                    if(!far)for(int i=-4;i<=4;i++){
                        Box(.29f,.31f,5.03f,18.85f,cream,35,i*3.32f+1.44f,-14.89f);
                        Box(.37f,.42f,5.09f,5.24f,Amber,5,i*3.32f+1.44f,-14.92f);
                    }
                });
                // High narrow spine with paired projecting window bays.
                if(far)Block(.12f,.17f,7.58f,19.64f,24.35f,44.76f,stucco,2,2,6,6);
                else Box(7.58f,19.64f,24.35f,44.76f,stucco,35,.12f,.17f);
                void Sash(float x,float z,int level,float w){
                    float y=25.17f+level*3.37f;
                    Panel(x,z-.037f,w+.17f,y-.11f,y+2.04f,0x8c775f,34);
                    Panel(x,z-.065f,w,y,y+1.96f,0x5c7074,3,1,1,level);
                    Box(w+.32f,.36f,y-.18f,y+.025f,cream,34,x,z-.08f);
                }
                Box(7.99f,19.98f,44.72f,45.24f,cream,35,.12f,.17f);
                for(int s=-1;s<=1;s+=2)At(.12f,.17f,s*90,()=>{
                    if(far)Block(0,-4.37f,8.1f,1.27f,24.26f,44.82f,cream,1,3,1,6);
                    else{
                        Box(8.1f,1.27f,24.26f,44.82f,cream,35,0,-4.37f);
                        for(int k=0;k<6;k++){
                            for(int j=-1;j<=1;j++)Sash(j*2.31f,-5.005f,k,1.26f);
                            for(int j=-1;j<=1;j+=2){
                                Sash(j*5.74f,-3.79f,k,1.29f);
                                Sash(j*8.13f,-3.79f,k,1.29f);
                            }
                        }
                    }
                    Box(8.31f,1.51f,44.74f,45.23f,Zinc,41,0,-4.39f);
                    for(int j=-1;j<=1;j+=2){
                        Box(.48f,.54f,24.39f,45.21f,cream,35,j*3.9f,-5);
                        if(!far){
                            Box(.53f,.57f,24.74f,24.92f,Amber,5,j*3.9f,-5);
                            Box(.41f,.53f,24.43f,44.87f,cream,35,j*9.48f,-3.78f);
                        }
                    }
                });
                Block(.1f,.18f,7.49f,10.72f,45.19f,48.66f,0x64797a,3,4,6,1);
                Box(7.93f,11.08f,48.59f,49.06f,cream,35,.1f,.18f);
                for(int s=-1;s<=1;s+=2)At(.12f,.17f,s<0?0:180,()=>{
                    if(!far)for(int k=0;k<6;k++)for(int j=-1;j<=1;j+=2)Sash(j*1.68f,-9.82f,k,1.7f);
                    Box(7.92f,.14f,45.87f,46.01f,Iron,41,0,-9.72f);
                    Clear(V(3.95f,45.22f,-9.72f),V(-3.95f,45.22f,-9.72f),V(-3.95f,45.92f,-9.72f),V(3.95f,45.92f,-9.72f));
                    for(int j=-1;j<=1;j+=2){
                        Box(.13f,4.53f,45.87f,46.01f,Iron,41,j*3.88f,-7.49f);
                        Box(.14f,.15f,45.18f,46.01f,Iron,41,j*3.87f,-9.7f);
                    }
                    if(!far){
                        Box(6.94f,.45f,49,50.34f,Iron,41,0,-4.54f);
                        Letters("TORNI",0,49.71f,-4.81f,1,Amber,true);
                    }
                });
                Box(3.91f,4.09f,49,51.32f,stucco,35);
                Drum(12,1.67f,1.54f,51.27f,57.67f,cream,39);
                Drum(12,1.82f,1.79f,57.51f,58.11f,Iron,41);
                Drum(8,.46f,.19f,58,65.83f,Steel,41);
                Drum(6,.19f,.088f,65.81f,69.5f,Iron,41);
                if(!far)for(int i=0;i<4;i++)At(0,0,i*90,()=>{
                    Box(.28f,.33f,51.32f,57.51f,Zinc,41,0,-1.59f);
                    Box(.34f,.37f,56.67f,56.85f,Amber,5,0,-1.59f);
                    Beam(V(0,58.04f,-1.41f),V(0,62.6f,-.16f),.062f,Zinc,0,4);
                });
            }

            public void Student(){
                const int ochre=0xdec390,cornice=0xf0e3c1,patina=0x588277,rock=0xad977a;
                Box(38.1f,22.31f,-.59f,1.27f,rock,34,.21f,-6.8f);
                Box(37.91f,22.1f,1.22f,13.17f,ochre,35,.21f,-6.8f);
                Box(38.53f,22.64f,12.57f,13.43f,cornice,34,.21f,-6.8f);
                Hip(.21f,-6.8f,38.88f,22.95f,13.39f,17.33f,patina);
                // Three successively lower bays return towards Kaivopiha.
                // The grade-level court entrance has no ceremonial staircase.
                Box(17.01f,12.74f,-.48f,11.49f,ochre,35,.52f,10.34f);
                Hip(.52f,10.34f,17.72f,13.4f,11.47f,15.93f,patina);
                Box(21.12f,6.76f,-.35f,10.23f,ochre,35,-.13f,16.02f);
                Box(21.48f,7.09f,9.93f,10.34f,cornice,34,-.13f,16.02f);
                Hip(-.13f,16.02f,21.67f,7.28f,10.32f,12.49f,patina,.33f);
                Box(13.38f,5.24f,-.42f,9.65f,ochre,35,-.76f,21.24f);
                Hip(-.76f,21.24f,13.8f,5.62f,9.62f,11.77f,patina);
                void CourtWindow(float u,float w,float y,float h){
                    Panel(u,-.045f,w+.27f,y-.1f,y+h+.18f,0x998468,34);
                    Panel(u,-.083f,w,y,y+h,0x4d5d5f,3,2);
                    Box(w+.58f,.34f,y-.19f,y+.035f,cornice,34,u,-.09f);
                    if(far)return;
                    Box(w+.48f,.33f,y+h+.02f,y+h+.23f,cornice,34,u,-.06f);
                    Box(.086f,.13f,y,y+h,0x9b8062,35,u,-.085f);
                    Panel(u,-.136f,w,y+h*.71f,y+h*.71f+.073f,0xd5c8aa);
                }
                void CourtBand(float w,float transom,float head){
                    Box(w+.05f,.37f,-.09f,.84f,rock,34,0,.03f);
                    Box(w+.19f,.44f,transom-.24f,transom+.06f,cornice,34,0,-.05f);
                    Box(w+.29f,.46f,head-.35f,head,cornice,34,0,-.065f);
                    for(int i=-1;i<=1;i+=2)Box(.34f,.26f,.82f,head-.28f,cornice,34,(w*.5f-.27f)*i,.012f);
                }
                At(-.76f,23.86f,180,()=>{
                    CourtBand(13.38f,4.28f,9.45f);
                    Portal(0,-.02f,3.47f,.03f,3.61f,0x574d43);
                    Box(4.06f,.54f,3.58f,3.81f,patina,41,0,-.25f);
                    for(int j=-1;j<=1;j++){
                        float x=4.18f*j;
                        if(j!=0)CourtWindow(x,1.93f,1.17f,2.31f);
                        Arch(x,0,1.07f,4.91f,7.31f,1.08f,.25f,cornice,2);
                    }
                    if(!far)for(int j=-1;j<=1;j+=2){
                        Box(.19f,.29f,2.38f,3.04f,Iron,41,j*2.24f,-.11f);
                        Panel(j*2.24f,-.27f,.145f,2.48f,2.93f,Amber,5);
                    }
                });
                for(int s=-1;s<=1;s+=2){
                    At(.21f+s*13.89f,4.25f,180,()=>{
                        Box(10.08f,.54f,5.01f,5.31f,cornice,34,0,-.04f);
                        for(int i=-1;i<=1;i+=2){
                            CourtWindow(i*2.24f,2.12f,1.5f,3.02f);
                            Arch(i*2.24f,0,1.21f,5.96f,9.74f,1.42f,.27f,cornice,2);
                        }
                        if(!far)Box(.64f,.43f,1.16f,12.63f,cornice,34,0,-.09f);
                    });
                    At(.52f+s*8.505f,8.43f,90*s,()=>{
                        CourtBand(8.37f,4.81f,11.29f);
                        for(int i=-1;i<=1;i+=2){
                            CourtWindow(i*1.88f,1.84f,1.32f,2.71f);
                            CourtWindow(i*1.88f,1.94f,5.84f,3.87f);
                        }
                    });
                    At(-.13f+s*10.56f,16.02f,90*s,()=>{
                        CourtBand(6.76f,4.58f,9.98f);
                        for(int i=-1;i<=1;i+=2){
                            CourtWindow(i*1.36f,1.47f,1.32f,2.59f);
                            CourtWindow(i*1.36f,1.47f,5.32f,3.49f);
                        }
                    });
                    At(-.76f+s*6.69f,21.63f,90*s,()=>{
                        CourtBand(4.45f,4.27f,9.48f);
                        CourtWindow(0,1.7f,1.28f,2.2f);
                        CourtWindow(0,1.7f,5.24f,2.98f);
                    });
                    float u=s<0?-9.09f:8.22f;
                    At(u,19.4f,180,()=>{
                        CourtWindow(0,1.51f,1.32f,2.5f);
                        CourtWindow(0,1.56f,5.37f,3.47f);
                    });
                    if(!far){
                        Box(1.17f,1.41f,12.11f,15.66f,rock,34,.52f+s*6.47f,9.55f);
                        Box(1.42f,1.62f,15.55f,15.91f,patina,41,.52f+s*6.47f,9.55f);
                    }
                }
                Box(25.16f,7.91f,-.48f,13.84f,ochre,35,0,-17.34f);
                Box(25.84f,8.33f,13.42f,14.18f,cornice,34,0,-17.36f);
                Hip(0,-15.73f,26.26f,12.68f,14.13f,18.37f,patina);
                for(int s=-1;s<=1;s+=2){
                    At(.21f+s*18.97f,-6.79f,s*90,()=>{
                        Box(22.19f,.43f,5,5.28f,cornice,34,0,-.08f);
                        for(int j=-2;j<=2;j++){
                            Panel(4.11f*j,-.04f,2.22f,1.53f,4.52f,0x574b41,3,2);
                            Arch(j*4.11f,0,1.18f,5.92f,9.84f,1.29f,.27f,cornice,2);
                        }
                    });
                    Panel(15.78f*s,-17.92f,3.59f,1.51f,4.6f,0x574b41,3,2);
                    Arch(15.78f*s,-17.91f,1.37f,5.92f,9.88f,1.42f,.26f,cornice,2);
                    float x=9.72f*s;
                    Box(5.7f,.62f,.32f,1.32f,rock,34,x,-21.46f);
                    Arch(x,-21.32f,1.55f,1.6f,5.38f,1.82f,.32f,cornice,2);
                    Relief(x,1.58f,-21.91f,4.74f,cornice);
                    Box(3.74f,1.13f,1.29f,1.78f,cornice,34,x,-21.83f);
                    Panel(x,-21.34f,3.47f,7.72f,11.31f,0x79695c,3,2);
                    Box(5.67f,.42f,11.63f,11.92f,cornice,34,x,-21.37f);
                    Letters(s<0?"SPEI SVAE":"PATRIA DEDIT",x,12.59f,-21.44f,.414f,0x735a39);
                    for(int j=-1;j<=1;j+=2)Box(.53f,.78f,1.13f,13.43f,cornice,34,x+j*2.51f,-21.32f);
                }
                for(int i=0;i<6;i++)Box(14.22f,3.09f-.27f*i,-.21f,.992f*(i+1)/6,rock,34,0,-22.8f+.135f*i);
                for(int i=-1;i<=1;i++){
                    Portal(i*3.8f,-21.32f,2.78f,.94f,4.73f,0x674930,2);
                    Arch(i*3.8f,-21.33f,1.22f,5.87f,9.54f,1.31f,.29f,cornice,2);
                }
                Box(13.62f,1.61f,4.83f,5.19f,cornice,34,0,-21.89f);
                for(int j=0;j<4;j++){
                    float x=(j-1.5f)*3.8f;
                    Box(1.45f,1.52f,.89f,1.79f,rock,34,x,-22.46f);
                    Drum(10,.565f,.427f,1.72f,12.01f,cornice,35,x,-22.46f);
                    Box(1.48f,1.43f,11.95f,12.45f,cornice,34,x,-22.45f);
                    if(!far)for(int s=-1;s<=1;s+=2)Disc(x+s*.46f,11.98f,-23.21f,.24f,rock);
                }
                Box(14.34f,2.33f,12.41f,14.28f,cornice,34,0,-22.12f);
                Pediment(-23.22f,14.61f,14.32f,18.77f,cornice,ochre);
                if(!far){
                    for(int j=-7;j<=7;j++)Relief(j*.83f,12.62f,-23.39f,1.19f,rock);
                    Disc(0,16.14f,-23.28f,1.14f,cornice);
                    Disc(0,16.14f,-23.33f,.83f,0xab8856,41);
                    for(int j=-9;j<=9;j++)Box(.14f,.22f,5.19f,6.02f,cornice,34,j*.69f,-22.54f);
                    Box(12.87f,.31f,5.96f,6.19f,cornice,34,0,-22.55f);
                }
            }

            public void Oodi(){
                const int timber=0xbb834f,lightWood=0xd39b60,cloud=0xf1f0eb,window=0x8cabb3;
                // The south end follows the diagonal street, while the north
                // end is square. The terrace comes to its tip west of the hall.
                float Z(float t)=>-74.66f+149.35f*t;
                float EastZ(float t)=>-54.18f+128.87f*t;
                float Tip(float t){
                    float u=t<.382f?t/.382f:(1-t)/.618f;
                    return Mathf.Min(1,u*1.048f);
                }
                float Soffit(float t){
                    float k=Mathf.Min(1,Mathf.Abs(t-.459f)/.409f);
                    return 4.68f+7.27f*(1-k*k);
                }
                float Cornice(float t)=>21.55f+1.42f*Mathf.Cos(t*Pi*3.31f-.3f)+.48f*Mathf.Sin(t*Pi*5.77f);
                Vector3 West(float t,float y)=>V(-8.73f,y,Z(t));
                Vector3 East(float t,float y)=>V(22.49f,y,EastZ(t));
                Vector3 Roof(float t,float u)=>West(t,Cornice(t))*(1-u)+East(t,Cornice(t))*u;
                Vector3 Lobby(float t,float y)=>V(-9.43f+7.58f*Mathf.Sin(t*Pi),y,Z(t));
                Vector3 Outer(float t,float y)=>V(-9.45f-13.1f*Tip(t),y,Z(t));
                Vector3 Seat(float t,float y)=>V(-9.43f-6.83f*Tip(t),y,Z(t));
                Vector3 Lower(float t)=>Seat(t,Soffit(t));
                Vector3 Edge(float t)=>Outer(t,13.51f);
                int count=far?16:64;
                for(int i=0;i<count;i++){
                    float t=(float)i/count,q=(i+1f)/count;
                    int n=far?4:1;
                    // Recessed ground floor, timber soffit, folded face and
                    // roof terrace are continuous around the west elevation.
                    Wall(Lobby(t,-.48f),Lobby(q,-.48f),Lobby(q,Soffit(q)),Lobby(t,Soffit(t)),0x52717a,3,n,1,i*n);
                    var soffitA=Lobby(t,Soffit(t));var soffitB=Lobby(q,Soffit(q));
                    if(i==0)Tri(soffitA,soffitB,Lower(q),0x99643d,35);
                    else if(i==count-1)Tri(soffitA,soffitB,Lower(t),0x99643d,35);
                    else Quad(soffitA,soffitB,Lower(q),Lower(t),0x99643d,35);
                    int planks=far?1:15;
                    for(int j=0;j<planks;j++){
                        Vector3 Rib(float k,float u)=>Lower(k)*(1-u)+Edge(k)*u;
                        float a=(float)j/planks,b=(j+1f)/planks;
                        Quad(Rib(t,a),Rib(q,a),Rib(q,b),Rib(t,b),j%2==0?timber:0xc58b50,35);
                    }
                    Quad(Edge(t),Edge(q),Outer(q,13.89f),Outer(t,13.89f),lightWood,35);
                    Quad(Outer(t,13.89f),Outer(q,13.89f),West(q,13.89f),West(t,13.89f),0xc3ab87,35);
                    if(!far){
                        if(i>0 && i%4==0){
                            var outer=Lower(t);
                            var inner=Lobby(t,Soffit(t));
                            var lamp=(outer+inner)*.5f-Vector3.up*.094f;
                            Beam(lamp-Vector3.right*.46f,lamp+Vector3.right*.46f,.049f,Amber,5,4);
                        }
                        if(i>=12 && i<=42 && i%5==2){
                            float x=-12.72f,z=Z(t);
                            Box(.82f,4.08f,13.87f,14.24f,Zinc,41,x,z);
                            Box(1.07f,4.31f,14.22f,14.39f,lightWood,35,x,z);
                        }
                        Clear(Outer(t,13.89f),Outer(q,13.89f),Outer(q,14.92f),Outer(t,14.92f));
                        Beam(Outer(t,14.95f),Outer(q,14.95f),.054f,Zinc,0,4);
                        if(i%3==0)Beam(Outer(t,13.88f),Outer(t,14.94f),.042f,Zinc,0,4);
                        if(i>0 && i%4==0){
                            Beam(Lower(t),Lobby(t,Soffit(t)),.075f,0x8f5f3b,0,4);
                            Beam(Lobby(t,0),Lobby(t,Soffit(t)),.11f,Steel,0,4);
                        }
                    }
                    var aTop=West(t,Cornice(t)-.51f);var bTop=West(q,Cornice(q)-.51f);
                    var aEast=East(t,Cornice(t)-.51f);var bEast=East(q,Cornice(q)-.51f);
                    Wall(West(t,13.89f),West(q,13.89f),bTop,aTop,window,3,n,2,n*i);
                    Quad(aTop,bTop,West(q,Cornice(q)),West(t,Cornice(t)),cloud,42);
                    Wall(East(q,-.52f),East(t,-.52f),East(t,5.54f),East(q,5.54f),0x627680,3,n,1,i*n);
                    Quad(East(q,5.54f),East(t,5.54f),East(t,13.88f),East(q,13.88f),timber,35);
                    Wall(East(q,13.88f),East(t,13.88f),aEast,bEast,0x97b0b6,3,n,2,i*n);
                    Quad(bEast,aEast,East(t,Cornice(t)),East(q,Cornice(q)),cloud,42);
                    Quad(West(t,Cornice(t)),West(q,Cornice(q)),East(q,Cornice(q)),East(t,Cornice(t)),cloud,42);
                    if(!far){
                        Beam(West(t,13.89f),aTop,.064f,0xd4d7d4,0,4);
                        Beam(East(t,13.88f),aEast,.064f,0xd4d7d4,0,4);
                        if(i%5<3 && i>=5 && i<56){
                            var move=Vector3.right*.048f;
                            Wall(East(q,8.21f)+move,East(t,8.21f)+move,East(t,10.39f)+move,East(q,10.39f)+move,0x51626c,3,1,1,i);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    int t=s<0?0:1;
                    void End(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int style,int bays=1,int floors=1){
                        if(s<0)Wall(b,a,d,c,col,style,bays,floors);
                        else Wall(a,b,c,d,col,style,bays,floors);
                    }
                    float h=Soffit(t);
                    End(Lobby(t,-.48f),East(t,-.48f),East(t,h),Lobby(t,h),0x576975,3,15);
                    End(Lower(t),East(t,h),East(t,13.89f),Outer(t,13.89f),lightWood,35);
                    End(West(t,13.89f),East(t,13.89f),East(t,Cornice(t)-.51f),West(t,Cornice(t)-.51f),window,3,15,2);
                    End(West(t,Cornice(t)-.51f),East(t,Cornice(t)-.51f),East(t,Cornice(t)),West(t,Cornice(t)),cloud,42);
                    if(!far){
                        float turn=s<0?32.67f:180;
                        At(6.47f,s<0?-64.49f:74.71f,turn,()=>{
                            Portal(0,0,6.28f,.11f,4.43f,Iron,4);
                            Letters("OODI",0,9.31f,-.12f,1.77f,White);
                        });
                    }
                }
                // Drum curbs sit into the roof and follow its changing pitch.
                for(int i=0;i<11;i++)for(int j=0;j<3;j++){
                    float t=.055f+.085f*i+.019f*j;
                    float u=.184f+.307f*j+.046f*(i%2);
                    var p=Roof(t,u);
                    float y=Math.Min(23.95f,p.y+.62f);
                    int n=far?6:12;
                    Drum(n,1.63f,1.53f,p.y-.67f,y,0xc7cccc,42,p.x,p.z);
                    Drum(n,1.37f,1.32f,y-.03f,y+.05f,0x7996a2,41,p.x,p.z);
                }
                At(-2.12f,-2,-90,()=>{
                    Box(12.18f,1.22f,-.15f,4.65f,Iron,41);
                    for(int j=-1;j<=1;j++)Portal(j*3.93f,-.61f,3.69f,.03f,4.37f,0xb2b6b4);
                    Box(12.8f,2.15f,4.42f,4.82f,0xc3c6be,41,0,-.48f);
                    Letters("OODI",0,4.64f,-1.61f,.33f,Amber,true);
                });
            }

        }
    }
}
