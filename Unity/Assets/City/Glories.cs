using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // The 120-by-four module storey is the setting-out grid of the
        // concrete tube. The independent sun screen stands outside the tube.
        sealed class GloriesFacade : Form {
            const int Bays=120,Floors=30,Rows=Floors*4;
            const float Step=.925f,Base=.56f,Spring=Base+Rows*Step,Peak=144.44f;
            const int SteelBlue=0x657a85,Aluminium=0xb4c2c7,Recess=0x394951,Stone=0x97968f;
            readonly Batch clear;
            readonly bool near;
            static readonly Vector3 Up=Vector3.up;
            // The original cladding grades from earth colours to blue greys.
            // These are representative swatches, not surveyed paint codes.
            static readonly int[] Enamel={
                0x763c3c,0x8c4037,0xb14737,0xca5735,0xdb683f,0xd34836,0xb73b38,
                0x983e41,0x9b5651,0xa36b58,0xa6826c,0x977775,0x827884,
                0x486974,0x3b7980,0x347586,0x2a6988,0x30568a,0x325182,
                0x436d99,0x517fa6,0x7197b6,0x86a8b6,0x95acb4,0xa8b9ba,0xb8c6c9
            };
            static readonly bool[] Openings=SetOut();
            public GloriesFacade(Batch b,Vector3 at,float angle,Batch glazing,bool distant):base(b,at,angle){
                clear=glazing;near=!distant;
            }
            static float Sample(int j,int row,int channel){
                unchecked {
                    uint v=(uint)(j*134507+row*3671+channel*398821);
                    v=(v^(v>>16))*0x7feb352du;
                    v=(v^(v>>15))*0x846ca68bu;
                    return ((v^(v>>16))&65535)/65535f;
                }
            }
            static bool Portal(int j,int row){
                return row<7 && ((j>=25 && j<35) || (j>=87 && j<93));
            }
            static bool[] SetOut(){
                // Rank short groups as well as individual square openings.
                // More apertures face north. Keep the floor edge and lobby
                // clear. The exact as-built distribution is not published.
                var order=new long[Rows*Bays];
                var open=new bool[order.Length];
                for(int row=0;row<Rows;row++)for(int j=0;j<Bays;j++){
                    float north=Mathf.Sin(-2*Mathf.PI*j/Bays-Mathf.PI*.25f);
                    float rank=.54f*Sample(j,row,1)+.21f*Sample(j/2,row/2,2)+
                        .14f*Sample(j,(row+1)/3,3)-.069f*north;
                    if(row%4==0)rank+=.24f;
                    if(row==0 || Portal(j,row))rank=2;
                    int i=row*Bays+j;
                    order[i]=((long)(rank*1000000)<<16)+(uint)i;
                }
                Array.Sort(order);
                for(int i=0;i<4400;i++)open[(int)(order[i]&65535)]=true;
                return open;
            }
            static int Panel(int j,int row){
                float a=2*Mathf.PI*j/Bays;
                float h=(row+.5f)/Rows;
                // Large overlapping fields break the colour boundary in
                // elevation. Local variation follows the individual sheets.
                float t=h+.088f*Mathf.Sin(3*a+5*h)+.063f*Mathf.Cos(5*a-4*h)
                    +.108f*(Sample(j/3,row/4,4)-.5f)+.114f*(Sample(j,row,5)-.5f);
                float f=t<.29f?3+7*t:t<.63f?5+(t-.29f)*39:18+(t-.63f)*16;
                if(Sample(j,row,6)<.115f)f=10+11*Sample(j,row,7);
                return Enamel[Mathf.Clamp(Mathf.RoundToInt(f+4.5f*(Sample(j,row,8)-.5f)),0,25)];
            }
            static Vector3 Point(float bay,float h,float gap=0){
                float t=Mathf.Clamp01((h-69.8f)/(Peak-69.8f));
                float scale=Mathf.Sqrt(Mathf.Max(0,1-t*t));
                float a=-2*Mathf.PI*bay/Bays;
                return V((19.7f*scale+gap)*Mathf.Cos(a),h,(16.62f*scale+gap)*Mathf.Sin(a));
            }
            static Vector3 At(Vector3 p,float h){p.y=h;return p;}
            void GlassPanel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour){
                if(clear!=null && near)clear.Face(World(a),World(b),World(c),World(d),colour,18);
                else Quad(a,b,c,d,colour,18);
            }
            void Windows(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float u,float v,float cols,float rows){
                m.Face(World(a),World(b),World(c),World(d),0x375668,3,
                    1.65f*cols,3.9f*rows,v*3.9f,u*1.65f);
            }
            void Shell(){
                for(int row=0;row<Rows;row++){
                    float low=Base+row*Step,high=Base+(row+1)*Step;
                    for(int j=0;j<Bays;j++){
                        if(Portal(j,row))continue;
                        var a=Point(j,low,-.94f);var b=Point(j+1,low,-.94f);
                        var c=Point(j+1,high,-.94f);var d=Point(j,high,-.94f);
                        if(!Openings[row*Bays+j]){
                            bool lamp=Sample(j/2,row,9)<.49f && row>1;
                            Quad(a,b,c,d,Panel(j,row),lamp?5:41);
                            continue;
                        }
                        // Recess four splayed reveals into the concrete tube.
                        var e=Point(j+.061f,low+.063f,-1.245f);var f=Point(j+.939f,low+.063f,-1.245f);
                        var g=Point(j+.939f,high-.063f,-1.245f);var h=Point(j+.061f,high-.063f,-1.245f);
                        Quad(a,b,f,e,Aluminium,41);Quad(b,c,g,f,SteelBlue,41);
                        Quad(c,d,h,g,Recess,41);Quad(d,a,e,h,SteelBlue,41);
                        Windows(e,f,g,h,j+.06f,row*.25f+.016f,.88f,.218f);
                    }
                }
            }
            void DistantShell(){
                for(int i=0;i<Floors;i++){
                    float y=Base+i*Step*4,top=y+Step*4;
                    for(int j=0;j<Bays;j+=3){
                        if(Portal(j+1,i*4))continue;
                        bool window=Openings[(4*i+2)*Bays+j+1] || Openings[(4*i+1)*Bays+j];
                        float edge=window?y+1.76f:top;
                        var a=Point(j,y,-.28f);var b=Point(j+3,y,-.28f);
                        var c=Point(j+3,edge,-.28f);var d=Point(j,edge,-.28f);
                        Quad(a,b,c,d,Panel(j,4*i+1),Sample(j,i,9)<.43f?5:41);
                        if(window)Windows(d,c,Point(j+3,top,-.28f),Point(j,top,-.28f),j,i+.48f,3,.52f);
                    }
                }
            }
            void Screen(){
                if(clear==null)return;
                // Adjacent blades sharing a tilt are drawn as one glass face.
                // The steel uprights still divide them on the 120-bay grid.
                for(int i=0;i<Floors;i++){
                    float low=Base+4*i*Step,high=Base+4*(i+1)*Step;
                    for(int j=0;j<Bays;j++){
                        if(i<2 && Portal(j,0))continue;
                        var a=Point(j,low);var b=Point(j,high);
                        var c=Point(j+.052f,high);var d=Point(j+.052f,low);
                        Quad(a,d,c,b,Aluminium,41);
                        Quad(Point(j,low,-.13f),a,b,Point(j,high,-.13f),SteelBlue,41);
                        var u=Point(j+1,low);
                        Quad(a,u,Point(j+1,low+.073f),Point(j,low+.073f),SteelBlue,41);
                        if(j%2!=0)continue;
                        if(i<2 && Portal(j+1,0))continue;
                        float south=.5f+.5f*Mathf.Sin(2*Mathf.PI*j/Bays+Mathf.PI*.25f);
                        float tilt=.054f+.102f*south+.036f*Sample(j,i,11);
                        const int count=13;
                        for(int r=0;r<count;r++){
                            float y=low+(high-low)*r/count+.019f;
                            float top=low+(high-low)*(r+1)/count-.012f;
                            var left=Point(j,y,.012f);var right=Point(j+2,y,.012f);
                            var head=Point(j+2,top,-tilt);var tail=Point(j,top,-tilt);
                            GlassPanel(left,right,head,tail,(r+i)%4==0?0xa1bec4:0x819fab);
                            if(r%3==1)Quad(left,right,right+Up*.023f,left+Up*.023f,0x8b9ea5,41);
                        }
                    }
                }
            }
            void Dome(){
                const float deck=125;
                int n=near?60:30,bands=near?14:8;
                float start=Mathf.Asin((Spring-69.8f)/(Peak-69.8f));
                float Level(int r){
                    float t=Mathf.Lerp(start,Mathf.PI*.5f-.055f,r/(float)bands);
                    return r==0?Spring:69.8f+(Peak-69.8f)*Mathf.Sin(t);
                }
                // Occupied setbacks inside the glass dome, including the
                // observation deck and the offset oval service core.
                for(int k=0;k<n;k++){
                    float u=Bays*k/(float)n,v=Bays*(k+1)/(float)n;
                    Quad(Point(u,Spring),Point(v,Spring),Point(v,Spring,-1.52f),Point(u,Spring,-1.52f),SteelBlue,41);
                }
                if(near)Deck(deck);
                for(int k=0;k<n;k++){
                    float u=Bays*k/(float)n,v=Bays*(k+1)/(float)n;
                    for(int r=0;r<bands;r++){
                        float h=Level(r),y=Level(r+1);
                        var a=Point(u,h);var b=Point(v,h);var c=Point(v,y);var d=Point(u,y);
                        int col=(k+r)%5==0?0x8da6ae:0x839da9;
                        if(!near){
                            if(h<deck)Windows(a,b,c,d,u,30+r,4,1);
                            else Quad(a,b,c,d,col,r==3 && k%4==0?5:18);
                            continue;
                        }
                        if(h<deck){
                            // Slats continue over the occupied rings and
                            // give way to unobstructed glazing above them.
                            int count=Mathf.Max(1,Mathf.RoundToInt((y-h)/.29f));
                            for(int j=0;j<count;j++){
                                float bottom=Mathf.Lerp(h,y,j/(float)count)+.013f;
                                float top=Mathf.Lerp(h,y,(j+1)/(float)count)-.013f;
                                var e=Point(u,bottom,.015f);var f=Point(v,bottom,.015f);
                                GlassPanel(e,f,Point(v,top,-.082f),Point(u,top,-.082f),j%3==0?0xb0c4ca:col);
                                if(j%3==1)Quad(e,f,f+Up*.025f,e+Up*.025f,0x98acb4,41);
                            }
                        }else GlassPanel(a,b,c,d,col);
                        Beam(a,b,.077f,SteelBlue,41,4);
                        if(k%2==0)Beam(a,d,.096f,Aluminium,41,4);
                        if(r<7 && k%4==0){
                            var heel=Point(u,h,-1.07f);
                            Beam(a,heel,.066f,SteelBlue,41,4);
                            Beam(heel,d,.059f,SteelBlue,41,4);
                        }
                    }
                    var x=Point(u,Level(bands));var z=Point(v,Level(bands));
                    m.Tri(World(x),World(z),World(V(0,Peak,0)),0x8ba4b0,18);
                    if(near)Beam(x,z,.075f,Aluminium,41,4);
                }
            }
            void Deck(float deck){
                const int sides=48;
                var cap=new Vector3[sides];
                for(int level=0;level<4;level++){
                    float bottom=Mathf.Lerp(Spring,deck,level*.25f),top=Mathf.Lerp(Spring,deck,(level+1)*.25f);
                    for(int k=0;k<sides;k++){
                        float a=Bays*k/(float)sides,b=Bays*(k+1)/(float)sides;
                        var p=Point(a,bottom,-1.39f);var q=Point(b,bottom,-1.39f);
                        var r=Point(b,top-.37f,-1.39f);var s=Point(a,top-.37f,-1.39f);
                        if(Sample(k,level,12)<.22f)
                            Quad(p,q,r,s,Enamel[21+k%5],41);
                        else Windows(p,q,r,s,k*96f/sides,level+30,96f/sides,1);
                        Beam(p,s,.047f,Aluminium,41,4);
                        var u=Point(a,top,-1.39f);var v=Point(b,top,-1.39f);
                        Quad(s,r,v,u,Aluminium,41);
                        cap[k]=u;
                        if(level==3)m.Tri(World(V(0,deck,0)),World(u),World(v),0x8e9699,41);
                    }
                }
                Drum(32,5.31f,4.73f,deck,134.42f,0x9daaad,41,2.18f,0,.72f);
                Drum(32,4.76f,2.95f,134.42f,137.57f,0xa3b2b9,41,2.18f,0,.72f);
                for(int k=0;k<sides;k++){
                    var p=cap[k];var q=cap[(k+1)%sides];
                    Beam(p,p+Up*1.19f,.039f,Aluminium,41,4);
                    Beam(p+Up*1.19f,q+Up*1.19f,.046f,Aluminium,41,4);
                    Beam(p+Up*.12f,q+Up*.12f,.057f,0xc6e2ee,5,4);
                }
            }
            void BaseCourt(){
                int n=near?120:40;
                float inset=near?-.94f:-.28f;
                for(int j=0;j<n;j++){
                    float a=Bays*j/(float)n,b=Bays*(j+1)/(float)n;
                    var p=Point(a,Base,inset);var q=Point(b,Base,inset);
                    Quad(At(p,-2.3f),At(q,-2.3f),q,p,Recess,41);
                    var outer=Point(a,.093f,3.44f);var end=Point(b,.093f,3.44f);
                    Quad(outer,end,At(q,.093f),At(p,.093f),0x3b737e,16);
                    var e=Point(a,.32f,3.66f);var f=Point(b,.32f,3.66f);
                    Quad(e,f,end,outer,Aluminium,41);
                    var u=Point(a,.32f,4.91f);var v=Point(b,.32f,4.91f);
                    Quad(u,v,f,e,Stone,34);Quad(At(u,-1.59f),At(v,-1.59f),v,u,Stone,34);
                }
                for(int side=-1;side<=1;side+=2){
                    int mid=side<0?30:90,span=side<0?(near?5:6):3;
                    float head=Base+(near?7:8)*Step;
                    float width=side<0?10.84f:6.97f;
                    Box(width,7.58f,-.66f,Base,0x676c70,34,0,side*18.47f);
                    Box(width,.68f,Base,head,0x344551,18,0,side*14.65f);
                    for(int j=mid-span;j<mid+span;j++){
                        var a=Point(j,Base,inset);var b=Point(j+1,Base,inset);
                        GlassPanel(a,b,At(b,head),At(a,head),0x6398a9);
                        if(!near)continue;
                        Beam(a,At(a,head),.067f,Aluminium,41,4);
                        Beam(At(a,3.93f),At(b,3.93f),.069f,SteelBlue,41,4);
                        if(j==mid+span-1)Beam(b,At(b,head),.067f,Aluminium,41,4);
                        if(j>=mid-2 && j<mid+2){
                            var face=V(0,0,side*.086f);
                            var left=a+face;var right=b+face;
                            Beam(left,At(left,3.39f),.045f,Aluminium,41,4);
                            Beam(At(left,3.39f),At(right,3.39f),.069f,Aluminium,41,4);
                            if(j==mid+1)Beam(right,At(right,3.39f),.045f,Aluminium,41,4);
                            var pull=(j%2==0?.128f*left+.872f*right:.872f*left+.128f*right)+face;
                            Beam(At(pull,1.26f),At(pull,2.34f),.027f,Aluminium,41,6);
                            Beam(At(pull,1.33f),At(pull-face,1.33f),.023f,Aluminium,41,5);
                            Beam(At(pull,2.27f),At(pull-face,2.27f),.023f,Aluminium,41,5);
                        }
                        for(int h=0;h<2;h++){
                            float y=h==0?1.62f:1.71f;
                            Beam(At(a,y),At(b,y),.029f,Aluminium,41,4);
                        }
                    }
                    if(near){
                        for(int k=-1;k<=1;k+=2){
                            float x=k*(width*.5f-.17f);
                            Beam(V(x,.61f,side*16.32f),V(x,.61f,side*21.96f),.061f,Aluminium,41,5);
                            Beam(V(x,1.64f,side*16.32f),V(x,1.64f,side*21.96f),.057f,Aluminium,41,5);
                            for(int i=0;i<5;i++)Beam(V(x,Base,side*(16.32f+1.41f*i)),V(x,1.64f,side*(16.32f+1.41f*i)),.044f,Aluminium,41,4);
                        }
                        Box(width,.096f,3.95f,4.07f,0xffdfab,5,0,side*15.84f);
                    }
                }
            }
            public void Build(){
                BaseCourt();
                if(near){Shell();Screen();}else DistantShell();
                Dome();
            }
        }
    }
}
