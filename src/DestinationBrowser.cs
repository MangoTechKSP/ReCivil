using System;
using System.Collections.Generic;
using System.Globalization;

namespace ReCivil {
    // The two hosts supply the same canvas. Only a host with an active flight
    // may accept a coordinate draft. Nothing here can queue a vessel move.
    internal sealed class DestinationBrowser {
        internal const int Width=842, Height=470, PageSize=7;
        internal const string Field="ReCivil.DestinationQuery";
        const int Ink=0xf1f5f9, Muted=0xa7bdcd, Background=0x101c28, Panel=0x162636,
            Control=0x273e52, Mint=0x6fe4c5, Amber=0xffca83, Focus=0x24475a;
        static readonly string[] Keys={"launch.all","Buildings","browse.cities","browse.airports",
            "browse.pads","browse.migration","browse.nature"};
        static readonly int[] Colours={Mint,0x91caff,0xbdadff,0x73dbc6,Amber,0xefb18c,0x9bd487};
        internal sealed class View {
            internal string Query="";
            internal int First;
            internal Place Selection;
            internal int Offset;
        }
        readonly View[] views=new View[Keys.Length];
        internal readonly List<Place> Results=new List<Place>();
        internal DestinationCategory Category {get;private set;}
        internal View Current=>views[(int)Category];
        internal int Pages=>Math.Max(1,(Results.Count+PageSize-1)/PageSize);
        internal int Page=>Current.First/PageSize;
        internal Place Selection=>Current.Selection;
        internal Place PositionRequest,LaunchRequest;
        internal bool CoordinatesRequest,DirectoryRequest;
        DestinationIndex index;
        string language;
        internal bool Failed {get;set;}
        LaunchDesk cachedDesk;
        Place cachedPoint;
        LaunchEntry site;
        public DestinationBrowser(){
            for(int i=0;i<views.Length;i++)views[i]=new View();
        }
        static string T(string key)=>Texts.T(key);
        internal void Source(DestinationIndex source){
            if(source==index && language==Texts.Language)return;
            index=source;language=Texts.Language;
            Reload();
        }
        internal void Select(DestinationCategory category){
            if((uint)category>=views.Length || Category==category)return;
            Category=category;
            Reload();
        }
        internal void Search(string query){
            if(query==Current.Query)return;
            Current.Query=query??"";Current.First=0;Current.Selection=null;Current.Offset=0;
            Reload();
        }
        void Reload(){
            Results.Clear();
            if(index==null)return;
            index.Browse(Category,Current.Query,Results);
            var v=Current;
            v.First=Math.Min(v.First,(Pages-1)*PageSize);
            int row=v.Selection==null?-1:Results.IndexOf(v.Selection);
            // A later index may contain the same destination in a new object.
            if(row<0 && v.Selection!=null && !string.IsNullOrEmpty(v.Selection.DestinationId)){
                var old=v.Selection;
                for(int i=0;i<Results.Count;i++){
                    var p=Results[i];
                    if(p.Category==old.Category && p.DestinationId==old.DestinationId){row=i;break;}
                }
            }
            if(row>=0)v.First=row/PageSize*PageSize;
            Pick(row>=0?row:v.First+v.Offset);
        }
        void Pick(int row){
            var v=Current;
            if(Results.Count==0){v.Selection=null;v.Offset=0;return;}
            row=Math.Max(v.First,Math.Min(row,Math.Min(Results.Count,v.First+PageSize)-1));
            v.Selection=Results[row];v.Offset=row-v.First;
        }
        internal bool Jump(int page){
            int next=PageSize*Math.Max(0,Math.Min(Pages-1,page));
            if(next==Current.First)return false;
            Current.First=next;Pick(next);return true;
        }
        internal void Step(int delta){
            if(Results.Count==0)return;
            int i=Math.Max(0,Math.Min(Results.Count-1,Current.First+Current.Offset+delta));
            Current.First=i/PageSize*PageSize;Pick(i);
        }
        internal void Cancel(){
            PositionRequest=LaunchRequest=null;CoordinatesRequest=DirectoryRequest=false;
        }
        LaunchEntry Site(LaunchDesk desk,Place p){
            if(cachedDesk==desk && cachedPoint==p)return site;
            cachedDesk=desk;cachedPoint=p;site=null;
            if(desk!=null && p!=null && !string.IsNullOrEmpty(p.LaunchCode)){
                var side=p.Rocket?desk.Pads:desk.Airports;
                foreach(var entry in side.Directory.Entries)
                    if(entry.Id==p.LaunchCode){site=entry;break;}
            }
            return site;
        }
        internal static string Coordinates(Place place,double ut){
            if(place.Category!=DestinationCategory.Migration)return place.CoordinatesText;
            place.CoordinatesAt(ut,out double lat,out double lon);
            return lat.ToString("F5",CultureInfo.InvariantCulture)+"   "+lon.ToString("F5",CultureInfo.InvariantCulture);
        }
        static string Detail(Place p){
            var category=T(Keys[(int)p.Category]);
            string name=p.Display(Texts.Language);
            string extra=p.City?.Display(Texts.Language)??(p.ModelReference?null:p.Region);
            if(!string.IsNullOrWhiteSpace(p.LaunchCode))
                return category+"   ·   "+p.Region+(name==p.Name?"":"   ·   "+p.Name);
            if(extra==null || extra==name || extra==category || extra==p.DestinationId)extra=p.Name!=name?p.Name:null;
            return string.IsNullOrWhiteSpace(extra)?category:category+"   ·   "+extra;
        }

        internal void Draw(ILaunchCanvas c,LaunchDesk desk,bool flight,double time,int width=Width){
            bool compact=width<775;
            int w=Math.Min(Width,Math.Max(510,width));
            int listX=compact?149:166;
            int left=listX-14;
            int aside=compact?0:259;
            int listW=w-listX-aside-12;
            var v=Current;
            var chosen=Category;
            int jump=-1,clicked=-1;
            int selected=(int)Category;
            c.Fill(0,0,w,compact?616:Height,Background);
            c.Fill(0,0,w,57,Panel);
            c.Label(15,11,left-11,34,T("browse.title"),Ink,16,true);
            // The compact flight window already has a dedicated departures tab.
            // Keep the editor and tracking station one click away even on an empty result.
            bool lists=!flight || !compact;
            int extra=(flight?144:0)+(lists?128:0);
            string query=c.Input(listX,12,w-listX-60-extra,Field,v.Query,T("browse.hint"));
            if(c.Button(w-49-extra,12,36,32,"×",Control,Ink))query="";
            if(lists && c.Button(w-5-extra,12,120,32,T("launch.title"),Control,Mint))DirectoryRequest=true;
            if(flight && c.Button(w-149,12,136,32,T("browse.manual"),Control,Ink))CoordinatesRequest=true;
            c.Fill(8,68,left-6,390,Panel);
            for(int i=0;i<Keys.Length;i++){
                int y=75+i*50;
                bool active=i==selected;
                if(c.Button(12,y,left-14,44,"",active?Focus:Panel,Ink))chosen=(DestinationCategory)i;
                c.Fill(12,y+(active?0:17),active?3:2,active?44:10,Colours[i]);
                c.Label(25,y,left-32,44,T(Keys[i]),active?Ink:Muted,13,active);
            }
            c.Fill(23,429,left-36,1,Control);
            c.Label(23,431,left-24,25,Results.Count.ToString("N0",CultureInfo.InvariantCulture)+"   "+T("browse.results"),Muted,12);
            bool needsAir=Category==DestinationCategory.All || Category==DestinationCategory.Airports;
            if(needsAir && index!=null && (!index.AirportsReady || index.AirportError!=null))
                c.Label(left-23,225,17,44,index.AirportError!=null?"!":"…",Amber,14,true);
            if(Results.Count==0){
                string empty=Failed?T("browse.unavailable"):index==null?T("Searching…"):
                    needsAir && index.AirportError!=null?T("browse.unavailable"):
                    needsAir && !index.AirportsReady?T("Searching…"):T("No places found");
                c.Label(listX+14,76,listW-28,68,empty,Muted,14);
                if(v.Query.Length>0 && c.Button(listX+14,153,listW-28,32,T("Clear"),Control,Ink))query="";
            }
            int end=Math.Min(v.First+PageSize,Results.Count);
            for(int i=v.First;i<end;i++){
                var row=Results[i];bool active=row==v.Selection;
                int y=68+(i-v.First)*49;
                int stripe=Colours[(int)row.Category];
                if(c.Button(listX,y,listW,46,"",active?Focus:Panel,Ink))clicked=i;
                if(active)c.Fill(listX,y,3,46,stripe);
                c.Label(listX+13,y+1,listW-28,24,row.Display(Texts.Language),Ink,13,true);
                c.Label(listX+13,y+23,listW-28,21,Detail(row),active?stripe:Muted,12);
            }
            int bottom=420;
            if(c.Button(listX,bottom,34,33,"«",Control,Page==0?Muted:Ink))jump=0;
            if(c.Button(listX+39,bottom,34,33,"‹",Control,Page==0?Muted:Ink))jump=Page-1;
            string interval=Results.Count==0?"0":(v.First+1)+"–"+end;
            c.Label(listX+85,bottom,listW-163,33,interval+"  /  "+Results.Count.ToString("N0",CultureInfo.InvariantCulture),Ink,13,true);
            if(c.Button(listX+listW-73,bottom,34,33,"›",Control,Page==Pages-1?Muted:Ink))jump=Page+1;
            if(c.Button(listX+listW-34,bottom,34,33,"»",Control,Page==Pages-1?Muted:Ink))jump=Pages-1;
            Details(c,desk,flight,time,w,compact);
            if(chosen!=Category)Select(chosen);
            else if(query!=v.Query)Search(query);
            else if(clicked>=0)Pick(clicked);
            else if(jump>=0)Jump(jump);
        }

        void Details(ILaunchCanvas c,LaunchDesk desk,bool flight,double time,int w,bool compact){
            int x=compact?8:w-262,y=compact?469:68;
            int width=compact?w-16:252;
            c.Fill(x,y,width,compact?137:390,Panel);
            var p=Selection;
            if(p==null){
                c.Label(x+16,y+12,width-32,58,T("browse.pick"),Muted,14);return;
            }
            string primary=p.Display(Texts.Language),english=p.Name;
            int text=compact?width-202:width-32;
            int accent=Colours[(int)p.Category];
            var entry=Site(desk,p);
            string code=entry==null?null:entry.Codes;
            string issue=entry==null?null:desk.LastIssue(entry);
            string group=T(Keys[(int)p.Category]);
            if(p.DestinationId=="OldNorth" || p.DestinationId=="OldSouth")group+="   ·   1973–2001";
            c.Label(x+16,y+9,text,22,group+(string.IsNullOrEmpty(code)?"":"   ·   "+code),accent,12,true);
            int title=compact?15:18;
            if(!compact && (language=="zh-cn" || language=="zh-tw" || language=="ja") &&
               primary.Length>12 && primary.Length<=15)title=Math.Max(14,text/primary.Length);
            c.Label(x+16,y+31,text,compact?56:issue==null?70:52,primary,Ink,title,true);
            if(issue!=null){
                if(compact)c.Label(x+16,y+108,text,24,T(issue+".short"),Amber,12,true);
                else c.Label(x+16,y+84,text,80,T(issue),Amber,12);
            }else if(!compact && english!=primary)c.Label(x+16,y+102,text,55,english,Muted,13);
            if(!compact){
                c.Fill(x+16,y+166,text,1,Control);
                string hint=p.City?.Display(Texts.Language)??(entry?.Pad==null && entry!=null?
                    Texts.T("launch.runways",entry.Strips.Count):p.Category==DestinationCategory.Migration?
                    T("browse.seasonal"):T("browse.coordinates"));
                c.Label(x+16,y+173,text,32,hint,Muted,12);
            }
            c.Label(x+16,y+(compact?82:204),text,28,Coordinates(p,time),Ink,14,true);
            int bx=compact?x+width-177:x+16,by=compact?y+9:y+244,bw=compact?164:text;
            if(entry!=null){
                var col=p.Rocket?desk.Pads:desk.Airports;
                bool on=col.Enabled.Contains(entry.Id);
                if(c.Button(bx,by,bw,34,T(on?"browse.disable":"browse.enable"),on?0x754738:Control,Ink))desk.Toggle(col,entry);
                if(c.Button(bx,by+40,bw,34,T(p.Rocket?"browse.padDetails":"browse.strips")+"  ›",Control,Ink))LaunchRequest=p;
            }else if(!compact){
                c.Label(bx,by,bw,66,T(flight?"browse.confirm":"browse.flightOnly"),Muted,13);
            }
            if(flight && c.Button(bx,by+(compact?80:91),bw,36,T(p.Rocket?"browse.mount":"browse.prepare")+"  ›",accent,Background))
                PositionRequest=p;
        }
    }
}
