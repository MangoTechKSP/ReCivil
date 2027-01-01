using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] HelsinkiParksSet={
            new HelsinkiSite("HELEsplanadi","Esplanade Park and Runeberg Monument",60.167480,24.947600,87f,24f,16f,3f),
            new HelsinkiSite("HELSibelius","Sibelius Park and Sibelius Monument",60.182030,24.913420,33f,28f,15f,0f),
            new HelsinkiSite("HELKaivopuisto","Kaivopuisto Park and Ursa Observatory",60.155495,24.955430,35f,43f,12f,0f),
            new HelsinkiSite("HELKaisaniemi","Kaisaniemi Botanic Garden",60.175150,24.946020,54f,51f,17f,.4f),
            new HelsinkiSite("HELAlppi","Alppipuisto Park",60.190240,24.936450,64f,88f,17f,14f),
            new HelsinkiSite("HELSeurasaari","Seurasaari Footbridge and Kiosks",60.186950,24.884520,28f,158f,13f,-.6f),
            new HelsinkiSite("HELHesperia","Hesperia Park",60.177920,24.930980,39f,58f,16f,17f)
        };
        bool BuildHelsinkiParks(){
            var park=new HelsinkiParkForm(m,origin,yaw,glass,far);
            switch(l.Id){
                case "HELEsplanadi":park.Esplanade();break;
                case "HELSibelius":park.Sibelius();break;
                case "HELKaivopuisto":park.Kaivopuisto();break;
                case "HELKaisaniemi":park.Kaisaniemi();break;
                case "HELAlppi":park.Alppipuisto();break;
                case "HELSeurasaari":park.Seurasaari();break;
                case "HELHesperia":park.Hesperia();break;
                default:return false;
            }
            park.Finish();
            return true;
        }

        // Separate walks, planted beds and rocky outcrops leave the city's
        // ground layer visible between the individual features.
        sealed class HelsinkiParkForm:Form {
            readonly HelsinkiPaving paving;
            internal void Finish()=>paving.Bake();
            readonly Batch glass;
            readonly bool near;
            const float Pi=Mathf.PI,Tau=2*Pi;
            const int Flint=0x918984,Gravel=0xc2b297,Sand=0xd3c4a8,Shell=0xe9e2ce;
            const int Post=0x344742,Patina=0x39584d,Metal=0x5b635f,Slate=0x465157;
            const int Linden=0x647e39,Aspen=0x678e40,Birch=0x819c48,Apple=0xd8adad;
            const int Alder=0x487039,Oak=0x597736,Fir=0x365e46,Willow=0x83934c;
            const int Rose=0xca5762,Saffron=0xeaa73b,Lilac=0xb491b2;
            static readonly Vector3 Up=Vector3.up;
            public HelsinkiParkForm(Batch batch,Vector3 at,float angle,Batch clear,bool distant):base(batch,at,angle){
                glass=clear;near=!distant;
                paving=new HelsinkiPaving(batch,at,angle,near);
            }
            static Vector3 P(float x,float z,float height=0)=>V(x,height,z);
            static Vector3 At(Vector3 p,float height){p.y=height;return p;}
            void Triangle(Vector3 a,Vector3 b,Vector3 c,int colour){
                m.Tri(World(a),World(b),World(c),colour);
            }
            void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col=0x99b4b4){
                if(near && glass!=null)glass.Face(World(a),World(b),World(c),World(d),col,18);
                else Quad(a,b,c,d,col,18);
            }
            void Lid(Vector3[] rim,Vector3 pole,int colour,bool invert=false){
                for(int i=0;i<rim.Length;i++){
                    int j=(i+1)%rim.Length;
                    if(invert)Triangle(pole,rim[j],rim[i],colour);
                    else Triangle(pole,rim[i],rim[j],colour);
                }
            }
            void Path(float width,int col,float h,params Vector3[] p){
                // Round the long walks with quadratic fillets at changes of
                // direction. The surveyed end points and short stair landings stay fixed.
                if(p.Length>2){
                    var smooth=new System.Collections.Generic.List<Vector3>(p.Length*3){p[0]};
                    for(int j=1;j+1<p.Length;j++){
                        var a=p[j-1]-p[j];
                        var b=p[j+1]-p[j];
                        float shortest=Math.Min(a.magnitude,b.magnitude);
                        float curvature=Vector3.Dot(a.normalized,b.normalized);
                        if(shortest<1.6f*width || curvature<-.9995f || curvature>.28f || p[j].y!=0){
                            smooth.Add(p[j]);
                            continue;
                        }
                        float inset=Math.Min(.36f*shortest,6.8f);
                        var start=p[j]+a.normalized*inset;
                        var end=p[j]+b.normalized*inset;
                        smooth.Add(start);
                        smooth.Add((start+2*p[j]+end)*.25f);
                        smooth.Add(end);
                    }
                    smooth.Add(p[p.Length-1]);
                    p=smooth.ToArray();
                }
                Vector3 lastL=Vector3.zero,lastR=Vector3.zero;
                for(int j=0;j<p.Length;j++){
                    var d=p[Math.Min(j+1,p.Length-1)]-p[Math.Max(j-1,0)];
                    var normal=V(-d.z,0,d.x).normalized;
                    var a=p[j]+h*Up;
                    var left=a+normal*(width*.5f);
                    var right=a-normal*(width*.5f);
                    if(j>0){
                        paving.Surface(lastL,left,right,lastR,col);
                        if(near || p[j].y>0 || p[j-1].y>0){
                            float skirt=h<.3f?-.04f:1.72f;
                            Quad(At(lastL,skirt),At(left,skirt),left,lastL,Flint);
                            Quad(At(right,skirt),At(lastR,skirt),lastR,right,Flint);
                        }
                    }
                    lastL=left;lastR=right;
                }
            }
            // Faceted oval with tapered shoulders and no zero-area polar rings.
            void Oval(Vector3 c,float w,float h,float d,int colour,int sides=7,float skew=0){
                int n=near?sides:5;
                var a=Ring(n,w*.91f,c.y-.42f*h,skew,d/w,c.x-.09f*w,c.z);
                var b=Ring(n,w*.95f,c.y+.37f*h,skew+.13f,d/w,c.x+.05f*w,c.z);
                Lid(a,c-Up*h,colour-0x070707,true);
                Loft(a,b,colour,0,false);
                if(near && sides>=7){
                    var rim=Ring(n,w*.57f,c.y+.82f*h,skew+.24f,d/w,c.x-.08f*w,c.z);
                    Loft(b,rim,colour+0x040403,0,false);
                    b=rim;
                }
                Lid(b,c+Up*h,colour+0x080704);
            }
            // Keep the sharp silhouettes of individual shoots but interpolate
            // light across each leafy mass in the city mesh. Only new vertices
            // of this tuft are touched. Foliage is solid from every direction.
            void Foliage(Vector3 c,float w,float h,float d,float angle,int colour,int n){
                int first=m.V.Count;
                var lo=Ring(n,.87f*w,c.y-h*.41f,angle,d/w,c.x,c.z);
                var hi=Ring(n,.82f*w,c.y+h*.47f,angle+Pi/n,d/w,c.x,c.z);
                var bend=Polar(.19f*w,0,angle);
                for(int i=0;i<n;i++){
                    float wiggle=Mathf.Sin(angle*3.76f+i*2.8f);
                    float height=Mathf.Cos(i*3.42f+angle);
                    lo[i]=c+(lo[i]-c)*(1+.12f*wiggle)+Up*(.13f*h*height);
                    hi[i]=c+(hi[i]-c)*(1-.09f*wiggle)+bend-Up*(.11f*h*height);
                }
                for(int i=0;i<n;i++){
                    int j=(i+1)%n;
                    int tone=colour+((i*3+n)%5-2)*0x020301;
                    Triangle(c-Up*h,lo[j],lo[i],tone-0x141908);
                    Triangle(lo[i],lo[j],hi[i],tone-0x090b04);
                    Triangle(lo[j],hi[j],hi[i],tone);
                    Triangle(c+Up*h+bend,hi[i],hi[j],tone+0x060803);
                }
                if(!near)return;
                var p=World(c);
                for(int i=first;i<m.V.Count;i++){
                    var radial=m.V[i]-p;
                    // The longer shapes of poplars and pendant boughs need
                    // a steeper side normal than those on broad crowns.
                    radial.y*=w/h;
                    var outward=radial.normalized;
                    var normal=m.Normals[i];
                    if(Vector3.Dot(normal,outward)>.12f)
                        m.Normals[i]=(normal*.19f+outward*.81f).normalized;
                }
            }
            // A tapered, three-sided branch. Side shoots split away below
            // the crown so their dark forks remain visible against the sky.
            void Shoot(Vector3 root,Vector3 end,float thickness,int colour){
                var dir=(end-root).normalized;
                var a=Vector3.Cross(dir,Math.Abs(dir.y)>.92f?Vector3.right:Up).normalized*thickness;
                var b=Vector3.Cross(dir,a)*.866025f;
                var p=root+a;
                var q=root-.5f*a+b;
                var r=root-.5f*a-b;
                Triangle(p,q,end,colour);
                Triangle(q,r,end,colour);
                Triangle(r,p,end,colour);
            }
            void Sprig(Vector3 originPoint,float angle,float size,int leaves,int wood){
                var end=originPoint+Polar(size,.26f*size,angle);
                Shoot(originPoint,end,size*.058f,wood);
                var wing=Polar(size*.31f,0,angle+Pi*.5f);
                var centre=Vector3.Lerp(originPoint,end,.61f);
                var apex=centre+.26f*size*Up;
                var low=centre-.23f*size*Up;
                var left=centre+wing;
                var right=centre-wing;
                Triangle(originPoint,left,apex,leaves);
                Triangle(left,end,apex,leaves+0x060703);
                Triangle(end,right,apex,leaves+0x020402);
                Triangle(right,originPoint,apex,leaves);
                Triangle(left,originPoint,low,leaves-0x080a04);
                Triangle(end,left,low,leaves-0x0c0e07);
                Triangle(right,end,low,leaves-0x060804);
                Triangle(originPoint,right,low,leaves-0x0c1007);
            }
            void Tree(float x,float z,float h,float r,int kind,float baseY=0){
                float turn=x*1.437f+z*.779f;
                float seed=Mathf.Sin(3.471f*turn+z),wave=Mathf.Cos(x*.68f-z*2.93f);
                bool birch=kind==Birch,spire=kind==Aspen,flower=kind==Apple,willow=kind==Willow;
                int bark=birch?0xc6c4b8:kind==Fir?0x684936:0x604937;
                int leaves=kind+Mathf.RoundToInt(2.95f*seed)*0x030401+Mathf.RoundToInt(1.8f*wave)*0x020204;
                float t=h*(birch?.016f:spire?.017f:kind==Oak?.026f:.0215f);
                float fork=h*((spire?.125f:willow?.147f:kind==Fir?.24f:.211f)+.025f*seed);
                float lean=(spire?.049f:.113f)*r;
                var root=P(x,z,baseY);
                var joint=root+Polar(lean,fork,turn);
                var leader=root+Polar(lean*1.54f,.68f*h,turn+.79f*wave);
                if(!near){
                    Drum(4,t*1.06f,t*.57f,baseY-.15f,baseY+.63f*h,bark,0,x,z);
                }else{
                    var heel=Ring(6,t*1.43f,baseY-.15f,turn,1,x,z);
                    var knee=Ring(6,t*.93f,joint.y,turn,1,joint.x,joint.z);
                    Loft(heel,knee,bark,0,false);
                    Shoot(joint-Up*t,leader,t*1.12f,bark);
                    if(birch)for(int j=1;j<5;j++){
                        var p=Vector3.Lerp(root,joint,j*.185f);
                        float a=turn+1.48f*j;
                        float w=t*(1.34f-.085f*j);
                        Shoot(p+Polar(w,.075f,a-.54f),p+Polar(w,0,a+.54f),.066f,0x4b483f);
                    }
                }
                if(kind==Fir){
                    int layers=near?6:3;
                    for(int k=0;k<layers;k++){
                        float q=k/(layers-1f);
                        float spread=r*(1-.64f*q)*(.964f+.074f*Mathf.Sin(turn+k*3.7f));
                        var centre=root+Polar(lean*(1-q),h*(.19f+q*.57f),turn);
                        int n=near?14:7;
                        var bough=Ring(n,spread,centre.y,turn+q*5,.91f,centre.x,centre.z);
                        for(int j=0;j<n;j++){
                            var arm=bough[j]-centre;
                            float cut=(j%2==0?.98f:.65f)+.087f*Mathf.Cos(j*5.17f+k+seed);
                            bough[j]=centre+arm*cut+Up*(h*(j%2==0?.024f:.094f)+.015f*h*Mathf.Sin(turn+j*3.19f));
                        }
                        Lid(bough,root+Up*(h*(.56f+.44f*q)),leaves+k*0x040402);
                        if(near)Lid(bough,centre+Up*(h*.064f),0x243f33+k*0x020301,true);
                    }
                    return;
                }
                float width=r*(spire?1.14f:kind==Linden?1.096f:1f);
                float top=baseY+h;
                if(!near){
                    float half=h*(spire?.426f:.371f);
                    Foliage(At(joint,top-half),width,half,width*.859f,turn,leaves,7);
                    return;
                }
                // A loose leader and offset tiers of unequal branch clusters
                // replace a single large, centered crown. Old lindens and oaks
                // spread outward, crabapples divide low, aspens stay columnar.
                float depth=h*(spire?.345f:flower?.274f:.301f);
                float central=width*(spire?.76f:.651f);
                Foliage(At(leader,top-depth),central,depth,central*.96f,turn,leaves+0x060604,7);
                int count=spire?6:flower?7:7+(wave>.35f?1:0);
                for(int j=0;j<count;j++){
                    float u=j/(count-1f);
                    float a=turn+j*2.398f+seed*.22f*Mathf.Cos(5*j);
                    float noise=Mathf.Sin(turn*3.16f+j*4.23f);
                    float elevation=spire?.274f+.52f*u:.438f+.34f*u;
                    elevation+=noise*(spire?.025f:.048f);
                    float outwards=width*((spire?.497f:.646f)+.113f*noise-.10f*u);
                    var elbow=joint+Polar(outwards*.55f,(elevation*h-fork)*(.37f+.096f*wave),a-.28f*seed);
                    var start=Vector3.Lerp(joint,leader,u*.22f);
                    var tuft=At(joint+Polar(outwards,0,a),baseY+elevation*h);
                    float spread=width*(.497f+.075f*Mathf.Cos(a*3.26f));
                    float thick=h*(willow?.24f:spire?.17f:.165f)*(.96f+.18f*Mathf.Cos(j+turn));
                    thick=Math.Min(thick,top-tuft.y-.04f);
                    int tint=leaves+Mathf.RoundToInt(noise*2.8f)*0x040503;
                    // The branch tip extends inside the mass. A projecting
                    // secondary twig connects the fork to the lateral leaves.
                    Shoot(start,elbow+(elbow-start)*.48f,t*.58f,bark);
                    Shoot(elbow,tuft,t*.36f,bark);
                    var lateral=tuft+Polar(spread*.73f,-thick*.29f,a+1.09f);
                    Shoot(Vector3.Lerp(elbow,tuft,.39f),lateral,t*.183f,bark);
                    Foliage(tuft,spread,thick,spread*(.93f+.129f*wave),a,tint,5);
                    if((j&1)==0 || flower){
                        int colour=flower?0xf0cdcb:tint+0x081005;
                        Sprig(lateral,a+.8f,spread*(.65f+.12f*noise),colour,bark);
                    }
                    if(flower)Sprig(tuft+Polar(spread*.51f,.48f*thick,a-.92f),a-1.02f,spread*.73f,0xeababa,bark);
                }
            }
            void Rock(float x,float z,float w,float d,float h,int tint=Flint,float y=0){
                int n=near?9:6;
                float a=x*.3f+z*.25f;
                var toe=Ring(n,w,y-.18f,a,d/w,x,z);
                var shoulder=Ring(n,w*.88f,y+h*.59f,a+.10f,d/w,x,z);
                var top=Ring(n,w*.48f,y+h*.93f,a+.20f,d/w,x+.23f*w,z-.13f*d);
                for(int i=0;i<n;i++)shoulder[i].y+=h*.15f*Mathf.Sin(a+4.3f*i);
                Loft(toe,shoulder,tint-0x121212,0,false);
                Loft(shoulder,top,tint,0,false);
                Lid(top,V(x+w*.23f,y+h,z-d*.13f),tint+0x090906);
            }
            void Lamp(float x,float z,float y=0){
                paving.Light(P(x,z,y));
                Drum(near?7:4,.085f,.046f,y-.11f,y+3.56f,Post,0,x,z);
                if(near){
                    Drum(8,.17f,.135f,y,y+.48f,Metal,0,x,z);
                    Drum(8,.14f,.075f,y+.48f,y+.74f,Post,0,x,z);
                    Drum(8,.11f,.22f,y+3.29f,y+3.52f,Post,0,x,z);
                }
                Drum(near?8:5,.2f,.27f,y+3.52f,y+3.96f,0xffdc9e,5,x,z);
                Drum(near?8:5,.32f,.054f,y+3.96f,y+4.15f,Post,0,x,z);
            }
            // Local -Z faces the view.
            void Seat(float x,float z,float a,float y=0,int wood=0x986b46){
                if(!near)return;
                Vector3 S(float u,float h,float v)=>P(x,z,y)+Rotate(V(u,h,v),a);
                for(int k=-1;k<=1;k++){
                    var pos=S(0,0,.16f*k);
                    Box(2.18f,.14f,y+.43f,y+.5f,wood,0,pos.x,pos.z,a);
                }
                for(int j=0;j<3;j++){
                    var pos=S(0,0,.24f+.026f*j);
                    Box(2.18f,.065f,y+.56f+j*.14f,y+.68f+j*.14f,wood,0,pos.x,pos.z,a);
                }
                for(int s=-1;s<=1;s+=2){
                    float u=s*.84f;
                    Beam(S(u,-.02f,-.18f),S(u,.44f,-.11f),.054f,Post,0,4);
                    Beam(S(u,-.02f,.22f),S(u,.95f,.35f),.055f,Post,0,4);
                    Beam(S(u,.403f,-.225f),S(u,.403f,.285f),.053f,Post,0,4);
                    Beam(S(u,.675f,.31f),S(u,.675f,-.15f),.043f,Post,0,4);
                    Beam(S(u,.675f,-.15f),S(u,.43f,-.15f),.038f,Post,0,4);
                }
            }
            // A low, irregularly scalloped rosette whose lower leaves meet the
            // substrate. Neighbouring clusters vary in both height and bloom.
            void Rosette(Vector3 soil,float width,float height,float angle,int colour){
                var rim=Ring(5,width,soil.y+height*.71f,angle,.83f,soil.x,soil.z);
                for(int i=0;i<5;i++){
                    var d=rim[i]-soil;
                    rim[i]=soil+d*(.91f+.15f*Mathf.Sin(angle*2.4f+i*4.79f));
                }
                Lid(rim,soil+Polar(width*.13f,height,angle),colour);
                Lid(rim,soil-Up*.041f,0x56753a,true);
            }
            void Bed(float x,float z,float w,float d,int colour,float y=0,float a=0){
                Loft(Rect(w,d,y-.04f,x,z,a),Rect(w-.14f,d-.14f,y+.23f,x,z,a),0x526636);
                if(!near){Box(w-.35f,d-.35f,y+.21f,y+.37f,colour,0,x,z,a);return;}
                float rise=colour==Rose?.5f:colour==Saffron?.34f:colour==Lilac?.64f:.26f;
                int n=Math.Max(3,(int)(w/.92f)),rows=Math.Max(1,(int)(d/.7f));
                var centre=P(x,z,y+.235f);
                for(int i=0;i<n;i++)for(int j=0;j<rows;j++){
                    float phase=x+2.17f*i+4.37f*j;
                    var p=centre+Rotate(P(((i+.5f)/n-.5f)*(w-.4f)+.13f*Mathf.Cos(phase),
                        ((j+.5f)/rows-.5f)*(d-.12f)+.094f*Mathf.Sin(phase)),a);
                    Rosette(p,.58f+.058f*Mathf.Cos(phase),rise*(1+.27f*Mathf.Sin(phase)),phase,
                        (i+2*j)%7==1?0x8d9e56:colour-((i+j)%3)*0x090b07);
                    if((i+j)%4==0)Sprig(p,a+phase,.54f,0x91a84b,0x617638);
                }
            }
            // At the outside of the walk a broken understorey connects
            // the taller flowering shrubs to small perennial drifts.
            void Underplant(float x,float z,float r,int colour,float y=0){
                var centre=P(x,z,y);
                int n=near?5:2;
                for(int i=0;i<n;i++){
                    float turn=x*.47f+z+i*2.4f;
                    float w=r*(.46f+.12f*Mathf.Cos(turn));
                    float h=w*(.69f+.15f*Mathf.Sin(turn));
                    var p=centre+Polar(r*(.22f+.082f*i),h*.72f,turn);
                    Foliage(p,w,h,w*.9f,turn,i%3==1?0x748542:0x4e713a,near?4:3);
                    if(!near || i%2==0)continue;
                    Rosette(p+Up*(.48f*h),w*.62f,h*.78f,turn,colour);
                }
            }

            public void Esplanade(){
                Path(9.3f,Gravel,.09f,P(-86,0),P(86,0));
                Path(4.2f,Sand,.12f,P(0,-23),P(0,23));
                Drum(near?40:18,17.2f,17,.1f,.165f,Sand,0,0,0,.975f);
                for(int sign=-1;sign<=1;sign+=2){
                    for(int side=-1;side<=1;side+=2){
                        Path(2.8f,Gravel,.072f,P(sign*68,side*4),P(sign*76,side*12),P(sign*85,side*21));
                        for(int j=0;j<7;j++){
                            float x=sign*(19+9.45f*j);
                            Tree(x,side*17.35f,13+(j%4),4.21f,Linden);
                            if(j!=5 && j!=6)Seat(x+sign*3,side*5.22f,side==1?0:Pi,.035f,0x50674e);
                            if(j%2==0)Lamp(x,side*5.6f);
                        }
                        Tree(11.6f*sign,15.3f*side,14.6f,1.64f,Aspen);
                        Tree(6.4f*sign,18.35f*side,15.7f,1.77f,Aspen);
                        Tree(16.9f*sign,9*side,13.8f,1.57f,Aspen);
                        Tree(28.5f*sign,10.45f*side,6.8f,2.7f,Apple);
                        Bed(20*sign,7.6f*side,5.4f,1.62f,Rose);
                        Underplant(24.2f*sign,11.9f*side,1.88f,Rose);
                        Underplant(33.2f*sign,9.9f*side,2.12f,Shell);
                        Underplant(64.3f*sign,9.3f*side,1.91f,Lilac);
                        Underplant(68.2f*sign,10.65f*side,2.17f,Rose);
                        Loft(Rect(38,1.17f,-.04f,47*sign,6.1f*side),Rect(37.85f,.95f,.77f,47*sign,6.1f*side),0x4e6c36);
                        if(near)for(int k=0;k<12;k++){
                            var p=P((29.25f+3.2f*k)*sign,side*6.1f,.75f);
                            Foliage(p,1.64f,.145f,.47f,k*.28f,k%2==0?0x536e34:0x5b743c,4);
                        }
                    }
                }
                // Flower beds follow the plinth in four richly coloured sweeps.
                for(int k=0;k<4;k++){
                    float phi=Pi*.5f*k;
                    int n=near?12:6;
                    for(int j=0;j<n;j++){
                        float a=phi+.048f+1.47f*j/n,b=phi+.048f+1.47f*(j+1)/n;
                        Vector3 F(float at,float r,float y)=>Polar(r,y,at);
                        Quad(F(b,9.4f,.16f),F(a,9.4f,.16f),F(a,9.2f,.4f),F(b,9.2f,.4f),0x526939);
                        for(int row=0;row<3;row++){
                            float r=5.1f+row*1.37f;
                            int colour=row==0?Rose:row==1?Saffron:Shell;
                            Quad(F(a,r,.4f),F(b,r,.4f),F(b,r+1.37f,.4f),F(a,r+1.37f,.4f),near?0x67823b:colour);
                            if(near){
                                float q=(a+b)*.5f;
                                float phase=3.1f*row+j*2.07f+k;
                                Rosette(F(q-.018f,r+.41f,.412f),.466f,.37f+.098f*Mathf.Sin(phase),q,colour-(j%3)*0x09090a);
                                Rosette(F(q+.032f,r+.96f,.414f),.39f,.282f+.076f*Mathf.Cos(phase),q+1.3f,colour-0x0f0c11);
                            }
                        }
                        Quad(F(a,5,.16f),F(b,5,.16f),F(b,5.1f,.4f),F(a,5.1f,.4f),0x495d30);
                    }
                }
                yaw+=Pi*.5f; // The poet looks along the promenade to Market Square.
                // Red granite steps, tapering dressed pedestal and bronze figures.
                for(int i=0;i<4;i++){
                    float w=5.47f-.48f*i;
                    Box(w,w,.14f+.16f*i,.3f+.16f*i,i%2==0?0x93827b:0xa09084);
                }
                Box(3.74f,3.74f,.78f,1.15f,0x957469);
                Loft(Rect(3.5f,3.5f,1.15f),Rect(2.85f,2.85f,1.54f),0xa08677);
                Box(3,3,1.54f,1.8f,0x876e65);
                Loft(Rect(2.69f,2.69f,1.8f),Rect(2.36f,2.36f,4.97f),0x997c72);
                Box(2.61f,2.61f,4.97f,5.15f,0x765d55);
                Loft(Rect(2.65f,2.65f,5.15f),Rect(2.95f,2.95f,5.34f),0xac9185);
                Box(2.49f,2.49f,5.34f,5.5f,0x896e62);
                Box(1.78f,1.49f,5.5f,5.67f,Patina);
                for(int s=-1;s<=1;s+=2){
                    var foot=V(.277f*s,5.74f,s*.11f);
                    Beam(foot,V(s*.18f,7,s*.06f),.175f,0x2c443e,0,7);
                    Oval(foot+P(0,-.125f),.19f,.155f,.35f,Patina);
                }
                Loft(Ring(10,.65f,6.42f,0,.69f,0,.11f),Ring(10,.45f,7.27f,0,.7f),Patina,0,false);
                Loft(Ring(10,.45f,7.27f,0,.7f),Ring(10,.6f,7.89f,0,.56f),0x395348);
                Drum(7,.22f,.18f,7.89f,8.13f,0x344d42);
                Oval(V(0,8.31f,-.05f),.26f,.34f,.26f,0x497062);
                Oval(V(.03f,8.43f,.02f),.28f,.275f,.27f,Patina);
                Beam(V(-.48f,7.82f,0),V(-.67f,7.18f,-.13f),.17f,Patina);
                Beam(V(-.67f,7.18f,-.13f),V(-.15f,7.52f,-.405f),.137f,Patina);
                Beam(V(.46f,7.84f,.02f),V(.65f,7.21f,.14f),.168f,Patina);
                Beam(V(.65f,7.21f,.14f),V(.49f,6.8f,.3f),.14f,Patina);
                // Maiden of Finland with laurel and the tablet.
                Box(2.33f,1.12f,.78f,1.25f,0x8b7065,0,0,-1.86f);
                Drum(near?11:6,.68f,.28f,1.25f,2.67f,Patina,0,0,-1.93f,.72f);
                Oval(V(0,2.97f,-1.8f),.42f,.59f,.31f,0x365345);
                Oval(V(0,3.77f,-1.9f),.237f,.323f,.251f,0x506c5b);
                Beam(V(-.26f,3.32f,-1.86f),V(-.75f,2.91f,-2),.115f,Patina);
                Beam(V(.27f,3.34f,-1.86f),V(.65f,2.85f,-2.17f),.118f,Patina);
                Box(.77f,.118f,1.6f,2.87f,0x496252,0,.76f,-2.19f);
                if(!near)return;
                for(int j=0;j<9;j++)Box(j%3==0?.43f:.55f,.018f,1.78f+j*.108f,1.806f+j*.108f,0xb59862,0,.76f,-2.258f);
                for(int j=0;j<13;j++){
                    Vector3 Leaf(int k)=>V(-.77f+.34f*Mathf.Cos(Tau*k/13),2.59f+.34f*Mathf.Sin(Tau*k/13),-2.11f);
                    Beam(Leaf(j),Leaf(j+1),.066f,0x607b54,0,4);
                }
            }

            public void Sibelius(){
                // The rock shelf remains visible below the suspended field of tubes.
                Path(4,Gravel,.076f,P(-24,-27),P(-26,-10),P(-25,9),P(-22,22),P(-20,27));
                Path(3.9f,Sand,.097f,P(-25,-14),P(-12,-13),P(-3,-11),P(12,-14),P(25,-13),P(31.35f,-18));
                Path(3.2f,Gravel,.088f,P(24,-13),P(28,-6),P(27,0),P(26,6),P(16,6),P(18,16),P(24,26));
                Drum(near?26:12,12,11.93f,-.03f,.124f,0xb8aa95,0,6,-10,.5f);
                Rock(-1.8f,1.2f,9.7f,6.6f,.87f,0x968d88);
                Rock(-6,-2.1f,5.8f,3.9f,.76f,0x9f9791);
                Rock(-8,4,6.6f,5,.97f,0x8b8681);
                Rock(6.6f,.1f,5.21f,5.26f,.68f,0xa39c92);
                Rock(14,2.1f,6.35f,4.22f,2.6f,0x8e857c);
                Rock(16.8f,-.1f,6.9f,3.82f,1.54f,0x999081);
                Rock(10,-2.8f,4,3.4f,.73f);
                // Slightly staggered lattice. Only the grouped piers touch stone.
                int cols=near?34:14,rows=near?23:8;
                int facets=near?6:4;
                for(int j=0;j<rows;j++)for(int i=0;i<cols;i++){
                    float u=2*(i+.38f+.24f*(j%2))/cols-1;
                    float v=2*(j+.5f)/rows-1;
                    float radius=u*u+v*v;
                    if(radius>1)continue;
                    float x=u*5.2f,z=v*3.21f;
                    float ripple=Mathf.Sin(7*u+3*v);
                    float low=3.53f+.84f*ripple+.48f*Mathf.Cos(6*v-2*u)+.28f*Mathf.Sin(3*i+4*j);
                    if((Math.Abs(u-.39f)<.16f && Math.Abs(v-.17f)<.31f) ||
                       (Math.Abs(u+.55f)<.16f && Math.Abs(v+.04f)<.29f))low=.52f;
                    float high=7.44f+.92f*Mathf.Cos(u*7+v*3-.55f)+.69f*Mathf.Sin(v*3.3f-1.4f*u)-.87f*radius+.39f*Mathf.Sin(7*i+8*j);
                    float r=near?.139f+.012f*Mathf.Sin(5*i+j):.36f;
                    int shade=0xb9c0c1+0x070704*((3*i+j)%5);
                    var bottom=Ring(facets,r,low,Pi/6,1,x,z);
                    var top=Ring(facets,r,high,Pi/6,1,x,z);
                    Loft(bottom,top,shade,0,false);
                    if(!near){
                        Lid(top,V(x,high-.08f,z),0x676e70);
                        continue;
                    }
                    // Dark recesses are inset at both open ends. The angled facets
                    // break the highlights across the corrugated stainless steel.
                    Lid(bottom,V(x,low+.18f,z),0x465154,true);
                    Lid(top,V(x,high-.22f,z),0x434d50);
                    if(v<-.38f || radius>.8f){
                        for(int k=0;k<2;k++){
                            float h=low+.13f+(high-low)*(.09f*k);
                            var e=Polar(r+.012f,h,-1.01f)+P(x,z);
                            var f=Polar(r+.013f,h+.13f,-1.57f)+P(x,z);
                            var g=Polar(r+.014f,h+.26f,-2.06f)+P(x,z);
                            Beam(e,f,.016f,0x939ea1,0,3);
                            Beam(f,g,.016f,0x939ea1,0,3);
                        }
                    }
                }
                // Separate relief portrait and the ragged silver backplate.
                var plate=Ring(near?19:9,1.8f,0,.012f,.7f);
                for(int k=0;k<plate.Length;k++){
                    var p=plate[k];
                    plate[k]=V(13.6f+p.x*(k%2==0?.83f:1),2.56f+p.z,-.99f+.11f*Mathf.Cos(k*4));
                }
                Lid(plate,V(13.6f,2.58f,-1.62f),0x8a9493,true);
                Oval(V(13.64f,2.71f,-1.7f),.747f,.97f,.66f,0xb6bdbb,12);
                Oval(V(13.64f,2.21f,-1.76f),.527f,.504f,.535f,0xb1b9b5,11);
                if(near){
                    for(int sign=-1;sign<=1;sign+=2){
                        Oval(V(13.64f+sign*.26f,2.66f,-2.298f),.16f,.048f,.06f,0x465351,6);
                        Oval(V(13.64f+sign*.7f,2.54f,-1.76f),.155f,.26f,.14f,0xb0b7b3,6);
                        Beam(V(13.64f+.08f*sign,2.74f,-2.32f),V(13.64f+.48f*sign,2.87f,-2.18f),.087f,0xc6ccc7);
                    }
                    Oval(V(13.64f,2.51f,-2.36f),.133f,.256f,.161f,0xbfc6c3,8);
                    Beam(V(13.4f,2.19f,-2.26f),V(13.85f,2.19f,-2.26f),.04f,0x616965);
                }
                Tree(-16,10,15,4.1f,Birch);
                Tree(-10,15,13,3.9f,Birch);
                Tree(-2,19,12,4.4f,Alder);
                Tree(8,15,11.5f,4.2f,Oak);
                Tree(14,21,13.4f,3.6f,Fir);
                Tree(22,12,6.2f,3.25f,Apple);
                Tree(-15,-3,10.4f,3.2f,Oak);
                Tree(-29,-21,11,2.8f,Fir);
                Tree(26,-21,6.3f,3.2f,Apple);
                Tree(17,-22,7.5f,3.1f,Apple);
                Tree(1,10,6.37f,3.2f,Apple);Tree(-20,18,11.3f,3.51f,Birch);
                Underplant(-13,5.2f,1.95f,Shell);
                Underplant(11.7f,9.6f,1.81f,Lilac);
                Underplant(20.26f,-19.83f,2.04f,Rose);
                Seat(-14,-15.8f,Pi);Seat(-8,-15.25f,Pi);Seat(30,-6,-Pi*.5f);
                Lamp(-21,-11);Lamp(23,-16);Lamp(20,8);
            }

            public void Kaivopuisto(){
                // Twin footpaths rise around the isolated bedrock crown.
                Path(2.8f,Gravel,.083f,P(2,-42),P(-10,-24),P(-17,-10),P(-20,4),P(-17,13),P(-10,26),P(-1,42));
                Path(2.5f,Gravel,.069f,P(5,-42),P(12,-20),P(21,1),P(32,14));
                Path(2.1f,Sand,.095f,P(-15,-14),P(-9,-11,.37f),P(-5,-8,.92f),P(-1,-6,1.26f),P(0,-4.8f,1.33f),P(0,-2.76f,1.35f));
                Rock(0,2,13,12,1.52f,0x8e9182);
                Rock(-8,5,7,10,1.15f,0x9a9289);
                Rock(9,7,9,8,.93f,0x8b8580);
                Rock(1,-4.5f,5.5f,5.75f,1.26f,0x9d9089);
                Rock(9,-4,6,5,.97f);
                Rock(-5,14,5,4,.75f,0x76766c);
                Rock(7,16,9,7,1.34f,0x8c8b80);
                for(int i=0;i<4;i++){
                    float y=1.57f-.044f*i;
                    Box(1.94f,.48f,y-.44f,y,i%2==0?0xb0a59a:0x9e968d,0,0,-2.9f-i*.47f);
                }
                // Observatory drum, recessed black door and pale stucco reveals.
                const int yellow=0xe7bb6d;
                int n=near?32:16;
                Drum(n,3.01f,2.96f,.27f,1.58f,0x82786d);
                Drum(n,2.84f,2.84f,1.58f,2.01f,0xb2a795);
                Drum(n,2.76f,2.76f,2.01f,7.46f,yellow);
                Drum(n,2.81f,2.81f,4.67f,4.85f,Shell);
                Drum(n,2.79f,2.95f,7.43f,7.68f,Shell);
                Drum(n,2.98f,2.98f,7.68f,7.86f,0xd9d2c0);
                Drum(n,2.91f,2.91f,7.86f,8.32f,0x393f40);
                Box(1.62f,.375f,1.57f,4.46f,Shell,0,0,-2.61f);
                Box(1.29f,.11f,1.57f,3.96f,0x293132,0,0,-2.77f);
                Box(1.86f,.48f,4.38f,4.54f,0xf2ead7,0,0,-2.67f);
                if(near){
                    Box(.96f,.055f,2.17f,3.8f,0x374547,0,0,-2.815f);
                    Box(.24f,.11f,2.61f,2.67f,0xb29251,0,.38f,-2.88f);
                    // Raised brass URSA inscription on the lintel.
                    void Letter(float x,float y,float u,float h)=>Beam(V(x,4.08f+y,-2.819f),V(u,4.08f+h,-2.819f),.017f,0x5d4833,0,4);
                    Letter(-.48f,.22f,-.48f,.02f);Letter(-.48f,.02f,-.34f,.02f);Letter(-.34f,.02f,-.34f,.22f);
                    Letter(-.22f,0,-.22f,.22f);Letter(-.22f,.22f,-.1f,.22f);Letter(-.1f,.22f,-.1f,.12f);
                    Letter(-.1f,.12f,-.22f,.12f);Letter(-.22f,.12f,-.08f,0);
                    Letter(.16f,.22f,.04f,.22f);Letter(.04f,.22f,.04f,.11f);Letter(.04f,.11f,.16f,.11f);
                    Letter(.16f,.11f,.16f,0);Letter(.16f,0,.04f,0);
                    Letter(.28f,0,.36f,.22f);Letter(.36f,.22f,.44f,0);Letter(.33f,.08f,.4f,.08f);
                    for(int i=0;i<8;i++){
                        float theta=i*Tau/8;
                        var outward=Polar(1,0,theta);
                        var tangent=Polar(1,0,theta+Pi*.5f);
                        var ctr=2.773f*outward+6.04f*Up;
                        for(int j=0;j<14;j++){
                            Vector3 Rim(int k)=>ctr+.405f*(Up*Mathf.Cos(k*Tau/14)+tangent*Mathf.Sin(k*Tau/14));
                            Beam(Rim(j),Rim(j+1),.085f,Shell,0,4);
                            Triangle(ctr,Rim(j),Rim(j+1),0x31424b);
                        }
                        Beam(ctr+outward*.02f-Up*.354f,ctr+outward*.02f+Up*.354f,.029f,Shell);
                        Beam(ctr+outward*.02f-tangent*.354f,ctr+outward*.02f+tangent*.354f,.029f,Shell);
                    }
                }
                // Closed, ribbed black dome. Raised twin runners go over the crown.
                int courses=near?10:5;
                var last=Ring(n,2.87f,8.32f);
                for(int k=1;k<courses;k++){
                    float a=k*Pi/(courses*2);
                    var now=Ring(n,2.87f*Mathf.Cos(a),8.32f+2.78f*Mathf.Sin(a));
                    Loft(last,now,k%2==1?0x343b3e:0x3c4145,0,false);
                    if(near)for(int j=0;j<n;j+=2)Beam(last[j],now[j],.032f,0x5a6060,0,4);
                    last=now;
                }
                Lid(last,V(0,11.10f,0),0x323c42);
                for(int j=0;j<2*courses;j++){
                    Vector3 Rail(int k,float s)=>V(.55f*s,8.31f+2.78f*Mathf.Sin(Pi*k/(2*courses)),-2.87f*Mathf.Cos(Pi*k/(2*courses)));
                    Quad(Rail(j,-1),Rail(j+1,-1),Rail(j+1,1),Rail(j,1),0x343a3b);
                    for(int d=-1;d<=1;d+=2)Beam(Rail(j,d),Rail(j+1,d),.085f,0x686c6c,0,4);
                }
                Tree(-28,25,12,3.4f,Birch);
                Tree(-26,11,10.7f,4.1f,Alder);
                Tree(-27,-6,9.6f,3.2f,Birch);
                Tree(19,28,9,4.6f,Oak);
                Tree(25,32,11.2f,3.3f,Birch);
                Tree(28,-6,8,3.8f,Alder);
                Seat(-13,-23,-.53f);
                void Copse(float x,float z,float width,float y){
                    Oval(V(x,y,z),width,.89f,.87f*width,0x64743d,7,x);
                    Oval(V(x+.61f*width,y-.13f,z+.24f*width),width*.61f,.65f,width*.67f,0x7f8a4b,7,z);
                    Oval(V(x-.34f*width,y+.18f,z-.42f*width),width*.43f,.79f,width*.56f,0x75813e,7,z);
                }
                Copse(13.4f,-7.21f,1.77f,.72f);
                Copse(15,1,1.54f,.71f);
                Copse(14.1f,11.43f,1.85f,.98f);
                Copse(11.3f,14.58f,1.58f,1.12f);
                Copse(-10.66f,12.7f,1.45f,.69f);
                Copse(-13,9.51f,1.92f,.71f);
                Seat(16,-24,.41f);
                Lamp(8,-38);Lamp(-19,21);
            }

            void Palm(float x,float z,float h,float width){
                if(!near)return;
                var p=V(x,h,z);
                Beam(V(x+.18f,.32f,z-.1f),p,.135f,0x826b47,0,6);
                for(int k=0;k<11;k++){
                    float a=Tau*k/11;
                    var middle=p+Polar(.46f*width,width*(.29f+.13f*Mathf.Cos(7*k)),a);
                    var edge=Polar(.126f*width,0,a+Pi*.5f);
                    var tip=p+Polar(width,-.25f*width+width*.16f*Mathf.Sin(6.7f*k),a);
                    int leaf=0x386342+k%3*0x0c0e04;
                    Triangle(p,middle+edge,middle-edge,leaf);
                    Triangle(middle+edge,tip,middle-edge,leaf);
                    Beam(p,middle,.032f,0x8b9c55,0,3);
                    Beam(middle,tip,.022f,0x718244,0,3);
                }
            }
            // The larger bays curve over the long wall. The two ranges for
            // propagation use flatter, pitched glass roofs.
            void Greenhouse(float x,float z,float w,float d,float eave,float peak,bool curved=true){
                int count=curved?(near?14:6):2;
                int frame=0xdddccf;
                float left=x-w*.5f,right=x+w*.5f,front=z-d*.5f,back=z+d*.5f;
                Box(w+.12f,d+.12f,-.19f,.69f,0x9c6654,0,x,z);
                Box(w+.19f,d+.19f,.69f,.83f,Shell,0,x,z);
                if(near)Box(w-.46f,d-.51f,.84f,1.04f,0x5b7841,0,x,z);
                Vector3 Roof(int i,float depth){
                    float theta=Pi*i/count;
                    return V(x-.5f*w*Mathf.Cos(theta),eave+(peak-eave)*Mathf.Sin(theta),depth);
                }
                for(int i=0;i<count;i++){
                    var a=Roof(i,front);var b=Roof(i,back);
                    var c=Roof(i+1,back);var q=Roof(i+1,front);
                    Pane(a,b,c,q,i%3==0?0x9eb7b6:0xa9bebc);
                    Pane(At(q,.83f),At(a,.83f),a,q,0x80a3a2);
                    Pane(At(b,.83f),At(c,.83f),c,b,0x829c9b);
                    if(!near && i%3!=0)continue;
                    Beam(a,b,near?.049f:.092f,frame,0,4);
                    if(near){
                        int n=(int)(d/1.43f)+1;
                        for(int j=0;j<=n;j++){
                            float v=front+d*j/n;
                            Beam(Roof(i,v),Roof(i+1,v),.059f,frame,0,4);
                        }
                    }
                }
                Pane(V(left,.83f,front),V(left,.83f,back),V(left,eave,back),V(left,eave,front),0x83a3a4);
                Pane(V(right,.83f,back),V(right,.83f,front),V(right,eave,front),V(right,eave,back),0x83a3a4);
                for(int k=-1;k<=1;k+=2){
                    float edge=x+w*k*.5f,end=z+d*k*.5f;
                    Box(.18f,d+.12f,eave-.13f,eave+.15f,frame,0,edge,z);
                    Box(w+.14f,.21f,eave-.12f,eave+.13f,frame,0,x,end);
                    for(int j=-1;j<=1;j+=2)Box(.25f,.25f,.8f,eave,Shell,0,edge,z+j*d*.5f);
                    if(!near)continue;
                    int mX=(int)(w/1.14f)+1,mZ=(int)(d/1.23f)+1;
                    for(int j=1;j<mX;j++){
                        float t=2f*j/mX-1;
                        float cap=curved?Mathf.Sqrt(1-t*t):1-Math.Abs(t);
                        Box(.092f,.14f,.83f,eave+(peak-eave)*cap,frame,0,x+w*.5f*t,end);
                    }
                    for(int j=1;j<mZ;j++)Box(.14f,.095f,.83f,eave,frame,0,edge,front+d*j/mZ);
                    for(float h=2.31f;h<eave-.18f;h+=1.56f){
                        Box(w,.093f,h,h+.081f,frame,0,x,end);
                        Box(.093f,d,h,h+.081f,frame,0,edge,z);
                    }
                }
                Box(.48f,d+.5f,peak-.09f,peak+.23f,0xe5e1d6,0,x,z);
                if(!near)return;
                int beds=Math.Max(2,(int)(w/2));
                for(int j=0;j<beds;j++){
                    float xx=left+w*(.5f+j)/beds;
                    float zz=z+.23f*d*Mathf.Sin(j*4+x);
                    float h=1.2f+(eave-2.67f)*(.62f+.25f*Mathf.Cos(j*8+z));
                    Foliage(V(xx,1.01f+h*.5f,zz),.92f,h*.5f,.94f,x+j,j%2==1?Alder:Oak,5);
                }
                for(int i=1;i<=3;i++){
                    float u=left+w*(i-.37f)/3;
                    Palm(u,z-.068f*d,1.2f+(peak-2.5f)*(.46f+.27f*(i%2)),Math.Min(w*.225f,d*.28f));
                }
            }
            public void Kaisaniemi(){
                // Nyström's tall 1889 Palm House, lower wings, rear corridor,
                // southern spur to the round Victoria waterlily house.
                Greenhouse(-15.3f,15.95f,18.63f,12.61f,8.67f,15.64f);
                Greenhouse(-30.49f,18.41f,11.36f,7.38f,4.02f,6.52f);
                Greenhouse(-.65f,18.39f,10.32f,7.55f,4.76f,7.43f);
                Greenhouse(-43.35f,20.4f,8.05f,12.14f,4.43f,7.19f);
                Greenhouse(-37.76f,22.54f,2.71f,5.66f,3.04f,3.8f,false);
                Greenhouse(5.96f,22.71f,2.42f,5.05f,3.26f,4.27f,false);
                Greenhouse(11.54f,19.98f,8.36f,11.26f,4.62f,6.8f);
                Greenhouse(26.72f,16.39f,8.14f,13.64f,5.05f,7.85f);
                Greenhouse(47.77f,17.51f,7.62f,15.45f,4.35f,7.09f);
                Greenhouse(37.35f,21.49f,12.76f,7.29f,4.51f,6.76f);
                Greenhouse(37.35f,16.51f,2.62f,2.32f,3.22f,3.88f,false);
                Greenhouse(-35.76f,41.68f,22.8f,8.16f,3.27f,5.45f,false);
                Greenhouse(4.13f,41.43f,22.45f,8.2f,3.3f,5.36f,false);
                Box(40.55f,3.98f,-.15f,3.45f,0xc8b299,2,-15.83f,24.42f);
                Box(18.35f,3.19f,-.16f,3.91f,0xbba390,2,19.76f,27.53f);
                Box(6.4f,2.39f,-.1f,3.6f,0xd5c9ae,2,19.11f,24.41f);
                Greenhouse(-15.84f,28.93f,17.22f,4.79f,4.86f,6.25f,false);
                Greenhouse(-15.84f,33.33f,7.7f,3.82f,3.74f,5.51f,false);
                int n=near?24:10;
                Drum(n,6.02f,6.02f,-.19f,.89f,0x95614d,0,37.4f,9.86f);
                var rim=Ring(n,5.98f,.89f,0,1,37.4f,9.86f);
                for(int j=0;j<5;j++){
                    float alpha=.36f*j;
                    float hi=4.14f+4.62f*Mathf.Sin(alpha),r=5.98f*Mathf.Cos(alpha);
                    var top=Ring(n,r,hi,0,1,37.4f,9.86f);
                    for(int i=0;i<n;i++){
                        int b=(i+1)%n;
                        Pane(rim[i],rim[b],top[b],top[i]);
                        if(near){
                            Beam(rim[i],top[i],.078f,Shell,0,4);
                            Beam(top[i],top[b],.066f,Shell,0,4);
                        }
                    }
                    rim=top;
                }
                Drum(n,.92f,.85f,8.65f,9.21f,Shell,0,37.4f,9.86f);
                Drum(n,1.05f,.17f,9.21f,9.79f,Slate,0,37.4f,9.86f);
                if(near){
                    Palm(39.7f,9.24f,5.8f,2);
                    Drum(18,3.2f,3.21f,.88f,1.14f,0x507675,0,36.33f,9.87f);
                    for(int j=0;j<7;j++){
                        var p=Polar(1.88f,0,Tau*j/7);
                        Drum(9,.64f,.68f,1.14f,1.2f,0x678b4c,0,36.33f+p.x,9.87f+p.z);
                    }
                }
                // Projecting entrance with glazed double doors, dated fascia and pediment.
                const float cx=-15.3f;
                Box(5.22f,1.51f,.01f,.17f,Flint,0,cx,8.94f);
                Box(4.59f,1.1f,.17f,.31f,0xaea496,0,cx,9.06f);
                Box(4.01f,.32f,.31f,3.93f,Shell,0,cx,9.46f);
                for(int s=-1;s<=1;s+=2){
                    Box(.44f,.72f,.3f,4.11f,0xd5cbb5,0,cx+1.86f*s,9.14f);
                    Box(1.48f,.09f,.33f,3.7f,Patina,0,cx+.79f*s,9.27f);
                    Box(1.22f,.052f,.98f,3.5f,0x486866,1,cx+.79f*s,9.197f);
                    Box(.12f,.085f,.9f,3.61f,Shell,0,cx+.79f*s,9.16f);
                    Box(.62f,.82f,3.88f,4.18f,Shell,0,cx+1.86f*s,9.14f);
                    Beam(V(cx+s*2.59f,4.85f,8.85f),V(cx,6.23f,8.85f),.18f,White,0,6);
                }
                Box(4.68f,.85f,4.18f,4.88f,Shell,0,cx,9.12f);
                Triangle(V(cx-2.52f,4.86f,8.91f),V(cx,6.21f,8.91f),V(cx+2.52f,4.86f,8.91f),0xc8c6b9);
                if(near){
                    for(int i=0;i<4;i++){
                        float x=cx+(i-1.5f)*.41f;
                        Box(.06f,.054f,4.34f,4.78f,Slate,0,x+.12f,8.681f);
                        if(i==0)continue;
                        Box(.055f,.054f,i==3?4.54f:4.34f,4.78f,Slate,0,x-.12f,8.681f);
                        for(int j=i==3?1:0;j<3;j++)Box(.22f,.04f,4.34f+j*.193f,4.39f+j*.193f,Slate,0,x,8.65f);
                    }
                }
                // Axial display ponds and a branching systematic garden.
                Path(13.7f,Gravel,.082f,P(-15.62f,8.9f),P(-15.62f,-49));
                Path(2.57f,Sand,.102f,P(-52,-19.6f),P(52,-19.6f));
                Path(2.61f,Sand,.092f,P(-52,-47.5f),P(52,-47.5f));
                Path(2.3f,Sand,.064f,P(-52,8.3f),P(25,8.3f),P(30,4),P(32,1),P(40,0),P(51,6));
                Drum(16,4.46f,4.34f,.05f,.41f,Flint,0,-16,-4.76f);
                Drum(16,3.82f,3.87f,.41f,.48f,0x538180,0,-16,-4.76f);
                Box(6.8f,12.91f,.05f,.38f,0xb1a797,0,-15.75f,-33.46f);
                Box(5.72f,11.42f,.38f,.44f,0x537676,0,-15.75f,-33.46f);
                for(int j=0;j<6;j++){
                    float a=j*2.3f;
                    Drum(7,.4f,.41f,.44f,.49f,0x7a934a,0,-15.75f+Mathf.Cos(a)*2,-37+j*1.37f);
                }
                for(int k=0;k<2;k++)for(int side=-1;side<=1;side+=2){
                    float x=side<0?-37:8,z=k==0?-5:-34;
                    Path(1.72f,Gravel,.115f,P(x+side*4,z+11),P(x,z+2),P(x-side*3,z-6),P(x-side*9,z-12));
                    for(int j=-1;j<=1;j+=2){
                        for(int i=0;i<4;i++){
                            float dx=x+j*7.6f+side*(3-i*2.18f);
                            float dz=z+8-i*5.24f;
                            float angle=side*j*.212f+.071f*Mathf.Sin(4.52f*i+k);
                            float length=7.31f+.64f*Mathf.Cos(3.67f*i+dx);
                            Bed(dx,dz,length,1.82f,i==0?Lilac:i==1?Rose:i==2?Saffron:Shell,0,angle);
                            if(!near)continue;
                            // Botanical name plates turn toward the visitor path.
                            var label=P(dx,dz)+Rotate(P(-j*(length*.5f-.24f),-.83f),angle);
                            Beam(label,label+Up*.72f,.033f,Post,0,3);
                            Box(.47f,.062f,.64f,.87f,i==0?0x914242:0xe3dfc6,0,label.x,label.z,angle);
                        }
                    }
                }
                Underplant(33.27f,-3.72f,2.12f,Shell);
                Underplant(37.1f,-5.74f,2.26f,Lilac);
                Underplant(41.4f,-4.87f,2.09f,Rose);
                Tree(43,-17,17,5.66f,Fir);Tree(37,-27,13,5,Oak);
                Tree(46,-38,14,5,Alder);Tree(33,-39,7,3.7f,Apple);
                Tree(43,38,10,3.6f,Birch);Tree(36,43,12,4.23f,Birch);
                Lamp(-23.4f,-7);Lamp(-8,-7);Lamp(-7.8f,-31);Lamp(-23.7f,-31);
                Seat(-21.69f,-33,Pi*.5f,.087f);Seat(-9.85f,-33,-Pi*.5f,.087f);
            }

            void Fountain(float x,float z,float h){
                Drum(12,.74f,.52f,.12f,.37f,0x7f8d88,0,x,z);
                Drum(near?8:4,.136f,.064f,.37f,h,0xb9d4cf,0,x,z);
                if(!near)return;
                for(int i=0;i<9;i++){
                    float a=i*Tau/9;
                    Vector3 Spray(float t)=>P(x,z,.36f)+Polar(t*1.78f,h*.61f*(4*t*(1-t))-.19f*t,a);
                    for(int j=0;j<7;j++)Beam(Spray(j/7f),Spray((j+1)/7f),.037f,0xb5d3d1,0,3);
                }
            }
            public void Alppipuisto(){
                // Local datum where the northern basin turns into the narrows.
                origin=World(P(-27.87f,29.92f));
                // Traverse the pond north to south. Separate shelves of olive
                // shallows and deeper, blue-green water follow both banks.
                float[] station={42,40,35,28,21,14,8,1,-5,-11,-18,-23,-28,-31,-36,-43,-50,-60,-69,-74,-81,-85,-90,-97,-104,-107};
                float[] west={-10,-14,-17,-18,-15,-12,-9,-7.6f,-4.5f,-3.7f,-4,-4.3f,-9.4f,-13,-15,-14,-12,-9,-5,-8,-17,-16,-12,-11,-7,-3};
                float[] east={-8,-3.4f,-2,-2.6f,-3,1,6,10,10.7f,9,6,5.9f,6,9,13,13,9.3f,7.8f,9.3f,9.5f,8.4f,7,6.8f,6,3,0};
                int[] palette={0x888276,0x799074,0x547d74,0x497878,0x547d74,0x799074,0x888276};
                Vector3 Cross(int index,int strip){
                    float w=west[index],u=east[index],axis=station[index];
                    switch(strip){
                        case 0:return P(w-.7f,axis,-.03f);
                        case 1:return P(w,axis,.24f);
                        case 2:return P(w+Math.Min(.55f,.18f*(u-w)),axis,.162f);
                        case 3:return P(.74f*w+.26f*u,axis,.162f);
                        case 4:return P(.26f*w+.74f*u,axis,.162f);
                        case 5:return P(u-Math.Min(.55f,.18f*(u-w)),axis,.162f);
                        case 6:return P(u,axis,.24f);
                        default:return P(u+.7f,axis,-.03f);
                    }
                }
                for(int k=1;k<station.Length;k++){
                    for(int j=0;j<7;j++)
                        Quad(Cross(k-1,j),Cross(k-1,j+1),Cross(k,j+1),Cross(k,j),palette[j]);
                }
                for(int k=0;k<2;k++){
                    int i=k==0?0:station.Length-1;
                    float endZ=station[i]+(k==0?1.22f:-1.22f);
                    var tip=P((east[i]+west[i])*.5f,endZ,.17f);
                    for(int j=0;j<7;j++){
                        if(k==0)Triangle(Cross(i,j+1),Cross(i,j),tip,palette[j]);
                        else Triangle(Cross(i,j),Cross(i,j+1),tip,palette[j]);
                    }
                }
                Reeds(-15,28,7);Reeds(-14,-37,8);Reeds(-8,-44,9);
                Reeds(-6,-65,6);Reeds(7,-81,5);Reeds(4,-98,8);
                // Willow island in the middle lobe.
                var island=new[]{P(-9,-38,.16f),P(-3,-39,.16f),P(2,-45,.16f),P(1,-54,.16f),
                    P(-2,-61,.16f),P(-4,-54,.16f),P(-5,-49,.16f),P(-10,-42,.16f)};
                var top=new Vector3[island.Length];
                for(int j=0;j<top.Length;j++)top[j]=At(Vector3.Lerp(island[j],P(-3,-47),.19f),.59f);
                Loft(island,top,0x8c806d,0,false);
                Lid(top,V(-3,.86f,-47),0x789642);
                Tree(-3,-45,7.9f,3.6f,Willow,.72f);
                Tree(-2.25f,-53,5.8f,2.4f,Alder,.51f);
                Fountain(-10,31,3.05f);Fountain(2,-3,3.6f);Fountain(-2,-89,3.9f);
                // Short timber walk-over and handrails above the constriction.
                const float tilt=-.19739556f;
                Box(12.75f,2.4f,.35f,.58f,0x99745a,0,1.42f,-17.37f,tilt);
                Vector3 Bridge(float u,float v,float y)=>P(1.42f,-17.37f)+Rotate(V(u,y,v),tilt);
                for(int s=-1;s<=1;s+=2){
                    var foot=Bridge(6.06f*s,0,0);
                    Box(1.3f,2.58f,-.12f,.39f,Flint,0,foot.x,foot.z,tilt);
                    Beam(Bridge(-6.37f,1.1f*s,1.56f),Bridge(6.37f,1.1f*s,1.56f),.09f,0x705944,0,4);
                    for(int i=-3;i<=3;i++){
                        float u=i*2.1f;
                        Beam(Bridge(u,1.1f*s,i%2==0?-.21f:.5f),Bridge(u,1.1f*s,1.6f),.091f,0x79583b,0,4);
                    }
                    if(near)Beam(Bridge(-6.37f,1.1f*s,1.05f),Bridge(6.37f,1.1f*s,1.05f),.056f,0x936944,0,4);
                }
                if(near)for(int j=-21;j<=21;j++){
                    float u=.295f*j;
                    Beam(Bridge(u,-1.18f,.575f),Bridge(u,1.18f,.575f),.016f,0x624932,0,4);
                }
                Path(3.4f,Gravel,.10f,P(-20,50),P(-23,34),P(-17,7),P(-16,-13),P(-25,-36),
                    P(-26,-54),P(-25,-79),P(-21,-104),P(-14,-115),P(-9,-114));
                Path(3,Gravel,.11f,P(-9,52),P(3,44),P(6,27),P(13,15),P(17,-7),P(19,-42),P(18,-62),P(12,-111));
                Path(2.2f,Sand,.075f,P(-22,38),P(-13,46),P(2,44));
                Path(2,Sand,.076f,P(-16,-13),P(-8.6f,-15.37f),P(-4.78f,-16.13f,.497f));
                Path(2,Sand,.076f,P(7.62f,-18.61f,.497f),P(11.62f,-19.41f),P(17,-21),P(59,-63));
                Path(2.7f,Sand,.09f,P(-14,-115),P(11,-111),P(26,-105),P(38,-91),P(59,-63),P(68,-59),P(75,-51),P(82,-51),P(85,-54.3f));
                Path(2.3f,Sand,.066f,P(60,-61),P(77,-29),P(58,-1),P(39,11),P(15,31),P(10,49));
                Path(1.9f,Sand,.073f,P(17,-12),P(39,11));
                // Open timber shelter on the east side of the amphitheatre lawn.
                const float x=85.4f,z=-57.8f;
                Drum(8,4.04f,4.04f,-.11f,.22f,Flint,0,x,z);
                Drum(8,3.79f,3.79f,.22f,.46f,0xb6855c,0,x,z);
                var bottom=Ring(8,3.24f,.46f,Pi/8,1,x,z);
                var lintel=Ring(8,3.24f,3.71f,Pi/8,1,x,z);
                for(int j=0;j<8;j++){
                    int k=(j+1)%8;
                    Beam(bottom[j],lintel[j],.171f,0x885b3d,0,6);
                    Beam(lintel[j],lintel[k],.21f,0xb2845e,0,4);
                    if(!near)continue;
                    Beam(lintel[j]-Up*.79f,Vector3.Lerp(lintel[j],lintel[k],.35f),.092f,0x956948,0,4);
                    Beam(lintel[k]-Up*.79f,Vector3.Lerp(lintel[j],lintel[k],.65f),.092f,0x956948,0,4);
                    if(j==4 || j==5)continue;
                    Beam(bottom[j]+Up,bottom[k]+Up,.082f,0xb0845b,0,5);
                    for(int i=1;i<8;i++){
                        var p=Vector3.Lerp(bottom[j],bottom[k],i*.125f);
                        Beam(p,p+Up,.044f,0x986c4d,0,4);
                    }
                }
                var eaves=Ring(8,4.43f,3.76f,Pi/8,1,x,z);
                var cap=Ring(8,4.43f,3.99f,Pi/8,1,x,z);
                Loft(eaves,cap,0xc39c70,0,false);
                Lid(eaves,V(x,3.76f,z),0x825c41,true);
                Lid(cap,V(x,6.34f,z),0x4a4844);
                Drum(7,.13f,.036f,6.24f,6.83f,0x86754e,0,x,z);
                if(near)for(int j=0;j<8;j++)Beam(cap[j],V(x,6.34f,z),.055f,Metal,0,4);
                // Small arcing rows following the shape of the lawn.
                for(int row=0;row<4;row++)for(int j=-4;j<4;j++){
                    float u=Pi+j*.187f,v=u+.18f;
                    float r=7.7f+row*1.03f;
                    float h=.26f+.17f*row;
                    Vector3 Tier(float a,float radius,float y)=>P(x,z)+Polar(radius,y,a);
                    Quad(Tier(u,r,h),Tier(v,r,h),Tier(v,r+.78f,h),Tier(u,r+.78f,h),0xb2a58d);
                    Quad(Tier(u,r,0),Tier(v,r,0),Tier(v,r,h),Tier(u,r,h),0x897e71);
                    Quad(Tier(v,r+.78f,0),Tier(u,r+.78f,0),Tier(u,r+.78f,h),Tier(v,r+.78f,h),0x82786f);
                }
                Rock(62,30,14,10,3.3f);Rock(76,27,9,11,4.44f,0x91867a);
                Rock(68,39,12,8,2.91f,0x8a867e);Rock(47,-97,8,12,2.2f);
                Tree(69,32,13,4.5f,Fir,2.3f);Tree(82,40,14.8f,4.9f,Fir);
                Tree(45,39,17,4.8f,Fir);Tree(31,24,12,5.3f,Alder);Tree(17,44,14,4.6f,Birch);
                Tree(79,-75,13.4f,4.2f,Oak);Tree(62,-88,13,4.6f,Fir);
                Tree(70,-82,11,4.3f,Alder);Tree(35,-103,9.8f,3.6f,Birch);
                Tree(-29,29,12,4.1f,Fir);Tree(-28,11,14,4.8f,Alder);
                Tree(-28,-14,11,4,Birch);Tree(-30,-36,10,3.3f,Fir);Tree(-31,-77,16,3.94f,Birch);
                Tree(-19,-53,9.7f,3.9f,Willow);Tree(-14,-68,7.5f,3.2f,Alder);
                Tree(-16,-99,9,3.15f,Birch);Tree(6,-105,7.5f,3.64f,Apple);
                Tree(24,1,7.7f,3.3f,Apple);Tree(28,-3,7,3.15f,Apple);
                Tree(26,-13,7.3f,3.4f,Apple);Tree(28,-23,7.5f,3.3f,Apple);
                Tree(31,-27,7.1f,3.25f,Apple);Tree(38,-34,6.54f,3.7f,Apple);
                Tree(25,-48,12,4,Oak);Tree(29,-64,8.56f,4.21f,Alder);
                Tree(21,-77,11,3.65f,Birch);Tree(23,-88,9,3.62f,Alder);
                // Spring colour follows the edge of the cherry grove and
                // the moist banks. Leave the open amphitheatre lawn alone.
                Underplant(24.12f,-5.23f,2.12f,Shell);
                Underplant(27.52f,-14.26f,2.32f,Rose);
                Underplant(32.63f,-34.62f,2.23f,Shell);
                Underplant(37.86f,-37.21f,1.76f,Lilac);
                Underplant(-13.73f,-57.45f,2.05f,Shell);
                Underplant(-16.61f,-51.1f,2.15f,Saffron);
                Underplant(-17.81f,-90.39f,1.92f,Shell);
                Underplant(-12.95f,10.51f,1.45f,Saffron);
                Underplant(12.15f,-72.9f,1.63f,Lilac);
                Underplant(52.45f,25.36f,2.14f,Shell);
                Seat(9,17,-1.34f);Seat(-19.15f,-5,1.55f);Seat(-22,-39,1.55f);
                Seat(16,-36,-1.38f);Seat(13,-86,-1.6f);Seat(-21,-82,1.7f);
                Lamp(-18,45);Lamp(7,20);Lamp(20,-17);Lamp(22,-57);Lamp(16.5f,-96);
                Lamp(-21,-92);Lamp(-23,-59);Lamp(-20,-14);Lamp(54,-61);Lamp(83,-48.65f);
            }

            // Timber portals punctuate both ends of each span. The open sides
            // and broad roof overhang permit a clear view down the footbridge.
            void Portal(float x,float z){
                const int paint=0xf2eee0, roof=0x6e7775;
                for(int side=-1;side<=1;side+=2){
                    float end=z+side*2.11f;
                    for(int sign=-1;sign<=1;sign+=2){
                        float e=x+sign*2.91f;
                        Box(.25f,.26f,2.08f,5.47f,paint,0,e,end);
                        Box(.39f,.4f,2.08f,2.46f,0xd6d1bd,0,e,end);
                        Box(.4f,.42f,5.05f,5.47f,paint,0,e,end);
                        if(!near)continue;
                        Beam(V(e,4.26f,end),V(e-sign*1.19f,5.34f,end),.088f,paint,0,4);
                        Beam(V(e,4.32f,end),V(e,5.34f,end-side*1.11f),.077f,paint,0,4);
                        Beam(V(e,4.92f,end),V(e-sign*.61f,5.4f,end),.057f,paint,0,4);
                        Beam(V(e,5.15f,end),V(e+sign*.86f,5.39f,end),.07f,paint,0,4);
                    }
                    Box(6.91f,.23f,5.3f,5.53f,paint,0,x,end);
                    Box(.22f,5.52f,5.31f,5.55f,paint,0,x+2.91f*side,z);
                    // Two slopes, with a scalloped verge on each projecting gable.
                    float edge=x+3.76f*side;
                    var a=V(edge,5.49f,z-2.87f*side);
                    var b=V(x,7.65f,z-2.87f*side);
                    var c=V(x,7.65f,z+2.87f*side);
                    var d=V(edge,5.49f,z+2.87f*side);
                    Quad(a,b,c,d,roof);
                    var drop=.096f*Up;
                    Quad(a-drop,d-drop,c-drop,b-drop,0xd4cdbb);
                    Beam(a,b,.125f,paint,0,4);Beam(c,d,.125f,paint,0,4);Beam(a,d,.104f,paint,0,4);
                    Beam(V(x,5.43f,end),V(x,7.72f,end),.114f,paint,0,4);
                    if(!near)continue;
                    for(int j=1;j<=10;j++){
                        float t=j/12f;
                        float rise=7.54f-2.16f*t;
                        float e=x+side*3.76f*t;
                        for(int v=-1;v<=1;v+=2){
                            float q=z+v*2.74f;
                            Beam(V(e,rise,q),V(e,rise-.22f-.1f*(j%2),q),.052f,paint,0,4);
                        }
                    }
                    for(int j=-3;j<=3;j++){
                        float u=x+j*.613f;
                        Beam(V(u,5.47f,end),V(u,7.54f-1.89f*Math.Abs(j*.613f)/3.27f,end),.057f,paint,0,4);
                    }
                    for(int j=-4;j<=4;j++){
                        float v=z+j*.59f;
                        Beam(V(edge,5.49f,v),V(x,7.65f,v),.029f,0x87908d,0,4);
                    }
                }
                Box(.174f,6.03f,7.58f,7.79f,Shell,0,x,z);
                for(int sign=-1;sign<=1;sign+=2){
                    Drum(6,.106f,.062f,7.65f,8.4f,Shell,0,x,z+sign*2.66f);
                    Oval(V(x,8.22f,z+sign*2.66f),.113f,.142f,.117f,0xc2ae85);
                }
                Beam(V(x,5.76f,z),V(x,7.57f,z),.033f,Post);
                Drum(6,.155f,.29f,5.41f,5.85f,0xffdca2,5,x,z);
                Drum(6,.33f,.082f,5.87f,6.07f,Metal,0,x,z);
            }
            void Span(float x,float south,float north,float[] bays,bool large){
                float len=north-south,middle=(south+north)*.5f;
                paving.Deck(5.21f,len,1.81f,2.11f,0xa78e73,0,x,middle);
                for(int k=-1;k<=1;k++)Box(.32f,len,1.42f,1.84f,0x6f6150,0,x+2.23f*k,middle);
                if(near){
                    int n=(int)(len/.336f);
                    for(int j=1;j<n;j++){
                        float v=south+len*j/n;
                        Quad(V(x-2.58f,2.123f,v),V(x+2.58f,2.123f,v),V(x+2.58f,2.123f,v-.023f),V(x-2.58f,2.123f,v-.023f),0x7d6e5b);
                    }
                }
                // Braced bents and ice-darkened timber piles.
                int bentCount=(int)(len/6.75f);
                for(int j=0;j<=bentCount;j++){
                    float z=south+j*len/bentCount;
                    Box(5.72f,.45f,1.16f,1.46f,0x695c4e,0,x,z);
                    for(int k=-1;k<=1;k+=2){
                        float u=x+2.06f*k;
                        Drum(near?7:4,.24f,.23f,-1.31f,1.23f,0x584e42,0,u,z);
                        if(!near)continue;
                        Beam(V(u,.24f,z),V(x+k*.82f,1.3f,z),.133f,0x716153,0,4);
                        Beam(V(x+k*2.58f,-.48f,z),V(x+k*2.29f,1.33f,z),.196f,0x756a5b,0,4);
                    }
                }
                // Deep viewing bays widen the bridge, with continuous balustrades.
                void Pales(float u,float a,float b){
                    float d=b-a;
                    if(d<=.1f)return;
                    Box(.17f,d,3.18f,3.31f,Shell,0,u,(a+b)*.5f);
                    Box(.11f,d,2.28f,2.38f,Shell,0,u,(a+b)*.5f);
                    int n=(int)Math.Ceiling(d/1.92f);
                    for(int j=0;j<=n;j++){
                        float z=a+d*j/n;
                        Box(.167f,.162f,2.08f,3.35f,Shell,0,u,z);
                        if(j==n || !near)continue;
                        for(int k=1;k<7;k++){
                            float v=z+d*k/(7*n);
                            var t=V(u,3.209f,v);var q=V(u,2.36f,v);
                            Beam(q,t,.056f,0xeeeada,0,4);
                        }
                    }
                }
                float run=south;
                for(int i=0;i<bays.Length;i++){
                    float z=bays[i];
                    bool gate=i==0 || i==bays.Length-1;
                    float half=gate?2.51f:1.84f;
                    for(int side=-1;side<=1;side+=2){
                        float u=x+side*2.49f;
                        Pales(u,run,z-half);
                        Pales(u+side*.82f,z-half,z+half);
                        Box(.89f,2*half,1.74f,2.11f,0xb09a7d,0,x+side*3.04f,z);
                        for(int s=-1;s<=1;s+=2){
                            float q=z+s*half;
                            Box(.85f,.16f,3.18f,3.31f,Shell,0,u+.41f*side,q);
                            Beam(V(u,1.16f,q),V(u+.84f*side,1.84f,q),.16f,0x8f7a63,0,4);
                        }
                        if(near && !gate)Seat(u+.41f*side,z,side<0?Pi*.5f:-Pi*.5f,2.115f,0xd0c7ac);
                    }
                    run=z+half;
                    if(gate)Portal(x,z);
                    else if(large && i%2==1)Lamp(x+(i==3?3.23f:-3.23f),z+1.45f,2.112f);
                }
                Pales(x-2.49f,run,north);Pales(x+2.49f,run,north);
            }
            // Keep the narrow channel cut-outs and the offset tip of the
            // central islet. The haunch follows the outside of each headland.
            void Landing(float x,float z,params Vector3[] edge){
                int n=edge.Length;
                var bank=new Vector3[n];
                var crest=new Vector3[n];
                var turf=new Vector3[n];
                for(int i=0;i<n;i++){
                    var dir=(edge[i]-P(x,z)).normalized;
                    turf[i]=At(edge[i],1.95f);
                    crest[i]=At(edge[i]+dir*(1.1f+.24f*Mathf.Sin(i*3.2f)),1.37f);
                    bank[i]=At(edge[i]+dir*(2.74f+.41f*Mathf.Sin(i*7.3f)),-.87f);
                    if(!near)continue;
                    var ledge=Vector3.Lerp(bank[i],crest[i],.36f);
                    Rock(ledge.x,ledge.z,1.27f,1.18f,.82f,0x8c8679,-.21f);
                    var p=Vector3.Lerp(turf[i],turf[(i+n-1)%n],.47f);
                    if(i>0 && Math.Abs(p.x-6)>5)
                        Oval(p+Up*.18f,1.43f,.45f,1.02f,0x6a783d,6,i*.81f);
                }
                Loft(bank,crest,0x8a8175,0,false);
                Loft(crest,turf,0x777b51,0,false);
                Lid(turf,V(x,2.04f,z),0x768845);
            }
            public void Seurasaari(){
                Span(6.11f,-78.39f,39.9f,new[]{-56.8f,-42.35f,-29.24f,-15.58f,-1.47f,12.1f,26.35f},true);
                Span(6.11f,79.74f,133.2f,new[]{91.3f,125.6f},false);
                Landing(-3,60,P(14,61),P(13,50),P(10,37),P(7,32),P(2,34),P(-7,36),P(-14,40),
                    P(-22,46),P(-23,56),P(-19,73),P(-15,81),P(-7,85),P(3,87),P(10,88),P(14,79));
                Landing(4,141,P(19,146),P(16,138),P(12,134),P(9,128),P(1,128),P(-4,132),
                    P(-11,140),P(-14,146),P(-9,151),P(-2,153),P(11,154),P(17,151));
                Landing(0,-113,P(22,-114),P(21,-126),P(15,-143),P(9,-151),P(-4,-150),P(-14,-146),
                    P(-20,-137),P(-23,-119),P(-20,-97),P(-16,-92),P(-2,-83),P(3,-72),P(5,-66),
                    P(9,-70),P(14,-79),P(14,-86),P(18,-97));
                Path(4.79f,Gravel,2.104f,P(6.11f,39.9f),P(6.11f,79.74f));
                Path(4.88f,Gravel,2.104f,P(6.11f,133.2f),P(6.11f,142),P(8,153));
                Path(5.63f,Gravel,2.104f,P(6.11f,-78.39f),P(6,-110),P(4,-122),P(6,-148));
                Path(3.5f,Sand,2.069f,P(5,-104),P(-10,-112),P(-12,-125));
                Path(2.9f,Sand,2.081f,P(6,44),P(-6,44),P(-18,51));
                Tree(-9,53,11,4.4f,Fir,2);Tree(-15,64,9.55f,3.8f,Birch,2);
                Tree(-5,73,8.7f,3.25f,Alder,2);Tree(11,63,8.32f,3.4f,Oak,2);
                Tree(13,-99,10.8f,3.55f,Fir,2);Tree(16,-112,8.9f,3.71f,Birch,2);
                Tree(-8,-94,10.4f,4.2f,Fir,2);Tree(-16,-136,8.42f,3.4f,Alder,2);
                Lamp(2,55,2);Lamp(2,-85,2);Lamp(13,144,2);
                // Museum ticket hut. Glazed service hatch and a blue-grey folded
                // awning facing the footpath at the island end of the crossing.
                const float x=-1.74f,z=-99;
                Box(5.72f,4.41f,1.3f,2.27f,Flint,0,x,z);
                Box(5.4f,4.15f,2.27f,5.21f,0xa24b38,0,x,z);
                Box(5.67f,4.47f,5.2f,5.48f,Shell,0,x,z);
                Loft(Rect(6.73f,5.6f,5.48f,x,z),Rect(3.6f,.45f,6.83f,x,z),0x485759);
                for(int s=-1;s<=1;s+=2){
                    Box(.16f,4.26f,2.28f,5.21f,Shell,0,x+s*2.69f,z);
                    Box(5.51f,.18f,2.28f,5.21f,Shell,0,x,z+s*2.05f);
                    Box(3.85f,.096f,3.13f,4.77f,0x577171,1,x,z+2.158f*s);
                    Box(.11f,.17f,3.02f,4.85f,Shell,0,x,z+2.177f*s);
                }
                Box(.094f,2.74f,3.18f,4.71f,0x446662,1,x+2.813f,z);
                Box(.76f,3.09f,3.06f,3.22f,Shell,0,x+3.145f,z);
                Loft(Rect(1.58f,3.83f,4.62f,x+3.52f,z),Rect(.14f,3.85f,5.21f,x+2.94f,z),0x778a96);
                // Octagonal refreshment kiosk with a separate lantern roof.
                const float u=-7.85f,v=-123.5f;
                Drum(8,3.55f,3.48f,1.09f,2.2f,0xa09787,0,u,v);
                Drum(8,2.48f,2.46f,2.2f,3.27f,0xb98a56,0,u,v);
                Drum(8,2.67f,2.67f,3.27f,3.43f,Shell,0,u,v);
                Drum(8,2.32f,2.32f,3.43f,5.09f,0x587672,1,u,v);
                Drum(8,3.34f,3.34f,5.09f,5.37f,Shell,0,u,v);
                Drum(8,3.4f,.94f,5.37f,6.88f,0x4a665f,0,u,v);
                Drum(8,.83f,.83f,6.88f,7.48f,0xd0a577,0,u,v);
                Drum(8,1.11f,.12f,7.48f,8.33f,0x415a53,0,u,v);
                Drum(6,.081f,.022f,8.32f,8.94f,0xb7a376,0,u,v);
                if(!near)return;
                for(int i=0;i<8;i++){
                    float a=Tau*i/8;
                    var p=P(u,v)+Polar(2.36f,0,a);
                    Box(.194f,.19f,2.26f,5.19f,Shell,0,p.x,p.z,a);
                    Beam(p+Up*4.24f,p+Polar(.85f,5.18f,a),.077f,Shell,0,4);
                    Beam(p+Polar(1,5.37f,a),P(u,v)+Polar(.94f,6.89f,a),.062f,0x839687,0,4);
                }
                Seat(-8,-129,Pi,2.03f);Seat(-12,-128,2.54f,2.03f);
            }

            void ShoreWillow(float x,float z,float h,float r){
                Tree(x,z,h,r,Willow);
                if(!near)return;
                // Stems arch outward, then turn down. The short terminal
                // sprays break up the uneven lower fringe of the willow.
                for(int j=0;j<19;j++){
                    float a=j*Tau/19+.093f*Mathf.Cos(j*2.91f+x);
                    float reach=(.85f+.13f*Mathf.Cos(4.56f*j+z))*r;
                    float drop=h*(.16f+.091f*Mathf.Sin(j*4.81f+x));
                    var stem=P(x,z)+Polar(.42f*r,.626f*h,a);
                    var crook=P(x,z)+Polar(reach,.512f*h+.071f*h*Mathf.Cos(j*3.2f),a);
                    var tip=crook+Polar(r*.087f,-drop*1.95f,a+.16f);
                    var mid=(tip+crook)*.5f;
                    int tint=j%3==1?0x8a9c4d:0x7e9349;
                    Shoot(stem,crook+(crook-stem)*.18f,.10f,0x77643f);
                    Shoot(crook,tip,.061f,0x9a8845);
                    Foliage(mid,.076f*r,drop,.068f*r,a,tint,4);
                    Sprig(mid-Up*(drop*.63f),a+1.4f,.63f,tint+0x090502,0x967d43);
                }
            }
            void Reeds(float x,float z,int number){
                for(int i=0;i<number;i++){
                    float a=i*2.19f;
                    var basePoint=Polar(1.4f*Mathf.Sin(i*3.67f),-.08f,a)+P(x,z);
                    float h=1.22f+.41f*Mathf.Sin(i*7.6f+x);
                    int count=near?7:3;
                    for(int k=0;k<count;k++){
                        float angle=a+k*Tau/count;
                        var side=Polar(near?.092f:.185f,0,angle+Pi*.5f);
                        var tip=basePoint+Polar(.58f,h*(.67f+.23f*Mathf.Sin(k*6.8f)),angle);
                        Triangle(basePoint-side,basePoint+side,tip,k%2==1?0x8b914d:0x838344);
                    }
                    if(!near)continue;
                    var stalk=basePoint+Polar(.24f,h,a);
                    Beam(basePoint,stalk,.024f,0x7e8240,0,3);
                    Beam(stalk,stalk+.22f*Up,.047f,0x956533,0,4);
                }
            }
            public void Hesperia(){
                // The historic promenade, its bend to the south, and the
                // semicircular spur leading out to the bay-side rest area.
                Path(3.52f,0x86857d,.084f,P(10.7f,57),P(9.5f,21),P(9.8f,-24),P(11.5f,-35),P(14,-42),P(23.9f,-56));
                Path(3.51f,Gravel,.103f,P(14.28f,57),P(13.03f,21),P(13.34f,-24),P(15,-34),P(17.1f,-40),P(26.82f,-54));
                Path(2.72f,Sand,.12f,P(13,1),P(18,-.5f),P(24,-6.79f),P(25,-13.9f),P(20.32f,-21.84f),P(13.51f,-25.12f));
                Path(2.52f,Gravel,.071f,P(-4,-56),P(5,-49),P(16,-42));
                // The bank stays open at the centre. Dark rocks give way to
                // reed beds at either side of the view across the bay.
                for(int j=0;j<21;j++){
                    float z=-44+4.78f*j;
                    float x=31.23f+2.93f*Mathf.Cos((z-12)*.064f)+1.04f*Mathf.Sin(7.4f*j);
                    float d=2.68f+.68f*Mathf.Sin(4.3f*j);
                    Rock(x,z,1.7f,d,.37f+.162f*Mathf.Sin(2.73f*j),j%2==1?0x969079:0x878474);
                    if(j%2==0 && (z< -21 || z> -5))Reeds(x-.13f,z,12);
                    if(near && j<20)Rock(x-.76f,z+2.61f,1.36f,1.13f,.39f,0xa0988a);
                }
                ShoreWillow(25.51f,12.62f,12.15f,5.4f);
                ShoreWillow(22.2f,39.62f,13.57f,5.94f);
                ShoreWillow(24,-35.2f,10.64f,4.95f);
                Tree(19,27,11,4.2f,Alder);
                Tree(24,51,9.5f,3.67f,Birch);
                Tree(2,47,16,5.7f,Oak);Tree(-8,49,14.91f,4.87f,Birch);
                Tree(-14,38,12.8f,4.35f,Birch);Tree(-28,43,11.3f,4.56f,Alder);
                Tree(-29.96f,14,15.46f,6.02f,Oak);Tree(-25,-5,13.34f,4.8f,Oak);
                Tree(-31,-26,14.31f,4.67f,Birch);Tree(-23,-39,12.45f,4.8f,Alder);
                Tree(-12,-46,14,4.32f,Oak);Tree(1,-32,13.18f,5.55f,Linden);
                Tree(-2,12,7.91f,4.14f,Apple);Tree(-5,4,6.71f,3.09f,Apple);
                Tree(-4,-8,7.13f,3.42f,Apple);Tree(1,-17,7.28f,3.44f,Apple);
                // Soft arcs of lilac, rose and low honeysuckle.
                for(int group=0;group<3;group++)for(int j=0;j<9;j++){
                    float a=j*.29f+group*1.2f;
                    float x=(group==0?-16:group==1?-21:20)+4.02f*Mathf.Cos(a);
                    float z=(group==0?29:group==1?-21:-10)+5.06f*Mathf.Sin(a);
                    int bloom=group==0?Lilac:group==1?0xe1c586:Rose;
                    float r=group==2?.75f:1.17f;
                    Foliage(V(x,r*.61f,z),r*1.1f,r*.8f,r,a,j%3==1?0x618044:0x54703d,5);
                    if(!near)continue;
                    for(int i=0;i<5;i++){
                        var p=V(x,r*1.13f,z)+Polar(r*.68f,r*.13f*Mathf.Cos(7*i),i*2.61f);
                        Oval(p,.295f,.29f,.275f,bloom-(i%3)*0x0a0a0a,5);
                    }
                }
                Seat(17,17,Pi*.5f);Seat(16.9f,21,Pi*.5f);Seat(17.5f,46,Pi*.5f);
                Seat(27.54f,-9.55f,Pi*.45f);Seat(27.33f,-15.08f,Pi*.56f);
                Seat(21.35f,-24.69f,Pi*.64f);Seat(21.5f,-41.67f,Pi*.7f);
                Lamp(7.36f,44);Lamp(7.16f,15);Lamp(7.3f,-13);Lamp(10.8f,-41);
            }
        }
    }
}
