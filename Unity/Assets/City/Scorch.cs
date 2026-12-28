using UnityEngine;

namespace ReCivil
{
    // One static patch per fire. Grass instances use the same field as the decal.
    public sealed class Scorch
    {
        const int Pixels=District.Pixels;
        readonly Grid grid;
        readonly byte[] flags;
        readonly Vector2 centre;
        readonly float radius;
        readonly int seed;

        public Scorch(Grid grid,byte[] flags,Vector2 centre,float radius,int seed){
            this.grid=grid;this.centre=centre;this.seed=seed;
            if(grid!=null && flags!=null && flags.Length==Pixels*Pixels &&
                radius>0 && !float.IsInfinity(radius) && centre.sqrMagnitude<float.PositiveInfinity){
                this.flags=flags;
                this.radius=radius;
            }
        }
        int Pixel(float x){
            float t=x/grid.Size+.5f;
            return t>=0 && t<1?(int)(t*Pixels):-1;
        }
        static bool Fuel(byte f)=>(f&(District.Meadow|District.Forest))!=0 &&
            (f&(District.Block|District.Water|District.Verge))==0;

        float Hash(int x,int y){
            unchecked{
                uint n=(uint)seed^(uint)x*0x8da6b343u^(uint)y*0xd8163841u;
                n=(n^(n>>16))*0x7feb352du;
                n=(n^(n>>15))*0x846ca68bu;
                return ((n^(n>>16))&65535)*(1f/65535f);
            }
        }
        float Noise(Vector2 p){
            int x=Mathf.FloorToInt(p.x),y=Mathf.FloorToInt(p.y);
            float u=Mathf.SmoothStep(0,1,p.x-x),v=Mathf.SmoothStep(0,1,p.y-y);
            return Mathf.Lerp(Mathf.Lerp(Hash(x,y),Hash(x+1,y),u),
                Mathf.Lerp(Hash(x,y+1),Hash(x+1,y+1),u),v);
        }
        public float Burn(Vector2 p){
            if(flags==null)return 0;
            var q=(p-centre)/radius;
            float d2=q.sqrMagnitude;
            if(!(d2<1))return 0;
            int x=Pixel(p.x),y=Pixel(p.y);
            if(x<0 || y<0 || !Fuel(flags[y*Pixels+x]))return 0;
            // Large lobes follow uneven fuel, with smaller islands on their edges.
            float d=Mathf.Sqrt(d2);
            var axis=new Vector2(.8f*q.x+.6f*q.y,.8f*q.y-.6f*q.x);
            float edge=.84f+.36f*(Noise(axis*2.6f)-.5f)+.24f*(Noise(q*7.5f)-.5f)
                +.18f*(Noise(axis*15.1f)-.5f)+.12f*(Noise((p-centre)*.91f)-.5f);
            return Mathf.SmoothStep(0,1,(edge-d)*2.65f)*Mathf.SmoothStep(0,1,(1-d)*10);
        }
        bool Clear(Vector3 lo,Vector3 hi){
            // Test every crossed texel, even on polar tiles with sub-metre masks.
            int x0=Pixel(lo.x),x1=Pixel(hi.x),y0=Pixel(lo.z),y1=Pixel(hi.z);
            if((x0|x1|y0|y1)<0)return false;
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)
                if(!Fuel(flags[y*Pixels+x]))return false;
            return true;
        }
        int Tint(Vector2 local,float burn){
            float ash=Mathf.SmoothStep(0,1,(Noise(local*.68f)-.62f)*3)*36*burn;
            int r=Mathf.RoundToInt(128-102*burn+ash);
            int g=Mathf.RoundToInt(70-48*burn+ash);
            int b=Mathf.RoundToInt(36-16*burn+ash);
            return (r<<16)|(g<<8)|b;
        }
        struct Corner {
            public Vector3 Point;
            public byte Alpha;
            public int Tint;
            public void Paint(Batch batch,int i){
                batch.SetLamp(i,Alpha);
                batch.SetTint(i,Tint);
            }
        }
        public Batch Build(){
            var batch=new Batch{Seed=seed&1023};
            if(flags==null)return batch;
            // Keep the centre on a vertex. At 28 by 28 cells the four outer
            // 3 by 3 corners lie outside the circle, leaving at most 1496 faces.
            int half=Mathf.CeilToInt(Mathf.Min(radius,14f)),n=half*2+1;
            float step=radius/half;
            // Both tiles may render a patch. Clip to their shared boundary,
            // leaving the positive side just inside the half-open flag grid.
            float low=-grid.Size*.5f,high=grid.Size*(.5f-1e-7f);
            var row=new Corner[2*n];
            for(int j=0;j<n;j++){
                int current=(j&1)*n,previous=n-current;
                for(int i=0;i<n;i++){
                    var p=new Vector2(Mathf.Clamp(centre.x+(i-half)*step,low,high),
                        Mathf.Clamp(centre.y+(j-half)*step,low,high));
                    ref var c=ref row[current+i];
                    float burn=Burn(p);
                    c.Alpha=(byte)Mathf.RoundToInt(255*burn);
                    c.Tint=Tint(p-centre,burn);
                    c.Point=Batch.P(p,grid.H(p)+.10f);
                    if(i==0 || j==0)continue;
                    var a=row[current+i-1];var b=row[previous+i-1];var d=row[previous+i];
                    int sum=a.Alpha+b.Alpha+c.Alpha+d.Alpha;
                    float w=p.x-b.Point.x,h=p.y-b.Point.z;
                    if(sum==0 || w<.001f || h<.001f || !Clear(b.Point,c.Point))continue;
                    int first=batch.V.Count;
                    // North-west to north-east, then south. UVs in metres.
                    batch.Face(a.Point,c.Point,d.Point,b.Point,0,9,w,h,centre.y-p.y,b.Point.x-centre.x);
                    a.Paint(batch,first);c.Paint(batch,first+1);
                    d.Paint(batch,first+2);b.Paint(batch,first+3);
                }
            }
            return batch;
        }
    }
}
