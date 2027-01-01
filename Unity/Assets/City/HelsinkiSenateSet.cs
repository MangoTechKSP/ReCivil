using System;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        // The square and quays use the same three-degree street grid. Each facade
        // uses -Z as its public side, with the house rotated to face its street.
        static readonly Mark[] HelsinkiSenateSet={
            new HelsinkiSite("HELSenate","Senate Square and Alexander II Monument",60.1695118,24.9522713,65.5f,37.75f,10.75f,3),
            new HelsinkiSite("HELGovernment","Government Palace",60.1695725,24.9547148,42.6f,56.5f,31.2f,-87),
            new HelsinkiSite("HELUniversity","University of Helsinki Main Building",60.1694598,24.9501211,42.6f,39.8f,23.0f,93),
            new HelsinkiSite("HELLibrary","National Library of Finland",60.1703367,24.9502653,24.3f,23.5f,23.5f,93),
            new HelsinkiSite("HELEstates","House of the Estates",60.1712332,24.9542062,23.6f,26.8f,22.5f,-87),
            new HelsinkiSite("HELBank","Bank of Finland",60.1711903,24.9526154,25.0f,24.0f,19.8f,93),
            new HelsinkiSite("HELSederholm","Sederholm House",60.1689669,24.9538085,9.6f,6.65f,15.5f,183),
            new HelsinkiSite("HELCityHall","Helsinki City Hall",60.1683512,24.9528609,36.0f,38.0f,23.5f,3),
            new HelsinkiSite("HELPalace","Presidential Palace",60.1684296,24.9563113,25.9f,36.8f,25.5f,3)
        };

        bool BuildHelsinkiSenate(){
            var site=new SenateDetails(m,glass,origin,yaw,far);
            switch(l.Id){
                case "HELSenate":site.Square();return true;
                case "HELGovernment":site.Government();return true;
                case "HELUniversity":site.University();return true;
                case "HELLibrary":site.Library();return true;
                case "HELEstates":site.Estates();return true;
                case "HELBank":site.Bank();return true;
                case "HELSederholm":site.Sederholm();return true;
                case "HELCityHall":site.CityHall();return true;
                case "HELPalace":site.Palace();return true;
                default:return false;
            }
        }

        sealed class SenateDetails : Form
        {
            readonly Batch panes;
            readonly bool far;
            const float Pi=Mathf.PI;
            const int Stucco=0xf2ead8,Marble=0xe6dfcd,Plinth=0x8f8880,Sill=0xcfc3ac,
                      Shadow=0x333b3f,Iron=0x353d40,Wood=0x5e4136,Foil=0xc79c55,
                      Glaze=0x737f84,Amber=0xffca86,Bronze=0x40594d,Patina=0x56766a;
            public SenateDetails(Batch opaque,Batch glass,Vector3 pos,float angle,bool distant)
                :base(opaque,pos,angle){panes=glass;far=distant;}
            SenateDetails Side(float x,float z,float turn){
                return new SenateDetails(m,panes,World(V(x,0,z)),yaw+turn,far);
            }

            void Block(float x,float z,float w,float d,float y,float top,int colour,int style=35){
                Box(w,d,y,top,colour,style,x,z);
            }
            void Panel(float x,float z,float w,float y,float top,int colour,int style=0){
                Quad(V(x+w/2,y,z),V(x-w/2,y,z),V(x-w/2,top,z),V(x+w/2,top,z),colour,style);
            }
            void Triangle(Vector3 a,Vector3 b,Vector3 c,int colour,int style=35){
                m.Tri(World(a),World(b),World(c),colour,style);
            }
            enum Elevation { Empire, ReadingRooms, Rotunda, Estates, Bank, CityHall, Palace, Service }
            // The rear service elevation keeps a continuous classic window sheet. Street
            // elevations have individual apertures, including at long range.
            void Street(float x,float z,float w,float y,float top,int bays,int floors,int colour,
                        Elevation type=Elevation.Empire){
                if(type==Elevation.Service){
                    m.Face(World(V(x+w/2,y,z)),World(V(x-w/2,y,z)),World(V(x-w/2,top,z)),
                           World(V(x+w/2,top,z)),colour,2,bays*2.55f,floors*3.25f,3.25f,5.1f);
                    return;
                }
                bool library=type==Elevation.ReadingRooms,round=type==Elevation.Rotunda;
                bool estates=type==Elevation.Estates,bank=type==Elevation.Bank;
                float pitch=(top-y)/floors,bay=w/bays;
                int trim=type==Elevation.CityHall?Stucco:type==Elevation.Palace?0x385854:Iron;
                int casing=estates?0xecd5b3:bank?0xded0ba:Marble;
                Panel(x,z,w,y,top,colour,bank?34:35);
                if(!far)for(int i=1;i<floors;i++)
                    Block(x,z-.062f,w+.114f,.177f,y+i*pitch-.11f,y+i*pitch+.067f,casing);
                for(int j=0;j<bays;j++){
                    float centre=x+w*.5f-(j+.5f)*bay;
                    for(int i=0;i<floors;i++){
                        bool piano=i==1 && floors<=3;
                        float width=Mathf.Min(bay*(piano?.507f:.457f),piano?1.96f:1.81f);
                        float level=y+i*pitch;
                        float low=level+pitch*(piano?.169f:.207f);
                        float high=level+pitch*(piano?.802f:.737f);
                        if(library && i==0){low=level+1.27f;high=low+2.49f;}
                        if(bank)high-=width*.39f;
                        if(!far)Panel(centre,z-.029f,width+.218f,low-.063f,high+.133f,casing,35);
                        Pane(centre,z-.058f,width,low,high,j,trim,!round);
                        if(far)continue;
                        float edge=width*.5f+.195f;
                        var a=V(centre+edge,low-.066f,z-.168f);
                        var b=V(centre-edge,low-.066f,z-.168f);
                        Quad(a,b,b+V(0,.087f,0),a+V(0,.087f,0),casing,35);
                        Quad(a+V(0,.087f,0),b+V(0,.087f,0),b+V(0,.087f,.171f),a+V(0,.087f,.171f),casing,35);
                        if(bank)Arch(centre,z,high,width/2,.21f,casing,Shadow,false);
                        else if(piano && !round){
                            float half=edge+.096f;
                            var u=V(centre+half,high+.097f,z-.203f);
                            var v=V(centre-half,high+.097f,z-.203f);
                            Quad(u,v,v+V(0,.163f,0),u+V(0,.163f,0),casing,35);
                            Quad(u+V(0,.163f,0),v+V(0,.163f,0),v+V(0,.163f,.21f),u+V(0,.163f,.21f),Stucco,35);
                            if(estates)Roundel(centre,z-.079f,high+.803f,.28f,Patina,Foil);
                        }
                    }
                    if(far || round || j==bays-1)continue;
                    float pier=centre-bay*.5f;
                    if((library || estates) && j%2==0){
                        float lo=library?y+pitch-.36f:y+.27f*pitch;
                        Block(pier,z-.085f,.483f,.262f,lo,top-.86f,casing);
                        Block(pier,z-.11f,.771f,.34f,top-.86f,top-.57f,estates?Bronze:Marble);
                        Block(pier,z-.12f,.824f,.37f,lo,lo+.218f,Stucco);
                    }else if(j%6==3 && w>10){
                        Beam(V(pier,y,z-.176f),V(pier,top,z-.176f),.067f,0x797e79,42,5);
                    }
                }
                if(far || round || w<7)return;
                for(int k=-1;k<=1;k+=2){
                    float u=x+k*(w*.5f-.256f);
                    Block(u,z-.068f,.368f,.193f,y+.066f,top-.46f,Sill,34);
                    Block(u,z-.098f,.501f,.27f,top-.547f,top-.38f,casing);
                }
            }
            // Facade glazing has one cropped room behind each pane. The integer
            // room address is independent of the size and spacing of the opening.
            void Pane(float x,float z,float w,float y,float top,int room,int trim=Wood,bool divide=true){
                float a=x+w*.5f,b=x-w*.5f;
                m.Face(World(V(a,y,z)),World(V(b,y,z)),World(V(b,top,z)),World(V(a,top,z)),
                       Glaze,3,1.48f,3.4f,.25f+3.9f*(int)(y*.28f),.085f+1.65f*(64+room));
                if(far)return;
                if(panes!=null){
                    float f=z-.044f;
                    panes.Face(World(V(a,y,f)),World(V(b,y,f)),World(V(b,top,f)),World(V(a,top,f)),0x9fb9c3);
                }
                if(!divide)return;
                float mid=y+(top-y)*.65f;
                Panel(x,z-.071f,.078f,y,top,trim);
                Panel(x,z-.075f,w,mid-.045f,mid+.045f,trim);
                if(top-y>3.15f)Panel(x,z-.075f,w,mid-1.32f,mid-1.25f,trim);
            }
            // Stone reveals return to the wall behind the glazing.
            void Lights(float x,float z,float w,float y,float top,int room,int surround=Stucco,int trim=Wood,bool hood=false){
                Pane(x,z-.062f,w,y,top,room,trim);
                if(far)return;
                float edge=w>.95f?.135f:.09f;
                for(int k=-1;k<=1;k+=2){
                    float j=x+k*(w+edge)*.5f;
                    Quad(V(j-k*edge*.5f,y,z-.15f),V(j-k*edge*.5f,top,z-.15f),
                         V(j-k*edge*.5f,top,z),V(j-k*edge*.5f,y,z),Sill,35);
                    Panel(j,z-.15f,edge,y,top,surround,35);
                }
                Block(x,z-.093f,w+edge*3,.24f,y-.14f,y+.02f,surround);
                if(hood){
                    Block(x,z-.125f,w+edge*3.6f,.3f,top,top+.19f,surround);
                    Block(x,z-.15f,w+edge*4,.36f,top+.19f,top+.27f,Sill);
                }else Panel(x,z-.15f,w+edge*2,top,top+.125f,surround,35);
            }
            void Arch(float x,float z,float y,float r,float ring,int colour,int fill=Shadow,bool tracery=true){
                int n=far?6:12;
                Vector3 Point(int i,float radius,float f){
                    float a=Pi*i/n;
                    return V(x+Mathf.Cos(a)*radius,y+Mathf.Sin(a)*radius,z-f);
                }
                for(int i=0;i<n;i++){
                    Triangle(V(x,y,z-.058f),Point(i+1,r,.058f),Point(i,r,.058f),fill,0);
                    Quad(Point(i,r,.158f),Point(i+1,r,.158f),Point(i+1,r+ring,.158f),Point(i,r+ring,.158f),colour,35);
                    if(!far && tracery && i%2==0 && i>0)
                        Beam(V(x,y,z-.088f),Point(i,r,.088f),.028f,Sill,0,4);
                }
                if(!far){
                    Panel(x,z-.168f,2*r,y-.052f,y+.055f,Sill);
                    Block(x,z-.115f,.26f,.26f,y+r-.07f,y+r+ring+.073f,Marble);
                }
            }
            void Door(float x,float z,float w,float y,float top,int wood=Wood,int frame=Marble,bool fan=false){
                Panel(x,z-.055f,w,y,top,wood,35);
                if(fan)Arch(x,z,top,w/2,.24f,frame);
                else Block(x,z-.16f,w+.58f,.38f,top,top+.24f,frame);
                for(int s=-1;s<=1;s+=2){
                    Block(x+s*(w+.22f)/2,z-.1f,.22f,.27f,y,top,frame);
                    if(far)continue;
                    float j=x+s*w*.25f;
                    Pane(j,z-.083f,w*.378f,y+(top-y)*.49f,top-.16f,53+s*3+(int)x,wood,false);
                    Panel(j,z-.111f,w*.386f,y+.19f,y+(top-y)*.445f,Shadow);
                    Panel(j,z-.12f,w*.326f,y+.25f,y+(top-y)*.42f,wood);
                    Block(x+s*.117f,z-.144f,.052f,.126f,y+.85f,y+1.23f,Foil,39);
                }
                if(!far)Panel(x,z-.12f,.064f,y,top,Shadow);
            }
            void Flight(float x,float front,float width,float run,float rise,int steps,float y=0){
                int n=far?Math.Min(steps,3):steps;
                for(int i=0;i<n;i++){
                    float f=front+(i+.5f)*run/n;
                    Block(x,f,width,run/n,y-.12f,y+rise*(i+1)/n,i%2==0?0xb4aaa0:0xaaa198,34);
                }
            }

            // A true four-pitch metal roof. A narrow flat ridge replaces the
            // point where two opposite hips would otherwise collapse.
            void Hip(float x,float z,float w,float d,float y,float rise,int colour,float hip=.46f){
                float inset=Mathf.Min(w,d)*hip;
                float a=Mathf.Max(.16f,w-2*inset),b=Mathf.Max(.16f,d-2*inset);
                if(w>d)b=.16f;else a=.16f;
                Loft(Rect(w,d,y,x,z),Rect(a,b,y+rise,x,z),colour,42);
                if(far)return;
                if(w>d)Block(x,z,a+.06f,.24f,y+rise-.05f,y+rise+.06f,Shadow,42);
                else Block(x,z,.24f,b+.06f,y+rise-.05f,y+rise+.06f,Shadow,42);
            }
            void Stack(float x,float z,float y,float top,int colour,float w=.95f){
                Block(x,z,w,w*.86f,y,top-.16f,colour,35);
                Block(x,z,w+.21f,w*.86f+.19f,top-.16f,top,Iron,42);
                if(!far)Block(x,z,w+.1f,w*.86f+.08f,top-.31f,top-.16f,Sill);
            }
            // The principal elevation is left plain for individually modelled
            // openings. Each return and courtyard wall has its own bay count.
            void Wing(float x,float z,float w,float d,float eaves,float rise,int floors,int wall,int roof,
                      bool principal=false,float pitch=3.45f,int frontBays=0,Elevation type=Elevation.Empire){
                float floor=.78f;
                Block(x,z,w+.14f,d+.14f,-.38f,floor,Plinth,34);
                int nx=frontBays>0?frontBays:Math.Max(1,(int)Math.Round(w/pitch));
                int nz=Math.Max(1,(int)Math.Round(d/pitch));
                if(principal)Panel(x,z-d/2,w,floor,eaves-.36f,wall,35);
                else Street(x,z-d/2,w,floor,eaves-.36f,nx,floors,wall,type);
                Side(x,z+d/2,Pi).Street(0,0,w,floor,eaves-.36f,nx,floors,wall,type);
                Side(x-w/2,z,-Pi/2).Street(0,0,d,floor,eaves-.36f,nz,floors,wall,type);
                Side(x+w/2,z,Pi/2).Street(0,0,d,floor,eaves-.36f,nz,floors,wall,type);
                Block(x,z,w+.57f,d+.57f,eaves-.36f,eaves,Stucco);
                if(!far){
                    Block(x,z,w+.32f,d+.32f,eaves-.73f,eaves-.55f,Sill);
                    Block(x,z,w+.39f,d+.39f,floor-.055f,floor+.12f,Marble);
                }
                Hip(x,z,w+.68f,d+.68f,eaves,rise,roof);
            }

            void Jewel(float x,float y,float z,float w,float h,float d,int colour,int style=0){
                int n=far?5:8;
                var a=Ring(n,w*.72f,y-h*.68f,0,d/w,x,z);
                var b=Ring(n,w,y,0,d/w,x,z);
                var c=Ring(n,w*.72f,y+h*.68f,0,d/w,x,z);
                Loft(a,b,colour,style,false);
                Loft(b,c,colour,style,false);
                for(int i=0;i<n;i++){
                    int k=(i+1)%n;
                    Triangle(a[k],a[i],V(x,y-h,z),colour,style);
                    Triangle(c[i],c[k],V(x,y+h,z),colour,style);
                }
            }
            // Capital 0 is Ionic, 1 is Corinthian, 2 is the polychrome
            // Corinthian order of the House of the Estates.
            void Column(float x,float z,float y,float top,float r,int order,int shaft=Stucco){
                int n=far?7:16;
                float baseY=y+.83f*r,neck=top-1.63f*r;
                Block(x,z,2.54f*r,2.54f*r,y,y+.39f*r,Marble);
                Drum(n,1.24f*r,r,y+.39f*r,baseY,shaft,35,x,z);
                Drum(n,r,.86f*r,baseY,neck,shaft,35,x,z);
                Drum(n,.86f*r,1.37f*r,neck,top-.38f*r,order==2?Bronze:shaft,35,x,z);
                Block(x,z,2.84f*r,2.84f*r,top-.38f*r,top,Marble);
                if(far)return;
                Drum(n,1.07f*r,1.08f*r,baseY-.05f,baseY+.135f*r,Sill,35,x,z);
                Drum(n,.97f*r,1.03f*r,neck-.14f*r,neck+.08f*r,order==2?Foil:Sill,order==2?39:35,x,z);
                // Shallow flutes on the public face leave a plain fillet at
                // each end rather than carrying the grooves over the torus.
                for(int i=0;i<8;i++){
                    float t=Pi*(i+.5f)/8;
                    Vector3 flute(float rad,float angle,float h){
                        return V(x+Mathf.Cos(angle)*rad,h,z-Mathf.Sin(angle)*rad);
                    }
                    Quad(flute(r,t-.048f,baseY+.18f*r),flute(r,t+.048f,baseY+.18f*r),
                         flute(.868f*r,t+.048f,neck-.17f*r),flute(.868f*r,t-.048f,neck-.17f*r),order==2?0xb48972:0xd9cfb9,35);
                }
                if(order==0){
                    for(int k=-1;k<=1;k+=2){
                        float j=x+k*1.06f*r;
                        Jewel(j,top-.81f*r,z-.86f*r,.46f*r,.46f*r,.49f*r,Sill);
                        Jewel(j,top-.81f*r,z-1.25f*r,.23f*r,.23f*r,.17f*r,Stucco);
                    }
                }else{
                    for(int i=0;i<8;i++){
                        float a=Pi*i/4;
                        var bottom=V(x,neck+.06f*r,z)+Polar(.89f*r,0,a);
                        var leaf=V(x,top-.65f*r,z)+Polar(1.36f*r,0,a);
                        var side=Polar(.26f*r,0,a+Pi/2);
                        Triangle(bottom,leaf+side,leaf-side,order==2?Foil:Marble,order==2?39:35);
                    }
                }
            }
            void Pediment(float z,float width,float y,float h,float depth,int field,int edge=Stucco){
                float u=width/2;
                var a=V(-u,y,z);var b=V(0,y+h,z);var c=V(u,y,z);var back=V(0,0,depth);
                Triangle(a,b,c,field);
                Triangle(c+back,b+back,a+back,field);
                Quad(a,a+back,b+back,b,Iron,42);
                Quad(b,b+back,c+back,c,Iron,42);
                Block(0,z+depth*.5f,width+.3f,depth+.38f,y-.32f,y,edge);
                for(int k=-1;k<=1;k+=2){
                    var low=V(k*u,y,z-.17f);var high=V(0,y+h,z-.17f);
                    Quad(low,high,high+V(0,.31f,0),low+V(0,.31f,0),edge,35);
                    Quad(low+V(0,.31f,0),high+V(0,.31f,0),high+V(0,.31f,depth+.17f),low+V(0,.31f,depth+.17f),Shadow,42);
                    if(far)continue;
                    var s=V(k*(u-1.75f),y+.08f,z-.066f);
                    var t=V(0,y+h-1.75f*h/u+.08f,z-.066f);
                    Quad(s,t,t+V(0,.132f,0),s+V(0,.132f,0),Sill,35);
                    for(int i=1;i<=15;i++){
                        float x=k*u*i/16;
                        float top=y+h*(1-i/16f);
                        Block(x,z-.103f,.177f,.23f,top-.16f,top+.025f,edge);
                    }
                }
            }
            void Parapet(float z,float w,float y,float h,int bays,int stone=Stucco,float x=0){
                Block(x,z,w,.42f,y,y+.14f,stone);
                Block(x,z,w+.12f,.48f,y+h-.16f,y+h,stone);
                for(int i=0;i<=bays;i++){
                    float a=x+w*(i/(float)bays-.5f);
                    Block(a,z,.41f,.46f,y+.14f,y+h-.16f,stone);
                    if(far || i==bays)continue;
                    for(int j=1;j<5;j++){
                        float u=a+w*j/(5*bays);
                        Drum(5,.107f,.076f,y+.14f,y+h-.16f,stone,35,u,z);
                    }
                }
            }
            void Flag(float x,float z,float lo,float top,float w){
                Drum(6,.074f,.049f,lo,top-.104f,Stucco,0,x,z);
                Jewel(x,top-.12f,z,.095f,.12f,.095f,Foil,39);
                float[] xs={0,.275f,.44f,.71f,1};
                float[] ys={0,.205f,.37f,.588f};
                Vector3 P(int i,int j){
                    return V(x+w*xs[i],top-.35f-w*(ys[j]+.095f*xs[i]),z+.13f*Mathf.Sin(8*xs[i]));
                }
                for(int i=0;i<4;i++)for(int j=0;j<3;j++){
                    Quad(P(i,j),P(i+1,j),P(i+1,j+1),P(i,j+1),i==1 || j==1?0x164081:0xf2f2ed);
                }
            }
            void Lamp(float x,float z,float y,float h,int lights=1){
                float head=y+h-.6f;
                Drum(7,.205f,.144f,y,y+h*.18f,Iron,41,x,z);
                Drum(7,.099f,.072f,y+h*.18f,head,Iron,41,x,z);
                if(!far)Drum(8,.159f,.098f,head-.26f,head,Iron,41,x,z);
                for(int i=0;i<lights;i++){
                    float xx=x+(i==0?0:i==1?-.56f:.56f);
                    float hh=head-(i==0?0:.28f);
                    if(i>0)Beam(V(x,head-.63f,z),V(xx,hh,z),.055f,Iron);
                    Drum(6,.148f,.222f,hh,hh+.395f,Amber,5,xx,z);
                    Drum(6,.264f,.035f,hh+.395f,hh+.6f,Iron,41,xx,z);
                    if(!far)for(int j=-1;j<=1;j+=2)
                        Beam(V(xx+j*.13f,hh,z-.065f),V(xx+j*.205f,hh+.395f,z-.065f),.024f,Iron,0,4);
                }
            }

            // Close bronze. Coordinates here are actual metres from the soles
            // of the 3.23 m speaking figure, with the face towards negative Z.
            const int HighBronze=0x597466,DeepBronze=0x354b42,HairBronze=0x33453e,
                      FoldBronze=0x476255,MedalBronze=0x698474;
            void Cast(Vector3[][] rows,int shade){
                int n=rows[0].Length,last=rows.Length-1;
                var normals=new Vector3[rows.Length][];
                for(int i=0;i<=last;i++){
                    normals[i]=new Vector3[n];
                    for(int j=0;j<n;j++){
                        var across=rows[i][(j+1)%n]-rows[i][(j+n-1)%n];
                        var along=rows[Math.Min(last,i+1)][j]-rows[Math.Max(i-1,0)][j];
                        normals[i][j]=Rotate(Vector3.Cross(across,along).normalized,yaw);
                    }
                }
                // Round adjacent straight sections without smoothing a sharp
                // cuff or a crease over the back of the face.
                for(int i=0;i<last;i++)for(int j=0;j<n;j++){
                    int k=(j+1)%n;
                    int first=m.V.Count;
                    var a=rows[i][j];var b=rows[i][k];var c=rows[i+1][k];var d=rows[i+1][j];
                    var p=Rotate(Vector3.Cross(b-a,c-a).normalized,yaw);
                    var q=Rotate(Vector3.Cross(c-a,d-a).normalized,yaw);
                    if(Vector3.Dot(p,q)<.4f){
                        Triangle(a,b,c,shade,0);Triangle(a,c,d,shade,0);
                        continue;
                    }
                    Quad(a,b,c,d,shade);
                    void Blend(int index,Vector3 normal){
                        if(Vector3.Dot(p,normal)>.34f && Vector3.Dot(q,normal)>.34f)
                            m.Normals[index]=normal;
                    }
                    Blend(first,normals[i][j]);Blend(first+1,normals[i][k]);
                    Blend(first+2,normals[i+1][k]);Blend(first+3,normals[i+1][j]);
                }
                for(int edge=0;edge<2;edge++){
                    var row=rows[edge*last];
                    var centre=Vector3.zero;
                    foreach(var v in row)centre+=v;
                    centre/=n;
                    for(int j=0;j<n;j++){
                        int a=(j+edge)%n,b=(j+1-edge)%n;
                        Triangle(row[b],row[a],centre,shade,0);
                    }
                }
            }
            // Each section gives the centre, breadth radius and depth radius.
            void Contour(int shade,int sides,float folds,params float[] profile){
                int count=profile.Length/5;
                var rows=new Vector3[count][];
                for(int i=0;i<count;i++){
                    int j=5*i;
                    var mid=V(profile[j],profile[j+1],profile[j+2]);
                    rows[i]=new Vector3[sides];
                    for(int k=0;k<sides;k++){
                        float a=-2*Pi*k/sides;
                        float relief=1+folds*Mathf.Cos(a*(sides/3)+.21f*i);
                        rows[i][k]=mid+V(profile[j+3]*Mathf.Cos(a)*relief,0,profile[j+4]*Mathf.Sin(a)*relief);
                    }
                }
                Cast(rows,shade);
            }
            // Profiles along a bent axis use a common section direction,
            // retaining the elbow and wrist as continuous parts of the casting.
            void ModelLimb(int shade,int sides,Vector3 reference,float ratio,Vector3[] route,params float[] radii){
                var rows=new Vector3[route.Length][];
                for(int i=0;i<route.Length;i++){
                    var axis=(route[Math.Min(route.Length-1,i+1)]-route[Math.Max(i-1,0)]).normalized;
                    var u=Vector3.Cross(axis,reference).normalized;
                    var v=Vector3.Cross(axis,u);
                    rows[i]=new Vector3[sides];
                    for(int j=0;j<sides;j++){
                        float a=2*Pi*j/sides;
                        rows[i][j]=route[i]+(u*Mathf.Cos(a)+v*(ratio*Mathf.Sin(a)))*radii[i];
                    }
                }
                Cast(rows,shade);
            }
            void OfficerLeg(int k){
                bool forward=k<0;
                float x=forward?-.216f:.217f,z=forward?-.103f:.139f;
                // Layered heel, outsole, projecting toe, instep and ankle.
                Contour(HairBronze,12,0,
                    x,-.003f,z-.089f,.112f,.222f,
                    x,.051f,z-.092f,.119f,.226f,
                    x,.071f,z-.092f,.117f,.223f);
                Contour(DeepBronze,14,0,
                    x,.055f,z-.09f,.116f,.22f,
                    x,.112f,z-.093f,.115f,.216f,
                    x,.146f,z-.054f,.108f,.169f,
                    x,.203f,z-.007f,.092f,.113f,
                    x,.283f,z,.087f,.105f,
                    x,.407f,z,.096f,.114f);
                float knee=forward?-.155f:.055f;
                Contour(Bronze,14,.037f,
                    x,.233f,z-.016f,.118f,.146f,
                    x,.267f,z-.029f,.13f,.169f,
                    x,.315f,z-.007f,.117f,.139f,
                    x,.36f,z-.012f,.126f,.143f,
                    x,.554f,z*.91f,.122f,.139f,
                    k*.222f,.798f,knee*.72f,.127f,.145f,
                    k*.214f,.867f,knee*.97f,.133f,.149f,
                    k*.212f,.91f,knee,.13f,.148f,
                    k*.205f,.985f,knee*.951f,.137f,.154f,
                    k*.188f,1.117f,knee*.76f,.139f,.159f,
                    k*.164f,1.389f,knee*.38f,.158f,.18f,
                    k*.154f,1.665f,.02f,.173f,.206f);
            }
            void OfficerCoat(){
                // The weight of the short shoulder mantle falls to his left.
                Contour(DeepBronze,22,.118f,
                    .136f,1.059f,.211f,.264f,.109f,
                    .128f,1.161f,.219f,.292f,.127f,
                    .111f,1.523f,.197f,.341f,.123f,
                    .098f,1.97f,.171f,.317f,.13f,
                    .061f,2.361f,.148f,.356f,.125f,
                    .026f,2.568f,.115f,.389f,.117f,
                    .019f,2.686f,.084f,.277f,.116f,
                    0,2.739f,.06f,.128f,.084f);
                Contour(FoldBronze,18,.045f,
                    -.013f,1.198f,-.046f,.418f,.325f,
                    -.012f,1.238f,-.041f,.416f,.325f,
                    -.008f,1.483f,-.016f,.384f,.301f,
                    .006f,1.737f,.014f,.352f,.246f,
                    -.012f,1.917f,0,.311f,.217f,
                    -.014f,2.074f,-.009f,.326f,.233f,
                    -.018f,2.322f,-.016f,.375f,.246f,
                    -.014f,2.493f,-.017f,.406f,.247f,
                    -.004f,2.594f,-.015f,.401f,.216f,
                    .002f,2.682f,-.013f,.253f,.175f,
                    .005f,2.723f,-.01f,.142f,.139f);
                Contour(DeepBronze,16,0,
                    -.011f,1.846f,0,.347f,.239f,
                    -.013f,1.941f,0,.334f,.235f);
                Jewel(-.01f,1.894f,-.235f,.089f,.059f,.026f,MedalBronze);
                Contour(HighBronze,12,0,
                    .001f,2.675f,-.021f,.158f,.148f,
                    .008f,2.844f,-.043f,.118f,.126f,
                    .009f,2.918f,-.044f,.117f,.118f);
                Contour(DeepBronze,16,0,
                    .004f,2.675f,-.028f,.194f,.174f,
                    .007f,2.787f,-.033f,.159f,.161f);
                Contour(MedalBronze,16,0,
                    .007f,2.778f,-.033f,.164f,.166f,
                    .007f,2.793f,-.033f,.164f,.166f);
                // The sash follows the chest instead of cutting through it.
                var ribbon=new[]{
                    V(-.302f,2.646f,-.134f),V(-.207f,2.504f,-.249f),
                    V(-.094f,2.37f,-.279f),V(.025f,2.232f,-.278f),
                    V(.149f,2.08f,-.222f),V(.243f,1.958f,-.157f)};
                var side=V(.052f,.042f,0);
                for(int i=0;i<ribbon.Length-1;i++){
                    var a=ribbon[i];var b=ribbon[i+1];
                    Quad(a-side,a+side,b+side,b-side,Patina);
                    Beam(a+side,b+side,.012f,HighBronze,0,4);
                }
                for(int i=0;i<5;i++){
                    float t=i*.119f;
                    Jewel(-.055f,2.527f-t,-.259f+.105f*t*t,.019f,.02f,.028f,MedalBronze);
                }
                for(int i=0;i<4;i++){
                    float x=.071f+.051f*i,z=-.278f+.015f*i+.003f*i*i;
                    Block(x,z+.018f,.044f,.054f,2.413f,2.483f,DeepBronze,0);
                    Jewel(x,2.401f,z-.005f,.032f,.041f,.016f,MedalBronze);
                }
                Jewel(.172f,2.277f,-.244f,.061f,.058f,.048f,MedalBronze);
                ModelLimb(DeepBronze,5,Vector3.right,1,new[]{
                    V(.007f,1.216f,-.369f),V(.005f,1.483f,-.317f),V(.003f,1.748f,-.232f),
                    V(.003f,1.847f,-.224f)},.012f,.013f,.013f,.013f);
            }

            void OfficerHead(){
                // Jaw, cheekbones, brow, temples, receding hairline and crown.
                Contour(HighBronze,16,0,
                     0,2.826f,-.104f,.062f,.081f,
                    -.004f,2.858f,-.093f,.103f,.122f,
                    -.009f,2.938f,-.081f,.143f,.143f,
                    -.012f,2.989f,-.074f,.153f,.157f,
                    -.014f,3.017f,-.067f,.146f,.151f,
                    -.014f,3.051f,-.069f,.154f,.165f,
                    -.009f,3.124f,-.051f,.151f,.151f,
                    -.004f,3.183f,-.043f,.131f,.124f,
                    -.002f,3.212f,-.043f,.074f,.075f);
                Contour(HairBronze,14,.07f,
                    .014f,2.926f,.037f,.093f,.076f,
                    .01f,3.054f,.016f,.155f,.131f,
                    .005f,3.135f,-.021f,.168f,.153f,
                    -.009f,3.195f,-.043f,.131f,.137f,
                    -.021f,3.23f,-.057f,.054f,.068f);
                Contour(MedalBronze,8,0,
                    -.013f,2.953f,-.228f,.028f,.024f,
                    -.014f,2.975f,-.247f,.038f,.042f,
                    -.012f,3.009f,-.221f,.023f,.032f,
                    -.012f,3.059f,-.211f,.021f,.023f);
                for(int k=-1;k<=1;k+=2){
                    float u=k*.064f-.012f;
                    Jewel(u,3.01f,-.211f,.038f,.012f,.012f,HairBronze);
                    Beam(V(u-k*.041f,3.036f,-.229f),V(u+k*.043f,3.048f,-.197f),.014f,DeepBronze);
                    Jewel(k*.152f-.006f,2.99f,-.056f,.029f,.053f,.037f,HighBronze);
                    // Whiskers sweep back from the nose into long sideburns.
                    ModelLimb(HairBronze,7,Vector3.up,1,new[]{
                        V(-.013f,2.946f,-.238f),V(k*.052f-.012f,2.937f,-.24f),
                        V(k*.096f-.012f,2.907f,-.214f),V(k*.119f-.012f,2.903f,-.173f)},
                        .014f,.022f,.017f,.008f);
                    Contour(DeepBronze,8,.07f,
                        k*.105f-.01f,2.828f,-.117f,.025f,.026f,
                        k*.118f-.01f,2.879f,-.127f,.047f,.057f,
                        k*.13f-.01f,2.975f,-.112f,.039f,.041f,
                        k*.132f-.01f,3.083f,-.083f,.032f,.044f,
                        k*.121f-.01f,3.127f,-.067f,.048f,.067f);
                    for(int j=0;j<3;j++){
                        Jewel(k*(.141f-.01f*j)-.006f,3.124f+.017f*j,-.084f+.055f*j,
                              .036f,.038f,.051f,j%2==0?HairBronze:DeepBronze);
                    }
                }
                Beam(V(-.061f,2.907f,-.22f),V(.041f,2.907f,-.224f),.009f,DeepBronze);
                Jewel(-.009f,2.87f,-.203f,.051f,.029f,.026f,HighBronze);
            }
            void OfficerArms(){
                // The extended right arm opens into an upturned palm.
                ModelLimb(FoldBronze,12,Vector3.forward,1,new[]{
                    V(-.309f,2.543f,-.021f),V(-.43f,2.467f,-.078f),V(-.544f,2.268f,-.173f),
                    V(-.631f,2.191f,-.247f),V(-.713f,2.201f,-.357f),V(-.834f,2.255f,-.499f),
                    V(-.926f,2.291f,-.599f)},.127f,.147f,.121f,.127f,.117f,.094f,.09f);
                ModelLimb(FoldBronze,12,Vector3.right,1,new[]{
                    V(.316f,2.539f,-.01f),V(.428f,2.458f,.011f),V(.524f,2.265f,.063f),
                    V(.555f,2.116f,.046f),V(.531f,2.028f,-.034f),V(.453f,1.923f,-.168f),
                    V(.411f,1.852f,-.242f)},.116f,.14f,.12f,.125f,.114f,.095f,.087f);
                ModelLimb(DeepBronze,10,Vector3.forward,1,new[]{
                    V(-.842f,2.257f,-.506f),V(-.934f,2.295f,-.607f)},.103f,.095f);
                ModelLimb(DeepBronze,10,Vector3.right,1,new[]{
                    V(.457f,1.927f,-.163f),V(.402f,1.843f,-.249f)},.106f,.097f);
                for(int k=-1;k<=1;k+=2){
                    float x=.389f*k;
                    Jewel(x,2.612f,-.011f,.169f,.061f,.159f,HighBronze);
                    Jewel(x,2.645f,-.01f,.144f,.049f,.126f,MedalBronze);
                    for(int i=0;i<9;i++){
                        float a=Pi*(i/8f-.5f);
                        var start=V(x+k*.148f*Mathf.Cos(a),2.616f,.13f*Mathf.Sin(a)-.011f);
                        Beam(start,start+V(k*.033f,-.139f,0),.016f,Patina,0,5);
                    }
                }
                var hand=V(-1.038f,2.327f,-.704f);
                ModelLimb(HighBronze,10,Vector3.up,.48f,new[]{
                    V(-.906f,2.284f,-.574f),V(-.981f,2.307f,-.66f),hand},.067f,.091f,.088f);
                var spread=V(.713f,0,-.701f);
                for(int i=0;i<4;i++){
                    float shift=(i-1.5f)*.038f;
                    var root=hand+spread*shift;
                    var joint=root+V(-.054f,.019f,-.046f)+spread*(shift*.24f);
                    var end=joint+V(-.049f,.028f,-.041f)*(i==0?.68f:i==2?1.08f:.94f);
                    ModelLimb(HighBronze,6,Vector3.up,1,new[]{root-V(-.009f,0,-.008f),joint,end},
                              .021f,.018f,.012f);
                }
                ModelLimb(HighBronze,7,Vector3.up,1,new[]{
                    V(-.941f,2.308f,-.697f),V(-.932f,2.359f,-.756f),V(-.974f,2.398f,-.787f)},.034f,.028f,.017f);
                // Left hand closes on the guard of the sheathed sabre.
                var pommel=V(.389f,1.866f,-.273f);
                var guard=V(.424f,1.643f,-.201f);
                var toe=V(.595f,.157f,.414f);
                Beam(guard,toe,.038f,DeepBronze,0,8);
                Beam(guard,pommel,.039f,HairBronze,0,8);
                Beam(guard-V(.092f,0,.081f),guard+V(.092f,0,.081f),.024f,MedalBronze);
                Beam(guard+V(.092f,0,.081f),pommel+V(.019f,-.022f,.016f),.018f,HighBronze);
                Jewel(toe.x,toe.y,toe.z,.041f,.063f,.041f,MedalBronze);
                Jewel(.403f,1.799f,-.274f,.087f,.104f,.082f,HighBronze);
                for(int i=0;i<4;i++){
                    float y=1.75f+i*.027f;
                    Beam(V(.353f,y,-.313f),V(.446f,y-.009f,-.339f),.016f,Patina,0,6);
                }
                Beam(V(.345f,1.845f,-.314f),V(.374f,1.775f,-.351f),.026f,HighBronze);
            }
            void Alexander(){
                if(far){
                    BronzeFigure(0,0,7.52f,3.23f,0);
                    return;
                }
                var figure=new SenateDetails(m,panes,World(V(0,7.52f,0)),yaw,false);
                figure.OfficerLeg(-1);
                figure.OfficerLeg(1);
                figure.OfficerCoat();
                figure.OfficerArms();
                figure.OfficerHead();
            }

            // Normalised bronze figures with distinct speaking, draped,
            // labouring and seated poses. The sculpture is solid at both LODs.
            void BronzeFigure(float x,float z,float y,float h,int pose){
                Vector3 At(float a,float b,float c){return V(x+a*h,y+b*h,z+c*h);}
                bool seated=pose==3,robe=pose==1;
                float belt=seated?.36f:.53f,shoulders=seated?.65f:.81f;
                int n=far?5:8;
                if(robe)Drum(n,.216f*h,.112f*h,y,y+.56f*h,Bronze,0,x,z,.73f);
                else for(int k=-1;k<=1;k+=2){
                    float reach=seated?-.25f:k*.058f;
                    var knee=At(k*.09f,belt*(seated?.97f:.51f),reach);
                    Beam(At(k*.08f,belt,.015f),knee,h*.079f,Bronze,0,n);
                    Beam(knee,At(k*.092f,.035f,reach-.02f),h*.056f,Bronze,0,n);
                    Jewel(x+k*.092f*h,y+.04f*h,z+(reach-.05f)*h,h*.061f,.04f*h,.103f*h,Bronze);
                }
                Drum(n,.126f*h,.171f*h,y+h*(belt-.05f),y+h*shoulders,Bronze,0,x,z,.68f);
                Drum(n,.14f*h,.066f*h,y+h*shoulders,y+h*(shoulders+.082f),Bronze,0,x,z,.78f);
                Jewel(x,y+h*(shoulders+.114f),z-.017f*h,.069f*h,.076f*h,.079f*h,Patina);
                for(int k=-1;k<=1;k+=2){
                    float reach=pose==0 && k<0?.41f:pose==2?.24f:.16f;
                    float arm=pose==0 && k<0?.82f:pose==2 && k>0?.85f:belt+.06f;
                    var elbow=At(k*(reach*.5f+.103f),shoulders-.14f,-.051f);
                    var wrist=At(k*reach,arm,-.195f);
                    Beam(At(k*.136f,shoulders-.024f,0),elbow,.056f*h,Bronze,0,n);
                    Beam(elbow,wrist,.042f*h,Bronze,0,n);
                    if(!far)Jewel(wrist.x,wrist.y,wrist.z,h*.041f,.042f*h,.051f*h,Patina);
                }
                if(pose==0){
                    Drum(n,.158f*h,.115f*h,y+h*.393f,y+h*.57f,Bronze,0,x,z,.85f);
                    Drum(n,.13f*h,.13f*h,y+h*.54f,y+h*.565f,Patina,0,x,z,.9f);
                    Beam(At(.142f,.58f,-.168f),At(.256f,.071f,.112f),.023f*h,Shadow,0,5);
                    if(!far){
                        Block(x,z-.109f*h,.022f*h,.031f*h,y+h*.54f,y+h*.8f,Patina,0);
                        for(int k=0;k<4;k++)
                            Jewel(x+.025f*h,y+(.596f+.051f*k)*h,z-.106f*h,.009f*h,.009f*h,.012f*h,Foil);
                    }
                }
            }
            // The lower groups are posed in units of one figure height. The
            // hand endpoints are the contact points on the shield, instruments,
            // bird, wheat and tools sculpted in SquareGroup.
            void Companion(float x,float z,float h,int part){
                if(far){
                    BronzeFigure(x,z,1.72f,h,part>=4?2:1);
                    return;
                }
                var body=new SenateDetails(m,panes,World(V(x,1.72f,z)),yaw,false);
                body.factor=h;
                body.Drapery(part);
            }
            void Drapery(int part){
                bool child=part==5,labourer=part==4;
                float lean=part%2==0?-.016f:.016f;
                if(labourer || child){
                    for(int k=-1;k<=1;k+=2){
                        float reach=k<0?-.035f:.032f;
                        Contour(Bronze,8,0,
                            k*.081f,.015f,reach,.038f,.044f,
                            k*.078f,.091f,reach,.027f,.032f,
                            k*.074f,.172f,reach,.04f,.046f,
                            k*.071f,.25f,reach-.018f,.036f,.042f,
                            k*.058f,.391f,reach*.5f,.061f,.067f,
                            k*.041f,.525f,0,.066f,.071f);
                        Jewel(.08f*k,.026f,reach-.03f,.04f,.026f,.071f,Bronze);
                    }
                    Contour(DeepBronze,11,.059f,0,.374f,0,.139f,.095f,0,.498f,0,.107f,.086f,
                            lean,.545f,0,.093f,.082f);
                }else{
                    Contour(Bronze,14,.135f,
                        -.016f,.003f,.024f,.182f,.143f,
                        -.009f,.068f,.019f,.161f,.137f,
                        .012f,.299f,-.018f,.124f,.106f,
                        0,.461f,0,.132f,.093f,
                        lean,.581f,0,.098f,.071f,
                        lean,.618f,-.007f,.099f,.078f);
                    Jewel(.067f,.028f,-.098f,.046f,.028f,.075f,HighBronze);
                    Contour(DeepBronze,10,.152f,
                        -.079f,.081f,.021f,.102f,.106f,
                        -.091f,.377f,.04f,.079f,.11f,
                        -.092f,.622f,.017f,.055f,.094f,
                        -.082f,.815f,.018f,.063f,.085f);
                }
                float shoulder=child?.756f:.807f;
                Contour(FoldBronze,10,.048f,
                    0,.47f,0,.108f,.091f,
                    lean,.576f,0,.092f,.081f,
                    lean*.7f,.71f,-.008f,.124f,.091f,
                    0,shoulder,-.002f,.132f,.076f,
                    lean,shoulder+.04f,.001f,.068f,.057f,
                    lean,shoulder+.082f,-.013f,.036f,.044f);
                float chin=child?.812f:.865f;
                Contour(HighBronze,10,0,
                    lean,chin,-.039f,.026f,.031f,
                    lean,chin+.038f,-.028f,.049f,.052f,
                    lean,.949f,-.02f,.052f,.064f,
                    lean,.989f,-.008f,.037f,.04f);
                Contour(DeepBronze,10,.089f,
                    lean,.873f,.016f,.044f,.035f,
                    lean,.945f,.007f,.061f,.057f,
                    lean,.973f,-.022f,.058f,.058f,
                    lean,1,-.011f,.024f,.025f);
                Jewel(lean,.921f,-.079f,.011f,.018f,.014f,Patina);
                if(!labourer && !child){
                    Jewel(lean,.929f,.055f,.048f,.059f,.044f,DeepBronze);
                    ModelLimb(HighBronze,6,Vector3.forward,1,new[]{
                        V(-.103f,.809f,-.049f),V(-.067f,.732f,-.092f),V(.097f,.638f,-.048f)},.021f,.026f,.018f);
                }
                for(int k=-1;k<=1;k+=2){
                    Vector3 wrist;
                    switch(part){
                        case 0:wrist=V(k<0?-.145f:.17f,.563f,-.22f);break;
                        case 1:wrist=V(k<0?-.162f:.137f,k<0?.606f:.743f,-.202f);break;
                        case 2:wrist=V(k<0?-.256f:.098f,k<0?.829f:.548f,-.184f);break;
                        case 3:wrist=V(k<0?-.145f:.135f,k<0?.673f:.558f,-.236f);break;
                        case 4:wrist=V(k<0?-.064f:.175f,k<0?.544f:.629f,k<0?-.098f:-.204f);break;
                        default:wrist=V(k*.14f,.706f,-.219f);break;
                    }
                    var elbow=V(k*(child?.167f:.161f),wrist.y>.79f?.709f:.659f,-.044f);
                    ModelLimb(FoldBronze,7,Vector3.right,1,new[]{
                        V(k*.099f,shoulder-.011f,0),elbow,wrist},.046f,.038f,.025f);
                    Jewel(wrist.x,wrist.y,wrist.z,.03f,.035f,.032f,HighBronze);
                    if(child)for(int i=0;i<4;i++){
                        float length=.14f+.025f*i;
                        ModelLimb(Patina,5,Vector3.forward,.42f,new[]{
                            V(k*.057f,.699f,.042f),V(k*.151f,.675f+.036f*i,.094f),
                            V(k*length,.583f+.092f*i,.164f)},.027f,.031f,.006f);
                    }
                }
            }
            void Law(){
                // Bear pelt over the shoulder and the face, ears and paws of
                // the heraldic lion, set back from the bowed shield.
                for(int k=-1;k<=1;k+=2){
                    Jewel(-.34f+k*.241f,3.568f,-3.019f,.111f,.148f,.219f,DeepBronze);
                    Jewel(.55f+k*.248f,2.872f,-3.69f,.089f,.109f,.082f,Bronze);
                    Jewel(.536f+k*.117f,2.729f,-3.901f,.038f,.026f,.031f,HairBronze);
                    Jewel(.55f+k*.257f,1.79f,-3.86f,.143f,.086f,.154f,Bronze);
                    Jewel(.516f+k*.083f,2.562f,-3.969f,.099f,.079f,.076f,Patina);
                    for(int j=0;j<5;j++){
                        var p=V(.56f+k*(.26f+.065f*Mathf.Sin(j*.8f)),2.9f-j*.12f,-3.621f);
                        Jewel(p.x,p.y,p.z,.103f,.171f,.123f,DeepBronze);
                    }
                }
                Jewel(.517f,2.632f,-4.003f,.096f,.051f,.061f,HairBronze);
                Beam(V(-.113f,3.064f,-3.49f),V(.216f,3.064f,-3.49f),.034f,Patina);
                Jewel(.055f,2.84f,-3.492f,.059f,.07f,.061f,HighBronze);
                // The lettering is raised in the same patinated bronze.
                void Stroke(float a,float b,float c,float d){
                    Beam(V(a,2.69f+b,-3.724f),V(c,2.69f+d,-3.724f),.018f,MedalBronze,0,5);
                }
                Stroke(-.86f,.124f,-.86f,-.116f);Stroke(-.86f,-.116f,-.732f,-.116f);
                Stroke(-.681f,.124f,-.681f,-.116f);
                for(int i=-1;i<=1;i++)Stroke(-.681f,.117f*i,-.561f,.117f*i);
                Stroke(-.508f,.124f,-.383f,-.116f);Stroke(-.508f,-.116f,-.383f,.124f);
            }
            void Dove(float x,float y,float z){
                Jewel(x,y,z,.097f,.091f,.158f,HighBronze);
                Jewel(x-.041f,y+.073f,z-.131f,.065f,.064f,.065f,HighBronze);
                Beam(V(x-.044f,y+.061f,z-.162f),V(x-.094f,y+.061f,z-.242f),.017f,MedalBronze);
                for(int k=-1;k<=1;k+=2)for(int i=0;i<3;i++){
                    var wing=V(x+k*(.227f-i*.027f),y+.207f-i*.037f,z+.036f*i);
                    ModelLimb(Patina,5,Vector3.forward,.56f,new[]{
                        V(x+.04f*k,y+.01f,z-.033f),wing,wing+V(k*.12f,.098f,.051f*i)},.059f,.047f,.013f);
                }
            }
            void SquareGroup(int aspect){
                const int granite=0x985e4c;
                Block(0,-2.96f,2.94f,2.34f,.68f,1.31f,granite,34);
                Block(0,-2.97f,3.13f,2.48f,1.31f,1.51f,0xb67b64,34);
                Block(0,-2.98f,2.6f,2.02f,1.51f,1.72f,Shadow,0);
                if(aspect==0){ // Lex with lion, shield and sword
                    Companion(-.34f,-2.99f,2.3f,0);
                    Jewel(.55f,2.28f,-3.06f,.36f,.49f,.71f,Bronze);
                    Jewel(.55f,2.67f,-3.55f,.384f,.375f,.39f,Patina);
                    Jewel(.51f,2.58f,-3.86f,.191f,.141f,.165f,Bronze);
                    for(int k=-1;k<=1;k+=2)
                        Beam(V(.55f+k*.2f,2.23f,-3.43f),V(.55f+k*.26f,1.76f,-3.86f),.113f,Bronze);
                    Jewel(-.62f,2.69f,-3.58f,.453f,.557f,.138f,Patina);
                    Beam(V(.044f,2.82f,-3.49f),V(.08f,3.92f,-3.48f),.031f,MedalBronze);
                    if(!far)Law();
                }else if(aspect==1){ // Lux, science with the young lyre player
                    Companion(-.31f,-2.94f,2.3f,1);
                    Companion(.56f,-3.38f,1.42f,5);
                    Beam(V(-.84f,3.01f,-3.41f),V(.12f,3.52f,-3.41f),.077f,Patina);
                    for(int k=-1;k<=1;k+=2)
                        Beam(V(.56f,2.31f,-3.7f),V(.56f+k*.257f,2.93f,-3.7f),.04f,Patina);
                    Beam(V(.312f,2.83f,-3.7f),V(.808f,2.83f,-3.7f),.028f,Patina);
                    if(!far){
                        for(int i=-2;i<=2;i++)
                            Beam(V(.56f+i*.061f,2.341f+.14f*Math.Abs(i),-3.7f),V(.56f+i*.061f,2.83f,-3.7f),.009f,MedalBronze);
                        Jewel(-.84f,3.01f,-3.41f,.106f,.119f,.115f,HighBronze);
                    }
                }else if(aspect==2){ // Pax with doves
                    Companion(0,-3,2.3f,2);
                    if(!far)Dove(-.581f,3.734f,-3.418f);
                    for(int k=-1;k<=1;k+=2){
                        Jewel(k*.53f,1.91f,-3.42f,.193f,.13f,.27f,Patina);
                        Jewel(k*.55f,2.06f,-3.57f,.087f,.084f,.09f,Patina);
                        Triangle(V(k*.49f,1.9f,-3.59f),V(k*.97f,2.39f,-3.22f),V(k*.49f,1.99f,-3.16f),Patina,0);
                    }
                }else{ // Labor with scythe and axe
                    Companion(-.56f,-2.96f,2.19f,3);
                    Companion(.54f,-3.28f,2.3f,4);
                    Beam(V(-1.03f,1.78f,-3.51f),V(-.77f,4.03f,-3.51f),.044f,Patina);
                    Triangle(V(-.79f,4.04f,-3.51f),V(-.77f,3.9f,-3.51f),V(.01f,3.94f,-3.51f),Patina,0);
                    Beam(V(.8f,1.78f,-3.75f),V(1.09f,3.83f,-3.75f),.045f,Bronze);
                    Block(.97f,-3.75f,.42f,.12f,3.59f,3.78f,Patina,0);
                    if(!far)for(int i=-3;i<=3;i++){
                        float x=-.29f+i*.057f;
                        var stem=V(-.232f+.021f*i,2.93f,-3.52f);
                        Beam(V(x,2.244f,-3.408f),stem,.023f,Patina);
                        Beam(stem,V(x,3.284f,-3.409f),.023f,Patina);
                        Jewel(x,3.329f,-3.409f,.038f,.116f,.047f,MedalBronze);
                    }
                }
                if(far)return;
                for(int k=-1;k<=1;k+=2){
                    Jewel(k*.75f,1.003f,-4.15f,.157f,.195f,.07f,Bronze);
                    Jewel(k*.75f,1.026f,-4.21f,.08f,.118f,.042f,Foil);
                }
                // Low ironwork encloses the planted section of each quadrant.
                for(int i=0;i<7;i++){
                    float a=Pi*(.047f+.068f*i),b=a+Pi*.068f;
                    var p=Polar(7.35f,.08f,a);var q=Polar(7.35f,.08f,b);
                    Beam(p,p+V(0,1.03f,0),.053f,Iron);
                    Beam(p+V(0,.87f,0),q+V(0,.87f,0),.041f,Iron);
                    Beam(p+V(0,.19f,0),q+V(0,.19f,0),.025f,Iron);
                    for(int j=1;j<6;j++){
                        var r=p+(q-p)*(j/6f);
                        Beam(r+V(0,.19f,0),r+V(0,.91f,0),.019f,Iron,0,4);
                    }
                }
            }
            // Brunila's setts alternate within a grid framed by contrasting
            // bands. Use the top surfaces only for the shallow granite inlays.
            void Inlay(float x,float z,float w,float d,float y,int colour){
                Quad(V(x-w/2,y,z+d/2),V(x+w/2,y,z+d/2),V(x+w/2,y,z-d/2),V(x-w/2,y,z-d/2),colour,34);
            }
            void Paving(){
                const float module=5.69f;
                if(!far)for(int i=-11;i<11;i++)for(int j=-6;j<6;j++){
                    float x=(i+.5f)*module,z=(j+.5f)*module;
                    Inlay(x,z,module-.22f,module-.22f,.104f,(i+j)%2==0?0xaaa097:0xa39d97);
                    Inlay(x,z,.59f,.59f,.119f,0x948780);
                }
                for(int k=-1;k<=1;k+=2){
                    Inlay(k*62.85f,0,.481f,69.32f,.115f,0xc1b6a7);
                    Inlay(0,k*34.53f,125.19f,.56f,.115f,0xc1b6a7);
                    Inlay(k*63.52f,0,.59f,72.77f,.114f,0x918982);
                    Inlay(0,k*35.57f,126.31f,.71f,.114f,0x918982);
                }
                // The lost Ulrika Eleonora Church is traced with dark setts
                // west of the statue. A low relief is protected by four posts.
                const int darkSetts=0x655f5a;
                float a=-7*module,b=2*module;
                for(int i=0;i<4;i++){
                    var side=Side(a,b,i*Pi*.5f);
                    side.Inlay(0,-2.5f*module,2*module+.36f,.36f,.135f,darkSetts);
                    for(int k=-1;k<=1;k+=2)
                        side.Inlay(k*module,-1.75f*module,.36f,1.5f*module-.36f,.135f,darkSetts);
                    side.Inlay(module,-module,.36f,.36f,.135f,darkSetts);
                    side.Drum(6,.213f,.163f,.08f,.78f,0x82746d,34,1.39f,1.39f);
                }
                Drum(16,1.33f,1.33f,.083f,.149f,Shadow,34,a,b);
                Drum(16,1.17f,1.17f,.149f,.177f,0x9b6758,34,a,b);
                Inlay(a,b-.24f,1.36f,.39f,.19f,0xbe8976);
                Inlay(a,b+.16f,.29f,1.21f,.206f,0xbf947a);
                if(!far)for(int j=-2;j<=2;j++)Inlay(a+.253f*j,b-.27f,.08f,.145f,.218f,darkSetts);
            }
            public void Square(){
                const int granite=0x985e4c;
                Block(0,0,130.9f,75.44f,-.31f,.08f,far?0xaaa39c:0x8d847c,34);
                Paving();
                for(int k=-1;k<=1;k+=2){
                    Block(k*64.42f,0,1.36f,75.28f,.08f,.173f,0x928c86,34);
                    Block(0,k*37,127.4f,1.05f,.08f,.167f,0x9d968e,34);
                    if(!far)for(int j=-8;j<=8;j++){
                        Drum(6,.14f,.115f,.17f,.94f,Iron,41,k*64.51f,j*4.38f);
                        Drum(6,.123f,.123f,.78f,.85f,Sill,0,k*64.51f,j*4.38f);
                    }
                    for(int j=-1;j<=1;j++)Lamp(k*63,j*33,.08f,6.8f,3);
                }
                Drum(32,8.02f,8.02f,.08f,.198f,0xc7bcb1,34);
                Drum(32,7.13f,7.13f,.198f,.261f,0x61734e);
                for(int i=0;i<3;i++)Drum(8,5.82f-.37f*i,5.82f-.37f*i,.26f+.14f*i,.4f+.14f*i,0xb8a298,34);
                Block(0,0,4.51f,4.51f,.68f,1.64f,granite,34);
                Block(0,0,4.68f,4.68f,1.64f,1.94f,0xaa7059,34);
                Loft(Rect(4.05f,4.05f,1.94f),Rect(3.26f,3.26f,2.85f),granite,34);
                Block(0,0,3.48f,3.48f,2.85f,3.19f,0xac7360,34);
                Loft(Rect(3.16f,3.16f,3.19f),Rect(2.64f,2.64f,6.53f),granite,34);
                Block(0,0,2.94f,2.94f,6.53f,6.76f,0xb0745d,34);
                Block(0,0,3.18f,3.18f,6.76f,7.03f,granite,34);
                Block(0,0,2.74f,2.74f,7.03f,7.32f,0xa86a56,34);
                Drum(10,1.22f,1.13f,7.32f,7.52f,Bronze,0);
                Alexander();
                for(int i=0;i<4;i++){
                    var side=Side(0,0,Pi*i/2);
                    side.SquareGroup(i);
                    side.Lamp(6.09f,-6.09f,.08f,5.16f,3);
                    if(far)continue;
                    side.Jewel(0,5.53f,-1.435f,.325f,.33f,.079f,Bronze);
                    for(int j=0;j<14;j++){
                        var p=Polar(6.37f,0,(j+.5f)*Pi/28);
                        side.Jewel(p.x,.382f,p.z,.371f,.17f,.325f,j%3==0?0x894f4a:0x76864d);
                    }
                }
            }

            void Roundel(float x,float z,float y,float radius,int colour,int edge){
                int n=far?12:24;
                Vector3 P(int i,float r){
                    float a=2*Pi*i/n;
                    return V(x+r*Mathf.Cos(a),y+r*Mathf.Sin(a),z);
                }
                for(int i=0;i<n;i++){
                    Triangle(V(x,y,z),P(i+1,radius),P(i,radius),colour,0);
                    Quad(P(i,radius),P(i+1,radius),P(i+1,radius*1.143f),P(i,radius*1.143f),edge,35);
                }
            }
            void Clock(float z,float y,float r){
                Roundel(0,z,y,r,Shadow,Foil);
                for(int i=0;i<12;i++){
                    float a=i*Pi/6;
                    var d=V(Mathf.Cos(a),Mathf.Sin(a),0);
                    var p=V(0,y,z-.034f);
                    Beam(p+d*(r*.73f),p+d*(r*.93f),.031f,Foil,39,4);
                }
                Beam(V(0,y,z-.076f),V(-.44f*r,y+.31f*r,z-.076f),.06f,Foil,39);
                Beam(V(0,y,z-.081f),V(.18f*r,y+.76f*r,z-.081f),.042f,Marble,0);
            }
            void Dome(float x,float z,float y,float r,float rise,int roof,int ribs){
                int n=far?12:ribs*2,rows=far?3:7;
                float Radius(float f){return r*(.156f+.844f*Mathf.Cos(f*Pi*.5f));}
                float Level(float f){return y+rise*(.2f*f+.8f*Mathf.Sin(f*Pi*.5f));}
                for(int i=0;i<rows;i++){
                    float p=i/(float)rows,q=(i+1)/(float)rows;
                    float a=Radius(p),b=Radius(q),u=Level(p),v=Level(q);
                    Loft(Ring(n,a,u,0,1,x,z),Ring(n,b,v,0,1,x,z),roof,42,i==rows-1);
                    if(!far)for(int j=0;j<ribs;j++){
                        float t=2*Pi*j/ribs;
                        Beam(V(x,0,z)+Polar(a,u,t),V(x,0,z)+Polar(b,v,t),.061f,Iron,42,4);
                    }
                }
            }
            // The two buildings facing one another use the same sill and
            // cornice datums, but different entrances, orders and rooflines.
            void EngelWing(float f,bool palace){
                int wall=palace?0xe7bd77:0xeed499;
                for(int s=-1;s<=1;s+=2){
                    float start=palace?11.45f:12.35f;
                    float pitch=(41.6f-start)/9;
                    for(int i=0;i<9;i++){
                        float x=s*(start+(i+.5f)*pitch);
                        int j=s*(i+6);
                        Lights(x,f,1.53f,1.54f,3.62f,j,Marble,Shadow);
                        Lights(x,f,1.64f,6.22f,9.32f,j,Stucco,Shadow,palace || i<6);
                        Lights(x,f,1.54f,11.77f,13.66f,j,Marble,Shadow);
                        if(!far && palace && i%3==1)
                            Block(x,f-.1f,1.46f,.19f,10.17f,10.53f,Sill);
                    }
                    for(int i=0;i<2;i++){
                        float x=s*(i==0?start+pitch*6:41.43f);
                        Block(x,f-.14f,.74f,.34f,4.82f,14.42f,wall);
                        Block(x,f-.215f,1.04f,.47f,14.16f,14.53f,Marble);
                    }
                    for(int i=0;i<3;i++){
                        float x=s*(i==0?start+pitch*6.04f:i==1?41.48f:start-.03f);
                        Block(x,f-.131f,.64f,.32f,.72f,4.61f,Sill,34);
                    }
                    if(!far)for(int i=0;i<9;i++){
                        float x=s*(start+(i+.5f)*pitch);
                        Panel(x,f-.026f,1.19f,.22f,.61f,Shadow);
                    }
                }
                Block(0,f-.14f,83.82f,.4f,4.57f,4.88f,Stucco);
                Block(0,f-.064f,83.66f,.23f,5.52f,5.68f,Marble);
                Block(0,f-.074f,83.69f,.246f,10.86f,11.07f,Marble);
                Block(0,f-.18f,83.84f,.45f,14.42f,14.69f,Stucco);
                if(!far){
                    for(int i=0;i<72;i++)Block((i-35.5f)*1.15f,f-.162f,.234f,.39f,15.04f,15.33f,Marble);
                }
            }
            public void Government(){
                const int wall=0xe7bd77,roof=0x4d5957;
                // The four street ranges enclose an open court and a narrow
                // former printing house running along its north-south axis.
                Wing(0,-45.72f,83.6f,15.56f,15.61f,3.39f,3,wall,roof,true);
                Wing(0,48.04f,83.35f,14.7f,16.07f,3.37f,3,0xe1b570,roof);
                for(int s=-1;s<=1;s+=2){
                    Side(34.17f*s,1.21f,s*Pi/2).Wing(0,0,80.31f,15.24f,14.88f,3.51f,3,0xe3b671,roof);
                    if(!far)for(int i=0;i<6;i++)Stack(s*34.14f,-33+i*13.71f,17.18f,19.67f,wall);
                }
                Wing(0,1.05f,34.38f,12.72f,12.91f,2.99f,3,0xb89475,0x5a6560);
                for(int i=-1;i<=1;i++)Block(i*10,1,2.41f,4.35f,15.28f,16.39f,0x8b999b,41);
                Block(0,1.58f,68.84f,79.3f,-.29f,.094f,0xbab2a7,34);
                var east=Side(0,55.39f,Pi);
                east.Block(0,-.24f,10.13f,.67f,0,15.74f,0xd4a660);
                east.Door(0,-.575f,4.11f,.11f,3.49f,Wood,Marble,true);
                for(int i=-1;i<=1;i++){
                    east.Lights(i*3.11f,-.575f,1.55f,6.48f,9.72f,i);
                    east.Lights(i*3.11f,-.575f,1.49f,11.79f,14.01f,i);
                }
                east.Block(0,-.19f,10.47f,.89f,15.74f,16.17f,Marble);
                EngelWing(-53.5f,true);
                for(int i=-2;i<=2;i++){
                    float x=i*3.85f;
                    if(Math.Abs(i)==2)Lights(x,-53.5f,1.79f,1.27f,3.08f,i);
                    else Door(x,-53.5f,2.21f,.82f,3.12f,Wood,Marble,true);
                    Lights(x,-53.5f,1.85f,6.03f,9.12f,i,Stucco,Wood,true);
                    Lights(x,-53.5f,1.72f,11.65f,13.69f,i);
                }
                Flight(0,-56.23f,14.04f,2.75f,.82f,5);
                for(int i=0;i<6;i++){
                    float x=(i-2.5f)*3.85f;
                    Block(x,-54.32f,1.39f,1.81f,0,4.76f,Marble,34);
                    Block(x,-54.31f,1.74f,2.06f,4.46f,4.95f,Stucco);
                    Column(x,-54.59f,4.95f,14.79f,.662f,1);
                }
                Block(0,-54.19f,21.42f,2.45f,14.79f,15.72f,Marble);
                Pediment(-55.64f,22.34f,15.99f,3.53f,6.05f,0xe3bb79);
                Clock(-55.77f,17.49f,1.081f);
                for(int s=-1;s<=1;s+=2){
                    Lamp(s*7.92f,-55.8f,0,4.51f);
                    for(int j=0;j<3;j++){
                        Stack(s*(15.1f+j*10.6f),-45.38f,17.21f,20.32f,wall);
                        Stack(s*(14.34f+j*10.2f),48.08f,17.27f,20.36f,wall);
                    }
                    Parapet(-53.44f,11.26f,15.61f,1.07f,4,Marble,s*35.62f);
                }
                Drum(far?14:32,8.48f,8.48f,14.77f,19.94f,wall,35,0,-44.81f);
                Drum(far?14:32,8.74f,8.74f,19.94f,20.21f,Stucco,35,0,-44.81f);
                Dome(0,-44.81f,20.21f,8.78f,5.67f,0x536c64,16);
                Drum(12,1.41f,1.38f,25.88f,26.41f,Iron,42,0,-44.81f);
                Drum(10,1.13f,.88f,26.41f,27.16f,Patina,42,0,-44.81f);
                Flag(0,-44.81f,27.14f,31.2f,2.1f);
                // Secondary clock and bell housing face into the court.
                Block(0,-35.94f,5.11f,4.61f,0,19.3f,wall);
                Block(0,-35.94f,5.44f,4.95f,19.3f,19.66f,Stucco);
                Hip(0,-35.94f,5.5f,5,19.66f,2.69f,roof);
                var tower=Side(0,-33.63f,Pi);
                tower.Clock(-.13f,17.41f,1.14f);
                for(int i=-1;i<=1;i++)
                    tower.Lights(0,0,1.39f,7.63f+i*4.45f,10.07f+i*4.45f,i);
            }
            public void University(){
                const int wall=0xeed499,roof=0x4a5554;
                Wing(0,-26.84f,83.66f,18.92f,15.61f,3.77f,3,wall,roof,true);
                Wing(0,29.27f,83.43f,18.91f,17.88f,3.12f,4,0xe5ca95,0x565f5a,false,3.17f,25);
                Wing(0,1.24f,31.3f,38.15f,17.09f,4.63f,3,0xe7ca93,roof);
                for(int s=-1;s<=1;s+=2){
                    Side(s*34.77f,1.16f,s*Pi/2).Wing(0,0,38.52f,13.21f,8.95f,2.64f,2,0xe9cf9c,roof);
                    for(int i=0;i<4;i++){
                        Stack(s*(5.7f+9.18f*i),29.16f,19.17f,21.93f,Sill,.87f);
                        Stack(s*(11.08f+8.32f*i),-26.82f,17.47f,20.62f,wall,.81f);
                    }
                    for(int i=0;i<2;i++)Stack(s*12.51f,5.52f-i*10.71f,17.04f,20.38f,wall);
                }
                Block(0,1.22f,58.51f,37.88f,-.21f,.061f,0xb0a89f,34);
                // The raised auditorium roof is visible over both courts.
                Block(0,7.85f,14.5f,13.3f,19.32f,21.98f,0x6d7976,42);
                Hip(0,7.85f,14.92f,13.72f,21.98f,.96f,0x5e706d);
                EngelWing(-36.3f,false);
                Flight(0,-39.7f,21.3f,3.45f,1.21f,7);
                for(int i=-2;i<=2;i++){
                    float x=i*4.21f;
                    if(Math.Abs(i)<2)Door(x,-36.3f,2.61f,1.21f,4.15f,0x5e4033,Stucco);
                    else Lights(x,-36.3f,1.87f,1.45f,4.02f,i);
                    Lights(x,-36.3f,2.17f,6.1f,9.03f,i,Marble,Wood);
                    Arch(x,-36.3f,9.03f,1.085f,.211f,Stucco);
                    Lights(x,-36.3f,1.93f,11.7f,13.69f,i);
                }
                for(int i=0;i<6;i++){
                    float x=(i-2.5f)*4.21f;
                    Block(x,-37.11f,1.46f,1.96f,0,4.65f,Marble,34);
                    Block(x,-37.14f,1.76f,2.12f,4.65f,4.95f,Stucco);
                    Column(x,-37.62f,4.95f,14.75f,.629f,0);
                }
                Block(0,-37.46f,23.36f,2.64f,14.75f,15.73f,Stucco);
                Pediment(-38.95f,23.98f,16.02f,3.37f,6.28f,0xeacc8f);
                if(!far)for(int j=-8;j<=8;j++){
                    Block(j*1.31f,-38.83f,.22f,.174f,14.94f,15.47f,Marble);
                }
                for(int k=-1;k<=1;k+=2){
                    Lamp(k*11.32f,-39.06f,0,4.74f,3);
                    Parapet(-36.26f,9.42f,15.61f,1.06f,4,Stucco,36.07f*k);
                }
                // Fabianinkatu's twentieth-century range has an unpedimented
                // vertical centre and broad, stripped piers.
                var rear=Side(0,38.725f,Pi);
                rear.Block(0,-.24f,18.41f,.69f,.3f,18.72f,0xe4ca94);
                for(int i=-2;i<=2;i++){
                    float x=3.49f*i;
                    rear.Door(x,-.585f,1.85f,.39f,3.62f,Shadow,Sill);
                    rear.Lights(x,-.585f,1.59f,4.85f,9.65f,i,Marble,Iron);
                    rear.Lights(x,-.585f,1.59f,10.73f,15.4f,i,Marble,Iron);
                }
            }

            void Rotunda(){
                const int stone=0xd8c8ae;
                const float z=7.54f;
                int n=far?9:15;
                // The book repository is a half drum behind the reading rooms.
                // An inner, glazed lantern runs on the same centre.
                for(int j=0;j<n;j++){
                    float a=Pi*j/n,b=Pi*(j+1)/n,c=(a+b)*.5f;
                    float d=15.06f*Mathf.Cos((b-a)*.5f);
                    float w=30.12f*Mathf.Sin((b-a)*.5f);
                    var side=Side(d*Mathf.Cos(c),z+d*Mathf.Sin(c),c+Pi/2);
                    side.Block(0,.09f,w+.08f,.37f,-.33f,1.25f,Plinth,34);
                    side.Street(0,0,w,1.25f,14.84f,far?2:1,6,stone,Elevation.Rotunda);
                    side.Block(0,.16f,w+.15f,.76f,14.84f,15.75f,stone);
                    side.Block(0,.12f,w+.25f,.97f,15.75f,16.11f,Marble);
                    if(!far){
                        side.Block(-w*.5f,0,.36f,.46f,1.21f,14.89f,Marble);
                        side.Block(-w*.5f,0,.62f,.58f,14.36f,14.94f,Sill);
                        side.Roundel(0,-.32f,15.31f,.286f,Patina,Sill);
                        side.Panel(0,-.348f,.102f,15.11f,15.5f,Foil);
                    }
                    var originZ=V(0,0,z);
                    Quad(originZ+Polar(15.45f,16.11f,b),originZ+Polar(15.45f,16.11f,a),
                         originZ+Polar(8.17f,17.61f,a),originZ+Polar(8.17f,17.61f,b),0x61746e,42);
                }
                for(int k=-1;k<=1;k+=2){
                    float a=k*8.12f,b=k*15.44f;
                    Quad(V(a,14.58f,z),V(b,14.58f,z),V(b,16.11f,z),V(a,17.61f,z),0x61746e,42);
                }
                Drum(far?16:30,8.16f,8.16f,14.82f,17.62f,0x8a9188,42,0,z);
                Drum(far?16:30,7.92f,7.92f,17.62f,18.42f,Iron,42,0,z);
                if(!far){
                    for(int i=0;i<18;i++){
                        float a=i*Pi/18,b=(i+1)*Pi/18;
                        var axis=V(0,0,z);
                        Quad(axis+Polar(8.04f,17.71f,b),axis+Polar(8.04f,17.71f,a),
                             axis+Polar(8.04f,18.31f,a),axis+Polar(8.04f,18.31f,b),0x839da2,41);
                    }
                }
                Drum(far?16:30,8.17f,5.21f,18.42f,19.22f,Patina,42,0,z);
                Drum(far?16:30,5.27f,4.98f,19.22f,19.54f,0x91adb2,41,0,z);
            }
            public void Library(){
                const int wall=0xe4cb95,roof=0x556763;
                Wing(0,-6.54f,46.55f,28.58f,14.97f,2.92f,2,wall,roof,true,4.13f,type:Elevation.ReadingRooms);
                Rotunda();
                Block(0,-21.41f,21.45f,1.26f,0,14.52f,wall);
                Block(0,-21.54f,21.86f,1.69f,14.52f,15.34f,Stucco);
                Block(0,-21.42f,22.01f,1.98f,15.34f,15.67f,Marble);
                Block(0,-21.31f,21.23f,1.42f,15.67f,16.69f,wall);
                Block(0,-21.36f,21.68f,1.66f,16.69f,16.94f,Marble);
                for(int k=-1;k<=1;k+=2){
                    for(int i=0;i<3;i++){
                        float x=k*(12.91f+4.12f*i);
                        Lights(x,-20.83f,1.85f,1.43f,3.33f,k*(i+4),Sill,Wood);
                        Lights(x,-20.83f,2.02f,5.41f,10.19f,k*(i+4),Stucco,Wood,true);
                        Roundel(x,-20.92f,12.54f,.507f,Sill,Marble);
                        if(!far)Panel(x,-20.97f,.149f,12.21f,12.85f,Marble);
                    }
                    Block(k*17.05f,-20.99f,12.62f,.403f,4.19f,4.59f,Stucco);
                    Block(k*22.83f,-20.98f,.76f,.44f,4.59f,13.79f,Marble);
                    Stack(k*19.42f,-2.73f,15.02f,18.35f,wall,.72f);
                    Stack(k*13.79f,-11.82f,15.21f,18.6f,wall,.8f);
                    Lamp(k*5.16f,-22.85f,0,4.33f);
                }
                Flight(0,-23.41f,8.07f,1.43f,.81f,5);
                for(int j=-2;j<=2;j++){
                    if(j==0)Door(0,-22.04f,2.41f,.81f,3.84f,Wood,Stucco);
                    else Lights(j*3.83f,-22.04f,1.93f,1.34f,3.57f,j,Marble,Shadow);
                    Lights(j*3.83f,-22.04f,2.07f,5.54f,10.77f,j,Marble,Wood,true);
                    if(!far){
                        Block(j*3.83f,-22.12f,2.09f,.18f,11.61f,12.64f,Sill);
                        for(int u=-1;u<=1;u++)Jewel(j*3.83f+.59f*u,12.11f,-22.23f,.274f,.33f,.11f,Marble);
                    }
                }
                Block(0,-22.19f,21.4f,.48f,4.05f,4.51f,Marble);
                for(int i=0;i<6;i++){
                    float x=(i-2.5f)*3.83f;
                    Block(x,-22.22f,1.43f,.72f,0,4.09f,Sill,34);
                    Column(x,-22.29f,4.51f,14.04f,.592f,1);
                }
                Block(0,-22.42f,21.58f,.86f,14.04f,14.6f,Marble);
                if(!far)for(int i=0;i<31;i++)
                    Block((i-15)*.68f,-22.43f,.22f,.28f,14.92f,15.19f,Sill);
                Drum(24,7.1f,7.1f,15.1f,18.67f,0xe0cca7,35,0,-7.69f);
                Drum(24,7.49f,7.49f,18.67f,19.07f,Stucco,35,0,-7.69f);
                Dome(0,-7.69f,19.07f,7.51f,3.63f,roof,16);
                Drum(12,1.26f,1.26f,22.7f,23.19f,0x849c9e,41,0,-7.69f);
                Drum(12,1.39f,.34f,23.19f,23.5f,Iron,42,0,-7.69f);
            }

            void Shield(float x,float z,float y,float r,int field){
                var p=V(x,y,z);
                var a=V(-r,.75f*r,0);var b=V(r,.75f*r,0);
                var c=V(r,-.52f*r,0);var d=V(-r,-.52f*r,0);var e=V(0,-1.29f*r,0);
                Quad(p+a,p+b,p+c,p+d,field);
                Triangle(p+d,p+c,p+e,field,0);
                if(far)return;
                Beam(p+a,p+b,.035f,Foil,39,4);
                Beam(p+b,p+c,.035f,Foil,39,4);
                Beam(p+c,p+e,.035f,Foil,39,4);
                Beam(p+e,p+d,.035f,Foil,39,4);
                Beam(p+d,p+a,.035f,Foil,39,4);
                if((int)Math.Abs(x*1.73f)%3==1){
                    Jewel(x,y,z-.075f,.24f*r,.51f*r,.058f,Foil,39);
                    for(int k=-1;k<=1;k+=2)
                        Jewel(x+k*r*.53f,y+.1f*r,z-.051f,.18f*r,.25f*r,.04f,Marble);
                    return;
                }
                Beam(p+a*.66f,p+c*.65f,.04f,Marble,0,4);
                Beam(p+d*.65f,p+b*.66f,.04f,Foil,39,4);
            }
            void DietRelief(){
                // The bronze group fills the timpani from the tall central
                // speaker to crouching figures lying under the raking cornice.
                for(int i=-8;i<=8;i++){
                    float x=i*1.025f,y=18.97f,h=(i==0?2.71f:2.44f)-.254f*Math.Abs(i);
                    float z=-24.27f-(i%2==0?.06f:0);
                    float lean=.081f*i;
                    var a=Rect(.89f,.263f,y,x,z);
                    var b=Rect(.49f,.36f,y+h*.74f,x-lean*.27f,z);
                    Loft(a,b,i%2==0?Bronze:Patina,0);
                    Jewel(x-lean*.32f,y+h*.823f,z,.172f,.14f*h,.185f,Bronze);
                    if(far || Math.Abs(i)>6)continue;
                    for(int s=-1;s<=1;s+=2){
                        Beam(V(x+s*.18f-lean*.27f,y+h*.666f,z-.069f),
                             V(x+s*.472f,y+h*(i==0 && s==1?.91f:.31f),z-.26f),.081f,Patina);
                    }
                }
            }
            public void Estates(){
                const int wall=0xd8b48d,cap=0xecd5b3,roof=0x465551;
                Wing(0,1.64f,45.04f,31.22f,16.42f,2.42f,2,wall,roof,true,3.85f,type:Elevation.Estates);
                Wing(0,18.99f,37.22f,9.62f,15.74f,2.66f,2,0xd5ae83,roof,type:Elevation.Estates);
                for(int s=-1;s<=1;s+=2){
                    Side(s*13.69f,17.56f,s*Pi/2).Wing(0,0,16.73f,10.58f,16.76f,2.7f,2,wall,roof,type:Elevation.Estates);
                    // Inset corner ranges terminate in heavier quoins.
                    float x=s*14.54f;
                    Block(x,-16.37f,9.31f,5.23f,-.32f,3.07f,0x998a79,34);
                    Block(x,-16.37f,9.28f,5.22f,3.07f,16.33f,wall);
                    Block(x,-16.37f,9.55f,5.63f,16.33f,16.74f,cap);
                    Hip(x,-16.37f,9.69f,5.68f,16.74f,1.74f,roof);
                    var corner=Side(x+s*4.66f,-16.46f,s*Pi/2);
                    corner.Lights(0,0,1.47f,4.22f,7.65f,13*s,cap,Wood,true);
                    corner.Lights(0,0,1.53f,9.53f,13.09f,13*s,cap,Wood,true);
                    corner.Roundel(0,-.133f,14.61f,.35f,Patina,Foil);
                    for(int j=0;j<3;j++){
                        float u=x+(j-1)*2.75f;
                        Lights(u,-18.98f,1.27f,1.16f,2.42f,8*s+j,Sill,Wood);
                        Lights(u,-18.98f,1.41f,4.22f,7.65f,8*s+j,cap,Wood,true);
                        Lights(u,-18.98f,1.43f,9.53f,13.09f,8*s+j,cap,Wood,true);
                        Roundel(u,-19.11f,14.61f,.35f,Patina,Foil);
                        if(!far){
                            Jewel(u,14.61f,-19.16f,.212f,.21f,.09f,cap);
                            for(int k=-1;k<=1;k+=2){
                                Block(u+k*.952f,-19.04f,.155f,.192f,9.04f,13.66f,cap);
                                Block(u+k*.952f,-19.06f,.267f,.237f,13.66f,13.89f,Marble);
                            }
                        }
                    }
                    Block(x,-19.01f,9.41f,.39f,3.03f,3.34f,cap);
                    Block(x,-19.03f,9.41f,.45f,8.54f,8.87f,cap);
                    Block(x,-19.05f,9.41f,.47f,15.64f,15.93f,cap);
                    Lights(s*20.73f,-13.97f,1.52f,3.69f,7.6f,17*s,cap,Wood,true);
                    Lights(s*20.73f,-13.97f,1.53f,9.51f,13.36f,17*s,cap,Wood,true);
                    for(int j=-1;j<=1;j++)Stack(s*14.31f,3.73f+12.44f*j,16.39f,20.87f,0xa4846c,1.25f);
                    Lamp(s*10.92f,-24.83f,0,4.87f,3);
                }
                Block(0,-17.23f,20.08f,7.98f,0,16.88f,wall);
                Block(0,-22.57f,19.89f,3.11f,-.14f,1.61f,0xa5937d,34);
                Flight(0,-26.68f,19.88f,2.57f,1.61f,9);
                for(int j=-2;j<=2;j++){
                    float u=j*3.53f;
                    if(Math.Abs(j)==2)Lights(u,-21.22f,2.04f,2.32f,5.79f,j,cap,Wood,true);
                    else Door(u,-21.22f,2.37f,1.61f,5.44f,Wood,cap,false);
                    Lights(u,-21.22f,2.2f,8.17f,13.46f,j,cap,Wood,true);
                    if(!far){
                        Block(u,-21.32f,2.03f,.27f,6.29f,7.01f,0xb18f70);
                        for(int i=-1;i<=1;i++)
                            Jewel(u+i*.62f,6.63f,-21.47f,.23f,.18f,.097f,cap);
                    }
                }
                for(int j=0;j<6;j++)Column((j-2.5f)*3.53f,-23.11f,1.61f,15.85f,.837f,2,0xdeb994);
                Block(0,-22.21f,20.52f,4.35f,15.85f,16.53f,cap);
                Block(0,-22.18f,20.32f,4.18f,16.53f,18.08f,0xb58e67);
                Block(0,-22.29f,20.87f,4.44f,18.08f,18.51f,cap);
                for(int j=-4;j<=4;j++){
                    Shield(2.24f*j,-24.38f,17.36f,.46f,j%3==0?0x345675:0x894037);
                    if(!far && j!=4){
                        for(int s=-1;s<=1;s+=2){
                            Jewel(2.24f*j+1.12f+s*.202f,17.37f,-24.34f,.181f,.32f,.106f,cap);
                        }
                    }
                }
                Pediment(-24.14f,21.23f,18.81f,3.38f,6.62f,0xb19873,cap);
                DietRelief();
                // The lantern over the central stairs has a separate lead apron.
                Block(0,2.25f,12.61f,15.31f,17.49f,19.82f,0x66726b,42);
                Loft(Rect(12.84f,15.54f,19.82f,0,2.25f),Rect(8.21f,10.75f,20.91f,0,2.25f),0x879da1,41);
                if(!far)for(int j=-3;j<=3;j++)
                    Beam(V(j*1.28f,20.94f,-3.13f),V(j*1.28f,20.94f,7.63f),.062f,Iron);
            }

            void BankWindow(float x,float f,int i,bool portal=false){
                const int trim=0xcabda8;
                if(portal)Door(x,f,2.68f,1.18f,4.72f,0x4c392e,trim,true);
                else{
                    Lights(x,f,1.84f,2.02f,4.93f,i,trim,Shadow);
                    Arch(x,f,4.93f,.92f,.24f,trim);
                }
                Lights(x,f,1.96f,8.42f,11.31f,i,Marble,Shadow);
                Arch(x,f,11.31f,.98f,.264f,Marble);
                if(!far){
                    for(int k=-1;k<=1;k+=2){
                        Block(x+1.294f*k,f-.14f,.187f,.32f,8.03f,11.26f,Sill);
                        Block(x+1.294f*k,f-.17f,.36f,.41f,11.26f,11.43f,Stucco);
                    }
                    Panel(x,f-.109f,1.51f,.41f,1.1f,Iron);
                    for(int j=-3;j<=3;j++)Panel(x+.19f*j,f-.141f,.043f,.41f,1.1f,Sill);
                }
            }
            public void Bank(){
                const int stone=0xcfc5b1,roof=0x51635e;
                // Bohnstedt's main bank and the ceremonial forecourt only.
                // The later office tower to the west is a separate parcel.
                Wing(0,9.14f,44.56f,26.94f,14.99f,3.07f,2,stone,roof,true,3.58f,type:Elevation.Bank);
                Block(0,-4.24f,44.53f,.58f,.01f,7.08f,0xb2a592,34);
                Block(0,-4.24f,44.51f,.58f,7.08f,14.59f,stone);
                Block(0,-4.35f,44.87f,.81f,6.89f,7.34f,Marble);
                Block(0,-4.36f,44.96f,.47f,7.79f,8.05f,Sill);
                Block(0,-4.4f,44.79f,.49f,13.51f,13.79f,Marble);
                for(int s=-1;s<=1;s+=2){
                    // The projecting end pavilions have dressed stone quoins.
                    float x=s*18.38f;
                    Block(x,-3.32f,7.84f,9.41f,-.34f,7.22f,0xb4a590,34);
                    Block(x,-3.32f,7.8f,9.4f,7.22f,15.22f,stone);
                    Block(x,-3.32f,8.23f,9.88f,15.22f,15.64f,Marble);
                    Hip(x,-3.32f,8.3f,9.94f,15.64f,2.68f,roof);
                    for(int k=-1;k<=1;k+=2){
                        BankWindow(x+1.62f*k,-8.03f,5*s+k);
                        Block(x+3.584f*k,-8.13f,.59f,.37f,7.19f,14.55f,0xc2b6a1,34);
                        Block(x+3.584f*k,-8.14f,.8f,.43f,14.55f,14.89f,Marble);
                    }
                    Block(x,-8.17f,7.92f,.49f,6.87f,7.36f,Marble);
                    Block(x,-8.14f,7.93f,.38f,7.78f,8.05f,Sill);
                    Block(x,-8.18f,7.93f,.37f,13.52f,13.79f,Marble);
                    for(int j=1;j<=4;j++)BankWindow(s*3.18f*j,-4.531f,s*j);
                    Stack(s*13.06f,9.38f,16.2f,19.8f,0x897967,1.33f);
                    Stack(s*16.99f,15.37f,15.62f,18.23f,0x897967,1.03f);
                    if(!far)for(int j=0;j<12;j++){
                        float u=s*(j+.5f)*1.16f;
                        Block(u,-4.54f,.27f,.51f,14.19f,14.71f,Marble);
                    }
                }
                // Upper central cartouche, front portico and stepped approach.
                BankWindow(0,-4.531f,0,true);
                for(int s=-1;s<=1;s+=2){
                    Block(s*1.89f,-5.34f,.73f,1.74f,.34f,6.38f,0xb7a88f,34);
                    Block(s*1.89f,-5.34f,.94f,1.92f,6.38f,6.79f,Marble);
                    Lamp(s*3.22f,-7.46f,.11f,4.3f);
                }
                Block(0,-5.33f,5.01f,2.09f,6.79f,7.18f,Marble);
                Parapet(-6.13f,4.52f,7.18f,.93f,3,Sill);
                Flight(0,-7.71f,4.88f,3.2f,1.07f,6,.11f);
                Roundel(0,-4.65f,13.83f,.77f,0x9c8f77,Marble);
                Shield(0,-4.73f,13.88f,.407f,0x7d5944);
                Block(0,9.68f,12.68f,9.44f,16.61f,18.79f,0x849591,42);
                Loft(Rect(12.88f,9.66f,18.79f,0,9.68f),Rect(10.89f,7.67f,19.52f,0,9.68f),0x879ca1,41);
                if(!far)for(int j=-4;j<=4;j++)Beam(V(1.24f*j,19.53f,5.85f),V(1.24f*j,19.53f,13.51f),.061f,Iron);
                Block(0,-12.64f,47.34f,21.97f,-.32f,.11f,0xb2a99f,34);
                for(int i=0;i<4;i++)
                    Block(0,-18.22f,10.11f-.81f*i,8.22f-.79f*i,.11f+.151f*i,.261f+.151f*i,0x968980,34);
                Block(0,-18.22f,3.56f,3.17f,.714f,1.07f,0x695951,34);
                Loft(Rect(3.1f,2.78f,1.07f,0,-18.22f),Rect(2.67f,2.46f,3.3f,0,-18.22f),0x75645a,34);
                Block(0,-18.22f,2.81f,2.64f,3.3f,3.53f,0x554c45,34);
                Block(0,-17.89f,1.42f,1.07f,3.53f,4.71f,Bronze,0);
                Block(0,-17.44f,1.36f,.31f,4.71f,5.74f,Bronze,0);
                BronzeFigure(0,-18.24f,3.53f,3.29f,3);
                for(int s=-1;s<=1;s+=2){
                    Lamp(s*6.61f,-18.51f,.11f,5.77f,3);
                    for(int j=0;j<2;j++){
                        float x=s*(13.2f+7.25f*j);
                        Drum(far?5:9,.27f,.18f,.11f,5.83f,0x6b5646,0,x,-15.3f);
                        if(far){
                            Jewel(x,7.29f,-15.3f,2.54f,5.41f,2.39f,0x66794d);
                            continue;
                        }
                        for(int k=0;k<3;k++){
                            Jewel(x+s*(k==1?.66f:-.17f),5.21f+k*2.19f,-15.29f,2.39f-k*.32f,3.11f,2.44f-k*.39f,
                                  k==0?0x54664b:k==1?0x66794d:0x788c57);
                        }
                    }
                }
            }

            void MerchantWindows(float x,float z,int i,bool entrance){
                if(entrance){
                    Door(x,z,1.59f,.33f,3.31f,0x4e453b,Marble);
                    Block(x,z-.094f,2.14f,.245f,3.66f,3.88f,Sill);
                }else{
                    Lights(x,z,1.47f,.87f,3.29f,i,Marble,0x65574a);
                    if(!far)Panel(x,z-.086f,1.47f,1.62f,1.684f,Marble);
                }
                Lights(x,z,1.39f,4.77f,7.43f,i,Marble,0x65574a,true);
                if(!far){
                    Panel(x,z-.09f,1.39f,5.59f,5.66f,Marble);
                    for(int k=-1;k<=1;k+=2)
                        Panel(x+k*.332f,z-.087f,.038f,4.77f,7.43f,Sill);
                    Parapet(z-.225f,1.74f,4.58f,.759f,1,Marble,x);
                }
            }
            public void Sederholm(){
                const int wash=0xa5b1b6,slate=0x444e51;
                Block(0,0,18.41f,11.91f,-.26f,.31f,Plinth,34);
                Block(0,0,18.23f,11.81f,.31f,8.54f,wash);
                Block(0,0,18.66f,12.19f,4.09f,4.26f,Marble);
                Block(0,0,18.51f,12.11f,8.23f,8.38f,Marble);
                Block(0,0,18.83f,12.4f,8.54f,8.81f,Stucco);
                var rear=Side(0,5.905f,Pi);
                rear.Street(0,-.059f,17.93f,.33f,8.21f,7,2,wash,Elevation.Service);
                for(int j=-3;j<=3;j++)MerchantWindows(j*2.504f,-5.905f,j,j==0);
                Flight(0,-6.578f,2.47f,.68f,.33f,2);
                for(int k=-1;k<=1;k+=2){
                    var side=Side(9.115f*k,0,k*Pi/2);
                    for(int j=0;j<4;j++)side.MerchantWindows((j-1.5f)*2.68f,0,j,false);
                    for(int i=0;i<2;i++){
                        float x=k*(i==0?8.81f:3.73f);
                        Block(x,-5.994f,.449f,.245f,.31f,8.49f,0xdcded8);
                        Block(x,-6.011f,.58f,.31f,7.96f,8.21f,Marble);
                        Block(x,-6.006f,.62f,.31f,.33f,.65f,Marble);
                    }
                }
                // The lower metal pitch is appreciably steeper than the upper.
                Loft(Rect(18.93f,12.51f,8.81f),Rect(16.43f,9.74f,11.63f),slate,42,false);
                Hip(0,0,16.49f,9.81f,11.63f,2.47f,0x4d5559,.38f);
                Block(0,-5.35f,7.92f,1.39f,8.74f,9.26f,wash);
                Pediment(-6.11f,8.24f,9.36f,2.32f,2.68f,wash);
                Roundel(0,-6.198f,10.25f,.501f,Marble,Sill);
                Shield(0,-6.269f,10.28f,.314f,0x7b898c);
                for(int k=-1;k<=1;k+=2){
                    Stack(k*4.79f,.11f,12.3f,15.5f,0x676966,1.19f);
                    if(far)continue;
                    for(int i=0;i<2;i++){
                        float x=k*(5.16f+i*2.07f);
                        Block(x,-5.34f,1.21f,1.03f,9.21f,10.28f,slate,42);
                        Hip(x,-5.34f,1.36f,1.17f,10.28f,.47f,slate);
                        Pane(x,-5.919f,.79f,9.38f,10.16f,21+i,Marble);
                    }
                    // Traditional downpipes and wall lanterns.
                    Beam(V(k*8.56f,.24f,-6.18f),V(k*8.56f,8.61f,-6.18f),.072f,Iron,42);
                    Beam(V(k*1.25f,3.03f,-5.91f),V(k*1.25f,3.03f,-6.455f),.032f,Iron);
                    Drum(5,.109f,.149f,2.62f,3.03f,Amber,5,k*1.25f,-6.444f);
                    Drum(5,.172f,.041f,3.03f,3.18f,Iron,41,k*1.25f,-6.444f);
                }
            }

            void HarbourArms(float z,float y){
                // Crown, gold boat and the white waves of Helsinki's city arms.
                Quad(V(-.81f,y+.66f,z),V(.81f,y+.66f,z),V(.67f,y-.57f,z),V(-.67f,y-.57f,z),0x265984);
                Triangle(V(-.67f,y-.57f,z),V(.67f,y-.57f,z),V(0,y-.94f,z),0x265984,0);
                Quad(V(-.641f,y+.11f,z-.023f),V(.641f,y+.11f,z-.023f),
                     V(.372f,y-.154f,z-.023f),V(-.372f,y-.154f,z-.023f),Foil,39);
                Block(0,z-.035f,.68f,.081f,y+.267f,y+.376f,Foil,39);
                for(int i=-1;i<=1;i++)Jewel(i*.254f,y+.445f,z-.062f,.08f,.122f,.081f,Foil,39);
                if(far)return;
                for(int i=0;i<6;i++)Beam(V(i*.2f-.6f,y-.38f+.069f*(i%2),z-.048f),
                                          V(i*.2f-.4f,y-.38f+.069f*((i+1)%2),z-.048f),.039f,Marble,0,4);
                for(int k=-1;k<=1;k+=2){
                    Beam(V(.811f*k,y+.644f,z-.045f),V(.67f*k,y-.57f,z-.045f),.048f,Sill,0);
                    Beam(V(.67f*k,y-.57f,z-.045f),V(0,y-.94f,z-.045f),.048f,Sill,0);
                    for(int j=0;j<5;j++)
                        Jewel((1.17f+j*.254f)*k,y-.49f+.117f*j,z-.021f,.223f,.136f,.106f,Sill);
                }
            }
            public void CityHall(){
                const int blue=0xa4b9c8,pale=0xb1bec6,roof=0x586763;
                // Former Seurahuone on the waterfront, with lower, narrower
                // side ranges around the more recent council chamber.
                Wing(0,-28.04f,70.99f,15.73f,14.32f,2.85f,3,blue,roof,true,3.34f,type:Elevation.CityHall);
                for(int s=-1;s<=1;s+=2){
                    var flank=Side(s*30.29f,-2.03f,s*Pi/2);
                    flank.Wing(0,0,39.49f,9.88f,10.93f,2.37f,3,pale,0x556562,type:Elevation.CityHall);
                    for(int i=0;i<4;i++)Stack(s*(11.36f+6.51f*i),-28.1f,15.53f,18.31f,blue,.9f);
                    for(int i=0;i<3;i++)Stack(s*30.26f,10.43f*i-11.49f,12.31f,14.17f,pale,.74f);
                }
                Wing(-17.49f,23.23f,35.25f,15.56f,10.14f,2.9f,2,0xc4bdac,roof);
                Wing(4.19f,26.08f,17.87f,21.92f,9.64f,2.71f,2,0xc5b9a5,roof);
                Wing(30.15f,17.53f,9.76f,5.53f,9.61f,1.77f,2,pale,roof);
                Block(0,-1.99f,50.9f,38.92f,-.31f,5.56f,0xa3aaac,43);
                Block(0,-1.99f,51.16f,39.21f,5.56f,5.89f,0x656e70,42);
                Block(-1.09f,-6.29f,29.97f,22.54f,5.89f,9.76f,0x9ea7a6,43);
                Block(-1.09f,-6.29f,30.31f,22.97f,9.76f,10.19f,0x485657,42);
                Loft(Rect(23.8f,15.9f,10.19f,-1.09f,-6.29f),Rect(19.51f,11.91f,11.66f,-1.09f,-6.29f),0x8da3a6,41);
                if(!far)for(int j=-6;j<=6;j++){
                    Beam(V(j*1.47f-1.09f,11.69f,-12.24f),V(j*1.47f-1.09f,11.69f,-.34f),.066f,Iron);
                }
                // Two projecting end bays with corner pilasters. Ornamental
                // hoods and the balcony distinguish the piano nobile.
                for(int s=-1;s<=1;s+=2){
                    Block(s*30.67f,-36,9.56f,.42f,.46f,13.93f,blue);
                    for(int j=0;j<8;j++){
                        float x=s*(j>=5?27.86f+(j-5)*2.798f:11.98f+j*2.929f);
                        float f=j>=5?-36.21f:-35.905f;
                        Lights(x,f,1.34f,1.23f,3.34f,s*(j+5),Marble,Stucco);
                        Lights(x,f,1.55f,5.69f,8.86f,s*(j+5),Stucco,Stucco,true);
                        Lights(x,f,1.46f,10.79f,12.57f,s*(j+5),Stucco,Stucco);
                        if(!far && j>=5)Roundel(x,f-.12f,9.85f,.232f,Marble,Sill);
                    }
                    for(int i=0;i<2;i++){
                        float x=s*(i==0?26.34f:34.96f);
                        Block(x,-36.26f,.681f,.44f,4.54f,13.64f,Stucco);
                        Block(x,-36.29f,.94f,.49f,13.31f,13.66f,Marble);
                        Block(x,-36.31f,.94f,.49f,4.54f,4.98f,Marble);
                    }
                    Flag(s*17.64f,-36.81f,0,16.01f,2.81f);
                    Drum(8,.189f,.143f,0,1.11f,Iron,41,s*17.64f,-36.81f);
                    Lamp(s*10.83f,-37.07f,0,4.09f);
                }
                Block(0,-36.09f,71.12f,.531f,4.41f,4.69f,Stucco);
                Block(0,-36.04f,71.14f,.45f,10.09f,10.28f,Marble);
                Block(0,-36.13f,71.22f,.621f,13.46f,13.71f,Stucco);
                for(int j=-2;j<=2;j++){
                    float x=j*3.57f;
                    if(Math.Abs(j)<2)Door(x,-35.905f,2.39f,.68f,3.64f,Iron,Marble);
                    else Lights(x,-35.905f,1.89f,1.08f,3.49f,j);
                    Lights(x,-35.905f,1.85f,5.22f,8.66f,j,Stucco,Stucco);
                    Arch(x,-35.905f,8.66f,.925f,.201f,Marble);
                    Lights(x,-35.905f,1.68f,10.97f,12.71f,j,Stucco,Stucco);
                }
                Flight(0,-37.871f,12.27f,1.964f,.68f,4);
                for(int j=0;j<6;j++){
                    float x=(j-2.5f)*3.57f;
                    Block(x,-36.32f,1.21f,1.29f,0,4.18f,0xccd5d7,34);
                    Column(x,-36.72f,4.74f,13.22f,.532f,1);
                }
                Block(0,-36.72f,19.55f,1.91f,4.18f,4.74f,Stucco);
                Parapet(-37.48f,18.67f,4.74f,.97f,10);
                Block(0,-36.31f,19.92f,2.34f,13.22f,14.13f,Marble);
                Pediment(-37.52f,20.48f,14.41f,3.4f,6.47f,blue);
                HarbourArms(-37.62f,15.86f);
                Flag(0,-32.49f,16.78f,23.5f,3.21f);
            }

            void PalaceGate(){
                for(int s=-1;s<=1;s+=2){
                    // Tall gate piers and gilt lantern finials.
                    for(int i=0;i<3;i++){
                        float x=s*(3.51f+i*6.23f);
                        Block(x,-35.36f,1.08f,1.06f,.05f,.51f,Plinth,34);
                        Block(x,-35.36f,.79f,.81f,.51f,3.44f,0xead7af,34);
                        Block(x,-35.36f,1.02f,1.09f,3.44f,3.69f,Stucco);
                        Drum(7,.317f,.286f,3.69f,3.93f,Iron,41,x,-35.36f);
                        Jewel(x,4.18f,-35.36f,.278f,.318f,.278f,Amber,5);
                        Drum(7,.31f,.062f,4.44f,4.68f,Iron,41,x,-35.36f);
                    }
                    Block(s*9.72f,-35.36f,12.33f,.61f,.061f,.447f,Sill,34);
                    for(int j=0;j<3;j++){
                        float y=.59f+j*1.04f;
                        Block(s*9.76f,-35.34f,12.26f,.115f,y,y+.08f,Iron,41);
                        Block(s*1.72f,-35.33f,3.36f,.126f,y-.06f,y+.02f,Iron,41);
                    }
                    int count=far?21:67;
                    for(int i=0;i<count;i++){
                        float x=s*(.078f+i*15.49f/count);
                        float y=2.93f+(Math.Abs(x)<3.5f?.44f*(1-Math.Abs(x)/3.5f):0);
                        Block(x,-35.34f,far?.082f:.038f,.067f,Math.Abs(x)<3.54f?.26f:.441f,y,Iron,41);
                        if(!far && i%2==0)
                            Drum(4,.074f,.013f,y,y+.163f,Foil,39,x,-35.34f);
                    }
                    for(int j=0;j<2;j++)Roundel(s*(6.61f+6.22f*j),-35.451f,1.65f,.387f,Iron,Foil);
                    // A pair of recessed blue sentry boxes flank the forecourt.
                    float u=s*13.62f;
                    Block(u,-30.35f,1.42f,1.34f,.11f,2.71f,0x405d73,42);
                    Panel(u,-31.06f,.961f,.22f,2.36f,Shadow);
                    Block(u,-30.35f,1.55f,1.49f,2.71f,2.88f,Marble);
                    Hip(u,-30.35f,1.62f,1.61f,2.88f,.51f,Iron);
                    Shield(u,-31.12f,2.55f,.143f,0x9b4833);
                }
            }
            public void Palace(){
                const int yellow=0xe6cb91,roof=0x58645d,green=0x385854;
                // The main house runs behind an open court, with two much
                // lower street wings. A second hollow court opens to the sky.
                Block(0,-25.11f,48.44f,21.91f,-.35f,.11f,0xa29b91,34);
                Wing(0,-7.85f,48.74f,15.46f,14.68f,3.21f,3,yellow,roof,true,type:Elevation.Palace);
                Wing(-.1f,25.35f,49.99f,19.64f,16.03f,3.41f,3,0xddc28e,0x4e5d58,type:Elevation.Palace);
                for(int k=-1;k<=1;k+=2){
                    var inner=Side(k*18.24f,7.68f,k*Pi/2);
                    inner.Wing(0,0,16.77f,12.2f,13.27f,3.24f,3,0xe6c88a,roof,type:Elevation.Palace);
                    var wing=Side(k*20.62f,-25.57f,0);
                    wing.Wing(0,0,7.81f,20.48f,8.53f,2.17f,2,yellow,roof,true,type:Elevation.Palace);
                    wing.Block(0,-10.36f,7.83f,.33f,4.17f,4.39f,Marble);
                    for(int i=-1;i<=1;i++){
                        wing.Lights(i*2.51f,-10.24f,1.14f,1.22f,3.29f,i,Stucco,green);
                        wing.Lights(i*2.51f,-10.24f,1.23f,5.25f,7.32f,i,Stucco,green,true);
                    }
                    for(int i=0;i<2;i++){
                        wing.Stack(0,i*9.27f-4.77f,9.51f,11.38f,0xb09674,.83f);
                        Stack(k*(6.51f+i*11.26f),-7.51f,16.52f,19.29f,0xc6b288,.93f);
                        Stack(k*(8.14f+i*9.06f),25.16f,17.33f,20.42f,0xbca67e);
                    }
                    for(int j=0;j<5;j++){
                        float x=k*(8.32f+j*3.37f);
                        Lights(x,-15.58f,1.44f,1.11f,3.45f,k*(j+3),Marble,green);
                        Lights(x,-15.58f,1.57f,5.87f,8.92f,k*(j+3),Stucco,green,true);
                        Lights(x,-15.58f,1.49f,10.84f,12.79f,k*(j+3),Marble,green);
                    }
                    Lamp(k*7.29f,-20.15f,.11f,4.94f,3);
                    if(!far)for(int j=0;j<3;j++){
                        float x=k*(7.69f+3.29f*j);
                        Drum(8,.36f,.493f,.11f,.78f,0x706a5e,34,x,-17.96f);
                        Drum(6,.061f,.054f,.78f,1.44f,Wood,0,x,-17.96f);
                        Jewel(x,1.74f,-17.96f,.537f,.727f,.537f,0x456044);
                    }
                }
                Block(0,-15.69f,48.93f,.337f,4.58f,4.86f,Stucco);
                Block(0,-15.67f,48.92f,.303f,10.02f,10.18f,Marble);
                Block(0,-15.69f,48.98f,.359f,13.58f,13.83f,Marble);
                Block(0,-15.91f,13.62f,1.09f,.12f,14.8f,yellow);
                Block(0,-16.05f,13.94f,1.51f,14.8f,15.12f,Marble);
                for(int j=-1;j<=1;j++){
                    float x=j*3.51f;
                    Door(x,-16.455f,2.01f,.87f,3.27f,green,Marble,true);
                    Lights(x,-16.455f,1.891f,5.38f,8.99f,j,Stucco,green,true);
                    Lights(x,-16.455f,1.67f,10.82f,12.74f,j,Marble,green);
                }
                Flight(0,-19.45f,12.45f,3.01f,.76f,5,.11f);
                for(int i=0;i<4;i++){
                    float x=(i-1.5f)*3.51f;
                    Column(x,-18.03f,.49f,4.63f,.389f,0);
                    Block(x,-16.51f,.888f,.39f,5.03f,13.88f,Stucco);
                    Block(x,-16.61f,1.16f,.52f,13.41f,13.91f,Marble);
                }
                Block(0,-17.36f,12.44f,2.54f,4.63f,5.04f,Stucco);
                Block(0,-18.55f,12.22f,.13f,6.01f,6.1f,Iron,41);
                Block(0,-18.55f,12.22f,.127f,5.17f,5.24f,Iron,41);
                for(int j=-18;j<=18;j++)
                    Block(j/3f,-18.553f,.049f,.067f,5.04f,6.04f,Iron,41);
                Shield(0,-18.65f,5.72f,.46f,0x934331);
                Block(0,-16.31f,13.85f,1.22f,13.91f,14.33f,Stucco);
                Flag(0,-9.02f,17.18f,25.5f,3.97f);
                // Shallow glazed atrium roof over the rear reception wing.
                Block(0,24.25f,11.01f,9.62f,18.24f,19.92f,0x697570,42);
                Dome(0,24.25f,19.92f,4.42f,1.59f,0x809899,12);
                PalaceGate();
            }
        }
    }
}
