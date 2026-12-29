using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Shops at Columbus Circle, now Deutsche Bank Center. X follows
        // West 59th Street toward the circle. Z follows the avenue grid.
        // Plan based on OSM 167923911 and its building parts, ODbL 1.0.
        sealed class ColumbusCircle:Form {
            const int Midnight=0x162a40,SlateGlass=0x2a4865,Ice=0x638695,Indigo=0x293f57,
                Bronze=0x907456,Limestone=0xb7ab9e,Alloy=0x8798a4,Black=0x1a232c,
                Mineral=0xa49b94,Pewter=0x404b55,Honey=0xffcf90,Sky=0xd1edff;
            const float Angle=-29*Mathf.Deg2Rad;
            readonly bool close;
            readonly Batch clear;
            static readonly Vector3 Up=Vector3.up;
            internal static readonly SurveyMark Site=new SurveyMark(
                "NYColumbus","Deutsche Bank Center","New York",40.768558662,-73.98305184,121,228.6f,
                53,Skin.Curtain,SlateGlass,0,0,22,new short[]{
                    4424,-852,3112,-3253,3500,-3440,3351,-4169,3294,-4824,3372,-6672,
                    3649,-7711,3920,-8298,4746,-9634,4377,-9919,5172,-10432,4959,-10782,
                    -8039,-3626,-1767,7680,5803,3400,5820,46,4706,-998
                },new int[]{
                    1,2,3,7,8,9,9,10,11,0,13,14,
                    0,15,16,1,3,4,6,7,9,9,11,12,
                    15,0,14,12,4,5,6,9,12,1,13,0,
                    5,6,12,13,1,12,4,12,1
                });
            public ColumbusCircle(Batch b,Vector3 pos,Batch glazing,bool far)
                :base(b,pos+Rotate(V(43,0,0),Angle),Angle){
                close=!far;clear=glazing;
            }
            static Vector3 P(float x,float z){return V(x,0,z);}
            void Glow(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tone,byte light){
                Quad(a,b,c,d,tone,5);
                for(int i=m.V.Count-4;i<m.V.Count;i++)m.SetLamp(i,light);
            }
            void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint){
                if(clear!=null)clear.Face(World(a),World(b),World(c),World(d),tint,18);
            }
            void Band(Vector3 a,Vector3 b,float y,float h,int tint,int kind=0){
                Quad(a+Up*y,b+Up*y,b+Up*h,a+Up*h,tint,kind);
            }
            void Shop(Vector3 a,Vector3 b,float y,float h,int tint,int rows,int kind,int floor,int bay){
                float w=1.65f*Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/1.65f));
                m.Face(World(a+Up*y),World(b+Up*y),World(b+Up*h),World(a+Up*h),
                    tint,kind,w,rows*3.9f,floor*3.9f,bay*1.65f);
            }
            void Frame(Vector3 a,Vector3 b,float y,float h,float dz,int tone){
                var n=Vector3.Cross((b-a).normalized,Up)*dz;
                Band(a+n,b+n,y,h,tone);
                if(!close)return;
                Quad(a+Up*h+n,b+Up*h+n,b+Up*h,a+Up*h,tone);
                Quad(a+Up*y,b+Up*y,b+Up*y+n,a+Up*y+n,tone);
                Band(a,a+n,y,h,tone);
                Band(b+n,b,y,h,tone);
            }

            // Each wall begins at the exposed roof immediately below it.
            // The roof tables omit covered faces and the entrance opening.
            void Step(int top,int[] walls,int[] roof){
                for(int j=0;j<walls.Length;j+=3){
                    var a=Corners[walls[j]];var b=Corners[walls[j+1]];
                    float bottom=walls[j+2]*.01f;
                    if(top==15 && bottom<0 && Mathf.Abs(a.x-b.x)>80)Garage(a,b,bottom,top);
                    else if(top<=45)Frontage(a,b,bottom,top);
                    else Curtain(a,b,bottom,top);
                }
                var lift=Up*top;
                for(int j=0;j<roof.Length;j+=3)
                    m.Tri(World(Corners[roof[j]]+lift),World(Corners[roof[j+1]]+lift),
                        World(Corners[roof[j+2]]+lift),top>=191?Pewter:0x858884);
            }
            void Frontage(Vector3 a,Vector3 b,float bottom,float top){
                var d=b-a;float length=d.magnitude;
                bool avenue=length>1.1f && a.x>-13 && b.x>-13 && d.z<0;
                if(length<.8f){Band(a,b,bottom,top,Limestone);return;}
                if(Mathf.Abs(a.x)<.05f && Mathf.Abs(b.x)<.05f)return;
                int bays=Mathf.Max(1,Mathf.RoundToInt(length/(avenue?6.1f:8.8f)));
                var t=d.normalized;var n=Vector3.Cross(t,Up);
                int key=Mathf.RoundToInt(Mathf.Abs(4*a.z+a.x));
                float wide=length/bays,margin=Mathf.Min(wide*.13f,avenue?.51f:.35f);
                for(int i=0;i<bays;i++){
                    var p=a+d*(i/(float)bays);var q=a+d*((i+1f)/bays);
                    var left=p+t*margin;var right=q-t*margin;
                    int tone=avenue?Limestone:Mineral;
                    if(top<=35){
                        if(bottom<.1f){
                            float baseTop=Mathf.Min(top,6.4f);
                            Band(p,q,bottom,.37f,Pewter);
                            Shop(p,q,.37f,baseTop,0x49616b,1,47,0,key+i*4);
                            if(close && avenue){
                                Frame(left,right,4.48f,5.28f,.14f,Black);
                                Glow(left+n*.16f+Up*4.77f,right+n*.16f+Up*4.77f,
                                    right+n*.16f+Up*4.88f,left+n*.16f+Up*4.88f,
                                    (key+i)%4==0?Sky:Honey,157);
                                Beam((p+q)*.5f+Up*.4f,(p+q)*.5f+Up*4.45f,.07f,Alloy);
                            }
                        }
                        float l=Mathf.Max(bottom,6.4f);
                        if(l<top)Shop(p,q,l,top,0x48616d,Mathf.Max(1,Mathf.RoundToInt((top-l)/4.7f)),47,Mathf.RoundToInt(l/4.7f),key+i*4);
                        Frame(p,left,bottom,top,.23f,tone);
                        if(close && avenue && wide>3.2f){
                            var reveal=p+t*(margin*.39f);
                            Frame(reveal,reveal+t*.097f,bottom,top,.246f,0x8d8177);
                            for(int k=1;k<=8;k++){
                                float course=k*4.05f;
                                if(course<=bottom+.05f || course>=top-.07f)continue;
                                Band(p+n*.255f,left+n*.255f,course,course+.038f,0x645d58);
                                Band(right+n*.255f,q+n*.255f,course,course+.038f,0x645d58);
                            }
                            if(bottom<0 && (i+key)%3!=1){
                                var displayStart=left+n*.064f+t*.22f;
                                var displayEnd=right+n*.064f-t*.22f;
                                for(int k=0;k<4;k++){
                                    var u=displayStart+(displayEnd-displayStart)*(k*.25f)+t*.04f;
                                    var v=displayStart+(displayEnd-displayStart)*((k+1)*.25f)-t*.04f;
                                    int paint=(k+key)%3==0?0xd8e1d6:(key+i)%2==1?0xd49162:0x76b0af;
                                    Glow(u+Up*.64f,v+Up*.64f,v+Up*3.5f,u+Up*3.5f,paint,(byte)(79+12*k));
                                    Band(u+n*.011f,v+n*.011f,1.13f,1.19f,Bronze);
                                    Band(u+n*.011f,v+n*.011f,2.84f,2.91f,Bronze);
                                }
                            }
                        }
                        Frame(right,q,bottom,top,.23f,tone);
                        for(float y=6.4f;y<top;y+=5.6f)if(y>=bottom){
                            float h=Mathf.Min(y+(y>22?1.34f:.67f),top);
                            Frame(left,right,y,h,.11f,tone);
                        }
                        if(close && avenue){
                            for(int r=1;r<4;r++){
                                var pt=left+(right-left)*(r*.25f)+n*.055f;
                                Beam(pt+Up*Mathf.Max(bottom,6.4f),pt+Up*top,.037f,Black,0,4);
                            }
                        }
                    }else{
                        Shop(p,q,bottom,top,0x49616d,Mathf.Max(1,Mathf.RoundToInt((top-bottom)/5.2f)),47,6,key+i*4);
                        Frame(p,p+t*Mathf.Min(.22f,.1f*wide),bottom,top,.16f,Alloy);
                    }
                }
                Frame(a,b,top-(top==35?1.32f:.36f),top+.035f,.36f,top>35?Pewter:Mineral);
                if(top==35 || top==41){
                    var e=a+n*.16f;var f=b+n*.16f;
                    Beam(e+Up*(top+.72f),f+Up*(top+.72f),.058f,Alloy,0,4);
                    Beam(e+Up*top,e+Up*(top+.72f),.052f,Alloy,0,4);
                }
            }
            static readonly Vector3[] Corners={
                P(-78.5f,58),P(-78.5f,48.4f),P(-82.7f,48.4f),P(-82.7f,44.5f),
                P(-88,44.5f),P(-91,-45),P(-89,-45),P(-89,-70.1f),
                P(35.6f,-65.3f),P(35.1f,-70.1f),P(35.1f,-65),P(35.6f,-70.1f),
                P(52.45f,-66.6f),P(43.3f,-65.5f),P(52.6f,-66.3f),P(-95.6f,58.3f),
                P(-8.9f,58),P(-90.9f,44.5f),P(52.4f,-70.1f),P(-91,44.5f),
                P(52.4f,-70.2f),P(-95.6f,-70.4f),P(7.6f,28.6f),P(5.5f,23),
                P(4,18.3f),P(3.1f,14),P(0,13.6f),P(0,-13.4f),
                P(4.3f,-13.4f),P(6.5f,-20.2f),P(9.2f,-26.2f),P(12,-31.4f),
                P(15,-36.2f),P(18.8f,-42),P(22.8f,-46.2f),P(26.3f,-49.8f),
                P(31.5f,-53.6f),P(36.2f,-56.3f),P(41.9f,-59.5f),P(45.1f,-61.3f),
                P(0.8f,15.4f),P(5.1f,27.4f),P(7.15f,28.55f),P(-11.3f,52.4f),
                P(-78.4f,52.4f),P(2.95f,15.4f),P(-78.4f,52.3f),P(-78.4f,48.5f),
                P(-9,57.3f),P(43.3f,-63.55f),P(-90.9f,12.8f),P(31.3f,-58.3f),
                P(20.6f,-50),P(12.3f,-39.7f),P(5.4f,-28.1f),P(1.2f,-16.7f),
                P(21.7f,-48.8f),P(6.8f,-27.4f),P(-90.9f,-13.5f),P(13.4f,-38.6f),
                P(-90.9f,-44.6f),P(-90.8f,-44.8f),P(-88,-44.8f),P(-88,-54.6f),
                P(-88,-67.4f),P(32.1f,-56.9f),P(23.2f,-67.4f),P(34.7f,-67.4f),
                P(34.7f,-64.7f),P(42.45f,-64.9f),P(-78.5f,44.5f),P(-10.8f,52.3f),
                P(-26.6f,19),P(0,13.4f),P(-28.75f,13.4f),P(-20,48.5f),
                P(-27.3f,19),P(8.1f,-54.6f),P(-18.2f,-22.7f),P(-27.3f,-13.5f),
                P(-30,-13.5f),P(-30.01f,-13.35f),P(-21.6f,-18.8f),P(0,-13.35f),
                P(-24.3f,-18.8f),P(-90.8f,-44.6f),P(-88,-44.6f),P(-60.8f,48.5f),
                P(-43.8f,19.6f),P(-60.8f,48.4f),P(-78.4f,48.4f),P(-61.7f,44.5f),
                P(-46.2f,18.2f),P(-43.1f,12.8f),P(-90.8f,44.4f),P(-78.4f,44.4f),
                P(-28.9f,12.8f),P(-31.4f,12.8f),P(-31.5f,13.4f),P(-31.5f,-13.35f),
                P(-70,12.8f),P(-55.1f,-13.5f),P(-36.8f,-44.6f),P(-31.2f,-44.6f),
                P(-28.3f,-48.8f),P(-3.9f,-48.8f),P(-9.7f,-44.6f)
            };
            void Terraces(){
                // Bank
                Step(15,new int[]{
                    15,16,-55,16,22,-55,22,23,-55,23,24,-55,24,25,-55,25,26,-55,
                    27,28,-55,28,29,-55,29,30,-55,30,31,-55,31,32,-55,32,33,-55,
                    33,34,-55,34,35,-55,35,36,-55,36,37,-55,37,38,-55,38,39,-55,
                    39,13,-55,13,14,-55,14,20,-55,20,21,-55,21,15,-55
                },new int[]{
                    0,1,2,2,3,4,5,6,7,8,9,10,9,8,11,12,13,14,
                    15,16,0,17,2,4,13,8,10,2,15,0,8,13,12,2,17,15,
                    18,12,14,15,17,19,5,15,19,11,18,20,15,5,21,9,11,20,
                    21,5,7,21,9,20,9,21,7
                });
                // Gallery
                Step(35,new int[]{
                    0,16,1500,16,22,1500,22,23,1500,23,24,1500,24,25,1500,25,26,1500,
                    27,28,1500,28,29,1500,29,30,1500,30,31,1500,31,32,1500,32,33,1500,
                    33,34,1500,34,35,1500,35,36,1500,36,37,1500,37,38,1500,38,39,1500,
                    39,13,1500,13,10,1500,10,9,1500,9,7,1500,7,6,1500,6,5,1500,
                    5,19,1500,19,3,1500,1,0,1500
                },new int[]{
                    25,26,40,23,41,42,0,43,44,25,40,45,46,47,1,24,25,45,
                    41,24,45,44,1,0,24,41,23,16,43,0,22,23,42,43,16,48,
                    48,22,42,22,48,16,49,38,39,50,19,17,35,51,52,31,53,54,
                    28,55,27,55,28,29,19,50,5,35,52,56,31,54,57,55,29,57,
                    5,50,58,36,51,35,53,31,59,57,29,30,5,58,60,57,30,31,
                    5,60,61,32,59,31,6,5,61,33,59,32,6,61,62,59,33,56,
                    63,6,62,56,33,34,6,63,7,56,34,35,7,63,64,51,36,65,
                    66,7,64,37,65,36,7,66,9,65,37,49,9,66,67,38,49,37,
                    10,9,67,13,49,39,10,67,68,49,13,69,69,10,68,10,69,13
                });
                // Parapet
                Step(41,new int[]{
                    44,43,3500,43,48,3500,48,42,3500,42,41,3500,41,45,3500,45,40,3500,
                    40,26,3500,27,55,3500,55,57,3500,57,54,3500,54,53,3500,53,59,3500,
                    59,56,3500,56,52,3500,52,51,3500,51,65,3500,65,49,3500,49,69,3500,
                    69,68,3500,68,67,3500,67,64,3500,64,62,3500,62,61,3500,61,85,3500,
                    90,44,3500
                },new int[]{
                    71,42,41,41,45,40,72,73,74,74,75,76,43,46,44,72,41,40,
                    73,72,26,74,76,72,46,43,71,26,72,40,71,43,48,41,72,71,
                    42,71,48,55,57,54,53,59,56,68,65,49,49,69,68,68,67,66,
                    54,77,78,79,80,81,82,83,27,53,56,52,65,68,51,52,66,77,
                    82,84,79,83,79,81,66,51,68,27,78,82,83,82,79,51,66,52,
                    78,27,55,77,53,52,78,55,54,77,54,53,61,85,86,86,62,61,
                    87,88,89,89,90,47,47,87,89,91,92,93
                });
                // Beacon
                Step(45,new int[]{
                    8,12,1500,12,18,1500,18,11,1500,11,8,1500
                },new int[]{
                    12,18,11,11,8,12
                });
                // Theatre
                Step(45,new int[]{
                    74,73,4100,83,81,4100
                },new int[]{
                    96,83,81,81,97,96,96,74,73,83,96,73
                });
                // Setback
                Step(54,new int[]{
                    77,66,4100,66,64,4100,64,63,4100
                },new int[]{
                    77,66,64,64,63,77
                });
                // Exchange
                Step(55,new int[]{
                    97,81,4500,81,80,4100,58,50,3500
                },new int[]{
                    93,97,80,100,58,50,101,93,80,58,100,101,93,101,100
                });
                // NorthFin
                Step(80,new int[]{
                    46,71,4100,71,72,4100,72,76,4100,76,75,4100,87,47,4100,47,46,4100
                },new int[]{
                    75,72,76,87,47,46,72,75,71,71,87,46,87,71,75
                });
                // South
                Step(105,new int[]{
                    82,78,4100,78,77,4100,77,63,5400,63,86,4100
                },new int[]{
                    102,103,104,105,82,78,102,63,86,63,102,104,105,78,77,63,104,77,
                    104,105,77
                });
                // North
                Step(105,new int[]{
                    87,75,8000,75,74,4100,74,96,4500,96,97,4500,97,93,5500,93,92,4100,
                    88,87,4100
                },new int[]{
                    88,96,93,93,92,88,88,87,75,96,88,75
                });
                // NorthWest
                Step(105,new int[]{
                    17,4,3500,100,50,5500,50,17,3500
                },new int[]{
                    4,100,50,50,17,4
                });
                // West
                Step(125,new int[]{
                    58,101,5500,102,86,10500,86,85,4100,85,60,3500,60,58,3500
                },new int[]{
                    101,102,60,60,58,101
                });
                // SouthSpur
                Step(191,new int[]{
                    84,82,4100,82,105,10500,105,104,10500,104,103,10500
                },new int[]{
                    106,84,82,106,104,103,106,82,105,104,106,105
                });
                // NorthSpur
                Step(191,new int[]{
                    2,1,1500,1,90,3500,90,89,4100,89,88,4100,88,92,10500,92,91,4100,
                    3,2,1500
                },new int[]{
                    91,88,92,91,3,2,88,91,89,91,2,89
                });
                // SouthCrown
                Step(210,new int[]{
                    101,80,5500,80,79,4100,79,84,4100,84,106,19100,106,103,19100,103,102,10500,102,101,12500
                },new int[]{
                    79,106,102,102,101,79
                });
                // NorthCrown
                Step(210,new int[]{
                    4,3,3500,3,91,19100,91,93,4100,93,100,5500,100,4,10500
                },new int[]{
                    91,93,100,100,4,91
                });
            }
            // Several lower setbacks disappear behind the wings. The glazing
            // above them keeps a common floor origin on both detail levels.
            void Curtain(Vector3 a,Vector3 b,float low,int top){
                var d=b-a;float length=d.magnitude;
                if(length<1.1f){Band(a,b,low,top,Indigo,18);return;}
                var t=d/length;var n=Vector3.Cross(t,Up);
                int bay=Mathf.RoundToInt(Mathf.Abs(a.x*1.9f+a.z*.65f));
                bool blade=top>=190,tip=top==210;
                float foot=Mathf.Max(low,45);
                if(low<foot)Band(a,b,low,foot,Indigo,18);
                int windows=Mathf.Max(1,Mathf.RoundToInt((top-foot)/3.75f));
                int first=44-Mathf.RoundToInt((210-foot)/3.75f);
                int tint=tip?(Mathf.Abs(t.x)>.85f?0x26394b:0x2e4f69):
                    blade?0x314b5f:top==55?0x587482:0x375973;
                Shop(a,b,foot,top,tint,windows,3,first,bay);
                float pitch=(top-foot)/windows;
                Frame(a,a+t*Mathf.Min(.31f,length*.13f),low,top,.13f,Midnight);
                if(top==55 || top==54){
                    Frame(a,b,top-2.2f,top,.13f,Indigo);
                    if(close)for(int j=0;j<5;j++)Frame(a,b,top-2.12f+.4f*j,top-2+.4f*j,.17f,Alloy);
                    return;
                }
                if(!tip)Frame(a,b,top-.58f,top,.17f,Alloy);
                if(!close)return;
                int columns=Mathf.Max(1,Mathf.RoundToInt(length/(blade?3.28f:4.97f)));
                for(int j=1;j<columns;j++){
                    var p=a+d*(j/(float)columns)+n*.044f;
                    Beam(p+Up*foot,p+Up*top,.046f,tip?0x3b4c5b:Pewter,0,4);
                }
                for(int j=1;j<windows;j++){
                    float y=foot+pitch*j;
                    Band(a+n*.024f,b+n*.024f,y-.103f,y+.038f,tip?0x263b4c:0x364c60);
                    if(tip && y>112 && length>10 && Mathf.Abs(t.x)>.88f){
                        for(int k=0;k<columns;k++){
                            var p=a+d*((k+.5f)/columns)+n*.052f;
                            var q=p+t*.105f;
                            Quad(p+Up*y,q+Up*y,q+Up*(y+.145f),p+Up*(y+.145f),Alloy);
                        }
                    }
                }
            }

            // A ring of free-standing screens surrounds the cooling plant.
            // The short faces carry alternating full-height and half-height
            // cuts, with a luminous return recessed behind each reveal.
            void Crown(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
                var rim=new[]{a,b,c,d};var mid=(a+b+c+d)*.25f;
                m.Seed=a.x<-70?182:224;
                for(int i=0;i<4;i++){
                    var l=rim[i];var r=rim[(i+1)%4];var edge=r-l;
                    var axis=edge.normalized;var outwards=Vector3.Cross(axis,Up);
                    bool shortSide=(i&1)==0;
                    var inset=-outwards*.56f;
                    Band(r+inset,l+inset,210,228.38f,Black);
                    if(shortSide){
                        int bays=9;
                        for(int k=0;k<bays;k++){
                            var p=l+edge*(k/(float)bays);var q=l+edge*((k+1f)/bays);
                            float cut=k%2==0?211.2f:218.45f;
                            float half=k%2==0?.247f:.19f;
                            var slot=(p+q)*.5f;
                            var left=slot-axis*half;var right=slot+axis*half;
                            Band(p,left,210,228.6f,Midnight,18);
                            Band(right,q,210,228.6f,Midnight,18);
                            Band(left,right,210,cut,Midnight,18);
                            var x=left+inset*.58f;var y=right+inset*.58f;
                            Glow(x+Up*cut,y+Up*cut,y+Up*228.46f,x+Up*228.46f,Sky,221);
                            if(close){
                                Band(left,x,cut,228.6f,Alloy);
                                Band(y,right,cut,228.6f,Alloy);
                                Beam(p+Up*210,p+Up*228.58f,.045f,Alloy,0,4);
                            }
                        }
                    }else{
                        Band(l,r,210,228.6f,Indigo,18);
                        if(close)for(int k=1;k<19;k++){
                            var p=l+edge*(k/19f)+outwards*.045f;
                            Beam(p+Up*210,p+Up*228.55f,.056f,Pewter,0,4);
                        }
                        for(int k=1;k<5;k++)Band(l+outwards*.03f,r+outwards*.03f,210+3.72f*k,210.15f+3.72f*k,Alloy);
                    }
                    Quad(l+Up*228.6f,r+Up*228.6f,r+inset+Up*228.38f,l+inset+Up*228.38f,Alloy);
                    if(close){
                        for(int k=0;k<9;k++){
                            var u=l+edge*(k/9f)+inset*1.55f;
                            var v=l+edge*((k+1f)/9f)+inset*1.55f;
                            Beam(u+Up*224.7f,v+Up*224.7f,.115f,Alloy,0,4);
                            Beam(u+Up*222,v+Up*224.7f,.088f,Alloy,0,4);
                            Beam(u+Up*222,v+Up*222,.11f,Pewter,0,4);
                        }
                    }
                }
                var slope=(c-b).normalized;var side=Vector3.Cross(slope,Up);
                for(int r=0;r<3;r++){
                    var p=mid+slope*(r-1)*7.45f;
                    float yaw=Mathf.Atan2(slope.z,slope.x);
                    Box(7.38f,9.1f,210,225.6f,Alloy,0,p.x,p.z,yaw);
                    for(int i=-1;i<=1;i+=2){
                        var q=p+side*i*2.23f;
                        Drum(close?20:8,2.08f,2.01f,225.61f,226.1f,Black,0,q.x,q.z);
                        if(!close)continue;
                        Drum(10,.41f,.34f,226.1f,226.29f,Alloy,0,q.x,q.z);
                        for(int j=0;j<8;j++){
                            float alpha=j*Mathf.PI*.25f;
                            var u=q+Polar(.32f,226.14f,alpha);
                            var v=q+Polar(1.94f,226.14f,alpha+.32f);
                            Beam(u,v,.088f,Pewter,0,4);
                        }
                    }
                }
            }
            void Archway(){
                // The tensioned facade is 26 m across and 45 m high. The upper
                // concert hall has a second acoustic screen on a four-degree rake.
                var front=V(.04f,0,0);
                var left=front+Vector3.forward*13;var right=front-Vector3.forward*13;
                for(int i=-1;i<=1;i+=2){
                    Box(3.8f,1.18f,-.55f,45.07f,Limestone,0,-1.51f,13.59f*i);
                    Box(.39f,1.33f,0,6.7f,Pewter,0,.42f,13.59f*i);
                }
                Box(4.8f,26,43.78f,44.99f,Alloy,0,-2.17f);
                if(!close){
                    Shop(left,right,-.47f,27.8f,0x4c6b77,5,47,0,2);
                    Band(left,right,27.8f,29.2f,Alloy);
                    Shop(left,right,29.2f,43.8f,0x35546e,2,47,5,2);
                    for(int j=0;j<=12;j++){
                        var p=left+(right-left)*(j/12f)+V(.05f,0,0);
                        Beam(p,p+Up*43.79f,.064f,Pewter,0,4);
                    }
                }else{
                    Pane(left+Up*4.6f,right+Up*4.6f,right+Up*43.8f,left+Up*43.8f,0x7297a0);
                    // Vertical suspension strands and the horizontal ties. A
                    // slightly wider top clip catches highlights on the corners.
                    for(int i=0;i<=12;i++){
                        var q=left+(right-left)*(i/12f)+V(-.081f,0,0);
                        Beam(q+Up*4.7f,q+Up*43.82f,.029f,Black,0,4);
                        Box(.32f,.13f,43.18f,43.88f,Pewter,0,q.x,q.z);
                        for(int j=1;j<32;j+=2){
                            float y=4.68f+1.22f*j;
                            Quad(V(.08f,y-.065f,q.z+.065f),V(.08f,y-.065f,q.z-.065f),
                                 V(.08f,y+.065f,q.z-.065f),V(.08f,y+.065f,q.z+.065f),Pewter);
                        }
                    }
                    for(int j=1;j<32;j++){
                        float y=4.68f+j*1.22f;
                        Beam(V(-.025f,y,13),V(-.025f,y,-13),.021f,Pewter,0,4);
                    }
                    for(int j=0;j<4;j++){
                        var y=5.62f+j*5.52f;
                        var a=V(-18.36f,y,9.15f);var b=V(-18.36f,y,-9.15f);
                        Glow(a,b,b+Up*.2f,a+Up*.2f,Honey,203);
                    }
                    Galleries();
                    Theatre();
                }
                for(int j=0;j<=8;j++){
                    var l=V(.03f,0,13-26*j/9f);var r=l-V(0,0,26/9f);
                    if(close)Pane(l,r,r+Up*4.7f,l+Up*4.7f,0x74969a);
                    Box(.33f,.144f,-.52f,4.74f,Alloy,0,.11f,l.z);
                    if(close){
                        float z=(l.z+r.z)*.5f;
                        Box(.22f,.077f,0,2.97f,Alloy,0,.12f,z);
                        Box(.32f,2.9f,2.91f,3.08f,Pewter,0,.11f,z);
                        for(int k=-1;k<=1;k+=2)Beam(V(.28f,.77f,z+k*.16f),V(.28f,1.6f,z+k*.16f),.039f,Alloy);
                    }
                }
                Box(3.83f,26.9f,4.57f,4.68f,Alloy,0,1.84f);
                for(int j=-6;j<=6;j++){
                    Box(4.24f,.127f,4.41f,4.77f,Pewter,0,1.88f,2.14f*j);
                    if(close)Beam(V(.11f,7.12f,j*2.14f),V(3.8f,4.71f,j*2.14f),.044f,Alloy);
                }
                Box(.17f,27,4.42f,4.78f,Bronze,0,3.85f);
                if(close)for(int i=-6;i<=6;i++)
                    Drum(10,.18f,.176f,-.22f,.96f,Alloy,0,5.1f,1.93f*i);
            }
            void Galleries(){
                // Three suspended balconies, shop bays and a pair of moving
                // stair silhouettes seen through the net from the plaza.
                Box(30,26,-.38f,.04f,0xadaca6,0,-14.83f);
                Box(26,26,27.74f,28.7f,Mineral,0,-12.9f);
                Shop(V(-24,0,13),V(-24,0,-13),0,27.78f,0x7a5846,5,47,0,2);
                for(int s=-1;s<=1;s+=2){
                    float z=12.98f*s;
                    var a=V(-24,0,z);var b=V(0,0,z);
                    if(s>0){var tmp=a;a=b;b=tmp;}
                    for(int j=0;j<5;j++){
                        var y=5.52f*j;
                        Shop(a,b,y+.08f,y+5.52f,0x8c806e,1,47,j,7+5*s);
                        Box(24.1f,3.74f,y-.14f,y+.09f,Pewter,0,-12.1f,11.11f*s);
                        if(j>0){
                            var p=a-V(0,0,s*3.71f);var q=b-V(0,0,s*3.71f);
                            Glow(p+Up*(y-.13f),q+Up*(y-.13f),q+Up*y,p+Up*y,Honey,184);
                            Pane(p+Up*(y+.09f),q+Up*(y+.09f),q+Up*(y+1.21f),p+Up*(y+1.21f),0x90acae);
                            Beam(p+Up*(y+1.21f),q+Up*(y+1.21f),.055f,Alloy);
                        }
                    }
                }
                for(int k=1;k<5;k++){
                    float y=k*5.52f;
                    Box(5.8f,18.53f,y-.32f,y+.09f,Mineral,0,-21.33f);
                    Beam(V(-18.49f,y+1.21f,9.35f),V(-18.49f,y+1.21f,-9.35f),.05f,Bronze);
                    Glow(V(-18.38f,y-.21f,9.3f),V(-18.38f,y-.21f,-9.3f),
                        V(-18.38f,y-.12f,-9.3f),V(-18.38f,y-.12f,9.3f),Honey,159);
                }
                for(int k=0;k<2;k++){
                    float z=(k==0?-4.2f:4.2f);
                    for(int i=0;i<27;i++){
                        float y=.08f+(i+1)*5.52f/27f;
                        Box(.385f,1.62f,y-.42f,y,Pewter,0,-7.68f-i*.38f,z);
                    }
                    for(int e=-1;e<=1;e+=2){
                        var a=V(-7.6f,.14f,z+.83f*e);var b=V(-17.86f,5.66f,a.z);
                        Beam(a,b,.156f,Alloy);
                        Beam(a+Up*.99f,b+Up*.99f,.066f,Black);
                        if(e==1)Pane(b,a,a+Up,b+Up,Ice);else Pane(a,b,b+Up,a+Up,Ice);
                    }
                }
            }
            void Theatre(){
                Box(28,26,28.68f,29,0x9c6d4a,0,-14);
                Box(28,26,43.3f,43.64f,Black,0,-14);
                Pane(V(-2,29,13),V(-2,29,-13),V(-3.01f,43.3f,-13),V(-3.01f,43.3f,13),0x6b8ea1);
                for(int i=-6;i<=6;i++)Beam(V(-2.05f,29,2.14f*i),V(-3.05f,43.4f,2.14f*i),.04f,Alloy,0,4);
                Band(V(-24,0,13),V(-24,0,-13),29,43.3f,0x3d3643);
                for(int i=0;i<6;i++){
                    float x=-12.3f-i*1.12f,y=29.31f+i*.47f;
                    Box(1.14f,21.6f,29,y,Midnight,0,x);
                    for(int j=-9;j<=9;j++)Box(.12f,.68f,y,y+.66f,Indigo,0,x-.24f,1.09f*j);
                }
                for(int i=-1;i<=1;i+=2){
                    float z=12.91f*i;
                    Box(24,.17f,29,43.4f,Indigo,0,-12.2f,z);
                    for(int k=0;k<6;k++){
                        float h=30+k*.35f;
                        Box(8,.17f,h,h+.13f,Bronze,0,-10,z-.46f*i);
                    }
                    for(int k=0;k<3;k++){
                        var p=V(-5-k*4,38.9f,z-i*1.63f);
                        Box(.74f,.74f,p.y,p.y+2.1f,Black,0,p.x,p.z);
                        Glow(p+V(.39f,0,.29f),p+V(.39f,0,-.29f),p+V(.39f,.54f,-.29f),p+V(.39f,.54f,.29f),0x86a3ff,169);
                    }
                }
            }
            // Small raised letters use strokes on the outside of the canopy.
            // Screen-left is -Z when looking west into the arcade.
            static string Letter(char c){
                switch(c){
                    case 'A':return "063066 1454";
                    case 'B':return "06005061625303 035364655606";
                    case 'C':return "601000051666";
                    case 'D':return "06004061654606";
                    case 'E':return "60000666 0353";
                    case 'H':return "0006 6066 0363";
                    case 'K':return "0006 6004 2366";
                    case 'N':return "06006660";
                    case 'R':return "06005061625303 3366";
                    case 'S':return "60100102135364655606";
                    case 'T':return "0060 3036";
                    case 'U':return "000516566560";
                    default:return "";
                }
            }
            void Marquee(){
                const string Name="DEUTSCHE BANK CENTER";
                for(int i=0;i<Name.Length;i++){
                    float z=-(Name.Length-1)*.588f+i*1.176f-.324f;
                    foreach(var path in Letter(Name[i]).Split(' ')){
                        for(int j=2;j<path.Length;j+=2){
                            var a=V(3.82f,5.63f-(path[j-1]-'0')*.142f,z+(path[j-2]-'0')*.108f);
                            var b=V(3.82f,5.63f-(path[j+1]-'0')*.142f,z+(path[j]-'0')*.108f);
                            var n=Vector3.Cross(Vector3.right,b-a).normalized*.043f;
                            Glow(a-n,b-n,b+n,a+n,0xffedca,166);
                            if(close)Beam(a-Vector3.right*.078f,b-Vector3.right*.078f,.052f,0x635440,0,4);
                        }
                    }
                }
                if(!close)return;
                for(int k=0;k<8;k++){
                    float z1=13.02f-k*3.255f;float z2=z1-3.255f;
                    Beam(V(.49f,44.88f,z1),V(.49f,42.37f,z2),.098f,Alloy,0,4);
                    Beam(V(.49f,42.37f,z1),V(.49f,44.88f,z2),.081f,Alloy,0,4);
                    Beam(V(.5f,42.37f,z1),V(.5f,42.37f,z2),.115f,Alloy,0,4);
                }
                for(int k=0;k<4;k++){
                    float z1=12.72f-k*6.36f;
                    for(int j=0;j<6;j++){
                        float y=41.84f-j*.19f;
                        Band(V(.19f,0,z1),V(.19f,0,z1-6.29f),y,y+.072f,Alloy);
                    }
                }
            }

            void Garage(Vector3 a,Vector3 b,float bottom,float top){
                var d=(b-a).normalized;var outward=Vector3.Cross(d,Up);
                float shift=a.z>0?-1.12f:0;
                var u=a+(b-a)*((-92.74f+shift-a.x)/(b.x-a.x));
                var v=a+(b-a)*((-80.22f+shift-a.x)/(b.x-a.x));
                if(a.x>b.x){var tmp=u;u=v;v=tmp;}
                Frontage(a,u,bottom,top);Frontage(v,b,bottom,top);
                Frontage(u,v,6.4f,top);
                Band(u,v,4.42f,6.4f,Indigo);
                var mid=(u+v)*.5f;
                var back=outward*5.8f;
                for(int j=0;j<2;j++){
                    var x=(j==0?u:mid)+d*.39f;var y=(j==0?mid:v)-d*.39f;
                    Band(x-d*.39f,x,bottom,4.42f,Mineral);
                    Band(y,y+d*.39f,bottom,4.42f,Mineral);
                    Band(x,x-back,bottom,4.42f,Pewter);
                    Band(y-back,y,bottom,4.42f,Pewter);
                    Band(x-back,y-back,bottom,4.42f,Black);
                    Quad(x,y,y-back,x-back,Pewter);
                    var h=Up*4.42f;
                    Quad(x+h,x-back+h,y-back+h,y+h,Black);
                    var l=x+outward*.07f+Up*4.58f;var r=y+outward*.07f+Up*4.58f;
                    Glow(l,r,r+Up*.09f,l+Up*.09f,j==0?0x85e1be:0xea856f,162);
                    if(!close)continue;
                    for(int k=0;k<6;k++){
                        float pos=(k+.5f)/6f;
                        var basePoint=(x+y)*.5f-back*pos;
                        Band(basePoint-d*.07f,basePoint+d*.07f,0,.055f,0xdcc471);
                    }
                    for(int i=1;i<11;i++)Band(x-back+outward*.014f,y-back+outward*.014f,.41f*i,.41f*i+.055f,Pewter);
                }
            }
            void Gardens(){
                // Ninth-level terrace and the offset service decks.
                for(int s=-1;s<=1;s+=2){
                    float z=9.8f*s;
                    Box(32,2.65f,55.04f,55.56f,Pewter,0,-62,z);
                    Box(31.7f,2.48f,55.54f,55.73f,0x4d6535,0,-62,z);
                    Box(30,.85f,55.1f,55.24f,Bronze,0,-62,z-2.12f*s);
                    if(close)for(int j=0;j<11;j++){
                        float x=-76+j*2.86f;
                        Drum(5,.071f,.041f,55.68f,57.27f,0x514030,0,x,z);
                        Ball(x,57.27f,z,.88f,1.05f,j%3==2?0x526440:0x5d7344,0,7,.85f);
                    }
                }
                for(int i=0;i<4;i++){
                    float x=-85.7f+i*4.7f;
                    Box(4.28f,10.4f,125.01f,127.63f,Alloy,0,x,-31);
                    for(int j=0;j<2;j++)Drum(12,1.72f,1.64f,127.64f,128,Black,0,x,-28.5f-5*j);
                    if(close)for(int j=0;j<6;j++)
                        Band(V(x-2,0,-25.78f),V(x+2,0,-25.78f),125.4f+j*.31f,125.5f+j*.31f,Pewter);
                }
                Box(13.2f,8.4f,105.05f,107.81f,Pewter,0,-39,39);
                Box(13.6f,8.8f,107.81f,108.2f,Alloy,0,-39,39);
            }
            public void Build(){
                m.Seed=621;
                Terraces();
                Crown(P(-55.1f,-13.5f),P(-27.3f,-13.5f),P(-9.7f,-44.6f),P(-36.8f,-44.6f));
                Crown(P(-88,44.5f),P(-61.7f,44.5f),P(-43.1f,12.8f),P(-70,12.8f));
                Archway();
                Marquee();
                Gardens();
            }
        }
    }
}
