// Render the actual batches twice. The first depth buffer acts as a sun shadow
// map. No materials, backdrop images, engine effects or extra detail are added.
using System;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ReCivil;
using UnityEngine;
using G=System.Drawing;

static class SiteReview {
    static bool clay;
    struct Point {
        public double x,y,z;
        public Point(double u,double v,double d){x=u;y=v;z=d;}
    }
    sealed class Camera {
        readonly double a,b,c,s,tx,ty;
        public readonly double Scale;
        public readonly int W,H;
        public readonly float[] Depth;
        public readonly int[] Color;
        public readonly byte[] Direct;
        public Camera(Batch[] parts,int w,int h,double az,double el,bool sun,Vector3? focus=null,double span=0){
            a=Math.Sin(az*Math.PI/180);b=Math.Cos(az*Math.PI/180);
            c=Math.Cos(el*Math.PI/180);s=Math.Sin(el*Math.PI/180);
            W=w;H=h;
            double minX=1e8,maxX=-1e8,minY=1e8,maxY=-1e8;
            foreach(var part in parts)foreach(var v in part.V){
                var p=Project(v);
                minX=Math.Min(p.x,minX);maxX=Math.Max(p.x,maxX);
                minY=Math.Min(p.y,minY);maxY=Math.Max(p.y,maxY);
            }
            if(focus.HasValue && span>0){
                var p=Project(focus.Value);
                Scale=W/span;tx=W*.5-p.x*Scale;ty=H*.5-p.y*Scale;
            }else{
                Scale=Math.Min(W/(maxX-minX),H/(maxY-minY))*(sun?.98:.918);
                tx=(W-(maxX+minX)*Scale)*.5;
                ty=(H-(maxY+minY)*Scale)*.5;
            }
            Depth=new float[W*H];
            for(int i=0;i<Depth.Length;i++) Depth[i]=float.MinValue;
            if(!sun){Color=new int[W*H];Direct=new byte[W*H];}
        }
        Point Project(Vector3 v){
            double d=v.x*a+v.z*b;
            return new Point(v.z*a-v.x*b,d*s-v.y*c,d*c+v.y*s);
        }
        public void Draw(Batch part,bool glass,Camera sun){
            if(glass && !clay && sun==null)return;
            // Composite only the closest pane over the solid model. Repeated
            // layers and shared triangle edges must not accumulate opacity.
            bool glaze=glass && !clay;
            var background=glaze?(int[])Color.Clone():null;
            var irradiance=glaze?(byte[])Direct.Clone():null;
            var solid=glaze?(float[])Depth.Clone():null;
            var positions=new Point[part.V.Count];
            for(int i=0;i<positions.Length;i++){
                var q=Project(part.V[i]);
                positions[i]=new Point(tx+q.x*Scale,ty+q.y*Scale,q.z);
            }
            for(int k=0;k<part.Triangles*3;k+=3){
                int first=part.Index(k);
                var p=positions[first];var q=positions[part.Index(k+1)];var r=positions[part.Index(k+2)];
                double x=q.x-p.x,y=q.y-p.y,u=r.x-p.x,v=r.y-p.y,det=x*v-y*u;
                if(Math.Abs(det)<1e-7 || glass && det<0)continue;
                int l=Math.Max(0,(int)Math.Min(p.x,Math.Min(q.x,r.x)));
                int right=Math.Min(W-1,(int)Math.Max(p.x,Math.Max(q.x,r.x)));
                int top=Math.Max(0,(int)Math.Min(p.y,Math.Min(q.y,r.y)));
                int bottom=Math.Min(H-1,(int)Math.Max(p.y,Math.Max(q.y,r.y)));
                int tint=0; byte light=0;
                if(sun!=null){
                    int second=part.Index(k+1),third=part.Index(k+2);
                    var n=Vector3.Cross(part.V[second]-part.V[first],part.V[third]-part.V[first]);
                    double len=Math.Sqrt(n.sqrMagnitude);
                    double gain=(det>0?1:-1)/Math.Max(1e-12,len);
                    var normal=sun.Project(n);
                    light=(byte)Math.Min(255,Math.Max(0,normal.z*gain*255));
                    tint=Tint(clay?0xd4c6b0:part.Tint(first),.90+.14*n.y*gain);
                }
                for(int j=top;j<=bottom;j++)for(int i=l;i<=right;i++){
                    double m=((i-p.x)*v-(j-p.y)*u)/det,n=(x*(j-p.y)-y*(i-p.x))/det;
                    if(m<0||n<0||m+n>1)continue;
                    float depth=(float)(p.z+m*(q.z-p.z)+n*(r.z-p.z));
                    int idx=j*W+i;
                    if(Depth[idx]>depth)continue;
                    Depth[idx]=depth;
                    if(glaze && solid[idx]>float.MinValue){
                        int under=background[idx];
                        int red=((under>>16&255)*57+(tint>>16&255)*43)/100;
                        int green=((under>>8&255)*57+(tint>>8&255)*43)/100;
                        int blue=((under&255)*57+(tint&255)*43)/100;
                        Color[idx]=(red<<16)|(green<<8)|blue;
                        Direct[idx]=(byte)((irradiance[idx]*57+light*43)/100);
                    }else if(sun!=null){Color[idx]=tint;Direct[idx]=light;}
                }
            }
        }
        double Visibility(int i,int j,float depth,Camera sun,double light){
            double horizontal=(tx-i)/Scale,vertical=(j-ty)/Scale;
            double d=vertical*s+depth*c;
            var target=sun.Project(new Vector3((float)(horizontal*b+d*a),
                (float)(depth*s-vertical*c),(float)(d*b-horizontal*a)));
            int x=(int)Math.Round(sun.tx+target.x*sun.Scale);
            int y=(int)Math.Round(sun.ty+target.y*sun.Scale);
            if(x<1||y<1||x+1>=sun.W||y+1>=sun.H)return 1;
            int lit=0;
            double bias=(1+1.45/Math.Max(.22,light))/sun.Scale;
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                if(sun.Depth[(y+dy)*sun.W+x+dx]<=target.z+bias)lit++;
            return lit/9.0;
        }
        static int Tint(int color,double factor){
            int r=Math.Min(255,(int)((color>>16&255)*factor));
            int g=Math.Min(255,(int)((color>>8&255)*factor));
            int b=Math.Min(255,(int)((color&255)*factor));
            return r<<16|g<<8|b;
        }
        public void Resolve(Camera sun){
            int[] offsets={1,W,-1,-W,W+1,-W+1,W-1,-W-1};
            for(int j=0;j<H;j++)for(int i=0;i<W;i++){
                int k=j*W+i;
                if(Depth[k]==float.MinValue){
                    int v=211+25*j/H;
                    Color[k]=(v-12)<<16|(v-2)<<8|(v+4);
                    continue;
                }
                double ambient=.67,light=Direct[k]/255.0;
                foreach(int dir in offsets)for(int step=3;step<=15;step+=6){
                    int next=k+step*dir;
                    if(next<0||next>=Depth.Length || Math.Abs(next%W-i)>step)continue;
                    double diff=(Depth[next]-Depth[k])*Scale;
                    if(diff>step*.86&&diff<115)ambient-=.007;
                }
                Color[k]=Tint(Color[k],ambient+(light>0?.58*light*Visibility(i,j,Depth[k],sun,light):0));
            }
        }
        public void Copy(G.Graphics g,int x,int y,int width,int height){
            using(var image=new G.Bitmap(W,H,PixelFormat.Format32bppRgb)){
                var data=image.LockBits(new G.Rectangle(0,0,W,H),ImageLockMode.WriteOnly,image.PixelFormat);
                Marshal.Copy(Color,0,data.Scan0,Color.Length);
                image.UnlockBits(data);
                g.DrawImage(image,x,y,width,height);
            }
        }
    }

    static int Main(string[] args){
        AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{
            var dll=Path.Combine(args[0],new AssemblyName(e.Name).Name+".dll");
            return File.Exists(dll)?Assembly.LoadFrom(dll):null;
        };
        try {
            clay=args.Contains("-clay");
            foreach(string id in args.Skip(1).Where(arg=>arg!="-clay")) Sheet(id);
            return 0;
        } catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static void Caption(G.Graphics g,string text,int x,int y,int size,bool bold){
        using(var font=new G.Font("Segoe UI",size,bold?G.FontStyle.Bold:G.FontStyle.Regular,G.GraphicsUnit.Pixel))
            g.DrawString(text,font,G.Brushes.DarkSlateGray,x,y);
    }
    static void View(G.Graphics g,int x,int y,int w,int h,double az,double el,Batch[] parts,Camera sun,Vector3? focus=null,double span=0){
        var cam=new Camera(parts,2*w,2*h,az,el,false,focus,span);
        cam.Draw(parts[0],false,sun);
        cam.Draw(parts[1],true,sun);
        cam.Resolve(sun);
        cam.Copy(g,x,y,w,h);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Sheet(string id){
        var mark=Landmark.All.First(l=>l.Id==id);
        var near=new Batch();var far=new Batch();var glass=new Batch();
        new Landmark(near,Vector3.zero,mark,false,glass).Build();
        new Landmark(far,Vector3.zero,mark,true).Build();
        var parts=new[]{near,glass};
        var proxy=new[]{far,new Batch()};
        double az=id=="SHOneITC"?218:id=="SHTwoITC"?48:id=="Yasukuni"?62:id=="Potala"?166:id=="Prambanan"?116:id=="Kukulkan"?-12:160;
        double el=id=="SHOneITC"?12:id=="SHTwoITC"?11:id=="Potala"?14:id=="Kukulkan"?18:23;
        double sunAz=az+52;
        var sun=new Camera(parts,3000,3000,sunAz,43,true);
        sun.Draw(near,false,null);
        sun.Draw(glass,true,null);
        var distantSun=new Camera(proxy,1200,1200,sunAz,43,true);
        distantSun.Draw(far,false,null);
        using(var image=new G.Bitmap(1600,1472))
        using(var g=G.Graphics.FromImage(image)){
            g.Clear(G.Color.FromArgb(248,247,242));
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode=G.Drawing2D.InterpolationMode.HighQualityBicubic;
            Caption(g,mark.Name,30,17,36,true);
            Caption(g,"ReCivil    /    Architecture    /    CPU mesh study",1060,31,19,false);
            Caption(g,"Near geometry     "+(near.Triangles+glass.Triangles).ToString("N0")+
                " triangles      ·      Fixed sun and "+(clay?"uniform clay":"vertex colours with approximate glass")+"      ·      Terrain and game shaders excluded",34,71,18,false);
            View(g,32,114,1536,782,az,el,parts,sun);
            View(g,32,920,756,469,az+141,40,parts,sun);
            View(g,812,920,756,469,az,el,proxy,distantSun);
            Caption(g,"Reverse elevation and roof plan",32,1406,22,true);
            Caption(g,"Distant mesh     "+far.Triangles.ToString("N0")+" triangles",812,1406,22,true);
            image.Save(id+(clay?"-clay":"")+".png",ImageFormat.Png);
        }
        if(id=="SHOneITC" || id=="SHTwoITC"){
            bool one=id=="SHOneITC";
            var local=one?new Vector3(-13.5f,8.6f,41):new Vector3(18,7.7f,16.5f);
            double angle=mark.Angle;
            var focus=new Vector3((float)(local.x*Math.Cos(angle)-local.z*Math.Sin(angle)),local.y,
                                  (float)(local.z*Math.Cos(angle)+local.x*Math.Sin(angle)));
            using(var plate=new G.Bitmap(1600,1040))
            using(var g=G.Graphics.FromImage(plate)){
                g.Clear(G.Color.FromArgb(248,247,242));
                g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                g.InterpolationMode=G.Drawing2D.InterpolationMode.HighQualityBicubic;
                Caption(g,mark.Name+"    /    "+(one?"Huashan Road":"Gongcheng Road"),29,16,33,true);
                Caption(g,"Entrance study     ·     34 m field width     ·     CPU geometry and "+(clay?"clay":"vertex colours with approximate glass")+
                    "     ·     Landscaping and terrain excluded",32,66,18,false);
                View(g,32,108,1536,900,one?239:70,5,parts,sun,focus,34);
                plate.Save(id+"-entrance"+(clay?"-clay":"")+".png",ImageFormat.Png);
            }
        }
        Console.WriteLine("Rendered "+id);
    }
}
