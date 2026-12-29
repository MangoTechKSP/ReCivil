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
            return Build(family,id,far,false);
        }
        public static Batch Build(PadFamily family,string id,bool far,bool separateArm){
            return Build(family,id,far,separateArm,0,0);
        }
        public static Batch Build(PadFamily family,string id,bool far,bool separateArm,float skirtFloor,float factoryRise){
            if(family==PadFamily.Starship)throw new ArgumentException("Use the articulated tower");
            if(id=="VAFB4E")return VandenbergWorks.Build(id,far);
            var b=new Batch();
            var art=new PadArt(b,far){skirtFloor=skirtFloor,factoryRise=factoryRise};
            if(!art.CapeMount(family,id,separateArm))art.Compose(family,id);
            return b;
        }
        void Compose(PadFamily kind,string id){
            bool small=kind==PadFamily.Electron;
            float w=small?36:82,d=small?41:75;
            // The exposed faces of the apron continue below the terrain sample.
            Box(w,d,-3.6f,0,Concrete,43);
            if(!far){
                for(int i=1;i<w/8;i++)Box(.052f,d,-.02f,.012f,0x878681,0,i*8-w/2);
                for(int j=1;j<d/8;j++)Box(w,.052f,-.02f,.014f,0x878681,0,0,j*8-d/2);
                for(int side=-1;side<=1;side+=2){
                    Box(.17f,d-1,0,.024f,0xe8dfd3,0,(w/2-.88f)*side);
                    for(int j=0;j<8;j++){
                        float x=(w/2-1.65f)*side,z=(j-3.5f)*d/8;
                        Drum(6,.14f,.115f,0,.58f,Charcoal,41,x,z);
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
                Beam(foot,foot+Vector3.up*h,width*.054f,colour,41,4);
                if(!far){
                    Box(width*.29f,width*.29f,-2,.52f,Concrete,43,foot.x,foot.z);
                    Beam(foot,foot+Vector3.up*1.42f,width*.096f,Charcoal,41,8);
                }
                for(int j=0;j<cells;j++){
                    var p=foot+Vector3.up*(step*j);
                    var q=next+Vector3.up*(step*j);
                    Beam(p,q,width*.033f,colour,41,4);
                    Beam((j&1)==0?p:q,((j&1)==0?q:p)+Vector3.up*step,width*.028f,colour,41,4);
                }
            }
            Box(width*1.19f,width*1.19f,h-.18f,h+.13f,colour,41,x,z);
        }
        void Tank(float x,float z,float radius,float height){
            int edges=far?12:32;
            Drum(edges,radius*1.04f,radius*1.04f,-1,.6f,Concrete,43,x,z);
            float rise=Mathf.Min(radius*.57f,height*.22f);
            Drum(edges,radius,radius,.6f,height-rise,Insulation,42,x,z);
            int bands=far?2:6;
            for(int j=0;j<bands;j++){
                float a=j*Mathf.PI*.5f/bands,b=(j+1)*Mathf.PI*.5f/bands;
                Loft(Ring(edges,radius*Mathf.Cos(a),height-rise+rise*Mathf.Sin(a),0,1,x,z),
                    Ring(edges,Mathf.Max(.15f,radius*Mathf.Cos(b)),height-rise+rise*Mathf.Sin(b),0,1,x,z),White,42,j+1==bands);
            }
            Drum(far?8:16,.21f,.21f,height,height+.35f,Steel,41,x,z);
            if(far)return;
            for(int k=1;k<4;k++)Drum(edges,radius+.04f,radius+.04f,height*k*.23f,height*k*.23f+.095f,Steel,41,x,z);
            for(int i=0;i<6;i++){
                float a=i*Mathf.PI/3;
                var t=V(x,0,z)+Polar(radius+.13f,0,a);
                Beam(t,t+Vector3.up*1.42f,.11f,Steel,41,8);
            }
            for(int s=-1;s<=1;s+=2)Beam(V(x+radius+.17f,.4f,z+s*.26f),V(x+radius+.17f,height+.6f,z+s*.26f),.064f,Dark);
            for(float y=.65f;y<height;y+=.46f)Beam(V(x+radius+.17f,y,z-.26f),V(x+radius+.17f,y,z+.26f),.036f,Steel,41,4);
            Beam(V(x-radius-.14f,.4f,z),V(x-radius-.14f,height-.46f,z),.135f,0xb2bfc1);
        }
        void Lightning(float x,float z,float h,float tip){
            Mast(x,z,h,Mathf.Clamp(h*.034f,1.9f,5.6f),Steel);
            Drum(far?8:20,.74f,.51f,h,h+tip,White,42,x,z);
            Drum(6,.3f,.12f,h+tip,h+tip+.8f,0xe54231,5,x,z);
        }
        void Platform(float x,float z,float y,float w,float d,int col){
            Box(w,d,y-.34f,y,col,0,x,z);
            if(far)return;
            for(int k=-1;k<=1;k+=2){
                for(int i=0;i<=5;i++){
                    float xx=x+w*(i*.2f-.5f),zz=z+d*.5f*k;
                    Beam(V(xx,y,zz),V(xx,y+1.03f,zz),.041f,Rail,42,4);
                }
                for(int j=1;j<=2;j++)Box(w,.072f,y+.49f*j,y+.49f*j+.07f,Rail,42,x,z+k*d*.5f);
            }
        }
        void Table(float w,float d,float height,float opening,bool openTrench=false){
            for(int s=-1;s<=1;s+=2){
                float rail=(w-opening)*.5f;
                float edge=(d-opening)*.5f;
                Box(rail,d,height-1.5f,height,Charcoal,41,s*(w+opening)*.25f);
                Box(opening,edge,height-1.5f,height,Charcoal,41,0,s*(d+opening)*.25f);
                for(int r=-1;r<=1;r+=2){
                    var foot=V((w*.5f-1.2f)*s,0,(d*.5f-1.2f)*r);
                    var head=foot+V(-s*.87f,height-1.48f,-r*.87f);
                    Beam(foot,head,1.18f,0x535858,0,8);
                    if(!far){
                        Box(3.6f,3.6f,0,.85f,Concrete,43,foot.x,foot.z);
                        Beam(foot,head+V(0,0,-r*(d*.5f-2)),.32f,Charcoal,41,4);
                    }
                }
            }
            if(!openTrench)Box(opening,d+8,0,.065f,0x444445);
            if(far)return;
            for(int s=-1;s<=1;s+=2){
                if(!openTrench)Box(.23f,d+8,.05f,.34f,Steel,41,s*opening*.5f);
                for(float j=-d*.44f;j<d*.44f;j+=1.28f)
                    Box(.13f,.88f,height-1.55f,height-.15f,0x686d70,0,s*w*.5f,j);
            }
        }
        void Raceway(float start,float end,float z){
            for(int k=0;k<3;k++){
                float y=.77f+k*.48f;
                Beam(V(start,y,z),V(end,y,z),.17f,k==2?White:Steel,0,6);
            }
            if(!far)for(float x=start;x<end;x+=3.5f)Box(.31f,1.15f,0,1.65f,Charcoal,41,x,z);
        }
        void Swingback(float height,float x,float width,int colour){
            Mast(x,0,height,width,colour);
            float unit=width/3.7f;
            for(int s=-1;s<=1;s+=2){
                Box(width*.31f,width*.64f,.03f,1.16f,Charcoal,41,x-11*unit,s*2.85f*unit);
                Beam(V(x-11*unit,1.1f,(s*2.85f-.8f)*unit),V(x-11*unit,1.1f,(s*2.85f+.8f)*unit),.36f*unit,Steel,41,12);
            }
            for(int s=-1;s<=1;s+=2){
                float z=width*.37f;
                Beam(V(x-1.5f*unit,1,z*s),V(x-1.5f*unit,height*.96f,z*s),width*.1f,Steel,41,far?4:8);
                Beam(V(x-11*unit,1.1f,s*2.85f*unit),V(x,height*.4f,s*1.87f*unit),.43f*unit,Steel,41,6);
                Beam(V(x-11*unit,1.1f,s*2.85f*unit),V(x-5.2f*unit,height*.213f+.51f,s*2.36f*unit),.68f*unit,Charcoal,41,6);
                if(!far)for(int k=0;k<3;k++){
                    float y=height*(.37f+.245f*k);
                    Beam(V(x,y,0),V(-1.36f*unit,y,s*2.24f*unit),.28f,colour,41,6);
                    Beam(V(x,y-1.6f,0),V(-1.36f*unit,y,s*2.24f*unit),.17f,Steel,41,4);
                    Box(1.19f*unit,.89f*unit,y-.51f*unit,y+.45f*unit,Dark,41,-1.51f*unit,s*2.24f*unit);
                }
            }
            if(!far)for(int j=0;j<7;j++)Platform(x-width*.55f,0,4.5f*unit+j*(height-6*unit)/7,2.4f*unit,width+unit,Dark);
        }
        void CrewBridge(float x,float y,float z,bool glazed){
            float l=x-3.1f,mid=x-l*.5f;
            Drum(far?10:24,1.51f,1.51f,y-.82f,y+3.17f,Girder,41,x,z);
            Box(3.3f,4.44f,y-.37f,y,Steel,41,x,z+1.83f);
            Box(l,2.61f,y-.34f,y,Charcoal,41,mid,z);
            Loft(Rect(l,2.61f,y+2.35f,mid,z),Rect(l-.42f,1.94f,y+2.82f,mid,z),Insulation,42);
            // The end room has rounded vertical jambs and a weather collar.
            Box(2.4f,3.48f,y-.24f,y+2.94f,White,40,3.06f,z);
            for(int s=-1;s<=1;s+=2){
                Drum(far?8:18,.67f,.67f,y-.24f,y+2.94f,White,42,1.96f,z+1.07f*s);
                Box(l,.18f,y,y+.67f,White,42,mid,z+1.19f*s);
                if(glazed)Box(l,.14f,y+.67f,y+2.32f,0x354e58,42,mid,z+1.16f*s);
                if(far)continue;
                for(int j=0;j<8;j++){
                    float t=3.1f+l*j/8;
                    float v=z+s*1.27f;
                    Box(.13f,.24f,y,y+2.51f,Insulation,42,t,v);
                    if(!glazed)Beam(V(t,y+.38f,v),V(t+l/8,y+2.39f,v),.091f,Steel,41,4);
                }
                Beam(V(x,y+5.56f,z+s),V(x-9.55f,y+2.64f,z+s),.09f,Steel,41,4);
                Beam(V(x,y+3.03f,z+s),V(x,y+5.56f,z+s),.16f,Girder,41,6);
                Beam(V(x,y+5.56f,z+s),V(x+1.01f,y+2.94f,z+s),.14f,Steel,41,4);
            }
            Box(.41f,2.09f,y+.08f,y+2.77f,Charcoal,42,1.72f,z);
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
                CrewBridge(x,crew?212*.3048f:62.7f,1.68f,true);
                if(crew)Drum(far?8:20,1.15f,.53f,107,136,Insulation,42,x,6);
                else for(int s=-1;s<=1;s+=2)for(int r=-1;r<=1;r+=2)Lightning(s*38,r*35,64,12);
            }else{
                Lightning(31,26,51,8);Lightning(-30,-24,51,8);
                Box(21,8,0,4.53f,0x868f92,0,1,-27);
                Box(22,9,4.53f,4.92f,Steel,41,1,-27);
            }
            Tank(-30,23,4,14);Tank(-19,23,3.3f,12);
            Raceway(-32,-4,16);
        }
        void AtlasPad(){
            Table(17,21,6.6f,7.8f);
            Mast(-8,0,58,4.6f,Dark);
            Mast(17,4,200*.3048f,6.4f,0x707d7c);
            Box(2.64f,2.8f,0,60.96f,Trim,40,18.36f,4.6f);
            for(int n=1;n<=13;n++)Platform(17,4,172*.3048f*n/12,8.1f,8.5f,Steel);
            CrewBridge(17,172*.3048f,1,false);
            for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)Lightning(s*33,k*30,62,15);
            Tank(-27,-18,4.2f,14);Tank(-27,-7,3.3f,17);Raceway(-25,-6,-13);
        }
        void ElectronPad(bool wallops){
            Table(6,6,2.85f,2.6f);
            Swingback(16.5f,-2.5f,1.58f,Charcoal);
            Tank(11,-11,1.8f,7.65f);Tank(11,-5,1.76f,7.2f);
            Box(10,4.8f,0,3.53f,Insulation,42,0,15);
            Box(10.4f,5.1f,3.53f,3.76f,Dark,41,0,15);
            Lightning(-14,14,wallops?28:21,5);
            if(wallops)Lightning(14,-15,28,5);
            if(!far)for(int j=-3;j<=3;j++)Box(.91f,.12f,.8f,2.75f,0x3e4c4f,0,j*1.27f,12.57f);
        }
    }
}
