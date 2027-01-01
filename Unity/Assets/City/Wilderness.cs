using System;
using System.IO;
using UnityEngine;

namespace ReCivil {
    // Compact row runs in Web Mercator. Each climate cell covers 4 x 4 z14 tiles.
    // Keep the encoded data resident. No decompression or raster scan per request.
    public sealed class ClimateMap {
        readonly byte[] data;
        internal readonly Lazy<TreeCoverMap> TreeCover;
        readonly int[] rows=new int[4097];
        public ClimateMap(string path){
            string canopyPath=Path.Combine(Path.GetDirectoryName(path)??"", "canopy.rct");
            TreeCover=new Lazy<TreeCoverMap>(()=>TreeCoverMap.Open(canopyPath));
            using(var input=File.OpenRead(path)){
                if(input.Length<12292 || input.Length>4000000)throw new InvalidDataException("Climate table size");
                using(var reader=new BinaryReader(input))data=reader.ReadBytes((int)input.Length);
            }
            if(data[0]!=82 || data[1]!=67 || data[2]!=67 || data[3]!=49)throw new InvalidDataException("Climate format");
            int offset=4;
            for(int y=0;y<4096;y++){
                rows[y]=offset;
                int end=0;
                while(end<4096){
                    if(offset+3>data.Length)throw new InvalidDataException("Climate row truncated");
                    int next=Limit(offset);
                    if(next<=end || next>4096 || data[offset+2]>30)throw new InvalidDataException("Climate run");
                    end=next;offset+=3;
                }
            }
            rows[4096]=offset;
            if(offset!=data.Length)throw new InvalidDataException("Unexpected climate bytes");
        }
        int Limit(int i)=>data[i]+(data[i+1]<<8);
        public byte Zone(int tileX,int tileY){
            if((uint)tileY>=Grid.N)return 0;
            int x=(tileX&(Grid.N-1))>>2,y=tileY>>2;
            int start=rows[y],lo=0,hi=(rows[y+1]-start)/3-1;
            while(lo<hi){
                int m=(lo+hi)/2;
                if(x<Limit(start+3*m))hi=m;else lo=m+1;
            }
            return data[start+3*lo+2];
        }
    }

    public static class Wilderness {
        static float Hash(int x,int y){
            unchecked{
                uint n=(uint)(x*374761393+y*668265263);
                n=(n^(n>>13))*1274126177u;
                return ((n^(n>>16))&65535)/65535f;
            }
        }
        // Boundary values use the same lattice in adjacent tiles, including the dateline.
        static float Field(int x,int y,int shift){
            int step=1<<shift,mask=(Grid.N*256>>shift)-1;
            float a=(x&(step-1))/(float)step,b=(y&(step-1))/(float)step;
            a=a*a*(3-2*a);b=b*b*(3-2*b);
            int left=(x>>shift)&mask,right=(left+1)&mask,top=y>>shift;
            float u=Hash(left,top),v=Hash(left,top+1);
            return (u+(Hash(right,top)-u)*a)*(1-b)+(v+(Hash(right,top+1)-v)*a)*b;
        }
        public static float Density(int x,int y){
            return Field(x,y,7)*.47f+Field(x,y,5)*.34f+Field(x,y,3)*.19f;
        }
        public static bool Arid(int zone)=>zone>=4 && zone<=7;
        static float ForestLine(int zone){
            if(zone<=2)return .29f; // wet tropics
            if(zone==3)return .62f;
            if(zone==4 || zone==5 || zone>=29)return 1.1f;
            if(zone==6 || zone==7)return .72f;
            if(zone<=10)return .57f;
            if(zone>=17 && zone<=24)return .52f;
            return .44f;
        }
        // Inverse quantiles of the existing clustered Density field (2^23 samples).
        // A PTC percentage sets the expected forest-mask area before terrain exclusions.
        // These values do not represent individual tree counts or exact trunk locations.
        static readonly float[] Cutoff={
            1.00000f,0.79332f,0.76399f,0.74444f,0.72931f,0.71673f,0.70584f,0.69618f,0.68740f,0.67938f,
            0.67189f,0.66491f,0.65834f,0.65209f,0.64614f,0.64044f,0.63497f,0.62968f,0.62455f,0.61959f,
            0.61477f,0.61010f,0.60554f,0.60108f,0.59667f,0.59240f,0.58817f,0.58404f,0.57998f,0.57598f,
            0.57205f,0.56817f,0.56432f,0.56054f,0.55677f,0.55306f,0.54939f,0.54571f,0.54209f,0.53849f,
            0.53491f,0.53135f,0.52781f,0.52427f,0.52079f,0.51731f,0.51383f,0.51034f,0.50689f,0.50341f,
            0.49996f,0.49650f,0.49303f,0.48957f,0.48609f,0.48261f,0.47912f,0.47561f,0.47210f,0.46856f,
            0.46502f,0.46143f,0.45785f,0.45423f,0.45057f,0.44689f,0.44315f,0.43941f,0.43563f,0.43177f,
            0.42789f,0.42394f,0.41994f,0.41590f,0.41178f,0.40758f,0.40330f,0.39895f,0.39449f,0.38994f,
            0.38524f,0.38041f,0.37543f,0.37032f,0.36504f,0.35955f,0.35386f,0.34789f,0.34163f,0.33501f,
            0.32801f,0.32056f,0.31250f,0.30376f,0.29413f,0.28325f,0.27076f,0.25573f,0.23632f,0.20739f,
            -0.00010f,
        };
        internal static float Treeline(Grid g)=>
            Mathf.Clamp(3800-53*Mathf.Max(0,Mathf.Abs((float)g.Lat)-18),460,3450);
        public static void Cover(Grid g){
            if(g.Distant || g.Climate==0 || g.Cover!=null)return;
            var data=new byte[65536];
            float line=ForestLine(g.Climate);
            float limit=Treeline(g);
            int x0=g.X<<8,y0=(g.Y+1)<<8;
            float step=g.Size/256;
            // Preserve the existing no-forest desert and polar climate exclusions.
            var map=line<1 && g.TreeCover!=null?g.TreeCover.Value:null;
            var samples=g.MixedForest?g.DensityWindow:
                map==null?default(TreeCoverMap.Window):map.ForTile(g.X,g.Y,Grid.N);
            g.DensityWindow=samples;
            bool measured=samples.Codes!=null;
            for(int y=0;y<256;y++){
                var row=measured?samples.At(y):default(TreeCoverMap.Row);
                for(int x=0;x<256;x++){
                    var p=new Vector2((x-127.5f)*step,(y-127.5f)*step);
                    float h=g.H(p);
                    int i=(y<<8)+x;
                    if(h<=.5f){data[i]=80;continue;}
                    if(g.Climate==30 || h>limit+720)continue;
                    int percent=measured?row.Percent(x):-1;
                    // Never replace missing observations on a vector tile
                    // with an assumed climate-wide forest density.
                    if(g.MixedForest && percent<0)continue;
                    if(percent==0){data[i]=30;continue;}
                    float n=Density(x0+x,y0-1-y);
                    float alpine=Mathf.Clamp01((h-limit+220)/220);
                    float threshold=percent<0?line:Cutoff[percent];
                    if(n>threshold+alpine && h<limit)data[i]=10;
                    else data[i]=30;
                }
            }
            g.Cover=data;
        }
    }
}
