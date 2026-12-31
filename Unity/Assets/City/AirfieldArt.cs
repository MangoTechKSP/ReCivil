using UnityEngine;

namespace ReCivil
{
    // Local +Z runs from the low-numbered threshold to the high-numbered one.
    // Paint and lamps share one vertex-coloured mesh with the structures.
    public sealed partial class AirfieldArt : Form
    {
        const int Asphalt=0x45484b, Concrete=0x898c8b, Yellow=0xeeb733;
        readonly bool near;
        AirfieldArt(Batch b,bool detail):base(b,Vector3.zero){near=detail;}

        public static void Build(Batch b,float length,float width,string low,string high,
                                 bool lighted,bool primary,bool detail,string ident,
                                 float lowOffset=0,float highOffset=0,bool concrete=false)
        {
            BuildRunway(b,length,width,low,high,lighted,primary,detail,ident,lowOffset,highOffset,concrete,false);
        }

        internal enum Layout { Generic, Daxing, Heathrow, Bay, Haneda, LosAngeles, Kennedy, Changi, HongKong, Paris, Seattle, Frankfurt, Incheon, Schiphol, Pudong, Capital, Sydney, Toronto, Madrid, Taoyuan, Atlanta }
        internal static Layout LayoutFor(string code,string low,string high,float length,float width,
                                         float a,float b,bool concrete){
            if(code=="ZBAD" && concrete && a==0 && b==0 &&
               (DaxingPair(low,high,length,width) || DaxingPair(high,low,length,width)))return Layout.Daxing;
            if(code=="EGLL" && !concrete && Mathf.Abs(width-50)<=.2f &&
               (LondonPair(low,high,length,a,b) || LondonPair(high,low,length,b,a)))return Layout.Heathrow;
            if(code=="KSFO" && !concrete && BaySystems(length,width,low,high,a,b))return Layout.Bay;
            if(code=="KLAX" && concrete && LosAngelesPair(low,high,length,width,a,b))return Layout.LosAngeles;
            if(code=="RJTT" && !concrete && Mathf.Abs(width-61)<=.2f &&
               (HanedaPair(low,high,length,a,b) || HanedaPair(high,low,length,b,a)))return Layout.Haneda;
            if(code=="KJFK" && !concrete && Mathf.Abs(width-61)<.2f &&
               (KennedyPair(low,high,length,a,b) || KennedyPair(high,low,length,b,a)))return Layout.Kennedy;
            if(code=="VHHH" && !concrete && Mathf.Abs(width-60)<=.2f &&
               (HongKongPair(low,high,length,a,b) || HongKongPair(high,low,length,b,a)))return Layout.HongKong;
            if(code=="WSSS" && !concrete && Mathf.Abs(width-60)<.1f &&
               (ChangiPair(low,high,length,a,b) || ChangiPair(high,low,length,b,a)))return Layout.Changi;
            if(code=="LFPG" && (ParisPair(low,high,length,width,a,b,concrete) ||
                                ParisPair(high,low,length,width,b,a,concrete)))return Layout.Paris;
            if(code=="KSEA" && !concrete && a==0 && b==0 && Mathf.Abs(width-45.7f)<.1f &&
               (SeattlePair(low,high,length) || SeattlePair(high,low,length)))return Layout.Seattle;
            if(code=="EDDF" && a==0 && b==0 &&
               (FrankfurtPair(low,high,length,width,concrete) ||
                FrankfurtPair(high,low,length,width,concrete)))return Layout.Frankfurt;
            if(code=="RKSI" && !concrete && a==0 && b==0 && Mathf.Abs(width-60)<.1f &&
               (IncheonPair(low,high,length) || IncheonPair(high,low,length)))return Layout.Incheon;
            if(code=="EHAM" && !concrete &&
               (SchipholPair(low,high,length,width,a,b) || SchipholPair(high,low,length,width,b,a)))
                return Layout.Schiphol;
            if(code=="ZSPD" && concrete && a==0 && b==0 && Mathf.Abs(width-60)<.1f &&
               (PudongPair(low,high,length) || PudongPair(high,low,length)))return Layout.Pudong;
            if(code=="ZBAA" && a==0 && b==0 &&
               (CapitalPair(low,high,length,width,concrete) || CapitalPair(high,low,length,width,concrete)))
                return Layout.Capital;
            if(code=="YSSY" && !concrete && Mathf.Abs(width-45.1f)<.05f &&
               (SydneyPair(low,high,length,a,b) || SydneyPair(high,low,length,b,a)))return Layout.Sydney;
            if(code=="CYYZ" && !concrete && Mathf.Abs(width-61)<.05f &&
               (TorontoPair(low,high,length,a,b) || TorontoPair(high,low,length,b,a)))return Layout.Toronto;
            if(code=="LEMD" && !concrete && Mathf.Abs(width-60)<.05f &&
               (MadridPair(low,high,length,a,b) || MadridPair(high,low,length,b,a)))return Layout.Madrid;
            if(code=="RCTP" && concrete && Mathf.Abs(width-60)<.05f &&
               (TaoyuanPair(low,high,length,a,b) || TaoyuanPair(high,low,length,b,a)))return Layout.Taoyuan;
            if(code=="KATL" && concrete && Mathf.Abs(width-45.7f)<.05f &&
               (AtlantaPair(low,high,length,a,b) || AtlantaPair(high,low,length,b,a)))return Layout.Atlanta;
            return Layout.Generic;
        }

        // Keep the light mesh and the vegetation clearance at the same station
        // even if the optional catalogue fails to load. Departure-only 11L has
        // painted bars but no optical bank.
        internal static PapiGuide SiteGuide(Layout layout,string id,PapiGuide g,bool lit){
            if(layout==Layout.Madrid && (!lit || !MadridArrival(id)))return new PapiGuide{Side='-'};
            if(layout==Layout.Schiphol && (!lit || id=="18L" || id=="36L"))return new PapiGuide{Side='-'};
            if((layout==Layout.Atlanta || layout==Layout.Taoyuan || layout==Layout.Toronto || layout==Layout.Sydney || layout==Layout.Capital || layout==Layout.Pudong || layout==Layout.Incheon) && !lit)return new PapiGuide{Side='-'};
            if(layout==Layout.Frankfurt && (!lit || id=="18" || id=="36"))return new PapiGuide{Side='-'};
            if(layout==Layout.Haneda)return HanedaGuide(id,g,lit);
            if(layout==Layout.Daxing && id=="11L")return new PapiGuide{Side='-'};
            if(layout==Layout.Generic || g.Known || !lit)return g;
            if(layout==Layout.Atlanta)return AtlantaGuide(id);
            if(layout==Layout.Taoyuan)return TaoyuanGuide(id);
            if(layout==Layout.Madrid)return MadridGuide(id);
            if(layout==Layout.Toronto)return TorontoGuide(id);
            if(layout==Layout.Sydney)return SydneyGuide(id);
            if(layout==Layout.Capital)return CapitalGuide(id);
            if(layout==Layout.Pudong)return PudongGuide(id);
            if(layout==Layout.Schiphol)return SchipholGuide(id);
            if(layout==Layout.Incheon)return IncheonGuide(id);
            if(layout==Layout.Frankfurt)return FrankfurtGuide(id);
            if(layout==Layout.Seattle)return SeattleGuide(id);
            if(layout==Layout.Paris)return ParisGuide(id);
            if(layout==Layout.Changi)return ChangiGuide(id);
            if(layout==Layout.Kennedy)return KennedyGuide(id);
            if(layout==Layout.LosAngeles)return LosAngelesGuide(id);
            if(layout==Layout.HongKong)return HongKongGuide(id);
            float station=layout==Layout.Daxing?DaxingStation(id):
                layout==Layout.Heathrow?(id=="09L"?417:id=="27R"?469:420):
                id=="10L"?474.10f:id=="10R"?396.24f:id=="28R"?416.81f:416.97f;
            return new PapiGuide{Count=4,Side='L',Degrees=layout==Layout.Bay && id=="28L"?2.85f:3,Station=station};
        }

        internal static float ApproachSpan(Layout layout,string id){
            if(layout==Layout.Madrid)return MadridArrival(id)?900:0;
            if(layout==Layout.Atlanta)return AtlantaSpan(id);
            if(layout==Layout.Toronto)return TorontoSpan(id);
            if(layout==Layout.Sydney)return SydneySpan(id);
            if(layout==Layout.Capital || layout==Layout.Taoyuan)return 900;
            if(layout==Layout.Schiphol)return SchipholSpan(id);
            if(layout==Layout.Frankfurt)return id=="18" || id=="36"?0:900;
            if(layout==Layout.Changi || layout==Layout.Paris || layout==Layout.Incheon || layout==Layout.Pudong)return 900;
            if(layout==Layout.Kennedy)return KennedyAlsf(id) || id=="31R"?2400*BayFoot:0;
            if(layout==Layout.LosAngeles || layout==Layout.Seattle)return 2400*BayFoot;
            if(layout==Layout.HongKong)return 900;
            if(layout==Layout.Haneda)return id=="04" || id=="05"?0:id=="23"?870:900;
            if(layout==Layout.Heathrow)return id=="09L"?860:id=="27R"?905:id=="09R"?939:922;
            if(layout==Layout.Bay && (id=="28L" || id=="28R"))return 2400*BayFoot;
            return 0;
        }

        public static void BuildRunway(Batch b,float length,float width,string low,string high,
                                 bool lighted,bool primary,bool detail,string ident,
                                 float lowOffset,float highOffset,bool concrete,bool survey,
                                 PapiGuide from=default,PapiGuide to=default)
        {
            BuildLayout(b,length,width,low,high,lighted,primary,detail,ident,lowOffset,highOffset,concrete,survey,from,to,0);
        }

        internal static void BuildLayout(Batch b,float length,float width,string low,string high,
                                 bool lighted,bool primary,bool detail,string ident,
                                 float lowOffset,float highOffset,bool concrete,bool survey,
                                 PapiGuide from,PapiGuide to,int apronZ,float arrestorRise=0)
        {
            var art=new AirfieldArt(b,detail);
            if(!(lowOffset>=0 && highOffset>=0 && length-lowOffset-highOffset>=400))
                throw new System.ArgumentException("Invalid runway thresholds");
            var layout=LayoutFor(ident,low,high,length,width,lowOffset,highOffset,concrete);
            from=SiteGuide(layout,low,from,lighted);
            to=SiteGuide(layout,high,to,lighted);
            if(layout==Layout.Daxing){
                art.DaxingStrip(length,width,low,high,lighted,from,to);
                if(primary)art.Concourse(length,width,ident,low,survey,apronZ);
                return;
            }
            if(ident=="KTTS"){
                float usable=length-lowOffset-highOffset;
                art.Approach(length,width,lowOffset,highOffset,false,
                    from.Resolve(lighted,usable),to.Resolve(lighted,usable));
                ShuttleLanding.Build(b,length,width,detail,low=="33");
                return;
            }
            if(layout==Layout.Kennedy){
                art.KennedyStrip(length,width,low,high,lowOffset,highOffset,lighted);
                art.Approach(length,width,lowOffset,highOffset,false,from,to,KennedySector(low),KennedySector(high));
            }else if(layout==Layout.Atlanta){
                art.AtlantaStrip(length,width,low,high,lowOffset,highOffset,lighted,from,to);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.Taoyuan){
                art.TaoyuanStrip(length,width,low,high,lowOffset,highOffset,lighted,from,to);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.Madrid){
                art.MadridStrip(length,width,low,high,lowOffset,highOffset,lighted,from,to,arrestorRise);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.Toronto){
                art.TorontoStrip(length,width,low,high,lowOffset,highOffset,lighted,from,to);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.Sydney){
                art.SydneyStrip(length,width,low,high,lowOffset,highOffset,lighted,from,to);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.Capital){
                art.CapitalStrip(length,width,low,high,lighted,from,to);
                art.Approach(length,width,0,0,false,from,to);
            }else if(layout==Layout.Pudong){
                art.PudongStrip(length,width,low,high,lighted,from,to);
                art.Approach(length,width,0,0,false,from,to);
            }else if(layout==Layout.Schiphol){
                art.SchipholStrip(length,width,low,high,lowOffset,highOffset,lighted,from,to);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.Incheon){
                art.IncheonStrip(length,width,low,high,lighted,from,to);
                art.Approach(length,width,0,0,false,from,to);
            }else if(layout==Layout.Frankfurt){
                art.FrankfurtStrip(length,width,low,high,lighted,from,to);
                if(low!="18" && low!="36")art.Approach(length,width,0,0,false,from,to);
            }else if(layout==Layout.Seattle){
                art.SeattleStrip(length,width,low,high,lighted,from,to);
                art.Approach(length,width,0,0,false,from,to);
            }else if(layout==Layout.Paris){
                art.ParisStrip(length,width,low,high,lowOffset,highOffset,lighted);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.Changi){
                art.ChangiStrip(length,width,low,high,lowOffset,highOffset,lighted);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.Haneda){
                art.HanedaStrip(length,width,low,high,lighted,lowOffset,highOffset);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.HongKong){
                art.HongKongStrip(length,width,low,high,lowOffset,highOffset,lighted);
                art.Approach(length,width,lowOffset,highOffset,false,from,to);
            }else if(layout==Layout.LosAngeles){
                art.LosAngelesStrip(length,width,low,high,lowOffset,highOffset,lighted);
                float usable=length-lowOffset-highOffset;
                art.Approach(length,width,lowOffset,highOffset,false,
                             from.Resolve(lighted,usable),to.Resolve(lighted,usable));
            }else if(layout==Layout.Heathrow){
                art.HeathrowStrip(length,width,low,high,lighted,lowOffset,highOffset,from,to);
                // The site-specific threshold already includes the two green wing bars.
                float usable=length-lowOffset-highOffset;
                art.Approach(length,width,lowOffset,highOffset,false,
                             from.Resolve(lighted,usable),to.Resolve(lighted,usable));
            }else if(layout==Layout.Bay && lighted){
                // Keep all existing bay paint. Replace only the generic light rows.
                art.Strip(length,width,low,high,false,lowOffset,highOffset,concrete,ident);
                bool west=lowOffset==0;
                art.BayLighting(length,width,west?1:-1,(west?low:high)=="10L",west?highOffset:lowOffset);
                float usable=length-lowOffset-highOffset;
                art.Approach(length,width,lowOffset,highOffset,false,
                             from.Resolve(true,usable),to.Resolve(true,usable));
            }else{
                art.Strip(length,width,low,high,lighted,lowOffset,highOffset,concrete,ident);
                art.Approach(length,width,lowOffset,highOffset,lighted,from,to);
            }
            if(primary)art.Concourse(length,width,ident,low,survey,apronZ);
        }

        void Patch(float x,float z,float w,float d,int color,float y=.036f,int style=0)
        {
            float a=x-w/2,b=x+w/2,c=z-d/2,e=z+d/2;
            m.Face(V(a,y,c),V(a,y,e),V(b,y,e),V(b,y,c),color,style);
        }

        static float Aim(float usable)=>Mathf.Min(usable*.21f,328);

        // Chevron arms on the portion of pavement before the landing threshold.
        void Arrows(int s,float limit,float offset,float width)
        {
            if(offset<6)return;
            Patch(0,s*(limit-offset),width-2,2.1f,White,.055f);
            if(!near || offset<19)return;
            int count=Mathf.Max(1,Mathf.FloorToInt(offset/62));
            float step=(offset-4)/count,head=Mathf.Min(8,step*.38f);
            float w=Mathf.Min(2.25f,width*.12f);
            for(int i=0;i<count;i++){
                float tip=s*(limit-offset+3+i*step);
                float baseZ=tip+s*head;
                Chevron(-1);Chevron(1);
                void Chevron(int t){
                    Vector3 aa=V(-.39f,.051f,tip),bb=V(t*w-.39f,.051f,baseZ),dx=Vector3.right*.78f;
                    if(s>0)m.Face(aa,bb,bb+dx,aa+dx,White);
                    else m.Face(bb,aa,aa+dx,bb+dx,White);
                }
                if(step>26){
                    float shaft=Mathf.Min(30,step-head-4);
                    Patch(0,baseZ+s*shaft/2,.7f,shaft,White,.05f);
                }
            }
        }

        void Strip(float length,float width,string low,string high,bool lighted,
                   float lowOffset,float highOffset,bool concrete,string ident)
        {
            float limit=length/2,edge=width/2,usable=length-lowOffset-highOffset;
            float aim=Aim(usable);
            bool bay=ident=="KSFO" && !concrete && width>=60 && width<=62 && usable>=3200 &&
                (BayPair(low,high,lowOffset,highOffset) || BayPair(high,low,highOffset,lowOffset));
            Box(width+7,length,-2,-.045f,0x696864);
            Patch(0,0,width,length,concrete?0x878681:bay?0x83868a:Asphalt,0,bay?55:0);
            if(near && concrete){
                // Saw-cut panel joints remain in the shared runway batch.
                for(float x=0;x<edge-1;x+=7.5f){
                    Patch(x,0,.075f,length,0x61605c,.007f);
                    if(x>0)Patch(-x,0,.075f,length,0x61605c,.007f);
                }
                for(float z=-limit+8;z<limit-.2f;z+=12)
                    Patch(0,z,width,.08f,0x66645f,.008f);
            }
            for(int s=-1;s<=1;s+=2){
                float offset=s<0?lowOffset:highOffset,end=limit-offset;
                if(bay)BayEnd(s<0?low:high,-s,end,width,offset);
                else Arrows(s,limit,offset,width);
                Patch(s*(edge-.55f),0,.85f,length,White);
                if(near){
                    if(!bay)for(int j=0;j<4;j++)
                        for(int t=-1;t<=1;t+=2)
                            Patch(t*(width*.105f+j*.42f),s*(end-aim-usable*.075f+j*6),.38f,
                                usable*(.22f-.0175f*j),j==1?0x2c2e30:0x37393b,.014f);
                    if(lighted)for(float z=0;z<limit-12;z+=60){
                        if(z==0 && s<0)continue;
                        for(int t=-1;t<=1;t+=2)
                            Patch(t*(edge+1.2f),s*z,.92f,.92f,z>limit-500?0xffcb64:White,.17f,5);
                    }
                }
                int count=width>=55?8:width>=40?6:width>=28?4:3;
                float pitch=(edge-1.5f)/(count+.5f);
                if(!bay)for(int t=-1;t<=1;t+=2){
                    if(near)for(int i=0;i<count;i++)
                        Patch(t*pitch*(i+1),s*(end-21),pitch*.58f,29,White);
                    Patch(t*width*.23f,s*(end-aim),Mathf.Min(6,width*.13f),43,White);
                    if(near)for(int k=1;k<=5;k++){
                        float mark=150*k;
                        if(mark>usable*.5f-100 || Mathf.Abs(mark-aim)<62)continue;
                        for(int j=0;j<3-(k-1)/2;j++)
                            Patch(t*width*(.17f+.052f*j),s*(end-mark),width*.032f,22,White);
                    }
                }
                if(near){
                    if(!bay)Designator(s<0?low:high,-s,end,width);
                    if(lighted)for(int j=-5;j<=5;j++){
                        Patch(j*width*.085f,s*(end-2),.85f,.9f,0x65ff96,.13f,5);
                        Patch(j*width*.085f,s*(limit-.4f),.85f,.9f,0xff3822,.13f,5);
                    }
                }else if(!bay)Patch(0,s*(end-18),width*.83f,23,0xc0bfba);
            }
            if(bay)BayCentreline(-limit+lowOffset,limit-highOffset,low,high);
            else for(float z=-limit+lowOffset+115;z<limit-highOffset-100;z+=60)
                Patch(0,z,.92f,30,White);
        }

        // KSFO only. AC 150/5340-1M figures A-1, A-6 and A-7 use feet.
        // The runway ends, including the displaced portions, remain the deck limits.
        const float BayFoot=.3048f;
        static bool BayPair(string west,string east,float start,float stop)=>
            start==0 && Mathf.Abs(stop-300*BayFoot)<.1f &&
            ((west=="10L" && east=="28R") || (west=="10R" && east=="28L"));

        void BayEnd(string id,int dir,float end,float width,float offset)
        {
            bool east=offset>0;
            float ft=BayFoot;
            // Local stations increase into the runway from the landing threshold.
            Vector3 Point(float x,float z)=>V(dir*ft*x,.036f,dir*(ft*z-end));
            void Rect(float x,float z,float w,float d)=>
                Patch(dir*ft*(x+w/2),dir*(ft*(z+d/2)-end),ft*w,ft*d,White);
            void Band(float x,float z,float w,float h,float dx)=>
                m.Face(Point(x,z),Point(x+dx,z+h),Point(x+dx+w,z+h),Point(x+w,z),White);
            void Arrow(float x,float tip){
                // Both arms meet along the inside of the point, without doubled faces.
                Vector3 point=Point(x,tip),v=Point(x,tip-18);
                m.Face(Point(x-9,tip-45),point,v,Point(x-6,tip-45),White);
                m.Face(Point(x+6,tip-45),v,point,Point(x+9,tip-45),White);
            }

            BayOverrun(id,dir,end+offset,width);
            Patch(0,dir*(5*ft-end),width-2,10*ft,White);
            if(east){
                for(int i=-3;i<=3;i+=2)Arrow(i*width/(8*ft),-5);
                Arrow(0,-100);
                Rect(-.75f,-220,1.5f,80);
            }
            for(int t=-1;t<=1;t+=2){
                for(int i=0;i<8;i++)Rect(t*(8.625f+i*11.5f)-2.875f,20,5.75f,150);
                Rect(t*51-15,1020,30,150);
                // The 2022 and 2024 NAIP frames show aiming blocks only on 10R.
                if(near && id!="10R")for(int k=1;k<=6;k++){
                    if(k==2)continue;
                    for(int j=0;j<3-(k-1)/2;j++)Rect(t*(39+j*11)-3,500*k+20,6,75);
                }
            }

            // Stacked suffix and number. The 7 ft '1' shifts the zero across centre.
            Rect(-10,210,5,60);
            if(id[2]=='L')Rect(-5,210,15,10);
            else{
                Rect(-5,260,15,10); Rect(-5,235,15,10); Rect(5,245,5,15);
                Band(5,210,5,25,-5);
            }
            if(east){
                Rect(-27.5f,290,20,10); Rect(-27.5f,300,5,7);
                Band(-27.5f,307,5,23,15);
                Rect(-12.5f,330,5,10); Rect(-27.5f,340,20,10); Rect(-27.5f,334,5,6);
                Rect(7.5f,290,20,10); Rect(7.5f,340,20,10);
                for(int i=0;i<2;i++){
                    float x=7.5f+i*15;
                    Rect(x,300,5,18); Rect(x,328,5,12);
                }
                m.Face(Point(7.5f,318),Point(12.5f,323),Point(22.5f,323),Point(27.5f,318),White);
                m.Face(Point(12.5f,323),Point(7.5f,328),Point(27.5f,328),Point(22.5f,323),White);
            }else{
                Rect(-19,290,5,60); Rect(-21,340,2,8);
                m.Tri(Point(-21,348),Point(-19,350),Point(-19,348),White);
                Rect(1,290,20,10); Rect(1,340,20,10);
                Rect(1,300,5,40); Rect(16,300,5,40);
            }
            if(near)BayRubber(id,dir,end);
        }

        void BayCentreline(float start,float finish,string low,string high)
        {
            // Hold 120 ft strokes and 80 ft gaps from both designators. Take up
            // the length difference gradually in the six central repetitions.
            float a=start+390*BayFoot,b=finish-390*BayFoot;
            float step=200*BayFoot,dash=120*BayFoot;
            int n=Mathf.CeilToInt((b-a+80*BayFoot)/step);
            float delta=(n*step-80*BayFoot-(b-a))/6;
            for(int i=0;i<n;i++){
                float correction=i>=(n-6)/2 && i<(n-6)/2+6?delta:0;
                float d=dash-correction*.6f;
                float z=a+d/2;
                float station=high=="28R"?finish-z:low=="28R"?z-start:-1;
                int ink=near && station>190 && station<920?0xa8a9a6:White;
                Patch(0,z,3*BayFoot,d,ink);
                a+=step-correction;
            }
        }

        void BayOverrun(string id,int dir,float limit,float width)
        {
            // Visual pavement beyond the end, with no extension of the usable strip.
            // Approximate extents and repeat counts from SFO NAIP, May 2022/2024.
            int n=id=="10L"?8:id=="10R"?7:3;
            float pitch=100*BayFoot,depth=n==3?100:n==8?265:230;
            Patch(0,-dir*(limit+depth/2),width,depth,id=="10R"?0x7c7976:0x595c60,0);
            Vector3 Line(float x,float z)=>V(dir*x,.036f,-dir*(limit+z));
            for(int i=0;i<n;i++){
                float z=(i+.5f)*pitch+(n==3?4:0);
                float w=Mathf.Min(width*.5f-1.8f,depth-z-1.4f);
                m.Face(Line(0,z),Line(w,z+w),Line(w,z+w+1.25f),Line(0,z+1.25f),Yellow);
                m.Face(Line(-w,z+w),Line(0,z),Line(0,z+1.25f),Line(-w,z+w+1.25f),Yellow);
            }
        }

        void BayRubber(string id,int dir,float end)
        {
            // NAIP shows a broad, heavily used 28R, a lighter 28L and faint
            // reciprocal tracks. Nested tapered bands keep paint on top.
            bool east=id[0]=='2',heavy=id=="28R";
            float extent=heavy?1220:east?965:820;
            float first=heavy?100:east?118:78;
            void Streak(float x,float z,float width,float length,float shift,float y,int color){
                Vector3 P(float u,float v)=>V(dir*u,y,dir*(z+v-end));
                float mid=length*.17f,tail=length*.68f;
                Vector3 a=P(x-.018f*width,0),b=P(x+.018f*width,0);
                Vector3 c=P(x-.5f*width,mid),d=P(x+.5f*width,mid);
                Vector3 e=P(x+shift-.47f*width,tail),f=P(x+shift+.47f*width,tail);
                Vector3 g=P(x+shift-.08f*width,length),h=P(x+shift+.08f*width,length);
                m.Face(a,c,d,b,color); m.Face(c,e,f,d,color); m.Face(e,g,h,f,color);
            }
            Streak(0,first,23,extent,.24f,.006f,heavy?0x6c7076:east?0x787b7e:0x808286);
            if(!east)return;
            Streak(.1f,first+24,18,extent-84,-.19f,.011f,heavy?0x56595f:0x696c70);
            for(int side=-1;side<=1;side+=2){
                Streak(side*4.5f,first+47+side*11,7.3f,extent-138,side*.43f,.016f,heavy?0x464a50:0x5b5f64);
                for(int j=0;j<6;j++){
                    float start=first+32+(j*137+side*33)%111;
                    Streak(side*(1.8f+j*1.39f),start,.49f+j%3*.17f,extent*.45f+j*23,
                        -.23f*side,.020f,j%2==0?(heavy?0x373b42:0x50545a):(heavy?0x474b52:0x606469));
                }
            }
        }


        // Seven strokes numbered clockwise from the top with a central crossbar.
        static readonly int[] Digits={63,6,91,79,102,109,125,7,127,111};
        void Designator(string id,int dir,float end,float width)
        {
            float scale=Mathf.Min(1,width/22);
            if(string.IsNullOrEmpty(id))return;
            if(id.Length==1 || !char.IsDigit(id[1]))id="0"+id;
            for(int i=0;i<id.Length;i++){
                char c=id[i];
                if((c<'0' || c>'9') && c!='L' && c!='R' && c!='C')continue;
                int mask=c=='L'?56:c=='C'?57:c=='R'?115:Digits[c-'0'];
                float x=i==2?0:(i==0?-4.3f:4.3f)*scale;
                float z=i==2?52:76;
                for(int j=0;j<7;j++){
                    if((mask & (1<<j))==0)continue;
                    bool horizontal=j==0 || j==3 || j==6;
                    float dx=horizontal?0:(j<=2?2.55f:-2.55f);
                    float dz=j==0?8:j==3?-8:j==6?0:j==1||j==5?4:-4;
                    Patch(dir*(x+dx*scale),dir*(z+dz-end),(horizontal?6.5f:1.4f)*scale,
                          horizontal?1.65f:6.35f,White);
                }
                if(c=='R')for(int j=0;j<8;j++)
                    Patch(dir*(j*.36f)*scale,dir*(z-j-1-end),1.4f*scale,1f,White,.052f);
            }
        }

        // Hub-specific silhouettes, compressed to the procedural apron footprint.
        bool HubRoof(string id,float span,int bays)
        {
            switch(id){
                case "KDEN":
                    Jeppesen(span);
                    return true;
                case "ZBAD":
                    // Six copper lobes rise to a central glazed oculus.
                    int sides=near?72:24;
                    var edge=Ring(sides,1,17.1f);
                    var shoulder=Ring(sides,1,25);
                    var well=Ring(sides,9,33,0,2.3f,264);
                    for(int i=0;i<sides;i++){
                        float angle=-2*Mathf.PI*i/sides;
                        float lobe=Mathf.Pow(.5f+.5f*Mathf.Cos(6*angle),2);
                        Vector3 d=V(42*Mathf.Cos(angle),0,span*.49f*Mathf.Sin(angle));
                        edge[i]=V(264,17.1f,0)+d*(.52f+.48f*lobe);
                        shoulder[i]=V(264,24+4*lobe,0)+d*(.36f+.29f*lobe);
                    }
                    Loft(edge,shoulder,0xc59360,0,false);
                    Loft(shoulder,well,0xe1b377,0,false);
                    Loft(well,Ring(sides,7,34,0,2.3f,264),0x547a87,3);
                    // Feathered light strips and swept supports beneath the six radial tips.
                    for(int i=0;i<sides;i+=sides/6){
                        var outer=edge[i];var inner=well[i];var bend=shoulder[i];
                        var cross=Vector3.Cross(Vector3.up,outer-inner).normalized;
                        var lift=Vector3.up*.44f;
                        Quad(outer+lift+cross*.33f,bend+lift+cross*1.75f,
                             bend+lift-cross*1.75f,outer+lift-cross*.33f,0x4b7e89);
                        Quad(bend+lift+cross*1.75f,inner+lift+cross*.81f,
                             inner+lift-cross*.81f,bend+lift-cross*1.75f,0x4b7e89);
                        if(!near)continue;
                        for(int side=-1;side<=1;side+=2){
                            Beam(outer+lift+side*cross*.33f,bend+lift+side*cross*1.75f,.17f,White,0,4);
                            Beam(bend+lift+side*cross*1.75f,inner+lift+side*cross*.81f,.17f,White,0,4);
                            var root=outer+cross*(side*2.7f);
                            var knee=root+V((264-root.x)*.09f,-7,-.04f*root.z);
                            Beam(root,knee,.72f,White,0,6);
                            Beam(knee,V(root.x,0,root.z),.51f,Pale,0,6);
                        }
                    }
                    return true;
                case "EGLL":
                    // Shallow T5 vault, exposed arch ends and forked outriggers.
                    int steps=near?16:8;
                    float end=span/2+2;
                    for(int j=0;j<steps;j++){
                        float u=2f*j/steps-1,v=2f*(j+1)/steps-1;
                        var a=V(264+34*u,29-11*u*u,-end);
                        var b=V(264+34*v,29-11*v*v,-end);
                        var dz=V(0,0,2*end);
                        Quad(a,a+dz,b+dz,b,j==steps/2 || j==steps/2-1?Glass:0xc4cfd5);
                        Quad(V(a.x,16.8f,-end),a,b,V(b.x,16.8f,-end),Glass,3);
                        Quad(V(b.x,16.8f,end),b+dz,a+dz,V(a.x,16.8f,end),Glass,3);
                        if(near)for(int k=0;k<=bays;k++){
                            Vector3 offset=V(0,.18f,2*end*k/bays);
                            Beam(a+offset,b+offset,.28f,White,0,4);
                        }
                    }
                    if(near)for(int k=0;k<bays;k++)for(int side=-1;side<=1;side+=2){
                        float z=44*(k+.5f)-span/2;
                        var foot=V(264+side*36,0,z);
                        Beam(foot,foot+V(-side*2,18,10),.55f,White);
                        Beam(foot,foot+V(-side*2,18,-10),.55f,White);
                    }
                    return true;
                case "OMDB":
                    // Tapered silver shell with a recessed longitudinal skylight.
                    int count=near?40:12;
                    float radius=span*.495f;
                    var shell=Ring(count,34,17.1f,0,radius/34,264);
                    for(int j=1;j<=4;j++){
                        float a=j*.31f,r=34*Mathf.Cos(a);
                        var next=Ring(count,r,17.1f+18*Mathf.Sin(a),0,radius/34,264);
                        Loft(shell,next,j==1?0x476979:0xc7ccce,0,false);
                        if(near)for(int k=0;k<count;k+=2)
                            Beam(shell[k],next[k],.32f,White,0,5);
                        shell=next;
                    }
                    Loft(shell,Ring(count,8,33,0,radius/34,264),0x507689,3);
                    return true;
                case "KJFK": FlightCenter(span);return true;
                case "WSSS": Jewel(span);return true;
                case "RJTT": WaveHall(span,bays);return true;
                case "LFPG": BoardingPier(span,bays);return true;
                case "YSSY": NorthLights(span,bays);return true;
                case "ZBAA": CapitalDragon(span);return true;
                case "KLAX": PacificGateway(span,bays);return true;
                case "EDDF": FrankfurtRailHall(span);return true;
                case "RKSI": IncheonWings(span);return true;
                case "LTFM": IstanbulVaults(span,bays);return true;
                case "KIAD": DullesCanopy(span,bays);return true;
                case "LEMD": BarajasBays(span,bays);return true;
                case "OTHH": HamadShell(span);return true;
                case "VTBS": BangkokPier(span,bays);return true;
                default:return false;
            }
        }

        // Denver: 34 mast locations, with scalloped seams halfway between
        // neighboring caps. Each ridge runs through two tension stations.
        void Jeppesen(float span)
        {
            float pitch=span/17;
            for(int i=0;i<17;i++)for(int side=-1;side<=1;side+=2){
                float x=264+side*16,z=(i-8)*pitch;
                float peak=33+6*Mathf.Cos((i-8)*.42f)+((i&1)==0?2:0);
                var baseLoop=Rect(32,pitch,18,x,z);
                var neck=Rect(7,pitch*.23f,22+(peak-30)*.4f,x,z);
                var cap=Rect(.78f,.78f,peak,x,z);
                if(near){
                    // Insert four raised saddles between the corners.
                    Vector3[] Saddle(Vector3[] ring,float rise){
                        var loop=new Vector3[8];
                        for(int k=0;k<4;k++){
                            loop[2*k]=ring[k];
                            loop[2*k+1]=(ring[k]+ring[(k+1)%4])*.5f+Vector3.up*rise;
                        }
                        return loop;
                    }
                    var rim=Saddle(baseLoop,1.6f);var mid=Saddle(neck,1.05f);
                    for(int k=0;k<8;k++){
                        int edge=k/2;
                        if((edge==0 && i==16) || (edge==2 && i==0) ||
                           (edge==1 && side==1) || (edge==3 && side==-1))
                            Skirt(rim[k],rim[(k+1)%8]);
                    }
                    Loft(rim,mid,0xe5e7e2,0,false);
                    Loft(mid,Saddle(cap,0),0xf7f6ec,0,false);
                    Beam(V(x,peak-.2f,z),V(x,peak+2.7f,z),.135f,Dark,0,4);
                    for(int j=0;j<4;j+=2){
                        Beam(baseLoop[j],neck[j],.12f,Steel,0,3);
                        Beam(neck[j],cap[j],.12f,Steel,0,3);
                    }
                }else{
                    int outerSide=side==1?1:3;
                    Skirt(baseLoop[outerSide],baseLoop[(outerSide+1)%4]);
                    if(i==0)Skirt(baseLoop[2],baseLoop[3]);
                    if(i==16)Skirt(baseLoop[0],baseLoop[1]);
                    Loft(baseLoop,neck,0xe5e7e2,0,false);
                    Loft(neck,cap,White);
                }
            }
        }

        // A four-part shell with pointed wing tips and narrow glazed seams.
        static Vector3 Wing(float u,float v,float span)
        {
            float tip=Mathf.Abs(v);
            float crown=14*(1-u*u)*(1-v*v);
            return V(264+u*(36-24*tip*tip),18+crown+17*tip*tip*(1-.55f*u*u),
                     v*span*.36f);
        }

        void FlightCenter(float span)
        {
            int steps=near?16:8;
            for(int i=0;i<steps;i++)for(int j=0;j<steps;j++){
                float u=2f*i/steps-1,v=2f*j/steps-1,d=2f/steps;
                Vector3 a=Wing(u,v,span),b=Wing(u,v+d,span);
                Vector3 c=Wing(u+d,v+d,span),e=Wing(u+d,v,span);
                Quad(a,b,c,e,0xf0eee5);
                if(near){
                    if(i==steps/2)Beam(a,b,.68f,0x437183,0,5);
                    if(j==steps/2)Beam(a,e,.68f,0x437183,0,5);
                }
                if(i==0)Skirt(a,b);
                if(i==steps-1)Skirt(c,e);
                if(j==0)Skirt(e,a);
                if(j==steps-1)Skirt(b,c);
            }
            for(int sign=-1;sign<=1;sign+=2){
                float z=sign*span*.427f;
                Loft(Rect(17,span*.11f,17.04f,264,z),Rect(12,span*.1f,21,264,z),0xb5362b);
            }
        }

        void Skirt(Vector3 a,Vector3 b)
        {
            Quad(V(b.x,16.85f,b.z),b,a,V(a.x,16.85f,a.z),0x446271,3);
        }

        // Offset oculus and triangulated gridshell over a dark cylindrical well.
        void Jewel(float span)
        {
            int sectors=near?32:12,steps=near?8:4;
            float aspect=Mathf.Min(2.45f,span/96);
            var outer=Ring(sectors,37,17.1f,0,aspect,264);
            for(int j=1;j<=steps;j++){
                float phase=j*Mathf.PI/steps;
                float radius=21+16*Mathf.Cos(phase);
                var inner=Ring(sectors,radius,17.1f+24*Mathf.Sin(phase),0,aspect,264,5*j/(float)steps);
                Loft(outer,inner,j==steps?0x275266:0x70a2ae,3,false);
                if(near)for(int i=0;i<sectors;i++){
                    int k=(i+1)%sectors;
                    Beam(outer[i],inner[k],.12f,White,0,3);
                    if((i&1)==0)Beam(outer[i],inner[i],.16f,Steel,0,3);
                }
                outer=inner;
            }
            // Dark catchment and narrowing rain curtain below the offset oculus.
            Drum(sectors,5.02f,5.02f,17.03f,17.14f,0x23414b,0,264,5,aspect);
            Drum(sectors,1.33f,3.65f,17.14f,25,0x84b8c5,0,264,5,aspect);
            if(near)for(int k=0;k<16;k++){
                float a=k*Mathf.PI/8;
                Vector3 Fall(float y,float r)=>V(264+r*Mathf.Cos(a),y,5+r*aspect*Mathf.Sin(a));
                Beam(Fall(17.15f,1.4f),Fall(25,3.72f),.085f,0xb6dbe7,0,3);
            }
            // Stepped planted terraces at the ends of the glazed atrium.
            for(int side=-1;side<=1;side+=2)for(int i=0;i<3;i++){
                float z=side*(37*aspect+9+i*10);
                Box(40-i*5,8,17,18+i*1.45f,0x456a54,0,264,z);
                if(near)for(int j=-2;j<=2;j++){
                    float x=264+(7-i)*j,y=18+i*1.45f;
                    Drum(5,1.06f,1.9f,y,y+1.9f,0x3b6144,0,x,z);
                    Drum(5,1.9f,.42f,y+1.9f,y+3.43f,0x557851,0,x,z);
                }
            }
        }

        void WaveHall(float span,int bays)
        {
            // A long ribbon of paired crests above the Haneda gate line.
            int steps=bays*(near?8:3);
            for(int i=0;i<steps;i++){
                float z=span*((float)i/steps-.5f),next=z+span/steps;
                float a=26+5*Mathf.Sin(i*4*Mathf.PI/steps);
                float b=26+5*Mathf.Sin((i+1)*4*Mathf.PI/steps);
                var p=V(229,a,z);var q=V(229,b,next);
                var r=V(262,25,next);var s=V(262,25,z);
                Quad(p,q,r,s,White);
                Quad(s,r,V(268,24,next),V(268,24,z),Glass);
                Quad(V(268,24,z),V(268,24,next),V(296,17.1f,next),V(296,17.1f,z),Steel);
                Skirt(p,q);
                if(i==0){Skirt(s,p);Skirt(V(268,24,z),s);Skirt(V(296,17.1f,z),V(268,24,z));}
                if(i==steps-1){Skirt(q,r);Skirt(r,V(268,24,next));Skirt(V(268,24,next),V(296,17.1f,next));}
                if(near && (i&1)==0){
                    Beam(p,s,.26f,White);
                    Beam(p,V(236,7,z),.33f,Steel);
                }
            }
        }

        void BoardingPier(float span,int bays)
        {
            // Paris 2E: ribbed half-ellipse, warm soffit and slotted roof lights.
            int segments=near?16:8;
            float end=span*.5f;
            for(int i=0;i<segments;i++){
                float u=Mathf.PI*i/segments,v=Mathf.PI*(i+1)/segments;
                var a=V(264-32*Mathf.Cos(u),17.2f+22*Mathf.Sin(u),-end);
                var b=V(264-32*Mathf.Cos(v),17.2f+22*Mathf.Sin(v),-end);
                var d=V(0,0,span);
                Quad(a,a+d,b+d,b,i%4==1?0x628698:0xc4b298);
                Skirt(b,a);Skirt(a+d,b+d);
                if(near)for(int j=0;j<=bays;j++){
                    var offset=V(0,.12f,j*44-end*.03f*(2f*j/bays-1));
                    Beam(a+offset,b+offset,.43f,White,0,4);
                }
            }
        }

        void NorthLights(float span,int bays)
        {
            for(int i=0;i<2*bays;i++){
                float z=22*i-span/2;
                var a=V(232,17.1f,z);var b=V(232,25,z+16);var c=V(232,17.1f,z+22);
                var d=V(64,0,0);
                Quad(a,b,b+d,a+d,White);
                Quad(b,c,c+d,b+d,0x508197,3);
                m.Tri(c,b,a,Steel);
                m.Tri(a+d,b+d,c+d,Steel);
                if(near){
                    Beam(b,b+d,.23f,White,0,4);
                    for(int j=0;j<=8;j++)Beam(b+d*(j/8f),c+d*(j/8f),.11f,Steel,0,3);
                }
            }
        }

        // Segment endpoints follow the front and rear eaves, in increasing Z.
        // The edges share vertices geometrically, without overlapping fascia faces.
        void RoofPanel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,
                       bool left,bool right,bool start,bool end)
        {
            Quad(a,b,c,d,tint);
            if(left)Skirt(a,b);
            if(right)Skirt(c,d);
            if(start)Skirt(d,a);
            if(end)Skirt(b,c);
        }

        // Unlike a plinth, an elevated deck also needs a visible underside.
        void TerminalDeck(float left,float right,float z,float depth,float bottom,float top,int tint)
        {
            Box(right-left,depth,bottom,top,tint,0,(left+right)*.5f,z);
            float a=z-depth*.5f,b=z+depth*.5f;
            Quad(V(left,bottom,a),V(right,bottom,a),V(right,bottom,b),V(left,bottom,b),tint);
        }

        // Terminal 1. The 36 by 36 m roof modules rise 6 m, independently
        // of the shared 44 m gate pitch. The last slope covers the kerb.
        void ChekLapKok(float span)
        {
            const int panel=0xd6dddf,lining=0xb4c1c6,frame=0xe8eeeb;
            float lip=near?.72f:0;
            int count=Mathf.RoundToInt(span/36),cuts=near?12:6;
            float pitch=span/count,r=pitch*5/6,end=span/2;
            float Spring(float x)=>24-(x<266?(266-x)*.15f:(x-266)*.22f);
            Box(62,span,-3,4,Dark,0,267);
            // The curtain wall is recessed under a continuous soffit at each side.
            for(int k=0;k<count;k++){
                float start=k*pitch-end;
                Vector3 Arc(float x,int i){
                    int d=i-cuts/2;
                    float t=d==0?0:Mathf.Sign(d)*(.034f+.466f*(Mathf.Abs(d)-1)/(cuts/2-1));
                    float dz=pitch*t;
                    float h=Mathf.Sqrt(r*r-dz*dz)-pitch*2/3+(d==0?.82f:0);
                    float z=i==0?start:i==cuts?(k+1)*pitch-end:start+pitch*.5f+dz;
                    return V(x,Spring(x)+h,z);
                }
                for(int j=0;j<cuts;j++){
                    bool ridge=j==cuts/2 || j==cuts/2-1;
                    var a=Arc(230,j);var b=Arc(230,j+1);
                    var c=Arc(266,j);var d=Arc(266,j+1);
                    var e=Arc(315,j);var f=Arc(315,j+1);
                    int roof=ridge?(j<cuts/2?0x486f83:0x7398a4):panel;
                    Quad(a,b,d,c,roof);
                    Quad(c,d,f,e,roof);
                    void Edge(Vector3 p,Vector3 q,float x){
                        var drop=Vector3.up*lip;
                        var inset=V(x-p.x,Spring(x)-Spring(p.x),0)-drop;
                        var u=p+inset;var v=q+inset;
                        if(near)Quad(p-drop,q-drop,q,p,frame);
                        if(near)Quad(q-drop,p-drop,u,v,lining);
                        Quad(V(x,4,u.z),V(x,4,v.z),v,u,0x456a78,3);
                        if(near && j%2==0)
                            Beam(V(x,4,u.z),u,.13f,Steel,0,4);
                    }
                    Edge(a,b,236);
                    Edge(f,e,298);
                }
                if(!near)continue;
                // Divided roof lanterns follow the change of slope at the spine.
                for(int i=0;i<=10;i++){
                    float x=i<=5?230+i*7.2f:266+(i-5)*9.8f;
                    var lift=Vector3.up*.075f;
                    var ridge=Arc(x,cuts/2)+lift;
                    Beam(Arc(x,cuts/2-1)+lift,ridge,.115f,frame,0,4);
                    Beam(ridge,Arc(x,cuts/2+1)+lift,.115f,frame,0,4);
                }
            }
            // Close the folded ends down to the plinth, leaving the canopy open.
            for(int s=-1;s<=1;s+=2){
                float z=s*end;
                Vector3 P(float x)=>V(x,Spring(x),z);
                void Gable(float x,float y,bool wall){
                    var a=P(s>0?x:y);var b=P(s>0?y:x);
                    var u=a-Vector3.up*lip;var v=b-Vector3.up*lip;
                    if(near)Quad(u,v,b,a,frame);
                    if(wall)Quad(V(u.x,4,z),V(v.x,4,z),v,u,0x527986,3);
                }
                Gable(230,236,false);Gable(236,266,true);
                Gable(266,298,true);Gable(298,315,false);
                if(near){
                    Box(62,.62f,9.05f,9.47f,frame,0,267,z);
                    for(int i=1;i<8;i++){
                        float x=i<=4?236+i*7.5f:266+(i-4)*8;
                        Beam(V(x,4,z),P(x)-Vector3.up*lip,.19f,Steel,0,4);
                    }
                }
            }
            TerminalDeck(297.8f,317,0,span,6.1f,7.1f,0x90989b);
            if(!near)return;
            Box(1.25f,span,9.05f,9.47f,frame,0,235.9f);
            Box(.55f,span,7.1f,8,frame,0,316.7f);
            for(int i=0;i<=count;i++){
                float z=pitch*i-end;
                var head=V(235.8f,13,z);
                Beam(V(235.8f,0,z),head,.45f,frame,0,6);
                Beam(head,V(231,Spring(231)-lip,z),.33f,frame,0,5);
                Beam(head,V(236,Spring(236)-lip,z),.33f,frame,0,5);
                Beam(V(309,0,z),V(309,Spring(309)-lip,z),.51f,Steel,0,6);
                Beam(V(309,9,z),V(314,Spring(314)-lip,z),.3f,frame,0,4);
            }
        }

        // T1 coordinates use the midpoint of 17L/35R in airports.tsv and
        // the bearing toward 17L. OSM way 41128791 and 28 pairs of gate
        // and stand observations are credited in docs/airports.md.
        internal const float PudongX=686.6f,PudongZ=609.75f,PudongHalf=687;

        void Pudong(bool southbound)
        {
            const int blue=0x203f67,trim=0xe1e9e9,glass=0x39657d,metal=0xc4d2db;
            const float gallery=PudongHalf,hall=201,skin=1.08f;
            float sign=southbound?-1:1;
            origin=V(sign*PudongX,0,sign*PudongZ);
            yaw=southbound?Mathf.PI:0;

            void Surface(float x,float end,float a,float b,float y,int tint){
                Quad(V(x,y,a),V(x,y,b),V(end,y,b),V(end,y,a),tint);
            }
            // The stand areas are visual, with no wheel contacts or spawns.
            Surface(-191,-18.5f,-708,708,-.025f,Concrete);
            Surface(18.5f,129,-707,-375,-.025f,Concrete);
            Surface(18.5f,129,375,707,-.025f,Concrete);
            if(near){
                void ServiceLane(float x,float a,float b){
                    Surface(x,x+7,a,b,.008f,0x727779);
                    Surface(x,x+.23f,a,b,.04f,White);
                    Surface(x+6.77f,x+7,a,b,.04f,White);
                    for(float z=a+3;z<b-4;z+=18)
                        Surface(x+3.4f,x+3.6f,z,z+4,.04f,White);
                }
                ServiceLane(-33,-687,687);
                ServiceLane(26,-687,-375);
                ServiceLane(26,375,687);
                for(float z=-684;z<=684;z+=18)Surface(-191,-33,z,z+.1f,-.005f,0x747a7a);
            }
            void Plinth(float lo,float hi,float half,float floor){
                float w=hi-lo,x=(lo+hi)*.5f;
                Box(w,half*2,-3,3.6f,0x999fa1,43,x);
                Box(w,half*2,3.6f,5.4f,0x304f63,44,x);
                Box(w,half*2,5.4f,5.92f,trim,0,x);
                if(floor>6){
                    Box(w,half*2,5.92f,floor-.65f,0x48687c,44,x);
                    Box(w,half*2,floor-.65f,floor,trim,0,x);
                }
            }
            Plinth(-18.5f,18.5f,gallery,5.92f);
            Plinth(63,191,hall,12);

            // R1-R4 support spans follow Wang et al., figs. 2-4. Circular
            // skins pass through both supports and a raised chord midpoint.
            // The extended eaves are outside the measured building lengths.
            void Bow(float x,float span,float y,float top,float rise,float eaveA,float eaveB,
                     float lo,float hi,float floor,float half,int steps,bool canopy=false){
                float dy=top-y;
                float cy=(rise*rise+rise*dy-.25f*(span*span+dy*dy))/(2*rise);
                float cx=(span*span+dy*dy-2*cy*dy)/(2*span);
                float square=cx*cx+cy*cy;
                Vector3 Roof(float u,float z){
                    float dx=u-cx;
                    return V(x+u,y+cy+Mathf.Sqrt(square-dx*dx),z);
                }
                int n=near?steps:steps/2;
                var drop=Vector3.up*skin;
                float end=half+6;
                for(int i=-1;i<=n;i++){
                    float u=i<0?-eaveA:span*i/n;
                    float v=i==n?span+eaveB:span*(i+1)/n;
                    if(v-u<.001f)continue;
                    bool edge=i<0 || i==n;
                    var a=Roof(u,-end);var b=Roof(u,end);
                    var c=Roof(v,end);var d=Roof(v,-end);
                    Quad(a,b,c,d,edge?0x99b5c4:metal,42);
                    if(canopy || edge)Quad(a-drop,d-drop,c-drop,b-drop,blue,40);
                    if(!edge && !canopy){
                        for(int s=-1;s<=1;s+=2){
                            var l=Roof(u,s*half)-drop;var r=Roof(v,s*half)-drop;
                            if(s>0)Quad(l,r,r+V(0,0,6),l+V(0,0,6),blue);
                            else Quad(r,l,l-V(0,0,6),r-V(0,0,6),blue);
                        }
                    }
                    for(int s=-1;s<=1;s+=2){
                        float p=s>0?u:v,q=s>0?v:u;
                        var first=Roof(p,s*end);var last=Roof(q,s*end);
                        Quad(first-drop,last-drop,last,first,trim);
                        if(canopy || edge)continue;
                        var l=Roof(p,s*half)-drop;var r=Roof(q,s*half)-drop;
                        Vector3 Foot(float t)=>V(lo+(hi-lo)*t/span,floor,s*half);
                        Quad(Foot(p),Foot(q),r,l,glass,44);
                        if(near){
                            var delta=V(0,0,s*.23f);
                            Beam(Foot(u)+delta,Roof(u,s*half)-drop+delta,.21f,trim,42,5);
                            // Secondary rails on the inclined end wall. The
                            // tapered edge bays terminate at the bowed soffit.
                            for(int k=1;k<5;k++){
                                float f=k*.2f;
                                var left=Vector3.Lerp(Foot(p),l,f)+delta*.57f;
                                var right=Vector3.Lerp(Foot(q),r,f)+delta*.57f;
                                var cap=Vector3.up*.093f;
                                Quad(left,right,right+cap,left+cap,0x91a3ad,41);
                            }
                        }
                    }
                    if(!near || edge)continue;
                    // Shallow expansion seams every 36 m. Each is a shared
                    // length of flashing, without hidden solid box faces.
                    if(!canopy)for(float z=36;z<half;z+=36)for(int s=-1;s<=1;s+=2){
                        var shift=V(0,.065f,s*z);
                        var left=Roof(u,0)+shift;var right=Roof(v,0)+shift;
                        var line=V(0,0,.34f);
                        Quad(left-line,left+line,right+line,right-line,0x97adbb);
                    }
                    if(i==n/2 || (n>=12 && i==n/4)){
                        // Daylight slots sit on the sloping facets, aggregated
                        // on the 9 m beam grid instead of modelling each pane.
                        var mid=(Roof(u,0)+Roof(v,0))*.5f+Vector3.up*.085f;
                        var dx=(d-a).normalized*.7f;
                        var dz=V(0,0,2.4f);
                        for(float z=-half+7.5f;z<half-3;z+=9){
                            var p=mid+V(0,0,z);
                            Quad(p-dx-dz,p-dx+dz,p+dx+dz,p+dx-dz,0x6b929f,3);
                        }
                    }
                }
                void Lip(float u,float endZ){
                    var a=Roof(u,-endZ);var b=Roof(u,endZ);
                    Quad(a-drop,b-drop,b,a,blue);
                }
                Lip(-eaveA,end);Lip(span+eaveB,-end);
            }
            Bow(-29,54.3f,27.5f,19.6f,4.2f,1.5f,5.4f,-18.5f,18.5f,5.92f,gallery,12); // R4
            Bow(56,44.4f,27.3f,19.7f,3.4f,2,0,63,100.4f,12,hall,10);               // R3
            Bow(111.4f,82.6f,19.7f,35.4f,5.1f,0,2.3f,111.4f,185.4f,12,hall,16);     // R2
            Bow(194,49.3f,18.6f,28.2f,3.55f,3.4f,5.6f,0,0,0,hall,10,true);           // R1
            Box(11,2*hall,12,19.7f,0x9a9b98,0,105.9f);

            void Curtain(float foot,float top,float floor,float height,float half,int side){
                float z=-side*half;
                height-=skin;
                Quad(V(foot,floor,-z),V(foot,floor,z),V(top,height,z),V(top,height,-z),glass,44);
                if(!near)return;
                // The paired column feet are 3 m apart on an 18 m grid.
                // Folded flanges give each leaning mullion two visible faces.
                for(float p=3-half;p<half;p+=18)for(int s=-1;s<=1;s+=2){
                    float at=p+1.5f*s;
                    var a=V(foot+.08f*side,floor,at);
                    var b=V(top+.08f*side,height,at);
                    var wing=V(0,0,.27f*side);
                    var rib=V(.35f*side,0,0);
                    Quad(a+wing,a+rib,b+rib,b+wing,trim);
                    Quad(a+rib,a-wing,b-wing,b+rib,0xbbcdd5);
                }
                int rows=Mathf.Max(1,Mathf.RoundToInt((height-floor)/3.6f));
                for(int i=1;i<rows;i++){
                    float t=(float)i/rows;
                    var p=V(foot+(top-foot)*t+side*.14f,floor+(height-floor)*t,0);
                    var dz=V(0,0,z);var dy=Vector3.up*.16f;
                    Quad(p-dz,p+dz,p+dz+dy,p-dz+dy,Steel);
                }
            }
            Curtain(-18.5f,-29,5.92f,27.5f,gallery,-1);
            Curtain(18.5f,25.3f,5.92f,19.6f,gallery,1);
            Curtain(63,56,12,27.3f,hall,-1);
            Curtain(185.4f,194,12,35.4f,hall,1);

            // Two three-bay glazed links. 54 m is their width along
            // the gallery. The 44.5 m clear span is between podium faces.
            for(int s=-1;s<=1;s+=2){
                float z=s*171;
                TerminalDeck(18,63.5f,z,54,5.4f,5.92f,Steel);
                Box(45.5f,53.6f,5.92f,15.6f,0x517989,44,40.75f,z);
                Box(45.5f,54,15.6f,16.35f,trim,0,40.75f,z);
                if(!near)continue;
                Box(45.65f,54,11.4f,12,Steel,0,40.75f,z);
                for(int j=-1;j<=1;j++)Surface(25,56,z+16*j-1.5f,z+16*j+1.5f,16.41f,0x6897a5);
                for(int k=-1;k<=1;k+=2)for(int j=-3;j<=3;j++)
                    Beam(V(40.75f+5*j,5.92f,z+k*26.8f),V(40.75f+5*j,15.6f,z+k*26.8f),.16f,trim,0,4);
            }
            // Raised drop-off road, canopy supports and exposed bowstrings.
            TerminalDeck(191,235,0,2*hall,10.8f,12,0x7e888f);
            // Fit the canopy's low support against the sloping R2 facade.
            Loft(Rect(8.6f,2*hall,12,189.7f),Rect(6.5f,2*hall,17.52f,190.75f),0x688393,44);
            Box(.72f,2*hall,12,12.9f,blue,0,234.64f);
            if(!near)for(float z=-198;z<=198;z+=36){
                Beam(V(224,0,z),V(224,10.8f,z),1.1f,Pale,0,4);
                Beam(V(230.6f,0,z),V(243.3f,27.12f,z),.84f,trim,0,4);
            }
            if(near){
                for(int j=0;j<3;j++)Surface(202+9*j,202.2f+9*j,-hall,hall,12.06f,White);
                for(float z=-198;z<=198;z+=18){
                    Beam(V(224,0,z),V(224,10.8f,z),.98f,Pale,43,7);
                    Beam(V(233.4f,0,z),V(233.4f,5.92f,z),1.75f,Pale,0,4);
                    for(int s=-1;s<=1;s+=2)
                        Beam(V(233.4f,5.92f,z+s*1.5f),V(243.3f,27.12f,z+s*1.5f),.61f,trim,42,6);
                    // The open canopy shows the white struts and dark cable.
                    Vector3 Chord(float t)=>V(194+49.3f*t,17.52f+9.6f*t-8*t*(1-t),z);
                    for(int i=0;i<4;i++){
                        float u=.25f*i;
                        Beam(Chord(u),Chord(u+.25f),.116f,Dark,0,3);
                        if(i>0)Beam(Chord(u),V(194+49.3f*u,17.52f+9.6f*u+14.2f*u*(1-u),z),.16f,trim,0,3);
                    }
                }
            }
            PudongGates();
        }

        void PudongGates()
        {
            void Paint(float x,float z,float w,float d,float height,int tint){
                Quad(V(x-w,height,z-d),V(x-w,height,z+d),V(x+w,height,z+d),V(x+w,height,z-d),tint);
            }
            void Number(int number,float x,float z,int side){
                Paint(x,z,3.3f,3.9f,.035f,0x333b42);
                for(int j=0;j<2;j++){
                    int digit=j==0?number/10:number%10;
                    for(int k=0;k<7;k++){
                        if((Digits[digit] & (1<<k))==0)continue;
                        bool cross=k==0 || k==3 || k==6;
                        float u=k==0?2:k==3?-2:k==6?0:k==1 || k==5?1:-1;
                        float v=(j==0?1.7f:-1.7f)+(cross?0:k<=2?-1:1);
                        Paint(x-side*u,z+side*v,cross?.2f:.86f,cross?1.18f:.2f,.076f,Yellow);
                    }
                }
            }
            // Gate pivot and aircraft stopping coordinates relative to
            // the gallery. The east return gates face the opposite way.
            void Gate(int number,float x,float z,float nose,float stand){
                int side=x<0?-1:1;
                bool occupied=number==9 || number==19;
                var pivot=V(x,5.92f,z);
                var elbow=V(nose-4.25f*side,5.24f,stand-9*side);
                var root=V(18.35f*side,5.92f,Mathf.Clamp(z,-684.5f,684.5f));
                void Tunnel(Vector3 a,Vector3 b,float width,int tint){
                    var dz=Vector3.Cross((b-a).normalized,Vector3.up)*width;
                    var up=Vector3.up*1.55f;
                    Quad(a-dz+up,a+dz+up,b+dz+up,b-dz+up,0xe0e5e4);
                    Quad(a+dz-up,a-dz-up,b-dz-up,b+dz-up,Dark);
                    Quad(a-dz-up,a-dz+up,b-dz+up,b-dz-up,tint,3);
                    Quad(b+dz-up,b+dz+up,a+dz+up,a+dz-up,tint,3);
                }
                Tunnel(root,pivot,2,0x7694a5);
                Tunnel(pivot,elbow,1.67f,0x94a8b3);
                Box(4.6f,4.8f,4.25f,7.83f,0x547588,0,x,z);
                Box(4.3f,4.2f,3.57f,6.96f,0x394b59,0,elbow.x,elbow.z);
                Beam(V(x,0,z),V(x,4.3f,z),.69f,0x777f81,0,4);
                if(!near)return;
                Beam(V(elbow.x,0,elbow.z),V(elbow.x,3.62f,elbow.z),.49f,Steel,0,4);
                // Lead-in and stop marks in the same lane as the aircraft.
                float outer=side<0?-182:121;
                float low=Mathf.Min(nose,outer),high=Mathf.Max(nose,outer);
                Paint((low+high)/2,stand,(high-low)/2,.18f,.04f,Yellow);
                for(int j=0;j<3;j++)Paint(nose+side*j*3,stand,.18f,2.1f,.065f,Yellow);
                Number(number,nose+side*47,stand-side*6,side);
                if(occupied){
                    // ApronJet's existing articulated arm terminates at
                    // (22.8,5.24,9) in its own local frame.
                    var position=World(V(elbow.x-22.8f,0,stand));
                    new ApronJet(m,position,yaw,number==9?0:2).Build();
                }
            }
            Gate(1,50.9f,386.9f,57.3f,416.3f);Gate(2,50.2f,451.2f,54,477.2f);
            Gate(3,49.5f,506.5f,58.1f,533.5f);Gate(4,51.1f,563.4f,54.9f,590.7f);
            Gate(5,49.9f,621.8f,52.8f,649.3f);Gate(6,-41.8f,676.4f,-43.3f,646);
            Gate(7,-41.3f,600.2f,-43,569.8f);Gate(8,-42.8f,525.6f,-42.9f,495.7f);
            Gate(9,-42.7f,449.9f,-43.2f,420.8f);Gate(10,-41.2f,370.4f,-43.5f,340);
            Gate(11,-40.3f,294.1f,-43.6f,264.2f);Gate(12,-38.9f,218.2f,-43.8f,188.5f);
            Gate(14,-40.9f,143.4f,-43.6f,113.6f);Gate(15,-39.6f,63,-43.4f,32.6f);
            Gate(16,-40.7f,-12.7f,-43.1f,-42.5f);Gate(17,-40.7f,-87.9f,-43.7f,-118.7f);
            Gate(18,-40.6f,-163.2f,-43.1f,-193.9f);Gate(19,-41,-244.6f,-43.6f,-274.6f);
            Gate(20,-41.8f,-320,-43.3f,-349.8f);Gate(21,-40.6f,-394.5f,-43.5f,-424.8f);
            Gate(22,-41.1f,-470.8f,-43.7f,-499.3f);Gate(23,-40.7f,-550.4f,-44.1f,-580.3f);
            Gate(24,-40.4f,-627.1f,-44.1f,-656.6f);Gate(25,49.7f,-686.8f,48.9f,-661.4f);
            Gate(26,48.9f,-628.4f,48.1f,-604);Gate(27,49.8f,-571.6f,48.6f,-545.3f);
            Gate(28,50.5f,-515.6f,49.4f,-487.3f);Gate(29,50.6f,-452,52.5f,-427.4f);
        }

        void CapitalDragon(float span)
        {
            // A tapered gold carapace, vermilion eaves and diagonal daylight scales.
            int n=near?24:8;
            Vector3 Point(int i,float side){
                float t=(float)i/n;
                float envelope=1-Mathf.Abs(2*t-1);
                float w=10+27*Mathf.Pow(Mathf.Abs(2*t-1),1.55f);
                return V(264+w*side,19+9*envelope+(1-Mathf.Abs(side))*8,
                         (t-.5f)*span*.98f);
            }
            for(int i=0;i<n;i++){
                for(int j=0;j<4;j++){
                    float u=-1+j*.5f;
                    var a=Point(i,u);var b=Point(i+1,u);
                    var c=Point(i+1,u+.5f);var d=Point(i,u+.5f);
                    RoofPanel(a,b,c,d,j==0 || j==3?0xc68936:0xe7b957,j==0,j==3,i==0,i==n-1);
                    if(j==0 || j==3){
                        var p=j==0?a:d;var q=j==0?b:c;
                        Beam(p,q,.68f,0xb73221,0,4);
                        if(near && i%3==0)Beam(p,V(p.x,16.86f,p.z),.48f,0xac3023,0,5);
                    }else if(near){
                        Vector3 up=V(0,.34f,0);
                        var centre=(a+b+c+d)*.25f+up;
                        var half=(d-a)*.36f;var run=(b-a)*.34f;
                        var p=centre-run-half;var q=centre-run+half;
                        var tip=centre+run;var lift=Vector3.up*1.42f;
                        Quad(p,p+lift,q+lift,q,0x477784);
                        m.Tri(World(p+lift),World(tip),World(q+lift),0xf6cd71);
                        m.Tri(World(p),World(tip),World(p+lift),0xa76a32);
                        m.Tri(World(q),World(q+lift),World(tip),0xc88935);
                        Beam(p+lift,q+lift,.13f,White,0,3);
                    }
                }
            }
        }

        void PacificGateway(float span,int bays)
        {
            // LAX's intersecting white arches and suspended saucer framed by wave roofs.
            int n=near?24:10;
            for(int side=-1;side<=1;side+=2){
                for(int k=0;k<n;k++){
                    Vector3 Tip(int j){
                        float t=Mathf.PI*j/n;
                        return V(264+31*Mathf.Cos(t),16.95f+32*Mathf.Sin(t),side*35*Mathf.Cos(t));
                    }
                    Beam(Tip(k),Tip(k+1),1.23f,White,0,near?8:4);
                }
                for(int j=0;j<bays/2;j++){
                    float pitch=(span/2-42)/(bays/2);
                    float z=side*(42+pitch*(j+.5f));
                    var a=V(232,17.2f,z-pitch*.49f);var b=V(232,19,z+pitch*.49f);
                    var peak=V(232,26,z+pitch*.24f);var d=V(64,0,0);
                    RoofPanel(a,peak,peak+d,a+d,0xd2dcde,true,true,true,false);
                    RoofPanel(peak,b,b+d,peak+d,0x4b8193,true,true,false,true);
                }
            }
            Drum(n,4,3,17,30,Steel,0,264);
            Drum(n,6,15,30,32,White,0,264);
            Drum(n,13,13,32,36,0x315368,3,264);
            Drum(n,16,10,36,37.5f,White,0,264);
            Drum(n,10,3,37.5f,40,Steel,0,264);
            if(near)for(int k=0;k<24;k++){
                float a=k*Mathf.PI/12;
                Beam(Polar(13,32,a)+V(264,0,0),Polar(13,36,a)+V(264,0,0),.18f,White,0,4);
            }
        }

        void FrankfurtRailHall(float span)
        {
            // The long station-side building has rounded ends and horizontal ribbons.
            int n=near?40:16;
            Vector3[] Hull(float width,float depth,float y){
                var points=Ring(n,1,y);
                for(int i=0;i<n;i++){
                    var p=points[i];
                    float Shape(float t)=>(t<0?-1:1)*(float)System.Math.Sqrt(Mathf.Abs(t));
                    points[i]=V(264+width*Shape(p.x),y,span*depth*Shape(p.z));
                }
                return points;
            }
            var last=Hull(23,.41f,17.05f);
            for(int k=0;k<6;k++){
                float spread=1-Mathf.Pow((k-2.5f)*.32f,2);
                var next=Hull(27+5*spread,.45f+.04f*spread,21+k*2.8f);
                Loft(last,next,k%2==0?0x607e8a:0xc8cdca,0,false);
                if(near)for(int i=0;i<n;i+=2)Beam(last[i],next[i],.16f,White,0,4);
                last=next;
            }
            Loft(last,Hull(19,.40f,37),0xc9d0d0);
            for(int i=-1;i<=1;i++)
                Box(19,span*.18f,37,37.32f,0x4e7584,0,264,i*span*.246f);
        }

        void IncheonWings(float span)
        {
            // Two swept metallic wings flank a blue glazed transport hall.
            int n=near?18:6;
            for(int side=-1;side<=1;side+=2){
                Vector3 Point(int k,float u){
                    float t=(float)k/n;
                    float x=248+28*t+(18-10*t)*u;
                    return V(x,18+11*(1-t*t)+6*(1-u*u),side*(21+t*(span*.49f-21)));
                }
                for(int k=0;k<n;k++)for(int j=0;j<4;j++){
                    float u=j*.5f-1;
                    int p=side==1?k:k+1,q=side==1?k+1:k;
                    var a=Point(p,u);var b=Point(q,u);
                    var c=Point(q,u+.5f);var d=Point(p,u+.5f);
                    RoofPanel(a,b,c,d,j==1?0x7098a7:0xd0dadd,j==0,j==3,p==0 || p==n,q==0 || q==n);
                    if(near && k%2==0)Beam(a,d,.26f,White,0,4);
                }
            }
            var bottom=Ring(n*2,33,17.12f,0,.61f,264);
            var rim=Ring(n*2,25,30,0,.53f,264);
            Loft(bottom,rim,0x487887,3,false);
            Loft(rim,Ring(n*2,8,37,0,.59f,264),0xb8cdd6);
        }

        void IstanbulVaults(float span,int bays)
        {
            // Paired shallow domes on square spring lines, with glazed crown lanterns.
            int n=near?12:8;
            for(int k=0;k<bays;k++)for(int side=-1;side<=1;side+=2){
                float x=264+16*side,z=k*44+22-span/2;
                var spring=Ring(n,1,17.08f,Mathf.PI/4);
                for(int j=0;j<n;j++){
                    var d=spring[j];
                    float r=1/Mathf.Max(Mathf.Abs(d.x),Mathf.Abs(d.z));
                    spring[j]=V(x+15.95f*r*d.x,17.08f,z+21.95f*r*d.z);
                }
                var crown=Ring(n,10,24,Mathf.PI/4,1.4f,x,z);
                var light=Ring(n,4,26,Mathf.PI/4,1.4f,x,z);
                Loft(spring,crown,0xbcc2be,0,false);
                Loft(crown,light,White,0,false);
                Loft(light,Ring(n,2,27,Mathf.PI/4,1.4f,x,z),0x528192,3);
                if(near)for(int j=0;j<n;j+=3){
                    Beam(spring[j],crown[j],.25f,Steel,0,4);
                    Beam(crown[j],light[j],.19f,Gold,0,4);
                }
            }
        }

        // Dulles: a suspended asymmetric cross-section between outward-leaning
        // concrete pylons. Keep the end glass and the dip visible at distance.
        void DullesCanopy(float span,int bays)
        {
            int cuts=near?14:6;
            float end=span*.5f;
            Vector3 Section(int i,float z){
                float t=(float)i/cuts;
                return V(232+64*t,34-44*t+37*t*t,z);
            }
            for(int i=0;i<cuts;i++){
                var a=Section(i,-end);var b=Section(i,end);
                var c=Section(i+1,end);var d=Section(i+1,-end);
                RoofPanel(a,b,c,d,0xd8d2be,i==0,i==cuts-1,true,true);
                if(near){
                    Beam(a,d,.34f,White,0,4);
                    Beam(b,c,.34f,White,0,4);
                }
            }
            for(int i=0;i<=(near?2*bays:bays);i++){
                float z=-end+44*i*(near?.5f:1);
                for(int side=-1;side<=1;side+=2){
                    var peak=Section(side<0?0:cuts,z);
                    var foot=V(264+side*28.4f,0,z);
                    var tip=peak+V(.55f*side,2.3f,0);
                    Beam(foot,tip,.78f,0xbdb9ae,0,4);
                    if(near)Beam(tip,Section(side<0?2:cuts-2,z),.16f,Steel,0,3);
                }
            }
        }

        // Madrid T4: warm scalloped soffits and a sequence of coloured forks.
        static readonly int[] BarajasColours={
            0x385897,0x2878a3,0x319c9b,0x719940,0xd6ad22,0xdb7c21,0xd75231,0xb43343
        };
        void BarajasBays(float span,int bays)
        {
            int cuts=near?8:4;
            for(int k=0;k<bays;k++){
                float z=k*44-span*.5f;
                int colour=BarajasColours[k*7/(bays-1)];
                Vector3 Eave(int i,float x){
                    float t=(float)i/cuts;
                    return V(x,23-4.6f*Mathf.Cos(2*Mathf.PI*t),z+44*t);
                }
                for(int i=0;i<cuts;i++){
                    var a=Eave(i,232);var b=Eave(i+1,232);
                    var c=Eave(i+1,296);var d=Eave(i,296);
                    RoofPanel(a,b,c,d,0xd8c69d,true,true,
                              k==0 && i==0,k==bays-1 && i==cuts-1);
                    var drop=V(0,.98f,0);
                    var lip=V(-.09f,0,0);
                    Quad(a-drop+lip,b-drop+lip,b+lip,a+lip,0xbe7d42);
                    if(near)Beam(a,b,.23f,White,0,3);
                }
                for(int j=0;j<(near?2:1);j++){
                    float x=near?250+28*j:264;
                    Drum(near?8:5,3.5f,2.6f,26.95f,28.3f,0x63818a,3,x,z+22);
                }
                var fork=V(231.55f,13,z+22);
                Beam(V(231.55f,0,z+22),fork,.62f,colour,0,4);
                Beam(fork,Eave(cuts/4,231.55f),.48f,colour,0,4);
                Beam(fork,Eave(3*cuts/4,231.55f),.48f,colour,0,4);
            }
        }

        // Doha: a long crest rolls toward the apron. The glazed band follows
        // the shifting ridge and the roof tapers to a low lip at either end.
        void HamadShell(float span)
        {
            int n=near?20:8;
            Vector3 Skin(int j,int k){
                float t=(float)j/n,u=k/6f;
                float rise=Mathf.Sin(Mathf.PI*t);
                float crest=.4f+.18f*Mathf.Sin(2*Mathf.PI*t);
                // Shift the intermediate panels while keeping the two edges fixed.
                u+=(crest-.4f)*4*u*(1-u);
                float a=u-crest;
                float y=18+rise*(17-27*a*a)+2.5f*Mathf.Cos(2*Mathf.PI*u)*rise;
                return V(264+(u-.5f)*(52+12*rise),y,(t-.5f)*span);
            }
            for(int i=0;i<n;i++){
                const int band=2;
                for(int k=0;k<6;k++){
                    var a=Skin(i,k);var b=Skin(i+1,k);
                    var c=Skin(i+1,k+1);var d=Skin(i,k+1);
                    RoofPanel(a,b,c,d,k==band?0x608597:0xc0cdd2,
                              k==0,k==5,i==0,i==n-1);
                    if(near && i%4==2)Beam(a,d,.24f,White,0,4);
                    if(near && k==0)Beam(a,b,.36f,Steel,0,4);
                }
            }
        }

        // Bangkok: exposed elliptical steel arches over alternating membrane
        // and glass bays, each membrane dipping between adjacent arches.
        void BangkokPier(float span,int bays)
        {
            int n=near?10:6;
            Vector3 Cross(int i,int j){
                float angle=Mathf.PI*i/n;
                float r=(j&1)==0?1:.87f;
                return V(264-31*r*Mathf.Cos(angle),17.45f+18*r*Mathf.Sin(angle),22*j-span*.5f);
            }
            for(int i=0;i<n;i++){
                for(int j=0;j<2*bays;j++){
                    var a=Cross(i,j);var b=Cross(i,j+1);
                    var c=Cross(i+1,j+1);var d=Cross(i+1,j);
                    bool window=(j/2)%3==1;
                    RoofPanel(a,b,c,d,window?0x618897:0xebe7d9,
                              i==0,i==n-1,j==0,j==2*bays-1);
                    if((j&1)==0 && (near || j%4==0))
                        Beam(a,d,.43f,0x53606a,0,3);
                }
                Beam(Cross(i,2*bays),Cross(i+1,2*bays),.43f,Steel,0,3);
            }
        }

        void Axle(float x,float z,float radius,float track)
        {
            // A single dark axle drum with closed outer wheel faces.
            int sides=6;
            var left=new Vector3[sides];var right=new Vector3[sides];
            for(int i=0;i<sides;i++){
                float a=i*2*Mathf.PI/sides;
                var offset=V(radius*Mathf.Cos(a),radius*(1+Mathf.Sin(a))-.02f,0);
                left[i]=V(x,0,z-track/2)+offset;
                right[i]=V(x,0,z+track/2)+offset;
            }
            Loft(left,right,0x252829);
            var center=V(x,radius-.02f,z-track/2);
            for(int i=0;i<sides;i++)m.Tri(center,left[(i+1)%sides],left[i],0x252829);
        }

        // Only occupied stands receive a final articulated bridge section,
        // an electric service vehicle and wingtip clearance cones.
        void OccupiedStand(float z,int accent){
            // Forward aircraft door is at (197.84, 3.72, z+1.96).
            const float angle=.494f;
            Box(11.2f,2.36f,3.68f,6.37f,0xbac4c9,0,203,z+6.1f,angle);
            Box(11.28f,2.48f,6.37f,6.58f,White,0,203,z+6.1f,angle);
            Box(2.7f,2.11f,3.52f,6.2f,0x313841,0,197.88f,z+3.01f);
            for(int i=-2;i<=2;i++){
                var p=V(203,0,z+6.1f)+Rotate(V(i*1.74f,0,-1.19f),angle);
                Box(1.35f,.09f,4.67f,5.83f,0x48687a,3,p.x,p.z,angle);
            }
            float lane=z-6;
            Axle(210,lane,.44f,2.52f);Axle(215.8f,lane,.44f,2.52f);
            Box(8.67f,2.37f,.43f,1.34f,White,0,213,lane);
            Box(8.72f,2.42f,1.34f,1.66f,accent,0,213,lane);
            Box(8.62f,2.35f,1.66f,2.75f,0x314750,0,213,lane);
            Box(8.76f,2.44f,2.75f,2.97f,White,0,213,lane);
            Box(2.48f,1.87f,2.97f,3.23f,Steel,0,214.51f,lane);
            for(int i=0;i<5;i++)
                Box(.14f,2.41f,1.66f,2.75f,White,0,210.64f+i*1.45f,lane);
            for(int side=-1;side<=1;side+=2){
                Box(.12f,.45f,.79f,1.03f,0xffe8af,5,208.64f,lane+side*.78f);
                for(int j=0;j<2;j++){
                    float x=j==0?182:194,p=z+side*(j==0?18.6f:7.35f);
                    Box(.54f,.54f,0,.07f,0x34373b,0,x,p);
                    Drum(5,.22f,.06f,.07f,.84f,0xe15e27,0,x,p);
                    Drum(5,.155f,.123f,.41f,.57f,White,0,x,p);
                }
            }
        }

        void RampEquipment(int gate,float z)
        {
            // Tow tractor and coupled baggage trailer in a marked service bay.
            float lane=z-14;
            Patch(213,lane,20,5,0x686f70,.009f);
            for(int j=-1;j<=1;j+=2)Patch(213,lane+j*2.4f,20,.15f,White,.028f);
            Patch(223,lane,.16f,4.6f,White,.028f);
            for(int j=0;j<4;j++)Patch(203.3f+j*.67f,lane,.21f,4.45f,Yellow,.025f);
            Axle(207,lane,.36f,2);Axle(209.4f,lane,.36f,2);
            Box(3.9f,1.77f,.39f,1.04f,Yellow,0,208.2f,lane);
            Loft(Rect(1.8f,1.73f,1.04f,208.5f,lane),Rect(1.47f,1.7f,1.95f,208.6f,lane),0x344a57);
            Box(1.7f,1.96f,1.95f,2.06f,White,0,208.6f,lane);
            Box(.28f,.28f,2.06f,2.28f,0xff8a20,5,208.6f,lane);
            Box(1.9f,.16f,.49f,.62f,Dark,0,211,lane);
            Axle(212.4f,lane,.28f,2.1f);Axle(214.6f,lane,.28f,2.1f);
            Box(3.4f,1.98f,.35f,.61f,Steel,0,213.5f,lane);
            for(int k=0;k<2;k++){
                float x=212.7f+1.6f*k;
                Loft(Rect(1.46f,1.5f,.61f,x,lane),Rect(1.46f,1.9f,1.12f,x,lane),Steel,0,false);
                Box(1.46f,1.9f,1.12f,2.24f,(k+gate)%2==0?0xc6cac8:0x526e84,0,x,lane);
                Box(1.5f,1.94f,2.24f,2.3f,White,0,x,lane);
            }
            // Stand number faces the incoming aircraft along +X.
            Patch(188,z+4.2f,6,4,0x303639,.023f);
            for(int k=0;k<7;k++){
                if((Digits[gate] & (1<<k))==0)continue;
                bool cross=k==0 || k==3 || k==6;
                float x=k==0?2:k==3?-2:k==6?0:k==1 || k==5?1:-1;
                float offset=cross?0:k<=2?-1:1;
                Patch(188+x,z+4.2f+offset,cross?.36f:1.64f,cross?2.36f:.36f,Yellow,.046f);
            }
            if((gate&1)!=0)return;
            float p=z+18;
            Drum(6,.38f,.16f,0,21,Steel,0,225,p);
            Box(1.1f,5,20.3f,21.4f,Dark,0,225,p);
            for(int j=-1;j<=1;j++){
                float q=p+1.55f*j;
                Quad(V(224.38f,20.35f,q-.61f),V(224.38f,20.35f,q+.61f),
                     V(224.14f,21.3f,q+.61f),V(224.14f,21.3f,q-.61f),0xffefc8,5);
            }
        }

        void Concourse(float length,float width,string ident,string start,bool survey,int apronZ)
        {
            int key=0;
            foreach(char c in ident ?? string.Empty)key=(key*31+c)%997;
            int bays=length>=3000?8:length>=1900?6:4;
            float span=bays*44,edge=width/2;
            int shell=key%3==0?0xc7b49b:key%3==1?0xbccbd0:White;
            Patch(105,0,24,length-80,0x5a5c5b,-.02f);
            // ZSPD retains the simulation's departure pad up to the collider
            // edge. Its real stands are on a separate decorative apron.
            if(ident=="ZSPD")Patch(176,0,118,span+32,Concrete,-.025f);
            else Patch(218,0,202,span+32,Concrete,-.025f);
            Patch(105,0,.37f,length-80,Yellow);
            for(int side=-1;side<=1;side+=2){
                float exit=side*(length/2-53);
                Patch((edge+93)/2,exit,93-edge,26,0x5a5c5b,-.019f);
                Patch((edge+105)/2,exit,105-edge,.4f,Yellow,.05f);
                if(near){
                    Patch(edge+21,exit,.4f,22,Yellow);
                    Patch(edge+22,exit,.4f,22,Yellow);
                    for(int i=-5;i<=5;i++)Patch(edge+24,exit+i*2,1.8f,1,Yellow);
                }
            }

            if(ident=="ZSPD"){
                Patch(144,0,78,.37f,Yellow,.048f);
                Patch(157,0,.36f,6,Yellow,.059f);
                // Only ZSPD's simulated taxi deck follows the side selection.
                // Keep T1 east of 17L/35R even if the runway is not reversed.
                m.BuildingStart=m.Triangles;
                Pudong(start=="17L");
                return;
            }
            // The departure apron is still needed for taxi support. Replace
            // only the stand-in building and furniture when a survey exists.
            if(survey){
                Patch(144,apronZ,78,.37f,Yellow,.048f);
                Patch(157,apronZ,.36f,6,Yellow,.059f);
                return;
            }
            m.BuildingStart=m.Triangles;
            // Hong Kong includes its own lower storeys and gate facade.
            bool sharedFacade=false,hub=true;
            if(ident=="VHHH")ChekLapKok(span);
            else{
                sharedFacade=true;
                Box(56,span,-3,5,Dark,0,264);
                Box(56,span,5,16,0x507480,3,264);
                Box(65,span+6,16,17,shell,0,264);
                Box(26,span*.7f,-2,9,Glass,3,304.8f);
                Box(29,span*.7f+3,9,10,Steel,0,305);
                hub=HubRoof(ident,span,bays);
            }
            if(!hub && key%3==1)Drum(near?24:10,31,26,16.95f,25,Glass,3,263,0,1.5f);
            for(int i=0;i<bays;i++){
                float z=44*(i+.5f)-span/2;
                if(!hub && key%3==0)Loft(Rect(64,42,17,264,z),Rect(48,9,24,264,z),shell);
                else if(!hub && key%3==2)Box(43,8,17,18,Glass,0,265,z);
                if(!near)continue;
                if(sharedFacade){
                    for(int j=-2;j<=2;j++){
                        float p=z+j*8.8f;
                        Beam(V(233,0,p),V(233,16,p),.42f,White,0,5);
                        Beam(V(233,11,p),V(233,16,p+4),.23f,Steel,0,4);
                    }
                    // Continuous sunshades with braced mullions and landside louvers.
                    Box(3.6f,43.88f,10.18f,10.48f,White,0,234.45f,z);
                    Box(2.2f,43.88f,14,14.28f,Steel,0,235.05f,z);
                    for(int k=0;k<8;k++){
                        float p=z-19.25f+k*5.5f;
                        Beam(V(235.82f,5,p),V(235.82f,16,p),.145f,Steel,0,4);
                        Quad(V(292.08f,9.4f,p),V(292.08f,15.9f,p),V(293,15.9f,p+.72f),V(293,9.4f,p+.72f),Pale);
                    }
                }
                RampEquipment(i+1,z);
                // A failed survey can activate this fallback after placement.
                if((i==1 || (bays>=6 && i==bays-2)) && (apronZ==0 || Mathf.Abs(z-apronZ)>80)){
                    new ApronJet(m,z,(key+i)%4).Build();
                    OccupiedStand(z,i==1?0x3e7fa3:0xd49f29);
                }
                // A telescoping bridge, support bogie and docking hood at each stand.
                Box(16,4,4,7.7f,Steel,0,228,z+9);
                Box(12,3.5f,4.2f,7.4f,Glass,3,215,z+9);
                Box(4,5,3.9f,7.8f,Dark,0,209,z+9);
                Drum(6,.7f,.7f,0,4.2f,Steel,0,213,z+9);
                Box(2.5f,3.2f,0,.9f,Dark,0,213,z+9);
                Patch(155,z,100,.38f,Yellow,.048f);
                for(int j=0;j<3;j++)Patch(204-j*3,z,.32f,4+j,Yellow,.059f);
                Patch(181,z-21,93,.22f,White);
                if(hub)continue;
                Box(8,6,17,19,Steel,0,284,z+14);
                Box(7,5,19,19.2f,Dark,0,284,z+14);
            }

            float h=24+4*bays,zTower=span/2+23;
            int n=near?16:8;
            Drum(n,7,4,-4,h,Pale,0,263,zTower);
            Drum(n,4,11,h,h+5,Steel,0,263,zTower);
            Drum(n,11,13,h+5,h+11,0x34525e,3,263,zTower);
            Drum(n,14,12,h+11,h+12,White,0,263,zTower);
            if(!near)return;
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n;
                Vector3 c=V(263,h,zTower);
                Beam(c+Polar(11.1f,5,a),c+Polar(13.1f,11,a),.18f,Dark,0,4);
            }
            Drum(6,.35f,.2f,h+12,h+24,Steel,0,263,zTower);
            Drum(6,.5f,.5f,h+24,h+25,0xff4030,5,263,zTower);
            Ball(269,h+15,zTower,3.3f,3.3f,White,0,6);
        }
    }
}
