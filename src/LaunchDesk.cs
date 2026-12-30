using System;
using System.Collections.Generic;

namespace ReCivil {
    // Shared by the in-flight tab, the three non-flight scenes and the CPU review.
    internal interface ILaunchCanvas {
        void Fill(int x,int y,int w,int h,int colour);
        void Label(int x,int y,int w,int h,string text,int colour,int size,bool bold=false);
        bool Button(int x,int y,int w,int h,string text,int background,int colour);
        string Input(int x,int y,int w,string key,string value,string hint);
    }

    internal sealed class LaunchColumn {
        internal const int Size=4;
        internal readonly LaunchDirectory Directory;
        internal readonly HashSet<string> Enabled;
        internal readonly List<LaunchEntry> Matches=new List<LaunchEntry>();
        internal bool OnlyEnabled,OnlyStars;
        internal string Query="";
        internal int First;
        internal int Pages=>Math.Max(1,(Matches.Count+Size-1)/Size);
        internal int Page=>First/Size;
        internal bool Jump(int page){
            int next=Math.Max(0,Math.Min(Pages-1,page))*Size;
            if(next==First)return false;
            First=next;return true;
        }
        internal LaunchColumn(LaunchDirectory directory,HashSet<string> enabled){
            Directory=directory;Enabled=enabled;
        }
        internal void Filter(HashSet<string> stars,bool reset=true){
            Directory.Find(Query,OnlyEnabled?Enabled:OnlyStars?stars:null,Matches);
            First=reset?0:Math.Min(First,Math.Max(0,Matches.Count-1)/Size*Size);
        }
        internal void Search(string value,HashSet<string> stars){
            Query=value;Filter(stars);
        }
    }

    internal sealed class LaunchDesk {
        internal const int Width=842,Height=478;
        internal readonly LaunchColumn Airports,Pads;
        internal readonly HashSet<string> Favorites,PadFavorites,Aprons;
        internal Action<HashSet<string>,string> Changed;
        internal LaunchEntry Detail;
        internal Func<string,string> Issue;
        internal string LastIssue(LaunchEntry row){
            if(row==null || Issue==null)return null;
            return (row.Pad==null?Airports:Pads).Enabled.Contains(row.Id)?Issue(row.Id):null;
        }
        const int Base=0x101a25,Panel=0x172636,Row=0x203246,Text=0xeff6fb,Muted=0xb2c5d4,
                  Aqua=0x5ae2c1,Sand=0xffc47e,Off=0x34495f;
        internal LaunchDesk(LaunchDirectory airports,LaunchDirectory pads,HashSet<string> air,HashSet<string> rockets,
                            HashSet<string> favorites,HashSet<string> aprons,HashSet<string> padFavorites=null){
            Airports=new LaunchColumn(airports,air);Pads=new LaunchColumn(pads,rockets);
            Favorites=favorites;Aprons=aprons;PadFavorites=padFavorites??new HashSet<string>();
            Airports.Filter(Favorites);Pads.Filter(PadFavorites);
        }
        HashSet<string> Stars(LaunchColumn side)=>side==Pads?PadFavorites:Favorites;
        internal bool Navigate(LaunchColumn side,int page){
            if(!side.Jump(page))return false;
            if(Detail!=null && (Detail.Pad!=null)==(side==Pads))Detail=null;
            return true;
        }
        internal void Inspect(LaunchColumn side){
            if(!string.IsNullOrWhiteSpace(side.Query) && side.First<side.Matches.Count)
                Detail=side.Matches[side.First];
        }
        internal void ShowAll(){
            Select(false,"");Select(true,"");
        }
        internal void Select(bool pad,string lookup){
            var col=pad?Pads:Airports;
            col.OnlyStars=col.OnlyEnabled=false;
            col.Search(lookup,Stars(col));
            Detail=string.IsNullOrWhiteSpace(lookup) || col.Matches.Count==0?null:col.Matches[0];
            if(pad || Detail==null)return;
            // Aircraft integrations pass ICAO or IATA codes. Keep name and
            // prefix suggestions, but don't pick their runway automatically.
            string key=lookup.Trim();
            if(key.Length!=3 && key.Length!=4)return;
            foreach(char c in key)if((c<'A'||c>'Z') && (c<'a'||c>'z'))return;
            // Exact codes rank first. Two such rows need an explicit choice.
            if(!Detail.MatchesCode(key) || col.Matches.Count>1 && col.Matches[1].MatchesCode(key))
                Detail=null;
        }
        internal void Toggle(LaunchColumn col,LaunchEntry item){
            bool pads=col==Pads;
            if(pads!=(item.Pad!=null))throw new ArgumentException("Incorrect departure category");
            if(!col.Enabled.Remove(item.Id))col.Enabled.Add(item.Id);
            Changed?.Invoke(col.Enabled,pads?"padStarts.v2":"allRunways.v2");
            if(col.OnlyEnabled)col.Filter(Stars(col),false);
            Detail=item;
        }
        internal void Draw(ILaunchCanvas c){
            c.Fill(0,0,Width,Height,Base);
            DrawSide(c,Airports,10,Aqua);
            DrawSide(c,Pads,426,Sand);
            string reason=LastIssue(Detail);
            c.Label(18,425,Width-36,45,Texts.T(reason??"launch.help"),reason==null?Muted:0xffac91,13);
        }
        void DrawSide(ILaunchCanvas c,LaunchColumn side,int x,int accent){
            bool pads=side==Pads;
            var stars=Stars(side);
            c.Fill(x,10,406,408,Panel);c.Fill(x,10,406,3,accent);
            c.Label(x+14,19,312,30,Texts.T(pads?"launch.pads":"launch.airports"),Text,17,true);
            c.Label(x+331,19,69,30,side.Enabled.Count+" / "+side.Directory.Count,accent,11,true);
            string query=c.Input(x+12,57,344,pads?"ReCivil.PadQuery":"ReCivil.AirQuery",side.Query,
                                 pads?Texts.T("launch.padHint"):Texts.T("launch.airHint"));
            if(c.Button(x+360,57,34,32,"×",Off,Text))query="";
            if(query!=side.Query)side.Search(query,stars);
            if(c.Button(x+12,98,208,27,Texts.T("launch.enabled"),side.OnlyEnabled?accent:Off,side.OnlyEnabled?Base:Text)){
                side.OnlyEnabled=!side.OnlyEnabled;side.OnlyStars=false;side.Filter(stars);
            }
            if(c.Button(x+228,98,75,27,"★  "+stars.Count,side.OnlyStars?accent:Off,side.OnlyStars?Base:Text)){
                side.OnlyStars=!side.OnlyStars;side.OnlyEnabled=false;side.Filter(stars);
            }
            bool all=!side.OnlyStars && !side.OnlyEnabled && side.Query.Length==0;
            if(c.Button(x+311,98,83,27,Texts.T("launch.all"),all?accent:Off,all?Base:Text)){
                side.OnlyEnabled=side.OnlyStars=false;side.Search("",stars);
                if(Detail!=null && (Detail.Pad!=null)==pads)Detail=null;
            }
            if(side.Matches.Count==0)c.Label(x+18,156,368,84,side.Directory.Error??Texts.T("launch.empty"),Muted,14);
            int end=Math.Min(side.Matches.Count,side.First+LaunchColumn.Size);
            LaunchEntry change=null;bool refilter=false;
            for(int i=side.First;i<end;i++){
                int y=136+(i-side.First)*58;
                var item=side.Matches[i];bool on=side.Enabled.Contains(item.Id);
                int back=Detail==item?0x2e465b:Row;
                const int rowWidth=270;
                if(c.Button(x+10,y,rowWidth,54,"",back,Text))Detail=item;
                if(Detail==item)c.Fill(x+10,y,3,54,accent);
                string label=item.Label(Texts.Language);
                string key=pads?item.Id:item.Codes+"   ·   "+item.Country+"   ·   "+Texts.T("launch.runways",item.Strips.Count);
                string problem=LastIssue(item);
                if(problem!=null){
                    key="!  "+(pads?item.Id:item.Codes)+"   ·   "+Texts.T(problem+".short");
                    c.Fill(x+10,y+6,3,42,0xff967b);
                }
                c.Label(x+19,y+2,rowWidth-17,24,label,Text,13,true);
                c.Label(x+19,y+26,rowWidth-17,23,key,problem==null?Muted:0xffac91,12);
                if(c.Button(x+284,y,34,54,stars.Contains(item.Id)?"★":"☆",back,Sand)){
                    if(!stars.Remove(item.Id))stars.Add(item.Id);
                    Changed?.Invoke(stars,pads?"padFavorites":"departures");refilter=side.OnlyStars;
                }
                if(c.Button(x+322,y+8,72,38,Texts.T(on?"launch.on":"launch.off"),on?accent:Off,on?Base:Text))change=item;
            }
            if(change!=null)Toggle(side,change);
            if(refilter)side.Filter(stars,false);
            int last=side.Pages-1,page=side.Page;
            string interval=side.Matches.Count==0?"0":(side.First+1)+"–"+Math.Min(side.First+LaunchColumn.Size,side.Matches.Count);
            c.Label(x+14,373,144,35,interval+" / "+side.Matches.Count,Muted,13);
            if(c.Button(x+160,375,34,30,"«",Off,page==0?Muted:Text))Navigate(side,0);
            if(c.Button(x+199,375,34,30,"‹",Off,page==0?Muted:Text))Navigate(side,page-1);
            c.Label(x+239,373,74,35,(page+1)+" / "+side.Pages,Text,12,true);
            if(c.Button(x+316,375,36,30,"›",Off,page==last?Muted:Text))Navigate(side,page+1);
            if(c.Button(x+358,375,36,30,"»",Off,page==last?Muted:Text))Navigate(side,last);
            // A filtered-out row must not leave an active preview or apron
            // switch behind. Updating the opposite column keeps the selection.
            if(Detail!=null && (Detail.Pad!=null)==pads){
                int count=Math.Min(LaunchColumn.Size,side.Matches.Count-side.First);
                if(side.Matches.IndexOf(Detail,side.First,count)<0)Detail=null;
            }
        }
    }
}
