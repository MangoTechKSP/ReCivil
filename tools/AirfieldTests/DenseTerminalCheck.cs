using System;
using System.IO;
using System.IO.Compression;
using ReCivil;

static class DenseTerminalCheck {
    const int Side=35000;
    static void Key(BinaryWriter w,string key){
        w.Write((byte)key.Length);
        foreach(char c in key)w.Write((byte)c);
    }
    static void Write(string path,int fault){
        byte[] packed;
        using(var sink=new MemoryStream()){
            using(var zip=new GZipStream(sink,CompressionLevel.Fastest,true))
            using(var w=new BinaryWriter(zip)){
                w.Write((ushort)1);w.Write((ushort)0);
                Key(w,"w1");w.Write(0d);w.Write(0d);w.Write(12f);w.Write(2f);w.Write((byte)'T');
                w.Write((byte)1);
                w.Write((ushort)0);w.Write(2*Side);
                for(int i=0;i<2*Side;i++){
                    w.Write((short)((i<Side?i:2*Side-1-i)-Side/2));
                    w.Write((short)(i<Side?150:-150));
                }
                w.Write((ushort)0);w.Write(fault==1?int.MaxValue:6*(Side-1));
                for(int i=0;i<Side-1;i++){
                    int j=2*Side-i-1;
                    w.Write(i);w.Write(i+1);w.Write(i==0 && fault==2?2*Side:j);
                    w.Write(j);w.Write(i+1);w.Write(j-1);
                }
            }
            packed=sink.ToArray();
        }
        using(var w=new BinaryWriter(File.Create(path))){
            w.Write(0x314d5452);w.Write(1);w.Write(5+26+18);
            Key(w,"TEST");w.Write(0);w.Write(packed.Length);w.Write((ushort)1);
            w.Write(0d);w.Write(0d);w.Write(0);w.Write(0);
            w.Write((short)-17500);w.Write((short)0);
            w.Write((short)17499);w.Write((short)0);w.Write((ushort)300);
            w.Write(packed);
        }
    }
    internal static void Run(){
        string root=Path.Combine(Path.GetTempPath(),"ReCivil-check-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string file=Path.Combine(root,"airports.rtm");
        try{
            for(int trial=0;trial<3;trial++){
                Write(file,trial);
                var atlas=new TerminalAtlas(root);
                try{
                    var field=atlas.Fields["TEST"];
                    var site=atlas.Read(field);
                    if(trial!=0)throw new Exception("Invalid extended RTM accepted");
                    var b=site.Buildings[0];
                    if(b.Points.Length!=70000 || b.Roof.Length!=209994 || b.Roof[2]!=69999 ||
                       b.Ends[0]!=70000 || !ReferenceEquals(site,atlas.Read(field)))
                        throw new Exception("Extended RTM index truncated");
                    var mesh=TerminalMesh.Build(site,false);
                    if(mesh.Triangles!=209998)throw new Exception("Incomplete extended terminal "+mesh.Triangles);
                }
                catch(InvalidDataException){if(trial==0)throw;}
            }
        }finally{
            File.Delete(file);
            Directory.Delete(root);
        }
        Console.WriteLine("Extended terminal passed with 70,000 outline vertices, 209,994 roof indices and two corrupt records");
    }
}
