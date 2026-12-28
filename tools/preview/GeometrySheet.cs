using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

class GeometrySheet {
    const int S=3,W=450*S,H=416*S;
    static float[] z=new float[W*H];
    static int[] rgb=new int[W*H];
    struct V {
        public double x,y,d;
        public int color;
        public V(double a,double b,double c,int col){x=a;y=b;d=c;color=col;}
    }
    static int Tint(int color,double gain){
        int r=Math.Min(255,(int)((color>>16&255)*gain));
        int g=Math.Min(255,(int)((color>>8&255)*gain));
        int b=Math.Min(255,(int)((color&255)*gain));
        return r<<16|g<<8|b;
    }
    static void Triangle(V a,V b,V c){
        double x=b.x-a.x,y=b.y-a.y,u=c.x-a.x,v=c.y-a.y;
        double det=x*v-y*u;
        if(Math.Abs(det)<.00001)return;
        double p=b.d-a.d,q=c.d-a.d;
        double nx=y*q-p*v,ny=p*u-x*q,nz=det;
        double norm=Math.Sqrt(nx*nx+ny*ny+nz*nz);
        double sun=(nx*-.47+ny*-.71+nz*.53)*Math.Sign(det)/norm;
        int shade=Tint(a.color,.58+.55*Math.Max(0,sun)+.035*Math.Abs(ny)/norm);
        int l=Math.Max(0,(int)Math.Min(a.x,Math.Min(b.x,c.x)));
        int r=Math.Min(W-1,(int)Math.Max(a.x,Math.Max(b.x,c.x)));
        int top=Math.Max(0,(int)Math.Min(a.y,Math.Min(b.y,c.y)));
        int bot=Math.Min(H-1,(int)Math.Max(a.y,Math.Max(b.y,c.y)));
        for(int j=top;j<=bot;j++)for(int i=l;i<=r;i++){
            double s=((i-a.x)*v-(j-a.y)*u)/det,t=(x*(j-a.y)-y*(i-a.x))/det;
            if(s<0||t<0||s+t>1)continue;
            float d=(float)(a.d+p*s+q*t);
            int idx=j*W+i;
            if(z[idx]>d)continue;
            z[idx]=d;rgb[idx]=shade;
        }
    }
    static int Draw(Graphics g,int x,int y,string id,double az,double el,double focus,double size,bool airport){
        for(int i=0;i<z.Length;i++){z[i]=float.MinValue;rgb[i]=0xdee6e6;}
        az*=Math.PI/180;el*=Math.PI/180;
        double a=Math.Sin(az),b=Math.Cos(az),e=Math.Sin(el),f=Math.Cos(el);
        int count;
        using(var reader=new BinaryReader(File.OpenRead(id+".bin"))){
            count=reader.ReadInt32();
            V[] tri=new V[3];
            double scale=H/size;
            for(int i=0;i<count;i++){
                for(int k=0;k<3;k++){
                    double px=reader.ReadSingle()-(airport?244:0),py=reader.ReadSingle()-focus,pz=reader.ReadSingle();
                    int color=reader.ReadInt32();
                    double range=px*a+pz*b;
                    tri[k]=new V(W*.5+(px*b-pz*a)*scale,H*.5+(range*e-py*f)*scale,(range*f+py*e)*scale,color);
                }
                Triangle(tri[0],tri[1],tri[2]);
            }
        }
        // Contact darkening from nearby depth discontinuities, in supersampled screen space.
        int[] offsets={1,-1,W,-W,W+1,W-1,-W-1,-W+1};
        for(int j=12;j<H-12;j++)for(int i=12;i<W-12;i++){
            int k=j*W+i;
            if(z[k]==float.MinValue)continue;
            double occlusion=0;
            foreach(int dir in offsets)for(int step=2;step<=10;step+=4){
                float delta=z[k+step*dir]-z[k];
                if(delta>step*.85&&delta<125)occlusion+=.017;
            }
            rgb[k]=Tint(rgb[k],1-occlusion);
        }
        using(Bitmap img=new Bitmap(W,H,PixelFormat.Format32bppRgb)){
            var data=img.LockBits(new Rectangle(0,0,W,H),ImageLockMode.WriteOnly,img.PixelFormat);
            Marshal.Copy(rgb,0,data.Scan0,rgb.Length);
            img.UnlockBits(data);
            g.DrawImage(img,x,y,W/S,H/S);
        }
        return count;
    }
    static void Label(Graphics g,string text,int x,int y,int size,string color,bool bold){
        using(var font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var brush=new SolidBrush(ColorTranslator.FromHtml("#"+color)))g.DrawString(text,font,brush,x,y);
    }
    static void View(Graphics g,int n,string id,string name,string note,double az,double elevation,double focus,double height){
        int x=36+n%4*466,y=123+n/4*512;
        Draw(g,x,y,id,az,elevation,focus,height,n>=4);
        Label(g,(n+1).ToString("00")+"   "+name,x-2,y+426,22,"132934",true);
        Label(g,note,x-1,y+458,17,"456069",false);
    }
    static void Main(){
        using(var img=new Bitmap(1920,1190))
        using(var g=Graphics.FromImage(img)){
            g.Clear(ColorTranslator.FromHtml("#F8F8F4"));
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            Label(g,"ReCivil",32,20,46,"132934",true);
            Label(g,"GEOMETRY CHECKS    /    LANDMARKS AND AIRPORTS",38,82,17,"186964",true);
            Label(g,"CPU rasterization     /     Near meshes     /     Vertex colors",1434,78,17,"456069",false);
            View(g,0,"Clock","Elizabeth Tower","London   /   Dial and masonry detail",10,4,63,21);
            View(g,1,"USCapitol","United States Capitol","Washington, DC   /   Rotunda and porticoes",117,18,36,256);
            View(g,2,"Pearl","Oriental Pearl Tower","Shanghai   /   Upper sphere and galleries",42,12,295,140);
            View(g,3,"Petronas","Petronas Twin Towers","Kuala Lumpur   /   Skybridge and facade",-27,13,173,126);
            View(g,4,"KDEN","Denver International","KDEN   /   Membrane peaks",-47,14,16,298);
            View(g,5,"ZBAD","Beijing Daxing","ZBAD   /   Copper roof and oculus",-68,48,15,305);
            View(g,6,"EGLL","London Heathrow","EGLL   /   Vault ribs and outriggers",-130,13,18,218);
            View(g,7,"OMDB","Dubai International","OMDB   /   Skylight and curved shell",-51,36,18,308);
            Label(g,"Original procedural models. Views use independent scales and do not show in-game lighting, textures or terrain.",35,1142,19,"456069",false);
            img.Save("ReCivil-Geometry.png",ImageFormat.Png);
            using(var small=new Bitmap(img,960,595))small.Save("proof.png",ImageFormat.Png);
        }
    }
}
