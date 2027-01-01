using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    public class Mark
    {
        public readonly string Id,Name;
        public readonly double Lat,Lon;
        public readonly float Radius,Angle,Height;
        public Mark(string id,string name,double lat,double lon,float radius,float height,float deg=0) {
            Id=id;Name=name;Lat=lat;Lon=lon;Radius=radius;Height=height;Angle=deg*Mathf.Deg2Rad;
        }
        public bool ModernPlaza=>Id=="WTC" || Id=="Oculus" || Id=="WTC3" || Id=="WTC4" || Id=="WTC7";
        // Local half extents preserve adjacent parcels along narrow streets.
        public Vector2 HalfSize {
            get {
                if(this is HelsinkiSite site)return site.Size;
                switch(Id){
                    case "BOC":return new Vector2(35.45f,30.72f);
                    case "MilanDuomo":return new Vector2(80,46.8f);
                    case "Potala":return new Vector2(192,109);
                    case "Kukulkan":return new Vector2(34,34);
                    case "Neuschwanstein":return new Vector2(75,28);
                    case "Prambanan":return new Vector2(64,57);
                    case "Yasukuni":return new Vector2(15.2f,33);
                    case "SHGateway1":case "SHGateway2":return new Vector2(20,20);
                    case "SHGateway66":return new Vector2(77,81);
                    case "SHMetroTower":return new Vector2(18.8f,21.9f);
                    case "SHBankChina":return new Vector2(18,30);
                    case "SHPeace":return new Vector2(19,42);
                    case "SHHSBC":return new Vector2(39,38);
                    case "SHCustoms":return new Vector2(22,40);
                    case "Orsay":return new Vector2(83,31);
                    case "NotreDameParis":return new Vector2(28,65);
                    case "PantheonParis":return new Vector2(42,55);
                    case "QVBSydney":return new Vector2(16,96);
                    case "SydneyHall":return new Vector2(26,47);
                    case "Seagram":return new Vector2(29,39);
                    case "GraceNY":return new Vector2(43,32);
                    case "Madison550":return new Vector2(31,24);
                    case "SydneyTower":return new Vector2(22,22);
                    default:return Vector2.zero;
                }
            }
        }
        public virtual bool Contains(Vector2 p) {
            var half=HalfSize;
            if(half.x>0){
                float c=Mathf.Cos(Angle),s=Mathf.Sin(Angle);
                return Math.Abs(p.x*c+p.y*s)<half.x && Math.Abs(-p.x*s+p.y*c)<half.y;
            }
            if(Id=="BrooklynBridge" || Id=="Oculus" || Id=="ESB") {
                float a=p.x*Mathf.Cos(Angle)+p.y*Mathf.Sin(Angle),b=-p.x*Mathf.Sin(Angle)+p.y*Mathf.Cos(Angle);
                if(Id=="ESB")return Math.Abs(a)<65 && Math.Abs(b)<29.5f;
                return Id=="BrooklynBridge"?Math.Abs(a)<529 && Math.Abs(b)<18:a*a/3249+b*b/400<1;
            }
            return p.sqrMagnitude<Radius*Radius;
        }
    }

    public sealed partial class Landmark:Form
    {
        public static readonly Mark[] All;
        public static bool HasDistanceVariant(Mark mark) {
            return mark is SurveyMark || mark is HelsinkiSite || SingaporeBay.Owns(mark) || Array.IndexOf(IndependentSites,mark)>=0 || mark.Id=="Apple" || mark.Id=="Shanghai" || mark.Id=="JinMao" || mark.Id=="Shard" || mark.Id=="101" || mark.Id=="Burj" || mark.Id=="Sail" || mark.Id=="BOC" || Array.IndexOf(EuropeSet,mark)>=0 || Array.IndexOf(AsiaSet,mark)>=0
                || mark.Id=="PingAn" || mark.Id=="Willis" || mark.Id=="Merdeka" || mark.Id=="Lotte"
                || Array.IndexOf(AmericasSet,mark)>=0 || Array.IndexOf(GulfSet,mark)>=0
                || Array.IndexOf(AncientSet,mark)>=0 || Array.IndexOf(OrientSet,mark)>=0 || Array.IndexOf(PacificSet,mark)>=0
                || Array.IndexOf(NYModernSet,mark)>=0 || Array.IndexOf(NYCultureSet,mark)>=0
                || Array.IndexOf(BeijingAxisSet,mark)>=0 || Array.IndexOf(BeijingPalaceSet,mark)>=0
                || Array.IndexOf(BeijingCBDSet,mark)>=0 || Array.IndexOf(BeijingNorthSet,mark)>=0
                || Array.IndexOf(LondonParisSet,mark)>=0 || Array.IndexOf(AsiaHarborsSet,mark)>=0 || Array.IndexOf(CityCoresSet,mark)>=0
                || Array.IndexOf(ChinaCitiesSet,mark)>=0;
        }
        static readonly System.Collections.Generic.Dictionary<int,System.Collections.Generic.List<Mark>> catalog=
            new System.Collections.Generic.Dictionary<int,System.Collections.Generic.List<Mark>>();
        public static bool HasModel(Grid g,string directory){
            if(!catalog.TryGetValue(g.X+(g.Y<<14),out var marks))return false;
            foreach(var mark in marks)if(System.IO.File.Exists(System.IO.Path.Combine(directory,Batch.ModelName(mark))))return true;
            return false;
        }
        public static IEnumerable<Mark> Around(Grid g){
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
                if(catalog.TryGetValue(g.X+i+((g.Y+j)<<14),out var marks))
                    foreach(var mark in marks)yield return mark;
            }
        }
        static Landmark(){
            var sites=new System.Collections.Generic.List<Mark>(Core);
            sites.AddRange(Midtown);sites.AddRange(Harbor);sites.AddRange(TradePlaza);sites.Add(Brooklyn);
            sites.AddRange(EuropeSet);sites.AddRange(AsiaSet);sites.AddRange(AmericasSet);sites.AddRange(GulfSet);
            sites.AddRange(AncientSet);sites.AddRange(OrientSet);sites.AddRange(PacificSet);
            sites.AddRange(NYModernSet);sites.AddRange(NYCultureSet);
            sites.AddRange(BeijingAxisSet);sites.AddRange(BeijingPalaceSet);
            sites.AddRange(BeijingCBDSet);sites.AddRange(BeijingNorthSet);
            sites.AddRange(LondonParisSet);sites.AddRange(AsiaHarborsSet);sites.AddRange(CityCoresSet);sites.AddRange(ChinaCitiesSet);
            sites.AddRange(IndependentSites);
            SurveyData.Register(sites);
            sites.AddRange(HelsinkiCentreSet);
            sites.AddRange(HelsinkiCivicSet);
            sites.AddRange(HelsinkiFaithSet);
            sites.AddRange(HelsinkiParksSet);
            sites.AddRange(HelsinkiSenateSet);
            sites.AddRange(HelsinkiWaterSet);
            All=sites.ToArray();
            foreach(var mark in All){
                int x=(int)Grid.TileX(mark.Lon),y=(int)Grid.TileY(mark.Lat);
                int key=x+(y<<14);
                if(!catalog.TryGetValue(key,out var bucket))catalog[key]=bucket=new System.Collections.Generic.List<Mark>();
                bucket.Add(mark);
            }
        }
        static readonly Mark[] Core={
            new Mark("Shanghai","Shanghai Tower",31.23557,121.50127,64,632,10),
            new Mark("SWFC","Shanghai World Financial Center",31.236578,121.503042,50,492,23),
            new Mark("JinMao","Jin Mao Tower",31.23725,121.50140,50,420.5f),
            new Mark("Pearl","Oriental Pearl Tower",31.241891,121.495261,65,468),
            new Mark("Shard","The Shard",51.50450,-.08652,44,309.6f,12),
            new Mark("Clock","Elizabeth Tower (Big Ben)",51.50073,-.12462,11,96,10),
            new Mark("Gherkin","30 St Mary Axe (The Gherkin)",51.51449,-.08031,28,180),
            new Mark("Eiffel","Eiffel Tower",48.85826,2.29449,92,330,38),
            new Mark("Khufu","Great Pyramid of Giza",29.97917,31.13420,158,138.5f),
            new Mark("Khafre","Pyramid of Khafre",29.97599,31.13074,150,136.4f),
            new Mark("Menkaure","Pyramid of Menkaure",29.97251,31.12826,75,61),
            new Mark("White","White House",38.89768,-77.03653,32,27.5f),
            new Mark("Apple","Apple Park",37.33486,-122.00901,249,24),
            new Mark("Obelisk","Washington Monument",38.889475,-77.035242,15,169.3f),
            new Mark("ESB","Empire State Building",40.74844,-73.98566,52,443.2f,-29),
            new Mark("WTC","One World Trade Center",40.71300,-74.01319,48,541.3f,-27.4f),
            new Mark("Chrysler","Chrysler Building",40.75162,-73.97550,37,319,-29),
            new Mark("VAB","Vehicle Assembly Building (KSC)",28.586116,-80.651013,168,160,13.4f),
            new Mark("Burj","Burj Khalifa",25.19722,55.27416,96,828),
            // The four mapped footings lie along the diagonals at about 11 and 101 degrees.
            new Mark("Tokyo","Tokyo Tower",35.65858,139.74543,68,333,-33.8f),
            new Mark("Petronas","Petronas Twin Towers",3.157875,101.71174,80,451.9f,40),
            new Mark("101","Taipei 101",25.03367,121.56481,55,508,8),
            new Mark("Canton","Canton Tower",23.10645,113.32449,48,600),
            new Mark("PingAn","Ping An Finance Center",22.53664,114.05035,49,599.1f),
            new Mark("CN","CN Tower",43.64259,-79.38709,48,553.3f),
            new Mark("Needle","Space Needle",47.62051,-122.34928,30,184),
            SingaporeBay.Hotel,
            new Mark("Opera","Sydney Opera House",-33.85679,151.21530,101,65,0),
            new Mark("Colosseum","Colosseum",41.89021,12.49223,96,48,-23),
            new Mark("Taj","Taj Mahal",27.17514,78.04214,68,73),
            new Mark("BOC","Bank of China Tower, Hong Kong",22.27926815,114.16156814,47,367.4f,-16.0881f),
            new Mark("Basil","Saint Basil’s Cathedral",55.75252,37.62310,40,47.5f,32),
            // Angles follow the pitch long axis, east through north, from the WGS84 plan.
            new Mark("BeijingNest","Beijing National Stadium (Bird’s Nest)",39.991416,116.39044,170,69,-88.3f),
            new Mark("Wembley","Wembley Stadium",51.555963,-.279566,166,133,.2f),
            new Mark("Allianz","Allianz Arena",48.218793,11.624702,143,52,-74.6f),
            new Mark("Bernabeu","Santiago Bernabéu Stadium",40.453053,-3.688354,143,57,85.8f),
            new Mark("Maracana","Maracanã Stadium",-22.912146,-43.230187,158,39,59.1f),
            new Mark("FNB","FNB Stadium (Soccer City)",-26.234738,27.982639,163,40,-88.5f),
            new Mark("CapeStadium","Cape Town Stadium",-33.903443,18.411152,148,50,77.8f),
            new Mark("JapanStadium","Japan National Stadium, Tokyo",35.677825,139.714546,178,47,67.8f),
            new Mark("Sail","Burj Al Arab",25.141434,55.18537,82,321,-37.52f),
            new Mark("DubaiFrame","Dubai Frame",25.235473,55.300374,51,150.24f,-21.6f),
            new Mark("Skytree","Tokyo Skytree",35.710046,139.810711,45,634,8.7f),
            new Mark("Willis","Willis Tower",41.878884,-87.635901,52,527,1.1f),
            new Mark("Hancock","John Hancock Center",41.898817,-87.623093,49,457,.9f),
            new Mark("Lotte","Lotte World Tower",37.512542,127.102657,49,555,22.1f),
            new Mark("Transamerica","Transamerica Pyramid",37.795167,-122.402785,35,260,9),
            new Mark("Umeda","Umeda Sky Building",34.705291,135.490138,58,190,-3.6f),
            new Mark("Merdeka","Merdeka 118",3.14166,101.700704,48,678.9f,6.7f),
            new Mark("Eureka","Eureka Tower",-37.821582,144.96453,37,297.3f,-50.8f),
            new Mark("Gateway","Gateway Arch",38.624745,-90.184912,103,192,74),
            new Mark("Eye","London Eye",51.503318,-.119538,64,135,82.7f),
            new Mark("Auckland","Sky Tower, Auckland",-36.84847,174.762187,28,328),
            new Mark("Louvre","Louvre Pyramid",48.861012,2.335853,26,21.6f,-20.6f),
            new Mark("Atomium","Atomium",50.894927,4.341521,53,102,-11),
            new Mark("BerlinTV","Berlin TV Tower",52.52082,13.409421,24,368.03f)
        };
        // Standalone sites are not filtered by metropolitan survey quotas.
        static readonly Mark[] IndependentSites={
            FifthAvenue.Cube,FifthAvenue.Offices,
            new Mark("JobsPavilion","Steve Jobs Theater",37.33087828,-122.00745397,28,9.58f),
            ColumbusCircle.Site,
            new Mark("Yasukuni","Yasukuni Shrine",35.694027,139.742923,37,17.04f,-75),
            new Mark("MilanDuomo","Duomo di Milano",45.46418531,9.191608,90,108.5f,-.60f),
            new Mark("Potala","Potala Palace",29.6578,91.117466,206,110),
            new Mark("Neuschwanstein","Neuschwanstein Castle",47.5574925,10.7495006,82,65,23.4f),
            new Mark("Prambanan","Prambanan Temple Compounds",-7.7520,110.4915,89,47),
        };
        readonly Mark l;
        readonly bool far;
        readonly Batch glass;
        public Landmark(Batch batch,Vector3 p,Mark mark,bool distant=false,Batch glazing=null):base(batch,p,mark.Angle){l=mark;far=distant;glass=glazing;}
        void GlassQuad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col) {
            if(glass==null || far && l.Id!="JobsPavilion")Quad(a,b,c,d,col,3);
            else glass.Face(World(a),World(b),World(c),World(d),col);
        }
        // A dark lens and weather seals stay visible during the off interval.
        // Fit the same silhouette with two simple drums beyond the near model.
        void MastOptics(float x,float z,float bottom,float top,float radius){
            float lens=top-.06f;
            if(far){
                Drum(6,radius,radius*.96f,bottom,lens,0x71221d,0,x,z);
                Drum(6,radius*1.09f,radius*.73f,lens,top,0x858e92,0,x,z);
                return;
            }
            const int sides=14;
            var last=Ring(sides,radius,bottom,0,1,x,z);
            void Course(float y,float scale,int tint,bool cover=false){
                var edge=Ring(sides,scale*radius,y,0,1,x,z);
                Loft(last,edge,tint,0,cover);
                last=edge;
            }
            Course(bottom+.019f,1.04f,0x242b30);
            Course(bottom+.028f,1.04f,0x94a2a9);
            float pitch=(lens-bottom-.028f)/5;
            for(int k=0;k<5;k++){
                float y=bottom+.028f+k*pitch;
                Course(y+.18f*pitch,.933f,0x5e171a);
                Course(y+.67f*pitch,1,0xa2342a);
                Course(y+pitch,1,0x732020);
            }
            Course(lens+.009f,1.045f,0x363539);
            Course(lens+.023f,1.10f,0xb0bbc0);
            Course(top-.009f,.775f,0x738089);
            Course(top,.59f,0xb8bfc2,true);
            for(int j=0;j<4;j++){
                var stand=Polar(radius*1.016f,0,.39f+j*Mathf.PI*.5f);
                Drum(5,.006f,.006f,bottom+.015f,lens+.021f,0x98a4aa,0,x+stand.x,z+stand.z);
            }
        }

        // Keep the lantern on the mast axis even when a distant ring has
        // fewer sides. The flange replaces the last 54 cm of the aerial.
        void MastLantern(float h,float rim){
            int n=far?6:12;
            Drum(n,rim,rim+.035f,h-.54f,h-.49f,0x707a80);
            Drum(n,rim+.035f,.176f,h-.49f,h-.385f,0xb3bcbf);
            if(!far){
                Drum(12,.178f,.178f,h-.385f,h-.34f,0x414c51);
                Drum(12,.19f,.181f,h-.34f,h-.29f,0xa8abad);
                for(int i=0;i<6;i++){
                    var bolt=Polar(.232f,h-.42f,i*Mathf.PI/3);
                    Drum(5,.014f,.014f,h-.45f,h-.386f,Steel,0,bolt.x,bolt.z);
                }
            }else Drum(n,.176f,.181f,h-.385f,h-.29f,0x747c82);
            MastOptics(0,0,h-.29f,h,.148f);
            // The wider Berlin flange masks a shallow ray with the shorter offset.
            m.ObstructionHead(World(V(0,h-.175f,0)),rim>.55f?4:3);
        }

        void Spire(float a,float b,float width) {
            Drum(12,width,.3f,a,b,Steel);
            // The Taj Mahal uses the same helper for its decorative finial.
            bool beacon=l.Id!="Taj";
            Drum(8,.58f,.33f,b-1.5f,b,beacon?0x71221d:0xff4036,beacon?0:5);
            if(beacon){
                // Four braces meet above the Faisaliah housing. Seat its lens on the central cap.
                float y=l.Id=="Faisaliah"?b+.15f:b-.75f;
                m.ObstructionHead(World(V(0,y,0)),3);
            }
        }
        public void Build() {
            if(l is SurveyMark survey){SurveyBuilding(survey);return;}
            if(TradeModel(m,origin,l,far) || MidtownModel(m,origin,l,far) || HarborModel(m,origin,l,far,glass))return;
            m.Seed=(int)(l.Lat*1000);
            if(l is HelsinkiSite){
                int start=m.V.Count;
                if(BuildHelsinkiCentre() || BuildHelsinkiCivic() || BuildHelsinkiFaith()
                   || BuildHelsinkiParks() || BuildHelsinkiSenate() || BuildHelsinkiWater()){
                    m.HelsinkiLighting(l.Id,origin,l.Angle,start);
                    return;
                }
                throw new InvalidOperationException("Missing Helsinki model "+l.Id);
            }
            if(BuildEurope() || BuildAsia() || BuildAmericas() || BuildGulf() || BuildAncient() || BuildOrient() || BuildPacific()
               || BuildNYModern() || BuildNYCulture() || BuildBeijingAxis() || BuildBeijingPalace()
               || BuildBeijingCBD() || BuildBeijingNorth() || BuildLondonParis() || BuildAsiaHarbors() || BuildCityCores() || BuildChinaCities())return;
            if(l==Brooklyn){BrooklynBridge();return;}
            switch(l.Id) {
                case "Yasukuni": Yasukuni();break;
                case "MilanDuomo": MilanDuomo();break;
                case "Potala": PotalaPalace();break;
                case "Neuschwanstein": BavarianCastle();break;
                case "Prambanan": PrambananCompound();break;
                case "Apple": Campus();break;
                case "JobsPavilion":JobsPavilion();break;
                case "Shanghai": ShanghaiTower();break;
                case "SWFC": SWFC();break;
                case "JinMao": JinMao();break;
                case "Pearl": OrientalPearl();break;
                case "Shard": Shard();break;
                case "Burj": Khalifa();break;
                case "Eiffel": Eiffel();break;
                case "Tokyo": Lattice(true);break;
                case "Canton": Hyperboloid();break;
                case "Petronas": Twins();break;
                case "101": Bamboo();break;
                case "PingAn": PingAnTower();break;
                case "CN":case "Needle": Observation();break;
                case "Sands": SingaporeBay.Build(m,origin,l,far);break;
                case "Gherkin": Gherkin();break;
                case "BOC": new HarbourBank(m,origin,yaw,!far).Build();break;
                case "Maracana": RioMaracana();break;
                case "BeijingNest": case "Wembley": case "Allianz": case "Bernabeu":
                case "FNB": case "CapeStadium": case "JapanStadium": Stadium();break;
                case "Sail": case "DubaiFrame": case "Skytree": case "Willis":
                case "Hancock": case "Lotte": case "Transamerica": case "Umeda":
                case "Merdeka": case "Eureka": case "Gateway": case "Eye":
                case "Auckland": case "Louvre": case "Atomium": case "BerlinTV": WorldSites();break;
                default: Heritage();break;
            }
        }
        void Shard() {
            new ShardFacade(m,origin,yaw,glass,far).Build();
        }
        void Hyperboloid() {
            Drum(16,12,9,-4,447,Dark,3);
            for(int i=0;i<24;i++) {
                float a=i*Mathf.PI/12;
                var p=Polar(39,-4,a);var q=Polar(28,450,a+2.36f);
                Beam(p,q,.93f,Steel,i%3==0?5:0);
                for(int j=0;j<30;j++) {
                    var b=Vector3.Lerp(p,q,j/30f);
                    Beam(b,Rotate(b,.261799f),.48f,Steel,0,4);
                    Beam(b,Rotate(Vector3.Lerp(p,q,(j+1)/30f),.261799f),.35f,Steel,0,4);
                }
            }
            Drum(24,19,24,372,432,Glass,3);Drum(24,28,28,446,450,0x85cbef,5);Spire(450,600,5);
        }
        void Twins() {
            var start=origin;
            for(int side=-1;side<=1;side+=2) {
                origin=start+Rotate(V(45*side,0,0),yaw);
                float h=-4;
                foreach(float next in new[]{193f,260,311,354,379,402}) {
                    float r=32-Mathf.Max(0,h-120)*.068f;
                    var a=Ring(16,r,h);var b=Ring(16,r,next);
                    for(int i=1;i<16;i+=2){a[i].x*=.8f;a[i].z*=.8f;b[i].x*=.8f;b[i].z*=.8f;}
                    Loft(a,b,0x96acb3,4);Drum(16,r,r-2,next-2,next,Steel,5);
                    if(!far){
                        // Follow the eight-point plan through every setback. A narrow
                        // folded sunshade returns to the glazing on the underside.
                        for(int j=0;j<16;j+=2)Beam(a[j],b[j],.46f,0xc6d1d1,0,5);
                        for(float level=h+9;level<next-2;level+=9){
                            for(int j=0;j<16;j++){
                                var p=a[j];var q=a[(j+1)%16];p.y=q.y=0;
                                var rim=Vector3.up*level;
                                Quad(p+rim,q+rim,q*1.022f+rim+Vector3.up*.26f,
                                    p*1.022f+rim+Vector3.up*.26f,0xb7c6ca);
                            }
                        }
                    }
                    h=next;
                }
                Drum(12,10,4,402,419,Steel);Spire(419,451.9f,3);
            }
            origin=start;Box(62,8,169,178,Glass,3);
            if(!far){
                foreach(float y in new[]{168.66f,173.36f,177.91f})Box(52,8.58f,y,y+.42f,Steel);
                for(int s=-1;s<=1;s+=2){
                    for(int i=-6;i<=6;i++)Box(.21f,.21f,169,178,White,0,i*2.46f,s*4.07f);
                    for(int k=-1;k<=1;k+=2){
                        Beam(V(0,169,3*s),V(24*k,135,3*s),.61f,Steel,0,8);
                        Beam(V(5*k,168.8f,3*s),V(11*k,154,3*s),.32f,White);
                    }
                }
            }
            for(int i=-1;i<=1;i+=2)Beam(V(0,169,0),V(24*i,135,0),1.3f,Steel);
        }
        void Bamboo() {
            const float rise=(Observatory91-100)/8;
            Loft(Rect(76,76,-5),Rect(54,54,100),0x426c70,4);
            for(int i=0;i<8;i++) {
                float h=100+i*rise;
                // Align the UV divisions with the eight floors on each taper.
                var lower=Rect(51,51,h);var upper=Rect(62,62,h+rise-.54f);
                for(int j=0;j<4;j++){
                    int k=(j+1)%4;
                    m.Face(World(lower[j]),World(lower[k]),World(upper[k]),World(upper[j]),
                        0x558087,4,56.1f,31.2f,i*31.2f);
                }
                Box(62.76f,62.76f,h+rise-.54f,h+rise-.24f,0x70958d,41);
                Box(62.92f,62.92f,h+rise-.24f,h+rise-.105f,0x92ad98,Wash101);
                Box(63,63,h+rise-.105f,h+rise,0x557d76,41);
                for(int j=0;j<4;j++){
                    float az=j*Mathf.PI*.5f;
                    Beam(Rotate(V(25.44f,h,25.44f),az),Rotate(V(31.24f,h+rise,31.24f),az),.69f,0x879b85,41,6);
                    Beam(Rotate(V(31.24f,h+rise,31.24f),az),Rotate(V(32.78f,h+rise+2.3f,32.78f),az),.4f,0xc9b687,41,6);
                }
            }
            Lantern101();
            if(far)return;
            // Eight flared sections. Each curtain-wall rib follows the changing
            // radius rather than projecting straight through the cornices.
            float saved=yaw;
            for(int face=0;face<4;face++){
                yaw=saved+face*Mathf.PI*.5f;
                for(int tier=0;tier<8;tier++){
                    float h=100+tier*rise;
                    for(int i=-5;i<=5;i++){
                        float u=i/6f;
                        Beam(V(u*25.5f,h,25.58f),V(u*31,h+rise-.54f,31.07f),
                            i%3==0?.26f:.135f,0x6aafa8,0,4);
                    }
                    for(int j=1;j<8;j++){
                        float w=25.5f+5.5f*j/8;
                        Box(2*w,.57f,h+j*rise/8-.24f,h+j*rise/8+.12f,0x456966,0,0,w+.04f);
                    }
                    // Paired cloud scrolls sit proud of the facade below each lip.
                    for(int side=-1;side<=1;side+=2){
                        var last=V(0,h+27,30.3f);
                        for(int k=0;k<=10;k++){
                            float a=k*.56f,r=3.42f-.219f*k;
                            var next=V(side*(3.18f+r*Mathf.Sin(a)),h+31-r*Mathf.Cos(a),31.34f);
                            Beam(last,next,.38f,0xa1cdb0,0,4);
                            last=next;
                        }
                    }
                }
                for(int i=-4;i<=4;i++){
                    Beam(V(i*7.32f,-2,37.81f),V(i*5.13f,99,27.17f),.35f,0x7fb5a5);
                }
                // Round coin medallion with an open square center.
                Vector3 Coin(int i,bool outer){
                    float a=i*Mathf.PI/16,c=Mathf.Cos(a),b=Mathf.Sin(a);
                    float r=outer?8.4f:2.61f/Mathf.Max(Mathf.Abs(b),Mathf.Abs(c));
                    float y=84+r*b;
                    return V(r*c,y,38.5f-y*.10476f);
                }
                for(int i=0;i<32;i++){
                    var a=Coin(i,true);var b=Coin(i+1,true);
                    Quad(a,b,Coin(i+1,false),Coin(i,false),0xbfa06a);
                    Beam(a,b,.37f,Gold,0,4);
                    Beam(Coin(i,false),Coin(i+1,false),.22f,0xf2ce84,0,4);
                }
            }
            yaw=saved;
        }
        void SeattleNeedle(){
            // Paired steel members pinch inward before fanning out under the saucer.
            Drum(24,5.4f,4.35f,-4,139,White);
            Drum(32,16,14,-2,6,0x496477,3);
            Drum(32,16.7f,16.45f,6,7,White);
            Drum(32,10.5f,14,28,29.4f,Pale);
            Drum(32,14,14,29.4f,32.8f,0x506975,18);
            Drum(32,14.48f,14.6f,32.8f,33.63f,White);
            for(int leg=0;leg<3;leg++){
                float a=leg*Mathf.PI*2/3;
                var side=Polar(1,0,a+Mathf.PI*.5f);
                var feet=Polar(17,0,a);
                Drum(12,4.3f,3.65f,-3,1.16f,0x9b998e,15,feet.x,feet.z);
                Vector3 Post(float t,int sign){
                    float bend=t-.61f;
                    return Polar(6.66f+(bend>0?53:28)*bend*bend,t*141,a)
                        +side*(sign*(1.47f+8*bend*bend));
                }
                for(int j=0;j<13;j++){
                    float t=j/13f,u=(j+1f)/13;
                    for(int sign=-1;sign<=1;sign+=2){
                        Beam(Post(t,sign),Post(u,sign),1.09f,White,0,8);
                        Beam(Post(t,sign)+side*(sign*.98f),Post(u,sign)+side*(sign*.98f),.15f,Steel);
                    }
                    Beam(Post(t,-1),Post(t,1),.45f,Pale,0,6);
                }
                float track=a+Mathf.PI/3;
                for(int sign=-1;sign<=1;sign+=2){
                    var guide=Polar(5.32f,0,track+sign*.19f);
                    Beam(guide,guide+Vector3.up*136,.16f,Dark);
                }
                var car=Polar(5.6f,39+leg*28,track);
                Drum(8,1.49f,1.49f,car.y,car.y+4.7f,0xda9d3e,0,car.x,car.z);
                Drum(8,1.53f,1.53f,car.y+1.3f,car.y+3.82f,Glass,18,car.x,car.z);
            }
            Drum(48,8.8f,20.1f,134,143,White);
            Drum(48,20.3f,21.83f,143,148,0x415663,18);
            Drum(48,22.4f,23.1f,148,149.15f,White);
            Drum(48,19,20.27f,149.15f,154,0x678896,18);
            Drum(48,22,25.8f,154,155.37f,White);
            Drum(48,25.8f,10,155.37f,161.58f,0xd7d8d4);
            Drum(32,10.1f,6,161.58f,163.1f,White);
            for(int j=0;j<48;j++){
                float a=j*Mathf.PI/24;
                Beam(Polar(20.33f,143,a),Polar(21.9f,148,a),.124f,Steel);
                Beam(Polar(22.6f,149,a),Polar(23.11f,152,a),.089f,White);
                Beam(Polar(23.11f,152,a),Polar(23.11f,152,a+Mathf.PI/24),.074f,Steel);
                Beam(Polar(25.79f,155.42f,a),Polar(10,161.61f,a),.14f,White);
                if(j%2==0)Beam(Polar(8.9f,133.88f,a),Polar(20.18f,143,a),.29f,Steel);
            }
            Spire(163,184,2);
        }
        void Observation() {
            if(!far && l.Id=="Needle"){SeattleNeedle();return;}
            bool cn=l.Id=="CN";float h=cn?338:144;
            Drum(16,cn?21:6,6,-4,h,Pale);
            for(int i=0;i<3;i++){
                float a=i*2.0944f;var joint=Polar(cn?14:5,h*.58f,a);
                Beam(Polar(cn?29:17,-3,a),joint,2.7f,White);Beam(joint,Polar(13,h,a),2.7f,White);
            }
            Drum(28,10,24,h-10,h,Steel);Drum(28,24,22,h,h+10,Glass,3);
            Drum(28,23,26,h+10,h+12,Gold,5);Drum(28,26,8,h+12,h+18,White);
            if(cn){Drum(16,8,6,356,451,Pale);Drum(16,10,10,442,452,Glass,3);Spire(452,553.3f,5);}
            else Spire(162,184,2);
        }
        void Gherkin() {
            var a=Ring(24,19,-4);
            for(int i=1;i<=24;i++){
                float t=i/24f;var b=Ring(24,Mathf.Max(.15f,27*Mathf.Sqrt(1-Mathf.Pow((t-.38f)/.62f,2))),t*180,t*2.2f);
                for(int j=0;j<24;j++){
                    int k=(j+1)%24;
                    Quad(a[j],a[k],b[k],b[j],j%4==0?Dark:Glass,3);Beam(a[j],b[k],.2f,Steel,0,3);
                }a=b;
            }
        }
    }
}
