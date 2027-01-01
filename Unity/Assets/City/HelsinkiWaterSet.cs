using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] HelsinkiWaterSet={
            new HelsinkiSite("HELMarket","Market Square and Empress Stone",60.1676600,24.9544400,86,20,12.4f,3),
            new HelsinkiSite("HELOldMarket","Old Market Hall",60.1661613,24.9527822,12,44,13.7f,3.2f),
            new HelsinkiSite("HELSkyWheel","SkyWheel Helsinki",60.1667300,24.9594500,22,15,40,90),
            new HelsinkiSite("HELAllas","Allas Sea Pool",60.1670300,24.9578500,47,46,10.6f,2.6f),
            new HelsinkiSite("HELLoyly","Loyly",60.1521191,24.9304653,37,24,8.8f,65),
            new HelsinkiSite("HELOlympia","Olympia Terminal",60.1607800,24.9588150,45,32,16.1f,-53),
            new HelsinkiSite("HELSuomenlinna","Suomenlinna Church and Lighthouse",60.1478590,24.9863680,20,23,41.8f,-26.5f),
            new HelsinkiSite("HELKingsGate","King's Gate and Ramparts",60.1396000,24.9899500,27,23,10.8f,150),
        };
        bool BuildHelsinkiWater(){
            switch(l.Id){
                case "HELMarket": HwMarket();return true;
                case "HELOldMarket": HwHall();return true;
                case "HELSkyWheel": HwWheel();return true;
                case "HELAllas": HwAllas();return true;
                case "HELLoyly": HwLoyly();return true;
                case "HELOlympia": HwOlympia();return true;
                case "HELSuomenlinna": HwBeacon();return true;
                case "HELKingsGate": HwGate();return true;
                default:return false;
            }
        }

        // Glazed elevations follow the curtain atlas's 1.65 by 3.90 metre pitch.
        // Keep the ground-floor doors and terrace glazing on separate circuits.
        void HwWall(Vector3 p,Vector3 q,float h,int cells,int rows,int colour,int kind=3){
            var v=V(0,h,0);
            m.Face(World(p),World(q),World(q+v),World(p+v),colour,kind,
                cells*(kind==2?2.55f:1.65f),rows*(kind==2?3.25f:3.9f));
        }
        void HwGlass(Vector3 p,Vector3 q,float h,int colour=0x9fc7d3){
            if(far || glass==null)return;
            var v=V(0,h,0);
            glass.Face(World(p),World(q),World(q+v),World(p+v),colour);
        }
        void HwRail(Vector3 p,Vector3 q,int count,float height=1.04f,int metal=0x53646a,bool clear=true){
            if(far)return;
            var up=V(0,height,0);
            Beam(p+up,q+up,.045f,metal,41,4);
            if(clear)HwGlass(p,q,height,0xa9c3c6);
            else Beam(p+up*.46f,q+up*.46f,.028f,metal,41,4);
            for(int i=0;i<=count;i++){
                var a=Vector3.Lerp(p,q,(float)i/count);
                Beam(a,a+up,.042f,metal,41,4);
            }
        }
        void HwTri(Vector3 a,Vector3 b,Vector3 c,int colour,int style=0){
            m.Tri(World(a),World(b),World(c),colour,style);
        }
        // Door or round-headed light, viewed from the right of the given tangent.
        void HwArch(Vector3 foot,Vector3 u,float radius,float rise,float trim,int frame,int face,bool door=false){
            var n=Vector3.Cross(u,Vector3.up);
            var p=foot+V(0,rise,0)+n*.055f;
            var v=u*radius;
            var top=V(0,rise,0);
            if(door)Quad(p-v-top,p+v-top,p+v,p-v,face,40);
            else HwWall(p-v-top,p+v-top,rise,1,1,face);
            int count=far?5:12;
            for(int i=0;i<count;i++){
                float a=Mathf.PI*i/count,b=Mathf.PI*(i+1)/count;
                var a1=u*Mathf.Cos(a)+Vector3.up*Mathf.Sin(a);
                var b1=u*Mathf.Cos(b)+Vector3.up*Mathf.Sin(b);
                HwTri(p,p+a1*radius,p+b1*radius,door?0x364447:0x405764);
                Quad(p+a1*radius,p+a1*(radius+trim),p+b1*(radius+trim),p+b1*radius,i%3==1?frame:frame-0x060606);
                if(!far && i>0 && i%3==0)Beam(p+n*.034f,p+a1*radius+n*.034f,.024f,frame,0,4);
            }
            for(int s=-1;s<=1;s+=2){
                var a=p+s*v;
                var b=a+s*u*trim;
                if(s<0)Quad(b-top,a-top,a,b,frame);
                else Quad(a-top,b-top,b,a,frame);
            }
            if(far)return;
            var c=p+n*.046f;
            Beam(c-v,c+v,.047f,frame,0,4);
            Beam(c-top,c,.046f,door?0x856344:frame,0,4);
            if(door){
                for(int s=-1;s<=1;s+=2){
                    var mid=c+v*(s*.5f);
                    HwGlass(mid-v*.37f-top*.65f,mid+v*.37f-top*.65f,rise*.57f);
                    Beam(c-top*.61f+v*(s*.12f)+n*.011f,c-top*.47f+v*(s*.12f)+n*.011f,.035f,0xa78652,41,5);
                }
            }
        }

        void HwMarket(){
            const int granite=0x956e60,bronze=0xb68742,gilt=0xeaba57;
            var paving=new HelsinkiPaving(m,origin,yaw,!far);
            paving.Deck(171,35.7f,-.65f,.12f,0xaaa399,34,0,-1.85f);
            paving.Light(V(0,0,0),1.07f);
            // Light granite kerb, drainage channels and darker cross-aisle.
            Box(171,.76f,.10f,.16f,0xcac5b7,34,0,-19.2f);
            paving.Deck(6.6f,34.9f,.11f,.144f,0x978f87,34,0,-1.47f);
            if(!far){
                for(int k=-4;k<=4;k++){
                    if(k==0)continue;
                    Box(.19f,34.9f,.118f,.143f,0x766f68,0,19*k,-1.47f);
                }
                for(int i=0;i<10;i++){
                    float x=-77+17.1f*i;
                    Drum(7,.21f,.14f,.14f,.58f,0x364046,41,x,-19.22f);
                    Box(.82f,.29f,.53f,.64f,0x455054,41,x,-19.22f);
                }
            }
            for(int k=0;k<4;k++)Box(4.7f-k*.54f,4.7f-k*.54f,.14f+.19f*k,.33f+.19f*k,0x8b7a70,34);
            Box(2.46f,2.46f,.9f,1.15f,0x695751);
            Box(2.02f,2.02f,1.14f,2.69f,granite);
            Box(2.32f,2.32f,2.68f,2.92f,0xb49080);
            Loft(Rect(1.47f,1.47f,2.92f),Rect(.84f,.84f,10.23f),granite);
            Loft(Rect(.84f,.84f,10.23f),Rect(.36f,.36f,10.57f),0xa57d6a);
            Drum(8,.3f,.41f,10.54f,10.92f,gilt,39);
            Drum(8,.41f,.2f,10.92f,11.27f,gilt,39);
            Drum(7,.22f,.32f,11.15f,11.72f,bronze,39);
            // Two crowned heads and parted flight feathers on the gilt globe.
            for(int s=-1;s<=1;s+=2){
                Beam(V(0,11.51f,0),V(s*.29f,11.98f,0),.113f,gilt,39);
                Drum(6,.15f,.1f,11.9f,12.11f,gilt,39,s*.29f);
                HwTri(V(s*.29f,12.02f,0),V(s*.53f,11.94f,0),V(s*.38f,12.08f,0),bronze,39);
                Quad(V(s*.13f,11.55f,.01f),V(s*.67f,11.21f,.01f),V(s*.97f,11.97f,0),V(s*.19f,11.72f,0),gilt,39);
                if(far)continue;
                for(int i=0;i<6;i++)
                    Beam(V(s*(.21f+i*.072f),11.59f,i*.009f),V(s*(.6f+i*.084f),11.18f+i*.182f,.04f),.057f,i%2==0?gilt:bronze,39,4);
                for(int j=0;j<4;j++){
                    Box(1.32f-.08f*j,.026f,2.27f-j*.19f,2.31f-j*.19f,gilt,39,0,s*1.016f);
                }
            }
            Drum(7,.065f,.18f,11.65f,12.37f,gilt,39);
            // Recessed pin spots face the shaft from the four pedestal corners.
            if(!far)for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                Box(.26f,.26f,.32f,.43f,0x544943,41,i*2.16f,j*2.16f);
                Box(.19f,.19f,.425f,.471f,0xd19847,5,i*2.16f,j*2.16f);
            }
            // Clusters leave distinct promenades along the pier and the monument.
            void Stand(float x,float z,float w,int tint,int side,bool cafe){
                float d=cafe?6.6f:4.15f;
                paving.Light(V(x,0,z+side*d*.5f),cafe?.64f:.36f);
                float height=cafe?3.84f:3.26f;
                Loft(Rect(w,d,2.34f,x,z),Rect(w*.57f,.16f,height,x,z),tint);
                Box(w+.02f,d+.01f,2.1f,2.35f,tint,0,x,z);
                Box(w-.4f,.23f,.12f,2.16f,cafe?0xd0baa0:0x997956,0,x,z-side*(d*.5f-.22f));
                Box(w-.21f,1.08f,.12f,1.02f,cafe?0x9a7661:0x997045,0,x,z+side*(d*.5f-.74f));
                if(far)return;
                for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                    Box(.084f,.084f,.12f,2.14f,0xddd7c7,41,x+i*(w*.5f-.2f),z+j*(d*.5f-.2f));
                for(int k=0;k<4;k++){
                    float u=x+(k-1.5f)*(w-.45f)/4;
                    Box((w-.57f)*.25f,.79f,1.02f,1.19f,0xc19b6c,0,u,z+side*(d*.5f-.76f));
                    Box((w-.83f)*.25f,.62f,1.18f,1.26f,cafe?0x795643:k==0?0xb84d39:k==1?0xe19642:k==2?0x71954d:0x544453,0,u,z+side*(d*.5f-.76f));
                }
                // Short warm tubes fixed below the fabric valance. The produce
                // trays have white-painted rims and small handwritten price cards.
                float lip=z+side*d*.5f;
                for(int k=-1;k<=1;k+=2){
                    float u=x+k*w*.226f;
                    Box(w*.343f,.154f,2.025f,2.138f,0x795239,0,u,lip-side*.077f);
                    Box(w*.31f,.139f,1.947f,2.043f,cafe?0xeaa453:0xdda05c,5,u,lip-side*.032f);
                    float v=z+side*(d*.5f-.36f);
                    Box(.045f,.049f,1.14f,1.58f,0x574b40,0,u,v);
                    Box(.51f,.038f,1.41f,1.64f,0xe9e1ce,0,u,v);
                    var pt=V(u,1.49f,v+.022f*side);
                    Quad(pt-V(.15f*side,0,0),pt+V(.15f*side,0,0),pt+V(.15f*side,.059f,0),pt+V(-.15f*side,.059f,0),0x443c36);
                }
                Box(w-.46f,.071f,1.089f,1.179f,0xe6d8bf,0,x,lip-side*.262f);
                // A line of canvas ties and a ridge pole break the roof planes.
                Beam(V(x-w*.29f,height,z),V(x+w*.29f,height,z),.041f,0xe1caac,0,4);
                for(int k=-1;k<=1;k+=2){
                    var apex=V(x+k*w*.285f,height,z);
                    Beam(apex,V(x+k*w*.5f,2.36f,lip),.031f,0xe8c195,0,4);
                    if(cafe)Beam(apex,V(x+k*w*.5f,2.36f,z-side*d*.5f),.032f,0xe5c7a2,0,4);
                }
                // Evening café pendant lamps and window-like strip at the rear.
                if(cafe){
                    for(int i=-2;i<=2;i++){
                        float u=x+i*w*.18f;
                        var p=V(u,1.99f,lip-side*.17f);
                        Beam(p,p+V(0,.16f,0),.026f,0x514333,0,4);
                        Drum(6,.093f,.12f,1.76f,2.0f,0xf6bb77,5,u,p.z);
                    }
                    Box(w*.61f,.082f,1.34f,1.51f,0xad6333,5,x,z-side*(d*.5f-.081f));
                }
            }
            for(int side=-1;side<=1;side+=2){
                for(int k=0;k<10;k++){
                    float u=side*(11.3f+k*6.52f+(k>=5?4:0));
                    if(side>0 && k==5)continue;
                    if(k!=2 || side>0)Stand(u,-9.7f,6.13f,k%4==0?0xe8dbc5:k==3?0xc8462b:0xe67529,k%3==0?1:-1,false);
                    if(k!=4 && k!=8)Stand(u,1.3f,5.86f,k%3==1?0xd3472a:0xed832e,-1,false);
                }
                Stand(side*23.4f,12.45f,14.6f,0xe27b36,-1,true);
                Stand(side>0?62:-49,12.12f,11.3f,0xd6cdbb,-1,true);
                for(int i=0;i<3;i++){
                    float x=side*(6.3f+i*34.5f);
                    paving.Light(V(x,0,15.44f));
                    Drum(6,.14f,.066f,.115f,5.32f,0x465356,41,x,15.44f);
                    Drum(6,.31f,.39f,5.32f,5.82f,0xf2cc87,5,x,15.44f);
                    Drum(6,.46f,.084f,5.82f,6.16f,0x373f42,41,x,15.44f);
                }
            }
            paving.Bake();
        }

        void HwHall(){
            const int red=0x9d523d,brick=0xb36348,ivory=0xe2c595,copper=0x536862;
            const float x0=-.2f;
            void Lantern(Vector3 basePt,Vector3 outward){
                var pos=basePt+outward*.425f;
                Beam(basePt,pos,.066f,0x51493c,41,4);
                Drum(6,.109f,.234f,pos.y-.76f,pos.y-.62f,0x3d4e48,41,pos.x,pos.z);
                Drum(6,.214f,.243f,pos.y-.62f,pos.y-.19f,0xffc579,5,pos.x,pos.z);
                Drum(6,.301f,.079f,pos.y-.19f,pos.y+.028f,0x43574d,42,pos.x,pos.z);
            }
            // Soft interior light above the timber door leaves. The mullions
            // remain separate from the source and the outer transparent pane.
            void Fanlight(Vector3 foot,Vector3 right,float span){
                if(far)return;
                var n=Vector3.Cross(right,Vector3.up);
                var p=foot+n*.069f;
                for(int side=-1;side<=1;side+=2){
                    var centre=p+right*(side*span*.5f);
                    var half=right*(span*.356f);
                    var sill=centre+V(0,1.65f,0);
                    HwWall(sill-half,sill+half,1.17f,1,1,0x9d795a);
                    Beam(sill-half+n*.036f,sill+half+n*.036f,.049f,0x926541,0,4);
                }
                var head=p+V(0,2.93f,0);
                Beam(head-right*span*.86f,head+right*span*.86f,.048f,0xc38342,5,4);
            }
            var pavement=new HelsinkiPaving(m,origin,yaw,!far);
            pavement.Deck(20.22f,87.2f,-.62f,.16f,0x9a958b,34,.93f);
            for(int j=-1;j<=1;j+=2){
                pavement.Light(V(j*10,0,0));
                pavement.Light(V(j*4.2f,0,43),.62f);
                pavement.Light(V(j*4.2f,0,-43),.62f);
            }
            pavement.Bake();
            Box(17.24f,85.8f,.16f,.81f,0x7d6a5b,34,x0);
            Box(16.8f,85.6f,.79f,6.26f,brick,37,x0);
            Box(6.36f,85.4f,6.24f,9.14f,red,37,x0);
            Box(19.5f,12.1f,.16f,7.35f,red,37,.85f,.24f);
            for(int s=-1;s<=1;s+=2){
                // Vertical monitor carries daylight down the centre of both aisles.
                float edge=x0+s*8.4f;
                var u=V(0,0,-s);
                var a=V(edge+s*.28f,6.35f,s*42.75f);
                var b=V(x0+s*3.18f,8.12f,s*42.75f);
                Quad(a,b,b+u*85.5f,a+u*85.5f,copper,42);
                Quad(V(x0+s*3.55f,9.32f,42.75f*s),V(x0,10.69f,42.75f*s),
                     V(x0,10.69f,-42.75f*s),V(x0+s*3.55f,9.32f,-42.75f*s),0x52635c,42);
                Box(.31f,85.4f,9.01f,9.36f,copper,42,x0+3.34f*s);
                Box(.5f,85.6f,5.9f,6.37f,ivory,34,edge);
                for(int t=-1;t<=1;t+=2){
                    float z=t*24.52f;
                    var c=V(edge,1.38f,z);
                    HwWall(V(x0+s*3.2f,8.14f,z)-u*18.03f,V(x0+s*3.2f,8.14f,z)+u*18.03f,.84f,19,1,0x81908c);
                    if(far)HwWall(c-u*17.92f+V(s*.044f,0,0),c+u*17.92f+V(s*.044f,0,0),3.86f,10,1,0xc08a6e,2);
                    else {
                        for(int k=0;k<9;k++){
                            float zz=z+4*(k-4);
                            HwArch(V(edge,1.38f,zz),u,.93f,2.72f,.17f,ivory,0x71858c);
                            Box(.37f,.46f,.77f,6.02f,red,37,edge,zz+1.96f);
                            Box(.44f,.76f,4.74f,4.98f,ivory,34,edge,zz+1.96f);
                            Box(.31f,2.53f,1.14f,1.38f,ivory,34,edge,zz);
                            Beam(V(edge+s*.11f,5.32f,zz),V(edge+s*.11f,5.68f,zz),.135f,ivory,0,4);
                            if(k==1 || k==5)Lantern(V(edge,4.54f,zz+1.96f),V(s,0,0));
                        }
                        Box(.1f,36.18f,1,1.13f,0xcfaa72,0,edge+.017f*s,z);
                        Box(.092f,36.18f,5.02f,5.19f,0xe0bc86,0,edge+.018f*s,z);
                    }
                }
                // Cross hall with paired side doors and a roof lantern.
                float portal=.85f+s*9.75f;
                for(int j=-1;j<=1;j+=2){
                    HwArch(V(portal,.16f,.24f+2.42f*j),u,1.42f,2.96f,.29f,ivory,0x623f31,true);
                    Fanlight(V(portal,.16f,.24f+2.42f*j),u,1.42f);
                }
                if(!far)Lantern(V(portal,4.38f,.24f),V(s,0,0));
                Box(.44f,12.46f,5.79f,6.12f,ivory,34,portal,.24f);
                Box(.48f,12.56f,7.08f,7.44f,ivory,34,portal,.24f);
                var end=V(x0,0,s*42.8f);
                var r=V(s,0,0);
                Box(6.71f,.84f,5.68f,10.9f,red,37,x0,s*42.52f);
                Box(7.05f,1.09f,10.77f,11.17f,ivory,34,x0,s*42.52f);
                Loft(Rect(6.86f,1.02f,11.17f,x0,s*42.52f),Rect(.42f,.47f,12.56f,x0,s*42.52f),red,37);
                for(int j=-1;j<=1;j+=2){
                    float x=x0+s*j*4.2f;
                    // Stepped shoulders mask the rake at each end of the zinc roof.
                    Loft(Rect(5.5f,.48f,6.21f,x0+s*j*5.8f,42.6f*s),Rect(1.07f,.48f,8.33f,x0+s*j*3.61f,42.6f*s),red,37);
                    HwArch(V(x,.16f,s*42.8f),r,1.47f,2.99f,.32f,ivory,0x674435,true);
                    Fanlight(V(x,.16f,s*42.8f),r,1.47f);
                    if(!far)Lantern(V(x0+j*2.014f,4.26f,s*42.8f),V(0,0,s));
                    for(int slot=0;slot<2;slot++){
                        float dx=slot==0?3.25f:8.12f;
                        float v=x0+j*dx,high=dx<4?11.44f:7.41f;
                        Box(.52f,1.1f,dx<4?5.38f:.76f,high,brick,37,v,s*42.57f);
                        Box(.78f,1.3f,high-.17f,high+.14f,ivory,34,v,s*42.57f);
                        Drum(5,.38f,.045f,high+.14f,high+.98f,copper,42,v,s*42.57f);
                    }
                    if(far)continue;
                    HwArch(V(x0+s*j*7,.99f,s*42.8f),r,.58f,2.45f,.16f,ivory,0x5e7778);
                    for(int i=0;i<5;i++)Box(.84f,.12f,5.51f+i*.39f,5.67f+i*.39f,ivory,0,x0+j*5.34f,s*42.82f);
                }
                HwArch(end+V(0,5.86f,s*.17f),r,2.26f,2.11f,.34f,ivory,0x5a7377);
                // Outline the fan of the great end window with alternating
                // sandstone voussoirs and narrow bronze light fittings.
                if(!far)for(int j=0;j<12;j++){
                    float arcStart=j*Mathf.PI/12,arcEnd=(j+1)*Mathf.PI/12;
                    var fan=V(x0,7.97f,s*43.056f);
                    var d=r*Mathf.Cos(arcStart)+Vector3.up*Mathf.Sin(arcStart);
                    var e=r*Mathf.Cos(arcEnd)+Vector3.up*Mathf.Sin(arcEnd);
                    Quad(fan+d*2.36f,fan+d*2.56f,fan+e*2.56f,fan+e*2.36f,j%2==0?0xf2d3a4:0xb7774d,34);
                    Beam(fan+d*2.258f,fan+e*2.258f,.035f,0xc88849,5,4);
                }
                Box(16.93f,.29f,4.96f,5.31f,ivory,34,x0,s*42.78f);
                Box(16.91f,.26f,5.47f,5.61f,0xdcb176,34,x0,s*42.78f);
                HwArch(end+V(0,.9f,0),r,.85f,2.36f,.2f,ivory,0x586b72);
                if(!far){
                    for(int k=-2;k<=2;k++)Box(.067f,.14f,5.86f,9.91f-.29f*Math.Abs(k),ivory,0,x0+.74f*k,s*43.056f);
                    for(int k=-9;k<=9;k++)Box(.31f,.26f,10.49f,10.79f,ivory,0,x0+.33f*k,s*42.96f);
                }
            }
            Loft(Rect(20.25f,12.91f,7.43f,.85f,.24f),Rect(7.2f,5.4f,10.17f,.5f,.24f),copper,42);
            Box(6.25f,5.23f,10.14f,11.98f,0x586f72,3,.5f,.24f);
            Loft(Rect(6.95f,5.86f,11.98f,.5f,.24f),Rect(2.44f,.63f,13.68f,.5f,.24f),0x485c54,42);
        }

        void HwWheel(){
            const int enamel=0xe0e2dc,blue=0x256794,ink=0x254a67;
            const float hub=21.31f,rim=18.59f;
            var apron=new HelsinkiPaving(m,origin,yaw,!far);
            apron.Deck(42,29,-.78f,.11f,0x969696,43);
            for(int j=-1;j<=1;j+=2){
                apron.Light(V(j*5,0,4.3f),.6f);
                apron.Light(V(j*5,0,-4.3f),.6f);
                apron.Light(V(j*15.06f,0,1.3f),.9f);
            }
            apron.Bake();
            Box(18.6f,9.1f,.11f,.48f,0xb5b5ab,43);
            // The entrance pavilions flank the loading platform, below the sweep.
            for(int s=-1;s<=1;s+=2){
                float x=s*15.06f;
                Box(6.57f,10.31f,.11f,3.27f,0xf2eee4,42,x,6.5f);
                Box(6.92f,10.78f,3.22f,3.47f,0xeeeade,42,x,6.5f);
                HwWall(V(x-2.9f,.47f,11.68f),V(x+2.9f,.47f,11.68f),2.23f,4,1,0x52778a);
                HwWall(V(x+3,.19f,1.317f),V(x-3,.19f,1.317f),2.63f,3,1,0x4d7180);
                // Ticket counter, recessed transom and a short wayfinding band.
                Box(4.91f,.81f,2.81f,2.98f,ink,42,x,1.03f);
                Box(4.52f,.085f,2.82f,2.956f,0x508ecf,5,x,.607f);
                if(!far){
                    Box(4.88f,.14f,2.68f,2.83f,0xf0d4a4,5,x,1.19f);
                    Box(2.85f,.49f,.12f,1.13f,enamel,42,x,1.09f);
                    Box(3.17f,.56f,1.12f,1.18f,ink,42,x,1.04f);
                }
                for(int j=-1;j<=1;j+=2){
                    var basePt=V(j*10.74f,.21f,s*8.66f);
                    Box(2.36f,2.32f,.11f,.67f,0x979797,43,basePt.x,basePt.z);
                    Beam(basePt,V(0,hub,s*3.47f),.59f,enamel,42,far?5:10);
                    if(!far)Beam(V(j*8.97f,3.61f,s*7.8f),V(0,hub,s*4.22f),.185f,White,42);
                }
                Beam(V(-10.79f,.78f,s*8.54f),V(10.79f,.78f,s*8.54f),.24f,Steel,41,5);
                Beam(V(-6.91f,7.65f,s*6.83f),V(6.91f,7.65f,s*6.83f),.24f,enamel,42,5);
                Box(17.4f,3.09f,3.94f,4.18f,enamel,42,0,s*4.19f);
                for(int j=-1;j<=1;j++){
                    Box(4.81f,.108f,3.91f,4.04f,0x679ac2,5,j*5.61f,s*5.72f);
                    if(!far)Box(4.22f,.24f,3.82f,3.945f,0xf4d2a4,5,j*5.61f,s*4.38f);
                }
                for(int j=-2;j<=2;j++)Box(.15f,.15f,.43f,3.96f,Steel,41,j*4.19f,s*3.99f);
                HwRail(V(-8.5f,.48f,s*2.9f),V(8.5f,.48f,s*2.9f),8);
            }
            Beam(V(0,hub,-4.63f),V(0,hub,4.63f),1.48f,enamel,42,far?10:20);
            Vector3 At(float t,float r,float z){
                float a=t*Mathf.PI/15;
                return V(r*Mathf.Sin(a),hub+r*Mathf.Cos(a),z);
            }
            for(int i=0;i<30;i++){
                for(int s=-1;s<=1;s+=2){
                    float z=1.55f*s;
                    Beam(At(i,rim,z),At(i+1,rim,z),.168f,enamel,42,4);
                    Beam(At(i,1.2f,s*2.46f),At(i,rim,z),i%3==0?.113f:.061f,enamel,42,4);
                    // Ten blue strips follow the heavy radial members. The
                    // smaller tension rods are deliberately left as bare steel.
                    if(i%3==0){
                        var root=At(i,1.2f,s*2.46f);var tip=At(i,rim,z);
                        var offset=V(0,0,s*.109f);
                        Beam(Vector3.Lerp(root,tip,.043f)+offset,Vector3.Lerp(root,tip,.881f)+offset,
                            .058f,i%2==0?0x2766cf:0x367ebe,5,4);
                    }
                    if(!far){
                        Beam(At(i,rim-.93f,z),At(i+1,rim-.93f,z),.074f,0xc4cfda,41,4);
                        Beam(At(i,rim-.93f,z),At(i+1,rim,z),.067f,enamel,42,4);
                        Beam(At(i,rim-.93f,z),At(i,rim,z),.073f,enamel,42,4);
                        Beam(At(i,1.26f,s*1.42f),At(i+1,rim-.93f,z),.038f,0xadb8b8,41,4);
                        Beam(At(i,rim+.063f,z+s*.15f),At(i+1,rim+.063f,z+s*.15f),.052f,0x467fdc,5,4);
                    }
                    var cap=At(i,1.48f,s*4.62f);
                    var next=At(i+1,1.48f,s*4.62f);
                    HwTri(V(0,hub,s*4.81f),cap,next,blue,42);
                    // Follow the conical hub cover with a narrow illuminated bezel.
                    Quad(At(i,1.14f,s*4.685f),At(i+1,1.14f,s*4.685f),
                         At(i+1,.96f,s*4.709f),At(i,.96f,s*4.709f),0x5899ee,5);
                    if(!far)HwTri(V(0,hub,s*4.83f),At(i,.78f,s*4.75f),At(i+1,.78f,s*4.75f),White,42);
                }
                Beam(At(i,rim,-1.66f),At(i,rim,1.66f),.118f,Steel,41,5);
                var axle=At(i,rim,0);
                int skin=i==7?0xaf7751:i==23?0x26343a:blue;
                float x=axle.x,y=axle.y;
                int glow=i==7?0xda813d:i==23?0xccad87:i%3==0?0x467fc9:0x4075aa;
                for(int side=-1;side<=1;side+=2){
                    float d=side*(far?1.19f:1.235f);
                    Box(.93f,.069f,y-1.73f,y-1.614f,glow,5,x,d);
                }
                if(far){
                    Box(1.94f,2.36f,y-2.11f,y-.16f,skin,42,x);
                    continue;
                }
                // Walnut sauna, dark VIP capsule and twenty-eight blue cabins.
                var baseRing=Ring(8,1.13f,y-1.69f,Mathf.PI/8,1.18f,x);
                var topRing=Ring(8,1.13f,y-.55f,Mathf.PI/8,1.18f,x);
                Loft(Ring(8,.91f,y-2.1f,Mathf.PI/8,1.18f,x),baseRing,skin,i==7?17:42);
                Loft(topRing,Ring(8,.88f,y-.16f,Mathf.PI/8,1.18f,x),skin,i==7?17:42);
                Box(1.18f,.49f,y-1.73f,y-1.32f,ink,0,x);
                Box(1.09f,.3f,y-.634f,y-.51f,i==7?0xe1a768:0x8dc1dd,5,x);
                for(int k=0;k<8;k++){
                    var p=baseRing[k];var q=baseRing[(k+1)%8];
                    Beam(p,topRing[k],.054f,skin,42,4);
                    if(i==7 && k%2!=0)Quad(p,q,topRing[(k+1)%8],topRing[k],skin,17);
                    else HwGlass(p,q,1.14f,i==23?0x52646e:0x529acc);
                }
                Beam(axle+V(0,-.19f,0),axle,.11f,Dark,41);
            }
        }

        void HwAllas(){
            const int spruce=0xb7895b,wood=0xbba486,hull=0x40474b;
            // Separate pontoon, quay and gangways. The pools are holes in the
            // timber, with their surfaces just below the coping, never at sea level.
            Box(37.8f,81.4f,-1.5f,.56f,hull,42,-27,-1.6f);
            var boards=new HelsinkiPaving(m,origin,yaw,!far);
            void Deck(float a,float b,float c,float d){
                boards.Deck(b-a,d-c,.55f,.92f,wood,17,(a+b)*.5f,(c+d)*.5f);
            }
            Deck(-45.9f,-8.1f,-42.3f,-38.25f);
            Deck(-45.9f,-8.1f,-23,-17.38f);
            Deck(-45.9f,-8.1f,-.18f,12.46f);
            Deck(-45.9f,-8.1f,21.06f,39.1f);
            void Pool(float a,float b,float c,float d,int water,int lanes){
                Deck(-45.9f,a,c,d);Deck(b,-8.1f,c,d);
                Quad(V(a,.818f,d),V(b,.818f,d),V(b,.818f,c),V(a,.818f,c),water);
                // Small fittings just under the coping. The plaque stays
                // distinct from the darker water and the line of lane ropes.
                int fittings=lanes>0?lanes:3;
                for(int i=0;i<fittings;i++){
                    float station=c+(d-c)*(i+.5f)/fittings;
                    for(int side=-1;side<=1;side+=2){
                        float lip=side<0?b:a;
                        int tint=lanes>0?0x35a8c3:water==0x366979?0x396f87:0x55a7a6;
                        Box(.16f,.74f,.825f,.911f,tint,5,lip+side*.067f,station);
                        if(!far){
                            Box(.17f,.49f,.956f,.986f,0x8fa59f,41,lip-side*.17f,station);
                            Box(.115f,.31f,.979f,.999f,0x86b8b0,5,lip-side*.17f,station);
                        }
                    }
                }
                if(far)return;
                for(int t=0;t<=lanes;t++){
                    float z=c+(d-c)*t/Math.Max(1,lanes);
                    if(lanes>0)Box(b-a,.13f,.81f,.845f,0x1d747f,0,(a+b)*.5f,z);
                    if(t>0 && t<lanes){
                        Beam(V(a,.855f,z),V(b,.855f,z),.041f,t%2==0?0xeacfa0:0xb74635,0,4);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    float x=s==1?a:b;
                    float z=(c+d)*.5f;
                    Box(.37f,d-c+.76f,.9f,.964f,0xd5c2a9,0,x-.185f*s,z);
                    Box(b-a,.37f,.9f,.964f,0xe0ceaf,0,(a+b)*.5f,z-s*(d-c+.37f)*.5f);
                    float laneEdge=z-s*(d-c+.36f)*.5f;
                    for(int k=0;k<4;k++)
                        Box((b-a)*.177f,.087f,.955f,.99f,0x4496a8,5,a+(k+.5f)*(b-a)*.25f,laneEdge);
                    float at=z+(d-c)*s*.32f;
                    for(int j=-1;j<=1;j+=2){
                        var p=V(x-s*.48f,.92f,at+j*.31f);
                        var q=p+V(.68f*s,.0f,0);
                        Beam(p,p+V(0,.78f,0),.039f,White,41);
                        Beam(p+V(0,.78f,0),q+V(0,.78f,0),.039f,White,41);
                        Beam(q-V(0,.12f,0),q+V(0,.8f,0),.039f,White,41);
                    }
                }
            }
            Pool(-41.65f,-16.65f,-38.25f,-23,0x319eb1,6);
            Pool(-42.1f,-30.5f,-17.38f,-.18f,0x63bac0,0);
            Pool(-42.25f,-30.55f,12.46f,21.06f,0x366979,0);
            HwRail(V(-45.72f,.92f,-42),V(-45.72f,.92f,38.8f),27,1,0x554c42,false);
            for(int i=0;i<3;i++){
                float z=23.21f+i*6.21f;
                Box(11.85f,3.66f,.92f,3.82f,spruce,17,-36.48f,z);
                Box(12.18f,3.99f,3.82f,4.05f,0x515154,42,-36.48f,z);
                HwWall(V(-42.44f,1.26f,z-1.57f),V(-42.44f,1.26f,z+1.57f),2.09f,2,1,0x62828b);
                // Individual sauna entrances and a high frosted light.
                Box(8.64f,.105f,3.42f,3.61f,0x825436,17,-36.1f,z-1.832f);
                Box(7.87f,.056f,3.46f,3.57f,0xb6733b,5,-36.1f,z-1.89f);
                if(!far){
                    Box(.17f,1.18f,.93f,3.23f,0x625044,17,-30.53f,z-.62f);
                    Box(.092f,.86f,1.76f,3.01f,0x835037,0,-30.42f,z-.62f);
                    HwGlass(V(-30.35f,1.76f,z-.19f),V(-30.35f,1.76f,z-1.05f),1.25f);
                    Box(.36f,.24f,2.27f,2.89f,0xe3a95f,5,-30.42f,z+.51f);
                    Box(.41f,.29f,2.88f,2.99f,hull,41,-30.42f,z+.51f);
                    Drum(6,.17f,.17f,4.04f,4.88f,hull,41,-33.5f,z);
                }
            }
            for(int k=-1;k<=1;k+=2){
                HwRail(V(-45.74f,.92f,-1.6f+k*40.45f),V(-8.3f,.92f,-1.6f+k*40.45f),14,1,0x665642,false);
                Box(4,4.36f,.36f,.98f,spruce,17,-7.23f,k*20);
                for(int j=-1;j<=1;j+=2)
                    Box(3.69f,.115f,.963f,1.045f,0xe7ad65,5,-7.23f,k*20+j*2.1f);
                if(far)continue;
                for(int s=-1;s<=1;s+=2)HwRail(V(-9.15f,.98f,k*20+s*2),V(-5.29f,.98f,k*20+s*2),2);
                for(int i=0;i<11;i++){
                    float z=-17.65f+3.7f*i;
                    Box(2.12f,.75f,.92f,1.22f,0x685347,0,-21.3f+k*4.04f,z);
                    Box(1.95f,.72f,1.22f,1.32f,0xddcfb6,0,-21.3f+k*4.04f,z);
                }
            }

            boards.Deck(37.4f,73,-1.9f,.86f,0x998573,17,12.2f,-.62f);
            for(int j=0;j<3;j++)boards.Light(V(-30.4f,0,23.21f+j*6.21f),.79f);
            boards.Light(V(-7.2f,0,20));boards.Light(V(-7.2f,0,-20));
            boards.Light(V(16,0,-23));
            boards.Bake();
            if(!far){
                for(int i=0;i<4;i++){
                    float x=26.9f-i*2.1f,z=-10+i*10.4f;
                    Drum(8,.09f,.07f,.86f,3.36f,hull,41,x,z);
                    Drum(8,2.33f,.28f,3.21f,3.71f,0xe5dfce,0,x,z);
                    Drum(8,.87f,.87f,1.49f,1.57f,0xb49271,0,x,z);
                    for(int s=-1;s<=1;s+=2){
                        Box(.53f,1.9f,.86f,1.33f,0x906f4f,17,x+1.25f*s,z);
                    }
                }
            }
            const float ang=11*Mathf.Deg2Rad;
            Vector3 P(float x,float y,float z)=>V(12.36f,y,8.68f)+Rotate(V(x,0,z),ang);
            void Block(float x,float z,float w,float d,float a,float b,int tint,int kind=17){
                var p=P(x,0,z);Box(w,d,a,b,tint,kind,p.x,p.z,ang);
            }
            // Climb the sloping timber spine from the street to the restaurant.
            Block(0,-2.75f,13.2f,63.5f,.85f,4.57f,0xb58a60);
            Block(-12.68f,-26.24f,12.18f,15.45f,.85f,4.57f,spruce);
            Block(-12.68f,-26.24f,12.5f,15.73f,4.57f,4.87f,0xd1b591);
            Block(-.35f,-2.75f,14.5f,63.98f,4.57f,4.87f,wood);
            Block(1,-17.41f,10.7f,31.75f,4.87f,8.86f,spruce);
            Block(.31f,-17.41f,13.96f,32.94f,8.86f,9.39f,0xd3ae81);
            Block(2.2f,-23,4.1f,5.45f,9.39f,10.6f,hull,40);
            // Eave lighting follows the skewed restaurant, not the pontoons.
            Block(.64f,-33.34f,10.34f,.17f,8.46f,8.67f,0xe3af70,5);
            Block(-12.77f,-34.01f,9.29f,.145f,4.15f,4.29f,0xc38a59,5);
            for(int j=0;j<5;j++){
                Block(-4.43f,-30.14f+5.92f*j,.182f,4.77f,8.45f,8.63f,0xd1965f,5);
                Block(6.43f,-30.14f+5.92f*j,.182f,4.77f,8.45f,8.63f,0xd1965f,5);
            }
            for(int s=-1;s<=1;s+=2){
                HwWall(P(6.63f*s,1.09f,12+14*s),P(6.63f*s,1.09f,12-14*s),2.96f,15,1,0x607979);
                HwWall(P(1+5.38f*s,5.07f,-17+14.7f*s),P(1+5.38f*s,5.07f,-17-14.7f*s),3.31f,15,1,0x68878c);
                HwRail(P(.31f+s*6.87f,9.39f,-33.7f),P(.31f+s*6.87f,9.39f,-1.23f),12);
                HwRail(P(-.31f+s*7.11f,4.87f,-34.49f),P(-.31f+s*7.11f,4.87f,28.78f),19);
                if(!far)for(int i=0;i<=20;i++){
                    Block(1+s*5.42f,-31.78f+i*1.47f,.23f,.125f,4.87f,8.88f,0x936842);
                    Block(s*6.71f,26-i*1.4f,.24f,.15f,.86f,4.57f,spruce);
                }
            }
            HwWall(P(6.11f,5.1f,-33.31f),P(-4.27f,5.1f,-33.31f),3.48f,6,1,0x617d80);
            HwWall(P(-18.8f,1.12f,-32.9f),P(-18.8f,1.12f,-19),3.03f,7,1,0x506974);
            HwRail(P(-18.74f,4.87f,-33.82f),P(-18.74f,4.87f,-18.69f),6);
            HwRail(P(-6.48f,9.39f,-33.68f),P(7.15f,9.39f,-33.68f),6);
            // A public staircase runs down the western edge.
            int count=far?6:23;
            for(int k=0;k<count;k++){
                float t=(k+.5f)/count;
                Block(-9.88f,27.9f-20*t,4.53f,20f/count,.84f,.86f+4.01f*(k+1)/count,k%2==0?0xb38960:0xc79e76);
                Block(.54f,11.16f-12.12f*t,5.1f,12.12f/count,4.86f,4.87f+4.52f*(k+1)/count,k%2==0?0xbe9267:0xc89d6e);
                if(!far && k%3==1){
                    float tread=.86f+4.01f*(k+1)/count;
                    float upper=4.87f+4.52f*(k+1)/count;
                    Block(-9.88f,27.79f-20f*k/count,3.87f,.102f,tread-.02f,tread+.035f,0xbc8755,5);
                    Block(.54f,11.07f-12.12f*k/count,4.48f,.1f,upper-.02f,upper+.035f,0xbc8755,5);
                }
            }
            if(!far){
                Beam(P(-12.06f,1.99f,27.67f),P(-12.06f,5.84f,8.31f),.057f,hull,41);
                for(int i=0;i<8;i++){
                    float z=27.67f-19.36f*i/7;
                    Beam(P(-12.06f,.87f,z),P(-12.06f,1.99f+3.85f*i/7,z),.048f,hull,41,4);
                }
                for(int i=0;i<9;i++)Block(-6.67f,22.47f-2.74f*i,.27f,1.05f,4.19f,4.35f,0xd7aa78,5);
            }
        }

        void HwLoyly(){
            const int charred=0x373837,silver=0xb09677,pine=0xb59370;
            // Faceted apron over the water, carried by piers instead of an
            // extension to the shoreline. Each strip has its own bearing line.
            float[] xx={-34,-25,-15,-.5f,3.9f,12,24,34};
            float[] zz={.6f,-15.2f,-18.9f,-19.31f,-19.31f,-22.2f,-15.9f,-14};
            for(int i=0;i<xx.Length-1;i++){
                float x=xx[i],q=xx[i+1];
                var a=V(x,.81f,zz[i]);var b=V(q,.81f,zz[i+1]);
                var p=V(x,.81f,15.31f);var r=V(q,.81f,15.31f);
                var down=Vector3.up*.64f;
                Quad(p,r,b,a,i%2==0?0xad9271:0xb59c7d,17);
                Quad(b-down,a-down,a,b,0x735b47,17);
                Quad(p-down,r-down,r,p,0x6f5a46,17);
                if(i==0)Quad(a-down,p-down,p,a,0x836650,17);
                if(i==xx.Length-2)Quad(r-down,b-down,b,r,0x72573e,17);
                for(int k=0;k<2;k++){
                    var v=Vector3.Lerp(a,b,k==0?.15f:.65f);
                    Drum(6,.24f,.24f,-3.22f,.36f,0x4e5050,43,v.x,v.z+.86f);
                    if(!far)Beam(v+V(0,-2.3f,.86f),v+V(2.15f,-.51f,.86f),.113f,0x725f4a,0,4);
                }
                if(i!=3)HwRail(a,b,4,.94f,0x6b6254,false);
            }
            Box(48.2f,13.92f,-1.92f,.39f,0x615e54,43,2.5f,4);
            Box(68,2.4f,-1.96f,.245f,0x766555,43,0,14.08f);
            Box(46.79f,14.01f,.31f,4.75f,charred,43,2.5f,3.8f);
            HwWall(V(25.92f,.87f,-3.235f),V(-20.9f,.87f,-3.235f),3.69f,27,1,0x48616a);
            HwWall(V(-20.94f,1.02f,-3.07f),V(-20.94f,1.02f,10.6f),3.47f,7,1,0x526563);
            HwWall(V(25.93f,1.23f,10.38f),V(25.93f,1.23f,-2.82f),2.88f,6,1,0x43595f);
            HwWall(V(-18.56f,.93f,10.84f),V(22.48f,.93f,10.84f),3.43f,22,1,0x455a59);
            if(!far)for(int i=0;i<25;i++)
                Box(.105f,.23f,.8f,4.73f,charred,41,-20.61f+i*1.91f,-3.27f);

            // Horizontal thermowood slats. Intersect each folded triangle with
            // level courses so adjacent planes meet on the same elevation.
            void Fold(Vector3 a,Vector3 b,Vector3 c,int tint){
                Vector3 n=Vector3.Cross(b-a,c-a).normalized;
                if(n.y<0)n=-n;
                if(far){HwTri(a,b,c,tint);return;}
                HwTri(a,b,c,0x604c39);
                void Order(ref Vector3 p,ref Vector3 q){
                    if(p.y>q.y){var t=p;p=q;q=t;}
                }
                Order(ref a,ref b);Order(ref b,ref c);Order(ref a,ref b);
                Vector3 At(Vector3 p,Vector3 q,float y)=>Vector3.Lerp(p,q,(y-p.y)/(q.y-p.y))+n*.027f;
                Vector3 Side(float y)=>y<b.y?At(a,b,y):At(b,c,y);
                for(int k=3;k<38;k++){
                    float h=k*.233f;
                    float lo=Mathf.Max(a.y+.009f,h),hi=Mathf.Min(c.y-.009f,h+.164f);
                    if(hi-lo<.016f)continue;
                    var u=At(a,c,lo);var v=Side(lo);
                    var w=Side(hi);var t=At(a,c,hi);
                    if(Vector3.Dot(Vector3.Cross(v-u,t-u),n)<0)Quad(v,u,t,w,tint);
                    else Quad(u,v,w,t,tint);
                }
            }
            // South wall is broken open several times for the glazed restaurant.
            var toe=new[]{
                V(-33.4f,.81f,6.3f),V(-26,.81f,4.2f),V(-20.9f,.81f,-7.1f),
                V(-13.5f,3.65f,-7.2f),V(-.27f,.81f,-5.42f),V(1.86f,.81f,-9.16f),
                V(7.12f,.81f,-10.71f),V(14.28f,3.61f,-5.35f),V(16.18f,.81f,-8.79f),
                V(22.09f,.81f,-12.19f),V(27.14f,.81f,-7.29f),V(29.37f,.81f,-2.4f),
                V(33.13f,.81f,1.06f),V(27.8f,.81f,11.63f),V(15.55f,.81f,14.18f),
                V(4.2f,3.65f,12.74f),V(-3.73f,.81f,14.26f),V(-16.54f,.81f,14.2f),V(-33.4f,.81f,8.4f)};
            var ridge=new[]{
                V(-19.86f,5.51f,5),V(-19.96f,5.52f,1.8f),V(-20.9f,5.35f,-3.8f),
                V(-13.48f,5.69f,-4.44f),V(-.27f,5.32f,-3.71f),V(.72f,6.49f,-3.91f),
                V(6.67f,7.74f,-4.25f),V(13.97f,5.23f,-3.65f),V(16.18f,5.59f,-4.19f),
                V(21.48f,6.84f,-4.24f),V(26.16f,5.55f,-3.73f),V(26.29f,5.83f,-2.64f),
                V(26.18f,6.58f,2.33f),V(26.22f,6.14f,10.91f),V(15.6f,6.18f,11.11f),
                V(3.89f,5.12f,11.02f),V(-3.81f,5.15f,11.78f),V(-17.8f,5.33f,11.16f),V(-20.9f,5.99f,8.66f)};
            for(int k=0;k<toe.Length;k++){
                int j=(k+1)%toe.Length;
                Fold(toe[k],toe[j],ridge[k],k%3==0?0xc59f75:silver);
                Fold(ridge[k],toe[j],ridge[j],k%2==0?0xb39773:0xc3a989);
                var q=ridge[k];var t=ridge[j];q.y=t.y=4.72f;
                Quad(q,t,ridge[j],ridge[k],0x746049,17);
            }
            // Two terraces and a stepped ascent to the lookout.
            Box(22.1f,10.94f,4.74f,5.26f,0xb79a7a,17,-8.2f,3.69f);
            Box(9.15f,6.36f,4.73f,7.72f,0x8f7458,17,10.87f,.64f);
            HwRail(V(6.41f,7.72f,-2.38f),V(15.31f,7.72f,-2.38f),4,1.04f,charred);
            HwRail(V(-19.16f,5.26f,-1.68f),V(2.76f,5.26f,-1.68f),7,1.06f,charred);
            int steps=far?5:15;
            for(int i=0;i<steps;i++){
                Box(6.6f/steps,4.7f,5.24f,5.26f+2.46f*(i+1)/steps,pine,17,-.31f+(i+.5f)*6.6f/steps,1.14f);
            }
            Box(3.42f,4.73f,4.73f,5.25f,0x77604b,17,4.59f,1.14f);
            for(int i=0;i<3;i++){
                Drum(8,.34f,.34f,4.74f,8.21f-i*.25f,charred,41,19.5f+1.47f*i,5.82f);
                Drum(8,.46f,.46f,8.21f-i*.25f,8.8f-i*.38f,0x414549,41,19.5f+1.47f*i,5.82f);
            }
            for(int i=0;i<9;i++)
                Box(4.41f,.42f,-2.96f,.81f-.29f*i,pine,17,1.7f,-19.47f-.42f*i);
            if(far)return;
            for(int s=-1;s<=1;s+=2){
                Beam(V(1.7f+2.05f*s,1.86f,-19.18f),V(1.7f+2.05f*s,-.59f,-22.9f),.057f,Steel,41);
                for(int j=0;j<=4;j++)
                    Beam(V(1.7f+2.05f*s,.41f-.61f*j,-19.18f-.93f*j),V(1.7f+2.05f*s,1.86f-.61f*j,-19.18f-.93f*j),.046f,Steel,41);
            }
            for(int i=0;i<7;i++){
                float x=-20.1f+3.47f*i;
                Box(2,.9f,.81f,1.55f,0x98724c,17,x,-11.97f);
                for(int s=-1;s<=1;s+=2)Box(2,.46f,.81f,1.23f,0xb69472,17,x,-11.97f+s*.83f);
                Box(1.2f,.16f,4.19f,4.3f,0xe4b879,5,x,-3.36f);
            }
        }

        void HwOlympia(){
            const int clinker=0xb48459,brick=0x884939,panel=0xdfdfd8,frame=0xe4e1d8;
            // The city approach is two storeys above the working quay.
            Box(83.75f,34.3f,-1.5f,.18f,0x989793,43,.6f,1.38f);
            Box(81.7f,30.8f,.16f,6.03f,brick,37);
            Box(81.96f,32,6.02f,6.41f,0xc3b6a3,43);
            Box(81.55f,31.46f,6.4f,11.14f,clinker,37);
            Box(81.68f,31.58f,10.99f,11.37f,panel,42);
            // The two-level approach is supported on columns. An open stair
            // takes pedestrians from the lower quay to the passenger entrance.
            Box(49.7f,10.42f,5.64f,6.38f,0x99948d,43,-16,-21.17f);
            Box(19.93f,10.42f,5.64f,6.38f,0x99948d,43,30.815f,-21.17f);
            Box(12,5.78f,5.64f,6.38f,0x99948d,43,14.85f,-18.85f);
            Box(81.8f,10.82f,-1.06f,.135f,0x8e8b86,43,0,-21.18f);
            Box(81.41f,.33f,.1f,5.69f,0x514f4b,43,0,-16);
            for(int k=0;k<12;k++){
                float x=-39.25f+7.1f*k;
                if(x>8 && x<21)continue;
                Box(.61f,1.12f,.12f,5.72f,0xaaa79c,43,x,-25.41f);
                if(k<11)HwWall(V(x+4.2f,.23f,-16.19f),V(x+.6f,.23f,-16.19f),3.97f,2,1,0x54676a);
            }
            int approach=far?8:34;
            for(int k=0;k<approach;k++){
                float x=8.85f+12*(k+.5f)/approach;
                Box(12f/approach,4.6f,.13f,6.38f-6.24f*k/approach,0xafa89b,43,x,-24.09f);
            }
            HwRail(V(-40.65f,6.38f,-26.18f),V(8.67f,6.38f,-26.18f),18,1,frame,false);
            HwRail(V(21,6.38f,-26.18f),V(40.69f,6.38f,-26.18f),8,1,frame,false);
            if(!far){
                for(int sign=-1;sign<=1;sign+=2){
                    float z=-24.09f+sign*2.12f;
                    Beam(V(8.9f,7.39f,z),V(20.71f,1.28f,z),.056f,frame,41);
                    for(int k=0;k<=6;k++){
                        float y=7.4f-k*1.018f;
                        Box(.083f,.096f,y-1.21f,y,frame,41,8.9f+k*1.97f,z);
                    }
                }
            }
            // Taller passenger hall with shallow asymmetric standing-seam roof.
            var left=V(-27,11.33f,0);var right=V(27,11.33f,0);
            for(int s=-1;s<=1;s+=2){
                float d=s*15.7f;
                float y=s==1?13.45f:14.65f;
                var p=V(-27*s,11.34f,d);var q=V(27*s,11.34f,d);
                Quad(p,q,V(q.x,y,d),V(p.x,y,d),clinker,37);
                Quad(V(p.x,y,d),V(q.x,y,d),V(q.x,16.08f,-5.72f),V(p.x,16.08f,-5.72f),panel,42);
                var a=s==1?right:left;
                var b=a+V(0,0,15.7f);var c=a-V(0,0,15.7f);
                Quad(b,c,V(a.x,14.65f,c.z),V(a.x,13.45f,b.z),clinker,37);
                HwTri(V(a.x,13.45f,b.z),V(a.x,14.65f,c.z),V(a.x,16.08f,-5.72f),clinker,37);
                var t=V(0,0,-s);
                var edge=V(s*40.8f,7.11f,.7f);
                HwWall(edge-t*12.74f,edge+t*12.74f,1.62f,8,1,0xc79b70,2);
                if(far)continue;
                for(int k=0;k<5;k++){
                    float z=10.48f-k*4.45f;
                    HwWall(V(s*40.87f,2.71f,z)-t*1.23f,V(s*40.87f,2.71f,z)+t*1.23f,1.44f,2,1,0x63767a);
                }
                for(int k=0;k<24;k++){
                    float x=-26.43f+k*2.26f;
                    Beam(V(x,y+.021f,d),V(x,16.10f,-5.72f),.028f,0xb7bcbb,42,4);
                }
            }
            HwWall(V(24.3f,11.58f,-15.74f),V(-24.3f,11.58f,-15.74f),2.04f,27,1,0x4c5d65);
            HwWall(V(-24.3f,11.63f,15.74f),V(24.3f,11.63f,15.74f),1.25f,27,1,0x72868a);
            HwWall(V(19.8f,6.43f,-15.78f),V(-19.8f,6.43f,-15.78f),3.58f,22,1,0x58747b);
            HwWall(V(-38.7f,6.98f,15.79f),V(38.7f,6.98f,15.79f),3.44f,43,1,0x627d86);
            Box(80.13f,2.89f,6.11f,6.43f,0xc6bbaa,43,0,17.19f);
            HwRail(V(-39.95f,6.43f,18.47f),V(39.95f,6.43f,18.47f),31,1.1f,frame,false);
            for(int s=-1;s<=1;s+=2){
                float x=s*30.34f;
                HwWall(V(x+8.38f,7.36f,-15.79f),V(x-8.38f,7.36f,-15.79f),2.25f,7,1,0xcb9b6d,2);
            }
            for(int i=-7;i<=7;i++){
                float x=i*5.38f;
                Box(.38f,.63f,.17f,6.13f,0xc3b5a5,43,x,15.67f);
                if(i==7)continue;
                if(i%4==0 || i==-1){
                    Box(4.27f,.19f,.17f,4.62f,0x615f57,40,x+2.69f,15.43f);
                    HwWall(V(x+.52f,4.68f,15.49f),V(x+4.87f,4.68f,15.49f),1.03f,3,1,0x687978);
                } else HwWall(V(x+.38f,1.46f,15.5f),V(x+5.05f,1.46f,15.5f),3.82f,3,1,0x986552,2);
                if(!far)for(int j=0;j<3;j++)Box(.088f,.23f,6.96f,10.46f,frame,42,x+1.78f*j,15.82f);
            }
            // Flat protected canopy turns towards the south-east street.
            Box(46.69f,6.5f,9.92f,10.44f,0xc7c6b8,42,-17.5f,-20.31f);
            Box(18.78f,1.66f,9.99f,10.38f,0xe0ddd1,42,0,-16.4f);
            for(int k=0;k<7;k++)Drum(8,.22f,.28f,6.35f,9.98f,frame,43,-38.7f+k*6.92f,-21.23f);
            Vector3 Turn(float t,float r,float h)=>V(5.84f+r*Mathf.Sin(t),h,-28.31f+r*Mathf.Cos(t));
            int n=far?4:11;
            for(int k=0;k<n;k++){
                float a=.862f*k/n,b=.862f*(k+1)/n;
                var p=Turn(a,4.75f,10.44f);var q=Turn(a,11.25f,10.44f);
                var r=Turn(b,11.25f,10.44f);var t=Turn(b,4.75f,10.44f);
                Quad(p,q,r,t,0xc7c6b8,42);
                var down=V(0,.52f,0);
                Quad(q-down,r-down,r,q,frame,42);Quad(t-down,p-down,p,t,frame,42);
                if(k==n-1)Quad(r-down,t-down,t,r,frame,42);
            }
            Drum(8,.24f,.27f,6.36f,9.97f,frame,43,10.42f,-21.32f);

            // Bistro's clipped south end with stair and parasols.
            Loft(new[]{V(40.7f,6.4f,-4.5f),V(42.5f,6.4f,-4.5f),V(43.4f,6.4f,-5.4f),V(43.4f,6.4f,-14.3f),V(42.5f,6.4f,-15.2f),V(40.7f,6.4f,-15.2f)},
                 new[]{V(40.7f,10.76f,-4.5f),V(42.5f,10.76f,-4.5f),V(43.4f,10.76f,-5.4f),V(43.4f,10.76f,-14.3f),V(42.5f,10.76f,-15.2f),V(40.7f,10.76f,-15.2f)},0x596f75,3);
            Box(4,12.89f,.02f,6.4f,brick,37,42.65f,-9.36f);
            int steps=far?7:34;
            for(int i=0;i<steps;i++){
                float z=-2.92f+12.2f*(i+.5f)/steps;
                Box(3.52f,12.2f/steps,.13f,.18f+6.22f*(steps-i)/steps,0xb3ac9e,43,42.65f,z);
            }
            for(int i=0;i<3;i++){
                float x=23.8f+5.53f*i;
                Drum(6,.064f,.055f,6.38f,9.08f,Dark,41,x,-19.37f);
                Drum(8,2.28f,.15f,9.04f,9.75f,0x393a3b,0,x,-19.37f);
                if(!far)Drum(7,.73f,.73f,7.08f,7.16f,0x906c4a,17,x,-19.37f);
            }
            if(far)return;
            for(int k=0;k<7;k++)Box(48.8f,.24f,11.67f+k*.287f,11.745f+k*.287f,0x949895,41,0,-15.87f);
            for(int s=-1;s<=1;s+=2){
                float x=6.47f*s;
                for(int i=-3;i<=3;i++)
                    Box(.108f,.19f,6.39f,9.96f,frame,41,x+i*1.89f,-15.81f);
                HwGlass(V(x+1.78f,6.47f,-15.93f),V(x-1.78f,6.47f,-15.93f),2.72f);
                Box(3.8f,.15f,9.18f,9.29f,0xf5c58d,5,x,-15.88f);
                Beam(V(42.65f+s*1.68f,7.41f,-2.92f),V(42.65f+s*1.68f,1.18f,9.18f),.058f,Steel,41);
                for(int k=0;k<=5;k++)Box(.091f,.092f,.19f,7.39f-1.24f*k,Steel,41,42.65f+s*1.68f,-2.92f+2.42f*k);
            }
            // Freestanding metal letters on the blank western end.
            string[] word={"02860","602","648 41","06482","06853","17","072 35"};
            void Stroke(int j,string path){
                Vector3 Pt(char key){
                    int index=key-'0';
                    return V(-40.82f,9.26f+(index/3)*.68f,3.96f-j*1.17f-(index%3)*.458f);
                }
                for(int k=1;k<path.Length;k++)
                    if(path[k]!=' ' && path[k-1]!=' ')Beam(Pt(path[k-1]),Pt(path[k]),.067f,frame,42,4);
            }
            for(int k=0;k<word.Length;k++)Stroke(k,word[k]);
        }

        void HwBeacon(){
            const int grey=0xcac7bc,trim=0xe7e4d7,zinc=0x546664,iron=0x373d3c;
            Box(37.4f,43.68f,-.67f,.11f,0xb1a693,34);
            for(int s=-1;s<=1;s+=2){
                Box(4.12f,30,.1f,.157f,0x898f61,0,s*15.37f,2);
                Box(10.78f,2.73f,.1f,.163f,0x7b8956,0,s*9.86f,18.5f);
            }
            Box(24.05f,23.38f,.11f,1.24f,0x78736c,34,0,.37f);
            Box(23.77f,23.09f,1.24f,13.51f,grey,35,0,.37f);
            Box(24.48f,23.81f,13.21f,13.72f,trim,35,0,.37f);
            Loft(Rect(24.9f,24.21f,13.71f,0,.37f),Rect(12.01f,12,17.25f),zinc,42);
            // Round northeast sanctuary and the square-ended entrance to the southwest.
            int n=far?10:22;
            Drum(n,5.33f,5.33f,.11f,1.23f,0x817c70,34,0,11.73f);
            Drum(n,5.21f,5.21f,1.23f,12.94f,grey,35,0,11.73f);
            Drum(n,5.54f,5.54f,12.94f,13.3f,trim,35,0,11.73f);
            Drum(n,5.76f,.41f,13.3f,15.74f,zinc,42,0,11.73f);
            Box(11.34f,6.29f,.11f,1.24f,0x776e65,34,0,-13.52f);
            Box(11.09f,6.12f,1.24f,12.46f,grey,35,0,-13.52f);
            Box(11.68f,6.46f,12.39f,12.82f,trim,35,0,-13.52f);
            Loft(Rect(12,7.89f,12.82f,0,-13.16f),Rect(8.68f,1.2f,15.53f,0,-9.8f),zinc,42);
            for(int k=0;k<7;k++)Box(6.8f,.49f,.11f,.11f+(k+1)*.164f,0xaaa69b,34,0,-19.77f+.49f*k);
            HwArch(V(0,1.25f,-16.59f),V(-1,0,0),1.46f,3.33f,.41f,trim,0x655238,true);
            HwArch(V(0,7.39f,-16.59f),Vector3.left,1.28f,1.58f,.21f,trim,0x677477);
            if(!far){
                Box(4.47f,.53f,6.53f,6.85f,trim,35,0,-16.72f);
                Box(.13f,.13f,10.62f,12.18f,0xb79453,39,0,-16.67f);
                Box(.92f,.13f,11.47f,11.6f,0xb79453,39,0,-16.67f);
            }
            for(int s=-1;s<=1;s+=2){
                var u=V(0,0,-s);
                for(int k=-2;k<=2;k++){
                    float z=.37f+4.35f*k;
                    HwArch(V(11.91f*s,3.48f,z),u,k==0?1.23f:.86f,k==0?6.76f:5.89f,.21f,trim,0x76868b);
                    if(far)continue;
                    Box(.41f,.51f,1.22f,13.28f,0xd6d2c7,35,11.87f*s,z+1.97f);
                    Box(.34f,2.72f,3.27f,3.48f,trim,35,11.94f*s,z);
                }
                HwArch(V(8.56f*s,3.62f,-11.2f),Vector3.left,.99f,5.42f,.18f,trim,0x6a7c80);
                HwArch(V(8.56f*s,3.62f,11.93f),Vector3.right,.99f,5.42f,.18f,trim,0x6a7c80);
                HwArch(V(5.56f*s,3.81f,-13.92f),u,.75f,5.31f,.17f,trim,0x718387);
            }
            for(int i=-1;i<=1;i++){
                float a=.89f*i;
                var p=V(0,4.6f,11.73f)+Rotate(V(0,0,5.21f),a);
                HwArch(p,Rotate(Vector3.right,a),.85f,4.36f,.16f,trim,0x768688);
            }
            // The present plastered square tower retains just one dome.
            Box(11.83f,11.79f,16.81f,30.14f,0xd5d2c6,35);
            Box(12.39f,12.29f,29.78f,30.31f,trim,35);
            Box(12.69f,12.62f,30.31f,30.54f,zinc,42);
            Loft(Rect(12.72f,12.66f,30.54f),Rect(11.34f,11.34f,31.37f),zinc,42);
            for(int k=0;k<4;k++){
                float a=k*Mathf.PI*.5f;
                var u=Rotate(Vector3.right,a);
                var w=Rotate(Vector3.forward,a);
                HwArch(w*5.93f+V(0,21.56f,0),u,1.34f,4.08f,.27f,trim,0x4b5657);
                if(far)continue;
                for(int j=0;j<13;j++){
                    var c=w*6.03f+V(0,21.72f+j*.304f,0);
                    Beam(c-u*1.31f,c+u*1.31f,.068f,iron,42,4);
                }
                for(int s=-1;s<=1;s+=2){
                    var p=w*5.95f+u*(s*4.73f);
                    Box(.73f,.36f,17.53f,29.85f,0xdedbd0,35,p.x,p.z,a);
                }
            }
            float[] rad={5.67f,5.54f,5.18f,4.39f,3.26f,1.86f,1.32f};
            float[] level={31.35f,32.74f,34.05f,35.26f,36.22f,36.86f,37.05f};
            for(int i=0;i<rad.Length-1;i++){
                Loft(Ring(n,rad[i],level[i]),Ring(n,rad[i+1],level[i+1]),0x5f736c,42,false);
                if(!far)for(int k=0;k<n;k+=2){
                    float a=2*Mathf.PI*k/n;
                    Beam(Polar(rad[i],level[i],a),Polar(rad[i+1],level[i+1],a),.043f,0x45564f,42,4);
                }
            }
            Drum(n,1.52f,1.54f,37.01f,37.35f,iron,42);
            Drum(n,1.23f,1.21f,37.35f,38.17f,0x58675f,42);
            Drum(8,.67f,.67f,38.15f,39.21f,0xffebc7,5);
            Drum(n,1.47f,.51f,39.21f,40.11f,0x53635d,42);
            Drum(6,.079f,.062f,40.08f,41.8f,0x8d8368,41);
            if(!far){
                for(int i=0;i<10;i++){
                    float a=2*Mathf.PI*i/10;
                    var v=Polar(1.09f,38.14f,a);
                    Beam(v,v+V(0,1.11f,0),.058f,iron,42,4);
                    HwGlass(v,Polar(1.09f,38.14f,a-.2f*Mathf.PI),1.06f);
                }
                // Cannon posts and sagging iron chain around the churchyard.
                void Chain(float x,float z,float dx,float dz,int count){
                    Vector3 prev=Vector3.zero;
                    for(int i=0;i<=count;i++){
                        float xx=x+i*dx,zz=z+i*dz;
                        Drum(6,.156f,.1f,.11f,1.32f,iron,41,xx,zz);
                        Drum(6,.152f,.152f,1.32f,1.42f,iron,41,xx,zz);
                        var p=V(xx,1.16f,zz);
                        if(i>0){
                            var mid=(p+prev)*.5f-V(0,.41f,0);
                            Beam(prev,mid,.049f,iron,41,4);Beam(mid,p,.049f,iron,41,4);
                        }
                        prev=p;
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    Chain(s*18,-20.7f,0,3.45f,12);
                    Chain(s*3.78f,-20.7f,s*3.45f,0,3);
                }
                Chain(-14.4f,20.7f,3.6f,0,8);
                Box(3.19f,2.83f,.1f,.57f,0x8c8274,34,-13.78f,-15.9f);
                for(int s=-1;s<=1;s+=2)
                    Box(.24f,.41f,.57f,3.43f,0x635440,17,-13.78f+1.23f*s,-15.9f);
                Box(2.98f,.51f,3.22f,3.51f,0x5b4b36,17,-13.78f,-15.9f);
                Drum(12,1,.78f,1.11f,1.46f,0x655b40,41,-13.78f,-15.9f);
                Drum(12,.78f,.49f,1.46f,2.56f,0x7b7152,41,-13.78f,-15.9f);
                Drum(12,.5f,.18f,2.56f,3.25f,0x655b40,41,-13.78f,-15.9f);
            }
        }

        void HwGate(){
            const int rock=0x736e64,ashlar=0x827a6a,edge=0xc7ba9d,iron=0x393b38;
            // The courtyard is a concave two-storey casemate. Leave the vaulted
            // passage clear from the drawbridge all the way through the rampart.
            const float radius=1.49f,front=.33f,back=8.16f,entry=3.27f,spring=5.49f;
            float Z(float x)=>front-.059f*(x*x-radius*radius);
            int n=far?6:16;
            for(int i=0;i<n;i++){
                float a=(float)i*Mathf.PI/n,b=(i+1f)*Mathf.PI/n;
                var p=V(radius*Mathf.Cos(a),spring+radius*Mathf.Sin(a),front);
                var q=V(radius*Mathf.Cos(b),spring+radius*Mathf.Sin(b),front);
                var t=V(p.x,8.35f,front);var u=V(q.x,8.35f,front);
                var d=V(0,0,back-front);
                Quad(p,q,u,t,ashlar,34);
                Quad(q+d,p+d,t+d,u+d,rock,34);
                Quad(p,p+d,q+d,q,0x554b3e,37);
                Quad(t,u,u+d,t+d,0x897d70,34);
                var v=V(0,0,-.26f);
                var r=p+V(.53f*Mathf.Cos(a),.53f*Mathf.Sin(a),0);
                var s=q+V(.53f*Mathf.Cos(b),.53f*Mathf.Sin(b),0);
                Quad(p+v,q+v,s+v,r+v,i%3==1?0xd0c4ad:edge,34);
                Quad(p,q,q+v,p+v,edge);
                Quad(r+v,s+v,s,r,edge);
                if(!far){
                    for(int j=0;j<3;j++){
                        var delta=V(0,0,1.32f+j*2.51f);
                        Beam(p+delta,q+delta,.092f,0x534f45,34,4);
                    }
                }
            }
            Box(3,8.06f,-.42f,entry,0x827864,34,0,4.15f);
            Box(4.42f,8.3f,8.34f,8.69f,0x989080,34,0,4.25f);
            Box(4.8f,1.05f,8.69f,9.03f,edge,34,0,.42f);
            Box(4.05f,.92f,9.03f,9.55f,0x97856c,34,0,.42f);
            Loft(Rect(4.25f,.98f,9.55f,0,.42f),Rect(2.36f,.69f,10.03f,0,.42f),edge,34);
            Box(.63f,.39f,6.86f,7.76f,0xd8cdb3,34,0,-.077f);
            int panels=far?4:10;
            for(int sign=-1;sign<=1;sign+=2){
                float s=sign;
                int stone=sign<0?0x837b70:ashlar;
                for(int j=0;j<panels;j++){
                    float x=s*(radius+(10.41f-radius)*j/panels);
                    float y=s*(radius+(10.41f-radius)*(j+1)/panels);
                    var p=V(x,-.73f,Z(x));var q=V(y,-.73f,Z(y));
                    var a=V(x,-.73f,back);var b=V(y,-.73f,back);
                    // Front wall, coping, rear wall and sloping earth cover.
                    var up=V(0,9.08f,0);
                    Quad(p,q,q+up,p+up,j%4==0?0x7d7569:stone,34);
                    Quad(b,a,a+up,b+up,rock,34);
                    Quad(p+up,q+up,b+up,a+up,0x8a8271,34);
                    if(j==0){
                        Quad(a,p,p+up,a+up,0x675b4e,34);
                        Box(.51f,.51f,entry,spring,edge,34,s*1.74f,.27f);
                        Box(.83f,.62f,spring-.22f,spring+.03f,0xddd2b8,34,s*1.85f,.21f);
                    }
                    if(j==panels-1)Quad(q,b,b+up,q+up,rock,34);
                    var normal=V(-s*(p.z-q.z),0,-Mathf.Abs(q.x-p.x)).normalized;
                    for(int k=0;k<2;k++){
                        var d=V(0,k==0?3.66f:8.88f,0)+normal*.09f;
                        var v=V(0,k==0?.19f:.23f,0);
                        Quad(p+d,q+d,q+d+v,p+d+v,k==0?0xa39a87:0xb4aa98,34);
                        Quad(p+d+v,q+d+v,q+d+v-normal*.11f,p+d+v-normal*.11f,0x9e9483,34);
                    }
                    if(j>0){
                        var pt=p+up+V(0,0,.61f);
                        var qt=q+up+V(0,0,.61f);
                        var at=a+up+V(0,1.02f,-.16f);var bt=b+up+V(0,1.02f,-.16f);
                        Quad(pt,qt,bt,at,j%2==0?0x7c8147:0x848c50);
                        Quad(at,bt,b+up,a+up,0x726e59,38);
                    }
                }
                for(int k=0;k<4;k++){
                    float x=s*(4.2f+k*1.63f);
                    var normal=V(-.118f*x,0,-1).normalized;
                    var u=Vector3.Cross(Vector3.up,normal);
                    void Loop(float h,float width,float height){
                        var c=V(x,h,Z(x))+normal*.068f;
                        int slices=far?6:10;
                        for(int j=0;j<slices;j++){
                            float alpha=2*Mathf.PI*j/slices,beta=2*Mathf.PI*(j+1)/slices;
                            var v=u*(width*Mathf.Cos(alpha))+V(0,height*Mathf.Sin(alpha),0);
                            var w=u*(width*Mathf.Cos(beta))+V(0,height*Mathf.Sin(beta),0);
                            HwTri(c,c+v,c+w,0x242827);
                            if(!far)Quad(c+v,c+v*1.34f,c+w*1.34f,c+w,0xaaa08e,34);
                        }
                    }
                    Loop(5.39f,.186f,.346f);Loop(2.12f,.21f,.21f);
                }
                for(int j=0;j<2;j++){
                    float x=s*(3.04f+j*3.1f);
                    var normal=V(-.118f*x,0,-1).normalized;
                    var u=Vector3.Cross(Vector3.up,normal);
                    float h=j==0?4.66f:6.08f;
                    var p=V(x,h,Z(x))+normal*.135f;
                    float w=j==0?.64f:.96f;
                    Quad(p-u*w,p+u*w,p+u*w+V(0,1.7f,0),p-u*w+V(0,1.7f,0),edge,34);
                    if(far)continue;
                    for(int k=0;k<6;k++){
                        var a=p+V(0,.22f+k*.227f,0)+normal*.025f;
                        var e=u*(w*(k==1?.61f:.82f));
                        Quad(a-e,a+e,a+e+V(0,.061f,0),a-e+V(0,.061f,0),0x746c5c);
                    }
                }
                // Splayed curtain walls and grassy banks continue around the point.
                float end=s==1?-12.61f:-5.9f;
                var p1=V(s*10.4f,-1.19f,Z(10.4f));
                var p2=V(s*25.8f,-1.19f,end);
                var p3=V(s*24.53f,-1.19f,9.63f);
                var p4=V(s*10.26f,-1.19f,back);
                var bank=V(0,9,0);
                var rise=V(0,1.82f,0);
                Loft(new[]{p1,p2,p3,p4},new[]{p1+bank,p2+bank,p3+bank,p4+bank},rock,34);
                var q1=p1+bank;var q2=p2+bank;var q3=p3+bank;var q4=p4+bank;
                Quad(q1,q2,q3+rise,q4+rise,s>0?0x91904e:0x879057);
                Quad(q2,q3,q3+rise,q2+V(0,.2f,0),0x827661,38);
                Quad(q3,q4,q4+rise,q3+rise,0x746b58,38);
                // Raised cheeks with open exit and a low parapet behind.
                Loft(Rect(7.82f,6.7f,8.31f,s*6.38f,4.31f),Rect(6.82f,5.29f,10.79f,s*6.38f,4.31f),0x938976,34);
                if(!far){
                    Box(.19f,.35f,4.29f,4.56f,0xe6c180,5,s*1.435f,3.45f);
                    Box(.19f,.35f,4.29f,4.56f,0xe6c180,5,s*1.435f,6.65f);
                }
            }

            // Concentric stone treads, lower landing, iron balusters and bridge.
            // The surveyed shore path runs at r=20 m about the gateway.
            // The strait is on local -Z. Shallow steps fan out toward it.
            Vector3 Arc(float angle,float r,float h)=>V(r*Mathf.Sin(angle),h,-r*Mathf.Cos(angle));
            int quayPanels=far?12:32;
            for(int j=0;j<quayPanels;j++){
                float a=-1.43f+2.86f*j/quayPanels,b=-1.43f+2.86f*(j+1)/quayPanels;
                var u=Arc(a,21.78f,1.03f);var v=Arc(b,21.78f,1.03f);
                HwTri(V(0,1.03f,0),v,u,0x9c8c73,34);
                Quad(v-V(0,2.39f,0),u-V(0,2.39f,0),u,v,0x8d8272,34);
                if(!far)Quad(Arc(a,21.72f,1.07f),Arc(a,21.19f,1.07f),Arc(b,21.19f,1.07f),Arc(b,21.72f,1.07f),edge,34);
            }
            int steps=far?6:14;
            int stairPanels=far?8:22;
            for(int k=0;k<steps;k++){
                float r=16.62f-8.26f*k/steps;
                float h=1.03f+(k+1)*2.24f/steps;
                const float limit=.76f;
                for(int j=0;j<stairPanels;j++){
                    float a=-limit+2*limit*j/stairPanels,b=-limit+2*limit*(j+1)/stairPanels;
                    var u=Arc(a,r,h);var v=Arc(b,r,h);
                    var down=V(0,2.24f/steps,0);
                    Quad(v-down,u-down,u,v,k%3==0?0xaa9076:0xb2997a,34);
                    float run=k==steps-1?2.3f:r-8.26f/steps;
                    var p=Arc(a,run,h);var q=Arc(b,run,h);
                    Quad(u,p,q,v,k%2==0?0xceb598:0xc6ad92,34);
                    var floor=V(0,h-1.02f,0);
                    if(j==0)Quad(u-floor,p-floor,p,u,ashlar,34);
                    if(j==stairPanels-1)Quad(q-floor,v-floor,v,q,ashlar,34);
                    if(k==steps-1)Quad(p-floor,q-floor,q,p,ashlar,34);
                }
            }
            Box(3.08f,2.75f,2.94f,3.29f,0x805c3c,17,0,-1.02f);
            if(far)return;
            for(int s=-1;s<=1;s+=2){
                HwRail(V(s*1.49f,3.27f,-2.37f),V(s*1.49f,3.27f,-.17f),2,.99f,iron,false);
                Beam(V(s*1.54f,3.31f,-2.39f),V(s*1.71f,5.65f,-.125f),.047f,iron,41,4);
                Vector3 last=Vector3.zero;
                for(int j=0;j<=7;j++){
                    float r=2.53f+j*1.96f;
                    float height=Mathf.Clamp(3.29f-(r-8.93f)*.27f,1.08f,3.29f);
                    var p=Arc(s*.738f,r,height);
                    Drum(6,.223f,.166f,1.02f,height+.96f,edge,34,p.x,p.z);
                    Drum(6,.23f,.175f,height+.96f,height+1.17f,edge,34,p.x,p.z);
                    if(j!=0)for(int i=1;i<=2;i++)
                        Beam(last+V(0,i*.426f,0),p+V(0,i*.426f,0),.043f,iron,41,4);
                    last=p;
                }
            }
            for(int j=0;j<7;j++)
                Box(2.96f,.036f,3.27f,3.303f,0xb89b77,0,0,-.24f-j*.335f);
        }
    }
}
