using System;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;

namespace ReCivil {
    // RCM1 stores both opaque and glazed geometry in landmark-local metres.
    // The tiled worker translates the buffers once, before terrain footings and damage registration.
    public sealed partial class Batch {
        const int ModelMagic=0x314d4352;
        const int BufferThreshold=8*1024*1024;
        public static string ModelName(Mark site){
            return (int)Grid.TileX(site.Lon)+"-"+(int)Grid.TileY(site.Lat)+"-"+site.Id+".rcm";
        }
        public static byte[] EncodeModel(Mark site,Batch solid,Batch glass){
            using(var stream=new MemoryStream())
            using(var writer=new BinaryWriter(stream)){
                writer.Write(ModelMagic);
                writer.Write(site.Id);
                solid.Encode(writer);glass.Encode(writer);
                writer.Flush();
                using(var hash=SHA256.Create())
                    writer.Write(hash.ComputeHash(stream.GetBuffer(),0,(int)stream.Length));
                return stream.ToArray();
            }
        }
        void Encode(BinaryWriter w){
            w.Write(V.Count);w.Write(indices.Count);w.Write(Seed);
            for(int i=0;i<V.Count;i++){
                var p=V[i];var n=Normals[i];var u=uv[i];var t=paramsUV[i];var c=colours[i];
                w.Write(p.x);w.Write(p.y);w.Write(p.z);
                w.Write(n.x);w.Write(n.y);w.Write(n.z);
                w.Write(u.x);w.Write(u.y);w.Write(t.x);w.Write(t.y);
                w.Write(c.r);w.Write(c.g);w.Write(c.b);w.Write(c.a);
            }
            foreach(var index in indices)w.Write(index);
        }
        static Batch Decode(BinaryReader r,Vector3 anchor,long end){
            int count=r.ReadInt32(),length=r.ReadInt32();
            float seed=r.ReadSingle();
            if(count<0 || length<0 || length%3!=0 || !(Math.Abs(seed)<1e8f) ||
               count*44L+length*4L>end-r.BaseStream.Position)throw new InvalidDataException();
            var b=new Batch{Seed=seed};
            b.V.Capacity=b.Normals.Capacity=b.uv.Capacity=b.paramsUV.Capacity=b.colours.Capacity=count;
            b.indices.Capacity=length;
            for(int i=0;i<count;i++){
                var p=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                var n=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                var uv=new Vector2(r.ReadSingle(),r.ReadSingle());
                var param=new Vector2(r.ReadSingle(),r.ReadSingle());
                if(!(p.sqrMagnitude<3e7f && n.sqrMagnitude<4 && uv.sqrMagnitude<1e16f && param.sqrMagnitude<1e16f))
                    throw new InvalidDataException();
                b.V.Add(p+anchor);b.Normals.Add(n);b.uv.Add(uv);b.paramsUV.Add(param);
                b.colours.Add(new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte()));
            }
            for(int i=0;i<length;i++){
                int index=r.ReadInt32();
                if((uint)index>=count)throw new InvalidDataException();
                b.indices.Add(index);
            }
            return b;
        }
        public static bool DecodeModel(byte[] bytes,Mark site,Vector3 anchor,District.Structure part){
            if(bytes==null || bytes.Length<61)return false;
            int end=bytes.Length-32;
            using(var hash=SHA256.Create()){
                var digest=hash.ComputeHash(bytes,0,end);
                for(int i=0;i<32;i++)if(bytes[end+i]!=digest[i])return false;
            }
            using(var input=new MemoryStream(bytes,0,end,false))
                return ReadModel(input,end,site,anchor,part);
        }
        static bool ReadModel(Stream input,long end,Mark site,Vector3 anchor,District.Structure part){
            try{
                using(var r=new BinaryReader(input)){
                    if(r.ReadInt32()!=ModelMagic)return false;
                    // IDs are short ASCII identifiers. Never allocate a string using a file-supplied length.
                    if(r.ReadByte()!=site.Id.Length)return false;
                    foreach(char c in site.Id)if(r.ReadByte()!=c)return false;
                    var solid=Decode(r,anchor,end-12);var glass=Decode(r,anchor,end);
                    if(r.BaseStream.Position!=end || (solid.Triangles==0 && glass.Triangles==0))return false;
                    part.Near=solid;part.Glass=glass;
                    return true;
                }
            }catch(InvalidDataException){return false;}
            catch(EndOfStreamException){return false;}
        }
        public static bool LoadModel(string directory,Mark site,Vector3 anchor,District.Structure part){
            if(string.IsNullOrEmpty(directory))return false;
            try{
                var path=Path.Combine(directory,ModelName(site));
                if(!File.Exists(path))return false;
                using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,65536)){
                    if(stream.Length<61)return false;
                    if(stream.Length<=BufferThreshold){
                        using(var reader=new BinaryReader(stream))
                            return DecodeModel(reader.ReadBytes((int)stream.Length),site,anchor,part);
                    }
                    // Validate before reserving mesh arrays. Streaming large files
                    // keeps the encoded copy out of the large object heap.
                    long end=stream.Length-32;
                    using(var hash=SHA256.Create()){
                        var block=new byte[65536];
                        while(stream.Position<end){
                            int n=stream.Read(block,0,(int)Math.Min(block.Length,end-stream.Position));
                            if(n==0)return false;
                            hash.TransformBlock(block,0,n,block,0);
                        }
                        hash.TransformFinalBlock(block,0,0);
                        foreach(byte expected in hash.Hash)if(stream.ReadByte()!=expected)return false;
                    }
                    stream.Position=0;
                    return ReadModel(stream,end,site,anchor,part);
                }
            }catch(IOException){return false;}
            catch(UnauthorizedAccessException){return false;}
        }
    }
}
