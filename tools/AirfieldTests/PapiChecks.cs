using System;
using System.Collections.Generic;
using System.Linq;
using ReCivil;
using UnityEngine;

// Inspect the actual four vertices emitted for every directional optical face.
// Counting the white lights alone would also accept a row wired backwards.
static class PapiChecks {
    static void Test(bool ok,string text){
        if(!ok)throw new Exception(text);
    }
    internal static void Run(List<Runway> rows){
        var book=new ApproachLights("GameData/ReCivil/PluginData");
        int sources=0,other=0,faces=0,sides=0;
        var known=new HashSet<string>();
        foreach(var row in rows){
            PapiGuide low=book.Find(row.Code,row.Low),high=book.Find(row.Code,row.High);
            void Count(PapiGuide g,string end){
                if(!g.Known)return;
                Test(known.Add(row.Code+"/"+end),"Duplicate end");
                if(g.Count!=0)sources++;else other++;
            }
            Count(low,row.Low);Count(high,row.High);
            bool both=low.Side=='B' || high.Side=='B';
            for(int reverse=0;reverse<2;reverse++){
                bool rev=reverse!=0;
                var batch=new Batch();
                var g0=rev?high:low;var g1=rev?low:high;
                float l0=rev?row.HighOffset:row.LowOffset,l1=rev?row.LowOffset:row.HighOffset;
                bool close=rev && (both || row.Code=="KDEN" || row.Code=="KSFO");
                AirfieldArt.BuildRunway(batch,(float)row.Length,row.Width,rev?row.High:row.Low,rev?row.Low:row.High,
                    row.Lit,false,close,row.Code,l0,l1,row.Concrete,true,g0,g1);
                var lenses=new List<int>();
                for(int i=0;i<batch.V.Count;i++)if(batch.Surface(i)==33){
                    Test(i+3<batch.V.Count && batch.Surface(i+3)==33,"Lamp mesh alignment");
                    lenses.Add(i);i+=3;
                }
                int expected=0;
                for(int s=-1;s<=1;s+=2){
                    var g=s<0?g0:g1;
                    if(!g.Known && row.Lit)g=new PapiGuide{Count=4,Side='L',Degrees=3,
                        Station=Mathf.Min(((float)row.Length-l0-l1)*.21f,328)};
                    if(g.Count==0)continue;
                    for(int b=-1;b<=1;b+=2){
                        if(g.Side!='B' && (b<0)!=(g.Side=='R'))continue;
                        sides++;expected+=g.Count;
                        var index=lenses.Where(j=>batch.Normals[j].z*s>.9999f && batch.V[j].x*b*s>0)
                            .OrderBy(j=>Math.Abs(batch.V[j].x)).ToArray();
                        Test(index.Length==g.Count,row.Code+" lamp bank side or bearing");
                        float previous=1;
                        for(int i=0;i<index.Length;i++){
                            int j=index[i];faces++;
                            var p=(batch.V[j]+batch.V[j+2])*.5f;
                            float station=(float)row.Length*.5f-(s<0?l0:l1)-s*p.z+.53f;
                            Test(Math.Abs(station-g.Station)<.001f && Math.Abs(p.y-.72f)<.0001f,row.Code+" displaced station");
                            Test(Math.Abs(s*b*p.x-row.Width*.5f-15.24f-9*i)<.001f,"Edge and lateral spacing");
                            float limit=batch.SurfaceSeed(j);
                            Test(limit<previous && limit==batch.SurfaceSeed(j+3),row.Code+" red/white order");
                            previous=limit;
                            double cut=Math.Atan(limit)*180/Math.PI;
                            double arcMinutes=(cut-g.Degrees)*60;
                            int[] standard=g.Count==4?new[]{30,10,-10,-30}:new[]{15,-15};
                            Test(Math.Abs(arcMinutes-standard[i])<.001,"Wrong transition angle");
                        }
                        for(int k=0;k<=g.Count;k++){
                            float slope=Mathf.Tan((g.Degrees+(k-g.Count*.5f)*(g.Count==4?.32f:.4f))*Mathf.Deg2Rad);
                            for(int j=0;j<g.Count;j++)
                                Test((slope>batch.SurfaceSeed(index[j]))==(j>=g.Count-k),"Wrong approach aspect");
                        }
                    }
                }
                Test(expected==lenses.Count,row.Code+" unexpected directional faces");
            }
        }
        Test(sources==1460 && other==161 && book.Count==known.Count,"Approach data coverage");
        Test(book.Find("KSFO","28L").Degrees==2.85f && book.Find("KSFO","19R").Degrees==3.15f,"SFO slope");
        Test(book.Find("KDEN","16R").Side=='R' && book.Find("VHHH","25R").Degrees==3.1f &&
             book.Find("WSSS","20C").Side=='L' && book.Find("WSSS","02C").Side=='B',"Bank selection");
        Console.WriteLine("PAPI checks passed for "+rows.Count+" runway pairs in both orientations, "+
            sides+" banks and "+faces+" lenses. Matched "+sources+" PAPI ends and "+other+" other aids.");
    }
}
