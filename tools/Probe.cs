using System.Collections.Generic;
using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Collections;
using System.Runtime.CompilerServices;

class Probe {
    static string[] roots;
    static Assembly Resolve(object o, ResolveEventArgs e) {
        var dll=new AssemblyName(e.Name).Name+".dll";
        foreach(string p in roots) {
            var f=Path.Combine(p,dll);
            if(File.Exists(f))return Assembly.LoadFrom(f);
        }
        return null;
    }
    const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    static void Main(string[] args) {
        try{Run(args);}
        catch(Exception ex){
            Console.Error.WriteLine(ex.GetBaseException().Message);
            Environment.ExitCode=1;
        }
    }
    static void Run(string[] args) {
        string k=args[0];
        roots=new[]{k+@"\KSP_x64_Data\Managed",k+@"\GameData\ParallaxContinued\Plugins",k+@"\GameData\000_Harmony",args[1]};
        AppDomain.CurrentDomain.AssemblyResolve+=Resolve;
        var scatters=Path.Combine(Path.GetDirectoryName(args[2]),"ZZ_SolScatters.cfg");
        if(!File.Exists(scatters) || !File.ReadAllText(scatters).Contains("!Body[Earth],* {}"))
            throw new Exception("Missing Earth scatter override");
        var plugin=Assembly.LoadFrom(Path.Combine(roots[3],"ReCivil.dll"));
        var positionApi=plugin.GetType("ReCivil.PositionApi",true);
        foreach(var name in new[]{"Open","Close","IsOpen"}){
            var entry=positionApi.GetMethod(name,BindingFlags.Public|BindingFlags.Static,null,Type.EmptyTypes,null);
            if(entry==null || entry.ReturnType!=typeof(bool))throw new Exception("PositionApi."+name);
        }
        if(plugin.GetReferencedAssemblies().Any(a=>a.Name=="ReCam") ||
            !plugin.GetManifestResourceNames().Contains("ReCivil.Places.gz"))
            throw new Exception("Quick Position must work without ReCam");
        var rangeType=plugin.GetType("ReCivil.BuildingRange",true);
        Func<double,double,int,object> range=(lat,lon,r)=>Activator.CreateInstance(rangeType,new object[]{lat,lon,r});
        Func<object,int,int,bool,bool> includes=(r,tx,ty,loaded)=>(bool)rangeType.GetMethod("Includes").Invoke(r,new object[]{tx,ty,loaded});
        int centre=8192;
        var auto=range(0,0,0);
        int selected=0;
        for(int i=-4;i<=4;i++)for(int j=-4;j<=4;j++)if(includes(auto,centre+i,centre+j,false))selected++;
        if(selected!=9 || !includes(auto,centre-2,centre,true) || includes(auto,centre-3,centre,true))
            throw new Exception("Automatic 3x3 residency");
        var before=range(0,0.006,500);
        if(includes(before,centre-1,centre,false) || !includes(before,centre-1,centre,true)
            || includes(range(0,0.011,500),centre-1,centre,true)
            || !includes(range(0,179.9999,500),0,centre,true)
            || !includes(range(0,-179.9999,500),16383,centre,false))
            throw new Exception("Range hysteresis or dateline");
        foreach(double lat in new[]{0,31.24,51.5,-84.8,84.8}){
            int last=0;
            for(int r=500;r<=25000;r+=250){
                object region=range(lat,0,r);
                int reach=(int)rangeType.GetField("Reach").GetValue(region);
                int radius=(int)rangeType.GetField("Radius").GetValue(region);
                if(reach<1 || reach>120 || radius<last || radius!=r)throw new Exception("Range bounds");
                last=radius;
            }
        }
        var gridHeights=new float[49*49];
        int coarse=(int)rangeType.GetField("CoarseCount").GetRawConstantValue();
        for(int i=0;i<coarse;i++){
            int pos=(int)rangeType.GetMethod("CoarseIndex").Invoke(null,new object[]{i});
            gridHeights[pos]=70+pos%49*2-pos/49*3;
        }
        rangeType.GetMethod("Interpolate").Invoke(null,new object[]{gridHeights});
        for(int i=0;i<gridHeights.Length;i++)if(gridHeights[i]!=70+i%49*2-i/49*3)throw new Exception("Distant height interpolation");
        var parse=rangeType.GetMethod("TryMetres");
        foreach(var input in new[]{"500","1201","12345m"," 12.5 km ","25公里","0,5km","0","499","25001","25.02km","-1","1e3","NaN",""}){
            var values=new object[]{input,0};
            int expected=input=="500" || input=="0,5km"?500:input=="1201"?1201:input=="12345m"?12345:input==" 12.5 km "?12500:input=="25公里"?25000:0;
            if((bool)parse.Invoke(null,values)!=(expected>0) || (int)values[1]!=expected)throw new Exception("Typed range "+input);
        }
        if((int)rangeType.GetField("Radius").GetValue(range(51.5,0,1201))!=1201)throw new Exception("Manual precision");
        Console.WriteLine("Building range 500-25000 m, 99 stops, typed metres and km, 5 latitudes, retention and dateline passed");
        Console.WriteLine("Types in ReCivil "+plugin.GetTypes().Length);
        string recam=Path.Combine(k,@"GameData\ReCam\Plugins\ReCam.dll");
        if(File.Exists(recam)){
            var camera=Assembly.LoadFrom(recam);
            var api=camera.GetType("ReCam.CameraApi");
            if(api!=null){
                foreach(string prop in new[]{"ApiVersion","IsActive","FocalLengthMm","VerticalFovDegrees","HorizontalFovDegrees","PixelsPerRadian","Position","Rotation"}){
                    var getter=api.GetProperty(prop).GetGetMethod();
                    if(!getter.IsStatic)throw new Exception("ReCam property "+prop);
                    Delegate.CreateDelegate(typeof(Func<>).MakeGenericType(getter.ReturnType),getter);
                }
                if((int)api.GetProperty("ApiVersion").GetValue(null,null)!=1)throw new Exception("ReCam API version");
                Console.WriteLine("Public CameraApi v1 delegates OK");
            }else{
                var scene=camera.GetType("ReCam.ReCamScene",true);
                foreach(string field in new[]{"running","primary"})if(scene.GetField(field,flags)==null)throw new Exception("ReCam field "+field);
                foreach(string prop in new[]{"Engaged","LensActive"})if(scene.GetProperty(prop,flags)==null)throw new Exception("ReCam property "+prop);
            }
            Console.WriteLine("ReCam API OK. "+camera.GetName().Version);
        }
        string atmosphere=Path.Combine(k,@"GameData\ReAtmo\Plugins\ReAtmo.dll");
        if(File.Exists(atmosphere)){
            var weather=Assembly.LoadFrom(atmosphere);
            foreach(string q in new[]{"ReAtmo.ReAtmoLoader Ready","ReAtmo.ReAtmoScene Active"}){
                var name=q.Split(' ');
                var getter=weather.GetType(name[0],true).GetProperty(name[1],BindingFlags.Static|BindingFlags.Public).GetGetMethod();
                Delegate.CreateDelegate(typeof(Func<bool>),getter);
            }
            var snow=plugin.GetType("ReCivil.AtmoSnow+Api",true);
            Activator.CreateInstance(snow,new object[]{weather});
            Console.WriteLine("ReAtmo local weather and global snow map readers OK");
            Console.WriteLine("ReAtmo cloud and waterfall gate OK. "+weather.GetName().Version);
        }
        var game=Assembly.LoadFrom(Path.Combine(roots[0],"Assembly-CSharp.dll"));
        var bar=game.GetType("KSP.UI.Screens.ApplicationLauncher",true);
        if(!bar.GetMethods().Any(m=>m.Name=="AddModApplication" && m.GetParameters().Last().ParameterType.FullName=="UnityEngine.Texture"))
            throw new Exception("Stock toolbar texture overload missing");
        var switcher=Path.Combine(k,@"GameData\KSCSwitcher\Plugins\KSCSwitcher.dll");
        if(File.Exists(switcher)){
            var mod=Assembly.LoadFrom(switcher);
            var loader=mod.GetType("regexKSP.KSCLoader",true);
            var sites=loader.GetField("Sites").FieldType;
            if(loader.GetField("instance")==null || sites.GetField("lastSite")==null || sites.GetField("defaultSite")==null ||
               sites.GetMethod("GetSiteByName",new[]{typeof(string)}).ReturnType.Name!="ConfigNode")throw new Exception("KSCSwitcher fallback");
            Console.WriteLine("KSCSwitcher live PQSCity selection fields OK. "+mod.GetName().Version);
        }
        var zone=plugin.GetType("ReCivil.VegetationBridge+Site",true);
        object baseArea=Activator.CreateInstance(zone);
        zone.GetField("Radius").SetValue(baseArea,1500f);
        var excludes=zone.GetMethod("Excludes");
        var v3=excludes.GetParameters()[0].ParameterType;
        Func<double,double,double,object> vector=(x,y,z)=>Activator.CreateInstance(v3,new object[]{(float)x,(float)y,(float)z});
        Action<double,double,double,double,bool> verify=(lat,lon,lat2,lon2,inside)=>{
            double rad=Math.PI/180,r=6371000,dy=(lon2-lon)*rad,a=lat*rad,b=lat2*rad;
            double east=r*Math.Cos(b)*Math.Sin(dy);
            double north=r*(Math.Sin(b)*Math.Cos(a)-Math.Cos(b)*Math.Sin(a)*Math.Cos(dy));
            double up=r*(Math.Sin(b)*Math.Sin(a)+Math.Cos(b)*Math.Cos(a)*Math.Cos(dy)-1);
            if((bool)excludes.Invoke(baseArea,new[]{vector(0,0,0),vector(east,up+150,north),(object)9f})!=inside)
                throw new Exception("KSC boundary test");
        };
        verify(0,179.996,0,-179.996,true);
        verify(89.999,30,89.999,-150,true);
        verify(-83,-104,-83,-103.4,false);
        verify(0,0,0,180,false);
        verify(19.614492,110.941133,19.614492,110.941133,true);
        verify(19.614492,110.941133,19.612,110.946,true);
        verify(19.614492,110.941133,19.644492,110.941133,false);
        verify(28.5,-80.6,28.5,-80.6,true);
        verify(-30,136,28.5,-80.6,false);
        Console.WriteLine("Stock launcher, KSC polar, dateline, antipode and relocation checks OK");
        var refs=plugin.GetReferencedAssemblies().Select(a=>a.Name).ToArray();
        if(refs.Contains("ReAtmo") || refs.Contains("ReCam") || refs.Contains("KSCSwitcher") || refs.Contains("ParallaxContinued"))throw new Exception("Hard reference");
        var words=plugin.GetType("ReCivil.Texts",true);
        var load=words.GetMethod("Load",flags);
        var translate=words.GetMethod("T",new[]{typeof(string)});
        var nameOf=words.GetMethod("Name",flags);
        string[] langs=(string[])words.GetField("Codes",flags).GetValue(null);
        var ui=File.ReadAllLines(Path.Combine(args[2],"UI.tsv"));
        var states=File.ReadAllLines(Path.Combine(args[2],"Status.tsv"));
        var names=File.ReadAllLines(Path.Combine(args[2],"Names.tsv"));
        if(ui.Length<174 || states.Length<39 || names.Length<201 || langs.Length!=10)throw new Exception("Localization incomplete");
        for(int i=0;i<langs.Length;i++){
            load.Invoke(null,new object[]{args[2],langs[i]});
            foreach(string row in ui.Concat(states)){
                var cols=row.Split('\t');
                if(cols.Length!=11 || cols[i+1].Length==0 || (string)translate.Invoke(null,new object[]{cols[0]})!=cols[i+1])
                    throw new Exception("Translation "+langs[i]+" / "+cols[0]);
            }
            foreach(string row in names){
                var cols=row.Split('\t');
                if(cols.Length!=11 || (string)nameOf.Invoke(null,new object[]{cols[0],"default"})!=cols[i+1])
                    throw new Exception("Place "+langs[i]+" / "+cols[0]);
            }
        }
        Console.WriteLine("Localization OK. 10 languages, "+ui.Length+" labels, "+states.Length+" states, "+names.Length+" names");
        plugin.GetType("ReCivil.Wildlife",true).GetMethod("CheckBehavior").Invoke(null,null);
        Console.WriteLine("Herd alert, shared migration, impact response, species timing and habitat checks passed");
        var climateType=plugin.GetType("ReCivil.ClimateMap",true);
        var climateData=Activator.CreateInstance(climateType,new object[]{Path.Combine(args[2],"climate.rcc")});
        var gridType=plugin.GetType("ReCivil.Grid",true);
        var habitat=plugin.GetType("ReCivil.Habitats",true);
        var places=plugin.GetType("ReCivil.PlaceBook",true).GetMethod("Read",flags).Invoke(null,null);
        var views=(Array)habitat.GetField("Views").GetValue(null);
        if(views.Length!=12)throw new Exception("Viewpoint inventory");
        int wild=0;
        foreach(object view in views){
            var t=view.GetType();
            int x=(int)(double)gridType.GetMethod("TileX").Invoke(null,new[]{t.GetField("Lon").GetValue(view)});
            int y=(int)(double)gridType.GetMethod("TileY").Invoke(null,new[]{t.GetField("Lat").GetValue(view)});
            byte climate=(byte)climateType.GetMethod("Zone").Invoke(climateData,new object[]{x,y});
            var tile=Activator.CreateInstance(gridType,new object[]{x,y});
            var key=(string)t.GetField("Key").GetValue(view);
            if(climate==0 || climate==30 || !ui.Any(s=>s.StartsWith(key+"\t")))throw new Exception("Climate or translation "+key);
            if(File.Exists(Path.Combine(args[2],"Atlas",x+"-"+y+".rcz")))continue;
            if(!(bool)habitat.GetMethod("Rural").Invoke(null,new[]{tile,places}))throw new Exception("Urban view "+key);
            wild++;
        }
        var midtown=Activator.CreateInstance(gridType,new object[]{4824,6157});
        if((bool)habitat.GetMethod("Rural").Invoke(null,new[]{midtown,places}))throw new Exception("City guard");
        Console.WriteLine("Climate index and urban guard passed for "+wild+" wilderness and "+(views.Length-wild)+" mapped viewpoints");
        var runway=plugin.GetType("ReCivil.Runway",true);
        var rows=(IList)runway.GetMethod("Read",flags).Invoke(null,new object[]{Path.Combine(args[2],"airports.tsv")});
        int hubs=0,iataCount=0,cityCount=0;
        var airports=new HashSet<string>();
        var rank=runway.GetMethod("SearchRank");
        foreach(object row in rows){
            double heading=(double)runway.GetField("Heading").GetValue(row);
            if(!(heading>=0 && heading<360))throw new Exception("Invalid runway bearing");
            if((bool)runway.GetField("Primary").GetValue(row)){
                hubs++;
                string iata=(string)runway.GetField("Iata").GetValue(row);
                string city=(string)runway.GetField("Municipality").GetValue(row);
                if(iata.Length>0){
                    if(!airports.Add(iata) || iata.Length!=3 ||
                        (int)rank.Invoke(row,new object[]{iata.ToLowerInvariant()})!=0)throw new Exception("Airport code "+iata);
                    iataCount++;
                }
                if(city.Length>0){
                    if((int)rank.Invoke(row,new object[]{city})<0)throw new Exception("Airport city "+city);
                    cityCount++;
                }
            }
            object[] midpoint={.5,0.0,0.0};
            runway.GetMethod("At").Invoke(row,midpoint);
            if((double)runway.GetMethod("Range2").Invoke(row,new[]{midpoint[1],midpoint[2]})>.001)throw new Exception("Runway midpoint");
        }
        if(rows.Count!=3782 || hubs!=2766 || iataCount!=2749 || cityCount!=2720)throw new Exception("Airport coverage");
        Console.WriteLine("Airport geometry passed: "+hubs+" airports, "+rows.Count+" runways");
        var fieldType=plugin.GetType("ReCivil.Airfields",true);
        using(var fields=(IDisposable)Activator.CreateInstance(fieldType,new object[]{args[2]})){
            var terminals=(IDictionary)fieldType.GetField("terminals",flags).GetValue(fields);
            fieldType.GetMethod("LoadTerminalArt",flags).Invoke(fields,new object[]{args[2]});
            var parallel=(IDictionary)fieldType.GetField("parallel",flags).GetValue(fields);
            var taxiPlan=plugin.GetType("ReCivil.TaxiPlan",true);
            int mirrored=0,returns=0;
            foreach(DictionaryEntry pair in parallel){
                object lane=pair.Key;
                int direction=(int)pair.Value;
                if(terminals.Contains(lane) || (bool)runway.GetField("Primary",flags).GetValue(lane) || Math.Abs(direction)!=1)
                    throw new Exception("Taxiway ownership");
                if(direction<0)mirrored++;
                float length=(float)(double)runway.GetField("Length").GetValue(lane);
                float width=(float)runway.GetField("Width").GetValue(lane);
                var plan=Activator.CreateInstance(taxiPlan,new object[]{length,width,direction,false,true,0f});
                if((int)taxiPlan.GetProperty("Count").GetValue(plan,null)!=3)throw new Exception("Unexpected secondary apron");
                for(int n=0;n<3;n++){
                    object[] box={n,0f,0f,0f,0f};
                    taxiPlan.GetMethod("Rectangle").Invoke(plan,box);
                    double x=direction*(float)box[1],z=(float)box[2],half=(float)box[3]*.5,extent=(float)box[4]*.5;
                    if(half<=0 || extent<=0 || Math.Abs(Math.Abs(z)+extent-(length*.5-40))>.001 ||
                            (n==0 && (x!=105 || half!=12 || z!=0)) ||
                            (n>0 && (Math.Abs(x-half-width*.5)>.001 || Math.Abs(x+half-93)>.001 || Math.Sign(z)!=(n==1?-1:1))))
                        throw new Exception("Secondary runway support gap");
                    if(n>0)returns++;
                }
            }
            if(parallel.Count!=401 || mirrored!=47 || returns!=802)throw new Exception("Secondary lane coverage");
            Console.WriteLine("PASS 401 additional parallel taxiways, 47 mirrored, 802 returns");
            var primaryFor=fieldType.GetMethod("PrimaryFor",flags);
            int reversed=0;
            var apronRows=new List<string>();
            var blocked=runway.GetProperty("ApronObstructed",flags);
            var eligible=runway.GetMethod("Eligible");
            if((bool)eligible.Invoke(null,new object[]{"apron",false}) ||
                !(bool)eligible.Invoke(null,new object[]{"apron",true}) ||
                !(bool)eligible.Invoke(null,new object[]{"09/27/09",false}))
                throw new Exception("Apron registration interlock");
            var named=new HashSet<string>("LEMD OTHH VTBS KIAD ZSPD VHHH ZBAA KLAX EDDF RKSI LTFM KJFK WSSS YSSY KDEN RJTT OMDB ZBAD LFPG EGLL".Split(' '));
            foreach(DictionaryEntry pair in terminals){
                int side=(int)pair.Value;
                if(side<0)reversed++;
                var strip=pair.Key;
                string previewId=(string)runway.GetField("Code").GetValue(strip);
                if(!ReferenceEquals(primaryFor.Invoke(fields,new object[]{previewId.ToLowerInvariant()}),strip) ||
                   !ReferenceEquals(primaryFor.Invoke(fields,new object[]{previewId}),strip) ||
                   primaryFor.Invoke(fields,new object[]{"__unknown__"})!=null)
                    throw new Exception("Apron preview did not match the terminal owner for "+previewId);
                object[] mark={side,0d,0d};
                double bearing=(double)runway.GetMethod("ApronSpawn").Invoke(strip,mark);
                bool skip=(bool)blocked.GetValue(strip,null);
                if(skip && side!=1)throw new Exception("Recheck obstructed apron side");
                if(!skip)apronRows.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "{0}\t{1}\t{2:F7}\t{3:F7}\t{4:F4}",runway.GetField("Code").GetValue(strip),side,mark[1],mark[2],bearing));
                double heading=(double)runway.GetField("Heading").GetValue(strip);
                double lat=(double)runway.GetField("Lat").GetValue(strip);
                double lon=(double)runway.GetField("Lon").GetValue(strip);
                double width=(float)runway.GetField("Width").GetValue(strip);
                double len=(double)runway.GetField("Length").GetValue(strip);
                double north=((double)mark[1]-lat)*111195;
                double east=(((double)mark[2]-lon+540)%360-180)*111195*Math.Cos(lat*Math.PI/180);
                double yaw=heading*Math.PI/180;
                double across=side*(east*Math.Cos(yaw)-north*Math.Sin(yaw));
                double along=east*Math.Sin(yaw)+north*Math.Cos(yaw);
                if((string)runway.GetField("Code").GetValue(strip)=="KTTS"){
                    if(side!=1 || Math.Abs(across+358)>.01 || Math.Abs(along-2166)>.01 ||
                       Math.Abs(Math.Sin(bearing*Math.PI/180-yaw)-1)>.0001)throw new Exception("SLF apron position");
                    continue;
                }
                if(!(Math.Abs(across-137)<.01 && Math.Abs(along-side*(int)runway.GetProperty("ApronAlong",flags).GetValue(strip,null))<.01 &&
                    bearing>=0 && bearing<360 && Math.Abs(Math.Sin(bearing*Math.PI/180-yaw)+side)<.0001))
                    throw new Exception("Invalid apron orientation");
                for(int section=0;section<4;section++){
                    object[] box={section,0d,0d,0d,0d};
                    runway.GetMethod("TaxiRectangle").Invoke(strip,box);
                    double x=(double)box[1],z=(double)box[2],w=(double)box[3],depth=(double)box[4];
                    double left=x-w/2,right=x+w/2;
                    if(!(w>0 && depth>0 && Math.Abs(z)+depth/2<=len/2) ||
                        (section==0 && (left!=93 || right!=117 || depth!=len-80 || z!=0)) ||
                        ((section==1 || section==2) && (left!=width/2 || right!=93 ||
                         Math.Abs(Math.Abs(z)+depth/2-(len/2-40))>.0001 || Math.Sign(z)!=(section==1?-1:1))) ||
                        (section==3 && (left!=117 || right!=235 || across-12<left || across+12>right || Math.Abs(along)+42>depth/2 || z!=0)))
                        throw new Exception("Apron or taxiway contact gap");
                }
                named.Remove((string)runway.GetField("Code").GetValue(pair.Key));
            }
            if(named.Count!=0 || reversed!=131 || terminals.Count!=2661 || apronRows.Count!=2655)throw new Exception("Airport fallback placement");
            if(args.Length>3){
                apronRows.Sort(StringComparer.Ordinal);
                File.WriteAllText(args[3],string.Join("\n",apronRows)+"\n",System.Text.Encoding.ASCII);
            }
            Console.WriteLine("Verified "+apronRows.Count+" launchable apron layouts, "+(4*(terminals.Count-1)+38)+" contact rectangles and opt-out");
            Console.WriteLine("Terminal clearances passed, "+terminals.Count+" terminals, "+reversed+" on alternate side");
        }
        var tower=plugin.GetType("ReCivil.Starbase",true).GetMethod("Guidance",flags);
        Action<bool,bool,double,double,double,string> testTower=(armed,old,offset,rate,speed,expected)=>{
            object value=tower.Invoke(null,new object[]{armed,old,offset,86d,rate,speed,83.2d});
            if((string)value!="star."+expected)throw new Exception("Tower state "+expected);
        };
        testTower(true,false,1,-1,1,"hold");testTower(true,false,5,-1,1,"align");
        testTower(true,true,2,-1,1,"hold");testTower(true,false,40,-3,3,"approach");
        testTower(false,false,1,5,5,"launch");testTower(false,false,1,-1,1,"park");
        var forecast=tower.DeclaringType.GetMethod("Forecast",flags);
        var safe=tower.DeclaringType.GetMethod("InCorridor",flags);
        double error=(double)forecast.Invoke(null,new object[]{.5d,0d,1d,0d});
        if(error!=2.5 || (bool)safe.Invoke(null,new object[]{error,false}) ||
            !(bool)safe.Invoke(null,new object[]{error,true}) || (bool)safe.Invoke(null,new object[]{double.NaN,true}))
            throw new Exception("Tower predicted approach");
        var rail=tower.DeclaringType;
        var spring=(Func<double,double,double>)Delegate.CreateDelegate(typeof(Func<double,double,double>),rail.GetMethod("Compression",flags));
        var guide=(Func<double,double,double>)Delegate.CreateDelegate(typeof(Func<double,double,double>),rail.GetMethod("Centering",flags));
        var liftStep=(Func<double,double,double,double>)Delegate.CreateDelegate(typeof(Func<double,double,double,double>),rail.GetMethod("LiftStep",flags));
        var touch=(Func<bool,double,double,double,double,double,bool>)Delegate.CreateDelegate(
            typeof(Func<bool,double,double,double,double,double,bool>),rail.GetMethod("Contact",flags));
        if(touch(false,.76,0,0,0,1) || touch(false,0,0,.81,0,1) || touch(false,0,.36,0,0,1) ||
            touch(false,0,0,.5,.36,1) || touch(false,0,0,0,0,.96) || touch(true,2.01,0,0,0,1) ||
            touch(true,0,0,2,1.21,1) || touch(true,0,.66,0,0,1) || touch(true,0,0,0,0,.9) ||
            touch(true,double.NaN,0,0,0,1) || spring(.3,1)!=0 || spring(-1,-1)!=22 ||
            spring(double.NaN,0)!=0 || guide(0,double.PositiveInfinity)!=0)
            throw new Exception("Rail release or force bounds");
        int scenarios=0;
        foreach(double dt in new[]{.01,.02,.04,.05})
        foreach(double start in new[]{-.7,0,.3})
        foreach(double cx in new[]{-.7,0,.7})
        foreach(double thrust in new[]{0d,4d,8d}){
            double y=0,vy=start,x=cx,vx=.1;
            if(!touch(false,Math.Abs(x),y,Math.Sqrt(vx*vx+vy*vy),vy,1))throw new Exception("Rail engagement");
            for(int tick=0;tick<(int)Math.Round(6/dt);tick++){
                if(!touch(true,Math.Abs(x),y,Math.Sqrt(vx*vx+vy*vy),vy,1)){
                    Console.WriteLine("Contact lost at step {0}, dt {1}, height {2}, speed {3}, thrust {4}",tick,dt,y,vy,thrust);
                    throw new Exception("Lost rail contact");
                }
                double lift=spring(y,vy),ax=guide(x,vx);
                if(!(lift>=0 && lift<=22 && Math.Abs(ax)<=3))throw new Exception("Exceeded rail force");
                vy+=dt*(lift+thrust-9.81);vx+=dt*ax;
                y+=dt*vy;x+=dt*vx;
            }
            if(Math.Abs(x)>.002 || Math.Abs(vx)>.002 || Math.Abs(vy)>.002 ||
                Math.Abs(y+(9.81-thrust)/36)>.001)
                throw new Exception("Unstable rail load");
            for(int tick=0;tick<100 && touch(true,Math.Abs(x),y,Math.Abs(vy),vy,1);tick++){
                vy+=dt*(spring(y,vy)+4);y+=dt*vy;
            }
            if(touch(true,Math.Abs(x),y,Math.Abs(vy),vy,1))throw new Exception("Failed to release on ascent");
            scenarios++;
        }
        int lifts=0;
        foreach(double dt in new[]{.01,.02,.04,.05}){
            // Balanced thrust with positive velocity must leave the rail without restraint.
            double free=0;
            while(free<.7){
                if(spring(free,.3)!=0)throw new Exception("Rail pulled on departing craft");
                free+=dt*.3;
            }
            if(touch(true,0,free,.3,.3,1))throw new Exception("No passive separation");
            foreach(double move in new[]{-1d,1d}){
                double height=86,y=height-9.81/36,vy=0;
                for(int tick=0;tick<(int)Math.Round(6/dt);tick++){
                    double travel=liftStep(height,86+move,dt);
                    if(Math.Abs(travel)>.300001*dt)throw new Exception("Excessive hoist speed");
                    height+=travel;
                    vy+=dt*(spring(y-height,vy-travel/dt)-9.81);
                    y+=dt*vy;
                    if(!touch(true,0,y-height,Math.Abs(vy),vy,1))throw new Exception("Lost moving support");
                }
                if(Math.Abs(height-86-move)>.0001 || Math.Abs(y-height+9.81/36)>.001 || Math.Abs(vy)>.002)
                    throw new Exception("Hoist failed to settle");
                lifts++;
            }
        }
        if(liftStep(24,23,.02)!=0 || liftStep(132,133,.02)!=0 || liftStep(85,86,.1)!=0 ||
            liftStep(85,double.NaN,.02)!=0)throw new Exception("Hoist safety limit");
        Console.WriteLine("Rail support passed "+scenarios+" simulated approaches, steady loads and departures, "+
            lifts+" hoist movements and four passive separations");
        var idxType=plugin.GetType("ReCivil.RunwayIndex",true);
        var idx=Activator.CreateInstance(idxType,new object[]{rows});
        var nearby=(IList)Activator.CreateInstance(rows.GetType());
        int displaced=0,concrete=0,kaagbaan=0;
        foreach(object strip in rows){
            if((bool)runway.GetField("Concrete").GetValue(strip))concrete++;
            double lat=(double)runway.GetField("Lat").GetValue(strip);
            double lon=(double)runway.GetField("Lon").GetValue(strip);
            idxType.GetMethod("Query").Invoke(idx,new object[]{lat,lon-720,5000d,nearby});
            if(!nearby.Contains(strip))throw new Exception("Airport index wrap");
            foreach(bool reverse in new[]{false,true}){
                var choice=runway.GetMethod("Choice").Invoke(strip,new object[]{reverse});
                object[] selectedEnd={choice,false};
                if(!(bool)runway.GetMethod("IsChoice").Invoke(strip,selectedEnd) || (bool)selectedEnd[1]!=reverse)
                    throw new Exception("Launch end selection "+choice);
                object[] pos={reverse,0d,0d};
                runway.GetMethod("Spawn").Invoke(strip,pos);
                double d=Math.Sqrt((double)runway.GetMethod("Range2").Invoke(strip,new[]{pos[1],pos[2]}));
                double length=(double)runway.GetField("Length").GetValue(strip);
                double offset=(float)runway.GetField(reverse?"HighOffset":"LowOffset").GetValue(strip);
                if(offset>0)displaced++;
                if((string)runway.GetField("Code").GetValue(strip)=="EHAM" &&
                   (string)runway.GetField("Low").GetValue(strip)=="06"){
                    if(Math.Abs(offset-(reverse?49.16:255.83))>.005)
                        throw new Exception("Kaagbaan threshold "+choice);
                    kaagbaan++;
                }
                if(Math.Abs(Math.Abs(length*.5-offset-105)-d)>3)throw new Exception("Launch inset "+choice);
                double from=(double)runway.GetField(reverse?"C":"A").GetValue(strip);
                double meridian=(double)runway.GetField(reverse?"D":"B").GetValue(strip);
                double dx=((double)pos[2]-meridian+540)%360-180,dy=(double)pos[1]-from;
                dx*=Math.Cos(lat*Math.PI/180);
                if(Math.Abs(111195*Math.Sqrt(dx*dx+dy*dy)-offset-105)>1)
                    throw new Exception("Wrong runway end "+choice);
                double bearing=(double)runway.GetMethod("Bearing").Invoke(strip,new object[]{reverse});
                if(!(bearing>=0 && bearing<360))throw new Exception("Launch bearing");
            }
        }
        if(concrete!=682 || displaced!=1246 || kaagbaan!=2)
            throw new Exception("Runway catalogue mismatch, concrete "+concrete+", displaced "+displaced+", Kaagbaan ends "+kaagbaan);
        Console.WriteLine("Verified "+displaced+" displaced thresholds and "+concrete+" concrete strips");
        Console.WriteLine("Tower guidance and geographic airport index passed");
        var source=Activator.CreateInstance(plugin.GetType("ReCivil.Source"),new object[]{args[2]});
        if((long)source.GetType().GetProperty("CapacityMiB").GetValue(source,null)!=8192)throw new Exception("Default offline cache quota");
        var grid=Activator.CreateInstance(plugin.GetType("ReCivil.Grid"),new object[]{4824,6157});
        MethodInfo read=source.GetType().GetMethod("Read");
        foreach(bool network in new[]{true,false}) {
            var list=(IList)read.Invoke(source,new[]{grid,(object)network});
            Console.WriteLine("Manhattan tile features, online enabled="+network+" count="+list.Count);
            if(list.Count<100)throw new Exception("Tile empty");
        }
        ((IDisposable)source).Dispose();
    }
}
