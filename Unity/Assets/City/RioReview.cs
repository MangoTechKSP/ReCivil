using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        const int RioConcrete=0xb6b3a8, RioStone=0xe2d5bd, RioReveal=0x384448, RioBronze=0x695747;

        private bool BuildRioReview(SurveyMark b){
            float saved=yaw;
            switch(b.Id){
                case "OSM30988647": RioEdise(b);break;
                case "OSM30775735": RioEdserj(b);break;
                case "OSM460247061": RioCaixa(b);break;
                case "OSM169404587": RioANoite(b);break;
                case "OSM181375555": RioAlmirante(b);break;
                case "OSM1228853764": RioAthayde(b);break;
                case "OSM40558314": RioDePaoli(b);break;
                case "OSM262402785": RioOdeon(b);break;
                case "OSM51051978": RioPedroErnesto(b);break;
                case "OSM1229035013": RioLibrary(b);break;
                case "OSM281119191": RioGarage(b);break;
                case "OSM284156332":
                case "OSM284156331": RioSenado(b);break;
                default:return false;
            }
            yaw=saved;
            return true;
        }

        // Survey coordinates are already east/north. Draw shells and caps in
        // this frame, then turn the local detail axes towards the street.
        void RioShell(SurveyMark b,float lo,float hi,int colour,int style=0,int floors=0,int cap=0,float scale=1){
            float u=0;
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i]*scale,lo);
                var c=Batch.P(b.Plan[(i+1)%b.Plan.Length]*scale,lo);
                var up=Vector3.up*(hi-lo);
                float span=(c-a).magnitude;
                m.Face(World(a),World(c),World(c+up),World(a+up),colour,style,span,
                    floors>0?floors*(style==2?3.25f:3.9f):hi-lo,0,u);
                u+=span;
            }
            if(cap==0)return;
            Vector3 P(int i)=>World(Batch.P(b.Plan[b.Cap[i]]*scale,hi));
            for(int i=0;i<b.Cap.Length;i+=3)m.Tri(P(i),P(i+1),P(i+2),cap);
        }
        void RioTrim(SurveyMark b,float lo,float hi,float depth,int colour,float scale=1){
            for(int i=0;i<b.Plan.Length;i++){
                var a=b.Plan[i]*scale;var d=b.Plan[(i+1)%b.Plan.Length]*scale-a;
                var c=a+d*.5f;
                Box(d.magnitude+.045f,depth,lo,hi,colour,0,c.x,c.y,Mathf.Atan2(d.y,d.x));
            }
        }
        // A suspended floor needs a soffit as well as the normal upward cap.
        void RioSoffit(float w,float d,float h,float x=0,float z=0){
            var p=Rect(w,d,h,x,z);
            Quad(p[3],p[2],p[1],p[0],0x65655f);
        }
        // Give the two pre-war office blocks a punched window rhythm.
        // The narrow bevels at corners remain solid masonry.
        void RioWindows(SurveyMark b,float lo,float hi,int rows,float pitch,float scale=1){
            float rise=(hi-lo)/rows;
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i]*scale,0);
                var d=Batch.P(b.Plan[(i+1)%b.Plan.Length]*scale,0)-a;
                if(d.magnitude<pitch*.9f)continue;
                int bays=Mathf.Max(1,Mathf.RoundToInt(d.magnitude/pitch));
                var unit=d/bays;var n=Vector3.Cross(unit.normalized,Vector3.up);
                for(int j=0;j<bays;j++)for(int k=0;k<rows;k++){
                    var p=a+unit*(j+.22f)+n*.062f+Vector3.up*(lo+rise*(k+.19f));
                    var q=p+unit*.56f;
                    var up=Vector3.up*(rise*.64f);
                    int col=(j+k*7)%5==0?0x655d53:0x42494a;
                    Quad(p,q,q+up,p+up,col,3);
                    if(far)continue;
                    var sill=p-unit*.06f+n*.17f;
                    Quad(sill,sill+unit*.68f,q+unit*.06f,p-unit*.06f,0xeee0c4);
                    Quad(p-Vector3.up*.12f+n*.17f,q-Vector3.up*.12f+n*.17f,q+n*.17f,p+n*.17f,0xc9b69b);
                }
            }
        }

        void RioEdise(SurveyMark b){
            // Nine 25 m squares over a 12.5 m grid. Leave actual, navigable
            // terrace voids on the alternate cross and H-shaped office floors.
            RioShell(b,-2,.55f,0x8d8983,0,0,RioConcrete);
            yaw+=19.7f*Mathf.Deg2Rad;
            float h=b.Height,baseY=h*.112f,top=h*.829f,step=(top-baseY)/5;
            Box(25,25,.5f,baseY,0x4b5452,3);
            for(int i=0;i<6;i++)for(int j=0;j<6;j++){
                float x=(i-2.5f)*12.5f,z=(j-2.5f)*12.5f;
                Box(1.75f,.87f,.55f,top,0xadafa9,0,x,z);
                if(!far)Box(.87f,1.75f,.55f,top,0xc2c4bf,0,x,z);
            }
            bool Office(int k,int x,int z){
                if(k==5)return true;
                return k%2==0?x==0 || z==0:k==1?x!=0 || z==0:z!=0 || x==0;
            }
            for(int k=0;k<5;k++){
                float lo=baseY+step*k,hi=lo+step;
                for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
                    float x=i*25,z=j*25;
                    if(!Office(k,i,j)){
                        if(k==0)continue;
                        // Garden bed inside the exposed slab, with a low kerb
                        // and small groups of shrubs below the steel sunshades.
                        Box(24.9f,24.9f,lo-.4f,lo+.26f,0x9c9b8e,0,x,z);
                        Box(19,5.5f,lo+.27f,lo+.49f,0x587149,0,x,z+7.8f*(j==0?-1:j));
                        if(!far)for(int t=-1;t<=1;t++)
                            Drum(7,2.4f,1.78f,lo+.46f,lo+1.56f+.3f*t,0x4e6949,0,x+5*t,z+7.8f*(j==0?-1:j));
                        continue;
                    }
                    Box(25,25,lo,hi-.56f,0x687478,3,x,z);
                    Box(25,25,hi-.56f,hi,0xa6aaa8,0,x,z);
                    if(k==0 || !Office(k-1,i,j))RioSoffit(25,25,lo,x,z);
                    if(far)continue;
                    if(j==1)for(int n=0;n<12;n++){
                        float y=lo+.37f+n*(step-.85f)/12;
                        Box(25,.77f,y,y+.145f,0xb6bcb9,0,x,z+12.72f);
                    }
                    if(i==0)continue;
                    for(int n=0;n<11;n++)for(int f=0;f<4;f++){
                        float y=lo+f*(step-.56f)/4;
                        float p=z+(n-5)*(25f/11);
                        int tint=(n*5+f*3+k)%7;
                        // Independently angled aluminium shutters on each level.
                        Box(.83f,1.58f,y+.12f,y+(step-.56f)/4-.09f,
                            tint<2?0x8a9192:tint<5?0xb5bbbb:0xc9cccc,0,x+i*12.86f,p,(tint-3)*.21f);
                    }
                }
            }
            RioSoffit(75,75,top);
            Box(75,75,top,top+3,0x555d5e,3);
            Box(75.4f,75.4f,top+3,h-3.2f,0xa19e95);
            Box(74.4f,74.4f,h-3.2f,h-2.65f,0x64655e);
            Box(75,75,h-2.65f,h-2,0xb7b5a9);
            Box(28,25,h-2,h,0x999b96);
            for(int s=-1;s<=1;s+=2){
                Box(43,.28f,h-9,h-7.27f,0x393e40,0,-s*9,s*37.75f);
                Box(.28f,43,h-9,h-7.27f,0x393e40,0,s*37.75f,s*9);
                if(!far)for(int i=-16;i<=16;i++){
                    Box(.17f,.23f,top+3,h-9.3f,0x918f87,0,i*2.2f,37.77f*s);
                    Box(.23f,.17f,top+3,h-9.3f,0x918f87,0,37.77f*s,i*2.2f);
                }
            }
        }

        void RioEdserj(SurveyMark b){
            // The four glass elevations cantilever well clear of a single
            // concrete service core. There is no perimeter colonnade here.
            float h=b.Height,y=h*.116f;
            RioShell(b,-1.8f,.48f,0x77736a,0,0,0xa19c8e);
            RioShell(b,y,y+.69f,0x363937);
            RioShell(b,y+.69f,h-1.58f,0x394d57,3,b.Floors-1,0x858887);
            RioShell(b,h-1.58f,h,0x464d50,0,0,0x818480);
            RioTrim(b,h-.38f,h,.35f,0x323d42);
            yaw+=20.2f*Mathf.Deg2Rad;
            RioSoffit(42.5f,42.5f,y);
            Box(19,19,.49f,y,0x716656);
            Box(19.3f,18,.53f,y*.62f,0x323c41,3);
            Box(16,16,h-.04f,h+.04f,0x5e686a);
            if(!far)for(int j=-2;j<=2;j++)
                Box(.27f,14,h+.04f,h+.12f,0xb0b5b0,0,j*2.88f,0);
            for(int s=-1;s<=1;s+=2){
                int count=far?14:28;
                for(int i=0;i<=count;i++){
                    float d=(i-count*.5f)*42.49f/count;
                    Box(.124f,.42f,y,h,0x1f2b32,0,d,s*21.29f);
                    Box(.42f,.124f,y,h,0x1f2b32,0,s*21.29f,d);
                }
                if(!far)for(int t=1;t<b.Floors-1;t++){
                    float f=Mathf.Lerp(y+.68f,h-1.58f,t/(b.Floors-1f));
                    Box(42.55f,.15f,f-.14f,f+.13f,0x29353a,0,0,s*21.3f);
                    Box(.15f,42.55f,f-.14f,f+.13f,0x29353a,0,s*21.3f,0);
                }
            }
        }

        void RioAlmirante(SurveyMark b){
            // The mapped arc is the southeast return (points 6 through 9).
            // The granite lattice stops at level ten on the straight faces.
            float h=b.Height,plinth=6.6f,divide=h*10/36,roof=h-3.25f;
            RioShell(b,-1,plinth,0x36514c,3,1);
            RioShell(b,plinth,roof,0x4e7975,3,34,0x7d8985);
            RioTrim(b,roof-.4f,roof+.76f,.37f,0xc5cfcc);
            for(int i=0;i<b.Plan.Length;i++){
                var p=Batch.P(b.Plan[i],0);
                var v=Batch.P(b.Plan[(i+1)%b.Plan.Length],0)-p;
                var mid=p+v*.5f;var n=Vector3.Cross(v.normalized,Vector3.up);
                float w=v.magnitude,ang=Mathf.Atan2(v.z,v.x);
                bool arc=i>=6 && i<9;
                void Band(float y,float thick,float edge,float depth,int col){
                    var at=mid+n*edge;
                    Box(w+.09f,depth,y,y+thick,col,0,at.x,at.z,ang);
                }
                Band(plinth-.6f,.5f,arc?1.2f:.4f,arc?2.65f:1.02f,0xc1c2ae);
                if(arc)Band(plinth-.11f,.11f,2.5f,.18f,0xbad0dd);
                int bays=Mathf.Max(1,Mathf.RoundToInt(w/3.4f));
                for(int k=0;k<bays;k++){
                    var r=p+v*((float)k/bays)+n*.1f;
                    if(!arc)Box(.5f,.49f,.02f,divide,0xb9b5a8,0,r.x,r.z,ang);
                    if(!far || k%2==0)Box(.153f,.29f,arc?.1f:divide,roof,0xacc1b9,0,r.x,r.z,ang);
                }
                for(int k=0;k<34;k++){
                    float y=plinth+k*(roof-plinth)/34;
                    bool stone=!arc && y<divide;
                    if(far && !stone && k%8!=0)continue;
                    Band(y,stone?.79f:.32f,.075f,stone?.36f:.20f,stone?0xbab8ab:0x72948c);
                }
            }
            yaw+=19.5f*Mathf.Deg2Rad;
            Box(28,13,roof,h-.34f,0x718581,0,-5,-3);
            Box(28.3f,13.3f,h-.34f,h,0xb7c3bb,0,-5,-3);
            Box(10,20,roof,h-1,0x83928f,0,14,5);
        }

        void RioAthayde(SurveyMark b){
            // Dark, close-set glazing on the broad faces, nearly blind pale
            // stone ends with one deep vertical slot and a solid attic slab.
            float h=b.Height,p=9.3f,r=h-5;
            RioShell(b,-1,p,RioStone,0,0,RioConcrete);
            yaw+=50*Mathf.Deg2Rad;
            Box(60.45f,27,p,r,0x37454e,3);
            Box(60.7f,27.3f,r,h-.61f,0xd7cfbb);
            Box(60.95f,27.47f,h-.61f,h,0xb5b4ac);
            for(int s=-1;s<=1;s+=2){
                for(int u=-1;u<=1;u+=2){
                    Box(1.03f,11.42f,p,r,0xcbbfae,0,29.95f*s,7.77f*u);
                    if(!far)for(int j=1;j<10;j++){
                        float y=p+j*(r-p)/10;
                        Box(.1f,11.4f,y,y+.105f,0x9e968a,0,30.48f*s,7.77f*u);
                    }
                }
                Box(.19f,4.1f,p,r,0x243137,3,30.24f*s);
                for(int i=-12;i<=12;i++){
                    Box(.36f,.69f,p,r,0xbfb9ab,0,i*2.46f,13.74f*s);
                    if(!far)for(int j=1;j<27;j+=2){
                        float y=p+(r-p)*j/27;
                        var x=i*2.46f;
                        Box(.44f,.85f,y-.24f,y+.24f,0xe2d8c3,0,x,13.75f*s);
                    }
                }
                for(int j=1;j<27;j++){
                    if(far && j%6!=0)continue;
                    float y=p+(r-p)*j/27;
                    Box(59.2f,.22f,y-.16f,y+.16f,0x212d34,0,0,13.59f*s);
                }
                Box(16,.35f,.15f,6.7f,0x303d42,3,0,s*13.66f);
                if(!far)for(int j=-3;j<=3;j++)
                    Box(.29f,.47f,.12f,6.7f,0xbaa993,0,j*2.17f,s*13.87f);
            }
        }

        void RioDePaoli(SurveyMark b){
            // Two long strip-window walls meet short stone ends over the
            // covered shopfront. OSM captures the diagonal property line.
            float h=b.Height,p=6.9f,top=h-2.74f;
            RioShell(b,-2,.31f,0x958d80,0,0,0xbfb5a3);
            RioShell(b,.31f,p,0x443e38,3,1,0x77726c,.85f);
            RioShell(b,p,top,0x455762,3,b.Floors-2,0x80827f);
            RioTrim(b,top-.47f,top+.39f,.58f,0xd6d2c8);
            Box(25,8,top,h,0xadaca3,0,7,-4);
            for(int j=0;j<b.Cap.Length;j+=3){
                Vector3 Q(int k)=>World(Batch.P(b.Plan[b.Cap[j+k]],p));
                m.Tri(Q(2),Q(1),Q(0),0x8e8b80);
            }
            for(int i=0;i<b.Plan.Length;i++){
                var a=b.Plan[i];var d=b.Plan[(i+1)%b.Plan.Length]-a;
                var c=a+d*.5f;
                float ang=Mathf.Atan2(d.y,d.x),w=d.magnitude;
                if(i==0 || i==3){
                    int cols=Mathf.RoundToInt(w/2.1f);
                    for(int k=0;k<cols;k++){
                        if(far && k%3!=0)continue;
                        var pt=a+d*((k+.5f)/cols);
                        Box(.15f,.39f,p,top,0xc0c1b7,0,pt.x,pt.y,ang);
                    }
                    for(int k=0;k<b.Floors-2;k++){
                        float y=Mathf.Lerp(p,top,k/(b.Floors-2f));
                        Box(w,.47f,y,y+1.21f,0x8cb7b7,0,c.x,c.y,ang);
                    }
                }else{
                    Box(w+.01f,.73f,p,top,0xc6c1b4,0,c.x,c.y,ang);
                    if(!far)for(int k=1;k<w/2.68f;k++){
                        var pt=a+d*(k*2.68f/w);
                        Box(.43f,.79f,p,top,0x625f5b,0,pt.x,pt.y,ang);
                    }
                }
                int n=Mathf.RoundToInt(w/5);
                for(int t=0;t<n;t++){
                    var q=(a+d*((t+.5f)/n))*.951f;
                    Box(.76f,.92f,.29f,p,0x938d84,0,q.x,q.y,ang);
                }
            }
        }

        void RioSenado(SurveyMark b){
            bool a=b.Id=="OSM284156332";
            float h=b.Height,p=8,top=h-4.2f;
            RioShell(b,-1,p,0x455c5a,3,2,0x949e93);
            RioShell(b,p,top,0x385e71,3,b.Floors-2,0x889391);
            RioTrim(b,p-.75f,p+.26f,.96f,0xc3c4b9);
            RioTrim(b,top-.83f,top+.37f,.65f,0xbac2bf);
            for(int i=0;i<b.Plan.Length;i++){
                var v=b.Plan[i];var d=b.Plan[(i+1)%b.Plan.Length]-v;
                var c=v+d*.5f;
                float ang=Mathf.Atan2(d.y,d.x),w=d.magnitude;
                bool tile=w<13 && w>4;
                if(tile)Box(w+.01f,.67f,p,top,0xbdbfb5,0,c.x,c.y,ang);
                int n=Mathf.Max(1,Mathf.RoundToInt(w/2.07f));
                for(int k=0;k<n;k++){
                    if(far && k%5!=0)continue;
                    var q=v+d*((float)k/n);
                    bool fin=k%5==0;
                    Box(fin?.94f:.118f,fin?1.02f:.35f,p,fin?top+.61f:top,fin?0xe0dfd9:0x869998,0,q.x,q.y,ang);
                    if(!far && k%3==0)Box(.43f,.57f,.1f,p,RioConcrete,0,q.x,q.y,ang);
                }
                if(!far && !tile)for(int j=1;j<b.Floors-2;j++){
                    float y=Mathf.Lerp(p,top,j/(b.Floors-2f));
                    Box(w,.26f,y-.22f,y+.21f,0x91a9a5,0,c.x,c.y,ang);
                }
            }
            yaw+=(a?-26:154)*Mathf.Deg2Rad;
            Box(20,14,top,h-.36f,0x9faeaa,0,-4,3);
            Box(20.37f,14.43f,h-.36f,h,0xc2c8bf,0,-4,3);
            if(!far)for(int j=-2;j<=2;j++){
                Box(2.45f,4.8f,top,top+1.6f,0xb2b4ac,0,8,j*5);
                Drum(8,.87f,.87f,top+1.6f,top+1.73f,RioReveal,0,8,j*5);
            }
        }

        // Shallow voussoirs and dark reveals read even on untextured meshes.
        // The arch is oriented along local +Z and starts at sill level.
        void RioArch(float x,float z,float sill,float crown,float width,int frame,int shade){
            float radius=width*.5f,spring=crown-radius;
            int n=far?5:10;
            Vector3 Point(float angle,float r)=>V(x+r*Mathf.Cos(angle),spring+r*Mathf.Sin(angle),z);
            var foot=V(x,spring,z);
            Quad(V(x-radius,sill,z),V(x+radius,sill,z),V(x+radius,spring,z),V(x-radius,spring,z),shade);
            for(int i=0;i<n;i++){
                float a=i*Mathf.PI/n,d=(i+1)*Mathf.PI/n;
                m.Tri(World(foot),World(Point(a,radius)),World(Point(d,radius)),shade);
                if(!far)Quad(Point(a,radius),Point(a,radius+.18f),Point(d,radius+.18f),Point(d,radius),frame);
            }
            if(far)return;
            Box(.115f,.16f,sill,crown,frame,0,x,z+.06f);
            Box(width,.17f,spring-.078f,spring+.078f,frame,0,x,z+.065f);
            for(int s=-1;s<=1;s+=2)
                Box(.19f,.19f,sill,spring,frame,0,x+s*(radius+.084f),z);
            Box(width+.58f,.41f,sill-.19f,sill,frame,0,x,z);
        }
        void RioColumn(float x,float z,float y,float end,float radius){
            int s=far?6:10;
            Drum(s,radius,radius*.83f,y+.28f,end-.39f,0xe1d7bf,0,x,z);
            Box(radius*2.83f,radius*2.83f,end-.39f,end,0xece1c8,0,x,z);
            Box(radius*2.78f,radius*2.78f,y,y+.28f,RioStone,0,x,z);
            if(far)return;
            Drum(12,radius*.88f,radius*1.43f,end-.94f,end-.39f,0xcbbba0,0,x,z);
            Drum(12,radius*1.27f,radius,y+.28f,y+.58f,0xcbbb9e,0,x,z);
        }

        void RioANoite(SurveyMark b){
            float h=b.Height,baseY=13.4f,attic=h-12.9f;
            RioShell(b,-1.4f,baseY,0xc3b6a5,2,3);
            RioShell(b,baseY,attic,0xd7cbb7,0,0,0xbdb19d);
            RioWindows(b,baseY,attic,17,3.36f);
            RioTrim(b,baseY-.76f,baseY,.96f,0xe3d6bd);
            RioTrim(b,attic-1.1f,attic,.84f,RioStone);
            yaw-=19.02f*Mathf.Deg2Rad;
            // Broad central bay and the paired projecting stair-step ends.
            Box(66.1f,18.92f,attic,h-7.83f,0xd2c4ae,2);
            Box(66.66f,19.46f,h-7.83f,h-7.2f,RioStone);
            Box(58,17.1f,h-7.2f,h-3.56f,0xcbbba2,2);
            Box(58.5f,17.5f,h-3.56f,h-3.13f,RioStone);
            Box(26,13,h-3.13f,h-.4f,0xb8b1a1);
            Box(26.56f,13.55f,h-.4f,h,0xd4c8af);
            for(int s=-1;s<=1;s+=2){
                for(int j=-10;j<=10;j++){
                    bool broad=j%5==0 || Mathf.Abs(j)==9;
                    float x=j*3.3f,z=s*10.22f;
                    Box(broad?.83f:.41f,broad?.94f:.6f,baseY,attic-.43f,0xe0d4bf,0,x,z);
                    if(broad){
                        Box(1.24f,1.07f,attic-1.4f,attic+1.01f,0xd4c3a7,0,x,z);
                        Box(.71f,.76f,attic+.93f,attic+1.61f,0xd4c3a7,0,x,z);
                    }
                }
                for(int j=-2;j<=2;j++)
                    Box(.73f,.67f,baseY,attic,0xe7d9c4,0,34.12f*s,j*3.55f);
                for(int k=-6;k<=6;k++){
                    float x=k*5.11f;
                    Box(.92f,1,0,baseY,0xe4d8c4,0,x,10.33f*s);
                    if(!far)Box(1.25f,1.16f,0,1.37f,0xa29889,0,x,10.3f*s);
                }
                if(!far)for(int k=1;k<17;k++){
                    float y=Mathf.Lerp(baseY,attic,k/17f);
                    Box(67.94f,.31f,y-.09f,y+.1f,0xbfb199,0,0,s*10.26f);
                }
            }
            Box(13,1.22f,.05f,7.38f,0x51463b,0,0,10.8f);
            Box(14,2.6f,7.38f,7.94f,0xd4c6ac,0,0,11);
            for(int j=-2;j<=2;j++)Box(.42f,.61f,0,7.38f,RioStone,0,j*3,11.37f);
        }

        void RioOdeon(SurveyMark b){
            float h=b.Height,cap=h-6.1f;
            RioShell(b,-1,13.5f,0xc7ad90,0,0,RioConcrete);
            RioShell(b,13.5f,cap,0xe1d3b9,0,0,0xaca293);
            RioWindows(b,13.5f,cap,8,3.16f);
            RioTrim(b,13.2f,13.77f,.83f,0xf1dfbf);
            RioTrim(b,cap-.65f,cap,.82f,0xe6d3ae);
            RioShell(b,cap,h-1.2f,0xd1bfa5,0,0,0x827a6e,.91f);
            RioWindows(b,cap,h-1.2f,1,3.16f,.91f);
            RioTrim(b,h-1.32f,h,.54f,RioStone,.91f);
            yaw+=19*Mathf.Deg2Rad;
            for(int s=-1;s<=1;s+=2){
                RioArch(s*9.32f,21.85f,4.13f,10.45f,3.15f,RioStone,RioReveal);
                for(int j=0;j<3;j++){
                    float x=s*(4.96f+j*3.38f);
                    Box(.61f,.85f,4.17f,cap,0xecdaba,0,x,21.81f);
                    if(!far)Box(.91f,1.06f,cap-1.83f,cap-.54f,RioStone,0,x,21.84f);
                }
                // Return onto the long side wall of the rounded corner parcel.
                float side=s>0?14.29f:-13.38f;
                Box(.4f,31,.2f,4.06f,RioReveal,3,side,3.5f);
                for(int j=0;j<8;j++){
                    float z=j*4.05f-10.8f;
                    Box(.44f,2.16f,5.4f,10.9f,RioReveal,0,side,z);
                    Box(.79f,.48f,4,cap-.3f,RioStone,0,side,z-1.64f);
                }
                for(int j=1;j<=6;j++){
                    float y=13.5f+j*(cap-13.5f)/8;
                    Box(10.3f,.97f,y-.28f,y+.15f,RioStone,0,3.14f*s,22.06f);
                }
            }
            Box(12.3f,1.3f,.22f,9.62f,0x3f4142,3,0,22.17f);
            for(int j=-2;j<=2;j++)Box(.57f,1.42f,.19f,9.65f,0xe2cdab,0,j*2.88f,22.29f);
            Box(13,3.06f,3.45f,4.26f,0x4d4841,0,0,23.16f);
            Box(12.5f,1.88f,9.33f,9.74f,0xe1c7a0,0,0,22.38f);
            // Individually drawn channel letters, on a separate marquee rail.
            Box(10.8f,.35f,9.74f,9.97f,RioBronze,0,0,23.17f);
            if(far)return;
            for(int j=0;j<5;j++){
                float x=2.14f*(j-2);
                void Stroke(float a,float c,float d,float e){
                    Beam(V(x+a,9.95f+c,23.33f),V(x+d,9.95f+e,23.33f),.166f,0xb02927,0,5);
                }
                if(j==0 || j==3)for(int i=0;i<10;i++){
                    float a=Turn*i/10,d=Turn*(i+1)/10;
                    Stroke(.76f*Mathf.Cos(a),1+Mathf.Sin(a),.76f*Mathf.Cos(d),1+Mathf.Sin(d));
                }else{
                    Stroke(-.65f,0,-.65f,2);
                    if(j==4){Stroke(-.65f,2,.65f,0);Stroke(.65f,0,.65f,2);}
                    else if(j==2)for(int i=0;i<3;i++)Stroke(-.65f,i,.65f,i);
                    else{
                        Stroke(-.65f,2,.31f,2);Stroke(.31f,2,.73f,1.5f);
                        Stroke(.73f,1.5f,.73f,.5f);Stroke(.73f,.5f,.31f,0);Stroke(.31f,0,-.65f,0);
                    }
                }
            }
        }

        void RioCaixa(SurveyMark b){
            // The Castello Branco office block occupies the irregular upper
            // plate at Av. Chile 230. Carry its recesses right up to the roof.
            float h=b.Height,p=7.5f,r=h-3.32f;
            RioShell(b,-1.1f,.47f,RioConcrete,0,0,0xa9a49b);
            RioShell(b,.47f,p,0x554f47,3,2,0xaca799,.9f);
            RioShell(b,p,r,0x454e52,3,b.Floors-2,0x85877d);
            RioTrim(b,r-.68f,r+.49f,.43f,0xb3aea3);
            RioTrim(b,p-.78f,p+.25f,.76f,0xbcb5a4);
            for(int i=0;i<b.Plan.Length;i++){
                var a=b.Plan[i];var d=b.Plan[(i+1)%b.Plan.Length]-a;
                var c=a+d*.5f;
                float angle=Mathf.Atan2(d.y,d.x),w=d.magnitude;
                if(w<9){
                    Box(w,.61f,p,r,0xaaa391,0,c.x,c.y,angle);
                    continue;
                }
                int bays=Mathf.Max(2,Mathf.RoundToInt(w/3.21f));
                for(int j=0;j<=bays;j++){
                    var q=a+d*((float)j/bays);
                    Box(.55f,1.21f,.47f,r+.51f,0xbfb9aa,0,q.x,q.y,angle);
                    if(!far && j<bays){
                        var mid=q+d*(.5f/bays);
                        Box(.17f,.48f,p,r,0x828580,0,mid.x,mid.y,angle);
                    }
                }
                for(int k=1;k<b.Floors-2;k++){
                    if(far && k%4!=0)continue;
                    float y=Mathf.Lerp(p,r,k/(b.Floors-2f));
                    Box(w,.35f,y-.49f,y+.42f,0x838784,0,c.x,c.y,angle);
                }
            }
            yaw+=19.95f*Mathf.Deg2Rad;
            Box(26,12,r,h-.56f,0x95938a);
            Box(26.6f,12.5f,h-.56f,h,0xbbb6ab);
            // External escape stair in the narrow projecting return.
            Box(3.56f,4.63f,.43f,r+.58f,0x655f56,0,20.61f,-1.17f);
            if(!far)for(int i=0;i<b.Floors-2;i++){
                float lo=Mathf.Lerp(p,r,i/(b.Floors-2f)),hi=Mathf.Lerp(p,r,(i+1)/(b.Floors-2f));
                Box(3.85f,5,lo,lo+.23f,0xbab5a8,0,20.72f,-1.17f);
                Beam(V(22.56f,lo,-3.25f),V(22.56f,hi,.87f),.134f,0xb2b5ae,0,4);
            }
        }

        void RioGarage(SurveyMark b){
            // Only the garage polygon is in this mark. Keep the office towers
            // off this parcel and open the four upper decks to the air.
            float h=b.Height,p=5.4f,rise=(h-p)/4;
            RioShell(b,-1,p,0x827e72,0,0,0x88877e);
            RioShell(b,p,h-1.14f,0x343d40,0,0,RioConcrete,.86f);
            yaw+=19.72f*Mathf.Deg2Rad;
            Box(17,.6f,.15f,4.18f,0x2a393e,3,0,-15.59f);
            for(int k=0;k<=4;k++){
                float y=p+rise*k;
                Box(92.95f,31,y-.56f,y,0xb6b4a9);
                RioSoffit(92.95f,31,y-.56f);
                if(k==4)break;
                for(int s=-1;s<=1;s+=2){
                    Box(92.77f,.29f,y,y+.92f,0x909f95,0,0,15.37f*s);
                    Box(.29f,30.64f,y,y+.92f,0x909f95,0,46.26f*s);
                    if(!far)for(int j=1;j<=3;j++){
                        float level=y+.93f+.33f*j;
                        Box(92.77f,.29f,level,level+.115f,Steel,0,0,15.37f*s);
                        Box(.29f,30.64f,level,level+.115f,Steel,0,46.26f*s);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2){
                for(int i=-7;i<=7;i++)
                    Box(.74f,.74f,.21f,h-.11f,RioConcrete,0,i*6.49f,14.92f*s);
                for(int k=-1;k<=1;k++)
                    Box(.74f,.74f,p,h-.3f,RioConcrete,0,s*45.43f,k*7.46f);
                Box(90,1.13f,h-.09f,h+.04f,0x8f9588,0,0,14.45f*s);
                Box(1.04f,29,h-.09f,h+.04f,0x8f9588,0,s*44.6f,0);
            }
        }

        void RioPedroErnesto(SurveyMark b){
            float h=b.Height,baseY=h*.396f,roof=h*.797f;
            RioShell(b,-1,baseY,0xc7b9a1);
            RioShell(b,baseY,roof,0xe2d8c6,0,0,0xa6a39a);
            RioTrim(b,baseY-.35f,baseY+.23f,.56f,0xeae1cf);
            RioTrim(b,roof-.65f,roof+.13f,.86f,0xf0e4ce);
            yaw-=56*Mathf.Deg2Rad;
            // Recessed upper loggia behind five pairs of monumental columns.
            Box(24.2f,.26f,baseY+.19f,roof-.59f,0x5c554d,0,0,18.86f);
            Box(26.77f,3.29f,baseY-.33f,baseY+.13f,0xf0e6d5,0,0,19.95f);
            Box(27.2f,3.48f,roof-.8f,roof+.5f,RioStone,0,0,19.96f);
            for(int j=-2;j<=2;j++){
                for(int d=-1;d<=1;d+=2)RioColumn(5.84f*j+d*.62f,20.64f,baseY+.1f,roof-.72f,.445f);
                RioArch(5.19f*j,18.91f,1.55f,baseY-.89f,3.26f,RioStone,Mathf.Abs(j)==2?0x5c554d:0x352d26);
            }
            for(int j=0;j<(far?3:10);j++){
                int count=far?3:10;
                float depth=5f/count;
                Box(21.86f,depth+.04f,-.03f,1.64f*(count-j)/count,0xbcb09b,0,0,18.74f+depth*(j+.5f));
            }
            Box(31,19,roof,roof+.64f,0x94938e,0,0,-5);
            Loft(Rect(20,15,roof+.64f,0,-5),Rect(15,10,roof+1.54f,0,-5),0x888c86);
            for(int s=-1;s<=1;s+=2){
                float x=17.66f*s;
                RioArch(x,19.95f,.37f,baseY-1,3.55f,RioStone,0x514a41);
                RioArch(x,19.97f,baseY+.36f,roof-1.32f,3.32f,RioStone,0x575650);
                Box(9,9.03f,roof,roof+.58f,RioStone,0,x,14.87f);
                Loft(Rect(8.68f,8.43f,roof+.58f,x,14.87f),Rect(5.43f,5.5f,h-2.2f,x,14.87f),0x918a77);
                Box(5.59f,5.62f,h-2.2f,h-.49f,0x686058,0,x,14.87f);
                for(int t=-1;t<=1;t+=2)for(int d=-1;d<=1;d+=2)
                    Box(.51f,.51f,h-2.2f,h-.49f,RioStone,0,x+t*2.7f,14.87f+d*2.69f);
                Box(6.17f,6.1f,h-.49f,h,RioStone,0,x,14.87f);
                for(int j=-1;j<=1;j+=2)Box(.94f,1.07f,baseY,roof-.22f,White,0,x+j*3.02f,19.67f);
                for(int j=0;j<7;j++)for(int k=0;k<2;k++)
                    Box(.69f,1.98f,k==0?1.72f:baseY+.86f,k==0?baseY-.8f:roof-1.21f,RioReveal,0,22.25f*s,7.1f-j*3.66f);
            }
            if(!far)for(int j=0;j<36;j++)
                Box(.26f,.33f,roof+.51f,roof+1.04f,RioStone,0,j*.74f-12.95f,20.58f);
            Box(26.67f,.58f,roof+1.02f,roof+1.21f,White,0,0,20.58f);
            Box(7,.88f,roof+.47f,roof+1.77f,RioStone,0,0,20.5f);
        }

        void RioLibrary(SurveyMark b){
            // The main portico looks west-southwest towards Avenida Rio Branco.
            // Three independently roofed pavilions sit on the mapped T plan.
            float h=b.Height,baseY=h*.292f,roof=h*.712f;
            RioShell(b,-1,baseY,0xbeac92);
            RioShell(b,baseY,roof,0xd5bf9d,0,0,0xad947b);
            RioTrim(b,baseY-.31f,baseY+.18f,.84f,0xe9d6b6);
            RioTrim(b,roof-.55f,roof,.92f,0xe6d6b9);
            yaw+=109.5f*Mathf.Deg2Rad;
            const int tile=0x9c5f4c,copper=0x7b9c92,stone=0xe4ceab;
            float a=h*.542f;
            for(int s=-1;s<=1;s+=2){
                float x=27.22f*s;
                Box(28.34f,1.39f,.25f,roof-.54f,0xd5bf9d,0,s*24.91f,18.35f);
                Loft(Rect(31,25.5f,roof,x,5.22f),Rect(25,13,roof+h*.059f,x,5.22f),tile);
                Box(24.96f,12.8f,roof+h*.059f,roof+h*.081f,0x545e5c,0,x,5.22f);
                Loft(Rect(25,13,roof+h*.081f,x,5.22f),Rect(23,11.3f,roof+h*.096f,x,5.22f),0x7e8a86);
                if(!far)for(int j=-5;j<=5;j++)
                    Box(.12f,11.52f,roof+h*.092f,roof+h*.101f,0x495756,0,x+2.02f*j,5.22f);
                for(int k=0;k<6;k++){
                    float pos=s*(13.59f+4.39f*k),z=k==0?19.46f:19.22f;
                    RioArch(pos,z,1.31f,baseY-.87f,2.22f,stone,RioReveal);
                    RioArch(pos,z,a+.62f,roof-.89f,2.55f,stone,RioReveal);
                    for(int j=0;j<2;j++){
                        float y=Mathf.Lerp(baseY,a,j*.5f)+.4f;
                        Box(2.44f,.18f,y,y+(a-baseY)*.37f,0x424b4c,0,pos,z);
                        if(!far)Box(.118f,.24f,y,y+(a-baseY)*.37f,0xdbceb6,0,pos,z+.13f);
                    }
                    Box(.51f,1.55f,baseY,a,stone,0,pos+2*s,18.76f);
                    if(!far)Box(.89f,1.7f,a-.43f,a,0xefe1c8,0,pos+2*s,18.8f);
                }
                Box(29,1.13f,a-.28f,a+.27f,0xe6d9be,0,s*24.1f,19.01f);
                for(int end=-1;end<=1;end+=2){
                    float cz=end==1?15.81f:-5.08f,cx=s*40.68f;
                    Drum(far?8:16,5.16f,5.16f,.23f,roof,0xd6bd98,2,cx,cz);
                    Drum(far?8:16,5.47f,5.47f,roof-.62f,roof+.13f,stone,0,cx,cz);
                    Drum(far?8:16,5.41f,5.41f,a-.29f,a+.35f,stone,0,cx,cz);
                }
                for(int j=0;j<4;j++){
                    float z=10.47f-j*3.55f;
                    Box(.28f,2.03f,baseY+.52f,a-.58f,RioReveal,0,s*43.22f,z);
                    Box(.28f,2.03f,a+.77f,roof-.95f,RioReveal,0,s*43.22f,z);
                }
            }
            // Square copper lantern with a bowed shoulder and a glazed cap.
            Loft(Rect(27.6f,32.7f,roof,0,-16.9f),Rect(21.2f,27,roof+h*.056f,0,-16.9f),tile);
            Loft(Rect(26,24,roof,0,6.1f),Rect(21,19,roof+h*.058f,0,6.1f),tile);
            Box(19.43f,18.55f,roof,h*.865f,0xb89577,0,0,1.54f);
            Box(20.1f,19,h*.84f,h*.863f,0x574f47,0,0,1.54f);
            Loft(Rect(20.1f,19,h*.863f,0,1.54f),Rect(18.4f,17.51f,h*.922f,0,1.54f),copper);
            Loft(Rect(18.4f,17.51f,h*.922f,0,1.54f),Rect(11,10.4f,h*.968f,0,1.54f),0x98ab99);
            Box(10.71f,10.23f,h*.968f,h-.37f,0x4f5752,0,0,1.54f);
            Box(11.2f,10.71f,h-.37f,h,0x8e9f94,0,0,1.54f);
            // Set the portico slightly in front of the three bronze doorways.
            Box(18.85f,.25f,baseY,a+.55f,0x8e765b,0,0,24.31f);
            for(int j=-1;j<=1;j++){
                RioArch(j*5.42f,24.34f,.93f,baseY-.34f,3.19f,stone,0x3f332d);
                RioArch(j*5.42f,24.48f,baseY+.79f,a-.15f,2.54f,stone,RioReveal);
            }
            Box(21.44f,4.9f,baseY-.3f,baseY+.23f,stone,0,0,25.88f);
            for(float x=-1;x<=1;x+=2)foreach(float d in new[]{2.71f,7.58f,9.23f})
                RioColumn(x*d,27.11f,baseY+.19f,a+.71f,.53f);
            Box(21.83f,5.5f,a+.63f,a+1.46f,stone,0,0,25.83f);
            var left=V(-11.19f,a+1.46f,28.63f);var right=V(11.19f,a+1.46f,28.63f);
            var peak=V(0,roof+1.48f,28.63f);var back=V(0,0,-6.11f);
            m.Tri(World(left),World(right),World(peak),0xb59e80);
            Quad(left,peak,peak+back,left+back,copper);Quad(peak,right,right+back,peak+back,copper);
            Beam(left,peak,.28f,White,0,5);Beam(right,peak,.28f,White,0,5);
            int steps=far?3:10;
            for(int i=0;i<steps;i++)
                Box(19.1f,5f/steps+.04f,0,.98f*(steps-i)/steps,0xaa9a89,0,0,24.12f+(i+.5f)*5/steps);
            // Service elevations lack the monumental order of the street front.
            for(int side=-1;side<=1;side+=2){
                for(int j=0;j<5;j++){
                    float z=-15.36f-j*3.13f;
                    Box(1.48f,1.88f,baseY+.18f,roof-.94f,RioReveal,4,14.02f*side,z);
                }
                for(int j=0;j<5;j++)
                    Box(2.6f,1.06f,baseY+.18f,roof-.94f,RioReveal,4,(21.7f+j*3.04f)*side,-7.84f);
            }
            for(int j=-2;j<=2;j++)Box(2.57f,.98f,baseY+.39f,roof-.96f,RioReveal,4,4.46f*j,-33.35f);
        }

        void RioMaracana(){
            // The 2020 roof inspection describes sixty radial trusses, a
            // valley cable between each pair and two outer rows of PV panels.
            int n=far?60:120;
            float h=l.Height;
            const int travertine=0xbeb9ac;
            var baseRing=Track(n,143,124,.91f);
            Loft(Track(n,143,124,-5),baseRing,0x8a8b83);
            Pitch(1.13f);
            // One continuous football bowl, with the service aisle and vomitories
            // cut visually into the blue, yellow and white seating sectors.
            Vector3[] Tier(float t)=>Track(n,Mathf.Lerp(64.2f,132,t),Mathf.Lerp(43.8f,113,t),
                1.64f+t*(19.4f+7*t),Mathf.Lerp(3.78f,2,t));
            var prev=Tier(0);
            int rows=far?4:12;
            for(int j=0;j<rows;j++){
                float t=(j+1f)/rows;
                var next=Tier(t);
                for(int i=0;i<n;i++){
                    int k=(i+1)%n;
                    float end=Mathf.Abs(Mathf.Cos(i*Turn/n));
                    int colour=end>.75f?0xe1bd52:end>.43f?0x99c5bb:0x75a7bb;
                    if(t>.83f)colour=0xb8cdd0;
                    if(!far && (j==4 || j==8))colour=0xb4ab99;
                    if(!far && (j==5 || j==9) && i%5==0)colour=0x475354;
                    Quad(prev[k],prev[i],next[i],next[k],colour);
                }
                if(!far && j%3==0)for(int i=0;i<n;i+=4)
                    Strip(prev[i]+Vector3.up*.13f,next[i]+Vector3.up*.13f,1.12f,0xcac6b8);
                prev=next;
            }
            JoinRings(prev,Track(n,134,115,31.7f),0x626869,0,true);
            JoinRings(Track(n,134,115,31.7f),Track(n,135,116,1),0x6b6c66,0,true);
            // Recessed open galleries, with shelf edges carried on tapered piers.
            JoinRings(Track(60,136,117,.92f),Track(60,139.5f,120.2f,h-5.3f),0x4c5050);
            for(int j=0;j<3;j++){
                float y=8.2f+j*8.76f,x=143.2f+j*1.15f,z=x-18.9f;
                JoinRings(Track(60,x,z,y),Track(60,x,z,y+1.26f),travertine);
                JoinRings(Track(60,x,z,y+1.26f),Track(60,x-7,z-7,y+1.26f),0x8c8b82);
                if(!far)JoinRings(Track(60,x-7,z-7,y),Track(60,x,z,y),0x737570);
            }
            for(int i=0;i<60;i++){
                float a=-Turn*i/60;
                var foot=Oval(a,141.6f,122.67f,.87f);
                var head=Oval(a,146.4f,127.4f,h-4.2f);
                var p=Rect(4.38f,1.69f,.87f,foot.x,foot.z,a);
                var q=Rect(5.26f,2.44f,h-4.2f,head.x,head.z,a);
                Loft(p,q,0xc5c1b3,0,false);
                if(far)continue;
                var brace=Oval(a,137.3f,118.23f,22);
                Beam(brace,head,1.06f,travertine,0,4);
                var r=Oval(a,141.1f,122.1f,1);
                var end=Oval(a,146,127,h-4.74f);
                Beam(r,end,.45f,0x978f80,0,4);
            }
            // Low compression rim. The membrane rises away from both edges.
            var perimeter=Track(n,149,130,h-3.35f);
            JoinRings(Track(n,148.73f,129.74f,h-5.09f),perimeter,0xbdbcb3);
            var peak=Track(n,116.5f,97.5f,h-.17f,2.14f);
            var lip=Track(n,80.8f,58.5f,h-2,2.38f);
            var under=Track(n,116.5f,97.5f,h-7.21f,2.14f);
            if(!far)for(int i=1;i<n;i+=2){
                peak[i].y-=2.7f;
                lip[i].y-=.62f;
            }
            JoinRings(perimeter,peak,0xd9d9d3);
            JoinRings(peak,lip,0xe9e9e2);
            JoinRings(lip,Track(n,80.8f,58.5f,h-3.33f,2.38f),0x9c9e99);
            if(!far){
                JoinRings(peak,perimeter,0xb7bbb5);
                JoinRings(lip,peak,0xcdd1cb);
            }
            // A pair of dark photovoltaic rows borders the white membrane.
            for(int band=0;band<2;band++){
                float d=band*2.28f;
                var a=Track(n,148.94f-d,129.94f-d,h-3.09f+d*.1f);
                var b=Track(n,147.27f-d,128.27f-d,h-2.91f+d*.1f);
                JoinRings(a,b,0x344c62);
            }
            for(int i=0;i<n;i+=n/60){
                int j=(i+n/60)%n;
                if(!far){
                    var up=Vector3.up*.085f;
                    Beam(perimeter[i]+up,peak[i]+up,.115f,0xa9b4b6,0,4);
                    Beam(peak[i]+up,lip[i]+up,.115f,0xadb7b7,0,4);
                    Beam(perimeter[i],under[i],.14f,Steel,0,4);
                    Beam(under[i],lip[i],.14f,Steel,0,4);
                    Beam(under[i],peak[i],.24f,White,0,4);
                    Beam(under[i],under[j],.29f,0x7e888b,0,4);
                    Beam(peak[i],peak[j],.14f,Steel,0,4);
                    Beam(lip[i],lip[j],.19f,Steel,0,4);
                    var q=Vector3.Lerp(lip[i],lip[j],.22f);
                    var t=Vector3.Lerp(lip[i],lip[j],.78f);
                    Quad(q,t,t-Vector3.up*.72f,q-Vector3.up*.72f,0xf3f4ec,5);
                }else{
                    Beam(perimeter[i],peak[i],.19f,0xb4baba,0,3);
                    Beam(peak[i],lip[i],.19f,0xb4baba,0,3);
                }
            }
            for(int k=0;k<4;k++){
                float a=k*Mathf.PI*.5f;
                var c=Oval(a,82.3f,60.15f,0);
                Box(1.19f,14.61f,h-11.7f,h-3.5f,0x303b42,0,c.x,c.z,a);
                Box(1.29f,13.44f,h-11.07f,h-4.13f,0x537589,0,c.x,c.z,a);
                for(int s=-1;s<=1;s+=2){
                    var p=c+Rotate(V(0,h-3.5f,s*5),a);
                    Beam(p,p+Vector3.up*1.74f,.146f,Steel,0,4);
                }
            }
        }
    }
}
