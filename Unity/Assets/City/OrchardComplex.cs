using System;
using UnityEngine;

namespace ReCivil {
    // ION Orchard and The Orchard Residences. Survey coordinates are local
    // metres east and north at Orchard Turn. Outline data © OpenStreetMap
    // contributors, ODbL 1.0. See docs/ion-orchard.md for the source features.
    internal sealed class OrchardComplex : Form {
        const int Chrome=0xc4d1d5,Silver=0xa9b9c2,Pewter=0x859ba4,Ink=0x233844;
        const int Zinc=0x657986,Bronze=0x927952,Champagne=0xffdd98;
        const float Roof=32.44f,First=35.95f,Shoulder=203.15f;
        const int Floors=44;
        readonly Batch clear;
        readonly bool detail;
        readonly Vector3 Y=Vector3.up;
        static Vector3 P(float x,float z)=>V(x,0,z);
        static Vector3 At(Vector3 p,float h)=>V(p.x,h,p.z);
        static Vector3 Outside(Vector3 edge)=>P(-edge.z,edge.x).normalized;

        sealed class Shape {
            internal readonly short[] Survey;
            internal readonly int[] Cap;
            internal readonly Vector3[] Rim,Normal;
            internal readonly float[] Course;
            internal int Count=>Rim.Length;
            internal Shape(short[] coordinates,int[] top){
                Survey=coordinates;Cap=top;
                Rim=new Vector3[coordinates.Length/2];Normal=new Vector3[Count];Course=new float[Count+1];
                for(int i=0;i<Count;i++)Rim[i]=P(coordinates[i*2]*.01f,coordinates[i*2+1]*.01f);
                for(int i=0;i<Count;i++){
                    var a=Rim[(i+Count-1)%Count];var b=Rim[i];var c=Rim[(i+1)%Count];
                    Normal[i]=(Outside(b-a)+Outside(c-b)).normalized;
                    Course[i+1]=Course[i]+(b-c).magnitude;
                }
            }
        }

        internal OrchardComplex(Batch b,Vector3 origin,Batch glass,bool far):base(b,origin){
            clear=glass;detail=!far;
        }

        internal void Build(){
            m.Seed=1304;
            Retail();
            Shell();
            Terrace();
            Residence();
            Piazza();
            Station();
        }

        void Cap(Shape shape,float y,int colour,int style,bool down=false){
            int[] idx=shape.Cap;
            for(int i=0;i<idx.Length;i+=3){
                var a=World(At(shape.Rim[idx[i]],y));
                var b=World(At(shape.Rim[idx[i+1]],y));
                var c=World(At(shape.Rim[idx[i+2]],y));
                if(down)m.Tri(a,c,b,colour,style);
                else m.Tri(a,b,c,colour,style);
            }
        }
        void Strip(Vector3 a,Vector3 b,float low,float high,int colour,int style=41){
            Quad(At(a,low),At(b,low),At(b,high),At(a,high),colour,style);
        }
        void Ribbon(Shape shape,int i,float low,float high,float reach,int colour,int style=41){
            int k=(i+1)%shape.Count;var a=shape.Rim[i];var b=shape.Rim[k];
            var p=a+shape.Normal[i]*reach;var q=b+shape.Normal[k]*reach;
            Strip(p,q,low,high,colour,style);
            if((!detail && reach<1) || reach<.05f)return;
            Quad(At(a,high),At(p,high),At(q,high),At(b,high),Silver,41);
            Quad(At(a,low),At(b,low),At(q,low),At(p,low),Zinc,41);
        }
        void Lamp(Vector3 a,Vector3 b,float y,float height,int tint,byte gain){
            int start=m.V.Count;
            Strip(a,b,y,y+height,tint,5);
            for(int i=start;i<m.V.Count;i++)m.SetLamp(i,gain);
        }
        void Retail(){
            // The recessed ground floor leaves a walkable soffit under the
            // reflective upper skin. Tall openings face the two approach roads.
            m.Seed=1347;
            for(int i=0;i<Shops.Count;i++){
                int k=(i+1)%Shops.Count;
                var a=Shops.Rim[i];var b=Shops.Rim[k];var n=Outside(b-a);
                float length=(b-a).magnitude;
                bool frontage=n.z>.12f || n.x<-.45f;
                int tint=frontage?(i%3==2?0x466477:0x385367):0x3f5660;
                Strip(a,b,-4.75f,.35f,0x474e51,40);
                m.Face(World(At(a,.35f)),World(At(b,.35f)),World(At(b,7.28f)),World(At(a,7.28f)),
                    tint,frontage?48:18,length,5.98f,0,Shops.Course[i]);
                Strip(a,b,7.28f,8.42f,frontage?Bronze:Ink);
                if(!detail)continue;
                int count=Math.Max(1,Mathf.RoundToInt(length/2.75f));
                for(int j=0;j<count;j++){
                    var p=Vector3.Lerp(a,b,(float)j/count)+n*.11f;
                    Beam(At(p,.22f),At(p,7.8f),j%3==0?.14f:.069f,j%3==0?Bronze:Pewter,41,4);
                }
                if(frontage){
                    Lamp(a+n*.12f,b+n*.12f,7.02f,.114f,Champagne,166);
                    Strip(a+n*.095f,b+n*.095f,3.94f,4.07f,Bronze);
                    if(length>7){
                        if(a.x<-30 && b.x>-25 && a.z>19 && a.z<21)Portal(a,b,n);
                        var mid=(a+b)*.5f;var side=(b-a).normalized*1.8f;
                        var p=mid-side+n*.5f;var q=mid+side+n*.5f;
                        Strip(p,q,.25f,3.86f,0x273f50,18);
                        for(int j=-1;j<=1;j++){
                            var post=mid+side*j+n*.59f;
                            Beam(At(post,.18f),At(post,3.97f),.088f,Chrome,41,4);
                        }
                        Lamp(p+n*.14f,q+n*.14f,3.77f,.155f,Champagne,152);
                    }
                }
            }
        }

        // The three plain illuminated letters sit above the recessed doors.
        void Portal(Vector3 a,Vector3 b,Vector3 normal){
            var p=(a+b)*.5f+normal*.32f;
            var right=(a-b).normalized;
            Strip(p+right*3.5f,p-right*3.5f,4.05f,6.75f,Ink,40);
            Vector3 Letter(float x,float y)=>At(p+right*x+normal*.093f,y+5.41f);
            void Stroke(Vector3 x,Vector3 y)=>Beam(x,y,.073f,0xfff2d3,5,5);
            Stroke(Letter(-1.54f,-.76f),Letter(-1.54f,.76f));
            Vector3 Rim(int j){
                float angle=2*Mathf.PI*j/16;
                return Letter(-.29f+.74f*Mathf.Cos(angle),.74f*Mathf.Sin(angle));
            }
            for(int j=0;j<16;j++)Stroke(Rim(j),Rim(j+1));
            Stroke(Letter(.96f,-.76f),Letter(.96f,.76f));
            Stroke(Letter(.96f,.76f),Letter(2.04f,-.76f));
            Stroke(Letter(2.04f,-.76f),Letter(2.04f,.76f));
            var u=p+normal*1.43f+right*3.24f;var v=u-right*6.48f;
            Strip(u,v,3.86f,4.12f,Bronze);
            Quad(At(u,4.12f),At(v,4.12f),At(v-normal*1.89f,4.12f),At(u-normal*1.89f,4.12f),Zinc,41);
            Lamp(u+normal*.029f,v+normal*.029f,3.87f,.067f,Champagne,172);
        }

        // A continuous folded shell becomes the cinema-like media frontage
        // toward Orchard Road. The upper perforated screen conceals parking.
        static float Crest(Vector3 p)=>35.15f+1.26f*Mathf.Sin(p.x*.111f+p.z*.026f)+1.38f*Mathf.Cos(p.z*.162f-.65f);
        static Vector3 SkinPoint(int i,float h){
            Vector3 p=Gallery.Rim[i];
            float y=Mathf.Lerp(7.64f,Crest(p),h);
            float roll=.51f*Mathf.Sin(h*6.283f+p.z*.038f)+.31f*Mathf.Cos(p.x*.087f+h*4);
            return At(p+Gallery.Normal[i]*(roll*Mathf.Sin(Mathf.PI*h)),y);
        }
        void Panel(Vector3 a,Vector3 b,Vector3 c,int tint,int style,byte gain){
            if(style==52){
                m.FractureTri(World(a),World(b),World(c),tint,style,
                    V(0,0,gain),V(1,0,gain),V(0,1,gain),m.Seed);
            }else m.Tri(World(a),World(b),World(c),tint,style);
        }
        void Shell(){
            Cap(Gallery,7.64f,0x736d61,41,true);
            Cap(Gallery,Roof,0x889175,40);
            const int count=10;
            int rows=detail?count:5;
            for(int i=0;i<Gallery.Count;i++){
                int k=(i+1)%Gallery.Count;
                var p=Gallery.Rim[i];var q=Gallery.Rim[k];var normal=Outside(q-p);
                float run=(p-q).magnitude;
                bool display=normal.z>.25f && p.z>14 || normal.x<-.69f && p.z>-10;
                int cols=Math.Max(1,Mathf.RoundToInt(run/(detail?2.38f:5.4f)));
                for(int row=0;row<rows;row++){
                    float t=(float)row/rows,u=(row+1f)/rows;
                    var a=SkinPoint(i,t);var b=SkinPoint(k,t);
                    var c=SkinPoint(k,u);var d=SkinPoint(i,u);
                    for(int j=0;j<cols;j++){
                        float f=(float)j/cols,g=(j+1f)/cols;
                        var l=Vector3.Lerp(a,b,f);var r=Vector3.Lerp(a,b,g);
                        var lt=Vector3.Lerp(d,c,f);var rt=Vector3.Lerp(d,c,g);
                        int noise=(i*19+j*41+row*7)%13;
                        float wave=.51f+.096f*Mathf.Sin(l.x*.12f+l.z*.09f);
                        if(detail){
                            // Recessed dark seams, with a flush silver pressure plate
                            // along the lower edge of the metal cassette.
                            var n=normal*.048f;
                            var seam=(r-l).normalized*.044f;
                            Quad(l+n,l+n+seam,lt+n+seam,lt+n,Ink,41);
                            Quad(l+n,r+n,r+n+Y*.047f,l+n+Y*.047f,Ink,41);
                        }
                        if(t+.5f/rows>wave){
                            int finish=noise%3==0?0x96a4ae:noise%3==1?0x8798a5:0x9aaab3;
                            Quad(l,r,rt,lt,finish,41);
                            if(detail && (j+row)%3==0){
                                var e=l+normal*.035f;var f2=r+normal*.035f;
                                Quad(e,f2,f2+Y*.042f,e+Y*.042f,Zinc,41);
                            }
                        }else{
                            bool media=display && t<.6f && (noise%5!=0 || l.z>30);
                            float band=Mathf.Sin(l.x*.205f+l.z*.08f+l.y*.37f);
                            int hue=band>.42f?0x628eb8:band<-.45f?0xb68b55:0x637eae;
                            byte gain=(byte)(media?84+noise*7:0);
                            int shade=media?52:18;
                            int tint=media?hue:noise%2==0?0x698798:0x587789;
                            if((row+j)%2==0){
                                Panel(l,r,rt,tint,shade,gain);
                                Panel(l,rt,lt,noise%3==0?0x7c969f:tint,shade,(byte)(gain*.72f));
                            }else{
                                Panel(l,r,lt,tint,shade,gain);
                                Panel(lt,r,rt,noise%3==0?0x8d9fa7:tint,shade,(byte)(gain*.82f));
                            }
                        }
                    }
                }
                var v=SkinPoint(i,1);var w=SkinPoint(k,1);
                var x=v-Gallery.Normal[i]*.51f;var z=w-Gallery.Normal[k]*.51f;
                Quad(v,w,z,x,Silver,41);
                Quad(x,z,At(z,Roof-.37f),At(x,Roof-.37f),0x5e6b63,40);
                if(detail&&run>1.6f)Beam(v,w,.098f,Chrome,41,4);
            }
        }

        void Residence(){
            // Each circular corner follows the surveyed returns. Four
            // apartments share a typical residential floor above the garden.
            const float rise=(Shoulder-First)/Floors;
            m.Seed=1300;
            float perimeter=Tower.Course[Tower.Count];
            float scale=1.65f*Mathf.Round(perimeter/1.65f)/perimeter;
            for(int i=0;i<Tower.Count;i++){
                int k=(i+1)%Tower.Count;
                var a=Tower.Rim[i];var b=Tower.Rim[k];
                var n=Outside(b-a);float length=(a-b).magnitude;
                var mid=(a+b)*.5f;
                float across=mid.x*.62f+mid.z*.78f;
                bool bay=(across>-37 && n.z>.44f && mid.x>-54 && mid.x<-35)
                      || (across<-59 && n.z<-.4f && mid.x<-34 && mid.x>-56);
                bool core=(n.x>.67f && mid.x<-32 && mid.z<-22 && mid.z>-36)
                       || (n.x<-.84f && mid.x>-60 && mid.z<-17 && mid.z>-32);
                float start=Tower.Course[i]*scale;
                Strip(a,b,Roof-.4f,First,core?Zinc:Ink,core?41:18);
                m.Face(World(At(a,First)),World(At(b,First)),World(At(b,Shoulder)),World(At(a,Shoulder)),
                       core?0x667c8a:bay?0x49677a:0x7995a8,core?41:4,length*scale,3.9f*Floors,0,start);
                if(!core && detail && length>1.53f){
                    int count=Math.Max(1,Mathf.RoundToInt(length/1.65f));
                    for(int j=0;j<count;j++){
                        var p=Vector3.Lerp(a,b,j/(float)count)+n*.063f;
                        Beam(At(p,First),At(p,Shoulder),.052f,Zinc,41,4);
                    }
                }
                // Mirrored lift core, projecting box balconies and paired
                // stainless ledges around the continuous curved glass.
                if(core){
                    for(int j=0;j<Floors;j+=detail?2:5){
                        float bottom=First+j*rise;
                        Strip(a+n*.05f,b+n*.05f,bottom,bottom+.36f,Ink,40);
                    }
                }else for(int j=0;j<=Floors;j++){
                    float y=First+j*rise;
                    if(!detail && !bay && j%8!=0 && j!=Floors)continue;
                    float reach=bay?1.48f:.16f;
                    Ribbon(Tower,i,y-.17f,y+.085f,reach,j%8==0?Chrome:Silver);
                    if(j==Floors || !bay)continue;
                    var u=a+Tower.Normal[i]*reach;var v=b+Tower.Normal[k]*reach;
                    if(detail && clear!=null){
                        clear.Face(World(At(u,y+.09f)),World(At(v,y+.09f)),World(At(v,y+1.11f)),World(At(u,y+1.11f)),0x8da8b4);
                    }
                    Strip(u,v,y+1.08f,y+1.17f,Chrome);
                    if(detail && length>1.3f && j%7==1)
                        Lamp(u+n*.026f,v+n*.026f,y-.13f,.057f,0xffdda3,66);
                }
                if(bay && !core){
                    // The vertical privacy fins strongly affect oblique views.
                    // Keep each fin as one continuous partition in both meshes.
                    var u=a+Tower.Normal[i]*1.48f;var v=b+Tower.Normal[k]*1.48f;
                    int count=Math.Max(1,Mathf.RoundToInt(length/4.1f));
                    for(int t=0;t<count;t++){
                        var outer=Vector3.Lerp(u,v,t/(float)count);
                        var inner=Vector3.Lerp(a,b,t/(float)count);
                        Strip(inner,outer,First,Shoulder,Zinc,41);
                        Beam(At(outer,First),At(outer,Shoulder),.089f,Chrome,41,4);
                    }
                }
                if(length>3.2f && !bay && detail)
                    Beam(At(a+n*.086f,First),At(a+n*.086f,Shoulder+.75f),.118f,Silver,41,5);
                Strip(a,b,Shoulder,Shoulder+1.43f,0x405968,40);
                m.Face(World(At(a,Shoulder+1.43f)),World(At(b,Shoulder+1.43f)),World(At(b,212.86f)),World(At(a,212.86f)),
                       0x67899c,48,length,6,0,Tower.Course[i]);
                Ribbon(Tower,i,212.86f,213.25f,.31f,Silver);
                Strip(a,b,213.25f,217.55f,0x7896a9,18);
                Ribbon(Tower,i,217.55f,218,.14f,Chrome);
                if(detail && length>1.65f)Beam(At(a+n*.05f,Shoulder),At(a+n*.05f,217.79f),.084f,Chrome,41,4);
            }
            Cap(Tower,217.94f,0x647885,40);
            Box(13.1f,8.4f,217.93f,218,Ink,40,-42.2f,-31.5f,-.62f);
        }

        void Terrace(){
            // A low planted border tracks the pool. Short runs of pale stone
            // open the planting at the seats, cabana and residential entrance.
            for(int i=0;i<Lagoon.Count;i++){
                int k=(i+1)%Lagoon.Count;
                var a=Lagoon.Rim[i];var b=Lagoon.Rim[k];
                var u=Lagoon.Normal[i];var v=Lagoon.Normal[k];
                bool green=(a.x<-11 || a.z<-2 || a.x>35);
                var p=a+u*.46f;var q=b+v*.46f;
                var c=b+v*3.1f;var d=a+u*3.1f;
                Quad(At(p,Roof+.11f),At(d,Roof+.11f),At(c,Roof+.11f),At(q,Roof+.11f),0xbfb190,40);
                if(!green || i%9==0)continue;
                float top=Roof+.79f+.19f*Mathf.Cos(.6f*i);
                var x=a+u*3.22f;var z=b+v*3.22f;
                var h=a+u*5.22f;var j=b+v*5.22f;
                Quad(At(x,top),At(h,top),At(j,top),At(z,top),i%4==0?0x71894e:0x456844,0);
                Strip(h,j,Roof,top,0x395736,0);
                Strip(z,x,Roof,top,0x3f5b36,0);
                if(detail && i%3==0){
                    var lamp=a+u*3;
                    Drum(5,.12f,.12f,Roof+.11f,Roof+.82f,0x776548,41,lamp.x,lamp.z);
                    Drum(5,.14f,.14f,Roof+.82f,Roof+1.06f,Champagne,5,lamp.x,lamp.z);
                }
            }
            // The 50 m lane runs within the larger reflecting basin on level 9.
            Cap(Lagoon,Roof+.51f,0x519caa,18);
            for(int i=0;i<Lagoon.Count;i++){
                int j=(i+1)%Lagoon.Count;
                Strip(Lagoon.Rim[i],Lagoon.Rim[j],Roof-.11f,Roof+.54f,0xc3bba2,40);
                Ribbon(Lagoon,i,Roof+.51f,Roof+.64f,.48f,0xd9cdb1);
            }
            for(int j=-1;j<=1;j+=2)
                Box(50,.13f,Roof+.49f,Roof+.535f,0xa1d5cc,40,6.5f,8+j*2.25f);
            Box(11.55f,8.1f,Roof-.05f,Roof+3.11f,0x43626d,18,44,-21,-.48f);
            Box(13.11f,9.56f,Roof+3.11f,Roof+3.54f,0xb5aa8c,40,44,-21,-.48f);
            var walk=new[]{P(-23,-49),P(-3,-54),P(21,-64),P(36,-54),P(46,-42),P(47,-22),P(53,-6),P(60,9)};
            for(int i=1;i<walk.Length;i++){
                var x=walk[i-1];var y=walk[i];var v=Outside(y-x)*2.2f;
                Quad(At(x-v,Roof+.07f),At(x+v,Roof+.07f),At(y+v,Roof+.07f),At(y-v,Roof+.07f),0xa69d84,40);
            }
            var beds=new[]{P(-32,8),P(-24,15),P(-19,14),P(-56,11),P(-58,6),P(-67,-14),
                P(-18,-38),P(-12,-44),P(-2,-33),P(6,-47),P(13,-41),P(24,-35),P(30,-49),
                P(41,-49),P(50,-32),P(54,-21),P(52,-11),P(48,-7),P(51,1),P(58,7),
                P(45,11),P(34,22),P(28,26),P(14,26),P(-4,27),P(19,-74),P(24,-77),
                P(-65,-8),P(-68,-2),P(-65,4),P(-52,13),P(-48,20),P(-45,26),P(-44,33),
                P(-34,14),P(-28,16),P(-21,-9),P(-14,-18),P(-9,-21),P(-3,-23),P(5,-24),
                P(12,-28),P(18,-26),P(25,-29),P(31,-24),P(33,-17),P(36,-10),P(39,-4),
                P(40,17),P(59,-36),P(54,-44),P(49,-48),P(36,-63),P(15,-69),P(10,-62),
                P(8,-57),P(-10,-37),P(4,-39),P(11,-38),P(17,-45),P(25,-50),P(34,-47),
                P(25,29),P(17,32),P(3,30),P(-3,33),P(63,12),P(56,15)};
            for(int i=0;i<beds.Length;i++){
                var p=beds[i];float height=3.15f+(i*17%9)*.46f;
                int tint=i%3==0?0x385a45:i%3==1?0x4a6c45:0x658052;
                Drum(detail?7:5,3.45f,3.71f,Roof,Roof+.64f+(i%7)*.026f,0x405a35,0,p.x,p.z,.76f);
                if(!detail && i%2==0)continue;
                Beam(At(p,Roof+.6f),At(p,Roof+height),.174f,0x796951,0,4);
                Drum(detail?7:5,2.15f,3.21f,Roof+height-.94f,Roof+height+.25f,tint,0,p.x,p.z,.81f);
                Drum(detail?7:5,3.21f,.54f,Roof+height+.25f,Roof+height+1.35f,tint,0,p.x,p.z,.81f);
                if(detail){
                    var q=p+P(1.49f,.73f);
                    Drum(6,1.87f,1.24f,Roof+height-.72f,Roof+height+.52f,0x748852,0,q.x,q.z);
                }
            }
            if(!detail)return;
            for(int j=0;j<7;j++){
                float x=-10.6f+j*5.1f;
                Box(2.92f,1.38f,Roof+.15f,Roof+.48f,0xcbbea0,40,x,23.73f);
                Beam(V(x,Roof+.4f,23.73f),V(x,Roof+2.55f,23.73f),.046f,0x988574,41,4);
                Drum(8,1.66f,.18f,Roof+2.25f,Roof+2.79f,0xf0ddbb,0,x,23.73f);
            }
        }

        // Control sections follow the mapped outer lip and the tight return
        // above the entrance. Heights and intermediate net curves are estimated.
        static readonly Vector3[] Lip={P(-44.6f,49.5f),P(-39.8f,52),P(-32.6f,50.2f),P(-27.4f,53.2f),
            P(-20.7f,58.5f),P(-15.9f,59.7f),P(-9.4f,58.5f),P(-2.8f,55.12f),P(6.2f,50.45f),P(14.8f,46.02f),
            P(24,41.2f),P(29.4f,39.4f),P(42.3f,38.5f)};
        static readonly Vector3[] Fold={P(-43.2f,47.6f),P(-38.3f,44.2f),P(-36.2f,34.8f),P(-33.8f,29.9f),
            P(-30.2f,24.5f),P(-22.5f,23.3f),P(-18.3f,25.7f),P(-15.3f,31.7f),P(-12.9f,37.7f),P(-9.4f,41.2f),
            P(-5.2f,42.4f),P(6.2f,37.7f),P(41.9f,36.6f)};
        static Vector3 Curve(Vector3[] line,float u){
            int i=Math.Min(line.Length-2,(int)u);
            float t=u-i;
            var a=line[Math.Max(0,i-1)];var b=line[i];var c=line[i+1];var d=line[Math.Min(line.Length-1,i+2)];
            return b+t*.5f*((c-a)+t*((2*a-5*b+4*c-d)+t*(3*(b-c)+d-a)));
        }
        static Vector3 Net(float x,float t){
            var p=Vector3.Lerp(Curve(Lip,x),Curve(Fold,x),t);
            float h=19.65f+2.33f*Mathf.Sin(x*.64f-1.77f)+2.56f*Mathf.Sin(Mathf.PI*t)+1.14f*Mathf.Sin(x*.41f+t*2);
            return At(p,h);
        }
        void RoofGlass(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
            if(Vector3.Cross(b-a,d-a).y<0){var q=b;b=d;d=q;}
            if(!detail || clear==null){Quad(a,b,c,d,0x76909b,18);return;}
            clear.Face(World(a),World(b),World(c),World(d),0xa7c9d0);
            clear.Face(World(a),World(d),World(c),World(b),0x95b5bd);
        }
        void Piazza(){
            int steps=detail?4:2,depth=detail?10:5;
            for(int i=0;i<12*steps;i++)for(int j=0;j<depth;j++){
                float x=(float)i/steps,y=(i+1f)/steps;
                float u=(float)j/depth,v=(j+1f)/depth;
                var a=Net(x,u);var b=Net(y,u);var c=Net(y,v);var d=Net(x,v);
                RoofGlass(a,b,c,d);
                Beam(a,b,j==0?.19f:.069f,j==0?Chrome:Zinc,41,detail?4:3);
                if(j+1==depth)Beam(d,c,.135f,Chrome,41,4);
                if(i%steps==0 || detail)Beam(a,d,i%steps==0?.102f:.062f,Silver,41,4);
                if(detail){
                    if((i+j)%2==0)Beam(a,c,.054f,Pewter,41,3);
                    else Beam(b,d,.054f,Pewter,41,3);
                    if(j==0){
                        var down=Y*.54f;
                        Beam(a-down,b-down,.071f,Silver,41,4);
                        Beam(a-down-Y*.081f,b-down-Y*.081f,.045f,0xffdfb1,5,3);
                        if(i%steps==0)Beam(a-Y*.13f,d-Y*.13f,.046f,Champagne,5,3);
                        Beam(a-down,b,.039f,Chrome,41,3);
                    }
                }
            }
            // Two branching tree columns carry the free edge over the square.
            foreach(float x in new[]{3.56f,6.81f}){
                var basePoint=Net(x,.29f);
                var joint=At(basePoint,11.18f);
                Drum(9,.77f,.77f,10.91f,11.09f,Champagne,5,basePoint.x,basePoint.z);
                Drum(detail?18:8,1.17f,.67f,-3.8f,11.26f,0xc4cec9,41,basePoint.x,basePoint.z);
                Drum(detail?18:8,1.38f,1.22f,-.1f,1.12f,Pewter,41,basePoint.x,basePoint.z);
                for(int wing=-1;wing<=1;wing+=2)for(int tip=0;tip<=1;tip++){
                    var head=Net(x+wing*1.49f,tip==0?.03f:.78f);
                    var elbow=Vector3.Lerp(joint,head,.65f);
                    Beam(joint,elbow,.41f,Chrome,41,detail?9:5);
                    Beam(elbow,head,.266f,Chrome,41,detail?7:4);
                    if(detail){
                        Beam(elbow,Net(x+wing*.62f,tip==0?.12f:.67f),.168f,Silver,41,6);
                        Beam(elbow,Net(x+wing*1.87f,tip==0?.1f:.62f),.171f,Silver,41,6);
                    }
                }
            }
        }

        void Station(){
            // Arched glass entrance to Orchard MRT, separate from the mall.
            const float x=-.93f,z=45.77f,w=5.47f,len=13.87f;
            int sides=detail?14:7,rows=detail?7:1;
            Vector3 Point(int i,int j){
                float a=i*Mathf.PI/sides;
                return V(x+w*Mathf.Cos(a),1.18f+3.52f*Mathf.Sin(a),z+len*j/rows);
            }
            Box(11.03f,len,-2.2f,.17f,0x867d72,40,x,z+len*.5f);
            for(int side=-1;side<=1;side+=2){
                Box(.27f,len,.1f,1.24f,Silver,41,x+w*side,z+len*.5f);
                if(detail)Lamp(P(x+w*side,z+.11f),P(x+w*side,z+len-.11f),1.13f,.084f,Champagne,138);
            }
            for(int i=0;i<sides;i++)for(int j=0;j<rows;j++){
                var a=Point(i,j);var b=Point(i+1,j);var c=Point(i+1,j+1);var d=Point(i,j+1);
                RoofGlass(a,b,c,d);
                Beam(a,b,j==0?.16f:.068f,Chrome,41,4);
                if(j+1==rows){
                    Beam(d,c,.157f,Chrome,41,5);
                    if(detail)Beam(d+V(0,0,.176f),c+V(0,0,.176f),.056f,0xf9e7c5,5,3);
                }
                if(detail||i%2==0)Beam(a,d,.064f,Silver,41,4);
            }
        }

        static readonly Shape Boundary=new Shape(new short[]{
            -5027,4616,-4715,4927,-4348,5172,-3975,5234,-3264,5056,-2981,5169,-2085,5886,-1593,6009,-924,5887,-674,5758,-542,6068,
            216,6068,533,5624,479,5161,2418,4157,2948,3980,4320,3861,4810,3677,5530,2898,5820,2665,6656,2427,7191,1951,
            7603,1892,7981,1703,8048,1436,6493,-1555,6376,-2023,6376,-2841,6783,-3365,7696,-4111,3621,-8605,3077,-9028,2349,-9271,
            1741,-9210,896,-8969,-2152,-6518,-2921,-5749,-3751,-5571,-4532,-5151,-5491,-4492,-6210,-3772,-6577,-3283,-6577,-3119,-7333,-2886,
            -8175,-2225,-8543,-1857,-8605,-1480,-8363,-632,-8061,-148,-5677,2473,-5027,4071,
        },new int[]{
            3,1,2,50,3,4,8,6,7,6,8,9,9,10,11,9,12,13,18,16,17,19,
            20,21,24,22,23,21,24,25,28,29,30,33,31,32,30,33,34,27,35,36,36,37,
            38,42,39,40,40,41,42,47,44,46,44,45,46,44,47,48,1,50,0,6,9,5,
            12,9,11,16,18,15,22,24,21,27,28,30,31,33,30,49,38,39,44,48,43,42,
            48,49,1,3,50,13,5,9,49,13,14,25,18,19,19,21,25,35,27,30,35,30,
            34,49,39,42,43,48,42,50,4,49,49,5,13,18,25,15,15,25,26,27,36,26,
            38,49,36,5,49,4,15,26,14,14,36,49,36,14,26,
        });
        static readonly Shape Shops=new Shape(new short[]{
            -5434,2471,-4850,3906,-4801,4142,-4801,4383,-4741,4538,-4618,4621,-4507,4671,-4399,4692,-4291,4684,-4176,4646,-4101,4579,
            -4061,4479,-4023,4303,-3820,2932,-3731,2694,-3384,2147,-3185,2022,-2343,1916,-2098,1958,-1629,2193,-1450,2365,-1175,2870,
            -1087,3112,-1029,3405,-901,3585,-689,3694,-464,3704,481,3373,730,3358,1046,3428,1303,3456,1579,3456,1811,3413,
            2024,3321,2226,3278,2433,3278,2662,3291,4147,3439,4345,3418,4486,3347,4647,3222,5503,2373,5720,2246,6300,2080,
            6522,1958,6875,1645,7081,1543,7307,1510,7478,1463,7609,1398,7615,1250,6337,-1359,6248,-1602,6181,-1869,6150,-2125,
            6150,-2789,6230,-3021,6541,-3422,6723,-3606,7274,-4047,7288,-4224,3554,-8342,3365,-8518,3072,-8746,2846,-8867,2446,-9000,
            2194,-9028,1913,-9000,1659,-8952,1127,-8800,901,-8683,-1900,-6431,-2093,-6258,-2717,-5634,-2936,-5515,-3545,-5384,-3786,-5295,
            -4300,-5019,-4521,-4884,-5238,-4391,-5438,-4225,-5947,-3715,-6116,-3522,-6275,-3310,-6351,-3145,-6351,-3015,-6475,-2914,-7102,-2721,
            -7326,-2599,-8232,-1832,-8342,-1686,-8364,-1556,-8338,-1368,-8190,-850,-8087,-617,-7947,-393,-7792,-189,-5571,2255,
        },new int[]{
            5,3,4,12,5,6,9,11,8,11,9,10,6,11,12,25,23,24,23,25,26,31,
            33,30,33,31,32,39,37,38,37,39,40,45,43,44,50,47,48,48,49,50,58,59,
            60,67,62,63,67,63,64,67,65,66,62,67,68,68,69,70,19,54,73,77,75,76,
            17,77,78,85,80,81,85,81,82,85,83,84,95,88,94,91,89,90,89,91,92,88,
            93,94,87,96,86,12,3,5,11,7,8,1,12,13,23,26,22,22,26,27,30,33,
            29,37,40,36,43,45,42,47,50,46,61,58,60,62,68,61,67,64,65,55,72,54,
            75,77,74,17,80,85,83,85,82,93,88,89,89,92,93,16,97,15,3,12,2,11,
            6,7,22,27,21,29,33,28,41,36,40,51,46,50,61,57,58,61,68,70,97,16,
            86,96,88,95,2,12,1,0,13,14,20,21,27,19,33,34,51,36,41,46,51,45,
            61,56,57,18,74,17,86,16,85,88,96,87,13,0,1,28,20,27,52,36,51,45,
            51,42,61,55,56,17,85,16,97,86,96,15,0,14,20,28,19,36,52,35,41,42,
            51,71,61,70,80,17,79,0,15,97,33,19,28,35,52,34,61,71,55,79,17,78,
            53,34,52,72,55,71,77,17,74,34,53,19,73,54,72,74,18,73,54,19,53,19,
            73,18,
        });
        static readonly Shape Gallery=new Shape(new short[]{
            4429,3646,4673,3646,4906,3520,5388,2998,5578,2813,5730,2691,5969,2585,6473,2441,6767,2280,7046,2031,7277,1902,
            7490,1872,7680,1814,7862,1722,7965,1620,7995,1498,7930,1287,6539,-1389,6430,-1659,6369,-1902,6340,-2191,6340,-2682,
            6442,-2985,6655,-3259,6892,-3498,7518,-3999,7536,-4233,3712,-8451,3465,-8681,3192,-8894,2897,-9050,2508,-9180,2198,-9220,
            1894,-9189,1583,-9128,1079,-8984,779,-8829,-1994,-6599,-2250,-6370,-2782,-5838,-3072,-5680,-3570,-5573,-3890,-5456,-4362,-5201,
            -4655,-5022,-5326,-4561,-5589,-4342,-6062,-3870,-6271,-3631,-6453,-3388,-6541,-3227,-6541,-3136,-6705,-3042,-7152,-2904,-7452,-2747,
            -8016,-2304,-8239,-2110,-8421,-1928,-8524,-1752,-8554,-1570,-8521,-1317,-8377,-813,-8257,-530,-8105,-287,-7916,-43,-5762,2327,
            -5582,2613,-5055,3905,-4991,4195,-4991,4469,-4917,4674,-4765,4826,-4561,4913,-4287,4944,-4068,4915,-3886,4823,-3759,4612,
            -3419,3158,-3293,2859,-3110,2585,-2853,2428,-2417,2361,-2145,2393,-1932,2515,-1757,2719,-1605,3023,-1503,3316,-1442,3620,
            -1296,3853,-1052,4036,-833,4153,-620,4214,-359,4176,457,3832,747,3795,1020,3856,1313,3885,1647,3885,1954,3827,
            2258,3705,2536,3617,2809,3556,3112,3542,4141,3632,
        },new int[]{
            0,1,2,9,7,8,13,16,12,15,13,14,13,15,16,24,25,26,33,28,30,28,
            29,30,33,31,32,28,33,34,34,35,36,21,38,39,43,41,42,81,43,44,51,46,
            47,51,47,48,51,49,50,64,53,54,61,55,56,59,57,58,57,59,60,55,62,63,
            54,63,64,71,69,70,69,71,72,76,73,74,74,75,76,89,87,88,92,89,90,90,
            91,92,99,95,96,99,97,98,3,103,0,0,2,3,7,9,6,12,16,11,10,16,
            17,27,24,26,28,34,27,33,30,31,27,36,37,41,43,40,81,46,51,49,51,48,
            63,54,55,57,60,56,55,61,62,69,72,68,68,73,76,87,89,86,86,89,92,97,
            99,96,103,3,102,17,6,9,11,16,10,27,23,24,27,34,36,46,81,45,53,64,
            52,61,56,60,73,68,72,67,76,77,93,86,92,95,99,94,4,102,3,17,9,10,
            102,18,101,27,22,23,38,21,37,45,81,44,52,64,51,76,67,68,66,77,78,86,
            93,85,94,99,100,17,4,5,6,17,5,27,21,22,65,51,64,81,51,80,77,66,
            67,85,93,84,19,100,101,4,17,102,20,83,19,37,21,27,82,40,81,79,66,78,
            94,84,93,18,102,17,40,82,39,39,20,21,66,79,65,84,94,83,100,83,94,83,
            39,82,80,65,79,19,101,18,51,65,80,100,19,83,43,81,40,39,83,20,
        });
        static readonly Shape Tower=new Shape(new short[]{
            -5931,188,-5779,188,-5589,129,-5346,8,-5104,-134,-4102,-803,-3871,-992,-3188,-1674,-3024,-1897,-2902,-2140,-2844,-2316,
            -2844,-2437,-2902,-2525,-3024,-2586,-3141,-2601,-3262,-2570,-3379,-2658,-3501,-2871,-3472,-3046,-3289,-3198,-3202,-3315,-3202,-3406,
            -3285,-3575,-3476,-3862,-3443,-4081,-2722,-4667,-2576,-4820,-2515,-4942,-2486,-5074,-2486,-5226,-2530,-5357,-2621,-5479,-2782,-5581,
            -3025,-5672,-3286,-5673,-3595,-5580,-3870,-5466,-4381,-5191,-4637,-5035,-5344,-4549,-5568,-4352,-6441,-3383,-6512,-3169,-6451,-2956,
            -6378,-2839,-6287,-2809,-6214,-2794,-6153,-2794,-6002,-2882,-5589,-3183,-5380,-3154,-5197,-2911,-5235,-2711,-5880,-2281,-5927,-2069,
            -5724,-1730,-5759,-1502,-6071,-1224,-6242,-1037,-6363,-854,-6451,-693,-6512,-541,-6526,-395,-6496,-243,-6438,-112,-6346,10,
            -6229,98,-6077,158,
        },new int[]{
            0,1,2,57,4,56,16,6,7,15,7,8,13,10,12,10,11,12,10,15,9,21,
            19,20,19,21,22,27,32,26,32,27,28,28,29,30,28,31,32,25,33,34,25,35,
            36,24,37,38,50,39,40,48,42,43,45,43,44,48,45,46,46,47,48,55,53,54,
            0,60,67,67,60,64,63,61,62,60,63,64,64,65,66,60,2,59,58,3,57,55,
            5,6,14,10,13,15,10,14,19,22,18,26,32,25,31,28,30,25,34,35,39,23,
            38,48,43,45,42,48,41,53,55,52,2,60,0,61,63,60,67,64,66,56,4,5,
            9,15,8,18,22,23,33,25,32,24,36,37,49,41,48,5,55,56,59,3,58,3,
            59,2,7,15,16,39,50,23,36,24,25,41,49,40,4,57,3,23,51,18,38,23,
            24,40,49,50,6,52,55,51,23,50,52,17,51,6,16,52,18,51,17,17,52,16,
        });
        static readonly Shape Lagoon=new Shape(new short[]{
            -2341,1059,-2159,1241,-1987,1389,-1813,1513,-1641,1611,-1459,1689,-1251,1763,-1002,1837,-719,1911,-381,1989,-86,2039,
            188,2063,433,2063,667,2037,912,2024,1186,2024,1481,2037,1819,2063,2108,2076,2370,2076,2596,2063,2804,2037,
            2994,1994,3181,1932,3359,1852,3541,1748,3683,1632,3795,1495,3874,1341,3926,1159,3933,975,3896,776,3815,567,
            3685,333,3538,142,3364,-20,3167,-148,2933,-252,2766,-410,2654,-635,2600,-918,2600,-1282,2570,-1559,2508,-1771,
            2415,-1911,2285,-1989,2138,-2020,1964,-2008,1767,-1952,1533,-1848,1300,-1762,1051,-1687,793,-1626,507,-1574,243,-1513,
            -19,-1438,-270,-1352,-530,-1248,-763,-1138,-988,-1013,-1196,-878,-1404,-722,-1588,-569,-1763,-407,-1922,-241,-2078,-59,
            -2207,107,-2319,269,-2411,422,-2489,578,-2502,731,-2453,893,
        },new int[]{
            4,65,3,64,4,5,63,5,6,61,7,8,14,54,13,54,14,53,35,22,34,34,
            22,33,25,32,24,32,25,31,31,26,28,26,27,28,28,29,30,24,33,23,20,37,
            19,19,37,18,43,47,42,45,43,44,43,45,46,42,48,41,58,10,57,10,58,9,
            8,60,61,8,59,60,6,62,63,5,63,64,1,67,0,0,67,68,71,69,70,68,
            71,0,3,65,2,62,6,7,55,13,54,22,35,21,33,24,32,26,31,25,31,28,
            30,37,21,36,48,42,47,43,46,47,11,57,10,9,59,8,7,61,62,67,1,66,
            69,71,68,2,66,1,56,13,55,21,37,20,23,33,22,36,21,35,49,41,48,12,
            56,11,59,9,58,2,65,66,57,11,56,18,37,17,38,17,37,41,49,40,13,56,
            12,4,64,65,17,38,16,16,38,15,50,40,49,52,39,51,15,39,14,39,15,38,
            51,40,50,40,51,39,52,14,39,53,14,52,
        });

        // Use one surveyed reservation for the residential and retail shells.
        // The district uses this same boundary to exclude ordinary parcels
        // and trim mapped paths that would pass through the ground floor.
        internal static readonly SurveyMark Site=new SurveyMark("IONOrchard","ION Orchard and The Orchard Residences",
            "Singapore",1.3041,103.832,101,218,56,Skin.Curtain,0x7595a4,0,-18,8,Boundary.Survey,Boundary.Cap);
    }
}
