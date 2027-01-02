using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Static local transforms and cluster bounds are built once on the tile worker.
    public sealed class Canopy {
        public struct Tree {
            public bool Placed;
            public sbyte Tone;
            public Matrix4x4 Local;
            public Vector3 Centre;
            public int Type,Variety;
            public float Range;
        }
        public sealed class Group {
            public Vector3 Centre;
            public float Radius;
            public Bounds Bounds;
            public Dictionary<Vector3,Timber> Broken;
            public readonly List<Tree> Items=new List<Tree>();
        }
        public readonly List<Group> Groups=new List<Group>();
        public readonly int Count;
        // Every trunk is upright, uniformly scaled and rotated around Y.
        // Building the affine basis here avoids two native calls per tree on
        // the tile worker and keeps forest generation usable without a player.
        static Matrix4x4 Transform(Plant p){
            float angle=p.Yaw*Mathf.Deg2Rad;
            float c=p.Size*Mathf.Cos(angle),s=p.Size*Mathf.Sin(angle);
            return new Matrix4x4{
                m00=c,m02=s,m03=p.Position.x,
                m11=p.Size,m13=p.Position.y,
                m20=-s,m22=c,m23=p.Position.z,m33=1
            };
        }
        // Signed colour temperature stored next to the placement bit. Stand
        // coordinates agree across tile boundaries. No world or camera rotation
        // participates in the colour, even when a tree changes mesh.
        internal static sbyte Temperature(Grid g,Plant p){
            if(g==null)return 0;
            float u=p.Position.x/g.Size+.5f,v=p.Position.z/g.Size+.5f;
            float patch=Foliage.Stand(g,u,v,16,0xa83fc4b1u)-.5f;
            float bias=p.Kind==1?-.19f:p.Kind==2?.12f:.065f;
            float altitude=Mathf.Clamp01((p.Position.y-550f)/1700f);
            bias-=altitude*.19f;
            float grain=p.Yaw/360f;
            bool scatter=false;
            if(g.DensityWindow.Codes!=null){
                var row=g.DensityWindow.At(Mathf.Clamp((int)(v*256),0,255));
                int cover=row.Percent(Mathf.Clamp((int)(u*256),0,255));
                if(cover>=0){
                    bias+=(50-cover)*.0012f;
                    scatter=true;
                }
            }else if(g.Climate==0 && g.Cover!=null){
                // Bundled land cover bypasses the wilderness density window.
                int x=Mathf.Clamp((int)(u*256),0,255),y=Mathf.Clamp((int)(v*256),0,255);
                byte land=g.Cover[x+256*y];
                scatter=land==10 || land==95;
            }
            // Both draw ranges increase with yaw. Permute its 16-bit
            // sample so the far edge keeps the stand's full palette.
            if(scatter && !p.Placed && g.TreePoints==null && g.Ortho==null){
                int sample=(int)(grain*65536f+.5f);
                grain=((sample*25033)&65535)*(1f/65536f);
            }
            float variance=(grain-.5f)*.62f;
            return (sbyte)(127*Mathf.Clamp(bias+1.07f*patch+variance,-1,1));
        }
        static int Cell(Vector3 point,float size)=>
            (int)((point.x+size*.5f)/104)+32*(int)((point.z+size*.5f)/104);
        public Canopy(List<Plant> plants,float size,Grid grid=null) {
            Count=plants.Count;
            // Each tree contains its full matrix. Size dense groups once on
            // the tile worker to avoid copying and retaining spare matrices.
            int[] sizes=null;
            if(Count>=512){
                sizes=new int[32*32];
                foreach(var p in plants){
                    int key=Cell(p.Position,size);
                    if((uint)key<sizes.Length)sizes[key]++;
                }
            }
            var groups=new Dictionary<int,Group>();
            foreach(var p in plants){
                int cell=Cell(p.Position,size);
                Group g;
                if(!groups.TryGetValue(cell,out g)){
                    g=groups[cell]=new Group{Bounds=new Bounds(p.Position,Vector3.zero)};
                    if(sizes!=null && (uint)cell<sizes.Length)g.Items.Capacity=sizes[cell];
                    Groups.Add(g);
                }
                g.Bounds.Encapsulate(p.Position);
                // A 2.4x inventory tree may be taller than the normal cell pad.
                g.Radius=Mathf.Max(g.Radius,16*p.Size);
                float sample=p.RangeRank==0?p.Yaw:p.RangeRank*(360f/65536f);
                g.Items.Add(new Tree{
                    Placed=p.Placed, Tone=Temperature(grid,p), Local=Transform(p),
                    Centre=p.Position+Vector3.up*(6*p.Size),Type=p.Kind,Variety=p.Variety,
                    Range=p.Infill?530f+.73f*sample:1150f+1.33f*sample
                });
            }
            foreach(var g in Groups){g.Centre=g.Bounds.center;g.Radius=g.Bounds.extents.magnitude+Mathf.Max(21,g.Radius);}
        }
        // Each sample represents a small stand of overlapping crowns. The
        // satellite classes define the edges and tree-cover percentage fills
        // gaps where higher-resolution classification is not available.
        internal static Canopy BuildBackdrop(Grid grid,System.Func<Vector2,byte> zone){
            int side=Mathf.Clamp(Mathf.CeilToInt(grid.Size/36),1,64);
            float step=grid.Size/side;
            var plants=new List<Plant>();
            bool measured=grid.DensityWindow.Codes!=null;
            bool classified=grid.Cover!=null || grid.Ortho!=null;
            for(int z=0;z<side;z++)for(int x=0;x<side;x++){
                uint n=unchecked((uint)(grid.X*1402023+grid.Y*50381+x*1875461+z*75017));
                n=(n^(n>>16))*0x7feb352du;n=(n^(n>>15))*0x846ca68bu;n^=n>>16;
                float u=(x+.26f+.48f*(n&63)/63)/side,v=(z+.26f+.48f*((n>>6)&63)/63)/side;
                var p=new Vector2((u-.5f)*grid.Size,(v-.5f)*grid.Size);
                byte flags=zone(p);
                if((flags&(District.Block|District.Water|District.Urban|District.Meadow))!=0)continue;
                bool forest=(flags&District.Forest)!=0;
                int percent=measured?grid.DensityWindow.At((int)(v*256)).Percent((int)(u*256)):-1;
                if(!forest && (classified || percent<34 || ((n>>16)&127)>percent))continue;
                float h=grid.H(p);
                if(!(h>1.5f && h<3800))continue;
                float spread=Mathf.Min(step*.25f,9);
                if(Mathf.Abs(grid.H(p+new Vector2(spread,0))-grid.H(p-new Vector2(spread,0)))>spread*2.6f ||
                   Mathf.Abs(grid.H(p+new Vector2(0,spread))-grid.H(p-new Vector2(0,spread)))>spread*2.6f)continue;
                float size=Mathf.Clamp(step/28,.60f,1.26f)*(.82f+.29f*((n>>23)&127)/127);
                plants.Add(new Plant{Position=Batch.P(p,h-.45f),Size=size,Yaw=(n&65535)*(360f/65536)});
            }
            return plants.Count==0?null:new Canopy(plants,grid.Size,grid);
        }
        public static bool Visible(Group g,Matrix4x4 world,Vector3 focus,ViewCone view){
            float max=1640+g.Radius;
            return (g.Centre-focus).sqrMagnitude<max*max && view.Contains(world.MultiplyPoint3x4(g.Centre),g.Radius);
        }
        public static int Lod(Tree tree,Matrix4x4 world,Vector3 focus,ViewCone view){
            if((tree.Centre-focus).sqrMagnitude>tree.Range*tree.Range)return -1;
            var p=world.MultiplyPoint3x4(tree.Centre);
            if(!view.Contains(p,Mathf.Max(12,10*tree.Local.m11)))return -1;
            return tree.Type+(view.Near(p,109)?0:5);
        }
    }
}
