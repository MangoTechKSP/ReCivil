using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    /// <summary>Conservative rectangular rooftop proposals from north-up RGB24 imagery.</summary>
    public static class RoofDetector {
        public static List<Feature> Detect(Grid g,byte[] rgb,int size) {
            if(g==null)throw new ArgumentNullException("g");
            if(size<512 || size>2048)throw new ArgumentOutOfRangeException("size");
            if(rgb==null || rgb.Length!=size*size*3)throw new ArgumentException("Expected packed RGB24 data","rgb");
            return new Detector(rgb,size,g.Size).Find();
        }

        // Sentinel-2 imagery has 10 m native samples even when WMS returns a
        // finer raster. A roof must span at least two native samples per side.
        public static List<Feature> DetectSatellite(Grid g,byte[] rgb,int size) {
            var sites=Detect(g,rgb,size);
            var cover=g.Cover;
            sites.RemoveAll(feature=>{
                var ring=feature.Paths[0];
                var longEdge=ring[1]-ring[0];
                var crossEdge=ring[3]-ring[0];
                float width=longEdge.magnitude,depth=crossEdge.magnitude;
                if(width<20 || depth<20 || width*depth<500 || Math.Max(width,depth)>3*Math.Min(width,depth))
                    return true;
                // WorldCover and tile-local metres both count rows from the south.
                // Capture the optional layer once because district construction
                // releases its own reference on a separate worker.
                if(cover==null || cover.Length!=256*256)return false;
                int built=0;
                for(int row=1;row<=3;row++){
                    for(int col=1;col<=3;col++){
                        Vector2 point=ring[0]+.25f*(row*crossEdge+col*longEdge);
                        int x=(int)((point.x/g.Size+.5f)*256);
                        int y=(int)((point.y/g.Size+.5f)*256);
                        if(x<0 || x>=256 || y<0 || y>=256)return true;
                        byte land=cover[y*256+x];
                        if(land==80 || land==95)return true;
                        if(land==50)built++;
                    }
                }
                return built<5;
            });
            return sites;
        }

        struct Roof {
            public float Cos,Sin,X,Y,Width,Depth,Score;
            // Pixel coordinates have their origin in the top left. Flip north
            // once, here, to match clockwise outer rings from the vector reader.
            public Vector2 Corner(float u,float v,float step,int size) {
                return new Vector2((X+Cos*u-Sin*v-size*.5f)*step,(size*.5f-Y-Sin*u-Cos*v)*step);
            }
        }

        sealed class Detector {
            const int Limit=2048;
            readonly int size;
            readonly float step;
            readonly byte[] rgb,values;
            int[] queue;
            int queueMask;
            readonly int minPixels,maxPixels;
            readonly int[] rowLeft,rowRight;
            readonly Vector2[] spans;
            static readonly Vector2[] bearings=Bearings();
            static Vector2[] Bearings(){
                var a=new Vector2[90];
                for(int i=0;i<a.Length;i++)a[i]=new Vector2(
                    (float)Math.Cos(i*Math.PI/180),(float)Math.Sin(i*Math.PI/180));
                return a;
            }
            readonly List<Roof> accepted=new List<Roof>();

            public Detector(byte[] rgb,int size,float metres) {
                this.rgb=rgb;
                this.size=size;
                step=metres/size;
                values=new byte[size*size];
                rowLeft=new int[size];rowRight=new int[size];spans=new Vector2[2*size];
                minPixels=Math.Max(13,Math.Min(44,(int)(170/(step*step))));
                maxPixels=Math.Min(65536,(int)(6000/(step*step)));
                // Keep enough data to fit every admissible component. Oversized
                // components reuse the buffer as a ring while draining the flood.
                int capacity=256;
                while(capacity<maxPixels)capacity*=2;
                queue=new int[capacity];
                queueMask=queue.Length-1;
            }

            static int Light(byte[] rgb,int i) {
                return (rgb[i]*3+rgb[i+1]*4+rgb[i+2])>>3;
            }
            void Classify() {
                for(int p=0;p<values.Length;p++){
                    int i=3*p;
                    int red=rgb[i],green=rgb[i+1],blue=rgb[i+2];
                    int level=(red*3+green*4+blue)>>3;
                    // Neutral metal, concrete and tile. Reject vegetation, tinted
                    // water, deep shadows, saturated playing surfaces and no-data.
                    if(level<67 || level>249 || green>red+9 || blue>red+27 || blue>green+24)continue;
                    if(2*green-red-blue>20 || red-blue>118 || red-green>87 || green-blue>48)continue;
                    if(blue<39 || green<57)continue;
                    values[p]=(byte)level;
                }
            }
            public List<Feature> Find() {
                Classify();
                for(int i=0;i<values.Length;i++){
                    if(values[i]==0)continue;
                    Flood(i);
                }
                accepted.Sort((a,b)=>b.Score.CompareTo(a.Score));
                int count=Math.Min(Limit,accepted.Count);
                var result=new List<Feature>(count);
                for(int i=0;i<count;i++){
                    Roof roof=accepted[i];
                    float u=roof.Width*.5f,v=roof.Depth*.5f;
                    var feature=new Feature{Layer="building",Type=3,FromImage=true};
                    feature.Paths.Add(new List<Vector2>(4){
                        roof.Corner(-u,-v,step,size),roof.Corner(u,-v,step,size),
                        roof.Corner(u,v,step,size),roof.Corner(-u,v,step,size)
                    });
                    // Leave H unset for LiDAR or District's neighborhood estimate.
                    result.Add(feature);
                }
                return result;
            }

            void Visit(int pixel,int low,int high,ref int tail){
                int light=values[pixel];
                if(light<low || light>high)return;
                values[pixel]=0;
                queue[tail++ & queueMask]=pixel;
            }
            void Flood(int start) {
                int seed=values[start];
                values[start]=0;
                int head=0,tail=1;
                queue[0]=start;
                bool border=false;
                double sum=0,squares=0;
                while(head<tail){
                    if(tail-head>queue.Length-4){
                        var larger=new int[queue.Length*2];
                        for(int j=head;j<tail;j++)larger[j&(larger.Length-1)]=queue[j&queueMask];
                        queue=larger;
                        queueMask=larger.Length-1;
                    }
                    int p=queue[head++ & queueMask];
                    int x=p%size,y=p/size;
                    if(x==0 || y==0 || x==size-1 || y==size-1)border=true;
                    int m=Light(rgb,3*p);
                    sum+=m;
                    squares+=m*m;
                    int low=Math.Max(seed-37,m-22),high=Math.Min(seed+37,m+22);
                    if(x>0)Visit(p-1,low,high,ref tail);
                    if(x+1<size)Visit(p+1,low,high,ref tail);
                    if(y>0)Visit(p-size,low,high,ref tail);
                    if(y+1<size)Visit(p+size,low,high,ref tail);
                }
                if(border || tail<minPixels || tail>maxPixels)return;
                double mean=sum/tail;
                double variance=squares/tail-mean*mean;
                if(variance>460)return;
                Roof roof=Fit(tail);
                if(roof.Width<=0)return;
                float width=Math.Min(roof.Width,roof.Depth);
                float length=Math.Max(roof.Width,roof.Depth);
                float area=width*length;
                float occupancy=tail/area;
                if(width<3.5f || width*step<4.7f || length*step>130 || length>4.2f*width)return;
                float squareMetres=area*step*step;
                if(squareMetres<45 || squareMetres>6000 || occupancy<.67f)return;
                float dx=(roof.Cos*roof.Width+roof.Sin*roof.Depth)*.5f;
                float dy=(roof.Sin*roof.Width+roof.Cos*roof.Depth)*.5f;
                if(roof.X-dx<2 || roof.Y-dy<2 || roof.X+dx>=size-2 || roof.Y+dy>=size-2)return;
                if(!Outline(ref roof,(float)mean,occupancy) || HasCourtLines(roof,(float)mean))return;
                // A rectangular perimeter around a large dark or vegetated
                // courtyard must not become a slab over its open center.
                if(occupancy<.94f && width>=7){
                    int gaps=0;
                    for(int j=-2;j<=2;j++)for(int k=-2;k<=2;k++){
                        int p=Sample(roof,k*roof.Width*.115f,j*roof.Depth*.115f);
                        if(Light(rgb,p)<mean-55 || rgb[p+1]>rgb[p]+15)gaps++;
                    }
                    if(gaps>=13)return;
                }
                accepted.Add(roof);
            }

            // Every directional extremum of a component occurs at one of
            // the two ends of a scanline. Compute these once. A full axis-
            // aligned rectangle needs no angular sweep at all.
            Roof Fit(int count){
                int top=size,bottom=-1,l=size,r=-1;
                for(int i=0;i<count;i++){
                    int pixel=queue[i],y=pixel/size,x=pixel-y*size;
                    if(rowRight[y]==0){
                        rowLeft[y]=rowRight[y]=x; // border components have already been rejected
                        if(y<top)top=y;if(y>bottom)bottom=y;
                    }else{
                        if(x<rowLeft[y])rowLeft[y]=x;
                        if(x>rowRight[y])rowRight[y]=x;
                    }
                    if(x<l)l=x;if(x>r)r=x;
                }
                int n=0;
                for(int y=top;y<=bottom;y++){
                    if(rowRight[y]==0)continue;
                    spans[n++]=new Vector2(rowLeft[y],y);
                    if(rowLeft[y]!=rowRight[y])spans[n++]=new Vector2(rowRight[y],y);
                    rowRight[y]=0;
                }
                var best=new Roof{X=(l+r+1)*.5f,Y=(top+bottom+1)*.5f,Width=r-l+1,Depth=bottom-top+1,Cos=1};
                float area=best.Width*best.Depth;
                if(area==count || Math.Min(best.Width,best.Depth)<3)return best;
                int winner=0;
                for(int i=5;i<90;i+=5)if(Measure(n,i,ref best,ref area))winner=i;
                // The final four tests remove up to 2.5 degrees of quantization,
                // particularly visible on diagonally aligned warehouse rows.
                for(int k=-2;k<=2;k++)if(k!=0)Measure(n,(winner+k+90)%90,ref best,ref area);
                return best;
            }
            bool Measure(int count,int index,ref Roof best,ref float area){
                float c=bearings[index].x,s=bearings[index].y;
                float left=float.MaxValue,right=float.MinValue,top=float.MaxValue,bottom=float.MinValue;
                for(int j=0;j<count;j++){
                    float x=spans[j].x,y=spans[j].y;
                    float u=c*x+s*y,v=c*y-s*x;
                    if(u<left)left=u;
                    if(u>right)right=u;
                    if(v<top)top=v;
                    if(v>bottom)bottom=v;
                }
                float w=right-left+1,h=bottom-top+1;
                if(w*h>=area)return false;
                area=w*h;best.Cos=c;best.Sin=s;best.Width=w;best.Depth=h;
                best.X=.5f+.5f*(c*(left+right)-s*(top+bottom));
                best.Y=.5f+.5f*(s*(left+right)+c*(top+bottom));
                return true;
            }

            int Sample(Roof r,float u,float v) {
                int x=(int)(r.X+r.Cos*u-r.Sin*v);
                int y=(int)(r.Y+r.Sin*u+r.Cos*v);
                return (y*size+x)*3;
            }
            // Tennis and basketball courts can have a tile-like red or grey
            // surface. Long painted lines crossing the interior are a veto.
            bool HasCourtLines(Roof roof,float mean){
                float length=Math.Max(roof.Width,roof.Depth)*step;
                float width=Math.Min(roof.Width,roof.Depth)*step;
                if(length<19 || length>45 || width<9 || width>24 || mean>166)return false;
                if(Math.Min(roof.Width,roof.Depth)<6)return false;
                int rows=0,columns=0;
                for(int i=0;i<15;i++){
                    float line=(i-7)*.054f;
                    int row=0,column=0;
                    for(int j=0;j<11;j++){
                        float t=(j-5)*.07f;
                        if(Light(rgb,Sample(roof,t*roof.Width,line*roof.Depth))>mean+52)row++;
                        if(Light(rgb,Sample(roof,line*roof.Width,t*roof.Depth))>mean+52)column++;
                    }
                    if(row>=7)rows++;
                    if(column>=7)columns++;
                }
                return rows>=1 || columns>=1;
            }
            bool Outline(ref Roof r,float mean,float occupancy){
                int supported=0,darker=0,total=0,edges=0;
                for(int side=0;side<4;side++){
                    bool horizontal=side<2;
                    float length=horizontal?r.Width:r.Depth;
                    float depth=horizontal?r.Depth:r.Width;
                    int samples=Math.Min(20,Math.Max(4,(int)length));
                    int sign=side%2==0?1:-1;
                    int strong=0;
                    for(int j=0;j<samples;j++){
                        float across=((j+.5f)/samples-.5f)*length*.9f;
                        float inside=sign*(depth*.5f-1);
                        float outside=sign*(depth*.5f+1.35f);
                        int a=horizontal?Sample(r,across,inside):Sample(r,inside,across);
                        int b=horizontal?Sample(r,across,outside):Sample(r,outside,across);
                        // Decoder zeros denote missing or transparent imagery.
                        // They cannot provide contrast or shadow evidence.
                        if((rgb[b]|rgb[b+1]|rgb[b+2])==0 || (rgb[a]|rgb[a+1]|rgb[a+2])==0)continue;
                        int inner=Light(rgb,a),outer=Light(rgb,b);
                        if(Math.Abs(inner-mean)>42)continue;
                        if(inner-outer>24)darker++;
                        int change=Math.Abs(rgb[a]-rgb[b])+Math.Abs(rgb[a+1]-rgb[b+1])+Math.Abs(rgb[a+2]-rgb[b+2]);
                        if(change>=75)strong++;
                    }
                    if(strong*2>=samples)supported++;
                    edges+=strong;
                    total+=samples;
                }
                // Open asphalt has little relief. Require either a shadow margin
                // or an unusually clean bright outline with four supported sides.
                if(supported<3 || edges<total*.59f)return false;
                if(darker<total*.16f && !(mean>=125 && occupancy>.85f && supported==4))return false;
                if(mean<97 && darker<total*.31f)return false;
                r.Score=.5f*occupancy+(.34f*edges+.16f*darker)/total;
                return r.Score>=.67f;
            }
        }
    }
}

