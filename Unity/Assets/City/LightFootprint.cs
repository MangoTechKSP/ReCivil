using System;
using System.Collections.Generic;

namespace ReCivil {
    // Worker-owned R8 coverage. Pixel (0,0) is the southwest corner.
    public sealed class LightFootprint {
        public const double Solid=500, Outer=530;
        // Zero denotes empty space. A seed has value one, its neighbours
        // store one plus their horizontal distance. The 4K case needs 32 MiB.
        const ushort Seed=1;
        readonly int size,stride,border;
        readonly double metres,radiusPixels,lon,sinLat,cosLat;
        readonly byte[] image;
        readonly ushort[] distances;
        readonly int[] sites,costs,low,high;
        readonly double[] starts;
        bool dirty;
        double tileScale,mercator,delta;
        struct Point { public double X,Y; }
        struct Edge { public Point A,B; public double Slope; }
        Edge[] edges=new Edge[16];
        double[] crossings=new double[16];
        int count,first,last;

        // A single Mirage worker owns this storage until the R8 upload completes.
        // At 4096px this avoids about 48 MiB of garbage per moving snapshot.
        public sealed class Buffers {
            internal ushort[] Distances;
            internal byte[] Pixels;
        }
        public LightFootprint(int size,double centreLat,double centreLon,double sideMetres)
            :this(size,centreLat,centreLon,sideMetres,new Buffers()){}
        public LightFootprint(int size,double centreLat,double centreLon,double sideMetres,Buffers reuse){
            if(size<1)throw new ArgumentOutOfRangeException(nameof(size));
            if(!(sideMetres>0)||double.IsInfinity(sideMetres))throw new ArgumentOutOfRangeException(nameof(sideMetres));
            this.size=size;
            metres=sideMetres/size;
            radiusPixels=Grid.R/metres;
            lon=centreLon;
            sinLat=Math.Sin(centreLat*Grid.Rad);
            cosLat=Math.Cos(centreLat*Grid.Rad);
            // Padding keeps the blur continuous even for lots just outside
            // this texture. Bound scratch space for very small preview areas.
            border=(int)Math.Min(1536,Math.Ceiling(Outer/metres)+1);
            stride=checked(size+2*border);
            int n=checked(stride*stride);
            if(reuse.Distances==null || reuse.Distances.Length<n || reuse.Distances.Length/2>n)
                reuse.Distances=new ushort[n];
            else Array.Clear(reuse.Distances,0,n);
            distances=reuse.Distances;
            sites=new int[stride];
            costs=new int[stride];
            low=new int[stride];high=new int[stride];
            starts=new double[stride];
            if(reuse.Pixels==null || reuse.Pixels.Length!=size*size)
                reuse.Pixels=new byte[checked(size*size)];
            else Array.Clear(reuse.Pixels,0,reuse.Pixels.Length);
            image=reuse.Pixels;
            for(int i=0;i<stride;i++)low[i]=stride;
        }

        // Invert Grid.Local's scaled Web Mercator coordinates, then take the
        // dot products with east and north at the mask centre. The longitude
        // difference is periodic, including where the date line crosses a lot.
        Point Project(double x,double z){
            double e=mercator*Math.Exp(z*tileScale);
            double inv=1/(e*e+1),c=2*e*inv,s=1-2*inv;
            double d=delta+x*tileScale;
            return new Point {
                X=stride*.5+radiusPixels*c*Math.Sin(d),
                Y=stride*.5+radiusPixels*(cosLat*s-sinLat*c*Math.Cos(d))
            };
        }
        public void Draw(Grid grid,Housing housing,HashSet<int> destroyed,bool blocks){
            if(housing==null||housing.All.Count==0)return;
            tileScale=2*Math.PI/(Grid.N*(double)grid.Size);
            double lat=grid.Lat*Grid.Rad;
            mercator=(1+Math.Sin(lat))/grid.Cos;
            delta=(grid.Lon-lon)*Grid.Rad;
            if(sinLat*Math.Sin(lat)+cosLat*grid.Cos*Math.Cos(delta)<=0)return;
            foreach(var lot in housing.All){
                if((!blocks&&lot.Shell==null)||(destroyed!=null&&destroyed.Contains(lot.Stamp)))continue;
                if(lot.Shell!=null){
                    // A shell's broad phase is a box. Only mesh faces should
                    // darken the ground, including thin bridges and open rings.
                    foreach(var f in lot.Shell.Debris){
                        Point a=Project(f.A.x,f.A.z),b=Project(f.B.x,f.B.z),c=Project(f.C.x,f.C.z);
                        Begin();
                        Add(a,b); Add(b,c); Add(c,a);
                        Fill();
                    }
                }else{
                    Begin();
                    foreach(var ring in lot.Rings){
                        if(ring.Length<3)continue;
                        Point start=Project(ring[0].x,ring[0].y),a=start;
                        for(int i=1;i<ring.Length;i++){
                            Point b=Project(ring[i].x,ring[i].y);
                            Add(a,b); a=b;
                        }
                        Add(a,start);
                    }
                    Fill();
                }
            }
        }
        void Begin(){count=0;first=stride;last=-1;}
        void Add(Point a,Point b){
            if(a.Y>b.Y){var t=a;a=b;b=t;}
            if(a.Y>=stride||b.Y<0)return;
            int y0=(int)Math.Max(0,Math.Floor(a.Y)),y1=(int)Math.Min(stride-1,Math.Floor(b.Y));
            if(a.Y==b.Y){
                Span(y0,a.X,b.X);
                return;
            }
            double slope=(b.X-a.X)/(b.Y-a.Y);
            // Trace every cell touched by the edge, not just row centres.
            // A subpixel shack or a vertical facade must leave a seed.
            if((a.X>=0||b.X>=0)&&(a.X<stride||b.X<stride)){
                double prev=a.X+(Math.Max(y0,a.Y)-a.Y)*slope;
                for(int y=y0;y<=y1;y++){
                    double x=(y+1>=b.Y)?b.X:a.X+(y+1-a.Y)*slope;
                    Span(y,prev,x);
                    prev=x;
                }
            }
            if(count==edges.Length){
                Array.Resize(ref edges,count*2);
                Array.Resize(ref crossings,count*2);
            }
            edges[count++]=new Edge{A=a,B=b,Slope=slope};
            first=Math.Min(first,y0);last=Math.Max(last,y1);
        }
        void Span(int y,double a,double b){
            if(a>b){double t=a;a=b;b=t;}
            if(b<0||a>=stride)return;
            int start=(int)Math.Max(a,0),end=(int)Math.Min(b,stride-1);
            low[y]=Math.Min(low[y],start);high[y]=Math.Max(high[y],end);
            int row=y*stride;
            for(int i=start;i<=end;i++)distances[row+i]=Seed;
            dirty=true;
        }
        void Fill(){
            // All rings of one lot participate in one even-odd scan.
            // Reversing a courtyard ring cannot change its occupancy.
            for(int y=first;y<=last;y++){
                int n=0;
                double mid=y+.5;
                for(int i=0;i<count;i++){
                    var edge=edges[i];
                    if(mid<edge.A.Y||mid>=edge.B.Y)continue;
                    double x=edge.A.X+(mid-edge.A.Y)*edge.Slope;
                    int k=n++;
                    while(k>0&&crossings[k-1]>x){crossings[k]=crossings[k-1];k--;}
                    crossings[k]=x;
                }
                for(int i=1;i<n;i+=2)Span(y,crossings[i-1],crossings[i]);
            }
        }

        public byte[] Finish(){
            if(!dirty)return image;
            // Exact separable Euclidean transform. A chamfer approximation can
            // expose several metres of the protected zone on diagonal streets.
            // Only actual seeds are one, so later Draw calls can safely add lots.
            var d=distances;
            int firstRow=stride,lastRow=-1,firstCol=stride,lastCol=-1;
            for(int y=0;y<stride;y++){
                if(low[y]>high[y])continue;
                firstRow=Math.Min(firstRow,y);lastRow=y;
                int lo=Math.Max(0,low[y]-border),hi=Math.Min(stride-1,high[y]+border);
                firstCol=Math.Min(firstCol,lo);lastCol=Math.Max(lastCol,hi);
                int start=y*stride+lo,end=y*stride+hi,lastSeed=start-border-1;
                for(int i=start;i<=end;i++){
                    if(d[i]==Seed){lastSeed=i;continue;}
                    int dx=i-lastSeed;
                    d[i]=(ushort)(dx>border?0:dx+1);
                }
                lastSeed=end+border+1;
                for(int i=end;i>=start;i--){
                    if(d[i]==Seed){lastSeed=i;continue;}
                    int dx=lastSeed-i;
                    if(dx<=border && (d[i]==0 || d[i]>dx+1))d[i]=(ushort)(dx+1);
                }
            }
            double solid2=Solid*Solid/(metres*metres),outer2=Outer*Outer/(metres*metres);
            for(int x=Math.Max(0,firstCol-border);x<size && x+border<=lastCol;x++){
                // The lower envelope of dx²+(y-site)² gives the nearest occupied
                // pixel down each column. Reuse the same two O(stride) work arrays.
                int col=x+border,top=-1;
                for(int y=firstRow;y<=lastRow;y++){
                    int dx=d[col+y*stride]-1;
                    if(dx<0)continue;
                    int cost=dx*dx;
                    if(cost>=outer2)continue;
                    double cut=double.NegativeInfinity;
                    while(top>=0){
                        int prev=sites[top];
                        cut=.5*((y+prev)+(double)(cost-costs[top])/(y-prev));
                        if(cut>starts[top])break;
                        top--;
                    }
                    sites[++top]=y;
                    costs[top]=cost;
                    starts[top]=top==0?double.NegativeInfinity:cut;
                }
                if(top<0)continue;
                int k=0,begin=Math.Max(border,sites[0]-border),end=Math.Min(border+size,sites[top]+border+1);
                for(int y=begin,output=x+(begin-border)*size;y<end;y++,output+=size){
                    while(k<top && starts[k+1]<=y)k++;
                    int dy=y-sites[k],squared=dy*dy+costs[k];
                    if(squared<=solid2)image[output]=255;
                    else if(squared>=outer2)image[output]=0;
                    else{
                        double t=(Outer-Math.Sqrt(squared)*metres)/(Outer-Solid);
                        image[output]=(byte)(255*t*t*(3-2*t)+.5);
                    }
                }
            }
            dirty=false;
            return image;
        }
    }
}
