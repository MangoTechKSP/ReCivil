using System;
using System.IO;
using System.IO.Compression;

namespace ReCivil {
    // Indexed latitude scanlines. Decompress once, only on the first flight in
    // the archipelago. Exclude nearby countries and large gaps between islands.
    internal static class JapanRegion {
        static class Data {
            internal static readonly byte[] Spans=Load();
            static byte[] Load(){
                using(var file=typeof(JapanRegion).Assembly.GetManifestResourceStream("ReCivil.Japan.gz"))
                using(var unpack=new GZipStream(file,CompressionMode.Decompress))
                using(var result=new MemoryStream()){
                    unpack.CopyTo(result);
                    if(result.Length%6!=0 || result.Length==0)throw new InvalidDataException("Flight region spans");
                    return result.ToArray();
                }
            }
        }
        static int Read(byte[] data,int pos)=>data[pos]|(data[pos+1]<<8);
        public static bool Covers(double lat,double lon){
            if(!(lat>=24 && lat<=46 && lon>=122 && lon<=154))return false;
            int row=(int)((lat-20)*500),column=(int)((lon-120)*500);
            var data=Data.Spans;
            int lo=0,hi=data.Length/6;
            while(lo<hi){
                int mid=(lo+hi)>>1,p=mid*6,y=Read(data,p);
                if(y<row || (y==row && Read(data,p+4)<column))lo=mid+1;
                else hi=mid;
            }
            int offset=6*lo;
            return offset<data.Length && Read(data,offset)==row && Read(data,offset+2)<=column;
        }
    }
}
