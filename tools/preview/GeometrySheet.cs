using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

class GeometrySheet {
#if MODEL_AUDIT
    const int S=2,W=174*S,H=158*S;
    internal static void Project(Graphics g,int x,int y,string id,double az,double el,double focus,double size,
                                 ReCivil.Batch m,ReCivil.Batch glass){
        for(int i=0;i<z.Length;i++){z[i]=float.MinValue;rgb[i]=0xe2e8e8;}
        az*=Math.PI/180;el*=Math.PI/180;
        double a=Math.Sin(az),b=Math.Cos(az),e=Math.Sin(el),f=Math.Cos(el),scale=H/size;
        var tri=new V[3];
        foreach(var part in new[]{m,glass}){
            for(int i=0;i<part.Triangles*3;i+=3){
                for(int k=0;k<3;k++){
                    int index=part.Index(i+k);
                    var p=part.V[index];
                    double py=p.y-focus,d=p.x*a+p.z*b;
                    tri[k]=new V(W*.5+(p.x*b-p.z*a)*scale,H*.5+(d*e-py*f)*scale,
                        (d*f+py*e)*scale,part.Tint(index));
                }
                Triangle(tri[0],tri[1],tri[2],part==glass);
            }
        }
        Blit(g,x,y);
    }
#else
    const int S=3,W=450*S,H=416*S;
#endif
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
    static void Triangle(V a,V b,V c,bool glass=false){
        double x=b.x-a.x,y=b.y-a.y,u=c.x-a.x,v=c.y-a.y;
        double det=x*v-y*u;
        // Glass.shader culls back faces. Screen y increases down the sheet
        // and depth increases toward the viewer, so visible glass has det < 0.
        if(Math.Abs(det)<.00001 || (glass && det>0))return;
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
                    double px=reader.ReadSingle()-(airport?244:(id=="Escape" || id=="Balcony")?-12:0),py=reader.ReadSingle()-focus,pz=reader.ReadSingle();
                    int color=reader.ReadInt32();
                    double range=px*a+pz*b;
                    tri[k]=new V(W*.5+(px*b-pz*a)*scale,H*.5+(range*e-py*f)*scale,(range*f+py*e)*scale,color);
                }
                Triangle(tri[0],tri[1],tri[2]);
            }
        }
        Blit(g,x,y);
        return count;
    }
    static void Blit(Graphics g,int x,int y){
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
    }
    static void Label(Graphics g,string text,int x,int y,int size,string color,bool bold){
        using(var font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var brush=new SolidBrush(ColorTranslator.FromHtml("#"+color)))g.DrawString(text,font,brush,x,y);
    }
    static void View(Graphics g,int n,string id,string name,string note,double az,double elevation,double focus,double height,bool? runway=null){
        int x=36+n%4*466,y=123+n/4*512;
        Draw(g,x,y,id,az,elevation,focus,height,runway??(n>=4));
        Label(g,(n+1).ToString("00")+"   "+name,x-2,y+426,22,"132934",true);
        Label(g,note,x-1,y+458,17,"456069",false);
    }
    static void City(Graphics g,int n,string id,string name,double az,double el,double size,double focus){
        int x=36+n%3*466,y=112+n/3*478;
        Draw(g,x,y,id,az,el,focus,size,false);
        Label(g,name,x-1,y+422,21,"132934",true);
    }
    static void Cities(){
        using(var img=new Bitmap(1454,3028))
        using(var g=Graphics.FromImage(img)){
            g.Clear(ColorTranslator.FromHtml("#F8F8F4"));
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            Label(g,"ReCivil   /   City collections",32,17,42,"132934",true);
            Label(g,"LONDON    /    PARIS    /    SINGAPORE    /    TOKYO    /    NEW YORK    /    SYDNEY",36,76,16,"186964",true);
            Label(g,"NEAR MESHES     /     1.3.2",1198,75,16,"186964",true);
            City(g,0,"Fenchurch20","20 Fenchurch Street",38,15,202,80);
            City(g,1,"Leadenhall122","122 Leadenhall Street",124,15,272,112);
            City(g,2,"LloydsLondon","Lloyd’s Building",-126,25,144,46);
            City(g,3,"Orsay","Musée d’Orsay",53,26,193,14);
            City(g,4,"NotreDameParis","Notre-Dame de Paris",-30,21,172,38);
            City(g,5,"PantheonParis","Panthéon",-47,22,150,32);
            City(g,6,"ArtScience","ArtScience Museum",25,23,111,25);
            City(g,7,"SingaporeFlyer","Singapore Flyer",-36,10,197,78);
            City(g,8,"SupertreeGrove","Supertree Grove",24,34,170,19);
            City(g,9,"TokyoMetroGov","Tokyo Metropolitan Government",54,19,298,118);
            City(g,10,"Sensoji","Sensō-ji main hall",155,20,71,12);
            City(g,11,"ShinjukuPark","Shinjuku Park Tower",49,16,293,111);
            City(g,12,"Seagram","Seagram Building",-28,14,197,76);
            City(g,13,"GraceNY","W. R. Grace Building",6,16,235,89);
            City(g,14,"Madison550","550 Madison Avenue",150,16,238,95);
            City(g,15,"QVBSydney","Queen Victoria Building",64,21,207,19);
            City(g,16,"SydneyTower","Sydney Tower",25,15,356,152);
            City(g,17,"SydneyHall","Sydney Town Hall",60,20,119,21);
            Label(g,"CPU rendering with vertex colors. Scales vary by site. Terrain, materials and in-game lighting are omitted.",35,2980,18,"456069",false);
            img.Save("ReCivil-Cities.png",ImageFormat.Png);
            using(var small=new Bitmap(img,727,1514))small.Save("cities-proof.png",ImageFormat.Png);
        }
    }
    static void Collection(){
        using(var img=new Bitmap(1920,2108))
        using(var g=Graphics.FromImage(img)){
            g.Clear(ColorTranslator.FromHtml("#F8F8F4"));
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            Label(g,"ReCivil   /   Wildlife, airfields and structural damage",32,17,40,"132934",true);
            Label(g,"CPU RENDERING    /    VERTEX COLORS    /    INDEPENDENT SCALES",36,77,16,"186964",true);
            Label(g,"MESH REVIEW    /    1.3.3",1654,76,16,"186964",true);
            string[] ids={"Bison","Moose","Oryx","Zebra","KLAX","ZBAA","VHHH","RKSI","LTFM","EDDF","KJFK","WSSS",
                          "Ruin0","Ruin20","Ruin40","Ruin160"};
            string[] names={"American bison","Moose","Gemsbok","Zebra","Los Angeles   /   KLAX","Beijing Capital   /   ZBAA",
                "Hong Kong   /   VHHH","Incheon   /   RKSI","Istanbul   /   LTFM","Frankfurt   /   EDDF","New York   /   KJFK",
                "Singapore   /   WSSS","Structure   /   0 s","Panel release   /   1 s","Slab failure   /   2 s","Debris   /   8 s"};
            double[] size={2.36,2.95,2.94,2.26,316,365,346,360,348,354,364,342,52,52,52,52};
            double[] az={59,49,55,66,-51,-54,-57,-50,-45,-49,-69,-48,-152,-152,-152,-152};
            for(int i=0;i<16;i++){
                int x=36+i%4*466,y=118+i/4*482;
                bool airport=i>=4 && i<12;
                Draw(g,x,y,ids[i],az[i],airport?28:i<4?8:27,i<4?(i==1 || i==2?1.12:.9):airport?18:10,size[i],airport);
                Label(g,names[i],x-2,y+425,22,"132934",true);
            }
            Label(g,"The bottom row shows one synthetic building test. Terrain, shader effects, airborne dust and smoke are omitted.",35,2054,18,"456069",false);
            img.Save("ReCivil-Fieldwork.png",ImageFormat.Png);
            using(var small=new Bitmap(img,960,1054))small.Save("field-proof.png",ImageFormat.Png);
        }
    }
    static void Details(){
        using(var img=new Bitmap(1920,1190))
        using(var g=Graphics.FromImage(img)){
            g.Clear(ColorTranslator.FromHtml("#F8F8F4"));
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            Label(g,"ReCivil   /   Close approaches",32,17,40,"132934",true);
            Label(g,"PARIS    /    RESIDENTIAL STREETS    /    APRON    /    GRASSLAND",36,77,16,"186964",true);
            Label(g,"MESH REVIEW    /    1.3.5",1654,76,16,"186964",true);
            View(g,0,"NotreDameParis","Notre-Dame de Paris","Paris   /   Nave, towers and flying buttresses",-30,21,38,172,false);
            View(g,1,"PantheonParis","Pantheon","Paris   /   Drum, portico and transept",-47,22,32,150,false);
            View(g,2,"Escape","Fire escape","Manhattan   /   Sample residential parcel",-68,9,12,22,false);
            View(g,3,"Balcony","Balconies and awnings","Residential parcel   /   Street elevation",-114,10,12,22,false);
            View(g,4,"Jet","Twin-engine airliner","Stand detail   /   Boarding position",37,24,5,48,false);
            View(g,5,"KJFK","New York   /   KJFK","Near terminal   /   Gate arrangement",-69,28,16,420,true);
            View(g,6,"Zebra","Zebra","Coat pattern   /   Raised mane",66,8,.9,2.26,false);
            View(g,7,"Oryx","Gemsbok","Ridged horns   /   Flank markings",55,8,1.12,2.94,false);
            Label(g,"CPU rendering of near meshes at independent scales. Vertex colors only. Terrain, materials and in-game lighting are omitted.",35,1142,19,"456069",false);
            img.Save("ReCivil-Details.png",ImageFormat.Png);
            using(var small=new Bitmap(img,960,595))small.Save("details-proof.png",ImageFormat.Png);
        }
    }
    static void Atlas(){
        using(var img=new Bitmap(1920,1626))
        using(var g=Graphics.FromImage(img)){
            g.Clear(ColorTranslator.FromHtml("#F8F8F4"));
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            Label(g,"ReCivil   /   Skylines and canopies",32,17,40,"132934",true);
            Label(g,"LANDMARKS    /    TERMINAL ROOFS    /    REGIONAL TREES",36,77,16,"186964",true);
            Label(g,"MESH REVIEW    /    1.3.8",1654,76,16,"186964",true);
            string[] ids={"101","Needle","Sands","Tree29","LEMD","OTHH","VTBS","KIAD",
                          "Tree25","Tree26","Tree27","Tree28"};
            string[] names={"Taipei 101","Space Needle","Marina Bay Sands","Mangrove",
                "Madrid   /   LEMD","Doha   /   OTHH","Bangkok   /   VTBS","Washington   /   KIAD",
                "Weeping willow","Eucalyptus","Japanese maple","Western red cedar"};
            double[] size={573,209,365,13,398,400,398,401,15,16.7,14.5,17.7};
            double[] az={-37,55,-50,24,-58,-63,-62,-65,24,127,48,59};
            double[] focus={250,92,105,5,17,17,17,17,5.4,6.5,5.05,6.85};
            for(int i=0;i<12;i++){
                int x=36+i%4*466,y=118+i/4*482;
                bool airport=i>=4 && i<8;
                Draw(g,x,y,ids[i],az[i],airport?23:i==2?18:8,focus[i],size[i],airport);
                Label(g,names[i],x-2,y+425,22,"132934",true);
            }
            Label(g,"CPU mesh inspection. Vertex colors only. Leaves use opaque geometry here. Scales vary by subject.",35,1570,18,"456069",false);
            img.Save("ReCivil-Canopies.png",ImageFormat.Png);
            using(var small=new Bitmap(img,960,813))small.Save("canopies-proof.png",ImageFormat.Png);
        }
    }
    static void Main(){
        Atlas();
        Details();
        Collection();
        Cities();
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
