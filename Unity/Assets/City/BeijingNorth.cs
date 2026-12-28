using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] BeijingNorthSet={
            new Mark("WaterCube","Beijing National Aquatics Center · Water Cube",39.991578,116.384173,131,31,2.1f),
            new Mark("DrumTower","Beijing Drum Tower",39.939350,116.389745,35,46.7f,2.1f),
            new Mark("BellTower","Beijing Bell Tower",39.941022,116.389640,27,47.9f,2.1f),
            new Mark("Duanmen","Duanmen Gate",39.909003,116.391180,65,34.7f,2.1f)
        };
        bool BuildBeijingNorth(){
            switch(l.Id){
                case "WaterCube": Aquatics();break;
                case "Duanmen":
                    AxisWall(117,39,13,BjWall,true);
                    AxisGallery(60,24,13.4f,8,9,false);
                    AxisRoof(68,31,20.7f,3.5f,54,18,true);
                    AxisGallery(53,17,23,3.9f,9,false);
                    AxisRoof(62,25,26.3f,6.4f,39,1,true);
                    break;
                case "DrumTower": TimeTower(false);break;
                case "BellTower": TimeTower(true);break;
                default:return false;
            }
            return true;
        }
        void TimeTower(bool bell){
            int stone=0x676660;
            float w=bell?33:52,d=bell?33:35;
            AxisWall(w,d,13,bell?stone:0x9c3a2f,false,bell?0:1);
            foreach(int s in new[]{-1,1}){
                Box(w,.46f,13.34f,14.47f,BjMarble,0,0,s*(d*.5f-.24f));
                Box(.46f,d,13.34f,14.47f,BjMarble,0,s*(w*.5f-.24f));
                if(!far)for(int j=-7;j<=7;j++){
                    Box(.53f,.53f,13.18f,14.82f,White,0,w*j/15,s*(d*.5f-.24f));
                    Box(.53f,.53f,13.18f,14.82f,White,0,s*(w*.5f-.24f),d*j/15);
                }
            }
            if(bell){
                // A bronze bell hangs inside the open upper belfry.
                Drum(18,1.73f,1.49f,16.2f,17.2f,0x846134);
                Drum(18,1.5f,1.11f,17.15f,22.8f,0x664828);
                Drum(16,1.1f,.47f,22.8f,23.3f,Gold);
                Box(16,1,23.28f,24.2f,0x523a2c);
                for(int k=0;k<4;k++){
                    float a=k*Mathf.PI*.5f;
                    foreach(int s in new[]{-1,1}){
                        var point=Rotate(V(s*7.32f,0,11),a);
                        Box(8.84f,3,13.3f,28.2f,stone,15,point.x,point.z,a);
                        point=Rotate(V(s*6.6f,0,12.6f),a);
                        Box(2.83f,.26f,15.8f,23.7f,0x363431,0,point.x,point.z,a);
                        Box(3.24f,.58f,23.6f,24.1f,BjMarble,0,point.x,point.z,a);
                    }
                    for(int j=-3;j<3;j++){
                        float x=j,up=24+Mathf.Sqrt(9-x*x);
                        float next=24+Mathf.Sqrt(9-(x+1)*(x+1));
                        Quad(Rotate(V(x,up,12.5f),a),Rotate(V(x+1,next,12.5f),a),
                             Rotate(V(x+1,28.3f,12.5f),a),Rotate(V(x,28.3f,12.5f),a),stone,15);
                    }
                }
                Box(25.7f,25.7f,27.9f,29.3f,0x474a43);
                AxisRoof(29,29,28.9f,5.9f,20,20,false);
                Box(20.4f,20.4f,32.7f,37.6f,stone,15);
                AxisRoof(26,26,36.9f,9,10,1,false);
            }else{
                AxisGallery(41,24,13.4f,10.1f,5,false);
                AxisRoof(50,32,22.86f,4.1f,38,21,false);
                AxisGallery(38,21,25.8f,4.9f,5,false);
                AxisRoof(46,29,30.2f,4.2f,36,19,false);
                Box(35.8f,18.9f,33.7f,36.9f,BjWood);
                AxisRoof(44,27,36.6f,8.1f,23,1,false);
                foreach(int s in new[]{-1,1})foreach(int t in new[]{-1,1})
                    Drum(8,.55f,.46f,13,23.65f,BjWall,0,s*22.4f,t*13.8f);
            }
        }

        // The actual membrane is a section through a foam. Clip jittered
        // Voronoi cells to each facade, then inflate them over a silver seam.
        // Unit templates are shared by all tiles, editor placements and LODs.
        sealed class Cushion {
            public Vector2[] Points;
            public Vector2 Centre;
            public int Tint;
        }
        static class AquaticPanels {
            public static readonly Cushion[][] Sides={Cells(22,4),Cells(12,2)};
            public static readonly Cushion[][] Roof={Cells(20,20),Cells(11,11)};
            static Cushion[] Cells(int nx,int ny){
                var random=new System.Random(357+nx*17+ny);
                var centres=new Vector2[nx,ny];
                for(int y=0;y<ny;y++)for(int x=0;x<nx;x++)
                    centres[x,y]=new Vector2(x+.09f+.82f*(float)random.NextDouble(),y+.09f+.82f*(float)random.NextDouble());
                var output=new List<Cushion>();
                var a=new List<Vector2>(16);var b=new List<Vector2>(16);
                int[] tones={0x568ea7,0x81bbcd,0x699fbc,0x77b4cc,0x80b1be,0x598cae};
                for(int y=0;y<ny;y++)for(int x=0;x<nx;x++){
                    var pt=centres[x,y];
                    a.Clear();a.Add(Vector2.zero);a.Add(new Vector2(nx,0));a.Add(new Vector2(nx,ny));a.Add(new Vector2(0,ny));
                    for(int j=Mathf.Max(0,y-2);j<=Mathf.Min(y+2,ny-1);j++)
                    for(int i=Mathf.Max(0,x-2);i<=Mathf.Min(x+2,nx-1);i++){
                        if(i==x && j==y)continue;
                        Vector2 delta=centres[i,j]-pt,mid=pt+.5f*delta;
                        b.Clear();
                        var prev=a[a.Count-1];float u=Vector2.Dot(prev-mid,delta);
                        foreach(var p in a){
                            float v=Vector2.Dot(p-mid,delta);
                            if((v<0)!=(u<0))b.Add(Vector2.Lerp(prev,p,u/(u-v)));
                            if(v<0)b.Add(p);
                            prev=p;u=v;
                        }
                        var swap=a;a=b;b=swap;
                    }
                    var cell=new Cushion{Points=new Vector2[a.Count],Tint=tones[random.Next(tones.Length)]};
                    for(int k=0;k<a.Count;k++){
                        cell.Points[k]=new Vector2(a[k].x/nx,a[k].y/ny);
                        cell.Centre+=cell.Points[k]/a.Count;
                    }
                    output.Add(cell);
                }
                return output.ToArray();
            }
        }
        void Aquatics(){
            const float w=88.67f;
            Box(w*2+.7f,w*2+.7f,-5,2.6f,0x989da1,15);
            Box(w*2-1,w*2-1,2,4.85f,0x455a65,4);
            Box(w*2,w*2,4.68f,30.38f,0x9eb1b9,8);
            void panel(Vector3 o,Vector3 u,Vector3 v,Cushion[] pattern) {
                var n=Vector3.Cross(u,v).normalized;
                foreach(var cell in pattern){
                    var apex=World(o+cell.Centre.x*u+cell.Centre.y*v+n*(far?.72f:.58f));
                    var prev=Vector3.zero;
                    for(int j=0;j<=cell.Points.Length;j++){
                        var p=Vector2.Lerp(cell.Points[j%cell.Points.Length],cell.Centre,far?.048f:.031f);
                        var q=World(o+p.x*u+p.y*v+n*.047f);
                        if(j!=0)m.Tri(prev,q,apex,cell.Tint,32);
                        prev=q;
                    }
                }
            }
            for(int i=0;i<4;i++){
                var a=i*Mathf.PI*.5f;
                panel(Rotate(V(-w,4.7f,w),a),Rotate(V(2*w,0,0),a),Vector3.up*25.65f,AquaticPanels.Sides[far?1:0]);
                if(!far)for(int j=-19;j<=19;j++){
                    var p=Rotate(V(j*4.5f,0,w-.45f),a);
                    Box(.19f,.33f,2.52f,4.8f,Steel,0,p.x,p.z,a);
                }
            }
            panel(V(-w,30.38f,w),Vector3.right*2*w,Vector3.back*2*w,AquaticPanels.Roof[far?1:0]);
            foreach(int s in new[]{-1,1}){
                Box(43,6,4.1f,4.62f,Steel,0,0,s*(w+2));
                for(int j=0;j<(far?1:10);j++)Box(45,1.1f,-3,2.57f-.25f*j,BjMarble,0,0,s*(w+.54f+j));
            }
        }
    }
}
