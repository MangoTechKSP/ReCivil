using System;
using System.Collections.Generic;
using UnityEngine;
using static ReCivil.Batch;

namespace ReCivil
{
    public sealed partial class District
    {
        public const int Pixels=1024;
        public const byte Block=1, Meadow=2, Forest=4, Urban=8, Water=16,Verge=128;
        public readonly byte[] Mask;
        // Distant parcels only query three predicates. These temporary bit planes
        // are allocated on first use and discarded before the district is uploaded.
        uint[] urbanBits,blockedBits,vergeBits,forestBits,meadowBits;
        bool backdrop;
        public Canopy Backdrop { get; private set; }
        public List<Driver> ParkedCars { get; private set; }
        bool imageParcels,streamedParcels;
        public readonly Grid G;
        internal RoadSpans RoadIndex;
        internal bool InstanceLamps;
        public readonly Batch Buildings=new Batch(),Roads=new Batch(),Details=new Batch(),Icons=new Batch();
        public readonly Batch Pads=new Batch();
        public string SiteError;
        public int StreamedBuildings,Lamps,LoadedModels;
        public readonly Batch FarIcons=new Batch(),Glazing=new Batch();
        public sealed class Structure {
            public int LotId;
            public bool KeepGlass;
            public Batch Near=new Batch(),Glass=new Batch();
            public readonly Batch Far=new Batch();
        }
        public readonly List<Structure> Structures=new List<Structure>();
        static readonly Batch EmptyGlass=new Batch();
        public void Register(Structure part,string name,float ground){
            var shell=G.Distant && part.Far.Triangles>0
                ?new LandmarkShell(name,part.Far,part.Far,part.KeepGlass?part.Glass:EmptyGlass)
                :new LandmarkShell(name,part.Near,part.Far,part.Glass);
            part.LotId=Housing.AddLandmark(shell,ground);
            Structures.Add(part);
        }
        public readonly List<Plant> Plants=new List<Plant>();
        public List<Gardens.Sprig> Understory;
        public readonly Housing Housing;
        public int Inferred;
        public Traffic Flow;
        public Walkers Walkers;
        public Canopy Canopy;
        public int Count,Measured,Estimated,Routes,Special,Laser,Registered;
        readonly List<Mark> localMarks=new List<Mark>();
        readonly float half,scale;
        readonly float[] sums=new float[64];
        readonly int[] counts=new int[64];
        public District(Grid g) {
            G=g;half=g.Size*.5f;scale=Pixels/g.Size;Housing=new Housing(g.Size);
            oldBeijing=g.Lat>39.86 && g.Lat<39.97 && g.Lon>116.33 && g.Lon<116.45;
            if(oldBeijing)palaceOrigin=g.Local(39.915833,116.390830);
            if(!g.Distant)Mask=new byte[Pixels*Pixels];
            foreach(var l in Landmark.Around(g)) {
                if(l.ModernPlaza && g.Historic)continue;
                var centre=g.Local(l.Lat,l.Lon);
                var radius=Vector2.one*l.Radius;
                if(PlacedSite.Cleared(g,centre-radius,centre+radius))continue;
                // Include the tile buffer. In particular, the eastern foot of Tokyo
                // Tower crosses the tile seam even though the tower centre does not.
                if(Mathf.Max(Math.Abs(centre.x),Math.Abs(centre.y))<half+SiteReach(l)+g.Size/16)localMarks.Add(l);
            }
            if(g.Historic)foreach(var t in Classic.Towers){
                var centre=g.Local(t.Lat,t.Lon);
                var radius=Vector2.one*t.Radius;
                if(!PlacedSite.Cleared(g,centre-radius,centre+radius) && centre.magnitude<g.Size*.72f+105)localMarks.Add(t);
            }
        }
        public byte Zone(Vector2 p) {
            int x=(int)((p.x+half)*scale),y=(int)((p.y+half)*scale);
            if(x<0||y<0||x>=Pixels||y>=Pixels)return Block;
            return ZoneAt(x,y);
        }
        byte ZoneAt(int x,int y){
            int pixel=y*Pixels+x;
            if(Mask!=null)return Mask[pixel];
            // Match the near grid's cover and orthophoto precedence without
            // expanding the 256x256 land cover into a separate full-size texture.
            int cover=G.Cover==null?0:G.Cover[(y>>2)*256+(x>>2)];
            int ortho=G.Ortho==null?0:G.Ortho[pixel];
            int word=pixel>>5;
            uint bit=1u<<(pixel&31);
            byte zone=0;
            if(cover==50 || (urbanBits!=null && (urbanBits[word]&bit)!=0))zone|=Urban;
            if((cover==80 && ortho!=1) || (blockedBits!=null && (blockedBits[word]&bit)!=0))zone|=Block;
            bool forest=ortho==1 || (ortho!=3 && (cover==10 || cover==95 ||
                forestBits!=null && (forestBits[word]&bit)!=0));
            if(forest)zone|=Forest;
            if(ortho==3 || meadowBits!=null && (meadowBits[word]&bit)!=0)zone|=Meadow;
            if(forest || ortho==2 || (vergeBits!=null && (vergeBits[word]&bit)!=0))zone|=Verge;
            return zone;
        }
        static void MarkSpan(ref uint[] plane,int first,int last){
            if(plane==null)plane=new uint[Pixels*Pixels/32];
            int start=first>>5,end=last>>5;
            uint left=uint.MaxValue<<(first&31),right=uint.MaxValue>>(31-(last&31));
            if(start==end){plane[start]|=left&right;return;}
            plane[start]|=left;
            for(int w=start+1;w<end;w++)plane[w]=uint.MaxValue;
            plane[end]|=right;
        }
        void Span(int row,float a,float b,byte bits,bool openGround=false) {
            int l=Math.Max(0,(int)((a+half)*scale)),r=Math.Min(Pixels-1,(int)((b+half)*scale));
            if(Mask==null){
                if(l>r)return;
                int first=row*Pixels+l,last=row*Pixels+r;
                if(bits==Urban)MarkSpan(ref urbanBits,first,last);
                else if(bits==Block || bits==Water)MarkSpan(ref blockedBits,first,last);
                else if(bits==Forest)MarkSpan(ref forestBits,first,last);
                else if(bits==Meadow)MarkSpan(ref meadowBits,first,last);
                else if(bits==Verge)MarkSpan(ref vergeBits,first,last);
                return;
            }
            if(openGround){
                // Remove only the inferred canopy. Retain every safety mask.
                for(int k=row*Pixels+l,end=row*Pixels+r;k<=end;k++)Mask[k]=(byte)((Mask[k]&~Forest)|bits);
            }else for(int x=l;x<=r;x++)Mask[row*Pixels+x]|=bits;
        }
        internal void Circle(Vector2 p,float rad,byte bits) {
            if(G.Distant && !imageParcels && !backdrop)return;
            int l=Math.Max(0,(int)((p.y-rad+half)*scale)),r=Math.Min(Pixels-1,(int)((p.y+rad+half)*scale));
            for(int i=l;i<=r;i++) {
                float dz=(i+.5f)/scale-half-p.y;
                float dx=Mathf.Sqrt(Mathf.Max(0,rad*rad-dz*dz));Span(i,p.x-dx,p.x+dx,bits);
            }
        }
        struct Edge {
            public float lo,hi,x,slope;
            public float X(float y)=>x+(y-lo)*slope;
            public Edge(Vector2 a,Vector2 b) {
                if(a.y>b.y){var t=a;a=b;b=t;}
                lo=a.y;hi=b.y;x=a.x;slope=(b.x-a.x)/(hi-lo);
            }
        }
        // Even-odd scan conversion. The same rings form both the roof and the scatter mask.
        void Fill(List<List<Vector2>> paths,byte bits,float roof=0,int colour=0,bool openGround=false) {
            bool rasterize=!G.Distant || bits==Urban || imageParcels || backdrop;
            // A rotated rectangular footprint would otherwise be sliced into
            // three strips. Preserve concave outlines and courtyards exactly.
            if(G.Distant && colour!=0 && paths.Count==1 && SimpleRoof(paths[0],roof,colour))colour=0;
            if(!rasterize && colour==0)return;
            var edges=new List<Edge>();
            foreach(var ring in paths) {
                var last=ring[ring.Count-1];
                foreach(var v in ring) {
                    if(Math.Abs(v.y-last.y)>.0001f)edges.Add(new Edge(last,v));
                    last=v;
                }
            }
            if(edges.Count==0)return;
            edges.Sort((a,b)=>a.lo.CompareTo(b.lo));
            if(!rasterize){Roof(edges,Buildings,roof,colour);return;}
            var active=new List<Edge>();var hits=new List<float>();
            int k=0;
            for(int i=Math.Max(0,(int)((edges[0].lo+half)*scale));i<Pixels;i++) {
                float y=(i+.5f)/scale-half;
                while(k<edges.Count && edges[k].lo<=y)active.Add(edges[k++]);
                hits.Clear();
                for(int j=active.Count-1;j>=0;j--) {
                    Edge e=active[j];if(e.hi<=y)active.RemoveAt(j);else hits.Add(e.X(y));
                }
                if(active.Count==0 && k==edges.Count)break;
                hits.Sort();
                for(int j=1;j<hits.Count;j+=2)Span(i,hits[j-1],hits[j],bits,openGround);
            }
            if(colour==0)return;
            Roof(edges,Buildings,roof,colour);
        }
        bool SimpleRoof(List<Vector2> ring,float y,int tint){
            int count=ring.Count;
            if(count!=3 && count!=4)return false;
            for(int i=0;i<count;i++){
                var a=ring[(i+1)%count]-ring[i];
                var b=ring[(i+2)%count]-ring[(i+1)%count];
                if(a.y*b.x-a.x*b.y<=.0001f)return false;
            }
            if(count==3)Buildings.Tri(P(ring[0],y),P(ring[1],y),P(ring[2],y),tint,6);
            else Buildings.Face(P(ring[0],y),P(ring[1],y),P(ring[2],y),P(ring[3],y),tint,6);
            return true;
        }
        static void Roof(List<Edge> edges,Batch target,float roof,int colour){
            if(edges.Count>64){ContinuousRoof(edges,target,roof,colour);return;}
            var active=new List<Edge>();
            int k=0;
            var levels=new List<float>();
            foreach(var e in edges){levels.Add(e.lo);levels.Add(e.hi);}
            levels.Sort();
            for(int i=1;i<levels.Count;i++) {
                float a=levels[i-1],b=levels[i];if(b-a<.0001f)continue;
                float mid=(a+b)*.5f;
                while(k<edges.Count && edges[k].lo<=mid)active.Add(edges[k++]);
                for(int j=active.Count-1;j>=0;j--)if(active[j].hi<=mid)active.RemoveAt(j);
                active.Sort((u,v)=>u.X(mid).CompareTo(v.X(mid)));
                for(int j=1;j<active.Count;j+=2) {
                    Edge l=active[j-1],r=active[j];
                    target.Face(new Vector3(l.X(b),roof,b),new Vector3(r.X(b),roof,b),
                        new Vector3(r.X(a),roof,a),new Vector3(l.X(a),roof,a),colour,6);
                }
            }
        }
        // A setback at the far end of a parcel need not split every other
        // open roof span. Merge bands only when both source edges are the
        // same and the intervals touch. Retain the even-odd courtyard rule.
        static void ContinuousRoof(List<Edge> edges,Batch target,float roof,int colour){
            int n=edges.Count;
            var levels=new List<float>(n*2);
            foreach(var e in edges){levels.Add(e.lo);levels.Add(e.hi);}
            levels.Sort();
            var active=new List<int>();
            var right=new int[n];
            var bottom=new float[n];
            var top=new float[n];
            void Emit(int index){
                if(right[index]==0)return;
                var l=edges[index];var r=edges[right[index]-1];
                float a=bottom[index],b=top[index];
                target.Face(new Vector3(l.X(b),roof,b),new Vector3(r.X(b),roof,b),
                    new Vector3(r.X(a),roof,a),new Vector3(l.X(a),roof,a),colour,6);
            }
            int k=0;
            float mid=0;
            Comparison<int> order=(l,r)=>edges[l].X(mid).CompareTo(edges[r].X(mid));
            for(int i=1;i<levels.Count;i++){
                float a=levels[i-1],b=levels[i];
                if(b-a<.0001f)continue;
                mid=(a+b)*.5f;
                while(k<n && edges[k].lo<=mid)active.Add(k++);
                for(int j=active.Count-1;j>=0;j--)if(edges[active[j]].hi<=mid)active.RemoveAt(j);
                active.Sort(order);
                for(int j=1;j<active.Count;j+=2){
                    int l=active[j-1],r=active[j]+1;
                    if(right[l]!=r || top[l]!=a){
                        Emit(l);
                        right[l]=r;bottom[l]=a;
                    }
                    top[l]=b;
                }
            }
            for(int i=0;i<n;i++)Emit(i);
        }
        // Build only the selected parcel, sharing the renderer's even-odd roof triangulation.
        // Sorting each ring by winding preserves both street faces and courtyard walls.
        public static Batch SolidSurface(Lot lot){
            var b=new Batch();
            if(lot.Shell!=null){
                foreach(var face in lot.Shell.CollisionFaces)b.Tri(face.A,face.B,face.C,face.Tint);
                return b;
            }
            var edges=new List<Edge>();
            for(int r=0;r<lot.Rings.Length;r++){
                var ring=lot.Rings[r];
                if(ring.Length<3)continue;
                var prev=ring[ring.Length-1];
                double twice=0;
                foreach(var p in ring){
                    twice+=(double)prev.x*p.y-(double)p.x*prev.y;
                    prev=p;
                }
                bool reverse=(twice>0)==(r==0);
                foreach(var p in ring){
                    if(Mathf.Abs(prev.y-p.y)>.0001f)edges.Add(new Edge(prev,p));
                    if((p-prev).sqrMagnitude>.0025f){
                        var a=reverse?p:prev;
                        var c=reverse?prev:p;
                        b.Face(P(a,lot.Floor),P(c,lot.Floor),P(c,lot.Top),P(a,lot.Top),0);
                    }
                    prev=p;
                }
            }
            edges.Sort((a,c)=>a.lo.CompareTo(c.lo));
            Roof(edges,b,lot.Top,0);
            if(lot.Fittings!=null)
                foreach(var face in lot.Fittings.CollisionFaces)b.Tri(face.A,face.B,face.C,0);
            return b;
        }
        static float Axis(Vector2 v,int i) => i==0?v.x:i==1?-v.x:i==2?v.y:-v.y;
        List<Vector2> Clip(List<Vector2> path) {
            for(int i=0;i<4 && path.Count>0;i++) {
                bool outside=false;
                foreach(var v in path)if(Axis(v,i)>half){outside=true;break;}
                if(!outside)continue;
                var next=new List<Vector2>();var prev=path[path.Count-1];
                foreach(var v in path) {
                    float a=Axis(prev,i)-half,b=Axis(v,i)-half;
                    if((a>0)!=(b>0))next.Add(Vector2.Lerp(prev,v,a/(a-b)));
                    if(b<=0)next.Add(v);
                    prev=v;
                }
                path=next;
            }
            return path;
        }
        bool Segment(ref Vector2 p,ref Vector2 q) {
            for(int i=0;i<4;i++) {
                float a=Axis(p,i)-half,b=Axis(q,i)-half;
                if(a>0 && b>0)return false;
                if(a>0)p=Vector2.Lerp(p,q,a/(a-b));
                else if(b>0)q=Vector2.Lerp(p,q,a/(a-b));
            }
            return (q-p).sqrMagnitude>.01f;
        }
        static float Area(List<Vector2> r) {
            double a=0;var p=r[r.Count-1];
            foreach(var q in r){a+=(double)p.y*q.x-(double)p.x*q.y;p=q;}
            return (float)a*.5f;
        }
        int Cell(Vector2 p)=>Mathf.Clamp((int)((p.x+half)*8/G.Size),0,7)+8*Mathf.Clamp((int)((p.y+half)*8/G.Size),0,7);
        static readonly int[] Walls={0xb39d85,0x9a7c6a,0xc1b7a8,0xaeaa9e,0xc2b49b,0x996551,0xa2a3a0,0xcdc6b8};
        static readonly int[] Windows={0x718e9e,0x6e838b,0x526676,0x6b898e,0x879aa6,0x94a5af};
        static readonly int[] Roofs={0x827e74,0x656565,0x777879,0x989789,0xa09d93,0xb0a89b};
        void Building(Feature f,List<List<Vector2>> paths) {
            var r=paths[0];if(r.Count<3)return;
            float area=Area(r);if(area<6)return;
            Vector2 min=r[0],max=r[0];float low=float.MaxValue,high=float.MinValue;
            foreach(var p in r){min=Vector2.Min(min,p);max=Vector2.Max(max,p);float h=G.H(p);low=Math.Min(low,h);high=Math.Max(high,h);}
            var ctr=(min+max)/2;
            if(PlacedSite.Cleared(G,min,max))return;
            if(G.TerminalPlots!=null)foreach(var covers in G.TerminalPlots)if(covers(ctr))return;
            if(G.Clearances!=null)foreach(var zone in G.Clearances)if(zone.Overlaps(min,max))return;
            if(f.FromImage && (Zone(ctr)&(Water|Block))!=0)return;
            if(f.StreamedRoof && (r.Count!=4 || paths.Count!=1 ||
                !RoofSpan(r,min,max,false)))return;
            bool ancientPlaza=false;
            foreach(var l in localMarks) {
                if((l.Id=="Tikal" || l.Id=="TikalII") && (ctr-G.Local(l.Lat,l.Lon)).sqrMagnitude<160*160)ancientPlaza=true;
            }
            var random=new System.Random(unchecked((int)(ctr.x*51)*7919+(int)(ctr.y*57)));
            float height=f.H;
            // A common five-metre fallback looks identical to a tagged 5 m wall.
            // Preserve small outbuildings, elevated parts and all survey heights.
            if(!(height>0 && height<1100) || (!f.Survey && height==5 && f.Min==0 && area>=65)) {
                int i=Cell(ctr);float near=counts[i]>=3?Math.Min(60,sums[i]/counts[i]):11;
                float usual=area<60?4:area<180?7:area>1800?17:12;
                float laser=FromRaster(paths,min,max);
                if(laser>0){height=laser;Laser++;}
                else {
                    float blend=area<100?.1f:area>450?.53f:.34f;
                    float baseHeight=Mathf.Lerp(usual,near,blend);
                    if((Zone(ctr)&Urban)==0 && counts[i]<3)baseHeight=Math.Min(8,baseHeight);
                    height=Mathf.Max(3,Mathf.Round(baseHeight*(.76f+.48f*(float)random.NextDouble())/3)*3);
                    Estimated++;
                }
            } else if(f.Survey)Measured++;
            if(height<=f.Min || f.Min<0 || height<1)return;
            if(ancientPlaza && f.FromImage)return;
            Count++;
            if(f.FromImage)Inferred++;
            if(f.StreamedRoof)StreamedBuildings++;
            int style=height>66 && (f.Year==0 || f.Year>=1950)?3+random.Next(2):(random.Next(3)==0?2:1);
            int c=style>=3?Windows[random.Next(Windows.Length)]:Walls[random.Next(Walls.Length)];
            int roof=Roofs[random.Next(Roofs.Length)];
            // Nearby mapped ruins are stone platforms, with no modern office glazing.
            if(ancientPlaza){
                if(f.Min==0)height=Mathf.Min(height,6);
                style=0;c=0x736f62;roof=0x898573;
            }
            bool imperial=false;
            int first=0;float rise=0;
            bool court=oldBeijing && paths.Count==1 && TraditionalLot(f,r,ctr,area,height,out imperial,out first,out rise);
            bool palace=oldBeijing && ImperialParcel(ctr);
            if(palace){
                high=Mathf.Max(high,PalaceLevel()+.5f);
                if(!court){
                    // Narrow boundary walls and irregular wings keep their true plan.
                    style=0;c=0x974437;roof=area>92?0x996639:0x796453;
                    if(f.H==5 && f.Min==0)height=area<120?3.35f:5.5f;
                }
            }
            if(court){
                if(f.Min==0 && (f.H==5 || f.H<=0))height=Mathf.Clamp(3.2f+rise+Mathf.Sqrt(area)*.05f,4.2f,imperial?10:7.3f);
                c=imperial?0xa34433:0x86817a;
                style=imperial?0:2;
                roof=imperial?(area>175?0xcc8526:0xb6772b):(area>148?0x504f4b:0x5a5b59);
            }
            float baseY=G.H(ctr),floor=f.Min>0?baseY+f.Min:low-2.5f,top=high+height;
            if(height>=24 && !ElevatedSpan(f)){
                float bottom=Foundation(paths,Mathf.Min(low,baseY));
                if(f.Min==0 || !Housing.Supported(paths,min,max,floor,baseY))floor=bottom;
            }
            int key=Housing.Add(paths,min,max,floor,top,high,area,c,roof,style,height,out int stamp);
            Buildings.Seed=Details.Seed=key;
            // Image-only residential proposals can share a short ridgeline.
            // Keep the peak at the estimated height, identical across LODs.
            float pitch=0;
            if(f.StreamedRoof && !court && !palace && !ancientPlaza && height>=5 && height<=14 &&
                !f.Survey && f.Min==0 && area<520){
                float span=Mathf.Min((r[1]-r[0]).magnitude,(r[3]-r[0]).magnitude);
                if(span>=5.2f && span<17.5f)pitch=Mathf.Min(1.95f,Mathf.Min(height*.19f,span*.16f));
            }
            float eaves=court?top-rise:top-pitch;
            foreach(var ring in paths) {
                Vector2 a=ring[ring.Count-1];
                foreach(var b in ring) {
                    float len=(b-a).magnitude;
                    if(len>.05f) {
                        if(!G.Distant || imageParcels){
                            int n=Math.Max(1,(int)(len/4));
                            for(int j=0;j<=n;j++)Circle(Vector2.Lerp(a,b,(float)j/n),3.4f,Block);
                        }
                        Buildings.Face(P(a,floor),P(b,floor),P(b,eaves),P(a,eaves),c,style,len,eaves-floor,floor-high);
                        if(!palace && !court && pitch==0 && !G.Distant && !ancientPlaza && G.Complexity>0 && area>180 && len>4 && height>5)
                            Details.Face(P(a,top),P(b,top),P(b,top+.52f),P(a,top+.52f),roof);
                    }
                    a=b;
                }
            }
            if(court){
                CourtyardRoof(r,first,eaves,top,roof,imperial);
                Fill(paths,Block);
                return;
            }
            if(f.StreamedRoof){
                RoofSpan(r,min,max,true);
                if(pitch>0){Ridge(r,eaves,top,roof);return;}
                if(!SimpleRoof(r,top,roof))Fill(paths,Block,top,roof);
            }else Fill(paths,Block,top,roof);
            if(height>=100 && !palace && !ancientPlaza && !ElevatedSpan(f)){
                if(roofGroups==null)roofGroups=new List<int>();
                roofGroups.Add(Buildings.V.Count);
                EmitRoofLights(Buildings,r,top,BorderPhase(r,min,max,G.Size,height));
            }
            if(palace || G.Distant || ancientPlaza || G.Complexity<2 || area<=180 || paths.Count!=1 || height<=7)return;
            // The detail batch shares the parent lot ID, damage mask and culling distance.
            // Choose the longest uninterrupted bay and align the plant with the same wall.
            var edge=r[r.Count-1];Vector2 left=edge,right=edge;
            float width=0;
            foreach(var point in r){
                float length=(point-edge).sqrMagnitude;
                if(length>width){left=edge;right=point;width=length;}
                edge=point;
            }
            var frontAxis=right-left;
            float heading=Mathf.Atan2(frontAxis.y,frontAxis.x);
            bool tank=G.Lat>40.55 && G.Lat<40.91 && G.Lon> -74.06 && G.Lon< -73.73 &&
                height>=18 && height<=97 && (stamp&3)==0;
            if(area>320 && Fits(r,ctr,3)){
                bool premium=specialRoofCount<48 && height>=15 && (tank || height>55);
                if(premium)specialRoofCount++;
                int from=Details.V.Count;
                new Equipment(Details,P(ctr,top),heading).Build(premium,tank && premium);
                if(height>=100){
                    if(roofUnits==null)roofUnits=new List<RoofUnit>();
                    roofUnits.Add(new RoofUnit{Key=key,First=from,End=Details.V.Count});
                }
            }
            // Reserve a complete pair of panel racks or skip the lot. Keep the
            // central equipment footprint free and stay inside the actual roof.
            bool industrial=f.Class=="industrial" || f.Class=="warehouse" ||
                f.Sub=="industrial" || f.Sub=="warehouse";
            bool apartments=f.Class=="apartments" || f.Class=="residential" ||
                f.Sub=="apartments" || f.Sub=="residential";
            if(SolarArrays<32 && !f.FromImage &&
                f.Min==0 && height<48 && area>=420 && (industrial || (stamp&7)==1) &&
                Fits(r,ctr,8)){
                int before=Details.Triangles;
                new Equipment(Details,P(ctr,top),G.Lat<0?Mathf.PI:0).Solar();
                StreetTriangles+=Details.Triangles-before;
                SolarArrays++;
            }
            if(entranceCount>=96 || width<144 || height<12 || f.Min>0 || high-low>1.2f || f.FromImage)return;
            var centre=(left+right)*.5f;
            var normal=new Vector2(-frontAxis.y,frontAxis.x).normalized;
            if(!Fits(r,centre-.45f*normal,0) || Fits(r,centre+normal,0))return;
            float ground=G.H(centre);
            if(Mathf.Abs(ground-high)>1)return;
            var facade=new Equipment(Details,P(centre,ground),heading);
            facade.Entrance(style>=3,height,Mathf.Sqrt(width),c);
            entranceCount++;
            if(!industrial && PhotoFront(f,r,centre,normal,heading,Mathf.Sqrt(width),top-ground,ground,apartments,stamp))return;
            // Restrict inferred residential details to unclassified low-rise parcels.
            // A stair landing needs a straight lower wall and no return wing in its way.
            if(industrial || (!apartments && (f.Class!="" && f.Class!="building" || f.Sub!="" ||
                (stamp&3)!=0)) || top-ground<11.2f || height>39 || width<225 || width>4900)return;
            bool escape=G.Lat>40.69 && G.Lat<40.89 && G.Lon> -74.025 && G.Lon< -73.91 &&
                height<=29 && (f.Year==0 || f.Year<1970);
            int levels=Mathf.Clamp((int)((top-ground-7.8f)/3.25f)+1,2,escape?6:5);
            var tangent=frontAxis.normalized;
            for(int i=-2;i<=2;i++){
                var p=centre+tangent*(i*1.8f);
                if(!Fits(r,p-normal*.6f,0) || Fits(r,p+normal*1.75f,0))return;
            }
            int start=Details.Triangles;
            if(escape){facade.Escape(levels);FireEscapes++;}
            else {facade.Balconies(levels,stamp,c);BalconyStacks++;}
            StreetTriangles+=Details.Triangles-start;
        }
        List<byte> heightSamples;
        float FromRaster(List<List<Vector2>> paths,Vector2 min,Vector2 max) {
            if(G.Lidar==null)return 0;
            var samples=heightSamples??(heightSamples=new List<byte>(128));
            samples.Clear();
            int n=Grid.LidarSize;
            int w=Mathf.Clamp((int)((min.x/G.Size+.5f)*n),0,n-1),e=Mathf.Clamp((int)((max.x/G.Size+.5f)*n),0,n-1);
            int s=Mathf.Clamp((int)((min.y/G.Size+.5f)*n),0,n-1),t=Mathf.Clamp((int)((max.y/G.Size+.5f)*n),0,n-1);
            int step=Math.Max(1,Math.Max(t-s,e-w)/10);
            for(int j=s;j<=t;j+=step)for(int i=w;i<=e;i+=step) {
                byte h=G.Lidar[j*n+i];
                if(h<3 || h>=254)continue;
                Vector2 p=new Vector2(((i+.5f)/n-.5f)*G.Size,((j+.5f)/n-.5f)*G.Size);
                if(!Fits(paths[0],p,.65f))continue;
                bool voidArea=false;
                for(int k=1;k<paths.Count;k++)if(Fits(paths[k],p,0)){voidArea=true;break;}
                if(!voidArea)samples.Add(h);
            }
            if(samples.Count<4)return 0;
            samples.Sort();return samples[(int)(samples.Count*.65f)];
        }
        // Counts cover the additional street fittings only. Existing LOD, parent
        // visibility, damage seed and draw batches stay in control of rendering.
        public int StreetTriangles{get;private set;}
        public int FireEscapes{get;private set;}
        public int BalconyStacks{get;private set;}
        public int SolarArrays{get;private set;}
        struct RoofUnit { public int Key,First,End; }
        List<RoofUnit> roofUnits;
        // The rooftop plant is built before all raised parcels are known.
        // Keep a full cooling unit on its roof, away from their walls and lamps.
        void ClearRoofUnits(){
            var units=roofUnits;
            roofUnits=null;
            if(units==null || Mounts==null)return;
            var nearby=new List<Lot>();
            foreach(var unit in units){
                var owner=Housing.All[unit.Key-1];
                var centre=P(owner.Centre,owner.Top);
                nearby.Clear();
                Housing.Nearby(centre,11,true,nearby);
                // The 4.5 x 3 m housing contains this circle at every heading.
                // Only act on a confirmed intersection with a low raised wing.
                bool blocked=false;
                foreach(var other in nearby){
                    if(other==owner || other.Floor<=owner.Base || other.Floor>=owner.Top+1.6f ||
                        other.Top<=owner.Top || other.Top>owner.Top+1.82f)continue;
                    var probe=P(owner.Centre,Mathf.Max(owner.Top,other.Floor));
                    if(other.InRange(probe,1.4f,out _)){blocked=true;break;}
                }
                if(!blocked)continue;
                // Check four diagonal bays, including the aerial and trim in
                // the three-metre margin. Retain the original if none fits.
                for(int i=0;i<4;i++){
                    var delta=new Vector3((i&1)==0?5:-5,0,(i&2)==0?-5:5);
                    var p=centre+delta;
                    if(!owner.Contains(new Vector2(p.x,p.z)) || CollapseReach.Front(owner,p,3,out _))continue;
                    bool free=true;
                    foreach(var other in nearby){
                        if(other==owner || other.Top<owner.Top-.7f || other.Floor>owner.Top+4.1f)continue;
                        var q=p;q.y=Mathf.Clamp(q.y,other.Floor,other.Top);
                        if(other.InRange(q,3,out _)){free=false;break;}
                    }
                    if(!free)continue;
                    for(int k=unit.First;k<unit.End;k++)Details.V[k]+=delta;
                    break;
                }
            }
        }

        int entranceCount,specialRoofCount;
        class Equipment:Form {
            public Equipment(Batch m,Vector3 p,float angle):base(m,p,angle){}
            // Deep-set glazing between stone jambs, with transom, handles and canopy.
            public void Entrance(bool office,float height,float frontage,int stone) {
                float span=office?8.4f:5.4f,half=span*.5f;
                int frame=office?0x445765:0x4a4037;
                Box(span,.11f,-.85f,3.56f,frame,0,0,.05f);
                Quad(V(-half,.12f,.12f),V(half,.12f,.12f),V(half,3.43f,.12f),V(-half,3.43f,.12f),Glass,18);
                Box(span,.45f,-.86f,.1f,0x8a857e,0,0,.2f);
                Box(span,.15f,2.48f,2.59f,frame,0,0,.14f);
                Box(.09f,.14f,.1f,2.49f,frame,0,0,.14f);
                for(int side=-1;side<=1;side+=2){
                    Box(.38f,.46f,-.88f,3.66f,stone,0,half*side,.17f);
                    Box(.1f,.14f,.1f,3.52f,frame,0,1.15f*side,.14f);
                    Box(.046f,.065f,.88f,1.66f,office?Steel:Gold,0,.17f*side,.23f);
                    if(office)Box(.09f,.14f,.1f,3.52f,frame,0,2.68f*side,.14f);
                    Beam(V(2.25f*side,4.49f,.03f),V(2.25f*side,3.64f,1.73f),.035f,Steel,0,4);
                }
                Box(span+.65f,1.88f,3.48f,3.65f,office?0x6d8387:0x555e53,0,0,.91f);
                Box(span+.71f,.12f,3.39f,3.68f,frame,0,0,1.85f);
                if(office){
                    int n=Mathf.Min(4,(int)((frontage-1)/6.6f));
                    for(int i=-n;i<=n;i++)if(Mathf.Abs(i)>=2)
                        Box(.18f,.27f,-1,height-.16f,Steel,0,3.3f*i,.09f);
                }
            }
            public void Solar(){
                // Local +Z points north in the northern hemisphere. Each row rises
                // away from the equator, with separate glass faces and a backplate.
                for(int row=-1;row<=1;row+=2){
                    float z=4.22f*row;
                    for(int k=-1;k<=1;k++)
                        Box(.11f,1.68f,0,.38f,Steel,0,k*4,z);
                    var a=V(-5.57f,.39f,z-.97f);
                    var u=V(11.14f,0,0);var v=V(0,.77f,1.94f);
                    Quad(a,a+v,a+u+v,a+u,Steel);
                    Quad(a,a+u,a+u+v,a+v,Dark);
                    for(int j=0;j<10;j++){
                        var p=a+u*((j+.022f)*.1f)+Vector3.up*.023f;
                        var q=p+u*.095f;
                        Quad(p,p+v,q+v,q,j%3==0?0x204157:0x17354d);
                    }
                    Beam(a+v,a+u+v,.049f,Steel,0,3);
                    Beam(a,a+u,.049f,Steel,0,3);
                }
            }

            public void Escape(int floors){
                const int iron=0x393934;
                const float pitch=3.25f;
                for(int j=0;j<floors;j++){
                    float y=5.19f+j*pitch;
                    // The back walk and two end landings leave the stairwell open.
                    Box(6.2f,.62f,y-.12f,y,iron,0,0,.31f);
                    for(int side=-1;side<=1;side+=2){
                        float x=side*2.55f;
                        Box(1.1f,.93f,y-.12f,y,iron,0,x,1.08f);
                        Beam(V(x,y-1.16f,0),V(x,y-.09f,1.43f),.057f,iron,0,3);
                        Beam(V(side*3.05f,y+1.02f,0),V(side*3.05f,y+1.02f,1.54f),.046f,iron,0,3);
                    }
                    for(int k=-3;k<=3;k++)
                        Beam(V(k*1.015f,y,1.52f),V(k*1.015f,y+1.02f,1.52f),.033f,iron,0,3);
                    Beam(V(-3.05f,y+1.02f,1.52f),V(3.05f,y+1.02f,1.52f),.055f,iron,0,3);
                    Beam(V(-3.05f,y,1.52f),V(3.05f,y,1.52f),.06f,iron,0,3);
                    if(j==0)continue;
                    int dir=j%2==0?-1:1;
                    var low=V(-2*dir,y-pitch,.67f);
                    var delta=V(4*dir,pitch,0);
                    var across=V(0,0,.76f);
                    for(int k=0;k<2;k++){
                        var foot=low+across*k;
                        Beam(foot,foot+delta,.065f,iron,0,3);
                    }
                    var rail=low+across+Vector3.up;
                    Beam(rail,rail+delta,.044f,iron,0,3);
                    for(int k=0;k<13;k++){
                        var p=low+delta*(k/13f);
                        var q=p+V(4*dir/13f,0,0);
                        if(dir>0)Quad(p,p+across,q+across,q,iron);
                        else Quad(q,q+across,p+across,p,iron);
                        var rise=Vector3.up*(pitch/13);
                        Quad(q,q+across,q+across+rise,q+rise,Dark);
                    }
                }
                // Folded ladder ends above street level, clear of the door canopy.
                for(int j=0;j<2;j++)
                    Beam(V(2.33f+j*.53f,2.85f,2.49f),V(2.33f+j*.53f,5.61f,1.48f),.041f,iron,0,3);
                for(int k=0;k<9;k++){
                    var p=V(2.33f,2.93f+k*.31f,2.46f-k*.113f);
                    Beam(p,p+V(.53f,0,0),.032f,iron,0,3);
                }
            }

            public void Balconies(int floors,int stamp,int stone){
                int fabric=(stamp&1)==0?0x976048:0x437568;
                for(int j=0;j<floors;j++){
                    float y=5.19f+j*3.25f;
                    float x=(stamp&4)==0?0:j%2==0?-.68f:.68f;
                    Box(4.77f,1.61f,y-.21f,y,stone,0,x,.77f);
                    // A dark reveal behind the door frame adds depth without
                    // modifying the parcel wall or its collision footprint.
                    Box(2.61f,.088f,y,y+2.32f,0x374852,0,x,.046f);
                    for(int side=-1;side<=1;side+=2){
                        float a=x+side*2.28f;
                        Box(.23f,.41f,y,y+2.44f,Pale,0,x+side*1.39f,.16f);
                        Beam(V(a,y+.97f,0),V(a,y+.97f,1.54f),.049f,Dark,0,3);
                        Box(.09f,1.42f,y,y+.75f,Glass,18,a,.77f);
                    }
                    for(int i=-2;i<=2;i++)
                        Beam(V(x+i*1.14f,y,1.54f),V(x+i*1.14f,y+.97f,1.54f),.04f,Dark,0,3);
                    Beam(V(x-2.31f,y+.97f,1.54f),V(x+2.31f,y+.97f,1.54f),.05f,Dark,0,3);
                    Quad(V(x-2.3f,y+.06f,1.51f),V(x+2.3f,y+.06f,1.51f),
                        V(x+2.3f,y+.78f,1.51f),V(x-2.3f,y+.78f,1.51f),Glass,18);
                    if(j!=floors-1)continue;
                    for(int i=0;i<8;i++){
                        float u=x-2.16f+i*.54f;
                        var a=V(u,y+2.66f,0);var b=V(u,y+2.24f,1.69f);
                        int col=i%2==0?fabric:Pale;
                        var across=V(.54f,0,0);
                        Quad(a,b,b+across,a+across,col);
                        Quad(b-Vector3.up*.17f,b+across-Vector3.up*.17f,b+across,b,col);
                    }
                }
            }
            public void Build(bool premium,bool tank) {
                if(tank){
                    // Timber cistern on a four-leg steel trestle, with hoops and a pitched cap.
                    for(int i=-1;i<=1;i+=2){
                        for(int j=-1;j<=1;j+=2)
                            Box(.17f,.17f,-.08f,1.89f,Dark,0,1.12f*i,1.12f*j);
                        Beam(V(-1.12f,0,1.12f*i),V(1.12f,1.77f,1.12f*i),.072f,Dark,0,4);
                        Box(3.42f,.24f,1.73f,1.93f,Dark,0,0,1.12f*i);
                    }
                    Drum(16,1.78f,1.78f,1.92f,5.48f,0x856849);
                    for(int i=0;i<5;i++)
                        Loft(Ring(16,1.81f,2.04f+i*.79f),Ring(16,1.81f,2.11f+i*.79f),Dark,0,false);
                    Drum(16,1.99f,.15f,5.47f,6.44f,0x535656);
                    Drum(8,.11f,.11f,0,5.2f,Dark,0,1.95f);
                    Beam(V(1.95f,5.12f,0),V(1.66f,5.12f,0),.11f,Dark);
                    return;
                }
                Box(4.5f,3,0,1.6f,0x90938d);
                for(int i=-1;i<=1;i+=2){
                    Drum(8,.75f,.75f,1.6f,1.82f,0x484f52,0,i);
                    if(!premium)continue;
                    Drum(12,.16f,.16f,1.82f,1.9f,Steel,0,i);
                    for(int j=0;j<3;j++)
                        Box(1.41f,.055f,1.83f,1.87f,0x858c88,0,i,0,j*Mathf.PI/3);
                    Box(3.84f,.1f,.21f,1.38f,Dark,0,0,1.51f*i);
                    for(int j=0;j<4;j++)
                        Box(3.88f,.15f,.31f+j*.27f,.38f+j*.27f,Steel,0,0,1.56f*i);
                }
                Beam(V(2,0,1),V(2,4,1),.09f,Steel);
            }
        }
        static bool Fits(List<Vector2> r,Vector2 p,float rad) {
            bool inside=false;var a=r[r.Count-1];
            foreach(var b in r) {
                if((a.y>p.y)!=(b.y>p.y) && p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
                var ab=b-a;
                if((p-Vector2.Lerp(a,b,Vector2.Dot(p-a,ab)/Mathf.Max(.001f,ab.sqrMagnitude))).sqrMagnitude<rad*rad)return false;
                a=b;
            }return inside;
        }
        internal static float RoadExtension(float width)=>Math.Min(width*.16f,.86f);
        internal static float Width(string c) {
            switch(c) {
                case "motorway":return 12;case "trunk":return 11;case "primary":return 12;
                case "secondary":return 10;case "tertiary":return 8;case "minor":return 6.5f;
                case "service":return 4;case "track":return 3;case "path":return 2;default:return 0;
            }
        }
        float Surface(Vector2 p,float lift,bool bridge){
            float raw=G.H(p)+lift;
            return bridge?G.Deck(p,raw):raw;
        }
        void Road(Feature f) {
            float width=Width(f.Class);
            if(width==0 || f.Bridge=="tunnel" || f.Level<0 || f.Sub=="steps")return;
            float rawLift=(f.Bridge=="bridge"?Math.Max(1,f.Level)*5.5f:0)+.22f+width*.012f;
            Roads.Seed=width<6?0:width>=11?4:2;
            foreach(var path in f.Paths) {
                float distance=0;
                for(int j=1;j<path.Count;j++) {
                    Vector2 a=path[j-1],b=path[j];if(!Segment(ref a,ref b))continue;
                    bool deck=G.NearBridge && Traffic.BrooklynLane(G,f,a,b);
                    float lift=deck?Traffic.BrooklynLift(G,f,a,b):rawLift;
                    var grade=deck?null:f.Grade(path,j);
                    float len=(b-a).magnitude;int parts=Mathf.CeilToInt(len/10);
                    var dir=(b-a)/len;var side=new Vector2(-dir.y,dir.x)*(width*.5f);
                    int n=Mathf.CeilToInt(len/3);
                    for(int i=0;i<=n;i++){
                        var at=Vector2.Lerp(a,b,(float)i/n);
                        if(!G.Distant || streamedParcels)Circle(at,width*.5f+2.6f,Verge);
                        Circle(at,width*.5f+.38f,Block);
                    }
                    if(G.Distant)continue;
                    for(int i=0;i<parts;i++) {
                        Vector2 p=Vector2.Lerp(a,b,(float)i/parts),q=Vector2.Lerp(a,b,(i+1f)/parts);
                        if(i==0)p-=dir*RoadExtension(width);
                        if(i==parts-1)q+=dir*RoadExtension(width);
                        if(deck){p=Traffic.BrooklynApproach(G,f,p);q=Traffic.BrooklynApproach(G,f,q);}
                        if(deck && G.BrooklynPoint((p+q)*.5f,out float bx,out float bz) && Math.Abs(bx)<525 && Math.Abs(bz)<18)continue;
                        float h0=grade==null?lift:grade.At(p),h1=grade==null?lift:grade.At(q);
                        Roads.Face(P(p-side,Surface(p-side,h0,deck)),P(p+side,Surface(p+side,h0,deck)),
                            P(q+side,Surface(q+side,h1,deck)),P(q-side,Surface(q-side,h1,deck)),
                            width<3?0xab9f8e:0x45474a,7,1,len/parts,distance);
                        distance+=len/parts;
                    }
                    Routes++;
                }
            }
        }
        // Use the same local plans as the facades. Keep this list on the
        // district build so a reused grid cannot accumulate extra masks.
        internal List<Feature> ClearFrontages(List<Feature> source){
            List<RoadFloor> frontages=null,walkways=null,footbridges=null;
            foreach(var mark in localMarks){
                RoadFloor floor;
                var s=mark as SurveyMark ?? Landmark.MetroStreet(mark);
                if(s!=null){
                    floor=new RoadFloor(G.Local(s.Lat,s.Lon),s.Plan,s.Cap);
                }else if(DubaiSite(mark)){
                    var boundary=DubaiRing(mark);
                    floor=new RoadFloor(G.Local(mark.Lat,mark.Lon),boundary.Plan,boundary.Cap);
                }else if(mark is HelsinkiSite site){
                    var p=G.Local(site.Lat,site.Lon);
                    var bridge=site.Footbridge(p);
                    if(bridge!=null){
                        if(footbridges==null)footbridges=new List<RoadFloor>();
                        footbridges.Add(bridge);
                    }
                    floor=site.Frontage(p,out bool pathsOnly);
                    if(pathsOnly){
                        if(walkways==null)walkways=new List<RoadFloor>();
                        walkways.Add(floor);
                        continue;
                    }
                }else if(NorthITCPlot(mark)){
                    floor=Landmark.NorthFrontage(mark,G.Local(mark.Lat,mark.Lon));
                }else continue;
                if(frontages==null)frontages=new List<RoadFloor>();
                frontages.Add(floor);
            }
            return PlacedSite.TrimRoads(G,source,frontages,walkways,footbridges);
        }
        public void Build(List<Feature> data) {
            if(G.Climate!=0 && !G.Distant)Wilderness.Cover(G);
            backdrop=G.ForestBackdrop && (G.DensityWindow.Codes!=null ||
                G.Cover!=null && (Array.IndexOf(G.Cover,(byte)10)>=0 || Array.IndexOf(G.Cover,(byte)95)>=0) ||
                data.Exists(f=>f.Class=="wood" || f.Class=="forest"));
            if(G.Distant){
                foreach(var feature in data)if(feature.Layer=="building"){
                    imageParcels|=feature.FromImage || feature.StreamedRoof;
                    streamedParcels|=feature.StreamedRoof;
                }
                Map.ResolveExclusions(G,data,imageParcels || backdrop);
            }
            if(!G.Distant || imageParcels)data=ClearFrontages(data);
            if(!G.Distant && G.Cover!=null)for(int i=0;i<G.Cover.Length;i++){
                int type=G.Cover[i];
                byte flag=type==10||type==95?Forest:type==30?Meadow:type==50?Urban:type==80?Water:(byte)0;
                if(flag==0)continue;
                int a=(i&255)*4+(i>>8)*4*Pixels;
                for(int row=0;row<4;row++,a+=Pixels)
                    Mask[a]=Mask[a+1]=Mask[a+2]=Mask[a+3]=flag;
            }
            if(!G.Distant && G.Ortho!=null)for(int i=0;i<Mask.Length;i++){
                int type=G.Ortho[i];
                if(type==1)Mask[i]=(byte)((Mask[i]&~(Water|Meadow))|Forest);
                else if(type==2)Mask[i]=(byte)((Mask[i]&~(Meadow|Forest))|Verge);
                else if(type==3)Mask[i]=(byte)((Mask[i]&~Forest)|Meadow);
            }
            foreach(var f in data) {
                if(f.Layer=="building") {
                    if(f.H>=3 && f.H<200 && (f.H!=5 || f.Survey))foreach(var path in f.Paths) {
                        int i=Cell(path[0]);sums[i]+=f.H;counts[i]++;
                    }
                } else if(G.Distant){
                    // Roads only participate in rejecting overlapping image detections.
                    if(f.Layer=="transportation"){if(imageParcels || backdrop)Road(f);}
                    else if(f.Layer=="water"){if(imageParcels || backdrop)Fill(f.Paths,Water);}
                    else if(f.Class=="residential" || f.Class=="commercial" || f.Class=="industrial" || f.Class=="retail")Fill(f.Paths,Urban);
                    else if((streamedParcels || backdrop) && (f.Class=="wood" || f.Class=="forest"))Fill(f.Paths,Forest);
                    else if(backdrop && (f.Class=="grass" || f.Class=="meadow" || f.Class=="farmland" || f.Class=="cropland"))Fill(f.Paths,Meadow);
                    else if((imageParcels || backdrop) && (f.Class=="runway" || f.Class=="aerodrome" || f.Class=="apron" || f.Class=="pitch" || f.Class=="parking"))Fill(f.Paths,Block);
                } else if(f.Layer=="transportation")Road(f);
                else if(f.Layer=="water")Fill(f.Paths,Water);
                else if(f.Class=="wood" || f.Class=="forest")Fill(f.Paths,Forest);
                else if(f.Class=="grass" || f.Class=="meadow")Fill(f.Paths,Meadow,openGround:G.MixedForest);
                else if(f.Class=="park" || f.Class=="garden" || f.Class=="village_green")Fill(f.Paths,Meadow);
                else if(f.Class=="residential" || f.Class=="commercial" || f.Class=="industrial" || f.Class=="retail")Fill(f.Paths,Urban);
                else if(f.Class=="runway" || f.Class=="aerodrome" || f.Class=="apron" || f.Class=="taxiway" ||
                        f.Class=="pitch" || f.Class=="parking")Fill(f.Paths,Block);
            }
            if(G.Clearances!=null)foreach(var zone in G.Clearances)
                Fill(new List<List<Vector2>>{zone.Ring()},Block);
            BeijingSquare();
            var prepared=PrepareSites();
            BuildParcels(data);
            SeatRoofLights();
            ClearRoofUnits();
            Housing.IndexDetails(Details);
            heightSamples=null;
            // No scatter pass follows a distant build. Retain only the lots and geometry.
            if(backdrop)Backdrop=Canopy.BuildBackdrop(G,Zone);
            urbanBits=blockedBits=vergeBits=forestBits=meadowBits=null;
            imageParcels=streamedParcels=backdrop=false;
            for(int index=0;index<localMarks.Count;index++) {
                var l=localMarks[index];
                var p=G.Local(l.Lat,l.Lon);
                if(G.Distant){
                    if(prepared[index]==null)continue;
                }else if(l.Id=="Apple") {
                    // The courtyard straddles a tile boundary. Keep its mapped trees in both halves.
                    for(int i=0;i<256;i++) {
                        float a=i*Mathf.PI/128;
                        Circle(p+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*212,34,Block);
                    }
                    Circle(p,176,Meadow);
                } else if(l.Id=="White"){
                    Circle(p,34,Block);
                    for(int side=-1;side<=1;side+=2){
                        for(int i=28;i<=75;i+=5)Circle(p+new Vector2(side*i,-1),10,Block);
                        Circle(p+new Vector2(side*85,-17),33,Block);
                    }
                }else if((l as SurveyMark ?? Landmark.MetroStreet(l)) is SurveyMark survey){
                    var outline=new List<Vector2>(survey.Plan.Length);
                    foreach(var v in survey.Plan)outline.Add(p+v);
                    Fill(new List<List<Vector2>>{outline},Block);
                }else if(l==Landmark.Brooklyn || l.Id=="Oculus"){
                    var axis=new Vector2(Mathf.Cos(l.Angle),Mathf.Sin(l.Angle));
                    int limit=l==Landmark.Brooklyn?524:43;
                    for(int x=-limit;x<=limit;x+=6)Circle(p+axis*x,17,Block);
                }else if(l.HalfSize.x>0){
                    var axis=new Vector2(Mathf.Cos(l.Angle),Mathf.Sin(l.Angle))*l.HalfSize.x;
                    Fill(new List<List<Vector2>>{new Grid.Clearance(p-axis,p+axis,2*l.HalfSize.y).Ring()},Block);
                }else if(!DubaiSite(l) && !ITCPlot(l) && !NorthITCPlot(l) && !BeijingFootprint(l))Circle(p,l.Radius,Block);
                if((int)Grid.TileX(l.Lon)==G.X && (int)Grid.TileY(l.Lat)==G.Y) {
                    Vector3 anchor=P(p,SiteGround(l,p));
                    var part=prepared[index];
                    bool extend=l!=Landmark.Brooklyn && !(l is HelsinkiSite site && site.Waterline);
                    if(l==Classic.Towers[0])Classic.BuildPlaza(this,anchor);
                    if(!G.Distant || part.Far.Triangles==0){
                        if(l==Classic.Towers[0] || l==Classic.Towers[1])Classic.Tower(part.Near,anchor,l,false);
                        else if(!Batch.LoadModel(G.ModelDirectory,l,anchor,part))
                            new Landmark(part.Near,anchor,l,false,part.Glass).Build();
                        else LoadedModels++;
                        if(extend)Footings(part.Near,anchor.y);
                    }
                    if(extend)Footings(part.Far,anchor.y);
                    Register(part,l.Id,anchor.y);
                    var lens=TowerLights(part,l,anchor.y);
                    if(lens.HasValue && !G.Distant && G.Complexity>=2)
                        AddMount(lens.Value,part.LotId);
                    Special++;
                }
            }
            if(!G.Historic)foreach(var site in Classic.Towers){
                if((int)Grid.TileX(site.Lon)!=G.X || (int)Grid.TileY(site.Lat)!=G.Y)continue;
                var p=G.Local(site.Lat,site.Lon);
                if(PlacedSite.Cleared(G,p-Vector2.one*34,p+Vector2.one*34))continue;
                var centre=P(p,G.H(p));
                if(!G.Distant)new ReflectingPool(Icons,centre,site.Angle,false);
                new ReflectingPool(FarIcons,centre,site.Angle,true);
                Circle(p,40,Block);
            }
            if(!G.Distant && G.Rules!=null)foreach(var rule in G.Rules) {
                var center=G.Local(rule.Lat,rule.Lon);
                if(Math.Max(Math.Abs(center.x),Math.Abs(center.y))>half+rule.Radius)continue;
                int south=Math.Max(0,(int)((center.y-rule.Radius+half)*scale));
                int north=Math.Min(Pixels-1,(int)((center.y+rule.Radius+half)*scale));
                for(int row=south;row<=north;row++) {
                    float dy=(row+.5f)/scale-half-center.y;
                    float span=Mathf.Sqrt(Mathf.Max(0,rule.Radius*rule.Radius-dy*dy));
                    int west=Math.Max(0,(int)((center.x-span+half)*scale));
                    int east=Math.Min(Pixels-1,(int)((center.x+span+half)*scale));
                    for(int col=west;col<=east;col++) {
                        int k=row*Pixels+col;
                        if((Mask[k]&(Water|Block))!=0)continue;
                        if(rule.Flag==0)Mask[k]|=Block;
                        else Mask[k]=(byte)((Mask[k]&31)|Meadow|rule.Flag);
                    }
                }
            }
            if(G.Sites!=null)PlacedSite.Build(this);
            if(!G.Distant){
                Lamps=StreetLights.Build(this,data);
                Gardens.Plant(this);
                if(G.ForestBackdrop)ShorePlants(data);
                if(G.Parking)BuildParking(data);
                Foliage.Scatter(this);
                foreach(var landmark in localMarks)
                    if(landmark.Id=="Pentagon")CourtTrees(landmark);
                    else if(landmark.Id=="InnerCourt")ImperialGarden(landmark);
            } else Plants.Clear(); // Placed trees also need to wait for the visible near canopy.
            Canopy=new Canopy(Plants,G.Size,G);
            Flow=new Traffic(G,G.Distant?EmptyRoads:data);
            if(!G.Distant)Walkers=new Walkers(this,data);
            G.Lidar=G.TreePoints=G.Cover=G.Ortho=null;
        }
        // Plant only inside the open pentagonal court. The five fan-shaped
        // planting beds leave both radial paths and the centre lawn clear.
        void CourtTrees(Mark building){
            var centre=G.Local(building.Lat,building.Lon);
            if(Mathf.Abs(centre.x)+72>half || Mathf.Abs(centre.y)+72>half)return;
            var rand=new System.Random(745);
            for(int i=0;i<5;i++){
                float angle=building.Angle-i*72*Mathf.Deg2Rad;
                var axis=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                var radial=new Vector2(-axis.y,axis.x);
                for(int j=0;j<7;j++){
                    float r=37+j%3*12+(float)rand.NextDouble()*4;
                    var p=centre+radial*r+axis*(j<3?-6f:j<6?6f:30f);
                    if(PlacedSite.Cleared(G,p-Vector2.one*2,p+Vector2.one*2))continue;
                    bool clear=false;
                    if(G.Rules!=null)foreach(var rule in G.Rules)if(rule.Flag==0 &&
                        (p-G.Local(rule.Lat,rule.Lon)).sqrMagnitude<rule.Radius*rule.Radius){clear=true;break;}
                    if(clear)continue;
                    int x=(int)((p.x+half)*scale),y=(int)((p.y+half)*scale);
                    Mask[y*Pixels+x]=Meadow;
                    Plants.Add(new Plant{Position=P(p,G.H(centre)+.36f),Kind=0,Size=.59f+.34f*(float)rand.NextDouble(),Yaw=rand.Next(360)});
                }
            }
        }
        void ShorePlants(List<Feature> features){
            const int Unsafe=Block|Water|Verge|Urban;
            int count=0;
            foreach(var f in features){
                if(f.Layer!="water")continue;
                foreach(var ring in f.Paths){
                    Vector2 a=ring[ring.Count-1];
                    foreach(var b in ring){
                        var delta=b-a;
                        float length=delta.magnitude;
                        if(length>1){
                            var normal=new Vector2(-delta.y,delta.x)/length;
                            int samples=Mathf.Clamp(Mathf.CeilToInt(length/6),1,100);
                            for(int i=0;i<samples;i++){
                                var p=Vector2.Lerp(a,b,(i+.5f)/samples);
                                uint key=ScenerySeed(p);
                                if((key&7)<2)continue;
                                float offset=1.4f+(key%37)*.075f;
                                var dry=p+normal*offset;var wet=p-normal*(offset+1.5f);
                                if((Zone(dry)&Water)!=0){dry=p-normal*offset;wet=p+normal*(offset+1.5f);}
                                if((Zone(dry)&Unsafe)!=0 || (Zone(wet)&Water)==0)continue;
                                float h=G.H(dry);
                                if(!(h>0 && Mathf.Abs(h-G.H(wet))<3.6f))continue;
                                if(Understory==null)Understory=new List<Gardens.Sprig>();
                                Understory.Add(new Gardens.Sprig{Position=P(dry,h-.035f),
                                    Model=(key&15)==0?Pollinators.Bloom:Foliage.Tussock,
                                    Scale=.60f+((key>>16)&255)*(.55f/255),
                                    Yaw=(key&65535)*(360f/65536),Seed=key});
                                if(++count>=220)return;
                            }
                        }
                        a=b;
                    }
                }
            }
        }

        // Use real parking parcels. The row direction follows a long surveyed
        // edge. Occupancy is a stable approximation of parked traffic.
        void BuildParking(List<Feature> features){
            const int MaxCars=144;
            var nearby=new List<Lot>();
            foreach(var f in features){
                if(f.Class!="parking" || f.Layer=="building" || f.Level!=0 || f.Paths.Count!=1 ||
                   f.Sub=="multi-storey" || f.Sub=="underground")continue;
                var ring=f.Paths[0];
                if(ring.Count<3)continue;
                Vector2 along=Vector2.zero,last=ring[ring.Count-1];
                foreach(var point in ring){
                    var edge=point-last;
                    if(edge.sqrMagnitude>along.sqrMagnitude)along=edge;
                    last=point;
                }
                if(along.sqrMagnitude<12*12)continue;
                along=along.normalized;
                var across=new Vector2(-along.y,along.x);
                float start=float.PositiveInfinity,end=float.NegativeInfinity,low=start,high=end;
                foreach(var p in ring){
                    float x=Vector2.Dot(p,along),y=Vector2.Dot(p,across);
                    start=Mathf.Min(start,x);end=Mathf.Max(end,x);
                    low=Mathf.Min(low,y);high=Mathf.Max(high,y);
                }
                if(high-low<13 || end-start>800 || high-low>500)continue;
                for(float y=low+4;y<high-3;y+=17.0f)
                for(int row=0;row<2;row++)
                for(float x=start+3.0f;x<end-2.6f;x+=2.78f){
                    Vector2 p=along*x+across*(y+row*5.4f);
                    if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.y))>half-3 || !Fits(ring,p,2.72f))continue;
                    uint seed=ScenerySeed(p);
                    if((seed&255)>172 || (Zone(p)&(Water|Verge))!=0)continue;
                    float h=G.H(p);
                    if(Mathf.Abs(G.H(p+across*2.3f)-G.H(p-across*2.3f))>.68f)continue;
                    var local=P(p,h+.045f);
                    nearby.Clear();Housing.Nearby(local,3,true,nearby);
                    if(nearby.Count>0)continue;
                    var heading=across*(row==0?1:-1);
                    if(ParkedCars==null)ParkedCars=new List<Driver>();
                    ParkedCars.Add(new Driver{Position=local,Rotation=Quaternion.LookRotation(P(heading,0),Vector3.up),
                        Kind=(int)((seed>>8)%4),Paint=(int)((seed>>16)%VehicleArt.Paints.Length)});
                    if(ParkedCars.Count>=MaxCars)return;
                }
            }
        }
        uint ScenerySeed(Vector2 p){
            uint h=unchecked((uint)(G.X*1875461+G.Y*50381+(int)(p.x*9)*75017+(int)(p.y*9)*723457));
            h=(h^(h>>16))*0x7feb352du;
            return h^(h>>15);
        }
        static readonly List<Feature> EmptyRoads=new List<Feature>();
    }
}
