using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ReCivil {
    // Worker-side Windows imagery decoding. The stream, GDI+ session and bitmap
    // belong to a single call and never cross the main-thread Unity boundary.
    internal static class OrthoCodec {
        const int MaxBytes=16*1024*1024;
        const int MaxRoofs=2048;
        const int Magic=0x31464352; // RCF1
        const int Argb32=0x26200A;

        [StructLayout(LayoutKind.Sequential)]
        struct Startup {
            public uint Version;
            public IntPtr Log;
            public int NoBackground,NoExternal;
        }
        [StructLayout(LayoutKind.Sequential)]
        struct Region {
            public int X,Y,Width,Height;
        }
        [StructLayout(LayoutKind.Sequential)]
        struct Locked {
            public int Width,Height,Stride,Format;
            public IntPtr Scan0,Reserved;
        }

        [DllImport("shlwapi.dll",ExactSpelling=true)]
        static extern IntPtr SHCreateMemStream([In] byte[] bytes,uint length);
        [DllImport("gdiplus.dll",ExactSpelling=true)]
        static extern int GdiplusStartup(out IntPtr token,ref Startup input,IntPtr output);
        [DllImport("gdiplus.dll",ExactSpelling=true)]
        static extern void GdiplusShutdown(IntPtr token);
        [DllImport("gdiplus.dll",ExactSpelling=true)]
        static extern int GdipCreateBitmapFromStream(IntPtr stream,out IntPtr image);
        [DllImport("gdiplus.dll",ExactSpelling=true)]
        static extern int GdipGetImageWidth(IntPtr image,out int width);
        [DllImport("gdiplus.dll",ExactSpelling=true)]
        static extern int GdipGetImageHeight(IntPtr image,out int height);
        [DllImport("gdiplus.dll",ExactSpelling=true)]
        static extern int GdipBitmapLockBits(IntPtr image,ref Region region,uint flags,int format,out Locked bits);
        [DllImport("gdiplus.dll",ExactSpelling=true)]
        static extern int GdipBitmapUnlockBits(IntPtr image,ref Locked bits);
        [DllImport("gdiplus.dll",ExactSpelling=true)]
        static extern int GdipDisposeImage(IntPtr image);

        static int Big32(byte[] bytes,int i) {
            return bytes[i]<<24 | bytes[i+1]<<16 | bytes[i+2]<<8 | bytes[i+3];
        }
        static int Big16(byte[] bytes,int i) {
            return bytes[i]<<8 | bytes[i+1];
        }
        static int Dimension(int width,int height){
            if(width!=height || width<256 || width>2048)
                throw new InvalidDataException("Expected square image between 256 and 2048 pixels");
            return width;
        }
        // Check the encoded dimensions before a decoder allocates any pixel buffers.
        static int Header(byte[] bytes) {
            if(bytes==null || bytes.Length<33 || bytes.Length>MaxBytes)
                throw new InvalidDataException("Invalid tile image length");
            if(Big32(bytes,0)==unchecked((int)0x89504e47) && Big32(bytes,4)==0x0d0a1a0a){
                if(Big32(bytes,8)!=13 || Big32(bytes,12)!=0x49484452 ||
                    Big32(bytes,bytes.Length-12)!=0 || Big32(bytes,bytes.Length-8)!=0x49454e44)
                    throw new InvalidDataException("Invalid PNG framing");
                return Dimension(Big32(bytes,16),Big32(bytes,20));
            }
            if(Big16(bytes,0)!=0xffd8 || Big16(bytes,bytes.Length-2)!=0xffd9)
                throw new InvalidDataException("Expected PNG or JPEG tile");
            int p=2;
            while(p<bytes.Length-4 && bytes[p]==255){
                while(p<bytes.Length && bytes[p]==255)p++;
                if(p>bytes.Length-3)break;
                int marker=bytes[p++];
                int length=Big16(bytes,p);
                if(length<2 || length>bytes.Length-p || marker==0xda)break;
                if(marker==0xc0 || marker==0xc1 || marker==0xc2){
                    if(length<11 || bytes[p+2]!=8)break;
                    return Dimension(Big16(bytes,p+5),Big16(bytes,p+3));
                }
                p+=length;
            }
            throw new InvalidDataException("Invalid or unsupported JPEG header");
        }
        static void Check(int status) {
            if(status!=0)throw new InvalidDataException("GDI+ image error "+status);
        }
        public static byte[] Decode(byte[] bytes,out int size) {
            size=0;
            int n=Header(bytes);
            var startup=new Startup{Version=1,NoExternal=1};
            IntPtr token;
            Check(GdiplusStartup(out token,ref startup,IntPtr.Zero));
            IntPtr stream=IntPtr.Zero,image=IntPtr.Zero;
            try {
                stream=SHCreateMemStream(bytes,(uint)bytes.Length);
                if(stream==IntPtr.Zero)throw new InvalidDataException("Image stream could not be created");
                Check(GdipCreateBitmapFromStream(stream,out image));
                int width,height;
                Check(GdipGetImageWidth(image,out width));
                Check(GdipGetImageHeight(image,out height));
                if(width!=n || height!=n)throw new InvalidDataException("Image dimensions changed while decoding");
                var region=new Region{Width=n,Height=n};
                Locked bits;
                Check(GdipBitmapLockBits(image,ref region,1,Argb32,out bits));
                try {
                    if(bits.Scan0==IntPtr.Zero || bits.Width!=n || bits.Height!=n || bits.Format!=Argb32 ||
                        Math.Abs((long)bits.Stride)<n*4 || Math.Abs((long)bits.Stride)>n*4+64)
                        throw new InvalidDataException("Invalid decoded image stride or format");
                    var rgb=new byte[n*n*3];
                    var row=new byte[n*4];
                    int output=0;
                    for(int y=0;y<n;y++){
                        Marshal.Copy(IntPtr.Add(bits.Scan0,y*bits.Stride),row,0,row.Length);
                        for(int i=0;i<row.Length;i+=4){
                            // Partially transparent map edges are missing observations.
                            if(row[i+3]<240){output+=3;continue;}
                            rgb[output++]=row[i+2];
                            rgb[output++]=row[i+1];
                            rgb[output++]=row[i];
                        }
                    }
                    size=n;
                    return rgb;
                }finally{GdipBitmapUnlockBits(image,ref bits);}
            }finally{
                if(image!=IntPtr.Zero)GdipDisposeImage(image);
                if(stream!=IntPtr.Zero)Marshal.Release(stream);
                GdiplusShutdown(token);
            }
        }

        // Cache only detector output. Store four east/north metre pairs per
        // rectangle, plus a format version, count and accidental-corruption check.
        static uint Checksum(byte[] bytes,int length) {
            uint hash=2166136261u;
            for(int i=0;i<length;i++)hash=unchecked((hash^bytes[i])*16777619u);
            return hash;
        }
        static void Validate(List<Vector2> ring) {
            if(ring==null || ring.Count!=4)throw new InvalidDataException("Expected four roof vertices");
            foreach(var p in ring){
                if(!(Math.Abs(p.x)<=1250 && Math.Abs(p.y)<=1250))
                    throw new InvalidDataException("Invalid roof coordinate");
            }
            var a=ring[1]-ring[0];
            var b=ring[3]-ring[0];
            float area=a.y*b.x-a.x*b.y;
            if(area<6 || area>6500 || Math.Abs(Vector2.Dot(a,b))>.002f*area ||
                (ring[2]-ring[1]-b).sqrMagnitude>.0001f)
                throw new InvalidDataException("Invalid roof rectangle");
        }
        public static byte[] Pack(List<Feature> roofs) {
            if(roofs==null || roofs.Count>MaxRoofs)throw new InvalidDataException("Invalid roof count");
            var data=new byte[12+roofs.Count*32];
            using(var writer=new BinaryWriter(new MemoryStream(data))){
                writer.Write(Magic);
                writer.Write(roofs.Count);
                foreach(var roof in roofs){
                    if(roof==null || roof.Layer!="building" || !roof.FromImage || roof.Type!=3 ||
                        roof.Paths==null || roof.Paths.Count!=1)
                        throw new InvalidDataException("Unexpected image feature");
                    var ring=roof.Paths[0];
                    Validate(ring);
                    foreach(var p in ring){writer.Write(p.x);writer.Write(p.y);}
                }
                writer.Write(Checksum(data,data.Length-4));
            }
            return data;
        }
        public static List<Feature> Unpack(byte[] data) {
            if(data==null || data.Length<12 || data.Length>12+MaxRoofs*32)
                throw new InvalidDataException("Invalid image cache length");
            using(var reader=new BinaryReader(new MemoryStream(data,false))){
                if(reader.ReadInt32()!=Magic)throw new InvalidDataException("Unrecognized image cache format");
                int count=reader.ReadInt32();
                if(count<0 || count>MaxRoofs || data.Length!=12+count*32 ||
                    BitConverter.ToUInt32(data,data.Length-4)!=Checksum(data,data.Length-4))
                    throw new InvalidDataException("Damaged image cache");
                var result=new List<Feature>(count);
                for(int i=0;i<count;i++){
                    var ring=new List<Vector2>(4);
                    for(int j=0;j<4;j++)ring.Add(new Vector2(reader.ReadSingle(),reader.ReadSingle()));
                    Validate(ring);
                    var feature=new Feature{Layer="building",Type=3,FromImage=true};
                    feature.Paths.Add(ring);
                    result.Add(feature);
                }
                return result;
            }
        }
    }
}
