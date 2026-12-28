using System;
using UnityEngine;

namespace ReCivil {
    // All coordinates are visual dimensions in the local pad frame. Collision
    // and vessel support remain on the adjacent ground checked by AirportSites.
    public sealed partial class PadArt:Form {
        readonly bool far;
        const int Concrete=0xada9a1, Charcoal=0x363b3c, Insulation=0xdeddd5, Rail=0xe8b543;
        PadArt(Batch b,bool distant):base(b,Vector3.zero){far=distant;}
        public static Batch Build(PadFamily family,string id,bool far){
            if(family==PadFamily.Starship)throw new ArgumentException("Use the articulated tower");
            var b=new Batch();
            new PadArt(b,far).Compose(family,id);
            return b;
        }
        void Compose(PadFamily kind,string id){
            bool small=kind==PadFamily.Electron;
            float w=small?36:82,d=small?41:75;
            // The exposed faces of the apron continue below the terrain sample.
            Box(w,d,-3.6f,0,Concrete);
            if(!far){
                for(int i=1;i<w/8;i++)Box(.052f,d,-.02f,.012f,0x878681,0,i*8-w/2);
                for(int j=1;j<d/8;j++)Box(w,.052f,-.02f,.014f,0x878681,0,0,j*8-d/2);
                for(int side=-1;side<=1;side+=2){
                    Box(.17f,d-1,0,.024f,0xe8dfd3,0,(w/2-.88f)*side);
                    for(int j=0;j<8;j++){
                        float x=(w/2-1.65f)*side,z=(j-3.5f)*d/8;
                        Drum(6,.14f,.115f,0,.58f,Charcoal,0,x,z);
                        Drum(6,.115f,.09f,.58f,.73f,0xffbe52,5,x,z);
                    }
                }
            }
            switch(kind){
                case PadFamily.Falcon:FalconPad(id);break;
                case PadFamily.Artemis:ArtemisPad();break;
                case PadFamily.Atlas:AtlasPad();break;
                case PadFamily.Electron:ElectronPad(id=="Wallops2");break;
                default:International(kind,id);break;
            }
        }
        void Mast(float x,float z,float h,float width,int colour){
            int cells=far?3:Mathf.Clamp(Mathf.RoundToInt(h/(width*1.85f)),4,15);
            float step=h/cells;
            for(int side=0;side<4;side++){
                float a=side*Mathf.PI*.5f;
                var u=Rotate(Vector3.right,a);
                var front=Rotate(Vector3.forward,a);
                var foot=V(x,0,z)+(front-u)*(width*.5f);
                var next=foot+u*width;
                Beam(foot,foot+Vector3.up*h,width*.054f,colour,0,4);
                if(far)continue;
                for(int j=0;j<cells;j++){
                    var p=foot+Vector3.up*(step*j);
                    var q=next+Vector3.up*(step*j);
                    Beam(p,q,width*.033f,colour,0,4);
                    Beam((j&1)==0?p:q,((j&1)==0?q:p)+Vector3.up*step,width*.028f,colour,0,4);
                }
            }
            Box(width*1.19f,width*1.19f,h-.18f,h+.13f,colour,0,x,z);
        }
        void Tank(float x,float z,float radius,float height){
            int edges=far?8:18;
            Drum(edges,radius*1.04f,radius*1.04f,-1,.6f,Concrete,0,x,z);
            Drum(edges,radius,radius,.6f,height-.65f,Insulation,0,x,z);
            Drum(edges,radius,radius*.65f,height-.65f,height-.12f,White,0,x,z);
            Drum(edges,radius*.65f,radius*.22f,height-.12f,height+.06f,White,0,x,z);
            if(far)return;
            for(int k=1;k<4;k++)Drum(edges,radius+.04f,radius+.04f,height*k*.23f,height*k*.23f+.095f,Steel,0,x,z);
            for(int s=-1;s<=1;s+=2)Beam(V(x+radius+.17f,.4f,z+s*.26f),V(x+radius+.17f,height+.6f,z+s*.26f),.064f,Dark);
            for(float y=.65f;y<height;y+=.46f)Beam(V(x+radius+.17f,y,z-.26f),V(x+radius+.17f,y,z+.26f),.036f,Steel,0,4);
            Beam(V(x-radius-.14f,.4f,z),V(x-radius-.14f,height-.46f,z),.135f,0xb2bfc1);
        }
        void Lightning(float x,float z,float h,float tip){
            Mast(x,z,h,Mathf.Clamp(h*.034f,1.9f,5.6f),Steel);
            Drum(8,1,.54f,h,h+tip,White,0,x,z);
            Drum(6,.3f,.12f,h+tip,h+tip+.8f,0xe54231,5,x,z);
        }
        void Platform(float x,float z,float y,float w,float d,int col){
            Box(w,d,y-.34f,y,col,0,x,z);
            if(far)return;
            for(int k=-1;k<=1;k+=2){
                for(int i=0;i<=5;i++){
                    float xx=x+w*(i*.2f-.5f),zz=z+d*.5f*k;
                    Beam(V(xx,y,zz),V(xx,y+1.03f,zz),.041f,Rail,0,4);
                }
                for(int j=1;j<=2;j++)Box(w,.072f,y+.49f*j,y+.49f*j+.07f,Rail,0,x,z+k*d*.5f);
            }
        }
        void Table(float w,float d,float height,float opening){
            for(int s=-1;s<=1;s+=2){
                float rail=(w-opening)*.5f;
                float edge=(d-opening)*.5f;
                Box(rail,d,height-1.5f,height,Charcoal,0,s*(w+opening)*.25f);
                Box(opening,edge,height-1.5f,height,Charcoal,0,0,s*(d+opening)*.25f);
                for(int r=-1;r<=1;r+=2){
                    var foot=V((w*.5f-1.2f)*s,0,(d*.5f-1.2f)*r);
                    var head=foot+V(-s*.87f,height-1.48f,-r*.87f);
                    Beam(foot,head,1.18f,0x535858,0,8);
                    if(!far){
                        Box(3.6f,3.6f,0,.85f,Concrete,0,foot.x,foot.z);
                        Beam(foot,head+V(0,0,-r*(d*.5f-2)),.32f,Charcoal,0,4);
                    }
                }
            }
            Box(opening,d+8,0,.065f,0x444445);
            if(far)return;
            for(int s=-1;s<=1;s+=2){
                Box(.23f,d+8,.05f,.34f,Steel,0,s*opening*.5f);
                for(float j=-d*.44f;j<d*.44f;j+=1.28f)
                    Box(.13f,.88f,height-1.55f,height-.15f,0x686d70,0,s*w*.5f,j);
            }
        }
        void Raceway(float start,float end,float z){
            for(int k=0;k<3;k++){
                float y=.77f+k*.48f;
                Beam(V(start,y,z),V(end,y,z),.17f,k==2?White:Steel,0,6);
            }
            if(!far)for(float x=start;x<end;x+=3.5f)Box(.31f,1.15f,0,1.65f,Charcoal,0,x,z);
        }
        void Swingback(float height,float x,float width,int colour){
            Mast(x,0,height,width,colour);
            for(int s=-1;s<=1;s+=2){
                float z=width*.37f;
                Beam(V(x-1.5f,1,z*s),V(x-1.5f,height*.96f,z*s),width*.1f,Steel,0,far?4:8);
                Beam(V(x-11,.3f,s*2.85f),V(x,height*.4f,s*1.87f),.43f,Steel,0,6);
                Beam(V(x-11,.3f,s*2.85f),V(x-5.2f,height*.213f,s*2.36f),.68f,Charcoal,0,6);
                if(!far)for(int k=0;k<3;k++){
                    float y=height*(.37f+.245f*k);
                    Beam(V(x,y,0),V(-1.36f,y,s*2.24f),.28f,colour,0,6);
                    Beam(V(x,y-1.6f,0),V(-1.36f,y,s*2.24f),.17f,Steel,0,4);
                    Box(1.19f,.89f,y-.51f,y+.45f,Dark,0,-1.51f,s*2.24f);
                }
            }
            if(!far)for(int j=0;j<7;j++)Platform(x-width*.55f,0,4.5f+j*(height-6)/7,2.4f,width+1,Dark);
        }
        void FalconPad(string id){
            bool crew=id=="KSC39A",west=id=="VAFB4E";
            Table(14,16,6.4f,6.6f);
            Swingback(55,-5.3f,3.7f,0x5b6568);
            if(!west){
                float x=crew?16:21;
                // Enclosed elevator core, external truss and the cantilevered crew bridge.
                Mast(x,6,crew?107:81,8.1f,0x4c555b);
                Box(3.1f,3.4f,0,crew?106:80,0x858986,0,x+1.6f,6);
                for(int i=0;i<(crew?10:7);i++)Platform(x,6,6+9.5f*i,9.8f,9.8f,Steel);
                Box(x-2,2.35f,56,58.54f,White,0,x*.5f+1,1.68f);
                Box(3.5f,3.21f,55.8f,59,Insulation,0,2.78f,1.66f);
                if(!far)for(int i=4;i<x-1;i+=2)Box(1.4f,2.41f,56.82f,57.94f,0x455963,0,i,1.68f);
                if(crew)Drum(8,1.15f,.53f,107,136,Insulation,0,x,6);
                else for(int s=-1;s<=1;s+=2)for(int r=-1;r<=1;r+=2)Lightning(s*38,r*35,64,12);
            }else{
                Lightning(31,26,51,8);Lightning(-30,-24,51,8);
                Box(21,8,0,4.53f,0x868f92,0,1,-27);
                Box(22,9,4.53f,4.92f,Steel,0,1,-27);
            }
            Tank(-30,23,4,14);Tank(-19,23,3.3f,12);
            Raceway(-32,-4,16);
        }
        void ArtemisPad(){
            Table(40,45,8.1f,10);
            Mast(-13,0,106,11.5f,0x959ba0);
            Box(4,4.4f,0,104,0x7e858a,0,-15,0);
            for(int j=0;j<=10;j++)Platform(-13,0,9+j*9.5f,13,13,0x7d8082);
            foreach(float y in new[]{23,40,59,76,91}){
                Box(9,2.1f,y,y+1.8f,0x7c898f,0,-6,2);
                Beam(V(-11,y+4,2),V(-2,y+1,2),.17f,Steel,0,5);
                Box(2.6f,2.8f,y-.38f,y+2.15f,White,0,-2,2);
            }
            Lightning(-55,-47,152,30);Lightning(55,-47,152,30);Lightning(0,69,152,30);
            if(!far)for(int s=-1;s<=1;s+=2){
                Beam(V(55*s,182,-47),V(28*s,176,11),.087f,Steel,0,4);
                Beam(V(28*s,176,11),V(0,182,69),.087f,Steel,0,4);
                Beam(V(55*s,182,-47),V(0,178,-47),.087f,Steel,0,4);
                for(int i=0;i<5;i++)Drum(8,.28f,.29f,0,100,Insulation,0,-19,1.23f*i-2.46f);
            }
            Tank(29,-24,7.7f,27);Raceway(12,35,-14);
        }
        void AtlasPad(){
            Table(17,21,6.6f,7.8f);
            Mast(-8,0,58,4.6f,Dark);
            Mast(17,4,69,6.4f,0x707d7c);
            for(int n=0;n<8;n++)Platform(17,4,8+n*8.4f,8.1f,8.5f,Steel);
            Box(14.7f,2.25f,53,55.42f,0xe0e1dc,0,8.54f,1);
            for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)Lightning(s*33,k*30,62,15);
            Tank(-27,-18,4.2f,14);Tank(-27,-7,3.3f,17);Raceway(-25,-6,-13);
        }
        void ElectronPad(bool wallops){
            Table(6,6,2.85f,2.6f);
            Swingback(16.5f,-2.5f,1.58f,Charcoal);
            Tank(11,-11,1.8f,7.65f);Tank(11,-5,1.76f,7.2f);
            Box(10,4.8f,0,3.53f,Insulation,0,0,15);
            Box(10.4f,5.1f,3.53f,3.76f,Dark,0,0,15);
            Lightning(-14,14,wallops?28:21,5);
            if(wallops)Lightning(14,-15,28,5);
            if(!far)for(int j=-3;j<=3;j++)Box(.91f,.12f,.8f,2.75f,0x3e4c4f,0,j*1.27f,12.57f);
        }
    }
}
