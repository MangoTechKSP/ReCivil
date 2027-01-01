using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] HelsinkiFaithSet={
            new HelsinkiSite("HELCathedral","Helsinki Cathedral",60.1703786,24.9521801,66.1f,58.5f,71f,3f),
            new HelsinkiSite("HELUspenski","Uspenski Cathedral",60.1684587,24.9599623,24f,24f,51f,4.09f),
            new HelsinkiSite("HELKallio","Kallio Church",60.1842532,24.9493467,26f,31f,64f,3.49f),
            new HelsinkiSite("HELStJohn","St John's Church",60.1618181,24.9449945,24.5f,34f,74.22f,124.82f),
            new HelsinkiSite("HELRock","Temppeliaukio Church",60.1730003,24.9251989,29f,32f,13.6f,20f),
            new HelsinkiSite("HELKamppi","Kamppi Chapel",60.1694418,24.9359225,17f,11.8f,11.5f,16.37f),
            new HelsinkiSite("HELOldChurch","Helsinki Old Church",60.1664118,24.9392851,24.5f,17f,27f,34.8f),
            new HelsinkiSite("HELGerman","German Church",60.1633143,24.9520216,10.6f,15f,42f,-86.5f),
        };

        bool BuildHelsinkiFaith(){
            var church=new HelsinkiWorship(m,origin,yaw,far,glass);
            switch(l.Id){
                case "HELCathedral":church.Cathedral();return true;
                case "HELUspenski":church.Uspenski();return true;
                case "HELKallio":church.Kallio();return true;
                case "HELStJohn":church.StJohn();return true;
                case "HELRock":church.Rock();return true;
                case "HELKamppi":church.Kamppi();return true;
                case "HELOldChurch":church.Old();return true;
                case "HELGerman":church.German();return true;
                default:return false;
            }
        }

        // Street elevations face local south. Places on the other arms use
        // the same coordinate convention, including the transparent batch.
        sealed class HelsinkiWorship:Form {
            readonly bool far;
            readonly Batch glass;
            const float Pi=Mathf.PI,Right=Pi/2;
            const int Brass=0xdaa849,Copper=0x547c72,Slate=0x485960,Iron=0x343d40,Granite=0x978e87;
            public HelsinkiWorship(Batch opaque,Vector3 p,float a,bool distant,Batch glazing):base(opaque,p,a){
                far=distant;glass=glazing;
            }
            void At(float x,float z,float angle,Action build){
                Vector3 p=origin;float a=yaw;
                origin=World(V(x,0,z));yaw+=angle;
                build();
                yaw=a;origin=p;
            }
            void Cycle(int count,Action<int> build,float start=0){
                for(int i=0;i<count;i++)At(0,0,start+i*(2*Pi/count),()=>build(i));
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,int tint,int style=0){
                m.Tri(World(a),World(b),World(c),tint,style);
            }
            void Sheet(float x,float z,float width,float lo,float hi,int tint,int style=0){
                float r=width*.5f;
                Quad(V(x+r,lo,z),V(x-r,lo,z),V(x-r,hi,z),V(x+r,hi,z),tint,style);
            }
            // A single 1.65 by 3.9 m curtain cell per window, trimmed just
            // inside its frame. The projecting outer sheet catches the sky.
            void Window(float x,float z,float w,float lo,float hi,int tint,int bays=1,bool clear=false){
                float r=w*.5f;
                Vector3 p=V(x+r,lo,z),q=V(x-r,lo,z),s=V(x-r,hi,z),t=V(x+r,hi,z);
                m.Face(World(p),World(q),World(s),World(t),tint,3,1.65f*bays-.09f,3.49f,.205f,.045f);
                if(!far && clear && glass!=null){
                    Vector3 a=V(0,0,-.035f);
                    glass.Face(World(p+a),World(q+a),World(s+a),World(t+a),0x91a8ad);
                }
            }
            void Steps(float x,float front,float back,float width,float lo,float hi,int n,int stone=Granite){
                if(far)n=Math.Max(2,n/4);
                float r=width*.5f,d=(back-front)/n,step=(hi-lo)/n;
                for(int k=0;k<n;k++){
                    float z=front+k*d,y=lo+k*step;
                    // Subdivide only the broad ceremonial flight. One span
                    // across 60 metres cannot carry the spill from the portico.
                    int panels=width>50?(far?4:8):1;
                    for(int j=0;j<panels;j++){
                        float a=x-r+width*j/panels,b=x-r+width*(j+1)/panels;
                        Sheet((a+b)*.5f,z,b-a,y,y+step,stone,34);
                        Quad(V(a,y+step,z),V(a,y+step,z+d),V(b,y+step,z+d),V(b,y+step,z),stone,34);
                    }
                    float top=y+step;
                    Quad(V(x+r,lo,z),V(x+r,top,z),V(x+r,top,z+d),V(x+r,lo,z+d),stone,34);
                    Quad(V(x-r,lo,z+d),V(x-r,top,z+d),V(x-r,top,z),V(x-r,lo,z),stone,34);
                }
            }
            void Cross(float x,float z,float top,float height,int tint=Brass,bool orthodox=false,float spin=0){
                float b=height*.064f,y=top-height*.32f;
                Box(b,b,top-height,top,tint,39,x,z,spin);
                Box(height*.58f,b*1.1f,y-b*.5f,y+b*.5f,tint,39,x,z,spin);
                if(!orthodox)return;
                Box(height*.34f,b*1.15f,y+2*b,y+2.8f*b,tint,39,x,z,spin);
                Beam(V(x-height*.2f,y-.22f*height,z),V(x+.2f*height,y-.36f*height,z),b*.56f,tint,39);
            }
            // The glazed head has a continuous curved stone surround. The
            // pointed arch is two circular arcs with offset centres.
            void Arch(float x,float z,float r,float lo,float spring,float rise,int trim,int tint,
                    bool point=false,float frame=.18f,bool clear=false,bool blind=false){
                int segments=far?4:point?10:12;
                if(blind)Sheet(x,z,r*2,lo,spring,tint);
                else Window(x,z,r*2,lo,spring,tint,1,clear);
                Vector3 Rim(int i,float inset,float dz){
                    float a=(float)i/segments;
                    if(!point)return V(x-(r+inset)*Mathf.Cos(a*Pi),spring+(rise+inset)*Mathf.Sin(a*Pi),z-dz);
                    float p=2*(a<=.5f?a:1-a)*Pi/3;
                    return V(x+(a<=.5f?-1:1)*(r+inset)*(2*Mathf.Cos(p)-1),spring+(rise+inset)*1.15470054f*Mathf.Sin(p),z-dz);
                }
                for(int j=0;j<segments;j++){
                    Tri(V(x,spring,z),Rim(j+1,0,0),Rim(j,0,0),tint);
                    if(!far || point)Quad(Rim(j,0,.05f),Rim(j+1,0,.05f),Rim(j+1,frame,.05f),Rim(j,frame,.05f),trim,34);
                }
                if(far)return;
                for(int sign=-1;sign<=1;sign+=2)
                    Box(frame,.19f,lo,spring,trim,34,x+sign*(r+frame*.5f),z+.04f);
                Box(r*2+frame*3,.29f,lo-.16f,lo,trim,34,x,z+.025f);
                if(blind)return;
                Sheet(x,z-.07f,.075f,lo,spring+rise,Iron);
                Sheet(x,z-.074f,r*2,spring-.05f,spring+.05f,Iron);
                for(int k=1;k<4;k++){
                    float y=lo+k*(spring-lo)*.25f;
                    Sheet(x,z-.075f,r*2,y-.026f,y+.026f,Iron);
                }
                if(!point)for(int k=2;k<12;k+=2)
                    Beam(V(x,spring,z-.064f),Rim(k,0,.064f),.034f,Iron,0,4);
            }
            void Door(float x,float z,float w,float lo,float hi,int wood,bool brass=true){
                Sheet(x,z,w,lo,hi,0x282827);
                if(far)return;
                for(int side=-1;side<=1;side+=2){
                    float center=x+side*w*.245f;
                    Sheet(center,z-.034f,w*.465f,lo+.04f,hi-.08f,wood);
                    for(int j=0;j<3;j++){
                        float y=lo+(hi-lo)*j/3;
                        Sheet(center,z-.055f,w*.35f,y+.18f,y+(hi-lo)/3-.14f,0x302e2c);
                        Sheet(center,z-.075f,w*.31f,y+.24f,y+(hi-lo)/3-.20f,wood);
                    }
                    if(brass)Beam(V(x+side*.13f,lo+1,z-.11f),V(x+side*.13f,lo+1.49f,z-.11f),.045f,Brass,39);
                }
            }
            void Roof(float w,float back,float front,float eave,float ridge,int metal,int end,int style=34){
                var a=V(-w/2,eave,front);var b=V(w/2,eave,front);var c=V(0,ridge,front);
                var dz=V(0,0,back-front);
                Tri(b,a,c,end,style);Tri(a+dz,b+dz,c+dz,end,style);
                Quad(a,a+dz,c+dz,c,metal,42);
                Quad(c,c+dz,b+dz,b,metal,42);
                if(!far){
                    Beam(c,c+dz,.126f,metal,42,6);
                    for(float z=front+.68f;z<back-.1f;z+=1.36f){
                        Vector3 s=V(0,.021f,z-front);
                        Beam(a+s,c+s,.029f,metal,42,4);
                        Beam(b+s,c+s,.029f,metal,42,4);
                    }
                }
            }

            // Cylindrical, stepped and curved roof profiles. An open ring
            // between successive courses leaves only one horizontal cap.
            void Spin(float x,float z,int n,int colour,int material,params float[] profile){
                var p=Ring(n,profile[1],profile[0],0,1,x,z);
                for(int j=2;j<profile.Length;j+=2){
                    var q=Ring(n,profile[j+1],profile[j],0,1,x,z);
                    Loft(p,q,colour,material,j+2==profile.Length);p=q;
                }
            }
            // Explicit radial derivatives let light run continuously over
            // the curved plaster. Profile corners retain their sharp breaks.
            void CathedralBand(Vector3[] p,Vector3[] q,Vector3[] lower,Vector3[] upper,int tint,int style){
                for(int i=0;i<p.Length;i++){
                    int j=(i+1)%p.Length,v=m.Normals.Count;
                    Quad(p[i],p[j],q[j],q[i],tint,style);
                    m.Normals[v]=lower[i];m.Normals[v+1]=lower[j];
                    m.Normals[v+2]=upper[j];m.Normals[v+3]=upper[i];
                }
            }
            Vector3[] CathedralNormals(int n,float horizontal,float vertical){
                var normals=new Vector3[n];
                float length=Mathf.Sqrt(horizontal*horizontal+vertical*vertical);
                for(int i=0;i<n;i++)normals[i]=Polar(horizontal/length,vertical/length,yaw-2*Pi*i/n);
                return normals;
            }
            void CathedralProfile(float x,float z,int n,int tint,int style,params float[] profile){
                var p=Ring(n,profile[1],profile[0],0,1,x,z);
                for(int k=2;k<profile.Length;k+=2){
                    var q=Ring(n,profile[k+1],profile[k],0,1,x,z);
                    var normal=CathedralNormals(n,profile[k]-profile[k-2],profile[k-1]-profile[k+1]);
                    CathedralBand(p,q,normal,normal,tint,style);
                    p=q;
                }
                Vector3 centre=V(x,profile[profile.Length-2],z);
                for(int i=0;i<n;i++)Tri(centre,p[i],p[(i+1)%n],tint,style);
            }
            void CathedralCap(float y,float r,float h,int sectors){
                if(far){Dome(0,0,y,r,h,Copper,sectors);return;}
                int n=sectors*3,levels=sectors==20?13:10;
                var p=Ring(n,r,y);
                var lower=CathedralNormals(n,1,0);
                for(int k=1;k<=levels;k++){
                    float a=1.45f*k/levels;
                    var q=Ring(n,r*Mathf.Cos(a),y+h*Mathf.Sin(a));
                    // Outward ellipsoid gradient at (r cos a, h sin a).
                    var upper=CathedralNormals(n,h*Mathf.Cos(a),r*Mathf.Sin(a));
                    CathedralBand(p,q,lower,upper,Copper,42);
                    // Standing seams are separate creases, not lighting
                    // discontinuities in the panels between them.
                    for(int i=0;i<n;i+=3){
                        float w=r*.0095f;
                        Vector3 t=Polar(w,0,-Right-2*Pi*i/n);
                        Vector3 u=Rotate(lower[i],-yaw)*w,v=Rotate(upper[i],-yaw)*w;
                        Quad(p[i]-t,p[i]+u,q[i]+v,q[i]-t,0x3b625b,42);
                        Quad(p[i]+u,p[i]+t,q[i]+t,q[i]+v,0x63897d,42);
                    }
                    p=q;lower=upper;
                }
                Vector3 crown=V(0,p[0].y,0);
                for(int i=0;i<n;i++)Tri(crown,p[i],p[(i+1)%n],Copper,42);
            }
            void Dial(float y,float z,float radius,int face,int hand){
                int n=far?16:48;
                Vector3 P(float a,float r,float f)=>V(r*radius*Mathf.Sin(a),y+r*radius*Mathf.Cos(a),z-f);
                for(int i=0;i<n;i++){
                    float a=2*Pi*i/n,b=2*Pi*(i+1)/n;
                    Tri(V(0,y,z),P(a,.92f,0),P(b,.92f,0),face);
                    Quad(P(a,.92f,0),P(a,1,.065f),P(b,1,.065f),P(b,.92f,0),hand,39);
                    if(far)continue;
                    // Recessed dial, raised gilded roll and a stepped case
                    // seated into the curved masonry behind the clock.
                    Quad(P(a,1,.065f),P(a,1.031f,.029f),P(b,1.031f,.029f),P(b,1,.065f),hand,39);
                    Quad(P(a,1.031f,.029f),P(a,1.053f,-.31f),P(b,1.053f,-.31f),P(b,1.031f,.029f),Iron,41);
                    if(i%4==0)continue;
                    Quad(P(a-.014f,.838f,.026f),P(a-.014f,.876f,.026f),P(a+.014f,.876f,.026f),P(a+.014f,.838f,.026f),hand,39);
                }
                if(far)return;
                for(int j=0;j<12;j++){
                    float a=j*Pi/6,w=j%3==0?.052f:.035f;
                    Quad(P(a-w,.697f,.032f),P(a-w,.866f,.032f),P(a+w,.866f,.032f),P(a+w,.697f,.032f),hand,39);
                }
                Beam(P(.77f,-.16f,.086f),P(.77f,.794f,.086f),radius*.041f,hand,39,6);
                Beam(P(-1.12f,-.12f,.113f),P(-1.12f,.598f,.113f),radius*.054f,hand,39,6);
                Beam(V(0,y,z-.01f),V(0,y,z-.175f),radius*.102f,hand,39,12);
                for(int j=0;j<12;j++)Tri(V(0,y,z-.177f),P(j*Pi/6,.102f,.175f),P((j+1)*Pi/6,.102f,.175f),hand,39);
            }
            void Dome(float x,float z,float y,float r,float h,int tint,int sectors){
                int n=far?sectors:sectors*2,levels=far?4:9;
                Vector3[] p=Ring(n,r,y,0,1,x,z);
                for(int k=1;k<=levels;k++){
                    float a=k*1.45f/levels;
                    var q=Ring(n,r*Mathf.Cos(a),y+h*Mathf.Sin(a),0,1,x,z);
                    Loft(p,q,tint,42,k==levels);
                    if(!far)for(int i=0;i<n;i+=2)Beam(p[i],q[i],r*.009f,0x395e56,42,4);
                    p=q;
                }
            }
            void Figure(float x,float z,float lo,int colour,int pose){
                Box(1.18f,1.04f,lo,lo+.36f,0xd3d1c9,34,x,z);
                if(far){
                    Drum(6,.54f,.23f,lo+.36f,lo+3.21f,colour,41,x,z);return;
                }
                Spin(x,z,8,colour,41,lo+.36f,.53f,lo+1.52f,.37f,lo+2.21f,.49f,lo+2.57f,.24f);
                Ball(x,lo+2.83f,z,.29f,.37f,colour,41,5);
                float side=pose%2==0?1:-1;
                Beam(V(x,lo+2.31f,z),V(x+side*.74f,lo+1.87f,z-.34f),.19f,colour,41);
                Beam(V(x,lo+2.34f,z),V(x-side*.6f,lo+1.91f,z-.2f),.22f,colour,41);
                Beam(V(x-side*.6f,lo+1.91f,z-.2f),V(x-side*.36f,lo+2.13f,z-.51f),.14f,colour,41);
                if(pose%3==1)Box(.53f,.18f,lo+1.63f,lo+2.21f,colour,41,x+side*.66f,z-.37f);
                else Beam(V(x+side*.74f,lo+.4f,z-.34f),V(x+side*.74f,lo+(pose%3==0?3.64f:2.63f),z-.34f),.06f,colour,41);
            }
            // The three-metre zinc apostles are seen against the sky.
            // Closed folds, bent sleeves and the individual attributes keep
            // the profiles legible even when the figures are only pixels high.
            void Apostle(float x,float z,float lo,int pose){
                const int Zinc=0x767f7c,Fold=0x646d6c,Edge=0x929b98;
                if(far){Figure(x,z,lo,Zinc,pose);return;}
                At(x,z,(pose%3-1)*-.21f,()=>{
                    Box(1.29f,1.14f,lo,lo+.29f,0xd3d1c9,34);
                    Box(1.14f,1.01f,lo+.29f,lo+.39f,0xbdbfb9,34);
                    float side=pose%2==0?1:-1;
                    Vector3 P(float u,float y,float d)=>V(side*u,lo+y,d);
                    Vector3[] Cloth(float radius,float y,float cx,float turn,float pleat){
                        var row=Ring(12,radius,lo+y,turn,.79f,side*cx,0);
                        for(int k=0;k<12;k+=2){
                            row[k].x*=1+pleat;row[k].z*=1+pleat;
                            row[k].y+=pleat*(k%4==0?1:-1);
                        }
                        return row;
                    }
                    var hem=Cloth(.46f,.55f,.02f,.12f,.081f);
                    var knee=Cloth(.36f,1.26f,.041f,.22f,.118f);
                    var waist=Cloth(.32f,1.86f,-.038f,.31f,.07f);
                    var shoulder=Cloth(.454f,2.51f,-.056f,.16f,.04f);
                    Loft(hem,knee,Zinc,41,false);Loft(knee,waist,Fold,41,false);
                    Loft(waist,shoulder,Zinc,41,false);
                    Loft(shoulder,Cloth(.19f,2.76f,-.04f,.22f,.018f),Edge,41);
                    for(int s=-1;s<=1;s+=2)
                        Box(.26f,.54f,lo+.39f,lo+.66f,Fold,41,s*.204f,s*.086f-.11f);
                    Ball(-.04f*side,lo+3.01f,-.086f,.229f,.314f,Zinc,41,5,.96f);
                    Beam(P(-.04f,2.96f,-.23f),P(-.04f,2.73f,-.26f),.118f,Fold,41,5);
                    Beam(P(-.34f,2.51f,-.2f),P(.28f,1.87f,-.22f),.105f,Edge,41);
                    var elbow=P(.55f,2.02f,-.21f);
                    float lift=pose%4==1?2.57f:pose%4==2?2.28f:1.87f;
                    var wrist=P(.77f,lift,-.44f);
                    Beam(P(.22f,2.48f,0),elbow,.193f,Zinc,41);
                    Beam(elbow,wrist,.132f,Edge,41);
                    Beam(P(-.37f,2.48f,0),P(-.61f,1.98f,-.18f),.181f,Zinc,41);
                    Beam(P(-.61f,1.98f,-.18f),P(-.22f,2.12f,-.43f),.132f,Edge,41);
                    if(pose==3 || pose==4 || pose==6 || pose==11)
                        Box(.49f,.165f,lo+1.87f,lo+2.41f,Fold,41,side*-.25f,-.46f);
                    if(pose==0){
                        for(int k=0;k<2;k++){
                            float u=.66f+.22f*k;
                            Beam(wrist,P(u,1.34f,-.46f),.048f,Edge,41);
                            Box(.19f,.095f,lo+1.34f,lo+1.47f,Zinc,41,side*u,-.46f);
                        }
                    }else if(pose==1){
                        Beam(P(.77f,1.81f,-.44f),wrist,.074f,Zinc,41);
                        Beam(P(.77f,1.81f,-.44f),P(.14f,1.81f,-.44f),.074f,Zinc,41);
                    }else if(pose==3){
                        Drum(6,.072f,.171f,lo+lift,lo+lift+.37f,Edge,41,.77f*side,-.44f);
                    }else if(pose==9){
                        Beam(P(.77f,.48f,-.44f),P(-.77f,2.71f,-.44f),.072f,Zinc,41);
                        Beam(P(-.77f,.48f,-.44f),P(.77f,2.71f,-.44f),.072f,Zinc,41);
                    }else{
                        float tip=pose==7 || pose>=10?3.59f:lift+.32f;
                        Beam(P(.77f,pose==4 || pose==5?1.64f:.46f,-.44f),P(.77f,tip,-.44f),pose==8?.104f:.057f,Zinc,41);
                        if(pose==6 || pose==11){
                            float y=pose==6?lift-.14f:tip-.44f;
                            Beam(P(.44f,y,-.44f),P(1.1f,y,-.44f),.067f,Zinc,41);
                        }
                        if(pose==10)Box(.4f,.127f,lo+tip-.52f,lo+tip-.08f,Edge,41,side*.94f,-.44f);
                        if(pose==2)Box(.29f,.124f,lo+.96f,lo+lift,Fold,41,side*.74f,-.44f);
                    }
                });
            }
            const int Chalk=0xedece4,Recess=0xd6d6d1;
            public void Cathedral(){
                // The south stair sets the local datum. The cathedral proper
                // is measured above its nine-metre raised granite terrace.
                Box(131.6f,82,-.32f,8.7f,Granite,34,0,2.5f);
                Box(132,82.34f,8.7f,9,0xc7bdb2,34,0,2.5f);
                Steps(0,-58.5f,-38.67f,60,0,9,52,0xa39690);
                for(int s=-1;s<=1;s+=2){
                    Box(35.7f,16.6f,-.32f,8.67f,0x95877f,34,s*48,-46.64f);
                    Box(35.95f,16.88f,8.67f,8.96f,0xb5a299,34,s*48,-46.64f);
                    Box(.88f,16.9f,8.96f,9.48f,0xab9f99,34,s*30.48f,-46.65f);
                    Box(35.6f,.61f,8.96f,9.72f,0xc0b3aa,34,s*48,-54.8f);
                    if(!far)for(int j=0;j<9;j++){
                        float x=s*(31.4f+2.84f*j);
                        Box(.59f,.74f,9.68f,10.82f,0xcabeb6,34,x,-54.8f);
                        Ball(x,10.99f,-54.8f,.23f,.27f,Granite,34,5);
                        if(j>0)Beam(V(x,10.51f,-54.8f),V(x-s*2.84f,10.51f,-54.8f),.06f,Iron);
                    }
                    At(s*60.7f,-46,0,()=>{
                        Box(9.65f,15.2f,8.92f,20.8f,Chalk,35);
                        Box(10,15.56f,20.8f,21.24f,Recess,35);
                        Roof(10.35f,8,-8,21.24f,24.08f,Copper,Chalk,35);
                        Box(10.5f,.5f,20.94f,21.31f,Chalk,35,0,-8.03f);
                        for(int j=-1;j<=1;j++){
                            Arch(j*2.64f,-7.65f,.87f,12,17.62f,1.4f,Recess,0x5e777c);
                            if(!far)Box(.49f,.44f,9,20.8f,Chalk,35,j*3.16f+1.57f,-7.59f);
                        }
                        for(int side=-1;side<=1;side+=2)At(side*4.83f,0,side*Right,()=>{
                            for(int j=-2;j<=2;j++)Arch(j*2.8f,-.04f,.83f,12,17.62f,1.4f,Recess,0x697b7c);
                        });
                        Cross(0,-7.5f,25.67f,1.65f);
                    });
                    if(!far)for(int j=0;j<3;j++){
                        float x=s*(33+j*9);
                        Arch(x,-54.99f,1.32f,.34f,3.35f,1.52f,0xb7aca0,Iron,false,.4f,false,true);
                        Door(x,-55.06f,2.57f,.2f,3.22f,0x4f524d);
                    }
                }

                // Broad paving bands continue the portico axes. The east
                // service court is reached across a set of inset pavers.
                Box(26,6.14f,8.98f,9.018f,0xbcb4ab,34,0,-35.71f);
                Box(26,10.53f,8.98f,9.018f,0xbcb4ab,34,0,37.97f);
                for(int s=-1;s<=1;s+=2){
                    Box(32.76f,13.94f,8.98f,9.018f,0xbcb4ab,34,s*49.18f);
                    Box(12.86f,36.98f,8.98f,9.035f,0xb9b1a7,34,s*47.57f,-22.51f);
                    for(int j=0;j<4;j++){
                        Lamp(s*31.93f,-35.91f+j*23.64f,9,4.16f);
                        Lamp(s*61,-31.91f+j*23.51f,9,4.16f);
                    }
                    if(!far)for(int j=0;j<9;j++){
                        float z=-36.5f+4.27f*j;
                        Box(12.9f,.13f,9.033f,9.055f,0x9f958b,34,s*47.57f,z);
                    }
                    Box(.68f,79.4f,8.93f,9.72f,0xb6aaa0,34,s*65.49f,3.38f);
                    Box(65.78f,.7f,8.98f,9.61f,0xb8ada4,34,s*32.91f,43.18f);
                    if(!far)for(int j=0;j<17;j++){
                        float z=-35+j*4.81f;
                        Box(.9f,.9f,9.71f,10.09f,0xd1c9be,34,s*65.49f,z);
                        Box(.91f,1.1f,0,8.67f,0xa5958b,34,s*65.58f,z);
                    }
                }
                Box(23.08f,23.08f,8.96f,35,Chalk,35);
                Box(23.7f,23.7f,34.72f,35.54f,Recess,35);
                Loft(Rect(23.9f,23.9f,35.54f),Rect(16,16,38.1f),Copper,42);
                Cycle(4,arm=>{
                    Box(22.9f,13.14f,9,28.35f,Chalk,35,0,-18.1f);
                    Box(23.4f,13.13f,9,11.19f,Recess,34,0,-18.11f);
                    Box(26.1f,8.55f,9,10.12f,0xd2cfca,34,0,-25.94f);
                    Steps(0,-32.72f,-30.2f,26,9,10.12f,7);
                    for(int j=0;j<6;j++){
                        float x=(j-2.5f)*4.15f;
                        Box(2.24f,2.27f,10.12f,10.73f,Chalk,35,x,-27.82f);
                        Drum(far?8:18,.99f,.82f,10.73f,24.5f,Chalk,35,x,-27.82f);
                        if(!far){
                            Spin(x,-27.82f,16,Recess,35,10.72f,1.11f,10.96f,1.14f,11.17f,.95f);
                            Spin(x,-27.82f,16,Recess,35,23.11f,.81f,23.52f,.96f,23.97f,1.13f,24.46f,1.08f);
                            for(int k=0;k<10;k++){
                                float a=k*Pi/5;
                                Vector3 o=V(x,0,-27.82f);
                                Beam(o+Polar(.89f,23.43f,a),o+Polar(1.11f,24.15f,a+.12f),.102f,Chalk,35,4);
                            }
                        }
                        Box(2.36f,2.38f,24.43f,24.96f,Chalk,35,x,-27.82f);
                        Box(1.45f,.47f,11.19f,24.95f,Recess,35,x,-24.67f);
                    }
                    Arch(0,-24.71f,1.88f,10.12f,16.67f,1.9f,Recess,0x4b534f,false,.31f,false,true);
                    Door(0,-24.82f,3.67f,10.12f,16.52f,0x494a42);
                    for(int s=-1;s<=1;s+=2){
                        for(int j=1;j<=2;j++)
                            Arch(s*j*4.15f,-24.72f,1.21f,13,20.51f,1.47f,Recess,0x677879,false,.17f,true);
                        At(s*11.45f,-20.65f,s*Right,()=>{
                            Arch(0,-.05f,1.3f,13,20.63f,1.51f,Recess,0x54696c,false,.23f,true);
                            if(!far)Box(1.28f,.44f,11.19f,24.99f,Recess,35,-s*2.64f,-.02f);
                        });
                    }
                    Box(24.31f,12.53f,24.96f,27.83f,Recess,35,0,-22.89f);
                    Box(25.3f,12.69f,27.83f,28.41f,Chalk,35,0,-22.94f);
                    Roof(25.26f,-11.52f,-29.34f,28.41f,32.94f,Copper,Chalk,35);
                    if(!far){
                        Box(25.1f,12.64f,25.47f,25.79f,Chalk,35,0,-22.94f);
                        for(int j=-19;j<=19;j++)
                            Box(.3f,.37f,27.42f,27.83f,Chalk,35,j*.619f,-29.2f);
                        Tri(V(11.33f,28.76f,-29.4f),V(-11.33f,28.76f,-29.4f),V(0,32.6f,-29.4f),Recess,35);
                        for(int s=-1;s<=1;s+=2)
                            Beam(V(s*12.59f,28.42f,-29.41f),V(0,32.97f,-29.41f),.245f,Chalk,35,6);
                        Tri(V(1.39f,29.5f,-29.45f),V(-1.39f,29.5f,-29.45f),V(0,31.39f,-29.45f),0xc1b38d,35);
                    }
                    for(int s=-1;s<=1;s++)
                        Apostle(s*11.22f,-28.68f,s==0?32.84f:28.72f,3*arm+s+1);
                    At(13.11f,-13.11f,0,()=>{
                        Box(8.55f,8.55f,9,29.86f,Chalk,35);
                        Box(8.84f,8.84f,10,11.17f,Recess,34);
                        Box(8.91f,8.91f,28.78f,29.94f,Recess,35);
                        for(int k=0;k<2;k++)At(0,0,k*Right,()=>{
                            Arch(0,-4.34f,1.24f,13,20.63f,1.51f,Recess,0x637679,false,.23f,true);
                            for(int j=-1;j<=1;j+=2)Box(1.14f,.41f,11.17f,24.9f,Recess,35,j*3.43f,-4.28f);
                        });
                        if(far){
                            Drum(16,4.05f,3.71f,29.91f,34.62f,Chalk,35);
                            Drum(16,3.91f,4.03f,34.62f,35.24f,Recess,35);
                            Drum(18,3.32f,3.23f,35.24f,38.9f,Copper,42);
                            Drum(12,.79f,.47f,43.18f,44.81f,Brass,39);
                        }else{
                            CathedralProfile(0,0,32,Chalk,35,29.91f,4.05f,30.29f,4.04f,30.45f,3.87f,34.62f,3.79f);
                            CathedralProfile(0,0,32,Recess,35,34.62f,3.91f,34.91f,3.96f,35.07f,4.11f,35.24f,4.11f);
                            Cycle(8,k=>Arch(0,-3.91f,.57f,30.85f,33,.75f,Recess,0x637378));
                            CathedralProfile(0,0,36,Copper,42,35.24f,3.61f,35.57f,3.32f,38.9f,3.22f);
                            Cycle(12,i=>Beam(V(0,35.5f,-3.33f),V(0,38.92f,-3.22f),.036f,0x3b625b,42,5));
                            CathedralProfile(0,0,20,Brass,39,43.09f,.89f,43.34f,.91f,43.5f,.63f,
                                             44.36f,.57f,44.56f,.66f,44.81f,.29f);
                        }
                        CathedralCap(38.9f,3.22f,4.36f,12);
                        Cross(0,0,46.86f,2.17f,Brass,false,arm*Right);
                    });
                });
                if(far){
                    Spin(0,0,16,Chalk,35,37.9f,7.84f,39.9f,7.83f,40.43f,7.09f,50.53f,7.09f,51.63f,8.1f);
                    Spin(0,0,16,Recess,35,51.6f,8.22f,52.5f,8.36f,52.68f,7.69f,55.99f,7.69f);
                    Spin(0,0,16,Brass,39,64.35f,2.36f,64.96f,2.13f,65.52f,1.21f,67.5f,1.24f,68.4f,.55f);
                }else{
                    CathedralProfile(0,0,60,Chalk,35,37.9f,7.84f,39.71f,7.83f,39.93f,7.99f,40.18f,7.99f,
                                     40.43f,7.09f,50.53f,7.09f,51.4f,7.86f,51.63f,8.1f);
                    CathedralProfile(0,0,60,Recess,35,51.6f,8.22f,51.97f,8.24f,52.19f,8.49f,52.42f,8.49f,
                                     52.6f,7.83f,52.71f,7.69f,55.76f,7.69f,55.88f,7.79f,55.96f,7.79f);
                    CathedralProfile(0,0,32,Brass,39,64.35f,2.36f,64.63f,2.37f,64.97f,1.91f,
                                     65.37f,1.28f,67.38f,1.24f,67.56f,1.37f,67.87f,1.22f,68.4f,.55f);
                    Cycle(8,i=>{
                        Arch(0,-1.28f,.26f,65.71f,66.86f,.31f,Brass,0x695139,false,.08f,false,true);
                        CathedralProfile(.45f,-1.18f,8,Brass,39,65.42f,.09f,67.39f,.11f);
                    });
                }
                Cycle(10,i=>{
                    if(far)Drum(7,.64f,.53f,40.4f,50.98f,Chalk,35,0,-7.21f);
                    else{
                        CathedralProfile(0,-7.21f,14,Chalk,35,40.12f,.72f,40.49f,.69f,40.69f,.6f,50.22f,.5f,
                                         50.39f,.63f,50.68f,.71f,50.79f,.78f,50.98f,.78f);
                        Box(1.5f,1.44f,50.96f,51.23f,Recess,35,0,-7.21f);
                    }
                    At(0,0,Pi/10,()=>Arch(0,-7.11f,1.08f,41.63f,48.12f,1.31f,Recess,0x597072,false,.21f,true));
                });
                Cycle(4,i=>Dial(54.24f,-7.77f,1.44f,0x303b3e,Brass));
                CathedralCap(55.96f,7.67f,8.86f,20);
                Cross(0,0,71,2.83f);
            }

            void Lamp(float x,float z,float lo,float height=3.57f){
                if(far)return;
                float y=lo+height;
                Drum(7,.21f,.11f,lo,lo+.42f,Iron,41,x,z);
                Drum(7,.083f,.061f,lo+.41f,y-.56f,Iron,41,x,z);
                Drum(6,.22f,.32f,y-.57f,y-.15f,0xffd29d,5,x,z);
                Drum(6,.39f,.046f,y-.15f,y+.08f,Iron,41,x,z);
            }
            void Onion(float x,float z,float y,float w,float h,float turn=0){
                int n=far?8:w>1.3f?24:12;
                Spin(x,z,n,Brass,39,y,w*.64f,y+h*.14f,w*.89f,y+h*.29f,w,y+h*.47f,w*.93f,
                     y+h*.63f,w*.65f,y+h*.82f,w*.22f,y+h,w*.075f);
                Cross(x,z,y+h*1.49f,h*.55f,Brass,true,turn);
            }
            public void Uspenski(){
                const int Brick=0x9c4e3e,Edge=0xbe7258,Shade=0x753b30,Green=0x51796e;
                // Outcrop cut down for the forecourt. The belfry is on the
                // south axis, the three apses to the east and porch west.
                var baseRing=Ring(32,23.73f,-.43f);
                var cut=Ring(32,22.92f,3.79f);
                var level=Ring(32,22.46f,4.29f);
                for(int j=0;j<32;j++){
                    float rough=.976f+.023f*Mathf.Sin(j*7.1f);
                    baseRing[j].x=Mathf.Max(-18.51f,baseRing[j].x*rough);
                    cut[j].x=Mathf.Max(-18.37f,cut[j].x*rough);
                    level[j].x=Mathf.Max(-18.32f,level[j].x*rough);
                    // Preserve the service lane around the east face.
                    baseRing[j].x=Mathf.Min(baseRing[j].x,20.44f+.22f*baseRing[j].z);
                    cut[j].x=Mathf.Min(cut[j].x,20.23f+.22f*cut[j].z);
                    level[j].x=Mathf.Min(level[j].x,20.08f+.22f*level[j].z);
                    cut[j].y+=.32f*Mathf.Sin(j*7.3f);
                }
                for(int j=0;j<32;j++){
                    int k=(j+1)%32;
                    int rock=j%3==0?0x7d7070:0x8f7e79;
                    Tri(baseRing[j],baseRing[k],cut[j],rock,38);
                    Tri(cut[j],baseRing[k],cut[k],rock,38);
                    Tri(cut[j],cut[k],level[j],0x9b8c87,38);
                    Tri(level[j],cut[k],level[k],0x978780,38);
                    Tri(V(0,4.29f,0),level[j],level[k],0xa59b95,34);
                }
                Box(31.9f,21.84f,-.26f,4.31f,0xb1a097,34,-2.36f,11.18f);
                Box(10.23f,14.27f,-.26f,4.34f,Granite,34,-3,-16.61f);
                Steps(-20.74f,-13.6f,6.4f,4.64f,0,4.5f,25);
                if(!far)for(int i=0;i<=10;i++){
                    float z=-13.6f+i*2,y=i*.45f;
                    Beam(V(-23,y,z),V(-23,y+1.15f,z),.048f,Iron,41);
                    if(i>0)Beam(V(-23,y+.7f,z-2),V(-23,y+1.15f,z),.054f,Iron,41);
                }
                Box(7.14f,3.85f,-.1f,4.5f,Granite,34,-19.6f,8.27f);
                At(-2.57f,7.32f,0,()=>{
                    Box(25.3f,25.3f,4.27f,6.06f,0x958279,34);
                    Box(24.89f,24.89f,6.06f,18.76f,Brick,37);
                    Box(25.1f,25.1f,18.73f,19.27f,Edge,37);
                    Loft(Rect(25.44f,25.44f,19.27f),Rect(14.53f,14.53f,23.46f),Green,42);
                    Box(14.9f,14.9f,19.91f,26.67f,Brick,37);
                    Cycle(4,side=>{
                        Box(14.77f,6.02f,4.32f,22.4f,Brick,37,0,-10.09f);
                        Box(15.12f,6.28f,4.28f,6.22f,0x91807b,34,0,-10.09f);
                        Box(15.19f,6.18f,21.82f,22.63f,Edge,37,0,-10.09f);
                        Roof(15.26f,-7.39f,-13.34f,22.63f,25.74f,Green,Brick,37);
                        for(int s=-1;s<=1;s+=2){
                            At(s*6.74f,-12.98f,0,()=>{
                                Box(2.36f,2.44f,4.32f,20,Shade,37);
                                Box(2.63f,2.55f,6.17f,18.23f,Brick,37);
                                Box(2.94f,2.88f,18.23f,18.72f,Edge,37);
                                Box(2.67f,2.67f,20,20.47f,Edge,37);
                                Loft(Rect(2.95f,2.95f,20.47f),Rect(.96f,.96f,25.06f),Green,42);
                                Drum(8,.47f,.44f,25.06f,25.97f,Brick,37);
                                Onion(0,0,25.9f,.55f,1.25f,side*Right);
                                if(!far){
                                    Arch(0,-1.35f,.49f,15,16.91f,.82f,Edge,Shade,true,.12f,false,true);
                                    for(int k=-1;k<=1;k++)
                                        Box(.26f,.27f,7.14f,13.91f,Edge,37,k*.76f,-1.32f);
                                }
                            });
                            if(side!=1)Arch(s*3.41f,-13.18f,1.03f,10.47f,17.7f,1.28f,Edge,0x536369,false,.28f,true);
                            if(!far && side!=1){
                                Box(.58f,.33f,7.21f,20.86f,Edge,37,s*2.03f,-13.17f);
                                for(int k=0;k<6;k++)Box(.46f,.31f,20.97f,21.81f,Shade,37,s*(.57f+.82f*k),-13.15f);
                            }
                        }
                        if(!far){
                            for(int sign=-1;sign<=1;sign+=2){
                                Beam(V(sign*7.57f,22.63f,-13.38f),V(0,25.77f,-13.38f),.15f,Edge,37);
                                Box(1.2f,.55f,6.13f,18.87f,Shade,37,sign*11.12f,-12.38f);
                                Box(1.36f,.66f,17.04f,17.42f,Edge,37,sign*11.12f,-12.38f);
                                Box(1.41f,.69f,8.71f,9.11f,Edge,37,sign*11.12f,-12.38f);
                                if(side!=1)Arch(sign*9.38f,-12.53f,.66f,9.76f,15.17f,1.17f,Edge,0x505f63,false,.18f);
                            }
                            Arch(0,-13.41f,.71f,22.96f,23.57f,.92f,Edge,Shade,true,.16f,false,true);
                        }
                        if(side!=1){
                            Arch(0,-13.19f,1.46f,11.12f,18.41f,1.72f,Edge,0x597078,false,.32f,true);
                            if(side==3){
                                Box(4.52f,2.32f,4.24f,10.37f,Brick,37,0,-14.14f);
                                Roof(4.93f,-12.95f,-15.67f,10.37f,12.62f,Green,Brick,37);
                                Arch(0,-15.37f,1.38f,5.02f,8.39f,1.31f,Edge,Iron,false,.42f,false,true);
                                Door(0,-15.49f,2.67f,5.02f,8.39f,0x564235);
                                Steps(0,-16.75f,-15.3f,3.85f,4.45f,5.02f,4);
                            }
                        }
                        Drum(12,1.26f,1.37f,23.47f,26.02f,Brick,37,0,-11.23f);
                        Drum(12,1.51f,1.45f,26.02f,26.38f,Edge,37,0,-11.23f);
                        Spin(0,-11.23f,12,Green,42,26.38f,1.74f,27.23f,1.43f,28.86f,.83f);
                        Onion(0,-11.23f,28.73f,1.02f,2.04f,side*Right);
                        if(!far)for(int j=-3;j<=3;j++)
                            Arch(j*1.91f,-7.52f,.62f,24.81f,25.51f,.73f,Edge,Shade,true,.16f,false,true);
                    });
                    for(int s=-1;s<=1;s++){
                        float r=s==0?5.23f:3.11f,x=s==0?14:12.77f,z=s*8.35f,y=s==0?18.36f:12.64f;
                        Drum(16,r,r,4.28f,y,Brick,37,x,z);
                        Drum(16,r+.21f,r+.25f,y,y+.59f,Edge,37,x,z);
                        Dome(x,z,y+.59f,r+.27f,r*.53f,Green,10);
                        At(x,z,0,()=>{
                            for(int j=-1;j<=1;j++)At(0,0,Right+j*(s==0?.72f:.8f),()=>{
                                Arch(0,-r-.05f,r*.143f,7.28f,y-2.57f,r*.18f,Edge,0x4d626a);
                            });
                        });
                    }
                    Drum(16,6.51f,6.43f,26.51f,30.61f,Brick,37);
                    Drum(16,6.81f,6.91f,30.59f,31.18f,Edge,37);
                    Cycle(16,j=>{
                        Arch(0,-6.5f,.71f,27.13f,29.32f,.94f,Edge,0x4e6266,true,.16f);
                        if(!far)Box(.32f,.47f,27,30.57f,Edge,37,1.25f,-6.31f);
                    });
                    Spin(0,0,16,Green,42,31.14f,7.15f,32.12f,6.12f,40.47f,2.31f,42.37f,1.92f);
                    if(!far)Cycle(16,j=>Beam(V(0,32.12f,-6.13f),V(0,40.47f,-2.32f),.087f,0x385d55,42));
                    Drum(16,2.12f,2.06f,42.32f,44.1f,Brick,37);
                    Drum(16,2.21f,2.02f,44.1f,44.295f,Brass,39);
                    Onion(0,0,44.295f,2.36f,4.5f);
                });
                At(-3,-18.67f,0,()=>{
                    Box(5.2f,10.98f,4.32f,11.12f,Brick,37,0,8.29f);
                    Roof(5.63f,13.83f,2.73f,11.12f,13.1f,Green,Brick,37);
                    Box(6.19f,6.24f,4.32f,14.74f,Brick,37);
                    Box(6.47f,6.49f,14.74f,15.21f,Edge,37);
                    Cycle(4,j=>{
                        Arch(0,-3.19f,1.13f,5.34f,8.18f,1.3f,Edge,Shade,false,.32f,false,true);
                        Arch(0,-3.2f,.84f,10.94f,12.77f,1.1f,Edge,0x5d6261);
                        if(j==0)Door(0,-3.27f,2.17f,5.34f,8.18f,0x483129);
                        if(j==1 || j==3)for(int k=0;k<3;k++)
                            Arch((j==1?1:-1)*(4.55f+k*2.68f),-2.63f,.64f,6.26f,9.16f,.94f,Edge,0x586970);
                    });
                    Steps(0,-5,-3.1f,3.41f,4.34f,5.34f,6);
                    Spin(0,0,8,Green,42,15.21f,3.72f,16.52f,2.15f);
                    Drum(8,2.21f,2.21f,16.52f,20.74f,Brick,37);
                    Cycle(8,j=>Arch(0,-2.09f,.54f,17.19f,19.47f,.72f,Edge,Iron,true,.13f,false,true),Pi/8);
                    Drum(8,2.53f,.89f,20.74f,24.58f,Green,42);
                    Onion(0,0,24.56f,1.21f,2.23f);
                });
                Lamp(-19.9f,6.53f,4.48f);Lamp(-18.42f,10.06f,4.48f);
            }

            public void Kallio(){
                const int Gray=0xa8a198,DarkGray=0x857f78,Fine=0xbab4ab,Roofing=0x55857e;
                // Sonck's rounded south apse projects past the tower. Side
                // portals sit at the two ends of the broad transverse wing.
                Box(29.24f,41.08f,-.3f,.63f,DarkGray,34,.31f,1.63f);
                Box(49.41f,13,-.32f,1.11f,DarkGray,34,.32f,-12.59f);
                Box(16.12f,34.3f,-.22f,23.73f,Gray,34,0,8.75f);
                Roof(16.65f,26.21f,-8.42f,23.73f,30.29f,Roofing,Gray);
                Box(11.18f,4.3f,-.21f,9.22f,Gray,34,0,27.83f);
                Loft(Rect(11.55f,4.53f,9.22f,0,27.83f),Rect(9,1.1f,10.67f,0,26.48f),Roofing,42);
                At(0,25.96f,Pi,()=>{
                    for(int j=-2;j<=2;j++)Arch(2.25f*j,-.04f,.77f,12.19f,20.11f,1.04f,Fine,0x57636a,false,.14f,true);
                    for(int j=-2;j<=2;j++)Window(1.98f*j,-4.07f,1.04f,3,7.2f,0x54636d);
                });
                for(int side=-1;side<=1;side+=2){
                    At(side*8.18f,7.88f,side*Right,()=>{
                        Box(28.47f,6.38f,.58f,12.56f,Gray,34,0,-3.03f);
                        Box(28.9f,6.51f,.61f,2.58f,DarkGray,34,0,-3.03f);
                        Loft(Rect(28.82f,6.91f,12.56f,0,-3.07f),Rect(27.97f,.4f,16.41f,0,0),Roofing,42);
                        for(int j=-2;j<=2;j++){
                            float x=j*5.34f;
                            Arch(x,-6.29f,1.21f,4.15f,10.16f,1.42f,Fine,0x506064,false,.35f,true);
                            for(int t=-1;t<=1;t+=2)Window(x+t*.74f,.045f,1.1f,17.24f,22.16f,0x4a636a);
                            if(!far){
                                Box(3.54f,.42f,3.57f,3.92f,Fine,34,x,-6.24f);
                                Box(3.62f,.31f,16.71f,17.14f,Fine,34,x,.13f);
                            }
                        }
                        for(int j=-3;j<=2;j++){
                            float x=(j+.5f)*5.34f;
                            Loft(Rect(1.49f,1.52f,.6f,x,-6.13f),Rect(1.21f,.82f,12.77f,x,-6.13f),DarkGray,34);
                            Box(1.31f,.89f,12.77f,13.06f,Fine,34,x,-6.13f);
                        }
                    });
                    float wing=side*14.93f+.31f;
                    Box(18.86f,12.24f,1,16.32f,Gray,34,wing,-12.52f);
                    Box(19.09f,12.46f,1,3.53f,DarkGray,34,wing,-12.52f);
                    Loft(Rect(19.23f,12.62f,16.32f,wing,-12.52f),Rect(14.7f,5.4f,20.53f,wing-side*.91f,-12.52f),Roofing,42);
                    for(int j=0;j<3;j++){
                        float cx=side*(8.72f+j*3.01f)+.31f;
                        Arch(cx,-18.71f,.92f,5.25f,12.61f,1.42f,Fine,0x526165,false,.32f,true);
                        if(!far)Box(.66f,.34f,3.54f,15.9f,DarkGray,34,cx+side*1.5f,-18.67f);
                    }
                    At(.31f+side*20.74f,-18.65f,0,()=>{
                        Box(6.5f,3.3f,.1f,11.5f,DarkGray,34);
                        Box(6.82f,3.69f,11.5f,11.95f,Fine,34);
                        if(!far)for(int j=-2;j<=2;j++){
                            Box(.55f,.25f,12.84f,15.64f,DarkGray,34,j*1.17f,-.05f);
                            Sheet(j*1.17f,-.19f,.31f,13.01f,15.49f,0x776e68,34);
                        }
                        Arch(0,-1.71f,1.91f,1.34f,5.42f,2.01f,Fine,0x4a4541,false,.6f,false,true);
                        Door(0,-1.78f,3.52f,1.34f,5.32f,0x715440);
                        Steps(0,-4.72f,-1.66f,6.4f,0,1.34f,8);
                        for(int j=-1;j<=1;j++)Window(j*1.39f,-1.71f,.72f,8.49f,10.33f,0x61767d);
                        Lamp(-2.82f,-2.14f,1.15f,3.07f);Lamp(2.82f,-2.14f,1.15f,3.07f);
                        At(0,6.31f,side*Right,()=>{
                            for(int j=-1;j<=1;j++)Arch(j*3,-3.68f,.88f,5.23f,12.68f,1.51f,Fine,0x536467);
                        });
                    });
                }
                At(.28f,-13.48f,0,()=>{
                    Box(11.88f,10.68f,1,51.47f,Gray,34);
                    At(0,-6.7f,0,()=>{
                        Drum(16,6.1f,5.91f,-.24f,4.22f,DarkGray,34);
                        Drum(16,5.91f,5.77f,4.22f,23.59f,Gray,34);
                        Drum(16,6.04f,6.08f,23.59f,24.33f,Fine,34);
                        Drum(16,6.18f,.89f,24.33f,30.83f,Roofing,42);
                        for(int i=-3;i<=3;i++)At(0,0,i*Pi/8,()=>{
                            Arch(0,-5.91f,.62f,8.43f,19.33f,1.08f,DarkGray,0x495d64,false,.176f,true);
                            if(!far){
                                Box(1.04f,.31f,5.1f,6.43f,Fine,34,0,-5.85f);
                                Sheet(0,-5.87f,.91f,21.19f,22.72f,DarkGray,34);
                            }
                        });
                    });
                    Cycle(4,j=>{
                        float edge=(j%2==0?5.34f:5.94f),span=(j%2==0?5.94f:5.34f);
                        for(int sign=-1;sign<=1;sign+=2){
                            float x=sign*(span-.85f);
                            Loft(Rect(2.37f,1.47f,17,x,-edge+.09f),Rect(1.49f,.91f,51.47f,x,-edge+.09f),DarkGray,34);
                            if(!far)Box(1.55f,1.15f,48.77f,50.68f,Fine,34,x,-edge);
                        }
                        for(int k=-1;k<=1;k++){
                            Arch(k*2.15f,-edge-.07f,.66f,39.81f,47.41f,.96f,DarkGray,0x383a37,false,.26f,false,true);
                            if(!far)for(int l=0;l<12;l++)Sheet(k*2.15f,-edge-.13f,1.28f,40.12f+l*.58f,40.3f+l*.58f,0x665e50);
                            Sheet(k*2.15f,-edge-.09f,.76f,49.12f,50.49f,DarkGray,34);
                        }
                        if(!far){
                            Box(.51f,.32f,31.21f,37.8f,Fine,34,0,-edge);
                            Box(3.71f,.36f,35.1f,35.74f,Fine,34,0,-edge);
                            for(int k=-3;k<=3;k++)Box(.6f,.44f,38.45f,39.06f,DarkGray,34,k*1.13f,-edge);
                        }
                    });
                    Box(12.33f,11.25f,51.47f,52.06f,DarkGray,34);
                    Loft(Rect(12.21f,11.14f,52.06f),Rect(9.32f,8.41f,54.8f),Roofing,42);
                    Box(9.28f,8.37f,54.79f,56.24f,Fine,34);
                    Drum(16,4.54f,4.54f,56.24f,57.16f,Roofing,42,0,0,.9f);
                    Dome(0,0,57.16f,4.53f,4.22f,Roofing,12);
                    Drum(8,.69f,.37f,61.23f,61.93f,Brass,39);
                    Cross(0,0,64,2.21f);
                });
            }

            void Rose(float y,float z,float radius,int tracery,int count){
                Vector3 P(float t,float r,float lift)=>V(r*radius*Mathf.Sin(t),y+r*radius*Mathf.Cos(t),z-lift);
                int n=far?count:count*4;
                for(int k=0;k<n;k++){
                    float p=k*2*Pi/n,q=(k+1)*2*Pi/n;
                    Tri(V(0,y,z),P(p,.91f,0),P(q,.91f,0),k%4<2?0x405b6d:0x633f4b);
                    Quad(P(p,.91f,0),P(p,1.03f,.09f),P(q,1.03f,.09f),P(q,.91f,0),tracery,34);
                    if(!far)Quad(P(p,.18f,.055f),P(p,.227f,.062f),P(q,.227f,.062f),P(q,.18f,.055f),tracery);
                }
                if(far)return;
                for(int k=0;k<count;k++){
                    float p=k*2*Pi/count,q=Pi/count;
                    Beam(P(p,.21f,.064f),P(p,.61f,.064f),radius*.024f,tracery,34,4);
                    for(int s=-1;s<=1;s+=2)Beam(P(p,.61f,.064f),P(p+s*q,.93f,.064f),radius*.021f,tracery,34,4);
                }
            }
            void Pinnacle(float x,float z,float y,float r,float h,int body,int metal){
                Box(r*1.44f,r*1.44f,y,y+.38f*h,body,37,x,z);
                Box(r*1.73f,r*1.73f,y+.38f*h,y+.46f*h,body,37,x,z);
                Loft(Rect(r*1.83f,r*1.83f,y+.46f*h,x,z),Rect(.096f,.096f,y+h,x,z),metal,42);
                if(!far)Drum(6,.086f,.041f,y+h,y+h+.37f,Brass,39,x,z);
            }
            void PointDoor(float x,float z,float w,float lo,float hi,int trim,int body){
                float r=w*.5f;
                Arch(x,z,r,lo,hi,r*1.62f,trim,0x483837,true,.28f,false,true);
                Door(x,z-.08f,w*.97f,lo,hi,0x623c30);
                if(far)return;
                for(int side=-1;side<=1;side+=2){
                    Drum(8,.17f,.17f,lo,hi,body,37,x+side*(r+.4f),z-.05f);
                    Drum(8,.23f,.27f,hi-.3f,hi,trim,34,x+side*(r+.4f),z-.05f);
                    Beam(V(x+side*(r+.65f),hi+.22f,z-.17f),V(x,hi+r*1.62f+.85f,z-.17f),.14f,trim,34);
                }
                Rose(hi+r*.46f,z-.12f,r*.36f,trim,6);
            }
            public void StJohn(){
                const int Brick=0x9c493b,Trim=0xc77453,Dusk=0x6f3632,Roofing=0x47796e,Tan=0xc79975;
                // North-east entry. Both aisles step down below the nave
                // and turn the semicircle of the ambulatory separately.
                Box(29,46,-.28f,1.64f,Granite,34,-.8f,-5);
                Box(28.72f,35,1.6f,12.96f,Brick,37,-.8f,-6);
                Box(13.27f,46.13f,1.58f,20.95f,Brick,37,-.8f,-4.94f);
                At(-.8f,0,0,()=>Roof(13.86f,18.2f,-28.35f,20.95f,29.56f,Roofing,Brick,37));
                At(-.8f,18.02f,0,()=>{
                    Drum(16,14.51f,14.51f,-.17f,1.62f,Granite,34);
                    Drum(16,14.23f,14.23f,1.62f,12.72f,Brick,37);
                    Drum(16,14.65f,6.43f,12.72f,16.54f,Roofing,42);
                    Drum(16,6.62f,6.62f,16.52f,20.93f,Brick,37);
                    Drum(16,6.97f,.2f,20.93f,29.53f,Roofing,42);
                    for(int i=-3;i<=3;i++)At(0,0,Pi+i*Pi/8,()=>{
                        Arch(0,-14.29f,1.46f,3,9.11f,2.27f,Trim,0x4c646a,true,.32f,true);
                        Arch(0,-6.68f,.71f,17,19.11f,1.19f,Tan,0x5c767e,true);
                        At(0,0,Pi/16,()=>{
                            Box(1.23f,1.75f,.8f,11.81f,Brick,37,0,-14.19f);
                            Box(1.34f,1.83f,7.43f,7.69f,Trim,37,0,-14.19f);
                            Pinnacle(0,-14.19f,11.8f,.73f,4.17f,Trim,Roofing);
                        });
                    });
                    Cross(0,0,31.15f,2.12f);
                });
                for(int side=-1;side<=1;side+=2){
                    At(-.8f,0,side*Right,()=>{
                        float p=side*-8.33f;
                        Loft(Rect(22.91f,8.42f,12.96f,p,-10.44f),Rect(22.91f,.44f,16.58f,p,-6.54f),Roofing,42);
                        for(int k=0;k<4;k++){
                            float x=side*(-16.2f+k*5.27f);
                            Arch(x,-14.43f,1.56f,3.55f,9.43f,2.38f,Trim,0x465c6b,true,.36f,true);
                            for(int s=-1;s<=1;s+=2)
                                Arch(x+s*.84f,-6.71f,.61f,17.12f,19.37f,.93f,Trim,0x455c6a,true,.14f);
                            if(!far){
                                Rose(10.04f,-14.54f,.57f,Tan,6);
                                for(int s=-1;s<=1;s+=2)Sheet(x+s*.72f,-14.54f,.095f,3.59f,9.59f,Trim);
                            }
                        }
                        for(int k=0;k<5;k++){
                            float x=side*(-18.87f+k*5.27f);
                            Box(1.12f,1.41f,1.61f,12.37f,Brick,37,x,-14.46f);
                            Box(1.27f,1.63f,4.53f,4.93f,Tan,34,x,-14.46f);
                            Box(1.27f,1.57f,9.2f,9.53f,Trim,37,x,-14.46f);
                            Pinnacle(x,-14.46f,12.37f,.69f,4.16f,Brick,Roofing);
                        }
                    });
                    At(-.8f,8.71f,side*Right,()=>{
                        float front=side==1?-23.31f:-22.06f;
                        Box(12.97f,16.45f,-.21f,1.61f,Granite,34,0,front+8.15f);
                        Box(12.62f,16.51f,1.61f,21.03f,Brick,37,0,front+8.25f);
                        Roof(13.43f,-.15f,front-.25f,21.03f,29.55f,Roofing,Brick,37);
                        Rose(17.28f,front-.16f,3.21f,Tan,12);
                        PointDoor(0,front-.12f,3.1f,1.61f,5.54f,Trim,Brick);
                        Steps(0,front-.95f,front,5.46f,.08f,1.61f,6);
                        for(int s=-1;s<=1;s+=2){
                            Arch(s*3.83f,front-.13f,.77f,4.12f,10.39f,1.49f,Trim,0x4d5963,true,.26f);
                            Box(1.36f,1.12f,.3f,20.43f,Dusk,37,s*5.82f,front+.03f);
                            Pinnacle(s*5.82f,front,20.43f,.81f,6.74f,Trim,Roofing);
                            At(s*6.34f,front+4.18f,s*Right,()=>{
                                for(int j=-1;j<=1;j++)Arch(j*2.18f,-.04f,.59f,5.32f,15.61f,1.31f,Trim,0x495c67,true,.17f,true);
                                if(!far)Box(7.66f,.38f,17.81f,18.18f,Trim,37,0,0);
                            });
                            if(!far)Beam(V(s*6.72f,21.03f,front-.34f),V(0,29.64f,front-.34f),.21f,Tan,34);
                        }
                        for(int k=-1;k<=1;k++)Arch(k*1.49f,front-.33f,.42f,22.07f,24.16f-Math.Abs(k)*.59f,.86f,Trim,Iron,true,.15f,false,true);
                        Cross(0,front-.11f,31.02f,1.8f);
                    });
                }

                At(-.8f,0,0,()=>{
                    Steps(0,-33.37f,-27.92f,26.17f,0,1.64f,11);
                    for(int i=-1;i<=1;i++)PointDoor(i*3.89f,-28.13f,2.43f,1.64f,5.91f,Trim,Brick);
                    Box(13.61f,.69f,8.97f,9.41f,Tan,34,0,-28.02f);
                    Rose(15.43f,-28.2f,4.1f,Tan,12);
                    for(int j=-3;j<=3;j++)
                        Arch(j*1.48f,-28.42f,.42f,21.43f,25.97f-Math.Abs(j)*1.24f,.87f,Trim,Iron,true,.18f,false,true);
                    for(int s=-1;s<=1;s+=2){
                        if(!far)Beam(V(s*6.93f,20.98f,-28.46f),V(0,29.63f,-28.46f),.22f,Tan,34);
                        Lamp(s*5.76f,-29.11f,1.31f,4.48f);
                        At(s*9.85f,-22.7f,0,()=>{
                            Box(9.72f,10.92f,.1f,2.08f,Granite,34);
                            Box(9.47f,10.61f,2.08f,25.29f,Brick,37);
                            Box(9.83f,10.86f,10.87f,11.34f,Trim,37);
                            Box(9.88f,10.97f,24.67f,25.46f,Tan,34);
                            Box(8.25f,8.25f,25.46f,36.5f,Brick,37);
                            Box(8.67f,8.67f,35.36f,36.14f,Trim,37);
                            Cycle(4,j=>{
                                float z=(j%2==0?-5.37f:-4.79f);
                                if(j==0)PointDoor(0,z,2.94f,1.64f,6.09f,Trim,Brick);
                                if(j!=2)Arch(0,z,1.76f,12.84f,18.35f,3.06f,Trim,0x425866,true,.41f,true);
                                for(int t=-1;t<=1;t+=2){
                                    Arch(t*1.36f,-4.18f,.91f,26.56f,32.46f,1.57f,Trim,Iron,true,.23f,false,true);
                                    if(!far)for(int k=0;k<9;k++)Sheet(t*1.36f,-4.25f,1.77f,26.84f+k*.6f,27.01f+k*.6f,0x78524a);
                                }
                                Box(1.21f,1.43f,1.72f,24.71f,Dusk,37,4.09f,-4.71f);
                                Pinnacle(4.09f,-4.71f,24.71f,.83f,7.03f,Trim,Roofing);
                                Pinnacle(3.53f,-3.53f,35.52f,.77f,6.04f,Brick,Roofing);
                                if(!far)for(int k=-3;k<=3;k++)Box(.51f,.4f,34.96f,35.63f,Tan,34,k*1.06f,-4.16f);
                            });
                            Spin(0,0,8,Roofing,42,36.5f,4.54f,39.7f,3.93f,70.66f,.23f);
                            if(!far)Cycle(8,j=>{
                                Beam(V(0,39.64f,-3.94f),V(0,70.67f,-.24f),.06f,0x325951,42);
                                Pinnacle(0,-3.79f,36.53f,.58f,5.65f,Brick,Roofing);
                            });
                            Drum(8,.3f,.19f,70.65f,71.48f,Brass,39);
                            Cross(0,0,74.22f,2.82f);
                        });
                    }
                    Cross(0,-28,31.91f,2.67f);
                    if(!far){
                        Box(1.44f,1.37f,1.33f,2.04f,Granite,34,7.4f,-29.23f);
                        Figure(7.4f,-29.23f,2.04f,0x465751,1);
                    }
                });
            }

            public void Rock(){
                const int Patina=0x6a9589,Flashing=0x456e69,Concrete=0xc0bbb1;
                // Two uninterrupted systems meet at the eaves. The handmade
                // stone ring varies in section, the copper cap stays round.
                int n=far?36:180;
                float Hill(float a)=>6.96f+1.01f*Mathf.Sin(a*2+.38f)+.49f*Mathf.Cos(5*a+.56f);
                float Rim(float a)=>18.62f+1.32f*Mathf.Cos(2*a-.8f)+.54f*Mathf.Sin(3*a);
                Vector3 Edge(float a)=>Polar(Rim(a),Hill(a),a);
                Vector3 Cap(float a)=>Polar(12.08f,10.93f,a);
                for(int i=0;i<n;i++){
                    float a=-Right-i*2*Pi/n,b=-Right-(i+1)*2*Pi/n;
                    var p=Edge(a);var q=Edge(b);var r=Cap(b);var s=Cap(a);
                    if(glass!=null && !far)glass.Face(World(p),World(q),World(r),World(s),0x91aaab);
                    else m.Face(World(p),World(q),World(r),World(s),0x465963,3,far?8.25f:1.65f,3.62f,.14f);
                    if(!far){
                        var u=V(0,-.21f,0);
                        m.Face(World(p+u),World(q+u),World(r+u),World(s+u),0x515458,3,1.52f,3.67f,.12f,.07f);
                        Beam(p+V(0,-.067f,0),s,.074f,Concrete,43,4);
                        Beam(p,q,.078f,Flashing,42,4);
                    }
                }
                for(int k=0;k<7;k++){
                    float a=k*.213f,b=(k+1)*.213f;
                    var p=Ring(n,12.12f*Mathf.Cos(a),10.89f+2.68f*Mathf.Sin(a));
                    var q=Ring(n,12.12f*Mathf.Cos(b),10.89f+2.68f*Mathf.Sin(b));
                    Loft(p,q,k%2==0?Patina:0x719c90,42,k==6);
                    if(!far)for(int j=0;j<n;j+=2)Beam(p[j],q[j],.026f,Flashing,42,4);
                }
                Drum(far?12:36,1.01f,.76f,13.55f,13.6f,Flashing,42);
                // The north shoulder is higher than the entry cut. Split
                // stone facets explicitly to preserve sharp granite edges.
                int segments=far?36:72;
                Vector3 RockPoint(int j,int band){
                    float a=-Right-j*2*Pi/segments;
                    float ridge=Hill(a),r=Rim(a);
                    float noise=Mathf.Sin(11*a+.34f*band)+.65f*Mathf.Cos(17*a+band);
                    float breadth=1.45f+1.05f*Mathf.Sin(4*a-.43f);
                    if(band==0)return Polar(26.1f+.95f*noise+.48f*breadth,-.24f,a);
                    if(band==1)return Polar(24.22f+.71f*noise+.24f*breadth,ridge*.4f+.54f*noise,a);
                    if(band==2)return Polar(r+2.02f+.37f*noise,ridge*.78f+.32f*noise,a);
                    if(band==3)return Polar(r+1.46f+.14f*noise,ridge-.29f+.18f*noise,a);
                    return Edge(a);
                }
                for(int i=0;i<segments;i++){
                    bool slot=i<segments/18 || i>=segments-segments/18;
                    for(int j=slot?2:0;j<4;j++){
                        var a=RockPoint(i,j);var b=RockPoint(i+1,j);
                        var c=RockPoint(i+1,j+1);var d=RockPoint(i,j+1);
                        int shade=(i*3+j*5)%7;
                        int stone=shade<2?0x8e7f78:shade<4?0x9a8983:0xa79791;
                        Tri(a,b,d,stone,38);Tri(d,b,c,shade==3?0xb6a69c:stone,38);
                    }
                    if(far)continue;
                    // Broken courses on the dry-laid parapet, staggered at
                    // the sector boundaries and keyed into the outcrop.
                    for(int k=0;k<3;k++){
                        float a=-Right-(i+(k==1?.49f:0))*2*Pi/segments;
                        float r=Rim(a)+1.38f,y=Hill(a)-1.56f+.57f*k;
                        var p=Polar(r,y,a);
                        float w=r*2*Pi/segments;
                        int tint=(i+k)%5==0?0x785f59:(i+k)%3==0?0xab9587:0x957f75;
                        Loft(Rect(w,1.21f,y,p.x,p.z,a+Right),Rect(w*.94f,1.02f,y+.62f+.11f*Mathf.Sin(i+k),p.x,p.z,a+Right),tint,38);
                    }
                }
                // Flat concrete tunnel mouth with recessed double door and
                // deep side returns. The copper front sits below the rock.
                Box(13.74f,12.56f,-.18f,.16f,0x9f9490,34,0,-25.49f);
                Box(14.31f,6.51f,.12f,4.25f,0x464844,43,0,-20.21f);
                Box(14.62f,10.48f,3.97f,4.6f,Concrete,43,0,-22.46f);
                Box(14.76f,.33f,4.14f,4.82f,Flashing,42,0,-27.64f);
                Box(13.62f,5.02f,4.57f,5.61f,0x98817b,38,0,-20.68f);
                for(int s=-1;s<=1;s+=2){
                    var a=Rect(4.96f,8.1f,-.14f,s*8.76f,-21.72f);
                    var b=Rect(3.23f,6.87f,3.93f,s*7.51f,-20.72f);
                    Loft(a,b,0x89756f,38);
                }
                for(int side=-1;side<=1;side+=2){
                    Loft(Rect(2.55f,11.21f,.12f,side*6.45f,-23.36f),Rect(2.17f,9.7f,4.21f,side*6.55f,-22.67f),0x8e7e78,38);
                    Window(side*3.73f,-23.51f,2.81f,.27f,3.76f,0x646f73,2,true);
                    if(!far){
                        Box(1.72f,3.34f,.15f,.53f,Granite,34,side*5.87f,-30.05f);
                        Box(1.74f,3.36f,.53f,.68f,Flashing,42,side*5.87f,-30.05f);
                        Box(2.11f,.23f,3.91f,4.01f,0xffd6a2,5,side*3.72f,-25.21f);
                    }
                }
                Door(0,-23.57f,4.3f,.19f,3.54f,0x745743);
                Cross(0,-27.84f,4.79f,.59f);
            }

            public void Kamppi(){
                // The west nose pinches inward below the rim. Each ring
                // follows an interpolated, asymmetric plan of the spruce shell.
                Vector3[] guide={
                    V(1.82f,0,6.62f),V(6.14f,0,5.49f),V(9.03f,0,3.13f),
                    V(9.77f,0,-.73f),V(8.1f,0,-4.87f),V(4.04f,0,-6.58f),
                    V(-.36f,0,-6.37f),V(-5.42f,0,-4.11f),V(-9.19f,0,-.98f),
                    V(-9.78f,0,2.05f),V(-8.36f,0,4.71f),V(-3.28f,0,6.46f)
                };
                int per=far?2:6,n=guide.Length*per;
                var interpolated=new Vector3[n];
                for(int i=0;i<n;i++){
                    int j=i/per;float f=(float)(i%per)/per;
                    Vector3 a=guide[(j+11)%12],b=guide[j],c=guide[(j+1)%12],d=guide[(j+2)%12];
                    interpolated[i]=.5f*(2*b+f*((c-a)+f*((2*a-5*b+4*c-d)+f*(3*(b-c)+d-a))));
                }
                Vector3[] Course(float y,float inset=0){
                    var v=new Vector3[n];
                    float t=1-Mathf.Max(0,y)/11.5f;
                    for(int i=0;i<n;i++){
                        Vector3 p=interpolated[i];
                        v[i]=V(p.x*(1-.136f*t*t-inset)-.5f*t,y,p.z*(1-.179f*t*t-inset)+.17f*t);
                    }
                    return v;
                }
                Loft(Course(-.18f,.021f),Course(.31f,.021f),0x575853,43);
                int boards=far?7:84;
                var last=Course(.31f);
                int[] warm={0xdba164,0xd69858,0xd59a60,0xc88b52,0xd09251,0xd49758,0xdd9f5d,0xd29a60};
                for(int k=0;k<boards;k++){
                    float y=.31f+11.01f*(k+1)/boards;
                    var next=Course(far?y:y-.014f);
                    Loft(last,next,warm[(k+3*k/5+2*k/9)%8],0,false);
                    if(far)last=next;
                    else{
                        last=Course(y,.002f);
                        Loft(next,last,0x835434,0,false);
                    }
                }
                var rim=Course(11.5f,-.002f);
                Loft(last,rim,0x584c44,41,false);
                var reveal=Course(11.5f,.057f);
                Loft(rim,reveal,0x776755,41,false);
                var inner=Course(11.28f,.094f);
                Loft(reveal,inner,0x47535a,42,false);
                var centre=Course(11.31f,.192f);
                if(!far && glass!=null){
                    var under=Course(11.18f,.216f);
                    var lower=Course(11.14f,.072f);
                    for(int i=0;i<n;i++){
                        int k=(i+1)%n;
                        m.Face(World(lower[i]),World(lower[k]),World(under[k]),World(under[i]),0x4c5d65,3,1.55f,3.7f,.1f,.05f);
                        glass.Face(World(inner[i]),World(inner[k]),World(centre[k]),World(centre[i]),0x8ea5aa);
                        Beam(inner[i],centre[i],.039f,0x6d716f,41,4);
                    }
                }else for(int i=0;i<n;i++){
                    int k=(i+1)%n;
                    m.Face(World(inner[i]),World(inner[k]),World(centre[k]),World(centre[i]),0x62767b,3,1.55f,3.7f,.1f,.05f);
                }
                Loft(centre,Course(11.41f,.197f),0x6b6c66,42);
                // The low lobby and charcoal marker wall are distinct from
                // the timber vessel. The cross faces Narinkka Square.
                Box(11.07f,12.84f,-.16f,.14f,Granite,34,-10.96f,-1.54f);
                Box(5.41f,11.94f,.13f,3.43f,0x535453,43,-13.64f,-1.97f);
                Box(7.21f,4.68f,.11f,3.41f,0x65584b,43,-8.56f,-5.58f);
                Box(11.74f,5.06f,3.41f,3.68f,0x414545,41,-10.63f,-5.62f);
                Box(6.04f,8.68f,3.43f,3.67f,0x585d5b,42,-13.47f,1.04f);
                At(-13.64f,4.07f,Pi,()=>{
                    Window(0,0,4.98f,.22f,3.31f,0x626d70,3,true);
                    if(!far){
                        for(int k=-1;k<=1;k++)Box(.068f,.21f,.2f,3.43f,Iron,41,k*1.62f,0);
                        for(int k=-1;k<=1;k+=2)Beam(V(k*.27f,.93f,-.16f),V(k*.27f,1.73f,-.16f),.027f,Brass,39);
                        Box(4.32f,.13f,3.29f,3.39f,0xffdeb0,5,0,-.18f);
                    }
                });
                Box(.41f,8.99f,.1f,3.68f,0x373d3e,43,-10.88f,.92f);
                At(-10.65f,3.19f,Right,()=>{
                    Box(.114f,.075f,.73f,3.17f,0xd4cfc3,41);
                    Box(1.26f,.08f,2.26f,2.38f,0xd4cfc3,41);
                });
                Box(8.81f,4.55f,-.08f,.13f,0xb8b2a7,34,-12.47f,7.32f);
                Box(11.97f,3.28f,-.09f,.14f,0x968f87,34,-10.82f,-9.57f);
                for(int k=0;k<6;k++){
                    float x=-15.49f+k*1.87f;
                    Window(x,-7.99f,1.73f,.28f,3.29f,0x5a7179,1,true);
                    Box(.087f,.23f,.14f,3.41f,Iron,41,x-.89f,-8.04f);
                }
            }

            void TimberWindow(float x,float z){
                Sheet(x,z,2.09f,2.21f,8.31f,0xf1f0e8);
                Window(x,z-.04f,1.67f,2.47f,8.09f,0x667579,1,true);
                if(far)return;
                Box(2.28f,.34f,2.09f,2.33f,Chalk,42,x,z+.03f);
                Box(2.32f,.33f,8.25f,8.46f,Chalk,42,x,z+.04f);
                for(int k=-1;k<=1;k++)Sheet(x+k*.54f,z-.105f,.055f,2.47f,8.09f,Chalk);
                for(int j=1;j<=7;j++){
                    float y=2.47f+j*.7f;
                    Sheet(x,z-.11f,1.67f,y-.036f,y+.032f,Chalk);
                }
            }
            public void Old(){
                const int Paint=0xdedbd1,WhiteLead=0xf0ede4,GreyRoof=0x495c5b,Wash=0xc7c0b6;
                // A timber hall with projecting end vestibules and broad,
                // shallow crossing gables facing the street and the park.
                Box(36.47f,20.01f,-.13f,.86f,Granite,34);
                Box(36.16f,19.72f,.86f,10.37f,Paint,42);
                Box(36.48f,20.02f,9.43f,9.67f,WhiteLead,42);
                Box(36.92f,20.34f,10.31f,10.62f,WhiteLead,42);
                At(0,0,Right,()=>Roof(20.96f,18.57f,-18.57f,10.62f,16.71f,GreyRoof,Paint,42));
                Cycle(4,j=>{
                    bool main=(j%2==0);
                    float face=j==2?-12.24f:main?-13.77f:-23.16f,w=main?16.28f:11.64f;
                    float depth=j==2?2.62f:main?4.15f:5.4f;
                    Box(w+.25f,depth,-.16f,.89f,Granite,34,0,face+depth/2);
                    Box(w,depth,.89f,10.21f,Paint,42,0,face+depth/2);
                    Box(w+.53f,depth+.14f,9.59f,10.37f,WhiteLead,42,0,face+depth/2);
                    Roof(w+.86f,main?-6.3f:-17.7f,face-.45f,10.37f,main?14.21f:13.62f,GreyRoof,WhiteLead,42);
                    float r=w*.5f;
                    Tri(V(r-.67f,10.79f,face-.51f),V(-r+.67f,10.79f,face-.51f),V(0,main?13.73f:13.14f,face-.51f),Wash,42);
                    Tri(V(r-1.23f,10.94f,face-.53f),V(-r+1.23f,10.94f,face-.53f),V(0,main?13.51f:12.95f,face-.53f),Paint,42);
                    for(int s=-1;s<=1;s+=2){
                        float x=s*(main?4.41f:3.62f);
                        TimberWindow(x,face-.08f);
                        if(main){
                            for(int k=0;k<2;k++)TimberWindow(s*(10.8f+4.17f*k),-9.94f);
                            Box(.87f,.34f,.86f,9.46f,WhiteLead,42,s*17.51f,-9.89f);
                        }else TimberWindow(s*7.62f,-18.16f);
                        for(int k=0;k<2;k++){
                            float u=s*(k==0?1.94f:r-.64f);
                            Box(.76f,.46f,.89f,9.59f,WhiteLead,42,u,face);
                            Box(.97f,.62f,.89f,1.32f,WhiteLead,42,u,face);
                            Box(1.09f,.66f,9.22f,9.59f,WhiteLead,42,u,face);
                        }
                        if(!far){
                            Beam(V(s*(r+.49f),10.37f,face-.55f),V(0,main?14.23f:13.65f,face-.55f),.16f,WhiteLead,42);
                            if(j==0)Lamp(s*6.47f,-15.34f,0,3.07f);
                        }
                    }
                    Door(0,face-.1f,2.44f,.91f,4.79f,0x564936);
                    Box(3.37f,.91f,4.93f,5.27f,WhiteLead,42,0,face-.29f);
                    Window(0,face-.07f,2.32f,5.59f,7.83f,0x52696f,1,true);
                    if(!far){
                        for(int k=-1;k<=1;k++){
                            Sheet(k*.58f,face-.138f,.058f,5.59f,7.83f,WhiteLead);
                            Sheet(0,face-.14f,2.32f,6.68f+k*.56f,6.75f+k*.56f,WhiteLead);
                        }
                    }
                    Steps(0,j==2?-14.04f:main?-16.68f:-24.47f,face,5.42f,0,.91f,5);
                    if(!far){
                        for(int k=0;k<36;k++){
                            float y=1.11f+k*.23f;
                            Sheet(0,face-.024f,w,y,y+.017f,0xb6aea2);
                            if(main)for(int s=-1;s<=1;s+=2)Sheet(s*13.1f,-9.89f,9.92f,y,y+.017f,0xb6aea2);
                        }
                    }
                });
                // Open, unglazed campanile. The view through the column
                // ring is retained even at long range.
                Box(6.33f,6.4f,14.35f,17.09f,Paint,42);
                Box(6.67f,6.71f,17.09f,17.53f,WhiteLead,42);
                Drum(16,3.07f,2.93f,17.52f,18.18f,WhiteLead,42);
                Cycle(8,k=>{
                    Drum(far?6:12,.268f,.216f,18.18f,22.45f,WhiteLead,42,0,-2.42f);
                    if(!far){
                        Drum(10,.362f,.31f,18.18f,18.48f,Paint,42,0,-2.42f);
                        Drum(10,.31f,.38f,22.14f,22.48f,Paint,42,0,-2.42f);
                        Beam(V(0,19.37f,-2.42f),Rotate(V(0,19.37f,-2.42f),Pi/4),.071f,GreyRoof,41);
                    }
                });
                Drum(16,2.97f,3.18f,22.45f,22.93f,WhiteLead,42);
                Dome(0,0,22.93f,3.28f,2.08f,GreyRoof,12);
                Drum(8,.48f,.23f,24.91f,25.54f,Brass,39);
                Cross(0,0,27,1.54f);
            }

            public void German(){
                const int Brick=0x954b39,Apricot=0xc77955,Foundation=0x857875,Oxide=0x527c72;
                // The taller replacement tower occupies the south-west
                // corner. The axis of the nave runs east to the choir.
                Box(14.29f,21.9f,-.16f,1.22f,Foundation,34,.98f,-2.7f);
                Box(13.79f,21.37f,1.21f,10.54f,Brick,37,.98f,-2.69f);
                Box(14.12f,21.76f,10.27f,10.71f,Apricot,37,.98f,-2.69f);
                At(.98f,0,0,()=>{
                    Roof(14.67f,8.39f,-13.84f,10.71f,18.68f,Oxide,Brick,37);
                    for(int side=-1;side<=1;side+=2){
                        if(!far)Beam(V(side*7.31f,10.71f,-13.97f),V(0,18.78f,-13.97f),.16f,Apricot,37);
                        At(0,-3.02f,side*Right,()=>{
                            int bays=side<0?5:4;
                            for(int i=0;i<bays;i++){
                                float x=side*(7.9f-i*3.94f);
                                Arch(x,-6.98f,.91f,2.39f,7.42f,1.7f,Apricot,0x465a69,true,.23f,true);
                                if(!far)Rose(7.79f,-7.11f,.38f,0xc8a481,6);
                            }
                            for(int i=0;i<=bays;i++){
                                float x=side*(9.88f-i*3.94f);
                                Loft(Rect(.98f,1.48f,.21f,x,-7.06f),Rect(.66f,.91f,8.62f,x,-7.06f),Brick,37);
                                Box(.99f,1.49f,3.51f,3.84f,Apricot,37,x,-7.06f);
                                Box(.78f,1.1f,8.62f,8.87f,Apricot,37,x,-7.06f);
                                Loft(Rect(.82f,1.26f,8.87f,x,-7.06f),Rect(.82f,.21f,9.64f,x,-6.83f),Oxide,42);
                            }
                            if(!far)for(int i=0;i<24;i++)Box(.47f,.37f,9.83f,10.28f,Apricot,37,i*.83f-9.55f,-6.97f);
                        });
                    }
                    Cross(0,-13.57f,20.11f,1.99f);
                    Rose(9.1f,-13.53f,1.69f,0xd2946f,10);
                    for(int k=-2;k<=2;k++){
                        float y=14.31f-Math.Abs(k)*1.11f;
                        Arch(k*1.46f,-13.89f,.4f,11.38f,y,.87f,Apricot,Iron,true,.14f,false,true);
                    }
                    PointDoor(0,-13.52f,2.93f,1.26f,4.31f,Apricot,Brick);
                    Steps(0,-14.96f,-13.38f,4.99f,0,1.26f,7);
                    for(int s=-1;s<=1;s+=2){
                        if(s<0)Arch(s*3.84f,-13.49f,.67f,2.57f,6.39f,1.24f,Apricot,0x646b72,true,.2f);
                        if(!far){
                            Beam(V(s*1.88f,3.62f,-13.44f),V(s*1.88f,3.62f,-13.91f),.044f,Iron,41);
                            Drum(6,.19f,.25f,3.24f,3.63f,0xffd59f,5,s*1.88f,-13.88f);
                            Drum(6,.26f,.046f,3.63f,3.79f,Iron,41,s*1.88f,-13.88f);
                        }
                    }
                    Box(1.21f,1.25f,.16f,10.56f,Brick,37,-6.28f,-13.02f);
                    Pinnacle(-6.28f,-13.02f,10.53f,.75f,4.44f,Apricot,Oxide);
                    At(0,10.08f,0,()=>{
                        Drum(8,3.84f,3.84f,-.16f,.97f,Foundation,34);
                        Drum(8,3.58f,3.58f,.95f,8.78f,Brick,37);
                        Drum(8,3.81f,3.81f,8.78f,9.11f,Apricot,37);
                        Drum(8,4.04f,.18f,9.11f,13.36f,Oxide,42);
                        for(int k=-2;k<=1;k++)At(0,0,Pi+(k+.5f)*Pi/4,()=>{
                            Arch(0,-3.37f,.71f,2.21f,6.59f,1.21f,Apricot,0x48616c,true,.19f,true);
                        });
                    });
                });
                // Short north aisle with a lower return roof.
                Box(4.68f,8.97f,-.14f,6.5f,Brick,37,-7.97f,-1.9f);
                Loft(Rect(4.91f,9.38f,6.5f,-7.97f,-1.9f),Rect(.28f,9.38f,8.41f,-5.83f,-1.9f),Oxide,42);
                At(-10.33f,-1.9f,-Right,()=>{
                    for(int j=-1;j<=1;j++)Arch(j*2.59f,-.06f,.68f,1.7f,4.17f,1.12f,Apricot,0x5e6a72,true,.17f);
                    Box(8.99f,.24f,.34f,.88f,Foundation,34,0,.02f);
                });
                At(5.92f,-10.82f,0,()=>{
                    Box(6.19f,6.4f,-.22f,1.45f,Foundation,34);
                    Box(5.79f,6.12f,1.45f,13.18f,Brick,37);
                    Box(6.17f,6.41f,12.8f,13.33f,Apricot,37);
                    Box(5.48f,5.48f,13.33f,21.26f,Brick,37);
                    Box(5.76f,5.76f,20.75f,21.29f,Apricot,37);
                    Cycle(4,j=>{
                        float z=j%2==0?-3.13f:-2.98f;
                        if(j<2)Arch(0,z,.97f,3.16f,9.04f,1.82f,Apricot,0x50636b,true,.26f);
                        for(int s=-1;s<=1;s+=2){
                            Arch(s*.89f,-2.81f,.54f,14.49f,18.24f,1.17f,Apricot,Iron,true,.17f,false,true);
                            if(!far)for(int k=0;k<8;k++)
                                Sheet(s*.89f,-2.89f,1.04f,14.76f+.42f*k,14.89f+.42f*k,0x725444);
                        }
                        Box(.81f,.78f,1.44f,20.94f,Brick,37,2.57f,-2.65f);
                        Pinnacle(2.56f,-2.58f,20.88f,.52f,4.17f,Apricot,Oxide);
                        Tri(V(2.32f,21.29f,-2.77f),V(-2.32f,21.29f,-2.77f),V(0,24.84f,-2.77f),Brick,37);
                        if(!far){
                            Rose(22.34f,-2.84f,.71f,Apricot,8);
                            for(int s=-1;s<=1;s+=2)Beam(V(s*2.38f,21.27f,-2.86f),V(0,24.94f,-2.86f),.135f,Apricot,37);
                        }
                    });
                    Spin(0,0,8,Oxide,42,21.28f,2.68f,24.61f,2.39f,39.76f,.13f);
                    if(!far)Cycle(8,j=>Beam(V(0,24.61f,-2.39f),V(0,39.76f,-.13f),.044f,0x375d56,42));
                    Drum(8,.27f,.14f,39.72f,40.22f,Brass,39);
                    Cross(0,0,42,1.93f);
                });
            }
        }
    }
}
