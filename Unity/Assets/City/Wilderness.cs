using System;
using System.IO;
using UnityEngine;

namespace ReCivil {
    // Compact row runs in Web Mercator. Each climate cell covers 4 x 4 z14 tiles.
    // Keep the encoded data resident. No decompression or raster scan per request.
    public sealed class ClimateMap {
        readonly byte[] data;
        readonly int[] rows=new int[4097];
        public ClimateMap(string path){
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
        public static void Cover(Grid g){
            if(g.Distant || g.Climate==0 || g.Cover!=null)return;
            var data=new byte[65536];
            float line=ForestLine(g.Climate);
            float limit=Mathf.Clamp(3800-53*Mathf.Max(0,Mathf.Abs((float)g.Lat)-18),460,3450);
            int x0=g.X<<8,y0=(g.Y+1)<<8;
            float step=g.Size/256;
            for(int y=0;y<256;y++)for(int x=0;x<256;x++){
                var p=new Vector2((x-127.5f)*step,(y-127.5f)*step);
                float h=g.H(p);
                int i=(y<<8)+x;
                if(h<=.5f){data[i]=80;continue;}
                if(g.Climate==30 || h>limit+720)continue;
                float n=Density(x0+x,y0-1-y);
                float alpine=Mathf.Clamp01((h-limit+220)/220);
                if(n>line+alpine && h<limit)data[i]=10;
                else data[i]=30;
            }
            g.Cover=data;
        }
    }
}
