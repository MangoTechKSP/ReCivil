using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Strengthening floor datums from Zhang et al., fig. 1(b). Each
        // occupied cylinder has a fixed diameter within its neighbourhood.
        static readonly float[] StDatum={0,33.45f,99,173.7f,239.4f,314.1f,393.3f,465.4f,542,561};
        static readonly int[] StRow={0,7,21,37,51,67,84,101,117,121};

        static float StTurn(float y)=>Mathf.Clamp(y,0,605)*(120f/560f);
        static float StScale(float y)=>Mathf.Pow(.5586f,(Mathf.Clamp(y,0,605)-45)/560);
        static float StAngle(int i,int n)=>i<=2?(i-1)*5f:5f+110f*(i-2)/(n-2);
        static Vector3 StRad(Vector3 p)=>V(p.x,0,p.z).normalized;
        static Vector3 StY(Vector3 p,float h)=>V(p.x,h,p.z);
        void StGain(int first,int gain){
            for(int i=first;i<m.V.Count;i++)m.SetLamp(i,(byte)gain);
        }
        void StLight(Vector3 a,Vector3 b,float r,int col,int gain){
            int first=m.V.Count;
            Beam(a,b,r,col,5,3);
            StGain(first,gain);
        }
        // A physical inner office cylinder carries the furniture and circuits.
        // The distant opaque batch has no glass pass. Project identical angular
        // bay addresses onto its simplified shell without rotating the rooms.
        void StOffices(int n,int zone,float lo,float hi,float radius,int firstRow,int rows,int tint){
            int style=zone==6 || zone==7?4:3;
            // The opaque distant batch has no second reflection. Compensate
            // for the missing light from the outer glazing in its base tint.
            if(far)tint=zone==0?0x6a9cb9:zone==8?0x76a6c1:zone>=6?0x6d96ae:0x7aa9c5;
            int bays=6*Mathf.RoundToInt(2*Mathf.PI*radius/(6*1.65f));
            int groups=far?(rows+3)/4:2;
            int count=far?3*n:72;
            int start=m.V.Count;
            float u=1.65f*bays;
            for(int j=0;j<groups;j++){
                int b=rows*j/groups,t=rows*(j+1)/groups;
                float y0=Mathf.Lerp(lo,hi,b/(float)rows),y1=Mathf.Lerp(lo,hi,t/(float)rows);
                var a=far?PuProfile(y0,n):Ring(count,radius,y0,Mathf.PI*.5f);
                var d=far?PuProfile(y1,n):Ring(count,radius,y1,Mathf.PI*.5f);
                for(int i=0;i<count;i++){
                    int k=(i+1)%count;
                    float U(int index,float y){
                        if(!far)return u*index/count;
                        return u*(120*(index/n)+StAngle(index%n,n)+StTurn(y))/360;
                    }
                    m.CurtainFace(World(a[i]),World(a[k]),World(d[k]),World(d[i]),tint,style,
                        U(i,y0),U(i+1,y0),U(i+1,y1),U(i,y1),3.9f*(firstRow+b),3.9f*(firstRow+t));
                }
            }
            int gain=zone==8?240:zone>=6?212:239;
            StGain(start,far?gain*4/5:gain);
        }
        // The outer curtain is divided into 138 lights per circuit. Two
        // panes share a chord and a continuous gasket chart at close range.
        void StGlass(Vector3[] a,Vector3[] b,int tint){
            float u=0;
            for(int i=0;i<a.Length;i++){
                int k=(i+1)%a.Length;
                if(glass!=null && !far)
                    glass.Face(World(a[i]),World(a[k]),World(b[k]),World(b[i]),tint,18,6,b[i].y-a[i].y,a[i].y,u);
                else Quad(a[i],a[k],b[k],b[i],tint,18);
                u+=6;
            }
        }
        // Close the top and soffit of every projecting transfer belt. No
        // disconnected tube floats in front of the outside glass.
        void StStep(Vector3[] a,Vector3[] b,int tint){
            for(int i=0;i<a.Length;i++){
                int k=(i+1)%a.Length;
                Quad(a[i],a[k],b[k],b[i],tint,41);
            }
        }
        void StTransfer(int n,float baseY,float deckY){
            var a=PuProfile(baseY,n);var b=PuProfile(baseY+.36f,n,.32f);
            var c=PuProfile(deckY-.37f,n,.32f);var d=PuProfile(deckY,n);
            StStep(a,b,PdDark);
            if(far)PdSkin(b,c,0x526a7b,18);
            else {
                var p=PuProfile(baseY+(deckY-baseY)*.31f,n,.32f);
                var q=PuProfile(deckY-(deckY-baseY)*.33f,n,.32f);
                PdSkin(b,p,0x597784,18);
                PdSkin(p,q,0x415b6d,40);
                PdSkin(q,c,0x688da4,18);
                for(int i=0;i<p.Length;i++)if(i%2==0){
                    var outA=StRad(p[i])*.09f;
                    Beam(p[i]+outA,q[i]+outA,.088f,0x748995,41,3);
                }
            }
            StStep(c,d,0xb4c6ca);
            PdRoof(d,0x89969a);
            if(!far){
                for(int i=0;i<a.Length;i++)m.Tri(World(Vector3.up*baseY),
                    World(a[(i+1)%a.Length]),World(a[i]),0x3d505d,41);
            }
        }
        // Suspended perimeter rings with radial struts and vertical hanger
        // pairs. Each of the three broad corners encloses a separate atrium.
        void StCourt(int n,float lo,float hi,float radius,int rows){
            var up=Vector3.up;
            var bottom=PuProfile(lo,n);
            float pitch=(hi-lo)/rows;
            for(int r=0;r<rows;r++){
                float y=lo+pitch*r,next=r+1==rows?hi:lo+pitch*(r+1);
                var top=PuProfile(next,n);
                if(!far){
                    var sill=PuProfile(y+.21f,n);
                    PdSkin(bottom,sill,0x829ba4,41);
                    StGlass(sill,top,0x85acbd);
                    if(r%3==0){
                        var end=PuProfile(Mathf.Min(hi,y+3*pitch),n);
                        for(int i=0;i<bottom.Length;i++){
                            // Recess vertical extrusions to keep the silhouette clean.
                            var a=bottom[i]-.085f*StRad(bottom[i]);
                            var b=end[i]-.085f*StRad(end[i]);
                            var x=Vector3.Cross(up,StRad(a))*.042f;
                            Quad(a-x,a+x,b+x,b-x,0x8fa2ab,41);
                        }
                    }
                    if(r%2==0){
                        for(int side=0;side<3;side++)for(int j=-3;j<=3;j++){
                            int i=(side*n+1+j*2+bottom.Length)%bottom.Length;
                            var p=bottom[i];var d=StRad(p);
                            var start=d*(radius-.03f)+up*(y+.09f);
                            var outer=p-.16f*d+up*.09f;
                            Beam(start,outer,.12f,0x657784,41,3);
                            if(j%2==0)Beam(start+up*.83f,outer,.068f,0x8295a0,41,3);
                        }
                    }
                }
                bottom=top;
            }
            var rim=PuProfile(lo+.1f,n,far?.05f:-.25f);
            var level=PuProfile(lo+.70f,n,far?.05f:-.25f);
            int s=m.V.Count;
            PdSkin(rim,level,0xffdb98,5);StGain(s,far?123:172);
            if(far)return;
            for(int side=0;side<3;side++){
                // Vertical hanger rods inside the atrium follow the fixed
                // support line between adjacent transfer floors.
                var roof=bottom;
                for(int j=-2;j<=2;j++){
                    int idx=(side*n+1+j*2+n*3)%(n*3);
                    var outer=rim[idx];var d=StRad(outer);
                    var upper=roof[idx]-.42f*StRad(roof[idx]);
                    var lower=outer-d*.37f;
                    Beam(lower,upper,.112f,0x93a7ac,41,4);
                    if(j%2==0)Beam(lower-.32f*d,upper-.32f*StRad(upper),.061f,0x708a94,41,3);
                    float space=(StY(outer,0)).magnitude-radius;
                    if(space<3.5f)continue;
                    var p=d*(radius+space*.48f);
                    float r=Mathf.Min(1.7f,space*.13f);
                    Drum(8,r,r+.05f,lo+.02f,lo+.58f,0xbdb5a0,41,p.x,p.z);
                    Drum(8,r*.87f,r*.87f,lo+.58f,lo+.63f,0x485e47,0,p.x,p.z);
                    Beam(p+up*(lo+.61f),p+up*(lo+2.45f),.1f,0x68543a,0,4);
                    Ball(p.x,lo+2.71f,p.z,r*.88f,1.34f,0x496947,0,4);
                    var post=p+Vector3.Cross(up,d)*1.94f;
                    Beam(post+up*lo,post+up*(lo+2.35f),.05f,0x586871,41,3);
                    StLight(post+up*(lo+2.25f),post+up*(lo+2.58f),.15f,0xffdea8,175);
                }
            }
        }
        void ShanghaiTower(){
            int n=far?10:23;
            StPodium(n);
            for(int zone=1;zone<=7;zone++){
                float baseY=StDatum[zone],lo=baseY+7.4f,hi=StDatum[zone+1];
                int rows=StRow[zone+1]-StRow[zone]-2;
                float radius=52.1f*.777f*StScale(hi)-1.33f;
                StTransfer(n,baseY,lo);
                StOffices(n,zone,lo,hi,radius,StRow[zone]+2,rows,zone>=6?0x61869b:0x668da4);
                StCourt(n,lo,hi,radius,rows);
            }
            StTransfer(n,542,546);
            StOffices(n,8,546,561,20.45f,StRow[8]+1,3,0x628aa1);
            StCourt(n,546,561,20.45f,3);
            StFold(n);
            PuCrown(n,PuProfile(561,n));
        }
        void StFold(int n){
            // The recessed mouth runs continuously from the lobby to the
            // collector. Wrap the metal over its outward shoulder.
            int j=2*n+1;
            for(int zone=0;zone<9;zone++){
                int steps=zone==0 || zone==8?2:far?4:10;
                for(int s=0;s<steps;s++){
                    float lo=Mathf.Lerp(StDatum[zone],StDatum[zone+1],s/(float)steps);
                    float hi=Mathf.Lerp(StDatum[zone],StDatum[zone+1],(s+1f)/steps);
                    var a=PuProfile(lo,n,.11f);var b=PuProfile(hi,n,.11f);
                    Quad(a[j],a[j+1],b[j+1],b[j],0x2c465b,41);
                    StLight(a[j+1],b[j+1],.21f,0xb4e3ff,125);
                    if(!far){
                        Beam(a[j],b[j],.17f,PdSilver,41,4);
                        Beam(a[j-1],b[j-1],.19f,PdSilver,41,4);
                    }
                }
            }
        }

        // The shopping wing is cropped to the mapped site. A wrapped corner
        // turns the champagne fascia down over the western end of the entrance.
        void StPodium(int n){
            var up=Vector3.up;
            var baseR=PuProfile(-4,n);
            var foot=PuProfile(.35f,n);
            PdSkin(baseR,foot,0x96a1a2,34);
            var lobby=PuProfile(8.8f,n);
            StGlass(foot,lobby,0x8aafb8);
            if(!far){
                Drum(48,31,31,.31f,8.8f,0x4d6271,18);
                PdRoof(foot,0xadaaa1);
                for(int i=0;i<foot.Length;i++){
                    Beam(foot[i],lobby[i],.096f,0xb3c2c5,41,4);
                    if(i%3!=0)continue;
                    var dir=StRad(foot[i]);
                    var p=dir*37.8f;
                    Drum(10,.67f,.61f,.35f,8.8f,0x9fa8ac,41,p.x,p.z);
                    StLight(p+up*7.95f,p+up*8.12f,.74f,0xffdb98,120);
                }
            }
            StOffices(n,0,8.8f,33.45f,38,2,5,0x58829a);
            if(!far){
                for(int i=0;i<5;i++){
                    var a=PuProfile(8.8f+4.93f*i,n);
                    var b=PuProfile(9.06f+4.93f*i,n);
                    PdSkin(a,b,PdSilver,41);
                    StGlass(b,PuProfile(8.8f+4.93f*(i+1),n),0x93b1be);
                }
            }
            // The visitor forecourt faces south. The glazed gallery crosses a
            // recessed porte-cochere with flared metal columns and warm soffit.
            int sections=far?10:32;
            Vector3 Edge(float t,float y,float setback){
                float v=t*2-1;
                return V(v*31.4f,y,-53.6f+2.8f*v*v+setback);
            }
            for(int j=0;j<sections;j++){
                float s=j/(float)sections,t=(j+1f)/sections;
                var a=Edge(s,7.9f,0);var b=Edge(t,7.9f,0);
                var l=Edge(s,7.9f,15);var r=Edge(t,7.9f,15);
                Quad(a,b,r,l,0x5c6467,41);
                Quad(b,a,a+up*.66f,b+up*.66f,0xb9b9ad,41);
                Quad(Edge(t,29.3f,0),Edge(s,29.3f,0),Edge(s,29.3f,15),Edge(t,29.3f,15),0x969998,41);
                StLight(b+up*.18f,a+up*.18f,.086f,0xf9dfac,150);
                float bottom=8.56f,top=28.97f;
                var st=Edge(s,bottom,.81f);var en=Edge(t,bottom,.81f);
                m.Face(World(en),World(st),World(StY(st,top)),World(StY(en,top)),
                    0x4a7287,3,36*1.65f/sections,3.9f*4,3.9f*134,(sections-1-j)*36*1.65f/sections);
                if(!far){
                    StGlassPanel(b+up*.66f,a+up*.66f,StY(a,top),StY(b,top));
                    Beam(a,StY(a,top),.064f,0x7293a0,41,4);
                    for(int k=1;k<4;k++){
                        float height=bottom+k*(top-bottom)/4;
                        var p=StY(a,height);var q=StY(b,height);
                        Quad(q,p,p+up*.13f,q+up*.13f,0x8499a4,41);
                    }
                    if(j%2==0)for(int i=0;i<3;i++){
                        var lamp=Edge(s,7.83f,2.17f+i*2.4f);
                        StLight(lamp,lamp+Vector3.right*.58f,.085f,0xffdead,172);
                    }
                }
                var capFront=Edge(s,top,-.24f);var capEnd=Edge(t,top,-.24f);
                Quad(capEnd,capFront,StY(capFront,29.41f),StY(capEnd,29.41f),0xc7ac72,41);
            }
            for(int sign=-1;sign<=1;sign+=2){
                float side=sign<0?0:1;
                var p=Edge(side,7.9f,0);var q=Edge(side,7.9f,15);
                Quad(p,q,StY(q,29.3f),StY(p,29.3f),0xb9b3a4,41);
            }
            // Planar ribs and a quarter-circle return around the end glazing.
            int nodes=far?6:18;
            Vector3 Turn(int k,float offset,float z){
                float angle=.5f*Mathf.PI*k/nodes;
                return V(-23.6f-(7.8f+offset)*Mathf.Cos(angle),21.55f+(7.8f+offset)*Mathf.Sin(angle),z);
            }
            for(int k=0;k<nodes;k++){
                Vector3 A(int j,float r)=>Turn(j,r,-52.32f);
                var a=A(k,0);var b=A(k+1,0);
                Quad(b,a,A(k,-1.25f),A(k+1,-1.25f),0xd0ae69,41);
                Quad(a,b,Turn(k+1,0,-39),Turn(k,0,-39),0xb79755,41);
                if(!far)Beam(a,Turn(k,0,-39),.062f,0x786541,41,3);
            }
            Box(1.24f,1.9f,8.04f,21.58f,0xc1a169,41,-30.78f,-51.45f);
            Box(22,1.1f,9.15f,27.88f,0xc5c3b7,34,19.1f,-52.12f);
            Box(14,.8f,13.1f,23.84f,0x405e75,18,18.6f,-52.87f);
            Box(55,3.7f,-.48f,7.91f,0x747b7e,41,0,-42.7f);
            for(int i=-2;i<=2;i++){
                float x=i*12;
                Drum(far?8:18,.92f,1.12f,.02f,7.91f,0x9da7a7,41,x,-49.43f);
                if(far)continue;
                Drum(18,1.19f,1.14f,0,.73f,0x5a5c5d,34,x,-49.43f);
                Drum(18,1.14f,1.18f,7.46f,7.86f,0xc7c8bd,41,x,-49.43f);
            }
            // Keep the four warm threshold recesses on both meshes.
            for(int i=-2;i<2;i++){
                float x=i*12+6;
                if(!far)Box(9.6f,.65f,.04f,6.62f,0x253945,18,x,-44.91f);
                int first=m.V.Count;
                Quad(V(x+4.54f,.32f,-45.25f),V(x-4.54f,.32f,-45.25f),
                    V(x-4.54f,6.44f,-45.25f),V(x+4.54f,6.44f,-45.25f),0xe3b578,5);
                StGain(first,57);
                if(far)continue;
                StLight(V(x+4.73f,4.39f,-45.34f),V(x-4.73f,4.39f,-45.34f),.078f,0xffdfa2,138);
                for(int j=-2;j<=2;j++){
                    var p=V(x+j*1.92f,.12f,-45.27f);
                    Beam(p,p+up*6.57f,.074f,PdSilver,41,4);
                }
                Drum(16,1.74f,1.74f,.04f,.15f,0x5f6e78,41,x,-46.05f);
                Drum(16,1.75f,1.75f,4.03f,4.31f,0xb4bbb7,41,x,-46.05f);
                var pivot=V(x,.15f,-46.05f);
                for(int j=0;j<4;j++){
                    var end=pivot+Polar(1.69f,0,.48f+j*Mathf.PI*.5f);
                    // Free-standing leaves must be visible from both sides
                    // with back-face culling. The two sheets never overdraw.
                    StGlassPanel(pivot,end,end+up*3.88f,pivot+up*3.88f);
                    StGlassPanel(end,pivot,pivot+up*3.88f,end+up*3.88f);
                    Beam(end,end+up*3.88f,.041f,PdSilver,41,4);
                }
                Beam(pivot,pivot+up*3.88f,.10f,PdSilver,41,5);
                StLight(V(x-4.8f,6.66f,-45.28f),V(x+4.8f,6.66f,-45.28f),.096f,0xffdeaa,136);
            }
            if(far)return;
            for(int i=-9;i<=9;i++){
                float x=i*2.9f;
                Drum(8,.157f,.134f,0,.94f,0x667176,41,x,-56.1f+Mathf.Abs(x)*.09f);
            }
        }
        void StGlassPanel(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
            if(glass!=null)glass.Face(World(a),World(b),World(c),World(d),0xa3c1cd,18);
            else Quad(a,b,c,d,0x6c8794,18);
        }

        // The flood ring grazes the rain collector. Carry its falloff on
        // the liner vertices so that site shutdown also darkens this wash.
        void StCollector(Vector3 a,Vector3 b,Vector3 u,Vector3 v,int k){
            int tiers=far?3:9;
            int Lux(float t)=>Mathf.RoundToInt(9+145*(1-t)*(1-t)*(1-t));
            for(int j=0;j<tiers;j++){
                float t=j/(float)tiers,w=(j+1f)/tiers;
                var p=Vector3.Lerp(a,u,t);var q=Vector3.Lerp(b,v,t);
                var r=Vector3.Lerp(a,u,w);var s=Vector3.Lerp(b,v,w);
                int idx=m.V.Count;
                Quad(q,p,r,s,0x82acbf,5);
                m.SetLamp(idx,(byte)Lux(t));m.SetLamp(idx+1,(byte)Lux(t));
                m.SetLamp(idx+2,(byte)Lux(w));m.SetLamp(idx+3,(byte)Lux(w));
                if(far)continue;
                var up=Vector3.up;
                var tube=up*.17f;
                Quad(q+tube,p+tube,p+up*.27f,q+up*.27f,0x435564,41);
                if(k%3==0 && j<4)Beam(p+tube,s+tube,.071f,0xa1b3b9,41,3);
            }
            if(!far){
                Beam(a+Vector3.up*.23f,u+Vector3.up*.17f,.095f,0x334b5a,41,3);
                if(k%3==0)StLight(a+Vector3.up*.49f,Vector3.Lerp(a,u,.092f)+Vector3.up*.35f,.105f,0xcdefff,181);
            }
        }
    }
}
