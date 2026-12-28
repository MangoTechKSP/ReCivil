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
        internal readonly HashSet<string> Favorites,Aprons;
        internal Action<HashSet<string>,string> Changed;
        internal LaunchEntry Detail;
        const int Base=0x101a25,Panel=0x172636,Row=0x203246,Text=0xeff6fb,Muted=0xb2c5d4,
                  Aqua=0x5ae2c1,Sand=0xffc47e,Off=0x34495f;
        internal LaunchDesk(LaunchDirectory airports,LaunchDirectory pads,HashSet<string> air,HashSet<string> rockets,
                            HashSet<string> favorites,HashSet<string> aprons){
            Airports=new LaunchColumn(airports,air);Pads=new LaunchColumn(pads,rockets);
            Favorites=favorites;Aprons=aprons;
            Airports.Filter(Favorites);Pads.Filter(Favorites);
        }
        internal void Select(bool pad,string lookup){
            var col=pad?Pads:Airports;
            col.OnlyStars=col.OnlyEnabled=false;
            col.Search(lookup,Favorites);
            Detail=string.IsNullOrWhiteSpace(lookup) || col.Matches.Count==0?null:col.Matches[0];
        }
        internal void Toggle(LaunchColumn col,LaunchEntry item){
            bool pads=col==Pads;
            if(pads!=(item.Pad!=null))throw new ArgumentException("Incorrect departure category");
            if(!col.Enabled.Remove(item.Id))col.Enabled.Add(item.Id);
            Changed?.Invoke(col.Enabled,pads?"padStarts.v2":"allRunways.v2");
            if(col.OnlyEnabled)col.Filter(Favorites,false);
            Detail=item;
        }
        internal void Draw(ILaunchCanvas c){
            c.Fill(0,0,Width,Height,Base);
            DrawSide(c,Airports,10,Aqua);
            DrawSide(c,Pads,426,Sand);
            c.Label(18,425,Width-36,45,Texts.T("launch.help"),Muted,13);
        }
        void DrawSide(ILaunchCanvas c,LaunchColumn side,int x,int accent){
            bool pads=side==Pads;
            c.Fill(x,10,406,408,Panel);c.Fill(x,10,406,3,accent);
            c.Label(x+14,19,312,30,Texts.T(pads?"launch.pads":"launch.airports"),Text,17,true);
            c.Label(x+331,19,69,30,side.Enabled.Count+" / "+side.Directory.Count,accent,11,true);
            string query=c.Input(x+12,57,344,pads?"ReCivil.PadQuery":"ReCivil.AirQuery",side.Query,
                                 pads?Texts.T("launch.padHint"):Texts.T("launch.airHint"));
            if(c.Button(x+360,57,34,32,"×",Off,Text))query="";
            if(query!=side.Query)side.Search(query,Favorites);
            if(c.Button(x+12,98,208,27,Texts.T("launch.enabled"),side.OnlyEnabled?accent:Off,side.OnlyEnabled?Base:Text)){
                side.OnlyEnabled=!side.OnlyEnabled;side.OnlyStars=false;side.Filter(Favorites);
            }
            if(!pads && c.Button(x+228,98,75,27,"★  "+Favorites.Count,side.OnlyStars?accent:Off,side.OnlyStars?Base:Text)){
                side.OnlyStars=!side.OnlyStars;side.OnlyEnabled=false;side.Filter(Favorites);
            }
            if(side.Matches.Count==0)c.Label(x+18,156,368,84,side.Directory.Error??Texts.T("launch.empty"),Muted,14);
            int end=Math.Min(side.Matches.Count,side.First+LaunchColumn.Size);
            LaunchEntry change=null;bool refilter=false;
            for(int i=side.First;i<end;i++){
                int y=136+(i-side.First)*58;
                var item=side.Matches[i];bool on=side.Enabled.Contains(item.Id);
                int back=Detail==item?0x2e465b:Row;
                int rowWidth=pads?308:270;
                if(c.Button(x+10,y,rowWidth,54,"",back,Text))Detail=item;
                if(Detail==item)c.Fill(x+10,y,3,54,accent);
                string label=item.Label(Texts.Language);
                string key=pads?item.Id:item.Codes+"     ·     "+Texts.T("launch.runways",item.Strips.Count);
                c.Label(x+19,y+2,rowWidth-17,24,label,Text,13,true);
                c.Label(x+19,y+26,rowWidth-17,23,key,Muted,12);
                if(!pads && c.Button(x+284,y,34,54,Favorites.Contains(item.Id)?"★":"☆",back,Sand)){
                    if(!Favorites.Remove(item.Id))Favorites.Add(item.Id);
                    Changed?.Invoke(Favorites,"departures");refilter=side.OnlyStars;
                }
                if(c.Button(x+322,y+8,72,38,Texts.T(on?"launch.on":"launch.off"),on?accent:Off,on?Base:Text))change=item;
            }
            if(change!=null)Toggle(side,change);
            if(refilter)side.Filter(Favorites,false);
            int pages=Math.Max(1,(side.Matches.Count+LaunchColumn.Size-1)/LaunchColumn.Size);
            int page=side.First/LaunchColumn.Size;
            c.Label(x+14,373,235,35,(page+1)+" / "+pages+"      ·      "+side.Matches.Count,Muted,13);
            if(c.Button(x+276,375,55,30,"‹",Off,page==0?Muted:Text) && page>0)side.First-=LaunchColumn.Size;
            if(c.Button(x+339,375,55,30,"›",Off,page+1>=pages?Muted:Text) && page+1<pages)side.First+=LaunchColumn.Size;
            // A filtered-out row must not leave an active preview or apron
            // switch behind. Updating the opposite column keeps the selection.
            if(Detail!=null && (Detail.Pad!=null)==pads){
                int count=Math.Min(LaunchColumn.Size,side.Matches.Count-side.First);
                if(side.Matches.IndexOf(Detail,side.First,count)<0)Detail=null;
            }
        }
    }
}
