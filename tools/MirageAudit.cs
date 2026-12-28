using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
using Grid=ReCivil.Grid;
namespace ReCivil {
    internal class Area {
        public Grid G;
        public Housing Housing;
        public int Landmarks;
        public HashSet<int> Destroyed=new HashSet<int>();
        public Area(District d) { G=d.G;Housing=d.Housing;Landmarks=d.Special;}
    }
    public static class Audit {
        static Material mat;
        static string root=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../.."));
        static Color32[] Render(double lat,double lon,float width,int mode,string tag="") {
            double la=lat*Grid.Rad,lo=lon*Grid.Rad;
            double x=Math.Cos(lo),y=Math.Sin(lo),c=Math.Cos(la),s=Math.Sin(la);
            float step=(float)(width/Grid.R);
            mat.SetVector("_BaseDir",new Vector3((float)(x*c),(float)s,(float)(y*c)));
            mat.SetVector("_Dx",step*new Vector3((float)-y,0,(float)x));
            mat.SetVector("_Dy",step*new Vector3((float)(-x*s),(float)c,(float)(-y*s)));
            mat.SetFloat("_EmissiveLightMode",mode);
            var rt=RenderTexture.GetTemporary(512,512,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear);
            Graphics.Blit(null,rt,mat,0);
            var tex=new Texture2D(512,512,TextureFormat.RGBA32,false,true);
            RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,512,512),0,0);tex.Apply();RenderTexture.active=null;
            if(tag!="")File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(),tag+".png"),tex.EncodeToPNG());
            var pixels=tex.GetPixels32();
            UnityEngine.Object.DestroyImmediate(tex);RenderTexture.ReleaseTemporary(rt);
            return pixels;
        }
        static void Assert(bool ok,string test){if(!ok)throw new Exception("coverage "+test);}
        static void Activate(MirageLights mask,List<Area> areas,double lat,double lon){
            for(int i=0;i<1000;i++){
                mask.Tick(areas,true,true,lat,lon);
                if(Shader.GetGlobalVector("_ReCivilCentre").w>.5f)return;
                System.Threading.Thread.Sleep(8);
            }
            throw new Exception("coverage activation");
        }
        static void RemoteFocus(){
            // Simulate a long-lens target near the date line, with a second
            // unrelated flight district still in the streaming list.
            var areas=new List<Area>();
            var polar=new Grid(Grid.N-1,880);
            foreach(var g in new[]{polar,new Grid(4824,6157)}){
                var zone=new District(g);
                float x=g.Size*.5f-3;
                var ring=new List<Vector2>{new Vector2(x-1,-1),new Vector2(x+1,-1),
                    new Vector2(x+1,1),new Vector2(x-1,1)};
                zone.Housing.Add(new List<List<Vector2>>{ring},ring[0],ring[2],0,4,0,4,0,0,0);
                areas.Add(new Area(zone));
            }
            foreach(var area in areas)using(var mask=new MirageLights()){
                var g=area.G;
                double lat=g.Lat,lon=g.Lon+(.5-3/g.Size)*360/Grid.N;
                Activate(mask,areas,lat,lon);
                var pixels=Render(lat,lon,1536,-1);
                int row=256*512+256;
                int near=pixels[row+162].r,edge=pixels[row+172].r,clear=pixels[row+183].r;
                Debug.Log("NightAudit "+g.Id+" remote tiny lot 487.5/517.5/550.5 m = "+near+"/"+edge+"/"+clear);
                Assert(near<=3 && edge>54 && edge<198 && clear>=251,"remote 500–530 m fade");
                var other=areas[area==areas[0]?1:0].G;
                Assert(Render(other.Lat,other.Lon,other.Size,-1).All(p=>p.r>251),"remote focus split");
            }
        }
        static void WideScene(){
            // Eleven equatorial tiles span 26.9 km. Include an additional
            // half-tile to exercise both outer edges of a 25 km view.
            var origin=new Grid(Grid.N/2,Grid.N/2);
            var areas=new List<Area>();
            foreach(int direction in new[]{-1,1}){
                var grid=new Grid(origin.X+11*direction,origin.Y);
                var d=new District(grid);
                float x=(grid.Size*.5f-2)*direction;
                var ring=new List<Vector2>{new Vector2(x-1,-1),new Vector2(x+1,-1),
                    new Vector2(x+1,1),new Vector2(x-1,1)};
                d.Housing.Add(new List<List<Vector2>>{ring},ring[0],ring[2],0,3,0,4,0,0,0);
                areas.Add(new Area(d));
            }
            using(var mask=new MirageLights()){
                var t=System.Diagnostics.Stopwatch.StartNew();
                Activate(mask,areas,origin.Lat,origin.Lon);
                Debug.Log("NightAudit 25 km view, both edges at 28.1 km, "+
                    Shader.GetGlobalTexture("_ReCivilCoverage").width+" px, "+t.ElapsedMilliseconds+" ms");
                foreach(var area in areas){
                    var g=area.G;
                    double lon=g.Lon+Math.Sign(g.X-origin.X)*(.5-2/g.Size)*360/Grid.N;
                    var pixels=Render(g.Lat,lon,1536,-1);
                    int centre=256*512+256;
                    Assert(pixels[centre].r<3 && pixels[centre+150].r<3 && pixels[centre-150].r<3,
                        "full range building and solid perimeter");
                    Assert(pixels[centre+200].r>251 && pixels[centre-200].r>251,"full range outer fade");
                }
                Assert(Render(origin.Lat,origin.Lon,512,-1).All(p=>p.r>251),"wide scene open centre");
            }
        }
        static void Test(string key) {
            string data=root+"/GameData/ReCivil/PluginData/";
            var l=Landmark.All.First(m=>m.Id==key);
            double lat=l.Lat,lon=l.Lon;
            int x=(int)Grid.TileX(lon),y=(int)Grid.TileY(lat);
            var a=new List<Area>();
            for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){
                var g=new Grid(x+i,y+j);
                var p=data+"Atlas/"+g.Id+".rcz";
                if(!File.Exists(p))continue;
                g.ReadLidar(data);
                var d=new District(g);
                d.Build(Map.Read(File.ReadAllBytes(p),g));a.Add(new Area(d));
            }
            var mask=new MirageLights();
            Activate(mask,a,lat,lon);
            var img=Render(lat,lon,9000,-1,key+"-map");
            var dark=img.Count(p=>p.r<3);
            var lit=img.Count(p=>p.r>251);
            var edge=img.Length-dark-lit;
            Debug.Log("NightAudit "+key+" districts="+a.Count+" lots="+a.Sum(t=>t.Housing.All.Count)+" dark="+dark+" soft="+edge+" retained="+lit);
            Assert(dark>3000 && edge>1000 && lit>3000,"landscape");
            Assert(img[256*512+256].r<4,"building");
            if(key=="JinMao")Assert(Render(31.24,121.488,60,-1).All(p=>p.r<4),"Huangpu near buildings in the 500 m zone");
            if(key=="ESB"){
                var bp=Render(40.75362,-73.98361,380,-1,"Bryant");
                Debug.Log("Bryant park centre "+bp[256*512+256]);
                Assert(bp[256*512+256].r<=3,"Bryant Park inset within expanded buffer");
            }
            Assert(Render(lat,lon,600,0).All(p=>p.r>251),"continuous emission");
            Assert(Render(lat,lon,600,1).All(p=>p.r>251),"dayside");
            Assert(Render(-lat,lon+180,600,-1).All(p=>p.r>251),"antipode");
            mask.Tick(a,false,true,lat,lon);
            Assert(Render(lat,lon,600,-1).All(p=>p.r>251),"unload");
            mask.Dispose();
        }
        public static void Run() {
            mat=new Material(Shader.Find("Hidden/CompareUrbanCoverage"));
            Assert(mat.shader.isSupported&&!ShaderUtil.ShaderHasError(mat.shader),"GPU");
            LightFootprintCheck.Run();
            RemoteFocus();
            WideScene();
            var path=Path.Combine(Directory.GetCurrentDirectory(),"candidate.unity3d");
            if(File.Exists(path)){
                var ab=AssetBundle.LoadFromFile(path);
                Assert(ab!=null,"Mirage bundle");
                var shaders=ab.LoadAllAssets<Shader>();
                foreach(var name in new[]{"Mirage/PQS","Mirage/Parallax","Mirage/Scaled"}){
                    var surface=shaders.Single(s=>s.name==name);
                    Assert(surface.isSupported,"unsupported "+name);
                }
                Debug.Log("NightAudit loaded "+shaders.Length+" Mirage shaders.");
                ab.Unload(true);
            }
            Test("ESB");Test("JinMao");
            Debug.Log("NightAudit PASS");
        }
    }
}
