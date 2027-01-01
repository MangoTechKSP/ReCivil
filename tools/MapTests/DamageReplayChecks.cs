#if DAMAGE_REPLAY_OFFLINE
using System;
using System.Collections.Generic;
namespace ReCivil.MapTests {
    public sealed class DamageReplayChecks {
        public sealed class Lot { public int Stamp; public float Capacity=100; }
        public sealed class Area {
            public string DamageKey;
            public int Published;
            public void PublishDamage(){Published++;}
            public Area Housing=>this;
            public readonly List<Lot> All=new List<Lot>();
        }
        sealed class Hit {
            public int Stamp,Quality;
            public Hit Health=>this;
            public float Drawn,Capacity;
            public void Fit(float value){Capacity=value;}
            public bool Needs(float value)=>Quality>0 && value>0;
        }
        int roadRestores;
        void RestoreRoads(Area a){roadRestores++;}
        static class Burns {
            public static int Attached;
            public static void Attach(Area a){Attached++;}
        }
        static class StructureHealth { public static float Capacity(Lot l)=>l.Capacity; }
        int AreaRevision,Total,count;
        long order;
        void Generate(Area a,Lot lot,Hit hit,bool play,bool lite){
            if(play || lite!=(hit.Quality==0) || hit.Stamp!=lot.Stamp || hit.Capacity!=lot.Capacity)
                throw new Exception("Unexpected replay state");
            order=unchecked(31*order+lot.Stamp);count++;
        }
        /* DAMAGE_METHODS */
        static void Check(bool ok,string cause){if(!ok)throw new Exception(cause);}
        void Test(){
            var a=new Area{DamageKey="city"};
            var b=new Area{DamageKey="pad"};
            Attach(a);
            Check(changed.Count==0 && AreaRevision==1 && Burns.Attached==1,"Untouched area");
            for(int i=0;i<4096;i++)a.All.Add(new Lot{Stamp=i-2048,Capacity=100+i%7});
            for(int i=a.All.Count-1;i>=0;i-=2){
                var lot=a.All[i];
                var hit=Record(a,lot);
                Check(ReferenceEquals(hit,Record(a,new Lot{Stamp=lot.Stamp})),"Repeat strike");
                if(i%5==0)hit.Drawn=1;else if(i%3!=0)hit.Quality=2;
            }
            var other=new Lot{Stamp=a.All[1].Stamp};
            b.All.Add(other);
            Check(!ReferenceEquals(Record(b,other),Record(a,a.All[1])) && Total==2049,"Area isolation");
            Attach(b);Check(count==0,"Uncommitted damage replay");
            int expected=0;long hash=0;
            var revised=new Area{DamageKey=a.DamageKey};
            foreach(var lot in a.All){
                revised.All.Add(new Lot{Stamp=lot.Stamp,Capacity=2*lot.Capacity});
                int i=lot.Stamp+2048;
                if(i%2==0 || i%5!=0 && i%3==0)continue;
                expected++;hash=unchecked(31*hash+lot.Stamp);
            }
            for(int i=0;i<20;i++){
                count=0;order=0;Attach(revised);
                Check(count==expected && order==hash,"Housing order or replay count");
            }
            Check(revised.Published==20,"One publication per replay");
            Check(AreaRevision==22 && Burns.Attached==22 && roadRestores==22,"Rebase hooks");
            changed.Clear();count=0;Attach(a);Check(count==0,"Flight-local reset");
            Console.WriteLine("PASS 4096 lots, 2048 damaged, repeated hits, independent facility, rebuilt housing, replay order and reset");
        }
        public static void Run(){new DamageReplayChecks().Test();}
    }
}
#endif
