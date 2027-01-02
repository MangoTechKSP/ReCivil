using System;
using System.Globalization;

namespace ReCivil {
    // Horizontal distance to the nearest point of a z14 tile. A complete
    // district shares its meshes with roads, shadows and scatter exclusion.
    internal struct BuildingRange {
        public const int Minimum=500,Maximum=25000,Default=12000,Step=250;
        public readonly int Radius,Reach;
        const int Stride=4,Width=Grid.Steps+1,CoarseWidth=Grid.Steps/Stride+1;
        public const int CoarseCount=CoarseWidth*CoarseWidth;
        public static int CoarseIndex(int sample)=>(sample%CoarseWidth+sample/CoarseWidth*Width)*Stride;
        public static void Interpolate(float[] h){
            for(int z=0;z<=Grid.Steps;z+=Stride)for(int x=0;x<Grid.Steps;x+=Stride){
                int i=z*Width+x;
                for(int j=1;j<Stride;j++)h[i+j]=h[i]+(h[i+Stride]-h[i])*(j/(float)Stride);
            }
            for(int z=0;z<Grid.Steps;z+=Stride)for(int x=0;x<=Grid.Steps;x++){
                int i=z*Width+x;
                for(int j=1;j<Stride;j++)h[i+j*Width]=h[i]+(h[i+Stride*Width]-h[i])*(j/(float)Stride);
            }
        }
        readonly double side,x,y;
        public static int Setting(int m) {
            if(m<=0)return 0; // Default: original 3x3 loading window.
            return Math.Max(Minimum,Math.Min(Maximum,m));
        }
        public static bool TryMetres(string text,out int value){
            value=0;
            string raw=(text??"").Trim().ToLowerInvariant();
            int scale=1;
            foreach(string unit in new[]{"km","公里","千米","m","米"}){
                if(!raw.EndsWith(unit,StringComparison.Ordinal))continue;
                scale=unit.Length==1?1:1000;
                raw=raw.Substring(0,raw.Length-unit.Length).Trim();
                break;
            }
            if(!double.TryParse(raw.Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var n))return false;
            n*=scale;
            if(!(n>=Minimum && n<=Maximum))return false;
            value=(int)Math.Round(n,MidpointRounding.AwayFromZero);
            return true;
        }
        public BuildingRange(double lat,double lon,int requested) {
            x=Grid.TileX(lon);y=Grid.TileY(lat);
            side=2*Math.PI*Grid.R/Grid.N*Math.Cos(lat*Math.PI/180);
            Radius=Setting(requested);
            Reach=Radius==0?1:(int)Math.Ceiling(Radius/side);
        }
        public bool Includes(int tx,int ty,bool resident) {
            if(ty<0 || ty>=Grid.N)return false;
            double dx=tx+.5-x;
            dx=Math.Abs(dx-Grid.N*Math.Round(dx/Grid.N));
            double dy=Math.Abs(ty+.5-y);
            if(Radius==0) {
                if(resident)return Math.Max(dx,dy)<=1.85;
                double index=tx-Math.Floor(x);
                return Math.Abs(index-Grid.N*Math.Round(index/Grid.N))<=1 && Math.Abs(ty-Math.Floor(y))<=1;
            }
            dx=Math.Max(0,dx-.5)*side;dy=Math.Max(0,dy-.5)*side;
            double range=Radius+(resident?Math.Min(500,.35*side):0);
            return dx*dx+dy*dy<=range*range;
        }
    }
}
