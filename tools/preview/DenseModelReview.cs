using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using ReCivil;
using UnityEngine;

// Build a continuous two-sided test wall on disk. The last row extends
// past the former OBJ, packed buffer and 16-bit mesh boundaries.
static class DenseModelReview {
    static void Require(bool condition,string note){
        if(!condition)throw new Exception("Dense model: "+note);
    }
    static void WriteVar(Stream data,int value){
        while(value>=128){data.WriteByte((byte)((value&127)|128));value>>=7;}
        data.WriteByte((byte)value);
    }
    static void Block(Stream dest,int tag,MemoryStream payload){
        dest.WriteByte((byte)tag);
        WriteVar(dest,checked((int)payload.Length));
        payload.WriteTo(dest);
    }
    static byte[] DenseTile(bool truncate){
        const int n=650001;
        using(var geom=new MemoryStream())
        using(var feature=new MemoryStream())
        using(var layer=new MemoryStream())
        using(var tile=new MemoryStream()){
            geom.WriteByte(9);geom.WriteByte(0);geom.WriteByte(0);
            WriteVar(geom,(n<<3)|2);
            // Alternate a one-unit step in both directions within the tile.
            for(int i=0;i<n;i++){
                geom.WriteByte((byte)(2-i%2));
                if(!truncate || i<n-1)geom.WriteByte(0);
            }
            feature.WriteByte(24);feature.WriteByte(2);Block(feature,34,geom);
            var name=Encoding.ASCII.GetBytes("transportation");
            layer.WriteByte(10);WriteVar(layer,name.Length);layer.Write(name,0,name.Length);
            Block(layer,18,feature);Block(tile,26,layer);
            return tile.ToArray();
        }
    }
    static void Survey(){
        var grid=new ReCivil.Grid(8192,8192);
        var path=Map.Read(DenseTile(false),grid);
        Require(path.Count==1 && path[0].Paths[0].Count==650002,"dense tile truncated");
        try{
            Map.Read(DenseTile(true),grid);
            Require(false,"incomplete coordinate pair accepted");
        }catch(InvalidDataException){}
        byte[] Tile(byte type,params byte[][] features){
            using(var layer=new MemoryStream())
            using(var tile=new MemoryStream()){
                var name=Encoding.ASCII.GetBytes(type==2?"transportation":"building");
                layer.WriteByte(10);WriteVar(layer,name.Length);layer.Write(name,0,name.Length);
                foreach(var bytes in features){
                    using(var f=new MemoryStream())
                    using(var geom=new MemoryStream(bytes)){
                        f.WriteByte(24);f.WriteByte(type);Block(f,34,geom);
                        Block(layer,18,f);
                    }
                }
                Block(tile,26,layer);
                return tile.ToArray();
            }
        }
        foreach(var invalid in new[]{new byte[]{17,0,0,2,0},new byte[]{9,0,0,10,2,0,23}}){
            try{
                Map.Read(Tile(2,invalid),grid);
                Require(false,"invalid MoveTo or ClosePath count accepted");
            }catch(InvalidDataException){}
        }
        // Leading and trailing clipped paths must not consume a valid sibling
        // or reset the running delta position within a feature.
        var lines=Map.Read(Tile(2,new byte[]{9,2,0,9,2,0,10,2,0,9,2,0},
            new byte[]{9,0,0,10,2,2}),grid);
        Require(lines.Count==2 && lines[0].Paths.Count==1 && lines[0].Paths[0].Count==2 &&
            lines[0].Paths[0][0].x==(2f/4096-.5f)*grid.Size,"clipped line or delta cursor");
        var rings=Map.Read(Tile(3,new byte[]{9,0,0,10,2,0,15,9,0,2,18,2,0,0,2,15},
            new byte[]{9,0,0,15},new byte[]{9,0,0,18,2,0,0,2,15}),grid);
        Require(rings.Count==2 && rings[0].Paths.Count==1 && rings[0].Paths[0].Count==3 &&
            rings[1].Paths[0].Count==3,"short clipped ring affected another path");
        const int n=2500;
        var ring=new List<Vector2>(n);
        for(int i=0;i<n;i++){
            double a=2*Math.PI*i/n;
            ring.Add(new Vector2((float)Math.Cos(a)*110,-(float)Math.Sin(a)*80));
        }
        foreach(bool distant in new[]{false,true}){
            var f=new Feature{Layer="building",Type=3,H=36};
            f.Paths.Add(ring);
            var town=new District(new ReCivil.Grid(8192,8192){Distant=distant});
            town.Build(new List<Feature>{f});
            Require(town.Count==1 && town.Housing.All.Count==1 && town.Housing.All[0].Rings[0].Length==n,
                "curved parcel lost vertices, distant="+distant);
            Require(town.Buildings.Triangles>=n*2,"missing wall panels");
        }
        Console.WriteLine("PASS dense tile with 650002 points, truncated pair rejected and 2500-point plan at both distances");
    }
    static void RepeatedBays(){
        // A new bay height must not split the surface over unrelated bays.
        const int n=512;
        var plan=new List<Vector2>{new Vector2(0,-30)};
        for(int i=0;i<n;i++){
            float x=4*i,h=40+i;
            plan.Add(new Vector2(x,0));plan.Add(new Vector2(x,h));
            plan.Add(new Vector2(x+2,h));plan.Add(new Vector2(x+2,0));
        }
        plan.Add(new Vector2(4*n-2,-30));
        var court=new[]{new Vector2(10,-20),new Vector2(30,-20),new Vector2(30,-10),new Vector2(10,-10)};
        foreach(bool hole in new[]{false,true}){
            var rings=hole?new[]{plan.ToArray(),court}:new[]{plan.ToArray()};
            var mesh=District.SolidSurface(new Lot{Rings=rings,Top=9});
            double area=0;
            for(int i=0;i<mesh.Triangles*3;i+=3){
                var a=mesh.V[mesh.Index(i)];
                var b=mesh.V[mesh.Index(i+1)];
                var c=mesh.V[mesh.Index(i+2)];
                area+=Math.Abs(Vector3.Cross(b-a,c-a).y)*.5;
            }
            double expected=(4*n-2)*30+n*80+n*(n-1)-(hole?200:0);
            Require(Math.Abs(area-expected)<.01,"stepped roof or courtyard area");
            Require(mesh.Triangles<plan.Count*4,"unrelated bay split the whole roof");
        }
        Console.WriteLine("PASS 512 unequal roof bays with and without a courtyard");
    }
    static void ProjectedModel(string path,Mark mark){
        foreach(int start in new[]{0,4800000}){
            var obj=new StringBuilder();
            for(int i=0;i<11;i++){
                int z=start+i;
                string edge=i==10?(z+1).ToString():z+".125";
                obj.Append("v 0 0 "+z+"\nv 0 0 "+edge+"\nv 0 1 "+edge+"\nv 0 1 "+z+"\nf -4 -3 -2 -1\n");
            }
            File.WriteAllText(path,obj.ToString());
            ModelImport.Validate(path,1);
            var solid=new Batch();
            ModelImport.Load(path,solid,new Batch(),1,Vector3.zero,0);
            Require(solid.Triangles==22,"projected slat loss at "+start);
        }
        var pane=new Batch();
        pane.Tri(Vector3.zero,Vector3.right,Vector3.up,0xabcdef);
        var packed=Batch.EncodeModel(mark,new Batch(),pane);
        var decoded=new District.Structure();
        Require(Batch.DecodeModel(packed,mark,Vector3.zero,decoded) &&
                decoded.Glass.Triangles==1 && decoded.Near.Triangles==0,"transparent-only model");
        Console.WriteLine("PASS 125 mm slats at local and survey origins and transparent-only model");
    }
    static void MixedContacts(){
        var wall=new Batch();
        for(int i=0;i<96;i++){
            Vector3 p=new Vector3(i%2==0?0:700,0,i/2);
            wall.Tri(p,p+Vector3.up,p+Vector3.forward,0);
        }
        // No vertex inside the test sphere. Its centre is on the face.
        wall.Tri(new Vector3(-400,0,-400),new Vector3(400,0,-400),new Vector3(0,0,400),0);
        var shell=new LandmarkShell("Mixed",wall,new Batch(),new Batch());
        var window=typeof(LandmarkShell).GetMethod("ContactGeometry",BindingFlags.Instance|BindingFlags.NonPublic);
        var vertices=new List<Vector3>();
        bool partial=(bool)window.Invoke(shell,new object[]{Vector3.zero,100f,vertices});
        Require(partial && vertices.Count==3*49 && vertices.Contains(new Vector3(0,0,400)),"interleaved or spanning contacts");
        Console.WriteLine("PASS interleaved near and distant wings plus a crossing contact");
    }
    static void SmallNormals(){
        var b=new Batch();
        var a=Vector3.zero;
        var u=new Vector3(.001f,0,0);var v=new Vector3(0,.001f,.001f);
        var expected=new Vector3(0,-1,1).normalized;
        b.Face(a,u,u+v,v,0);
        b.Face(a,u,u+v,a,0); // collapsed fourth corner requires the other cross
        b.Tri(a,u*1e-9f,v*1e-9f,0); // squared cross underflows in single precision
        foreach(var n in b.Normals)
            Require((n-expected).sqrMagnitude<1e-10f,"small face normal");
        b.Tri(a,u,u*2,0);
        Require(b.Normals[b.Normals.Count-1].sqrMagnitude==0,"degenerate triangle normal");
    }
    static void SingleFace(string input,int count,bool concave,bool reverse,float outer=730,
                           Vector3 anchor=default,float yaw=0,Vector2 slope=default){
        var inv=System.Globalization.CultureInfo.InvariantCulture;
        var xy=new Vector2[count];
        using(var file=new StreamWriter(input,false,new UTF8Encoding(false),65536)){
            file.WriteLine("vn 0 0 1");
            for(int i=0;i<count;i++){
                double t=(reverse?-1:1)*2*Math.PI*i/count;
                float radius=concave && (i&1)==1?outer*431/730:outer;
                float x=(float)(Math.Cos(t)*radius),y=(float)(Math.Sin(t)*radius);
                xy[i]=new Vector2(x,y);
                float z=slope.x*x+slope.y*y;
                file.WriteLine("v "+x.ToString("R",inv)+" "+y.ToString("R",inv)+" "+z.ToString("R",inv));
            }
            file.Write("f");
            for(int i=0;i<count;i++)file.Write(" "+(reverse?i-count:i+1).ToString(inv)+"//1");
            file.WriteLine(reverse?" -"+count+"//1":" 1//1");
        }
        var b=new Batch();var glass=new Batch();
        var sw=System.Diagnostics.Stopwatch.StartNew();
        ModelImport.Load(input,b,glass,1,anchor,yaw);
        sw.Stop();
        Require(b.Triangles==count-2 && glass.Triangles==0,"large single face lost corners");
        Require(new HashSet<Vector3>(b.V).Count==count,"single-face boundary lost vertices");
        double cos=Mathf.Cos(yaw),sin=Mathf.Sin(yaw);
        // A normal to z = slope.x * x + slope.y * y after reflection and yaw.
        double nx=cos*slope.x-sin,ny=slope.y,nz=cos+sin*slope.x;
        double contour=0,filled=0;
        for(int i=0;i<count;i++){
            var a=xy[i];var p=xy[(i+1)%count];
            contour+=(double)a.x*p.y-(double)p.x*a.y;
        }
        for(int i=0;i<b.Triangles*3;i+=3){
            var a=b.V[b.Index(i)];var p=b.V[b.Index(i+1)];var q=b.V[b.Index(i+2)];
            // Measure orthogonally to the authored face after reflection and yaw.
            double ux=(double)p.x-a.x,uy=(double)p.y-a.y,uz=(double)p.z-a.z;
            double vx=(double)q.x-a.x,vy=(double)q.y-a.y,vz=(double)q.z-a.z;
            double area=(uy*vz-uz*vy)*nx+(uz*vx-ux*vz)*ny+(ux*vy-uy*vx)*nz;
            Require(reverse?area>0:area<0,"single-face winding");
            for(int j=i;j<i+3;j++){
                var n=b.Normals[b.Index(j)];
                double normal=n.x*nx+n.y*ny+n.z*nz;
                Require(Math.Abs(n.sqrMagnitude-1)<1e-5f && (reverse?normal>0:normal<0),"single-face unit normal");
            }
            filled+=area;
        }
        contour*=1+slope.sqrMagnitude;
        Require(Math.Abs(contour+filled)<1e-5*Math.Abs(contour),"large polygon area");
        int before=b.Triangles;
        File.AppendAllText(input,"f 1 2 "+(count+1)+"\n");
        try{
            ModelImport.Load(input,b,glass,1,anchor,yaw);
            Require(false,"accepted invalid last corner");
        }catch(InvalidDataException){}
        Require(b.Triangles==before && glass.Triangles==0,"failed load leaked geometry");
        Console.WriteLine("PASS one OBJ face with "+count+" corners, radius="+outer+", concave="+concave+", reversed="+reverse+
            ", offset X="+anchor.x+", yaw="+yaw+", "+before+" triangles, "+sw.ElapsedMilliseconds+" ms");
    }
    static void ContactMesh(LandmarkShell shell,int count,Vector3 target){
        var method=typeof(LandmarkShell).GetMethod("ContactGeometry",BindingFlags.Instance|BindingFlags.NonPublic);
        var vertices=new List<Vector3>();
        bool Collect(float range)=>(bool)method.Invoke(shell,new object[]{target,range,vertices});
        Require(!Collect(2000) && vertices.Count==3*count,"contact shell replaced by debris");
        var end=vertices[vertices.Count-1];
        Require(Collect(6) && vertices.Count>=3 && vertices.Count<3*count && vertices.Contains(end),"local contact window");
        Require(!Collect(2000) && vertices.Count==3*count,"reused contact buffer");
        Require(District.SolidSurface(new Lot{Shell=shell}).Triangles==count,"solid shell fallback");
    }
    static void PlacedCorners(string path){
        // The first corner becomes collinear with its neighbours in tile space.
        File.WriteAllText(path,"v 1 0 0\nv 1 .5 0\nv .999999 1 0\nv -1 1 0\nv -1 0 0\nf 2 3 4 5 1\n");
        var batch=new Batch();
        ModelImport.Load(path,batch,batch,1,new Vector3(32,1,-12),0);
        Require(batch.Triangles==3 && new HashSet<Vector3>(batch.V).Count==5,"straight boundary sample");
        foreach(var normal in batch.Normals)Require(normal.z<-.999f,"placed pentagon normal");
        // Subtraction from vertex 3 rounds one pair of long edges to equal
        // vectors and the other pair to parallel vectors.
        File.WriteAllText(path,"v 0 0 0\nv 0 .00001 0\nv 1000 1000 0\nv 500 500 0\nf 3 1 2\nf 3 2 4\n");
        ModelImport.Load(path,batch,batch,1,Vector3.zero,0);
        Require(batch.Triangles==5 && batch.Normals[9].z>.999f && batch.Normals[12].z<-.999f,"short edge normal");
        Console.WriteLine("PASS placed collinear boundary sample and near-coincident long edges");
    }
    static void EditorValidation(string path){
        var mtl=Path.ChangeExtension(path,".mtl");
        try{
            // A material library loaded after the faces can still change
            // their visibility. Hidden vertices must not affect the extent.
            const string corners="v 1 2 0\nv 3 2 0\nv 2 3 0\nv 10000 0 3\nvn 0 0 1\nvt 0 0\n";
            var model=corners+"usemtl windows\nf +1//1 2/1/1 -2/1\nusemtl wall\nf 1 2 3\nusemtl removed\nf 1 2 4\nmtllib "+Path.GetFileName(mtl)+"\n";
            File.WriteAllText(mtl,"newmtl windows\nd 0.55\nnewmtl wall\nd 1\nnewmtl removed\nTr 1\n");
            File.WriteAllText(path,model);
            ModelImport.Validate(path,1);
            var b=new Batch();
            b.Tri(Vector3.zero,Vector3.right,Vector3.up,0xabc123);
            ModelImport.Load(path,b,b,1,Vector3.zero,0);
            Require(b.Triangles==3 && b.Tint(0)==0xabc123 && b.V[3].x==-1,"append with shared glass");
            var glass=new Batch();
            ModelImport.Load(path,b,glass,1,Vector3.zero,0);
            Require(b.Triangles==4 && glass.Triangles==1,"late material selection");
            foreach(string invalid in new[]{"f 1 2 +","f 1//1/1 2 3","f 1 0 3","f 1 2 -5",
                "f 1 2 4294967297","f 1 2 1/2","f 1 2 1//+","f 1 2 4"}){
                File.WriteAllText(path,corners+invalid+"\n");
                try{ ModelImport.Validate(path,1);Require(false,"editor accepted "+invalid); }
                catch(InvalidDataException){}
                try{ ModelImport.Load(path,b,glass,1,Vector3.zero,0);Require(false,"batch accepted "+invalid); }
                catch(InvalidDataException){}
            }
            File.WriteAllText(path,"v 0 0 0\nv 3 2 0\nv 0 2 0\nv 1 0 0\nf 1 2 3\nusemtl removed\nf 1 2 3 4\nmtllib "+Path.GetFileName(mtl)+"\n");
            try{ ModelImport.Validate(path,1);Require(false,"preview accepted a crossing outline"); }
            catch(InvalidDataException){}
            try{ ModelImport.Load(path,b,glass,1,Vector3.zero,0);Require(false,"load accepted a hidden crossing outline"); }
            catch(InvalidDataException){}
            Require(b.Triangles==4 && glass.Triangles==1,"invalid import mutated destination");
            Console.WriteLine("PASS OBJ preview and import agree on late visibility, shared and separate targets, invalid indices and bounds");
        }finally{ File.Delete(mtl); }
    }
    public static void Run(){
        Survey();
        RepeatedBays();
        MixedContacts();
        SmallNormals();
        string home=Path.Combine(Path.GetTempPath(),"ReCivilGeometry-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(home);
        var mark=new Mark("DenseReview","Facade review",10,20,500,360);
        string input=Path.Combine(home,"facade.obj"),packed=Path.Combine(home,Batch.ModelName(mark));
        try{
            SingleFace(input,4096,false,false,1);
            // The three points of the first local ear round to x=33 after placement.
            SingleFace(input,4096,false,false,1,new Vector3(32,0,0));
            SingleFace(input,4096,false,true,1,new Vector3(520,130,-760),1.1f);
            SingleFace(input,4096,false,false,1,new Vector3(520,130,-760),.21f,new Vector2(-.4f,.7f));
            SingleFace(input,4096,false,false);
            SingleFace(input,8192,true,true);
            SingleFace(input,16384,true,true);
            PlacedCorners(input);
            EditorValidation(input);
            ProjectedModel(input,mark);
            const int across=480,high=360,pitch=across+1,faces=across*high*2;
            using(var file=new StreamWriter(input,false,new UTF8Encoding(false),65536)){
                file.WriteLine("vn 0 0 1");
                for(int row=0;row<=high;row++)for(int x=0;x<=across;x++)
                    file.WriteLine("v {0}.000000 {1}.000000 0.000000",x,row);
                for(int row=0;row<high;row++)for(int x=0;x<across;x++){
                    int a=row*pitch+x+1,b=a+pitch;
                    file.WriteLine("f {0}//1 {1}//1 {2}//1 {3}//1",a,a+1,b+1,b);
                }
            }
            ModelImport.Validate(input,1);
            var solid=new Batch();var glass=new Batch();
            ModelImport.Load(input,solid,glass,1,Vector3.zero,0);
            Require(solid.V.Capacity==solid.V.Count && glass.V.Capacity==0,"dense OBJ expanded destination capacity");
            Require(solid.Triangles==faces && solid.V.Count==3*faces && glass.Triangles==0,"OBJ face loss");
            var plan=new Batch.Transfer.Prepared(solid);
            Require(plan.Parts==8,"dense site page count or missing final span");
            var bytes=Batch.EncodeModel(mark,solid,glass);
            Require(bytes.Length>32*1024*1024 && new FileInfo(input).Length>12*1024*1024,"fixture length");
            File.WriteAllBytes(packed,bytes);
            var part=new District.Structure();
            Vector3 position=new Vector3(5,19,-21);
            Require(Batch.LoadModel(home,mark,position,part),"streamed packed load");
            int last=solid.V.Count-1;
            Require(part.Near.Triangles==faces && part.Near.Index(last)==last &&
                part.Near.V[last]==solid.V[last]+position,"final triangle mismatch");
            part.Far.Tri(Vector3.zero,Vector3.up,Vector3.right,0);
            var shell=new LandmarkShell(mark.Id,part.Near,part.Far,part.Glass);
            var target=position+new Vector3(across*.5f-.25f,high-.63f,0);
            Require(shell.Sweep(target+Vector3.forward,target-Vector3.forward,out float t) &&
                Math.Abs(t-.5f)<.001f,"upper wall contact");
            ContactMesh(shell,faces,target);
            var previous=part.Near;
            // An invalid count must be rejected before capacity allocation even
            // if the payload carries a matching checksum.
            using(var digest=SHA256.Create()){
                Buffer.BlockCopy(BitConverter.GetBytes(int.MaxValue),0,bytes,5+mark.Id.Length,4);
                int end=bytes.Length-32;
                Buffer.BlockCopy(digest.ComputeHash(bytes,0,end),0,bytes,end,32);
            }
            Require(!Batch.DecodeModel(bytes,mark,position,part) && previous==part.Near,"oversized declaration");
            using(var f=File.OpenWrite(packed)){f.Position=f.Length-1;f.WriteByte(0);f.WriteByte(1);}
            Require(!Batch.LoadModel(home,mark,position,part) && previous==part.Near,"corrupt streamed payload");
            Console.WriteLine("PASS dense OBJ and RCM import, "+faces+" triangles, "+solid.V.Count+
                " indices, "+bytes.Length+" bytes, last-bay sweep and corrupt stream checks");
        }finally{
            File.Delete(input);File.Delete(packed);Directory.Delete(home);
        }
    }
}
