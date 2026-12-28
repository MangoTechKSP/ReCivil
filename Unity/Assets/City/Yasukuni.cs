using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Coordinates follow the transverse timber bays. Local +Z faces the
        // approach. The haiden and honden have deliberately different profiles.
        void Yasukuni(){
            const int copper=0x4a7267, seam=0x6a897d, fascia=0x365349;
            const int wood=0x896140, light=0xb18a5c, dark=0x4b3629, gold=0xc8a04f;
            const int cloth=0xede9db, stone=0xb8b3a7;
            void Tr(Vector3 a,Vector3 b,Vector3 c,int tint){m.Tri(World(a),World(b),World(c),tint);}
            void Roof(float z,float width,float depth,float eave,float crest,float rise,bool gable){
                int rows=far?4:9,cols=far?8:30;
                // The raised tips turn progressively through the eave. Keep
                // each seam on the computed roof skin at every level of detail.
                Vector3 Skin(float u,float v,int side){
                    float tip=u*u*u*u;
                    float span=width-(gable?0:(1-v)*2.3f);
                    float h=Mathf.Lerp(crest,eave,v+(rise>0?.28f:.035f)*v*(1-v));
                    return V(u*span,h+rise*tip*(.15f+.85f*v*v),z+side*depth*v);
                }
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<rows;j++){
                        float a=(float)j/rows,b=(j+1f)/rows;
                        for(int i=0;i<cols;i++){
                            float u=-1+2f*i/cols,v=-1+2f*(i+1)/cols;
                            var p=Skin(u,a,s);var q=Skin(u,b,s);
                            var r=Skin(v,b,s);var t=Skin(v,a,s);
                            int color=j==rows-1?0x4f7568:(i%5==2?0x4c756a:copper);
                            if(s>0){Tr(p,q,r,color);Tr(p,r,t,color);}
                            else{Tr(p,r,q,color);Tr(p,t,r,color);}
                            if(!far && i%2==0)Beam(p+Vector3.up*.02f,q+Vector3.up*.02f,.032f,seam,0,4);
                            if(j==rows-1){
                                var drop=Vector3.down*.36f;
                                if(s>0)Quad(q+drop,r+drop,r,q,fascia);
                                else Quad(r+drop,q+drop,q,r,fascia);
                                Beam(q,r,.078f,seam,0,4);
                                if(!far)Beam(q+drop,r+drop,.095f,light,0,4);
                            }
                        }
                        for(int x=-1;x<=1;x+=2){
                            var p=Skin(x,a,s);var q=Skin(x,b,s);
                            var t=V(p.x,eave-.35f,p.z);var r=V(q.x,eave-.35f,q.z);
                            if(x*s>0)Quad(p,q,r,t,wood);else Quad(q,p,t,r,wood);
                            Beam(p,q,far?.19f:.23f,fascia,0,5);
                            if(!far)Beam(p-Vector3.up*.28f,q-Vector3.up*.28f,.11f,light,0,5);
                        }
                    }
                }
                float ridge=width-(gable?0:2.3f)+.3f;
                Box(ridge*2,.79f,crest-.04f,crest+.5f,fascia,0,0,z);
                Box(ridge*2+.38f,.94f,crest+.48f,crest+.62f,seam,0,0,z);
                for(int i=-1;i<=1;i+=2){
                    Box(.48f,.86f,crest+.5f,crest+1.03f,fascia,0,i*ridge,z);
                    Box(.52f,.91f,crest+.79f,crest+.91f,gold,0,i*ridge,z);
                }
            }
            void Hall(float z,float w,float d,float deck,float eave,bool front){
                int bays=front?7:5;
                float x=w*.5f,y=d*.5f;
                Box(w+3,d+3,-1.8f,.2f,0x908e85,0,0,z);
                Box(w+1.8f,d+1.8f,.18f,deck-.18f,dark,0,0,z);
                Box(w+2.5f,d+2.5f,deck-.18f,deck,wood,0,0,z);
                Box(w-.94f,d-1.02f,deck,eave,0x4b4033,0,0,z);
                Box(w+4.3f,d+4.1f,eave-.4f,eave,0x664731,0,0,z);
                for(int s=-1;s<=1;s+=2){
                    float face=z+s*y;
                    for(int i=0;i<=bays;i++){
                        float a=-x+w*i/bays;
                        Drum(far?6:12,.315f,.315f,deck,eave-.3f,light,0,a,face);
                        if(far)continue;
                        Drum(10,.39f,.37f,deck,deck+.18f,0x585144,0,a,face);
                        for(int j=0;j<3;j++){
                            float bottom=eave-1.12f+j*.24f;
                            Box(.77f+j*.34f,.79f+.42f*j,bottom,bottom+.21f,j==1?dark:wood,0,a,face);
                        }
                        if(i==bays)continue;
                        for(int k=1;k<8;k++){
                            float u=a+w*k/(8*bays);
                            Box(.055f,.13f,deck+.08f,eave-1.32f,k==4?light:wood,0,u,face-s*.5f);
                        }
                    }
                    for(int i=1;i<4;i++){
                        float b=z-y+d*i/4;
                        Drum(far?6:10,.31f,.31f,deck,eave,light,0,s*x,b);
                    }
                    Box(w+.89f,.55f,eave-1.38f,eave-1.06f,wood,0,0,face);
                    if(far)continue;
                    for(int i=0;i<=42;i++){
                        float u=(x+1.96f)*(i/21f-1);
                        Beam(V(u,eave-.65f,face),V(u,eave-.21f,face+s*3.01f),.093f,
                            i%4==0?light:wood,0,4);
                    }
                    for(int i=0;i<=6;i++){
                        float t=z+(y+.54f)*(i/3f-1);
                        Box(.13f,.13f,deck,deck+.99f,light,0,s*(x+.95f),t);
                    }
                    for(int i=0;i<3;i++)
                        Box(.12f,d+1.35f,deck+.25f+.29f*i,deck+.36f+.29f*i,wood,0,s*(x+.95f),z);
                }
            }
            // The rear sanctuary uses straight slopes, a forked bargeboard
            // on either end and transverse billets across the ridge.
            Hall(-19,15.1f,15.28f,1.96f,7.02f,false);
            Roof(-19,10.44f,11.94f,7,14.15f,0,true);
            for(int s=-1;s<=1;s+=2){
                for(int d=-1;d<=1;d+=2){
                    var a=V(s*10.36f,11.86f,-19-d*4.05f);
                    var b=V(s*10.36f,16.85f,-19+d*4.14f);
                    Beam(a,b,.235f,light,0,4);Beam(Vector3.Lerp(a,b,.85f),b,.248f,gold,0,4);
                }
            }
            for(int i=-4;i<=4;i++){
                var p=V(2.05f*i,15.02f,-19);
                Beam(p-Vector3.forward*1.37f,p+Vector3.forward*1.37f,.24f,light,0,8);
                if(!far)for(int s=-1;s<=1;s+=2)
                    Beam(p+Vector3.forward*(s*1.31f),p+Vector3.forward*(s*1.44f),.25f,gold,0,8);
            }
            // A narrow covered link keeps the courts on either side open.
            Box(7.6f,22,-1,1.96f,stone,0,0,-1);
            Box(5.3f,22,1.95f,5.3f,wood,0,0,-1);
            for(int s=-1;s<=1;s+=2){
                var a=V(0,7.2f,-12);var b=V(0,7.2f,10);
                var c=V(s*4.16f,5.15f,10);var d=V(s*4.16f,5.15f,-12);
                if(s>0)Quad(a,b,c,d,copper);else Quad(a,d,c,b,copper);
                for(int i=-4;i<=4;i++)Box(.34f,.34f,1.94f,5.36f,light,0,3.33f*s,i*2.24f-1);
            }
            Hall(17.25f,23.1f,14.4f,1.34f,6.65f,true);
            Roof(17.25f,14.88f,10.87f,6.75f,13.66f,1.45f,false);
            // Projecting worship porch, railed stairs and offering box.
            for(int i=0;i<8;i++)
                Box(15.7f,5.5f-.44f*i,-.62f,.172f*(i+1),i==7?0xc6bfb2:stone,0,0,29.21f-.22f*i);
            for(int s=-1;s<=1;s+=2){
                for(int k=0;k<2;k++){
                    float a=s*(k==0?4.05f:7.37f);
                    Drum(far?8:16,.355f,.33f,1.25f,6.12f,light,0,a,29.14f);
                    Box(1.19f,1.23f,5.72f,6.19f,wood,0,a,29.14f);
                    Box(1.73f,1.5f,6.03f,6.27f,light,0,a,29.14f);
                }
                Beam(V(7.7f*s,2.45f,28),V(7.7f*s,1.29f,32),.105f,wood);
                for(int i=0;i<5;i++){
                    float x=7.7f*s;
                    Beam(V(x,1.34f-.3f*i,28+i),V(x,2.47f-.29f*i,28+i),.095f,wood);
                }
            }
            Box(16.55f,.62f,5.14f,5.65f,dark,0,0,29.16f);
            Box(16.84f,.72f,5.57f,5.88f,light,0,0,29.16f);
            Roof(27.35f,9.45f,5.03f,6.08f,8.6f,.86f,false);
            Box(5.6f,1.44f,1.28f,2.08f,wood,0,0,29.53f);
            Box(5.78f,1.55f,2.04f,2.19f,dark,0,0,29.53f);
            if(!far)for(int i=-10;i<=10;i++)Box(.08f,1.51f,2.17f,2.23f,light,0,i*.26f,29.53f);
            // Individually scalloped cloth drops and radial chrysanthemum seals.
            for(int bay=-2;bay<=2;bay++){
                float x=bay*2.94f;
                int folds=far?4:24;
                Vector3 Drape(int i,bool top){
                    float t=(float)i/folds;
                    return V(x+(t-.5f)*2.91f,top?5.2f:3.92f-.32f*Mathf.Sin(t*Mathf.PI),
                        29.66f+.056f*Mathf.Cos(12*t*Mathf.PI)+(top?0:.052f));
                }
                for(int i=0;i<folds;i++)Quad(Drape(i,false),Drape(i+1,false),Drape(i+1,true),Drape(i,true),
                    far || i%4<2?cloth:0xd6d1c6);
                if(bay%2!=0 || far)continue;
                var centre=V(x,4.42f,29.79f);
                Vector3 Seal(float a,float r){return centre+V(r*Mathf.Cos(a),r*Mathf.Sin(a),0);}
                for(int i=0;i<16;i++){
                    float a=i*Mathf.PI/8;
                    var top=Seal(a,.474f);var basis=Seal(a,.04f);
                    Tr(basis,Seal(a-.146f,.36f),top,dark);
                    Tr(basis,top,Seal(a+.146f,.36f),dark);
                }
            }
        }
    }
}
