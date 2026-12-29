using System;
using System.Collections.Generic;

namespace ReCivil {
    static class MigrationChecks {
        static void Check(bool ok,string why){
            if(!ok)throw new InvalidOperationException("Migration: "+why);
        }
        static double At(MigrationRoute r,double day,int direction){
            double s=r.Front(day*MigrationRoute.Day,out int sign);
            Check(sign==direction,r.Id+" direction on day "+day);
            return s;
        }
        public static void Run(){
            var ids=new HashSet<long>();
            int groups=0;
            foreach(var r in MigrationRoute.All){
                Check(r.Reach>160000 && r.Reach<500000,r.Id+" range");
                Check(!r.Near(0,0,0,out _,out _),"unguarded regional search");
                int moving=0,resting=0;
                double prev=r.Front(-900,out _);
                for(int k=0;k<=36525;k++){
                    double time=k*900;
                    double s=r.Front(time,out int dir);
                    Check(s>=0 && s<=r.Reach && Math.Abs(s-prev)<340,r.Id+" jump");
                    if(Math.Abs(s-prev)<.000001)resting++;
                    else {moving++;Check(dir==0 || dir==Math.Sign(s-prev),r.Id+" reversed");}
                    double next=r.Front(time-MigrationRoute.Days*MigrationRoute.Day,out _);
                    Check(Math.Abs(next-s)<.00001,r.Id+" year wrap");
                    prev=s;
                }
                Check(resting>moving && moving>1000,r.Id+" timing");
                double front=r.Reach*.387;
                for(int row=-r.Rows;row<=r.Rows;row++)
                    for(int lane=-r.Lanes;lane<=r.Lanes;lane++){
                        var g=r.At(front,row,lane);
                        groups++;
                        Check(r.Near(g.Lat,g.Lon,front,out int i,out int j) && row==i && lane==j,r.Id+" spatial index");
                        var far=r.At(r.Reach,row,lane);
                        Check(far.Key==g.Key && g.Count==far.Count && g.Count>=4 && g.Count<=7,"group changed");
                        for(int m=0;m<g.Count;m++){
                            var key=MigrationRoute.MemberKey(g.Key,m);
                            Check(key<0 && ids.Add(key),"reused member");
                        }
                    }
            }
            var a=MigrationRoute.All[0];var b=MigrationRoute.All[1];var c=MigrationRoute.All[2];
            Check(At(a,44,0)==0 && At(a,113,1)>0 && At(a,171,0)==a.Reach && At(a,286,-1)<a.Reach,"Alaska");
            Check(At(b,360,1)>0 && At(b,0,1)>At(b,361,1) && At(b,15,0)==b.Reach &&
                At(b,75,-1)<b.Reach && At(b,140,0)==0 && b.Latitude(b.Reach)<b.Latitude(0),"southern summer");
            Check(At(c,0,0)==0 && At(c,116,1)>0 && At(c,146,0)==c.Reach && At(c,300,-1)<c.Reach,"Wyoming");
            Console.WriteLine("Annual routes passed for "+groups+" groups and "+ids.Count+" unique members.");
        }
    }
}
