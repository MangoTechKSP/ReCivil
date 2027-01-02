using System;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class Batch
    {
        // Foliage uses the otherwise unused vertex alpha as a species flag.
        // Stamp the immutable mesh once. Atlas twigs and real blades share it.
        internal void MarkDeciduous(int start){
            for(int i=start;i<colours.Count;i++){
                int style=Surface(i);
                if(style!=25 && style!=29 && style!=31)continue;
                var c=colours[i];
                c.a=0;
                colours[i]=c;
            }
        }
    }
    public struct Plant
    {
        public bool Placed,Infill;
        // Procedural size rank for the distance cut. Zero keeps the original range.
        internal ushort RangeRank;
        public Vector3 Position;
        public float Size,Yaw;
        public int Kind,Variety;
    }
    public sealed class Foliage:Form
    {
        public Foliage(Batch b):base(b,Vector3.zero){}
        public Foliage(Batch b,Vector3 p,float size):base(b,p,(p.x*.87f+p.z*.57f)%(Mathf.PI*2)){factor=size;}
        public Foliage(Batch b,Vector3 p,float size,float degrees):base(b,p,-degrees*Mathf.Deg2Rad){factor=size;}
        // Called only on unblocked forest or meadow. A zero class is a gap,
        // so an explicit wood or park can still supply local evidence. Where
        // regional cover was inferred, the final vector mask takes priority.
        enum Habitat { None, Mapped, Estimated }
        static Habitat TreeHabitat(Grid g,int land,float u,float v,bool forest){
            if(g.Ortho!=null){
                int ortho=g.Ortho[(int)(u*1024)+(int)(v*1024)*1024];
                if(ortho!=0)return ortho==1?Habitat.Mapped:Habitat.None;
            }
            if(g.MixedForest)return forest?Habitat.Estimated:Habitat.None;
            if(land==0)return Habitat.Estimated;
            return land==10 || land==95?Habitat.Mapped:Habitat.None;
        }
        public static void Scatter(District d) {
            var g=d.G;
            var rand=new System.Random(g.X*16384+g.Y);
            float lat=Math.Abs((float)g.Lat);
            // Municipal inventories take priority. The coarse satellite grid is only used
            // to fill canopy gaps, never as a list of individual trunks.
            byte[] points=g.TreePoints;
            var occupied=points==null?null:new bool[256*256];
            if(points!=null)for(int k=0;k<points.Length;k+=6){
                var p=(new Vector2(BitConverter.ToUInt16(points,k)+.5f,BitConverter.ToUInt16(points,k+2)+.5f)/65536f-Vector2.one*.5f)*g.Size;
                byte zone=d.Zone(p);
                if((zone&(District.Block|District.Water))!=0)continue;
                float h=g.H(p);if(h<-.45f || h>3600)continue;
                int kind=(zone&96)==0?Math.Min(2,(int)points[k+4]):((zone&96)>>5)-1;
                float scale=points[k+5]>0?Mathf.Clamp(points[k+5]*.2f/(kind==1?13.8f:11.8f),.32f,2.4f):.52f+(float)rand.NextDouble()*.46f;
                d.Plants.Add(new Plant{Position=Batch.P(p,h-.22f),Kind=kind,Size=scale,Yaw=(float)rand.NextDouble()*360});
                d.Registered++;
                d.Circle(p,Mathf.Max(6,scale*7),District.Urban);
                int u=points[k+1],v=points[k+3];
                for(int x=Math.Max(0,u-1);x<=Math.Min(255,u+1);x++)
                    for(int y=Math.Max(0,v-1);y<=Math.Min(255,v+1);y++)occupied[x+y*256]=true;
            }
            // Keep open grazing areas and named tree inventories independent
            // of the secondary layer inside mature stands.
            bool full=g.Complexity==2 && !g.SparseHabitat;
            bool mapped=full && g.DensityWindow.Codes!=null && points==null && g.Ortho==null;
            var reserve=mapped?GrowthReserve(g):null;
            float treeline=Wilderness.Treeline(g),mountainTop=mapped?treeline-220:0;
            var cliffs=mapped?CliffCells(g):null;
            int forestRoots=0;
            float spacing=g.Complexity==2?9.5f:12;
            if(g.Climate!=0){
                // Bound the candidate count before jitter so thinning is spatially uniform.
                float maxSide=g.SparseHabitat?92:full?196:164;
                spacing=Mathf.Max(g.SparseHabitat?17:spacing,g.Size/maxSide);
            }
            int slots=Mathf.CeilToInt(g.Size/spacing);
            float step=g.Size/slots;
            uint tile=Mix(unchecked((uint)(g.X*Grid.N+g.Y)));
            for(int i=0;i<slots;i++)for(int j=0;j<slots;j++) {
                // Independent candidates. A new exclusion cannot move all subsequent trees.
                uint seed=Mix(tile^unchecked((uint)(j*slots+i)));
                float u=(i+.09f+.82f*Low(seed))/slots,v=(j+.09f+.82f*High(seed))/slots;
                var p=new Vector2((u-.5f)*g.Size,(v-.5f)*g.Size);
                byte z=d.Zone(p);
                if((z&(District.Block|District.Water|District.Verge))!=0 || (z&(District.Meadow|District.Forest))==0)continue;
                int pixel=(int)(u*256)+256*(int)(v*256);
                if(occupied!=null && occupied[pixel])continue;
                int species=(z&96)>>5;
                int land=g.Cover==null?0:g.Cover[pixel];
                bool forest=(z&District.Forest)!=0;
                var habitat=species==0?TreeHabitat(g,land,u,v,forest):Habitat.Mapped;
                if(habitat==Habitat.None)continue;
                float h=g.H(p);
                if(habitat==Habitat.Estimated && (h<=.5f || h>=treeline))continue;
                if(h<-.4f || h>3600 || !Grade(d,p,u,v,h,land,mountainTop))continue;
                // Separate density, species and growth fields so a clearing need not
                // coincide with a change of species. One root per candidate at most.
                float patch=Stand(g,u,v,16,0x32416f21u);
                float gaps=Stand(g,u,v,64,0x91ab04c7u);
                float density=Mathf.Clamp01(.5f+1.27f*(patch-.5f)+.75f*(gaps-.5f));
                float chance=forest?.39f+.58f*density:(.034f+.36f*density*density)*Mathf.Min(1,step*step/144);
                uint pick=Mix(seed^0x84cf7a35u);
                if(Low(pick)>=chance)continue;
                // Keep the infill trigger independent of this local cliff veto.
                if(forest && species==0)forestRoots++;
                if(cliffs!=null && z==District.Forest && OnCliff(g,cliffs,u,v,h,land,mountainTop,pixel,reserve))continue;
                int kind=species-1,variety=0;
                if(species==0){
                    float stand=Stand(g,u,v,32,0x4c6ba1a5u);
                    float mix=Mathf.Clamp01(.5f+(stand-.5f)*1.52f);
                    uint form=Mix(seed^0x2a523771u);
                    kind=Family(g,lat,h,forest,mix,High(pick));
                    if(kind==2 && mapped && forest && land==10 && Free(reserve,pixel) &&
                       Hardwood(d,u,v,g.DensityWindow.At(pixel>>8).Percent(pixel&255),mix,High(pick)))kind=0;
                    // Class 95 is explicit mangrove cover. A random palm or conifer
                    // must not replace a mapped stand in its coastal elevation band.
                    if(land==95 && lat<30 && h<20){kind=0;variety=8;}
                    else if(kind!=2)variety=RegionalForm(d,p,z,h,kind,mix,Low(form),High(form));
                }
                uint pose=Mix(seed^0xf9510dfbu);
                float size=.57f+.54f*Low(pose)+.24f*patch;
                // Mature broadleaves fill more of the wide lowland candidate grid.
                // Preserve the counts, typed masks and coastal mangrove scale.
                if(species==0 && kind==0 && land==10 && forest && h<900 && (g.Climate==1 || g.Climate==2))
                    size+=.17f+.15f*patch+(variety==11?.16f:0);
                // Mature conifers are the narrowest trees on steep woodland.
                // Fade growth in above the foothills and out before the alpine
                // thinning belt. Preserve root, yaw, family and draw interval.
                ushort rank=0;
                if(mapped && kind==1 && species==0 && forest && land==10 &&
                   h>450 && h<mountainTop && Free(reserve,pixel)){
                    int canopy=g.DensityWindow.At(pixel>>8).Percent(pixel&255);
                    // Keep the taller trees to the far edge of the same draw
                    // interval. Use the uniform size roll before growth or
                    // crown clearance, so neither one can bias the tree count.
                    if(canopy>75 && z==District.Forest)rank=(ushort)(pose&65535);
                    if(canopy>75 && CrownRoom(d,u,v,size*1.12f*6.5f)){
                        float belt=Mathf.Clamp01(Mathf.Min(h-450,mountainTop-h)/400);
                        size*=1+.12f*belt*Mathf.Clamp01((canopy-75)*.05f);
                    }
                }
                d.Plants.Add(new Plant{Position=Batch.P(p,h-.45f),Kind=kind,Variety=variety,Size=size,Yaw=High(pose)*360,RangeRank=rank});
            }
            if(full && forestRoots>=8)FillStand(d,tile,slots,step,lat,occupied,mapped,mountainTop,reserve,cliffs);
        }
        // A small reservation should not change a distant stand on the same
        // tile. Keep the old scale and species in every 8 x 8 cover cell block
        // within 32 m of a facility. The half diagonal covers rotated sites.
        static bool[] GrowthReserve(Grid g){
            if(g.Clearances==null || g.Clearances.Count==0)return null;
            var reserved=new bool[32*32];
            float step=g.Size/32,margin=32+.708f*step;
            foreach(var site in g.Clearances){
                // Limit short reservations to their local block range.
                float r=site.HalfLength+site.HalfWidth+1.415f*margin;
                int west=Math.Max(0,(int)(16+(site.Centre.x-r)/step));
                int east=Math.Min(31,(int)(16+(site.Centre.x+r)/step));
                int south=Math.Max(0,(int)(16+(site.Centre.y-r)/step));
                int north=Math.Min(31,(int)(16+(site.Centre.y+r)/step));
                for(int y=south;y<=north;y++)for(int x=west;x<=east;x++){
                    int cell=x+y*32;
                    if(!reserved[cell] && site.Contains(new Vector2((x-15.5f)*step,(y-15.5f)*step),margin))
                        reserved[cell]=true;
                }
            }
            return reserved;
        }
        static bool Free(bool[] reserve,int pixel)=>
            reserve==null || !reserve[((pixel&255)>>3)+(pixel>>11)*32];

        // Both forward probes in Grade may reach a flatter neighbour. Bound
        // the gradient of each bilinear patch once and mark only possible
        // cliffs. One 48-bit row per terrain strip, none on gentle tiles.
        static ulong[] CliffCells(Grid g){
            const int n=Grid.Steps,w=n+1;
            var e=g.Heights;
            float span=g.Size/n;
            ulong[] cells=null;
            for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                int k=j*w+i;
                float a=e[k],b=e[k+1],c=e[k+w],d=e[k+w+1];
                float x=Mathf.Max(Mathf.Abs(b-a),Mathf.Abs(d-c));
                float y=Mathf.Max(Mathf.Abs(c-a),Mathf.Abs(d-b));
                if(x*x+y*y<=span*span)continue;
                if(cells==null)cells=new ulong[n];
                cells[j]|=1ul<<i;
            }
            return cells;
        }
        static bool OnCliff(Grid g,ulong[] cliffs,float u,float v,float h,int land,float top,int pixel,bool[] reserve){
            const int n=Grid.Steps,w=n+1;
            int i=(int)(u*n),j=(int)(v*n);
            if((cliffs[j]&(1ul<<i))==0 || land!=10 || h<450 || h>=top || !Free(reserve,pixel))return false;
            var e=g.Heights;
            int k=j*w+i;
            float a=e[k],b=e[k+1],c=e[k+w],d=e[k+w+1],span=g.Size/n;
            float x=Mathf.Lerp(b-a,d-c,v*n-j),y=Mathf.Lerp(c-a,d-b,u*n-i);
            // Preserve the original distribution below a 45-degree face.
            return x*x+y*y>span*span && g.DensityWindow.At(pixel>>8).Percent(pixel&255)>=0;
        }

        // The old slope cut accepts a 4 m rise in 6 m along an axis, but
        // rejects the same hillside after rotating it. Recover only the
        // missing diagonals inside measured mountain forest. The existing
        // alpine thinning belt and all unmapped land keep the original cut.
        static bool Grade(District d,Vector2 p,float u,float v,float h,int land,float mountainTop){
            var g=d.G;
            float x=g.H(p+Vector2.right*6)-h,y=g.H(p+Vector2.up*6)-h;
            if(Mathf.Abs(x)+Mathf.Abs(y)<=4)return true;
            if(h<450 || h>=mountainTop || land!=10 || x*x+y*y>16)return false;
            int percent=g.DensityWindow.At((int)(v*256)).Percent((int)(u*256));
            if(percent<65)return false;
            // Also sample downhill. Reject cliffs, abrupt ridges and gullies
            // even if the forward samples see a smooth face.
            float west=h-g.H(p-Vector2.right*6),south=h-g.H(p-Vector2.up*6);
            // A height probe beyond the tile is clamped. In that direction
            // only the opposite six-metre sample has a full baseline.
            float inside=g.Size*.5f-6;
            if(Mathf.Abs(p.x)<=inside && Mathf.Abs(x-west)>1 ||
               Mathf.Abs(p.y)<=inside && Mathf.Abs(y-south)>1)return false;
            if(Mathf.Max(x*x,west*west)+Mathf.Max(y*y,south*south)>16)return false;
            float radius=g.Climate<=2?19:14;
            if(g.Clearances!=null)foreach(var site in g.Clearances)if(site.Contains(p,radius))return false;
            return CrownRoom(d,u,v,radius,true);
        }
        // A second lattice fills large canopy gaps. Its centres sit between
        // the first lattice's cells. Reconstruct the four neighbouring root
        // offsets instead of maintaining a second tile-sized spatial index.
        static bool Spaced(uint tile,int slots,int i,int j,float dx,float dy){
            for(int y=-1;y<=0;y++)for(int x=-1;x<=0;x++){
                uint seed=Mix(tile^unchecked((uint)((j+y)*slots+i+x)));
                float a=x+.09f+.82f*Low(seed)-dx,b=y+.09f+.82f*High(seed)-dy;
                if(a*a+b*b<.134f)return false;
            }
            return true;
        }
        // A larger crown belongs inside a natural stand. Test its entire
        // footprint against the existing mask, including narrow roads, water,
        // typed plantings and tile boundaries. No second mask.
        static bool CrownRoom(District d,float u,float v,float radius,bool seam=false){
            const int n=District.Pixels;
            float r=radius*n/d.G.Size;
            float x=u*n,y=v*n;
            int left=(int)(x-r),right=(int)(x+r),bottom=(int)(y-r),top=(int)(y+r);
            if(x<r || y<r || right>=n || top>=n){
                // Keep trunks inside. At mountain seams the neighbouring
                // tile is unavailable, but flight exclusions already include
                // adjacent facilities. Check every local cell of the crown.
                if(!seam)return false;
                float trunk=2*n/d.G.Size;
                if(x<trunk || y<trunk || x+trunk>=n || y+trunk>=n)return false;
                left=Math.Max(0,left);right=Math.Min(n-1,right);
                bottom=Math.Max(0,bottom);top=Math.Min(n-1,top);
            }
            var mask=d.Mask;
            for(int j=bottom;j<=top;j++){
                int stop=j*n+right;
                for(int k=j*n+left;k<=stop;k++)if(mask[k]!=District.Forest)return false;
            }
            return true;
        }
        // A wet climate alone overstates palms in closed forest. Keep palm
        // groves more frequent in the Neotropics, with within-stand variation
        // from the same field and roll as Family (Muscarella et al., 2020).
        static bool Hardwood(District d,float u,float v,int canopy,float mix,float roll){
            if(canopy<=70)return false;
            double lon=d.G.Lon;
            float chance=.05f+.38f*mix;
            float target=lon>=-118 && lon<=-34?.014f+.21f*mix*mix:.002f+.031f*mix*mix;
            chance+=Mathf.Clamp01((canopy-70)*.04f)*(target-chance);
            return roll>=chance && CrownRoom(d,u,v,19);
        }
        static void FillStand(District d,uint tile,int slots,float step,float lat,bool[] occupied,bool natural,float mountainTop,bool[] reserve,ulong[] cliffs){
            var g=d.G;
            float treeline=Wilderness.Treeline(g);
            var samples=g.DensityWindow;
            bool measured=samples.Codes!=null;
            float margin=Mathf.Min(5.1f,step*.43f);
            bool Interior(Vector2 point){
                const int mask=District.Forest|District.Block|District.Water|District.Verge|District.Urban|96;
                return (d.Zone(point)&mask)==District.Forest;
            }
            for(int j=1;j<slots;j++)for(int i=1;i<slots;i++){
                uint seed=Mix(tile^0x6ba520d9u^unchecked((uint)(j*slots+i)));
                float dx=(Low(seed)-.5f)*.35f,dy=(High(seed)-.5f)*.35f;
                float u=(i+dx)/slots,v=(j+dy)/slots;
                var p=new Vector2((u-.5f)*g.Size,(v-.5f)*g.Size);
                if(!Interior(p))continue;
                int x=(int)(u*256),y=(int)(v*256),pixel=x+256*y;
                if(occupied!=null && occupied[pixel])continue;
                int land=g.Cover==null?0:g.Cover[pixel];
                var habitat=TreeHabitat(g,land,u,v,true);
                if(habitat==Habitat.None)continue;
                if(!Spaced(tile,slots,i,j,dx,dy) ||
                   !Interior(p+Vector2.right*margin) || !Interior(p-Vector2.right*margin) ||
                   !Interior(p+Vector2.up*margin) || !Interior(p-Vector2.up*margin))continue;
                float patch=Stand(g,u,v,16,0x32416f21u);
                float opening=Stand(g,u,v,64,0x91ab04c7u);
                float density=Mathf.Clamp01(.5f+1.34f*(patch-.5f)+.87f*(opening-.5f));
                int canopy=measured?samples.At(y).Percent(x):-1;
                float cover=canopy<0?.82f:Mathf.Clamp01((canopy-15)/60f);
                uint pick=Mix(seed^0xa0bc2939u);
                float chance=cover*(.38f+.61f*density);
                // In a measured, closed stand admit a few more of the same
                // short-range candidates. Keep sparse and unmeasured gaps.
                if(land==10 && canopy>65){
                    float closed=Mathf.Clamp01((canopy-65)*.04f);
                    chance+=closed*Mathf.Min(.18f,(1-chance)*.6f);
                }
                if(Low(pick)>=chance)continue;
                float h=g.H(p);
                if(habitat==Habitat.Estimated && (h<=.5f || h>=treeline))continue;
                if(h<-.4f || h>3600 || !Grade(d,p,u,v,h,land,mountainTop))continue;
                if(cliffs!=null && OnCliff(g,cliffs,u,v,h,land,mountainTop,pixel,reserve))continue;
                float mix=Mathf.Clamp01(.5f+(Stand(g,u,v,32,0x4c6ba1a5u)-.5f)*1.52f);
                int kind=Family(g,lat,h,true,mix,High(pick)),variety=0;
                uint form=Mix(seed^0x2a523771u);
                if(kind==2 && natural && land==10 && Free(reserve,pixel) && Hardwood(d,u,v,canopy,mix,High(pick)))kind=0;
                if(land==95 && lat<30 && h<20){kind=0;variety=8;}
                else if(kind!=2)variety=RegionalForm(d,p,District.Forest,h,kind,mix,Low(form),High(form));
                uint pose=Mix(seed^0xf9510dfbu);
                float scale=.55f+.34f*Low(pose)+.17f*density;
                if(kind==0 && h<900 && (g.Climate==1 || g.Climate==2))scale+=.16f;
                // Grow only sheltered secondary trees in closed stands. A
                // narrow conifer needs more help filling its share of the grid.
                ushort rank=0;
                if(natural && land==10 && canopy>75 && g.Climate>2 &&
                   (h<2000 || kind==1 && h<mountainTop) && Free(reserve,pixel)){
                    if(kind==1 && h>450 && h<mountainTop)rank=(ushort)(pose&65535);
                    // Reserve the maximum reach before interpolation. A denser
                    // sample must never shrink a tree near the edge of a stand.
                    float extra=kind==1?.18f:.08f;
                    // Fade the old 2 km cutoff into the local mountain belt.
                    if(h>=2000)extra*=Mathf.Clamp01((mountainTop-h)/Mathf.Min(400,mountainTop-2000));
                    // Include the whole projected conifer card for new growth.
                    float reach=kind!=1?10:reserve!=null || h>=2000?6.5f:6;
                    if(CrownRoom(d,u,v,scale*(1+extra)*reach))
                        scale*=1+Mathf.Clamp01((canopy-75)*.05f)*extra;
                }
                d.Plants.Add(new Plant{Position=Batch.P(p,h-.39f),Kind=kind,Variety=variety,
                    Size=scale,Yaw=High(pose)*360,Infill=true,RangeRank=rank});
            }
        }
        static uint Mix(uint n){
            unchecked{
                n=(n^(n>>16))*0x7feb352du;
                n=(n^(n>>15))*0x846ca68bu;
                return n^(n>>16);
            }
        }
        static float Low(uint n)=>(n&65535)/65536f;
        static float High(uint n)=>(n>>16)/65536f;
        static float Corner(int x,int y,uint salt){
            return Low(Mix(unchecked((uint)x*0x85ebca6bu+(uint)y*0xc2b2ae35u+salt)));
        }
        // Tile-local fractions avoid loss of precision near the antimeridian.
        // The lattice wraps east-west and uses Mercator's north-to-south Y.
        internal static float Stand(Grid g,float u,float v,int cells,uint salt){
            float x=u*cells,y=(1-v)*cells;
            int i=(int)x,j=(int)y,mask=Grid.N*cells-1;
            int west=(g.X*cells+i)&mask,east=(west+1)&mask,north=g.Y*cells+j;
            float a=x-i,b=y-j;
            a=a*a*(3-2*a);b=b*b*(3-2*b);
            float top=Corner(west,north,salt),bottom=Corner(west,north+1,salt);
            top+=a*(Corner(east,north,salt)-top);
            bottom+=a*(Corner(east,north+1,salt)-bottom);
            return top+b*(bottom-top);
        }
        static int Family(Grid g,float lat,float h,bool forest,float mix,float roll){
            int climate=g.Climate;
            if(climate==3 || Wilderness.Arid(climate))return 0;
            if(climate==1 || climate==2 || climate==0 && lat<28 && h<400)
                return h<900 && roll<.05f+.38f*mix?2:0;
            bool boreal=climate>=17 && climate<=28 && (climate%4==3 || climate%4==0);
            bool pacific=g.Lat>39 && g.Lat<59 && g.Lon> -137 && g.Lon< -115;
            float belt=Mathf.Clamp01((h-950)/760);
            float conifers=boreal?.87f:pacific && forest?.69f:lat>53?.52f:.14f;
            conifers+=(mix-.5f)*(boreal?.37f:pacific || lat>53?.79f:.49f);
            return roll<Mathf.Max(belt,conifers)?1:0;
        }
        // Model IDs 0..42 also appear in existing editor previews and pollinator
        // batches. Keep them stable by appending the new near and distant pairs.
        const int FirstCount=5,AddedCount=3,AddedFirst=Pollinators.ButterflyWing+1;
        public const int RegionalFirst=25,RegionalCount=FirstCount+AddedCount;
        public const int Sapling=AddedFirst+2*AddedCount,LightGrass=Sapling+1,Backdrop=LightGrass+1;
        public static bool NearRegional(int id)=>
            id>=RegionalFirst && id<RegionalFirst+FirstCount || id>=AddedFirst && id<AddedFirst+AddedCount;
        public static int TreeModel(int variety,bool near){
            if(variety>=4 && variety<4+FirstCount)
                return RegionalFirst+variety-4+(near?0:FirstCount);
            if(variety>=4+FirstCount && variety<4+RegionalCount)
                return AddedFirst+variety-4-FirstCount+(near?0:AddedCount);
            if(variety>=1 && variety<=3)return (near?14:17)+variety;
            throw new ArgumentOutOfRangeException(nameof(variety));
        }
        static int RegionalForm(District d,Vector2 p,int flags,float elevation,int kind,float mix,float roll,float blend){
            Grid g=d.G;
            double lat=g.Lat,lon=g.Lon;
            bool forest=(flags&District.Forest)!=0;
            if(kind==1){
                bool pacific=lat>39 && lat<59 && lon> -137 && lon< -115;
                bool japan=lat>30 && lat<41 && lon>129 && lon<142;
                if(elevation<1600 && pacific && roll<.1f+.78f*mix)return 7;
                if(elevation<1250 && japan && roll<.08f+.62f*mix)return 7;
                return 0;
            }
            // Jacaranda is a planted accent in warm parks and built-up areas.
            // Keep it out of climate-only wilderness and uninterrupted forest.
            if(g.Climate==0 && elevation<1750 && (flags&(District.Meadow|District.Urban))!=0 &&
                (lat>24 && lat<29 && lon> -83 && lon< -79 ||
                 lat>32 && lat<35 && lon> -121 && lon< -116 ||
                 lat< -21 && lat> -35 && lon>145 && lon<154 ||
                 lat< -22 && lat> -30 && lon>25 && lon<32 ||
                 lat< -19 && lat> -31 && lon> -59 && lon< -40) &&
                roll<.025f+.29f*mix*mix)return 10;
            if(lat< -15 && lat> -44 && lon>112 && lon<154 && roll<.36f+.62f*mix)return 5;
            // Use nearby water as a local cue, never as permission to plant in it.
            if(Math.Abs(lat)>26 && Math.Abs(lat)<58 && elevation<1100){
                bool eastUS=lat>28 && lat<46 && lon> -98 && lon< -66;
                if(roll<(eastUS?.84f:.61f)){
                    var east=Vector2.right*19;var north=Vector2.up*19;
                    if(((d.Zone(p+east)|d.Zone(p-east)|d.Zone(p+north)|d.Zone(p-north))&District.Water)!=0)
                        return eastUS && blend<.27f+.56f*mix?9:4;
                }
                if(eastUS && elevation<480 && blend<.02f+.17f*mix*mix)return 9;
            }
            if(elevation<900 && Math.Abs(lat)<23 && forest && (g.Climate<=2) &&
                (lon> -100 && lon< -34 || lon> -17 && lon<32 || lon>95 && lon<140) &&
                roll<.065f+.44f*mix*mix)return 11;
            if(elevation<1550 && lat>28 && lat<46 && lon>123 && lon<147 && roll<.065f+.55f*mix*mix)return 6;
            if(elevation<1200 && lat>38 && lat<49 && lon> -90 && lon< -65 && roll<.04f+.33f*mix*mix)return 6;
            if(lat>44 && lat<70 && elevation<1550 && blend<.07f+.64f*(1-mix))return 1;
            if(lat>30 && lat<44 && lon>=-10 && lon<40 && elevation<1400 && blend<.055f+.54f*mix*mix)return 2;
            if(elevation<1350 && (g.Climate==0 || g.Climate==3 || g.Climate==6) &&
                (lat>6 && lat<27 && lon>68 && lon<83 ||
                 lat> -29 && lat<26 && lon>14 && lon<47) && blend<.28f+.68f*mix)return 3;
            return 0;
        }
        // Reuse the renderer's current ground sample. No extra instances or searches.
        public static int GroundCover(int flags,float height,uint sample,uint patch){
            if(height>1850 && sample%7==0)return 24;
            if((flags&District.Forest)!=0){
                // Group shade-tolerant plants. Sun-loving blooms stay in the gaps.
                if(height<1850 && (patch&3)==0 && sample%3==0)return Sapling;
                if((patch&3)!=0 && sample%4==0)return 21;
                if(height<2450 && sample%31==0)return Pollinators.Bloom;
            }else if((flags&District.Meadow)!=0){
                if(height<2450 && sample%13==0)return Pollinators.Bloom;
                if(patch%5==1 && sample%3==0)return 22+(int)(patch%2);
            }
            return 3;
        }
        void Card(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,int style,float v0=0,float height=1) {
            m.Face(World(a),World(b),World(c),World(d),color,style,1,height,v0);
        }
        // Signed UVs are the ellipsoid's principal and transverse radii, in local
        // metres. The normal carries its 3D principal direction. Storage corners
        // straddle all three axes to keep automatic Mesh.bounds conservative.
        int splatIndex;
        // A folded diamond follows the midrib. Vary pitch, roll and apical
        // droop independently, even for adjacent leaves on one terminal shoot.
        void Blade(Vector3 p,Vector3 direction,float length,float seed,int color,bool needle){
            Vector3 d=(direction+Vector3.down*(.13f+.16f*Mathf.Cos(seed*5.9f))).normalized;
            var side=Vector3.Cross(d,Mathf.Abs(d.y)>.91f?Vector3.forward:Vector3.up).normalized;
            var normal=Vector3.Cross(side,d);
            float roll=Mathf.Sin(seed*2.71f)*1.16f;
            Vector3 w=(side*Mathf.Cos(roll)+normal*Mathf.Sin(roll))*(length*(needle?.245f:.599f));
            var mid=p+d*length*(.46f+.09f*Mathf.Sin(seed*1.99f))-normal*(length*.053f);
            var end=p+d*length-Vector3.up*length*(.061f+.1f*Mathf.Sin(seed*3.8f));
            int k=m.V.Count;float before=m.Seed;m.Seed=needle?-1-Mathf.Abs(seed):1+Mathf.Abs(seed);
            m.Face(World(p),World(mid+w),World(end),World(mid-w),color,31,1,1);
            m.Seed=before;
            var N=Vector3.Cross(w,end-p).normalized;
            if(N.y<0)N=-N;
            var shade=(p-new Vector3(0,5.6f,0)).normalized;
            for(int i=0;i<4;i++)m.Normals[k+i]=Rotate((N*.67f+shade*.58f+Vector3.up*.49f+
                side*(i==1?.27f:i==3?-.27f:0)).normalized,yaw);
        }
        // A short branchlet starts at the node, bends towards the light, then
        // forks again. Use crossed, tapering slivers for the finest internodes.
        // The wood remains visible between leaves and in the dormant crown.
        void Twig(Vector3 a,Vector3 b,float radius,int color){
            var d=(b-a).normalized;
            var u=Vector3.Cross(d,Mathf.Abs(d.y)>.93f?Vector3.forward:Vector3.up).normalized;
            var v=Vector3.Cross(u,d);
            m.Tri(World(a-u*radius),World(a+u*radius),World(b),color,10);
            m.Tri(World(a-v*radius),World(a+v*radius),World(b),color,10);
        }
        void Spray(Vector3 c,Vector3 d,Vector3 w,Vector3 n,float radius,int tint,bool pine,float seed){
            int forks=radius>.75f?(pine?3:2):1;
            float len=Mathf.Clamp(radius*.64f,.26f,.84f);
            for(int j=0;j<forks;j++){
                float a=seed+j*2.39996f;
                Vector3 lateral=w*Mathf.Cos(a)+n*Mathf.Sin(a);
                var start=c;
                var tip=c+len*(d*(.61f+.38f*Mathf.Sin(a*3.79f))+lateral*.72f+Vector3.up*(pine?-.23f:.18f));
                Vector3 stem=(tip-start).normalized;
                var edge=Vector3.Cross(stem,d).normalized;
                Twig(start,tip,pine?.007f:.009f,0x574531);
                int leaves=pine?7:6;
                for(int i=0;i<leaves;i++){
                    float f=(i+.87f)/leaves,theta=a+i*2.39996f;
                    var outDir=Vector3.Cross(edge,stem)*Mathf.Cos(theta)+edge*Mathf.Sin(theta);
                    var dir=outDir*(1-.41f*f)+stem*(.28f+.49f*f)+Vector3.up*(.18f*Mathf.Sin(theta*3.57f));
                    float l=(pine?.19f:.198f)*(.98f+.31f*Mathf.Cos(theta*4.11f));
                    var bud=Vector3.Lerp(start,tip,f);
                    if(!pine && i%3==1){
                        var end=bud+dir*(l*.87f);
                        Twig(bud,end,.0043f,0x493728);
                        bud=end;
                    }
                    Blade(bud,dir,l,theta,tint,pine);
                }
            }
        }
        void Flock(Vector3 center,Vector3 axis,float radius,float transverse,int colour,int id){
            if(id==14 || id==20){
                // Render close branches in object space. Identical vertices and
                // alpha are used by the sun and camera, including the wind.
                var d=axis.normalized;
                var baseSide=Vector3.Cross(d,Mathf.Abs(d.y)<.95f?Vector3.up:Vector3.forward).normalized;
                var rise=Vector3.Cross(baseSide,d);
                float phase=++splatIndex*2.399963f;
                var outward=(center-new Vector3(0,6.1f,0)).normalized;
                if(hero){
                    Spray(center,d,baseSide,rise,radius,colour,id==20,phase);
                    if(radius<.71f)return;
                }
                // The oak spends its second panel on a connecting woody spur.
                int panels=oak?1:hero?3:splatIndex%3==0?2:1;
                for(int j=0;j<panels;j++){
                    float phi=phase+j*1.36f;
                    var w=baseSide*Mathf.Cos(phi)+rise*Mathf.Sin(phi);
                    float stretch=.99f+.12f*Mathf.Cos(phi*2.92f);
                    var along=(d+rise*.23f*Mathf.Sin(phi*4.26f))*radius*(id==20?.97f:.88f)*stretch;
                    var across=w*transverse*(1.23f-.14f*Mathf.Sin(phi*3.91f));
                    // The baked junction is at the UV centre. Keep the diagonal
                    // through it pinned to the supporting branch, even on a fold.
                    var c=center;
                    var bend=Vector3.Cross(d,w)*(.31f*transverse);
                    float saved=m.Seed;
                    m.Seed=splatIndex*.618034f+j*.43f;
                    int begin=m.V.Count;
                    m.Face(World(c-along-across),World(c+along-across*.85f-bend),World(c+along+across),World(c-along+across-bend),
                        colour,id==14?29:30,2,2,-1,-1);
                    for(int k=0;k<4;k++){
                        var growth=(k==0 || k==3?-d:d)*.25f+(k<2?-w:w)*.43f;
                        m.Normals[begin+k]=Rotate((outward*.73f+Vector3.up*.77f+growth).normalized,yaw);
                    }
                    m.Seed=saved;
                }
                return;
            }
            int start=m.V.Count;
            float a=radius*factor,b=transverse*factor;
            Vector3 p=World(center),u=V(a,0,a),v=V(0,b,0);
            float last=m.Seed;
            m.Seed=++splatIndex*.618033989f;
            m.Face(p-u-v,p+u-v,p+u+v,p-u+v,colour,id,2*a,2*b,-b,-a);
            m.Seed=last;
            Vector3 dir=Rotate(axis.normalized,yaw);
            for(int i=start;i<start+4;i++)m.Normals[i]=dir;
        }
        void Stem(Vector3 basePoint,Vector3 tip,float r0,float r1,int sides,int colour){
            var axis=(tip-basePoint).normalized;
            var x=Vector3.Cross(Mathf.Abs(axis.x)<.87f?Vector3.right:Vector3.forward,axis).normalized;
            var z=Vector3.Cross(axis,x);
            float step=2*Mathf.PI*r0/sides;
            for(int i=0;i<sides;i++){
                float a=i*Mathf.PI*2/sides,b=(i+1)*Mathf.PI*2/sides;
                var u=x*Mathf.Cos(a)+z*Mathf.Sin(a);var v=x*Mathf.Cos(b)+z*Mathf.Sin(b);
                int k=m.V.Count;
                m.Face(World(basePoint+u*r0),World(basePoint+v*r0),World(tip+v*r1),World(tip+u*r1),
                    colour,10,step,-1,basePoint.y,step*i);
                if(sides<4)continue;
                // Soften the trunk facets while keeping a suggestion of ridges.
                var face=m.Normals[k];
                m.Normals[k]=m.Normals[k+3]=(Rotate(u,yaw)+face*.21f).normalized;
                m.Normals[k+1]=m.Normals[k+2]=(Rotate(v,yaw)+face*.21f).normalized;
            }
        }
        // One tapered triangle keeps each major fork visible at distance.
        // The leader runs into the crown even when a fork is viewed edge-on.
        void FarLimb(Vector3 basePt,Vector3 tip,float width,int tint){
            var d=(tip-basePt).normalized;
            var w=(Vector3.up-d*d.y).normalized*width;
            m.Tri(World(basePt-w),World(basePt+w),World(tip),tint,10);
        }
        bool hero,oak;
        // End shoots are anchored to actual fork tips. Individual blades only
        // exist on the nearest instances. Each blade is a tapered, veined cutout.
        void Shoot(Vector3 root,Vector3 end,float phase,bool pine){
            Vector3 d=(end-root).normalized;
            var across=Vector3.Cross(d,Mathf.Abs(d.y)>.94f?Vector3.forward:Vector3.up).normalized;
            var normal=Vector3.Cross(across,d);
            var bend=Vector3.Lerp(root,end,.54f)+(end-root).magnitude*
                (across*(.125f*Mathf.Sin(phase*3.11f))+normal*(pine?-.13f:.09f*Mathf.Cos(phase*1.93f)));
            Stem(root,bend,.031f,.019f,3,0x62503d);
            Stem(bend,end,.02f,.006f,3,0x584433);
            for(int j=0;j<3;j++){
                float a=phase+j*2.4f;
                var lateral=across*Mathf.Cos(a)+normal*Mathf.Sin(a);
                var p=j==0?Vector3.Lerp(root,bend,.63f):Vector3.Lerp(bend,end,j==1?.35f:1);
                var q=p+(d*.87f+lateral*.74f+Vector3.up*(pine?-.16f:.34f))*
                    ((pine?.46f:.69f)*(1+.22f*Mathf.Cos(a*3.17f)));
                var side=Vector3.Cross(q-p,normal+Vector3.up*.45f).normalized;
                var axis=(q-p).normalized;
                Stem(p,q,.0095f,.002f,3,0x685334);
                // Three short independently inclined sprays follow each terminal twig.
                // Keep the separately modelled tip leaves outside of the inner sprays.
                Flock(Vector3.Lerp(p,q,.34f),axis+side*(j-1)*.43f,pine?.49f:.66f,pine?.31f:.51f,
                    pine?0x476439:j==1?0x71893a:0x587332,pine?20:14);
                int n=pine?10:7;
                for(int i=0;i<n;i++){
                    float t=(i+.6f)/n,seed=phase+i*2.4f+j*3.7f;
                    var baseP=Vector3.Lerp(p,q,t);
                    float sign=(i&1)==0?1:-1;
                    var outDir=(axis*(.42f+.27f*t)+side*sign*(.71f+.23f*Mathf.Cos(seed))
                        +Vector3.up*(.39f*Mathf.Sin(seed)-.18f)).normalized;
                    float len=(pine?.127f:.174f)*(.96f+.22f*Mathf.Cos(seed*9));
                    if(!pine && i%3==1){
                        var twig=baseP+(axis+outDir)*(.13f+.063f*Mathf.Sin(seed*5.19f));
                        Twig(baseP,twig,.0052f,0x53402d);
                        baseP=twig;
                    }
                    int c=pine?(i%2==0?0x345337:0x537641):i%3==0?0x516c30:i%3==1?0x76913b:0x3d5a28;
                    Blade(baseP,outDir,len,seed,c,pine);
                }
            }
        }
        // A chain of independent cylinders leaves a step and sometimes an
        // open wedge at a bend. Transport one ring across each joint instead.
        // Only the closest oak needs this sweep. The additional rings follow
        // the old centreline so the fine shoots still meet their parent limb.
        void Limb(Vector3[] knots,float[] radius,int sides,int bark){
            var points=new Vector3[sides];
            var normals=new Vector3[sides];
            var axis=(knots[1]-knots[0]).normalized;
            var across=Vector3.Cross(Mathf.Abs(axis.x)<.87f?Vector3.right:Vector3.forward,axis).normalized;
            float length=0;
            for(int i=0;i<knots.Length;i++){
                bool last=i==knots.Length-1;
                var before=i==0?axis:(knots[i]-knots[i-1]).normalized;
                var after=last?before:(knots[i+1]-knots[i]).normalized;
                axis=(before+after).normalized;
                var other=Vector3.Cross(axis,across).normalized;
                across=Vector3.Cross(other,axis).normalized;
                var originPoint=World(knots[i]);
                float delta=i==0?0:Vector3.Distance(knots[i-1],knots[i]);
                float width=2*Mathf.PI*radius[0]/sides;
                Vector3 prev=default,prevN=default,lower=default,lowerN=default;
                var closing=points[0];var closingN=normals[0];
                for(int j=0;j<=sides;j++){
                    float angle=(j%sides)*(2*Mathf.PI/sides);
                    var n=Rotate(across*Mathf.Cos(angle)+other*Mathf.Sin(angle),yaw);
                    var p=originPoint+n*(radius[i]*factor);
                    var old=j==sides?closing:points[j];
                    var oldN=j==sides?closingN:normals[j];
                    if(i>0 && j>0){
                        int k=m.V.Count;
                        m.Face(lower,old,p,prev,bark,10,width,delta,length,width*(j-1));
                        m.Normals[k]=lowerN;m.Normals[k+1]=oldN;
                        m.Normals[k+2]=n;m.Normals[k+3]=prevN;
                    }
                    if(j<sides){points[j]=p;normals[j]=n;}
                    prev=p;prevN=n;lower=old;lowerN=oldN;
                }
                length+=delta;
            }
        }
        void Oak(bool close){
            const int bark=0x68533e;
            if(close){
                var ankle=V(.085f,1.18f,-.04f);var fork=V(.52f,3.3f,.16f);
                if(hero){
                    var top=V(-.19f,8.1f,-.26f);
                    Limb(new[]{V(0,-.69f,0),ankle,Vector3.Lerp(ankle,fork,.74f),fork,Vector3.Lerp(fork,top,.14f),top},
                         new[]{.435f,.32f,.289f,.28f,.254f,.087f},9,bark);
                }else{
                    Stem(V(0,-.69f,0),ankle,.435f,.298f,8,bark);
                    Stem(ankle,fork,.336f,.28f,7,bark);
                    Stem(fork,V(-.19f,8.1f,-.26f),.281f,.087f,6,0x604830);
                }
                for(int j=0;j<5;j++){
                    float a=j*2.4f;
                    Stem(Polar(.76f,-.31f,a),ankle*.62f,.145f,.08f,3,0x5b4837);
                }
            }else Stem(V(0,-.2f,0),V(0,6.5f,0),.405f,.196f,3,bark);
            // Fork height, limb length and terminal clusters all change together
            // between the lower spreading branches and the upright crown.
            for(int j=0;j<8;j++){
                float a=j*2.399963f+.41f,t=j/7f;
                Vector3 dir=Polar(1,0,a),side=Polar(1,0,a+Mathf.PI*.5f);
                float forkHeight=2.34f+t*3.86f;
                Vector3 root=forkHeight<3.3f?Vector3.Lerp(V(.085f,1.18f,-.04f),V(.52f,3.3f,.16f),(forkHeight-1.18f)/2.12f):
                    Vector3.Lerp(V(.52f,3.3f,.16f),V(-.19f,8.1f,-.26f),(forkHeight-3.3f)/4.8f);
                Vector3 elbow=root+dir*(1.93f-.49f*t)+Vector3.up*(1.03f+.31f*(j%3));
                Vector3 centre=dir*(4.22f-2.1f*t+.71f*Mathf.Sin(a*2.18f))+Vector3.up*(4.57f+5.44f*t+.63f*Mathf.Sin(j*3.7f));
                int tint=j<3?0x5f903f:j<6?0x769e46:0x87ab4e;
                if(!close){
                    Flock(centre,side+Vector3.up*.19f,3.32f,2.79f,tint,25);
                    continue;
                }
                if(hero){
                    var knee=Vector3.Lerp(root,elbow,.47f)+side*(.31f*Mathf.Sin(a*3.37f))-Vector3.up*.21f;
                    var inBend=Vector3.Lerp(root,knee,.64f);
                    var outBend=Vector3.Lerp(knee,elbow,.36f);
                    Limb(new[]{root,inBend,knee*.5f+(inBend+outBend)*.25f,outBend,elbow},
                         new[]{.2f,.17f,.158f,.145f,.117f},6,bark);
                }else Stem(root,elbow,.195f,.12f,4,bark);
                if(hero){
                    var inner=Vector3.Lerp(elbow,centre,.48f)+side*(.92f*Mathf.Sin(a*3.19f))+Vector3.up*.64f;
                    Shoot(elbow,inner,a+.65f,false);
                    if(j%2==1)Shoot(elbow,inner+side*.81f-Vector3.up*.49f,a-1.23f,false);
                }
                for(int s=-1;s<=1;s+=2){
                    float split=Mathf.Sin(4.71f*j+1.75f*s);
                    var tip=centre+side*(s*(.915f+.31f*split))+Vector3.up*(s*.36f+.52f*split);
                    var joint=Vector3.Lerp(elbow,tip,.54f);
                    if(hero){
                        joint+=side*(.28f*split)+dir*.23f-Vector3.up*(.11f+.17f*split);
                        var bendStart=Vector3.Lerp(elbow,joint,.68f);
                        Limb(new[]{elbow,bendStart,joint,tip},new[]{.112f,.084f,.072f,.028f},4,bark);
                    }else Stem(elbow,tip,.106f,.03f,3,bark);
                    if(j>3 && s>0)Flock(joint,dir+Vector3.up*.61f,1.86f,1.07f,0x4a732e,14);
                    Flock(tip,dir+Vector3.up*.59f,1.73f,1.16f,tint,14);
                    for(int k=0;k<7;k++){
                        float scatter=Mathf.Sin(j*4.17f+k*8.94f+s*4.57f);
                        float angle=a+k*2.399963f+s*.793f+scatter*.56f;
                        float lift=(k-2.33f)*.36f+split*.31f+scatter*.29f;
                        var radial=Polar(1.37f+.39f*scatter-.32f*Mathf.Abs(lift),lift,angle);
                        var node=Vector3.Lerp(joint,tip,Mathf.Clamp01(.36f+.15f*k+.21f*scatter));
                        var p=node+radial;
                        if(hero)Shoot(node,p,angle,false);
                        else FarLimb(node,p,.043f,0x574333);
                        Flock(p,radial+dir*.57f+Vector3.up*(.3f+scatter*.35f),
                            (1.42f+.34f*Mathf.Sin(k*3.7f+a)),.78f+.15f*scatter,
                            k<2?0x426429:k>=4 && j>=3?0x729346:tint,14);
                    }
                }
            }
            // Central volumes close the canopy in nadir views.
            if(!close)Flock(V(0,6.44f,.1f),Vector3.up,2.84f,3.61f,0x4b742e,25);
            var shoulder=V(.51f,8.66f,.04f);var apex=V(-.3f,10.09f,.46f);
            Flock(shoulder,V(0,1,.27f),2.36f,2.12f,0x73943a,close?14:25);
            Flock(apex,V(1,.17f,.18f),2.39f,1.92f,0x89ad48,close?14:25);
            if(!close)return;
            Stem(V(-.19f,8.1f,-.26f),shoulder,.094f,.069f,3,bark);
            Stem(shoulder,apex,.071f,.03f,3,bark);
            for(int i=0;i<11;i++){
                var v=Polar(1.23f+.24f*(i%4),1.15f-.34f*(i%4)+.31f*Mathf.Cos(i*4.23f),i*2.4f);
                var node=Vector3.Lerp(shoulder,apex,1-.23f*(i%4));
                if(hero)Shoot(node,node+v,i*2.41f,false);
                else FarLimb(node,node+v,.038f,bark);
                Flock(node+v,v,1.51f,.74f+.085f*(i%4),i%2==0?0x80a544:0x8fb149,14);
            }
        }
        void Spruce(bool close){
            const int bark=0x5c4432;
            Stem(V(0,-.15f,0),V(0,13.45f,0),.34f,.04f,close?7:3,bark);
            for(int layer=0;layer<8;layer++){
                float t=layer/7f,r=3.07f-2.27f*t,h=3.18f+9.33f*t;
                int arms=6-layer/2;
                Vector3 core=V(0,h,0);
                int colour=layer<3?0x3b663d:layer<6?0x497640:0x609155;
                if(!close){
                    // An oblate ellipsoid gives the lower tiers their horizontal
                    // spread, then narrows to the upright leader of the crown.
                    Flock(core,Vector3.up,1.74f,r*1.42f,colour,26);
                    if(layer<4)Flock(core+Polar(r*.6f,-.45f,layer*2.4f),Polar(1,-.28f,layer*2.4f),1.83f,1.11f,colour,26);
                    continue;
                }
                Flock(core,Vector3.up,1.91f,r*.81f,0x305330,20);
                for(int i=0;i<arms;i++){
                    float angle=i*2*Mathf.PI/arms+layer*2.39996f+.17f*Mathf.Sin(i*5.37f+layer*1.71f);
                    Vector3 dir=Polar(1,0,angle),side=Polar(1,0,angle+1.57f);
                    float length=r*(1+.174f*Mathf.Cos(angle*3.73f));
                    var socket=core+Vector3.up*(.31f*Mathf.Sin(angle*3.51f));
                    var tip=socket+dir*length-Vector3.up*(.67f-.77f*t+.43f*Mathf.Sin(i*1.72f+layer));
                    var wrist=Vector3.Lerp(socket,tip,.58f);
                    if(hero){
                        wrist-=Vector3.up*(.14f+.11f*Mathf.Cos(angle*2.41f));
                        Stem(socket,wrist,.083f,.047f,4,bark);
                        Stem(wrist,tip,.051f,.014f,3,bark);
                    }else Stem(socket,tip,.083f,.014f,3,bark);
                    Flock(wrist,tip-socket,r*.79f,.75f,colour,20);
                    for(int s=-1;s<=1;s+=2){
                        var twig=dir+side*s*.61f-Vector3.up*(.34f+.26f*Mathf.Cos(angle*2.57f+s));
                        var bud=Vector3.Lerp(wrist,tip,.69f)+side*s*r*.159f-Vector3.up*.16f;
                        if(hero)Shoot(wrist,bud,angle+s*2,true);
                        else FarLimb(wrist,bud,.031f,bark);
                        Flock(bud,twig,.82f+r*.19f,.48f,colour,20);
                    }
                }
            }
            Flock(V(0,13.14f,0),Vector3.up,1.53f,.67f,0x649159,close?20:26);
        }
        // Birch has a light, drooping fringe. Cypress hugs the leader. Acacia
        // spreads in two shallow fans. Both levels share the terminal positions.
        void Woodland(int variety,bool close){
            bool birch=variety==1,cypress=variety==2;
            int bark=birch?0xd7d2bb:cypress?0x69523c:0x594533;
            var fork=V(birch?.29f:cypress?.04f:-.27f,cypress?12.51f:birch?10.61f:3.15f,birch?.13f:0);
            var basePt=V(0,-.58f,0);
            Stem(basePt,close || cypress || birch?fork:V(0,6.53f,0),birch?.235f:.34f,
                cypress?.044f:birch?.067f:close?.193f:.062f,close?7:3,bark);
            if(birch && close)for(int i=1;i<15;i++){
                float t=.044f+.052f*i,a=i*2.39996f;
                float r=.244f-.169f*t;
                var p=Vector3.Lerp(basePt,fork,t)+Polar(r,0,a);
                var w=Polar(r*.44f,0,a+1.57f);
                Quad(p-w,p+w,p+w*.32f+Vector3.up*.082f,p-1.1f*w+Vector3.up*.035f,0x554d46,10);
            }
            for(int i=0;i<11;i++){
                float a=i*2.39996f,t=i/10f;
                var root=fork*(cypress?.04f+.81f*t:birch?.32f+.64f*t:.59f+.41f*t);
                float spread=cypress?.61f-.39f*t:birch?2.36f-1.61f*t:4.72f-3.71f*t;
                var crook=root+Polar(.52f*spread,cypress?1.03f:birch?1.34f:2.43f+.85f*t,a+.21f);
                var tip=root+Polar(spread,cypress?1.92f:birch?2.13f:3.51f+.45f*Mathf.Cos(a*1.43f),a);
                int color=cypress?(i<5?0x305639:0x476c3b):birch?(i%2==0?0x99ad53:0x76a051):0x859548;
                float length=cypress?2.04f:birch?2.19f:1.04f;
                float width=cypress?1.03f-.58f*t:birch?1.73f:2.65f;
                if(!close){
                    if(!birch && !cypress && i<4)FarLimb(V(0,root.y,0),tip,.143f,bark);
                    Flock(tip,Vector3.up,length,width,color,cypress?26:25);
                    continue;
                }
                Stem(root,crook,cypress?.063f:birch?.088f:.134f,.052f,3,bark);
                Stem(crook,tip,.055f,.019f,3,bark);
                Flock(tip,cypress?Vector3.up:tip-crook,cypress?2:1.79f,cypress?width:1.1f,color,cypress?20:14);
                for(int j=0;j<4;j++){
                    float b=a+j*1.570796f;
                    float rise=cypress?(j-1.5f)*.63f:birch?.31f-.37f*j:.17f*Mathf.Sin(2.8f*j+i);
                    var end=tip+Polar(width*.51f,rise,b);
                    Stem(tip,end,.028f,.009f,3,bark);
                    if(cypress){
                        Flock(end,Polar(.18f,1,b),1.6f,width*.59f,color,20);
                        Flock(end-Vector3.up*.39f,Polar(.27f,1,b+1.57f),1.3f,width*.65f,0x365634,20);
                    }else if(birch){
                        Flock(end,Polar(.48f,-1,b),1.58f,.89f,color,14);
                        if(j!=2)Flock(end+Vector3.up*.52f,Polar(.24f,1,b),1.42f,.84f,0x88a548,14);
                    }else{
                        Flock(end,Polar(1,.21f,b),1.71f,.89f,color,14);
                        Flock(end+Vector3.up*.25f,Polar(1,.18f,b+1.57f),1.66f,.84f,j==1?0xa2aa53:0x788c43,14);
                    }
                }
            }
        }
        // Near and distant forms share crown anchors and a trunk. Distant crowns
        // use the existing anisotropic foliage kernels, without extra materials.
        void Willow(bool close){
            const int bark=0x655038;
            var crotch=V(.36f,3.4f,-.17f);
            Stem(V(0,-.65f,0),close?crotch:V(.36f,8.83f,-.17f),.45f,close?.31f:.093f,close?7:3,bark);
            for(int i=0;i<9;i++){
                float a=i*2.39996f;
                var knuckle=crotch+Polar(1.9f,4.4f+.67f*Mathf.Sin(i),a);
                var tip=knuckle+Polar(1.49f,.57f*Mathf.Cos(2*a),a);
                int tint=i%3==0?0x8eae49:i%3==1?0x709b44:0x679145;
                if(!close){
                    if(i<3)FarLimb(crotch,tip,.186f,bark);
                    Flock(tip-Vector3.up*1.74f,Vector3.up,3.73f,1.64f,tint,25);
                    continue;
                }
                Stem(crotch,knuckle,.19f,.105f,4,bark);
                Stem(knuckle,tip,.109f,.044f,3,bark);
                Flock(knuckle,tip-knuckle,2.31f,1.61f,0x81aa4b,14);
                for(int j=-1;j<=1;j++){
                    var shoulder=tip+Polar(.85f,.37f,a+j*1.34f);
                    float length=3.25f+.65f*(j+1)+.7f*Mathf.Sin(i*2.7f+j);
                    var end=shoulder+Polar(.21f,-length,a);
                    Stem(tip,shoulder,.049f,.026f,3,bark);
                    Stem(shoulder,end,.03f,.006f,3,bark);
                    if(j!=0)Blade(end,Polar(.48f,-1,a+j),.37f,a+j,tint,true);
                    Flock(Vector3.Lerp(shoulder,end,.24f),Vector3.down,length*.43f,.74f,tint,14);
                    Flock(Vector3.Lerp(shoulder,end,.76f),Vector3.down,length*.42f,.49f,0x628538,14);
                }
            }
            Flock(V(.23f,8.88f,0),Vector3.up,1.68f,3.19f,0x93ac52,close?14:25);
        }

        void Gum(bool close){
            const int bark=0xc1b49f;
            var knee=V(.14f,3.3f,-.21f);
            var fork=V(-.56f,6.27f,.37f);
            if(close){
                Stem(V(0,-.62f,0),knee,.4f,.29f,7,0x9c8a70);
                Stem(knee,fork,.31f,.22f,6,bark);
                // Curl narrow lengths of shed outer bark away from the trunk.
                for(int i=0;i<7;i++){
                    float a=i*2.4f;
                    var start=Vector3.Lerp(knee,fork,.24f+.104f*i)+Polar(.21f,0,a);
                    var curl=start+Polar(.19f,-.41f,a);
                    var end=curl+Polar(.06f,-.37f-.14f*(i%3),a+.76f);
                    var w=Polar(.053f,0,a+1.57f);
                    Quad(start-w,start+w,curl+w,curl-w,0x937350,10);
                    m.Tri(World(curl-w),World(curl+w),World(end),0xb39975,10);
                }
            }else Stem(V(0,-.62f,0),V(-.77f,11.4f,.56f),.38f,.075f,3,bark);
            for(int i=0;i<8;i++){
                float a=i*2.39996f,t=i/7f;
                var joint=fork+Polar(1.83f-t,1.36f+t*2.66f,a);
                var tip=joint+Polar(1.72f-t*.49f,.62f+.86f*t,a+.36f);
                int tint=i%2==0?0x608473:0x77945b;
                if(!close){
                    if(i<4)FarLimb(fork,tip,.141f,bark);
                    Flock(tip,Polar(.43f,1,a),1.91f,1.83f,tint,25);continue;
                }
                Stem(fork,joint,.14f,.073f,5,bark);
                Stem(joint,tip,.081f,.04f,4,bark);
                Flock(tip,Polar(.3f,-1,a),1.7f,1.25f,tint,14);
                for(int j=0;j<4;j++){
                    var twig=tip+Polar(1.19f,.56f*Mathf.Sin(i+j*2.8f),a+j*1.57f);
                    Stem(tip,twig,.037f,.012f,3,0x8a7962);
                    for(int s=-1;s<=1;s+=2)
                        Blade(twig,Polar(.75f,-1,a+j*1.57f+s*.89f),.39f,a+j+s,tint,true);
                    Flock(twig+Vector3.down*.44f,Polar(.54f,-1,a+j),1.27f,.68f,j==0?0x436e59:tint,14);
                }
            }
        }

        void Maple(bool close){
            const int bark=0x604335;
            var fork=V(.17f,2.36f,.09f);
            Stem(V(0,-.63f,0),close?fork:V(.27f,7.9f,.14f),.34f,close?.23f:.081f,close?7:3,bark);
            for(int i=0;i<11;i++){
                float t=i/10f,a=i*2.39996f;
                var elbow=fork+Polar(1.65f-t,1.34f+3.4f*t,a);
                var pad=elbow+Polar(2.1f-1.47f*t,.88f+1.49f*t,a+.16f);
                int color=i<4?0x733536:i<8?0x9d4032:0xba5339;
                if(!close){
                    if(i<4)FarLimb(fork,pad,.136f,bark);
                    Flock(pad,Vector3.up,1.47f,2.43f,color,25);continue;
                }
                Stem(fork,elbow,.146f,.074f,4,bark);
                Stem(elbow,pad,.078f,.03f,3,bark);
                Flock(pad,Polar(1,.09f,a),2.11f,1.14f,color,14);
                for(int j=0;j<4;j++){
                    var shoot=pad+Polar(1.32f,j*.24f-.27f,a+j*1.57f);
                    Stem(pad,shoot,.03f,.008f,3,bark);
                    if(j%2==0){
                        // Paired winged seeds hang beneath the branch tip.
                        for(int s=-1;s<=1;s+=2){
                            var tip=shoot+Polar(.165f*s,-.135f,a+1.57f);
                            var w=Polar(.041f,0,a);
                            Quad(shoot,tip+w,tip-Vector3.up*.068f,tip-w,0xd9964a,10);
                        }
                    }
                    Flock(shoot,shoot-pad,1.31f,.94f,j==3?0xcd683e:color,14);
                }
            }
        }

        void Cedar(bool close){
            Stem(V(0,-.62f,0),V(.14f,13,0),.4f,.054f,close?8:3,0x804c35);
            for(int tier=0;tier<8;tier++){
                float t=tier/7f,r=3.1f-2.57f*t;
                var core=V(.14f*t,3.74f+9.19f*t,0);
                int green=tier<3?0x284e40:tier<6?0x36614e:0x507c55;
                if(!close){
                    Flock(core-Vector3.up*.38f,Vector3.up,1.8f,r*1.26f,green,26);
                    continue;
                }
                for(int i=0;i<4;i++){
                    float a=i*1.570796f+tier*2.39996f;
                    var tip=core+Polar(r,-.55f-.29f*Mathf.Cos(a*3),a);
                    Stem(core,tip,.089f,.019f,3,0x6e472f);
                    Flock((core+tip)*.5f,tip-core,r*.92f,.86f,green,20);
                    for(int j=-1;j<=1;j+=2){
                        var spray=tip+Polar(.32f*r,-.14f,a+j*1.68f);
                        // A folded evergreen fan bridges each floating spray.
                        var basePt=Vector3.Lerp(core,tip,.69f);
                        var fold=Vector3.Lerp(tip,spray,.44f)+Vector3.up*.13f;
                        m.Tri(World(basePt),World(fold),World(tip),green,10);
                        m.Tri(World(basePt),World(spray),World(fold),0x3b664b,10);
                        m.Tri(World(tip),World(fold),World(spray),green,10);
                        Flock(spray,Polar(.64f,-1,a),1.14f,.71f,green,20);
                    }
                }
            }
            Flock(V(.16f,13,.02f),Vector3.up,1.34f,.61f,0x679056,close?20:26);
        }

        void Mangrove(bool close){
            const int bark=0x72503b;
            var fork=V(.07f,3.11f,0);
            Stem(V(0,-.79f,0),close?fork:V(.1f,7.4f,0),.35f,close?.24f:.093f,close?6:3,bark);
            for(int i=0;i<8;i++){
                float a=i*2.39996f;
                var tip=fork+Polar(2.74f-i*.19f,2.51f+i*.34f,a);
                int tint=i%2==0?0x557d32:0x456e38;
                if(!close){
                    if(i<3)FarLimb(fork,tip,.134f,bark);
                    Flock(tip,Vector3.up,1.87f,2.35f,tint,25);continue;
                }
                // Stilt roots bend out of the trunk before plunging into the mud.
                var joint=Polar(1.35f,1.45f+.32f*Mathf.Sin(a),a);
                Stem(fork*.82f,joint,.157f,.109f,4,bark);
                Stem(joint,Polar(1.86f,-.86f,a+.28f),.12f,.062f,4,bark);
                var toe=Polar(1.97f,-.63f,a-.32f);
                var knee=Polar(1.72f,.69f,a-.17f);
                Stem(joint,knee,.089f,.062f,3,bark);
                Stem(knee,toe,.066f,.035f,3,0x56402d);
                Stem(Polar(2.37f,-.52f,a),Polar(2.32f,.32f+.24f*Mathf.Sin(a),a),.069f,.011f,3,bark);
                Stem(fork,tip,.123f,.043f,4,bark);
                Flock(tip,Vector3.up,1.51f,1.49f,tint,14);
                for(int j=0;j<4;j++){
                    var bud=tip+Polar(1.21f,.49f*Mathf.Cos(a+j),a+j*1.57f);
                    Stem(tip,bud,.047f,.012f,3,bark);
                    Flock(bud,bud-tip+Vector3.up*.61f,1.44f,.94f,j==1?0x68973e:tint,14);
                }
            }
        }
        // A sycamore's main limbs turn upwards in steps. Irregular patches around
        // the trunk break up the transition from scaly bark to the pale upper bole.
        void Sycamore(bool close){
            var root=V(0,-.58f,0);var knee=V(-.19f,2.77f,.09f);var fork=V(.34f,5.08f,-.14f);
            if(close){
                Stem(root,knee,.56f,.39f,8,0x817460);
                Stem(knee,fork,.401f,.31f,8,0xc2b699);
                for(int i=0;i<6;i++)Stem(Polar(.96f,-.48f,2.4f*i),knee*.48f,.21f,.13f,3,0x74654f);
                for(int i=0;i<19;i++){
                    // Use the same octagonal facets as Stem. Inset the plate edges
                    // along each side, with small gaps for the underlying bark.
                    bool low=i<8;
                    var from=low?root:knee;var to=low?knee:fork;
                    var axis=(to-from).normalized;
                    var x=Vector3.Cross(Vector3.right,axis).normalized;var z=Vector3.Cross(axis,x);
                    float a=i*.7853982f;
                    var u=x*Mathf.Cos(a)+z*Mathf.Sin(a);
                    var v=x*Mathf.Cos(a+.7853982f)+z*Mathf.Sin(a+.7853982f);
                    Vector3 Plate(float f,float w){
                        float r=low?.56f-.17f*f:.401f-.091f*f;
                        return Vector3.Lerp(from,to,f)+Vector3.Lerp(u,v,w)*(r+.006f);
                    }
                    float t=low?.44f+.23f*Mathf.Sin(i*5.2f):.07f+(i-8)*.061f;
                    Quad(Plate(t,.24f),Plate(t+.04f,.84f),Plate(t+.29f,.68f),Plate(t+.18f,.07f),
                        low?0xaaa18c:i%3==1?0x938970:0xe1dbc1,10);
                }
            }else Stem(root,V(.27f,9.21f,-.12f),.51f,.097f,3,0xb8ae94);
            for(int i=0;i<10;i++){
                float a=i*2.39996f+.37f,t=i/9f;
                var basePt=Vector3.Lerp(knee,fork,.34f+.66f*t);
                var elbow=basePt+Polar(2.31f-1.46f*t,1.87f+1.91f*t,a);
                var tip=elbow+Polar(1.49f+.52f*Mathf.Sin(3.63f*i),.93f+1.66f*t,a+.42f);
                int tint=i<3?0x537844:i<7?0x699342:0x8aa84c;
                if(!close){
                    if(i<4)FarLimb(V(.14f,basePt.y,-.05f),tip,.211f,0xb6ae93);
                    Flock(tip,Polar(.44f,1,a),2.38f,2.31f,tint,25);
                    continue;
                }
                Stem(basePt,elbow,.206f-.071f*t,.112f,5,0xd2c9ad);
                Stem(elbow,tip,.124f,.042f,4,0xb0a488);
                Flock(tip,Polar(.35f,1,a),2.28f,1.85f,tint,14);
                for(int j=0;j<3;j++){
                    var bud=tip+Polar(1.15f+.18f*Mathf.Sin(a+j),j*.71f-.51f,a+j*2.09f);
                    Stem(tip,bud,.041f,.009f,3,0x867358);
                    Flock(bud,bud-tip+Vector3.up*.69f,1.65f,1.21f,j==0?0x4c7137:tint,14);
                    Flock(bud,Polar(1,.25f,a+j),1.42f,1.08f,j==2?0x89a94e:tint,14);
                }
            }
            Flock(V(0,9.16f,0),Vector3.up,2.54f,2.87f,0x719343,close?14:25);
        }
        // Arching limbs, green undersides and loose terminal panicles. The same
        // flowering branches carry the violet accent at both detail levels.
        void Jacaranda(bool close){
            const int bark=0x79614d;
            var fork=V(.27f,2.93f,-.13f);
            var foot=V(0,-.56f,0);
            Stem(foot,close?fork:V(.34f,8.22f,-.17f),.38f,close?.24f:.071f,close?7:3,bark);
            for(int i=0;i<10;i++){
                float a=2.39996f*i,t=i/9f;
                var node=Vector3.Lerp(foot,fork,.74f+.26f*t);
                var rise=fork+Polar(1.93f-1.19f*t,1.81f+1.24f*t,a+.23f*Mathf.Sin(i*1.72f));
                var bend=rise+Polar(1.52f-.56f*t,1.07f+.72f*t,a+.28f);
                var tip=bend+Polar(1.29f-.87f*t,.26f+.74f*Mathf.Sin(a*1.76f),a-.37f);
                bool bloom=i%3!=1;
                int tone=bloom?(i%2==0?0x9970cd:0x8563b4):0x6c944d;
                if(!close){
                    if(i<4)FarLimb(V(.13f,node.y,-.057f),tip,.162f,bark);
                    Flock(tip,Vector3.up,1.48f,2.58f,tone,25);
                    continue;
                }
                Stem(node,rise,.172f,.107f,4,bark);
                Stem(rise,bend,.111f,.062f,3,0x846951);
                Stem(bend,tip,.069f,.021f,3,0x7a634c);
                Flock(bend,tip-rise,2.04f,1.13f,0x496d38,14);
                for(int j=0;j<3;j++){
                    float b=a+j*2.21f;
                    var head=tip+Polar(1.18f,.11f+.42f*Mathf.Cos(a+j),b);
                    Stem(tip,head,.036f,.009f,3,0x6d583e);
                    Flock(head,head-tip,1.62f,1.03f,tone,14);
                    Flock(head+Vector3.up*.24f,Polar(.51f,1,b),1.14f,.91f,
                        bloom?0xb88ada:0x8dab57,14);
                    if(!bloom)continue;
                    var bud=head+Polar(.075f,.21f,b);
                    var w=Polar(.058f,0,b+1.57f);
                    Quad(head,head+w+Vector3.up*.12f,bud+w,bud-w,0xb287d5,12);
                    m.Tri(World(bud-w),World(bud+Polar(.081f,.06f,b)),World(bud+w),0xddb8ec,12);
                }
            }
            Flock(V(.14f,8.17f,-.25f),Vector3.up,1.56f,2.71f,0x8d70b5,close?14:25);
        }
        // A compact representation of a tropical emergent. Thin buttress walls
        // meet a long clean trunk below the horizontal tiers of the upper crown.
        void Kapok(bool close){
            var fork=V(.18f,8.26f,.11f);
            Stem(V(0,-.73f,0),close?fork:V(.23f,12.38f,.14f),.56f,close?.31f:.122f,close?9:3,0x8d8969);
            if(close)for(int i=0;i<7;i++){
                float a=i*2.39996f;
                var fin=Polar(.34f,2.48f+.69f*Mathf.Sin(i*3.57f),a);
                var heel=Polar(.36f,-.67f,a);
                var spur=Polar(1.32f,.84f+.27f*Mathf.Cos(i),a+.16f);
                var toe=Polar(2.13f,-.74f,a+.29f);
                var w=Polar(.134f,0,a+1.57f);
                for(int s=-1;s<=1;s+=2){
                    var side=w*s;
                    Quad(heel+side,fin+side*.46f,spur+side*.63f,toe+side*.62f,s==1?0x766b52:0x81765a,10);
                }
                Quad(fin-w*.46f,fin+w*.46f,spur+w*.63f,spur-w*.63f,0xa29970,10);
                Quad(spur-w*.63f,spur+w*.63f,toe+w*.62f,toe-w*.62f,0x8a805e,10);
            }
            for(int i=0;i<11;i++){
                float a=i*2.39996f,t=i/10f;
                var arm=fork+Polar(2.51f-1.89f*t,1.04f+2.72f*t,a);
                var tip=arm+Polar(2.05f-.9f*t,.54f+.4f*Mathf.Cos(a*2.41f),a+.29f);
                int tint=i<4?0x315e3e:i<8?0x497e3e:0x729541;
                if(!close){
                    if(i<2)FarLimb(fork,tip,.226f,0x82785e);
                    Flock(tip,Vector3.up,1.58f,2.85f,tint,25);
                    continue;
                }
                Stem(fork,arm,.201f,.103f,4,0x82785e);
                Stem(arm,tip,.12f,.033f,3,0x7c7356);
                Flock(arm,tip-fork,2.18f,1.32f,0x335f37,14);
                for(int j=0;j<3;j++){
                    float b=a+2.094395f*j;
                    var spray=tip+Polar(1.25f,.42f*Mathf.Sin(i+2.6f*j),b);
                    Stem(tip,spray,.041f,.011f,3,0x6c6049);
                    Flock(spray,spray-tip,1.87f,1.23f,tint,14);
                    Flock(spray+Vector3.up*.46f,Polar(1,.28f,b+1.57f),1.63f,1.16f,j==0?0x689141:tint,14);
                }
            }
            Flock(V(.23f,12.53f,.07f),Vector3.up,1.75f,2.78f,0x749d47,close?14:25);
        }
        // Three juvenile stems share a root. The paired folded leaves use the
        // existing blade shader and stay inside the ground layer's culling sphere.
        void Saplings(){
            for(int i=0;i<3;i++){
                float a=i*2.39996f;
                var basePt=Polar(.08f,-.08f,a);
                var knee=Polar(.22f,.36f,a);
                var leader=Polar(.36f,.91f+.14f*i,a+.19f);
                Stem(basePt,knee,.029f,.019f,3,0x6b5538);
                Stem(knee,leader,.019f,.005f,3,0x776342);
                for(int j=0;j<6;j++){
                    float b=a+j*2.39996f;
                    var node=Vector3.Lerp(knee,leader,j*.195f);
                    var tip=node+Polar(.18f-.015f*j,.074f,b);
                    var w=Polar(.008f,0,b+1.57f);
                    m.Tri(World(node-w),World(node+w),World(tip),0x718046,12);
                    for(int s=-1;s<=1;s+=2)Blade(tip,Polar(1,.34f+.08f*j,b+s*.76f),
                        .297f-.019f*j,b+s*1.73f,j<3?0x47713c:0x7f9e46,false);
                }
            }
        }
        static void CheckSeasonalModels(){
            if(LeafFall(52,0)!=1 || LeafFall(-52,.5)!=1 || LeafFall(52,.5)!=0 ||
                LeafFall(-52,0)!=0 || LeafFall(23,0)!=0 || LeafFall(52,-1)!=LeafFall(52,1))
                throw new InvalidOperationException("Deciduous season or hemisphere");
            foreach(int id in new[]{0,1,5,6,8,9}){
                var b=new Batch();
                new Foliage(b).Model(id);
                int max=id==5?28:id==6?32:id==8?25042:id==9?17381:675;
                if(b.Triangles>max || b.V.Count>=65535)
                    throw new InvalidOperationException("Tree mesh budget "+id+": "+b.Triangles);
                int wood=0,leaves=0;
                for(int i=0;i<b.V.Count;i++){
                    if(!(b.V[i].sqrMagnitude<16*16 && b.Normals[i].sqrMagnitude>.99f))
                        throw new InvalidOperationException("Tree mesh extent or normal "+id);
                    bool bark=b.Surface(i)==10;
                    if(bark)wood++;else leaves++;
                    if((b.LampGain(i)==0)!=(!bark && (id==0 || id==5 || id==8)))
                        throw new InvalidOperationException("Tree dormancy flag "+id);
                }
                if(wood==0 || leaves==0 || id==8 && wood<15000)
                    throw new InvalidOperationException("Missing limbs or foliage "+id);
            }
        }
        public static void CheckRegionalModels(){
            CheckSeasonalModels();
            foreach(int id in new[]{2,4,7,21,22,23,Sapling}){
                var mesh=new Batch();
                new Foliage(mesh).Model(id);
                float extent=id==2 || id==7?13:2;
                if(mesh.Triangles<1)
                    throw new InvalidOperationException("Empty plant mesh "+id+": "+mesh.Triangles);
                foreach(var v in mesh.V)if(!(v.sqrMagnitude<extent*extent))
                    throw new InvalidOperationException("Plant bounds "+id);
            }
            for(int variety=1;variety<4+RegionalCount;variety++){
                int high=0;
                for(int lod=0;lod<2;lod++){
                    var b=new Batch();
                    int id=TreeModel(variety,lod==0);
                    new Foliage(b).Model(id);
                    if(b.Triangles<8 || lod==1 && high<=b.Triangles)
                        throw new InvalidOperationException("Regional canopy triangle count "+id+": "+b.Triangles);
                    foreach(var p in b.V)if(!(p.sqrMagnitude<17*17))throw new InvalidOperationException("Regional canopy extent "+id);
                    high=b.Triangles;
                }
            }
        }
        // Folded leaflets and flower heads stay in one instanced batch per habitat.
        void Understory(int id){
            const int stem=0x61723c;
            if(id==21){
                for(int i=0;i<6;i++){
                    float angle=2.39996f*i;
                    var outwards=Polar(1,0,angle);
                    var side=Polar(1,0,angle+1.570796f);
                    var last=Vector3.zero;
                    for(int k=1;k<=6;k++){
                        float t=k/6f;
                        var spine=outwards*(.65f*t)+Vector3.up*(.08f+1.2f*t-.94f*t*t);
                        var tip=spine+outwards*.1f;
                        m.Tri(World(last-side*.012f),World(last+side*.012f),World(tip),stem,12);
                        float half=.15f*(1-.7f*t);
                        for(int sign=-1;sign<=1;sign+=2){
                            var point=spine+sign*half*side+outwards*.065f;
                            m.Tri(World(last),World(point),World(spine),k<3?0x425d29:0x69843b,12);
                        }
                        last=spine;
                    }
                }
            }else if(id==22 || id==23){
                for(int i=0;i<7;i++){
                    var foot=Polar(.13f+i*.11f,0,2.4f*i);
                    var top=foot+Polar(.09f,.39f+.055f*(i%4),2.4f*i);
                    var s=Polar(.012f,0,2.4f*i+1.57f);
                    Quad(foot-s,foot+s,top+s,top-s,stem,12);
                    for(int sign=-1;sign<=1;sign+=2){
                        var node=Vector3.Lerp(foot,top,sign<0?.36f:.61f);
                        var mid=node+Polar(.067f*sign,.069f,i*2.4f);
                        Quad(node,mid+s*2,node+Polar(.15f*sign,.11f,i*2.4f),mid-s*2,0x64853e,12);
                    }
                    for(int j=0;j<5;j++){
                        float a=j*1.256637f+i*2.4f;
                        float lift=id==22?.024f:.081f;
                        var shoulder=top+Polar(.061f,lift*.67f,a);
                        var width=Polar(.033f,0,a+1.57f);
                        var tip=top+Polar(id==22?.099f:.065f,lift,a);
                        Quad(top,shoulder+width,tip,shoulder-width,id==22?0xf2cf58:0xb497db,12);
                    }
                    m.Tri(World(top+V(-.027f,.012f,-.02f)),World(top+V(0,.012f,.032f)),World(top+V(.027f,.012f,-.02f)),0xba741b,12);
                }
            }else{
                for(int i=0;i<6;i++){
                    float a=i*2.39996f,r=.24f-.018f*i;
                    var c=Polar(i*.14f,0,a);
                    for(int j=0;j<5;j++){
                        var a0=c+Polar(r,-.025f,a+j*1.256637f);
                        var a1=c+Polar(r,-.025f,a+(j+1)*1.256637f);
                        var top=c+Polar(r*.39f,r*(.5f+i*.07f),a);
                        m.Tri(World(a0),World(top),World(a1),j%3==0?0x8b8b70:0x68685e);
                    }
                }
            }
        }
        public const int Tussock=35,Thorn=36,Scree=37;
        void DryGround(int id){
            if(id==Tussock){
                for(int i=0;i<22;i++){
                    float a=i*2.39996f,h=.24f+.23f*(i%5)/4;
                    var root=Polar(.07f,0,a);var w=Polar(.033f,0,a+1.57f);
                    var bend=root+Polar(.10f,h*.67f,a);var tip=bend+Polar(.17f,h*.23f,a);
                    int col=i%3==0?0xb7964e:0xc6af6e;
                    Quad(root-w,root+w,bend+w*.52f,bend-w*.52f,col,12);
                    m.Tri(bend-w*.52f,bend+w*.52f,tip,col,12);
                }
            }else if(id==Thorn){
                for(int i=0;i<6;i++){
                    float a=i*2.39996f;
                    var fork=Polar(.23f,.24f+i*.041f,a);
                    Beam(Vector3.zero,fork,.026f,0x705439,0,3);
                    for(int j=-1;j<=1;j++){
                        var tip=fork+Polar(.22f,.13f,a+.85f*j);
                        Beam(fork,tip,.014f,0x856343,0,3);
                        var leaf=Polar(.12f,.035f,a+1.57f);
                        m.Tri(tip-leaf,tip+Vector3.up*.16f,tip+leaf,j==0?0x7c804b:0x939059,12);
                    }
                }
            }else{
                for(int i=0;i<5;i++){
                    var at=Polar(.29f*i,0,2.39996f*i);
                    float r=.45f-.071f*i;
                    var low=Ring(6,r,-.1f,i,.76f,at.x,at.z);
                    var high=Ring(6,r*.69f,r*.57f,i+.29f,.7f,at.x+.1f*r,at.z+.21f*r);
                    high[2].y+=r*.41f;high[3].y+=r*.28f;
                    Loft(low,high,i%2==0?0x8b8075:0x625f5c);
                }
            }
        }
        // UT year zero follows the same January origin as the migration routes.
        // Move the dormant interval by half a year south of the equator. The
        // low-latitude broadleaf model doubles as a tropical evergreen.
        internal static float LeafFall(double latitude,double years){
            double winter=years-(latitude<0?.5:0);
            winter-=Math.Floor(winter+.5);
            float belt=Mathf.Clamp01(((float)Math.Abs(latitude)-26)/15);
            float width=.124f+.071f*Mathf.Clamp01(((float)Math.Abs(latitude)-32)/28);
            float edge=Mathf.Clamp01((width+.098f-(float)Math.Abs(winter-.025))/.098f);
            return belt*edge*edge*(3-2*edge);
        }
        // A small uneven grove with no individual leaf cards. It is only
        // visible once the real tree crowns have become subpixel.
        void StandMesh(){
            for(int crown=0;crown<4;crown++){
                float angle=crown*2.399963f;
                var p=Polar(crown==0?0:6.5f,0,angle);
                float radius=5.5f+(crown%3)*.87f,top=10.5f+(crown%3)*2.1f;
                Vector3 Ring(int i,float y,float scale){
                    float a=angle+i*Mathf.PI/3;
                    return p+Polar(radius*scale*(1+.14f*Mathf.Cos(i*2+angle)),y,a);
                }
                for(int i=0;i<6;i++){
                    int j=(i+1)%6;
                    Vector3 a=Ring(i,top*.65f,1),b=Ring(j,top*.65f,1);
                    m.Tri(a,p+V(.7f,top,-.9f),b,(i+crown)%3==0?0x45623a:0x354f2c);
                    m.Face(Ring(i,top*.16f,.57f),a,b,Ring(j,top*.16f,.57f),0x30462c);
                }
            }
        }
        public void Model(int id) {
            int first=m.V.Count;
            hero=false;oak=id==0 || id==8;splatIndex=0;
            BuildPlant(id);
            if(id==0 || id==5 || id==8 ||
                id==TreeModel(1,true) || id==TreeModel(1,false) ||
                id==TreeModel(4,true) || id==TreeModel(4,false) ||
                id==TreeModel(6,true) || id==TreeModel(6,false) ||
                id==TreeModel(9,true) || id==TreeModel(9,false))
                m.MarkDeciduous(first);
        }
        void BuildPlant(int id) {
            if(id==Backdrop){StandMesh();return;}
            if(id>=Tussock && id<=Scree){DryGround(id);return;}
            if(id==Sapling){Saplings();return;}
            if(id>=RegionalFirst && id<RegionalFirst+2*FirstCount || id>=AddedFirst && id<Sapling){
                bool close=NearRegional(id);
                int form=id<AddedFirst?(id-RegionalFirst)%FirstCount:FirstCount+(id-AddedFirst)%AddedCount;
                switch(form){
                    case 0:Willow(close);break;
                    case 1:Gum(close);break;
                    case 2:Maple(close);break;
                    case 3:Cedar(close);break;
                    case 4:Mangrove(close);break;
                    case 5:Sycamore(close);break;
                    case 6:Jacaranda(close);break;
                    case 7:Kapok(close);break;
                }
                return;
            }
            if(id>=21 && id<=24){Understory(id);return;}
            if(id>=15 && id<=20){Woodland(1+(id-15)%3,id<18);return;}
            hero=id==8 || id==9;
            if(hero)id-=8;
            bool near=id<3;
            if(id==0 || id==5 || id==1 || id==6){
                // In preview batches a tree's translation is already baked into its
                // vertices. In flight the cached mesh receives its yaw by instancing.
                if(id==0 || id==5)Oak(near);else Spruce(near);
            }else if(id==2 || id==7){
                var top=V(.8f,9,0);
                if(!near)Stem(V(0,-.59f,0),top,.32f,.205f,3,0x80684c);
                else{
                    Vector3 Trunk(float t)=>V(.8f*t*t,9.55f*t-.55f,.26f*Mathf.Sin(t*Mathf.PI));
                    for(int i=0;i<13;i++){
                        float t=i/13f,r=.347f-.146f*t;
                        var lo=Trunk(t);var hi=Trunk((i+1)/13f);
                        Stem(lo,hi,r,r-.011f,6,0x897050);
                        Stem(lo,Vector3.Lerp(lo,hi,.12f),r+.026f,r+.012f,6,0x64503c);
                    }
                    for(int i=0;i<6;i++){
                        var root=top+Polar(.125f,-.27f,i*1.0472f);
                        Stem(root,root+Polar(.58f,-.33f,i*1.0472f),.16f,.051f,4,0x85602f);
                    }
                }
                int n=near?17:6;
                for(int j=0;j<n;j++) {
                    float a=j*2.4f;
                    var mid=top+Polar(2,1+j%3*.4f,a);
                    var end=top+Polar(4.1f,-1.6f+j%4*.77f,a);
                    var w=Polar(near?.62f:1.05f,0,a+1.57f);
                    int col=j%2==0?0x5c7a35:0x416435;
                    if(!near)Card(top-w,top+w,end+w,end-w,col,21);
                    else {
                        Stem(top,mid,.065f,.028f,3,0x727d35);
                        Stem(mid,end,.029f,.006f,3,0x8b9743);
                        Card(top-w,top+w,mid+w,mid-w,col,21,0,.5f);
                        Card(mid-w,mid+w,end+w,end-w,col,21,.5f,.5f);
                    }
                }
            }else if(id==3 || id==LightGrass){
                // Trim within the mesh's existing UVs and keep the same two triangles.
                // The projected wind and normals still follow each surviving corner.
                void Inset(int i,int target,float t){
                    m.V[i]+=(m.V[target]-m.V[i])*t;
                    m.Normals[i]+=(m.Normals[target]-m.Normals[i])*t;
                    var uv=m.FacadeUV(i);
                    uv+=(m.FacadeUV(target)-uv)*t;
                    m.SetFacadeUV(i,uv.x,uv.y);
                }
                // A sunflower spiral spreads roots over the whole footprint.
                // Even samples form the lighter mesh, with all four species.
                for(int j=0;j<20;j+=id==LightGrass?2:1){
                    int cell=(j*3+j/2)%4;
                    float angle=((j*11+4)%20)*2.39996f+.16f*Mathf.Sin(j*3.74f);
                    float azimuth=j*1.3074f+1.192f*Mathf.Sin(3.77f*j+.62f);
                    var p=Polar(0.302f*Mathf.Sqrt((j*11+4)%20+.5f),-.018f,angle);
                    // Short spreading leaves fill the gaps under taller,
                    // narrower seed heads. Bearing is independent of root position.
                    bool shortLeaf=cell==1 || j%5==0;
                    bool stem=!shortLeaf && cell==2;
                    var w=Polar(0.775f*(shortLeaf?.449f:stem?.331f:.418f)+.052f*Mathf.Cos(j*1.72f),0,azimuth);
                    float lean=(shortLeaf?.326f:stem?.088f:.16f)+0.067f*Mathf.Sin(j*2.67f);
                    if((j*13+7)%17<8)lean=-lean;
                    float height=1.073f*(shortLeaf?.378f:stem?.586f:.476f)+.057f*Mathf.Cos(j*1.3f);
                    var rise=Polar(lean,height,azimuth+1.5708f);
                    int tint=shortLeaf?0x5a7639:stem?0x8b994f:cell==0?0x78944a:0x718a42;
                    // Match the padded silhouettes in MeadowBaker, clipping
                    // empty top and sides before rasterization.
                    float high=cell==0?.824f:cell==1?.744f:.932f;
                    float left=.012f,right=cell==1?.988f:cell==3?.965f:.976f;
                    float u=(cell&1)*.5f,v=(cell>>1)*.5f;
                    var mid=p+rise*high+w*(0.065f*Mathf.Sin(j*4.70f+1.2f));
                    // Vary twist, taper and tip height across the crown so
                    // entire fans cannot blink out at the same viewing angle.
                    var top=Rotate(w*(1f+.076f*Mathf.Sin(j*3.85f)),-.11f*Mathf.Sin(j*2.13f+.68f));
                    top.y=height*.039f*Mathf.Sin(j*6.81f-.4f);
                    int first=m.V.Count;
                    // Vary the width at the root while preserving the
                    // separate clumps painted at the base of each fan.
                    var baseWidth=w*(shortLeaf?.82f:stem?.89f:.87f);
                    m.Face(World(p+baseWidth*(2*left-1)),World(p+baseWidth*(2*right-1)),
                        World(mid+top*(2*right-1)),World(mid+top*(2*left-1)),
                        tint,32,(right-left)*.5f,high*.493f,v+.0035f,u+.5f*left);
                    for(int a=0;a<4;a++){
                        var normal=Polar(.22f,a<2?.72f:.94f,azimuth+(a==1 || a==2?0:3.14159f));
                        m.Normals[first+a]=Rotate(normal.normalized,yaw);
                    }
                    // Retain a buried edge across the full width, even in
                    // garden beds with a smaller ground offset.
                    Inset(first+1,first+2,.015f/(rise.y*high));
                    // Retain extra room for the taller seed heads in quadrant two.
                    Inset(first+3,first,cell==2?.022f:.047f);
                    // Follow each atlas quadrant's tapered crown. Interpolate
                    // position, UV and normal together to retain the blade widths.
                    float cap=cell==0?.032f:cell==1?.060f:cell==2?.072f:.064f;
                    float edge=cell==0?.040f:cell==1?.025f:cell==2?.018f:.020f;
                    Inset(first+3,first+2,cap*1.78f);
                    Inset(first+2,first+3,edge*2.05f);
                    Inset(first,first+3,.012f/(rise.y*high));
                }
            }else if(id==14){
                // Burned ground retains the short, separated black stems.
                for(int j=0;j<16;j++) {
                    int clump=j/4;
                    float a=clump*2.39996f+(j%4)*1.5708f;
                    var p=Polar(.19f+clump*.277f,0,clump*2.39996f)+Polar(.043f,0,a);
                    var w=Polar(.034f,0,a+1.57f);
                    var q=p+Polar(.11f+.053f*(j%3),.29f+.185f*Mathf.Cos(a*4.17f)+.046f*(j%4),a);
                    q.y*=j%3==0?.44f:.28f;
                    int color=j%3==0?0x372c22:0x191818;
                    m.Tri(World(p-w),World(p+w),World(q),color,12);
                }
            }else{
                var baseRing=Ring(6,.267f,-.078f,.26f,.71f);
                var ridge=Ring(6,.162f,.123f,.53f,.66f,.048f,-.016f);
                ridge[2].y+=.066f;ridge[3].y+=.038f;
                Loft(baseRing,ridge,0x827769);
            }
        }
    }
}
