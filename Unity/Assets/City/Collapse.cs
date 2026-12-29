using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Independent local rigid fragments and a single dynamic mesh. All lengths are metres.
    // Keeps KSP floating origin and time warp out of the integrator.
    public sealed partial class Collapse:Form {
        struct Frag {
            public Vector3 C,Velocity,Axis,Move,Pivot,FaceNormal,Surface;
            public float Touch,Reach,Bed;
            public bool Glazing;
            public int First,End;
            public float Wait,Angle,Spin,Bottom,Ground;
            public bool Asleep,Frozen,Chip,Released,Landed,Heavy;
        }
        readonly List<Frag> pieces=new List<Frag>();
        readonly List<Vector3> vertices=new List<Vector3>(),normals=new List<Vector3>();
        readonly System.Random random;
        readonly Lot lot;
        readonly Grid grid;
        readonly Vector3 impact,impulse;
        readonly float force;
        readonly StructureHealth.Impact contactInfo;
        // A bounded release wave starts at the touched bay. Existing generic
        // damage events keep their original top-down timing and spread.
        public float DelayAt(Vector3 point){
            if(!contactInfo.Valid)return 0;
            Vector3 offset=point-impact;
            float reach=Mathf.Max(0,-Vector3.Dot(offset,contactInfo.Normal));
            float delay=offset.magnitude*.013f+reach*.012f;
            delay-=Vector3.Dot(offset,contactInfo.Tangent)*.007f*(1-contactInfo.Alignment);
            return Mathf.Clamp(delay,0,1.82f);
        }
        readonly bool full;
        readonly int quality;
        Vector3 wind;
        public int Shards{get;private set;}
        public int Landings{get;private set;}
        // A bounded, per-collapse height field approximates support from settled
        // rubble without a rigidbody or pairwise collision check for each fragment.
        const int BedSide=33;
        const float BedPitch=3,MaxBed=1.2f;
        float[] rubble;
        public float PeakBed{get;private set;}
        public int SupportedPieces{get;private set;}
        bool Cell(Vector2 point,out int index,out float fx,out float fz){
            Vector2 q=(point-lot.Centre)/BedPitch+Vector2.one*(BedSide/2);
            int x=Mathf.FloorToInt(q.x),z=Mathf.FloorToInt(q.y);
            index=z*BedSide+x;fx=q.x-x;fz=q.y-z;
            return (uint)x<BedSide-1 && (uint)z<BedSide-1;
        }
        float Bed(Vector2 p){
            if(rubble==null || !Cell(p,out int i,out float x,out float z))return 0;
            float a=rubble[i]+(rubble[i+1]-rubble[i])*x;
            int j=i+BedSide;
            float b=rubble[j]+(rubble[j+1]-rubble[j])*x;
            return a+(b-a)*z;
        }
        void Deposit(Frag b){
            if(quality!=2 || b.Chip || !Cell(Flat(b.C+b.Move),out int i,out float x,out float z))return;
            if(rubble==null)rubble=new float[BedSide*BedSide];
            float depth=b.Heavy?.31f:.15f;
            Add(i,(1-x)*(1-z));Add(i+1,x*(1-z));Add(i+BedSide,(1-x)*z);Add(i+BedSide+1,x*z);
            void Add(int n,float weight){
                float h=Mathf.Min(MaxBed,rubble[n]+weight*depth);
                rubble[n]=h;PeakBed=Mathf.Max(PeakBed,h);
            }
        }
        public void SetWind(Vector3 flow){
            flow.y=0;
            wind=flow.sqrMagnitude<1e6f?Vector3.ClampMagnitude(flow,45):Vector3.zero;
        }
        public bool Progressive=>full && lot.Top-lot.Base>=55;
        public float ReleaseDelay(float elevation){
            float height=lot.Top-lot.Base;
            float fraction=Mathf.Clamp01((lot.Top-elevation)/height);
            // A compression front travels down the structure after the crown gives way.
            float travel=Mathf.Clamp(Mathf.Sqrt(height*.28f),3f,15f);
            return (Progressive?.72f:0f)+fraction*travel;
        }
        // A support surface or a raised terminal may be tens of metres
        // away from the shared origin of its facility.
        float Terrain(Vector2 p)=>lot.LocalFloor??grid.H(p);
        public bool Total=>full;
        public Batch MeshData=>m;
        public float Age{get;private set;}
        public int Moving{get;private set;}
        public int Pieces=>pieces.Count;
        float Rand()=> (float)random.NextDouble();
        static Vector2 Flat(Vector3 v)=>new Vector2(v.x,v.z);
        public Collapse(Grid g,Lot building,Vector3 contact,Vector3 velocity,float energy,bool lite)
            :this(g,building,contact,velocity,energy,lite?0:2){}
        public Collapse(Grid g,Lot building,Vector3 contact,Vector3 velocity,float energy,int realism)
            :this(g,building,contact,velocity,energy,realism,default(StructureHealth.Impact)){}
        public Collapse(Grid g,Lot building,Vector3 contact,Vector3 velocity,float energy,int realism,StructureHealth.Impact response,float paneRadius=0)
            :base(new Batch(),Vector3.zero){
            quality=Mathf.Clamp(realism,0,2);
            bool lite=quality==0;
            lot=building;grid=g;impact=contact;
            random=new System.Random(building.Stamp);
            float height=lot.Top-lot.Base;
            float capacity=StructureHealth.Capacity(lot);
            force=Mathf.Clamp(Mathf.Sqrt(energy/capacity),.32f,2.3f);
            full=energy>=capacity;
            contactInfo=response;
            impulse=Vector3.ClampMagnitude((response.Valid?response.Velocity:velocity)*.09f,12)*force;
            m.Seed=lot.Id;
            if(paneRadius>0 && !full){
                PaneFragments(paneRadius);
                vertices.AddRange(m.V);normals.AddRange(m.Normals);Moving=pieces.Count;
                return;
            }
            if(lot.Shell!=null)FractureLandmark();
            else FractureBuilding(lite);
            // Structural failure still ejects a spray from a struck curtain
            // wall before its carriers and floor slabs begin to descend.
            bool glazed=false;
            bool classified=contactInfo.Valid && lot.Shell!=null &&
                            lot.Shell.StrikeMaterial(impact,out glazed);
            if(glazed)PaneFragments(Mathf.Clamp(force*1.5f,.7f,2.8f));
            if(height>=55)BuildTowerCore();
            int flakes=lite?14:quality==1?22:32;
            for(int k=0;k<flakes;k++){
                Vector3 p=contact+V(Rand()-.5f,Rand()-.5f,Rand()-.5f)*2;
                int first=m.V.Count;float r=.06f+Rand()*.42f;
                bool glass=!classified && !lite && k%3==0;
                if(glass){
                    // A tapered splinter with a thin polished edge. Keep all faces together.
                    float yaw=Rand()*6.283185f;
                    var tip=p+Rotate(V(.16f*r,1.53f*r,0),yaw);
                    var a=p+Rotate(V(-.75f*r,0,0),yaw);var b=p+Rotate(V(.47f*r,.12f*r,0),yaw);
                    var back=p+Rotate(V(0,.25f*r,.074f*r),yaw);
                    m.Tri(a,b,tip,0x92b6c2);m.Tri(tip,b,back,0xc6dfdf);
                    m.Tri(a,tip,back,0x658891);m.Tri(a,back,b,0x485d6a);
                    Shards++;
                }else Box(1.7f*r,r,p.y,p.y+r*.67f,k%3==0?0x6b8b98:k%3==1?0x766e65:0xb2a99a,0,p.x,p.z,6*Rand());
                Break(first,true,0,glass);
            }
            vertices.AddRange(m.V);normals.AddRange(m.Normals);Moving=pieces.Count;
        }
        // Fragments start on the struck plane, including sloping skylights.
        // Use thin double-sided pieces with a bevel instead of concrete chips.
        void PaneFragments(float radius){
            Vector3 n=contactInfo.Normal.normalized;
            if(n.sqrMagnitude<.5f)n=Vector3.forward;
            var u=Vector3.Cross(Mathf.Abs(n.y)>.9f?Vector3.right:Vector3.up,n).normalized;
            var v=Vector3.Cross(n,u);
            int count=quality==0?9:quality==1?17:29;
            for(int i=0;i<count;i++){
                float angle=(i+Rand())*(Mathf.PI*2/count);
                var along=u*Mathf.Cos(angle)+v*Mathf.Sin(angle);
                var across=Vector3.Cross(n,along);
                float scale=Mathf.Min(.58f,radius*(.12f+.35f*Rand()));
                var p=impact+along*(radius*Rand()*.63f);
                var a=p+along*scale;
                var b=p-along*(.41f*scale)+across*(.28f*scale);
                var d=p-along*(.19f*scale)-across*(.31f*scale);
                var edge=p-n*Mathf.Min(.011f,.08f*scale);
                int first=m.V.Count;
                m.Tri(a,b,d,0x83a4b2,18);m.Tri(a,d,edge,0x67838c,18);
                m.Tri(d,b,edge,0xb8d6dc,18);m.Tri(b,a,edge,0xc2dde1,18);
                Break(first,true,0,true);Shards++;
            }
        }
        void FractureBuilding(bool lite){
            float height=lot.Top-lot.Base;
            int levels=Mathf.Clamp(Mathf.RoundToInt((lot.Top-lot.Floor)/4),1,lite?6:quality==1?11:24);
            float size=(lot.Top-lot.Floor)/levels;
            int budget=lite?66:quality==1?103:height>55?248:142;
            int lined=lite?46:quality==1?94:146;
            float length=0;
            foreach(var loop in lot.Rings){
                var a=loop[loop.Length-1];
                foreach(var b in loop){length+=(a-b).magnitude;a=b;}
            }
            float span=Mathf.Max(3.6f,length*levels/budget);
            // Shatter actual facade strips. Complex plans are grouped into larger fragments.
            foreach(var loop in lot.Rings){
                var a=loop[loop.Length-1];
                foreach(var b in loop){
                    float d=(b-a).magnitude;
                    if(d>.04f){
                        int n=Mathf.Max(1,Mathf.RoundToInt(d/span));
                        var normal=new Vector2(a.y-b.y,b.x-a.x)/d;
                        float skin=Mathf.Min(.165f,d*.18f);
                        if(!lot.Contains((a+b)*.5f+normal*skin))normal=-normal;
                        var inset=normal*skin;
                        int rows=Mathf.Clamp(Mathf.RoundToInt(d*budget/Mathf.Max(length*n,1)),1,levels);
                        if(!full && height>=55 && loop.Length<=16)rows=Mathf.Max(rows,levels);
                        float step=(lot.Top-lot.Floor)/rows;
                        for(int i=0;i<n;i++){
                            var u=Vector2.Lerp(a,b,(float)i/n);var v=Vector2.Lerp(a,b,(float)(i+1)/n);
                            for(int j=0;j<rows;j++){
                                float y=lot.Floor+j*step;
                                Panel(u,v,inset,y,y+step,i*d/n,lined-- > 0);
                            }
                        }
                    }
                    a=b;
                }
            }
            // Reconstruct through the exact polygon and its holes, with irregular plate edges.
            Structure(lite);
        }
        // A bay is bounded by two horizontal cuts through the original
        // footprint. Every section lies between an even/odd pair of ring edges.
        // This keeps the daylight wells and courtyards open on every floor.
        struct Bay {
            public float Z0,Z1,L0,L1,R0,R1;
            public float Width=>.5f*(R0+R1-L0-L1);
            public float Depth=>Z1-Z0;
            public Vector3 Centre(float y)=>new Vector3(.25f*(L0+L1+R0+R1),y,.5f*(Z0+Z1));
        }
        public int Decks{get;private set;}
        public int Frames{get;private set;}
        public int Partitions{get;private set;}
        public int InternalPieces{get;private set;}
        public int InternalVertices{get;private set;}
        public int ReleasedFrames{get;private set;}
        public float SupportDelay{get;private set;}
        // Panels get a concrete return and a plaster lining. They remain one
        // rigid piece. Keep the exterior UV origin continuous along a facade.
        void Panel(Vector2 u,Vector2 v,Vector2 inset,float low,float high,float x,bool lined){
            int first=m.V.Count;
            var a=Batch.P(u,low);var b=Batch.P(v,low);
            var h=Vector3.up*(high-low);
            m.Face(a,b,b+h,a+h,lot.Wall,lot.Style,-1,-1,low-lot.Base,x);
            if(lined){
                var d=Batch.P(inset,0);
                const int edge=0x8a8175;
                Quad(b+d,a+d,a+d+h,b+d+h,0xb4ab9c);
                Quad(a,a+d,b+d,b,0x625950);
                Quad(a+h,b+h,b+h+d,a+h+d,edge);
                Quad(a,a+h,a+h+d,a+d,edge);
                Quad(b,b+d,b+d+h,b+h,edge);
            }
            Break(first,false);
        }
        void Plate(Bay b,float y,bool roof){
            float thick=roof?.24f:.19f;
            float end=roof?0:Mathf.Min(.014f,b.Depth*.04f);
            float side=roof?0:Mathf.Min(.026f,Mathf.Min(b.R0-b.L0,b.R1-b.L1)*.06f);
            // Interpolate the boundary when moving inward along a slanted wall.
            float t=end/b.Depth;
            var p=V(Mathf.Lerp(b.L1,b.L0,t)+side,y,b.Z1-end);
            var q=V(Mathf.Lerp(b.R1,b.R0,t)-side,y,b.Z1-end);
            var r=V(Mathf.Lerp(b.R0,b.R1,t)-side,y,b.Z0+end);
            var s=V(Mathf.Lerp(b.L0,b.L1,t)+side,y,b.Z0+end);
            var d=Vector3.down*thick;
            Quad(p,q,r,s,roof?lot.Roof:0x958775,roof?6:15);
            Quad(s+d,r+d,q+d,p+d,0x726e68);
            Quad(p+d,q+d,q,p,0xb0a899);Quad(q+d,r+d,r,q,0x988f81);
            Quad(r+d,s+d,s,r,0xb0a899);Quad(s+d,p+d,p,s,0x988f81);
            if(!roof)Decks++;
        }
        // A column, its beam and an occasional partition share one transform.
        // Never place a wall outside the intersection of the bay's end spans.
        void Support(Bay b,int level,float low,float high,bool lite){
            float left=Mathf.Max(b.L0,b.L1)+.29f,right=Mathf.Min(b.R0,b.R1)-.29f;
            float width=right-left,depth=b.Depth-.58f;
            if(width<.8f || depth<.8f || high-low<1.7f)return;
            float x=.5f*(left+right),z=.5f*(b.Z0+b.Z1);
            int first=m.V.Count;
            float pier=Mathf.Clamp(width*.084f,.28f,.57f);
            Box(pier,pier,low,high,0x938c80,0,x,z);
            Box(width,.33f,high-.34f,high,0xa8a39b,0,x,z);
            if(!lite)Box(.32f,depth,high-.35f,high-.01f,0x777369,0,x,z);
            Frames++;
            if(width>3.25f && depth>1.6f && high-low>2.56f && (!lite || level%2==0)){
                // Leave a walkable opening below the lintel, offset from the column.
                float opening=left+((level&1)==0?.27f:.73f)*width,wallZ=z+Mathf.Min(depth*.29f,1.38f);
                float w=Mathf.Min(1.26f,width*.29f),a=opening-w*.5f,c=opening+w*.5f;
                int plaster=(level&1)==0?0xb9ae97:0x8e9b9d;
                Box(a-left,.155f,low,high,plaster,0,(left+a)*.5f,wallZ);
                Box(right-c,.155f,low,high,plaster,0,(right+c)*.5f,wallZ);
                Box(w,.155f,low+2.16f,high,plaster,0,opening,wallZ);
                if(!lite){
                    // Exposed masonry end wall and a lintel remain attached to
                    // their bay. These do not become independent small debris.
                    float stop=(level&1)==0?right:left;
                    Box(.17f,depth*.61f,low,high,0xa59883,15,stop,z);
                    Box(w+.29f,.23f,low+2.12f,low+2.31f,0x685d54,0,opening,wallZ);
                }
                Partitions++;
            }
            Break(first,false,2);
        }
        void Structure(bool lite){
            var cuts=new List<float>();var hits=new List<Vector3>();var plan=new List<Bay>();
            foreach(var ring in lot.Rings)foreach(var p in ring)cuts.Add(p.y);
            int bands=Mathf.Clamp(Mathf.RoundToInt((lot.Max.y-lot.Min.y)/(lite?11f:7.4f)),1,lite?3:5);
            for(int i=1;i<bands;i++)cuts.Add(Mathf.Lerp(lot.Min.y,lot.Max.y,(float)i/bands));
            cuts.Sort();
            for(int j=1;j<cuts.Count;j++){
                float z=cuts[j-1],top=cuts[j],mid=.5f*(z+top);
                if(top-z<.005f)continue;
                hits.Clear();
                foreach(var ring in lot.Rings){
                    var a=ring[ring.Length-1];
                    foreach(var b in ring){
                        if((a.y>mid)!=(b.y>mid)){
                            float slope=(b.x-a.x)/(b.y-a.y);
                            hits.Add(V(a.x+(mid-a.y)*slope,a.x+(z-a.y)*slope,a.x+(top-a.y)*slope));
                        }
                        a=b;
                    }
                }
                hits.Sort((x,y)=>x.x.CompareTo(y.x));
                for(int i=1;i<hits.Count;i+=2){
                    var a=hits[i-1];var b=hits[i];
                    int n=Mathf.Clamp(Mathf.RoundToInt((b.x-a.x)/(lite?11f:7.4f)),1,lite?3:5);
                    for(int k=0;k<n;k++){
                        float u=(float)k/n,v=(float)(k+1)/n;
                        plan.Add(new Bay{Z0=z,Z1=top,L0=Mathf.Lerp(a.y,b.y,u),R0=Mathf.Lerp(a.y,b.y,v),
                            L1=Mathf.Lerp(a.z,b.z,u),R1=Mathf.Lerp(a.z,b.z,v)});
                    }
                }
            }
            // Sort by horizontal distance so intricate footprints spend their
            // limited detail on exposed rooms. The roof always covers the lot.
            plan.Sort((a,b)=>(a.Centre(impact.y)-impact).sqrMagnitude.CompareTo((b.Centre(impact.y)-impact).sqrMagnitude));
            int roofGroup=Mathf.Max(1,Mathf.CeilToInt(plan.Count/(lite?10f:28f)));
            for(int i=0;i<plan.Count;){
                int first=m.V.Count,end=Mathf.Min(plan.Count,i+roofGroup);
                for(;i<end;i++)Plate(plan[i],lot.Top,true);
                Break(first,false,3);
            }
            float bottom=Mathf.Max(lot.Base,lot.Floor),height=lot.Top-bottom;
            if(height<2.1f || plan.Count==0)return;
            float pitch=lot.Style>=3?3.9f:3.25f;
            int count=Mathf.Max(1,Mathf.RoundToInt(height/pitch));
            float step=height/count;
            int nearest=Mathf.Clamp(Mathf.FloorToInt((impact.y-bottom)/step),0,count-1);
            int layerBudget=lite?5:quality==1?7:10;
            int start=Mathf.Clamp(nearest-layerBudget/2,0,Mathf.Max(0,count-layerBudget));
            int layers=Mathf.Min(count,layerBudget);
            int deckLimit=lite?18:quality==1?34:64,frameLimit=lite?14:quality==1?24:46;
            int mark=m.V.Count;
            for(int idx=0;idx<layers;idx++){
                // Repeat a consistent grid above and below the fracture.
                int j=start+idx;
                float low=bottom+j*step,high=low+step;
                int n=Mathf.Min(plan.Count,deckLimit/layers);
                for(int k=0;k<n;k++){
                    var b=plan[k];
                    if(!full && (b.Centre(low+.5f*step)-impact).sqrMagnitude>Mathf.Pow(13+force*7+.5f*(b.Width+b.Depth),2))continue;
                    if(j+1<count){
                        int first=m.V.Count;Plate(b,high,false);
                        Break(first,false,1);
                    }
                    if(k<frameLimit/layers)Support(b,j,low,high-(j+1==count?.24f:.19f),lite);
                }
            }
            InternalVertices=m.V.Count-mark;
        }
        void Break(int first,bool chip,int structure=0,bool glazing=false){
            // A breach scatters the outer skin but leaves the spine standing.
            if(structure==4 && !full)return;
            Vector3 centre=Vector3.zero;
            for(int i=first;i<m.V.Count;i++)centre+=m.V[i];
            centre/=m.V.Count-first;
            Vector3 delta=centre-impact;
            float dist=delta.magnitude;
            if(!full && !chip){
                // Distance to the panel instead of its centre. A direct roof
                // strike must open a hole even on a wide, shallow building.
                var box=new Bounds(m.V[first],Vector3.zero);
                for(int i=first+1;i<m.V.Count;i++)box.Encapsulate(m.V[i]);
                float radius=(structure==2?1.2f:structure==1?1.9f:2.6f)+force*5.4f;
                if(structure==0)radius*=.82f+.33f*Rand();
                if(contactInfo.Valid){
                    // Let a scrape trail across the skin, with a tighter inward
                    // radius for posts and decks than for lightweight panels.
                    float graze=1-contactInfo.Alignment;
                    var end=impact+contactInfo.Tangent*(graze*radius*1.63f);
                    float depth=structure==0?1:.41f+.59f*contactInfo.Bearing;
                    radius*=depth*(1-.28f*graze);
                    if(StructureHealth.Distance2(box,impact)>radius*radius &&
                       (structure!=0 || (StructureHealth.Distance2(box,end)>radius*radius &&
                        StructureHealth.Distance2(box,(end+impact)*.5f)>radius*radius)))return;
                }else if(StructureHealth.Distance2(box,impact)>radius*radius)return;
            }
            var outward=(centre-Batch.P(lot.Centre,centre.y)).normalized;
            float influence=1/(1+dist*.16f);
            float time=chip?0:Mathf.Min(1.6f,dist*.014f)+Rand()*.18f;
            Vector3 v=impulse*influence+outward*(.25f+Rand()*1.7f)*force+
                V(Rand()-.5f,Rand()*.57f,Rand()-.5f)*(chip?13:3)*force;
            var a=V(Rand()-.5f,Rand()-.5f,Rand()-.5f).normalized;
            bool heavy=structure>0;
            if(heavy){
                // Lose the facade first, then the posts under a bay, then its
                // deck. The propagation delay leaves the section visible.
                float delay=(structure==2?.26f:structure==1?.47f:.54f)+
                    Mathf.Clamp((centre.y-impact.y)*.028f,-.12f,.62f);
                time+=delay;
                if(structure<=2){
                    InternalPieces++;
                    SupportDelay=Mathf.Max(SupportDelay,time);
                    if(structure==2)ReleasedFrames++;
                }
                v*=structure==2?.46f:.27f;
                v.y-=.39f;
            }
            if(Progressive && !chip){
                time=structure==4?CoreReleaseDelay(centre.y):ReleaseDelay(centre.y);
                if(structure==1 || structure==2)time+=structure==1?.38f:.21f;
                if(structure==4)v*=.38f;
                v.y=Mathf.Min(v.y,-.65f);
            }
            if(contactInfo.Valid){
                if(!chip){
                    // A direct loss of support propagates outwards first. The
                    // remaining upper mass then follows with a persistent lean.
                    float delay=DelayAt(centre);
                    if(Progressive){
                        float rise=Mathf.Clamp01((centre.y-impact.y)/Mathf.Max(1,lot.Top-impact.y));
                        float front=.16f+delay+.5f*rise;
                        if(structure==4)front+=1.14f;
                        else if(heavy)front+=.33f;
                        time=Mathf.Lerp(time,front,.32f+.52f*contactInfo.Bearing);
                    }else time+=delay;
                    float high=Mathf.InverseLerp(lot.Base,lot.Top,centre.y);
                    float carry=full?(.18f+.53f*high)*(1-.53f*contactInfo.Elevation):.05f;
                    v+=new Vector3(impulse.x,0,impulse.z)*carry*(heavy?.48f:1);
                }else{
                    v+=contactInfo.Tangent*(1-contactInfo.Alignment)*force*3.7f;
                    v+=contactInfo.Normal*influence*force*2.5f;
                }
            }
            var centreFloor=Terrain(Flat(centre));
            // Regular wall and deck cuts have a known broad face. Landmark sectors can
            // span several facades and must not be aligned using their first triangle.
            bool panel=quality>0 && (glazing || (!chip && lot.Shell==null && (structure==0 || structure==1 || structure==3)));
            float reach=0;
            if(panel)for(int i=first;i<m.V.Count;i++)reach=Mathf.Max(reach,(m.V[i]-centre).sqrMagnitude);
            pieces.Add(new Frag{C=centre,Reach=Mathf.Sqrt(reach),First=first,End=m.V.Count,Velocity=v,Axis=a,
                Glazing=glazing,FaceNormal=panel?m.Normals[first]:Vector3.zero,Surface=Vector3.up,
                Chip=chip,Heavy=heavy,Spin=(Rand()-.5f)*(chip?950:structure==4?22:structure==2?128:heavy?57:230),Wait=time,Ground=centreFloor,
                Bottom=chip?.04f:heavy?.18f+Rand()*.38f+Mathf.Clamp((centre.y-lot.Base)*.093f,0,4):.13f+Rand()*Mathf.Min(3,.26f*(lot.Top-lot.Base)),Pivot=centre});
        }
        public void Advance(float dt){
            if(!(dt>0) || Moving==0)return;
            float end=Age+Mathf.Min(dt,.16f);
            while(Age<end){
                float step=Mathf.Min(1f/50,end-Age);Age+=step;
                for(int i=0;i<pieces.Count;i++){
                    var b=pieces[i];if(b.Asleep || b.Wait>Age)continue;
                    if(!b.Released){
                        b.Released=true;
                        Disconnect(b.First,b.End);
                        if(!b.Chip && b.C.y-b.Ground>1.5f)Cloud(b.C,false,0);
                    }
                    // Integrate only the released fraction of this substep. Small chips
                    // shed momentum faster than a concrete floor or a structural member.
                    float elapsed=Mathf.Min(step,Age-b.Wait);
                    b.Velocity.y-=9.81f*elapsed;
                    float drag=b.Chip?.011f:b.Heavy?.00095f:.0035f;
                    // Relative airflow couples light splinters to the same local wind as the dust.
                    if(b.Glazing)drag=.052f;
                    var air=b.Velocity-wind;
                    b.Velocity=wind+air/(1+elapsed*drag*air.magnitude);
                    b.Move+=b.Velocity*elapsed;b.Angle+=b.Spin*elapsed;b.Pivot=b.C+b.Move;
                    b.Ground=Terrain(Flat(b.Pivot));
                    b.Bed=b.Pivot.y<=b.Ground+b.Bottom+MaxBed?Bed(Flat(b.Pivot)):0;
                    b.Ground+=b.Bed;
                    if(b.Pivot.y<=b.Ground+b.Bottom && b.Velocity.y<0){
                        if(!b.Landed){
                            b.Landed=true;b.Touch=Age;Landings++;
                            if(b.Bed>.025f)SupportedPieces++;
                            b.Surface=GroundNormal(b.Pivot);
                            if(!b.Chip && b.Velocity.y< -3.5f)
                                Cloud(V(b.Pivot.x,b.Ground+.8f,b.Pivot.z),true,-b.Velocity.y);
                        }
                        b.Move.y=b.Ground+b.Bottom-b.C.y;
                        // Resolve the contact in the terrain frame. The tangential
                        // impulse is limited by friction instead of a fixed slide ratio.
                        var normal=b.Surface;
                        float incoming=Vector3.Dot(b.Velocity,normal);
                        if(incoming<0){
                            var slide=b.Velocity-normal*incoming;
                            float bounce=b.Heavy?.068f:b.Glazing?.19f:b.Chip?.31f:.16f;
                            // Loose rubble dissipates energy and limits sliding.
                            float friction=(b.Heavy?.69f:b.Chip?.39f:.53f)+b.Bed*.12f;
                            bounce*=1-b.Bed*.32f;
                            slide=Vector3.MoveTowards(slide,Vector3.zero,-incoming*(1+bounce)*friction);
                            b.Velocity=slide-normal*(incoming*bounce);
                        }
                        b.Spin*=b.Heavy?.22f:b.Chip?.62f:.39f;
                        if(b.Velocity.sqrMagnitude<.7f && (b.FaceNormal==Vector3.zero || Age-b.Touch>=.33f)){
                            b.Asleep=true;Moving--;
                        }
                    }
                    if(!b.Asleep && Age-b.Wait>30){
                        b.Move.y=b.Ground+b.Bottom-b.C.y;
                        b.Asleep=true;
                        Moving--;
                    }
                    if(b.Asleep)Deposit(b);
                    pieces[i]=b;
                }
            }
            Pose();
        }
        Vector3 GroundNormal(Vector3 point){
            if(quality==0)return Vector3.up;
            var at=Flat(point);
            float Height(Vector2 p)=>Terrain(p)+Bed(p);
            return V(Height(at-Vector2.right)-Height(at+Vector2.right),2,
                Height(at-Vector2.up)-Height(at+Vector2.up)).normalized;
        }
        public void Settle(){
            for(int i=0;i<pieces.Count;i++){
                var b=pieces[i];if(b.Asleep)continue;
                Disconnect(b.First,b.End);
                float fall=Mathf.Sqrt(Mathf.Max(.1f,(b.C.y-b.Ground)*.2f));
                b.Move=b.Velocity*Mathf.Min(4,fall);
                b.Bed=Bed(Flat(b.C+b.Move));
                b.Ground=Terrain(Flat(b.C+b.Move))+b.Bed;
                b.Move.y=b.Ground+b.Bottom-b.C.y;
                b.Angle=b.Spin*fall;b.Asleep=true;b.Landed=true;
                b.Surface=GroundNormal(b.C+b.Move);Deposit(b);pieces[i]=b;
            }
            Age=23;Moving=0;Pose();
        }
        // Unit axes are created once when a fragment is cut. Using the
        // half-angle directly also allows deterministic CPU replay outside Unity.
        static Quaternion Turn(Vector3 axis,float radians){
            if(axis.sqrMagnitude<1e-10f)return Quaternion.identity;
            float s=Mathf.Sin(.5f*radians);
            return new Quaternion(axis.x*s,axis.y*s,axis.z*s,Mathf.Cos(.5f*radians));
        }
        void Pose(){
            for(int i=0;i<pieces.Count;i++){
                var b=pieces[i];
                if(b.Frozen || b.Wait>Age)continue;
                if(b.Asleep){b.Frozen=true;pieces[i]=b;}
                var q=Turn(b.Axis,b.Angle*Mathf.Deg2Rad);
                bool panel=b.FaceNormal!=Vector3.zero;
                if(panel && b.Landed){
                    var face=q*b.FaceNormal;
                    var target=Vector3.Dot(face,b.Surface)<0?-b.Surface:b.Surface;
                    // Lay the panel down across the contact plane over several frames.
                    float t=b.Asleep?1:Mathf.SmoothStep(0,1,(Age-b.Touch)*3.1f);
                    var axis=Vector3.Cross(face,target);
                    float length=axis.magnitude;
                    if(length>1e-6f)q=Turn(axis/length,Mathf.Atan2(length,Vector3.Dot(face,target))*t)*q;
                }
                float lift=0;
                bool rigid=b.Chip || panel;
                if(rigid && (b.Asleep || b.C.y+b.Move.y-b.Ground<b.Reach+1.2f)){
                    // Translate the entire face instead of shearing its lower vertices.
                    // Resample terrain under each corner only once at rest.
                    var localUp=new Quaternion(-q.x,-q.y,-q.z,q.w)*b.Surface;
                    for(int j=b.First;j<b.End;j++){
                        var delta=vertices[j]-b.C;
                        float clearance;
                        if(b.Asleep && quality>0){
                            var corner=b.C+b.Move+q*delta;
                            clearance=corner.y-Terrain(Flat(corner))-b.Bed;
                        }else clearance=b.C.y+b.Move.y-b.Ground+Vector3.Dot(delta,localUp)/b.Surface.y;
                        lift=Mathf.Max(lift,.025f-clearance);
                    }
                }
                for(int j=b.First;j<b.End;j++){
                    var p=b.C+b.Move+q*(vertices[j]-b.C);
                    p.y=rigid?p.y+lift:Mathf.Max(p.y,b.Ground+.055f);
                    m.V[j]=p;m.Normals[j]=q*normals[j];
                }
            }
        }
        // A detached wall loses its window power, but still reflects the
        // same night sky. Leave surviving floors and unbroken bays untouched.
        bool lampChange;
        void Disconnect(int first,int end){
            for(int i=first;i<end;i++){
                if(m.Powered(i)){
                    m.SetLamp(i,0);lampChange=true;
                }
            }
        }
        public void Sync(Mesh mesh){
            if(lampChange){m.SyncLamps(mesh);lampChange=false;}
            mesh.SetVertices(m.V);mesh.SetNormals(m.Normals);mesh.RecalculateBounds();
        }
        // Two bounded sets of billboards in the existing fire draw. Their
        // positions and birth times change only on fracture or first impact.
        // Replaying a previously visited tile never allocates any of them.
        Batch smoke;
        Housing streets;
        HashSet<int> gone;
        // Steer the low current toward an open street using existing lot
        // buckets. Probe only on birth, without allocating physics objects.
        float Passage(Vector3 point,ref Vector2 heading,float distance){
            if(streets==null || !full)return 1;
            var side=new Vector2(-heading.y,heading.x);
            float best=-1,run=1;
            var direction=heading;
            for(int i=0;i<5;i++){
                float signed=i%2==0?-1:1;
                var test=i==0?heading:i<=2?.6f*heading+signed*.8f*side:signed*side;
                var end=point+Batch.P(test*distance,0);
                end.y=Terrain(Flat(end))+1;
                streets.First(point,end,gone,out float fraction);
                float score=Mathf.Min(1,fraction)*(i==0?1:i<=2?.84f:.71f);
                if(score>best){best=score;direction=test;run=Mathf.Clamp01(fraction);}
                if(best>.87f)break;
            }
            heading=direction;
            return run;
        }
        int cloudStart,releaseSlots,impactSlots;
        float nextRelease,nextImpact;
        bool smokeDirty;
        public int ReleasePuffs{get;private set;}
        public int ImpactPuffs{get;private set;}
        public Vector3 Ignition{get;private set;}
        public float SmokeEnd{get;private set;}=FirePlume.Duration;
        void ReserveSmoke(Batch batch){
            smoke=batch;
            cloudStart=smoke.V.Count;
            releaseSlots=full?(quality==2?40:quality==1?24:12):6;
            impactSlots=full?(quality==2?48:quality==1?28:14):9;
            var randomSeed=new System.Random(lot.Stamp^0x72491);
            for(int i=0;i<releaseSlots+impactSlots;i++){
                var p=Batch.P(lot.Centre,i<releaseSlots?lot.Top:lot.Base);
                smoke.Seed=10000; // not born
                smoke.Face(p,p+Vector3.right*.01f,p+(Vector3.right+Vector3.up)*.01f,p+Vector3.up*.01f,
                    randomSeed.Next(0x1000000),i<releaseSlots?6:7,1,1);
            }
        }
        void Cloud(Vector3 point,bool landing,float speed){
            if(smoke==null)return;
            // Space the bursts over the front, keeping room for late failures
            // at the foot of a tower. Never produce dust on repeated bounces.
            float spread=Progressive?ReleaseDelay(lot.Base):1.65f;
            int slot;
            if(landing){
                if(Age<nextImpact || ImpactPuffs>=impactSlots)return;
                nextImpact=Age+(Progressive?spread*.33f:1.7f)/impactSlots;
                slot=releaseSlots+ImpactPuffs++;
            }else{
                if(Age<nextRelease || ReleasePuffs>=releaseSlots)return;
                nextRelease=Age+spread*.81f/releaseSlots;
                slot=ReleasePuffs++;
            }
            var outward=Flat(point)-lot.Centre;
            float turn=slot*2.399963f;
            if(outward.sqrMagnitude<1)outward=new Vector2(Mathf.Cos(turn),Mathf.Sin(turn));
            outward.Normalize();
            float scale=full?Mathf.Clamp(.62f+Mathf.Sqrt(lot.Area)*.012f+(lot.Top-lot.Base)*.0018f,.75f,2.25f):.54f;
            if(landing)scale*=Mathf.Clamp(.76f+speed*.008f,.8f,1.32f);
            // The normal is a data channel for in-plane ejection and scale.
            float drift=full?CollapseReach.Drift(lot.Top-lot.Base):1;
            float run=landing?Passage(point,ref outward,scale*36*drift):1;
            // Use the existing direction channel for the longer travel. Keep
            // each billboard and the particle count independent of the reach.
            outward*=drift;
            smoke.StartCloud(cloudStart+4*slot,point,V(outward.x,scale,outward.y),Age,point.y-Terrain(Flat(point)),run);
            SmokeEnd=Mathf.Max(SmokeEnd,Age+(landing?24:15)+(drift-1)*4);
            smokeDirty=true;
        }
        public void SyncSmoke(Mesh target){
            if(!smokeDirty || !target)return;
            var bounds=target.bounds;
            smoke.SyncClouds(target);target.bounds=bounds;
            smokeDirty=false;
        }
        public Batch Dust(Housing neighbours=null,HashSet<int> destroyed=null){
            streets=neighbours;gone=destroyed;
            var puff=new Batch();
            for(int i=0;i<(full?54:12);i++){
                float a=i*2.39996f;
                bool ground=i>17 && full;
                Vector3 p=ground?Batch.P(lot.Centre,lot.Base+.45f):impact;
                float scale=ground?Mathf.Min(13,Mathf.Sqrt(lot.Area)*.31f):3.8f;
                p+=Polar(scale*Rand(),Rand()*.75f,a);
                puff.Seed=i+1;
                float r=.1f;
                puff.Face(p+V(-r,0,0),p+V(r,0,0),p+V(r,r,0),p+V(-r,r,0),
                    i%2==0?0xc3b8a5:0x938779,ground?1:full?0:2,1,1);
            }
            var foot=Vector2.Lerp(Flat(impact),lot.Centre,full?.2f:0f);
            var groundPoint=Batch.P(foot,Terrain(foot));
            if(!full){
                var moving=new bool[m.V.Count];
                foreach(var piece in pieces)
                    for(int j=piece.First;j<piece.End;j++)moving[j]=true;
                groundPoint=FirePlume.Support(m,moving,impact,groundPoint);
            }
            Ignition=groundPoint;
            FirePlume.Add(puff,impact,groundPoint,full,quality);
            ReserveSmoke(puff);
            return puff;
        }
    }
}
