using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Static local transforms and cluster bounds are built once on the tile worker.
    public sealed class Canopy {
        public struct Tree {
            public bool Placed;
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
        public Canopy(List<Plant> plants,float size) {
            Count=plants.Count;
            var groups=new Dictionary<int,Group>();
            foreach(var p in plants){
                int cell=(int)((p.Position.x+size*.5f)/104)+32*(int)((p.Position.z+size*.5f)/104);
                Group g;
                if(!groups.TryGetValue(cell,out g)){
                    g=groups[cell]=new Group{Bounds=new Bounds(p.Position,Vector3.zero)};
                    Groups.Add(g);
                }
                g.Bounds.Encapsulate(p.Position);
                // A 2.4x inventory tree may be taller than the normal cell pad.
                g.Radius=Mathf.Max(g.Radius,16*p.Size);
                g.Items.Add(new Tree{
                    Placed=p.Placed, Local=Transform(p),
                    Centre=p.Position+Vector3.up*(6*p.Size),Type=p.Kind,Variety=p.Variety,
                    Range=p.Infill?530f+.73f*p.Yaw:1150f+1.33f*p.Yaw
                });
            }
            foreach(var g in Groups){g.Centre=g.Bounds.center;g.Radius=g.Bounds.extents.magnitude+Mathf.Max(21,g.Radius);}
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
