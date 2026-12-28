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
                switch(Id){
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
            if(Id=="Sands")return Math.Abs(p.x*Mathf.Sin(Angle)-p.y*Mathf.Cos(Angle))<45 && p.magnitude<Radius;
            return p.sqrMagnitude<Radius*Radius;
        }
    }

    public sealed partial class Landmark:Form
    {
        public static readonly Mark[] All;
        public static bool UsesReducedMeshBudget(Mark mark) {
            return mark is SurveyMark || mark.Id=="JinMao" || mark.Id=="Burj" || Array.IndexOf(EuropeSet,mark)>=0 || Array.IndexOf(AsiaSet,mark)>=0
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
            SurveyData.Register(sites);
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
            new Mark("Sands","Marina Bay Sands",1.28340,103.86065,177,207,67),
            new Mark("Opera","Sydney Opera House",-33.85679,151.21530,101,65,0),
            new Mark("Colosseum","Colosseum",41.89021,12.49223,96,48,-23),
            new Mark("Taj","Taj Mahal",27.17514,78.04214,68,73),
            new Mark("BOC","Bank of China Tower, Hong Kong",22.279138,114.161554,38,367.4f,22),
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
            new Mark("Sail","Burj Al Arab",25.141434,55.18537,68,321,-60.2f),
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
        readonly Mark l;
        readonly bool far;
        readonly Batch glass;
        public Landmark(Batch batch,Vector3 p,Mark mark,bool distant=false,Batch glazing=null):base(batch,p,mark.Angle){l=mark;far=distant;glass=glazing;}
        void GlassQuad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col) {
            if(far || glass==null)Quad(a,b,c,d,col,3);
            else glass.Face(World(a),World(b),World(c),World(d),col);
        }
        void Spire(float a,float b,float width) {
            Drum(12,width,.3f,a,b,Steel);Drum(8,.58f,.33f,b-1.5f,b,0xff4036,5);
        }
        public void Build() {
            if(l is SurveyMark survey){SurveyBuilding(survey);return;}
            if(TradeModel(m,origin,l,far) || MidtownModel(m,origin,l,far) || HarborModel(m,origin,l,far,glass))return;
            m.Seed=(int)(l.Lat*1000);
            if(BuildEurope() || BuildAsia() || BuildAmericas() || BuildGulf() || BuildAncient() || BuildOrient() || BuildPacific()
               || BuildNYModern() || BuildNYCulture() || BuildBeijingAxis() || BuildBeijingPalace()
               || BuildBeijingCBD() || BuildBeijingNorth() || BuildLondonParis() || BuildAsiaHarbors() || BuildCityCores() || BuildChinaCities())return;
            if(l==Brooklyn){BrooklynBridge();return;}
            switch(l.Id) {
                case "Apple": Campus();break;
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
                case "PingAn": Tapered();break;
                case "CN":case "Needle": Observation();break;
                case "Sands": Marina();break;
                case "Gherkin": Gherkin();break;
                case "BOC": Bank();break;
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
            Drum(8,31,5,-4,247,0x7499aa,3);
            for(int i=0;i<8;i++) {
                float a=i*Mathf.PI/4,hi=309.6f-(i*11%29);
                Vector3 p=Rotate(V(-17,-4,33),a),q=Rotate(V(17,-4,33),a);
                Vector3 c=Rotate(V(4,hi-5,4),a),d=Rotate(V(-3,hi,4),a);
                Quad(p,q,c,d,i%2==0?0x86a7b6:0x638192,3);
                Quad(q,p,d,c,Glass,3);Beam(q,c,.45f,Steel);
            }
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
            Loft(Rect(76,76,-5),Rect(54,54,100),0x426c70,4);
            for(int i=0;i<8;i++) {
                float h=100+i*37;
                Loft(Rect(51,51,h),Rect(62,62,h+37),0x558087,4);
                Box(63,63,h+35,h+37,0x88d4c0,5);
                for(int j=0;j<4;j++)Beam(Rotate(V(25,h,25),j*1.5708f),Rotate(V(33,h+43,33),j*1.5708f),1,Gold);
            }
            Box(35,35,396,437,Glass,4);Box(25,25,437,449,Steel);Spire(449,508,4);
            if(far)return;
            // Eight flared sections. Each curtain-wall rib follows the changing
            // radius rather than projecting straight through the cornices.
            float saved=yaw;
            for(int face=0;face<4;face++){
                yaw=saved+face*Mathf.PI*.5f;
                for(int tier=0;tier<8;tier++){
                    float h=100+tier*37;
                    for(int i=-5;i<=5;i++){
                        float u=i/6f;
                        Beam(V(u*25.5f,h,25.58f),V(u*31,h+36.9f,31.07f),
                            i%3==0?.26f:.135f,0x6aafa8,0,4);
                    }
                    for(int j=1;j<8;j++){
                        float w=25.5f+5.5f*j/8;
                        Box(2*w,.57f,h+j*4.625f-.24f,h+j*4.625f+.12f,0x456966,0,0,w+.04f);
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
                    Box(.43f,.46f,396,437,Steel,0,i*3.91f,17.61f);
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
            for(int i=0;i<6;i++){
                float r=5.72f-.68f*i;
                Drum(16,r,r,449+i*8,450+i*8,0x89b2ae);
            }
        }
        void Tapered() {
            Drum(8,47,29,-5,525,0x8199a6,3);Drum(8,29,7,525,599.1f,Steel,3);
            for(int i=0;i<8;i++) {
                float a=i*.785398f;
                Beam(Polar(47,-2,a),Polar(29,525,a),2.1f,White);
                Beam(Polar(29,525,a),Polar(7,599,a),1,Steel,5);
            }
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
        void Bank() {
            for(int i=0;i<4;i++) {
                float a=i*1.570796f;float h=305-i*59;
                var x=Rotate(V(-24,0,24),a);var y=Rotate(V(24,0,24),a);
                var w=Vector3.up*h;
                Loft(new[]{x,y,Vector3.zero},new[]{x+w,y+w-Vector3.up*48,w},0x496575,3);
                for(int j=0;j<h-55;j+=55)Beam((j%2==0?x:y)+Vector3.up*j,(j%2==0?y:x)+Vector3.up*(j+55),1,White);
                Beam(x,x+w,1.5f,Steel);
            }
            for(int i=0;i<2;i++)Beam(V(-24,300,i*3+21),V(-24,367.4f,i*3+21),.62f,Steel);
        }
        void SkyPark(){
            for(int tower=-1;tower<=1;tower++){
                float x=tower*92;
                Box(58,24,-4,192,0x73909b,4,x);
                Vector3[] Floor(float t,float outboard=0){
                    float arc=1-t;
                    return Rect(58+outboard*2,13+5*arc+outboard*2,196*t-4,x,16+23*arc*arc);
                }
                for(int j=0;j<24;j++){
                    float a=j/24f,b=(j+1)/24f;
                    Loft(Floor(a),Floor(b),0x89a2ac,3,false);
                    Loft(Floor(b-.006f,.42f),Floor(b,.42f),White,0,true);
                    float y=196*b-4;
                    Box(58.4f,1.56f,y-.57f,y,Pale,0,x,-12.56f);
                    for(int i=0;i<=8;i++){
                        float u=x-28+7*i;
                        Beam(V(u,196*a-4,22.6f+2.5f*(1-a)+23*(1-a)*(1-a)),
                             V(u,y,22.6f+2.5f*(1-b)+23*(1-b)*(1-b)),.21f,White,0,4);
                    }
                }
                for(int j=-4;j<=4;j++)Box(.42f,1.6f,-3,192,Steel,0,x+6.82f*j,-12.17f);
                for(int j=0;j<3;j++)Box(42,22,15+21*j,17+21*j,Glass,18,x,18);
            }
            // Two semicircular end caps extend past the outer hotel cores.
            Vector3[] Rim(float y,float radius,float run){
                var ring=new Vector3[34];
                for(int i=0;i<34;i++){
                    float angle=(i%17)*Mathf.PI/16+(i<17?0:Mathf.PI);
                    ring[i]=V(9+(i<17?run:-run)+radius*Mathf.Sin(angle),y,6+radius*Mathf.Cos(angle));
                }
                return ring;
            }
            Loft(Rim(192,19,133),Rim(201,24,143),Pale);
            Loft(Rim(201,24,143),Rim(204,24,143),0x516c77,18);
            Loft(Rim(204,24.35f,143),Rim(205,24.35f,143),White);
            var rail=Rim(206.3f,23.7f,143);
            for(int i=0;i<34;i++){
                Beam(rail[i]-Vector3.up*1.32f,rail[i],.094f,Steel);
                Beam(rail[i],rail[(i+1)%34],.11f,Steel);
            }
            for(int s=-1;s<=1;s+=2)for(int j=-14;j<=14;j++)
                Beam(V(9+j*10,205,6+s*23.7f),V(9+j*10,206.3f,6+s*23.7f),.08f,Steel);
            Box(154,11,205,205.52f,0x5abac6,0,10,-10);
            for(int j=-6;j<=6;j++){
                Box(16,6,205,205.55f,0x638046,0,10+j*20,18);
                Box(14,5,205.55f,207,0x456841,0,10+j*20,18);
                for(int i=0;i<4;i++)Box(2.13f,4.1f,205,205.58f,0xc9b491,0,4+j*20+i*3.6f,1);
            }
        }
        void Marina() {
            if(!far){SkyPark();return;}
            for(int i=-1;i<=1;i++) {
                float x=i*92;
                Box(58,24,-4,192,0x73909b,4,x);
                Loft(Rect(58,18,-4,x,39),Rect(58,13,192,x,16),Steel,3);
            }
            Loft(Rect(307,42,192,10,6),Rect(337,48,204,10,6),Pale);
            Box(333,46,204,206,0x687e4e,0,10,6);Box(152,9,206,207,0x58b4be,0,10,-10);
        }
    }
}
