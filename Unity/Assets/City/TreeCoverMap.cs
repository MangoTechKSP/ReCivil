using System;
using System.IO;
using System.IO.Compression;

namespace ReCivil {
    // RCT1 is a reduced, quantized derivative of GSI Global Map PTC v1.
    // North-up WGS84 source. Water and unknown remain distinct from bare land.
    internal sealed class TreeCoverMap {
        const int Side=120, Header=12, MaxSize=16*1024*1024;
        static readonly byte[] Values={0,2,5,10,16,23,31,40,49,59,69,79,89,100,254,255};
        readonly byte[] data;
        readonly int width,height;
        // Keep only a handful of expanded 7.2 kB pages for nearby districts.
        readonly int[] keys=new int[8];
        readonly byte[][] pages=new byte[8][];
        int nextPage;

        static uint Checksum(byte[] bytes,int end){
            uint a=1,b=0;
            for(int i=0;i<end;){
                int stop=Math.Min(end,i+5552);
                while(i<stop){a+=bytes[i++];b+=a;}
                a%=65521;b%=65521;
            }
            return a|(b<<16);
        }
        int U16(int i)=>data[i]|(data[i+1]<<8);
        int I32(int i)=>U16(i)|(U16(i+2)<<16);
        int Offset(int block)=>I32(Header+4*block);

        TreeCoverMap(byte[] bytes){
            data=bytes;
            int end=data.Length-4;
            if(data.Length<24 || I32(0)!=0x31544352 || U16(8)!=Side || U16(10)!=0)
                throw new InvalidDataException("Unknown tree cover format");
            width=U16(4);height=U16(6);
            if((width!=14400 && width!=10800) || height*2!=width)
                throw new InvalidDataException("Tree cover grid");
            int count=width/Side*(height/Side),start=Header+4*(count+1);
            if(start>=end || Offset(0)!=start || Offset(count)!=end || (uint)I32(end)!=Checksum(data,end))
                throw new InvalidDataException("Tree cover checksum or length");
            for(int i=0;i<count;i++){
                int stop=Offset(i+1);
                if(stop<=start || stop>end || stop-start>Side*Side/2+64 || (stop-start==1 && data[start]>15))
                    throw new InvalidDataException("Tree cover page");
                start=stop;
            }
        }
        // Optional companion file. A damaged or absent file retains the climate fallback.
        internal static TreeCoverMap Open(string path){
            try{
                using(var input=File.OpenRead(path)){
                    if(input.Length<24 || input.Length>MaxSize)return null;
                    using(var reader=new BinaryReader(input))
                        return new TreeCoverMap(reader.ReadBytes((int)input.Length));
                }
            }catch(IOException){return null;}
            catch(InvalidDataException){return null;}
            catch(UnauthorizedAccessException){return null;}
        }
        byte[] Page(int block,int start,int length){
            for(int i=0;i<keys.Length;i++)if(keys[i]==block+1)return pages[i];
            int slot=nextPage++&(pages.Length-1);
            keys[slot]=0;
            var page=pages[slot]??(pages[slot]=new byte[Side*Side/2]);
            using(var input=new MemoryStream(data,start,length,false))
            using(var decoded=new DeflateStream(input,CompressionMode.Decompress)){
                int offset=0;
                while(offset<page.Length){
                    int n=decoded.Read(page,offset,page.Length-offset);
                    if(n==0)throw new InvalidDataException("Truncated tree cover page");
                    offset+=n;
                }
                if(decoded.ReadByte()!=-1)throw new InvalidDataException("Oversized tree cover page");
            }
            keys[slot]=block+1;
            return page;
        }
        // Read only under the page-cache lock. No decompression in the pixel loop.
        byte Sample(int x,int y){
            if(x<0)x+=width;
            else if(x>=width)x-=width;
            y=Math.Max(0,Math.Min(height-1,y));
            int block=y/Side*(width/Side)+x/Side;
            int start=Offset(block),length=Offset(block+1)-start;
            if(length==1)return Values[data[start]];
            var page=Page(block,start,length);
            int p=(y%Side)*Side+x%Side;
            return Values[(page[p>>1]>>((p&1)*4))&15];
        }
        static float Blend(float a,float b,float f){
            // Missing or marine samples never dilute measured coastal land.
            if(a>100)return b;
            if(b>100)return a;
            return a+(b-a)*f;
        }
        internal struct Row {
            internal byte[] Codes;
            internal int Nearest;
            internal float X0,Dx,Left,Middle,Right;
            internal int Percent(int x){
                float u=X0+x*Dx;
                int nearest=Codes[Nearest+(int)(u+.5f)];
                if(nearest==255)return -1;
                if(nearest==254)return 0;
                return (int)(.5f+(u<1?Blend(Left,Middle,u):Blend(Middle,Right,u-1)));
            }
        }
        internal struct Window {
            internal byte[] Codes;
            internal float X0,Y0,Dx,Dy;
            internal Row At(int y){
                // The local cover mask starts at the south, the GeoTIFF at the north.
                float v=Y0+y*Dy;
                int i=(int)v*3;
                float f=v-(int)v;
                return new Row{Codes=Codes,Nearest=(int)(v+.5f)*3,X0=X0,Dx=Dx,
                    Left=Blend(Codes[i],Codes[i+3],f),Middle=Blend(Codes[i+1],Codes[i+4],f),
                    Right=Blend(Codes[i+2],Codes[i+5],f)};
            }
        }
        // A z14 tile spans less than one reduced PTC pixel on either axis.
        // Interpolate the Mercator latitude over this short interval once per tile.
        internal Window ForTile(int tileX,int tileY,int tiles){
            if(tiles!=16384 || (uint)tileY>=tiles)return default(Window);
            double west=(tileX&(tiles-1))*(double)width/tiles-.5;
            double north=height*(.5-Math.Atan(Math.Sinh(Math.PI*(1-2.0*tileY/tiles)))/Math.PI)-.5;
            double south=height*(.5-Math.Atan(Math.Sinh(Math.PI*(1-2.0*(tileY+1)/tiles)))/Math.PI)-.5;
            int left=(int)Math.Floor(west),top=(int)Math.Floor(north);
            double dx=(double)width/tiles/256,dy=(north-south)/256;
            var codes=new byte[9];
            try{
                lock(pages){
                    for(int y=0;y<3;y++)for(int x=0;x<3;x++)codes[y*3+x]=Sample(left+x,top+y);
                }
            }catch(IOException){return default(Window);}
            catch(InvalidDataException){return default(Window);}
            return new Window{Codes=codes,X0=(float)(west-left+dx*.5),Y0=(float)(south-top+dy*.5),
                Dx=(float)dx,Dy=(float)dy};
        }
    }
}
