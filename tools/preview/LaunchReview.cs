using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Imaging;

namespace ReCivil {
    // Render the same controller and labels as IMGUI, without starting a game scene.
    sealed class Review : ILaunchCanvas {
        Graphics g;
        static Color Ink(int rgb){return Color.FromArgb(255,(rgb>>16)&255,(rgb>>8)&255,rgb&255);}
        public void Fill(int x,int y,int w,int h,int rgb){
            using(var b=new SolidBrush(Ink(rgb)))g.FillRectangle(b,x,y,w,h);
        }
        void Print(int x,int y,int w,int h,string label,int rgb,int size,bool bold,bool mid){
            using(var b=new SolidBrush(Ink(rgb)))
            using(var f=new Font(Texts.Language=="zh-cn"?"Microsoft YaHei UI":"Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
            using(var format=new StringFormat()){
                format.Alignment=mid?StringAlignment.Center:StringAlignment.Near;
                format.LineAlignment=StringAlignment.Center;
                if(h<=40)format.FormatFlags=StringFormatFlags.NoWrap;
                format.Trimming=StringTrimming.EllipsisCharacter;
                g.DrawString(label,f,b,new RectangleF(x,y,w,h),format);
            }
        }
        public void Label(int x,int y,int w,int h,string text,int colour,int size,bool bold=false){
            Print(x,y,w,h,text,colour,size,bold,false);
        }
        public bool Button(int x,int y,int w,int h,string text,int background,int colour){
            Fill(x,y,w,h,background);
            if(text.Length>0)Print(x+2,y,w-4,h,text,colour,text.Length==1?19:13,true,true);
            return false;
        }
        public string Input(int x,int y,int w,string key,string value,string hint){
            Fill(x,y,w,32,0x40556a);Fill(x+1,y+1,w-2,30,0x101a25);
            Label(x+10,y,w-20,32,value.Length==0?hint:value,value.Length==0?0x98adbf:0xffffff,14);return value;
        }
        // The outer shell is a scaled layout study. The launch columns below
        // still use the production controller. No stock textures are sampled.
        void WindowStudy(LaunchDesk desk,int page,bool languages,bool cape=false){
            var route=new PanelRoute();route.Open(page);
            if(languages){route.ToggleLanguages();route.Layout(out _);}
            int w=route.Width,h=route.Height;
            using(var image=new Bitmap(w*2,h*2))
            using(g=Graphics.FromImage(image)){
                g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                g.ScaleTransform(2,2);
                Fill(0,0,w,h,0x13171c);Fill(2,2,w-4,h-4,0x292e34);Fill(2,2,w-4,23,0x3c434b);
                Print(36,1,w-72,23,"ReCivil   /   Sol Earth   ·   Alt + Y",0xeff1f2,13,true,true);
                Button(w-33,2,28,20,"×",0x525963,0xfefefe);
                string locale=Texts.Labels[Array.IndexOf(Texts.Codes,Texts.Language)];
                Label(13,28,w-155,26,"Sol Earth     9"+Texts.T(" tiles    ")+"0"+Texts.T(" loading    ")+"418"+Texts.T(" buildings"),0xe3e7ea,13);
                Button(w-131,29,119,24,(languages?"‹  ":"")+locale,0x474e57,0xffffff);
                if(languages){
                    Button(12,61,w-24,25,"KSP   ·   Auto",0x424850,0xffffff);
                    for(int i=0;i<Texts.Labels.Length;i++)
                        Button(12+i%2*298,94+i/2*41,296,39,Texts.Labels[i],Texts.Codes[i]==Texts.Language?0x20252a:0x454d55,0xffffff);
                }else{
                    string[] tabs={"City","Nature","Cache","Sites","launch.imagery","Site editor","browse.title","launch.title"};
                    int col=(w-24)/4;
                    for(int i=0;i<tabs.Length;i++){
                        int x=12+i%4*col,y=59+i/4*30;
                        Button(x,y,col-2,28,Texts.T(tabs[i]),i==page?0x15191d:0x4a5057,0xf5f8fa);
                    }
                    if(page==7){
                        var state=g.Save();g.TranslateTransform(14,124);desk.Draw(this);g.Restore(state);
                    }else if(page==5){
                        Fill(12,124,w-24,h-193,0x22272d);
                        Label(21,132,w-42,26,Texts.T("site.validating"),0xe3e7ea,14);
                        Label(21,160,w-42,26,Texts.T("Site")+" 1",0xe3e7ea,14);
                        Button(20,192,w-40,29,Texts.T("Cancel"),0x454d55,0xf6f7fa);
                    }else{
                        Fill(12,124,w-24,h-193,0x22272d);Fill(w-26,126,12,h-197,0x15191e);Fill(w-25,128,10,122,0x606870);
                        var scissor=g.Save();
                        g.SetClip(new Rectangle(13,125,w-45,h-195));
                        int y=127;
                        void Row(string key,bool check,bool on=false){
                            if(check){
                                Fill(21,y+6,14,14,0x0e1317);Fill(22,y+7,12,12,0x444e56);
                                if(on)Print(19,y+1,19,22,"✓",0xe0f6c5,16,true,true);
                            }
                            Label(check?42:21,y,w-83,25,Texts.T(key),check?0xf1f3f6:0xd6dbe0,13);
                            y+=25;
                        }
                        Row("air.scenery",true,true);Row("air.contact",true,true);Row("air.taxi",true);
                        if(cape){
                            y+=5;
                            Row("cape.access",false);
                            foreach(var id in new[]{"KSC39A","CCS41"}){
                                Label(21,y,231,26,Texts.Name(id,id),0xf1f3f6,13);
                                Button(254,y,w-294,25,Texts.T(id=="KSC39A"?"cape.stow":"cape.extend"),0x454d55,0xf6f7fa);
                                y+=29;
                            }
                            y+=4;
                        }
                        Row("star.title",false);Row("star.offline",false);y+=5;
                        Row("geo.parks",true,true);
                        int index=0;
                        foreach(string place in new[]{"geo.ElCapitan","geo.YellowstoneRim","geo.GrandPrismatic","geo.OldFaithful","geo.Everest"}){
                            int row=index/2,x=20+index%2*278;
                            Button(x,y+row*27,index==4?554:276,25,Texts.T(place),0x454d55,0xf6f7fa);index++;
                        }
                        y+=83;Row("geo.ash",true,true);Row("geo.preview",true);
                        g.Restore(scissor);
                    }
                    Label(14,h-64,w-24,24,"OpenFreeMap · © OpenMapTiles · © OpenStreetMap contributors",0xc3ccd3,12);
                    Label(16,h-36,188,27,"☑   "+Texts.T("Toolbar button"),0xf5f5f5,13);
                    Button(w-401,h-36,190,27,Texts.T("Realign terrain"),0x474e56,0xffffff);
                    Button(w-204,h-36,191,27,Texts.T("Save & close"),0x474e56,0xffffff);
                }
                image.Save(".work/review/ui-window-"+(languages?"language":page==7?"launch":page==5?"model":cape?"cape":"nature")+"-"+Texts.Language+".png",ImageFormat.Png);
            }
        }
        void SaveDestinations(LaunchDirectory air,LaunchDesk desk,string lang,string root){
            var index=new DestinationIndex(air,PlaceBook.Read());
            var browser=new DestinationBrowser();
            browser.Source(index);
            void Frame(string id,DestinationCategory category,string query,int w=842,bool flight=true){
                browser.Select(category);
                browser.Search(query);
                int h=w<775?616:470;
                using(var image=new Bitmap(w*2,h*2))
                using(g=Graphics.FromImage(image)){
                    g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                    g.ScaleTransform(2,2);
                    browser.Draw(this,desk,flight,101.28*86400,w);
                    image.Save(Path.Combine(root,"ui-browse-"+id+"-"+lang+".png"),ImageFormat.Png);
                }
            }
            bool zh=lang=="zh-cn";
            Frame("all",DestinationCategory.All,"");
            Frame("building",DestinationCategory.Buildings,zh?"中国尊":"Milan Cathedral");
            Frame("city",DestinationCategory.Cities,zh?"上海":"Barcelona");
            Frame("migration",DestinationCategory.Migration,"");
            Frame("mountain",DestinationCategory.Nature,zh?"珠峰":"Everest");
            Frame("airport",DestinationCategory.Airports,"SFO");
            Frame("pad",DestinationCategory.Pads,zh?"西昌":"Kennedy");
            desk.Issue=id=>"launch.slope";
            var blocked=browser.Selection.LaunchCode;
            desk.Pads.Enabled.Add(blocked);
            Frame("slope",DestinationCategory.Pads,zh?"西昌":"Kennedy");
            desk.Pads.Enabled.Remove(blocked);desk.Issue=null;
            Frame("compact",DestinationCategory.All,zh?"上海":"London",548);
            Frame("editor",DestinationCategory.All,zh?"北京大兴":"Heathrow",842,false);
            Frame("empty",DestinationCategory.Airports,"ZZ999",842,false);
            Frame("editor-small",DestinationCategory.Airports,"SFO",510,false);
        }

        static void Main(string[] args){
            if(args.Length==2){
                AppDomain.CurrentDomain.AssemblyResolve+=(sender,eventArgs)=>{
                    string name=new System.Reflection.AssemblyName(eventArgs.Name).Name;
                    string path=name=="0Harmony"?args[1]:Path.Combine(args[0],name+".dll");
                    return File.Exists(path)?System.Reflection.Assembly.LoadFrom(path):null;
                };
                Console.WriteLine("Using production destination data.");
            }else Console.WriteLine("Using the launch test fixtures. Landmark counts are approximate.");
            Run();
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void Run(){
            Directory.CreateDirectory(".work/review");
            string root="GameData/ReCivil/PluginData";
            var air=new LaunchDirectory(Runway.Read(Path.Combine(root,"airports.tsv")),Path.Combine(root,"airport-names.tsv"));
            foreach(var lang in new[]{"zh-cn","en-us"}){
                Texts.Load(root,lang);
                var desk=new LaunchDesk(air,new LaunchDirectory(RocketPad.All),new HashSet<string>(),new HashSet<string>(),new HashSet<string>(),new HashSet<string>());
                var view=new Review();
                view.SaveDestinations(air,desk,lang,".work/review");
                view.Save(desk,"default-"+lang);
                view.WindowStudy(desk,1,false);
                view.WindowStudy(desk,1,false,true);
                view.WindowStudy(desk,1,true);
                view.WindowStudy(desk,5,false);
                view.WindowStudy(desk,7,false);
                desk.Airports.Search(lang=="zh-cn"?"上海":"London",desk.Favorites);
                desk.Pads.Search(lang=="zh-cn"?"文昌":"Kennedy",desk.Favorites);
                desk.Toggle(desk.Airports,desk.Airports.Matches[0]);
                desk.Toggle(desk.Pads,desk.Pads.Matches[0]);
                desk.Favorites.Add(desk.Airports.Matches[0].Id);
                desk.PadFavorites.Add(desk.Pads.Matches[0].Id);
                view.Save(desk,"search-"+lang);
                desk.Issue=id=>id==desk.Detail.Id?"launch.slope":"launch.unsafe";
                view.Save(desk,"warning-"+lang);
                desk.Issue=null;
                desk.Pads.OnlyStars=desk.Airports.OnlyStars=true;
                desk.Pads.Search("",desk.PadFavorites);desk.Airports.Search("",desk.Favorites);
                view.Save(desk,"favorites-"+lang);
            }
        }
        void Save(LaunchDesk desk,string name){
            using(var image=new Bitmap(LaunchDesk.Width*2,LaunchDesk.Height*2))
            using(g=Graphics.FromImage(image)){
                g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                g.ScaleTransform(2,2);desk.Draw(this);
                image.Save(".work/review/ui-"+name+".png",ImageFormat.Png);
            }
        }
    }
}
