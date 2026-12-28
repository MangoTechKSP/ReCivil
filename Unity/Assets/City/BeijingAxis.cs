using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Local east/up/north. Align to the individual OpenMapTiles building footprints.
        static readonly Mark[] BeijingAxisSet={
            new Mark("Gate","Tiananmen Gate",39.907338,116.391266,149,34.7f,2),
            new Mark("PeoplesHeroes","Monument to the People’s Heroes",39.903192,116.391428,49,37.94f,1.8f),
            new Mark("GreatHall","Great Hall of the People",39.903502,116.387327,206,46.5f,2.1f),
            new Mark("ChinaMuseum","National Museum of China",39.903716,116.395392,201,42.5f,1.91f),
            new Mark("MaoHall","Mausoleum of Mao Zedong",39.901108,116.391543,90,33.6f,1.85f),
            new Mark("Zhengyang","Zhengyangmen Gate Tower",39.899185,116.391617,61,43.65f,1.44f),
            new Mark("Qianmen","Zhengyangmen Archery Tower",39.897967,116.391659,41,35.37f,1.47f),
            new Mark("NCPA","National Centre for the Performing Arts",39.903343,116.383549,115,46.68f,1.59f)
        };
        bool BuildBeijingAxis(){
            switch(l.Id){
                case "Gate": AxisGate();break;
                case "PeoplesHeroes": AxisMonument();break;
                case "GreatHall": AxisHall(false);break;
                case "ChinaMuseum": AxisHall(true);break;
                case "MaoHall": AxisMausoleum();break;
                case "Zhengyang": AxisSouth(false);break;
                case "Qianmen": AxisSouth(true);break;
                case "NCPA": AxisTheatre();break;
                default:return false;
            }
            return true;
        }
        const int BjWall=0x9d3529,BjWood=0x862c22,BjTile=0xd99a36,BjMarble=0xe6dfce,BjShade=0x392e2b;
        // Piecewise curved eaves and hips. Outer corners lift independently of the
        // concave slope. A narrow lower band lights the silhouette at night.
        void AxisRoof(float w,float d,float y,float rise,float neck,float depth,bool gilt){
            int edge=gilt?0xefba55:0x477465,tiles=gilt?BjTile:0x555958;
            int n=far?4:10,steps=far?2:5;
            Vector3[] profile(float t,float h){
                var r=new Vector3[n*4];
                float x=Mathf.Lerp(w,neck,t)*.5f,z=Mathf.Lerp(d,depth,t)*.5f;
                for(int i=0;i<n;i++){
                    float u=2f*i/n-1;
                    float a=y+h+rise*(.31f*t+.69f*t*t)+Mathf.Pow(u,6)*Mathf.Min(1.48f,rise*.39f)*(1-t)*(1-t);
                    r[i]=V(x*u,a,z);r[n+i]=V(x,a,-z*u);r[n*2+i]=V(-x*u,a,-z);r[n*3+i]=V(-x,a,z*u);
                }
                return r;
            }
            var band=profile(0,-.52f);
            var prev=profile(0,0);
            Loft(band,prev,edge,0,false);
            Loft(profile(0,-.62f),band,0xeaaa5d,5,false);
            Loft(profile(.55f,-rise*.4f-1),profile(0,-.62f),0x462f28,0,false);
            for(int j=1;j<=steps;j++){
                var next=profile((float)j/steps,0);
                Loft(prev,next,tiles,17,j==steps);
                if(!far)for(int k=0;k<4;k++)Beam(prev[k*n],next[k*n],.22f,edge,0,5);
                prev=next;
            }
            if(depth>2)return;
            Box(neck+.7f,1.28f,y+rise-.2f,y+rise+.51f,edge);
            foreach(int s in new[]{-1,1}){
                float x=s*neck*.5f;
                Beam(V(x-s*.52f,y+rise+.1f,0),V(x+s*.45f,y+rise+1.62f,0),.45f,edge,0,6);
                Beam(V(x+s*.45f,y+rise+1.62f,0),V(x-s*.34f,y+rise+2,0),.24f,edge);
            }
        }
        void AxisGallery(float w,float d,float y,float h,int bays,bool lanterns){
            Box(w-1.1f,d-1.1f,y,y+h,BjShade);
            Box(w+.85f,d+.85f,y+h-1.4f,y+h+.14f,0x275557);
            Box(w+1,d+1,y+h-1.14f,y+h-.99f,BjTile,5);
            foreach(int s in new[]{-1,1}){
                for(int j=0;j<=bays;j++){
                    float x=w*((float)j/bays-.5f);
                    Box(.61f,.65f,y,y+h-1.3f,BjWall,0,x,s*d*.5f);
                    if(far || h<4.8f)continue;
                    Box(2,.93f,y+h-1.22f,y+h-.55f,0x4a7978,0,x,s*d*.5f);
                    Box(1.1f,1,y+h-1.56f,y+h-1.17f,0xbc985c,0,x,s*d*.5f);
                    if(j==bays)continue;
                    float mid=x+w/(2*bays);
                    Box(w/bays-.92f,.16f,y+.15f,y+h-1.95f,BjWood,0,mid,s*(d*.5f-.52f));
                    for(int k=-2;k<=2;k++)
                        Box(.61f,.18f,y+1.4f,y+h-2.15f,0x482727,0,mid+k*.79f,s*(d*.5f-.425f));
                    if(lanterns && s<0 && j!=bays/2){
                        Ball(mid,y+h-2.38f,-d*.5f-1.3f,.91f,1.19f,0xc1341c,5,4);
                        Drum(6,.18f,.18f,y+h-4.1f,y+h-3.41f,BjTile,0,mid,-d*.5f-1.3f);
                    }
                }
            }
        }
        // Build real vaulted passages and the wall above each arch separately.
        void AxisWall(float w,float d,float h,int tint,bool five,int pairs=0){
            float last=-w*.5f,z=d*.5f;
            int n=far?6:14;
            if(five)pairs=2;
            for(int i=-pairs;i<=pairs;i++){
                float x=i*12,r=i!=0?2.24f:five?3.02f:3.38f;
                float spring=i!=0?3.4f:five?4.85f:5.95f;
                Box(x-r-last,d,-5,h,tint,15,(x-r+last)*.5f);
                last=x+r;
                Vector3 arc(int j)=>V(x-r*Mathf.Cos(Mathf.PI*j/n),spring+r*Mathf.Sin(Mathf.PI*j/n),z);
                var front=V(0,0,-d);
                Box(.12f,d,-4,spring,0x635650,0,x-r+.06f);
                Box(.12f,d,-4,spring,0x635650,0,x+r-.06f);
                for(int j=0;j<n;j++){
                    var a=arc(j);var b=arc(j+1);var c=V(a.x,h,z);var e=V(b.x,h,z);
                    Quad(a,b,e,c,tint,15);
                    Quad(b+front,a+front,c+front,e+front,tint,15);
                    Quad(a, a+front,b+front,b,0x69544c);
                    if(!far)Beam(a+front,b+front,.14f,0xc78656,0,4);
                }
            }
            Box(w*.5f-last,d,-5,h,tint,15,(w*.5f+last)*.5f);
            Box(w+.6f,d+.6f,h-.12f,h+.41f,five?BjMarble:0x777a76);
        }
        // Raised lettering on the two south-facing panels. The strokes share
        // the building batch and do not depend on an installed CJK font.
        void AxisPanel(float x,string[] glyphs){
            float cell=38f/glyphs.Length;
            for(int k=0;k<glyphs.Length;k++){
                float left=x+(k+.5f)*cell-20.35f;
                Vector3 Point(char a,char b)=>V(left+(a-'0')*.3f,10.68f-(b-'0')*.31f,-18.94f);
                string strokes=glyphs[k];
                for(int i=0;i<strokes.Length;i+=4){
                    var a=Point(strokes[i],strokes[i+1]);var b=Point(strokes[i+2],strokes[i+3]);
                    var u=Vector3.Cross(Vector3.forward,(b-a).normalized)*.102f;
                    Quad(a+u,b+u,b-u,a-u,0xffedc7);
                }
            }
        }
        void AxisGate(){
            AxisWall(117,37,13,BjWall,true);
            foreach(int s in new[]{-1,1}){
                Box(64,5,-5,6.7f,BjWall,15,s*90.5f);
                Box(64,6,6.7f,7.14f,BjTile,0,s*90.5f);
                Box(40,.23f,7.36f,11.18f,0xd6ab60,0,s*31,-18.64f);
                Box(39.55f,.25f,7.59f,10.95f,0xb82218,0,s*31,-18.78f);
                Box(117,.51f,13.44f,14.2f,BjMarble,0,0,s*18.24f);
                if(!far)for(int j=-23;j<=23;j++)Box(.33f,.72f,13.33f,14.63f,White,0,j*2.5f,s*18.24f);
                foreach(int end in new[]{-1,1}){
                    float x=s*42,z=end<0?-77:35;
                    Box(3.4f,3.4f,-4,1.2f,BjMarble,15,x,z);
                    Drum(8,1.35f,.73f,1.2f,2.43f,White,0,x,z);
                    Drum(8,.74f,.55f,2.43f,8.09f,BjMarble,15,x,z);
                    Box(4.13f,.46f,6.8f,7.48f,BjMarble,0,x,z);
                    Drum(8,.61f,1.02f,8.09f,8.61f,White,0,x,z);
                    Drum(6,.49f,.32f,8.61f,9.65f,BjMarble,0,x,z);
                }
            }
            if(!far){
                // West inscription
                AxisPanel(-31,new[]{
                    "12161282828616864049",
                    "30042225505581535585858407874549",
                    "404343094399",
                    "111911818183138316861938535656898997",
                    "303660661383069637096799",
                    "411230391454340834466268629292986898",
                    "111911818189198923732575277743475667",
                    "118131363609347474797959",
                    "101313838380404334062484844848092637"
                });
                // East inscription
                AxisPanel(31,new[]{
                    "039311191989404670764676",
                    "1115118181851585414513833507559736396669",
                    "404343094399",
                    "111911818183138316861938535656898997",
                    "0393404444094499",
                    "11191181818919892474525858385427",
                    "200303334216164508375292606444845659568686895989",
                    "118131363609347474797959",
                    "101313838380404334062484844848092637"
                });
            }
            Box(5.47f,.34f,8.48f,14.98f,0xd7a049,0,0,-18.79f);
            Box(5.03f,.18f,8.67f,14.74f,0xad8765,0,0,-19.04f);
            AxisGallery(56,21,13.41f,7.35f,9,true);
            AxisRoof(66,29,21,2.95f,54,17,true);
            AxisGallery(52,16,23.93f,2.82f,9,false);
            AxisRoof(62,26,27,5.7f,42,1,true);
            for(int j=-2;j<=2;j++){
                float x=j*12.5f-3.3f;
                float w=j==0?8.6f:5.1f;
                int spans=far?4:10;
                Vector3 deck(int i,float side){
                    float t=2f*i/spans-1;
                    return V(x+side*w*.5f,.33f+1.36f*(1-t*t),-62+t*17);
                }
                for(int i=0;i<spans;i++){
                    var a=deck(i,-1);var b=deck(i+1,-1);var c=deck(i+1,1);var e=deck(i,1);
                    Quad(a,b,c,e,BjMarble,15);
                    foreach(int s in new[]{-1,1}){
                        var p=deck(i,s);var q=deck(i+1,s);
                        Beam(p+Vector3.up*.76f,q+Vector3.up*.76f,.19f,White,0,4);
                        Beam(p,q,.39f,BjMarble,0,4);
                        if(!far)Box(.38f,.38f,p.y,p.y+1.17f,White,0,p.x,p.z);
                    }
                }
            }
        }
        void AxisSouth(bool arrow){
            AxisWall(arrow?60:109,arrow?35:22,arrow?11.6f:12.6f,0x727674,false);
            if(!arrow){
                AxisGallery(41,16,13,7.85f,7,false);
                AxisRoof(48,22,21,3.2f,40,15,false);
                AxisGallery(39,14,24.15f,4.95f,7,false);
                AxisRoof(46,20,29.1f,2.8f,37,13,false);
                AxisGallery(36,12,31.83f,3.82f,7,false);
                AxisRoof(44,19,35.65f,6,29,1,false);
                foreach(int s in new[]{-1,1}){
                    Box(109,.62f,12.95f,13.88f,0x6c6e69,15,0,10.81f*s);
                    if(!far)for(int j=-29;j<=29;j++)
                        Box(.99f,.59f,13.88f,14.46f,0x737671,0,j*1.82f,10.81f*s);
                }
                return;
            }
            Box(54,19,12,29.3f,0x737677,15,0,-6);
            Box(35,13,12,26.35f,0x808380,15,0,10);
            Box(38,15,25.85f,26.7f,0x497163,0,0,10);
            var old=origin;
            origin=World(V(0,0,-6));
            for(int j=0;j<4;j++){
                for(int i=0;i<13;i++){
                    float x=(i-6)*3.95f,y=13.97f+j*3.26f;
                    Box(1.4f,.31f,y,y+1.86f,0x272528,0,x,-9.58f);
                    if(!far)Box(1.87f,.52f,y-.21f,y,0xb3ae9e,0,x,-9.58f);
                }
                foreach(int s in new[]{-1,1})
                    for(int i=0;i<5;i++)
                        Box(.33f,1.29f,13.97f+j*3.26f,15.83f+j*3.26f,0x252625,0,s*27,-7+i*3.4f);
            }
            AxisRoof(60,24,26.8f,2.35f,51,17,false);
            AxisGallery(50,15,29.1f,1.91f,7,false);
            AxisRoof(56,21,31.02f,2.35f,43,1,false);
            origin=old;
        }
        void AxisBalustrade(float w,float d,float y){
            foreach(int s in new[]{-1,1}){
                Box(w,.34f,y,y+.82f,BjMarble,0,0,s*d*.5f);
                Box(.34f,d,y,y+.82f,BjMarble,0,s*w*.5f);
                if(far)continue;
                int nx=(int)(w/3),nz=(int)(d/3);
                for(int i=0;i<=nx;i++)
                    Box(.43f,.48f,y,y+1.21f,White,0,w*((float)i/nx-.5f),s*d*.5f);
                for(int i=1;i<nz;i++)
                    Box(.48f,.43f,y,y+1.21f,White,0,s*w*.5f,d*((float)i/nz-.5f));
            }
        }
        void AxisMonument(){
            Box(57,67,-4,.51f,0xa9a599,15);
            for(int i=0;i<7;i++)Box(53-i*1.34f,63-i*1.34f,.51f+i*.21f,.72f+i*.21f,0xbdb8ab);
            AxisBalustrade(44,54,1.98f);
            Box(30,32,1.98f,3.41f,0xb4afa5,15);
            AxisBalustrade(29,31,3.41f);
            Box(17,16,3.41f,4.3f,BjMarble);
            Box(14,13,4.3f,6.7f,0xb3afa7,15);
            Box(15,14,6.7f,7.32f,BjMarble);
            Loft(Rect(11,10,7.32f),Rect(9,8,8.2f),0xbebdb5);
            Box(9,8,8.2f,10.24f,0xaaa99f,15);
            Box(10,9,10.24f,11.02f,0xd5d1c6);
            Loft(Rect(7.32f,6.4f,11.02f),Rect(6.4f,5.64f,34.5f),0xc6c4b9,15);
            foreach(int s in new[]{-1,1}){
                for(int i=-1;i<=1;i++)Box(4.21f,.2f,4.54f,6.46f,BjMarble,0,i*4.45f,s*6.54f);
                for(int i=-1;i<=1;i++)Box(.2f,3.71f,4.54f,6.46f,BjMarble,0,s*7.04f,i*4.04f);
            }
            if(!far){
                // Inset pale granite slab on the north face with its gilt vertical inscription.
                Quad(V(-2,15,3.16f),V(2,15,3.16f),V(2,31,2.9f),V(-2,31,2.9f),0xd5d0c1);
                for(int i=0;i<8;i++){
                    float y=16+i*1.93f,z=3.18f-.031f*i;
                    Box(.67f,.1f,y,y+.9f,0xb88843,0,0,z);
                }
            }
            Box(7.56f,6.87f,34.5f,35.46f,0xb5b3a8);
            Box(8.49f,7.54f,35.46f,36.1f,BjMarble);
            Loft(Rect(8.61f,7.71f,36.1f),Rect(5.4f,2.8f,37.94f),0xb8b4a8);
        }
        void AxisMausoleum(){
            Box(105.5f,105.5f,-5,1.83f,0x947267,15);
            Box(104,104,1.83f,2.12f,BjMarble);
            Box(97,97,2.12f,4,0x8e6d61,15);
            AxisBalustrade(95,95,4);
            Box(65,65,4,21.5f,0xb59a7b,15);
            foreach(int s in new[]{-1,1}){
                for(int j=0;j<12;j++){
                    float b=(j-5.5f)*6.94f;
                    Box(2.23f,2.23f,4,21.5f,0xdbc292,15,b,s*38.17f);
                    if(j>0 && j<11)Box(2.23f,2.23f,4,21.5f,0xdbc292,15,s*38.17f,b);
                }
                for(int i=0;i<10;i++)Box(37,1.86f,-1,.4f+i*.397f,0xc1b3a4,0,0,s*(60-i*1.82f));
                Box(26,.31f,4,16.9f,0x4f4336,0,0,s*32.61f);
                Box(20,.42f,17.5f,20.78f,BjMarble,0,0,s*32.65f);
                if(!far)for(int i=-5;i<=5;i++)
                    Box(.29f,.39f,4,16.9f,0xa88756,0,i*2.3f,s*32.85f);
            }
            Box(82,82,21.5f,22.68f,0xc3a065);
            Box(83,83,22.68f,23.1f,0xecc883,5);
            Loft(Rect(83,83,23.1f),Rect(68,68,25.3f),0xbc843a);
            Box(67,67,25.3f,29.65f,0xa87b3e,17);
            Box(72,72,29.65f,30.4f,0xdbb369);
            Box(73,73,30.4f,30.78f,0xffcc78,5);
            Loft(Rect(73,73,30.78f),Rect(50,50,33.6f),0xc08d48);
        }
        // The opposing facades share the plaza but differ in plan, portico section
        // and roofline. Recess both entrances behind actual colonnades.
        void AxisHall(bool museum){
            float s=museum?-1:1;
            int face=museum?0xd2ba99:0xd6c5a8,upper=museum?0xc4aa87:0xc7b491;
            Box(201,329,-6,3.6f,0xb8aa98,15);
            Box(144,308,3.6f,28.31f,face,1,-s*23);
            Box(141,305,28.31f,29.17f,0x968a79,6,-s*23);
            Box(112,118,29.17f,museum?41.07f:44.7f,upper,15,-s*10);
            Box(117,123,museum?41.07f:44.7f,l.Height,face,15,-s*10);
            Box(48,122,3.6f,30.4f,0xaa906f,15,s*47);
            foreach(int sign in new[]{-1,1}){
                float z=sign*109;
                Box(178,101,3.6f,27.3f,face,1,0,z);
                Box(184,104,27.3f,29,upper,15,0,z);
                Box(185,105,29,29.41f,0xf9d49c,5,0,z);
                Box(175,95,29.41f,museum?31.1f:33.19f,0x948575,6,0,z);
                Box(121,71,31.1f,museum?36.3f:37.1f,upper,1,-s*12,z);
                Box(123,74,museum?36.3f:37.1f,museum?37.2f:38.3f,0xb2a798,0,-s*12,z);
                if(museum)Loft(Rect(123,74,37.2f,-s*12,z),Rect(108,59,40,-s*12,z),0x766f64);
                for(int i=0;i<17;i++){
                    float p=sign*(64+5.61f*i);
                    Box(1.44f,1.85f,4,27.25f,face,15,s*89,p);
                    if(!far){
                        Box(.52f,2.8f,5.51f,24.61f,0x564739,0,s*89.14f,p+sign*2.79f);
                        for(int j=0;j<3;j++)Box(.67f,2.93f,9.34f+j*4.85f,9.68f+j*4.85f,upper,0,s*89.44f,p+sign*2.79f);
                    }
                }
            }
            Box(37,120,3.6f,5,0xb09f84,15,s*80);
            const int count=12;
            for(int i=0;i<count;i++){
                float z=(i-(count-1)*.5f)*(museum?9.5f:7.32f),x=s*(museum?95:92);
                Box(3.85f,3.85f,5,5.87f,face,15,x,z);
                if(museum)Box(2.75f,2.75f,5.87f,28.5f,face,15,x,z);
                else Drum(far?8:16,1.66f,1.41f,5.87f,28.5f,face,15,x,z);
                Box(3.9f,3.9f,28.5f,29.23f,face,0,x,z);
                Box(4.58f,4.58f,29.23f,30.11f,museum?0x8c6946:0xc0aa89,0,x,z);
                Box(.8f,4.3f,5,25.7f,0x574a39,0,s*71,z);
                if(!far)for(int j=-1;j<=1;j++)
                    Box(1,.26f,5,25.8f,0xcbab6c,0,s*71.28f,z+1.32f*j);
            }
            for(int j=0;j<15;j++)Box(1.25f,museum?109:83,-2,(j+1)/3f,0xc7b79e,0,s*(109.1f-1.16f*j));
            Box(32,119,30.11f,museum?32.5f:36.2f,face,15,s*81);
            float roof=museum?32.5f:36.2f;
            Box(36,122,roof,roof+.46f,0xf6cf95,5,s*81);
            Box(38,124,roof+.46f,roof+1.28f,museum?0x9b7855:upper,0,s*81);
            if(museum){
                Loft(Rect(38,124,roof+1.28f,s*81),Rect(28,114,roof+3.1f,s*81),0x82694f);
                Box(1.1f,27,29.31f,33.42f,0x75452b,0,s*97);
            } else {
                // Framed red enamel medallion high over the entrance.
                Beam(V(97,33.58f,0),V(98.35f,33.58f,0),3.41f,0xd9a64e,0,20);
                var center=V(98.35f,33.58f,0);
                for(int i=0;i<20;i++){
                    Vector3 rim(int j)=>center+V(.03f,3.02f*Mathf.Cos(j*Mathf.PI*.1f),3.02f*Mathf.Sin(j*Mathf.PI*.1f));
                    m.Tri(World(center),World(rim(i)),World(rim(i+1)),0xb3221e);
                }
            }
        }
        void AxisTheatre(){
            // Half-ellipsoid. Parameterize the glass boundary, so its opening
            // narrows with elevation instead of stepping between metal panels.
            int n=far?20:52,h=far?8:20;
            Drum(n*2,106.1f,106.1f,-5,0,0x607078,16,0,0,71.82f/106.1f);
            if(!far){
                // Auditorium volumes behind the curtain.
                Drum(24,32,32,0,28,0xa9703a,17,0,0,.86f);
                foreach(int sign in new[]{-1,1})
                    Drum(20,19,16,0,22,0x95643a,17,sign*54,0,1.4f);
                Drum(24,34,31,28,29,0xefbc79,5,0,0,.86f);
            }
            foreach(int s in new[]{-1,1}){
                int cut=n/4;
                Vector3 shell(int i,int j){
                    float t=j*Mathf.PI/(2*h);
                    float half=.035f+.59f*Mathf.Pow(1-Mathf.Sin(t),1.8f);
                    int k=i-n/2;
                    float u=Mathf.Abs(k)<=cut?half*k/cut:
                        Mathf.Sign(k)*Mathf.Lerp(half,Mathf.PI*.5f,(Mathf.Abs(k)-cut)/(float)(n/2-cut));
                    return V(s*106.1f*Mathf.Sin(u)*Mathf.Cos(t),46.68f*Mathf.Sin(t),s*71.82f*Mathf.Cos(u)*Mathf.Cos(t));
                }
                for(int j=0;j<h;j++)for(int i=0;i<n;i++){
                    var a=shell(i,j);var b=shell(i+1,j);var c=shell(i+1,j+1);var d=shell(i,j+1);
                    bool window=i>=n/2-cut && i<n/2+cut;
                    if(j==h-1)m.Tri(World(a),World(b),World(V(0,46.68f,0)),0x8a979e,18);
                    else if(window)GlassQuad(a,b,c,d,0x698a97);
                    else Quad(a,b,c,d,(i+j*3)%7==0?0x85919a:0x97a4ac,18);
                    if(!far && i>=n/2-cut && i<=n/2+cut && j<h-1){
                        bool edge=i==n/2-cut || i==n/2+cut;
                        if(edge || (i%2==0 && j<13))Beam(a,d,edge?.35f:.095f,edge?Steel:Dark,0,4);
                        if(j%2==0 && window)Beam(a,b,.11f,Steel,0,4);
                    }
                }
            }
        }
    }
}
